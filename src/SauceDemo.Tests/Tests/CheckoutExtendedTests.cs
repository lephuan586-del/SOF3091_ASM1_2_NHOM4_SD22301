using NUnit.Framework;
using SauceDemo.Tests.Base;
using SauceDemo.Tests.Pages;

namespace SauceDemo.Tests.Tests
{
    [TestFixture]
    public class CheckoutExtendedTests : BaseTest
    {
        [TestCase("", "User", "70000", "Error: First Name is required")]
        [TestCase("Test", "", "70000", "Error: Last Name is required")]
        [TestCase("Test", "User", "", "Error: Postal Code is required")]
        public void Test_Checkout_ThieuThongTin_HienThiThongBaoLoiChinhXac(
            string firstName, string lastName, string postalCode, string expectedError)
        {
            var loginPage = new LoginPage(Driver, Wait);
            loginPage.Open(Settings.BaseUrl);

            var inventoryPage = loginPage.Login("standard_user", "secret_sauce");
            inventoryPage.AddBackpackToCart();

            var cartPage = inventoryPage.OpenCart();
            var checkoutPage = cartPage.GoToCheckout();

            checkoutPage.FillInformation(firstName, lastName, postalCode);
            Assert.Multiple(() =>
            {
                Assert.That(checkoutPage.IsErrorMessageDisplayed(), Is.True);
                Assert.That(checkoutPage.GetErrorMessage(), Is.EqualTo(expectedError));
            });
        }

        [Test]
        public void Test_Checkout_KiemTraTongTienVaThue_HoanTatDonHang()
        {
            var loginPage = new LoginPage(Driver, Wait);
            loginPage.Open(Settings.BaseUrl);

            var inventoryPage = loginPage.Login("standard_user", "secret_sauce");
            inventoryPage.AddBackpackToCart();

            var cartPage = inventoryPage.OpenCart();
            var checkoutPage = cartPage.GoToCheckout();
            checkoutPage.FillInformation("Test", "User", "70000");

            Assert.Multiple(() =>
            {
                Assert.That(checkoutPage.GetItemTotalText(), Is.EqualTo("Item total: $29.99"));
                Assert.That(checkoutPage.GetTaxText(), Is.EqualTo("Tax: $2.40"));
                Assert.That(checkoutPage.GetTotalText(), Is.EqualTo("Total: $32.39"));
            });

            checkoutPage.ClickFinish();
            Assert.Multiple(() =>
            {
                Assert.That(checkoutPage.IsOrderComplete(), Is.True);
                Assert.That(checkoutPage.GetCompleteHeaderText(), Is.EqualTo("Thank you for your order!"));
            });

            var backToInventory = checkoutPage.ClickBackHome();
            Assert.That(backToInventory.IsLoaded(), Is.True);
        }
    }
}
