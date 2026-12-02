using OpenQA.Selenium;

namespace SGI.SeleniumTests.Pages
{
    public class LoginPage : BasePage
    {
        private static readonly By CorreoInput = By.Id("Correo");
        private static readonly By PasswordInput = By.Id("Password");
        private static readonly By SubmitButton = By.CssSelector("form button[type='submit']");
        private static readonly By ValidationSummary = By.CssSelector(".validation-summary-errors, div.text-danger");
        private static readonly By FieldValidationErrors = By.CssSelector("span.text-danger");
        private static readonly By LogoutButton = By.CssSelector("form[action='/Account/Logout'] button[type='submit']");

        public LoginPage(IWebDriver driver, string baseUrl, int timeoutSeconds = 10)
            : base(driver, baseUrl, timeoutSeconds) { }

        public void Navigate()
        {
            Driver.Navigate().GoToUrl($"{BaseUrl}/Account/Login");
            WaitVisible(CorreoInput);
        }

        public void Login(string correo, string password)
        {
            ClearAndType(CorreoInput, correo);
            ClearAndType(PasswordInput, password);
            WaitClickable(SubmitButton).Click();
        }

        public bool IsOnLoginPage()
        {
            if (Driver.Url.Contains("/Account/Login", StringComparison.OrdinalIgnoreCase))
                return true;
            return Driver.FindElements(CorreoInput).Count > 0 && Driver.FindElements(PasswordInput).Count > 0;
        }

        public bool IsLogoutButtonVisible()
        {
            try
            {
                var botones = Driver.FindElements(LogoutButton);
                return botones.Count > 0 && botones[0].Displayed;
            }
            catch
            {
                return false;
            }
        }

        public void Logout()
        {
            WaitClickable(LogoutButton).Click();
            Wait.Until(d => !IsLogoutButtonVisible());
        }

        public string GetErrorMessages()
        {
            var mensajes = new List<string>();
            foreach (var el in Driver.FindElements(ValidationSummary))
            {
                if (el.Displayed && !string.IsNullOrWhiteSpace(el.Text))
                    mensajes.Add(el.Text.Trim());
            }
            foreach (var el in Driver.FindElements(FieldValidationErrors))
            {
                if (el.Displayed && !string.IsNullOrWhiteSpace(el.Text))
                    mensajes.Add(el.Text.Trim());
            }
            return string.Join(" | ", mensajes);
        }
    }
}
