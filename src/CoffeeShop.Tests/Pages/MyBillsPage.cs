using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CoffeeShop.Tests.Pages
{
    /// <summary>
    /// Trang danh sách hóa đơn của nhân viên (/Bills/MyBills).
    /// </summary>
    public class MyBillsPage : BasePage
    {
        private readonly By _headerTitle = By.CssSelector(".ad-page-header h1");
        private readonly By _codeFilter = By.CssSelector("input[name='code']");
        private readonly By _filterBtn = By.CssSelector("form button.btn-primary");
        private readonly By _billRows = By.CssSelector("table tbody tr");

        public MyBillsPage(IWebDriver driver, WebDriverWait wait) : base(driver, wait)
        {
        }

        public void Open(string baseUrl)
        {
            Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Bills/MyBills");
            WaitVisible(_headerTitle);
        }

        public bool IsLoaded() => WaitUrlContains("/Bills/MyBills") && IsDisplayed(_headerTitle);

        public void FilterByStatus(string status)
        {
            var href = string.IsNullOrEmpty(status) ? "?" : $"status={status}";
            var link = Driver.FindElements(By.CssSelector(".ad-toolbar a.pos-pill"))
                .FirstOrDefault(a => (a.GetAttribute("href") ?? "").Contains(href, StringComparison.OrdinalIgnoreCase))
                ?? throw new NoSuchElementException($"Khong tim thay bo loc trang thai: {status}");
            link.Click();
        }

        public void FilterByCode(string code)
        {
            Type(_codeFilter, code);
            Click(_filterBtn);
        }

        public int GetRowCount() => Driver.FindElements(_billRows).Count;

        public string GetFirstBillCode() => GetText(By.CssSelector("table tbody tr:first-child td:first-child a")).Trim();
    }
}
