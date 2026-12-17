using CoffeeShop.Tests.Config;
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

        public IWebElement? WaitAnyVisible(params By[] locators)
        {
            try
            {
                return Wait.Until(d => FindFirstVisible(d, locators));
            }
            catch (WebDriverTimeoutException)
            {
                return null;
            }
        }

        public IWebElement? WaitAnyVisibleWithin(int timeoutMs, params By[] locators)
        {
            var effectiveTimeout = timeoutMs > 0 ? timeoutMs : ConfigReader.Settings.NegativeCheckTimeoutMs;
            var wait = CreateWait(TimeSpan.FromMilliseconds(effectiveTimeout));
            try
            {
                return wait.Until(d => FindFirstVisible(d, locators));
            }
            catch (WebDriverTimeoutException)
            {
                return null;
            }
        }

        public bool IsDisplayedQuick(By locator, int timeoutMs = -1)
        {
            var effectiveTimeout = timeoutMs > 0 ? timeoutMs : ConfigReader.Settings.NegativeCheckTimeoutMs;
            var wait = CreateWait(TimeSpan.FromMilliseconds(effectiveTimeout));
            try
            {
                return wait.Until(d =>
                {
                    try
                    {
                        var element = d.FindElement(locator);
                        return element.Displayed;
                    }
                    catch (StaleElementReferenceException)
                    {
                        return false;
                    }
                });
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        private WebDriverWait CreateWait(TimeSpan timeout)
        {
            var wait = new WebDriverWait(Driver, timeout)
            {
                PollingInterval = TimeSpan.FromMilliseconds(ConfigReader.Settings.PollingIntervalMs)
            };
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException), typeof(UnknownErrorException));
            return wait;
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
                    // Thử locator tiếp theo
                }
                catch (StaleElementReferenceException)
                {
                    // DOM vừa thay đổi, thử lại ở lần poll sau
                    return null;
                }
            }
            return null;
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
            try
            {
                element.Click();
            }
            catch (ElementClickInterceptedException)
            {
                ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].click();", element);
            }
        }

        protected void ClickElement(IWebElement element)
        {
            try
            {
                element.Click();
            }
            catch (ElementClickInterceptedException)
            {
                ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].click();", element);
            }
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

        /// <summary>
        /// Chờ kết quả submit form: thành công khi URL rời khỏi các trang "stayUrlParts"
        /// (redirect sang trang danh sách), thất bại khi một trong các locator lỗi có text.
        /// </summary>
        protected void WaitForSubmitOutcome(string[] stayUrlParts, params By[] errorLocators)
        {
            try
            {
                Wait.Until(d =>
                {
                    var url = d.Url ?? string.Empty;
                    if (stayUrlParts.All(p => url.IndexOf(p, StringComparison.OrdinalIgnoreCase) < 0))
                        return true;
                    foreach (var loc in errorLocators)
                    {
                        try
                        {
                            if (d.FindElements(loc).Any(el =>
                            {
                                try { return el.Displayed && !string.IsNullOrWhiteSpace(el.Text); }
                                catch (StaleElementReferenceException) { return false; }
                            }))
                                return true;
                        }
                        catch (StaleElementReferenceException)
                        {
                            return false;
                        }
                    }
                    return false;
                });
            }
            catch (WebDriverTimeoutException)
            {
                // Không redirect cũng không có lỗi hiển thị (submit bị chặn phía client
                // hoặc app render lại form không báo lỗi) - trả quyền quyết định cho Assert của test.
            }
        }

        /// <summary>
        /// Chờ URL thay đổi sau khi submit GET form, rồi chờ phần tử đích xuất hiện lại
        /// để đảm bảo DOM mới đã render xong.
        /// </summary>
        protected void WaitForGetSubmit(string urlBefore, By readyLocator)
        {
            try
            {
                Wait.Until(d => d.Url != urlBefore);
            }
            catch (WebDriverTimeoutException)
            {
                // URL không đổi (submit trùng) - vẫn chờ phần tử bên dưới
            }
            WaitVisible(readyLocator);
        }

        public void AcceptAlertIfPresent()
        {
            try
            {
                var alertWait = CreateWait(TimeSpan.FromMilliseconds(ConfigReader.Settings.NegativeCheckTimeoutMs));
                var alert = alertWait.Until(d =>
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

        public void DismissAlertIfPresent()
        {
            try
            {
                var alertWait = CreateWait(TimeSpan.FromMilliseconds(ConfigReader.Settings.NegativeCheckTimeoutMs));
                var alert = alertWait.Until(d =>
                {
                    try { return d.SwitchTo().Alert(); }
                    catch (NoAlertPresentException) { return null; }
                });
                alert?.Dismiss();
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
