using OpenQA.Selenium;

namespace SGI.SeleniumTests.Pages
{
    public class LibroDeletePage : BasePage
    {
        private static readonly By ConfirmTitle = By.CssSelector("h3.text-danger");
        private static readonly By ConfirmButton = By.CssSelector("main form button[type='submit']");
        private static readonly By CancelLink = By.CssSelector("a.btn-outline-secondary");

        public LibroDeletePage(IWebDriver driver, string baseUrl, int timeoutSeconds = 10)
            : base(driver, baseUrl, timeoutSeconds) { }

        public void NavigateById(int id) => Driver.Navigate().GoToUrl($"{BaseUrl}/Libro/Delete/{id}");

        public bool IsConfirmationHeadingVisible()
        {
            try
            {
                return WaitVisible(ConfirmTitle).Text.Contains("Eliminar", StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        public void ConfirmDelete() => WaitClickable(ConfirmButton).Click();
        public void Cancel() => WaitClickable(CancelLink).Click();
    }
}
