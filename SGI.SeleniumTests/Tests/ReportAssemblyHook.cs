using SGI.SeleniumTests.Config;
using SGI.SeleniumTests.Utils;

namespace SGI.SeleniumTests.Tests
{
    [SetUpFixture]
    public class ReportAssemblyHook
    {
        [OneTimeTearDown]
        public void GenerateFinalHtmlReport()
        {
            var settings = TestSettings.Load();
            var path = HtmlReportGenerator.GenerateReport(settings.BaseUrl, settings.Browser);
            TestContext.Progress.WriteLine($"Reporte HTML generado en: {path}");
        }
    }
}
