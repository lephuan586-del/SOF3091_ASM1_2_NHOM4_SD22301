using CoffeeShop.Tests.Config;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CoffeeShop.Tests.Pages
{
    /// <summary>
    /// Trang quản lý đồ uống (/Drinks/Index, Create, Edit, Delete).
    /// </summary>
    public class DrinksPage : BasePage
    {
        private readonly By _headerTitle = By.CssSelector(".ad-page-header h1");
        private readonly By _createLink = By.CssSelector("a[href='/Drinks/Create']");
        private readonly By _nameFilterInput = By.CssSelector("input[name='name']");
        private readonly By _filterBtn = By.CssSelector("form button.btn-outline-primary");

        private readonly By _categorySelect = By.Id("CategoryId");
        private readonly By _nameInput = By.Id("Name");
        private readonly By _priceInput = By.Id("Price");
        private readonly By _descInput = By.Id("Description");
        private readonly By _activeCheck = By.Id("Active");
        private readonly By _saveBtn = By.CssSelector("form button.btn-primary");

        private static readonly By[] SubmitErrorLocators =
        {
            By.CssSelector("span[data-valmsg-for], .validation-summary-errors, div[data-valmsg-summary='true']")
        };

        private readonly By _nameError = By.CssSelector("span[data-valmsg-for='Name']");
        private readonly By _priceError = By.CssSelector("span[data-valmsg-for='Price']");

        public DrinksPage(IWebDriver driver, WebDriverWait wait) : base(driver, wait)
        {
        }

        public void Open(string baseUrl)
        {
            Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Drinks/Index");
            WaitVisible(_headerTitle);
        }

        public bool IsLoaded() => WaitUrlContains("/Drinks") && IsDisplayed(_headerTitle);

        public void SearchByName(string name)
        {
            Type(_nameFilterInput, name);
            Click(_filterBtn);
            WaitUrlContains("name=");
        }

        public void ClickCreate() => Click(_createLink);

        public void FillAndSubmitForm(string name, string price, string description = "", bool active = true, string? categoryText = null)
        {
            if (!string.IsNullOrEmpty(categoryText))
            {
                SelectByText(_categorySelect, categoryText);
            }
            Type(_nameInput, name);
            Type(_priceInput, price);
            Type(_descInput, description);
            SetCheckbox(_activeCheck, active);
            Click(_saveBtn);
            WaitForSubmitOutcome(new[] { "/Drinks/Create", "/Drinks/Edit" }, SubmitErrorLocators);
            if (Driver.Url.Contains("/Drinks/Index", StringComparison.OrdinalIgnoreCase))
            {
                WaitVisible(_headerTitle);
            }
        }

        public string GetValidationError()
        {
            var error = WaitAnyVisibleWithin(ConfigReader.Settings.NegativeCheckTimeoutMs, _nameError, _priceError);
            return error?.Text.Trim() ?? string.Empty;
        }

        public bool ContainsDrink(string name)
        {
            return Driver.FindElements(By.CssSelector("table tbody tr td:nth-child(2)"))
                .Any(td => td.Text.Trim().Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public void EditDrink(string currentName, string newName, string newPrice)
        {
            var row = FindRowByName(currentName);
            row.FindElement(By.CssSelector("a[href*='/Drinks/Edit/']")).Click();
            WaitVisible(_nameInput);
            FillAndSubmitForm(newName, newPrice);
            Wait.Until(d => !d.Url.Contains("/Drinks/Edit/", StringComparison.OrdinalIgnoreCase));
        }

        public void DeleteDrink(string name)
        {
            var row = FindRowByName(name);
            row.FindElement(By.CssSelector("a[href*='/Drinks/Delete/']")).Click();
            Click(By.CssSelector("form button.btn-danger"));
            Wait.Until(d => !d.Url.Contains("/Drinks/Delete/", StringComparison.OrdinalIgnoreCase));
        }

        private IWebElement FindRowByName(string name)
        {
            return Driver.FindElements(By.CssSelector("table tbody tr"))
                .FirstOrDefault(r => r.FindElement(By.CssSelector("td:nth-child(2)")).Text.Trim().Equals(name, StringComparison.OrdinalIgnoreCase))
                ?? throw new NoSuchElementException($"Khong tim thay do uong: {name}");
        }
    }
}
