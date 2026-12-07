using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CoffeeShop.Tests.Pages
{
    /// <summary>
    /// Trang tổng quan ca nhân viên (/Home/StaffDashboard).
    /// </summary>
    public class StaffDashboardPage : BasePage
    {
        private readonly By _headerTitle = By.CssSelector(".ad-page-header h1");
        private readonly By _openPosButton = By.CssSelector("a[href='/Bills/Create'].btn-primary");
        private readonly By _userDropdown = By.CssSelector(".stf-topbar-right .dropdown-toggle");
        private readonly By _logoutButton = By.CssSelector(".stf-topbar-right form[action*='Logout'] button");

        public StaffDashboardPage(IWebDriver driver, WebDriverWait wait) : base(driver, wait)
        {
        }

        public void Open(string baseUrl)
        {
            Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Home/StaffDashboard");
        }

        public bool IsLoaded()
        {
            return WaitUrlContains("/Home/StaffDashboard") && IsDisplayed(_headerTitle);
        }

        public string GetHeaderTitle() => GetText(_headerTitle).Trim();

        public LoginPage Logout()
        {
            Click(_userDropdown);
            Click(_logoutButton);
            WaitUrlContains("/Login/Login");
            return new LoginPage(Driver, Wait);
        }
    }
}
