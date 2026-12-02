using System.Collections.Generic;
using LoginMonitor.Models;

namespace LoginMonitor.Rules
{
    // Rule 2: a successful login right after 3 or more failed attempts for the same user
    public class SuccessAfterFailuresRule : SecurityRule
    {
        private const int Limit = 3;

        public SuccessAfterFailuresRule() : base("Success after failed logins")
        {
        }

        public override List<string> Check(List<LoginAttempt> attempts)
        {
            // key = username, value = failed attempts in a row since the last success
            Dictionary<string, int> failsInRow = new Dictionary<string, int>();
            List<string> findings = new List<string>();

            // the login file is not always in time order, so I sort a copy by time first
            List<LoginAttempt> inOrder = new List<LoginAttempt>(attempts);
            inOrder.Sort();

            foreach (LoginAttempt attempt in inOrder)
            {
                if (!failsInRow.ContainsKey(attempt.Username))
                {
                    failsInRow[attempt.Username] = 0;
                }

                if (!attempt.Successful)
                {
                    failsInRow[attempt.Username]++;
                }
                else
                {
                    if (failsInRow[attempt.Username] >= Limit)
                    {
                        findings.Add("User '" + attempt.Username + "' logged in successfully at " +
                                     attempt.Timestamp.ToString("yyyy-MM-dd HH:mm:ss") + " after " +
                                     failsInRow[attempt.Username] + " failed attempts in a row.");
                    }
                    failsInRow[attempt.Username] = 0;
                }
            }
            return findings;
        }
    }
}
