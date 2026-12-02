using SGI.SeleniumTests.Pages;

namespace SGI.SeleniumTests.Tests
{
    [TestFixture]
    public class US05_DeleteLibroTests : BaseTest
    {
        protected override string StoryName => "US-05: Eliminar un libro del catálogo";
        protected override string JiraStoryId => "SGIB-6";

        [Test]
        [Property("JiraId", "SGIB-19")]
        [Property("TestCode", "TC-05.1")]
        [Property("TestType", "Camino feliz")]
        public void TC05_1_EliminarLibro()
        {
            IniciarSesionAdmin();
            var libro = CrearLibroPrueba("Libro Borrar");

            var catalogo = new LibroIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            catalogo.Navigate();
            catalogo.Search(libro);
            catalogo.ClickDeleteForBook(libro);

            var vistaEliminar = new LibroDeletePage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            Assert.IsTrue(vistaEliminar.IsConfirmationHeadingVisible());
            vistaEliminar.ConfirmDelete();

            Wait.Until(d => d.Url.EndsWith("/Libro", StringComparison.OrdinalIgnoreCase) ||
                            d.Url.Contains("/Libro/Index", StringComparison.OrdinalIgnoreCase));

            catalogo.Search(libro);
            Assert.IsFalse(catalogo.IsBookVisibleByTitleOrIsbn(libro), "el libro eliminado sigue saliendo");
        }

        [Test]
        [Property("JiraId", "SGIB-20")]
        [Property("TestCode", "TC-05.2")]
        [Property("TestType", "Negativa")]
        public void TC05_2_CancelarEliminacion()
        {
            IniciarSesionAdmin();
            var libro = CrearLibroPrueba("Libro No Borrar");

            var catalogo = new LibroIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            catalogo.Navigate();
            catalogo.Search(libro);
            catalogo.ClickDeleteForBook(libro);

            var vistaEliminar = new LibroDeletePage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            vistaEliminar.Cancel();

            Wait.Until(d => d.Url.EndsWith("/Libro", StringComparison.OrdinalIgnoreCase) ||
                            d.Url.Contains("/Libro/Index", StringComparison.OrdinalIgnoreCase));

            catalogo.Search(libro);
            Assert.IsTrue(catalogo.IsBookVisibleByTitleOrIsbn(libro), "al cancelar debe seguir en la lista");
        }

        [Test]
        [Property("JiraId", "SGIB-21")]
        [Property("TestCode", "TC-05.3")]
        [Property("TestType", "Límites")]
        public void TC05_3_DeleteIdsExtremos()
        {
            IniciarSesionAdmin();

            var vistaEliminar = new LibroDeletePage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);

            vistaEliminar.NavigateById(0);
            Assert.IsTrue(vistaEliminar.IsConfirmationHeadingVisible());
            Assert.That(Driver.PageSource, Does.Not.Contain("HTTP ERROR 500").IgnoreCase);

            vistaEliminar.NavigateById(2147483647);
            Assert.IsTrue(vistaEliminar.IsConfirmationHeadingVisible());
            Assert.That(Driver.PageSource, Does.Not.Contain("HTTP ERROR 500").IgnoreCase);
        }
    }
}
