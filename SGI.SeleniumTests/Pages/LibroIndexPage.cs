using OpenQA.Selenium;

namespace SGI.SeleniumTests.Pages
{
    public class LibroIndexPage : BasePage
    {
        private static readonly By SearchInput = By.Id("inputBuscador");
        private static readonly By ClearSearchButton = By.CssSelector("button[onclick='limpiarBuscador()']");
        private static readonly By NewLibroButton = By.CssSelector("a[href*='/Libro/Create']");
        private static readonly By BookCards = By.CssSelector(".tarjeta-libro");
        private static readonly By NoResultsBox = By.Id("sinResultados");

        public LibroIndexPage(IWebDriver driver, string baseUrl, int timeoutSeconds = 10)
            : base(driver, baseUrl, timeoutSeconds) { }

        public void Navigate()
        {
            Driver.Navigate().GoToUrl($"{BaseUrl}/Libro/Index");
            WaitVisible(SearchInput);
        }

        public void ClickNewLibro() => WaitClickable(NewLibroButton).Click();

        public void Search(string text)
        {
            ClearAndType(SearchInput, text);
            // Ejecuta el filtro JS directo para no depender del evento keyup
            var js = (IJavaScriptExecutor)Driver;
            js.ExecuteScript("if (typeof filtrarLibros === 'function') filtrarLibros();");
        }

        public void ClearSearch() => WaitClickable(ClearSearchButton).Click();

        public List<IWebElement> GetVisibleCards()
        {
            return Driver.FindElements(BookCards)
                .Where(c => c.Displayed && !c.GetAttribute("class").Contains("d-none"))
                .ToList();
        }

        public bool IsBookVisibleByTitleOrIsbn(string text)
        {
            return GetVisibleCards().Any(c => c.Text.Contains(text, StringComparison.OrdinalIgnoreCase));
        }

        public bool IsNoResultsVisible()
        {
            var el = Driver.FindElement(NoResultsBox);
            return el.Displayed && !el.GetAttribute("class").Contains("d-none");
        }

        public void ClickDetailsForBook(string text)
        {
            var card = GetVisibleCards().FirstOrDefault(c => c.Text.Contains(text, StringComparison.OrdinalIgnoreCase))
                ?? throw new NoSuchElementException($"No se encontro la tarjeta de '{text}'.");
            card.FindElement(By.CssSelector("a[href*='/Libro/Details/']")).Click();
        }

        public void ClickEditForBook(string text)
        {
            var card = GetVisibleCards().FirstOrDefault(c => c.Text.Contains(text, StringComparison.OrdinalIgnoreCase))
                ?? throw new NoSuchElementException($"No se encontro la tarjeta de '{text}'.");
            card.FindElement(By.CssSelector("a[href*='/Libro/Edit/']")).Click();
        }

        public void ClickDeleteForBook(string text)
        {
            var card = GetVisibleCards().FirstOrDefault(c => c.Text.Contains(text, StringComparison.OrdinalIgnoreCase))
                ?? throw new NoSuchElementException($"No se encontro la tarjeta de '{text}'.");
            card.FindElement(By.CssSelector("a[href*='/Libro/Delete/']")).Click();
        }
    }
}
