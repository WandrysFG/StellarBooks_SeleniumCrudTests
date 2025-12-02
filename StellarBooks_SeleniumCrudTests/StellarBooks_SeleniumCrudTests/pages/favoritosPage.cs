using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace StellarBooks_SeleniumCrudTests.pages
{
    public class favoritosPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public favoritosPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        public void OpenFavoritesTab()
        {
            var tab = driver.FindElement(By.Id("favorites-tab"));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", tab);
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", tab);
            wait.Until(d => d.FindElement(By.Id("favoritesTableBody")).Displayed);
        }

        public List<IWebElement> GetAllFavorites()
        {
            return driver.FindElements(By.CssSelector("#favoritesTableBody tr")).ToList();
        }

        public int GetLastFavoriteId()
        {
            var rows = GetAllFavorites();
            if (!rows.Any()) throw new Exception("No hay favoritos disponibles.");
            var lastRow = rows.Last();
            return int.Parse(lastRow.FindElement(By.CssSelector("td:first-child")).Text);
        }

        public bool IsFavoritePresent(int id)
        {
            return GetAllFavorites().Any(r => r.FindElement(By.CssSelector("td:first-child")).Text == id.ToString());
        }

        public void DeleteFavorite(int index = -1)
        {
            var buttons = driver.FindElements(By.CssSelector(".delete-favorite-btn"));
            if (!buttons.Any()) throw new Exception("No hay botones de eliminar disponibles.");

            var btn = index >= 0 ? buttons[index] : buttons.Last();

            wait.Until(d => GetAllFavorites().Count <= buttons.Count);

            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", btn);
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", btn);

            var confirmBtn = wait.Until(d => d.FindElement(By.CssSelector(".swal2-popup .swal2-confirm")));
            confirmBtn.Click();

            wait.Until(d => GetAllFavorites().Count < buttons.Count);
        }


        public void CancelDeleteFavorite(int index = -1)
        {
            var buttons = driver.FindElements(By.CssSelector(".delete-favorite-btn"));
            if (!buttons.Any()) throw new Exception("No hay botones de eliminar disponibles.");

            var btn = index >= 0 ? buttons[index] : buttons.Last();
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", btn);
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", btn);

            var cancelBtn = wait.Until(d => d.FindElement(By.CssSelector(".swal2-popup .swal2-cancel")));
            cancelBtn.Click();

            wait.Until(d => GetAllFavorites().Count == buttons.Count);
        }


    }
}
