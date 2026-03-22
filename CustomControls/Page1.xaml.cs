using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using static Proiect_atestat.MainWindow;

namespace Proiect_atestat.CustomControls
{
    /// <summary>
    /// Interaction logic for Page1.xaml
    /// </summary>
    public partial class Page1 : Page
    {
        MainWindow main = (MainWindow)Application.Current.MainWindow;

        public Page1()
        {
            InitializeComponent();
            ListBoxViewer.ItemsSource = main.itemsList;
            ListBoxViewer.SelectedIndex = main.SelectedIndex;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void ItemButton_Click(object sender, RoutedEventArgs e)
        {
            var viewItem = ((Button)sender).Tag as TodoItem;
            int index = main.itemsList.IndexOf(viewItem!);
            main.itemsList.RemoveAt(index);
            if (main.itemsList.Count == 0)
            { 
                main.Player.Stop();
                main.Player.Source = null;
                main.TitleBlock = "# RECESS RADIO";
            }
            if (index < main.SelectedIndex)
                main.SelectedIndex--;
            
            ListBoxViewer.Items.Refresh();
            ListBoxViewer.SelectedIndex = main.SelectedIndex;
            main.UpdateFile();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog();
            dialog.Multiselect = true;
            if (dialog.ShowDialog() == true)
                foreach (var item in dialog.FileNames)
                    main.itemsList.Add(new TodoItem() { Title = Path.GetFileNameWithoutExtension(item), Path = item });
            ListBoxViewer.Items.Refresh();
            main.UpdateFile();
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            main.Player.Stop();
            main.itemsList.Clear();
            main.Player.Source = null;
            main.TitleBlock = "# RECESS RADIO";
            ListBoxViewer.Items.Refresh();
            main.UpdateFile();
        }

        private void ListBoxViewer_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ListBoxViewer.SelectedIndex != -1 && main.SelectedIndex != ListBoxViewer.SelectedIndex)
            {
                main.SelectedIndex = ListBoxViewer.SelectedIndex;
                main.SetMedia();
            }
        }
    }
}
