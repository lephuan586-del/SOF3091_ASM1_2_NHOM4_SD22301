using CoffeeShop.Tests.Base;
using CoffeeShop.Tests.Pages;
using NUnit.Framework;

namespace CoffeeShop.Tests.Tests
{
    [TestFixture]
    [Category("Smoke")]
    [Category("Legacy")]
    [Explicit("Legacy test - tách khỏi bộ 202 TC theo kịch bản")]
    public class SmokeTests : BaseTest
    {
        [Test]
        public void Smoke_TrangDangNhap_HienThiDayDu()
        {
            var loginPage = new LoginPage(Driver, Wait);
            loginPage.Open(Settings.BaseUrl);

            Assert.Multiple(() =>
            {
                Assert.That(loginPage.IsLoaded(), Is.True, "Form dang nhap phai hien thi");
                Assert.That(Driver.Title, Does.Contain("DoMixi Drink"));
            });
        }

        [Test]
        public void Smoke_QuanLy_MoCacManHinhChinh()
        {
            var loginPage = new LoginPage(Driver, Wait);
            loginPage.Open(Settings.BaseUrl);
            var dashboard = loginPage.LoginAsManager(Settings.ManagerEmail, Settings.ManagerPassword);

            Assert.That(dashboard.IsLoaded(), Is.True, "AdminDashboard phai tai thanh cong");

            var categoriesPage = new CategoriesPage(Driver, Wait);
            categoriesPage.Open(Settings.BaseUrl);
            Assert.That(categoriesPage.IsLoaded(), Is.True, "Trang Danh muc phai mo duoc");

            var drinksPage = new DrinksPage(Driver, Wait);
            drinksPage.Open(Settings.BaseUrl);
            Assert.That(drinksPage.IsLoaded(), Is.True, "Trang Do uong phai mo duoc");

            var usersPage = new UsersPage(Driver, Wait);
            usersPage.Open(Settings.BaseUrl);
            Assert.That(usersPage.IsLoaded(), Is.True, "Trang Nhan vien phai mo duoc");

            var promotionsPage = new PromotionsPage(Driver, Wait);
            promotionsPage.Open(Settings.BaseUrl);
            Assert.That(promotionsPage.IsLoaded(), Is.True, "Trang Khuyen mai phai mo duoc");

            var shiftsPage = new ShiftsPage(Driver, Wait);
            shiftsPage.Open(Settings.BaseUrl);
            Assert.That(shiftsPage.IsLoaded(), Is.True, "Trang Ca lam viec phai mo duoc");

            var reportsPage = new ReportsPage(Driver, Wait);
            reportsPage.OpenRevenueReport(Settings.BaseUrl);
            Assert.That(reportsPage.IsRevenueReportLoaded(), Is.True, "Trang Bao cao phai mo duoc");
        }

        [Test]
        public void Smoke_NhanVien_MoCacManHinhChinh()
        {
            var loginPage = new LoginPage(Driver, Wait);
            loginPage.Open(Settings.BaseUrl);
            var posPage = loginPage.LoginAsEmployee(Settings.StaffEmail, Settings.StaffPassword);

            Assert.That(posPage.IsLoaded(), Is.True, "Man hinh POS phai tai thanh cong");

            var myBillsPage = new MyBillsPage(Driver, Wait);
            myBillsPage.Open(Settings.BaseUrl);
            Assert.That(myBillsPage.IsLoaded(), Is.True, "Trang Hoa don cua toi phai mo duoc");

            var membersPage = new MembersPage(Driver, Wait);
            membersPage.OpenLookup(Settings.BaseUrl);
            Assert.That(membersPage.CurrentUrl, Does.Contain("/Members/Lookup"));

            var staffDashboard = new StaffDashboardPage(Driver, Wait);
            staffDashboard.Open(Settings.BaseUrl);
            Assert.That(staffDashboard.IsLoaded(), Is.True, "Trang Tong quan ca phai mo duoc");
        }
    }
}
