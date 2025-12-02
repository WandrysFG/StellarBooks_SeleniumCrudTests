using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace StellarBooks_SeleniumCrudTests.drivers
{
    public static class driverFactory
    {
        public static IWebDriver CreateDriver(bool headless = false)
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-infobars");
            options.AddArgument("--disable-notifications");
            options.AddArgument("--no-sandbox");
            if (headless) options.AddArgument("--headless=new");

            return new ChromeDriver(options);
        }
    }
}