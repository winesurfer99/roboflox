using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

using RoboFlox.Robo.Effects;
using RoboFlox.UI.ViewModels.Settings;

namespace RoboFlox.UI.Elements.Settings.Pages
{
    /// <summary>
    /// In-game effect options, with a small box where every effect can be tried without opening Roblox.
    /// </summary>
    public partial class EffectsPage
    {
        private readonly ParticleSystem _particles;
        private DateTime _lastClick = DateTime.MinValue;
        private int _combo;

        public EffectsPage()
        {
            DataContext = new EffectsViewModel();
            InitializeComponent();

            _particles = new ParticleSystem(PreviewCanvas);
            Unloaded += (_, _) => _particles.Clear();
        }

        private static Models.Persistable.Settings S => App.Settings.Prop;

        private void PreviewBox_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource is DependencyObject source && FindParent<Button>(source) is not null)
                return;

            var at = e.GetPosition(PreviewCanvas);
            var now = DateTime.Now;
            _combo = (now - _lastClick).TotalMilliseconds < 380 ? _combo + 1 : 1;
            _lastClick = now;

            if (S.EffectClickCombo && _combo >= 10 && _combo % 10 == 0)
            {
                ComboAt(at, _combo);
                return;
            }

            _particles.ClickBurst(at, Season.ClickIcons(S.EffectClickStyle), Season.Current.Colors);

            if (S.EffectClickSound)
                EffectSounds.Play(EffectSound.Pop);
        }

        private void ComboAt(Point at, int count)
        {
            _particles.ClickBurst(at, Season.ClickIcons(S.EffectClickStyle), Season.Current.Colors, 2.4);
            _particles.PopText(new Point(at.X, at.Y - 30), Robo.Localization.RoboText.EffectCombo(count), Season.Current.Colors[0], 28);
            EffectSounds.Play(EffectSound.Combo);
        }

        private void Combo_Click(object sender, RoutedEventArgs e) =>
            ComboAt(new Point(PreviewCanvas.ActualWidth / 2, PreviewCanvas.ActualHeight / 2), 10);

        private void Rain_Click(object sender, RoutedEventArgs e)
        {
            _particles.Rain(PreviewCanvas.ActualWidth, Season.RainIcons(S.EffectRainSet), 26, 0.4);
            EffectSounds.Play(EffectSound.Rain);
        }

        private void Confetti_Click(object sender, RoutedEventArgs e)
        {
            _particles.Confetti(PreviewCanvas.ActualWidth, Season.Current.Colors, 70);
            EffectSounds.Play(EffectSound.Join);
        }

        private void Season_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
                _particles.Rain(PreviewCanvas.ActualWidth, Season.Current.Icons, 16, 0.4);
        }

        private static T? FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            for (var node = child; node is not null; node = System.Windows.Media.VisualTreeHelper.GetParent(node))
            {
                if (node is T match)
                    return match;
            }

            return null;
        }
    }
}
