using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CoffeeShop.Tests.Pages
{
    /// <summary>
    /// Lớp cơ sở cho tất cả Page Object, cung cấp các thao tác Selenium với Explicit Wait.
    /// </summary>
    public abstract class BasePage
    {
        protected readonly IWebDriver Driver;
        protected readonly WebDriverWait Wait;

        protected BasePage(IWebDriver driver, WebDriverWait wait)
        {
            Driver = driver;
            Wait = wait;
        }

        public IWebElement WaitVisible(By locator)
        {
            return Wait.Until(d =>
            {
                try
                {
                    var element = d.FindElement(locator);
                    return element.Displayed ? element : null;
                }
                catch (StaleElementReferenceException)
                {
                    return null;
                }
            })!;
        }

        public void Click(By locator)
        {
            var element = Wait.Until(d =>
            {
                try
                {
                    var el = d.FindElement(locator);
                    return (el.Displayed && el.Enabled) ? el : null;
                }
                catch (StaleElementReferenceException)
                {
                    return null;
                }
            })!;
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", element);
            element.Click();
        }

        public void Type(By locator, string text)
        {
            var element = WaitVisible(locator);
            element.Click();
            element.SendKeys(Keys.Control + "a");
            element.SendKeys(Keys.Backspace);
            if (!string.IsNullOrEmpty(text))
            {
                element.SendKeys(text);
            }
        }

        public void SelectByValue(By locator, string value)
        {
            var element = WaitVisible(locator);
            new SelectElement(element).SelectByValue(value);
        }

        public void SelectByText(By locator, string text)
        {
            var element = WaitVisible(locator);
            new SelectElement(element).SelectByText(text);
        }

        public void SetCheckbox(By locator, bool shouldBeChecked)
        {
            var element = WaitVisible(locator);
            if (element.Selected != shouldBeChecked)
            {
                ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", element);
                element.Click();
            }
        }

        public string GetText(By locator)
        {
            return WaitVisible(locator).Text;
        }

        public bool IsDisplayed(By locator)
        {
            try
            {
                return WaitVisible(locator).Displayed;
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        public bool IsElementPresent(By locator)
        {
            return Driver.FindElements(locator).Count > 0;
        }

        public bool WaitUrlContains(string urlPart)
        {
            try
            {
                return Wait.Until(d => d.Url.Contains(urlPart, StringComparison.OrdinalIgnoreCase));
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        public void AcceptAlertIfPresent()
        {
            try
            {
                var alert = Wait.Until(d =>
                {
                    try { return d.SwitchTo().Alert(); }
                    catch (NoAlertPresentException) { return null; }
                });
                alert?.Accept();
            }
            catch (WebDriverTimeoutException)
            {
                // Không có alert
            }
        }

        public string CurrentUrl => Driver.Url;
        public string PageSource => Driver.PageSource;
    }
}
