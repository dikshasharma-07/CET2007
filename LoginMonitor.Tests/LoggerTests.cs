using System.IO;
using LoginMonitor.Logging;

namespace LoginMonitor.Tests
{
    [TestClass]
    public class LoggerTests
    {
        [TestInitialize]
        public void Setup()
        {
            TestHelper.UseTempLog();
        }

        [TestMethod]
        public void GetInstance_CalledTwice_ReturnsTheSameObject()
        {
            Logger first = Logger.GetInstance();
            Logger second = Logger.GetInstance();

            Assert.AreSame(first, second);
        }

        [TestMethod]
        public void Log_WritesTheMessageToTheTextFile()
        {
            string path = TestHelper.TempFile("logger_test.txt");
            File.Delete(path);
            Logger.GetInstance().SetLogPath(path);

            Logger.GetInstance().Log("hello from the test");

            string text = File.ReadAllText(path);
            Assert.Contains("hello from the test", text);
        }

        [TestMethod]
        public void Log_CalledTwice_KeepsBothLines()
        {
            string path = TestHelper.TempFile("logger_two_lines.txt");
            File.Delete(path);
            Logger.GetInstance().SetLogPath(path);

            Logger.GetInstance().Log("first line");
            Logger.GetInstance().Log("second line");

            string[] lines = File.ReadAllLines(path);
            Assert.HasCount(2, lines);
        }
    }
}
