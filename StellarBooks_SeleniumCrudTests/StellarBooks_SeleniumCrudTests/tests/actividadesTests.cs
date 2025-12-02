using StellarBooks_SeleniumCrudTests.pages;
using StellarBooks_SeleniumCrudTests.utils;

namespace StellarBooks_SeleniumCrudTests.tests
{
    public class ActividadesTests : BaseTest
    {
        private LoginPage login;
        private ActividadesPage actividades;

        [SetUp]
        public void SetupTest()
        {
            login = new LoginPage(driver!);
            actividades = new ActividadesPage(driver!);

            login.GoTo(baseUrl + "/login.html");
            login.Login("wandrysferrand@gmail.com", "0123");
            login.WaitUntilLoggedIn();

            driver.Navigate().GoToUrl(baseUrl + "/index.html");

            actividades.OpenActividadesTab();
        }

        [Test]
        public void Actividades_VerListado_CaminoFeliz()
        {
            TestContext.WriteLine("[TEST CASE] Verificar registros en la tabla de actividades");
            TestContext.WriteLine("1. Iniciar sesión en la plataforma con usuario y contraseña válidos");
            TestContext.WriteLine("2. Navegar a administrar");
            TestContext.WriteLine("3. Abrir pestaña Actividades");
            TestContext.WriteLine("4. Verificar que la tabla contiene al menos un registro");
            TestContext.WriteLine("5. Validar que se muestre la descripción esperada");

            Assert.IsTrue(actividades.HasRecords("Descripcion de prueba"),
                          "No se encontraron registros en la tabla de actividades.");
        }

        [Test]
        public void Actividades_Filtros_PruebaNegativa_FiltroSinCoincidencias()
        {
            TestContext.WriteLine("[TEST CASE] Validar la aplicación correcta de filtros en actividades");
            TestContext.WriteLine("1. Navegar al login e iniciar sesión");
            TestContext.WriteLine("2. Abrir la pestaña Administrar");
            TestContext.WriteLine("3. Seleccionar Actividades");
            TestContext.WriteLine("4. Seleccionar en el filtro");
            TestContext.WriteLine("5. Seleccionar método de orden");
            TestContext.WriteLine("6. Esperar actualización");
            TestContext.WriteLine("7. Verificar estado vacío");
            TestContext.WriteLine("8. Verificar que la tabla muestre el mensaje");

            actividades.SelectActivityTypeFilter("Quiz");
            actividades.SelectSortBy("title");

            actividades.WaitForActivitiesTableUpdate();

            Assert.IsTrue(actividades.EmptyStateVisible(),
                          "El estado vacío NO se mostró al aplicar un filtro que no tiene coincidencias.");

            Assert.IsTrue(actividades.ContainsEmptyTableMessage(),
                          "La tabla no mostró el mensaje de 'No hay actividades disponibles'.");
        }

        [Test]
        public void Actividades_Filtros_PruebaDeLimite_LimpiarFiltrosRestauraTodo()
        {
            TestContext.WriteLine("[TEST CASE] Aplicar en actividades varios filtros seguidos");
            TestContext.WriteLine("1. Iniciar sesión en la plataforma");
            TestContext.WriteLine("2. Ir a Administrar");
            TestContext.WriteLine("3. Abrir pestaña Actividades");
            TestContext.WriteLine("4. Obtener número inicial de actividades");
            TestContext.WriteLine("5. Aplicar un filtro válido");
            TestContext.WriteLine("6. Aplicar ordenamiento");
            TestContext.WriteLine("7. Esperar actualización");
            TestContext.WriteLine("8. Verificar que el número filtrado sea menor");
            TestContext.WriteLine("9. Clic en Limpiar filtros");
            TestContext.WriteLine("10. Esperar actualización");
            TestContext.WriteLine("11. Verificar que el contador regrese al original");
            TestContext.WriteLine("12. Validar que la tabla muestre todos los registros");

            int totalAntes = actividades.GetTotalActivitiesCount();

            actividades.SelectActivityTypeFilter("Drawing");
            actividades.SelectSortBy("title_desc");
            actividades.WaitForActivitiesTableUpdate();

            Assert.IsTrue(actividades.CurrentRecordsCount() < totalAntes,
                          "Los filtros no redujeron la cantidad de actividades.");

            actividades.ClearFilters();
            actividades.WaitForActivitiesTableUpdate();

            int totalDespues = actividades.CurrentRecordsCount();
            Assert.AreEqual(totalAntes, totalDespues,
                            "Después de limpiar los filtros, no se restauró el total de actividades.");

            Assert.IsTrue(actividades.BadgeShowsFullCount(),
                          "El contador de actividades no regresó al total luego de limpiar filtros.");
        }
    }
}