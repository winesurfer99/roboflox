using System.Windows.Media;

namespace RoboFlox.Robo.Effects
{
    /// <summary>
    /// The look of the current season: colours, falling or rising particles, and the pictures used by the effects.
    /// </summary>
    public class SeasonLook
    {
        public SeasonalTheme Theme { get; init; }

        /// <summary>Colours for confetti and sparks.</summary>
        public Color[] Colors { get; init; } = Array.Empty<Color>();

        /// <summary>Pictures that fall in the rain and pop on clicks when the "seasonal" style is chosen.</summary>
        public IconKind[] Icons { get; init; } = Array.Empty<IconKind>();

        /// <summary>Picture drifting on the launch screen (null = small dots).</summary>
        public IconKind? LaunchIcon { get; init; }

        /// <summary>True when launch-screen particles fall from the top (snow, petals), false when they rise.</summary>
        public bool Falls { get; init; }
    }

    public static class Season
    {
        private static readonly Color Pink = Color.FromRgb(0xFF, 0x2E, 0x93);
        private static readonly Color HotPink = Color.FromRgb(0xFF, 0x7A, 0xC0);
        private static readonly Color Plum = Color.FromRgb(0xB0, 0x10, 0x5F);
        private static readonly Color White = Color.FromRgb(0xF4, 0xF4, 0xF7);

        public static SeasonalTheme Detect(DateTime date)
        {
            int m = date.Month, d = date.Day;

            if (m == 12 || (m == 1 && d <= 6))
                return SeasonalTheme.Winter;
            if ((m == 10 && d >= 15) || (m == 11 && d <= 2))
                return SeasonalTheme.Halloween;
            if (m == 2 && d >= 7 && d <= 15)
                return SeasonalTheme.Valentine;
            if ((m == 3 && d >= 20) || m == 4)
                return SeasonalTheme.Spring;
            if (m == 7 || m == 8)
                return SeasonalTheme.Summer;

            return SeasonalTheme.Off;
        }

        /// <summary>The look picked in the settings (Auto follows the calendar).</summary>
        public static SeasonLook Current => For(App.Settings.Prop.SeasonalTheme == SeasonalTheme.Auto
            ? Detect(DateTime.Now)
            : App.Settings.Prop.SeasonalTheme);

        public static SeasonLook For(SeasonalTheme theme) => theme switch
        {
            SeasonalTheme.Winter => new SeasonLook
            {
                Theme = theme,
                Colors = new[] { White, Color.FromRgb(0x9F, 0xE2, 0xFF), Pink, Color.FromRgb(0x3E, 0xC7, 0x6B), Color.FromRgb(0xFF, 0xD2, 0x3F) },
                Icons = new[] { IconKind.Snowflake, IconKind.Star, IconKind.Gem, IconKind.Heart },
                LaunchIcon = IconKind.Snowflake,
                Falls = true
            },
            SeasonalTheme.Halloween => new SeasonLook
            {
                Theme = theme,
                Colors = new[] { Color.FromRgb(0xFF, 0x8A, 0x1F), Color.FromRgb(0x9B, 0x6B, 0xFF), Color.FromRgb(0x7D, 0xF9, 0x8C), Pink },
                Icons = new[] { IconKind.Pumpkin, IconKind.Ghost, IconKind.Star },
                LaunchIcon = IconKind.Ghost,
                Falls = false
            },
            SeasonalTheme.Valentine => new SeasonLook
            {
                Theme = theme,
                Colors = new[] { Pink, HotPink, Color.FromRgb(0xFF, 0x3D, 0x5A), White },
                Icons = new[] { IconKind.Heart, IconKind.Sparkle, IconKind.Balloon },
                LaunchIcon = IconKind.Heart,
                Falls = false
            },
            SeasonalTheme.Spring => new SeasonLook
            {
                Theme = theme,
                Colors = new[] { HotPink, Color.FromRgb(0x8D, 0xE0, 0x6A), Color.FromRgb(0xFF, 0xD2, 0x3F), Color.FromRgb(0x9F, 0xE2, 0xFF) },
                Icons = new[] { IconKind.Flower, IconKind.Sparkle, IconKind.Balloon },
                LaunchIcon = IconKind.Flower,
                Falls = true
            },
            SeasonalTheme.Summer => new SeasonLook
            {
                Theme = theme,
                Colors = new[] { Color.FromRgb(0xFF, 0xC8, 0x2E), Color.FromRgb(0x4F, 0xD8, 0xFF), Pink, Color.FromRgb(0x3E, 0xC7, 0x6B) },
                Icons = new[] { IconKind.Sun, IconKind.Star, IconKind.Gem, IconKind.Coin },
                LaunchIcon = IconKind.Sun,
                Falls = false
            },
            _ => new SeasonLook
            {
                Theme = SeasonalTheme.Off,
                Colors = new[] { Pink, HotPink, Plum, White, Color.FromRgb(0xFF, 0xD2, 0x3F) },
                Icons = new[] { IconKind.Sparkle, IconKind.Heart, IconKind.Star, IconKind.Robot },
                LaunchIcon = null,
                Falls = false
            }
        };

        public static IconKind[] RainIcons(EmojiRainSet set) => set switch
        {
            EmojiRainSet.Party => new[] { IconKind.Balloon, IconKind.Star, IconKind.Sparkle, IconKind.Heart },
            EmojiRainSet.Love => new[] { IconKind.Heart, IconKind.Sparkle },
            EmojiRainSet.Treasure => new[] { IconKind.Coin, IconKind.Gem, IconKind.Star },
            EmojiRainSet.Robots => new[] { IconKind.Robot, IconKind.Sparkle },
            _ => Current.Icons
        };

        public static IconKind[] ClickIcons(ClickEffectStyle style) => style switch
        {
            ClickEffectStyle.Hearts => new[] { IconKind.Heart },
            ClickEffectStyle.Stars => new[] { IconKind.Star, IconKind.Sparkle },
            ClickEffectStyle.Robots => new[] { IconKind.Robot },
            ClickEffectStyle.Seasonal => Current.Icons,
            _ => new[] { IconKind.Sparkle }
        };
    }
}
