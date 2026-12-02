using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SGI.SeleniumTests.Pages
{
    public abstract class BasePage
    {
        protected readonly IWebDriver Driver;
        protected readonly WebDriverWait Wait;
        protected readonly string BaseUrl;

        protected BasePage(IWebDriver driver, string baseUrl, int timeoutSeconds = 10)
        {
            Driver = driver;
            BaseUrl = baseUrl.TrimEnd('/');
            Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        }

        protected IWebElement WaitVisible(By locator)
        {
            return Wait.Until(d =>
            {
                var el = d.FindElement(locator);
                return el.Displayed ? el : null;
            })!;
        }

        protected IWebElement WaitClickable(By locator)
        {
            return Wait.Until(d =>
            {
                var el = d.FindElement(locator);
                return (el.Displayed && el.Enabled) ? el : null;
            })!;
        }

        protected void ClearAndType(By locator, string text)
        {
            var el = WaitVisible(locator);
            el.Clear();
            if (!string.IsNullOrEmpty(text))
                el.SendKeys(text);
        }

        public string GetHtml5ValidationMessage(By locator)
        {
            var el = Driver.FindElement(locator);
            var js = (IJavaScriptExecutor)Driver;
            return js.ExecuteScript("return arguments[0].validationMessage;", el)?.ToString() ?? string.Empty;
        }

        public bool IsBrowserFormValid()
        {
            var js = (IJavaScriptExecutor)Driver;
            return (bool)(js.ExecuteScript("return document.querySelector('main form').checkValidity();") ?? false);
        }
    }
}
