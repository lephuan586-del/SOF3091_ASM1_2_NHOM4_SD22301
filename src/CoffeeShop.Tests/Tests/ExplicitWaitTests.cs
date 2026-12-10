using CoffeeShop.Tests.Base;
using CoffeeShop.Tests.Pages;
using NUnit.Framework;

namespace CoffeeShop.Tests.Tests
{
    [TestFixture]
    [Category("ExplicitWait")]
    [Category("Legacy")]
    [Explicit("Legacy test - tách khỏi bộ 202 TC theo kịch bản")]
    public class ExplicitWaitTests : BaseTest
    {
        [Test]
        public void ExplicitWait_TimNhanhDoUongKhongDau_ChoKetQuaHienThi()
        {
            var loginPage = new LoginPage(Driver, Wait);
            loginPage.Open(Settings.BaseUrl);
            var posPage = loginPage.LoginAsEmployee(Settings.StaffEmail, Settings.StaffPassword);

            posPage.SearchDrink("ca phe");
            var names = posPage.GetDisplayedDrinkNames();

            Assert.Multiple(() =>
            {
                Assert.That(names.Count, Is.GreaterThan(0), "Phai tim thay it nhat 1 mon ca phe");
                Assert.That(names.Any(n => n.Contains("Cà phê", StringComparison.OrdinalIgnoreCase)), Is.True);
            });
        }

        [Test]
        public void ExplicitWait_MoModalThanhToan_ChoNutXacNhanKhaDung()
        {
            var loginPage = new LoginPage(Driver, Wait);
            loginPage.Open(Settings.BaseUrl);
            var posPage = loginPage.LoginAsEmployee(Settings.StaffEmail, Settings.StaffPassword);

            posPage.AddFirstDrinkDefault();
            posPage.WaitForTotalNonZero();
            posPage.OpenPayModal();

            Assert.That(posPage.IsPayModalVisible(), Is.True, "Modal thanh toan phai hien thi bang Explicit Wait");
        }
    }
}
