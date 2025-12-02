using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace StellarBooks_SeleniumCrudTests.pages
{
    public class ActividadesPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public ActividadesPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        private By BtnCrearBy => By.Id("addActivityBtn");
        private By StorySelectBy => By.Id("activityStoryId");
        private By DescriptionBy => By.Id("activityDescription");
        private By MultimediaBy => By.Id("activityMultimediaUrl");
        private By BtnGuardarBy => By.Id("saveActivityBtn");

        private By ActivitiesTabBy => By.Id("activities");
        private By ActivitiesTabButtonBy => By.Id("activities-tab");
        private By ActivitiesTableBodyBy => By.Id("activitiesTableBody");
        private By EmptyStateBy => By.Id("emptyActivitiesState");
        private By ActivitiesStatusBy => By.Id("activitiesStatus");

        public void GoTo(string baseUrl)
        {
            _driver.Navigate().GoToUrl(baseUrl + "/index.html");
            _wait.Until(ExpectedConditions.ElementIsVisible(ActivitiesTabBy));
        }

        public void OpenActividadesTab()
        {
            _wait.Until(ExpectedConditions.ElementToBeClickable(ActivitiesTabButtonBy)).Click();
            _wait.Until(ExpectedConditions.ElementIsVisible(ActivitiesTableBodyBy));
        }

        private By DescriptionInTableBy(string description) =>
            By.XPath($"//tbody[@id='activitiesTableBody']//td[contains(text(), '{description}')]");

        public bool HasRecords(string v)
        {
            try
            {
                _wait.Until(ExpectedConditions.ElementExists(By.CssSelector("#activitiesTableBody tr")));
                return true;
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        public bool IsEmptyStateVisible()
        {
            try
            {
                return _driver.FindElement(EmptyStateBy).Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        public bool HasErrorMessage()
        {
            try
            {
                var element = _driver.FindElement(ActivitiesStatusBy);
                return element.Displayed && !string.IsNullOrEmpty(element.Text);
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        public void CreateActividad(string storyId, string description, string multimediaUrl = "")
        {
            _wait.Until(ExpectedConditions.ElementToBeClickable(BtnCrearBy)).Click();

            _wait.Until(ExpectedConditions.ElementIsVisible(StorySelectBy)).SendKeys(storyId);
            _driver.FindElement(DescriptionBy).SendKeys(description);

            if (!string.IsNullOrEmpty(multimediaUrl))
            {
                _driver.FindElement(MultimediaBy).SendKeys(multimediaUrl);
            }

            _driver.FindElement(BtnGuardarBy).Click();
            _wait.Until(ExpectedConditions.InvisibilityOfElementLocated(BtnGuardarBy));
        }

        private By ActivityTypeFilterBy => By.Id("activityTypeFilter");
        private By SortByDropdownBy => By.Id("activitySortBy");
        private By ClearFiltersBtnBy => By.Id("clearActivityFilters");
        private By ActivitiesCountBy => By.Id("activitiesCount");

        public void SelectActivityTypeFilter(string type)
        {
            var dropdown = _wait.Until(ExpectedConditions.ElementIsVisible(ActivityTypeFilterBy));
            new SelectElement(dropdown).SelectByValue(type);
        }

        public void SelectSortBy(string value)
        {
            var dropdown = _wait.Until(ExpectedConditions.ElementIsVisible(SortByDropdownBy));
            new SelectElement(dropdown).SelectByValue(value);
        }

        public void WaitForActivitiesTableUpdate()
        {
            _wait.Until(ExpectedConditions.ElementExists(ActivitiesTableBodyBy));
        }

        public void ClearFilters()
        {
            _wait.Until(ExpectedConditions.ElementToBeClickable(ClearFiltersBtnBy)).Click();
        }

        public int GetTotalActivitiesCount()
        {
            var text = _driver.FindElement(ActivitiesCountBy).Text;
            return int.Parse(text.Split('/')[1].Trim());
        }

        public int CurrentRecordsCount()
        {
            var text = _driver.FindElement(ActivitiesCountBy).Text;
            return int.Parse(text.Split('/')[0].Trim());
        }

        public bool BadgeShowsFullCount()
        {
            var text = _driver.FindElement(ActivitiesCountBy).Text;
            var parts = text.Split('/');
            return parts[0].Trim() == parts[1].Trim();
        }

        public bool ContainsEmptyTableMessage()
        {
            return _driver.PageSource.Contains("No hay actividades disponibles");
        }

        public bool EmptyStateVisible()
        {
            try
            {
                return _driver.FindElement(By.Id("emptyActivitiesState")).Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }


    }
}
