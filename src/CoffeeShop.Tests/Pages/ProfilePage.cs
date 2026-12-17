using CoffeeShop.Tests.Config;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CoffeeShop.Tests.Pages
{
    public class ProfilePage : BasePage
    {
        // Đổi mật khẩu
        private readonly By _currentPass = By.Id("CurrentPassword");
        private readonly By _newPass = By.Id("NewPassword");
        private readonly By _confirmPass = By.Id("ConfirmPassword");
        private readonly By _submitBtn = By.CssSelector("button.btn-primary");

        // Thông tin cá nhân
        private readonly By _fullName = By.Id("FullName");
        private readonly By _phone = By.Id("Phone");
        private readonly By _email = By.Id("Email");
        private readonly By _cancelLink = By.CssSelector("a.btn-outline-secondary[href='/']");

        public ProfilePage(IWebDriver driver, WebDriverWait wait) : base(driver, wait) { }

        public void OpenChangePassword(string baseUrl) => Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Profile/ChangePassword");
        public void OpenEditProfile(string baseUrl) => Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Profile/Edit");

        public void SubmitChangePassword(string current, string next, string confirm)
        {
            Type(_currentPass, current);
            Type(_newPass, next);
            Type(_confirmPass, confirm);
            Click(_submitBtn);
        }

        public void FillAndSaveProfile(string fullName, string phone, string email)
        {
            Type(_fullName, fullName);
            Type(_phone, phone);
            Type(_email, email);
            Click(_submitBtn);
        }

        public void FillAndCancelProfile(string fullName, string phone, string email)
        {
            Type(_fullName, fullName);
            Type(_phone, phone);
            Type(_email, email);
            Click(_cancelLink);
        }

        public string GetFullNameValue() => WaitVisible(_fullName).GetAttribute("value") ?? "";
        public string GetPhoneValue() => WaitVisible(_phone).GetAttribute("value") ?? "";
        public string GetEmailValue() => WaitVisible(_email).GetAttribute("value") ?? "";

        public string GetErrorText()
        {
            WaitAnyVisibleWithin(ConfigReader.Settings.NegativeCheckTimeoutMs,
                By.CssSelector(".validation-summary-errors"),
                By.CssSelector(".text-danger"),
                By.CssSelector(".field-validation-error"));
            var errors = Driver.FindElements(By.CssSelector(".validation-summary-errors, .text-danger, .field-validation-error"))
                .Select(e => e.Text.Trim())
                .Where(t => !string.IsNullOrEmpty(t));
            return string.Join(" | ", errors);
        }
    }
}
