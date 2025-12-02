using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace StellarBooks_SeleniumCrudTests.utils
{
    public static class ExtentManager
    {
        private static ExtentReports? _extent;
        private static ExtentTest? _currentTest;

        public static void Init()
        {
            if (_extent != null)
                return;

            string reportDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "reports");
            Directory.CreateDirectory(reportDir);

            string reportPath = Path.Combine(reportDir, "StellarBooks_TestReport.html");

            var spark = new ExtentSparkReporter(reportPath);
            _extent = new ExtentReports();
            _extent.AttachReporter(spark);
        }

        private static void EnsureTestCreated()
        {
            var testName = TestContext.CurrentContext.Test.Name;

            if (_currentTest == null || _currentTest.Model.Name != testName)
                _currentTest = _extent!.CreateTest(testName);
        }

        public static void Log(string message, bool success = true)
        {
            EnsureTestCreated();

            if (success)
                _currentTest!.Pass(message);
            else
                _currentTest!.Fail(message);
        }

        public static void Step(string description)
        {
            EnsureTestCreated();
            _currentTest!.Info($"🟦 STEP: {description}");
        }

        public static void AddScreenshot(string screenshotPath)
        {
            EnsureTestCreated();
            _currentTest!.AddScreenCaptureFromPath(screenshotPath);
        }

        public static void Flush()
        {
            _extent?.Flush();
        }
    }
}
