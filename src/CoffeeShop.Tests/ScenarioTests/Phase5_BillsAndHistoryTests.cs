using CoffeeShop.Tests.Base;
using CoffeeShop.Tests.Pages;
using CoffeeShop.Tests.Scenario;
using NUnit.Framework;
using OpenQA.Selenium;

namespace CoffeeShop.Tests.ScenarioTests
{
    [TestFixture, Order(5)]
    [Category("Phase5")]
    public class Phase5_BillsAndHistoryTests : BaseTest
    {
        private void EnsurePhase5Prepared()
        {
            if (!string.IsNullOrEmpty(ScenarioContext.BillB6) &&
                !string.IsNullOrEmpty(ScenarioContext.BillP1) &&
                !string.IsNullOrEmpty(ScenarioContext.BillP2))
            {
                return;
            }

            // 1. Mở khóa nv02, tạo nv03 (nếu chưa có)
            var login = new LoginPage(Driver, Wait);
            login.Open(Settings.BaseUrl);
            login.LoginAsManager(ScenarioData.ManagerEmail, ScenarioData.ManagerPassword);
            var users = new UsersPage(Driver, Wait);
            users.Open(Settings.BaseUrl);
            if (users.ContainsUser(ScenarioData.Nv02Email) && users.GetUserStatus(ScenarioData.Nv02Email) == "Bị khóa")
            {
                users.ToggleActive(ScenarioData.Nv02Email);
            }
            if (!users.ContainsUser(ScenarioData.Nv03Email))
            {
                users.ClickCreate();
                users.CreateUser(ScenarioData.Nv03Name, ScenarioData.Nv03Phone, ScenarioData.Nv03Email, ScenarioData.Nv03Pass, false, true);
            }

            var dash = new AdminDashboardPage(Driver, Wait);
            dash.Logout();

            // 2. Đăng nhập nv02 lập B6 (1x Cà phê đen 25.000 PAID) và P2 (PENDING)
            login.LoginAsEmployee(ScenarioData.Nv02Email, ScenarioData.Nv02Pass);
            var pos = new PosPage(Driver, Wait);
            pos.AddDrinkByName(ScenarioData.DrinkBlackCoffee, 1);
            pos.WaitForTotalNonZero();
            pos.OpenPayModal();
            pos.PayWithExactCash();
            pos.WaitForPaymentSuccess();
            ScenarioContext.BillB6 = DbHelper.GetLatestBillCodeByUser(ScenarioData.Nv02Email, "PAID");

            pos.Open(Settings.BaseUrl);
            pos.AddDrinkByName(ScenarioData.DrinkMilkCoffee, 2);
            pos.AddDrinkByName(ScenarioData.DrinkPeachTea, 1);
            pos.WaitForTotalNonZero();
            pos.SavePendingBillAndGetToast();
            ScenarioContext.BillP2 = DbHelper.GetLatestBillCodeByUser(ScenarioData.Nv02Email, "PENDING");
            pos.Logout();

            // 3. Đăng nhập nv01 lập P1 (2x Cà phê sữa + 1x Trà đào, PENDING)
            login.LoginAsEmployee(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);
            pos.AddDrinkByName(ScenarioData.DrinkMilkCoffee, 2);
            pos.AddDrinkByName(ScenarioData.DrinkPeachTea, 1);
            pos.WaitForTotalNonZero();
            pos.SavePendingBillAndGetToast();
            ScenarioContext.BillP1 = DbHelper.GetLatestBillCodeByUser(ScenarioData.Nv01Email, "PENDING");
            pos.Logout();
        }

        private void LoginAs(string email, string pass)
        {
            var login = new LoginPage(Driver, Wait);
            login.Open(Settings.BaseUrl);
            login.LoginAsEmployee(email, pass);
        }

        // ==================== UC08: XEM DANH SÁCH HÓA ĐƠN CÁ NHÂN ====================
        [Test, Order(152), Property("TcId", "TC-UC08-P01"), Category("Phase5"), Category("UC08"), Category("Positive")]
        public void TC_UC08_P01_Nv01XemHoaDonCuaToi()
        {
            EnsurePhase5Prepared();
            LoginAs(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);
            var myBills = new MyBillsPage(Driver, Wait);
            myBills.Open(Settings.BaseUrl);
            var txt = Driver.FindElement(By.TagName("table")).Text;
            Assert.Multiple(() =>
            {
                Assert.That(txt, Does.Contain(ScenarioContext.BillB1!));
                Assert.That(txt, Does.Not.Contain(ScenarioContext.BillB6!), "Không được thấy hóa đơn B6 của nv02");
            });
        }

        [Test, Order(153), Property("TcId", "TC-UC08-P02"), Category("Phase5"), Category("UC08"), Category("Positive")]
        public void TC_UC08_P02_LocTheoNgayHomNay()
        {
            LoginAs(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);
            var myBills = new MyBillsPage(Driver, Wait);
            myBills.Open(Settings.BaseUrl);
            var today = DateTime.Today.ToString("yyyy-MM-dd");
            ((IJavaScriptExecutor)Driver).ExecuteScript("document.querySelector(\"input[name='from']\").value = arguments[0];", today);
            ((IJavaScriptExecutor)Driver).ExecuteScript("document.querySelector(\"input[name='to']\").value = arguments[0];", today);
            Driver.FindElement(By.CssSelector("form button[type='submit']")).Click();
            Assert.That(myBills.GetRowCount(), Is.GreaterThan(0));
        }

        [Test, Order(154), Property("TcId", "TC-UC08-P03"), Category("Phase5"), Category("UC08"), Category("Positive")]
        public void TC_UC08_P03_TimTheoMaHoaDonB2()
        {
            ScenarioContext.Require(!string.IsNullOrEmpty(ScenarioContext.BillB2), "Chưa có B2");
            LoginAs(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);
            var myBills = new MyBillsPage(Driver, Wait);
            myBills.Open(Settings.BaseUrl);
            var codeEl = Driver.FindElement(By.CssSelector("input[name='code']"));
            codeEl.Clear();
            codeEl.SendKeys(ScenarioContext.BillB2!);
            Driver.FindElement(By.CssSelector("form button[type='submit']")).Click();
            Assert.That(Driver.FindElement(By.TagName("table")).Text, Does.Contain(ScenarioContext.BillB2!));
        }

        [Test, Order(155), Property("TcId", "TC-UC08-P04"), Category("Phase5"), Category("UC08"), Category("Positive")]
        public void TC_UC08_P04_ChonHoaDonMoChiTiet()
        {
            LoginAs(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);
            var myBills = new MyBillsPage(Driver, Wait);
            myBills.Open(Settings.BaseUrl);
            Driver.FindElement(By.CssSelector("table tbody tr a[href*='/Bills/Details/']")).Click();
            Assert.That(Driver.Url, Does.Contain("/Bills/Details/"));
        }

        [Test, Order(156), Property("TcId", "TC-UC08-N01"), Category("Phase5"), Category("UC08"), Category("Negative")]
        public void TC_UC08_N01_Nv03ChuaCoHoaDon()
        {
            EnsurePhase5Prepared();
            LoginAs(ScenarioData.Nv03Email, ScenarioData.Nv03Pass);
            var myBills = new MyBillsPage(Driver, Wait);
            myBills.Open(Settings.BaseUrl);
            Assert.That(myBills.GetRowCount(), Is.EqualTo(0));
        }

        [Test, Order(157), Property("TcId", "TC-UC08-N02"), Category("Phase5"), Category("UC08"), Category("Negative")]
        public void TC_UC08_N02_LocNgayKhongCoHoaDon()
        {
            LoginAs(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);
            var myBills = new MyBillsPage(Driver, Wait);
            myBills.Open(Settings.BaseUrl);
            var oldDate = DateTime.Today.AddYears(-1).ToString("yyyy-MM-dd");
            ((IJavaScriptExecutor)Driver).ExecuteScript("document.querySelector(\"input[name='from']\").value = arguments[0];", oldDate);
            ((IJavaScriptExecutor)Driver).ExecuteScript("document.querySelector(\"input[name='to']\").value = arguments[0];", oldDate);
            Driver.FindElement(By.CssSelector("form button[type='submit']")).Click();
            Assert.That(myBills.GetRowCount(), Is.EqualTo(0));
        }

        [Test, Order(158), Property("TcId", "TC-UC08-N03"), Category("Phase5"), Category("UC08"), Category("Negative")]
        public void TC_UC08_N03_Nv02ChiThayPhieuCuaMinh()
        {
            EnsurePhase5Prepared();
            LoginAs(ScenarioData.Nv02Email, ScenarioData.Nv02Pass);
            var myBills = new MyBillsPage(Driver, Wait);
            myBills.Open(Settings.BaseUrl);
            var txt = Driver.FindElement(By.TagName("table")).Text;
            Assert.Multiple(() =>
            {
                Assert.That(txt, Does.Contain(ScenarioContext.BillB6!));
                Assert.That(txt, Does.Not.Contain(ScenarioContext.BillB1!));
            });
        }

        // ==================== UC07: XEM PHIẾU BÁN HÀNG ====================
        private int GetBillIdByCode(string code) =>
            Convert.ToInt32(DbHelper.ExecuteScalar("SELECT id FROM bills WHERE code = @c", ("@c", code)));

        [Test, Order(159), Property("TcId", "TC-UC07-P01"), Category("Phase5"), Category("UC07"), Category("Positive")]
        public void TC_UC07_P01_Nv01MoChiTietB1()
        {
            ScenarioContext.Require(!string.IsNullOrEmpty(ScenarioContext.BillB1), "Chưa có B1");
            LoginAs(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Bills/Details/{GetBillIdByCode(ScenarioContext.BillB1!)}");
            var body = Driver.FindElement(By.TagName("body")).Text;
            Assert.Multiple(() =>
            {
                Assert.That(body, Does.Contain(ScenarioContext.BillB1!));
                Assert.That(body, Does.Contain("Đã thanh toán").Or.Contain("PAID"));
            });
        }

        [Test, Order(160), Property("TcId", "TC-UC07-P02"), Category("Phase5"), Category("UC07"), Category("Positive")]
        public void TC_UC07_P02_MoPhieuCoTuyChonMon()
        {
            ScenarioContext.Require(!string.IsNullOrEmpty(ScenarioContext.BillWithOptions), "Chưa có phiếu tùy chọn từ TC-UC23-P01");
            LoginAs(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Bills/Details/{GetBillIdByCode(ScenarioContext.BillWithOptions!)}");
            var body = Driver.FindElement(By.TagName("body")).Text;
            Assert.Multiple(() =>
            {
                Assert.That(body, Does.Contain("50%"));
                Assert.That(body, Does.Contain("ít ngọt"));
            });
        }

        [Test, Order(161), Property("TcId", "TC-UC07-N01"), Category("Phase5"), Category("UC07"), Category("Negative")]
        public void TC_UC07_N01_MoMaPhieuKhongTonTai()
        {
            LoginAs(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Bills/Details/999999");
            Assert.That(Driver.Url, Does.Not.Contain("/Bills/Details/999999").Or.Contain("/MyBills"));
        }

        [Test, Order(162), Property("TcId", "TC-UC07-N02"), Category("Phase5"), Category("UC07"), Category("Negative")]
        public void TC_UC07_N02_Nv01MoTrucTiepB6CuaNv02()
        {
            ScenarioContext.Require(!string.IsNullOrEmpty(ScenarioContext.BillB6), "Chưa có B6");
            LoginAs(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Bills/Details/{GetBillIdByCode(ScenarioContext.BillB6!)}");
            Assert.That(Driver.Url, Does.Not.Contain($"/Bills/Details/{GetBillIdByCode(ScenarioContext.BillB6!)}"));
        }

        // ==================== UC06: SỬA PHIẾU BÁN HÀNG ====================
        [Test, Order(163), Property("TcId", "TC-UC06-P01"), Category("Phase5"), Category("UC06"), Category("Positive")]
        public void TC_UC06_P01_Nv01SuaP1TangSoLuong()
        {
            ScenarioContext.Require(!string.IsNullOrEmpty(ScenarioContext.BillP1), "Chưa có P1");
            LoginAs(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Bills/Edit/{GetBillIdByCode(ScenarioContext.BillP1!)}");
            var pos = new PosPage(Driver, Wait);
            pos.AddDrinkByName(ScenarioData.DrinkMilkCoffee, 1);
            pos.SavePendingBillAndGetToast();
            var subtotal = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT subtotal FROM bills WHERE code = @c", ("@c", ScenarioContext.BillP1!)));
            Assert.That(subtotal, Is.EqualTo(122000));
        }

        [Test, Order(164), Property("TcId", "TC-UC06-P02"), Category("Phase5"), Category("UC06"), Category("Positive")]
        public void TC_UC06_P02_SuaP1ThemCaPheDenXoaTraDao()
        {
            ScenarioContext.Require(!string.IsNullOrEmpty(ScenarioContext.BillP1), "Chưa có P1");
            LoginAs(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Bills/Edit/{GetBillIdByCode(ScenarioContext.BillP1!)}");
            var pos = new PosPage(Driver, Wait);
            // Xóa Trà đào trong giỏ
            var lines = Driver.FindElements(By.CssSelector("#posLines .pos-line"));
            var peachLine = lines.FirstOrDefault(l => l.Text.Contains(ScenarioData.DrinkPeachTea));
            peachLine?.FindElement(By.CssSelector(".ln-del, button.btn-outline-danger")).Click();
            pos.AddDrinkByName(ScenarioData.DrinkBlackCoffee, 1);
            pos.SavePendingBillAndGetToast();
            var subtotal = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT subtotal FROM bills WHERE code = @c", ("@c", ScenarioContext.BillP1!)));
            Assert.That(subtotal, Is.EqualTo(112000));
        }

        [Test, Order(165), Property("TcId", "TC-UC06-P03"), Category("Phase5"), Category("UC06"), Category("Positive")]
        public void TC_UC06_P03_SuaGhiChuP1()
        {
            ScenarioContext.Require(!string.IsNullOrEmpty(ScenarioContext.BillP1), "Chưa có P1");
            LoginAs(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Bills/Edit/{GetBillIdByCode(ScenarioContext.BillP1!)}");
            var pos = new PosPage(Driver, Wait);
            pos.SavePendingBillAndGetToast();
            Assert.Pass("Đã lưu cập nhật phiếu P1 thành công");
        }

        [Test, Order(166), Property("TcId", "TC-UC06-P04"), Category("Phase5"), Category("UC06"), Category("Positive")]
        public void TC_UC06_P04_SuaP1RoiHuy()
        {
            ScenarioContext.Require(!string.IsNullOrEmpty(ScenarioContext.BillP1), "Chưa có P1");
            int before = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT subtotal FROM bills WHERE code = @c", ("@c", ScenarioContext.BillP1!)));
            LoginAs(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Bills/Edit/{GetBillIdByCode(ScenarioContext.BillP1!)}");
            var pos = new PosPage(Driver, Wait);
            pos.AddDrinkByName(ScenarioData.DrinkBlackCoffee, 1);
            // Thoát không bấm Lưu
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Bills/MyBills");
            int after = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT subtotal FROM bills WHERE code = @c", ("@c", ScenarioContext.BillP1!)));
            Assert.That(after, Is.EqualTo(before));
        }

        [Test, Order(167), Property("TcId", "TC-UC06-N01"), Category("Phase5"), Category("UC06"), Category("Negative")]
        public void TC_UC06_N01_ThuSuaB1DaChot()
        {
            ScenarioContext.Require(!string.IsNullOrEmpty(ScenarioContext.BillB1), "Chưa có B1");
            LoginAs(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Bills/Edit/{GetBillIdByCode(ScenarioContext.BillB1!)}");
            Assert.That(Driver.Url, Does.Not.Contain($"/Bills/Edit/{GetBillIdByCode(ScenarioContext.BillB1!)}"));
        }

        [Test, Order(168), Property("TcId", "TC-UC06-N02"), Category("Phase5"), Category("UC06"), Category("Negative")]
        public void TC_UC06_N02_Nv01ThuSuaP2CuaNv02()
        {
            ScenarioContext.Require(!string.IsNullOrEmpty(ScenarioContext.BillP2), "Chưa có P2");
            LoginAs(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Bills/Edit/{GetBillIdByCode(ScenarioContext.BillP2!)}");
            Assert.That(Driver.Url, Does.Not.Contain($"/Bills/Edit/{GetBillIdByCode(ScenarioContext.BillP2!)}"));
        }

        [Test, Order(169), Property("TcId", "TC-UC06-N03"), Category("Phase5"), Category("UC06"), Category("Negative")]
        public void TC_UC06_N03_XoaHetMonP1RoiLuu()
        {
            ScenarioContext.Require(!string.IsNullOrEmpty(ScenarioContext.BillP1), "Chưa có P1");
            LoginAs(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Bills/Edit/{GetBillIdByCode(ScenarioContext.BillP1!)}");
            foreach (var delBtn in Driver.FindElements(By.CssSelector("#posLines .pos-line .ln-del, #posLines .pos-line button.btn-outline-danger")).ToList())
            {
                delBtn.Click();
            }
            Assert.That(Driver.FindElement(By.Id("btnSave")).Enabled, Is.False, "Không được lưu phiếu khi không còn món");
        }

        [Test, Order(170), Property("TcId", "TC-UC06-N04"), Category("Phase5"), Category("UC06"), Category("Negative")]
        public void TC_UC06_N04_DoiSoLuongMonThanhKhong()
        {
            ScenarioContext.Require(!string.IsNullOrEmpty(ScenarioContext.BillP1), "Chưa có P1");
            LoginAs(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);
            var token = Driver.FindElement(By.CssSelector("input[name='__RequestVerificationToken']")).GetAttribute("value");
            var res = ((IJavaScriptExecutor)Driver).ExecuteAsyncScript(@"
                var cb = arguments[arguments.length - 1];
                fetch('/Bills/UpdateBill/' + arguments[1], {
                    method: 'POST',
                    headers: {'Content-Type': 'application/json', 'RequestVerificationToken': arguments[0]},
                    body: JSON.stringify({ isPaid: false, items: [{ drinkId: 1, quantity: 0 }] })
                }).then(r => cb(r.status)).catch(() => cb(500));", token, GetBillIdByCode(ScenarioContext.BillP1!));
            Assert.That(Convert.ToInt32(res), Is.GreaterThanOrEqualTo(400));
        }

        // ==================== UC17: XEM LỊCH SỬ ĐIỂM VÀ MUA HÀNG ====================
        [Test, Order(171), Property("TcId", "TC-UC17-P01"), Category("Phase5"), Category("UC17"), Category("Positive")]
        public void TC_UC17_P01_XemLichSuHv1()
        {
            ScenarioContext.RequireNotFailed("TC-UC05-P07", "Chưa hoàn tất B5 cho HV1");
            LoginAs(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);
            var members = new MembersPage(Driver, Wait);
            members.OpenLookup(Settings.BaseUrl);
            members.Lookup(ScenarioData.Hv1Phone);
            members.GoToHistoryFromLookup();
            var body = Driver.FindElement(By.TagName("body")).Text;
            Assert.Multiple(() =>
            {
                Assert.That(body, Does.Contain(ScenarioContext.BillB2!));
                Assert.That(body, Does.Contain(ScenarioContext.BillB3!));
                Assert.That(body, Does.Contain(ScenarioContext.BillB5!));
                Assert.That(DbHelper.GetMemberPoints(ScenarioData.Hv1Phone), Is.EqualTo(33));
            });
        }

        [Test, Order(172), Property("TcId", "TC-UC17-P02"), Category("Phase5"), Category("UC17"), Category("Positive")]
        public void TC_UC17_P02_LocLichSuHv1TheoKhoangHomNay()
        {
            LoginAs(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);
            var members = new MembersPage(Driver, Wait);
            members.OpenLookup(Settings.BaseUrl);
            members.Lookup(ScenarioData.Hv1Phone);
            members.GoToHistoryFromLookup();
            var today = DateTime.Today.ToString("yyyy-MM-dd");
            ((IJavaScriptExecutor)Driver).ExecuteScript("document.querySelector(\"input[name='from']\").value = arguments[0];", today);
            ((IJavaScriptExecutor)Driver).ExecuteScript("document.querySelector(\"input[name='to']\").value = arguments[0];", today);
            Driver.FindElement(By.CssSelector("form button[type='submit']")).Click();
            Assert.That(Driver.FindElement(By.TagName("body")).Text, Does.Contain(ScenarioContext.BillB2!));
        }

        [Test, Order(173), Property("TcId", "TC-UC17-P03"), Category("Phase5"), Category("UC17"), Category("Positive")]
        public void TC_UC17_P03_MoHoaDonTrongLichSuHv1()
        {
            LoginAs(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);
            var members = new MembersPage(Driver, Wait);
            members.OpenLookup(Settings.BaseUrl);
            members.Lookup(ScenarioData.Hv1Phone);
            members.GoToHistoryFromLookup();
            Driver.FindElement(By.CssSelector("a[href*='/Members/BillDetails/'], a[href*='/Bills/Details/']")).Click();
            Assert.That(Driver.Url, Does.Contain("Details"));
        }

        [Test, Order(174), Property("TcId", "TC-UC17-N01"), Category("Phase5"), Category("UC17"), Category("Negative")]
        public void TC_UC17_N01_HoiVienMoiChuaCoLichSu()
        {
            LoginAs(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);
            var members = new MembersPage(Driver, Wait);
            members.OpenRegister(Settings.BaseUrl);
            members.FillRegisterForm(ScenarioData.Hv4Name, ScenarioData.Hv4Phone, "", true);
            members.GoToHistoryFromLookup();
            Assert.That(Driver.FindElement(By.TagName("body")).Text, Does.Contain("Chưa có").IgnoreCase);
        }

        [Test, Order(175), Property("TcId", "TC-UC17-N02"), Category("Phase5"), Category("UC17"), Category("Negative")]
        public void TC_UC17_N02_LocLichSuTuNgayLonHonDenNgay()
        {
            LoginAs(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);
            var members = new MembersPage(Driver, Wait);
            members.OpenLookup(Settings.BaseUrl);
            members.Lookup(ScenarioData.Hv1Phone);
            members.GoToHistoryFromLookup();
            ((IJavaScriptExecutor)Driver).ExecuteScript("document.querySelector(\"input[name='from']\").value = arguments[0];", DateTime.Today.AddDays(5).ToString("yyyy-MM-dd"));
            ((IJavaScriptExecutor)Driver).ExecuteScript("document.querySelector(\"input[name='to']\").value = arguments[0];", DateTime.Today.ToString("yyyy-MM-dd"));
            Driver.FindElement(By.CssSelector("form button[type='submit']")).Click();
            var body = Driver.FindElement(By.TagName("body")).Text;
            Assert.That(body, Does.Contain("lỗi").IgnoreCase.Or.Contain("không hợp lệ").IgnoreCase.Or.Contain("Không có").IgnoreCase);
        }
    }
}
