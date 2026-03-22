using System;
using System.Windows;
using System.Windows.Controls;

namespace Proiect_atestat.CustomControls
{
    /// <summary>
    /// Interaction logic for Page0.xaml
    /// </summary>
    public partial class Page0 : Page
    {
        MainWindow main = (MainWindow)Application.Current.MainWindow;
        Properties.Settings config = Properties.Settings.Default;

        ////Binding Source={x:Static properties:Settings.Default}, Path=SliderVal, Mode=TwoWay

        public Page0()
        {
            InitializeComponent();
        }

        private void NavigationButtons_MouseLeftButtonDown(object sender, RoutedEventArgs e)
        {
            HoverButton? ButtonClicked = e.Source as HoverButton;
            NavigationService.Navigate(ButtonClicked?.NavUri);
        }

        private void btn_Back_Click(object sender, RoutedEventArgs e)
        {
            main.SelectedIndex--;
            main.SetMedia();
        }

        private void btn_Stop_Click(object sender, RoutedEventArgs e)
        {
            main.Player.Stop();
        }

        private void btn_Play_Click(object sender, RoutedEventArgs e)
        {
            main.Player.Play();
        }

        private void btn_Next_Click(object sender, RoutedEventArgs e)
        {
            main.SelectedIndex++;
            main.SetMedia();
        }

        private void VideoSlider_DragStarted(object sender, System.Windows.Controls.Primitives.DragStartedEventArgs e)
        {
            config.UpdateSlider = false;
        }

        private void VideoSlider_DragCompleted(object sender, System.Windows.Controls.Primitives.DragCompletedEventArgs e)
        {
            main.Player.Position = TimeSpan.FromSeconds(VideoSlider.Value);
            config.UpdateSlider = true;
        }
    }
}
