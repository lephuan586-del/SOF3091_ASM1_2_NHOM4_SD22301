using CoffeeShop.Tests.Config;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CoffeeShop.Tests.Pages
{
    /// <summary>
    /// Trang tra cứu, đăng ký, sửa, lịch sử và quản lý hội viên (/Members/*).
    /// </summary>
    public class MembersPage : BasePage
    {
        private readonly By _lookupKeyInput = By.CssSelector("input[name='key']");
        private readonly By _lookupBtn = By.CssSelector("form button.btn-primary");
        private readonly By _registerLink = By.CssSelector("a[href='/Members/Register']");
        private readonly By _lookupCard = By.CssSelector(".card .card-body h5");
        private readonly By _lookupWarning = By.CssSelector(".alert.alert-warning");

        private readonly By _fullNameInput = By.Id("FullName");
        private readonly By _phoneInput = By.Id("Phone");
        private readonly By _emailInput = By.Id("Email");
        private readonly By _consentCheck = By.Id("Consent");
        private readonly By _submitBtn = By.CssSelector("form button.btn-primary");

        private readonly By _fullNameError = By.CssSelector("span[data-valmsg-for='FullName']");
        private readonly By _phoneError = By.CssSelector("span[data-valmsg-for='Phone']");
        private readonly By _emailError = By.CssSelector("span[data-valmsg-for='Email']");
        private readonly By _consentError = By.CssSelector("span[data-valmsg-for='Consent']");
        private readonly By _summaryError = By.CssSelector("div[data-valmsg-summary='true'], .validation-summary-errors");

        public MembersPage(IWebDriver driver, WebDriverWait wait) : base(driver, wait)
        {
        }

        public void OpenLookup(string baseUrl)
        {
            Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Members/Lookup");
            WaitVisible(_lookupKeyInput);
        }

        public void OpenRegister(string baseUrl)
        {
            Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Members/Register");
            WaitVisible(_fullNameInput);
        }

        public void OpenIndex(string baseUrl)
        {
            Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Members/Index");
            WaitVisible(By.CssSelector(".ad-page-header h1"));
        }

        public void Lookup(string key)
        {
            Type(_lookupKeyInput, key);
            Click(_lookupBtn);
        }

        public bool IsMemberFound() => IsDisplayedQuick(_lookupCard);
        public string GetFoundMemberHeader() => GetText(_lookupCard).Trim();
        public string GetLookupWarning() => IsDisplayedQuick(_lookupWarning) ? GetText(_lookupWarning).Trim() : string.Empty;

        public void FillRegisterForm(string fullName, string phone, string email, bool consent)
        {
            Type(_fullNameInput, fullName);
            Type(_phoneInput, phone);
            Type(_emailInput, email);
            SetCheckbox(_consentCheck, consent);
            Click(_submitBtn);
            WaitForSubmitResult();
        }

        public void GoToEditFromLookup()
        {
            Click(By.CssSelector("a[href*='/Members/Edit/']"));
            WaitVisible(_fullNameInput);
        }

        public void FillEditForm(string fullName, string phone, string email)
        {
            Type(_fullNameInput, fullName);
            Type(_phoneInput, phone);
            Type(_emailInput, email);
            Click(_submitBtn);
            WaitForSubmitResult();
        }

        private void WaitForSubmitResult()
        {
            WaitAnyVisibleWithin(
                ConfigReader.Settings.TimeoutSeconds * 1000,
                _lookupCard,
                _summaryError,
                _fullNameError,
                _phoneError,
                _emailError,
                _consentError);
        }

        public void GoToHistoryFromLookup()
        {
            Click(By.CssSelector("a[href*='/Members/History/']"));
            WaitUrlContains("/Members/History/");
        }

        public string GetAnyValidationError()
        {
            var error = WaitAnyVisibleWithin(ConfigReader.Settings.NegativeCheckTimeoutMs,
                _summaryError, _fullNameError, _phoneError, _emailError, _consentError);
            return error?.Text.Trim() ?? string.Empty;
        }
    }
}
