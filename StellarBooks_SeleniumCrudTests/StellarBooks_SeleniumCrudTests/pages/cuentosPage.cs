using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace StellarBooks_SeleniumCrudTests.pages
{
    public class cuentosPage
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        public cuentosPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        public void OpenCuentosTab()
        {
            driver.FindElement(By.Id("tales-tab")).Click();
            wait.Until(d => d.FindElement(By.Id("talesGrid")).Displayed);
        }

        public void ClickAddCuento()
        {
            driver.FindElement(By.Id("addTaleBtn")).Click();
            WaitForModal();
        }

        public void ClickEditCuento(string title)
        {
            var editBtn = WaitUntilEditButtonClickable(title);

            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", editBtn);

            try
            {
                editBtn.Click();
            }
            catch (ElementClickInterceptedException)
            {
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", editBtn);
            }

            WaitForModal();
        }

        private IWebElement WaitUntilEditButtonClickable(string title, int timeoutSeconds = 10)
        {
            var localWait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
            return localWait.Until(d =>
            {
                try
                {
                    var btn = d.FindElement(By.XPath($"//h5[text()='{title}']/ancestor::div[@class='card-body']//button[contains(@class,'edit-tale-btn')]"));
                    return (btn.Displayed && btn.Enabled) ? btn : null;
                }
                catch
                {
                    return null;
                }
            });
        }

        public void ClickSaveCuento()
        {
            driver.FindElement(By.Id("saveTaleBtn")).Click();
        }

        private void WaitForModal()
        {
            wait.Until(d =>
            {
                var modal = d.FindElement(By.Id("taleModal"));
                return modal.Displayed && modal.Enabled;
            });
        }

        public void FillCuentoForm(
            string title = "",
            string recommendedAge = "",
            string theme = "",
            string content = "",
            string coverImage = "https://via.ejemplo.com/150",
            string narrationAudio = "https://www.ejemplo.com/examples/mp3.mp3",
            string publicationDate = "",
            bool isAvailable = true)
        {
            WaitForModal();

            var titleInput = wait.Until(d => d.FindElement(By.Id("taleTitle")));
            titleInput.Clear(); titleInput.SendKeys(title);

            var ageInput = driver.FindElement(By.Id("taleRecommendedAge"));
            ageInput.Clear(); if (!string.IsNullOrEmpty(recommendedAge)) ageInput.SendKeys(recommendedAge);

            var themeInput = driver.FindElement(By.Id("taleTheme"));
            themeInput.Clear(); themeInput.SendKeys(theme);

            var contentInput = driver.FindElement(By.Id("taleContent"));
            contentInput.Clear(); contentInput.SendKeys(content);

            var coverInput = driver.FindElement(By.Id("taleCoverImage"));
            coverInput.Clear(); coverInput.SendKeys(coverImage);

            var audioInput = driver.FindElement(By.Id("taleNarrationAudio"));
            audioInput.Clear(); audioInput.SendKeys(narrationAudio);

            var dateInput = driver.FindElement(By.Id("talePublicationDate"));
            dateInput.Clear(); if (!string.IsNullOrEmpty(publicationDate)) dateInput.SendKeys(publicationDate);

            var checkbox = driver.FindElement(By.Id("taleIsAvailable"));
            if (checkbox.Selected != isAvailable) checkbox.Click();
        }

        public bool IsCuentoPresent(string title)
        {
            try
            {
                wait.Until(d => d.FindElements(By.XPath($"//h5[contains(text(), '{title}')]")).Count > 0);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void UpdateCuentoEdad(string recommendedAge)
        {
            WaitForModal();

            var ageInput = driver.FindElement(By.Id("taleRecommendedAge"));
            ageInput.Clear();
            ageInput.SendKeys(recommendedAge);
        }

    }
}
