using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CoffeeShop.Tests.Pages
{
    /// <summary>
    /// Trang tổng quan quản lý (/Home/AdminDashboard) và thanh điều hướng Admin.
    /// </summary>
    public class AdminDashboardPage : BasePage
    {
        private readonly By _headerTitle = By.CssSelector(".ad-page-header h1");
        private readonly By _logoutButton = By.CssSelector(".ad-side-user .ad-logout-btn");

        public AdminDashboardPage(IWebDriver driver, WebDriverWait wait) : base(driver, wait)
        {
        }

        public void Open(string baseUrl)
        {
            Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Home/AdminDashboard");
        }

        public bool IsLoaded()
        {
            return WaitUrlContains("/Home/AdminDashboard") && IsDisplayed(_headerTitle);
        }

        public string GetHeaderTitle() => GetText(_headerTitle).Trim();

        public LoginPage Logout()
        {
            Click(_logoutButton);
            WaitUrlContains("/Login/Login");
            return new LoginPage(Driver, Wait);
        }
    }
}
