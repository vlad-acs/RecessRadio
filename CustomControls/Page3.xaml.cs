using Microsoft.Win32.TaskScheduler;
using RecessRadio;
using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Proiect_atestat.CustomControls
{
    /// <summary>
    /// Interaction logic for Page3.xaml
    /// </summary>
    public partial class Page3 : Page
    {
        MainWindow main = (MainWindow)Application.Current.MainWindow;
        Properties.Settings config = Properties.Settings.Default;
        ScheduleFolder scheduler = new ScheduleFolder("Radio");

        public Page3()
        {
            InitializeComponent();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void ThemeButton_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            config.Wallpaper = ((ThemeButton)sender).ImageSource;
            config.Save();
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            scheduler.WipeSchedule();
            string executablePath = Assembly.GetExecutingAssembly().Location;
            executablePath = "\"" + Path.GetDirectoryName(executablePath)! + "\\Proiect atestat.exe\"";

            int startHour = config.StartHour,
                endHour = config.EndHour,
                startAtMin = config.StartAtMin,
                startAtSec = config.StartAtSec;

            if (startHour > endHour)
            {
                config.Status = false;
                config.Save();
                return;
            }

            DaysOfTheWeek weekdays = new DaysOfTheWeek();
            if (config.Monday) weekdays += 2;
            if (config.Tuesday) weekdays += 4;
            if (config.Wednesday) weekdays += 8;
            if (config.Thursday) weekdays += 16;
            if (config.Friday) weekdays += 32;
            if (config.Saturday) weekdays += 64;
            if (config.Sunday) weekdays += 128;

            if (weekdays == 0)
            {
                config.Status = false;
                config.Save();
                return;
            }

            for (int i = startHour; i <= endHour; i++)
                scheduler.AddDailySchedule(executablePath, new DateTime(2022, 01, 01, i, startAtMin, startAtSec), weekdays);
            config.Status = true;
            config.Save();
        }

        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            scheduler.WipeSchedule();
            config.Status = false;
            config.Save();
        }
    }
}
