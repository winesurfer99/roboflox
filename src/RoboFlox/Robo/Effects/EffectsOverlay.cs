using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

using RoboFlox.Integrations;
using RoboFlox.Robo.Localization;
using RoboFlox.Robo.Mascot;

namespace RoboFlox.Robo.Effects
{
    /// <summary>
    /// A see-through, click-through window that sits exactly on top of the Roblox window and draws
    /// RoboFlox's effects. It never touches the game: it only watches where the mouse clicks,
    /// listens for one keyboard shortcut and reacts to game joins detected from Roblox's log.
    /// </summary>
    public class EffectsOverlay : Window
    {
        private const string LOG_IDENT = "EffectsOverlay";
        private const int HotkeyId = 0x524F; // "RO"

        private readonly int _robloxPid;
        private readonly ActivityWatcher? _activity;

        private readonly Canvas _canvas = new() { IsHitTestVisible = false };
        private readonly ParticleSystem _particles;

        private readonly Border _greeting;
        private readonly TextBlock _greetingText;
        private readonly MascotControl _mascot = new();
        private readonly TranslateTransform _greetingMove = new(0, 0);

        private readonly DispatcherTimer _trackTimer = new() { Interval = TimeSpan.FromMilliseconds(200) };
        private readonly DispatcherTimer _clickTimer = new() { Interval = TimeSpan.FromMilliseconds(12) };
        private readonly DispatcherTimer _breakTimer = new();
        private readonly DispatcherTimer _greetingTimer = new();

        private IntPtr _hwnd;
        private IntPtr _robloxHwnd;
        private RECT _lastRect;
        private bool _robloxInFront;
        private bool _mouseWasDown;
        private DateTime _lastClick = DateTime.MinValue;
        private int _comboCount;
        private DateTime _lastRain = DateTime.MinValue;
        private DateTime _playStarted = DateTime.Now;

        private static Settings S => App.Settings.Prop;

        public EffectsOverlay(int robloxPid, ActivityWatcher? activity)
        {
            _robloxPid = robloxPid;
            _activity = activity;

            Title = "RoboFlox effects";
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            Topmost = true;
            ShowInTaskbar = false;
            ShowActivated = false;
            Focusable = false;
            ResizeMode = ResizeMode.NoResize;
            Left = -10000;
            Top = -10000;
            Width = 10;
            Height = 10;

            _particles = new ParticleSystem(_canvas);

            // Robo with a speech bubble, peeking from the bottom-right corner
            _greetingText = new TextBlock
            {
                TextWrapping = TextWrapping.Wrap,
                MaxWidth = 240,
                FontSize = 15,
                FontWeight = FontWeights.SemiBold,
                Foreground = Brushes.White
            };

            var bubble = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(0xF0, 0x16, 0x12, 0x1C)),
                BorderBrush = new SolidColorBrush(EffectIcons.Pink),
                BorderThickness = new Thickness(2),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(14, 10, 14, 10),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 6, 40),
                Child = _greetingText
            };

            var robo = new Viewbox { Width = 110, Height = 132, Child = _mascot };

            var row = new StackPanel { Orientation = Orientation.Horizontal };
            row.Children.Add(bubble);
            row.Children.Add(robo);

            _greeting = new Border
            {
                Child = row,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(0, 0, 24, 16),
                RenderTransform = _greetingMove,
                Visibility = Visibility.Collapsed,
                IsHitTestVisible = false
            };

            var root = new Grid { IsHitTestVisible = false };
            root.Children.Add(_canvas);
            root.Children.Add(_greeting);
            Content = root;

            SourceInitialized += OnSourceInitialized;
            Closed += OnClosed;

            _trackTimer.Tick += (_, _) => Track();
            _clickTimer.Tick += (_, _) => PollMouse();
            _breakTimer.Tick += (_, _) => BreakReminder();
            _greetingTimer.Tick += (_, _) => HideGreeting();

            if (_activity is not null)
            {
                _activity.OnGameJoin += (_, _) => Dispatcher.BeginInvoke(OnGameJoin);
                _activity.OnGameLeave += (_, _) => Dispatcher.BeginInvoke(() => _breakTimer.Stop());
            }
            else
            {
                // without game detection, count play time from when Roblox opened
                StartBreakTimer();
            }

            EffectSounds.EnsureFolder();
        }

        public void Start()
        {
            Show();
            _trackTimer.Start();
            App.Logger.WriteLine(LOG_IDENT, "Effects overlay started");
        }

        #region window setup
        private void OnSourceInitialized(object? sender, EventArgs e)
        {
            _hwnd = new WindowInteropHelper(this).Handle;

            int style = GetWindowLong(_hwnd, GWL_EXSTYLE);
            SetWindowLong(_hwnd, GWL_EXSTYLE, style | WS_EX_TRANSPARENT | WS_EX_LAYERED | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE);

            HwndSource.FromHwnd(_hwnd)?.AddHook(WndProc);

            if (S.EffectEmojiRain)
            {
                // Ctrl+Shift+E; only this one shortcut is registered, no other key is seen
                if (!RegisterHotKey(_hwnd, HotkeyId, MOD_CONTROL | MOD_SHIFT | MOD_NOREPEAT, 0x45))
                    App.Logger.WriteLine(LOG_IDENT, "Could not register the rain shortcut (in use by another app?)");
            }
        }

        private void OnClosed(object? sender, EventArgs e)
        {
            _trackTimer.Stop();
            _clickTimer.Stop();
            _breakTimer.Stop();

            if (_hwnd != IntPtr.Zero)
                UnregisterHotKey(_hwnd, HotkeyId);
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_HOTKEY && wParam.ToInt32() == HotkeyId)
            {
                handled = true;
                if (_robloxInFront)
                    RainNow();
            }

            return IntPtr.Zero;
        }
        #endregion

        #region following the Roblox window
        private void Track()
        {
            try
            {
                if (_robloxHwnd == IntPtr.Zero || !IsWindow(_robloxHwnd))
                {
                    using var process = Process.GetProcessById(_robloxPid);
                    process.Refresh();
                    _robloxHwnd = process.MainWindowHandle;
                }
            }
            catch
            {
                _robloxHwnd = IntPtr.Zero;
            }

            bool inFront = _robloxHwnd != IntPtr.Zero && !IsIconic(_robloxHwnd) && GetForegroundWindow() == _robloxHwnd;

            if (inFront != _robloxInFront)
            {
                _robloxInFront = inFront;
                Visibility = inFront ? Visibility.Visible : Visibility.Hidden;

                if (inFront && S.EffectClickBurst)
                    _clickTimer.Start();
                else
                    _clickTimer.Stop();

                if (!inFront)
                    _particles.Clear();
            }

            if (!inFront)
                return;

            // cover only the game's drawing area, not the title bar
            if (!GetClientRect(_robloxHwnd, out RECT client))
                return;

            var topLeft = new POINT { X = 0, Y = 0 };
            ClientToScreen(_robloxHwnd, ref topLeft);

            var rect = new RECT { Left = topLeft.X, Top = topLeft.Y, Right = topLeft.X + client.Right, Bottom = topLeft.Y + client.Bottom };

            if (!rect.Equals(_lastRect))
            {
                _lastRect = rect;
                SetWindowPos(_hwnd, HWND_TOPMOST, rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top, SWP_NOACTIVATE);
            }
        }

        private Point ScreenToCanvas(int x, int y)
        {
            try
            {
                return _canvas.PointFromScreen(new Point(x, y));
            }
            catch (InvalidOperationException)
            {
                return new Point(-1000, -1000);
            }
        }
        #endregion

        #region effects
        private void PollMouse()
        {
            bool down = (GetAsyncKeyState(VK_LBUTTON) & 0x8000) != 0;

            if (down && !_mouseWasDown && GetCursorPos(out POINT cursor))
            {
                bool inside = cursor.X >= _lastRect.Left && cursor.X < _lastRect.Right && cursor.Y >= _lastRect.Top && cursor.Y < _lastRect.Bottom;

                if (inside)
                    OnClick(ScreenToCanvas(cursor.X, cursor.Y));
            }

            _mouseWasDown = down;
        }

        private void OnClick(Point at)
        {
            var now = DateTime.Now;
            _comboCount = (now - _lastClick).TotalMilliseconds < 380 ? _comboCount + 1 : 1;
            _lastClick = now;

            var look = Season.Current;
            var icons = Season.ClickIcons(S.EffectClickStyle);

            if (S.EffectClickCombo && _comboCount >= 10 && _comboCount % 10 == 0)
            {
                _particles.ClickBurst(at, icons, look.Colors, 2.4);
                _particles.PopText(new Point(at.X, at.Y - 40), RoboText.EffectCombo(_comboCount), look.Colors[0]);
                EffectSounds.Play(EffectSound.Combo);
                return;
            }

            _particles.ClickBurst(at, icons, look.Colors);

            if (S.EffectClickSound)
                EffectSounds.Play(EffectSound.Pop);
        }

        private void RainNow()
        {
            if ((DateTime.Now - _lastRain).TotalSeconds < 2)
                return;

            _lastRain = DateTime.Now;
            _particles.Rain(_canvas.ActualWidth, Season.RainIcons(S.EffectRainSet));
            EffectSounds.Play(EffectSound.Rain);
        }

        private async void OnGameJoin()
        {
            _playStarted = DateTime.Now;
            StartBreakTimer();

            if (S.EffectJoinConfetti)
            {
                // give Roblox a moment to bring its window up after loading
                await Task.Delay(1200);

                if (_robloxInFront)
                {
                    _particles.Confetti(_canvas.ActualWidth, Season.Current.Colors);
                    EffectSounds.Play(EffectSound.Join);
                }
            }

            if (S.EffectMascotGreeting)
            {
                string? name = null;

                try
                {
                    long universeId = _activity?.Data.UniverseId ?? 0;
                    if (universeId != 0)
                    {
                        if (UniverseDetails.LoadFromCache(universeId) is null)
                            await UniverseDetails.FetchSingle(universeId);

                        name = UniverseDetails.LoadFromCache(universeId)?.Data.Name;
                    }
                }
                catch (Exception ex)
                {
                    App.Logger.WriteException(LOG_IDENT, ex);
                }

                ShowGreeting(RoboText.EffectGreeting(name), EffectSound.Robo);
            }
        }

        private void StartBreakTimer()
        {
            _breakTimer.Stop();

            if (S.EffectBreakReminderMinutes <= 0)
                return;

            _breakTimer.Interval = TimeSpan.FromMinutes(S.EffectBreakReminderMinutes);
            _breakTimer.Start();
        }

        private void BreakReminder()
        {
            int minutes = (int)Math.Round((DateTime.Now - _playStarted).TotalMinutes);
            ShowGreeting(RoboText.EffectBreak(minutes), EffectSound.Break, seconds: 8);
        }

        private void ShowGreeting(string text, EffectSound sound, double seconds = 5)
        {
            if (!_robloxInFront)
                return;

            _greetingText.Text = text;
            _greeting.Visibility = Visibility.Visible;

            var slide = new DoubleAnimation(260, 0, TimeSpan.FromMilliseconds(450)) { EasingFunction = new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 0.4 } };
            _greetingMove.BeginAnimation(TranslateTransform.XProperty, slide);
            _mascot.Wave();

            EffectSounds.Play(sound);

            _greetingTimer.Stop();
            _greetingTimer.Interval = TimeSpan.FromSeconds(seconds);
            _greetingTimer.Start();
        }

        private void HideGreeting()
        {
            _greetingTimer.Stop();

            var slide = new DoubleAnimation(0, 300, TimeSpan.FromMilliseconds(350)) { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn } };
            slide.Completed += (_, _) => _greeting.Visibility = Visibility.Collapsed;
            _greetingMove.BeginAnimation(TranslateTransform.XProperty, slide);
        }
        #endregion

        #region native
        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_TRANSPARENT = 0x20;
        private const int WS_EX_TOOLWINDOW = 0x80;
        private const int WS_EX_LAYERED = 0x80000;
        private const int WS_EX_NOACTIVATE = 0x8000000;
        private const int WM_HOTKEY = 0x0312;
        private const uint MOD_CONTROL = 0x2, MOD_SHIFT = 0x4, MOD_NOREPEAT = 0x4000;
        private const int VK_LBUTTON = 0x01;
        private const uint SWP_NOACTIVATE = 0x0010;
        private static readonly IntPtr HWND_TOPMOST = new(-1);

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int Left, Top, Right, Bottom; }

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT { public int X, Y; }

        [DllImport("user32.dll")] private static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll")] private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
        [DllImport("user32.dll")] private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
        [DllImport("user32.dll")] private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
        [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] private static extern bool IsIconic(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern bool IsWindow(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern bool GetClientRect(IntPtr hWnd, out RECT rect);
        [DllImport("user32.dll")] private static extern bool ClientToScreen(IntPtr hWnd, ref POINT point);
        [DllImport("user32.dll")] private static extern bool SetWindowPos(IntPtr hWnd, IntPtr after, int x, int y, int cx, int cy, uint flags);
        [DllImport("user32.dll")] private static extern short GetAsyncKeyState(int vKey);
        [DllImport("user32.dll")] private static extern bool GetCursorPos(out POINT point);
        #endregion
    }
}
