using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace RoboFlox.Robo.Mascot
{
    /// <summary>
    /// Robo, the mascot. Breathes, blinks and waves.
    /// Stays still when Windows animations are turned off.
    /// </summary>
    public partial class MascotControl : UserControl
    {
        public MascotControl()
        {
            InitializeComponent();
            Loaded += (_, _) =>
            {
                if (!SystemParameters.ClientAreaAnimation)
                    return;

                ((Storyboard)Resources["Idle"]).Begin(this, true);
                Wave();
            };
        }

        /// <summary>Waves an arm (used on save and when the window opens).</summary>
        public void Wave()
        {
            if (SystemParameters.ClientAreaAnimation)
                ((Storyboard)Resources["Wave"]).Begin(this, true);
        }
    }
}
