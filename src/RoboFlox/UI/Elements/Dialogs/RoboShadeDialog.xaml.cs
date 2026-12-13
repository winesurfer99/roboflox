using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using RoboFlox.UI.ViewModels.Dialogs;
using RoboFlox.UI.ViewModels.Installer;
using Wpf.Ui.Mvvm.Interfaces;

namespace RoboFlox.UI.Elements.Dialogs
{
    /// <summary>
    /// Interaction logic for RoboShadeDialog.xaml
    /// </summary>
    public partial class RoboShadeDialog
    {
        public NextAction CloseAction = NextAction.Terminate;

        public RoboShadeDialog()
        {
            InitializeComponent();
        }

        public void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
