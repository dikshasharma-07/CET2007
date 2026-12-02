using System.Collections.Generic;
using LoginMonitor.Models;
using LoginMonitor.Rules;

namespace LoginMonitor.Tests
{
    [TestClass]
    public class SuccessAfterFailuresRuleTests
    {
        private readonly SuccessAfterFailuresRule rule = new SuccessAfterFailuresRule();

        [TestMethod]
        public void Check_SuccessAfterThreeFailures_IsFlagged()
        {
            List<LoginAttempt> list = new List<LoginAttempt>
            {
                TestHelper.Make("eve", "2026-11-03 14:00:20", "198.51.100.20", false),
                TestHelper.Make("eve", "2026-11-03 14:01:15", "198.51.100.20", false),
                TestHelper.Make("eve", "2026-11-03 14:02:40", "198.51.100.20", false),
                TestHelper.Make("eve", "2026-11-03 14:05:00", "198.51.100.20", true)
            };

            List<string> result = rule.Check(list);

            Assert.HasCount(1, result);
            Assert.Contains("eve", result[0]);
            Assert.Contains("3 failed", result[0]);
        }

        [TestMethod]
        public void Check_SuccessAfterTwoFailures_IsNotFlagged()
        {
            List<LoginAttempt> list = new List<LoginAttempt>
            {
                TestHelper.Make("dave", "2026-11-03 11:05:00", "192.168.1.31", false),
                TestHelper.Make("dave", "2026-11-03 11:06:10", "192.168.1.31", false),
                TestHelper.Make("dave", "2026-11-03 11:08:00", "192.168.1.31", true)
            };

            Assert.HasCount(0, rule.Check(list));
        }

        [TestMethod]
        public void Check_FailuresAfterTheSuccess_AreNotFlagged()
        {
            List<LoginAttempt> list = new List<LoginAttempt>
            {
                TestHelper.Make("frank", "2026-11-03 15:03:00", "192.168.1.45", true),
                TestHelper.Make("frank", "2026-11-03 15:10:00", "192.168.1.45", false),
                TestHelper.Make("frank", "2026-11-03 15:11:30", "192.168.1.45", false),
                TestHelper.Make("frank", "2026-11-03 15:12:45", "192.168.1.45", false)
            };

            Assert.HasCount(0, rule.Check(list));
        }

        [TestMethod]
        public void Check_SuccessInTheMiddle_ResetsTheFailureCount()
        {
            List<LoginAttempt> list = new List<LoginAttempt>
            {
                TestHelper.Make("frank", "2026-11-03 15:00:10", "192.168.1.45", false),
                TestHelper.Make("frank", "2026-11-03 15:01:20", "192.168.1.45", false),
                TestHelper.Make("frank", "2026-11-03 15:03:00", "192.168.1.45", true),
                TestHelper.Make("frank", "2026-11-03 15:10:00", "192.168.1.45", false),
                TestHelper.Make("frank", "2026-11-03 15:11:30", "192.168.1.45", false),
                TestHelper.Make("frank", "2026-11-03 15:20:00", "192.168.1.45", true)
            };

            Assert.HasCount(0, rule.Check(list));
        }
    }
}
