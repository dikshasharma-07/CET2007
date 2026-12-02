using System;
using LoginMonitor.Models;

namespace LoginMonitor.Tests
{
    [TestClass]
    public class LoginAttemptTests
    {
        [TestMethod]
        public void Constructor_SetsAllProperties()
        {
            LoginAttempt a = TestHelper.Make("alice", "2026-11-03 08:55:00", "192.168.1.10", true);

            Assert.AreEqual("alice", a.Username);
            Assert.AreEqual("192.168.1.10", a.IpAddress);
            Assert.IsTrue(a.Successful);
            Assert.AreEqual(new DateTime(2026, 11, 3, 8, 55, 0), a.Timestamp);
        }

        [TestMethod]
        public void IsValid_GoodRecord_ReturnsTrue()
        {
            LoginAttempt a = TestHelper.Make("alice", "2026-11-03 08:55:00", "192.168.1.10", true);

            Assert.IsTrue(a.IsValid());
        }

        [TestMethod]
        public void IsValid_EmptyUsername_ReturnsFalse()
        {
            LoginAttempt a = TestHelper.Make("", "2026-11-03 08:55:00", "192.168.1.10", true);

            Assert.IsFalse(a.IsValid());
        }

        [TestMethod]
        public void IsValid_BadIpAddress_ReturnsFalse()
        {
            LoginAttempt a = TestHelper.Make("alice", "2026-11-03 08:55:00", "not-an-ip", true);

            Assert.IsFalse(a.IsValid());
        }

        [TestMethod]
        public void IsValid_DefaultDate_ReturnsFalse()
        {
            LoginAttempt a = new LoginAttempt("alice", default(DateTime), "192.168.1.10", true);

            Assert.IsFalse(a.IsValid());
        }

        [TestMethod]
        public void ToString_ShowsResultText()
        {
            LoginAttempt ok = TestHelper.Make("alice", "2026-11-03 08:55:00", "192.168.1.10", true);
            LoginAttempt bad = TestHelper.Make("bob", "2026-11-03 09:10:05", "203.0.113.50", false);

            Assert.Contains("SUCCESS", ok.ToString());
            Assert.Contains("FAILED", bad.ToString());
        }
    }
}
