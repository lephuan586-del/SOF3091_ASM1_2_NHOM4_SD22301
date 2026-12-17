using CoffeeShop.Tests.Base;
using CoffeeShop.Tests.Pages;
using CoffeeShop.Tests.Scenario;
using CoffeeShop.Tests.Utils;
using NUnit.Framework;
using OpenQA.Selenium;

namespace CoffeeShop.Tests.ScenarioTests
{
    [TestFixture, Order(8)]
    [Category("Phase8")]
    public class Phase8_AuthAndIntegrityTests : BaseTest
    {
        private void LoginAsStaff()
        {
            var login = new LoginPage(Driver, Wait);
            login.Open(Settings.BaseUrl);
            login.LoginAsEmployee(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);
        }

        private void LoginAsManager()
        {
            var login = new LoginPage(Driver, Wait);
            login.Open(Settings.BaseUrl);
            login.LoginAsManager(ScenarioData.ManagerEmail, ScenarioData.ManagerPassword);
        }

        private void LoginAsManagerSession()
        {
            SessionLogin.AsManager(Driver, Wait, Settings, ScenarioData.ManagerEmail, ScenarioData.ManagerPassword);
        }

        // ==================== PHÂN QUYỀN ====================
        [Test, Order(193), Property("TcId", "TC-PQ-P01"), Category("Phase8"), Category("PQ"), Category("Positive")]
        public void TC_PQ_P01_NhanVienMoChucNangDungChung()
        {
            LoginAsStaff();
            foreach (var path in new[] { "/Members/Lookup", "/Members/Register", "/Profile/ChangePassword", "/Profile/Edit" })
            {
                Driver.Navigate().GoToUrl($"{Settings.BaseUrl}{path}");
                Assert.That(Driver.Url, Does.Contain(path), $"Nhân viên phải truy cập được {path}");
            }
        }

        [Test, Order(194), Property("TcId", "TC-PQ-P02"), Category("Phase8"), Category("PQ"), Category("Positive")]
        public void TC_PQ_P02_QuanLyMoChucNangDungChung()
        {
            LoginAsManager();
            foreach (var path in new[] { "/Members/Lookup", "/Members/Register", "/Profile/ChangePassword", "/Profile/Edit" })
            {
                Driver.Navigate().GoToUrl($"{Settings.BaseUrl}{path}");
                Assert.That(Driver.Url, Does.Contain(path), $"Quản lý phải truy cập được {path}");
            }
        }

        [Test, Order(195), Property("TcId", "TC-PQ-N01"), Category("Phase8"), Category("PQ"), Category("Negative")]
        public void TC_PQ_N01_NhanVienTruyCapTrangQuanLyBiChan()
        {
            LoginAsStaff();
            var adminPaths = new[]
            {
                "/Categories/Index", "/Drinks/Index", "/Users/Index", "/AdminBills/Index",
                "/Reports/Index", "/Members/Index", "/PointRules/Index", "/Promotions/Index", "/Shifts/Index"
            };
            foreach (var path in adminPaths)
            {
                Driver.Navigate().GoToUrl($"{Settings.BaseUrl}{path}");
                Assert.That(Driver.Url, Does.Contain("/Home/AccessDenied").Or.Contain("/Login/Login"),
                    $"Nhân viên không được truy cập {path}");
            }
        }

        [Test, Order(196), Property("TcId", "TC-PQ-N02"), Category("Phase8"), Category("PQ"), Category("Negative")]
        public void TC_PQ_N02_QuanLyTruyCapTaoPhieuBanHang()
        {
            LoginAsManager();
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Bills/Create");
            Assert.That(Driver.Url, Does.Contain("/Home/AccessDenied"),
                "Theo SRS, UC05 chỉ gán cho Nhân viên nên Quản lý phải bị chặn tại /Bills/Create");
        }

        // ==================== RÀNG BUỘC DỮ LIỆU (HỒI QUY SAU GIAI ĐOẠN 4) ====================
        [Test, Order(197), Property("TcId", "TC-UC10-N07"), Category("Phase8"), Category("UC10"), Category("Negative")]
        public void TC_UC10_N07_XoaDoUongDaCoTrongHoaDon()
        {
            LoginAsManagerSession();
            var drinks = new DrinksPage(Driver, Wait);
            drinks.Open(Settings.BaseUrl);
            drinks.DeleteDrink(ScenarioData.DrinkMilkCoffee);
            drinks.Open(Settings.BaseUrl);
            Assert.That(drinks.ContainsDrink(ScenarioData.DrinkMilkCoffee), Is.True,
                "Đồ uống đã xuất hiện trong hóa đơn không được xóa cứng khỏi DB");
        }

        [Test, Order(198), Property("TcId", "TC-UC11-N05"), Category("Phase8"), Category("UC11"), Category("Negative")]
        public void TC_UC11_N05_XoaNhanVienDaLapHoaDon()
        {
            LoginAsManagerSession();
            var users = new UsersPage(Driver, Wait);
            users.Open(Settings.BaseUrl);
            var row = Driver.FindElements(By.CssSelector("table tbody tr")).First(r => r.Text.Contains(ScenarioData.Nv01Email));
            Assert.That(row.FindElements(By.CssSelector("a[href*='/Users/Delete'], form[action*='/Users/Delete']")).Count, Is.EqualTo(0),
                "Chỉ cho khóa, không cho xóa nhân viên đã lập hóa đơn");
        }

        [Test, Order(199), Property("TcId", "TC-UC25-N07"), Category("Phase8"), Category("UC25"), Category("Negative")]
        public void TC_UC25_N07_XoaKhuyenMaiDaDungTrongHoaDon()
        {
            LoginAsManagerSession();
            var promos = new PromotionsPage(Driver, Wait);
            promos.Open(Settings.BaseUrl);
            promos.DeletePromotion(ScenarioData.PromoKm10Code);
            promos.Open(Settings.BaseUrl);
            Assert.That(promos.ContainsPromotion(ScenarioData.PromoKm10Code), Is.True,
                "Khuyến mãi đã dùng trong hóa đơn chỉ được ngừng áp dụng, không được xóa cứng");
        }

        [Test, Order(200), Property("TcId", "TC-UC26-N04"), Category("Phase8"), Category("UC26"), Category("Negative")]
        public void TC_UC26_N04_XoaCaDaCoPhanCong()
        {
            LoginAsManagerSession();
            var shifts = new ShiftsPage(Driver, Wait);
            shifts.Open(Settings.BaseUrl);
            shifts.DeleteShift(ScenarioData.ShiftMorning);
            shifts.Open(Settings.BaseUrl);
            Assert.That(shifts.ContainsShift(ScenarioData.ShiftMorning), Is.True,
                "Ca đã có phân công chỉ được ngừng dùng, không được xóa cứng");
        }

        // ==================== ĐĂNG XUẤT ====================
        [Test, Order(201), Property("TcId", "TC-DX-P01"), Category("Phase8"), Category("DX"), Category("Positive")]
        public void TC_DX_P01_DangXuat()
        {
            LoginAsManager();
            var admin = new AdminDashboardPage(Driver, Wait);
            var login = admin.Logout();
            Assert.That(login.IsLoaded(), Is.True);
        }

        [Test, Order(202), Property("TcId", "TC-DX-N01"), Category("Phase8"), Category("DX"), Category("Negative")]
        public void TC_DX_N01_SauDangXuatKhongVaoLaiDuoc()
        {
            LoginAsManager();
            var admin = new AdminDashboardPage(Driver, Wait);
            admin.Logout();
            Driver.Navigate().Back();
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Home/AdminDashboard");
            Wait.Until(d => d.Url.Contains("/Login/Login", StringComparison.OrdinalIgnoreCase));
            Assert.That(Driver.Url, Does.Contain("/Login/Login"));
        }
    }
}
