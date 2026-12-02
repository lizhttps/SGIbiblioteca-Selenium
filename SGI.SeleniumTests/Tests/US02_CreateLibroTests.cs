using SGI.SeleniumTests.Pages;

namespace SGI.SeleniumTests.Tests
{
    [TestFixture]
    public class US02_CreateLibroTests : BaseTest
    {
        protected override string StoryName => "US-02: Registrar un nuevo libro en el catálogo";
        protected override string JiraStoryId => "SGIB-3";

        [Test]
        [Property("JiraId", "SGIB-10")]
        [Property("TestCode", "TC-02.1")]
        [Property("TestType", "Camino feliz")]
        public void TC02_1_CrearLibroValido()
        {
            IniciarSesionAdmin();

            var tituloLibro = $"Libro Test {DateTime.Now:yyyyMMddHHmmss}";
            var isbn = $"978-{DateTime.Now:MMddHHmmss}";

            var catalogo = new LibroIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            catalogo.Navigate();
            catalogo.ClickNewLibro();

            var form = new LibroCreatePage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            form.FillForm(tituloLibro, "Autor Test", isbn, "Pruebas", 10, 5);
            form.Submit();

            Wait.Until(d => d.Url.EndsWith("/Libro", StringComparison.OrdinalIgnoreCase) ||
                            d.Url.Contains("/Libro/Index", StringComparison.OrdinalIgnoreCase));

            catalogo.Search(tituloLibro);
            Assert.IsTrue(catalogo.IsBookVisibleByTitleOrIsbn(tituloLibro), "el libro no aparece en el listado");
        }

        [Test]
        [Property("JiraId", "SGIB-11")]
        [Property("TestCode", "TC-02.2")]
        [Property("TestType", "Negativa")]
        public void TC02_2_TituloVacioNoGuarda()
        {
            IniciarSesionAdmin();

            var catalogo = new LibroIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            catalogo.Navigate();
            catalogo.ClickNewLibro();

            var form = new LibroCreatePage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            form.FillForm("", "Autor Test", $"978-{DateTime.Now:MMddHHmmss}", "Novela", 2, 1);
            form.Submit();

            Assert.That(Driver.Url, Does.Contain("/Libro/Create").IgnoreCase);
            Assert.IsFalse(form.IsBrowserFormValid(), "el form deberia ser invalido");
            Assert.IsNotEmpty(form.GetHtml5ValidationMessage(LibroCreatePage.TituloInput));
        }

        [Test]
        [Property("JiraId", "SGIB-12")]
        [Property("TestCode", "TC-02.3")]
        [Property("TestType", "Límites")]
        public void TC02_3_LimitesInventario()
        {
            IniciarSesionAdmin();

            var catalogo = new LibroIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            catalogo.Navigate();
            catalogo.ClickNewLibro();

            var form = new LibroCreatePage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);

            form.FillForm("Libro Invalido", "Autor", "978-0000001", "Pruebas", 0, -1);
            form.Submit();
            Assert.IsFalse(form.IsBrowserFormValid(), "no debe dejar guardar total 0 y disponible -1");
            Assert.That(Driver.Url, Does.Contain("/Libro/Create").IgnoreCase);

            var tituloValido = $"Libro Limite {DateTime.Now:HHmmssfff}";
            form.FillForm(tituloValido, "Autor", $"978-{DateTime.Now:HHmmssfff}", "Pruebas", 1, 0);
            form.Submit();

            Wait.Until(d => d.Url.EndsWith("/Libro", StringComparison.OrdinalIgnoreCase) ||
                            d.Url.Contains("/Libro/Index", StringComparison.OrdinalIgnoreCase));
            catalogo.Search(tituloValido);
            Assert.IsTrue(catalogo.IsBookVisibleByTitleOrIsbn(tituloValido));
        }
    }
}
