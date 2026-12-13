using System.Windows.Media;

namespace RoboFlox.Robo.Effects
{
    public enum EffectSound
    {
        Pop,
        Join,
        Rain,
        Combo,
        Robo,
        Break
    }

    /// <summary>
    /// Plays RoboFlox's effect sounds. A .wav or .mp3 with the same name placed in the Sounds folder
    /// (pop, join, rain, combo, robo, break) replaces the built-in one.
    /// </summary>
    public static class EffectSounds
    {
        private const string LOG_IDENT = "EffectSounds";

        public static string Folder => Path.Combine(Paths.Base, "Robo", "Sounds");
        private static string BuiltInFolder => Path.Combine(Paths.Base, "Robo", "Sounds", ".builtin");

        private static readonly List<MediaPlayer> Playing = new();

        public static string FileName(EffectSound sound) => sound.ToString().ToLowerInvariant() + ".wav";

        /// <summary>Creates the Sounds folder with a short note, so it's easy to find and fill.</summary>
        public static void EnsureFolder()
        {
            try
            {
                Directory.CreateDirectory(Folder);

                string readme = Path.Combine(Folder, "README.txt");
                if (!File.Exists(readme))
                {
                    File.WriteAllText(readme,
                        "Put your own .wav or .mp3 files here to replace RoboFlox's effect sounds:\r\n" +
                        "  pop    click\r\n  join   joining a game\r\n  rain   icon rain\r\n" +
                        "  combo  click combo\r\n  robo   Robo says hi\r\n  break  break reminder\r\n\r\n" +
                        "Example: join.mp3 or join.wav. Short sounds (under 3 seconds) work best.\r\n" +
                        "Delete a file to go back to the built-in sound.\r\n");
                }
            }
            catch (Exception ex)
            {
                App.Logger.WriteException(LOG_IDENT, ex);
            }
        }

        private static string? Resolve(EffectSound sound)
        {
            string name = FileName(sound);

            foreach (string extension in new[] { ".wav", ".mp3" })
            {
                string custom = Path.Combine(Folder, Path.ChangeExtension(name, extension));
                if (File.Exists(custom))
                    return custom;
            }

            string builtIn = Path.Combine(BuiltInFolder, name);

            if (!File.Exists(builtIn))
            {
                Directory.CreateDirectory(BuiltInFolder);
                using var stream = Resource.GetStream("Sounds." + name);
                using var file = File.Create(builtIn);
                stream.CopyTo(file);
            }

            return builtIn;
        }

        /// <summary>Plays a sound if sounds are switched on. Must be called on a UI thread.</summary>
        public static void Play(EffectSound sound, bool force = false)
        {
            if (!force && !App.Settings.Prop.EffectSounds)
                return;

            try
            {
                string? path = Resolve(sound);
                if (path is null)
                    return;

                var player = new MediaPlayer { Volume = Math.Clamp(App.Settings.Prop.EffectSoundVolume, 0, 100) / 100.0 };
                player.MediaEnded += (_, _) => { player.Close(); Playing.Remove(player); };
                player.MediaFailed += (_, _) => { player.Close(); Playing.Remove(player); };
                player.Open(new Uri(path));
                player.Play();

                Playing.Add(player);

                // don't let quick repeated clicks pile up
                while (Playing.Count > 8)
                {
                    Playing[0].Close();
                    Playing.RemoveAt(0);
                }
            }
            catch (Exception ex)
            {
                App.Logger.WriteException(LOG_IDENT, ex);
            }
        }
    }
}
