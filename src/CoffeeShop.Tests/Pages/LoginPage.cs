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
            WaitUrlContains("/Home/AdminDashboard");
            return new AdminDashboardPage(Driver, Wait);
        }

        public PosPage LoginAsEmployee(string email, string password)
        {
            SubmitLogin(email, password);
            WaitUrlContains("/Bills/Create");
            return new PosPage(Driver, Wait);
        }

        public string GetSummaryError()
        {
            return IsDisplayed(_errorSummary) ? GetText(_errorSummary).Trim() : string.Empty;
        }

        public string GetEmailValidationError()
        {
            return IsDisplayed(_emailError) ? GetText(_emailError).Trim() : string.Empty;
        }

        public string GetPasswordValidationError()
        {
            return IsDisplayed(_passwordError) ? GetText(_passwordError).Trim() : string.Empty;
        }

        public string GetAnyErrorMessage()
        {
            var summary = GetSummaryError();
            if (!string.IsNullOrEmpty(summary)) return summary;

            var emailErr = GetEmailValidationError();
            if (!string.IsNullOrEmpty(emailErr)) return emailErr;

            var pwdErr = GetPasswordValidationError();
            return pwdErr;
        }

        public bool IsLoaded() => IsDisplayed(_loginButton) && IsDisplayed(_emailInput);
    }
}
