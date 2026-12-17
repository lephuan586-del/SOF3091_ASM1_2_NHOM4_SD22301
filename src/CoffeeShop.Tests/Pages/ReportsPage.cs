using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CoffeeShop.Tests.Pages
{
    /// <summary>
    /// Trang báo cáo doanh thu (/Reports/Index) và báo cáo hội viên (/Reports/MemberReport).
    /// </summary>
    public class ReportsPage : BasePage
    {
        private readonly By _headerTitle = By.CssSelector(".ad-page-header h1");
        private readonly By _fromInput = By.CssSelector("input[name='from']");
        private readonly By _toInput = By.CssSelector("input[name='to']");
        private readonly By _submitFilterBtn = By.CssSelector("form button.btn-primary");
        private readonly By _kpiValues = By.CssSelector(".ad-kpi .kpi-value");

        public ReportsPage(IWebDriver driver, WebDriverWait wait) : base(driver, wait)
        {
        }

        public void OpenRevenueReport(string baseUrl)
        {
            Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Reports/Index");
            WaitVisible(_headerTitle);
        }

        public void OpenMemberReport(string baseUrl)
        {
            Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Reports/MemberReport");
            WaitVisible(_headerTitle);
        }

        public bool IsRevenueReportLoaded() => WaitUrlContains("/Reports/Index") && IsDisplayed(_headerTitle);
        public bool IsMemberReportLoaded() => WaitUrlContains("/Reports/MemberReport") && IsDisplayed(_headerTitle);

        public void FilterByDateRange(string fromYyyyMmDd, string toYyyyMmDd)
        {
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].value = arguments[1];", WaitVisible(_fromInput), fromYyyyMmDd);
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].value = arguments[1];", WaitVisible(_toInput), toYyyyMmDd);
            var urlBefore = Driver.Url;
            Click(_submitFilterBtn);
            WaitForGetSubmit(urlBefore, _fromInput);
        }

        public int GetKpiCount() => Driver.FindElements(_kpiValues).Count;
    }
}
