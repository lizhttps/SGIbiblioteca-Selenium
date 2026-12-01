using OpenQA.Selenium;

namespace SGI.SeleniumTests.Utils;

public static class ScreenshotHelper
{
    public static string Capture(IWebDriver driver, string testName)
    {
        var baseDir = AppDomain.CurrentDomain.BaseDirectory;
        var screenshotsDir = Path.Combine(baseDir, "Screenshots");
        Directory.CreateDirectory(screenshotsDir);

        var safeName = string.Join("_", testName.Split(Path.GetInvalidFileNameChars()));
        var fileName = $"{safeName}_{DateTime.Now:yyyyMMdd_HHmmss_fff}.png";
        var fullPath = Path.Combine(screenshotsDir, fileName);

        var screenshot = ((ITakesScreenshot)driver).GetScreenshot();
        screenshot.SaveAsFile(fullPath);

        // Return relative path from Reports/TestReport.html to Screenshots/<fileName>
        return Path.Combine("..", "Screenshots", fileName).Replace("\\", "/");
    }
}
