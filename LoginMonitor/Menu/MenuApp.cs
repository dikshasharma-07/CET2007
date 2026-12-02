using System;
using System.Collections.Generic;
using System.IO;
using LoginMonitor.Exceptions;
using LoginMonitor.Logging;
using LoginMonitor.Models;
using LoginMonitor.Services;
using LoginMonitor.Storage;

namespace LoginMonitor.Menu
{
    // The console menu. It only talks to the user and calls SecurityMonitor,
    // so Program.cs can stay very small.
    public class MenuApp
    {
        private readonly SecurityMonitor monitor = new SecurityMonitor();
        private readonly string dataFolder = Path.Combine(AppContext.BaseDirectory, "Data");

        public void Run()
        {
            Logger.GetInstance().Log("Program started.");
            bool running = true;

            while (running)
            {
                ShowMenu();
                int choice = ReadNumber("Enter your choice (1-6): ", 1, 6);

                try
                {
                    if (choice == 1)
                    {
                        LoadData();
                    }
                    else if (choice == 2)
                    {
                        AnalyseData();
                    }
                    else if (choice == 3)
                    {
                        SearchData();
                    }
                    else if (choice == 4)
                    {
                        SortData();
                    }
                    else if (choice == 5)
                    {
                        ShowReport();
                    }
                    else
                    {
                        running = false;
                    }
                }
                catch (LoginDataException ex)
                {
                    Console.WriteLine("Data error: " + ex.Message);
                }
                catch (Exception ex)
                {
                    // last safety net so the program never crashes
                    Console.WriteLine("Something went wrong: " + ex.Message);
                    Logger.GetInstance().Log("UNEXPECTED ERROR: " + ex.Message);
                }
            }

            Logger.GetInstance().Log("Program closed.");
            Console.WriteLine("Goodbye.");
        }

        private void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("====== LOGIN SECURITY MONITORING SYSTEM ======");
            Console.WriteLine("1. Load login data");
            Console.WriteLine("2. Analyse login activity");
            Console.WriteLine("3. Search login attempts");
            Console.WriteLine("4. Sort login data");
            Console.WriteLine("5. View security report");
            Console.WriteLine("6. Exit");
        }

        // ---------- menu actions ----------

        private void LoadData()
        {
            Console.Write("File name (press Enter for logins.json): ");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                name = "logins.json";
            }

            string path = Path.IsPathRooted(name) ? name : Path.Combine(dataFolder, name);
            IRepository<LoginAttempt> repository = new JsonRepository<LoginAttempt>(path);

            int count = monitor.LoadData(repository);
            Console.WriteLine("Loaded " + count + " login attempts.");
            if (monitor.SkippedRecords > 0)
            {
                Console.WriteLine("Warning: " + monitor.SkippedRecords + " invalid record(s) were skipped.");
            }
        }

        private void AnalyseData()
        {
            if (monitor.Count == 0)
            {
                Console.WriteLine("Please load the login data first (option 1).");
                return;
            }

            int total = monitor.Analyse();
            Console.WriteLine("Analysis finished. " + total + " suspicious activities found.");
            Console.WriteLine("Choose option 5 to see the security report.");
        }

        private void SearchData()
        {
            if (monitor.Count == 0)
            {
                Console.WriteLine("Please load the login data first (option 1).");
                return;
            }

            Console.WriteLine("1. Search by username");
            Console.WriteLine("2. Search by IP address");
            int type = ReadNumber("Choose (1-2): ", 1, 2);

            List<LoginAttempt> results;
            if (type == 1)
            {
                string text = ReadText("Enter (part of) the username: ");
                results = monitor.SearchByUsername(text);
            }
            else
            {
                string ip = ReadText("Enter the full IP address: ");
                results = monitor.SearchByIp(ip);
            }

            if (results.Count == 0)
            {
                Console.WriteLine("No login attempts found.");
            }
            else
            {
                Console.WriteLine(results.Count + " login attempt(s) found:");
                PrintAttempts(results, 20);
            }
        }

        private void SortData()
        {
            if (monitor.Count == 0)
            {
                Console.WriteLine("Please load the login data first (option 1).");
                return;
            }

            Console.WriteLine("Sort by:");
            Console.WriteLine("1. Username");
            Console.WriteLine("2. Date and time");
            Console.WriteLine("3. Number of failed attempts");
            int field = ReadNumber("Choose (1-3): ", 1, 3);

            Console.WriteLine("1. Ascending");
            Console.WriteLine("2. Descending");
            int order = ReadNumber("Choose (1-2): ", 1, 2);

            string criteria = "username";
            if (field == 2)
            {
                criteria = "datetime";
            }
            else if (field == 3)
            {
                criteria = "failed";
            }

            monitor.SortBy(criteria, order == 1);
            Console.WriteLine("Sorted data:");
            PrintAttempts(monitor.GetAttempts(), 20);
        }

        private void ShowReport()
        {
            if (!monitor.IsAnalysed)
            {
                Console.WriteLine("Please load the data (option 1) and analyse it (option 2) first.");
                return;
            }

            foreach (string line in monitor.BuildReport())
            {
                Console.WriteLine(line);
            }
        }

        // ---------- helpers for input and output ----------

        // keeps asking until the user types a whole number between min and max
        private int ReadNumber(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string line = Console.ReadLine();

                if (line == null)
                {
                    return max;   // input ended (Ctrl+Z), so leave the menu
                }

                int number;
                if (int.TryParse(line.Trim(), out number) && number >= min && number <= max)
                {
                    return number;
                }
                Console.WriteLine("Invalid input. Please enter a number from " + min + " to " + max + ".");
            }
        }

        private string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string line = Console.ReadLine();

                if (line == null)
                {
                    return "";
                }
                if (!string.IsNullOrWhiteSpace(line))
                {
                    return line.Trim();
                }
                Console.WriteLine("Input cannot be empty.");
            }
        }

        private void PrintAttempts(List<LoginAttempt> list, int maxRows)
        {
            Console.WriteLine("Date and time       | Username   | IP address      | Result");
            Console.WriteLine("--------------------+------------+-----------------+--------");
            for (int i = 0; i < list.Count && i < maxRows; i++)
            {
                Console.WriteLine(list[i]);
            }
            if (list.Count > maxRows)
            {
                Console.WriteLine("... and " + (list.Count - maxRows) + " more.");
            }
        }
    }
}
