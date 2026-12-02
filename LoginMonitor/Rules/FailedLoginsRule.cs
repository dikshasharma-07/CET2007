using System.Collections.Generic;
using LoginMonitor.Models;

namespace LoginMonitor.Rules
{
    // Rule 1: three or more failed login attempts for the same user
    public class FailedLoginsRule : SecurityRule
    {
        private const int Limit = 3;

        public FailedLoginsRule() : base("Repeated failed logins")
        {
        }

        public override List<string> Check(List<LoginAttempt> attempts)
        {
            // key = username, value = how many times the login failed
            Dictionary<string, int> failedCount = new Dictionary<string, int>();

            foreach (LoginAttempt attempt in attempts)
            {
                if (attempt.Successful)
                {
                    continue;
                }
                if (!failedCount.ContainsKey(attempt.Username))
                {
                    failedCount[attempt.Username] = 0;
                }
                failedCount[attempt.Username]++;
            }

            List<string> findings = new List<string>();
            List<string> names = new List<string>(failedCount.Keys);
            names.Sort();

            foreach (string name in names)
            {
                if (failedCount[name] >= Limit)
                {
                    findings.Add("User '" + name + "' had " + failedCount[name] +
                                 " failed login attempts (" + Limit + " or more is flagged).");
                }
            }
            return findings;
        }
    }
}
