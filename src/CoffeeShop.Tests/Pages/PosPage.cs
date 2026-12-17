using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CoffeeShop.Tests.Pages
{
    /// <summary>
    /// Trang bán hàng POS (/Bills/Create) dành cho nhân viên.
    /// </summary>
    public class PosPage : BasePage
    {
        private readonly By _searchInput = By.Id("drinkSearch");
        private readonly By _clearSearchBtn = By.Id("clearSearch");
        private readonly By _drinkCount = By.Id("drinkCount");
        private readonly By _drinkCards = By.CssSelector("#drinkGrid .pos-drink");
        private readonly By _catPills = By.CssSelector("#catFilter .pos-pill");

        private readonly By _cartLines = By.CssSelector("#posLines .pos-line");
        private readonly By _subtotal = By.Id("posSubtotal");
        private readonly By _discount = By.Id("posDiscount");
        private readonly By _total = By.Id("posTotal");

        private readonly By _memberKeyInput = By.Id("memberKey");
        private readonly By _attachMemberBtn = By.Id("btnAttachMember");
        private readonly By _memberResult = By.Id("memberResult");

        private readonly By _saveBtn = By.Id("btnSave");
        private readonly By _payBtn = By.Id("btnPay");

        // Modal tùy chọn đường/đá
        private readonly By _optModal = By.Id("optModal");
        private readonly By _optNote = By.Id("optNote");
        private readonly By _optQtyPlus = By.Id("optQtyPlus");
        private readonly By _optConfirm = By.Id("optConfirm");

        // Modal thanh toán
        private readonly By _payModal = By.Id("payModal");
        private readonly By _paySummary = By.Id("paySummary");
        private readonly By _payError = By.Id("payError");
        private readonly By _confirmPayBtn = By.Id("btnConfirmPay");
        private readonly By _successWrap = By.Id("successWrap");

        public PosPage(IWebDriver driver, WebDriverWait wait) : base(driver, wait)
        {
        }

        public void Open(string baseUrl)
        {
            Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Bills/Create");
            WaitVisible(_searchInput);
        }

        public bool IsLoaded() => WaitUrlContains("/Bills/Create") && IsDisplayed(_searchInput);

        public void SearchDrink(string keyword)
        {
            var initialCount = GetDisplayedDrinkCount();
            Type(_searchInput, keyword);
            Wait.Until(d =>
            {
                try
                {
                    var currentCount = d.FindElements(_drinkCards).Count;
                    var emptyCount = d.FindElements(By.CssSelector("#drinkGrid .ad-empty")).Count;
                    return (currentCount != initialCount && currentCount > 0) || emptyCount > 0;
                }
                catch (StaleElementReferenceException)
                {
                    return false;
                }
            });
        }

        public void ClearSearch()
        {
            if (IsDisplayedQuick(_clearSearchBtn))
            {
                Click(_clearSearchBtn);
            }
            else
            {
                Type(_searchInput, "");
            }
        }

        public int GetDisplayedDrinkCount() => Driver.FindElements(_drinkCards).Count;

        public List<string> GetDisplayedDrinkNames()
        {
            return Wait.Until(d =>
            {
                try
                {
                    return d.FindElements(By.CssSelector("#drinkGrid .pos-drink .d-name"))
                        .Select(e => e.Text.Trim())
                        .ToList();
                }
                catch (StaleElementReferenceException)
                {
                    return null;
                }
            })!;
        }

        public void FilterByCategoryName(string categoryName)
        {
            var pills = Wait.Until(d =>
            {
                var els = d.FindElements(_catPills);
                return els.Count > 0 ? els : null;
            })!;
            var target = pills.FirstOrDefault(p => p.Text.Contains(categoryName, StringComparison.OrdinalIgnoreCase))
                         ?? throw new NoSuchElementException($"Khong tim thay danh muc: {categoryName}");
            ClickElement(target);
        }

        public void AddFirstDrinkDefault()
        {
            var firstCard = WaitVisible(_drinkCards);
            ClickElement(firstCard);
            Wait.Until(d => d.FindElements(_cartLines).Count > 0);
        }

        public void OpenOptionsForFirstDrink()
        {
            WaitVisible(_drinkCards);
            var optBtn = WaitVisible(By.CssSelector("#drinkGrid .pos-drink .opt-btn"));
            ClickElement(optBtn);
            Wait.Until(d => d.FindElement(_optModal).GetAttribute("class")?.Contains("show") == true);
        }

        public void SelectSugarAndIceAndConfirm(int sugarPct, string iceCode, string note = "", int extraQty = 0)
        {
            Click(By.CssSelector($"#optSugar .opt-chip[data-s='{sugarPct}']"));
            Click(By.CssSelector($"#optIce .opt-chip[data-ice='{iceCode}']"));
            if (!string.IsNullOrEmpty(note))
            {
                Type(_optNote, note);
            }
            for (int i = 0; i < extraQty; i++)
            {
                Click(_optQtyPlus);
            }
            Click(_optConfirm);
            Wait.Until(d => d.FindElements(_cartLines).Count > 0);
        }

        public int GetCartLineCount() => Driver.FindElements(_cartLines).Count;

        public string GetFirstLineOptionsText() => GetText(By.CssSelector("#posLines .pos-line .ln-opt")).Trim();

        public string GetSubtotalText() => GetText(_subtotal).Trim();

        public string GetTotalText() => GetText(_total).Trim();

        public string GetDiscountText() => IsDisplayedQuick(_discount) ? GetText(_discount).Trim() : string.Empty;

        public void WaitForTotalNonZero()
        {
            Wait.Until(d =>
            {
                var txt = d.FindElement(_total).Text.Trim();
                return !string.IsNullOrEmpty(txt) && txt != "0 ₫";
            });
        }

        public void AttachMember(string phoneOrCode)
        {
            Type(_memberKeyInput, phoneOrCode);
            Click(_attachMemberBtn);
            Wait.Until(d =>
            {
                var txt = d.FindElement(_memberResult).Text;
                return !txt.Contains("Khách vãng lai", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(txt);
            });
        }

        public string GetMemberResultText() => GetText(_memberResult).Trim();

        public string SavePendingBillAndGetToast()
        {
            Click(_saveBtn);
            var toast = WaitVisible(By.CssSelector(".stf-toast"));
            return toast.Text.Trim();
        }

        public void OpenPayModal()
        {
            Click(_payBtn);
            Wait.Until(d => d.FindElement(_payModal).GetAttribute("class")?.Contains("show") == true);
            WaitVisible(_paySummary);
        }

        public bool IsPayModalVisible() => Driver.FindElement(_payModal).GetAttribute("class")?.Contains("show") == true;

        public void PayWithExactCash()
        {
            Click(By.CssSelector("#cashChips button[data-cash='0']"));
            Wait.Until(d => d.FindElement(_confirmPayBtn).Enabled);
            Click(_confirmPayBtn);
        }

        public bool WaitForPaymentSuccess(int timeoutSeconds = 5)
        {
            try
            {
                var shortWait = new WebDriverWait(Driver, TimeSpan.FromSeconds(timeoutSeconds));
                return shortWait.Until(d =>
                {
                    var wrap = d.FindElement(_successWrap);
                    return !(wrap.GetAttribute("class")?.Contains("d-none") ?? true)
                           && wrap.Text.Contains("Thanh toán thành công", StringComparison.OrdinalIgnoreCase);
                });
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        public string GetPayErrorText() => IsDisplayedQuick(_payError) ? GetText(_payError).Trim() : string.Empty;

        public void AddDrinkByName(string drinkName, int qty = 1)
        {
            for (int i = 0; i < qty; i++)
            {
                var card = Wait.Until(d =>
                {
                    var cards = d.FindElements(_drinkCards);
                    return cards.FirstOrDefault(c =>
                        c.FindElement(By.CssSelector(".d-name")).Text.Trim()
                            .Equals(drinkName, StringComparison.OrdinalIgnoreCase));
                });
                ClickElement(card!);
            }
            Wait.Until(d => d.FindElements(_cartLines).Count > 0);
        }

        public void OpenOptionsForDrink(string drinkName)
        {
            var card = Wait.Until(d =>
            {
                var cards = d.FindElements(_drinkCards);
                return cards.FirstOrDefault(c =>
                    c.FindElement(By.CssSelector(".d-name")).Text.Trim()
                        .Equals(drinkName, StringComparison.OrdinalIgnoreCase));
            });
            ClickElement(card!.FindElement(By.CssSelector(".opt-btn")));
            Wait.Until(d => d.FindElement(_optModal).GetAttribute("class")?.Contains("show") == true);
        }

        public void UsePoints(int points)
        {
            var sw = WaitVisible(By.Id("usePoints"));
            if (!sw.Selected) ClickElement(sw);
            var inp = WaitVisible(By.Id("pointsUsed"));
            inp.Clear();
            inp.SendKeys(points.ToString());
            inp.SendKeys(Keys.Tab);
        }

        public void SelectPaymentMethod(string method)
        {
            Click(By.CssSelector($".pay-method[data-m='{method}']"));
        }

        public void EnterCashViaKeypad(int amount)
        {
            Click(By.CssSelector(".pay-key[data-key='C']"));
            foreach (char ch in amount.ToString())
            {
                Click(By.CssSelector($".pay-key[data-key='{ch}']"));
            }
        }

        public void SetConfirmReceived(bool isChecked)
        {
            SetCheckbox(By.Id("confirmReceived"), isChecked);
        }

        public bool IsConfirmPayEnabled() => WaitVisible(_confirmPayBtn).Enabled;

        public void ClickConfirmPay() => Click(_confirmPayBtn);

        public LoginPage Logout()
        {
            // Layout nhân viên giấu nút đăng xuất trong dropdown tài khoản: mở dropdown trước.
            var toggle = Driver.FindElements(By.CssSelector("button.stf-icon-btn.dropdown-toggle")).FirstOrDefault(e => e.Displayed);
            if (toggle != null)
            {
                try { toggle.Click(); } catch (WebDriverException) { }
            }
            Click(By.CssSelector("form[action*='/Login/Logout'] button"));
            WaitUrlContains("/Login/Login");
            return new LoginPage(Driver, Wait);
        }
    }
}
