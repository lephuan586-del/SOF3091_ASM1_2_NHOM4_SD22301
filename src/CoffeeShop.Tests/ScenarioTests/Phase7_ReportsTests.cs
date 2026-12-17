using CoffeeShop.Tests.Base;
using CoffeeShop.Tests.Pages;
using CoffeeShop.Tests.Scenario;
using CoffeeShop.Tests.Utils;
using NUnit.Framework;
using OpenQA.Selenium;

namespace CoffeeShop.Tests.ScenarioTests
{
    [TestFixture, Order(7)]
    [Category("Phase7")]
    public class Phase7_ReportsTests : BaseTest
    {
        [OneTimeSetUp]
        public void FixtureSetup() => ScenarioBaseline.EnsureMemberHv1Usable();
        private ReportsPage OpenReportsAsManager()
        {
            SessionLogin.AsManager(Driver, Wait, Settings, ScenarioData.ManagerEmail, ScenarioData.ManagerPassword);
            return new ReportsPage(Driver, Wait);
        }

        // ==================== UC13: BÁO CÁO THỐNG KÊ ====================
        [Test, Order(183), Property("TcId", "TC-UC13-P01"), Category("Phase7"), Category("UC13"), Category("Positive")]
        public void TC_UC13_P01_BaoCaoDoanhThuChuaHomNay()
        {
            ScenarioContext.RequireNotFailed("TC-UC12-P04", "B3 chưa hủy ở UC12");
            var reports = OpenReportsAsManager();
            reports.OpenRevenueReport(Settings.BaseUrl);
            var today = DateTime.Today.ToString("yyyy-MM-dd");
            reports.FilterByDateRange(DateTime.Today.AddDays(-1).ToString("yyyy-MM-dd"), today);

            var body = Driver.FindElement(By.TagName("body")).Text;
            var sqlRevenue = DbHelper.GetPaidRevenueToday();
            var sqlBills = DbHelper.GetPaidBillCountToday();
            Assert.Multiple(() =>
            {
                Assert.That(sqlRevenue, Is.EqualTo(259400), "SQL doanh thu phải đúng 259.400đ");
                Assert.That(sqlBills, Is.EqualTo(5), "SQL số hóa đơn PAID phải là 5 (B1,B2,B4,B5,B6)");
                Assert.That(body, Does.Contain("259.400").Or.Contain("259,400"));
            });
        }

        [Test, Order(184), Property("TcId", "TC-UC13-P02"), Category("Phase7"), Category("UC13"), Category("Positive")]
        public void TC_UC13_P02_BaoCaoTuNgayBangDenNgay()
        {
            var reports = OpenReportsAsManager();
            reports.OpenRevenueReport(Settings.BaseUrl);
            var today = DateTime.Today.ToString("yyyy-MM-dd");
            reports.FilterByDateRange(today, today);
            var body = Driver.FindElement(By.TagName("body")).Text;
            Assert.That(body, Does.Contain("259.400").Or.Contain("259,400"));
        }

        [Test, Order(185), Property("TcId", "TC-UC13-P03"), Category("Phase7"), Category("UC13"), Category("Positive")]
        public void TC_UC13_P03_XuatBaoCaoNeuCo()
        {
            var reports = OpenReportsAsManager();
            reports.OpenRevenueReport(Settings.BaseUrl);
            var exportBtns = Driver.FindElements(By.CssSelector("a[href*='Export'], button[id*='export'], a.btn-success"));
            if (exportBtns.Count == 0)
            {
                Assert.Fail("Ứng dụng chưa có chức năng xuất tệp báo cáo (Export) tại /Reports/Index");
            }
            exportBtns[0].Click();
            Assert.Pass("Đã kích hoạt xuất báo cáo");
        }

        [Test, Order(186), Property("TcId", "TC-UC13-N01"), Category("Phase7"), Category("UC13"), Category("Negative")]
        public void TC_UC13_N01_BaoCaoTuNgayLonHonDenNgay()
        {
            var reports = OpenReportsAsManager();
            reports.OpenRevenueReport(Settings.BaseUrl);
            reports.FilterByDateRange(DateTime.Today.AddDays(5).ToString("yyyy-MM-dd"), DateTime.Today.ToString("yyyy-MM-dd"));
            var body = Driver.FindElement(By.TagName("body")).Text;
            Assert.That(body, Does.Contain("lỗi").IgnoreCase.Or.Contain("không hợp lệ").IgnoreCase.Or.Contain("Không có").IgnoreCase);
        }

        [Test, Order(187), Property("TcId", "TC-UC13-N02"), Category("Phase7"), Category("UC13"), Category("Negative")]
        public void TC_UC13_N02_BaoCaoKhoangKhongCoHoaDon()
        {
            var reports = OpenReportsAsManager();
            reports.OpenRevenueReport(Settings.BaseUrl);
            var oldDate = DateTime.Today.AddYears(-2).ToString("yyyy-MM-dd");
            reports.FilterByDateRange(oldDate, oldDate);
            var body = Driver.FindElement(By.TagName("body")).Text;
            Assert.That(body, Does.Contain("0 ₫").Or.Contain("Không có dữ liệu").IgnoreCase);
        }

        [Test, Order(188), Property("TcId", "TC-UC13-N03"), Category("Phase7"), Category("UC13"), Category("Negative")]
        public void TC_UC13_N03_BaoCaoDeTrongKhoangThoiGian()
        {
            var reports = OpenReportsAsManager();
            reports.OpenRevenueReport(Settings.BaseUrl);
            reports.FilterByDateRange("", "");
            Assert.That(reports.IsRevenueReportLoaded(), Is.True, "Hệ thống phải dùng mặc định rõ ràng hoặc yêu cầu chọn khoảng thời gian");
        }

        // ==================== UC20: BÁO CÁO HỘI VIÊN ====================
        [Test, Order(189), Property("TcId", "TC-UC20-P01"), Category("Phase7"), Category("UC20"), Category("Positive")]
        public void TC_UC20_P01_BaoCaoHoiVienKhoangHomNay()
        {
            var reports = OpenReportsAsManager();
            reports.OpenMemberReport(Settings.BaseUrl);
            var today = DateTime.Today.ToString("yyyy-MM-dd");
            reports.FilterByDateRange(today, today);
            var body = Driver.FindElement(By.TagName("body")).Text;
            Assert.Multiple(() =>
            {
                Assert.That(body, Does.Contain("150.700").Or.Contain("150,700"));
                Assert.That(body, Does.Contain("108.700").Or.Contain("108,700"));
            });
        }

        [Test, Order(190), Property("TcId", "TC-UC20-P02"), Category("Phase7"), Category("UC20"), Category("Positive")]
        public void TC_UC20_P02_BaoCaoDiemVaHoiVienChiTieuNhieuNhat()
        {
            var reports = OpenReportsAsManager();
            reports.OpenMemberReport(Settings.BaseUrl);
            var today = DateTime.Today.ToString("yyyy-MM-dd");
            reports.FilterByDateRange(today, today);
            var body = Driver.FindElement(By.TagName("body")).Text;
            Assert.Multiple(() =>
            {
                Assert.That(body, Does.Contain(ScenarioData.Hv1Name));
                Assert.That(body, Does.Contain("96.700").Or.Contain("96,700"));
            });
        }

        [Test, Order(191), Property("TcId", "TC-UC20-N01"), Category("Phase7"), Category("UC20"), Category("Negative")]
        public void TC_UC20_N01_BaoCaoHoiVienTuNgayLonHonDenNgay()
        {
            var reports = OpenReportsAsManager();
            reports.OpenMemberReport(Settings.BaseUrl);
            reports.FilterByDateRange(DateTime.Today.AddDays(5).ToString("yyyy-MM-dd"), DateTime.Today.ToString("yyyy-MM-dd"));
            var body = Driver.FindElement(By.TagName("body")).Text;
            Assert.That(body, Does.Contain("lỗi").IgnoreCase.Or.Contain("không hợp lệ").IgnoreCase.Or.Contain("Không có").IgnoreCase);
        }

        [Test, Order(192), Property("TcId", "TC-UC20-N02"), Category("Phase7"), Category("UC20"), Category("Negative")]
        public void TC_UC20_N02_BaoCaoHoiVienKhongCoDuLieu()
        {
            var reports = OpenReportsAsManager();
            reports.OpenMemberReport(Settings.BaseUrl);
            var oldDate = DateTime.Today.AddYears(-2).ToString("yyyy-MM-dd");
            reports.FilterByDateRange(oldDate, oldDate);
            var body = Driver.FindElement(By.TagName("body")).Text;
            Assert.That(body, Does.Contain("0").Or.Contain("Không có dữ liệu").IgnoreCase);
        }
    }
}
