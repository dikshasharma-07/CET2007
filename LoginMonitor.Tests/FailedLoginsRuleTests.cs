using System.Collections.Generic;
using LoginMonitor.Models;
using LoginMonitor.Rules;

namespace LoginMonitor.Tests
{
    [TestClass]
    public class FailedLoginsRuleTests
    {
        private readonly FailedLoginsRule rule = new FailedLoginsRule();

        [TestMethod]
        public void Check_ThreeFailedAttempts_IsFlagged()
        {
            List<LoginAttempt> list = new List<LoginAttempt>
            {
                TestHelper.Make("carol", "2026-11-03 10:20:10", "192.168.1.22", false),
                TestHelper.Make("carol", "2026-11-03 10:21:30", "192.168.1.22", false),
                TestHelper.Make("carol", "2026-11-03 10:23:05", "192.168.1.22", false)
            };

            List<string> result = rule.Check(list);

            Assert.HasCount(1, result);
            Assert.Contains("carol", result[0]);
            Assert.Contains("3 failed", result[0]);
        }

        [TestMethod]
        public void Check_TwoFailedAttempts_IsNotFlagged()
        {
            List<LoginAttempt> list = new List<LoginAttempt>
            {
                TestHelper.Make("dave", "2026-11-03 11:05:00", "192.168.1.31", false),
                TestHelper.Make("dave", "2026-11-03 11:06:10", "192.168.1.31", false)
            };

            Assert.HasCount(0, rule.Check(list));
        }

        [TestMethod]
        public void Check_SuccessfulLoginsAreNotCounted()
        {
            List<LoginAttempt> list = new List<LoginAttempt>
            {
                TestHelper.Make("alice", "2026-11-03 08:00:00", "192.168.1.10", true),
                TestHelper.Make("alice", "2026-11-03 09:00:00", "192.168.1.10", true),
                TestHelper.Make("alice", "2026-11-03 10:00:00", "192.168.1.10", true),
                TestHelper.Make("alice", "2026-11-03 11:00:00", "192.168.1.10", false)
            };

            Assert.HasCount(0, rule.Check(list));
        }

        [TestMethod]
        public void Check_FailuresOfDifferentUsers_AreNotAddedTogether()
        {
            List<LoginAttempt> list = new List<LoginAttempt>
            {
                TestHelper.Make("bob", "2026-11-03 09:00:00", "10.0.0.1", false),
                TestHelper.Make("carol", "2026-11-03 09:01:00", "10.0.0.1", false),
                TestHelper.Make("dave", "2026-11-03 09:02:00", "10.0.0.1", false)
            };

            Assert.HasCount(0, rule.Check(list));
        }
    }
}
