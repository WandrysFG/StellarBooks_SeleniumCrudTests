using NUnit.Framework;
using OpenQA.Selenium;
using StellarBooks_SeleniumCrudTests.pages;
using StellarBooks_SeleniumCrudTests.utils;

namespace StellarBooks_SeleniumCrudTests.tests
{
    public class LoginTests : BaseTest
    {

        [Test]
        public void Login_CaminoFeliz()
        {
            ExtentManager.Log("TEST CASE 1: Login con campos correctos");
            ExtentManager.Log("1. Abrir la página de login.");
            ExtentManager.Log("2. Ingresar correo válido.");
            ExtentManager.Log("3. Ingresar contraseña válida.");
            ExtentManager.Log("4. Hacer clic en 'Iniciar sesión'.");
            ExtentManager.Log("5. Esperar a que la página redirija a home.");

            var login = new LoginPage(driver!);
            login.GoTo(baseUrl + "/login.html");
            login.Login("wandrysferrand@gmail.com", "0123");

            login.WaitUntilLoggedIn();
            Assert.IsTrue(
                login.IsLoggedIn() && driver!.Url.Contains("home"),
                "El usuario no pudo iniciar sesión correctamente con credenciales válidas"
            );
        }

        [Test]
        public void Login_PruebaNegativa_CamposVacios()
        {
            ExtentManager.Log("TEST CASE 2: Login con campos vacíos");
            ExtentManager.Log("1. Abrir la página de login.");
            ExtentManager.Log("2. Dejar los campos de correo y contraseña vacíos.");
            ExtentManager.Log("3. Hacer clic en 'Iniciar sesión'.");

            var login = new LoginPage(driver!);
            login.GoTo(baseUrl + "/login.html");

            var emailInput = driver.FindElement(By.Id("email"));
            var passwordInput = driver.FindElement(By.Id("password"));

            login.Login("", "");

            bool isEmailValid = (bool)((IJavaScriptExecutor)driver)
                .ExecuteScript("return arguments[0].checkValidity();", emailInput);

            bool isPasswordValid = (bool)((IJavaScriptExecutor)driver)
                .ExecuteScript("return arguments[0].checkValidity();", passwordInput);

            Assert.IsFalse(isEmailValid, "El campo email debería ser inválido cuando está vacío");
            Assert.IsFalse(isPasswordValid, "El campo contraseña debería ser inválido cuando está vacío");
        }


        [Test]
        public void Login_Limite_CorreoLargo()
        {

            ExtentManager.Log("TEST CASE 3: Loguearse con correo demasiado largo");
            ExtentManager.Log("1. Abrir la página de login.");
            ExtentManager.Log("2. Ingresar un correo con más de 50 caracteres.");
            ExtentManager.Log("3. Ingresar cualquier contraseña.");
            ExtentManager.Log("4. Hacer clic en 'Iniciar sesión'.");

            var login = new LoginPage(driver!);
            login.GoTo(baseUrl + "/login.html");

            var longEmail = new string('a', 300) + "@mail.com";
            login.Login(longEmail, "any");

            var err = login.GetError();
            Assert.IsTrue(
                !string.IsNullOrEmpty(err) && err.Contains("El correo no puede superar 50 caracteres"),
                "No se mostró el mensaje de error esperado para correo demasiado largo"
            );
        }
    }
}