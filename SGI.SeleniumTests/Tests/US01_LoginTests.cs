using SGI.SeleniumTests.Pages;

namespace SGI.SeleniumTests.Tests;

[TestFixture]
public class US01_LoginTests : BaseTest
{
    protected override string StoryName => "US-01: Iniciar sesión en el sistema como Bibliotecario";
    protected override string JiraStoryId => "SGIB-2";

    [Test]
    [Property("JiraId", "SGIB-7")]
    [Property("TestCode", "TC-01.1")]
    [Property("TestType", "Camino feliz")]
    public void TC01_1_Login_Exitoso_Y_Logout_Como_Bibliotecario()
    {

        // TEST BASADOS EN LAS HISTORIAS DE USUAIRO.
        EnsureBibliotecarioCredentialsConfigured();

        // Verificar que acceso sin sesión a ruta protegida redirige a Login
        Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Libro/Index");
        Wait.Until(d => d.Url.Contains("/Account/Login", StringComparison.OrdinalIgnoreCase));

        var loginPage = new LoginPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
        loginPage.Login(Settings.BibliotecarioEmail, Settings.BibliotecarioPassword);

        Wait.Until(d => !loginPage.IsOnLoginPage() && loginPage.IsLogoutButtonVisible());
        Assert.That(loginPage.IsLogoutButtonVisible(), Is.True, "Debe mostrarse el botón Cerrar sesión.");

        // Verificar cierre de sesión e invalidación de cookie
        loginPage.Logout();
        Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Libro/Index");
        Wait.Until(d => d.Url.Contains("/Account/Login", StringComparison.OrdinalIgnoreCase));
        Assert.That(loginPage.IsOnLoginPage(), Is.True, "Tras cerrar sesión, debe redirigir al Login.");
    }

    [Test]
    [Property("JiraId", "SGIB-8")]
    [Property("TestCode", "TC-01.2")]
    [Property("TestType", "Negativa")]
    public void TC01_2_Login_Con_Credenciales_Incorrectas_Muestra_Error()
    {
        var loginPage = new LoginPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
        loginPage.Navigate();
        loginPage.Login("noexiste_qa@ejemplo.com", "ClaveIncorrecta123!");

        Wait.Until(d => !string.IsNullOrWhiteSpace(loginPage.GetErrorMessages()));
        Assert.Multiple(() =>
        {
            Assert.That(loginPage.IsOnLoginPage(), Is.True, "Debe permanecer en la pantalla de Login.");
            Assert.That(loginPage.IsLogoutButtonVisible(), Is.False, "No debe iniciar sesión.");
            Assert.That(loginPage.GetErrorMessages(), Is.Not.Empty, "Debe mostrar mensaje de error.");
        });
    }

    [Test]
    [Property("JiraId", "SGIB-9")]
    [Property("TestCode", "TC-01.3")]
    [Property("TestType", "Límites")]
    public void TC01_3_Login_Campos_Vacios_Y_Cadenas_Largas_Sin_Error500()
    {
        var loginPage = new LoginPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
        loginPage.Navigate();

        //  Campos vacíos
        loginPage.Login("", "");
        Wait.Until(d => !string.IsNullOrWhiteSpace(loginPage.GetErrorMessages()));
        Assert.That(loginPage.IsOnLoginPage(), Is.True, "Con campos vacíos debe permanecer en Login.");

        //  Cadena larga (256 caracteres)
        var longEmail = new string('a', 240) + "@test.com";
        var longPassword = new string('x', 256);
        loginPage.Login(longEmail, longPassword);

        Assert.Multiple(() =>
        {
            Assert.That(loginPage.IsOnLoginPage(), Is.True, "Debe permanecer en Login sin caer en error 500.");
            Assert.That(Driver.PageSource, Does.Not.Contain("HTTP ERROR 500").IgnoreCase);
        });
    }
}
