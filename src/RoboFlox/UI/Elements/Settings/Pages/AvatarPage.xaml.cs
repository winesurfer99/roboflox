using RoboFlox.UI.ViewModels.Settings;

namespace RoboFlox.UI.Elements.Settings.Pages
{
    /// <summary>
    /// Saved outfits of the signed-in Roblox account, with a button to wear each one.
    /// </summary>
    public partial class AvatarPage
    {
        public AvatarPage()
        {
            DataContext = new AvatarViewModel();
            InitializeComponent();
        }
    }
}
