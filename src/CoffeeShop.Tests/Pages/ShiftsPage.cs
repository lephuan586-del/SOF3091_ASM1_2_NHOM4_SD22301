using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CoffeeShop.Tests.Pages
{
    /// <summary>
    /// Trang quản lý ca làm việc (/Shifts/Index, Create, Edit).
    /// </summary>
    public class ShiftsPage : BasePage
    {
        private readonly By _headerTitle = By.CssSelector(".ad-page-header h1");
        private readonly By _createLink = By.CssSelector("a[href='/Shifts/Create']");
        private readonly By _nameInput = By.Id("Name");
        private readonly By _startTimeInput = By.Id("StartTime");
        private readonly By _endTimeInput = By.Id("EndTime");
        private readonly By _activeCheck = By.Id("Active");
        private readonly By _saveBtn = By.CssSelector("form button.btn-primary");

        public ShiftsPage(IWebDriver driver, WebDriverWait wait) : base(driver, wait)
        {
        }

        public void Open(string baseUrl)
        {
            Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Shifts/Index");
            WaitVisible(_headerTitle);
        }

        public bool IsLoaded() => WaitUrlContains("/Shifts") && IsDisplayed(_headerTitle);

        public void ClickCreate() => Click(_createLink);

        public void FillAndSubmitForm(string name, string startTime, string endTime, bool active = true)
        {
            Type(_nameInput, name);
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].value = arguments[1];", WaitVisible(_startTimeInput), startTime);
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].value = arguments[1];", WaitVisible(_endTimeInput), endTime);
            SetCheckbox(_activeCheck, active);
            Click(_saveBtn);
            WaitUrlContains("/Shifts");
        }

        public bool ContainsShift(string name)
        {
            return Driver.FindElements(By.CssSelector("table tbody tr td:first-child"))
                .Any(td => td.Text.Trim().Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public void DeleteShift(string name)
        {
            var row = Driver.FindElements(By.CssSelector("table tbody tr"))
                .FirstOrDefault(r => r.FindElement(By.CssSelector("td:first-child")).Text.Trim().Equals(name, StringComparison.OrdinalIgnoreCase))
                ?? throw new NoSuchElementException($"Khong tim thay ca: {name}");
            row.FindElement(By.CssSelector("form[action='/Shifts/Delete'] button.btn-danger")).Click();
            AcceptAlertIfPresent();
            WaitUrlContains("/Shifts");
        }
    }
}
