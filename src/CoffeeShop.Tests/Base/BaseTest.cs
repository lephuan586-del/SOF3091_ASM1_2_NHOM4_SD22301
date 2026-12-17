using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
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
        private bool _ownsDriver;

        [SetUp]
        public virtual void SetUp()
        {
            _testStartTime = DateTime.Now;
            Settings = ConfigReader.Settings;
            var tcId = TestContext.CurrentContext.Test.Properties.Get("TcId")?.ToString();
            var phase = tcId == null ? "-" : ScenarioCatalog.Get(tcId).Phase.ToString();
            TestContext.Progress.WriteLine($"[{_testStartTime:HH:mm:ss}] START phase={phase} {TestContext.CurrentContext.Test.Name}");

            Driver = BrowserSession.GetDriver(Settings);
            _ownsDriver = !Settings.ReuseBrowser;
            Wait = CreateWait();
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

                var durationMs = Math.Round((endTime - _testStartTime).TotalMilliseconds, 2);
                var tcIdForLog = TestContext.CurrentContext.Test.Properties.Get("TcId")?.ToString();
                var phaseForLog = tcIdForLog == null ? "-" : ScenarioCatalog.Get(tcIdForLog).Phase.ToString();
                TestContext.Progress.WriteLine($"[{endTime:HH:mm:ss}] {statusLabel} phase={phaseForLog} durationMs={durationMs} {TestContext.CurrentContext.Test.Name}");

                if (outcome == TestStatus.Failed && EnsureDriverAlive())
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
                        DurationMs = durationMs,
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
                    if (_ownsDriver)
                    {
                        Driver?.Quit();
                        Driver?.Dispose();
                    }
                    else
                    {
                        BrowserSession.CleanupAfterTest(Settings);
                        if (Settings.SlowTestRecycleBrowserMs > 0 &&
                            (DateTime.Now - _testStartTime).TotalMilliseconds > Settings.SlowTestRecycleBrowserMs)
                        {
                            TestContext.Progress.WriteLine($"Test cham bat thuong ({(DateTime.Now - _testStartTime).TotalSeconds:N0}s), khoi dong lai trinh duyet cho test tiep theo");
                            BrowserSession.Invalidate();
                        }
                    }
                }
                catch
                {
                    // Ignore driver cleanup errors
                }
            }
        }

        /// <summary>
        /// Click nút submit GET form rồi chờ URL đổi sang trang kết quả,
        /// tránh đọc DOM cũ trong lúc trình duyệt đang điều hướng.
        /// </summary>
        protected void ClickAndWaitForNavigation(By buttonLocator)
        {
            var urlBefore = Driver.Url;
            Driver.FindElement(buttonLocator).Click();
            try
            {
                Wait.Until(d => d.Url != urlBefore);
            }
            catch (WebDriverTimeoutException)
            {
                // URL không đổi (submit trùng tham số) - trang vẫn reload, đọc tiếp.
            }
        }

        private WebDriverWait CreateWait()
        {
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(Settings.TimeoutSeconds))
            {
                PollingInterval = TimeSpan.FromMilliseconds(Settings.PollingIntervalMs)
            };
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException), typeof(UnknownErrorException));
            return wait;
        }

        private bool EnsureDriverAlive()
        {
            try
            {
                _ = Driver.Title;
                return true;
            }
            catch (Exception ex) when (ex is WebDriverException || ex is InvalidOperationException)
            {
                if (!Settings.ReuseBrowser) return false;
                try
                {
                    Driver = BrowserSession.GetDriver(Settings);
                    Wait = CreateWait();
                    return true;
                }
                catch (Exception recreateEx)
                {
                    TestContext.Progress.WriteLine($"Khong the khoi phuc driver: {recreateEx.Message}");
                    return false;
                }
            }
        }
    }
}
