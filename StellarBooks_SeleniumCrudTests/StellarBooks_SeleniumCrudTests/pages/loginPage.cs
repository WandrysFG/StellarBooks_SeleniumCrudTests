using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace StellarBooks_SeleniumCrudTests.pages
{
    public class LoginPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public LoginPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        private By EmailBy => By.Id("email");
        private By PasswordBy => By.Id("password");
        private By SubmitBy => By.CssSelector("#loginForm button[type='submit']");
        private By ErrorBy => By.CssSelector(".alert-danger");
        private By DashboardBy => By.CssSelector("body");

        public void GoTo(string url)
        {
            _driver.Navigate().GoToUrl(url);
        }

        public void Login(string email, string password)
        {
            _wait.Until(ExpectedConditions.ElementIsVisible(EmailBy)).Clear();
            _driver.FindElement(EmailBy).SendKeys(email);

            _wait.Until(ExpectedConditions.ElementIsVisible(PasswordBy)).Clear();
            _driver.FindElement(PasswordBy).SendKeys(password);

            _driver.FindElement(SubmitBy).Click();
        }



        public bool IsLoggedIn()
        {
            return _driver.Url.Contains("home");
        }

        public void WaitUntilLoggedIn()
        {
            _wait.Until(d => d.Url.Contains("home"));
        }

        public string GetError(int timeoutSeconds = 10)
        {
            try
            {
                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(timeoutSeconds));

                var alert = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(
                    By.CssSelector(".swal2-html-container")
                ));

                return alert.Text;
            }
            catch (WebDriverTimeoutException)
            {
                return "";
            }
        }

    }
}
