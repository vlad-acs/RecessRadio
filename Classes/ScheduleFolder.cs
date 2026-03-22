using Microsoft.Win32.TaskScheduler;
using System;
using System.Diagnostics;

namespace RecessRadio
{
    /// <summary>
    /// Container pentru interactionarea cu Task Scheduler.
    /// </summary>
    internal class ScheduleFolder
    {
        private TaskFolder folder;

        public ScheduleFolder(string name)
        {
            folder = TaskService.Instance.GetFolder(name);
            if (folder == null)
                folder = TaskService.Instance.RootFolder.CreateFolder(name);
        }

        public const DaysOfTheWeek schoolWeek =
            DaysOfTheWeek.Monday |
            DaysOfTheWeek.Tuesday |
            DaysOfTheWeek.Wednesday |
            DaysOfTheWeek.Thursday |
            DaysOfTheWeek.Friday;

        /// <summary>
        /// Programeaza executarea programului de luni pana vineri.
        /// </summary>
        /// <param name="executablePath">Adresa la programul executat, care va fi setat la sine.</param>
        /// <param name="start">Momentul programarii.</param>
        public void AddDailySchedule(string executablePath, DateTime start, DaysOfTheWeek weekdays = schoolWeek)
        {
            string taskName = "Play music at ";
            string hour = start.Hour.ToString();
            if (hour.Length < 2)
                taskName += '0';
            taskName += hour + '-' + start.Minute.ToString();

            Trace.WriteLine(taskName);

            WeeklyTrigger trigger = new WeeklyTrigger(weekdays) { StartBoundary = start };
            TaskDefinition taskDef = TaskService.Instance.NewTask();
            taskDef.RegistrationInfo.Author = "vladc";
            taskDef.RegistrationInfo.Description = "Starts the music-player program at specified time";
            taskDef.Actions.Add(new ExecAction(executablePath));
            taskDef.Triggers.Add(trigger);
            taskDef.Settings.WakeToRun = true;
            try
            {
                taskDef.Settings.RunOnlyIfLoggedOn = false;
            }
            catch { }

            folder.RegisterTaskDefinition(taskName, taskDef);
        }

        /// <summary>
        /// Anuleaza toate programarile.
        /// </summary>
        public void WipeSchedule()
        {
            foreach (var element in folder.AllTasks)
                folder.DeleteTask(element.ToString());
        }
    }
}
