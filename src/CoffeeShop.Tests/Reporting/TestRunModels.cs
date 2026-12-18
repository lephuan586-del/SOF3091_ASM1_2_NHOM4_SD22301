namespace CoffeeShop.Tests.Reporting
{
    public class TestCaseResultRecord
    {
        public int ExecutionOrder { get; set; }
        public string TcId { get; set; } = string.Empty;
        public int Phase { get; set; }
        public string UseCase { get; set; } = string.Empty;
        public string Flow { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ExpectedResult { get; set; } = string.Empty;
        public string ActualResult { get; set; } = string.Empty;
        public string Status { get; set; } = "PASS"; // PASS | FAIL | SKIPPED | MANUAL
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public double DurationMs { get; set; }
        public string? ScreenshotPath { get; set; }
    }

    public class RunResult
    {
        public string RunId { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public double DurationMs { get; set; }
        public string BaseUrl { get; set; } = string.Empty;
        public string Browser { get; set; } = string.Empty;
        public string MachineName { get; set; } = string.Empty;
        public string OsVersion { get; set; } = string.Empty;
        public string FrameworkVersion { get; set; } = string.Empty;
        public List<TestCaseResultRecord> Results { get; set; } = new();

        public int TotalCount => Results.Count;
        public int PassCount => Results.Count(r => r.Status == "PASS");
        public int FailCount => Results.Count(r => r.Status == "FAIL");
        public int SkippedCount => Results.Count(r => r.Status == "SKIPPED");
        public int ManualCount => Results.Count(r => r.Status == "MANUAL");
        public double PassRate => TotalCount == 0 ? 0 : Math.Round(PassCount * 100.0 / TotalCount, 2);
    }

    public class RunHistoryEntry
    {
        public string RunId { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public double DurationMs { get; set; }
        public int TotalCount { get; set; }
        public int PassCount { get; set; }
        public int FailCount { get; set; }
        public int SkippedCount { get; set; }
        public int ManualCount { get; set; }
        public double PassRate { get; set; }
        public string PdfPath { get; set; } = string.Empty;
        public string ExcelPath { get; set; } = string.Empty;
        public string ResultsJsonPath { get; set; } = string.Empty;
        public string MachineName { get; set; } = string.Empty;
    }
}
