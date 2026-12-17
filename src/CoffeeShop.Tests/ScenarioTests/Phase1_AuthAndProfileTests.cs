using CoffeeShop.Tests.Base;
using CoffeeShop.Tests.Pages;
using CoffeeShop.Tests.Scenario;
using CoffeeShop.Tests.Utils;
using NUnit.Framework;
using OpenQA.Selenium;

namespace CoffeeShop.Tests.ScenarioTests
{
    [TestFixture, Order(1)]
    [Category("Phase1")]
    public class Phase1_AuthAndProfileTests : BaseTest
    {
        private LoginPage LoginAs(string email, string password)
        {
            var login = new LoginPage(Driver, Wait);
            login.Open(Settings.BaseUrl);
            login.SubmitLogin(email, password);
            return login;
        }

        [Test, Order(1), Property("TcId", "TC-UC01-P01"), Category("Phase1"), Category("UC01"), Category("Positive")]
        public void TC_UC01_P01_DangNhapNhanVien_HopLe()
        {
            var login = new LoginPage(Driver, Wait);
            login.Open(Settings.BaseUrl);
            var pos = login.LoginAsEmployee(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);

            Assert.Multiple(() =>
            {
                Assert.That(pos.IsLoaded(), Is.True, "Nhân viên phải vào giao diện POS");
                var body = Driver.FindElement(By.TagName("body")).Text;
                Assert.That(body, Does.Contain("Hóa đơn của tôi").Or.Contain("Phiếu bán hàng"));
                Assert.That(Driver.FindElements(By.CssSelector("a[href='/Users/Index'], a[href='/Reports/Index']")).Count, Is.EqualTo(0),
                    "Nhân viên không được có menu quản lý");
            });
        }

        [Test, Order(2), Property("TcId", "TC-UC01-P02"), Category("Phase1"), Category("UC01"), Category("Positive")]
        public void TC_UC01_P02_DangNhapQuanLy_HopLe()
        {
            var login = new LoginPage(Driver, Wait);
            login.Open(Settings.BaseUrl);
            var admin = login.LoginAsManager(ScenarioData.ManagerEmail, ScenarioData.ManagerPassword);

            Assert.Multiple(() =>
            {
                Assert.That(admin.IsLoaded(), Is.True, "Quản lý phải vào AdminDashboard");
                var body = Driver.FindElement(By.TagName("body")).Text;
                Assert.That(body, Does.Contain("Thống kê").Or.Contain("Báo cáo"));
                Assert.That(body, Does.Contain("Hội viên"));
                Assert.That(body, Does.Contain("Khuyến mãi"));
            });
        }

        [Test, Order(3), Property("TcId", "TC-UC01-P03"), Category("Phase1"), Category("UC01"), Category("Positive")]
        public void TC_UC01_P03_MatKhauLuuDangMaHoa()
        {
            var hash = DbHelper.GetUserPasswordHash(ScenarioData.Nv01Email);
            Assert.Multiple(() =>
            {
                Assert.That(hash, Is.Not.Null.And.Not.Empty);
                Assert.That(hash, Is.Not.EqualTo(ScenarioData.Nv01Pass), "Mật khẩu không được lưu văn bản thuần");
                Assert.That(hash!.StartsWith("$2") || hash.Length == 64, Is.True, "Mật khẩu phải ở dạng mã hóa BCrypt hoặc SHA-256");
            });
        }

        [Test, Order(4), Property("TcId", "TC-UC01-N01"), Category("Phase1"), Category("UC01"), Category("Negative")]
        public void TC_UC01_N01_DangNhapSaiMatKhau()
        {
            var login = LoginAs(ScenarioData.Nv01Email, "Sai@1234");
            Assert.Multiple(() =>
            {
                Assert.That(Driver.Url, Does.Contain("/Login/Login"));
                Assert.That(login.GetAnyErrorMessage(), Does.Contain("Tên đăng nhập hoặc mật khẩu không đúng"));
            });
        }

        [Test, Order(5), Property("TcId", "TC-UC01-N02"), Category("Phase1"), Category("UC01"), Category("Negative")]
        public void TC_UC01_N02_DangNhapEmailKhongTonTai()
        {
            var login = LoginAs("khong.co@domixi.vn", "BatKy@123");
            Assert.Multiple(() =>
            {
                Assert.That(Driver.Url, Does.Contain("/Login/Login"));
                Assert.That(login.GetAnyErrorMessage(), Does.Contain("Tên đăng nhập hoặc mật khẩu không đúng"));
            });
        }

        [Test, Order(6), Property("TcId", "TC-UC01-N03"), Category("Phase1"), Category("UC01"), Category("Negative")]
        public void TC_UC01_N03_DangNhapBoTrongTruong()
        {
            var login = new LoginPage(Driver, Wait);
            login.Open(Settings.BaseUrl);
            login.SubmitLogin("", "");
            var errBoth = login.GetAnyErrorMessage();

            login.Open(Settings.BaseUrl);
            login.SubmitLogin(ScenarioData.Nv01Email, "");
            var errPass = login.GetAnyErrorMessage();

            login.Open(Settings.BaseUrl);
            login.SubmitLogin("", ScenarioData.Nv01Pass);
            var errEmail = login.GetAnyErrorMessage();

            Assert.Multiple(() =>
            {
                Assert.That(errBoth, Is.Not.Empty, "Phải báo lỗi khi bỏ trống cả 2 ô");
                Assert.That(errPass, Is.Not.Empty, "Phải báo lỗi khi bỏ trống mật khẩu");
                Assert.That(errEmail, Is.Not.Empty, "Phải báo lỗi khi bỏ trống email");
            });
        }

        [Test, Order(7), Property("TcId", "TC-UC01-N05"), Category("Phase1"), Category("UC01"), Category("Negative")]
        public void TC_UC01_N05_ChuaDangNhapVaoPos_ChuyenVeLogin()
        {
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Bills/Create");
            Wait.Until(d => d.Url.Contains("/Login/Login", StringComparison.OrdinalIgnoreCase));
            Assert.That(Driver.Url, Does.Contain("/Login/Login"));
        }

        // ==================== UC02: QUÊN MẬT KHẨU ====================
        [Test, Order(8), Property("TcId", "TC-UC02-P01"), Category("Phase1"), Category("UC02"), Category("Positive")]
        public void TC_UC02_P01_QuenMatKhau_TaoResetCode()
        {
            var fp = new ForgotPasswordPage(Driver, Wait);
            fp.Open(Settings.BaseUrl);
            fp.SubmitEmail(ScenarioData.Nv01Email);

            var (code, exp) = DbHelper.GetResetInfo(ScenarioData.Nv01Email);
            Assert.Multiple(() =>
            {
                Assert.That(code, Is.Not.Null.And.Not.Empty, "Phải ghi reset_code vào bảng users");
                Assert.That(exp, Is.Not.Null, "Phải ghi reset_expired_at vào bảng users");
            });
        }

        [Test, Order(9), Property("TcId", "TC-UC02-P02"), Category("Phase1"), Category("UC02"), Category("Positive")]
        public void TC_UC02_P02_QuenMatKhau_DatLaiBangMaHopLe()
        {
            try
            {
                var fp = new ForgotPasswordPage(Driver, Wait);
                fp.Open(Settings.BaseUrl);
                fp.SubmitEmail(ScenarioData.Nv01Email);
                var (code, _) = DbHelper.GetResetInfo(ScenarioData.Nv01Email);
                ScenarioContext.Require(!string.IsNullOrEmpty(code), "Không lấy được reset_code từ DB");

                fp.SubmitReset(code!, "Nhanvien@456", "Nhanvien@456");
                Wait.Until(d => d.Url.Contains("/Login/Login", StringComparison.OrdinalIgnoreCase));

                // Đăng nhập bằng mật khẩu mới
                var login = new LoginPage(Driver, Wait);
                var pos = login.LoginAsEmployee(ScenarioData.Nv01Email, "Nhanvien@456");
                Assert.That(pos.IsLoaded(), Is.True, "Phải đăng nhập được bằng mật khẩu mới");

                // Khôi phục mật khẩu chuẩn Nhanvien@123 qua Profile để giữ dữ liệu chuẩn
                var profile = new ProfilePage(Driver, Wait);
                profile.OpenChangePassword(Settings.BaseUrl);
                profile.SubmitChangePassword("Nhanvien@456", ScenarioData.Nv01Pass, ScenarioData.Nv01Pass);
            }
            finally
            {
                ScenarioBaseline.RestoreByEmail(ScenarioData.Nv01Email);
                SessionLogin.Invalidate(ScenarioData.Nv01Email);
            }
        }

        [Test, Order(10), Property("TcId", "TC-UC02-N01"), Category("Phase1"), Category("UC02"), Category("Negative")]
        public void TC_UC02_N01_QuenMatKhau_EmailKhongTonTai()
        {
            var fp = new ForgotPasswordPage(Driver, Wait);
            fp.Open(Settings.BaseUrl);
            fp.SubmitEmail("khongtontai@domixi.vn");
            Assert.That(fp.GetErrorText(), Is.Not.Empty, "Phải báo lỗi email không tồn tại");
        }

        [Test, Order(11), Property("TcId", "TC-UC02-N02"), Category("Phase1"), Category("UC02"), Category("Negative")]
        public void TC_UC02_N02_QuenMatKhau_MaXacNhanSai()
        {
            var fp = new ForgotPasswordPage(Driver, Wait);
            fp.Open(Settings.BaseUrl);
            fp.SubmitEmail(ScenarioData.Nv01Email);
            fp.SubmitReset("000000", "Nhanvien@456", "Nhanvien@456");
            Assert.That(fp.GetErrorText(), Is.Not.Empty, "Phải báo lỗi khi nhập mã xác nhận sai");
        }

        [Test, Order(12), Property("TcId", "TC-UC02-N03"), Category("Phase1"), Category("UC02"), Category("Negative")]
        public void TC_UC02_N03_QuenMatKhau_MaHetHan()
        {
            var fp = new ForgotPasswordPage(Driver, Wait);
            fp.Open(Settings.BaseUrl);
            fp.SubmitEmail(ScenarioData.Nv01Email);
            var (code, _) = DbHelper.GetResetInfo(ScenarioData.Nv01Email);
            ScenarioContext.Require(!string.IsNullOrEmpty(code), "Không có reset_code");

            DbHelper.ExpireResetCode(ScenarioData.Nv01Email);
            fp.SubmitReset(code!, "Nhanvien@456", "Nhanvien@456");
            Assert.That(fp.GetErrorText(), Is.Not.Empty, "Phải báo mã đã hết hạn");
        }

        [Test, Order(13), Property("TcId", "TC-UC02-N04"), Category("Phase1"), Category("UC02"), Category("Negative")]
        public void TC_UC02_N04_QuenMatKhau_MatKhauMoiKhongDatYeuCau()
        {
            var fp = new ForgotPasswordPage(Driver, Wait);
            fp.Open(Settings.BaseUrl);
            fp.SubmitEmail(ScenarioData.Nv01Email);
            var (code, _) = DbHelper.GetResetInfo(ScenarioData.Nv01Email);
            ScenarioContext.Require(!string.IsNullOrEmpty(code), "Không có reset_code");

            fp.SubmitReset(code!, "123", "123");
            Assert.That(fp.GetErrorText(), Is.Not.Empty, "Phải báo lỗi mật khẩu mới không đạt yêu cầu");
        }

        [Test, Order(14), Property("TcId", "TC-UC02-N05"), Category("Phase1"), Category("UC02"), Category("Negative")]
        public void TC_UC02_N05_QuenMatKhau_DungLaiMaCu()
        {
            try
            {
                var fp = new ForgotPasswordPage(Driver, Wait);
                fp.Open(Settings.BaseUrl);
                fp.SubmitEmail(ScenarioData.Nv01Email);
                var (code, _) = DbHelper.GetResetInfo(ScenarioData.Nv01Email);
                ScenarioContext.Require(!string.IsNullOrEmpty(code), "Không có reset_code");

                fp.SubmitReset(code!, "Nhanvien@456", "Nhanvien@456");
                Wait.Until(d => d.Url.Contains("/Login/Login", StringComparison.OrdinalIgnoreCase));

                // Dùng lại mã cũ
                Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/ForgotPassword/Reset?email={Uri.EscapeDataString(ScenarioData.Nv01Email)}");
                fp.SubmitReset(code!, ScenarioData.Nv01Pass, ScenarioData.Nv01Pass);
                Assert.That(fp.GetErrorText(), Is.Not.Empty, "Không được chấp nhận mã đã dùng");

                // Khôi phục mật khẩu chuẩn cho nv01
                var login = new LoginPage(Driver, Wait);
                login.Open(Settings.BaseUrl);
                login.LoginAsEmployee(ScenarioData.Nv01Email, "Nhanvien@456");
                var profile = new ProfilePage(Driver, Wait);
                profile.OpenChangePassword(Settings.BaseUrl);
                profile.SubmitChangePassword("Nhanvien@456", ScenarioData.Nv01Pass, ScenarioData.Nv01Pass);
            }
            finally
            {
                ScenarioBaseline.RestoreByEmail(ScenarioData.Nv01Email);
                SessionLogin.Invalidate(ScenarioData.Nv01Email);
            }
        }

        // ==================== UC03: ĐỔI MẬT KHẨU ====================
        [Test, Order(15), Property("TcId", "TC-UC03-P01"), Category("Phase1"), Category("UC03"), Category("Positive")]
        public void TC_UC03_P01_DoiMatKhau_ThanhCong()
        {
            try
            {
                var login = new LoginPage(Driver, Wait);
                login.Open(Settings.BaseUrl);
                var pos = login.LoginAsEmployee(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);

                var profile = new ProfilePage(Driver, Wait);
                profile.OpenChangePassword(Settings.BaseUrl);
                profile.SubmitChangePassword(ScenarioData.Nv01Pass, "Nhanvien@789", "Nhanvien@789");

                // Đăng xuất rồi đăng nhập bằng mật khẩu mới
                pos.Logout();
                login.LoginAsEmployee(ScenarioData.Nv01Email, "Nhanvien@789");
                Assert.That(Driver.Url, Does.Contain("/Bills/Create"));

                // Đổi lại về Nhanvien@123
                profile.OpenChangePassword(Settings.BaseUrl);
                profile.SubmitChangePassword("Nhanvien@789", ScenarioData.Nv01Pass, ScenarioData.Nv01Pass);
            }
            finally
            {
                ScenarioBaseline.RestoreByEmail(ScenarioData.Nv01Email);
                SessionLogin.Invalidate(ScenarioData.Nv01Email);
            }
        }

        [Test, Order(16), Property("TcId", "TC-UC03-N01"), Category("Phase1"), Category("UC03"), Category("Negative")]
        public void TC_UC03_N01_DoiMatKhau_MatKhauHienTaiSai()
        {
            var login = new LoginPage(Driver, Wait);
            login.Open(Settings.BaseUrl);
            login.LoginAsEmployee(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);

            var profile = new ProfilePage(Driver, Wait);
            profile.OpenChangePassword(Settings.BaseUrl);
            profile.SubmitChangePassword("Sai@1234", "Nhanvien@789", "Nhanvien@789");
            Assert.That(profile.GetErrorText(), Is.Not.Empty);
        }

        [Test, Order(17), Property("TcId", "TC-UC03-N02"), Category("Phase1"), Category("UC03"), Category("Negative")]
        public void TC_UC03_N02_DoiMatKhau_XacNhanKhongKhop()
        {
            var login = new LoginPage(Driver, Wait);
            login.Open(Settings.BaseUrl);
            login.LoginAsEmployee(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);

            var profile = new ProfilePage(Driver, Wait);
            profile.OpenChangePassword(Settings.BaseUrl);
            profile.SubmitChangePassword(ScenarioData.Nv01Pass, "Nhanvien@789", "Nhanvien@000");
            Assert.That(profile.GetErrorText(), Is.Not.Empty);
        }

        [Test, Order(18), Property("TcId", "TC-UC03-N03"), Category("Phase1"), Category("UC03"), Category("Negative")]
        public void TC_UC03_N03_DoiMatKhau_TrungMatKhauCu()
        {
            var login = new LoginPage(Driver, Wait);
            login.Open(Settings.BaseUrl);
            login.LoginAsEmployee(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);

            var profile = new ProfilePage(Driver, Wait);
            profile.OpenChangePassword(Settings.BaseUrl);
            profile.SubmitChangePassword(ScenarioData.Nv01Pass, ScenarioData.Nv01Pass, ScenarioData.Nv01Pass);
            Assert.That(profile.GetErrorText(), Is.Not.Empty);
        }

        [Test, Order(19), Property("TcId", "TC-UC03-N04"), Category("Phase1"), Category("UC03"), Category("Negative")]
        public void TC_UC03_N04_DoiMatKhau_KhongDatYeuCau()
        {
            var login = new LoginPage(Driver, Wait);
            login.Open(Settings.BaseUrl);
            login.LoginAsEmployee(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);

            var profile = new ProfilePage(Driver, Wait);
            profile.OpenChangePassword(Settings.BaseUrl);
            profile.SubmitChangePassword(ScenarioData.Nv01Pass, "abc", "abc");
            Assert.That(profile.GetErrorText(), Is.Not.Empty);
        }

        [Test, Order(20), Property("TcId", "TC-UC03-N05"), Category("Phase1"), Category("UC03"), Category("Negative")]
        public void TC_UC03_N05_DoiMatKhau_BoTrong()
        {
            var login = new LoginPage(Driver, Wait);
            login.Open(Settings.BaseUrl);
            login.LoginAsEmployee(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);

            var profile = new ProfilePage(Driver, Wait);
            profile.OpenChangePassword(Settings.BaseUrl);
            profile.SubmitChangePassword("", "", "");
            Assert.That(profile.GetErrorText(), Is.Not.Empty);
        }

        [Test, Order(21), Property("TcId", "TC-UC03-N06"), Category("Phase1"), Category("UC03"), Category("Negative")]
        public void TC_UC03_N06_ChuaDangNhapVaoDoiMatKhau()
        {
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Profile/ChangePassword");
            Wait.Until(d => d.Url.Contains("/Login/Login", StringComparison.OrdinalIgnoreCase));
            Assert.That(Driver.Url, Does.Contain("/Login/Login"));
        }

        // ==================== UC04: SỬA THÔNG TIN CÁ NHÂN ====================
        [Test, Order(22), Property("TcId", "TC-UC04-P01"), Category("Phase1"), Category("UC04"), Category("Positive")]
        public void TC_UC04_P01_SuaThongTinCaNhan_ThanhCong()
        {
            try
            {
                var login = new LoginPage(Driver, Wait);
                login.Open(Settings.BaseUrl);
                var pos = login.LoginAsEmployee(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);

                var profile = new ProfilePage(Driver, Wait);
                profile.OpenEditProfile(Settings.BaseUrl);
                profile.FillAndSaveProfile("Nguyễn Văn Nam", "0911111112", "nv01.moi@domixi.vn");

                profile.OpenEditProfile(Settings.BaseUrl);
                Assert.Multiple(() =>
                {
                    Assert.That(profile.GetFullNameValue(), Is.EqualTo("Nguyễn Văn Nam"));
                    Assert.That(profile.GetPhoneValue(), Is.EqualTo("0911111112"));
                    Assert.That(profile.GetEmailValue(), Is.EqualTo("nv01.moi@domixi.vn"));
                });

                // Khôi phục lại dữ liệu chuẩn
                profile.FillAndSaveProfile(ScenarioData.Nv01Name, ScenarioData.Nv01Phone, ScenarioData.Nv01Email);
                pos.Logout();
                login.LoginAsEmployee(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);
            }
            finally
            {
                ScenarioBaseline.RestoreByEmail(ScenarioData.Nv01Email);
                SessionLogin.Invalidate(ScenarioData.Nv01Email);
            }
        }

        [Test, Order(23), Property("TcId", "TC-UC04-P02"), Category("Phase1"), Category("UC04"), Category("Positive")]
        public void TC_UC04_P02_SuaThongTinCaNhan_NhanHuy()
        {
            var login = new LoginPage(Driver, Wait);
            login.Open(Settings.BaseUrl);
            login.LoginAsEmployee(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);

            var profile = new ProfilePage(Driver, Wait);
            profile.OpenEditProfile(Settings.BaseUrl);
            profile.FillAndCancelProfile("Tên Nháp Hủy", "0999888777", ScenarioData.Nv01Email);

            profile.OpenEditProfile(Settings.BaseUrl);
            Assert.That(profile.GetFullNameValue(), Is.EqualTo(ScenarioData.Nv01Name));
        }

        [Test, Order(24), Property("TcId", "TC-UC04-N01"), Category("Phase1"), Category("UC04"), Category("Negative")]
        public void TC_UC04_N01_SuaThongTin_BoTrongHoTen()
        {
            var login = new LoginPage(Driver, Wait);
            login.Open(Settings.BaseUrl);
            login.LoginAsEmployee(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);

            var profile = new ProfilePage(Driver, Wait);
            profile.OpenEditProfile(Settings.BaseUrl);
            profile.FillAndSaveProfile("", ScenarioData.Nv01Phone, ScenarioData.Nv01Email);
            Assert.That(profile.GetErrorText(), Is.Not.Empty);
        }

        [Test, Order(25), Property("TcId", "TC-UC04-N02"), Category("Phase1"), Category("UC04"), Category("Negative")]
        public void TC_UC04_N02_SuaThongTin_EmailSaiDinhDang()
        {
            var login = new LoginPage(Driver, Wait);
            login.Open(Settings.BaseUrl);
            login.LoginAsEmployee(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);

            var profile = new ProfilePage(Driver, Wait);
            profile.OpenEditProfile(Settings.BaseUrl);
            profile.FillAndSaveProfile(ScenarioData.Nv01Name, ScenarioData.Nv01Phone, "nv01@");
            Assert.That(profile.GetErrorText(), Is.Not.Empty);
        }

        [Test, Order(26), Property("TcId", "TC-UC04-N03"), Category("Phase1"), Category("UC04"), Category("Negative")]
        public void TC_UC04_N03_SuaThongTin_SdtSaiDinhDang()
        {
            var login = new LoginPage(Driver, Wait);
            login.Open(Settings.BaseUrl);
            login.LoginAsEmployee(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);

            var profile = new ProfilePage(Driver, Wait);
            profile.OpenEditProfile(Settings.BaseUrl);
            profile.FillAndSaveProfile(ScenarioData.Nv01Name, "abc123", ScenarioData.Nv01Email);
            Assert.That(profile.GetErrorText(), Is.Not.Empty);
        }

        [Test, Order(27), Property("TcId", "TC-UC04-N04"), Category("Phase1"), Category("UC04"), Category("Negative")]
        public void TC_UC04_N04_SuaThongTin_EmailTrung()
        {
            var login = new LoginPage(Driver, Wait);
            login.Open(Settings.BaseUrl);
            login.LoginAsEmployee(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);

            var profile = new ProfilePage(Driver, Wait);
            profile.OpenEditProfile(Settings.BaseUrl);
            profile.FillAndSaveProfile(ScenarioData.Nv01Name, ScenarioData.Nv01Phone, ScenarioData.ManagerEmail);
            Assert.That(profile.GetErrorText(), Is.Not.Empty);
        }

        [Test, Order(28), Property("TcId", "TC-UC04-N05"), Category("Phase1"), Category("UC04"), Category("Negative")]
        public void TC_UC04_N05_SuaThongTin_SdtTrung()
        {
            var login = new LoginPage(Driver, Wait);
            login.Open(Settings.BaseUrl);
            login.LoginAsEmployee(ScenarioData.Nv01Email, ScenarioData.Nv01Pass);

            var profile = new ProfilePage(Driver, Wait);
            profile.OpenEditProfile(Settings.BaseUrl);
            profile.FillAndSaveProfile(ScenarioData.Nv01Name, ScenarioData.ManagerPhone, ScenarioData.Nv01Email);
            Assert.That(profile.GetErrorText(), Is.Not.Empty);
        }
    }
}
