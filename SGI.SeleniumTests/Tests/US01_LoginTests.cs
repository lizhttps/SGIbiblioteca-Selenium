using SGI.SeleniumTests.Pages;

namespace SGI.SeleniumTests.Tests
{
    [TestFixture]
    public class US01_LoginTests : BaseTest
    {
        protected override string StoryName => "US-01: Iniciar sesión en el sistema como Bibliotecario";
        protected override string JiraStoryId => "SGIB-2";

        [Test]
        [Property("JiraId", "SGIB-7")]
        [Property("TestCode", "TC-01.1")]
        [Property("TestType", "Camino feliz")]
        public void TC01_1_LoginYLogout()
        {
            VerificarCredenciales();

            // Sin sesion debe mandar al login
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Libro/Index");
            Wait.Until(d => d.Url.Contains("/Account/Login", StringComparison.OrdinalIgnoreCase));

            var login = new LoginPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            login.Login(Settings.BibliotecarioEmail, Settings.BibliotecarioPassword);

            Wait.Until(d => !login.IsOnLoginPage() && login.IsLogoutButtonVisible());
            Assert.IsTrue(login.IsLogoutButtonVisible(), "no salio el boton de cerrar sesion");

            login.Logout();
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Libro/Index");
            Wait.Until(d => d.Url.Contains("/Account/Login", StringComparison.OrdinalIgnoreCase));
            Assert.IsTrue(login.IsOnLoginPage(), "despues de salir no volvio al login");
        }

        [Test]
        [Property("JiraId", "SGIB-8")]
        [Property("TestCode", "TC-01.2")]
        [Property("TestType", "Negativa")]
        public void TC01_2_CredencialesIncorrectas()
        {
            var login = new LoginPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            login.Navigate();
            login.Login("noexiste@test.com", "ClaveMala123!");

            Wait.Until(d => !string.IsNullOrWhiteSpace(login.GetErrorMessages()));
            Assert.IsTrue(login.IsOnLoginPage(), "debe seguir en login");
            Assert.IsFalse(login.IsLogoutButtonVisible(), "no debe iniciar sesion");
            Assert.IsNotEmpty(login.GetErrorMessages());
        }

        [Test]
        [Property("JiraId", "SGIB-9")]
        [Property("TestCode", "TC-01.3")]
        [Property("TestType", "Límites")]
        public void TC01_3_CamposVaciosYTextoLargo()
        {
            var login = new LoginPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            login.Navigate();

            login.Login("", "");
            Wait.Until(d => !string.IsNullOrWhiteSpace(login.GetErrorMessages()));
            Assert.IsTrue(login.IsOnLoginPage());

            var correoLargo = new string('a', 247) + "@test.com";
            var claveLarga = new string('x', 256);
            login.Login(correoLargo, claveLarga);

            Assert.IsTrue(login.IsOnLoginPage(), "se quedo fuera del login");
            Assert.That(Driver.PageSource, Does.Not.Contain("HTTP ERROR 500").IgnoreCase);
        }
    }
}
