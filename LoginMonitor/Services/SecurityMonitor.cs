using System;
using System.Collections.Generic;
using LoginMonitor.Exceptions;
using LoginMonitor.Logging;
using LoginMonitor.Models;
using LoginMonitor.Rules;
using LoginMonitor.Storage;

namespace LoginMonitor.Services
{
    // Main logic of the program: load data, analyse it with the rules,
    // search it, sort it and build the security report.
    public class SecurityMonitor
    {
        private List<LoginAttempt> attempts = new List<LoginAttempt>();
        private readonly List<SecurityRule> rules = new List<SecurityRule>();

        // key = rule name, value = the problems that rule found
        private Dictionary<string, List<string>> findings = new Dictionary<string, List<string>>();
        private bool analysed = false;
        private int skippedRecords = 0;

        public SecurityMonitor()
        {
            // a list of the parent type holds the three different rules
            rules.Add(new FailedLoginsRule());
            rules.Add(new SuccessAfterFailuresRule());
            rules.Add(new IpAttemptsRule());
        }

        public int Count
        {
            get { return attempts.Count; }
        }

        public int SkippedRecords
        {
            get { return skippedRecords; }
        }

        public bool IsAnalysed
        {
            get { return analysed; }
        }

        // gives back a copy so other classes cannot change my list
        public List<LoginAttempt> GetAttempts()
        {
            return new List<LoginAttempt>(attempts);
        }

        // ---------- loading ----------

        // loads the login attempts and skips the records that are not valid
        public int LoadData(IRepository<LoginAttempt> repository)
        {
            Logger logger = Logger.GetInstance();
            List<LoginAttempt> loaded;

            try
            {
                loaded = repository.LoadAll();
            }
            catch (LoginDataException ex)
            {
                logger.Log("LOAD ERROR: " + ex.Message);
                throw;   // the menu shows the message to the user
            }

            List<LoginAttempt> good = new List<LoginAttempt>();
            int skipped = 0;
            foreach (LoginAttempt item in loaded)
            {
                if (item != null && item.IsValid())
                {
                    good.Add(item);
                }
                else
                {
                    skipped++;
                    logger.Log("Invalid login record skipped (missing username, bad IP address or bad date).");
                }
            }

            if (good.Count == 0)
            {
                logger.Log("LOAD ERROR: the file has no valid login records.");
                throw new LoginDataException("The file has no valid login records.");
            }

            attempts = good;
            skippedRecords = skipped;
            analysed = false;
            findings = new Dictionary<string, List<string>>();
            logger.Log("Loaded " + good.Count + " login attempts (" + skipped + " invalid skipped).");
            return good.Count;
        }

        // ---------- analysing ----------

        // runs every rule and stores what they found, returns the number of problems
        public int Analyse()
        {
            if (attempts.Count == 0)
            {
                throw new InvalidOperationException("No login data is loaded.");
            }

            Logger logger = Logger.GetInstance();
            findings = new Dictionary<string, List<string>>();
            int total = 0;

            foreach (SecurityRule rule in rules)
            {
                // same call for every rule, but each rule does its own check (polymorphism)
                List<string> found = rule.Check(attempts);
                findings[rule.Name] = found;
                total += found.Count;

                foreach (string message in found)
                {
                    logger.Log("FLAGGED [" + rule.Name + "] " + message);
                }
            }

            analysed = true;
            logger.Log("Analysis finished: " + total + " suspicious activities found in " + attempts.Count + " attempts.");
            return total;
        }

        // ---------- searching (linear search) ----------

        // checks every attempt from the start to the end of the list
        public List<LoginAttempt> SearchByUsername(string text)
        {
            List<LoginAttempt> results = new List<LoginAttempt>();
            string wanted = text.Trim().ToLower();

            for (int i = 0; i < attempts.Count; i++)
            {
                if (attempts[i].Username.ToLower().Contains(wanted))
                {
                    results.Add(attempts[i]);
                }
            }

            Logger.GetInstance().Log("Search by username '" + text + "': " + results.Count + " result(s).");
            return results;
        }

        public List<LoginAttempt> SearchByIp(string ip)
        {
            List<LoginAttempt> results = new List<LoginAttempt>();
            string wanted = ip.Trim();

            for (int i = 0; i < attempts.Count; i++)
            {
                if (attempts[i].IpAddress == wanted)
                {
                    results.Add(attempts[i]);
                }
            }

            Logger.GetInstance().Log("Search by IP '" + ip + "': " + results.Count + " result(s).");
            return results;
        }

        // ---------- sorting (bubble sort) ----------

        // criteria is "username", "datetime" or "failed"
        public void SortBy(string criteria, bool ascending)
        {
            if (criteria != "username" && criteria != "datetime" && criteria != "failed")
            {
                throw new ArgumentException("Unknown sort criteria: " + criteria);
            }

            Dictionary<string, int> failedCount = CountFailedPerUser();
            int n = attempts.Count;

            // bubble sort: compare neighbours and swap them if they are in the wrong order
            for (int pass = 0; pass < n - 1; pass++)
            {
                bool swapped = false;
                for (int i = 0; i < n - 1 - pass; i++)
                {
                    int result = Compare(attempts[i], attempts[i + 1], criteria, failedCount);
                    bool wrongOrder = ascending ? result > 0 : result < 0;

                    if (wrongOrder)
                    {
                        LoginAttempt temp = attempts[i];
                        attempts[i] = attempts[i + 1];
                        attempts[i + 1] = temp;
                        swapped = true;
                    }
                }
                if (!swapped)
                {
                    break;   // already sorted, stop early
                }
            }

            Logger.GetInstance().Log("Sorted " + n + " attempts by " + criteria + (ascending ? " (ascending)." : " (descending)."));
        }

        private int Compare(LoginAttempt a, LoginAttempt b, string criteria, Dictionary<string, int> failedCount)
        {
            if (criteria == "username")
            {
                int byName = string.Compare(a.Username, b.Username, StringComparison.OrdinalIgnoreCase);
                if (byName != 0)
                {
                    return byName;
                }
                return a.Timestamp.CompareTo(b.Timestamp);
            }

            if (criteria == "datetime")
            {
                return a.Timestamp.CompareTo(b.Timestamp);
            }

            // criteria == "failed": compare how many failed attempts the user has
            int byFailed = failedCount[a.Username].CompareTo(failedCount[b.Username]);
            if (byFailed != 0)
            {
                return byFailed;
            }
            return string.Compare(a.Username, b.Username, StringComparison.OrdinalIgnoreCase);
        }

        // key = username, value = number of failed attempts of that user
        public Dictionary<string, int> CountFailedPerUser()
        {
            Dictionary<string, int> failedCount = new Dictionary<string, int>();
            foreach (LoginAttempt attempt in attempts)
            {
                if (!failedCount.ContainsKey(attempt.Username))
                {
                    failedCount[attempt.Username] = 0;
                }
                if (!attempt.Successful)
                {
                    failedCount[attempt.Username]++;
                }
            }
            return failedCount;
        }

        // ---------- report ----------

        // returns the lines of the security report
        public List<string> BuildReport()
        {
            List<string> lines = new List<string>();
            lines.Add("========== SECURITY REPORT ==========");
            lines.Add("Login attempts analysed: " + attempts.Count);

            int total = 0;
            foreach (List<string> list in findings.Values)
            {
                total += list.Count;
            }
            lines.Add("Suspicious activities found: " + total);

            foreach (string ruleName in findings.Keys)
            {
                lines.Add("");
                lines.Add("Rule: " + ruleName + " (" + findings[ruleName].Count + " found)");
                if (findings[ruleName].Count == 0)
                {
                    lines.Add("   Nothing flagged.");
                }
                for (int i = 0; i < findings[ruleName].Count; i++)
                {
                    lines.Add("   " + (i + 1) + ". " + findings[ruleName][i]);
                }
            }
            return lines;
        }
    }
}
