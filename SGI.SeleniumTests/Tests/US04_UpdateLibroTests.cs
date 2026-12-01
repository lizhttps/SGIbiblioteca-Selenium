using SGI.SeleniumTests.Pages;

namespace SGI.SeleniumTests.Tests;

[TestFixture]
public class US04_UpdateLibroTests : BaseTest
{
    protected override string StoryName => "US-04: Modificar los datos de un libro existente";
    protected override string JiraStoryId => "SGIB-5";

    [Test]
    [Property("JiraId", "SGIB-16")]
    [Property("TestCode", "TC-04.1")]
    [Property("TestType", "Camino feliz")]
    public void TC04_1_Editar_Titulo_De_Libro_Existente()
    {
        LoginAsBibliotecario();
        var tituloOriginal = CreateUniqueTestBook("Libro Editar");

        var indexPage = new LibroIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
        indexPage.Navigate();
        indexPage.Search(tituloOriginal);
        indexPage.ClickEditForBook(tituloOriginal);

        var editPage = new LibroEditPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
        var nuevoTitulo = $"Selenium QA Editado {DateTime.Now:HHmmssfff}";
        editPage.SetTitulo(nuevoTitulo);
        editPage.Submit();

        Wait.Until(d => d.Url.EndsWith("/Libro", StringComparison.OrdinalIgnoreCase) ||
                        d.Url.Contains("/Libro/Index", StringComparison.OrdinalIgnoreCase));

        indexPage.Search(nuevoTitulo);
        Assert.That(indexPage.IsBookVisibleByTitleOrIsbn(nuevoTitulo), Is.True, "El título editado debe reflejarse en el catálogo.");
    }

    [Test]
    [Property("JiraId", "SGIB-17")]
    [Property("TestCode", "TC-04.2")]
    [Property("TestType", "Negativa")]
    public void TC04_2_Editar_Libro_Con_Titulo_Vacio_No_Guarda()
    {
        LoginAsBibliotecario();
        var tituloOriginal = CreateUniqueTestBook("Libro Edit Negativo");

        var indexPage = new LibroIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
        indexPage.Navigate();
        indexPage.Search(tituloOriginal);
        indexPage.ClickEditForBook(tituloOriginal);

        var editPage = new LibroEditPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
        editPage.SetTitulo("");
        editPage.Submit();

        Assert.Multiple(() =>
        {
            Assert.That(Driver.Url, Does.Contain("/Libro/Edit/").IgnoreCase, "Debe permanecer en la vista Edit.");
            Assert.That(editPage.IsBrowserFormValid(), Is.False, "El campo Titulo vacío debe bloquear el envío.");
        });

        // Verificar que el título original sigue intacto
        indexPage.Navigate();
        indexPage.Search(tituloOriginal);
        Assert.That(indexPage.IsBookVisibleByTitleOrIsbn(tituloOriginal), Is.True);
    }

    [Test]
    [Property("JiraId", "SGIB-18")]
    [Property("TestCode", "TC-04.3")]
    [Property("TestType", "Límites")]
    public void TC04_3_Editar_Stock_En_Valores_Frontera()
    {
        LoginAsBibliotecario();
        var titulo = CreateUniqueTestBook("Libro Edit Limite");

        var indexPage = new LibroIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
        indexPage.Navigate();
        indexPage.Search(titulo);
        indexPage.ClickEditForBook(titulo);

        var editPage = new LibroEditPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);

        // CantidadTotal = 1, Disponible = 0
        editPage.SetQuantities(1, 0);
        editPage.Submit();
        Wait.Until(d => d.Url.EndsWith("/Libro", StringComparison.OrdinalIgnoreCase) ||
                        d.Url.Contains("/Libro/Index", StringComparison.OrdinalIgnoreCase));

        // Volver a editar: CantidadTotal = 1, Disponible = 1 (Disponible == CantidadTotal)
        indexPage.Search(titulo);
        indexPage.ClickEditForBook(titulo);
        editPage.SetQuantities(1, 1);
        editPage.Submit();
        Wait.Until(d => d.Url.EndsWith("/Libro", StringComparison.OrdinalIgnoreCase) ||
                        d.Url.Contains("/Libro/Index", StringComparison.OrdinalIgnoreCase));

        indexPage.Search(titulo);
        Assert.That(indexPage.IsBookVisibleByTitleOrIsbn(titulo), Is.True);
    }
}
