using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using StellarBooks_SeleniumCrudTests.pages;

namespace StellarBooks_SeleniumCrudTests.tests
{
    [TestFixture]
    public class cuentosTest : BaseTest
    {
        private LoginPage login;
        private cuentosPage cuentos;

        [SetUp]
        public void SetupTest()
        {
            login = new LoginPage(driver!);
            cuentos = new cuentosPage(driver!);

            login.GoTo(baseUrl + "/login.html");
            login.Login("wandrysferrand@gmail.com", "0123");
            login.WaitUntilLoggedIn();

            driver.Navigate().GoToUrl(baseUrl + "/index.html");
            cuentos.OpenCuentosTab();
        }

        [Test]
        public void Cuento_EditarCuento_CaminoFeliz()
        {
            TestContext.WriteLine("[TEST CASE] Editar cuento existente");
            TestContext.WriteLine("1. Loguearse correctamente");
            TestContext.WriteLine("2. Ingresar a la sección para administrar");
            TestContext.WriteLine("3. Abrir pestaña de cuentos");
            TestContext.WriteLine("4. Seleccionar el último cuento");
            TestContext.WriteLine("5. Hacer clic en Editar");
            TestContext.WriteLine("6. Modificar los campos");
            TestContext.WriteLine("7. Guardar los cambios");

            cuentos.OpenCuentosTab();

            var lastCuento = driver.FindElements(By.CssSelector("#talesGrid .card-body h5"));
            Assert.IsTrue(lastCuento.Count > 0, "No hay cuentos disponibles para editar");

            string originalTitle = lastCuento[^1].Text;

            cuentos.ClickEditCuento(originalTitle);
            cuentos.FillCuentoForm(
                title: originalTitle + " Editado",
                recommendedAge: "6",
                theme: "Fantasía",
                content: "Contenido editado"
            );
            cuentos.ClickSaveCuento();

            Assert.IsTrue(cuentos.IsCuentoPresent(originalTitle + " Editado"));
        }

        [Test]
        public void Cuento_EditarCuento_CamposVacios_NoPermiteGuardar()
        {
            TestContext.WriteLine("[TEST CASE] Al editar no permitir guardar con campos vacíos");
            TestContext.WriteLine("1. Iniciar sesión");
            TestContext.WriteLine("2. Hacer click en Administrar");
            TestContext.WriteLine("3. Abrir pestaña cuentos");
            TestContext.WriteLine("4. Seleccionar el último cuento");
            TestContext.WriteLine("5. Clic en Editar");
            TestContext.WriteLine("6. Borrar campos obligatorios");
            TestContext.WriteLine("7. Intentar guardar cambios");

            cuentos.OpenCuentosTab();

            var lastCuento = driver.FindElements(By.CssSelector("#talesGrid .card-body h5"));
            Assert.IsTrue(lastCuento.Count > 0, "No hay cuentos disponibles para editar");

            string originalTitle = lastCuento[^1].Text;

            cuentos.ClickEditCuento(originalTitle);
            cuentos.FillCuentoForm(
                title: "",
                recommendedAge: "",
                theme: "",
                content: "",
                coverImage: "",
                narrationAudio: ""
            );
            cuentos.ClickSaveCuento();

            Assert.IsTrue(cuentos.IsCuentoPresent(originalTitle), "No debería permitir guardar con campos vacíos");
        }

        [Test]
        public void Cuento_EditarCuento_EdadNegativa_NoPermiteGuardar()
        {
            TestContext.WriteLine("[TEST CASE] No permitir editar y guardar edad negativa");
            TestContext.WriteLine("1. Iniciar sesión");
            TestContext.WriteLine("2. Ir a Administrar");
            TestContext.WriteLine("3. Seleccionar el último cuento");
            TestContext.WriteLine("4. Clic en Editar");
            TestContext.WriteLine("5. Cambiar edad recomendada a -1");
            TestContext.WriteLine("6. Guardar cambios");

            cuentos.OpenCuentosTab();

            var allTitles = driver.FindElements(By.XPath("//h5[contains(@class,'card-title')]"));
            Assert.IsTrue(allTitles.Count > 0, "No hay cuentos disponibles para editar.");

            var lastCuentoTitle = allTitles.Last().Text;

            var lastEditBtn = driver.FindElement(By.XPath($"//h5[text()='{lastCuentoTitle}']/ancestor::div[@class='card-body']//button[contains(@class,'edit-tale-btn')]"));

            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", lastEditBtn);
            var waitClickable = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            waitClickable.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(lastEditBtn));

            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", lastEditBtn);

            var waitModal = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            waitModal.Until(d =>
            {
                var modal = d.FindElement(By.Id("taleModal"));
                return modal.Displayed && modal.Enabled;
            });

            cuentos.UpdateCuentoEdad("-1");

            cuentos.ClickSaveCuento();

            Assert.IsTrue(cuentos.IsCuentoPresent(lastCuentoTitle), "El cuento no debería guardarse con edad negativa.");
        }
    }
}