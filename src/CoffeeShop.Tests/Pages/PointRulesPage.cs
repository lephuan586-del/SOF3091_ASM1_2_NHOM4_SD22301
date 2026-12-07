using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CoffeeShop.Tests.Pages
{
    /// <summary>
    /// Trang cấu hình quy tắc tích điểm (/PointRules/Index).
    /// </summary>
    public class PointRulesPage : BasePage
    {
        private readonly By _headerTitle = By.CssSelector(".ad-page-header h1");
        private readonly By _spendPerPointInput = By.CssSelector("input[name='SpendPerPoint']");
        private readonly By _pointValueInput = By.CssSelector("input[name='PointValue']");
        private readonly By _minRedeemPtsInput = By.CssSelector("input[name='MinRedeemPts']");
        private readonly By _maxRedeemPctInput = By.CssSelector("input[name='MaxRedeemPct']");
        private readonly By _saveBtn = By.CssSelector("form[action='/PointRules/Update'] button.btn-primary");

        public PointRulesPage(IWebDriver driver, WebDriverWait wait) : base(driver, wait)
        {
        }

        public void Open(string baseUrl)
        {
            Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/PointRules/Index");
            WaitVisible(_headerTitle);
        }

        public bool IsLoaded() => WaitUrlContains("/PointRules") && IsDisplayed(_spendPerPointInput);

        public string GetSpendPerPoint() => WaitVisible(_spendPerPointInput).GetAttribute("value") ?? "";

        public void UpdateRules(string spendPerPoint, string pointValue, string minRedeemPts, string maxRedeemPct)
        {
            Type(_spendPerPointInput, spendPerPoint);
            Type(_pointValueInput, pointValue);
            Type(_minRedeemPtsInput, minRedeemPts);
            Type(_maxRedeemPctInput, maxRedeemPct);
            Click(_saveBtn);
            WaitVisible(_spendPerPointInput);
        }
    }
}
