using OpenQA.Selenium;

namespace SGI.SeleniumTests.Pages
{
    public class LibroDetailsPage : BasePage
    {
        private static readonly By DetailsContainer = By.CssSelector("dl.row");
        private static readonly By BackLink = By.CssSelector("a.btn-secondary");

        public LibroDetailsPage(IWebDriver driver, string baseUrl, int timeoutSeconds = 10)
            : base(driver, baseUrl, timeoutSeconds) { }

        public void NavigateById(int id) => Driver.Navigate().GoToUrl($"{BaseUrl}/Libro/Details/{id}");

        public string GetDetailsText() => WaitVisible(DetailsContainer).Text;

        public void ClickBack() => WaitClickable(BackLink).Click();
    }
}
