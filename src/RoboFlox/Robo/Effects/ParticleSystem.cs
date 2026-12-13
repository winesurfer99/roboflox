using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;

namespace RoboFlox.Robo.Effects
{
    /// <summary>
    /// A small particle engine drawing on a Canvas: click bursts, confetti, icon rain and pop-up text.
    /// Runs only while something is on screen.
    /// </summary>
    public class ParticleSystem
    {
        private const int MaxParticles = 450;

        private class Particle
        {
            public FrameworkElement Element = null!;
            public MatrixTransform Transform = new();
            public double X, Y, VX, VY, Gravity, Drag = 1;
            public double Rotation, Spin, Scale = 1, ScaleTo = 1;
            public double Age, Life, Delay, FadeFrom = 0.6;
            public double Flip, SwayAmount, SwaySpeed, SwayPhase;
            public double Width, Height;
            public bool Started;
        }

        private readonly Canvas _canvas;
        private readonly List<Particle> _particles = new();
        private readonly Random _rng = new();
        private readonly Stopwatch _clock = new();
        private TimeSpan _last;
        private bool _running;

        public ParticleSystem(Canvas canvas)
        {
            _canvas = canvas;
        }

        public bool IsBusy => _particles.Count > 0;

        private double R(double min, double max) => min + _rng.NextDouble() * (max - min);
        private T Pick<T>(IList<T> list) => list[_rng.Next(list.Count)];

        /// <summary>A little pop of pictures and sparks where the player clicked.</summary>
        public void ClickBurst(Point at, IconKind[] icons, Color[] colors, double strength = 1)
        {
            int count = (int)(7 * strength);
            for (int i = 0; i < count; i++)
            {
                double angle = R(0, Math.PI * 2), speed = R(120, 260) * strength;
                Add(MakeIcon(Pick(icons), R(14, 22) * (strength > 1 ? 1.3 : 1)), at, new Particle
                {
                    VX = Math.Cos(angle) * speed, VY = Math.Sin(angle) * speed - 60,
                    Gravity = 380, Drag = 0.9, Spin = R(-240, 240), Life = R(0.55, 0.85),
                    Scale = 0.4, ScaleTo = 1.1
                });
            }

            for (int i = 0; i < count; i++)
            {
                double angle = R(0, Math.PI * 2), speed = R(60, 200) * strength;
                Add(MakeDot(Pick(colors), R(3, 6)), at, new Particle
                {
                    VX = Math.Cos(angle) * speed, VY = Math.Sin(angle) * speed,
                    Gravity = 120, Drag = 0.85, Life = R(0.35, 0.6)
                });
            }

            // a quick expanding ring
            var ring = new Ellipse { Width = 40, Height = 40, Stroke = new SolidColorBrush(colors[0]), StrokeThickness = 2.5 };
            Add(ring, at, new Particle { Life = 0.35, Scale = 0.3, ScaleTo = 1.6 * strength, FadeFrom = 0 });
        }

        /// <summary>Confetti pouring down from the top edge.</summary>
        public void Confetti(double width, Color[] colors, int count = 140)
        {
            for (int i = 0; i < count; i++)
            {
                var piece = new Rectangle
                {
                    Width = R(7, 11),
                    Height = R(12, 18),
                    RadiusX = 1.5,
                    RadiusY = 1.5,
                    Fill = new SolidColorBrush(Pick(colors))
                };

                Add(piece, new Point(R(0, width), R(-60, -10)), new Particle
                {
                    VX = R(-70, 70), VY = R(140, 320), Gravity = 90, Drag = 0.98,
                    Rotation = R(0, 360), Spin = R(-260, 260), Flip = R(4, 11),
                    SwayAmount = R(20, 60), SwaySpeed = R(2, 4), SwayPhase = R(0, 6),
                    Life = R(3.2, 4.6), Delay = R(0, 0.9), FadeFrom = 0.8
                });
            }

            // a burst from both bottom corners too, for a party feel
            foreach (double side in new[] { 0.0, width })
            {
                for (int i = 0; i < 35; i++)
                {
                    var piece = new Rectangle { Width = R(7, 10), Height = R(11, 16), RadiusX = 1.5, RadiusY = 1.5, Fill = new SolidColorBrush(Pick(colors)) };
                    double dir = side == 0 ? 1 : -1;
                    Add(piece, new Point(side, _canvas.ActualHeight + 10), new Particle
                    {
                        VX = dir * R(220, 520), VY = -R(520, 900), Gravity = 650, Drag = 0.97,
                        Rotation = R(0, 360), Spin = R(-300, 300), Flip = R(5, 12),
                        Life = R(2.2, 3.2), Delay = R(0, 0.25), FadeFrom = 0.75
                    });
                }
            }
        }

        /// <summary>Big pictures falling from the sky.</summary>
        public void Rain(double width, IconKind[] icons, int count = 55, double speed = 1)
        {
            for (int i = 0; i < count; i++)
            {
                double size = R(30, 60);
                Add(MakeIcon(Pick(icons), size), new Point(R(0, width), -size), new Particle
                {
                    VX = R(-30, 30) * speed, VY = R(180, 340) * speed, Gravity = 160 * speed * speed,
                    Spin = R(-90, 90), Rotation = R(-20, 20),
                    SwayAmount = R(10, 40), SwaySpeed = R(1.5, 3), SwayPhase = R(0, 6),
                    Life = R(3.5, 5) / speed, Delay = R(0, 1.8), FadeFrom = 0.85
                });
            }
        }

        /// <summary>A word that pops up and floats away (for combos and greetings).</summary>
        public void PopText(Point at, string text, Color color, double size = 34)
        {
            var label = new TextBlock
            {
                Text = text,
                FontSize = size,
                FontWeight = FontWeights.Black,
                FontFamily = new System.Windows.Media.FontFamily("Segoe UI Black, Segoe UI"),
                Foreground = new SolidColorBrush(color),
                Effect = new DropShadowEffect { Color = Colors.Black, BlurRadius = 6, ShadowDepth = 2, Opacity = 0.8 }
            };

            Add(label, at, new Particle { VY = -70, Drag = 0.92, Life = 1.7, Scale = 0.4, ScaleTo = 1.15, FadeFrom = 0.7, Rotation = R(-8, 8) });
        }

        public void Clear()
        {
            foreach (var p in _particles)
                _canvas.Children.Remove(p.Element);

            _particles.Clear();
            Stop();
        }

        private FrameworkElement MakeIcon(IconKind kind, double size) => new Image
        {
            Source = EffectIcons.Get(kind),
            Width = size,
            Height = size
        };

        private FrameworkElement MakeDot(Color color, double size) => new Ellipse
        {
            Width = size,
            Height = size,
            Fill = new SolidColorBrush(color)
        };

        private void Add(FrameworkElement element, Point at, Particle p)
        {
            if (_particles.Count >= MaxParticles)
                return;

            element.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            p.Width = double.IsNaN(element.Width) ? element.DesiredSize.Width : element.Width;
            p.Height = double.IsNaN(element.Height) ? element.DesiredSize.Height : element.Height;

            p.Element = element;
            p.X = at.X;
            p.Y = at.Y;
            element.IsHitTestVisible = false;
            element.RenderTransform = p.Transform;
            element.Visibility = p.Delay > 0 ? Visibility.Hidden : Visibility.Visible;
            Canvas.SetLeft(element, 0);
            Canvas.SetTop(element, 0);

            _canvas.Children.Add(element);
            _particles.Add(p);
            Apply(p);
            Start();
        }

        private void Start()
        {
            if (_running)
                return;

            _running = true;
            _clock.Restart();
            _last = TimeSpan.Zero;
            CompositionTarget.Rendering += OnFrame;
        }

        private void Stop()
        {
            if (!_running)
                return;

            _running = false;
            CompositionTarget.Rendering -= OnFrame;
        }

        private void OnFrame(object? sender, EventArgs e)
        {
            var now = _clock.Elapsed;
            double dt = Math.Min(0.05, (now - _last).TotalSeconds);
            _last = now;

            if (dt <= 0)
                return;

            for (int i = _particles.Count - 1; i >= 0; i--)
            {
                var p = _particles[i];

                if (p.Delay > 0)
                {
                    p.Delay -= dt;
                    if (p.Delay > 0)
                        continue;
                    p.Element.Visibility = Visibility.Visible;
                }

                p.Age += dt;

                if (p.Age >= p.Life)
                {
                    _canvas.Children.Remove(p.Element);
                    _particles.RemoveAt(i);
                    continue;
                }

                double drag = Math.Pow(p.Drag, dt * 60);
                p.VX *= drag;
                p.VY = p.VY * drag + p.Gravity * dt;
                p.X += p.VX * dt;
                p.Y += p.VY * dt;
                p.Rotation += p.Spin * dt;

                Apply(p);
            }

            if (_particles.Count == 0)
                Stop();
        }

        private void Apply(Particle p)
        {
            double t = p.Life > 0 ? p.Age / p.Life : 0;
            double scale = p.Scale + (p.ScaleTo - p.Scale) * Math.Min(1, t * 3);
            double flip = p.Flip > 0 ? Math.Cos(p.Age * p.Flip) : 1;
            double sway = p.SwayAmount > 0 ? Math.Sin(p.Age * p.SwaySpeed + p.SwayPhase) * p.SwayAmount : 0;

            var m = Matrix.Identity;
            m.Translate(-p.Width / 2, -p.Height / 2);
            m.Scale(scale * flip, scale);
            m.Rotate(p.Rotation);
            m.Translate(p.X + sway, p.Y);
            p.Transform.Matrix = m;

            p.Element.Opacity = t <= p.FadeFrom ? 1 : Math.Max(0, 1 - (t - p.FadeFrom) / (1 - p.FadeFrom));
        }
    }
}
