using CoffeeShop.Tests.Config;
using CoffeeShop.Tests.Pages;
using CoffeeShop.Tests.Scenario;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CoffeeShop.Tests.Utils
{
    /// <summary>
    /// Tái sử dụng phiên đăng nhập bằng authentication cookie cho các test
    /// không kiểm thử bản thân chức năng đăng nhập.
    /// </summary>
    public static class SessionLogin
    {
        private sealed class CachedSession
        {
            public required List<Cookie> Cookies { get; init; }
        }

        private static readonly object Sync = new();
        private static readonly Dictionary<string, CachedSession> Cache = new(StringComparer.OrdinalIgnoreCase);

        public static PosPage AsEmployee(IWebDriver driver, WebDriverWait wait, TestSettings settings, string email, string password)
        {
            return (PosPage)EnsureAuthenticated(driver, wait, settings, email, password, isManager: false);
        }

        public static AdminDashboardPage AsManager(IWebDriver driver, WebDriverWait wait, TestSettings settings, string email, string password)
        {
            return (AdminDashboardPage)EnsureAuthenticated(driver, wait, settings, email, password, isManager: true);
        }

        public static void Invalidate(string email)
        {
            lock (Sync)
            {
                Cache.Remove(email);
            }
        }

        public static void InvalidateAll()
        {
            lock (Sync)
            {
                Cache.Clear();
            }
        }

        private static BasePage EnsureAuthenticated(
            IWebDriver driver,
            WebDriverWait wait,
            TestSettings settings,
            string email,
            string password,
            bool isManager)
        {
            var expectedUrlPart = isManager ? "/Home/AdminDashboard" : "/Bills/Create";
            if (settings.SessionCacheEnabled)
            {
                var restored = TryRestoreCachedSession(driver, wait, settings, email, expectedUrlPart, isManager);
                if (restored != null) return restored;
            }

            return LoginThroughUi(driver, wait, settings, email, password, isManager, expectedUrlPart, allowAutoRestore: true);
        }

        private static BasePage? TryRestoreCachedSession(
            IWebDriver driver,
            WebDriverWait wait,
            TestSettings settings,
            string email,
            string expectedUrlPart,
            bool isManager)
        {
            CachedSession? cached;
            lock (Sync)
            {
                Cache.TryGetValue(email, out cached);
            }
            if (cached == null) return null;

            try
            {
                driver.Manage().Cookies.DeleteAllCookies();
                // BrowserSession đã dọn xong thường đỗ sẵn trên domain app; chỉ cần
                // điều hướng tới /Login/Login khi đang ở origin khác (AddCookie yêu cầu domain khớp).
                if (!driver.Url.StartsWith(settings.BaseUrl.TrimEnd('/'), StringComparison.OrdinalIgnoreCase))
                {
                    driver.Navigate().GoToUrl($"{settings.BaseUrl.TrimEnd('/')}/Login/Login");
                }
                foreach (var cookie in cached.Cookies)
                {
                    driver.Manage().Cookies.AddCookie(cookie);
                }

                var targetUrl = $"{settings.BaseUrl}{expectedUrlPart}";
                driver.Navigate().GoToUrl(targetUrl);
                if (driver.Url.Contains(expectedUrlPart, StringComparison.OrdinalIgnoreCase) &&
                    !driver.Url.Contains("/Login/Login", StringComparison.OrdinalIgnoreCase))
                {
                    return CreatePage(driver, wait, isManager);
                }
            }
            catch (Exception ex) when (ex is WebDriverException || ex is InvalidOperationException)
            {
                TestContext.Progress.WriteLine($"Session cache cua {email} khong con hieu luc: {ex.Message}");
            }

            Invalidate(email);
            return null;
        }

        private static BasePage LoginThroughUi(
            IWebDriver driver,
            WebDriverWait wait,
            TestSettings settings,
            string email,
            string password,
            bool isManager,
            string expectedUrlPart,
            bool allowAutoRestore)
        {
            try
            {
                var page = PerformUiLogin(driver, wait, settings, email, password, isManager);
                CacheCookies(driver, settings, email);
                return page;
            }
            catch (Exception ex) when (allowAutoRestore && settings.AutoRestoreUserOnLoginFailure &&
                                       (ex is InvalidOperationException || ex is WebDriverException))
            {
                TestContext.Progress.WriteLine($"Dang nhap {email} that bai, thu khoi phuc baseline va dang nhap lai: {ex.Message}");
                ScenarioBaseline.RestoreByEmail(email);
                Invalidate(email);
                return LoginThroughUi(driver, wait, settings, email, password, isManager, expectedUrlPart, allowAutoRestore: false);
            }
        }

        private static BasePage PerformUiLogin(
            IWebDriver driver,
            WebDriverWait wait,
            TestSettings settings,
            string email,
            string password,
            bool isManager)
        {
            var login = new LoginPage(driver, wait);
            login.Open(settings.BaseUrl);
            return isManager
                ? login.LoginAsManager(email, password)
                : login.LoginAsEmployee(email, password);
        }

        private static void CacheCookies(IWebDriver driver, TestSettings settings, string email)
        {
            if (!settings.SessionCacheEnabled) return;

            var cookies = driver.Manage().Cookies.AllCookies.ToList();
            if (cookies.Count == 0) return;

            lock (Sync)
            {
                Cache[email] = new CachedSession { Cookies = cookies };
            }
        }

        private static BasePage CreatePage(IWebDriver driver, WebDriverWait wait, bool isManager)
        {
            return isManager
                ? new AdminDashboardPage(driver, wait)
                : new PosPage(driver, wait);
        }
    }
}
