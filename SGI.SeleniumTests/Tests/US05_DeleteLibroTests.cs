using SGI.SeleniumTests.Pages;

namespace SGI.SeleniumTests.Tests;

[TestFixture]
public class US05_DeleteLibroTests : BaseTest
{
    protected override string StoryName => "US-05: Eliminar un libro del catálogo";
    protected override string JiraStoryId => "SGIB-6";

    [Test]
    [Property("JiraId", "SGIB-19")]
    [Property("TestCode", "TC-05.1")]
    [Property("TestType", "Camino feliz")]
    public void TC05_1_Eliminar_Libro_Con_Confirmacion()
    {
        LoginAsBibliotecario();
        var titulo = CreateUniqueTestBook("Libro Eliminar");

        var indexPage = new LibroIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
        indexPage.Navigate();
        indexPage.Search(titulo);
        indexPage.ClickDeleteForBook(titulo);

        var deletePage = new LibroDeletePage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
        Assert.That(deletePage.IsConfirmationHeadingVisible(), Is.True);
        deletePage.ConfirmDelete();

        Wait.Until(d => d.Url.EndsWith("/Libro", StringComparison.OrdinalIgnoreCase) ||
                        d.Url.Contains("/Libro/Index", StringComparison.OrdinalIgnoreCase));

        indexPage.Search(titulo);
        Assert.That(indexPage.IsBookVisibleByTitleOrIsbn(titulo), Is.False, "El libro eliminado no debe mostrarse en el catálogo.");
    }

    [Test]
    [Property("JiraId", "SGIB-20")]
    [Property("TestCode", "TC-05.2")]
    [Property("TestType", "Negativa")]
    public void TC05_2_Cancelar_Eliminacion_Mantiene_Libro()
    {
        LoginAsBibliotecario();
        var titulo = CreateUniqueTestBook("Libro Cancelar Delete");

        var indexPage = new LibroIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
        indexPage.Navigate();
        indexPage.Search(titulo);
        indexPage.ClickDeleteForBook(titulo);

        var deletePage = new LibroDeletePage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
        deletePage.Cancel();

        Wait.Until(d => d.Url.EndsWith("/Libro", StringComparison.OrdinalIgnoreCase) ||
                        d.Url.Contains("/Libro/Index", StringComparison.OrdinalIgnoreCase));

        indexPage.Search(titulo);
        Assert.That(indexPage.IsBookVisibleByTitleOrIsbn(titulo), Is.True, "Al cancelar, el libro debe seguir en el listado.");
    }

    [Test]
    [Property("JiraId", "SGIB-21")]
    [Property("TestCode", "TC-05.3")]
    [Property("TestType", "Límites")]
    public void TC05_3_Rutas_Eliminacion_Ids_Extremos_Sin_Error500()
    {
        LoginAsBibliotecario();

        var deletePage = new LibroDeletePage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);

        // ID = 0
        deletePage.NavigateById(0);
        Assert.Multiple(() =>
        {
            Assert.That(deletePage.IsConfirmationHeadingVisible(), Is.True, "ID=0 debe renderizar respuesta controlada.");
            Assert.That(Driver.PageSource, Does.Not.Contain("HTTP ERROR 500").IgnoreCase);
        });

        // ID = int.MaxValue (2147483647)
        deletePage.NavigateById(2147483647);
        Assert.Multiple(() =>
        {
            Assert.That(deletePage.IsConfirmationHeadingVisible(), Is.True, "ID=2147483647 debe renderizar respuesta controlada.");
            Assert.That(Driver.PageSource, Does.Not.Contain("HTTP ERROR 500").IgnoreCase);
        });
    }
}
