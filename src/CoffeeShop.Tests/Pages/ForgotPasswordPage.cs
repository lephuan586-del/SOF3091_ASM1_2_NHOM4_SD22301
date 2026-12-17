using CoffeeShop.Tests.Config;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CoffeeShop.Tests.Pages
{
    public class ForgotPasswordPage : BasePage
    {
        private readonly By _emailInput = By.Id("Email");
        private readonly By _sendCodeBtn = By.CssSelector("button.btn-primary");
        private readonly By _codeInput = By.Id("Code");
        private readonly By _newPassInput = By.Id("NewPassword");
        private readonly By _confirmPassInput = By.Id("ConfirmPassword");
        private readonly By _resetBtn = By.CssSelector("button.btn-primary");
        private readonly By _summaryError = By.CssSelector(".validation-summary-errors, .text-danger");

        public ForgotPasswordPage(IWebDriver driver, WebDriverWait wait) : base(driver, wait) { }

        public void Open(string baseUrl) => Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/ForgotPassword/Index");

        public void SubmitEmail(string email)
        {
            Type(_emailInput, email);
            Click(_sendCodeBtn);
        }

        public void SubmitReset(string code, string newPassword, string confirmPassword)
        {
            Type(_codeInput, code);
            Type(_newPassInput, newPassword);
            Type(_confirmPassInput, confirmPassword);
            Click(_resetBtn);
        }

        public string GetErrorText()
        {
            WaitAnyVisibleWithin(ConfigReader.Settings.NegativeCheckTimeoutMs, _summaryError);
            var errors = Driver.FindElements(_summaryError)
                .Select(e => e.Text.Trim())
                .Where(t => !string.IsNullOrEmpty(t));
            return string.Join(" | ", errors);
        }
    }
}
