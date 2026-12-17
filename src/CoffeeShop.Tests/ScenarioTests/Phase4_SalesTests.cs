using CoffeeShop.Tests.Base;
using CoffeeShop.Tests.Pages;
using CoffeeShop.Tests.Scenario;
using CoffeeShop.Tests.Utils;
using NUnit.Framework;
using OpenQA.Selenium;

namespace CoffeeShop.Tests.ScenarioTests
{
    [TestFixture, Order(4)]
    [Category("Phase4")]
    public class Phase4_SalesTests : BaseTest
    {
        [OneTimeSetUp]
        public void FixtureSetup() => ScenarioBaseline.EnsureMemberHv1Usable();
        private PosPage OpenPosAsNv01()
        {
            return SessionLogin.AsEmployee(Driver, Wait, Settings, ScenarioData.Nv01Email, ScenarioData.Nv01Pass);
        }

        // ==================== UC21: TÌM KIẾM NHANH ĐỒ UỐNG ====================
        [Test, Order(114), Property("TcId", "TC-UC21-P01"), Category("Phase4"), Category("UC21"), Category("Positive")]
        public void TC_UC21_P01_TimNhanhKhongDauCaPhe()
        {
            var pos = OpenPosAsNv01();
            pos.SearchDrink("ca phe");
            var names = pos.GetDisplayedDrinkNames();
            Assert.Multiple(() =>
            {
                Assert.That(names, Has.Some.EqualTo(ScenarioData.DrinkMilkCoffee));
                Assert.That(names, Has.Some.EqualTo(ScenarioData.DrinkBlackCoffee));
            });
        }

        [Test, Order(115), Property("TcId", "TC-UC21-P02"), Category("Phase4"), Category("UC21"), Category("Positive")]
        public void TC_UC21_P02_TimNhanhChuHoaTra()
        {
            var pos = OpenPosAsNv01();
            pos.SearchDrink("TRÀ");
            var names = pos.GetDisplayedDrinkNames();
            Assert.That(names, Has.Some.EqualTo(ScenarioData.DrinkPeachTea));
        }

        [Test, Order(116), Property("TcId", "TC-UC21-P03"), Category("Phase4"), Category("UC21"), Category("Positive")]
        public void TC_UC21_P03_XoaTuKhoaHienLaiToanBo()
        {
            var pos = OpenPosAsNv01();
            int allCount = pos.GetDisplayedDrinkCount();
            pos.SearchDrink("TRÀ");
            pos.ClearSearch();
            Wait.Until(d => pos.GetDisplayedDrinkCount() == allCount);
            Assert.That(pos.GetDisplayedDrinkCount(), Is.EqualTo(allCount));
        }

        [Test, Order(117), Property("TcId", "TC-UC21-N01"), Category("Phase4"), Category("UC21"), Category("Negative")]
        public void TC_UC21_N01_TimTuKhoaKhongKhop()
        {
            var pos = OpenPosAsNv01();
            pos.SearchDrink("xyz");
            Assert.That(Driver.FindElement(By.Id("drinkGrid")).Text, Does.Contain("Không tìm thấy"));
        }

        [Test, Order(118), Property("TcId", "TC-UC21-N02"), Category("Phase4"), Category("UC21"), Category("Negative")]
        public void TC_UC21_N02_TimMonDaNgungBan()
        {
            var pos = OpenPosAsNv01();
            pos.SearchDrink("sinh tố");
            var names = pos.GetDisplayedDrinkNames();
            Assert.That(names, Has.None.EqualTo(ScenarioData.DrinkAvocadoSmoothie));
        }

        // ==================== UC22: TÌM KIẾM THEO DANH MỤC ====================
        [Test, Order(119), Property("TcId", "TC-UC22-P01"), Category("Phase4"), Category("UC22"), Category("Positive")]
        public void TC_UC22_P01_ChonLoaiTra()
        {
            var pos = OpenPosAsNv01();
            pos.FilterByCategoryName(ScenarioData.CatTea);
            var names = pos.GetDisplayedDrinkNames();
            Assert.Multiple(() =>
            {
                Assert.That(names, Has.Some.EqualTo(ScenarioData.DrinkPeachTea));
                Assert.That(names, Has.None.EqualTo(ScenarioData.DrinkMilkCoffee));
            });
        }

        [Test, Order(120), Property("TcId", "TC-UC22-P02"), Category("Phase4"), Category("UC22"), Category("Positive")]
        public void TC_UC22_P02_ChonTatCa()
        {
            var pos = OpenPosAsNv01();
            pos.FilterByCategoryName(ScenarioData.CatTea);
            pos.FilterByCategoryName("Tất cả");
            Assert.That(pos.GetDisplayedDrinkCount(), Is.GreaterThanOrEqualTo(3));
        }

        [Test, Order(121), Property("TcId", "TC-UC22-P03"), Category("Phase4"), Category("UC22"), Category("Positive")]
        public void TC_UC22_P03_ChonLoaiCaPheVaGoDen()
        {
            var pos = OpenPosAsNv01();
            pos.FilterByCategoryName(ScenarioData.CatCoffee);
            pos.SearchDrink("đen");
            var names = pos.GetDisplayedDrinkNames();
            Assert.Multiple(() =>
            {
                Assert.That(names, Has.Some.EqualTo(ScenarioData.DrinkBlackCoffee));
                Assert.That(names, Has.None.EqualTo(ScenarioData.DrinkMilkCoffee));
            });
        }

        [Test, Order(122), Property("TcId", "TC-UC22-N01"), Category("Phase4"), Category("UC22"), Category("Negative")]
        public void TC_UC22_N01_ChonLoaiSinhToChiCoMonNgungBan()
        {
            var pos = OpenPosAsNv01();
            pos.FilterByCategoryName(ScenarioData.CatSmoothie);
            Assert.That(pos.GetDisplayedDrinkCount(), Is.EqualTo(0));
        }

        // ==================== UC23: TÙY CHỌN MÓN ====================
        [Test, Order(123), Property("TcId", "TC-UC23-P01"), Category("Phase4"), Category("UC23"), Category("Positive")]
        public void TC_UC23_P01_ThemMonCoTuyChonDuongDaGhiChu()
        {
            var pos = OpenPosAsNv01();
            pos.OpenOptionsForDrink(ScenarioData.DrinkMilkCoffee);
            pos.SelectSugarAndIceAndConfirm(50, "LESS", "ít ngọt");
            pos.WaitForTotalNonZero();
            pos.SavePendingBillAndGetToast();
            ScenarioContext.BillWithOptions = DbHelper.GetLatestBillCodeByUser(ScenarioData.Nv01Email, "PENDING");

            Assert.Multiple(() =>
            {
                Assert.That(ScenarioContext.BillWithOptions, Is.Not.Null.And.Not.Empty);
            });
        }

        [Test, Order(124), Property("TcId", "TC-UC23-P02"), Category("Phase4"), Category("UC23"), Category("Positive")]
        public void TC_UC23_P02_ThemMonMacDinh()
        {
            var pos = OpenPosAsNv01();
            pos.AddDrinkByName(ScenarioData.DrinkMilkCoffee);
            Assert.That(pos.GetCartLineCount(), Is.EqualTo(1));
        }

        [Test, Order(125), Property("TcId", "TC-UC23-P03"), Category("Phase4"), Category("UC23"), Category("Positive")]
        public void TC_UC23_P03_Them2DongCungMonKhacTuyChon()
        {
            var pos = OpenPosAsNv01();
            pos.OpenOptionsForDrink(ScenarioData.DrinkMilkCoffee);
            pos.SelectSugarAndIceAndConfirm(0, "NONE");
            pos.OpenOptionsForDrink(ScenarioData.DrinkMilkCoffee);
            pos.SelectSugarAndIceAndConfirm(100, "MORE");
            Assert.That(pos.GetCartLineCount(), Is.EqualTo(2));
        }

        [Test, Order(126), Property("TcId", "TC-UC23-P04"), Category("Phase4"), Category("UC23"), Category("Positive")]
        public void TC_UC23_P04_DuyetDuCacMucDuongVaDa()
        {
            var pos = OpenPosAsNv01();
            foreach (var s in new[] { 0, 30, 50, 70, 100 })
            {
                pos.OpenOptionsForDrink(ScenarioData.DrinkMilkCoffee);
                pos.SelectSugarAndIceAndConfirm(s, "NORMAL");
            }
            foreach (var ice in new[] { "NONE", "LESS", "NORMAL", "MORE" })
            {
                pos.OpenOptionsForDrink(ScenarioData.DrinkBlackCoffee);
                pos.SelectSugarAndIceAndConfirm(100, ice);
            }
            Assert.That(pos.GetCartLineCount(), Is.EqualTo(9));
        }

        [Test, Order(127), Property("TcId", "TC-UC23-N01"), Category("Phase4"), Category("UC23"), Category("Negative")]
        public void TC_UC23_N01_GuiMucDuongDaNgoaiDanhSach()
        {
            var pos = OpenPosAsNv01();
            var token = Driver.FindElement(By.CssSelector("input[name='__RequestVerificationToken']")).GetAttribute("value");
            var res = ((IJavaScriptExecutor)Driver).ExecuteAsyncScript(@"
                var cb = arguments[arguments.length - 1];
                fetch('/Bills/SaveBill', {
                    method: 'POST',
                    headers: {'Content-Type': 'application/json', 'RequestVerificationToken': arguments[0]},
                    body: JSON.stringify({ isPaid: false, items: [{ drinkId: 1, quantity: 1, sugarLevel: 40, iceLevel: 'SIEU_NHIEU' }] })
                }).then(r => cb(r.status)).catch(() => cb(500));", token);
            int status = Convert.ToInt32(res);
            Assert.That(status, Is.GreaterThanOrEqualTo(400), "Server phải từ chối mức đường/đá ngoài danh sách");
        }

        // ==================== UC05: TẠO PHIẾU BÁN HÀNG ====================
        [Test, Order(128), Property("TcId", "TC-UC05-P01"), Category("Phase4"), Category("UC05"), Category("Positive")]
        public void TC_UC05_P01_KhachVangLai_TaoB1()
        {
            var pos = OpenPosAsNv01();
            pos.AddDrinkByName(ScenarioData.DrinkMilkCoffee, 2);
            pos.AddDrinkByName(ScenarioData.DrinkPeachTea, 1);
            pos.WaitForTotalNonZero();
            Assert.That(pos.GetTotalText(), Does.Contain("83.700").Or.Contain("83,700"));

            pos.OpenPayModal();
            pos.EnterCashViaKeypad(100000);
            pos.ClickConfirmPay();
            Assert.That(pos.WaitForPaymentSuccess(), Is.True);
            ScenarioContext.BillB1 = DbHelper.GetLatestBillCodeByUser(ScenarioData.Nv01Email, "PAID");
            Assert.That(ScenarioContext.BillB1, Is.Not.Null.And.Not.Empty);
        }

        [Test, Order(129), Property("TcId", "TC-UC05-P02"), Category("Phase4"), Category("UC05"), Category("Positive")]
        public void TC_UC05_P02_PhieuNhoDuoiMucToiThieuKm()
        {
            var pos = OpenPosAsNv01();
            pos.AddDrinkByName(ScenarioData.DrinkBlackCoffee, 1);
            pos.WaitForTotalNonZero();
            Assert.That(pos.GetTotalText(), Does.Contain("25.000").Or.Contain("25,000"));
        }

        [Test, Order(130), Property("TcId", "TC-UC05-P03"), Category("Phase4"), Category("UC05"), Category("Positive")]
        public void TC_UC05_P03_PhieuLonChanGiamToiDaKm10()
        {
            var pos = OpenPosAsNv01();
            pos.AddDrinkByName(ScenarioData.DrinkMilkCoffee, 7);
            pos.WaitForTotalNonZero();
            Assert.That(pos.GetTotalText(), Does.Contain("183.000").Or.Contain("183,000"));
        }

        [Test, Order(131), Property("TcId", "TC-UC05-P04"), Category("Phase4"), Category("UC05"), Category("Positive")]
        public void TC_UC05_P04_Hv1KhongDungDiem_TaoB2()
        {
            ScenarioContext.RequireNotFailed("TC-UC18-P02", "HV1 chưa có 50 điểm");
            var pos = OpenPosAsNv01();
            pos.AttachMember(ScenarioData.Hv1Phone);
            pos.AddDrinkByName(ScenarioData.DrinkMilkCoffee, 2);
            pos.AddDrinkByName(ScenarioData.DrinkPeachTea, 1);
            pos.WaitForTotalNonZero();

            pos.OpenPayModal();
            pos.SelectPaymentMethod("TRANSFER");
            pos.SetConfirmReceived(true);
            pos.ClickConfirmPay();
            Assert.That(pos.WaitForPaymentSuccess(), Is.True);

            ScenarioContext.BillB2 = DbHelper.GetLatestBillCodeByUser(ScenarioData.Nv01Email, "PAID");
            ScenarioContext.Hv1ExpectedPoints = 58;
            Assert.That(DbHelper.GetMemberPoints(ScenarioData.Hv1Phone), Is.EqualTo(58));
        }

        [Test, Order(132), Property("TcId", "TC-UC05-P05"), Category("Phase4"), Category("UC05"), Category("Positive")]
        public void TC_UC05_P05_Hv1Dung20Diem_TaoB3()
        {
            ScenarioContext.RequireNotFailed("TC-UC05-P04", "Chưa tạo B2");
            var pos = OpenPosAsNv01();
            pos.AttachMember(ScenarioData.Hv1Phone);
            pos.AddDrinkByName(ScenarioData.DrinkMilkCoffee, 2);
            pos.AddDrinkByName(ScenarioData.DrinkPeachTea, 1);
            pos.UsePoints(20);
            pos.WaitForTotalNonZero();
            Assert.That(pos.GetTotalText(), Does.Contain("63.700").Or.Contain("63,700"));

            pos.OpenPayModal();
            pos.SelectPaymentMethod("CARD");
            pos.SetConfirmReceived(true);
            pos.ClickConfirmPay();
            Assert.That(pos.WaitForPaymentSuccess(), Is.True);

            ScenarioContext.BillB3 = DbHelper.GetLatestBillCodeByUser(ScenarioData.Nv01Email, "PAID");
            ScenarioContext.Hv1ExpectedPoints = 44;
            Assert.That(DbHelper.GetMemberPoints(ScenarioData.Hv1Phone), Is.EqualTo(44));
        }

        [Test, Order(133), Property("TcId", "TC-UC05-P06"), Category("Phase4"), Category("UC05"), Category("Positive")]
        public void TC_UC05_P06_DangKyNhanhHv3_TaoB4()
        {
            var pos = OpenPosAsNv01();
            Driver.FindElement(By.Id("btnRegisterMember")).Click();
            var modal = Wait.Until(d => d.FindElements(By.CssSelector(".modal.show")).First());
            modal.FindElement(By.CssSelector("input[name='FullName'], #regName")).SendKeys(ScenarioData.Hv3Name);
            modal.FindElement(By.CssSelector("input[name='Phone'], #regPhone")).SendKeys(ScenarioData.Hv3Phone);
            var chk = modal.FindElements(By.CssSelector("input[type='checkbox']")).FirstOrDefault();
            if (chk != null && !chk.Selected) chk.Click();
            modal.FindElement(By.CssSelector("button.btn-primary")).Click();
            Wait.Until(d => pos.GetMemberResultText().Contains(ScenarioData.Hv3Name));

            pos.AddDrinkByName(ScenarioData.DrinkPeachTea, 1);
            pos.AddDrinkByName(ScenarioData.DrinkBlackCoffee, 1);
            pos.WaitForTotalNonZero();
            pos.OpenPayModal();
            pos.EnterCashViaKeypad(100000);
            pos.ClickConfirmPay();
            Assert.That(pos.WaitForPaymentSuccess(), Is.True);

            ScenarioContext.BillB4 = DbHelper.GetLatestBillCodeByUser(ScenarioData.Nv01Email, "PAID");
            ScenarioContext.Hv3Code = DbHelper.GetMemberCode(ScenarioData.Hv3Phone);
            Assert.That(DbHelper.GetMemberPoints(ScenarioData.Hv3Phone), Is.EqualTo(5));
        }

        [Test, Order(134), Property("TcId", "TC-UC05-P07"), Category("Phase4"), Category("UC05"), Category("Positive")]
        public void TC_UC05_P07_BienDungDiem12Diem_TaoB5()
        {
            ScenarioContext.RequireNotFailed("TC-UC05-P05", "Chưa tạo B3");
            var pos = OpenPosAsNv01();
            pos.AttachMember(ScenarioData.Hv1Phone);
            pos.AddDrinkByName(ScenarioData.DrinkBlackCoffee, 1);
            pos.UsePoints(12);
            pos.WaitForTotalNonZero();
            Assert.That(pos.GetTotalText(), Does.Contain("13.000").Or.Contain("13,000"));

            pos.OpenPayModal();
            pos.EnterCashViaKeypad(15000);
            pos.ClickConfirmPay();
            Assert.That(pos.WaitForPaymentSuccess(), Is.True);

            ScenarioContext.BillB5 = DbHelper.GetLatestBillCodeByUser(ScenarioData.Nv01Email, "PAID");
            ScenarioContext.Hv1ExpectedPoints = 33;
            Assert.That(DbHelper.GetMemberPoints(ScenarioData.Hv1Phone), Is.EqualTo(33));
        }

        [Test, Order(135), Property("TcId", "TC-UC05-N01"), Category("Phase4"), Category("UC05"), Category("Negative")]
        public void TC_UC05_N01_GioTrongNhanThuTien()
        {
            var pos = OpenPosAsNv01();
            Assert.That(Driver.FindElement(By.Id("btnPay")).Enabled, Is.False, "Nút Thu tiền phải bị khóa khi giỏ trống");
        }

        [Test, Order(136), Property("TcId", "TC-UC05-N02"), Category("Phase4"), Category("UC05"), Category("Negative")]
        public void TC_UC05_N02_SoLuongKhongHopLe()
        {
            var pos = OpenPosAsNv01();
            var token = Driver.FindElement(By.CssSelector("input[name='__RequestVerificationToken']")).GetAttribute("value");
            var res = ((IJavaScriptExecutor)Driver).ExecuteAsyncScript(@"
                var cb = arguments[arguments.length - 1];
                fetch('/Bills/SaveBill', {
                    method: 'POST',
                    headers: {'Content-Type': 'application/json', 'RequestVerificationToken': arguments[0]},
                    body: JSON.stringify({ isPaid: false, items: [{ drinkId: 1, quantity: 0 }] })
                }).then(r => cb(r.status)).catch(() => cb(500));", token);
            Assert.That(Convert.ToInt32(res), Is.GreaterThanOrEqualTo(400));
        }

        [Test, Order(137), Property("TcId", "TC-UC05-N03"), Category("Phase4"), Category("UC05"), Category("Negative")]
        public void TC_UC05_N03_ThemMonRoiHuyThaoTac()
        {
            var pos = OpenPosAsNv01();
            int before = DbHelper.GetPaidBillCountToday();
            pos.AddDrinkByName(ScenarioData.DrinkBlackCoffee, 1);
            Driver.FindElement(By.Id("btnNew")).Click();
            pos.AcceptAlertIfPresent();
            Assert.Multiple(() =>
            {
                Assert.That(pos.GetCartLineCount(), Is.EqualTo(0));
                Assert.That(DbHelper.GetPaidBillCountToday(), Is.EqualTo(before));
            });
        }

        [Test, Order(138), Property("TcId", "TC-UC05-N04"), Category("Phase4"), Category("UC05"), Category("Negative")]
        public void TC_UC05_N04_Hv1BiKhoaKhongDuocGan()
        {
            DbHelper.ExecuteNonQuery("UPDATE members SET active = 0 WHERE phone = @p", ("@p", ScenarioData.Hv1Phone));
            try
            {
                var pos = OpenPosAsNv01();
                Driver.FindElement(By.Id("memberKey")).SendKeys(ScenarioData.Hv1Phone);
                Driver.FindElement(By.Id("btnAttachMember")).Click();
                Wait.Until(d => !string.IsNullOrWhiteSpace(d.FindElement(By.Id("memberResult")).Text));
                Assert.That(pos.GetMemberResultText(), Does.Contain("khóa").IgnoreCase.Or.Contain("không").IgnoreCase);
            }
            finally
            {
                DbHelper.ExecuteNonQuery("UPDATE members SET active = 1 WHERE phone = @p", ("@p", ScenarioData.Hv1Phone));
            }
        }

        [Test, Order(139), Property("TcId", "TC-UC05-N05"), Category("Phase4"), Category("UC05"), Category("Negative")]
        public void TC_UC05_N05_DungDiemVuotSoDu()
        {
            var pos = OpenPosAsNv01();
            pos.AttachMember(ScenarioData.Hv1Phone);
            pos.AddDrinkByName(ScenarioData.DrinkMilkCoffee, 2);
            pos.UsePoints(500);
            pos.OpenPayModal();
            pos.SelectPaymentMethod("TRANSFER");
            pos.SetConfirmReceived(true);
            pos.ClickConfirmPay();
            Assert.That(pos.WaitForPaymentSuccess(2), Is.False, "Không được thanh toán khi dùng điểm vượt số dư");
        }

        [Test, Order(140), Property("TcId", "TC-UC05-N06"), Category("Phase4"), Category("UC05"), Category("Negative")]
        public void TC_UC05_N06_DungDiemDuoiMucToiThieu()
        {
            var pos = OpenPosAsNv01();
            pos.AttachMember(ScenarioData.Hv1Phone);
            pos.AddDrinkByName(ScenarioData.DrinkMilkCoffee, 2);
            pos.UsePoints(5);
            pos.OpenPayModal();
            pos.SelectPaymentMethod("TRANSFER");
            pos.SetConfirmReceived(true);
            pos.ClickConfirmPay();
            Assert.That(pos.WaitForPaymentSuccess(2), Is.False, "Không được dùng dưới 10 điểm");
        }

        [Test, Order(141), Property("TcId", "TC-UC05-N07"), Category("Phase4"), Category("UC05"), Category("Negative")]
        public void TC_UC05_N07_DungDiemVuotTyLe50PhanTram()
        {
            var pos = OpenPosAsNv01();
            pos.AttachMember(ScenarioData.Hv1Phone);
            pos.AddDrinkByName(ScenarioData.DrinkBlackCoffee, 1);
            pos.UsePoints(15);
            pos.OpenPayModal();
            pos.SelectPaymentMethod("TRANSFER");
            pos.SetConfirmReceived(true);
            pos.ClickConfirmPay();
            Assert.That(pos.WaitForPaymentSuccess(2), Is.False, "Không được dùng điểm vượt 50%");
        }

        [Test, Order(142), Property("TcId", "TC-UC05-N08"), Category("Phase4"), Category("UC05"), Category("Negative")]
        public void TC_UC05_N08_TraCuuKhongCoKhachTuChoiDangKy()
        {
            var pos = OpenPosAsNv01();
            Driver.FindElement(By.Id("memberKey")).SendKeys("0999999999");
            Driver.FindElement(By.Id("btnAttachMember")).Click();
            Wait.Until(d => !string.IsNullOrWhiteSpace(d.FindElement(By.Id("memberResult")).Text));
            Assert.That(pos.GetMemberResultText(), Does.Contain("Không tìm thấy").IgnoreCase.Or.Contain("vãng lai").IgnoreCase);
        }

        [Test, Order(143), Property("TcId", "TC-UC05-N09"), Category("Phase4"), Category("UC05"), Category("Negative")]
        public void TC_UC05_N09_TamNgungKm10KhongApDungKm()
        {
            DbHelper.ExecuteNonQuery("UPDATE promotions SET active = 0 WHERE code = 'KM10'");
            try
            {
                var pos = OpenPosAsNv01();
                pos.AddDrinkByName(ScenarioData.DrinkMilkCoffee, 2);
                pos.AddDrinkByName(ScenarioData.DrinkPeachTea, 1);
                pos.WaitForTotalNonZero();
                Assert.That(pos.GetTotalText(), Does.Contain("93.000").Or.Contain("93,000"));
            }
            finally
            {
                DbHelper.ExecuteNonQuery("UPDATE promotions SET active = 1 WHERE code = 'KM10'");
            }
        }

        // ==================== UC24: THANH TOÁN NHIỀU PHƯƠNG THỨC ====================
        [Test, Order(144), Property("TcId", "TC-UC24-P01"), Category("Phase4"), Category("UC24"), Category("Positive")]
        public void TC_UC24_P01_KiemChungB1TienMat()
        {
            ScenarioContext.Require(!string.IsNullOrEmpty(ScenarioContext.BillB1), "Chưa tạo B1");
            var method = DbHelper.ExecuteScalar("SELECT payment_method FROM bills WHERE code = @c", ("@c", ScenarioContext.BillB1!))?.ToString();
            var cash = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT cash_received FROM bills WHERE code = @c", ("@c", ScenarioContext.BillB1!)));
            Assert.Multiple(() =>
            {
                Assert.That(method, Is.EqualTo("CASH"));
                Assert.That(cash, Is.EqualTo(100000));
            });
        }

        [Test, Order(145), Property("TcId", "TC-UC24-P02"), Category("Phase4"), Category("UC24"), Category("Positive")]
        public void TC_UC24_P02_TienMatDuaDungBangTong()
        {
            var pos = OpenPosAsNv01();
            pos.AddDrinkByName(ScenarioData.DrinkBlackCoffee, 1);
            pos.WaitForTotalNonZero();
            pos.OpenPayModal();
            pos.PayWithExactCash();
            var ok = pos.WaitForPaymentSuccess();
            var extraCode = DbHelper.GetLatestBillCodeByUser(ScenarioData.Nv01Email, "PAID");
            if (!string.IsNullOrEmpty(extraCode) && extraCode != ScenarioContext.BillB5)
            {
                DbHelper.ExecuteNonQuery("DELETE FROM bill_details WHERE bill_id = (SELECT id FROM bills WHERE code = @c); DELETE FROM bills WHERE code = @c;", ("@c", extraCode));
            }
            Assert.That(ok, Is.True);
        }

        [Test, Order(146), Property("TcId", "TC-UC24-P03"), Category("Phase4"), Category("UC24"), Category("Positive")]
        public void TC_UC24_P03_KiemChungB2ChuyenKhoan()
        {
            ScenarioContext.Require(!string.IsNullOrEmpty(ScenarioContext.BillB2), "Chưa tạo B2");
            var method = DbHelper.ExecuteScalar("SELECT payment_method FROM bills WHERE code = @c", ("@c", ScenarioContext.BillB2!))?.ToString();
            Assert.That(method, Is.EqualTo("TRANSFER"));
        }

        [Test, Order(147), Property("TcId", "TC-UC24-P04"), Category("Phase4"), Category("UC24"), Category("Positive")]
        public void TC_UC24_P04_KiemChungB3TheNganHang()
        {
            ScenarioContext.Require(!string.IsNullOrEmpty(ScenarioContext.BillB3), "Chưa tạo B3");
            var method = DbHelper.ExecuteScalar("SELECT payment_method FROM bills WHERE code = @c", ("@c", ScenarioContext.BillB3!))?.ToString();
            Assert.That(method, Is.EqualTo("CARD"));
        }

        [Test, Order(148), Property("TcId", "TC-UC24-N01"), Category("Phase4"), Category("UC24"), Category("Negative")]
        public void TC_UC24_N01_XacNhanKhiChuaDuDieuKien()
        {
            var pos = OpenPosAsNv01();
            pos.AddDrinkByName(ScenarioData.DrinkBlackCoffee, 1);
            pos.WaitForTotalNonZero();
            pos.OpenPayModal();
            Assert.That(pos.IsConfirmPayEnabled(), Is.False, "Nút xác nhận phải bị disable khi chưa nhập tiền / chưa tick xác nhận");
        }

        [Test, Order(149), Property("TcId", "TC-UC24-N02"), Category("Phase4"), Category("UC24"), Category("Negative")]
        public void TC_UC24_N02_TienMatDuaThieu()
        {
            var pos = OpenPosAsNv01();
            pos.AddDrinkByName(ScenarioData.DrinkMilkCoffee, 2);
            pos.AddDrinkByName(ScenarioData.DrinkPeachTea, 1);
            pos.WaitForTotalNonZero();
            pos.OpenPayModal();
            pos.EnterCashViaKeypad(50000);
            Assert.That(pos.IsConfirmPayEnabled(), Is.False, "Không được cho xác nhận khi tiền khách đưa nhỏ hơn tổng");
        }

        [Test, Order(150), Property("TcId", "TC-UC24-N03"), Category("Phase4"), Category("UC24"), Category("Negative")]
        public void TC_UC24_N03_ChuyenKhoanHoacTheChuaTickDaNhanTien()
        {
            var pos = OpenPosAsNv01();
            pos.AddDrinkByName(ScenarioData.DrinkBlackCoffee, 1);
            pos.WaitForTotalNonZero();
            pos.OpenPayModal();
            pos.SelectPaymentMethod("TRANSFER");
            Assert.That(pos.IsConfirmPayEnabled(), Is.False);

            pos.SelectPaymentMethod("CARD");
            Assert.That(pos.IsConfirmPayEnabled(), Is.False);
        }

        [Test, Order(151), Property("TcId", "TC-UC24-N04"), Category("Phase4"), Category("UC24"), Category("Negative")]
        public void TC_UC24_N04_TienKhachDuaSoAmHoacChu()
        {
            var pos = OpenPosAsNv01();
            var token = Driver.FindElement(By.CssSelector("input[name='__RequestVerificationToken']")).GetAttribute("value");
            var res = ((IJavaScriptExecutor)Driver).ExecuteAsyncScript(@"
                var cb = arguments[arguments.length - 1];
                fetch('/Bills/SaveBill', {
                    method: 'POST',
                    headers: {'Content-Type': 'application/json', 'RequestVerificationToken': arguments[0]},
                    body: JSON.stringify({ isPaid: true, paymentMethod: 'CASH', cashReceived: -1000, items: [{ drinkId: 1, quantity: 1 }] })
                }).then(r => cb(r.status)).catch(() => cb(500));", token);
            Assert.That(Convert.ToInt32(res), Is.GreaterThanOrEqualTo(400));
        }
    }
}
