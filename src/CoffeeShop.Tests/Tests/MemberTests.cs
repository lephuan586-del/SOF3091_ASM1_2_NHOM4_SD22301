using CoffeeShop.Tests.Base;
using CoffeeShop.Tests.Pages;
using CoffeeShop.Tests.TestData;
using NUnit.Framework;

namespace CoffeeShop.Tests.Tests
{
    [TestFixture]
    [Category("Members")]
    [Category("Legacy")]
    [Explicit("Legacy test - tách khỏi bộ 202 TC theo kịch bản")]
    public class MemberTests : BaseTest
    {
        public static IEnumerable<TestCaseData> GetMemberTestData()
        {
            foreach (var tc in JsonDataLoader.Load<MemberTestCase>("member-data.json"))
            {
                yield return new TestCaseData(tc).SetName($"CaKiemThu_{tc.Name}");
            }
        }

        [Test, TestCaseSource(nameof(GetMemberTestData))]
        public void HoiVien_DangKy_DataDriven(MemberTestCase testCase)
        {
            var loginPage = new LoginPage(Driver, Wait);
            loginPage.Open(Settings.BaseUrl);
            loginPage.LoginAsEmployee(Settings.StaffEmail, Settings.StaffPassword);

            var membersPage = new MembersPage(Driver, Wait);
            membersPage.OpenRegister(Settings.BaseUrl);

            var unique = DateTime.Now.ToString("HHmmssfff");
            var phone = testCase.Phone == "AUTO_UNIQUE_PHONE" ? $"03{unique[..8]}" : testCase.Phone;
            var fullName = testCase.ExpectedOutcome == "success" ? $"{testCase.FullName} {unique}" : testCase.FullName;

            membersPage.FillRegisterForm(fullName, phone, testCase.Email, testCase.Consent);

            if (testCase.ExpectedOutcome == "success")
            {
                Assert.Multiple(() =>
                {
                    Assert.That(membersPage.CurrentUrl, Does.Contain("/Members/Lookup"));
                    Assert.That(membersPage.IsMemberFound(), Is.True);
                    Assert.That(membersPage.GetFoundMemberHeader(), Does.Contain(fullName));
                });
            }
            else
            {
                Assert.That(membersPage.GetAnyValidationError(), Does.Contain(testCase.ExpectedMessage));
            }
        }

        [Test]
        public void HoiVien_TraCuuSuaVaXemLichSu_ThanhCong()
        {
            var unique = DateTime.Now.ToString("HHmmssfff");
            var phone = $"05{unique[..8]}";
            var fullName = $"Hoi Vien {unique}";
            var updatedName = $"Hoi Vien Sua {unique}";

            var loginPage = new LoginPage(Driver, Wait);
            loginPage.Open(Settings.BaseUrl);
            loginPage.LoginAsEmployee(Settings.StaffEmail, Settings.StaffPassword);

            var membersPage = new MembersPage(Driver, Wait);
            membersPage.OpenRegister(Settings.BaseUrl);
            membersPage.FillRegisterForm(fullName, phone, $"hv_{unique}@domixi.com", consent: true);

            membersPage.OpenLookup(Settings.BaseUrl);
            membersPage.Lookup(phone);
            Assert.That(membersPage.GetFoundMemberHeader(), Does.Contain(fullName));

            membersPage.GoToEditFromLookup();
            membersPage.FillEditForm(updatedName, phone, $"hv_edit_{unique}@domixi.com");
            Assert.That(membersPage.GetFoundMemberHeader(), Does.Contain(updatedName));

            membersPage.GoToHistoryFromLookup();
            Assert.That(membersPage.CurrentUrl, Does.Contain("/Members/History/"));
        }

        [Test]
        public void QuyTacDiem_XemVaCapNhat_ThanhCong()
        {
            var loginPage = new LoginPage(Driver, Wait);
            loginPage.Open(Settings.BaseUrl);
            loginPage.LoginAsManager(Settings.ManagerEmail, Settings.ManagerPassword);

            var pointRulesPage = new PointRulesPage(Driver, Wait);
            pointRulesPage.Open(Settings.BaseUrl);
            Assert.That(pointRulesPage.IsLoaded(), Is.True);

            var originalSpend = pointRulesPage.GetSpendPerPoint();
            pointRulesPage.UpdateRules("12000", "1000", "10", "50");
            Assert.That(pointRulesPage.GetSpendPerPoint(), Is.EqualTo("12000"));

            // Khôi phục lại giá trị ban đầu
            pointRulesPage.UpdateRules(originalSpend, "1000", "10", "50");
            Assert.That(pointRulesPage.GetSpendPerPoint(), Is.EqualTo(originalSpend));
        }
    }
}
