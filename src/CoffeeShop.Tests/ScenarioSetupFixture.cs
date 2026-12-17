using CoffeeShop.Tests.Reporting;
using CoffeeShop.Tests.Scenario;
using CoffeeShop.Tests.Utils;
using NUnit.Framework;

/// <summary>
/// SetUpFixture ở namespace gốc để khởi tạo thu thập và xuất báo cáo PDF đúng 1 lần sau toàn bộ bộ test.
/// </summary>
[SetUpFixture]
public class ScenarioSetupFixture
{
    [OneTimeSetUp]
    public void GlobalSetUp()
    {
        ScenarioBaseline.Initialize();
        ReportCollector.StartRun();
    }

    [OneTimeTearDown]
    public void GlobalTearDown()
    {
        try
        {
            ReportCollector.CompleteRunAndExport();
        }
        finally
        {
            BrowserSession.Shutdown();
        }
    }
}
