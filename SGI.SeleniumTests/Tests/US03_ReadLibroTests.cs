using SGI.SeleniumTests.Pages;

namespace SGI.SeleniumTests.Tests;

[TestFixture]
public class US03_ReadLibroTests : BaseTest
{
    protected override string StoryName => "US-03: Consultar el listado y el detalle de libros";
    protected override string JiraStoryId => "SGIB-4";

    [Test]
    [Property("JiraId", "SGIB-13")]
    [Property("TestCode", "TC-03.1")]
    [Property("TestType", "Camino feliz")]
    public void TC03_1_Buscar_Libro_Y_Consultar_Detalles()
    {
        LoginAsBibliotecario();
        var titulo = CreateUniqueTestBook("Selenium QA 001");

        var indexPage = new LibroIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
        indexPage.Navigate();
        indexPage.Search(titulo);

        Assert.That(indexPage.IsBookVisibleByTitleOrIsbn(titulo), Is.True, "Debe encontrar el libro en el buscador.");
        indexPage.ClickDetailsForBook(titulo);

        var detailsPage = new LibroDetailsPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
        var detailsText = detailsPage.GetDetailsText();
        Assert.Multiple(() =>
        {
            Assert.That(Driver.Url, Does.Contain("/Libro/Details/").IgnoreCase);
            Assert.That(detailsText, Does.Contain(titulo));
            Assert.That(detailsText, Does.Contain("Autor QA"));
        });
    }

    [Test]
    [Property("JiraId", "SGIB-14")]
    [Property("TestCode", "TC-03.2")]
    [Property("TestType", "Negativa")]
    public void TC03_2_Buscar_Termino_Inexistente_Y_Details_Id_Inexistente()
    {
        LoginAsBibliotecario();

        var indexPage = new LibroIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
        indexPage.Navigate();
        indexPage.Search("zzzNoExiste999");

        Assert.That(indexPage.IsNoResultsVisible(), Is.True, "Debe mostrar el mensaje de sin resultados.");

        var detailsPage = new LibroDetailsPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
        detailsPage.NavigateById(999999);

        Wait.Until(d => d.Url.Contains("/Libro", StringComparison.OrdinalIgnoreCase) && !d.Url.Contains("999999"));
        Assert.That(Driver.Url, Does.Not.Contain("999999"), "Un ID inexistente en Details debe redirigir a /Libro/Index.");
    }

    [Test]
    [Property("JiraId", "SGIB-15")]
    [Property("TestCode", "TC-03.3")]
    [Property("TestType", "Límites")]
    public void TC03_3_Buscador_Entradas_Extremas_Y_Caracteres_Especiales()
    {
        LoginAsBibliotecario();

        var indexPage = new LibroIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
        indexPage.Navigate();

        // 1 carácter
        indexPage.Search("a");
        Assert.That(Driver.PageSource, Does.Not.Contain("HTTP ERROR 500").IgnoreCase);

        // 255 caracteres
        indexPage.Search(new string('x', 255));
        Assert.That(indexPage.IsNoResultsVisible(), Is.True);

        // Caracteres especiales / posible XSS
        indexPage.Search("'\"><script>alert(1)</script>");
        Assert.Multiple(() =>
        {
            Assert.That(indexPage.IsNoResultsVisible(), Is.True);
            Assert.That(() => Driver.SwitchTo().Alert(), Throws.Exception, "No debe ejecutarse ningún script XSS.");
        });
    }
}
