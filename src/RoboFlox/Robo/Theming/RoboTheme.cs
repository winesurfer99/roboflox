using System.Windows;
using System.Windows.Media;

using Wpf.Ui.Appearance;

namespace RoboFlox.Robo.Theming
{
    /// <summary>
    /// RoboFlox's single theme. Colours live in UI/Style/RoboDark.xaml,
    /// generated from design/tokens.json.
    /// </summary>
    public static class RoboTheme
    {
        private static Color Get(string key, Color fallback)
            => Application.Current?.TryFindResource(key) is Color c ? c : fallback;

        /// <summary>
        /// Replaces the Windows system accent with RoboFlox pink,
        /// so toggles, sliders, links and selections turn pink across the app.
        /// </summary>
        public static void ApplyAccent()
        {
            Color accent = Get("RoboAccentColor", Color.FromRgb(0xFF, 0x2E, 0x93));
            Color hover = Get("RoboAccentHoverColor", Color.FromRgb(0xFF, 0x5A, 0xAA));
            Color text = Get("RoboAccentTextColor", Color.FromRgb(0xFF, 0x6B, 0xB5));

            Accent.Apply(accent, accent, hover, text);
        }
    }
}
