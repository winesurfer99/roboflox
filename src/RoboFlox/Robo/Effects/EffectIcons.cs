using System.Windows;
using System.Windows.Media;

namespace RoboFlox.Robo.Effects
{
    public enum IconKind
    {
        Heart,
        Star,
        Sparkle,
        Robot,
        Gem,
        Coin,
        Snowflake,
        Pumpkin,
        Ghost,
        Flower,
        Sun,
        Balloon
    }

    /// <summary>
    /// Small colourful pictures drawn as vectors (24×24 box), used by the particle effects.
    /// WPF can't show Windows' colour emoji, so RoboFlox draws its own.
    /// </summary>
    public static class EffectIcons
    {
        private static readonly Dictionary<(IconKind, Color), DrawingImage> Cache = new();

        public static Color Pink = Color.FromRgb(0xFF, 0x2E, 0x93);

        public static Color DefaultColor(IconKind kind) => kind switch
        {
            IconKind.Heart => Color.FromRgb(0xFF, 0x3D, 0x7F),
            IconKind.Star => Color.FromRgb(0xFF, 0xD2, 0x3F),
            IconKind.Sparkle => Color.FromRgb(0xFF, 0x7A, 0xC0),
            IconKind.Robot => Pink,
            IconKind.Gem => Color.FromRgb(0x4F, 0xD8, 0xFF),
            IconKind.Coin => Color.FromRgb(0xFF, 0xC4, 0x2E),
            IconKind.Snowflake => Color.FromRgb(0xE8, 0xF6, 0xFF),
            IconKind.Pumpkin => Color.FromRgb(0xFF, 0x8A, 0x1F),
            IconKind.Ghost => Color.FromRgb(0xF4, 0xF4, 0xF7),
            IconKind.Flower => Color.FromRgb(0xFF, 0x9C, 0xD0),
            IconKind.Sun => Color.FromRgb(0xFF, 0xC8, 0x2E),
            IconKind.Balloon => Color.FromRgb(0x9B, 0x6B, 0xFF),
            _ => Pink
        };

        public static DrawingImage Get(IconKind kind) => Get(kind, DefaultColor(kind));

        public static DrawingImage Get(IconKind kind, Color color)
        {
            if (Cache.TryGetValue((kind, color), out var cached))
                return cached;

            var group = new DrawingGroup();
            Build(group, kind, color);

            // keep a fixed 24x24 box so every icon scales the same way
            group.Children.Insert(0, new GeometryDrawing(Brushes.Transparent, null, new RectangleGeometry(new Rect(0, 0, 24, 24))));

            var image = new DrawingImage(group);
            image.Freeze();
            Cache[(kind, color)] = image;
            return image;
        }

        private static Brush B(Color c) { var b = new SolidColorBrush(c); b.Freeze(); return b; }
        private static Brush B(byte r, byte g, byte b) => B(Color.FromRgb(r, g, b));
        private static Pen P(Color c, double w) { var p = new Pen(B(c), w) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round }; p.Freeze(); return p; }

        private static Color Lighter(Color c, double amount) => Color.FromRgb(
            (byte)(c.R + (255 - c.R) * amount), (byte)(c.G + (255 - c.G) * amount), (byte)(c.B + (255 - c.B) * amount));

        private static Color Darker(Color c, double amount) => Color.FromRgb(
            (byte)(c.R * (1 - amount)), (byte)(c.G * (1 - amount)), (byte)(c.B * (1 - amount)));

        private static void Add(DrawingGroup g, Brush? fill, Pen? pen, string data) =>
            g.Children.Add(new GeometryDrawing(fill, pen, Geometry.Parse(data)));

        private static void Add(DrawingGroup g, Brush? fill, Pen? pen, Geometry geometry) =>
            g.Children.Add(new GeometryDrawing(fill, pen, geometry));

        private static Geometry StarGeometry(double cx, double cy, double outer, double inner, int points)
        {
            var figure = new PathFigure { IsClosed = true, IsFilled = true };
            for (int i = 0; i < points * 2; i++)
            {
                double r = i % 2 == 0 ? outer : inner;
                double a = Math.PI * i / points - Math.PI / 2;
                var p = new Point(cx + r * Math.Cos(a), cy + r * Math.Sin(a));
                if (i == 0) figure.StartPoint = p; else figure.Segments.Add(new LineSegment(p, true));
            }
            return new PathGeometry(new[] { figure });
        }

        private static void Build(DrawingGroup g, IconKind kind, Color c)
        {
            var dark = Color.FromRgb(0x14, 0x10, 0x18);

            switch (kind)
            {
                case IconKind.Heart:
                    Add(g, B(c), P(Darker(c, 0.25), 1), "M12,21 C12,21 3,14.6 3,8.6 A4.6,4.6 0 0 1 12,6.6 A4.6,4.6 0 0 1 21,8.6 C21,14.6 12,21 12,21 Z");
                    Add(g, B(Lighter(c, 0.6)), null, "M6.2,7.4 A2.2,2.2 0 0 1 9,6.2 L8.4,7.6 A1.2,1.2 0 0 0 7,8.4 Z");
                    break;

                case IconKind.Star:
                    Add(g, B(c), P(Darker(c, 0.3), 1), StarGeometry(12, 12.6, 10.5, 4.6, 5));
                    Add(g, B(dark), null, new EllipseGeometry(new Point(10, 12), 0.9, 1.3));
                    Add(g, B(dark), null, new EllipseGeometry(new Point(14, 12), 0.9, 1.3));
                    break;

                case IconKind.Sparkle:
                    Add(g, B(c), null, "M12,1 Q13.2,10.8 23,12 Q13.2,13.2 12,23 Q10.8,13.2 1,12 Q10.8,10.8 12,1 Z");
                    Add(g, B(Lighter(c, 0.7)), null, "M12,6 Q12.5,11.5 18,12 Q12.5,12.5 12,18 Q11.5,12.5 6,12 Q11.5,11.5 12,6 Z");
                    break;

                case IconKind.Robot:
                    Add(g, null, P(c, 1.6), "M12,2.5 V5.5");
                    Add(g, B(c), null, new EllipseGeometry(new Point(12, 2.4), 1.7, 1.7));
                    Add(g, B(c), null, new RectangleGeometry(new Rect(3, 5.5, 18, 15), 5, 5));
                    Add(g, B(dark), null, new RectangleGeometry(new Rect(5.5, 9, 13, 7.5), 3.7, 3.7));
                    Add(g, B(Color.FromRgb(0x7D, 0xF9, 0xFF)), null, new EllipseGeometry(new Point(9.4, 12.7), 1.8, 1.8));
                    Add(g, B(Color.FromRgb(0x7D, 0xF9, 0xFF)), null, new EllipseGeometry(new Point(14.6, 12.7), 1.8, 1.8));
                    break;

                case IconKind.Gem:
                    Add(g, B(c), P(Darker(c, 0.3), 1), "M6,3.5 H18 L22,9 L12,21.5 L2,9 Z");
                    Add(g, B(Lighter(c, 0.55)), null, "M6,3.5 H18 L15.5,9 H8.5 Z");
                    Add(g, null, P(Darker(c, 0.2), 0.8), "M2,9 H22 M8.5,9 L12,21.5 L15.5,9");
                    break;

                case IconKind.Coin:
                    Add(g, B(Darker(c, 0.15)), null, new EllipseGeometry(new Point(12, 12.6), 10, 10));
                    Add(g, B(c), null, new EllipseGeometry(new Point(12, 12), 10, 10));
                    Add(g, null, P(Darker(c, 0.25), 1.2), new EllipseGeometry(new Point(12, 12), 6.8, 6.8));
                    Add(g, B(Darker(c, 0.25)), null, StarGeometry(12, 12.3, 4.4, 1.9, 5));
                    break;

                case IconKind.Snowflake:
                    for (int i = 0; i < 6; i++)
                    {
                        double a = Math.PI / 3 * i - Math.PI / 2;
                        var tip = new Point(12 + Math.Cos(a) * 10, 12 + Math.Sin(a) * 10);
                        Add(g, null, P(c, 1.8), new LineGeometry(new Point(12, 12), tip));

                        // a small "v" on each arm, pointing outwards
                        var knot = new Point(12 + Math.Cos(a) * 6, 12 + Math.Sin(a) * 6);
                        foreach (double turn in new[] { -0.7, 0.7 })
                            Add(g, null, P(c, 1.4), new LineGeometry(knot, new Point(knot.X + Math.Cos(a + turn) * 3.4, knot.Y + Math.Sin(a + turn) * 3.4)));
                    }
                    Add(g, B(c), null, new EllipseGeometry(new Point(12, 12), 1.8, 1.8));
                    break;

                case IconKind.Pumpkin:
                    Add(g, B(Darker(c, 0.18)), null, new EllipseGeometry(new Point(7.5, 13.5), 5.5, 7.5));
                    Add(g, B(Darker(c, 0.18)), null, new EllipseGeometry(new Point(16.5, 13.5), 5.5, 7.5));
                    Add(g, B(c), null, new EllipseGeometry(new Point(12, 13.5), 6, 8));
                    Add(g, B(Color.FromRgb(0x3E, 0xA3, 0x4B)), null, "M11,6 Q11.4,3 13.8,2.2 L14.4,3.4 Q12.6,4.2 12.8,6 Z");
                    Add(g, B(dark), null, "M8,11 L10.4,11 L9.2,13 Z M13.6,11 L16,11 L14.8,13 Z");
                    Add(g, B(dark), null, "M7.6,15.4 Q12,19.4 16.4,15.4 L14.8,16 L13.6,15.2 L12,16.4 L10.4,15.2 L9.2,16 Z");
                    break;

                case IconKind.Ghost:
                    Add(g, B(c), P(Color.FromRgb(0xC9, 0xC4, 0xD6), 0.8), "M4,21 V10 A8,8 0 0 1 20,10 V21 L17.3,19 L14.7,21 L12,19 L9.3,21 L6.7,19 Z");
                    Add(g, B(dark), null, new EllipseGeometry(new Point(9.3, 11), 1.5, 2));
                    Add(g, B(dark), null, new EllipseGeometry(new Point(14.7, 11), 1.5, 2));
                    Add(g, B(Color.FromRgb(0xFF, 0x9C, 0xC8)), null, new EllipseGeometry(new Point(12, 15), 1.4, 1));
                    break;

                case IconKind.Flower:
                    for (int i = 0; i < 5; i++)
                    {
                        double a = Math.PI * 2 * i / 5 - Math.PI / 2;
                        Add(g, B(c), null, new EllipseGeometry(new Point(12 + Math.Cos(a) * 5.6, 12 + Math.Sin(a) * 5.6), 4.6, 4.6));
                    }
                    Add(g, B(Color.FromRgb(0xFF, 0xD2, 0x3F)), null, new EllipseGeometry(new Point(12, 12), 3.6, 3.6));
                    break;

                case IconKind.Sun:
                    for (int i = 0; i < 8; i++)
                    {
                        double a = Math.PI * 2 * i / 8;
                        Add(g, null, P(c, 2), new LineGeometry(new Point(12 + Math.Cos(a) * 8, 12 + Math.Sin(a) * 8), new Point(12 + Math.Cos(a) * 11, 12 + Math.Sin(a) * 11)));
                    }
                    Add(g, B(c), null, new EllipseGeometry(new Point(12, 12), 6.2, 6.2));
                    Add(g, B(Color.FromRgb(0xFF, 0x8A, 0x1F)), null, "M9,13.6 Q12,16 15,13.6");
                    break;

                case IconKind.Balloon:
                    Add(g, null, P(Color.FromRgb(0xC9, 0xC4, 0xD6), 0.8), "M12,17.6 Q10.6,20 12.6,23");
                    Add(g, B(c), null, "M12,17.6 C5.5,17 5,10.4 5.6,8 A6.5,6.6 0 0 1 18.4,8 C19,10.4 18.5,17 12,17.6 Z");
                    Add(g, B(Darker(c, 0.2)), null, "M10.8,17.4 L13.2,17.4 L12.6,18.8 L11.4,18.8 Z");
                    Add(g, B(Lighter(c, 0.55)), null, new EllipseGeometry(new Point(9.4, 7.6), 1.4, 2.2));
                    break;
            }
        }
    }
}
