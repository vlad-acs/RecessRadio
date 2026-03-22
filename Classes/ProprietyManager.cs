using System;
using System.IO;

namespace RecessRadio
{
    /// <summary>
    /// Clasa statica pentru obtinerea datelor fisierului.
    /// </summary>
    internal static class ProprietyManager
    {

        /// <summary>
        /// Currently not functional
        /// </summary>
        /// <param name="path">Address of intended media file.</param>
        /// <returns>Returns duration of media file to string.</returns>
        public static string DurationString(string path)
        {
            return "ERR";
            /*
            var parsingName = Path.GetFullPath(path);
            using (var shell = ShellObject.FromParsingName(path))
            {
                IShellProperty prop = shell.Properties.System.Media.Duration;
                var t = (ulong)prop.ValueAsObject;
                var ts =  TimeSpan.FromTicks((long)t);
                if (ts.Hours > 0)
                    return ts.ToString(@"hh\:mm\:ss");
                else
                    return ts.ToString(@"mm\:ss");
            }
            */
            /*
            TimeSpan duration = file.Properties.Duration;
            if (duration.Hours > 0)
                return duration.ToString(@"hh\:mm\:ss");
            else
                return duration.ToString(@"mm\:ss");
            */
        }

        public static void RemoveLine(string path, int line_to_delete)
        {
            string? currentLine;
            int line_number = 0;
            string outPath = Path.GetDirectoryName(path) + "\\auxSongs.txt";

            Console.WriteLine(outPath);
            File.Create(outPath).Close();

            using (StreamReader reader = new StreamReader(path))
            {
                using (StreamWriter writer = new StreamWriter(outPath))
                {
                    while ((currentLine = reader.ReadLine()) != null)
                    {
                        line_number++;

                        if (line_number == line_to_delete)
                            continue;

                        writer.WriteLine(currentLine);
                    }
                }
            }

            using (StreamReader reader = new StreamReader(outPath))
            {
                using (StreamWriter writer = new StreamWriter(path))
                {
                    writer.Write(reader.ReadToEnd());
                }
            }
        }
    }
}
