using System.Drawing;
using System.IO;
using System.Windows.Media.Imaging;
using System.Windows.Media;

namespace RoboFlox.Extensions
{
    public static class IconEx
    {
        public static Icon GetSized(this Icon icon, int width, int height) => new(icon, new Size(width, height));

        /// <summary>
        /// Decodes every frame of the icon and returns the largest,
        /// so the image stays sharp when scaled up.
        /// </summary>
        private static BitmapSource LargestFrame(Stream stream)
        {
            var decoder = new IconBitmapDecoder(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
            BitmapFrame best = decoder.Frames[0];

            foreach (var frame in decoder.Frames)
            {
                if (frame.PixelWidth > best.PixelWidth)
                    best = frame;
            }

            best.Freeze();
            return best;
        }

        public static ImageSource GetImageSource(this Icon icon, bool handleException = true)
        {
            using MemoryStream stream = new();
            icon.Save(stream);
            stream.Seek(0, SeekOrigin.Begin);

            if (!handleException)
                return LargestFrame(stream);

            try
            {
                return LargestFrame(stream);
            }
            catch (Exception ex)
            {
                App.Logger.WriteException("IconEx::GetImageSource", ex);
                Frontend.ShowMessageBox(string.Format(Strings.Dialog_IconLoadFailed, ex.Message));
                return BootstrapperIcon.IconRoboFlox.GetIcon().GetImageSource(false);
            }
        }
    }
}
