using SGI.SeleniumTests.Pages;

namespace SGI.SeleniumTests.Tests
{
    [TestFixture]
    public class US04_UpdateLibroTests : BaseTest
    {
        protected override string StoryName => "US-04: Modificar los datos de un libro existente";
        protected override string JiraStoryId => "SGIB-5";

        [Test]
        [Property("JiraId", "SGIB-16")]
        [Property("TestCode", "TC-04.1")]
        [Property("TestType", "Camino feliz")]
        public void TC04_1_EditarTitulo()
        {
            IniciarSesionAdmin();
            var tituloInicial = CrearLibroPrueba("Libro Editar");

            var catalogo = new LibroIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            catalogo.Navigate();
            catalogo.Search(tituloInicial);
            catalogo.ClickEditForBook(tituloInicial);

            var formEditar = new LibroEditPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            var nuevoTitulo = $"Editado {DateTime.Now:HHmmssfff}";
            formEditar.SetTitulo(nuevoTitulo);
            formEditar.Submit();

            Wait.Until(d => d.Url.EndsWith("/Libro", StringComparison.OrdinalIgnoreCase) ||
                            d.Url.Contains("/Libro/Index", StringComparison.OrdinalIgnoreCase));

            catalogo.Search(nuevoTitulo);
            Assert.IsTrue(catalogo.IsBookVisibleByTitleOrIsbn(nuevoTitulo), "no se ve el titulo nuevo");
        }

        [Test]
        [Property("JiraId", "SGIB-17")]
        [Property("TestCode", "TC-04.2")]
        [Property("TestType", "Negativa")]
        public void TC04_2_EditarTituloVacio()
        {
            IniciarSesionAdmin();
            var tituloOriginal = CrearLibroPrueba("Libro Edit Malo");

            var catalogo = new LibroIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            catalogo.Navigate();
            catalogo.Search(tituloOriginal);
            catalogo.ClickEditForBook(tituloOriginal);

            var formEditar = new LibroEditPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            formEditar.SetTitulo("");
            formEditar.Submit();

            Assert.That(Driver.Url, Does.Contain("/Libro/Edit/").IgnoreCase);
            Assert.IsFalse(formEditar.IsBrowserFormValid(), "no debe dejar enviar titulo vacio");

            catalogo.Navigate();
            catalogo.Search(tituloOriginal);
            Assert.IsTrue(catalogo.IsBookVisibleByTitleOrIsbn(tituloOriginal));
        }

        [Test]
        [Property("JiraId", "SGIB-18")]
        [Property("TestCode", "TC-04.3")]
        [Property("TestType", "Límites")]
        public void TC04_3_EditarStockLimites()
        {
            IniciarSesionAdmin();
            var libro = CrearLibroPrueba("Libro Stock");

            var catalogo = new LibroIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            catalogo.Navigate();
            catalogo.Search(libro);
            catalogo.ClickEditForBook(libro);

            var formEditar = new LibroEditPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);

            formEditar.SetQuantities(1, 0);
            formEditar.Submit();
            Wait.Until(d => d.Url.EndsWith("/Libro", StringComparison.OrdinalIgnoreCase) ||
                            d.Url.Contains("/Libro/Index", StringComparison.OrdinalIgnoreCase));

            catalogo.Search(libro);
            catalogo.ClickEditForBook(libro);
            formEditar.SetQuantities(1, 1);
            formEditar.Submit();
            Wait.Until(d => d.Url.EndsWith("/Libro", StringComparison.OrdinalIgnoreCase) ||
                            d.Url.Contains("/Libro/Index", StringComparison.OrdinalIgnoreCase));

            catalogo.Search(libro);
            Assert.IsTrue(catalogo.IsBookVisibleByTitleOrIsbn(libro));
        }
    }
}
