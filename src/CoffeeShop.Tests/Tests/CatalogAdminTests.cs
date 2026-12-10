using CoffeeShop.Tests.Base;
using CoffeeShop.Tests.Pages;
using CoffeeShop.Tests.TestData;
using NUnit.Framework;

namespace CoffeeShop.Tests.Tests
{
    [TestFixture]
    [Category("Admin")]
    [Category("Legacy")]
    [Explicit("Legacy test - tách khỏi bộ 202 TC theo kịch bản")]
    public class CatalogAdminTests : BaseTest
    {
        public static IEnumerable<TestCaseData> GetCategoryTestData()
        {
            foreach (var tc in JsonDataLoader.Load<CategoryTestCase>("category-data.json"))
            {
                yield return new TestCaseData(tc).SetName($"CaKiemThu_{tc.Name}");
            }
        }

        public static IEnumerable<TestCaseData> GetDrinkTestData()
        {
            foreach (var tc in JsonDataLoader.Load<DrinkTestCase>("drink-data.json"))
            {
                yield return new TestCaseData(tc).SetName($"CaKiemThu_{tc.Name}");
            }
        }

        [Test, TestCaseSource(nameof(GetCategoryTestData))]
        public void DanhMuc_ThemMoi_DataDriven(CategoryTestCase testCase)
        {
            var loginPage = new LoginPage(Driver, Wait);
            loginPage.Open(Settings.BaseUrl);
            loginPage.LoginAsManager(Settings.ManagerEmail, Settings.ManagerPassword);

            var categoriesPage = new CategoriesPage(Driver, Wait);
            categoriesPage.Open(Settings.BaseUrl);
            categoriesPage.ClickCreate();

            if (testCase.ExpectedOutcome == "success")
            {
                var uniqueName = $"{testCase.CategoryName} {DateTime.Now:HHmmssfff}";
                categoriesPage.FillAndSubmitForm(uniqueName, testCase.Description);
                categoriesPage.Search(uniqueName);
                Assert.That(categoriesPage.ContainsCategory(uniqueName), Is.True);

                // Dọn dữ liệu
                categoriesPage.DeleteCategory(uniqueName);
            }
            else
            {
                categoriesPage.FillAndSubmitForm(testCase.CategoryName, testCase.Description);
                Assert.That(categoriesPage.GetNameValidationError(), Does.Contain(testCase.ExpectedMessage));
            }
        }

        [Test]
        public void DanhMuc_SuaVaXoa_ThanhCong()
        {
            var unique = DateTime.Now.ToString("HHmmssfff");
            var name = $"DM Auto {unique}";
            var updatedName = $"DM Sua {unique}";

            var loginPage = new LoginPage(Driver, Wait);
            loginPage.Open(Settings.BaseUrl);
            loginPage.LoginAsManager(Settings.ManagerEmail, Settings.ManagerPassword);

            var categoriesPage = new CategoriesPage(Driver, Wait);
            categoriesPage.Open(Settings.BaseUrl);
            categoriesPage.ClickCreate();
            categoriesPage.FillAndSubmitForm(name, "Mô tả ban đầu");

            categoriesPage.Search(name);
            Assert.That(categoriesPage.ContainsCategory(name), Is.True);

            categoriesPage.EditCategory(name, updatedName, "Mô tả đã sửa");
            categoriesPage.Search(updatedName);
            Assert.That(categoriesPage.ContainsCategory(updatedName), Is.True);

            categoriesPage.DeleteCategory(updatedName);
            categoriesPage.Search(updatedName);
            Assert.That(categoriesPage.ContainsCategory(updatedName), Is.False);
        }

        [Test, TestCaseSource(nameof(GetDrinkTestData))]
        public void DoUong_ThemMoi_DataDriven(DrinkTestCase testCase)
        {
            var loginPage = new LoginPage(Driver, Wait);
            loginPage.Open(Settings.BaseUrl);
            loginPage.LoginAsManager(Settings.ManagerEmail, Settings.ManagerPassword);

            var drinksPage = new DrinksPage(Driver, Wait);
            drinksPage.Open(Settings.BaseUrl);
            drinksPage.ClickCreate();

            if (testCase.ExpectedOutcome == "success")
            {
                var uniqueName = $"{testCase.DrinkName} {DateTime.Now:HHmmssfff}";
                drinksPage.FillAndSubmitForm(uniqueName, testCase.Price, testCase.Description);
                drinksPage.SearchByName(uniqueName);
                Assert.That(drinksPage.ContainsDrink(uniqueName), Is.True);

                // Dọn dữ liệu
                drinksPage.DeleteDrink(uniqueName);
            }
            else
            {
                drinksPage.FillAndSubmitForm(testCase.DrinkName, testCase.Price, testCase.Description);
                Assert.That(drinksPage.GetValidationError(), Does.Contain(testCase.ExpectedMessage));
            }
        }

        [Test]
        public void NhanVien_ThemMoiVaKhoaMoTaiKhoan_ThanhCong()
        {
            var unique = DateTime.Now.ToString("HHmmssfff");
            var email = $"nv_{unique}@domixi.com";
            var phone = $"07{unique[..8]}";

            var loginPage = new LoginPage(Driver, Wait);
            loginPage.Open(Settings.BaseUrl);
            loginPage.LoginAsManager(Settings.ManagerEmail, Settings.ManagerPassword);

            var usersPage = new UsersPage(Driver, Wait);
            usersPage.Open(Settings.BaseUrl);
            usersPage.ClickCreate();
            usersPage.CreateUser($"NV Test {unique}", phone, email, "Test@123", isManager: false, active: true);

            Assert.Multiple(() =>
            {
                Assert.That(usersPage.ContainsUser(email), Is.True);
                Assert.That(usersPage.GetUserStatus(email), Is.EqualTo("Hoạt động"));
            });

            usersPage.ToggleActive(email);
            Assert.That(usersPage.GetUserStatus(email), Is.EqualTo("Bị khóa"));
        }

        [Test]
        public void KhuyenMai_ThemVaXoa_ThanhCong()
        {
            var unique = DateTime.Now.ToString("HHmmssfff");
            var code = $"KM{unique[..6]}";

            var loginPage = new LoginPage(Driver, Wait);
            loginPage.Open(Settings.BaseUrl);
            loginPage.LoginAsManager(Settings.ManagerEmail, Settings.ManagerPassword);

            var promosPage = new PromotionsPage(Driver, Wait);
            promosPage.Open(Settings.BaseUrl);
            promosPage.ClickCreate();
            promosPage.FillAndSubmitForm(code, $"Giảm giá {unique}", "PERCENT", "10", "50000", active: true);

            Assert.That(promosPage.ContainsPromotion(code), Is.True);

            promosPage.DeletePromotion(code);
            Assert.That(promosPage.ContainsPromotion(code), Is.False);
        }

        [Test]
        public void CaLamViec_ThemVaXoa_ThanhCong()
        {
            var unique = DateTime.Now.ToString("HHmmssfff");
            var shiftName = $"Ca Auto {unique}";

            var loginPage = new LoginPage(Driver, Wait);
            loginPage.Open(Settings.BaseUrl);
            loginPage.LoginAsManager(Settings.ManagerEmail, Settings.ManagerPassword);

            var shiftsPage = new ShiftsPage(Driver, Wait);
            shiftsPage.Open(Settings.BaseUrl);
            shiftsPage.ClickCreate();
            shiftsPage.FillAndSubmitForm(shiftName, "08:00", "12:00", active: true);

            Assert.That(shiftsPage.ContainsShift(shiftName), Is.True);

            shiftsPage.DeleteShift(shiftName);
            Assert.That(shiftsPage.ContainsShift(shiftName), Is.False);
        }
    }
}
