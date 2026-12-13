using RoboFlox.UI.ViewModels.About;

namespace RoboFlox.UI.Elements.About.Pages
{
    public partial class AboutPage
    {
        public AboutPage()
        {
            DataContext = new AboutViewModel();
            InitializeComponent();
        }
    }
}
