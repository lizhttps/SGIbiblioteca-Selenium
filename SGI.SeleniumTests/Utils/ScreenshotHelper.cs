using OpenQA.Selenium;

namespace SGI.SeleniumTests.Utils
{
    public static class ScreenshotHelper
    {
        public static string Capture(IWebDriver driver, string testName)
        {
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var carpetaCapturas = Path.Combine(baseDir, "screenshots");
            Directory.CreateDirectory(carpetaCapturas);

            var nombreLimpio = string.Join("_", testName.Split(Path.GetInvalidFileNameChars()));
            var archivo = $"{nombreLimpio}_{DateTime.Now:yyyyMMdd_HHmmss_fff}.png";
            var rutaCompleta = Path.Combine(carpetaCapturas, archivo);

            var screenshot = ((ITakesScreenshot)driver).GetScreenshot();
            screenshot.SaveAsFile(rutaCompleta);

            return Path.Combine("..", "screenshots", archivo).Replace("\\", "/");
        }
    }
}
