using CoffeeShop.Tests.Base;
using CoffeeShop.Tests.Pages;
using CoffeeShop.Tests.Scenario;
using CoffeeShop.Tests.Utils;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CoffeeShop.Tests.ScenarioTests
{
    [TestFixture, Order(3)]
    [Category("Phase3")]
    public class Phase3_MemberTests : BaseTest
    {
        private void LoginStaff()
        {
            SessionLogin.AsEmployee(Driver, Wait, Settings, ScenarioData.Nv01Email, ScenarioData.Nv01Pass);
        }

        private void LoginManager()
        {
            SessionLogin.AsManager(Driver, Wait, Settings, ScenarioData.ManagerEmail, ScenarioData.ManagerPassword);
        }

        // ==================== UC15: ĐĂNG KÝ HỘI VIÊN ====================
        [Test, Order(89), Property("TcId", "TC-UC15-P01"), Category("Phase3"), Category("UC15"), Category("Positive")]
        public void TC_UC15_P01_DangKyHv1()
        {
            LoginStaff();
            var members = new MembersPage(Driver, Wait);
            members.OpenRegister(Settings.BaseUrl);
            var bday = Driver.FindElements(By.Id("Birthday")).FirstOrDefault();
            if (bday != null)
            {
                ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].value = arguments[1];", bday, ScenarioData.Hv1Birthday);
            }
            members.FillRegisterForm(ScenarioData.Hv1Name, ScenarioData.Hv1Phone, ScenarioData.Hv1Email, true);

            ScenarioContext.Hv1Code = DbHelper.GetMemberCode(ScenarioData.Hv1Phone);
            Assert.Multiple(() =>
            {
                Assert.That(members.IsMemberFound(), Is.True);
                Assert.That(members.GetFoundMemberHeader(), Does.Contain(ScenarioData.Hv1Name));
                Assert.That(ScenarioContext.Hv1Code, Is.Not.Null.And.Not.Empty);
            });
        }

        [Test, Order(90), Property("TcId", "TC-UC15-P02"), Category("Phase3"), Category("UC15"), Category("Positive")]
        public void TC_UC15_P02_DangKyHv2ChiTruongBatBuoc()
        {
            LoginStaff();
            var members = new MembersPage(Driver, Wait);
            members.OpenRegister(Settings.BaseUrl);
            members.FillRegisterForm(ScenarioData.Hv2Name, ScenarioData.Hv2Phone, "", true);

            ScenarioContext.Hv2Code = DbHelper.GetMemberCode(ScenarioData.Hv2Phone);
            Assert.Multiple(() =>
            {
                Assert.That(members.IsMemberFound(), Is.True);
                Assert.That(members.GetFoundMemberHeader(), Does.Contain(ScenarioData.Hv2Name));
            });
        }

        [Test, Order(91), Property("TcId", "TC-UC15-N01"), Category("Phase3"), Category("UC15"), Category("Negative")]
        public void TC_UC15_N01_DangKyKhongTickDongY()
        {
            LoginStaff();
            var members = new MembersPage(Driver, Wait);
            members.OpenRegister(Settings.BaseUrl);
            members.FillRegisterForm("Khách Không Đồng Ý", "0988776644", "nodongy@gmail.com", false);
            Assert.That(members.GetAnyValidationError(), Does.Contain("đồng ý"));
        }

        [Test, Order(92), Property("TcId", "TC-UC15-N02"), Category("Phase3"), Category("UC15"), Category("Negative")]
        public void TC_UC15_N02_DangKyTrungSdtHv1()
        {
            ScenarioContext.RequireNotFailed("TC-UC15-P01", "Chưa đăng ký HV1");
            LoginStaff();
            var members = new MembersPage(Driver, Wait);
            members.OpenRegister(Settings.BaseUrl);
            members.FillRegisterForm("Trùng SĐT", ScenarioData.Hv1Phone, "", true);
            Assert.That(members.GetAnyValidationError(), Is.Not.Empty);
        }

        [Test, Order(93), Property("TcId", "TC-UC15-N03"), Category("Phase3"), Category("UC15"), Category("Negative")]
        public void TC_UC15_N03_DangKyThieuHoTen()
        {
            LoginStaff();
            var members = new MembersPage(Driver, Wait);
            members.OpenRegister(Settings.BaseUrl);
            members.FillRegisterForm("", "0988776633", "", true);
            Assert.That(members.GetAnyValidationError(), Is.Not.Empty);
        }

        [Test, Order(94), Property("TcId", "TC-UC15-N04"), Category("Phase3"), Category("UC15"), Category("Negative")]
        public void TC_UC15_N04_DangKySdtKhongHopLe()
        {
            LoginStaff();
            var members = new MembersPage(Driver, Wait);
            members.OpenRegister(Settings.BaseUrl);
            members.FillRegisterForm("SĐT Sai", "090123", "", true);
            Assert.That(members.GetAnyValidationError(), Is.Not.Empty);
        }

        // ==================== UC14: TRA CỨU HỘI VIÊN ====================
        [Test, Order(95), Property("TcId", "TC-UC14-P01"), Category("Phase3"), Category("UC14"), Category("Positive")]
        public void TC_UC14_P01_TraCuuTheoSdtHv1()
        {
            ScenarioContext.RequireNotFailed("TC-UC15-P01", "Chưa có HV1");
            LoginStaff();
            var members = new MembersPage(Driver, Wait);
            members.OpenLookup(Settings.BaseUrl);
            members.Lookup(ScenarioData.Hv1Phone);
            Assert.Multiple(() =>
            {
                Assert.That(members.IsMemberFound(), Is.True);
                Assert.That(members.GetFoundMemberHeader(), Does.Contain(ScenarioData.Hv1Name));
            });
        }

        [Test, Order(96), Property("TcId", "TC-UC14-P02"), Category("Phase3"), Category("UC14"), Category("Positive")]
        public void TC_UC14_P02_TraCuuTheoMaHv1()
        {
            ScenarioContext.Require(!string.IsNullOrEmpty(ScenarioContext.Hv1Code), "Chưa có mã HV1");
            LoginStaff();
            var members = new MembersPage(Driver, Wait);
            members.OpenLookup(Settings.BaseUrl);
            members.Lookup(ScenarioContext.Hv1Code!);
            Assert.Multiple(() =>
            {
                Assert.That(members.IsMemberFound(), Is.True);
                Assert.That(members.GetFoundMemberHeader(), Does.Contain(ScenarioData.Hv1Name));
            });
        }

        [Test, Order(97), Property("TcId", "TC-UC14-N01"), Category("Phase3"), Category("UC14"), Category("Negative")]
        public void TC_UC14_N01_TraCuuSdtChuaDangKy()
        {
            LoginStaff();
            var members = new MembersPage(Driver, Wait);
            members.OpenLookup(Settings.BaseUrl);
            members.Lookup("0999999999");
            Assert.Multiple(() =>
            {
                Assert.That(members.GetLookupWarning(), Is.Not.Empty);
                Assert.That(Driver.FindElements(By.CssSelector("a[href*='/Members/Register']")).Count, Is.GreaterThan(0));
            });
        }

        [Test, Order(98), Property("TcId", "TC-UC14-N02"), Category("Phase3"), Category("UC14"), Category("Negative")]
        public void TC_UC14_N02_TraCuuSaiDinhDang()
        {
            LoginStaff();
            var members = new MembersPage(Driver, Wait);
            members.OpenLookup(Settings.BaseUrl);
            members.Lookup("abc");
            Assert.That(members.IsMemberFound(), Is.False);
        }

        // ==================== UC16: SỬA THÔNG TIN HỘI VIÊN ====================
        [Test, Order(99), Property("TcId", "TC-UC16-P01"), Category("Phase3"), Category("UC16"), Category("Positive")]
        public void TC_UC16_P01_SuaThongTinHv1()
        {
            ScenarioContext.RequireNotFailed("TC-UC15-P01", "Chưa có HV1");
            LoginStaff();
            var members = new MembersPage(Driver, Wait);
            members.OpenLookup(Settings.BaseUrl);
            members.Lookup(ScenarioData.Hv1Phone);
            members.GoToEditFromLookup();
            members.FillEditForm("Nguyễn Văn A Sửa", ScenarioData.Hv1Phone, "a.sua@gmail.com");
            Assert.That(members.GetFoundMemberHeader(), Does.Contain("Nguyễn Văn A Sửa"));

            // Khôi phục họ tên chuẩn Nguyễn Văn A
            members.GoToEditFromLookup();
            members.FillEditForm(ScenarioData.Hv1Name, ScenarioData.Hv1Phone, ScenarioData.Hv1Email);
        }

        [Test, Order(100), Property("TcId", "TC-UC16-P02"), Category("Phase3"), Category("UC16"), Category("Positive")]
        public void TC_UC16_P02_DoiSdtHv1RoiDoiLai()
        {
            ScenarioContext.RequireNotFailed("TC-UC15-P01", "Chưa có HV1");
            LoginStaff();
            var members = new MembersPage(Driver, Wait);
            members.OpenLookup(Settings.BaseUrl);
            members.Lookup(ScenarioData.Hv1Phone);
            members.GoToEditFromLookup();
            members.FillEditForm(ScenarioData.Hv1Name, "0901234568", ScenarioData.Hv1Email);

            members.OpenLookup(Settings.BaseUrl);
            members.Lookup("0901234568");
            Assert.That(members.IsMemberFound(), Is.True);

            // Đổi lại 0901234567
            members.GoToEditFromLookup();
            members.FillEditForm(ScenarioData.Hv1Name, ScenarioData.Hv1Phone, ScenarioData.Hv1Email);
        }

        [Test, Order(101), Property("TcId", "TC-UC16-N01"), Category("Phase3"), Category("UC16"), Category("Negative")]
        public void TC_UC16_N01_DoiSdtHv1ThanhSdtHv2()
        {
            ScenarioContext.RequireNotFailed("TC-UC15-P01", "Chưa có HV1");
            ScenarioContext.RequireNotFailed("TC-UC15-P02", "Chưa có HV2");
            LoginStaff();
            var members = new MembersPage(Driver, Wait);
            members.OpenLookup(Settings.BaseUrl);
            members.Lookup(ScenarioData.Hv1Phone);
            members.GoToEditFromLookup();
            members.FillEditForm(ScenarioData.Hv1Name, ScenarioData.Hv2Phone, ScenarioData.Hv1Email);
            Assert.That(members.GetAnyValidationError(), Is.Not.Empty);
        }

        [Test, Order(102), Property("TcId", "TC-UC16-N02"), Category("Phase3"), Category("UC16"), Category("Negative")]
        public void TC_UC16_N02_SuaHv1XoaTrongHoTen()
        {
            ScenarioContext.RequireNotFailed("TC-UC15-P01", "Chưa có HV1");
            LoginStaff();
            var members = new MembersPage(Driver, Wait);
            members.OpenLookup(Settings.BaseUrl);
            members.Lookup(ScenarioData.Hv1Phone);
            members.GoToEditFromLookup();
            members.FillEditForm("", ScenarioData.Hv1Phone, ScenarioData.Hv1Email);
            Assert.That(members.GetAnyValidationError(), Is.Not.Empty);
        }

        [Test, Order(103), Property("TcId", "TC-UC16-N03"), Category("Phase3"), Category("UC16"), Category("Negative")]
        public void TC_UC16_N03_SuaHv1SdtKhongHopLe()
        {
            ScenarioContext.RequireNotFailed("TC-UC15-P01", "Chưa có HV1");
            LoginStaff();
            var members = new MembersPage(Driver, Wait);
            members.OpenLookup(Settings.BaseUrl);
            members.Lookup(ScenarioData.Hv1Phone);
            members.GoToEditFromLookup();
            members.FillEditForm(ScenarioData.Hv1Name, "123", ScenarioData.Hv1Email);
            Assert.That(members.GetAnyValidationError(), Is.Not.Empty);
        }

        // ==================== UC18: QUẢN LÝ HỘI VIÊN + UC14-N03 + UC16-N04 ====================
        [Test, Order(104), Property("TcId", "TC-UC18-P01"), Category("Phase3"), Category("UC18"), Category("Positive")]
        public void TC_UC18_P01_QuanLyXemTimLocHoiVien()
        {
            ScenarioContext.RequireNotFailed("TC-UC15-P01", "Chưa có HV1");
            LoginManager();
            var members = new MembersPage(Driver, Wait);
            members.OpenIndex(Settings.BaseUrl);
            Driver.FindElement(By.CssSelector("input[name='keyword']")).SendKeys(ScenarioData.Hv1Phone);
            ClickAndWaitForNavigation(By.CssSelector("form button.btn-primary"));
            Assert.That(Driver.FindElement(By.TagName("table")).Text, Does.Contain(ScenarioData.Hv1Name));
        }

        [Test, Order(105), Property("TcId", "TC-UC18-P02"), Category("Phase3"), Category("UC18"), Category("Positive")]
        public void TC_UC18_P02_DieuChinhCong50DiemChoHv1()
        {
            ScenarioContext.RequireNotFailed("TC-UC15-P01", "Chưa có HV1");
            LoginManager();
            var members = new MembersPage(Driver, Wait);
            members.OpenIndex(Settings.BaseUrl);
            var row = Driver.FindElements(By.CssSelector("table tbody tr")).First(r => r.Text.Contains(ScenarioData.Hv1Phone));
            row.FindElement(By.CssSelector("button[data-bs-target*='#adj']")).Click();
            var modal = Wait.Until(d => d.FindElements(By.CssSelector(".modal.show")).First());
            modal.FindElement(By.CssSelector("input[name='Points']")).SendKeys("50");
            modal.FindElement(By.CssSelector("input[name='Reason']")).SendKeys("Tặng điểm test");
            modal.FindElement(By.CssSelector("button.btn-primary")).Click();
            Wait.Until(d => d.FindElements(By.CssSelector(".modal.show")).Count == 0);

            ScenarioContext.Hv1ExpectedPoints = 50;
            Assert.That(DbHelper.GetMemberPoints(ScenarioData.Hv1Phone), Is.EqualTo(50));
        }

        [Test, Order(106), Property("TcId", "TC-UC18-P03"), Category("Phase3"), Category("UC18"), Category("Positive")]
        public void TC_UC18_P03_KhoaRoiMoKhoaHv1()
        {
            ScenarioContext.RequireNotFailed("TC-UC15-P01", "Chưa có HV1");
            LoginManager();
            var members = new MembersPage(Driver, Wait);
            members.OpenIndex(Settings.BaseUrl);
            var row = Driver.FindElements(By.CssSelector("table tbody tr")).First(r => r.Text.Contains(ScenarioData.Hv1Phone));
            row.FindElement(By.CssSelector("form[action='/Members/ToggleActive'] button")).Click();
            row = Driver.FindElements(By.CssSelector("table tbody tr")).First(r => r.Text.Contains(ScenarioData.Hv1Phone));
            Assert.That(row.Text, Does.Contain("Bị khóa").Or.Contain("Khóa"));

            // Mở khóa lại ngay trong TC hoặc giữ trạng thái? -> TC-UC14-N03 chạy ngay sau sẽ kiểm tra HV1 bị khóa rồi mở khóa lại!
        }

        [Test, Order(107), Property("TcId", "TC-UC14-N03"), Category("Phase3"), Category("UC14"), Category("Negative")]
        public void TC_UC14_N03_TraCuuVaGanHv1BiKhoaVaoPhieu()
        {
            ScenarioContext.RequireNotFailed("TC-UC18-P03", "HV1 chưa bị khóa");
            LoginStaff();
            var pos = new PosPage(Driver, Wait);
            pos.Open(Settings.BaseUrl);
            Driver.FindElement(By.Id("memberKey")).SendKeys(ScenarioData.Hv1Phone);
            Driver.FindElement(By.Id("btnAttachMember")).Click();
            Wait.Until(d => !string.IsNullOrWhiteSpace(d.FindElement(By.Id("memberResult")).Text));
            var txt = pos.GetMemberResultText();
            Assert.That(txt, Does.Contain("khóa").IgnoreCase.Or.Contain("không").IgnoreCase);

            // Mở khóa lại HV1 để dùng cho Giai đoạn 4
            LoginManager();
            var members = new MembersPage(Driver, Wait);
            members.OpenIndex(Settings.BaseUrl);
            var row = Driver.FindElements(By.CssSelector("table tbody tr")).First(r => r.Text.Contains(ScenarioData.Hv1Phone));
            if (row.Text.Contains("Bị khóa") || row.Text.Contains("Khóa"))
            {
                row.FindElement(By.CssSelector("form[action='/Members/ToggleActive'] button")).Click();
            }
        }

        [Test, Order(108), Property("TcId", "TC-UC18-P04"), Category("Phase3"), Category("UC18"), Category("Positive")]
        public void TC_UC18_P04_AnDanhHoaHv2()
        {
            ScenarioContext.RequireNotFailed("TC-UC15-P02", "Chưa có HV2");
            LoginManager();
            var members = new MembersPage(Driver, Wait);
            members.OpenIndex(Settings.BaseUrl);
            var row = Driver.FindElements(By.CssSelector("table tbody tr")).First(r => r.Text.Contains(ScenarioData.Hv2Phone));
            ((IJavaScriptExecutor)Driver).ExecuteScript("window.confirm = function () { return true; };");
            row.FindElement(By.CssSelector("form[action='/Members/Anonymize'] button")).Click();
            Wait.Until(d => d.Url.Contains("/Members/Index", StringComparison.OrdinalIgnoreCase));
            Assert.That(Driver.FindElement(By.TagName("table")).Text, Does.Not.Contain(ScenarioData.Hv2Phone));
        }

        [Test, Order(109), Property("TcId", "TC-UC16-N04"), Category("Phase3"), Category("UC16"), Category("Negative")]
        public void TC_UC16_N04_SuaHv2SauKhiAnDanhHoa()
        {
            ScenarioContext.RequireNotFailed("TC-UC18-P04", "HV2 chưa ẩn danh hóa");
            LoginStaff();
            var members = new MembersPage(Driver, Wait);
            members.OpenLookup(Settings.BaseUrl);
            members.Lookup(ScenarioContext.Hv2Code ?? ScenarioData.Hv2Phone);
            if (members.IsMemberFound())
            {
                Assert.That(Driver.FindElements(By.CssSelector("a[href*='/Members/Edit/']")).Count, Is.EqualTo(0),
                    "Không được cho sửa hồ sơ đã ẩn danh hóa");
            }
            else
            {
                Assert.Pass("Hội viên đã ẩn danh hóa không thể tra cứu/sửa");
            }
        }

        [Test, Order(110), Property("TcId", "TC-UC18-N01"), Category("Phase3"), Category("UC18"), Category("Negative")]
        public void TC_UC18_N01_QuanLyTimSdtKhongTonTai()
        {
            LoginManager();
            var members = new MembersPage(Driver, Wait);
            members.OpenIndex(Settings.BaseUrl);
            Driver.FindElement(By.CssSelector("input[name='keyword']")).SendKeys("0999999998");
            ClickAndWaitForNavigation(By.CssSelector("form button.btn-primary"));
            Assert.That(Driver.FindElements(By.CssSelector("table tbody tr")).Count, Is.EqualTo(0));
        }

        [Test, Order(111), Property("TcId", "TC-UC18-N02"), Category("Phase3"), Category("UC18"), Category("Negative")]
        public void TC_UC18_N02_DieuChinhDiemKhongNhapLyDo()
        {
            ScenarioContext.RequireNotFailed("TC-UC15-P01", "Chưa có HV1");
            LoginManager();
            var members = new MembersPage(Driver, Wait);
            members.OpenIndex(Settings.BaseUrl);
            var row = Driver.FindElements(By.CssSelector("table tbody tr")).First(r => r.Text.Contains(ScenarioData.Hv1Phone));
            row.FindElement(By.CssSelector("button[data-bs-target*='#adj']")).Click();
            var modal = Wait.Until(d => d.FindElements(By.CssSelector(".modal.show")).First());
            modal.FindElement(By.CssSelector("input[name='Points']")).SendKeys("10");
            modal.FindElement(By.CssSelector("button.btn-primary")).Click();
            Assert.That(DbHelper.GetMemberPoints(ScenarioData.Hv1Phone), Is.EqualTo(50), "Điểm không được thay đổi khi thiếu lý do");
        }

        [Test, Order(112), Property("TcId", "TC-UC18-N03"), Category("Phase3"), Category("UC18"), Category("Negative")]
        public void TC_UC18_N03_DieuChinhTru999DiemAm()
        {
            ScenarioContext.RequireNotFailed("TC-UC15-P01", "Chưa có HV1");
            LoginManager();
            var members = new MembersPage(Driver, Wait);
            members.OpenIndex(Settings.BaseUrl);
            var row = Driver.FindElements(By.CssSelector("table tbody tr")).First(r => r.Text.Contains(ScenarioData.Hv1Phone));
            row.FindElement(By.CssSelector("button[data-bs-target*='#adj']")).Click();
            var modal = Wait.Until(d => d.FindElements(By.CssSelector(".modal.show")).First());
            modal.FindElement(By.CssSelector("input[name='Points']")).SendKeys("-999");
            modal.FindElement(By.CssSelector("input[name='Reason']")).SendKeys("Thử trừ âm");
            modal.FindElement(By.CssSelector("button.btn-primary")).Click();
            Assert.That(DbHelper.GetMemberPoints(ScenarioData.Hv1Phone), Is.EqualTo(50), "Không được phép làm điểm nhỏ hơn 0");
        }

        [Test, Order(113), Property("TcId", "TC-UC18-N04"), Category("Phase3"), Category("UC18"), Category("Negative")]
        public void TC_UC18_N04_AnDanhHoaChonHuy()
        {
            ScenarioContext.RequireNotFailed("TC-UC15-P01", "Chưa có HV1");
            LoginManager();
            var members = new MembersPage(Driver, Wait);
            members.OpenIndex(Settings.BaseUrl);
            var row = Driver.FindElements(By.CssSelector("table tbody tr")).First(r => r.Text.Contains(ScenarioData.Hv1Phone));
            ((IJavaScriptExecutor)Driver).ExecuteScript("window.confirm = function () { return false; };");
            row.FindElement(By.CssSelector("form[action='/Members/Anonymize'] button")).Click();
            Assert.That(Driver.FindElement(By.TagName("table")).Text, Does.Contain(ScenarioData.Hv1Phone));
        }
    }
}
