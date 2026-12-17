using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CoffeeShop.Tests.Pages
{
    public class SchedulesPage : BasePage
    {
        public SchedulesPage(IWebDriver driver, WebDriverWait wait) : base(driver, wait) { }

        public void Open(string baseUrl) => Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Schedules/Index");

        public void Assign(string workDateYyyyMmDd, string shiftNameContains, string userNameContains)
        {
            var dateEl = WaitVisible(By.CssSelector("form[action='/Schedules/Assign'] input[name='WorkDate']"));
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].value = arguments[1];", dateEl, workDateYyyyMmDd);

            var shiftSelect = new SelectElement(WaitVisible(By.CssSelector("form[action='/Schedules/Assign'] select[name='ShiftId']")));
            var shiftOpt = shiftSelect.Options.FirstOrDefault(o => o.Text.Contains(shiftNameContains, StringComparison.OrdinalIgnoreCase));
            if (shiftOpt != null) shiftSelect.SelectByText(shiftOpt.Text);

            var userSelect = new SelectElement(WaitVisible(By.CssSelector("form[action='/Schedules/Assign'] select[name='UserId']")));
            var userOpt = userSelect.Options.FirstOrDefault(o => o.Text.Contains(userNameContains, StringComparison.OrdinalIgnoreCase));
            if (userOpt != null) userSelect.SelectByText(userOpt.Text);

            Click(By.CssSelector("form[action='/Schedules/Assign'] button.btn-primary"));
            // Chờ trang kết quả render lại (POST -> redirect -> GET tạo document mới)
            // trước khi test đọc bảng, tránh stale element và đếm nhầm.
            WaitVisible(By.CssSelector("form[action='/Schedules/Assign'] input[name='WorkDate']"));
        }

        public void Filter(string? dateYyyyMmDd = null, string? userNameContains = null)
        {
            if (dateYyyyMmDd != null)
            {
                var dateEl = WaitVisible(By.CssSelector("form[method='get'] input[name='date']"));
                ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].value = arguments[1];", dateEl, dateYyyyMmDd);
            }
            if (userNameContains != null)
            {
                var userSelect = new SelectElement(WaitVisible(By.CssSelector("form[method='get'] select[name='userId']")));
                var opt = userSelect.Options.FirstOrDefault(o => o.Text.Contains(userNameContains, StringComparison.OrdinalIgnoreCase));
                if (opt != null) userSelect.SelectByText(opt.Text);
            }
            Click(By.CssSelector("form[method='get'] button.btn-outline-primary"));
            WaitVisible(By.CssSelector("form[method='get'] input[name='date']"));
        }

        public int GetRowCount() => Driver.FindElements(By.CssSelector("table tbody tr")).Count;
        public string GetTableText()
        {
            try
            {
                return Driver.FindElements(By.CssSelector("table")).FirstOrDefault()?.Text ?? "";
            }
            catch (StaleElementReferenceException)
            {
                return Driver.FindElements(By.CssSelector("table")).FirstOrDefault()?.Text ?? "";
            }
        }

        public void UnassignFirst()
        {
            Click(By.CssSelector("form[action='/Schedules/Unassign'] button.btn-danger"));
            try
            {
                Driver.SwitchTo().Alert().Accept();
            }
            catch (NoAlertPresentException) { }
        }
    }
}
