using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

using CommunityToolkit.Mvvm.Input;

using RoboFlox.Robo.Avatar;
using RoboFlox.Robo.Localization;

namespace RoboFlox.UI.ViewModels.Settings
{
    public class AvatarViewModel : NotifyPropertyChangedViewModel
    {
        private const string LOG_IDENT = "AvatarViewModel";

        public enum PageState { Connect, Loading, Problem, Ready }

        private PageState _state = PageState.Loading;
        public PageState State
        {
            get => _state;
            private set
            {
                _state = value;
                OnPropertyChanged(nameof(ConnectVisibility));
                OnPropertyChanged(nameof(LoadingVisibility));
                OnPropertyChanged(nameof(ProblemVisibility));
                OnPropertyChanged(nameof(ReadyVisibility));
                OnPropertyChanged(nameof(EmptyVisibility));
            }
        }

        public Visibility ConnectVisibility => State == PageState.Connect ? Visibility.Visible : Visibility.Collapsed;
        public Visibility LoadingVisibility => State == PageState.Loading ? Visibility.Visible : Visibility.Collapsed;
        public Visibility ProblemVisibility => State == PageState.Problem ? Visibility.Visible : Visibility.Collapsed;
        public Visibility ReadyVisibility => State == PageState.Ready ? Visibility.Visible : Visibility.Collapsed;
        public Visibility EmptyVisibility => State == PageState.Ready && Outfits.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

        public string ProblemText { get; private set; } = "";
        public string SignedInText { get; private set; } = "";
        public string? HeadshotUrl { get; private set; }

        public ObservableCollection<OutfitInfo> Outfits { get; } = new();

        private bool _busy;
        public bool IsIdle => !_busy;

        public string StatusText { get; private set; } = "";
        public bool StatusIsError { get; private set; }
        public Visibility StatusVisibility => string.IsNullOrEmpty(StatusText) ? Visibility.Collapsed : Visibility.Visible;

        public ICommand ConnectCommand => new AsyncRelayCommand(Connect);
        public ICommand RefreshCommand => new AsyncRelayCommand(Refresh);
        public ICommand WearCommand => new AsyncRelayCommand<OutfitInfo>(Wear);
        public ICommand OpenEditorCommand => new RelayCommand(() => Utilities.ShellExecute("https://www.roblox.com/my/avatar"));

        public AvatarViewModel()
        {
            if (App.Settings.Prop.AllowCookieAccess)
                _ = Load(reloadCookie: App.Cookies.State != CookieState.Success);
            else
                State = PageState.Connect;
        }

        private async Task Connect()
        {
            App.Settings.Prop.AllowCookieAccess = true;
            await Load(reloadCookie: true);
        }

        private Task Refresh() => Load(reloadCookie: App.Cookies.State != CookieState.Success);

        private async Task Load(bool reloadCookie)
        {
            if (_busy)
                return;

            SetBusy(true);
            SetStatus("", false);
            State = PageState.Loading;

            try
            {
                if (reloadCookie)
                    await App.Cookies.ReloadCookies();

                if (App.Cookies.State != CookieState.Success)
                {
                    ProblemText = App.Cookies.State == CookieState.NotFound ? RoboText.AvatarNoLogin : RoboText.AvatarLoginExpired;
                    OnPropertyChanged(nameof(ProblemText));
                    State = PageState.Problem;
                    return;
                }

                var user = await OutfitService.GetUser();
                if (user is null || user.Id == 0)
                {
                    ProblemText = RoboText.AvatarLoginExpired;
                    OnPropertyChanged(nameof(ProblemText));
                    State = PageState.Problem;
                    return;
                }

                SignedInText = RoboText.AvatarSignedIn(string.IsNullOrEmpty(user.Displayname) ? user.Username : user.Displayname, user.Username);
                OnPropertyChanged(nameof(SignedInText));

                HeadshotUrl = await OutfitService.GetHeadshot(user.Id);
                OnPropertyChanged(nameof(HeadshotUrl));

                var outfits = await OutfitService.GetOutfits(user.Id);
                await OutfitService.LoadThumbnails(outfits);

                Outfits.Clear();
                foreach (var outfit in outfits)
                    Outfits.Add(outfit);

                State = PageState.Ready;
            }
            catch (Exception ex)
            {
                App.Logger.WriteException(LOG_IDENT, ex);
                ProblemText = RoboText.AvatarFailed(ex.Message);
                OnPropertyChanged(nameof(ProblemText));
                State = PageState.Problem;
            }
            finally
            {
                SetBusy(false);
            }
        }

        public string NewOutfitName { get; set; } = "";

        public ICommand SaveCurrentCommand => new AsyncRelayCommand(SaveCurrent);

        private async Task SaveCurrent()
        {
            if (_busy)
                return;

            SetBusy(true);
            SetStatus(RoboText.AvatarSaving, false);

            try
            {
                await OutfitService.SaveCurrentAsOutfit(NewOutfitName);

                NewOutfitName = "";
                OnPropertyChanged(nameof(NewOutfitName));

                if ((await OutfitService.GetUser()) is AuthenticatedUser user)
                {
                    var outfits = await OutfitService.GetOutfits(user.Id);
                    await OutfitService.LoadThumbnails(outfits);

                    Outfits.Clear();
                    foreach (var outfit in outfits)
                        Outfits.Add(outfit);

                    OnPropertyChanged(nameof(EmptyVisibility));
                }

                SetStatus(RoboText.AvatarSaved, false);
            }
            catch (Exception ex)
            {
                App.Logger.WriteException(LOG_IDENT, ex);
                SetStatus(RoboText.AvatarFailed(ex.Message), true);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async Task Wear(OutfitInfo? outfit)
        {
            if (outfit is null || _busy)
                return;

            SetBusy(true);
            SetStatus(RoboText.AvatarWearing(outfit.Name), false);

            try
            {
                var result = await OutfitService.Wear(outfit.Id);

                SetStatus(result.SkippedItems > 0 ? RoboText.AvatarWornPartial(outfit.Name, result.SkippedItems) : RoboText.AvatarWorn(outfit.Name), false);

                // the avatar changed, so refresh the little picture next to the account name
                if (App.Cookies.State == CookieState.Success && (await OutfitService.GetUser()) is AuthenticatedUser user)
                {
                    await Task.Delay(2000);
                    HeadshotUrl = await OutfitService.GetHeadshot(user.Id);
                    OnPropertyChanged(nameof(HeadshotUrl));
                }
            }
            catch (Exception ex)
            {
                App.Logger.WriteException(LOG_IDENT, ex);
                SetStatus(RoboText.AvatarFailed(ex.Message), true);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void SetBusy(bool busy)
        {
            _busy = busy;
            OnPropertyChanged(nameof(IsIdle));
        }

        private void SetStatus(string text, bool isError)
        {
            StatusText = text;
            StatusIsError = isError;
            OnPropertyChanged(nameof(StatusText));
            OnPropertyChanged(nameof(StatusIsError));
            OnPropertyChanged(nameof(StatusVisibility));
        }
    }
}
