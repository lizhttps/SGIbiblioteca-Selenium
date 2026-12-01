using Microsoft.Extensions.Configuration;

namespace SGI.SeleniumTests.Config;

public class TestSettings
{
    public string BaseUrl { get; set; } = "https://localhost:7044";
    public string Browser { get; set; } = "Chrome";
    public bool Headless { get; set; } = false;
    public int TimeoutSeconds { get; set; } = 10;
    public string BibliotecarioEmail { get; set; } = string.Empty;
    public string BibliotecarioPassword { get; set; } = string.Empty;

    public static TestSettings Load()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: false)
            .AddEnvironmentVariables(prefix: "SGI_TEST_")
            .Build();

        var settings = new TestSettings();
        config.GetSection("SeleniumSettings").Bind(settings);

        // Allow fallback to standard environment variables without prefix if set
        var envEmail = Environment.GetEnvironmentVariable("SGI_BIBLIOTECARIO_EMAIL");
        var envPass = Environment.GetEnvironmentVariable("SGI_BIBLIOTECARIO_PASSWORD");
        if (!string.IsNullOrWhiteSpace(envEmail)) settings.BibliotecarioEmail = envEmail;
        if (!string.IsNullOrWhiteSpace(envPass)) settings.BibliotecarioPassword = envPass;

        return settings;
    }
}
