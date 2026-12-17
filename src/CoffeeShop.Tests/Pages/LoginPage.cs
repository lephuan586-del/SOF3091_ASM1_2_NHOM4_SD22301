using CoffeeShop.Tests.Config;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CoffeeShop.Tests.Pages
{
    /// <summary>
    /// Trang đăng nhập hệ thống DoMixi Drink (/Login/Login).
    /// </summary>
    public class LoginPage : BasePage
    {
        private readonly By _emailInput = By.Id("Email");
        private readonly By _passwordInput = By.Id("pwdInput");
        private readonly By _loginButton = By.Id("btnLogin");
        private readonly By _errorSummary = By.Id("errBox");
        private readonly By _emailError = By.CssSelector("span[data-valmsg-for='Email']");
        private readonly By _passwordError = By.CssSelector("span[data-valmsg-for='Password']");
        private static readonly By[] ErrorLocators =
        {
            By.Id("errBox"),
            By.CssSelector("span[data-valmsg-for='Email']"),
            By.CssSelector("span[data-valmsg-for='Password']")
        };

        public LoginPage(IWebDriver driver, WebDriverWait wait) : base(driver, wait)
        {
        }

        public void Open(string baseUrl)
        {
            Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Login/Login");
            WaitVisible(_emailInput);
        }

        public void SubmitLogin(string email, string password)
        {
            Type(_emailInput, email);
            Type(_passwordInput, password);
            Click(_loginButton);
        }

        public AdminDashboardPage LoginAsManager(string email, string password)
        {
            SubmitLogin(email, password);
            WaitForSuccessfulLogin("/Home/AdminDashboard", email, "Manager");
            return new AdminDashboardPage(Driver, Wait);
        }

        public PosPage LoginAsEmployee(string email, string password)
        {
            SubmitLogin(email, password);
            WaitForSuccessfulLogin("/Bills/Create", email, "Employee");
            return new PosPage(Driver, Wait);
        }

        private void WaitForSuccessfulLogin(string expectedUrlPart, string email, string role)
        {
            try
            {
                Wait.Until(d =>
                    d.Url.Contains(expectedUrlPart, StringComparison.OrdinalIgnoreCase) ||
                    FindFirstVisible(d, ErrorLocators) != null);
            }
            catch (WebDriverTimeoutException)
            {
                // Xuống dưới để tạo lỗi rõ ràng
            }

            if (Driver.Url.Contains(expectedUrlPart, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            var detail = GetAnyErrorMessage();
            var suffix = string.IsNullOrEmpty(detail) ? string.Empty : $": {detail}";
            throw new InvalidOperationException($"Đăng nhập thất bại với tài khoản {email} ({role}){suffix}. URL hiện tại: {Driver.Url}");
        }

        public string GetSummaryError() => GetFirstVisibleErrorText(_errorSummary);

        public string GetEmailValidationError() => GetFirstVisibleErrorText(_emailError);

        public string GetPasswordValidationError() => GetFirstVisibleErrorText(_passwordError);

        public string GetAnyErrorMessage()
        {
            var element = WaitAnyVisibleWithin(ConfigReader.Settings.NegativeCheckTimeoutMs, ErrorLocators);
            if (element == null) return string.Empty;
            return FindMatchingVisibleError(element)?.Text.Trim() ?? string.Empty;
        }

        private string GetFirstVisibleErrorText(params By[] locators)
        {
            var element = WaitAnyVisibleWithin(ConfigReader.Settings.NegativeCheckTimeoutMs, locators);
            return element?.Text.Trim() ?? string.Empty;
        }

        private IWebElement? FindMatchingVisibleError(IWebElement preferred)
        {
            foreach (var locator in ErrorLocators)
            {
                try
                {
                    var element = Driver.FindElement(locator);
                    if (element.Displayed && string.Equals(element.GetAttribute("outerHTML"), preferred.GetAttribute("outerHTML"), StringComparison.Ordinal))
                    {
                        return element;
                    }
                }
                catch (NoSuchElementException)
                {
                    // thử locator tiếp theo
                }
                catch (StaleElementReferenceException)
                {
                    return null;
                }
            }

            try
            {
                return preferred.Displayed ? preferred : null;
            }
            catch (StaleElementReferenceException)
            {
                return null;
            }
        }

        private static IWebElement? FindFirstVisible(ISearchContext context, IEnumerable<By> locators)
        {
            foreach (var locator in locators)
            {
                try
                {
                    var element = context.FindElement(locator);
                    if (element.Displayed) return element;
                }
                catch (NoSuchElementException)
                {
                    // thử locator tiếp theo
                }
                catch (StaleElementReferenceException)
                {
                    return null;
                }
            }
            return null;
        }

        public bool IsLoaded() => IsDisplayedQuick(_loginButton) && IsDisplayedQuick(_emailInput);
    }
}
