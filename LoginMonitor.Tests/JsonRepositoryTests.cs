using System.Collections.Generic;
using System.IO;
using LoginMonitor.Exceptions;
using LoginMonitor.Models;
using LoginMonitor.Storage;

namespace LoginMonitor.Tests
{
    [TestClass]
    public class JsonRepositoryTests
    {
        [TestMethod]
        public void LoadAll_MissingFile_ThrowsLoginDataException()
        {
            JsonRepository<LoginAttempt> repo = new JsonRepository<LoginAttempt>(TestHelper.TempFile("does_not_exist.json"));

            Assert.Throws<LoginDataException>(() => repo.LoadAll());
        }

        [TestMethod]
        public void LoadAll_MalformedJson_ThrowsLoginDataException()
        {
            string path = TestHelper.TempFile("malformed.json");
            File.WriteAllText(path, "[ { \"Username\": \"bob\", ");
            JsonRepository<LoginAttempt> repo = new JsonRepository<LoginAttempt>(path);

            LoginDataException ex = Assert.Throws<LoginDataException>(() => repo.LoadAll());

            Assert.Contains("malformed", ex.Message);
        }

        [TestMethod]
        public void LoadAll_EmptyFile_ThrowsLoginDataException()
        {
            string path = TestHelper.TempFile("empty.json");
            File.WriteAllText(path, "");
            JsonRepository<LoginAttempt> repo = new JsonRepository<LoginAttempt>(path);

            Assert.Throws<LoginDataException>(() => repo.LoadAll());
        }

        [TestMethod]
        public void SaveAll_ThenLoadAll_ReturnsTheSameData()
        {
            string path = TestHelper.TempFile("roundtrip.json");
            JsonRepository<LoginAttempt> repo = new JsonRepository<LoginAttempt>(path);
            List<LoginAttempt> data = new List<LoginAttempt>
            {
                TestHelper.Make("alice", "2026-11-03 08:55:00", "192.168.1.10", true),
                TestHelper.Make("bob", "2026-11-03 09:10:05", "203.0.113.50", false)
            };

            repo.SaveAll(data);
            List<LoginAttempt> loaded = repo.LoadAll();

            Assert.HasCount(2, loaded);
            Assert.AreEqual("bob", loaded[1].Username);
            Assert.AreEqual("203.0.113.50", loaded[1].IpAddress);
            Assert.IsFalse(loaded[1].Successful);
            Assert.AreEqual(data[0].Timestamp, loaded[0].Timestamp);
        }

        [TestMethod]
        public void LoadAll_ProvidedJsonText_ReadsAllFourFields()
        {
            string path = TestHelper.TempFile("one_record.json");
            File.WriteAllText(path, "[ { \"Username\": \"grace\", \"Timestamp\": \"2026-11-03T16:30:00\", \"IpAddress\": \"192.168.1.60\", \"Successful\": true } ]");
            JsonRepository<LoginAttempt> repo = new JsonRepository<LoginAttempt>(path);

            List<LoginAttempt> loaded = repo.LoadAll();

            Assert.HasCount(1, loaded);
            Assert.AreEqual("grace", loaded[0].Username);
            Assert.IsTrue(loaded[0].Successful);
            Assert.IsTrue(loaded[0].IsValid());
        }
    }
}
