using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Proiect_atestat.CustomControls
{
    /// <summary>
    /// Interaction logic for Page2.xaml
    /// </summary>
    public partial class Page2 : Page
    {
        MainWindow main = (MainWindow)Application.Current.MainWindow;
        Properties.Settings config = Properties.Settings.Default;

        public Page2()
        {
            InitializeComponent();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            config.Save();
            NavigationService.GoBack();
        }
    }
}
