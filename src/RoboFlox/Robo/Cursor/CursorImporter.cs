using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace RoboFlox.Robo.Cursor
{
    /// <summary>
    /// Converts a user-picked cursor (.png, .cur, .ani) into the texture Roblox uses.
    ///
    /// Roblox draws the texture with the click point at the CENTRE of the image
    /// (measured on the classic textures: 64x64 with the tip at 32,32). The image is therefore
    /// re-centred on a transparent square canvas so that its click point
    /// lands on the centre.
    /// </summary>
    public static class CursorImporter
    {
        /// <summary>Preferred size of the visible cursor, in pixels.</summary>
        private const int TargetSize = 32;

        /// <summary>Largest visible cursor size (bigger images are scaled down).</summary>
        private const int MaxSize = 64;

        public static string StoredPath => Path.Combine(Paths.Base, "Robo", "CustomCursor.png");

        public sealed class ImportException : Exception
        {
            public ImportException(string message) : base(message) { }
        }

        /// <summary>Converts the file and stores it at <see cref="StoredPath"/>. Returns the stored path.</summary>
        public static string Import(string sourcePath)
        {
            byte[] data = File.ReadAllBytes(sourcePath);
            string ext = Path.GetExtension(sourcePath).ToLowerInvariant();

            (BitmapSource image, Point hotspot) = ext switch
            {
                ".png" => FromPng(data),
                ".cur" or ".ico" => FromCur(data),
                ".ani" => FromCur(FirstAniFrame(data)),
                _ => throw new ImportException(RoboTextCursor.UnsupportedFormat)
            };

            byte[] png = Compose(image, hotspot);

            Directory.CreateDirectory(Path.GetDirectoryName(StoredPath)!);
            File.WriteAllBytes(StoredPath, png);
            return StoredPath;
        }

        #region formats

        private static (BitmapSource, Point) FromPng(byte[] data)
        {
            BitmapSource image;
            try
            {
                var decoder = new PngBitmapDecoder(new MemoryStream(data), BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
                image = ToBgra(decoder.Frames[0]);
            }
            catch (Exception)
            {
                throw new ImportException(RoboTextCursor.Unreadable);
            }

            // A PNG has no click point: use the first visible pixel
            // from the top left, which is the tip of an arrow.
            return (image, FirstOpaquePixel(image));
        }

        private static (BitmapSource, Point) FromCur(byte[] data)
        {
            // ICONDIR: reserved(2) type(2) count(2), then 16-byte entries
            if (data.Length < 22 || BitConverter.ToUInt16(data, 0) != 0)
                throw new ImportException(RoboTextCursor.Unreadable);

            ushort type = BitConverter.ToUInt16(data, 2);
            ushort count = BitConverter.ToUInt16(data, 4);
            if ((type != 1 && type != 2) || count == 0 || data.Length < 6 + 16 * count)
                throw new ImportException(RoboTextCursor.Unreadable);

            // pick the entry closest to TargetSize, preferring ones that aren't smaller
            int best = 0, bestScore = int.MaxValue;
            for (int i = 0; i < count; i++)
            {
                int w = data[6 + 16 * i];
                if (w == 0) w = 256;
                int score = w >= TargetSize ? w - TargetSize : (TargetSize - w) * 4;
                if (score < bestScore) { bestScore = score; best = i; }
            }

            int entry = 6 + 16 * best;
            int hotX = type == 2 ? BitConverter.ToUInt16(data, entry + 4) : 0;
            int hotY = type == 2 ? BitConverter.ToUInt16(data, entry + 6) : 0;

            // The Windows decoder reads icons (.ico), not cursors:
            // rewrite the header as an icon holding only the chosen entry.
            byte[] ico = (byte[])data.Clone();
            BitConverter.GetBytes((ushort)1).CopyTo(ico, 2);   // type: icon
            BitConverter.GetBytes((ushort)1).CopyTo(ico, entry + 4); // planes
            BitConverter.GetBytes((ushort)0).CopyTo(ico, entry + 6);  // bits per pixel: read from the DIB
            Buffer.BlockCopy(ico, entry, ico, 6, 16);           // chosen entry goes first
            BitConverter.GetBytes((ushort)1).CopyTo(ico, 4);   // single entry

            BitmapSource image;
            try
            {
                var decoder = new IconBitmapDecoder(new MemoryStream(ico), BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
                image = ToBgra(decoder.Frames[0]);
            }
            catch (Exception)
            {
                throw new ImportException(RoboTextCursor.Unreadable);
            }

            if (type == 1)
                return (image, FirstOpaquePixel(image));

            return (image, new Point(hotX, hotY));
        }

        /// <summary>Extracts the first frame ("icon") from an animated RIFF/ACON cursor.</summary>
        private static byte[] FirstAniFrame(byte[] data)
        {
            static string Tag(byte[] d, int at) => System.Text.Encoding.ASCII.GetString(d, at, 4);

            if (data.Length < 12 || Tag(data, 0) != "RIFF" || Tag(data, 8) != "ACON")
                throw new ImportException(RoboTextCursor.Unreadable);

            int pos = 12;
            while (pos + 8 <= data.Length)
            {
                string id = Tag(data, pos);
                int size = BitConverter.ToInt32(data, pos + 4);

                if (id == "LIST" && Tag(data, pos + 8) == "fram")
                {
                    int inner = pos + 12;
                    while (inner + 8 <= pos + 8 + size)
                    {
                        string innerId = Tag(data, inner);
                        int innerSize = BitConverter.ToInt32(data, inner + 4);
                        if (innerId == "icon")
                            return data.Skip(inner + 8).Take(innerSize).ToArray();
                        inner += 8 + innerSize + (innerSize & 1);
                    }
                }

                pos += 8 + size + (size & 1);
            }

            throw new ImportException(RoboTextCursor.Unreadable);
        }

        #endregion

        #region composition

        private static BitmapSource ToBgra(BitmapSource source)
        {
            var converted = new FormatConvertedBitmap(source, PixelFormats.Bgra32, null, 0);
            converted.Freeze();
            return converted;
        }

        private static Point FirstOpaquePixel(BitmapSource image)
        {
            int w = image.PixelWidth, h = image.PixelHeight, stride = w * 4;
            var pixels = new byte[stride * h];
            image.CopyPixels(pixels, stride, 0);

            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    if (pixels[y * stride + x * 4 + 3] > 128)
                        return new Point(x, y);

            throw new ImportException(RoboTextCursor.Empty);
        }

        /// <summary>Scales if needed and puts the click point at the centre of a square canvas.</summary>
        private static byte[] Compose(BitmapSource image, Point hotspot)
        {
            double scale = 1.0;
            int longest = Math.Max(image.PixelWidth, image.PixelHeight);
            if (longest > MaxSize)
                scale = (double)MaxSize / longest;

            double w = image.PixelWidth * scale, h = image.PixelHeight * scale;
            double hx = hotspot.X * scale, hy = hotspot.Y * scale;

            // the canvas must fit the image in every direction from the centre
            double half = Math.Max(Math.Max(hx, w - hx), Math.Max(hy, h - hy));
            int canvas = Math.Max(64, (int)Math.Ceiling(half) * 2);
            if (canvas % 2 == 1) canvas++;

            var visual = new DrawingVisual();
            using (var dc = visual.RenderOpen())
            {
                RenderOptions.SetBitmapScalingMode(visual, BitmapScalingMode.HighQuality);
                dc.DrawImage(image, new Rect(canvas / 2.0 - hx, canvas / 2.0 - hy, w, h));
            }

            var target = new RenderTargetBitmap(canvas, canvas, 96, 96, PixelFormats.Pbgra32);
            target.Render(visual);

            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(target));
            using var output = new MemoryStream();
            encoder.Save(output);
            return output.ToArray();
        }

        #endregion
    }

    /// <summary>Messages for the custom cursor.</summary>
    internal static class RoboTextCursor
    {
        private static bool It => Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName == "it";

        public static string UnsupportedFormat => It ? "Formato non supportato: usa un file .png, .cur o .ani." : "Unsupported format: use a .png, .cur or .ani file.";
        public static string Unreadable => It ? "Il file non sembra un cursore o un'immagine valida." : "That file doesn't look like a valid cursor or image.";
        public static string Empty => It ? "L'immagine è completamente trasparente." : "The image is fully transparent.";
    }
}
