using System;
using System.Collections.Generic;
using System.IO;
using LoginMonitor.Logging;
using LoginMonitor.Models;
using LoginMonitor.Storage;

namespace LoginMonitor.Tests
{
    // small helper methods used by many tests
    public static class TestHelper
    {
        // makes a login attempt from simple text values
        public static LoginAttempt Make(string user, string time, string ip, bool ok)
        {
            return new LoginAttempt(user, DateTime.Parse(time), ip, ok);
        }

        // the tests write to a temp log so the real log file stays clean
        public static void UseTempLog()
        {
            string path = Path.Combine(Path.GetTempPath(), "loginmonitor_tests", "test_log.txt");
            Logger.GetInstance().SetLogPath(path);
        }

        public static string TempFile(string name)
        {
            string folder = Path.Combine(Path.GetTempPath(), "loginmonitor_tests");
            Directory.CreateDirectory(folder);
            return Path.Combine(folder, name);
        }
    }

    // a fake data store that keeps the list in memory (no file needed)
    public class FakeRepository : IRepository<LoginAttempt>
    {
        private readonly List<LoginAttempt> items;

        public FakeRepository(List<LoginAttempt> items)
        {
            this.items = items;
        }

        public List<LoginAttempt> LoadAll()
        {
            return items;
        }

        public void SaveAll(List<LoginAttempt> data)
        {
        }
    }
}
