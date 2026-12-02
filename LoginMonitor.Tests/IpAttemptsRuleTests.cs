using System.Collections.Generic;
using LoginMonitor.Models;
using LoginMonitor.Rules;

namespace LoginMonitor.Tests
{
    [TestClass]
    public class IpAttemptsRuleTests
    {
        private readonly IpAttemptsRule rule = new IpAttemptsRule();

        // makes a list with the same IP address a number of times
        private List<LoginAttempt> AttemptsFromIp(string ip, int howMany)
        {
            List<LoginAttempt> list = new List<LoginAttempt>();
            for (int i = 0; i < howMany; i++)
            {
                list.Add(TestHelper.Make("user" + i, "2026-11-04 02:" + (10 + i) + ":00", ip, false));
            }
            return list;
        }

        [TestMethod]
        public void Check_ElevenAttemptsFromOneIp_IsFlagged()
        {
            List<string> result = rule.Check(AttemptsFromIp("198.51.100.77", 11));

            Assert.HasCount(1, result);
            Assert.Contains("198.51.100.77", result[0]);
            Assert.Contains("11 login attempts", result[0]);
        }

        [TestMethod]
        public void Check_ExactlyTenAttempts_IsNotFlagged()
        {
            Assert.HasCount(0, rule.Check(AttemptsFromIp("192.168.1.10", 10)));
        }

        [TestMethod]
        public void Check_AttemptsSpreadOverManyIps_AreNotFlagged()
        {
            List<LoginAttempt> list = new List<LoginAttempt>();
            list.AddRange(AttemptsFromIp("10.0.0.1", 6));
            list.AddRange(AttemptsFromIp("10.0.0.2", 6));

            Assert.HasCount(0, rule.Check(list));
        }
    }
}
