using System.Windows;
using System.Windows.Controls;

namespace Proiect_atestat.CustomControls
{
    /// <summary>
    /// Interaction logic for ThemeButton.xaml
    /// </summary>
    public partial class ThemeButton : UserControl
    {
        /// <summary>
        /// Pentru selectarea imaginii reprezentate (string e incompatibil)
        /// </summary>
        public static readonly DependencyProperty ImageSourceProperty =
            DependencyProperty.Register("ImageSource", typeof(string), typeof(ThemeButton), null);

        public string ImageSource
        {
            get { return (string)GetValue(ImageSourceProperty); }
            set { SetValue(ImageSourceProperty, value); }
        }

        public ThemeButton()
        {
            InitializeComponent();
        }
    }
}
