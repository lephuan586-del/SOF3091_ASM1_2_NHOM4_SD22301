using CoffeeShop.Tests.Reporting;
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
        ReportCollector.StartRun();
    }

    [OneTimeTearDown]
    public void GlobalTearDown()
    {
        ReportCollector.CompleteRunAndExport();
    }
}
