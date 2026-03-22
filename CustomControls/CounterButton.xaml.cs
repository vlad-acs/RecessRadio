using System.Windows;
using System.Windows.Controls;
using System.Text.RegularExpressions;
using System.Windows.Input;

namespace Proiect_atestat.CustomControls
{
    /// <summary>
    /// Interaction logic for CounterButton.xaml
    /// </summary>
    public partial class CounterButton : UserControl
    {
        public CounterButton()
        {
            InitializeComponent();
        }

        Regex regex = new Regex("[^0-9]+");

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            
            e.Handled = regex.IsMatch(e.Text);
        }

        public static readonly DependencyProperty NumValueProperty =
            DependencyProperty.Register("NumValue", typeof(int), typeof(CounterButton),
                new PropertyMetadata(0));

        public int NumValue
        {
            get { return (int)GetValue(NumValueProperty); }
            set { SetValue(NumValueProperty, value);}
        }

        public static readonly DependencyProperty MaxBoundProperty =
            DependencyProperty.Register("MaxBound", typeof(int), typeof(CounterButton),
                new PropertyMetadata(60));

        public int MaxBound
        {
            get { return (int)GetValue(MaxBoundProperty); }
            set { SetValue(MaxBoundProperty, value); }
        }

        private void MinusButton_Click(object sender, RoutedEventArgs e)
        {
            if (NumValue > 0)
                NumValue--;
            else
                NumValue = MaxBound - 1;
        }

        private void PlusButton_Click(object sender, RoutedEventArgs e)
        {
            if (NumValue + 1 < MaxBound)
                NumValue++;
            else
                NumValue = 0;
        }
    }
}
