using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CoffeeShop.Tests.Pages
{
    /// <summary>
    /// Trang quản lý nhân viên (/Users/Index, Create, Edit).
    /// </summary>
    public class UsersPage : BasePage
    {
        private readonly By _headerTitle = By.CssSelector(".ad-page-header h1");
        private readonly By _createLink = By.CssSelector("a[href='/Users/Create']");
        private readonly By _fullNameInput = By.CssSelector("input[name='FullName']");
        private readonly By _phoneInput = By.CssSelector("input[name='Phone']");
        private readonly By _emailInput = By.CssSelector("input[name='Email']");
        private readonly By _passwordInput = By.CssSelector("input[name='Password']");
        private readonly By _roleCheck = By.Id("role");
        private readonly By _activeCheck = By.Id("active");
        private readonly By _saveBtn = By.CssSelector("form button.btn-primary");

        public UsersPage(IWebDriver driver, WebDriverWait wait) : base(driver, wait)
        {
        }

        public void Open(string baseUrl)
        {
            Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Users/Index");
            WaitVisible(_headerTitle);
        }

        public bool IsLoaded() => WaitUrlContains("/Users") && IsDisplayed(_headerTitle);

        public void ClickCreate() => Click(_createLink);

        public void CreateUser(string fullName, string phone, string email, string password, bool isManager = false, bool active = true)
        {
            Type(_fullNameInput, fullName);
            Type(_phoneInput, phone);
            Type(_emailInput, email);
            Type(_passwordInput, password);
            SetCheckbox(_roleCheck, isManager);
            SetCheckbox(_activeCheck, active);
            Click(_saveBtn);
            WaitUrlContains("/Users");
        }

        public bool ContainsUser(string email)
        {
            return Driver.FindElements(By.CssSelector("table tbody tr td:nth-child(2)"))
                .Any(td => td.Text.Trim().Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        public string GetUserStatus(string email)
        {
            var row = FindRowByEmail(email);
            return row.FindElement(By.CssSelector("td:nth-child(5)")).Text.Trim();
        }

        public void ToggleActive(string email)
        {
            var row = FindRowByEmail(email);
            row.FindElement(By.CssSelector("form[action='/Users/ToggleActive'] button")).Click();
            WaitVisible(_headerTitle);
        }

        private IWebElement FindRowByEmail(string email)
        {
            return Driver.FindElements(By.CssSelector("table tbody tr"))
                .FirstOrDefault(r => r.FindElement(By.CssSelector("td:nth-child(2)")).Text.Trim().Equals(email, StringComparison.OrdinalIgnoreCase))
                ?? throw new NoSuchElementException($"Khong tim thay nhan vien: {email}");
        }
    }
}
