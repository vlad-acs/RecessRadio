using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace Proiect_atestat.CustomControls
{
    /// <summary>
    /// Buton folosit pentru selectarea zilelor saptamanii la setare
    /// </summary>
    public partial class BoolButton : UserControl
    {
        /// <summary>
        /// Pentru introducerea textului de pe buton ca parametru
        /// </summary>
        public static readonly DependencyProperty ButtonTextProperty =
            DependencyProperty.Register("ButtonText", typeof(string), typeof(BoolButton),
                new PropertyMetadata("Button text".ToString()));

        public string ButtonText
        {
            get { return (string)GetValue(ButtonTextProperty); }
            set { SetValue(ButtonTextProperty, value); }
        }

        public static readonly DependencyProperty SwitchStateProperty =
            DependencyProperty.Register("SwitchState", typeof(bool), typeof(BoolButton),
                new PropertyMetadata(false));

        public bool SwitchState
        {
            get { return (bool)GetValue(SwitchStateProperty); }
            set { SetValue(SwitchStateProperty, value); }
        }

        private void Root_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            SwitchState = !SwitchState;
        }

        public BoolButton()
        {
            InitializeComponent();
        }
    }
}
