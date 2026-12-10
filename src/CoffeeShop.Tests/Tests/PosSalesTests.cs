using CoffeeShop.Tests.Base;
using CoffeeShop.Tests.Pages;
using NUnit.Framework;

namespace CoffeeShop.Tests.Tests
{
    [TestFixture]
    [Category("POS")]
    [Category("Legacy")]
    [Explicit("Legacy test - tách khỏi bộ 202 TC theo kịch bản")]
    public class PosSalesTests : BaseTest
    {
        [Test]
        public void BanHang_LocTheoDanhMuc_HienThiDungNhomDoUong()
        {
            var loginPage = new LoginPage(Driver, Wait);
            loginPage.Open(Settings.BaseUrl);
            var posPage = loginPage.LoginAsEmployee(Settings.StaffEmail, Settings.StaffPassword);

            var allCount = posPage.GetDisplayedDrinkCount();
            posPage.FilterByCategoryName("Cà phê");
            var filteredCount = posPage.GetDisplayedDrinkCount();

            Assert.Multiple(() =>
            {
                Assert.That(allCount, Is.GreaterThan(0));
                Assert.That(filteredCount, Is.GreaterThan(0));
                Assert.That(filteredCount, Is.LessThanOrEqualTo(allCount));
            });
        }

        [Test]
        public void BanHang_TuyChonDuongDaVaSoLuong_CapNhatGioVaTongTien()
        {
            var loginPage = new LoginPage(Driver, Wait);
            loginPage.Open(Settings.BaseUrl);
            var posPage = loginPage.LoginAsEmployee(Settings.StaffEmail, Settings.StaffPassword);

            posPage.OpenOptionsForFirstDrink();
            posPage.SelectSugarAndIceAndConfirm(50, "LESS", "Ít ngọt", extraQty: 1);
            posPage.WaitForTotalNonZero();

            Assert.Multiple(() =>
            {
                Assert.That(posPage.GetCartLineCount(), Is.EqualTo(1));
                Assert.That(posPage.GetFirstLineOptionsText(), Does.Contain("50% đường"));
                Assert.That(posPage.GetFirstLineOptionsText(), Does.Contain("Ít đá"));
                Assert.That(posPage.GetTotalText(), Is.Not.EqualTo("0 ₫"));
            });
        }

        [Test]
        public void BanHang_GanHoiVien_HienThiTenHoiVienTrenPhieu()
        {
            // Tạo hội viên mới để test gắn vào phiếu độc lập
            var unique = DateTime.Now.ToString("HHmmssfff");
            var phone = $"08{unique[..8]}";
            var memberName = $"Khach POS {unique}";

            var loginPage = new LoginPage(Driver, Wait);
            loginPage.Open(Settings.BaseUrl);
            loginPage.LoginAsEmployee(Settings.StaffEmail, Settings.StaffPassword);

            var membersPage = new MembersPage(Driver, Wait);
            membersPage.OpenRegister(Settings.BaseUrl);
            membersPage.FillRegisterForm(memberName, phone, $"pos_{unique}@domixi.com", consent: true);
            Assert.That(membersPage.IsMemberFound(), Is.True);

            var posPage = new PosPage(Driver, Wait);
            posPage.Open(Settings.BaseUrl);
            posPage.AttachMember(phone);

            Assert.That(posPage.GetMemberResultText(), Does.Contain(memberName));
        }

        [Test]
        public void BanHang_LuuPhieuChoThanhToan_XuatHienTrongMyBills()
        {
            var loginPage = new LoginPage(Driver, Wait);
            loginPage.Open(Settings.BaseUrl);
            var posPage = loginPage.LoginAsEmployee(Settings.StaffEmail, Settings.StaffPassword);

            posPage.AddFirstDrinkDefault();
            posPage.WaitForTotalNonZero();
            var toastMsg = posPage.SavePendingBillAndGetToast();

            Assert.That(toastMsg, Does.Contain("Đã lưu phiếu"));

            var myBills = new MyBillsPage(Driver, Wait);
            myBills.Open(Settings.BaseUrl);
            myBills.FilterByStatus("PENDING");

            Assert.That(myBills.GetRowCount(), Is.GreaterThan(0), "Phieu vua luu phai xuat hien trong danh sach PENDING");
        }

        [Test]
        public void BanHang_ThanhToanTienMatNgay_HienThiManHinhThanhCong()
        {
            var loginPage = new LoginPage(Driver, Wait);
            loginPage.Open(Settings.BaseUrl);
            var posPage = loginPage.LoginAsEmployee(Settings.StaffEmail, Settings.StaffPassword);

            posPage.AddFirstDrinkDefault();
            posPage.WaitForTotalNonZero();
            posPage.OpenPayModal();
            posPage.PayWithExactCash();

            Assert.That(posPage.WaitForPaymentSuccess(), Is.True,
                "Sau khi xac nhan thanh toan tien mat, man hinh ket qua 'Thanh toán thành công' phai hien thi");
        }
    }
}
