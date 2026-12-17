using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CoffeeShop.Tests.Pages
{
    /// <summary>
    /// Trang quản lý khuyến mãi (/Promotions/Index, Create, Edit).
    /// </summary>
    public class PromotionsPage : BasePage
    {
        private readonly By _headerTitle = By.CssSelector(".ad-page-header h1");
        private readonly By _createLink = By.CssSelector("a[href='/Promotions/Create']");
        private readonly By _codeInput = By.Id("Code");
        private readonly By _nameInput = By.Id("Name");
        private readonly By _discountTypeSelect = By.Id("DiscountType");
        private readonly By _discountValueInput = By.Id("DiscountValue");
        private readonly By _minOrderInput = By.Id("MinOrder");
        private readonly By _activeCheck = By.Id("Active");
        private static readonly By[] SubmitErrorLocators =
        {
            By.CssSelector("span[data-valmsg-for], .validation-summary-errors, div[data-valmsg-summary='true']")
        };

        private readonly By _saveBtn = By.CssSelector("form button.btn-primary");

        public PromotionsPage(IWebDriver driver, WebDriverWait wait) : base(driver, wait)
        {
        }

        public void Open(string baseUrl)
        {
            Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Promotions/Index");
            WaitVisible(_headerTitle);
        }

        public bool IsLoaded() => WaitUrlContains("/Promotions") && IsDisplayed(_headerTitle);

        public void ClickCreate() => Click(_createLink);

        public void FillAndSubmitForm(string code, string name, string discountType, string discountValue, string minOrder = "0", bool active = true)
        {
            Type(_codeInput, code);
            Type(_nameInput, name);
            SelectByValue(_discountTypeSelect, discountType);
            Type(_discountValueInput, discountValue);
            Type(_minOrderInput, minOrder);
            SetCheckbox(_activeCheck, active);
            Click(_saveBtn);
            WaitForSubmitOutcome(new[] { "/Promotions/Create", "/Promotions/Edit" }, SubmitErrorLocators);
            if (Driver.Url.Contains("/Promotions/Index", StringComparison.OrdinalIgnoreCase))
            {
                WaitVisible(_headerTitle);
            }
        }

        public bool ContainsPromotion(string code)
        {
            return Driver.FindElements(By.CssSelector("table tbody tr td:first-child"))
                .Any(td => td.Text.Trim().Equals(code, StringComparison.OrdinalIgnoreCase));
        }

        public void DeletePromotion(string code)
        {
            var row = Driver.FindElements(By.CssSelector("table tbody tr"))
                .FirstOrDefault(r => r.FindElement(By.CssSelector("td:first-child")).Text.Trim().Equals(code, StringComparison.OrdinalIgnoreCase))
                ?? throw new NoSuchElementException($"Khong tim thay khuyen mai: {code}");
            row.FindElement(By.CssSelector("form[action='/Promotions/Delete'] button.btn-danger")).Click();
            AcceptAlertIfPresent();
            WaitUrlContains("/Promotions");
        }
    }
}
