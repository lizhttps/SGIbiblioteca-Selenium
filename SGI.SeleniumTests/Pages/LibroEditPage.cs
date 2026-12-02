using OpenQA.Selenium;

namespace SGI.SeleniumTests.Pages
{
    public class LibroEditPage : BasePage
    {
        public static readonly By TituloInput = By.Id("Titulo");
        public static readonly By AutorInput = By.Id("Autor");
        public static readonly By IsbnInput = By.Id("ISBN");
        public static readonly By CategoriaInput = By.Id("Categoria");
        public static readonly By ImagenUrlInput = By.Id("ImagenUrl");
        public static readonly By CantidadTotalInput = By.Id("CantidadTotal");
        public static readonly By CantidadDisponibleInput = By.Id("CantidadDisponible");
        private static readonly By SubmitButton = By.CssSelector("main form button[type='submit']");
        private static readonly By CancelLink = By.CssSelector("a.btn-outline-secondary");

        public LibroEditPage(IWebDriver driver, string baseUrl, int timeoutSeconds = 10)
            : base(driver, baseUrl, timeoutSeconds) { }

        public string GetTituloValue() => WaitVisible(TituloInput).GetAttribute("value") ?? string.Empty;

        public void SetTitulo(string titulo) => ClearAndType(TituloInput, titulo);

        public void SetQuantities(int total, int disponible)
        {
            ClearAndType(CantidadTotalInput, total.ToString());
            ClearAndType(CantidadDisponibleInput, disponible.ToString());
        }

        public void Submit() => WaitClickable(SubmitButton).Click();
        public void Cancel() => WaitClickable(CancelLink).Click();
    }
}
