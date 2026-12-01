using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using SGI.SeleniumTests.Config;

namespace SGI.SeleniumTests.Utils;

public static class DriverFactory
{
    public static IWebDriver CreateDriver(TestSettings settings)
    {
        IWebDriver driver = settings.Browser.Trim().ToLowerInvariant() switch
        {
            "edge" => CreateEdgeDriver(settings),
            "firefox" => CreateFirefoxDriver(settings),
            _ => CreateChromeDriver(settings)
        };

        driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(30);
        driver.Manage().Window.Maximize();
        return driver;
    }

    private static IWebDriver CreateFirefoxDriver(TestSettings settings)
    {
        var options = new FirefoxOptions
        {
            AcceptInsecureCertificates = true
        };
        if (settings.Headless)
        {
            options.AddArgument("--headless");
            options.AddArgument("--width=1920");
            options.AddArgument("--height=1080");
        }
        return new FirefoxDriver(options);
    }

    private static IWebDriver CreateChromeDriver(TestSettings settings)
    {
        var options = new ChromeOptions
        {
            AcceptInsecureCertificates = true
        };
        options.AddArgument("--ignore-certificate-errors");
        options.AddArgument("--disable-gpu");
        options.AddArgument("--no-sandbox");
        if (settings.Headless)
        {
            options.AddArgument("--headless=new");
            options.AddArgument("--window-size=1920,1080");
        }
        return new ChromeDriver(options);
    }

    private static IWebDriver CreateEdgeDriver(TestSettings settings)
    {
        var options = new EdgeOptions
        {
            AcceptInsecureCertificates = true
        };
        options.AddArgument("--ignore-certificate-errors");
        if (settings.Headless)
        {
            options.AddArgument("--headless=new");
            options.AddArgument("--window-size=1920,1080");
        }
        return new EdgeDriver(options);
    }
}
