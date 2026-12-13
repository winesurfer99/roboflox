using System.Windows;
using System.Windows.Input;

using Microsoft.Win32;

using Windows.Win32;
using Windows.Win32.UI.Shell;
using Windows.Win32.Foundation;

using CommunityToolkit.Mvvm.Input;

using RoboFlox.Models.SettingTasks;
using RoboFlox.AppData;

namespace RoboFlox.UI.ViewModels.Settings
{
    public class ModsViewModel : NotifyPropertyChangedViewModel
    {
        private void OpenModsFolder() => Process.Start("explorer.exe", Paths.Modifications);

        private readonly Dictionary<string, byte[]> FontHeaders = new()
        {
            { "ttf", new byte[4] { 0x00, 0x01, 0x00, 0x00 } },
            { "otf", new byte[4] { 0x4F, 0x54, 0x54, 0x4F } },
            { "ttc", new byte[4] { 0x74, 0x74, 0x63, 0x66 } } 
        };

        private void ManageCustomFont()
        {
            if (!String.IsNullOrEmpty(TextFontTask.NewState))
            {
                TextFontTask.NewState = "";
            }
            else
            {
                var dialog = new OpenFileDialog
                {
                    Filter = $"{Strings.Menu_FontFiles}|*.ttf;*.otf;*.ttc"
                };

                if (dialog.ShowDialog() != true)
                    return;

                string type = dialog.FileName.Substring(dialog.FileName.Length-3, 3).ToLowerInvariant();

                if (!FontHeaders.ContainsKey(type) 
                    || !FontHeaders.Any(x => File.ReadAllBytes(dialog.FileName).Take(4).SequenceEqual(x.Value)))
                {
                    Frontend.ShowMessageBox(Strings.Menu_Mods_Misc_CustomFont_Invalid, MessageBoxImage.Error);
                    return;
                }

                TextFontTask.NewState = dialog.FileName;
            }

            OnPropertyChanged(nameof(ChooseCustomFontVisibility));
            OnPropertyChanged(nameof(DeleteCustomFontVisibility));
        }

        public ICommand OpenModsFolderCommand => new RelayCommand(OpenModsFolder);

        public Visibility ChooseCustomFontVisibility => !String.IsNullOrEmpty(TextFontTask.NewState) ? Visibility.Collapsed : Visibility.Visible;

        public Visibility DeleteCustomFontVisibility => !String.IsNullOrEmpty(TextFontTask.NewState) ? Visibility.Visible : Visibility.Collapsed;

        public ICommand ManageCustomFontCommand => new RelayCommand(ManageCustomFont);

        public ICommand OpenCompatSettingsCommand => new RelayCommand(OpenCompatSettings);

        public ModPresetTask OldAvatarBackgroundTask { get; } = new("OldAvatarBackground", @"ExtraContent\places\Mobile.rbxl", "OldAvatarBackground.rbxl");

        public ModPresetTask OldCharacterSoundsTask { get; } = new("OldCharacterSounds", new()
        {
            { @"content\sounds\action_footsteps_plastic.mp3", "Sounds.OldWalk.mp3"  },
            { @"content\sounds\action_jump.mp3",              "Sounds.OldJump.mp3"  },
            { @"content\sounds\action_get_up.mp3",            "Sounds.OldGetUp.mp3" },
            { @"content\sounds\action_falling.mp3",           "Sounds.Empty.mp3"    },
            { @"content\sounds\action_jump_land.mp3",         "Sounds.Empty.mp3"    },
            { @"content\sounds\action_swim.mp3",              "Sounds.Empty.mp3"    },
            { @"content\sounds\impact_water.mp3",             "Sounds.Empty.mp3"    }
        });

        public EmojiModPresetTask EmojiFontTask { get; } = new();

        public Robo.Cursor.CursorModTask CursorTypeTask { get; } = new();

        public IEnumerable<Enums.CursorType> CursorSelections => CursorTypeTask.Selections;

        /// <summary>Dropdown entry. "Custom…" opens the file picker right away.</summary>
        public Enums.CursorType CursorSelection
        {
            get => CursorTypeTask.NewState;
            set
            {
                if (value == Enums.CursorType.Custom && !PickCustomCursor())
                {
                    // picker cancelled: the dropdown goes back to the previous entry
                    Application.Current.Dispatcher.BeginInvoke(() => OnPropertyChanged(nameof(CursorSelection)));
                    return;
                }

                CursorTypeTask.NewState = value;
                RefreshCursor();
            }
        }

        public Visibility CustomCursorVisibility => CursorTypeTask.NewState == Enums.CursorType.Custom ? Visibility.Visible : Visibility.Collapsed;

        public System.Windows.Media.ImageSource? CustomCursorPreview
        {
            get
            {
                string path = Robo.Cursor.CursorImporter.StoredPath;
                if (!File.Exists(path))
                    return null;

                // read into memory so the file isn't locked and changes show at once
                var image = new System.Windows.Media.Imaging.BitmapImage();
                image.BeginInit();
                image.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                image.StreamSource = new MemoryStream(File.ReadAllBytes(path));
                image.EndInit();
                image.Freeze();
                return image;
            }
        }

        public ICommand ChangeCustomCursorCommand => new RelayCommand(() =>
        {
            if (PickCustomCursor())
                RefreshCursor();
        });

        private void RefreshCursor()
        {
            OnPropertyChanged(nameof(CursorSelection));
            OnPropertyChanged(nameof(CustomCursorVisibility));
            OnPropertyChanged(nameof(CustomCursorPreview));
        }

        /// <summary>Opens the file picker, converts the file and queues it for saving.</summary>
        private bool PickCustomCursor()
        {
            var dialog = new OpenFileDialog
            {
                Filter = $"{Robo.Localization.RoboText.CursorFiles}|*.png;*.cur;*.ani"
            };

            if (dialog.ShowDialog() != true)
                return false;

            try
            {
                Robo.Cursor.CursorImporter.Import(dialog.FileName);
            }
            catch (Exception ex)
            {
                App.Logger.WriteException("ModsViewModel::PickCustomCursor", ex);
                string message = ex is Robo.Cursor.CursorImporter.ImportException ? ex.Message : Robo.Localization.RoboText.CursorImportFailed(ex.Message);
                Frontend.ShowMessageBox(message, MessageBoxImage.Error);
                return false;
            }

            if (Path.GetExtension(dialog.FileName).Equals(".ani", StringComparison.OrdinalIgnoreCase))
                Frontend.ShowMessageBox(Robo.Localization.RoboText.CursorAniNotice, MessageBoxImage.Information);

            CursorTypeTask.MarkCustomFileChanged();
            return true;
        }

        public FontModPresetTask TextFontTask { get; } = new();

        private void OpenCompatSettings()
        {
            string path = new RobloxPlayerData().ExecutablePath;

            if (File.Exists(path))
                PInvoke.SHObjectProperties(HWND.Null, SHOP_TYPE.SHOP_FILEPATH, path, "Compatibility");
            else
                Frontend.ShowMessageBox(Strings.Common_RobloxNotInstalled, MessageBoxImage.Error);

        }
    }
}
