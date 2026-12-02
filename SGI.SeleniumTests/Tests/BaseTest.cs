using System.Diagnostics;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SGI.SeleniumTests.Config;
using SGI.SeleniumTests.Pages;
using SGI.SeleniumTests.Utils;

namespace SGI.SeleniumTests.Tests;

public abstract class BaseTest
{
    protected IWebDriver Driver = null!;
    protected TestSettings Settings = null!;
    protected WebDriverWait Wait = null!;
    private Stopwatch _stopwatch = null!;

    protected abstract string StoryName { get; }
    protected abstract string JiraStoryId { get; }

    [SetUp]
    public void SetUp()
    {
        Settings = TestSettings.Load();
        Driver = DriverFactory.CreateDriver(Settings);
        Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(Settings.TimeoutSeconds));
        _stopwatch = Stopwatch.StartNew();
    }

    [TearDown]
    public void TearDown()
    {
        _stopwatch.Stop();
        var context = TestContext.CurrentContext;
        var status = context.Result.Outcome.Status == TestStatus.Passed ? "Passed" : "Failed";
        string? screenshotPath = null;

        try
        {
            if (Driver != null)
            {
                screenshotPath = ScreenshotHelper.Capture(Driver, context.Test.Name);
            }
        }
        catch (Exception ex)
        {
            TestContext.Progress.WriteLine($"No se pudo tomar captura: {ex.Message}");
        }
        finally
        {
            Driver?.Quit();
            Driver?.Dispose();
        }

        var props = context.Test.Properties;
        var jiraId = props.ContainsKey("JiraId") ? props.Get("JiraId")?.ToString() ?? JiraStoryId : JiraStoryId;
        var testCode = props.ContainsKey("TestCode") ? props.Get("TestCode")?.ToString() ?? context.Test.Name : context.Test.Name;
        var testType = props.ContainsKey("TestType") ? props.Get("TestType")?.ToString() ?? "Funcional" : "Funcional";

        HtmlReportGenerator.AddResult(new TestResultEntry
        {
            Story = StoryName,
            JiraId = jiraId,
            TestCode = testCode,
            TestType = testType,
            TestName = context.Test.Name,
            Status = status,
            DurationSeconds = _stopwatch.Elapsed.TotalSeconds,
            ErrorMessage = context.Result.Message,
            ScreenshotRelativePath = screenshotPath,
            ExecutedAt = DateTime.Now
        });

        HtmlReportGenerator.GenerateReport(Settings.BaseUrl, Settings.Browser);
    }

    protected void EnsureBibliotecarioCredentialsConfigured()
    {
        if (string.IsNullOrWhiteSpace(Settings.BibliotecarioEmail) ||
            string.IsNullOrWhiteSpace(Settings.BibliotecarioPassword))
        {
            Assert.Fail(
                "Faltan credenciales de Bibliotecario. Configura 'BibliotecarioEmail' y 'BibliotecarioPassword' " +
                "en appsettings.Local.json o en las variables de entorno SGI_BIBLIOTECARIO_EMAIL / SGI_BIBLIOTECARIO_PASSWORD.");
        }
    }

    protected void LoginAsBibliotecario()
    {
        EnsureBibliotecarioCredentialsConfigured();
        var loginPage = new LoginPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
        loginPage.Navigate();
        loginPage.Login(Settings.BibliotecarioEmail, Settings.BibliotecarioPassword);
        Wait.Until(d => loginPage.IsLogoutButtonVisible());
    }

    protected string CreateUniqueTestBook(string titlePrefix = "Selenium QA")
    {
        var suffix = DateTime.Now.ToString("yyyyMMddHHmmssfff");
        var titulo = $"{titlePrefix} {suffix}";
        var isbn = $"978-{suffix[^10..]}";

        var indexPage = new LibroIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
        indexPage.Navigate();
        indexPage.ClickNewLibro();

        var createPage = new LibroCreatePage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
        createPage.FillForm(titulo, "Autor QA", isbn, "QA Testing", 5, 3);
        createPage.Submit();

        Wait.Until(d => d.Url.EndsWith("/Libro", StringComparison.OrdinalIgnoreCase) ||
                        d.Url.Contains("/Libro/Index", StringComparison.OrdinalIgnoreCase));
        return titulo;
    }
}
