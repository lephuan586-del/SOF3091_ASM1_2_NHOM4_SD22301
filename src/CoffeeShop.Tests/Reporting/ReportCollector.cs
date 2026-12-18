using System.Runtime.InteropServices;
using System.Text.Encodings.Web;
using System.Text.Json;
using CoffeeShop.Tests.Config;

namespace CoffeeShop.Tests.Reporting
{
    /// <summary>
    /// Bộ thu thập kết quả an toàn đa luồng cho mỗi lần chạy kiểm thử.
    /// </summary>
    public static class ReportCollector
    {
        private static readonly object SyncLock = new();
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        private static RunResult? _currentRun;
        private static string _rootReportsDir = string.Empty;
        private static string _currentRunDir = string.Empty;

        public static string CurrentRunDir => _currentRunDir;
        public static string RootReportsDir => _rootReportsDir;

        public static string FindSolutionRoot()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "CoffeeShop.sln")) && dir.Parent != null)
            {
                dir = dir.Parent;
            }
            return dir != null && File.Exists(Path.Combine(dir.FullName, "CoffeeShop.sln"))
                ? dir.FullName
                : AppContext.BaseDirectory;
        }

        public static void StartRun()
        {
            lock (SyncLock)
            {
                var now = DateTime.Now;
                var runId = $"Run_{now:yyyyMMdd_HHmmss}";
                var root = FindSolutionRoot();
                _rootReportsDir = Path.Combine(root, "TestReports");
                _currentRunDir = Path.Combine(_rootReportsDir, runId);
                Directory.CreateDirectory(_currentRunDir);
                Directory.CreateDirectory(Path.Combine(_currentRunDir, "Screenshots"));

                var settings = ConfigReader.Settings;
                _currentRun = new RunResult
                {
                    RunId = runId,
                    StartTime = now,
                    BaseUrl = settings.BaseUrl,
                    Browser = settings.Browser + (settings.Headless ? " (Headless)" : " (UI)"),
                    MachineName = Environment.MachineName,
                    OsVersion = RuntimeInformation.OSDescription,
                    FrameworkVersion = $".NET {Environment.Version} / NUnit 3.14"
                };
            }
        }

        public static void Record(TestCaseResultRecord record)
        {
            lock (SyncLock)
            {
                if (_currentRun == null)
                {
                    StartRun();
                }
                // Tránh ghi trùng nếu cùng TC ID
                _currentRun!.Results.RemoveAll(r => string.Equals(r.TcId, record.TcId, StringComparison.OrdinalIgnoreCase));
                _currentRun.Results.Add(record);
            }
        }

        public static void CompleteRunAndExport()
        {
            lock (SyncLock)
            {
                if (_currentRun == null || _currentRun.Results.Count == 0)
                {
                    return;
                }

                _currentRun.EndTime = DateTime.Now;
                _currentRun.DurationMs = Math.Round((_currentRun.EndTime - _currentRun.StartTime).TotalMilliseconds, 2);
                _currentRun.Results = _currentRun.Results.OrderBy(r => r.ExecutionOrder).ToList();

                var resultsJsonPath = Path.Combine(_currentRunDir, "results.json");
                File.WriteAllText(resultsJsonPath, JsonSerializer.Serialize(_currentRun, JsonOptions));

                var historyPath = Path.Combine(_rootReportsDir, "run-history.json");
                var history = LoadHistory(historyPath);

                RunResult? previousRun = null;
                var lastEntry = history.LastOrDefault();
                if (lastEntry != null && File.Exists(lastEntry.ResultsJsonPath))
                {
                    try
                    {
                        previousRun = JsonSerializer.Deserialize<RunResult>(File.ReadAllText(lastEntry.ResultsJsonPath), JsonOptions);
                    }
                    catch
                    {
                        previousRun = null;
                    }
                }

                string pdfPath = Path.Combine(_currentRunDir, $"BaoCaoKiemThu_{_currentRun.RunId}.pdf");
                try
                {
                    PdfReportExporter.ExportPdfReport(_currentRun, _currentRunDir, history, previousRun);
                }
                catch (Exception ex)
                {
                    var logPath = Path.Combine(_currentRunDir, "pdf-error.log");
                    File.WriteAllText(logPath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Lỗi tạo PDF: {ex}");
                    TestContext.Progress.WriteLine($"[PDF ERROR] Không thể tạo báo cáo PDF: {ex.Message}");
                }

                string excelPath = string.Empty;
                try
                {
                    excelPath = ExcelReportExporter.ExportExcelReport(_currentRun, _currentRunDir);
                    TestContext.Progress.WriteLine($"[EXCEL] Báo cáo Excel: {excelPath}");
                }
                catch (Exception ex)
                {
                    var logPath = Path.Combine(_currentRunDir, "excel-error.log");
                    File.WriteAllText(logPath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Lỗi tạo Excel: {ex}");
                    TestContext.Progress.WriteLine($"[EXCEL ERROR] Không thể tạo báo cáo Excel: {ex.Message}");
                }

                history.Add(new RunHistoryEntry
                {
                    RunId = _currentRun.RunId,
                    StartTime = _currentRun.StartTime,
                    EndTime = _currentRun.EndTime,
                    DurationMs = _currentRun.DurationMs,
                    TotalCount = _currentRun.TotalCount,
                    PassCount = _currentRun.PassCount,
                    FailCount = _currentRun.FailCount,
                    SkippedCount = _currentRun.SkippedCount,
                    ManualCount = _currentRun.ManualCount,
                    PassRate = _currentRun.PassRate,
                    PdfPath = pdfPath,
                    ExcelPath = excelPath,
                    ResultsJsonPath = resultsJsonPath,
                    MachineName = _currentRun.MachineName
                });

                File.WriteAllText(historyPath, JsonSerializer.Serialize(history, JsonOptions));
            }
        }

        private static List<RunHistoryEntry> LoadHistory(string historyPath)
        {
            if (!File.Exists(historyPath))
            {
                return new List<RunHistoryEntry>();
            }
            try
            {
                return JsonSerializer.Deserialize<List<RunHistoryEntry>>(File.ReadAllText(historyPath), JsonOptions)
                       ?? new List<RunHistoryEntry>();
            }
            catch
            {
                return new List<RunHistoryEntry>();
            }
        }
    }
}
