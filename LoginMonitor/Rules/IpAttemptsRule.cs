using System.Collections.Generic;
using LoginMonitor.Models;

namespace LoginMonitor.Rules
{
    // Rule 3: more than 10 login attempts from the same IP address
    public class IpAttemptsRule : SecurityRule
    {
        private const int Limit = 10;

        public IpAttemptsRule() : base("Too many attempts from one IP")
        {
        }

        public override List<string> Check(List<LoginAttempt> attempts)
        {
            // key = IP address, value = number of attempts (successful and failed)
            Dictionary<string, int> attemptCount = new Dictionary<string, int>();

            foreach (LoginAttempt attempt in attempts)
            {
                if (!attemptCount.ContainsKey(attempt.IpAddress))
                {
                    attemptCount[attempt.IpAddress] = 0;
                }
                attemptCount[attempt.IpAddress]++;
            }

            List<string> findings = new List<string>();
            List<string> ips = new List<string>(attemptCount.Keys);
            ips.Sort();

            foreach (string ip in ips)
            {
                if (attemptCount[ip] > Limit)
                {
                    findings.Add("IP address " + ip + " made " + attemptCount[ip] +
                                 " login attempts (more than " + Limit + " is flagged).");
                }
            }
            return findings;
        }
    }
}
