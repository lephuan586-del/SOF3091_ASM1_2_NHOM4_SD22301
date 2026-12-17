using CoffeeShop.Tests.Base;
using CoffeeShop.Tests.Pages;
using CoffeeShop.Tests.Scenario;
using CoffeeShop.Tests.Utils;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CoffeeShop.Tests.ScenarioTests
{
    [TestFixture, Order(2)]
    [Category("Phase2")]
    public class Phase2_MasterDataTests : BaseTest
    {
        private void LoginManager()
        {
            SessionLogin.AsManager(Driver, Wait, Settings, ScenarioData.ManagerEmail, ScenarioData.ManagerPassword);
        }

        private void LoginManagerUi()
        {
            var login = new LoginPage(Driver, Wait);
            login.Open(Settings.BaseUrl);
            login.LoginAsManager(ScenarioData.ManagerEmail, ScenarioData.ManagerPassword);
        }

        // ==================== UC09: QUẢN LÝ LOẠI ĐỒ UỐNG ====================
        [Test, Order(29), Property("TcId", "TC-UC09-P01"), Category("Phase2"), Category("UC09"), Category("Positive")]
        public void TC_UC09_P01_Them4LoaiDoUong()
        {
            LoginManager();
            var cat = new CategoriesPage(Driver, Wait);
            foreach (var name in new[] { ScenarioData.CatCoffee, ScenarioData.CatTea, ScenarioData.CatSmoothie, ScenarioData.CatTemp })
            {
                cat.Open(Settings.BaseUrl);
                cat.ClickCreate();
                cat.FillAndSubmitForm(name, $"Mô tả {name}");
            }

            cat.Open(Settings.BaseUrl);
            Assert.Multiple(() =>
            {
                Assert.That(cat.ContainsCategory(ScenarioData.CatCoffee), Is.True);
                Assert.That(cat.ContainsCategory(ScenarioData.CatTea), Is.True);
                Assert.That(cat.ContainsCategory(ScenarioData.CatSmoothie), Is.True);
                Assert.That(cat.ContainsCategory(ScenarioData.CatTemp), Is.True);
            });
        }

        [Test, Order(30), Property("TcId", "TC-UC09-P02"), Category("Phase2"), Category("UC09"), Category("Positive")]
        public void TC_UC09_P02_SuaMoTaLoaiTra()
        {
            ScenarioContext.RequireNotFailed("TC-UC09-P01", "Chưa tạo được các loại đồ uống");
            LoginManager();
            var cat = new CategoriesPage(Driver, Wait);
            cat.Open(Settings.BaseUrl);
            cat.EditCategory(ScenarioData.CatTea, ScenarioData.CatTea, "Trà trái cây và trà sữa");
            Assert.That(cat.ContainsCategory(ScenarioData.CatTea), Is.True);
        }

        [Test, Order(31), Property("TcId", "TC-UC09-P03"), Category("Phase2"), Category("UC09"), Category("Positive")]
        public void TC_UC09_P03_TimKiemLoaiCa()
        {
            ScenarioContext.RequireNotFailed("TC-UC09-P01", "Chưa có loại Cà phê");
            LoginManager();
            var cat = new CategoriesPage(Driver, Wait);
            cat.Open(Settings.BaseUrl);
            cat.Search("Cà");
            Assert.Multiple(() =>
            {
                Assert.That(cat.ContainsCategory(ScenarioData.CatCoffee), Is.True);
                Assert.That(cat.ContainsCategory(ScenarioData.CatTea), Is.False);
            });
        }

        [Test, Order(32), Property("TcId", "TC-UC09-P04"), Category("Phase2"), Category("UC09"), Category("Positive")]
        public void TC_UC09_P04_XoaLoaiTam()
        {
            ScenarioContext.RequireNotFailed("TC-UC09-P01", "Chưa có Loại tạm");
            LoginManager();
            var cat = new CategoriesPage(Driver, Wait);
            cat.Open(Settings.BaseUrl);
            cat.DeleteCategory(ScenarioData.CatTemp);
            Assert.That(cat.ContainsCategory(ScenarioData.CatTemp), Is.False);
        }

        [Test, Order(33), Property("TcId", "TC-UC09-P05"), Category("Phase2"), Category("UC09"), Category("Positive")]
        public void TC_UC09_P05_ThemLoaiRoiHuy()
        {
            LoginManager();
            var cat = new CategoriesPage(Driver, Wait);
            cat.Open(Settings.BaseUrl);
            cat.ClickCreate();
            Driver.FindElement(By.Id("Name")).SendKeys("Loại Nháp Hủy");
            Driver.FindElement(By.CssSelector("a[href='/Categories/Index'], a.btn-outline-secondary")).Click();
            cat.Open(Settings.BaseUrl);
            Assert.That(cat.ContainsCategory("Loại Nháp Hủy"), Is.False);
        }

        [Test, Order(34), Property("TcId", "TC-UC09-N01"), Category("Phase2"), Category("UC09"), Category("Negative")]
        public void TC_UC09_N01_ThemLoaiBoTrongTen()
        {
            LoginManager();
            var cat = new CategoriesPage(Driver, Wait);
            cat.Open(Settings.BaseUrl);
            cat.ClickCreate();
            cat.FillAndSubmitForm("", "Không tên");
            Assert.That(cat.GetNameValidationError(), Is.Not.Empty);
        }

        [Test, Order(35), Property("TcId", "TC-UC09-N02"), Category("Phase2"), Category("UC09"), Category("Negative")]
        public void TC_UC09_N02_ThemLoaiTrungTen()
        {
            ScenarioContext.RequireNotFailed("TC-UC09-P01", "Chưa có loại Cà phê");
            LoginManager();
            var cat = new CategoriesPage(Driver, Wait);
            cat.Open(Settings.BaseUrl);
            cat.ClickCreate();
            cat.FillAndSubmitForm("cà phê", "Trùng hoa thường");
            var err = cat.GetNameValidationError();
            if (string.IsNullOrEmpty(err))
            {
                err = string.Join(" ", Driver.FindElements(By.CssSelector(".validation-summary-errors, .text-danger")).Select(e => e.Text));
            }
            Assert.That(err, Is.Not.Empty, "Phải báo lỗi trùng tên loại đồ uống");
        }

        // ==================== UC10: QUẢN LÝ ĐỒ UỐNG + UC09-N03 ====================
        [Test, Order(36), Property("TcId", "TC-UC10-P01"), Category("Phase2"), Category("UC10"), Category("Positive")]
        public void TC_UC10_P01_Them4DoUongChuan()
        {
            ScenarioContext.RequireNotFailed("TC-UC09-P01", "Chưa có loại đồ uống");
            LoginManager();
            var drinks = new DrinksPage(Driver, Wait);

            var items = new[]
            {
                (ScenarioData.DrinkMilkCoffee, ScenarioData.PriceMilkCoffee.ToString(), ScenarioData.CatCoffee),
                (ScenarioData.DrinkBlackCoffee, ScenarioData.PriceBlackCoffee.ToString(), ScenarioData.CatCoffee),
                (ScenarioData.DrinkPeachTea, ScenarioData.PricePeachTea.ToString(), ScenarioData.CatTea),
                (ScenarioData.DrinkAvocadoSmoothie, ScenarioData.PriceAvocadoSmoothie.ToString(), ScenarioData.CatSmoothie),
            };

            foreach (var (name, price, catName) in items)
            {
                drinks.Open(Settings.BaseUrl);
                drinks.ClickCreate();
                drinks.FillAndSubmitForm(name, price, $"Mô tả {name}", true, catName);
            }

            drinks.Open(Settings.BaseUrl);
            Assert.Multiple(() =>
            {
                Assert.That(drinks.ContainsDrink(ScenarioData.DrinkMilkCoffee), Is.True);
                Assert.That(drinks.ContainsDrink(ScenarioData.DrinkBlackCoffee), Is.True);
                Assert.That(drinks.ContainsDrink(ScenarioData.DrinkPeachTea), Is.True);
                Assert.That(drinks.ContainsDrink(ScenarioData.DrinkAvocadoSmoothie), Is.True);
            });
        }

        [Test, Order(37), Property("TcId", "TC-UC09-N03"), Category("Phase2"), Category("UC09"), Category("Negative")]
        public void TC_UC09_N03_XoaLoaiDaCoDoUong()
        {
            ScenarioContext.RequireNotFailed("TC-UC10-P01", "Chưa có đồ uống trong loại Cà phê");
            LoginManager();
            var cat = new CategoriesPage(Driver, Wait);
            cat.Open(Settings.BaseUrl);
            cat.DeleteCategory(ScenarioData.CatCoffee);
            cat.Open(Settings.BaseUrl);
            Assert.That(cat.ContainsCategory(ScenarioData.CatCoffee), Is.True, "Không được xóa loại đã có đồ uống");
        }

        [Test, Order(38), Property("TcId", "TC-UC10-P02"), Category("Phase2"), Category("UC10"), Category("Positive")]
        public void TC_UC10_P02_SuaGiaCaPheDenRoiKhoiPhuc()
        {
            ScenarioContext.RequireNotFailed("TC-UC10-P01", "Chưa có Cà phê đen");
            LoginManager();
            var drinks = new DrinksPage(Driver, Wait);
            drinks.Open(Settings.BaseUrl);
            drinks.EditDrink(ScenarioData.DrinkBlackCoffee, ScenarioData.DrinkBlackCoffee, "26000");
            Assert.That(Driver.FindElement(By.TagName("body")).Text, Does.Contain("26"));

            drinks.Open(Settings.BaseUrl);
            drinks.EditDrink(ScenarioData.DrinkBlackCoffee, ScenarioData.DrinkBlackCoffee, ScenarioData.PriceBlackCoffee.ToString());
        }

        [Test, Order(39), Property("TcId", "TC-UC10-P03"), Category("Phase2"), Category("UC10"), Category("Positive")]
        public void TC_UC10_P03_TimVaLocDoUong()
        {
            ScenarioContext.RequireNotFailed("TC-UC10-P01", "Chưa có đồ uống");
            LoginManager();
            var drinks = new DrinksPage(Driver, Wait);
            drinks.Open(Settings.BaseUrl);
            drinks.SearchByName("trà");
            Assert.That(drinks.ContainsDrink(ScenarioData.DrinkPeachTea), Is.True);

            drinks.Open(Settings.BaseUrl);
            new SelectElement(Driver.FindElement(By.CssSelector("select[name='categoryId']"))).SelectByText(ScenarioData.CatCoffee);
            Driver.FindElement(By.CssSelector("form button.btn-outline-primary")).Click();
            Assert.Multiple(() =>
            {
                Assert.That(drinks.ContainsDrink(ScenarioData.DrinkMilkCoffee), Is.True);
                Assert.That(drinks.ContainsDrink(ScenarioData.DrinkPeachTea), Is.False);
            });
        }

        [Test, Order(40), Property("TcId", "TC-UC10-P04"), Category("Phase2"), Category("UC10"), Category("Positive")]
        public void TC_UC10_P04_DatSinhToBoNgungKinhDoanh()
        {
            ScenarioContext.RequireNotFailed("TC-UC10-P01", "Chưa có Sinh tố bơ");
            LoginManager();
            var drinks = new DrinksPage(Driver, Wait);
            drinks.Open(Settings.BaseUrl);
            var row = Driver.FindElements(By.CssSelector("table tbody tr"))
                .First(r => r.Text.Contains(ScenarioData.DrinkAvocadoSmoothie));
            row.FindElement(By.CssSelector("a[href*='/Drinks/Edit/']")).Click();
            Wait.Until(d => d.FindElement(By.Id("Name")).Displayed);
            var active = Driver.FindElement(By.Id("Active"));
            if (active.Selected) active.Click();
            Driver.FindElement(By.CssSelector("form button.btn-primary")).Click();
            Wait.Until(d => !d.Url.Contains("/Drinks/Edit/", StringComparison.OrdinalIgnoreCase));
            Assert.That(Driver.FindElement(By.TagName("body")).Text, Does.Contain("Ngừng"));
        }

        [Test, Order(41), Property("TcId", "TC-UC10-N01"), Category("Phase2"), Category("UC10"), Category("Negative")]
        public void TC_UC10_N01_ThemDoUongBoTrongTen()
        {
            LoginManager();
            var drinks = new DrinksPage(Driver, Wait);
            drinks.Open(Settings.BaseUrl);
            drinks.ClickCreate();
            drinks.FillAndSubmitForm("", "25000", "Thiếu tên", true, ScenarioData.CatCoffee);
            Assert.That(drinks.GetValidationError(), Is.Not.Empty);
        }

        [Test, Order(42), Property("TcId", "TC-UC10-N02"), Category("Phase2"), Category("UC10"), Category("Negative")]
        public void TC_UC10_N02_ThemDoUongTrungTenTrongCungLoai()
        {
            ScenarioContext.RequireNotFailed("TC-UC10-P01", "Chưa có Cà phê sữa");
            LoginManager();
            var drinks = new DrinksPage(Driver, Wait);
            drinks.Open(Settings.BaseUrl);
            drinks.ClickCreate();
            drinks.FillAndSubmitForm(ScenarioData.DrinkMilkCoffee, "29000", "Trùng tên", true, ScenarioData.CatCoffee);
            var err = string.Join(" ", Driver.FindElements(By.CssSelector(".validation-summary-errors, .text-danger")).Select(e => e.Text));
            Assert.That(err, Is.Not.Empty, "Phải báo trùng tên trong cùng loại");
        }

        [Test, Order(43), Property("TcId", "TC-UC10-N03"), Category("Phase2"), Category("UC10"), Category("Negative")]
        public void TC_UC10_N03_ThemDoUongGiaBangKhong()
        {
            LoginManager();
            var drinks = new DrinksPage(Driver, Wait);
            drinks.Open(Settings.BaseUrl);
            drinks.ClickCreate();
            drinks.FillAndSubmitForm("Món Giá 0", "0", "", true, ScenarioData.CatCoffee);
            Assert.That(drinks.GetValidationError(), Is.Not.Empty);
        }

        [Test, Order(44), Property("TcId", "TC-UC10-N04"), Category("Phase2"), Category("UC10"), Category("Negative")]
        public void TC_UC10_N04_ThemDoUongGiaAm()
        {
            LoginManager();
            var drinks = new DrinksPage(Driver, Wait);
            drinks.Open(Settings.BaseUrl);
            drinks.ClickCreate();
            drinks.FillAndSubmitForm("Món Giá Âm", "-5000", "", true, ScenarioData.CatCoffee);
            Assert.That(drinks.GetValidationError(), Is.Not.Empty);
        }

        [Test, Order(45), Property("TcId", "TC-UC10-N05"), Category("Phase2"), Category("UC10"), Category("Negative")]
        public void TC_UC10_N05_ThemDoUongGiaKhongPhaiSo()
        {
            LoginManager();
            var drinks = new DrinksPage(Driver, Wait);
            drinks.Open(Settings.BaseUrl);
            drinks.ClickCreate();
            drinks.FillAndSubmitForm("Món Giá Chữ", "abc", "", true, ScenarioData.CatCoffee);
            Assert.That(Driver.Url, Does.Contain("/Drinks/Create"), "Không được lưu khi giá không phải số");
        }

        [Test, Order(46), Property("TcId", "TC-UC10-N06"), Category("Phase2"), Category("UC10"), Category("Negative")]
        public void TC_UC10_N06_ThemDoUongKhongChonLoai()
        {
            LoginManager();
            var drinks = new DrinksPage(Driver, Wait);
            drinks.Open(Settings.BaseUrl);
            drinks.ClickCreate();
            ((IJavaScriptExecutor)Driver).ExecuteScript("document.getElementById('CategoryId').value = '';");
            drinks.FillAndSubmitForm("Món Thiếu Loại", "25000", "", true);
            Assert.That(Driver.Url, Does.Contain("/Drinks/Create"), "Phải báo lỗi bắt buộc chọn loại");
        }

        // ==================== UC11: QUẢN LÝ NHÂN VIÊN + UC01-N04 ====================
        [Test, Order(47), Property("TcId", "TC-UC11-P01"), Category("Phase2"), Category("UC11"), Category("Positive")]
        public void TC_UC11_P01_ThemNv02_VaKiemTraDanhSach()
        {
            LoginManagerUi();
            var users = new UsersPage(Driver, Wait);
            users.Open(Settings.BaseUrl);
            if (!users.ContainsUser(ScenarioData.Nv02Email))
            {
                users.ClickCreate();
                users.CreateUser(ScenarioData.Nv02Name, ScenarioData.Nv02Phone, ScenarioData.Nv02Email, ScenarioData.Nv02Pass, false, true);
            }

            users.Open(Settings.BaseUrl);
            Assert.Multiple(() =>
            {
                Assert.That(users.ContainsUser(ScenarioData.Nv01Email), Is.True);
                Assert.That(users.ContainsUser(ScenarioData.Nv02Email), Is.True);
            });
        }

        [Test, Order(48), Property("TcId", "TC-UC11-P02"), Category("Phase2"), Category("UC11"), Category("Positive")]
        public void TC_UC11_P02_SuaTenVaSdtNv01()
        {
            try
            {
                LoginManagerUi();
                var users = new UsersPage(Driver, Wait);
                users.Open(Settings.BaseUrl);
                var row = Driver.FindElements(By.CssSelector("table tbody tr"))
                    .First(r => r.Text.Contains(ScenarioData.Nv01Email));
                row.FindElement(By.CssSelector("a[href*='/Users/Edit/']")).Click();
                Wait.Until(d => d.FindElement(By.Id("FullName")).Displayed);
                var nameEl = Driver.FindElement(By.Id("FullName"));
                nameEl.Clear();
                nameEl.SendKeys("Nguyễn Văn An Sửa");
                Driver.FindElement(By.CssSelector("form button.btn-primary")).Click();
                Wait.Until(d => d.Url.Contains("/Users", StringComparison.OrdinalIgnoreCase));
                Assert.That(Driver.FindElement(By.TagName("body")).Text, Does.Contain("Nguyễn Văn An Sửa"));

                // Khôi phục tên chuẩn
                row = Driver.FindElements(By.CssSelector("table tbody tr"))
                    .First(r => r.Text.Contains(ScenarioData.Nv01Email));
                row.FindElement(By.CssSelector("a[href*='/Users/Edit/']")).Click();
                Wait.Until(d => d.FindElement(By.Id("FullName")).Displayed);
                nameEl = Driver.FindElement(By.Id("FullName"));
                nameEl.Clear();
                nameEl.SendKeys(ScenarioData.Nv01Name);
                Driver.FindElement(By.CssSelector("form button.btn-primary")).Click();
            }
            finally
            {
                ScenarioBaseline.RestoreByEmail(ScenarioData.Nv01Email);
                SessionLogin.Invalidate(ScenarioData.Nv01Email);
            }
        }

        [Test, Order(49), Property("TcId", "TC-UC11-P03"), Category("Phase2"), Category("UC11"), Category("Positive")]
        public void TC_UC11_P03_KhoaTaiKhoanNv02()
        {
            ScenarioContext.RequireNotFailed("TC-UC11-P01", "Chưa tạo được nv02");
            LoginManagerUi();
            var users = new UsersPage(Driver, Wait);
            users.Open(Settings.BaseUrl);
            if (users.GetUserStatus(ScenarioData.Nv02Email) != "Bị khóa")
            {
                users.ToggleActive(ScenarioData.Nv02Email);
            }
            Assert.That(users.GetUserStatus(ScenarioData.Nv02Email), Is.EqualTo("Bị khóa"));
        }

        [Test, Order(50), Property("TcId", "TC-UC01-N04"), Category("Phase1"), Category("UC01"), Category("Negative")]
        public void TC_UC01_N04_DangNhapNv02BiKhoa()
        {
            ScenarioContext.RequireNotFailed("TC-UC11-P03", "nv02 chưa bị khóa");
            var login = new LoginPage(Driver, Wait);
            login.Open(Settings.BaseUrl);
            login.SubmitLogin(ScenarioData.Nv02Email, ScenarioData.Nv02Pass);
            Assert.Multiple(() =>
            {
                Assert.That(Driver.Url, Does.Contain("/Login/Login"));
                Assert.That(login.GetSummaryError(), Does.Contain("Tài khoản đã bị khóa"));
            });
        }

        [Test, Order(51), Property("TcId", "TC-UC11-P04"), Category("Phase2"), Category("UC11"), Category("Positive")]
        public void TC_UC11_P04_MoKhoaTaiKhoanNv02()
        {
            ScenarioContext.RequireNotFailed("TC-UC11-P03", "nv02 chưa bị khóa");
            LoginManagerUi();
            var users = new UsersPage(Driver, Wait);
            users.Open(Settings.BaseUrl);
            if (users.GetUserStatus(ScenarioData.Nv02Email) == "Bị khóa")
            {
                users.ToggleActive(ScenarioData.Nv02Email);
            }
            Assert.That(users.GetUserStatus(ScenarioData.Nv02Email), Is.EqualTo("Hoạt động"));
        }

        [Test, Order(52), Property("TcId", "TC-UC11-P05"), Category("Phase2"), Category("UC11"), Category("Positive")]
        public void TC_UC11_P05_TimKiemNhanVien()
        {
            LoginManagerUi();
            var users = new UsersPage(Driver, Wait);
            users.Open(Settings.BaseUrl);
            var kw = Driver.FindElements(By.CssSelector("input[name='keyword']")).FirstOrDefault();
            if (kw != null)
            {
                kw.Clear();
                kw.SendKeys("nv01");
                Driver.FindElement(By.CssSelector("form button[type='submit']")).Click();
            }
            Assert.That(users.ContainsUser(ScenarioData.Nv01Email), Is.True);
        }

        [Test, Order(53), Property("TcId", "TC-UC11-N01"), Category("Phase2"), Category("UC11"), Category("Negative")]
        public void TC_UC11_N01_ThemNhanVienTrungEmail()
        {
            LoginManagerUi();
            var users = new UsersPage(Driver, Wait);
            users.Open(Settings.BaseUrl);
            users.ClickCreate();
            users.CreateUser("Trùng Email", "0988776611", ScenarioData.Nv01Email, "Nhanvien@123");
            var err = string.Join(" ", Driver.FindElements(By.CssSelector(".validation-summary-errors, .text-danger")).Select(e => e.Text));
            Assert.That(err, Is.Not.Empty);
        }

        [Test, Order(54), Property("TcId", "TC-UC11-N02"), Category("Phase2"), Category("UC11"), Category("Negative")]
        public void TC_UC11_N02_ThemNhanVienTrungSdt()
        {
            LoginManagerUi();
            var users = new UsersPage(Driver, Wait);
            users.Open(Settings.BaseUrl);
            users.ClickCreate();
            users.CreateUser("Trùng SĐT", ScenarioData.Nv01Phone, "trungsdt@domixi.vn", "Nhanvien@123");
            var err = string.Join(" ", Driver.FindElements(By.CssSelector(".validation-summary-errors, .text-danger")).Select(e => e.Text));
            Assert.That(err, Is.Not.Empty);
        }

        [Test, Order(55), Property("TcId", "TC-UC11-N03"), Category("Phase2"), Category("UC11"), Category("Negative")]
        public void TC_UC11_N03_ThemNhanVienBoTrongTruong()
        {
            LoginManagerUi();
            var users = new UsersPage(Driver, Wait);
            users.Open(Settings.BaseUrl);
            users.ClickCreate();
            users.CreateUser("", "", "", "");
            var err = string.Join(" ", Driver.FindElements(By.CssSelector(".validation-summary-errors, .text-danger")).Select(e => e.Text));
            Assert.That(err, Is.Not.Empty);
        }

        [Test, Order(56), Property("TcId", "TC-UC11-N04"), Category("Phase2"), Category("UC11"), Category("Negative")]
        public void TC_UC11_N04_ThemNhanVienSaiDinhDang()
        {
            LoginManagerUi();
            var users = new UsersPage(Driver, Wait);
            users.Open(Settings.BaseUrl);
            users.ClickCreate();
            users.CreateUser("Sai Định Dạng", "123", "email_sai", "Nhanvien@123");
            var err = string.Join(" ", Driver.FindElements(By.CssSelector(".validation-summary-errors, .text-danger")).Select(e => e.Text));
            Assert.That(err, Is.Not.Empty);
        }

        // ==================== UC19: QUY TẮC TÍCH ĐIỂM ====================
        [Test, Order(57), Property("TcId", "TC-UC19-P01"), Category("Phase2"), Category("UC19"), Category("Positive")]
        public void TC_UC19_P01_CapNhatQuyTacDiemChuan()
        {
            LoginManager();
            var pr = new PointRulesPage(Driver, Wait);
            pr.Open(Settings.BaseUrl);
            pr.UpdateRules(
                ScenarioData.SpendPerPoint.ToString(),
                ScenarioData.PointValue.ToString(),
                ScenarioData.MinRedeemPts.ToString(),
                ScenarioData.MaxRedeemPct.ToString());
            Assert.That(pr.GetSpendPerPoint(), Is.EqualTo(ScenarioData.SpendPerPoint.ToString()));
        }

        [Test, Order(58), Property("TcId", "TC-UC19-P02"), Category("Phase2"), Category("UC19"), Category("Positive")]
        public void TC_UC19_P02_BienHopLeTyLeToiDa()
        {
            LoginManager();
            var pr = new PointRulesPage(Driver, Wait);
            pr.Open(Settings.BaseUrl);
            pr.UpdateRules("10000", "1000", "10", "1");
            Assert.That(Driver.FindElement(By.Id("MaxRedeemPct")).GetAttribute("value"), Is.EqualTo("1"));

            pr.UpdateRules("10000", "1000", "10", "100");
            Assert.That(Driver.FindElement(By.Id("MaxRedeemPct")).GetAttribute("value"), Is.EqualTo("100"));

            // Khôi phục lại 50%
            pr.UpdateRules("10000", "1000", "10", "50");
        }

        [Test, Order(59), Property("TcId", "TC-UC19-P03"), Category("Phase2"), Category("UC19"), Category("Positive")]
        public void TC_UC19_P03_SuaQuyTacDiemRoiHuy()
        {
            LoginManager();
            var pr = new PointRulesPage(Driver, Wait);
            pr.Open(Settings.BaseUrl);
            var spend = Driver.FindElement(By.Id("SpendPerPoint"));
            spend.Clear();
            spend.SendKeys("99000");
            Driver.FindElement(By.CssSelector("a.btn-outline-secondary")).Click();
            pr.Open(Settings.BaseUrl);
            Assert.That(pr.GetSpendPerPoint(), Is.EqualTo("10000"));
        }

        [Test, Order(60), Property("TcId", "TC-UC19-N01"), Category("Phase2"), Category("UC19"), Category("Negative")]
        public void TC_UC19_N01_SoTienCho1DiemBang0()
        {
            LoginManager();
            var pr = new PointRulesPage(Driver, Wait);
            pr.Open(Settings.BaseUrl);
            pr.UpdateRules("0", "1000", "10", "50");
            var err = string.Join(" ", Driver.FindElements(By.CssSelector(".validation-summary-errors, .text-danger")).Select(e => e.Text));
            Assert.That(err, Is.Not.Empty);
        }

        [Test, Order(61), Property("TcId", "TC-UC19-N02"), Category("Phase2"), Category("UC19"), Category("Negative")]
        public void TC_UC19_N02_GiaTriQuyDoiAm()
        {
            LoginManager();
            var pr = new PointRulesPage(Driver, Wait);
            pr.Open(Settings.BaseUrl);
            pr.UpdateRules("10000", "-1000", "10", "50");
            var err = string.Join(" ", Driver.FindElements(By.CssSelector(".validation-summary-errors, .text-danger")).Select(e => e.Text));
            Assert.That(err, Is.Not.Empty);
        }

        [Test, Order(62), Property("TcId", "TC-UC19-N03"), Category("Phase2"), Category("UC19"), Category("Negative")]
        public void TC_UC19_N03_TyLeToiDa101()
        {
            LoginManager();
            var pr = new PointRulesPage(Driver, Wait);
            pr.Open(Settings.BaseUrl);
            pr.UpdateRules("10000", "1000", "10", "101");
            var err = string.Join(" ", Driver.FindElements(By.CssSelector(".validation-summary-errors, .text-danger")).Select(e => e.Text));
            Assert.That(err, Is.Not.Empty);
        }

        [Test, Order(63), Property("TcId", "TC-UC19-N04"), Category("Phase2"), Category("UC19"), Category("Negative")]
        public void TC_UC19_N04_TyLeToiDaBang0()
        {
            LoginManager();
            var pr = new PointRulesPage(Driver, Wait);
            pr.Open(Settings.BaseUrl);
            pr.UpdateRules("10000", "1000", "10", "0");
            var err = string.Join(" ", Driver.FindElements(By.CssSelector(".validation-summary-errors, .text-danger")).Select(e => e.Text));
            Assert.That(err, Is.Not.Empty);
        }

        [Test, Order(64), Property("TcId", "TC-UC19-N05"), Category("Phase2"), Category("UC19"), Category("Negative")]
        public void TC_UC19_N05_BoTrongHoacNhapChuQuyTacDiem()
        {
            LoginManager();
            var pr = new PointRulesPage(Driver, Wait);
            pr.Open(Settings.BaseUrl);
            pr.UpdateRules("", "abc", "10", "50");
            var err = string.Join(" ", Driver.FindElements(By.CssSelector(".validation-summary-errors, .text-danger")).Select(e => e.Text));
            Assert.That(err, Is.Not.Empty);
        }

        // ==================== UC25: QUẢN LÝ KHUYẾN MÃI ====================
        private void FillPromotionDates(DateTime start, DateTime end, string? maxDiscount = null)
        {
            var js = (IJavaScriptExecutor)Driver;
            js.ExecuteScript("document.getElementById('StartDate').value = arguments[0];", start.ToString("yyyy-MM-ddTHH:mm"));
            js.ExecuteScript("document.getElementById('EndDate').value = arguments[0];", end.ToString("yyyy-MM-ddTHH:mm"));
            if (maxDiscount != null)
            {
                var maxEl = Driver.FindElement(By.Id("MaxDiscount"));
                maxEl.Clear();
                maxEl.SendKeys(maxDiscount);
            }
        }

        [Test, Order(65), Property("TcId", "TC-UC25-P01"), Category("Phase2"), Category("UC25"), Category("Positive")]
        public void TC_UC25_P01_ThemKm10()
        {
            LoginManager();
            var promos = new PromotionsPage(Driver, Wait);
            promos.Open(Settings.BaseUrl);
            promos.ClickCreate();
            FillPromotionDates(DateTime.Today, DateTime.Today.AddDays(30), "20000");
            promos.FillAndSubmitForm(ScenarioData.PromoKm10Code, ScenarioData.PromoKm10Name, "PERCENT", "10", "50000", true);
            Assert.That(promos.ContainsPromotion(ScenarioData.PromoKm10Code), Is.True);
        }

        [Test, Order(66), Property("TcId", "TC-UC25-P02"), Category("Phase2"), Category("UC25"), Category("Positive")]
        public void TC_UC25_P02_ThemKm5k()
        {
            LoginManager();
            var promos = new PromotionsPage(Driver, Wait);
            promos.Open(Settings.BaseUrl);
            promos.ClickCreate();
            FillPromotionDates(DateTime.Today, DateTime.Today.AddDays(30));
            promos.FillAndSubmitForm(ScenarioData.PromoKm5kCode, ScenarioData.PromoKm5kName, "AMOUNT", "5000", "30000", true);
            Assert.That(promos.ContainsPromotion(ScenarioData.PromoKm5kCode), Is.True);
        }

        [Test, Order(67), Property("TcId", "TC-UC25-P03"), Category("Phase2"), Category("UC25"), Category("Positive")]
        public void TC_UC25_P03_ThemKmOld()
        {
            LoginManager();
            var promos = new PromotionsPage(Driver, Wait);
            promos.Open(Settings.BaseUrl);
            promos.ClickCreate();
            FillPromotionDates(DateTime.Today.AddDays(-30), DateTime.Today.AddDays(-1));
            promos.FillAndSubmitForm(ScenarioData.PromoKmOldCode, ScenarioData.PromoKmOldName, "AMOUNT", "10000", "0", true);
            Assert.That(promos.ContainsPromotion(ScenarioData.PromoKmOldCode), Is.True);
        }

        [Test, Order(68), Property("TcId", "TC-UC25-P04"), Category("Phase2"), Category("UC25"), Category("Positive")]
        public void TC_UC25_P04_SuaMucGiamKm5k()
        {
            ScenarioContext.RequireNotFailed("TC-UC25-P02", "Chưa tạo KM5K");
            LoginManager();
            var promos = new PromotionsPage(Driver, Wait);
            promos.Open(Settings.BaseUrl);
            var row = Driver.FindElements(By.CssSelector("table tbody tr")).First(r => r.Text.Contains(ScenarioData.PromoKm5kCode));
            row.FindElement(By.CssSelector("a[href*='/Promotions/Edit/']")).Click();
            Wait.Until(d => d.FindElement(By.Id("DiscountValue")).Displayed);
            var dv = Driver.FindElement(By.Id("DiscountValue"));
            dv.Clear();
            dv.SendKeys("6000");
            Driver.FindElement(By.CssSelector("form button.btn-primary")).Click();
            Wait.Until(d => d.Url.Contains("/Promotions", StringComparison.OrdinalIgnoreCase));
            Assert.That(Driver.FindElement(By.TagName("body")).Text, Does.Contain("6"));
        }

        [Test, Order(69), Property("TcId", "TC-UC25-P05"), Category("Phase2"), Category("UC25"), Category("Positive")]
        public void TC_UC25_P05_NgungApDungKm5k()
        {
            ScenarioContext.RequireNotFailed("TC-UC25-P02", "Chưa tạo KM5K");
            LoginManager();
            var promos = new PromotionsPage(Driver, Wait);
            promos.Open(Settings.BaseUrl);
            var row = Driver.FindElements(By.CssSelector("table tbody tr")).First(r => r.Text.Contains(ScenarioData.PromoKm5kCode));
            row.FindElement(By.CssSelector("a[href*='/Promotions/Edit/']")).Click();
            Wait.Until(d => d.FindElement(By.Id("Active")).Displayed);
            var act = Driver.FindElement(By.Id("Active"));
            if (act.Selected) act.Click();
            Driver.FindElement(By.CssSelector("form button.btn-primary")).Click();
            Wait.Until(d => d.Url.Contains("/Promotions", StringComparison.OrdinalIgnoreCase));
            Assert.That(Driver.FindElement(By.TagName("body")).Text, Does.Contain("Ngừng"));
        }

        [Test, Order(70), Property("TcId", "TC-UC25-P06"), Category("Phase2"), Category("UC25"), Category("Positive")]
        public void TC_UC25_P06_TimKiemLocKhuyenMai()
        {
            LoginManager();
            var promos = new PromotionsPage(Driver, Wait);
            promos.Open(Settings.BaseUrl);
            var kw = Driver.FindElements(By.CssSelector("input[name='keyword']")).FirstOrDefault();
            if (kw != null)
            {
                kw.Clear();
                kw.SendKeys("KM10");
                Driver.FindElement(By.CssSelector("form button[type='submit']")).Click();
            }
            Assert.That(promos.ContainsPromotion(ScenarioData.PromoKm10Code), Is.True);
        }

        [Test, Order(71), Property("TcId", "TC-UC25-N01"), Category("Phase2"), Category("UC25"), Category("Negative")]
        public void TC_UC25_N01_ThemKhuyenMaiTrungMa()
        {
            ScenarioContext.RequireNotFailed("TC-UC25-P01", "Chưa tạo KM10");
            LoginManager();
            var promos = new PromotionsPage(Driver, Wait);
            promos.Open(Settings.BaseUrl);
            promos.ClickCreate();
            FillPromotionDates(DateTime.Today, DateTime.Today.AddDays(5));
            promos.FillAndSubmitForm(ScenarioData.PromoKm10Code, "Trùng KM10", "PERCENT", "10", "0", true);
            var err = string.Join(" ", Driver.FindElements(By.CssSelector(".validation-summary-errors, .text-danger")).Select(e => e.Text));
            Assert.That(err, Is.Not.Empty);
        }

        [Test, Order(72), Property("TcId", "TC-UC25-N02"), Category("Phase2"), Category("UC25"), Category("Negative")]
        public void TC_UC25_N02_MucGiamKhongVaAm()
        {
            LoginManager();
            var promos = new PromotionsPage(Driver, Wait);
            promos.Open(Settings.BaseUrl);
            promos.ClickCreate();
            FillPromotionDates(DateTime.Today, DateTime.Today.AddDays(5));
            promos.FillAndSubmitForm("KMZERO", "Mức 0", "AMOUNT", "0", "0", true);
            var err = string.Join(" ", Driver.FindElements(By.CssSelector(".validation-summary-errors, .text-danger")).Select(e => e.Text));
            Assert.That(err, Is.Not.Empty);
        }

        [Test, Order(73), Property("TcId", "TC-UC25-N03"), Category("Phase2"), Category("UC25"), Category("Negative")]
        public void TC_UC25_N03_GiamPhanTramVuot100()
        {
            LoginManager();
            var promos = new PromotionsPage(Driver, Wait);
            promos.Open(Settings.BaseUrl);
            promos.ClickCreate();
            FillPromotionDates(DateTime.Today, DateTime.Today.AddDays(5));
            promos.FillAndSubmitForm("KM101", "Vượt 100%", "PERCENT", "101", "0", true);
            var err = string.Join(" ", Driver.FindElements(By.CssSelector(".validation-summary-errors, .text-danger")).Select(e => e.Text));
            Assert.That(err, Is.Not.Empty);
        }

        [Test, Order(74), Property("TcId", "TC-UC25-N04"), Category("Phase2"), Category("UC25"), Category("Negative")]
        public void TC_UC25_N04_NgayKetThucTruocNgayBatDau()
        {
            LoginManager();
            var promos = new PromotionsPage(Driver, Wait);
            promos.Open(Settings.BaseUrl);
            promos.ClickCreate();
            FillPromotionDates(DateTime.Today.AddDays(5), DateTime.Today);
            promos.FillAndSubmitForm("KMDATE", "Sai ngày", "AMOUNT", "5000", "0", true);
            var err = string.Join(" ", Driver.FindElements(By.CssSelector(".validation-summary-errors, .text-danger")).Select(e => e.Text));
            Assert.That(err, Is.Not.Empty);
        }

        [Test, Order(75), Property("TcId", "TC-UC25-N05"), Category("Phase2"), Category("UC25"), Category("Negative")]
        public void TC_UC25_N05_BoTrongMaTenHoacNgay()
        {
            LoginManager();
            var promos = new PromotionsPage(Driver, Wait);
            promos.Open(Settings.BaseUrl);
            promos.ClickCreate();
            promos.FillAndSubmitForm("", "", "AMOUNT", "5000", "0", true);
            var err = string.Join(" ", Driver.FindElements(By.CssSelector(".validation-summary-errors, .text-danger")).Select(e => e.Text));
            Assert.That(err, Is.Not.Empty);
        }

        [Test, Order(76), Property("TcId", "TC-UC25-N06"), Category("Phase2"), Category("UC25"), Category("Negative")]
        public void TC_UC25_N06_TimKhuyenMaiKhongCoKetQua()
        {
            LoginManager();
            var promos = new PromotionsPage(Driver, Wait);
            promos.Open(Settings.BaseUrl);
            var kw = Driver.FindElements(By.CssSelector("input[name='keyword']")).FirstOrDefault();
            if (kw != null)
            {
                kw.Clear();
                kw.SendKeys("KHONGTONTAI999");
                Driver.FindElement(By.CssSelector("form button[type='submit']")).Click();
            }
            Assert.That(Driver.FindElements(By.CssSelector("table tbody tr")).Count, Is.EqualTo(0));
        }

        // ==================== UC26: QUẢN LÝ CA LÀM VIỆC ====================
        [Test, Order(77), Property("TcId", "TC-UC26-P01"), Category("Phase2"), Category("UC26"), Category("Positive")]
        public void TC_UC26_P01_ThemCaSangVaChieu()
        {
            LoginManager();
            var shifts = new ShiftsPage(Driver, Wait);
            shifts.Open(Settings.BaseUrl);
            shifts.ClickCreate();
            shifts.FillAndSubmitForm(ScenarioData.ShiftMorning, "06:00", "12:00", true);

            shifts.Open(Settings.BaseUrl);
            shifts.ClickCreate();
            shifts.FillAndSubmitForm(ScenarioData.ShiftAfternoon, "12:00", "18:00", true);

            shifts.Open(Settings.BaseUrl);
            Assert.Multiple(() =>
            {
                Assert.That(shifts.ContainsShift(ScenarioData.ShiftMorning), Is.True);
                Assert.That(shifts.ContainsShift(ScenarioData.ShiftAfternoon), Is.True);
            });
        }

        [Test, Order(78), Property("TcId", "TC-UC26-P02"), Category("Phase2"), Category("UC26"), Category("Positive")]
        public void TC_UC26_P02_SuaGioCaChieuRoiKhoiPhuc()
        {
            ScenarioContext.RequireNotFailed("TC-UC26-P01", "Chưa tạo ca Chiều");
            LoginManager();
            var shifts = new ShiftsPage(Driver, Wait);
            shifts.Open(Settings.BaseUrl);
            var row = Driver.FindElements(By.CssSelector("table tbody tr")).First(r => r.Text.Contains(ScenarioData.ShiftAfternoon));
            row.FindElement(By.CssSelector("a[href*='/Shifts/Edit/']")).Click();
            Wait.Until(d => d.FindElement(By.Id("StartTime")).Displayed);
            ((IJavaScriptExecutor)Driver).ExecuteScript("document.getElementById('StartTime').value = '13:00';");
            Driver.FindElement(By.CssSelector("form button.btn-primary")).Click();
            Wait.Until(d => d.Url.Contains("/Shifts", StringComparison.OrdinalIgnoreCase));
            Assert.That(Driver.FindElement(By.TagName("body")).Text, Does.Contain("13:00"));

            // Sửa lại 12:00
            row = Driver.FindElements(By.CssSelector("table tbody tr")).First(r => r.Text.Contains(ScenarioData.ShiftAfternoon));
            row.FindElement(By.CssSelector("a[href*='/Shifts/Edit/']")).Click();
            Wait.Until(d => d.FindElement(By.Id("StartTime")).Displayed);
            ((IJavaScriptExecutor)Driver).ExecuteScript("document.getElementById('StartTime').value = '12:00';");
            Driver.FindElement(By.CssSelector("form button.btn-primary")).Click();
        }

        [Test, Order(79), Property("TcId", "TC-UC26-P03"), Category("Phase2"), Category("UC26"), Category("Positive")]
        public void TC_UC26_P03_PhanCongNv01CaSangNgayD()
        {
            ScenarioContext.RequireNotFailed("TC-UC26-P01", "Chưa có ca Sáng");
            LoginManager();
            var sch = new SchedulesPage(Driver, Wait);
            sch.Open(Settings.BaseUrl);
            sch.Assign(DateTime.Today.ToString("yyyy-MM-dd"), ScenarioData.ShiftMorning, ScenarioData.Nv01Name);
            Assert.That(sch.GetTableText(), Does.Contain(ScenarioData.Nv01Name));
        }

        [Test, Order(80), Property("TcId", "TC-UC26-P04"), Category("Phase2"), Category("UC26"), Category("Positive")]
        public void TC_UC26_P04_PhanCongKhacCaVaKhacNgay()
        {
            ScenarioContext.RequireNotFailed("TC-UC26-P01", "Chưa có ca");
            LoginManager();
            var sch = new SchedulesPage(Driver, Wait);
            sch.Open(Settings.BaseUrl);
            sch.Assign(DateTime.Today.ToString("yyyy-MM-dd"), ScenarioData.ShiftAfternoon, ScenarioData.Nv01Name);
            sch.Assign(DateTime.Today.AddDays(1).ToString("yyyy-MM-dd"), ScenarioData.ShiftMorning, ScenarioData.Nv01Name);
            sch.Filter(DateTime.Today.ToString("yyyy-MM-dd"));
            Assert.That(sch.GetRowCount(), Is.GreaterThanOrEqualTo(2));
        }

        [Test, Order(81), Property("TcId", "TC-UC26-P05"), Category("Phase2"), Category("UC26"), Category("Positive")]
        public void TC_UC26_P05_TimLichTheoNgayVaNhanVien()
        {
            ScenarioContext.RequireNotFailed("TC-UC26-P03", "Chưa có phân công");
            LoginManager();
            var sch = new SchedulesPage(Driver, Wait);
            sch.Open(Settings.BaseUrl);
            sch.Filter(DateTime.Today.ToString("yyyy-MM-dd"), ScenarioData.Nv01Name);
            Assert.That(sch.GetTableText(), Does.Contain(ScenarioData.Nv01Name));
        }

        [Test, Order(82), Property("TcId", "TC-UC26-P06"), Category("Phase2"), Category("UC26"), Category("Positive")]
        public void TC_UC26_P06_HuyMotPhanCong()
        {
            ScenarioContext.RequireNotFailed("TC-UC26-P04", "Chưa có phân công ngày D+1");
            LoginManager();
            var sch = new SchedulesPage(Driver, Wait);
            sch.Open(Settings.BaseUrl);
            sch.Filter(DateTime.Today.AddDays(1).ToString("yyyy-MM-dd"));
            int before = sch.GetRowCount();
            sch.UnassignFirst();
            sch.Filter(DateTime.Today.AddDays(1).ToString("yyyy-MM-dd"));
            Assert.That(sch.GetRowCount(), Is.LessThan(before));
        }

        [Test, Order(83), Property("TcId", "TC-UC26-P07"), Category("Phase2"), Category("UC26"), Category("Positive")]
        public void TC_UC26_P07_NgungMotCaDaCoPhanCong()
        {
            ScenarioContext.RequireNotFailed("TC-UC26-P03", "Chưa có phân công ca Sáng");
            LoginManager();
            var shifts = new ShiftsPage(Driver, Wait);
            shifts.Open(Settings.BaseUrl);
            var row = Driver.FindElements(By.CssSelector("table tbody tr")).First(r => r.Text.Contains(ScenarioData.ShiftAfternoon));
            row.FindElement(By.CssSelector("a[href*='/Shifts/Edit/']")).Click();
            Wait.Until(d => d.FindElement(By.Id("Active")).Displayed);
            var act = Driver.FindElement(By.Id("Active"));
            if (act.Selected) act.Click();
            Driver.FindElement(By.CssSelector("form button.btn-primary")).Click();
            Wait.Until(d => d.Url.Contains("/Shifts", StringComparison.OrdinalIgnoreCase));
            Assert.That(Driver.FindElement(By.TagName("body")).Text, Does.Contain("Ngừng"));
        }

        [Test, Order(84), Property("TcId", "TC-UC26-N01"), Category("Phase2"), Category("UC26"), Category("Negative")]
        public void TC_UC26_N01_CaGioKetThucSomHonBatDau()
        {
            LoginManager();
            var shifts = new ShiftsPage(Driver, Wait);
            shifts.Open(Settings.BaseUrl);
            shifts.ClickCreate();
            shifts.FillAndSubmitForm("Ca Sai Giờ", "12:00", "08:00", true);
            var err = string.Join(" ", Driver.FindElements(By.CssSelector(".validation-summary-errors, .text-danger")).Select(e => e.Text));
            Assert.That(err, Is.Not.Empty);
        }

        [Test, Order(85), Property("TcId", "TC-UC26-N02"), Category("Phase2"), Category("UC26"), Category("Negative")]
        public void TC_UC26_N02_PhanCongTrungCaNgay()
        {
            ScenarioContext.RequireNotFailed("TC-UC26-P03", "Chưa có phân công ban đầu");
            LoginManager();
            var sch = new SchedulesPage(Driver, Wait);
            sch.Open(Settings.BaseUrl);
            sch.Assign(DateTime.Today.ToString("yyyy-MM-dd"), ScenarioData.ShiftMorning, ScenarioData.Nv01Name);
            var body = Driver.FindElement(By.TagName("body")).Text;
            Assert.That(body, Does.Contain("trùng").IgnoreCase.Or.Contain("đã được phân công").IgnoreCase.Or.Contain("lỗi").IgnoreCase);
        }

        [Test, Order(86), Property("TcId", "TC-UC26-N03"), Category("Phase2"), Category("UC26"), Category("Negative")]
        public void TC_UC26_N03_PhanCongNhanVienBiKhoa()
        {
            ScenarioContext.RequireNotFailed("TC-UC11-P01", "Chưa có nv02");
            LoginManager();
            var users = new UsersPage(Driver, Wait);
            users.Open(Settings.BaseUrl);
            if (users.GetUserStatus(ScenarioData.Nv02Email) != "Bị khóa")
            {
                users.ToggleActive(ScenarioData.Nv02Email);
            }

            var sch = new SchedulesPage(Driver, Wait);
            sch.Open(Settings.BaseUrl);
            var options = new SelectElement(Driver.FindElement(By.CssSelector("form[action='/Schedules/Assign'] select[name='UserId']"))).Options;
            var hasLocked = options.Any(o => o.Text.Contains(ScenarioData.Nv02Name, StringComparison.OrdinalIgnoreCase));
            if (hasLocked)
            {
                sch.Assign(DateTime.Today.ToString("yyyy-MM-dd"), ScenarioData.ShiftMorning, ScenarioData.Nv02Name);
                var body = Driver.FindElement(By.TagName("body")).Text;
                Assert.That(body, Does.Contain("khóa").IgnoreCase.Or.Contain("không").IgnoreCase);
            }
            else
            {
                Assert.Pass("Nhân viên bị khóa không hiển thị trong danh sách phân công");
            }
        }

        [Test, Order(87), Property("TcId", "TC-UC26-N05"), Category("Phase2"), Category("UC26"), Category("Negative")]
        public void TC_UC26_N05_ThemCaTrungTenSang()
        {
            ScenarioContext.RequireNotFailed("TC-UC26-P01", "Chưa có ca Sáng");
            LoginManager();
            var shifts = new ShiftsPage(Driver, Wait);
            shifts.Open(Settings.BaseUrl);
            shifts.ClickCreate();
            shifts.FillAndSubmitForm(ScenarioData.ShiftMorning, "07:00", "11:00", true);
            var err = string.Join(" ", Driver.FindElements(By.CssSelector(".validation-summary-errors, .text-danger")).Select(e => e.Text));
            Assert.That(err, Is.Not.Empty);
        }

        [Test, Order(88), Property("TcId", "TC-UC26-N06"), Category("Phase2"), Category("UC26"), Category("Negative")]
        public void TC_UC26_N06_PhanCongBoTrongTruong()
        {
            LoginManager();
            var sch = new SchedulesPage(Driver, Wait);
            sch.Open(Settings.BaseUrl);
            ((IJavaScriptExecutor)Driver).ExecuteScript("document.querySelector(\"form[action='/Schedules/Assign'] input[name='WorkDate']\").value = '';");
            Driver.FindElement(By.CssSelector("form[action='/Schedules/Assign'] button.btn-primary")).Click();
            Assert.That(Driver.Url, Does.Contain("/Schedules"));
        }
    }
}
