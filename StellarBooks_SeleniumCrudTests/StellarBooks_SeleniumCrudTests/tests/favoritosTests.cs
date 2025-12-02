using NUnit.Framework;
using OpenQA.Selenium;
using StellarBooks_SeleniumCrudTests.pages;

namespace StellarBooks_SeleniumCrudTests.tests
{
    [TestFixture]
    public class favoritosTest : BaseTest
    {
        private LoginPage login;
        private favoritosPage favoritos;

        [SetUp]
        public void SetupTest()
        {
            login = new LoginPage(driver!);
            favoritos = new favoritosPage(driver!);

            login.GoTo(baseUrl + "/login.html");
            login.Login("wandrysferrand@gmail.com", "0123");
            login.WaitUntilLoggedIn();

            driver.Navigate().GoToUrl(baseUrl + "/index.html");
            favoritos.OpenFavoritesTab();
        }

        [Test]
        public void Favoritos_DeleteFavorite_CaminoFeliz()
        {
            TestContext.WriteLine("[TEST CASE] Eliminar favorito correctamente tras confirmarlo");
            TestContext.WriteLine("1. Iniciar sesión como administrador");
            TestContext.WriteLine("2. Ingresar a la pestaña de administración");
            TestContext.WriteLine("3. Navegar a la vista 'Favoritos'");
            TestContext.WriteLine("4. Seleccionar un registro");
            TestContext.WriteLine("5. Hacer clic en 'Eliminar'");
            TestContext.WriteLine("6. Confirmar la acción");

            favoritos.OpenFavoritesTab();

            var initialCount = favoritos.GetAllFavorites().Count;
            Assert.IsTrue(initialCount > 0, "No hay favoritos disponibles para eliminar");

            int lastFavoriteId = favoritos.GetLastFavoriteId();

            favoritos.DeleteFavorite();

            Assert.IsFalse(favoritos.IsFavoritePresent(lastFavoriteId), "El favorito debería haberse eliminado");

            var finalCount = favoritos.GetAllFavorites().Count;
            Assert.AreEqual(initialCount - 1, finalCount, "La cantidad de favoritos debería disminuir en 1 después de eliminar");
        }


        [Test]
        public void Favoritos_DeleteFavorite_CancelarNoElimina()
        {
            TestContext.WriteLine("[TEST CASE] No eliminar favorito tras cancelar la acción");
            TestContext.WriteLine("1. Iniciar sesión como administrador");
            TestContext.WriteLine("2. Dirigirse a la pestaña 'Administrar'");
            TestContext.WriteLine("3. Navegar a la vista 'Favoritos'");
            TestContext.WriteLine("4. Seleccionar un registro");
            TestContext.WriteLine("5. Hacer clic en 'Eliminar'");
            TestContext.WriteLine("6. Cancelar la acción en la alerta de confirmación");

            var initialCount = favoritos.GetAllFavorites().Count;
            Assert.IsTrue(initialCount > 0, "No hay favoritos disponibles para eliminar");

            int lastFavoriteId = favoritos.GetLastFavoriteId();

            favoritos.CancelDeleteFavorite();

            Assert.IsTrue(favoritos.IsFavoritePresent(lastFavoriteId),
                "El favorito no debería haberse eliminado al cancelar");
        }

        [Test]
        public void Favoritos_ElimininacionMultiple_PruebaLimite()
        {
            TestContext.WriteLine("[TEST CASE] Eliminar consecutivamente varios registros");
            TestContext.WriteLine("1. Iniciar sesión");
            TestContext.WriteLine("2. Hacer click en el botón 'Administrar'");
            TestContext.WriteLine("3. Seleccionar la opción de 'Favoritos'");
            TestContext.WriteLine("4. Contar los registros actuales");
            TestContext.WriteLine("5. Eliminar el registro 1 rápidamente");
            TestContext.WriteLine("6. Eliminar el registro 2 sin esperar");
            TestContext.WriteLine("7. Eliminar el registro 3 sin esperar");

            favoritos.OpenFavoritesTab();

            var allFavs = favoritos.GetAllFavorites();
            Assert.IsTrue(allFavs.Count >= 3, "Se requieren al menos 3 favoritos para esta prueba de límite.");

            int initialCount = allFavs.Count;

            int id1 = int.Parse(allFavs[allFavs.Count - 1].FindElement(By.CssSelector("td:first-child")).Text);
            int id2 = int.Parse(allFavs[allFavs.Count - 2].FindElement(By.CssSelector("td:first-child")).Text);
            int id3 = int.Parse(allFavs[allFavs.Count - 3].FindElement(By.CssSelector("td:first-child")).Text);

            favoritos.DeleteFavorite(allFavs.Count - 1);
            favoritos.DeleteFavorite(allFavs.Count - 2);
            favoritos.DeleteFavorite(allFavs.Count - 3);

            var finalFavs = favoritos.GetAllFavorites();

            Assert.IsFalse(finalFavs.Any(f => f.FindElement(By.CssSelector("td:first-child")).Text == id1.ToString()),
                "El favorito 1 debería haberse eliminado.");

            Assert.IsFalse(finalFavs.Any(f => f.FindElement(By.CssSelector("td:first-child")).Text == id2.ToString()),
                "El favorito 2 debería haberse eliminado.");

            Assert.IsFalse(finalFavs.Any(f => f.FindElement(By.CssSelector("td:first-child")).Text == id3.ToString()),
                "El favorito 3 debería haberse eliminado.");

            Assert.AreEqual(initialCount - 3, finalFavs.Count,
                "La cantidad de favoritos debería disminuir exactamente en 3.");
        }
    }
}
