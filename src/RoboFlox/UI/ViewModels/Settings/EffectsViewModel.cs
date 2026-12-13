using System.Windows.Input;

using CommunityToolkit.Mvvm.Input;

using RoboFlox.Robo.Effects;
using RoboFlox.Robo.Localization;

namespace RoboFlox.UI.ViewModels.Settings
{
    public record EffectOption<T>(T Value, string Name);

    public class EffectsViewModel : NotifyPropertyChangedViewModel
    {
        private static Models.Persistable.Settings S => App.Settings.Prop;

        public List<EffectOption<ClickEffectStyle>> ClickStyles { get; } =
            Enum.GetValues<ClickEffectStyle>().Select(x => new EffectOption<ClickEffectStyle>(x, RoboText.FxClickStyleName(x))).ToList();

        public List<EffectOption<EmojiRainSet>> RainSets { get; } =
            Enum.GetValues<EmojiRainSet>().Select(x => new EffectOption<EmojiRainSet>(x, RoboText.FxRainSetName(x))).ToList();

        public List<EffectOption<SeasonalTheme>> Seasons { get; } =
            Enum.GetValues<SeasonalTheme>().Select(x => new EffectOption<SeasonalTheme>(x, RoboText.FxSeasonName(x))).ToList();

        public List<EffectOption<int>> BreakOptions { get; } =
            new[] { 0, 30, 45, 60, 90, 120 }.Select(x => new EffectOption<int>(x, RoboText.FxBreakName(x))).ToList();

        public bool Enabled
        {
            get => S.EffectsEnabled;
            set { S.EffectsEnabled = value; OnPropertyChanged(nameof(Enabled)); }
        }

        public bool ClickBurst { get => S.EffectClickBurst; set => S.EffectClickBurst = value; }
        public bool ClickCombo { get => S.EffectClickCombo; set => S.EffectClickCombo = value; }
        public bool JoinConfetti { get => S.EffectJoinConfetti; set => S.EffectJoinConfetti = value; }
        public bool EmojiRain { get => S.EffectEmojiRain; set => S.EffectEmojiRain = value; }
        public bool MascotGreeting { get => S.EffectMascotGreeting; set => S.EffectMascotGreeting = value; }
        public bool Sounds { get => S.EffectSounds; set => S.EffectSounds = value; }
        public bool ClickSound { get => S.EffectClickSound; set => S.EffectClickSound = value; }

        public double Volume
        {
            get => S.EffectSoundVolume;
            set => S.EffectSoundVolume = (int)Math.Round(value);
        }

        public ClickEffectStyle ClickStyle { get => S.EffectClickStyle; set => S.EffectClickStyle = value; }
        public EmojiRainSet RainSet { get => S.EffectRainSet; set => S.EffectRainSet = value; }
        public int BreakMinutes { get => S.EffectBreakReminderMinutes; set => S.EffectBreakReminderMinutes = value; }

        public SeasonalTheme Season
        {
            get => S.SeasonalTheme;
            set
            {
                S.SeasonalTheme = value;
                OnPropertyChanged(nameof(SeasonNow));
            }
        }

        public string SeasonNow => RoboText.FxSeasonNow(RoboText.FxSeasonName(Robo.Effects.Season.Current.Theme));

        public ICommand OpenSoundsFolderCommand => new RelayCommand(() =>
        {
            EffectSounds.EnsureFolder();
            Process.Start("explorer.exe", EffectSounds.Folder);
        });

        public ICommand TestSoundCommand => new RelayCommand(() => EffectSounds.Play(EffectSound.Join, force: true));
    }
}
