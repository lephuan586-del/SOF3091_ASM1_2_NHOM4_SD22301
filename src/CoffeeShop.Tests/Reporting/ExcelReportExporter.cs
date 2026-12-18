using System.Text;
using System.Text.Json;
using ClosedXML.Excel;
using CoffeeShop.Tests.Config;
using CoffeeShop.Tests.Scenario;

namespace CoffeeShop.Tests.Reporting
{
    /// <summary>
    /// Xuất báo cáo kiểm thử dạng Excel (.xlsx) theo mẫu TestCase_CoffeeShop.xlsx
    /// bằng ClosedXML. Sheet "TestCase" giữ nguyên mẫu; có thể thêm "Tổng hợp" và "Bug".
    /// Lỗi xuất Excel không bao giờ ảnh hưởng PDF/results.json/run-history.
    /// </summary>
    public static class ExcelReportExporter
    {
        private const string SheetName = "TestCase";
        private const int FirstDataRow = 10;
        private const int TemplateLastRow = 69;
        private const int MaxCellLength = 1500;

        /// <summary>Xuất Excel cho một lần chạy và trả về đường dẫn file .xlsx.</summary>
        public static string ExportExcelReport(RunResult run, string outputFolder)
        {
            Directory.CreateDirectory(outputFolder);
            var excelPath = Path.Combine(outputFolder, $"TestCase_CoffeeShop_KetQua_{run.RunId}.xlsx");
            BuildWorkbook(run, outputFolder, excelPath);
            CopyLatest(excelPath);
            return excelPath;
        }

        /// <summary>
        /// Xuất lại Excel từ file results.json của một lần chạy trước đó,
        /// không cần chạy lại bộ test.
        /// </summary>
        /// <param name="resultsJsonPath">Đường dẫn tới results.json.</param>
        /// <param name="outputFolder">Thư mục xuất file; mặc định là thư mục chứa results.json.</param>
        public static string ExportFromResultsJson(string resultsJsonPath, string? outputFolder = null)
        {
            var json = File.ReadAllText(resultsJsonPath);
            var run = JsonSerializer.Deserialize<RunResult>(json)
                      ?? throw new InvalidDataException($"Không đọc được RunResult từ {resultsJsonPath}");
            var folder = string.IsNullOrWhiteSpace(outputFolder)
                ? Path.GetDirectoryName(Path.GetFullPath(resultsJsonPath))!
                : outputFolder;
            Directory.CreateDirectory(folder);
            var excelPath = Path.Combine(folder, $"TestCase_CoffeeShop_KetQua_{run.RunId}.xlsx");
            BuildWorkbook(run, folder, excelPath);
            CopyLatest(excelPath);
            return excelPath;
        }

        private static void BuildWorkbook(RunResult run, string runDir, string excelPath)
        {
            var templatePath = ResolveTemplatePath();
            using var wb = File.Exists(templatePath)
                ? new XLWorkbook(templatePath)
                : CreateTemplateWorkbook();

            var ws = wb.Worksheet(SheetName);
            var report = ConfigReader.Report;

            FillHeaderBlock(ws, run);

            var rows = BuildRows(run, report.IncludeNotRun);
            var lastRow = FirstDataRow + rows.Count - 1;

            EnsureDataRows(ws, lastRow);
            FillDataRows(ws, rows);
            ApplyRowHeights(ws, rows);
            ExtendValidationAndConditionalFormat(ws, lastRow);

            if (report.IncludeSummarySheets)
            {
                BuildSummarySheet(wb, SheetName, rows, lastRow);
                BuildBugSheet(wb, rows);
            }

            // Ép Excel tính lại công thức khi mở file.
            try { wb.RecalculateAllFormulas(); } catch { /* bỏ qua nếu không có công thức */ }

            wb.SaveAs(excelPath);

            // ClosedXML giữ nguyên <dimension> của template; sửa lại cho đúng vùng dữ liệu.
            try { FixSheetDimension(excelPath, SheetName, $"A2:J{lastRow}"); } catch { }
        }

        /// <summary>
        /// Vá thẻ &lt;dimension&gt; của một sheet trong file .xlsx (ClosedXML đôi khi giữ
        /// dimension cũ của template, khiến file có vùng khai báo nhỏ hơn dữ liệu thật).
        /// </summary>
        private static void FixSheetDimension(string excelPath, string sheetName, string correctRef)
        {
            using var archive = System.IO.Compression.ZipFile.Open(excelPath, System.IO.Compression.ZipArchiveMode.Update);

            var workbookEntry = archive.GetEntry("xl/workbook.xml");
            var relsEntry = archive.GetEntry("xl/_rels/workbook.xml.rels");
            if (workbookEntry == null || relsEntry == null) return;

            string ReadEntry(System.IO.Compression.ZipArchiveEntry e)
            {
                using var sr = new StreamReader(e.Open());
                return sr.ReadToEnd();
            }

            var workbookXml = ReadEntry(workbookEntry);
            var sheetMatch = System.Text.RegularExpressions.Regex.Match(
                workbookXml, $"<(?:\\w+:)?sheet\\b[^>]*name=\"{System.Text.RegularExpressions.Regex.Escape(sheetName)}\"[^>]*r:id=\"(rId\\d+)\"");
            if (!sheetMatch.Success)
            {
                // Thử thứ tự thuộc tính ngược lại.
                sheetMatch = System.Text.RegularExpressions.Regex.Match(
                    workbookXml, $"<(?:\\w+:)?sheet\\b[^>]*r:id=\"(rId\\d+)\"[^>]*name=\"{System.Text.RegularExpressions.Regex.Escape(sheetName)}\"");
            }
            if (!sheetMatch.Success) return;

            var relsXml = ReadEntry(relsEntry);
            var relMatch = System.Text.RegularExpressions.Regex.Match(
                relsXml, $"<(?:\\w+:)?Relationship\\b[^>]*Id=\"{sheetMatch.Groups[1].Value}\"[^>]*Target=\"([^\"]+)\"");
            if (!relMatch.Success)
            {
                relMatch = System.Text.RegularExpressions.Regex.Match(
                    relsXml, $"<(?:\\w+:)?Relationship\\b[^>]*Target=\"([^\"]+)\"[^>]*Id=\"{sheetMatch.Groups[1].Value}\"");
            }
            if (!relMatch.Success) return;

            // Target trong rels tương đối với xl/ (ví dụ "worksheets/sheet1.xml").
            var target = relMatch.Groups[1].Value.TrimStart('/');
            if (!target.StartsWith("xl/", StringComparison.OrdinalIgnoreCase))
                target = "xl/" + target;

            var sheetEntry = archive.GetEntry(target);
            if (sheetEntry == null) return;

            var xml = ReadEntry(sheetEntry);
            var fixedXml = System.Text.RegularExpressions.Regex.Replace(
                xml, "<(\\w+:)?dimension ref=\"[^\"]*\"",
                m => $"<{m.Groups[1].Value}dimension ref=\"{correctRef}\"");
            if (fixedXml == xml) return;

            sheetEntry.Delete();
            var newEntry = archive.CreateEntry(target);
            using var sw = new StreamWriter(newEntry.Open());
            sw.Write(fixedXml);
        }

        // ==================== Dòng dữ liệu ====================

        private sealed record DataRow(
            string TcId, string Scenario, string TestCase, string PreCondition, string Steps,
            string TestData, string Expected, string Actual, string Status, string? ScreenshotPath);

        private static List<DataRow> BuildRows(RunResult run, bool includeNotRun)
        {
            var resultByTc = run.Results
                .GroupBy(r => r.TcId, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

            IEnumerable<ScenarioItem> items;
            if (includeNotRun)
            {
                items = ScenarioCatalog.All;
            }
            else
            {
                items = run.Results
                    .OrderBy(r => r.ExecutionOrder)
                    .Select(r => ScenarioCatalog.All.FirstOrDefault(a =>
                        string.Equals(a.TcId, r.TcId, StringComparison.OrdinalIgnoreCase)))
                    .Where(a => a != null)
                    .Cast<ScenarioItem>();
            }

            var rows = new List<DataRow>();
            foreach (var item in items.OrderBy(i => i.ExecutionOrder))
            {
                var detail = ScenarioDetails.Get(item.TcId);
                var scenarioName = ScenarioDetails.GetScenarioName(item.TcId);
                if (!resultByTc.TryGetValue(item.TcId, out var rec))
                {
                    rows.Add(new DataRow(
                        item.TcId, scenarioName, item.Description,
                        detail?.PreCondition ?? string.Empty, detail?.Steps ?? string.Empty,
                        detail?.TestData ?? string.Empty, item.ExpectedResult,
                        "Không chạy trong lần này", "N/A", null));
                    continue;
                }

                rows.Add(new DataRow(
                    item.TcId, scenarioName, item.Description,
                    detail?.PreCondition ?? string.Empty, detail?.Steps ?? string.Empty,
                    detail?.TestData ?? string.Empty, item.ExpectedResult,
                    BuildActualResult(rec), MapStatus(rec.Status), rec.ScreenshotPath));
            }
            return rows;
        }

        private static string MapStatus(string status) => status switch
        {
            "PASS" => "PASS",
            "FAIL" => "FAIL",
            "SKIPPED" => "BLOCKED",
            "MANUAL" => "N/A",
            _ => "N/A"
        };

        private static string DurationText(double durationMs)
        {
            var ts = TimeSpan.FromMilliseconds(Math.Max(0, durationMs));
            return $"(Thời gian: {(int)ts.TotalMinutes:D2}:{ts.Seconds:D2}.{ts.Milliseconds:D3})";
        }

        private static string BuildActualResult(TestCaseResultRecord rec)
        {
            switch (rec.Status)
            {
                case "PASS":
                case "SKIPPED":
                    return Truncate(rec.ActualResult) + "\n" + DurationText(rec.DurationMs);

                case "MANUAL":
                    return Truncate(rec.ActualResult);

                case "FAIL":
                default:
                {
                    var sb = new StringBuilder();
                    sb.Append(SummarizeFailure(rec.ActualResult));
                    if (!string.IsNullOrWhiteSpace(rec.ScreenshotPath) && File.Exists(rec.ScreenshotPath))
                    {
                        sb.Append("\nẢnh lỗi: Screenshots/").Append(Path.GetFileName(rec.ScreenshotPath));
                    }
                    sb.Append('\n').Append(DurationText(rec.DurationMs));
                    return Truncate(sb.ToString());
                }
            }
        }

        /// <summary>Tóm tắt thông điệp lỗi NUnit: bỏ stack trace, rút gọn lỗi thường gặp.</summary>
        private static string SummarizeFailure(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return "Test thất bại (không có thông tin chi tiết)";

            var lines = raw.Replace("\r\n", "\n").Split('\n')
                .Select(l => l.TrimEnd())
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .Where(l => !l.StartsWith("at ", StringComparison.Ordinal) &&
                            !l.StartsWith("Stack Trace", StringComparison.OrdinalIgnoreCase) &&
                            !l.StartsWith("TearDown", StringComparison.OrdinalIgnoreCase) &&
                            !l.StartsWith("TestContext", StringComparison.Ordinal))
                .ToList();

            var text = string.Join("\n", lines).Trim();

            if (text.Contains("Unable to locate element", StringComparison.OrdinalIgnoreCase) ||
                text.Contains("no such element", StringComparison.OrdinalIgnoreCase))
            {
                var locator = ExtractLocator(text);
                text = $"Không tìm thấy phần tử trên trang{(locator.Length > 0 ? $": {locator}" : string.Empty)}";
            }
            else if (text.Contains("Timed out", StringComparison.OrdinalIgnoreCase) ||
                     text.Contains("WebDriverTimeout", StringComparison.OrdinalIgnoreCase) ||
                     text.Contains("timeout", StringComparison.OrdinalIgnoreCase))
            {
                text = "Hết thời gian chờ: " + FirstMeaningfulLine(text);
            }

            if (text.Length > 600) text = text[..600].TrimEnd() + "…";
            return text;
        }

        private static string ExtractLocator(string text)
        {
            var start = text.IndexOf("Unable to locate element", StringComparison.OrdinalIgnoreCase);
            if (start < 0) start = text.IndexOf("no such element", StringComparison.OrdinalIgnoreCase);
            if (start < 0) return string.Empty;
            var snippet = text[start..];
            var braceEnd = snippet.IndexOf('}');
            if (braceEnd > 0) snippet = snippet[..(braceEnd + 1)];
            return snippet.Length > 160 ? snippet[..160] + "…" : snippet;
        }

        private static string FirstMeaningfulLine(string text)
        {
            var line = text.Split('\n').FirstOrDefault(l => l.Length > 10) ?? text;
            return line.Length > 300 ? line[..300] + "…" : line;
        }

        private static string Truncate(string? text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            return text.Length > MaxCellLength ? text[..MaxCellLength] : text;
        }

        // ==================== Sheet TestCase ====================

        private static void FillHeaderBlock(IXLWorksheet ws, RunResult run)
        {
            var report = ConfigReader.Report;
            ws.Cell("B2").Value = report.ProjectName;
            ws.Cell("B3").Value = $"Toàn bộ hệ thống DoMixi Drink ({ScenarioCatalog.All.Count} test case, 8 giai đoạn)";
            ws.Cell("B4").Value = report.ReferenceDocument;
            ws.Cell("B5").Value = report.CreatedBy;
            ws.Cell("B6").Value = run.StartTime.Date;
            ws.Cell("B6").Style.DateFormat.Format = "dd/MM/yyyy";
            ws.Cell("B7").Value = (run.EndTime == default ? run.StartTime : run.EndTime).Date;
            ws.Cell("B7").Style.DateFormat.Format = "dd/MM/yyyy";

            // Vùng gộp E2:G7: logo.png nếu có, ngược lại tóm tắt lần chạy.
            var logoPath = ResolveLogoPath();
            if (logoPath != null)
            {
                try
                {
                    var pic = ws.AddPicture(logoPath);
                    pic.MoveTo(ws.Cell("E2"));
                    pic.WithSize((int)(ws.Column(5).Width * 7.5), 110);
                    return;
                }
                catch { /* lỗi ảnh không chặn xuất Excel */ }
            }

            var summary = new StringBuilder();
            summary.Append($"Run ID: {run.RunId}\n");
            summary.Append($"Thời điểm chạy: {run.StartTime:dd/MM/yyyy HH:mm:ss}\n");
            summary.Append($"Tổng: {run.TotalCount} | PASS: {run.PassCount} | FAIL: {run.FailCount} | BLOCKED: {run.SkippedCount} | N/A: {run.ManualCount}\n");
            summary.Append($"Tỷ lệ PASS: {run.PassRate:0.##}%\n");
            summary.Append($"Thời lượng: {FormatDuration(run.DurationMs)}\n");
            summary.Append($"Trình duyệt: {run.Browser}\n");
            summary.Append($"Máy: {run.MachineName}");

            var cell = ws.Cell("E2");
            cell.Value = summary.ToString();
            cell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
            cell.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Top);
            cell.Style.Alignment.WrapText = true;
            cell.Style.Font.FontName = "Arial";
            cell.Style.Font.FontSize = 10;
            cell.Style.Font.FontColor = XLColor.Black;
        }

        private static void FillDataRows(IXLWorksheet ws, List<DataRow> rows)
        {
            for (var i = 0; i < rows.Count; i++)
            {
                var r = FirstDataRow + i;
                var row = rows[i];
                var detail = ScenarioDetails.Get(row.TcId);
                SetText(ws.Cell(r, 1), row.TcId);
                SetText(ws.Cell(r, 2), row.Scenario);
                SetText(ws.Cell(r, 3), row.TestCase);
                SetText(ws.Cell(r, 4), row.PreCondition);
                SetText(ws.Cell(r, 5), row.Steps);
                SetText(ws.Cell(r, 6), row.TestData);
                SetText(ws.Cell(r, 7), row.Expected);
                SetText(ws.Cell(r, 8), detail?.PostCondition ?? string.Empty);
                SetText(ws.Cell(r, 9), row.Actual);
                SetText(ws.Cell(r, 10), row.Status);

                // Hyperlink tương đối tới ảnh lỗi nếu có (tùy chọn, không bắt buộc).
                if (row.Status == "FAIL" && !string.IsNullOrWhiteSpace(row.ScreenshotPath) && File.Exists(row.ScreenshotPath))
                {
                    try
                    {
                        var link = ws.Cell(r, 9).CreateHyperlink();
                        link.ExternalAddress = new Uri("Screenshots/" + Path.GetFileName(row.ScreenshotPath), UriKind.Relative);
                    }
                    catch { /* hyperlink là tùy chọn */ }
                }
            }
        }

        private static void SetText(IXLCell cell, string? value)
        {
            var text = Truncate(value);
            // SetValue(XLCellValue) ép kiểu text: Excel không hiểu nhầm chuỗi bắt đầu
            // bằng = + - @ là công thức.
            cell.SetValue(XLCellValue.FromObject(text));
        }

        private static void SetHeaderStyle(IXLCell cell, bool italic = false, int fontSize = 10)
        {
            cell.Style.Fill.SetBackgroundColor(XLColor.FromHtml("#0B2A5B"));
            cell.Style.Font.Bold = true;
            cell.Style.Font.Italic = italic;
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Font.FontName = "Arial";
            cell.Style.Font.FontSize = fontSize;
            cell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            cell.Style.Alignment.WrapText = true;
        }

        private static void EnsureDataRows(IXLWorksheet ws, int lastRow)
        {
            if (lastRow <= TemplateLastRow) return;

            // Mẫu chỉ có sẵn định dạng tới hàng 69: sao chép style của hàng 69 cho các hàng mới.
            var templateStyles = Enumerable.Range(1, 10)
                .Select(c => ws.Cell(TemplateLastRow, c).Style)
                .ToList();
            for (var r = TemplateLastRow + 1; r <= lastRow; r++)
            {
                for (var c = 1; c <= 10; c++)
                {
                    ws.Cell(r, c).Style = templateStyles[c - 1];
                }
            }
        }

        private static void ApplyRowHeights(IXLWorksheet ws, List<DataRow> rows)
        {
            var colWidths = new Dictionary<int, double>
            {
                [1] = 22, [2] = 24, [3] = 30, [4] = 28, [5] = 36,
                [6] = 26, [7] = 34, [8] = 22, [9] = 22, [10] = 14
            };

            for (var i = 0; i < rows.Count; i++)
            {
                var r = FirstDataRow + i;
                var row = rows[i];
                var texts = new[] { row.TcId, row.Scenario, row.TestCase, row.PreCondition, row.Steps,
                                    row.TestData, row.Expected,
                                    ScenarioDetails.Get(row.TcId)?.PostCondition ?? string.Empty,
                                    row.Actual, row.Status };
                var maxLines = 1;
                for (var c = 0; c < texts.Length; c++)
                {
                    var est = EstimateLines(texts[c] ?? string.Empty, colWidths[c + 1]);
                    if (est > maxLines) maxLines = est;
                }
                ws.Row(r).Height = Math.Clamp(maxLines * 13 + 6, 32, 200);
            }
        }

        /// <summary>Ước lượng số dòng hiển thị: theo ký tự \n và độ rộng cột.</summary>
        private static int EstimateLines(string text, double colWidth)
        {
            if (string.IsNullOrEmpty(text)) return 1;
            var charsPerLine = Math.Max(8, colWidth); // xấp xỉ số ký tự vừa 1 dòng
            var total = 0;
            foreach (var seg in text.Split('\n'))
            {
                var w = 0;
                foreach (var ch in seg)
                {
                    w += ch > 0x2E7F ? 2 : 1; // ký tự rộng (CJK) tính gấp đôi
                    if (w >= charsPerLine) { total++; w = 0; }
                }
                total++;
            }
            return Math.Max(1, total);
        }

        private static void ExtendValidationAndConditionalFormat(IXLWorksheet ws, int lastRow)
        {
            if (lastRow <= TemplateLastRow) return;

            // Mở rộng data validation danh sách trạng thái cho các hàng mới.
            try
            {
                var dv = ws.Range($"J{TemplateLastRow + 1}:J{lastRow}").CreateDataValidation();
                dv.List("\"PASS,FAIL,BLOCKED,N/A\"");
                dv.IgnoreBlanks = true;
            }
            catch { /* validation là tùy chọn, không chặn xuất file */ }

            // Conditional formatting: PASS/FAIL cho hàng mới; BLOCKED/N/A cho toàn bộ cột J.
            try
            {
                AddCf(ws.Range($"J{TemplateLastRow + 1}:J{lastRow}"), "PASS", "C6EFCE", "006100");
                AddCf(ws.Range($"J{TemplateLastRow + 1}:J{lastRow}"), "FAIL", "FFC7CE", "9C0006");
            }
            catch { }

            try
            {
                AddCf(ws.Range($"J{FirstDataRow}:J{lastRow}"), "BLOCKED", "FFEB9C", "9C5700");
                AddCf(ws.Range($"J{FirstDataRow}:J{lastRow}"), "N/A", "EDEDED", "595959");
            }
            catch { }
        }

        private static void AddCf(IXLRange range, string value, string bgHex, string fgHex)
        {
            var cf = range.AddConditionalFormat().WhenEquals(value);
            cf.Fill.SetBackgroundColor(XLColor.FromHtml("#" + bgHex));
            cf.Font.SetBold();
            cf.Font.FontColor = XLColor.FromHtml("#" + fgHex);
        }

        // ==================== Sheet Tổng hợp ====================

        private static void BuildSummarySheet(XLWorkbook wb, string testCaseSheet, List<DataRow> rows, int lastRow)
        {
            var ws = wb.Worksheets.Add("Tổng hợp");
            var headers = new[] { "Chức năng", "Số TC", "PASS", "FAIL", "BLOCKED", "N/A", "Tỷ lệ PASS" };
            for (var c = 0; c < headers.Length; c++)
            {
                var cell = ws.Cell(1, c + 1);
                cell.Value = headers[c];
                cell.Style.Fill.SetBackgroundColor(XLColor.FromHtml("#0B2A5B"));
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Font.FontName = "Arial";
                cell.Style.Font.FontSize = 10;
                cell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                cell.Style.Alignment.WrapText = true;
            }
            ws.Row(1).Height = 24;

            // Nhóm theo UseCase theo thứ tự xuất hiện trong catalog; PQ và DX mỗi cái một dòng.
            var groups = rows
                .Select(r => ScenarioCatalog.Get(r.TcId))
                .Where(i => i != null)
                .Cast<ScenarioItem>()
                .GroupBy(i => i.UseCase)
                .OrderBy(g => g.Min(i => i.ExecutionOrder))
                .ToList();

            var aRange = $"'{testCaseSheet}'!$A${FirstDataRow}:$A${lastRow}";
            var jRange = $"'{testCaseSheet}'!$J${FirstDataRow}:$J${lastRow}";

            var r = 2;
            foreach (var g in groups)
            {
                var uc = g.Key;
                var pattern = $"TC-{uc}-*";
                if (ScenarioDetails.ScenarioNames.TryGetValue(uc, out var name))
                {
                    ws.Cell(r, 1).Value = name;
                }
                else
                {
                    ws.Cell(r, 1).Value = uc;
                }

                ws.Cell(r, 2).FormulaA1 = $"COUNTIF({aRange},\"{pattern}\")";
                ws.Cell(r, 3).FormulaA1 = $"COUNTIFS({aRange},\"{pattern}\",{jRange},\"PASS\")";
                ws.Cell(r, 4).FormulaA1 = $"COUNTIFS({aRange},\"{pattern}\",{jRange},\"FAIL\")";
                ws.Cell(r, 5).FormulaA1 = $"COUNTIFS({aRange},\"{pattern}\",{jRange},\"BLOCKED\")";
                ws.Cell(r, 6).FormulaA1 = $"COUNTIFS({aRange},\"{pattern}\",{jRange},\"N/A\")";
                ws.Cell(r, 7).FormulaA1 = $"IF(B{r}=0,\"\",C{r}/B{r})";
                ws.Cell(r, 7).Style.NumberFormat.Format = "0.0%";
                r++;
            }

            // Hàng Tổng cộng
            ws.Cell(r, 1).Value = "Tổng cộng";
            ws.Cell(r, 1).Style.Font.SetBold();
            for (var c = 2; c <= 6; c++)
            {
                var col = ((char)('A' + c - 1)).ToString();
                ws.Cell(r, c).FormulaA1 = $"SUM({col}2:{col}{r - 1})";
                ws.Cell(r, c).Style.Font.SetBold();
            }
            ws.Cell(r, 7).FormulaA1 = $"IF(B{r}=0,\"\",C{r}/B{r})";
            ws.Cell(r, 7).Style.NumberFormat.Format = "0.0%";
            ws.Cell(r, 7).Style.Font.SetBold();

            ws.Columns(1, 7).AdjustToContents();
            ws.SheetView.FreezeRows(1);
        }

        // ==================== Sheet Bug ====================

        private static void BuildBugSheet(XLWorkbook wb, List<DataRow> rows)
        {
            var ws = wb.Worksheets.Add("Bug");
            var failed = rows.Where(r => r.Status == "FAIL").ToList();

            var headers = new[] { "Mã lỗi", "Test Case", "Chức năng", "Mô tả", "Các bước tái hiện",
                                  "Kết quả mong đợi", "Kết quả thực tế", "Mức độ nghiêm trọng", "Đường dẫn ảnh chụp" };
            var widths = new[] { 12, 18, 26, 40, 50, 40, 50, 18, 30 };
            for (var c = 0; c < headers.Length; c++)
            {
                var cell = ws.Cell(1, c + 1);
                cell.Value = headers[c];
                cell.Style.Fill.SetBackgroundColor(XLColor.FromHtml("#0B2A5B"));
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Font.FontName = "Arial";
                cell.Style.Font.FontSize = 10;
                cell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                cell.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
                cell.Style.Alignment.WrapText = true;
                ws.Column(c + 1).Width = widths[c];
            }
            ws.Row(1).Height = 32;

            if (failed.Count == 0)
            {
                ws.Cell(2, 1).Value = "Không có test case nào FAIL trong lần chạy này.";
                ws.Cell(2, 1).Style.Font.SetItalic();
                return;
            }

            var bugNo = 1;
            foreach (var row in failed)
            {
                var r = bugNo + 1;
                SetText(ws.Cell(r, 1), $"BUG_{bugNo:D3}");
                SetText(ws.Cell(r, 2), row.TcId);
                SetText(ws.Cell(r, 3), row.Scenario);
                SetText(ws.Cell(r, 4), row.TestCase);
                SetText(ws.Cell(r, 5), row.Steps);
                SetText(ws.Cell(r, 6), row.Expected);
                SetText(ws.Cell(r, 7), row.Actual);
                SetText(ws.Cell(r, 8), "Chưa đánh giá");
                var shotLine = row.Actual.Split('\n')
                    .FirstOrDefault(l => l.StartsWith("Ảnh lỗi:", StringComparison.Ordinal));
                SetText(ws.Cell(r, 9), shotLine?.Replace("Ảnh lỗi:", "").Trim() ?? string.Empty);
                ws.Row(r).Height = Math.Clamp(EstimateLines(row.Steps, 50) * 13 + 6, 32, 200);
                bugNo++;
            }
            ws.SheetView.FreezeRows(1);
        }

        // ==================== Template & tiện ích ====================

        private static string ResolveTemplatePath()
        {
            var local = Path.Combine(AppContext.BaseDirectory, "Templates", "TestCase_CoffeeShop.xlsx");
            if (File.Exists(local)) return local;

            // Tìm trong source tree khi chạy ngoài thư mục output.
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                var candidate = Path.Combine(dir.FullName, "src", "CoffeeShop.Tests", "Templates", "TestCase_CoffeeShop.xlsx");
                if (File.Exists(candidate)) return candidate;
                dir = dir.Parent;
            }
            return local;
        }

        private static string? ResolveLogoPath()
        {
            var local = Path.Combine(AppContext.BaseDirectory, "Templates", "logo.png");
            if (File.Exists(local)) return local;
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                var candidate = Path.Combine(dir.FullName, "src", "CoffeeShop.Tests", "Templates", "logo.png");
                if (File.Exists(candidate)) return candidate;
                dir = dir.Parent;
            }
            return null;
        }

        /// <summary>
        /// Dựng workbook mới tái tạo đặc tả mẫu khi thiếu file template:
        /// sheet TestCase, font Arial 10, tiêu đề xanh 0B2A5B, validation + CF cột J, landscape.
        /// </summary>
        private static XLWorkbook CreateTemplateWorkbook()
        {
            var wb = new XLWorkbook();
            var ws = wb.AddWorksheet(SheetName);
            ws.SheetView.FreezeRows(9);
            ws.PageSetup.PageOrientation = XLPageOrientation.Landscape;
            ws.PageSetup.FitToPages(1, 0);
            ws.PageSetup.Margins.SetLeft(0.75).SetRight(0.75).SetTop(1).SetBottom(1);
            ws.SetShowGridLines(false);

            var widths = new[] { 22, 24, 30, 28, 36, 26, 34, 22, 22, 14 };
            for (var c = 0; c < widths.Length; c++) ws.Column(c + 1).Width = widths[c];

            var labels = new[] { "Project Name:", "Module Name:", "Reference Document:", "Created by:", "Date of creation:", "Date of review:" };
            for (var i = 0; i < labels.Length; i++)
            {
                var r = i + 2;
                ws.Cell(r, 1).Value = labels[i];
                ws.Range(r, 1, r, 1).Merge();
                ws.Cell(r, 1).Style.Fill.SetBackgroundColor(XLColor.FromHtml("#0B2A5B"));
                ws.Cell(r, 1).Style.Font.Bold = true;
                ws.Cell(r, 1).Style.Font.FontColor = XLColor.White;
                ws.Cell(r, 1).Style.Font.FontName = "Arial";
                ws.Cell(r, 1).Style.Font.FontSize = 10;
                ws.Range(r, 2, r, 4).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                ws.Cell(r, 5).Value = "[Logo / Hình ảnh]";
                ws.Range(r, 5, r, 7).Merge();
                ws.Cell(r, 5).Style.Font.Italic = true;
                ws.Cell(r, 5).Style.Font.FontColor = XLColor.Gray;
                ws.Cell(r, 5).Style.Font.FontName = "Arial";
                ws.Cell(r, 5).Style.Font.FontSize = 9;
                ws.Row(r).Height = 18;
            }

            var headers = new[] { "TEST CASE ID", "TEST SCENARIO", "TEST CASE", "PRE-CONDITION", "TEST STEPS",
                                  "TEST DATA", "EXPECTED RESULT", "POST CONDITION", "ACTUAL RESULT", "STATUS\n(PASS/\nFAIL)" };
            for (var c = 0; c < headers.Length; c++)
            {
                var cell = ws.Cell(9, c + 1);
                cell.Value = headers[c];
                cell.Style.Fill.SetBackgroundColor(XLColor.FromHtml("#0B2A5B"));
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Font.FontName = "Arial";
                cell.Style.Font.FontSize = 10;
                cell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                cell.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
                cell.Style.Alignment.WrapText = true;
                cell.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            }
            ws.Row(9).Height = 42;

            for (var r = FirstDataRow; r <= TemplateLastRow; r++)
            {
                ws.Row(r).Height = 32;
                for (var c = 1; c <= 10; c++)
                {
                    var cell = ws.Cell(r, c);
                    cell.Style.Font.FontName = "Arial";
                    cell.Style.Font.FontSize = 10;
                    cell.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
                    cell.Style.Alignment.WrapText = true;
                    cell.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    if (c is 1 or 10) cell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    else cell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                }
            }

            var dv = ws.Range($"J{FirstDataRow}:J{TemplateLastRow}").CreateDataValidation();
            dv.List("\"PASS,FAIL,BLOCKED,N/A\"");
            dv.IgnoreBlanks = true;
            AddCf(ws.Range($"J{FirstDataRow}:J{TemplateLastRow}"), "PASS", "C6EFCE", "006100");
            AddCf(ws.Range($"J{FirstDataRow}:J{TemplateLastRow}"), "FAIL", "FFC7CE", "9C0006");
            return wb;
        }

        private static void CopyLatest(string excelPath)
        {
            try
            {
                var root = ReportCollector.FindSolutionRoot();
                var latestDir = Path.Combine(root, "TestReports");
                Directory.CreateDirectory(latestDir);
                File.Copy(excelPath, Path.Combine(latestDir, "TestCase_CoffeeShop_KetQua_Latest.xlsx"), overwrite: true);
            }
            catch
            {
                // Bản sao Latest chỉ để tiện demo; file đang bị mở thì bỏ qua.
            }
        }

        private static string FormatDuration(double ms)
        {
            var ts = TimeSpan.FromMilliseconds(Math.Max(0, ms));
            return ts.TotalHours >= 1
                ? $"{(int)ts.TotalHours}h{ts.Minutes:D2}m{ts.Seconds:D2}s"
                : $"{ts.Minutes:D2}:{ts.Seconds:D2}";
        }
    }
}
