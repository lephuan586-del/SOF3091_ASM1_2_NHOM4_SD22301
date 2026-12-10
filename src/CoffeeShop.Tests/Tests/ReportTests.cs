using CoffeeShop.Tests.Base;
using CoffeeShop.Tests.Pages;
using NUnit.Framework;

namespace CoffeeShop.Tests.Tests
{
    [TestFixture]
    [Category("Reports")]
    [Category("Legacy")]
    [Explicit("Legacy test - tách khỏi bộ 202 TC theo kịch bản")]
    public class ReportTests : BaseTest
    {
        [Test]
        public void BaoCao_DoanhThu_MoVaLocTheoKhoangThoiGian()
        {
            var loginPage = new LoginPage(Driver, Wait);
            loginPage.Open(Settings.BaseUrl);
            loginPage.LoginAsManager(Settings.ManagerEmail, Settings.ManagerPassword);

            var reportsPage = new ReportsPage(Driver, Wait);
            reportsPage.OpenRevenueReport(Settings.BaseUrl);
            Assert.That(reportsPage.IsRevenueReportLoaded(), Is.True);

            var to = DateTime.Today.ToString("yyyy-MM-dd");
            var from = DateTime.Today.AddDays(-30).ToString("yyyy-MM-dd");
            reportsPage.FilterByDateRange(from, to);

            Assert.Multiple(() =>
            {
                Assert.That(reportsPage.IsRevenueReportLoaded(), Is.True);
                Assert.That(reportsPage.GetKpiCount(), Is.EqualTo(4));
            });
        }

        [Test]
        public void BaoCao_HoiVien_MoThanhCong()
        {
            var loginPage = new LoginPage(Driver, Wait);
            loginPage.Open(Settings.BaseUrl);
            loginPage.LoginAsManager(Settings.ManagerEmail, Settings.ManagerPassword);

            var reportsPage = new ReportsPage(Driver, Wait);
            reportsPage.OpenMemberReport(Settings.BaseUrl);

            Assert.That(reportsPage.IsMemberReportLoaded(), Is.True);
        }
    }
}
