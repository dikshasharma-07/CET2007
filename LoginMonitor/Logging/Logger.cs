using System;
using System.IO;

namespace LoginMonitor.Logging
{
    // SINGLETON: only one Logger object exists, so every class writes to the same text log.
    public class Logger
    {
        private static Logger instance;   // the one and only object
        private string logPath;

        // private constructor so nobody else can use "new Logger()"
        private Logger()
        {
            logPath = Path.Combine(AppContext.BaseDirectory, "Data", "monitoring_log.txt");
        }

        public static Logger GetInstance()
        {
            if (instance == null)
            {
                instance = new Logger();
            }
            return instance;
        }

        public string LogPath
        {
            get { return logPath; }
        }

        // used by the unit tests so they do not write into the real log
        public void SetLogPath(string path)
        {
            logPath = path;
        }

        // adds one line with the time to the TXT log
        public void Log(string message)
        {
            try
            {
                string folder = Path.GetDirectoryName(logPath);
                if (!string.IsNullOrEmpty(folder))
                {
                    Directory.CreateDirectory(folder);
                }
                string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " | " + message;
                File.AppendAllText(logPath, line + Environment.NewLine);
            }
            catch (IOException ex)
            {
                Console.WriteLine("Warning: could not write to the log file (" + ex.Message + ")");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("Warning: no permission to write the log file (" + ex.Message + ")");
            }
        }
    }
}
