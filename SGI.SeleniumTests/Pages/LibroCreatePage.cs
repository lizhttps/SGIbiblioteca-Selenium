using OpenQA.Selenium;

namespace SGI.SeleniumTests.Pages
{
    public class LibroCreatePage : BasePage
    {
        public static readonly By TituloInput = By.Id("Titulo");
        public static readonly By AutorInput = By.Id("Autor");
        public static readonly By IsbnInput = By.Id("ISBN");
        public static readonly By CategoriaInput = By.Id("Categoria");
        public static readonly By ImagenUrlInput = By.Id("ImagenUrl");
        public static readonly By CantidadTotalInput = By.Id("CantidadTotal");
        public static readonly By CantidadDisponibleInput = By.Id("CantidadDisponible");
        private static readonly By SubmitButton = By.CssSelector("main form button[type='submit']");

        public LibroCreatePage(IWebDriver driver, string baseUrl, int timeoutSeconds = 10)
            : base(driver, baseUrl, timeoutSeconds) { }

        public void FillForm(string titulo, string autor, string isbn, string categoria, int cantidadTotal, int cantidadDisponible, string? imagenUrl = null)
        {
            ClearAndType(TituloInput, titulo);
            ClearAndType(AutorInput, autor);
            ClearAndType(IsbnInput, isbn);
            ClearAndType(CategoriaInput, categoria);
            if (imagenUrl != null)
                ClearAndType(ImagenUrlInput, imagenUrl);
            ClearAndType(CantidadTotalInput, cantidadTotal.ToString());
            ClearAndType(CantidadDisponibleInput, cantidadDisponible.ToString());
        }

        public void Submit() => WaitClickable(SubmitButton).Click();
    }
}
