using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace Proiect_atestat
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Properties.Settings config = Properties.Settings.Default;
        DispatcherTimer timer = new DispatcherTimer();
        Stopwatch stopwatch = new Stopwatch();

        readonly string  sourcePath;

        public MainWindow()
        {
            sourcePath = Path.Combine(Environment.CurrentDirectory, @"SongPaths.txt");

            if (File.Exists(sourcePath))
            {
                string[] initialFile = File.ReadAllLines(sourcePath);
                foreach (string path in initialFile)
                    if (File.Exists(path))
                        itemsList.Add(new TodoItem { Title = Path.GetFileNameWithoutExtension(path), Path = path });
            }
            else
                File.Create(sourcePath);

            timer.Interval = TimeSpan.FromMilliseconds(1);
            timer.Tick += Timer_Tick;

            InitializeComponent();

            timer.Start();
            stopwatch.Start();

            if (itemsList.Count > 0)
            {
                SelectedIndex++;
                SetMedia();
            }
            else
                SelectedIndex = -1;
        }

        public void UpdateFile()
        {
            using StreamWriter writer = new StreamWriter(sourcePath);
            foreach (TodoItem item in itemsList)
                writer.WriteLine(item.Path);
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            config.TimerVal = stopwatch.Elapsed;

            if (Player.Source != null && Player.NaturalDuration.HasTimeSpan)
            {
                config.EnderVal = TimeSpan.FromMinutes(config.LimitMin) + TimeSpan.FromSeconds(config.LimitSec);
                if (config.EnderVal > TimeSpan.FromSeconds(5))
                {
                    config.ProgressBarVal = config.TimerVal.TotalSeconds / config.EnderVal.TotalSeconds;
                    if (config.ProgressBarVal >= 1)
                        Application.Current.Shutdown();
                }

                TimerBlock1 = Player.Position.ToString(@"mm\:ss");
                if (Player.NaturalDuration.HasTimeSpan)
                {
                    TimerBlock2 = Player.NaturalDuration.TimeSpan.ToString(@"mm\:ss");
                    if (config.UpdateSlider)
                        config.SliderVal = Player.Position.TotalSeconds;
                    config.SliderMax = Player.NaturalDuration.TimeSpan.TotalSeconds;
                    if (Player.Position >= Player.NaturalDuration.TimeSpan)
                    {
                        SelectedIndex++;
                        SetMedia();
                    }
                }
            }
            else
            {
                TimerBlock1 = TimerBlock2 = "00:00";
            }
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }

        private void Minimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        public static readonly DependencyProperty TitleBlockProperty =
            DependencyProperty.Register("TitleBlock", typeof(string), typeof(MainWindow),
                new PropertyMetadata("# RECESS RADIO".ToString()));

        public string TitleBlock
        {
            get { return (string)GetValue(TitleBlockProperty); }
            set { SetValue(TitleBlockProperty, value); }
        }

        public static readonly DependencyProperty TimerBlock1Property =
            DependencyProperty.Register("TimerBlock1", typeof(string), typeof(MainWindow),
                new PropertyMetadata("00:00".ToString()));
        
        public string TimerBlock1
        {
            get { return (string)GetValue(TimerBlock1Property); }
            set { SetValue(TimerBlock1Property, value); }
        }

        public static readonly DependencyProperty TimerBlock2Property =
            DependencyProperty.Register("TimerBlock2", typeof(string), typeof(MainWindow),
                new PropertyMetadata("00:00".ToString()));

        public string TimerBlock2
        {
            get { return (string)GetValue(TimerBlock2Property); }
            set { SetValue(TimerBlock2Property, value); }
        }

        public class TodoItem
        {
            public string? Title { get; set; }
            public string? Path { get; set; }
            public TodoItem Index => this;
        }

        public List<TodoItem> itemsList = new List<TodoItem>();

        public int SelectedIndex
        {
            get { return config.CurrentIndex; }
            set
            {
                if (itemsList.Count > 0)
                {
                    while (value >= itemsList.Count)
                        value -= itemsList.Count;
                    while (value < 0)
                        value += itemsList.Count;
                }
                config.CurrentIndex = value;
                config.Save();
            }
        }

        public void SetMedia()
        {
            TitleBlock = itemsList[SelectedIndex].Title!;
            Player.Source = new Uri(itemsList[SelectedIndex].Path!);
            Player.Play();
        }
    }
}
