using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using CoffeeShop.Tests.Config;
using CoffeeShop.Tests.Reporting;
using CoffeeShop.Tests.Scenario;
using CoffeeShop.Tests.Utils;

namespace CoffeeShop.Tests.Base
{
    public abstract class BaseTest
    {
        protected IWebDriver Driver { get; private set; } = null!;
        protected WebDriverWait Wait { get; private set; } = null!;
        protected TestSettings Settings { get; private set; } = null!;
        private DateTime _testStartTime;

        [SetUp]
        public virtual void SetUp()
        {
            _testStartTime = DateTime.Now;
            TestContext.Progress.WriteLine($"[{_testStartTime:HH:mm:ss}] START {TestContext.CurrentContext.Test.Name}");

            Settings = ConfigReader.Settings;

            var options = new ChromeOptions();
            if (Settings.Headless)
            {
                options.AddArgument("--headless=new");
                options.AddArgument("--no-sandbox");
                options.AddArgument("--disable-dev-shm-usage");
                options.AddArgument("--disable-gpu");
            }
            options.AddArgument("--incognito");
            options.AddArgument("--disable-notifications");
            options.AddArgument("--disable-features=PasswordLeakDetection");
            options.AddArgument("--window-size=1920,1080");
            options.AddUserProfilePreference("credentials_enable_service", false);
            options.AddUserProfilePreference("profile.password_manager_enabled", false);
            options.AddUserProfilePreference("profile.password_manager_leak_detection", false);

            Driver = new ChromeDriver(options);
            Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(Settings.TimeoutSeconds));
            Wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
        }

        [TearDown]
        public virtual void TearDown()
        {
            var endTime = DateTime.Now;
            string? screenshotPath = null;

            try
            {
                var result = TestContext.CurrentContext.Result;
                var outcome = result.Outcome.Status;
                var statusLabel = outcome switch
                {
                    TestStatus.Passed => "PASS",
                    TestStatus.Skipped => "SKIPPED",
                    TestStatus.Inconclusive => "SKIPPED",
                    _ => "FAIL"
                };

                TestContext.Progress.WriteLine($"[{endTime:HH:mm:ss}] {statusLabel} {TestContext.CurrentContext.Test.Name}");

                if (outcome == TestStatus.Failed && Driver != null)
                {
                    screenshotPath = ScreenshotHelper.CaptureScreenshot(Driver, TestContext.CurrentContext.Test.Name);
                    if (!string.IsNullOrEmpty(screenshotPath) && File.Exists(screenshotPath))
                    {
                        TestContext.AddTestAttachment(screenshotPath, "Screenshot chup khi test that bai");
                    }
                }

                // Ghi nhận kết quả vào ReportCollector nếu là test case thuộc kịch bản 202 TC
                var tcId = TestContext.CurrentContext.Test.Properties.Get("TcId")?.ToString();
                if (!string.IsNullOrEmpty(tcId))
                {
                    var item = ScenarioCatalog.Get(tcId);
                    var isManual = item.IsManual ||
                                   string.Equals(TestContext.CurrentContext.Test.Properties.Get("Manual")?.ToString(), "true", StringComparison.OrdinalIgnoreCase);

                    if (statusLabel == "FAIL")
                    {
                        ScenarioContext.MarkFailed(tcId);
                    }

                    var finalStatus = isManual ? "MANUAL" : statusLabel;
                    var actual = outcome == TestStatus.Passed
                        ? item.ExpectedResult
                        : (result.Message ?? "Không có thông tin chi tiết");

                    if (isManual && !string.IsNullOrEmpty(item.ManualReason))
                    {
                        actual = item.ManualReason;
                    }

                    ReportCollector.Record(new TestCaseResultRecord
                    {
                        ExecutionOrder = item.ExecutionOrder,
                        TcId = item.TcId,
                        Phase = item.Phase,
                        UseCase = item.UseCase,
                        Flow = item.Flow,
                        Description = item.Description,
                        ExpectedResult = item.ExpectedResult,
                        ActualResult = actual,
                        Status = finalStatus,
                        StartTime = _testStartTime,
                        EndTime = endTime,
                        DurationMs = Math.Round((endTime - _testStartTime).TotalMilliseconds, 2),
                        ScreenshotPath = screenshotPath
                    });
                }
            }
            catch (Exception ex)
            {
                TestContext.Progress.WriteLine($"Loi trong TearDown: {ex.Message}");
            }
            finally
            {
                try
                {
                    Driver?.Quit();
                    Driver?.Dispose();
                }
                catch
                {
                    // Ignore driver cleanup errors
                }
            }
        }
    }
}
