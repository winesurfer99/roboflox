using Microsoft.Win32;

namespace RoboFlox.Extensions
{
    public static class ThemeEx
    {
        public static Theme GetFinal(this Theme dialogTheme)
        {
            // RoboFlox has a single theme: black and pink.
            return Theme.Dark;
        }
    }
}
