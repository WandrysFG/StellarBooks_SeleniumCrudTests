using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace StellarBooks_SeleniumCrudTests.pages
{
    public class usuariosPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public usuariosPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        private By UsersTabBy => By.Id("users-tab");
        private By BtnCrearBy => By.Id("addUserBtn");
        private By NombreBy => By.Id("userFirstName");
        private By ApellidoBy => By.Id("userLastName");
        private By EmailBy => By.Id("userEmail");
        private By TipoBy => By.Id("userType");
        private By PasswordBy => By.Id("userPassword");
        private By GuardarBy => By.Id("saveUserBtn");
        private By TableRowsBy => By.CssSelector("#usersTableBody tr");
        private By UserModalBy => By.Id("userModal");

        public void OpenUsersTab()
        {
            _wait.Until(ExpectedConditions.ElementToBeClickable(UsersTabBy)).Click();
            _wait.Until(ExpectedConditions.ElementIsVisible(BtnCrearBy));
        }

        public void ClickAddUserButton()
        {
            _wait.Until(ExpectedConditions.ElementToBeClickable(BtnCrearBy)).Click();
            _wait.Until(ExpectedConditions.ElementIsVisible(UserModalBy));
        }

        public void FillUserForm(string nombre, string apellido, string email, string tipo, string password)
        {
            _driver.FindElement(NombreBy).Clear();
            _driver.FindElement(NombreBy).SendKeys(nombre);

            _driver.FindElement(ApellidoBy).Clear();
            _driver.FindElement(ApellidoBy).SendKeys(apellido);

            _driver.FindElement(EmailBy).Clear();
            _driver.FindElement(EmailBy).SendKeys(email);

            if (!string.IsNullOrEmpty(tipo))
            {
                var tipoSelect = new SelectElement(_driver.FindElement(TipoBy));
                tipoSelect.SelectByValue(tipo);
            }

            _driver.FindElement(PasswordBy).Clear();
            _driver.FindElement(PasswordBy).SendKeys(password);
        }

        public void ClickSaveUserButton()
        {
            _driver.FindElement(GuardarBy).Click();
            try
            {
                _wait.Until(ExpectedConditions.InvisibilityOfElementLocated(UserModalBy));
            }
            catch { }
        }

        public void CreateUser(string nombre, string apellido, string email, string tipo, string password)
        {
            _wait.Until(ExpectedConditions.ElementToBeClickable(BtnCrearBy)).Click();

            _wait.Until(ExpectedConditions.ElementIsVisible(NombreBy)).Clear();
            _driver.FindElement(NombreBy).SendKeys(nombre);

            _driver.FindElement(ApellidoBy).Clear();
            _driver.FindElement(ApellidoBy).SendKeys(apellido);

            _driver.FindElement(EmailBy).Clear();
            _driver.FindElement(EmailBy).SendKeys(email);

            var tipoSelect = new SelectElement(_driver.FindElement(TipoBy));
            tipoSelect.SelectByValue(tipo);

            _driver.FindElement(PasswordBy).Clear();
            _driver.FindElement(PasswordBy).SendKeys(password);

            _driver.FindElement(GuardarBy).Click();

            _wait.Until(ExpectedConditions.InvisibilityOfElementLocated(GuardarBy));
        }

        public List<string> GetAllNames()
        {
            var rows = _driver.FindElements(TableRowsBy);
            return rows.Select(r => r.FindElements(By.TagName("td"))[1].Text.Trim()).ToList();
        }

        public bool ExistsInTable(string nombre)
        {
            return GetAllNames().Any(n => n.Equals(nombre, StringComparison.OrdinalIgnoreCase));
        }

        public bool IsUserModalVisible()
        {
            try
            {
                return _driver.FindElement(UserModalBy).Displayed;
            }
            catch
            {
                return false;
            }
        }

        public string GetModalErrorText()
        {
            try
            {
                var error = _driver.FindElement(By.CssSelector(".swal2-html-container, .invalid-feedback"));
                return error.Text;
            }
            catch
            {
                return "";
            }
        }

        public void ClearAllUsers()
        {
            while (_driver.FindElements(TableRowsBy).Count > 0)
            {
                var row = _driver.FindElements(TableRowsBy).First();
                var deleteBtn = row.FindElement(By.CssSelector(".btnEliminar"));
                deleteBtn.Click();
                _wait.Until(ExpectedConditions.StalenessOf(row));
            }
        }
    }
}
