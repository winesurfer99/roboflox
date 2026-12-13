using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Shell;

using RoboFlox.UI;
using RoboFlox.UI.Elements.Bootstrapper.Base;
using RoboFlox.UI.ViewModels.Bootstrapper;

namespace RoboFlox.Robo.Bootstrapper
{
    /// <summary>
    /// RoboFlox default launch dialog: animated pink aurora, logo, mascot and particles.
    /// In December the particles turn into snow.
    /// </summary>
    public partial class RoboAnimatedDialog : Window, IBootstrapperDialog
    {
        private readonly BootstrapperDialogViewModel _viewModel;
        private bool _isClosing;

        public RoboFlox.Bootstrapper? Bootstrapper { get; set; }

        public RoboAnimatedDialog()
        {
            InitializeComponent();

            _viewModel = new BootstrapperDialogViewModel(this);
            DataContext = _viewModel;
            Title = App.Settings.Prop.BootstrapperTitle;
            Icon = App.Settings.Prop.BootstrapperIcon.GetIcon().GetImageSource();

            Loaded += (_, _) => StartAnimations();
        }

        private static bool AnimationsAllowed => SystemParameters.ClientAreaAnimation;

        private void StartAnimations()
        {
            if (!AnimationsAllowed)
                return;

            ((Storyboard)Resources["Ambient"]).Begin(this, true);
            ((Storyboard)Resources["Mascot"]).Begin(this, true);
            SpawnParticles(DateTime.Now.Month == 12);
        }

        private void SpawnParticles(bool snow)
        {
            var rng = new Random();
            int count = snow ? 36 : 18;

            for (int i = 0; i < count; i++)
            {
                double size = snow ? rng.Next(3, 7) : rng.Next(3, 6);
                var dot = new Ellipse
                {
                    Width = size,
                    Height = size,
                    Fill = snow ? Brushes.White : (Brush)FindResource("RoboAccentHoverBrush"),
                    Opacity = snow ? 0.75 : 0.45
                };

                double x = rng.NextDouble() * Width;
                Canvas.SetLeft(dot, x);
                ParticleCanvas.Children.Add(dot);

                var move = new TranslateTransform();
                dot.RenderTransform = move;

                var duration = TimeSpan.FromSeconds(snow ? 5 + rng.NextDouble() * 4 : 7 + rng.NextDouble() * 5);
                var begin = TimeSpan.FromSeconds(-rng.NextDouble() * duration.TotalSeconds);

                // snow falls from the top; otherwise sparks rise from the bottom
                var fall = snow
                    ? new DoubleAnimation(-10, Height + 10, duration)
                    : new DoubleAnimation(Height + 10, -10, duration);
                fall.RepeatBehavior = RepeatBehavior.Forever;
                fall.BeginTime = begin;

                var drift = new DoubleAnimation(0, rng.Next(-24, 24), TimeSpan.FromSeconds(2 + rng.NextDouble() * 2))
                {
                    AutoReverse = true,
                    RepeatBehavior = RepeatBehavior.Forever,
                    EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
                };

                move.BeginAnimation(TranslateTransform.YProperty, fall);
                move.BeginAnimation(TranslateTransform.XProperty, drift);
            }
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                DragMove();
        }

        private void Window_Closing(object? sender, CancelEventArgs e)
        {
            if (!_isClosing)
                Bootstrapper?.Cancel();
        }

        #region IBootstrapperDialog
        private void Notify(string name) => _viewModel.OnPropertyChanged(name);

        public string Message
        {
            get => _viewModel.Message;
            set { _viewModel.Message = value; Notify(nameof(_viewModel.Message)); }
        }

        public ProgressBarStyle ProgressStyle
        {
            get => _viewModel.ProgressIndeterminate ? ProgressBarStyle.Marquee : ProgressBarStyle.Continuous;
            set { _viewModel.ProgressIndeterminate = value == ProgressBarStyle.Marquee; Notify(nameof(_viewModel.ProgressIndeterminate)); }
        }

        public int ProgressMaximum
        {
            get => _viewModel.ProgressMaximum;
            set { _viewModel.ProgressMaximum = value; Notify(nameof(_viewModel.ProgressMaximum)); }
        }

        public int ProgressValue
        {
            get => _viewModel.ProgressValue;
            set { _viewModel.ProgressValue = value; Notify(nameof(_viewModel.ProgressValue)); }
        }

        public TaskbarItemProgressState TaskbarProgressState
        {
            get => _viewModel.TaskbarProgressState;
            set { _viewModel.TaskbarProgressState = value; Notify(nameof(_viewModel.TaskbarProgressState)); }
        }

        public double TaskbarProgressValue
        {
            get => _viewModel.TaskbarProgressValue;
            set { _viewModel.TaskbarProgressValue = value; Notify(nameof(_viewModel.TaskbarProgressValue)); }
        }

        public bool CancelEnabled
        {
            get => _viewModel.CancelEnabled;
            set
            {
                _viewModel.CancelEnabled = value;
                Notify(nameof(_viewModel.CancelButtonVisibility));
                Notify(nameof(_viewModel.CancelEnabled));
            }
        }

        public void ShowBootstrapper() => ShowDialog();

        public void CloseBootstrapper()
        {
            _isClosing = true;
            Dispatcher.BeginInvoke(Close);
        }

        public void ShowSuccess(string message, Action? callback = null) => BaseFunctions.ShowSuccess(message, callback);
        #endregion
    }
}
