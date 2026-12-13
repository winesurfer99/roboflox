using RoboFlox.Models.Entities;
using RoboFlox.Models.SettingTasks.Base;

namespace RoboFlox.Robo.Cursor
{
    /// <summary>
    /// Applies the chosen cursor: default, one of the built-in classics, or a user file
    /// already converted by <see cref="CursorImporter"/>.
    /// </summary>
    public class CursorModTask : EnumBaseTask<CursorType>
    {
        private static readonly string[] Targets =
        {
            @"content\textures\Cursors\KeyboardMouse\ArrowCursor.png",
            @"content\textures\Cursors\KeyboardMouse\ArrowFarCursor.png"
        };

        private readonly Dictionary<CursorType, ModPresetFileData[]> _presets = new()
        {
            [CursorType.From2006] = new[]
            {
                new ModPresetFileData(Targets[0], "Cursor.From2006.ArrowCursor.png"),
                new ModPresetFileData(Targets[1], "Cursor.From2006.ArrowFarCursor.png")
            },
            [CursorType.From2013] = new[]
            {
                new ModPresetFileData(Targets[0], "Cursor.From2013.ArrowCursor.png"),
                new ModPresetFileData(Targets[1], "Cursor.From2013.ArrowFarCursor.png")
            }
        };

        private bool _customFileChanged;

        private static string TargetPath(string relative) => Path.Combine(Paths.Modifications, relative);

        public CursorModTask() : base("ModPreset", "CursorType")
        {
            foreach (var pair in _presets)
            {
                if (pair.Value.All(x => x.HashMatches()))
                {
                    OriginalState = pair.Key;
                    return;
                }
            }

            if (File.Exists(CursorImporter.StoredPath) && File.Exists(TargetPath(Targets[0]))
                && File.ReadAllBytes(CursorImporter.StoredPath).SequenceEqual(File.ReadAllBytes(TargetPath(Targets[0]))))
            {
                OriginalState = CursorType.Custom;
            }
        }

        public override bool Changed => base.Changed || _customFileChanged;

        /// <summary>Flags that a new custom cursor file was picked.</summary>
        public void MarkCustomFileChanged()
        {
            _customFileChanged = true;
            NewState = CursorType.Custom; // registers the task as pending
        }

        public override void Execute()
        {
            switch (NewState)
            {
                case CursorType.Default:
                    foreach (var target in Targets)
                    {
                        string path = TargetPath(target);
                        if (File.Exists(path))
                        {
                            Filesystem.AssertReadOnly(path);
                            File.Delete(path);
                        }
                    }
                    break;

                case CursorType.Custom:
                    if (!File.Exists(CursorImporter.StoredPath))
                        break;

                    foreach (var target in Targets)
                    {
                        string path = TargetPath(target);
                        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                        Filesystem.AssertReadOnly(path);
                        File.Copy(CursorImporter.StoredPath, path, true);
                    }
                    break;

                default:
                    foreach (var data in _presets[NewState])
                    {
                        if (data.HashMatches())
                            continue;

                        Directory.CreateDirectory(Path.GetDirectoryName(data.FullFilePath)!);
                        using var resource = data.ResourceStream;
                        using var buffer = new MemoryStream();
                        resource.CopyTo(buffer);
                        Filesystem.AssertReadOnly(data.FullFilePath);
                        File.WriteAllBytes(data.FullFilePath, buffer.ToArray());
                    }
                    break;
            }

            _customFileChanged = false;
            OriginalState = NewState;
        }
    }
}
