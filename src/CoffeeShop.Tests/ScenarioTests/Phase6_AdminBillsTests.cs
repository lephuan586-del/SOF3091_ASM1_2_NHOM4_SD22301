using CoffeeShop.Tests.Base;
using CoffeeShop.Tests.Pages;
using CoffeeShop.Tests.Scenario;
using CoffeeShop.Tests.Utils;
using NUnit.Framework;
using OpenQA.Selenium;

namespace CoffeeShop.Tests.ScenarioTests
{
    [TestFixture, Order(6)]
    [Category("Phase6")]
    public class Phase6_AdminBillsTests : BaseTest
    {
        [OneTimeSetUp]
        public void FixtureSetup() => ScenarioBaseline.EnsureMemberHv1Usable();
        private AdminBillsPage OpenAdminBills()
        {
            SessionLogin.AsManager(Driver, Wait, Settings, ScenarioData.ManagerEmail, ScenarioData.ManagerPassword);
            var page = new AdminBillsPage(Driver, Wait);
            page.Open(Settings.BaseUrl);
            return page;
        }

        [Test, Order(176), Property("TcId", "TC-UC12-P01"), Category("Phase6"), Category("UC12"), Category("Positive")]
        public void TC_UC12_P01_MoQuanLyHoaDon()
        {
            var page = OpenAdminBills();
            var txt = page.GetTableText();
            Assert.Multiple(() =>
            {
                Assert.That(txt, Does.Contain(ScenarioContext.BillB1!));
                Assert.That(txt, Does.Contain(ScenarioContext.BillB6!));
                Assert.That(txt, Does.Contain(ScenarioContext.BillP1!));
            });
        }

        [Test, Order(177), Property("TcId", "TC-UC12-P02"), Category("Phase6"), Category("UC12"), Category("Positive")]
        public void TC_UC12_P02_LocTheoNgayNhanVienTongTien()
        {
            var page = OpenAdminBills();
            page.Filter(userName: ScenarioData.Nv02Name);
            Assert.That(page.GetTableText(), Does.Contain(ScenarioContext.BillB6!));
        }

        [Test, Order(178), Property("TcId", "TC-UC12-P03"), Category("Phase6"), Category("UC12"), Category("Positive")]
        public void TC_UC12_P03_MoChiTietB3()
        {
            ScenarioContext.Require(!string.IsNullOrEmpty(ScenarioContext.BillB3), "Chưa có B3");
            var page = OpenAdminBills();
            page.OpenBillDetailsByCode(ScenarioContext.BillB3!);
            var body = Driver.FindElement(By.TagName("body")).Text;
            Assert.Multiple(() =>
            {
                Assert.That(body, Does.Contain(ScenarioContext.BillB3!));
                Assert.That(body, Does.Contain("Dùng 20"));
                Assert.That(body, Does.Contain("tích 6"));
            });
        }

        [Test, Order(179), Property("TcId", "TC-UC12-P04"), Category("Phase6"), Category("UC12"), Category("Positive")]
        public void TC_UC12_P04_HuyB3HoanVaThuHoiDiem()
        {
            ScenarioContext.Require(!string.IsNullOrEmpty(ScenarioContext.BillB3), "Chưa có B3");
            var page = OpenAdminBills();
            page.OpenBillDetailsByCode(ScenarioContext.BillB3!);
            page.CancelBill("Khách trả hàng");

            var status = DbHelper.ExecuteScalar("SELECT status FROM bills WHERE code = @c", ("@c", ScenarioContext.BillB3!))?.ToString();
            var points = DbHelper.GetMemberPoints(ScenarioData.Hv1Phone);
            ScenarioContext.Hv1ExpectedPoints = 47;
            Assert.Multiple(() =>
            {
                Assert.That(status, Is.EqualTo("CANCELLED"));
                Assert.That(points, Is.EqualTo(47), "HV1 phải từ 33 + 20 - 6 = 47 điểm");
            });
        }

        [Test, Order(180), Property("TcId", "TC-UC12-N01"), Category("Phase6"), Category("UC12"), Category("Negative")]
        public void TC_UC12_N01_HuyB2KhongNhapLyDo()
        {
            ScenarioContext.Require(!string.IsNullOrEmpty(ScenarioContext.BillB2), "Chưa có B2");
            var page = OpenAdminBills();
            page.OpenBillDetailsByCode(ScenarioContext.BillB2!);
            Driver.FindElement(By.CssSelector("form[action*='/AdminBills/Cancel/'] button.btn-danger")).Click();
            var status = DbHelper.ExecuteScalar("SELECT status FROM bills WHERE code = @c", ("@c", ScenarioContext.BillB2!))?.ToString();
            Assert.That(status, Is.EqualTo("PAID"), "Không được hủy B2 khi không nhập lý do");
        }

        [Test, Order(181), Property("TcId", "TC-UC12-N02"), Category("Phase6"), Category("UC12"), Category("Negative")]
        public void TC_UC12_N02_HuyLaiB3DaHuy()
        {
            ScenarioContext.RequireNotFailed("TC-UC12-P04", "B3 chưa bị hủy");
            var page = OpenAdminBills();
            page.OpenBillDetailsByCode(ScenarioContext.BillB3!);
            Assert.That(page.HasCancelForm(), Is.False, "Hóa đơn đã hủy không được hiện form hủy/điều chỉnh");
        }

        [Test, Order(182), Property("TcId", "TC-UC12-N03"), Category("Phase6"), Category("UC12"), Category("Negative")]
        public void TC_UC12_N03_LocKhongCoKetQua()
        {
            var page = OpenAdminBills();
            page.Filter(code: "KHONGTONTAI999");
            Assert.That(page.GetRowCount(), Is.EqualTo(0));
        }
    }
}
