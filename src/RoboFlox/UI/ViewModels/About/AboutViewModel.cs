using System.Windows;
using System.Windows.Input;

using CommunityToolkit.Mvvm.Input;

namespace RoboFlox.UI.ViewModels.About
{
    public class AboutViewModel : NotifyPropertyChangedViewModel
    {
        public static readonly string RepositoryUrl = $"https://github.com/{App.ProjectRepository}";
        public static readonly string IssuesUrl = App.ProjectSupportLink;

        public string Version => string.Format(Strings.Menu_About_Version, App.Version);

        public BuildMetadataAttribute BuildMetadata => App.BuildMetadata;

        public string BuildTimestamp => BuildMetadata.Timestamp.ToFriendlyString();
        public string BuildCommitHashUrl => $"https://github.com/{App.ProjectRepository}/commit/{BuildMetadata.CommitHash}";

        public Visibility BuildInformationVisibility => App.IsProductionBuild ? Visibility.Collapsed : Visibility.Visible;
        public Visibility BuildCommitVisibility => App.IsActionBuild ? Visibility.Visible : Visibility.Collapsed;

        public ICommand OpenNoticesCommand => new RelayCommand(OpenNotices);

        private static void OpenNotices()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "THIRD-PARTY-NOTICES.txt");

            if (File.Exists(path))
                Utilities.ShellExecute(path);
            else
                Utilities.ShellExecute($"https://github.com/{App.ProjectRepository}/blob/main/THIRD-PARTY-NOTICES.txt");
        }
    }
}
