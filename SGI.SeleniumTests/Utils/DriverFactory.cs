using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using SGI.SeleniumTests.Config;

namespace SGI.SeleniumTests.Utils
{
    public static class DriverFactory
    {
        public static IWebDriver CreateDriver(TestSettings settings)
        {
            string navegador = settings.Browser.Trim().ToLower();
            IWebDriver driver;

            if (navegador == "firefox")
            {
                var options = new FirefoxOptions();
                options.AcceptInsecureCertificates = true;
                if (settings.Headless)
                {
                    options.AddArgument("--headless");
                }
                driver = new FirefoxDriver(options);
            }
            else if (navegador == "edge")
            {
                var options = new EdgeOptions();
                options.AcceptInsecureCertificates = true;
                options.AddArgument("--ignore-certificate-errors");
                if (settings.Headless)
                {
                    options.AddArgument("--headless");
                }
                driver = new EdgeDriver(options);
            }
            else
            {
                var options = new ChromeOptions();
                options.AcceptInsecureCertificates = true;
                options.AddArgument("--ignore-certificate-errors");
                if (settings.Headless)
                {
                    options.AddArgument("--headless");
                }
                driver = new ChromeDriver(options);
            }

            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(30);
            driver.Manage().Window.Maximize();
            return driver;
        }
    }
}
