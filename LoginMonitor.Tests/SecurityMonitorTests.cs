using System;
using System.Collections.Generic;
using LoginMonitor.Exceptions;
using LoginMonitor.Models;
using LoginMonitor.Services;

namespace LoginMonitor.Tests
{
    [TestClass]
    public class SecurityMonitorTests
    {
        private SecurityMonitor monitor;

        [TestInitialize]
        public void Setup()
        {
            TestHelper.UseTempLog();
            monitor = new SecurityMonitor();
        }

        // a small list of attempts used by the search and sort tests
        private List<LoginAttempt> SampleData()
        {
            return new List<LoginAttempt>
            {
                TestHelper.Make("carol", "2026-11-03 10:20:10", "192.168.1.22", false),
                TestHelper.Make("alice", "2026-11-03 08:55:00", "192.168.1.10", true),
                TestHelper.Make("bob", "2026-11-03 09:10:05", "203.0.113.50", false),
                TestHelper.Make("bob", "2026-11-03 09:11:20", "203.0.113.50", false),
                TestHelper.Make("alice", "2026-11-03 13:02:00", "192.168.1.10", true)
            };
        }

        // ---------- loading ----------

        [TestMethod]
        public void LoadData_ValidRecords_ReturnsTheCount()
        {
            int count = monitor.LoadData(new FakeRepository(SampleData()));

            Assert.AreEqual(5, count);
            Assert.AreEqual(5, monitor.Count);
        }

        [TestMethod]
        public void LoadData_InvalidRecords_AreSkipped()
        {
            List<LoginAttempt> data = SampleData();
            data.Add(TestHelper.Make("", "2026-11-03 12:00:00", "10.0.0.1", true));
            data.Add(TestHelper.Make("eve", "2026-11-03 12:00:00", "wrong-ip", true));

            int count = monitor.LoadData(new FakeRepository(data));

            Assert.AreEqual(5, count);
            Assert.AreEqual(2, monitor.SkippedRecords);
        }

        [TestMethod]
        public void LoadData_NoValidRecords_ThrowsLoginDataException()
        {
            List<LoginAttempt> data = new List<LoginAttempt>
            {
                TestHelper.Make("", "2026-11-03 12:00:00", "10.0.0.1", true)
            };

            Assert.Throws<LoginDataException>(() => monitor.LoadData(new FakeRepository(data)));
        }

        // ---------- analysing ----------

        [TestMethod]
        public void Analyse_WithoutData_ThrowsInvalidOperationException()
        {
            Assert.Throws<InvalidOperationException>(() => monitor.Analyse());
        }

        [TestMethod]
        public void Analyse_AttemptsInWrongOrder_FindsSuccessAfterFailures()
        {
            // the login file is NOT in time order: the success is listed first
            // but it really happened after the three failed attempts
            List<LoginAttempt> data = new List<LoginAttempt>
            {
                TestHelper.Make("zed", "2026-11-03 10:05:00", "10.0.0.9", true),
                TestHelper.Make("zed", "2026-11-03 10:00:00", "10.0.0.9", false),
                TestHelper.Make("zed", "2026-11-03 10:01:00", "10.0.0.9", false),
                TestHelper.Make("zed", "2026-11-03 10:02:00", "10.0.0.9", false)
            };
            monitor.LoadData(new FakeRepository(data));

            int total = monitor.Analyse();

            // 1 for "3 failed attempts" and 1 for "success after 3 failed attempts"
            Assert.AreEqual(2, total);
        }

        [TestMethod]
        public void Analyse_SampleData_SetsIsAnalysed()
        {
            monitor.LoadData(new FakeRepository(SampleData()));
            Assert.IsFalse(monitor.IsAnalysed);

            monitor.Analyse();

            Assert.IsTrue(monitor.IsAnalysed);
        }

        // ---------- searching ----------

        [TestMethod]
        public void SearchByUsername_PartOfNameIgnoringCase_FindsAllMatches()
        {
            monitor.LoadData(new FakeRepository(SampleData()));

            List<LoginAttempt> result = monitor.SearchByUsername("ALI");

            Assert.HasCount(2, result);
            Assert.AreEqual("alice", result[0].Username);
        }

        [TestMethod]
        public void SearchByUsername_UnknownName_ReturnsEmptyList()
        {
            monitor.LoadData(new FakeRepository(SampleData()));

            Assert.HasCount(0, monitor.SearchByUsername("zzz"));
        }

        [TestMethod]
        public void SearchByIp_ExactAddress_FindsOnlyThatIp()
        {
            monitor.LoadData(new FakeRepository(SampleData()));

            List<LoginAttempt> result = monitor.SearchByIp("203.0.113.50");

            Assert.HasCount(2, result);
            Assert.AreEqual("bob", result[0].Username);
        }

        // ---------- sorting ----------

        [TestMethod]
        public void SortBy_UsernameAscending_PutsNamesInAlphabeticalOrder()
        {
            monitor.LoadData(new FakeRepository(SampleData()));

            monitor.SortBy("username", true);

            List<LoginAttempt> sorted = monitor.GetAttempts();
            Assert.AreEqual("alice", sorted[0].Username);
            Assert.AreEqual("bob", sorted[2].Username);
            Assert.AreEqual("carol", sorted[4].Username);
        }

        [TestMethod]
        public void SortBy_DateTimeDescending_PutsNewestFirst()
        {
            monitor.LoadData(new FakeRepository(SampleData()));

            monitor.SortBy("datetime", false);

            List<LoginAttempt> sorted = monitor.GetAttempts();
            Assert.AreEqual(new DateTime(2026, 11, 3, 13, 2, 0), sorted[0].Timestamp);
            Assert.AreEqual(new DateTime(2026, 11, 3, 8, 55, 0), sorted[4].Timestamp);
        }

        [TestMethod]
        public void SortBy_FailedAttemptsDescending_PutsTheWorstUserFirst()
        {
            monitor.LoadData(new FakeRepository(SampleData()));

            monitor.SortBy("failed", false);

            // bob has 2 failed attempts, carol 1, alice 0
            List<LoginAttempt> sorted = monitor.GetAttempts();
            Assert.AreEqual("bob", sorted[0].Username);
            Assert.AreEqual("carol", sorted[2].Username);
            Assert.AreEqual("alice", sorted[4].Username);
        }

        [TestMethod]
        public void SortBy_UnknownCriteria_ThrowsArgumentException()
        {
            monitor.LoadData(new FakeRepository(SampleData()));

            Assert.Throws<ArgumentException>(() => monitor.SortBy("colour", true));
        }

        // ---------- report ----------

        [TestMethod]
        public void BuildReport_AfterAnalyse_ExplainsWhyUserWasFlagged()
        {
            List<LoginAttempt> data = new List<LoginAttempt>
            {
                TestHelper.Make("carol", "2026-11-03 10:20:10", "192.168.1.22", false),
                TestHelper.Make("carol", "2026-11-03 10:21:30", "192.168.1.22", false),
                TestHelper.Make("carol", "2026-11-03 10:23:05", "192.168.1.22", false)
            };
            monitor.LoadData(new FakeRepository(data));
            monitor.Analyse();

            string report = string.Join("\n", monitor.BuildReport());

            Assert.Contains("SECURITY REPORT", report);
            Assert.Contains("User 'carol' had 3 failed login attempts", report);
        }
    }
}
