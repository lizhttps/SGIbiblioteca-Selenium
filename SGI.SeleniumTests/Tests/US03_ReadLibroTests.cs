using OpenQA.Selenium;
using SGI.SeleniumTests.Pages;

namespace SGI.SeleniumTests.Tests
{
    [TestFixture]
    public class US03_ReadLibroTests : BaseTest
    {
        protected override string StoryName => "US-03: Consultar el listado y el detalle de libros";
        protected override string JiraStoryId => "SGIB-4";

        [Test]
        [Property("JiraId", "SGIB-13")]
        [Property("TestCode", "TC-03.1")]
        [Property("TestType", "Camino feliz")]
        public void TC03_1_BuscarYVerDetalle()
        {
            IniciarSesionAdmin();
            var libro = CrearLibroPrueba("Libro Buscar");

            var catalogo = new LibroIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            catalogo.Navigate();
            catalogo.Search(libro);

            Assert.IsTrue(catalogo.IsBookVisibleByTitleOrIsbn(libro), "no encontro el libro");
            catalogo.ClickDetailsForBook(libro);

            var detalles = new LibroDetailsPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            var texto = detalles.GetDetailsText();

            Assert.That(Driver.Url, Does.Contain("/Libro/Details/").IgnoreCase);
            Assert.That(texto, Does.Contain(libro));
            Assert.That(texto, Does.Contain("Autor Prueba"));
        }

        [Test]
        [Property("JiraId", "SGIB-14")]
        [Property("TestCode", "TC-03.2")]
        [Property("TestType", "Negativa")]
        public void TC03_2_BusquedaEIdInexistentes()
        {
            IniciarSesionAdmin();

            var catalogo = new LibroIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            catalogo.Navigate();
            catalogo.Search("zzzNoExiste999");

            Assert.IsTrue(catalogo.IsNoResultsVisible());

            var detalles = new LibroDetailsPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            detalles.NavigateById(999999);

            Wait.Until(d => d.Url.Contains("/Libro", StringComparison.OrdinalIgnoreCase) && !d.Url.Contains("999999"));
            Assert.That(Driver.Url, Does.Not.Contain("999999"), "debe volver al listado");
        }

        [Test]
        [Property("JiraId", "SGIB-15")]
        [Property("TestCode", "TC-03.3")]
        [Property("TestType", "Límites")]
        public void TC03_3_BusquedaCaracteresEspeciales()
        {
            IniciarSesionAdmin();

            var catalogo = new LibroIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            catalogo.Navigate();

            catalogo.Search("a");
            Assert.That(Driver.PageSource, Does.Not.Contain("HTTP ERROR 500").IgnoreCase);

            catalogo.Search(new string('x', 255));
            Assert.IsTrue(catalogo.IsNoResultsVisible());

            // Prueba basica contra XSS en el buscador
            catalogo.Search("'\"><script>alert(1)</script>");
            Assert.IsTrue(catalogo.IsNoResultsVisible());
            Assert.That(() => Driver.SwitchTo().Alert(), Throws.TypeOf<NoAlertPresentException>(), "no debe saltar alert");
        }
    }
}
