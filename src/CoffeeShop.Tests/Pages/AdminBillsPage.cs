using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CoffeeShop.Tests.Pages
{
    public class AdminBillsPage : BasePage
    {
        public AdminBillsPage(IWebDriver driver, WebDriverWait wait) : base(driver, wait) { }

        public void Open(string baseUrl) => Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/AdminBills/Index");

        public void Filter(string? from = null, string? to = null, string? userName = null, string? minTotal = null, string? code = null)
        {
            if (from != null)
            {
                var el = WaitVisible(By.Name("from"));
                ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].value = arguments[1];", el, from);
            }
            if (to != null)
            {
                var el = WaitVisible(By.Name("to"));
                ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].value = arguments[1];", el, to);
            }
            if (userName != null)
            {
                var select = new SelectElement(WaitVisible(By.Name("userId")));
                var opt = select.Options.FirstOrDefault(o => o.Text.Contains(userName, StringComparison.OrdinalIgnoreCase));
                if (opt != null) select.SelectByText(opt.Text);
            }
            if (minTotal != null)
            {
                Type(By.Name("minTotal"), minTotal);
            }
            if (code != null)
            {
                Type(By.Name("code"), code);
            }
            var urlBefore = Driver.Url;
            Click(By.CssSelector("form button.btn-primary"));
            WaitForGetSubmit(urlBefore, By.CssSelector("table"));
        }

        public int GetRowCount() => Driver.FindElements(By.CssSelector("table tbody tr")).Count;

        public string GetTableText() => WaitVisible(By.CssSelector("table")).Text;

        public void OpenBillDetailsByCode(string code)
        {
            var row = Driver.FindElements(By.CssSelector("table tbody tr"))
                .FirstOrDefault(r => r.Text.Contains(code, StringComparison.OrdinalIgnoreCase));
            if (row == null) throw new NoSuchElementException($"Không tìm thấy hóa đơn {code}");
            row.FindElement(By.CssSelector("a.btn-info")).Click();
        }

        public void CancelBill(string reason)
        {
            var input = WaitVisible(By.CssSelector("form[action*='/AdminBills/Cancel/'] input[name='reason']"));
            input.Clear();
            input.SendKeys(reason);
            Driver.FindElement(By.CssSelector("form[action*='/AdminBills/Cancel/'] button.btn-danger")).Click();
        }

        public bool HasCancelForm() => Driver.FindElements(By.CssSelector("form[action*='/AdminBills/Cancel/']")).Count > 0;
    }
}
