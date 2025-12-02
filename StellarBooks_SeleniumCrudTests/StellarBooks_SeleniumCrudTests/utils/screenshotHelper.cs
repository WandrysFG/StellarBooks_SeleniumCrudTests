using OpenQA.Selenium;

namespace StellarBooks_SeleniumCrudTests.utils
{
    public static class screenshotHelper
    {
        private static readonly string screenshotPath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "reports", "screenshots");

        public static string Capture(IWebDriver driver, string testName)
        {
            try
            {
                Directory.CreateDirectory(screenshotPath);

                string file = Path.Combine(
                    screenshotPath,
                    $"{testName}_{DateTime.Now:yyyyMMdd_HHmmss}.png"
                );

                var screenshot = ((ITakesScreenshot)driver).GetScreenshot();
                screenshot.SaveAsFile(file);

                return file;
            }
            catch
            {
                return "";
            }
        }
    }
}
