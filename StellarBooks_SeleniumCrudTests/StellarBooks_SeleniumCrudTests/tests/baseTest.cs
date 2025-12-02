using NUnit.Framework;
using OpenQA.Selenium;
using StellarBooks_SeleniumCrudTests.drivers;
using StellarBooks_SeleniumCrudTests.utils;

namespace StellarBooks_SeleniumCrudTests.tests
{
    public class BaseTest
    {
        protected IWebDriver? driver;
        protected string baseUrl = "file:///C:/Repository/DigitalLibraryProject/DigitalLibrary/client-vanilla";

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            ExtentManager.Init();
        }

        [SetUp]
        public void Setup()
        {
            driver = driverFactory.CreateDriver();

            string testName = TestContext.CurrentContext.Test.Name;
            ExtentManager.Log($"Iniciando test: {testName}");
        }

        [TearDown]
        public void TearDown()
        {
            string testName = TestContext.CurrentContext.Test.Name;
            var status = TestContext.CurrentContext.Result.Outcome.Status;
            var message = TestContext.CurrentContext.Result.Message;

            if (driver != null)
            {
                var screenshotPath = screenshotHelper.Capture(driver, testName);
                if (!string.IsNullOrEmpty(screenshotPath))
                    ExtentManager.AddScreenshot(screenshotPath);
            }

            if (status == NUnit.Framework.Interfaces.TestStatus.Passed)
                ExtentManager.Log($"✔ Test '{testName}' pasado.");
            else if (status == NUnit.Framework.Interfaces.TestStatus.Failed)
                ExtentManager.Log($"❌ Test '{testName}' fallado: {message}", false);
            else
                ExtentManager.Log($"⚠ Test '{testName}' finalizado con estado: {status}");

            try
            {
                driver?.Quit();
                driver?.Dispose();
            }
            catch { }
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            ExtentManager.Flush();
        }
    }
}
