using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace Proiect_atestat.CustomControls
{
    /// <summary>
    /// Butonul general folosit in proiect, cu text si simbol
    /// </summary>
    [ContentProperty(nameof(Children))]
    public partial class HoverButton : UserControl
    {
        /// <summary>
        /// Pentru introducerea textului de pe buton ca parametru
        /// </summary>
        public static readonly DependencyProperty ButtonTextProperty =
            DependencyProperty.Register("ButtonText", typeof(string), typeof(HoverButton),
                new PropertyMetadata("Button text".ToString()));

        public string ButtonText
        {
            get { return (string)GetValue(ButtonTextProperty); }
            set { SetValue(ButtonTextProperty, value); }
        }

        /// <summary>
        /// Pentru inserarea de elemente vizuale in grid
        /// </summary>
        public static readonly DependencyPropertyKey ChildrenProperty = DependencyProperty.RegisterReadOnly(
            nameof(Children),
            typeof(UIElementCollection),
            typeof(HoverButton),
            new PropertyMetadata());

        public UIElementCollection Children
        {
            get { return (UIElementCollection)GetValue(ChildrenProperty.DependencyProperty); }
            private set { SetValue(ChildrenProperty, value); }
        }

        /// <summary>
        /// Adresa pagini la care vor naviga butoanele din meniul principal
        /// </summary>
        public static readonly DependencyProperty NavUritProperty = 
            DependencyProperty.Register("NavUri", typeof(Uri), typeof(HoverButton), null);

        public Uri NavUri
        {
            get { return (Uri)GetValue(NavUritProperty); }
            set { SetValue(NavUritProperty, value); }
        }


        public HoverButton()
        {
            InitializeComponent();
            Children = PART_Host.Children;
        }
    }
}