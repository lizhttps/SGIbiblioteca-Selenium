using SGI.SeleniumTests.Pages;

namespace SGI.SeleniumTests.Tests;

[TestFixture]
public class US02_CreateLibroTests : BaseTest
{
    protected override string StoryName => "US-02: Registrar un nuevo libro en el catálogo";
    protected override string JiraStoryId => "SGIB-3";

    [Test]
    [Property("JiraId", "SGIB-10")]
    [Property("TestCode", "TC-02.1")]
    [Property("TestType", "Camino feliz")]
    public void TC02_1_Crear_Libro_Con_Datos_Validos()
    {
        LoginAsBibliotecario();

        var titulo = $"Selenium QA {DateTime.Now:yyyyMMddHHmmss}";
        var isbn = $"978-{DateTime.Now:MMddHHmmss}";

        var indexPage = new LibroIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
        indexPage.Navigate();
        indexPage.ClickNewLibro();

        var createPage = new LibroCreatePage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
        createPage.FillForm(titulo, "Autor Selenium", isbn, "Automatización", 10, 5);
        createPage.Submit();

        Wait.Until(d => d.Url.EndsWith("/Libro", StringComparison.OrdinalIgnoreCase) ||
                        d.Url.Contains("/Libro/Index", StringComparison.OrdinalIgnoreCase));

        indexPage.Search(titulo);
        Assert.That(indexPage.IsBookVisibleByTitleOrIsbn(titulo), Is.True, "El libro creado debe aparecer en el catálogo.");
    }

    [Test]
    [Property("JiraId", "SGIB-11")]
    [Property("TestCode", "TC-02.2")]
    [Property("TestType", "Negativa")]
    public void TC02_2_Crear_Libro_Con_Titulo_Vacio_Bloqueado_Por_Validacion()
    {
        LoginAsBibliotecario();

        var indexPage = new LibroIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
        indexPage.Navigate();
        indexPage.ClickNewLibro();

        var createPage = new LibroCreatePage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
        createPage.FillForm("", "Autor Test", $"978-{DateTime.Now:MMddHHmmss}", "Novela", 2, 1);
        createPage.Submit();

        Assert.Multiple(() =>
        {
            Assert.That(Driver.Url, Does.Contain("/Libro/Create").IgnoreCase, "No debe redirigir fuera de Create.");
            Assert.That(createPage.IsBrowserFormValid(), Is.False, "El formulario HTML5 debe marcarse inválido.");
            Assert.That(createPage.GetHtml5ValidationMessage(LibroCreatePage.TituloInput), Is.Not.Empty);
        });
    }

    [Test]
    [Property("JiraId", "SGIB-12")]
    [Property("TestCode", "TC-02.3")]
    [Property("TestType", "Límites")]
    public void TC02_3_Crear_Libro_Valores_Frontera_Inventario()
    {
        LoginAsBibliotecario();

        var indexPage = new LibroIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
        indexPage.Navigate();
        indexPage.ClickNewLibro();

        var createPage = new LibroCreatePage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);

        //  Valores inválidos en frontera (CantidadTotal = 0, CantidadDisponible = -1)
        createPage.FillForm("Libro Limite Invalido", "Autor", "978-0000001", "Pruebas", 0, -1);
        createPage.Submit();
        Assert.That(createPage.IsBrowserFormValid(), Is.False, "CantidadTotal=0 y Disponible=-1 deben ser bloqueados por min.");
        Assert.That(Driver.Url, Does.Contain("/Libro/Create").IgnoreCase);

        //  Valores válidos en frontera (CantidadTotal = 1, CantidadDisponible = 0)
        var tituloValido = $"Libro Limite Valido {DateTime.Now:HHmmssfff}";
        createPage.FillForm(tituloValido, "Autor", $"978-{DateTime.Now:HHmmssfff}", "Pruebas", 1, 0);
        createPage.Submit();

        Wait.Until(d => d.Url.EndsWith("/Libro", StringComparison.OrdinalIgnoreCase) ||
                        d.Url.Contains("/Libro/Index", StringComparison.OrdinalIgnoreCase));
        indexPage.Search(tituloValido);
        Assert.That(indexPage.IsBookVisibleByTitleOrIsbn(tituloValido), Is.True, "CantidadTotal=1 y Disponible=0 deben permitirse.");
    }
}
