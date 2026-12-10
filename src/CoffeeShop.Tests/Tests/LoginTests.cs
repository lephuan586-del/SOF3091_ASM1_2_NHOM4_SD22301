using CoffeeShop.Tests.Base;
using CoffeeShop.Tests.Pages;
using CoffeeShop.Tests.TestData;
using NUnit.Framework;

namespace CoffeeShop.Tests.Tests
{
    [TestFixture]
    [Category("Auth")]
    [Category("Legacy")]
    [Explicit("Legacy test - tách khỏi bộ 202 TC theo kịch bản")]
    public class LoginTests : BaseTest
    {
        public static IEnumerable<TestCaseData> GetLoginTestData()
        {
            foreach (var tc in JsonDataLoader.Load<LoginTestCase>("login-data.json"))
            {
                yield return new TestCaseData(tc).SetName($"CaKiemThu_{tc.Name}");
            }
        }

        [Test, TestCaseSource(nameof(GetLoginTestData))]
        public void DangNhap_DataDriven_KiemTraKetQuaVaPhanQuyen(LoginTestCase testCase)
        {
            var loginPage = new LoginPage(Driver, Wait);
            loginPage.Open(Settings.BaseUrl);

            if (testCase.ExpectedOutcome == "success_manager")
            {
                var adminDashboard = loginPage.LoginAsManager(testCase.Email, testCase.Password);
                Assert.Multiple(() =>
                {
                    Assert.That(adminDashboard.IsLoaded(), Is.True, "Quan ly phai duoc chuyen den AdminDashboard");
                    Assert.That(adminDashboard.CurrentUrl, Does.Contain("/Home/AdminDashboard"));
                });
            }
            else if (testCase.ExpectedOutcome == "success_employee")
            {
                var posPage = loginPage.LoginAsEmployee(testCase.Email, testCase.Password);
                Assert.Multiple(() =>
                {
                    Assert.That(posPage.IsLoaded(), Is.True, "Nhan vien phai duoc chuyen den man hinh POS");
                    Assert.That(posPage.CurrentUrl, Does.Contain("/Bills/Create"));
                });
            }
            else
            {
                loginPage.SubmitLogin(testCase.Email, testCase.Password);
                var actualMessage = loginPage.GetAnyErrorMessage();
                Assert.That(actualMessage, Does.Contain(testCase.ExpectedMessage), "Thong bao loi phai khop voi quy dinh he thong");
            }
        }

        [Test]
        public void DangNhap_TaiKhoanBiKhoa_HienThiThongBaoBiKhoa()
        {
            // Tạo tài khoản tạm rồi khóa để kiểm thử đăng nhập tài khoản bị khóa
            var unique = DateTime.Now.ToString("HHmmssfff");
            var email = $"locked_{unique}@domixi.com";
            var phone = $"09{unique[..8]}";

            var loginPage = new LoginPage(Driver, Wait);
            loginPage.Open(Settings.BaseUrl);
            var admin = loginPage.LoginAsManager(Settings.ManagerEmail, Settings.ManagerPassword);

            var usersPage = new UsersPage(Driver, Wait);
            usersPage.Open(Settings.BaseUrl);
            usersPage.ClickCreate();
            usersPage.CreateUser($"Nhan Vien Khoa {unique}", phone, email, "Test@123", isManager: false, active: false);
            Assert.That(usersPage.ContainsUser(email), Is.True);

            loginPage = admin.Logout();
            loginPage.SubmitLogin(email, "Test@123");

            Assert.That(loginPage.GetSummaryError(), Does.Contain("Tài khoản đã bị khóa"));
        }

        [Test]
        public void PhanQuyen_NhanVienTruyCapTrangQuanLy_BiChanAccessDenied()
        {
            var loginPage = new LoginPage(Driver, Wait);
            loginPage.Open(Settings.BaseUrl);
            loginPage.LoginAsEmployee(Settings.StaffEmail, Settings.StaffPassword);

            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Users/Index");
            Assert.That(Driver.Url, Does.Contain("/Home/AccessDenied"));

            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Reports/Index");
            Assert.That(Driver.Url, Does.Contain("/Home/AccessDenied"));
        }

        [Test]
        public void PhanQuyen_ChuaDangNhapVaoTrangBaoVe_ChuyenVeLogin()
        {
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Home/AdminDashboard");
            Assert.That(Driver.Url, Does.Contain("/Login/Login"));

            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Bills/Create");
            Assert.That(Driver.Url, Does.Contain("/Login/Login"));
        }

        [Test]
        public void DangXuat_QuanLy_ChuyenVeTrangLogin()
        {
            var loginPage = new LoginPage(Driver, Wait);
            loginPage.Open(Settings.BaseUrl);
            var admin = loginPage.LoginAsManager(Settings.ManagerEmail, Settings.ManagerPassword);

            var afterLogout = admin.Logout();
            Assert.That(afterLogout.IsLoaded(), Is.True);
        }
    }
}
