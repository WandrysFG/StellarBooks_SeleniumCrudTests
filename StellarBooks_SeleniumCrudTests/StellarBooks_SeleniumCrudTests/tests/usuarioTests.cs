using StellarBooks_SeleniumCrudTests.pages;

namespace StellarBooks_SeleniumCrudTests.tests
{
    public class UsuarioTests : BaseTest
    {
        private LoginPage login;
        private usuariosPage usuarios;

        [SetUp]
        public void SetupTest()
        {
            login = new LoginPage(driver!);
            usuarios = new usuariosPage(driver!);

            login.GoTo(baseUrl + "/login.html");
            login.Login("wandrysferrand@gmail.com", "0123");
            login.WaitUntilLoggedIn();

            driver.Navigate().GoToUrl(baseUrl + "/index.html");
            usuarios.OpenUsersTab();
        }

        [Test]
        public void Usuario_CrearUsuario_CaminoFeliz()
        {
            TestContext.WriteLine("[TEST CASE] Crear un usuario con todos los datos válidos");
            TestContext.WriteLine("1. Iniciar sesión como administrador");
            TestContext.WriteLine("2. Acceder a la sección administrativa");
            TestContext.WriteLine("3. Abrir pestaña Usuarios");
            TestContext.WriteLine("4. Hacer clic en Nuevo Usuario");
            TestContext.WriteLine("5. Completar todos los campos correctamente");
            TestContext.WriteLine("6. Hacer clic en Guardar");

            string nombre = "AutoUser_" + Guid.NewGuid().ToString("N").Substring(0, 6);
            string apellido = "Test";
            string email = $"auto_{Guid.NewGuid().ToString("N").Substring(0, 6)}@test.com";
            string tipo = "Admin";
            string password = "1234";

            usuarios.CreateUser(nombre, apellido, email, tipo, password);

            Assert.IsTrue(usuarios.ExistsInTable(nombre), $"El usuario '{nombre}' no se encuentra en la tabla después de crear");
        }

        [Test]
        public void Usuario_CrearUsuario_Negativo()
        {
            TestContext.WriteLine("[TEST CASE] Validar que no se pueda crear un usuario si faltan campos obligatorios");
            TestContext.WriteLine("1. Iniciar sesión como administrador");
            TestContext.WriteLine("2. Acceder a la sección administrativa");
            TestContext.WriteLine("3. Abrir pestaña Usuarios");
            TestContext.WriteLine("4. Hacer clic en Nuevo Usuario");
            TestContext.WriteLine("5. Dejar campos vacíos");
            TestContext.WriteLine("6. Hacer clic en Guardar");
            TestContext.WriteLine("7. Validar que aparece mensaje de error");

            usuarios.OpenUsersTab();
            usuarios.ClickAddUserButton();

            usuarios.FillUserForm("", "", "", "", "");
            usuarios.ClickSaveUserButton();

            Assert.IsTrue(usuarios.IsUserModalVisible(), "El modal se cerró, se creó un usuario con campos vacíos");

            var errorText = usuarios.GetModalErrorText();
            Assert.IsTrue(errorText.Contains("contraseña es obligatoria"),
                $"No se mostró el mensaje de validación esperado. Mensaje recibido: {errorText}");
        }

        [Test]
        public void Usuario_CrearUsuario_PruebaLimite()
        {
            TestContext.WriteLine("[TEST CASE] Crear usuario con campos demasiado largos");
            TestContext.WriteLine("1. Iniciar sesión como administrador");
            TestContext.WriteLine("2. Acceder a sección administrativa");
            TestContext.WriteLine("3. Abrir pestaña Usuarios");
            TestContext.WriteLine("4. Crear usuario con datos muy largos");
            TestContext.WriteLine("5. Validar que el modal no se cierre");
            TestContext.WriteLine("6. Verificar que el usuario NO fue agregado");

            usuarios.OpenUsersTab();
            usuarios.ClickAddUserButton();

            string longNombre = new string('A', 300);
            string longApellido = new string('B', 300);
            string longEmail = new string('C', 100) + "@test.com";
            string longPassword = new string('1', 300);
            string tipo = "Admin";

            usuarios.FillUserForm(longNombre, longApellido, longEmail, tipo, longPassword);
            usuarios.ClickSaveUserButton();

            Assert.IsTrue(usuarios.IsUserModalVisible(),
                "El modal se cerró, se creó un usuario con campos demasiado largos, lo cual no debería ocurrir");

            var allNames = usuarios.GetAllNames();
            Assert.IsFalse(allNames.Contains(longNombre),
                "Se creó un usuario con nombre demasiado largo, lo cual no debería ocurrir");
        }
    }
}
