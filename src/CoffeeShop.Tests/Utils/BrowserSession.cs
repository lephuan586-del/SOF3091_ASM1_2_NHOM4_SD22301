using CoffeeShop.Tests.Config;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace CoffeeShop.Tests.Utils
{
    /// <summary>
    /// Quản lý vòng đời ChromeDriver dùng chung cho toàn bộ lần chạy test.
    /// </summary>
    public static class BrowserSession
    {
        private static readonly object Sync = new();
        private static IWebDriver? _driver;
        private static string? _mainWindowHandle;
        private static bool _shutdownRegistered;

        public static IWebDriver GetDriver(TestSettings settings)
        {
            if (!settings.ReuseBrowser)
            {
                return CreateDriver(settings);
            }

            lock (Sync)
            {
                if (_driver != null && IsAlive(_driver))
                {
                    return _driver;
                }

                QuitCurrentDriver();
                _driver = CreateDriver(settings);
                _mainWindowHandle = _driver.CurrentWindowHandle;
                RegisterShutdown();
                return _driver;
            }
        }

        public static void CleanupAfterTest(TestSettings settings)
        {
            var driver = _driver;
            if (driver == null || !settings.ReuseBrowser) return;

            try
            {
                CloseExtraWindows(driver);
                DismissAlert(driver);

                var onAppOrigin = driver.Url.StartsWith(settings.BaseUrl, StringComparison.OrdinalIgnoreCase);
                if (!onAppOrigin)
                {
                    driver.Navigate().GoToUrl($"{settings.BaseUrl}/Login/Login");
                }

                try
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("window.localStorage.clear(); window.sessionStorage.clear();");
                }
                catch (WebDriverException)
                {
                    // Trang lỗi/đang chuyển hướng: cookies vẫn được xóa bên dưới.
                }

                driver.Manage().Cookies.DeleteAllCookies();
                // Không điều hướng về about:blank: test tiếp theo luôn Navigate trước khi tương tác,
                // và SessionLogin cần browser đang ở domain app để AddCookie bỏ qua 1 page load.
            }
            catch (Exception ex) when (ex is WebDriverException || ex is InvalidOperationException)
            {
                TestContext.Progress.WriteLine($"Không cleanup được browser session: {ex.Message}");
                Invalidate();
            }
        }

        public static void Invalidate()
        {
            lock (Sync)
            {
                QuitCurrentDriver();
            }
        }

        public static void Shutdown()
        {
            lock (Sync)
            {
                QuitCurrentDriver();
            }
        }

        private static IWebDriver CreateDriver(TestSettings settings)
        {
            var options = new ChromeOptions();
            if (settings.Headless)
            {
                options.AddArgument("--headless=new");
                options.AddArgument("--no-sandbox");
                options.AddArgument("--disable-dev-shm-usage");
                options.AddArgument("--disable-gpu");
            }

            if (settings.UseIncognito)
            {
                options.AddArgument("--incognito");
            }
            if (settings.DisableExtensions) options.AddArgument("--disable-extensions");
            if (settings.DisableBackgroundNetworking) options.AddArgument("--disable-background-networking");
            if (settings.NoFirstRun) options.AddArgument("--no-first-run");
            if (settings.DisableDefaultApps) options.AddArgument("--disable-default-apps");
            options.AddArgument("--disable-notifications");
            options.AddArgument("--disable-features=PasswordLeakDetection");
            options.AddArgument("--window-size=1920,1080");
            if (!string.IsNullOrWhiteSpace(settings.ExtraChromeArgs))
            {
                foreach (var arg in settings.ExtraChromeArgs.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                {
                    options.AddArgument(arg);
                }
            }

            if (Enum.TryParse<OpenQA.Selenium.PageLoadStrategy>(settings.PageLoadStrategy, true, out var pageLoadStrategy))
            {
                options.PageLoadStrategy = pageLoadStrategy;
            }
            if (settings.DisableImages)
            {
                options.AddUserProfilePreference("profile.managed_default_content_settings.images", 2);
            }
            options.AddUserProfilePreference("credentials_enable_service", false);
            options.AddUserProfilePreference("profile.password_manager_enabled", false);
            options.AddUserProfilePreference("profile.password_manager_leak_detection", false);

            return new ChromeDriver(options);
        }

        private static bool IsAlive(IWebDriver driver)
        {
            try
            {
                _ = driver.Title;
                _ = driver.CurrentWindowHandle;
                return true;
            }
            catch (Exception ex) when (ex is WebDriverException || ex is InvalidOperationException)
            {
                return false;
            }
        }

        private static void CloseExtraWindows(IWebDriver driver)
        {
            var handles = driver.WindowHandles;
            if (handles.Count <= 1) return;

            var mainHandle = _mainWindowHandle ?? handles[0];
            foreach (var handle in handles)
            {
                if (handle == mainHandle) continue;
                try
                {
                    driver.SwitchTo().Window(handle);
                    driver.Close();
                }
                catch (WebDriverException)
                {
                    // Bỏ qua cửa sổ đã tự đóng.
                }
            }

            try
            {
                driver.SwitchTo().Window(mainHandle);
            }
            catch (NoSuchWindowException)
            {
                if (driver.WindowHandles.Count > 0)
                {
                    driver.SwitchTo().Window(driver.WindowHandles[0]);
                    _mainWindowHandle = driver.CurrentWindowHandle;
                }
            }
        }

        private static void DismissAlert(IWebDriver driver)
        {
            try
            {
                driver.SwitchTo().Alert().Dismiss();
            }
            catch (NoAlertPresentException)
            {
                // Không có alert.
            }
            catch (WebDriverException)
            {
                // Một số trạng thái driver không hỗ trợ Alert; bỏ qua.
            }
        }

        private static void QuitCurrentDriver()
        {
            if (_driver == null) return;
            try
            {
                _driver.Quit();
            }
            catch
            {
                // Driver đã chết; vẫn dispose để giải phóng tài nguyên.
            }
            finally
            {
                try { _driver.Dispose(); } catch { }
                _driver = null;
                _mainWindowHandle = null;
            }
        }

        private static void RegisterShutdown()
        {
            if (_shutdownRegistered) return;
            _shutdownRegistered = true;
            AppDomain.CurrentDomain.ProcessExit += (_, _) => Shutdown();
        }
    }
}
