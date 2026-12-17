using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CoffeeShop.Tests.Pages
{
    /// <summary>
    /// Trang quản lý danh mục đồ uống (/Categories/Index, Create, Edit, Delete).
    /// </summary>
    public class CategoriesPage : BasePage
    {
        private readonly By _headerTitle = By.CssSelector(".ad-page-header h1");
        private readonly By _createLink = By.CssSelector("a[href='/Categories/Create']");
        private readonly By _keywordInput = By.CssSelector("input[name='keyword']");
        private readonly By _searchBtn = By.CssSelector("form button.btn-outline-primary");

        private readonly By _nameInput = By.Id("Name");
        private readonly By _descInput = By.Id("Description");
        private readonly By _activeCheck = By.Id("Active");
        private readonly By _saveBtn = By.CssSelector("form button.btn-primary");
        private readonly By _nameError = By.CssSelector("span[data-valmsg-for='Name']");
        private readonly By _confirmDeleteBtn = By.CssSelector("form[action*='/Categories/DeleteConfirmed'] button.btn-danger");

        public CategoriesPage(IWebDriver driver, WebDriverWait wait) : base(driver, wait)
        {
        }

        public void Open(string baseUrl)
        {
            Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Categories/Index");
            WaitVisible(_headerTitle);
        }

        public bool IsLoaded() => WaitUrlContains("/Categories") && IsDisplayed(_headerTitle);

        public void Search(string keyword)
        {
            Type(_keywordInput, keyword);
            Click(_searchBtn);
            Wait.Until(d => d.Url.Contains("keyword=", StringComparison.OrdinalIgnoreCase)
                            && d.FindElement(_keywordInput).GetAttribute("value") == keyword);
        }

        public void ClickCreate() => Click(_createLink);

        public void FillAndSubmitForm(string name, string description, bool active = true)
        {
            Type(_nameInput, name);
            Type(_descInput, description);
            SetCheckbox(_activeCheck, active);
            Click(_saveBtn);
        }

        public string GetNameValidationError() => IsDisplayedQuick(_nameError) ? GetText(_nameError).Trim() : string.Empty;

        public bool ContainsCategory(string name)
        {
            for (int i = 0; i < 3; i++)
            {
                try
                {
                    return Driver.FindElements(By.CssSelector("table tbody tr td:first-child"))
                        .Any(td => td.Text.Trim().Equals(name, StringComparison.OrdinalIgnoreCase));
                }
                catch (StaleElementReferenceException)
                {
                    // Thử lại nếu DOM vừa cập nhật
                }
            }
            return false;
        }

        public void EditCategory(string name, string newName, string newDescription)
        {
            var row = FindRowByName(name);
            row.FindElement(By.CssSelector("a[href*='/Categories/Edit/']")).Click();
            WaitVisible(_nameInput);
            FillAndSubmitForm(newName, newDescription);
            Wait.Until(d => !d.Url.Contains("/Categories/Edit/", StringComparison.OrdinalIgnoreCase));
        }

        public void DeleteCategory(string name)
        {
            var row = FindRowByName(name);
            row.FindElement(By.CssSelector("a[href*='/Categories/Delete/']")).Click();
            Click(_confirmDeleteBtn);
            Wait.Until(d => !d.Url.Contains("/Categories/Delete/", StringComparison.OrdinalIgnoreCase));
        }

        private IWebElement FindRowByName(string name)
        {
            return Driver.FindElements(By.CssSelector("table tbody tr"))
                .FirstOrDefault(r => r.FindElement(By.CssSelector("td:first-child")).Text.Trim().Equals(name, StringComparison.OrdinalIgnoreCase))
                ?? throw new NoSuchElementException($"Khong tim thay danh muc: {name}");
        }
    }
}
