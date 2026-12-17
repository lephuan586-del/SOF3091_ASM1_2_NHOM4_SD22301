using QuestPDF.Drawing;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace CoffeeShop.Tests.Reporting
{
    /// <summary>
    /// Xuất báo cáo PDF kiểm thử tự động bằng QuestPDF với font Unicode tiếng Việt đầy đủ.
    /// </summary>
    public static class PdfReportExporter
    {
        private static bool _fontsRegistered;

        private static string SanitizeForPdf(string? text)
        {
            if (string.IsNullOrEmpty(text)) return text ?? string.Empty;
            var sb = new System.Text.StringBuilder(text.Length);
            foreach (var ch in text)
            {
                sb.Append(ch < 0x2500 ? ch : '?');
            }
            return sb.ToString();
        }

        private static void EnsureFontsRegistered()
        {
            if (_fontsRegistered) return;
            foreach (var fontFile in new[] { "arial.ttf", "arialbd.ttf", "ariali.ttf", "arialbi.ttf" })
            {
                var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), fontFile);
                if (File.Exists(path))
                {
                    using var stream = File.OpenRead(path);
                    FontManager.RegisterFontFromStream(stream);
                }
            }
            _fontsRegistered = true;
        }

        public static void ExportPdfReport(
            RunResult run,
            string outputFolder,
            List<RunHistoryEntry>? history = null,
            RunResult? previousRun = null)
        {
            QuestPDF.Settings.License = LicenseType.Community;
            EnsureFontsRegistered();

            var pdfPath = Path.Combine(outputFolder, $"BaoCaoKiemThu_{run.RunId}.pdf");
            var recentHistory = (history ?? new List<RunHistoryEntry>())
                .TakeLast(10)
                .Reverse()
                .ToList();

            var (newlyFailed, newlyFixed) = ComputeStatusDiff(run, previousRun);

            Document.Create(container =>
            {
                // 1. TRANG BÌA
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(36);
                    page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(11).FontColor("#1F2937"));

                    page.Content().Column(col =>
                    {
                        col.Spacing(14);
                        col.Item().PaddingTop(40).Text("BÁO CÁO KIỂM THỬ TỰ ĐỘNG")
                            .FontSize(26).Bold().FontColor("#1E3A8A");
                        col.Item().Text("Hệ thống quản lý bán đồ uống (DoMixiProject)")
                            .FontSize(16).SemiBold().FontColor("#374151");
                        col.Item().Text("Nhóm 2 DoMixiProject – Lớp SD22301")
                            .FontSize(13).FontColor("#4B5563");
                        col.Item().LineHorizontal(2).LineColor("#1E3A8A");

                        col.Item().PaddingTop(12).Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.ConstantColumn(160);
                                c.RelativeColumn();
                            });

                            void AddMeta(string label, string value)
                            {
                                table.Cell().Padding(5).Text(label).Bold();
                                table.Cell().Padding(5).Text(value);
                            }

                            AddMeta("Mã lần chạy (Run ID):", run.RunId);
                            AddMeta("Giờ bắt đầu:", run.StartTime.ToString("dd/MM/yyyy HH:mm:ss"));
                            AddMeta("Giờ kết thúc:", run.EndTime.ToString("dd/MM/yyyy HH:mm:ss"));
                            AddMeta("Tổng thời lượng:", FormatDuration(run.DurationMs));
                            AddMeta("URL ứng dụng:", run.BaseUrl);
                            AddMeta("Trình duyệt:", run.Browser);
                            AddMeta("Máy thực thi:", run.MachineName);
                            AddMeta("Hệ điều hành:", run.OsVersion);
                            AddMeta("Framework:", run.FrameworkVersion);
                        });

                        col.Item().PaddingTop(20).Background("#F3F4F6").Padding(14).Column(summary =>
                        {
                            summary.Spacing(6);
                            summary.Item().Text("TÓM TẮT KẾT QUẢ LẦN CHẠY").Bold().FontSize(12).FontColor("#1E3A8A");
                            summary.Item().Text(
                                $"Tổng số TC: {run.TotalCount}   |   PASS: {run.PassCount}   |   FAIL: {run.FailCount}   |   SKIPPED: {run.SkippedCount}   |   MANUAL: {run.ManualCount}   |   Tỷ lệ PASS: {run.PassRate:0.##}%");
                        });
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("DoMixiProject Test Automation Report - Trang ");
                        x.CurrentPageNumber();
                        x.Span(" / ");
                        x.TotalPages();
                    });
                });

                // 2. TỔNG QUAN & THỐNG KÊ + CHÚ GIẢI
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(28);
                    page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(9.5f).FontColor("#1F2937"));

                    page.Content().Column(col =>
                    {
                        col.Spacing(12);
                        col.Item().Text("1. TỔNG QUAN & THỐNG KÊ").FontSize(14).Bold().FontColor("#1E3A8A");

                        // Theo luồng P/N
                        col.Item().Text("Thống kê theo luồng Positive / Negative").Bold().FontSize(10.5f);
                        col.Item().Table(t =>
                        {
                            t.ColumnsDefinition(c => { c.RelativeColumn(2); c.RelativeColumn(); c.RelativeColumn(); c.RelativeColumn(); c.RelativeColumn(); c.RelativeColumn(); c.RelativeColumn(); });
                            HeaderCell(t, "Luồng"); HeaderCell(t, "Tổng"); HeaderCell(t, "PASS"); HeaderCell(t, "FAIL"); HeaderCell(t, "SKIPPED"); HeaderCell(t, "MANUAL"); HeaderCell(t, "Tỷ lệ PASS");
                            foreach (var g in run.Results.GroupBy(r => r.Flow))
                            {
                                AddGroupRow(t, g.Key, g.ToList());
                            }
                        });

                        // Theo Giai đoạn
                        col.Item().Text("Thống kê theo Giai đoạn (1–8)").Bold().FontSize(10.5f);
                        col.Item().Table(t =>
                        {
                            t.ColumnsDefinition(c => { c.RelativeColumn(2); c.RelativeColumn(); c.RelativeColumn(); c.RelativeColumn(); c.RelativeColumn(); c.RelativeColumn(); c.RelativeColumn(); });
                            HeaderCell(t, "Giai đoạn"); HeaderCell(t, "Tổng"); HeaderCell(t, "PASS"); HeaderCell(t, "FAIL"); HeaderCell(t, "SKIPPED"); HeaderCell(t, "MANUAL"); HeaderCell(t, "Tỷ lệ PASS");
                            foreach (var g in run.Results.GroupBy(r => r.Phase).OrderBy(g => g.Key))
                            {
                                AddGroupRow(t, $"Giai đoạn {g.Key}", g.ToList());
                            }
                        });

                        // Theo Use Case
                        col.Item().Text("Thống kê theo Use Case").Bold().FontSize(10.5f);
                        col.Item().Table(t =>
                        {
                            t.ColumnsDefinition(c => { c.RelativeColumn(2); c.RelativeColumn(); c.RelativeColumn(); c.RelativeColumn(); c.RelativeColumn(); c.RelativeColumn(); c.RelativeColumn(); });
                            HeaderCell(t, "Use Case"); HeaderCell(t, "Tổng"); HeaderCell(t, "PASS"); HeaderCell(t, "FAIL"); HeaderCell(t, "SKIPPED"); HeaderCell(t, "MANUAL"); HeaderCell(t, "Tỷ lệ PASS");
                            foreach (var g in run.Results.GroupBy(r => r.UseCase))
                            {
                                AddGroupRow(t, g.Key, g.ToList());
                            }
                        });

                        // Chú giải PASS / FAIL
                        col.Item().PaddingTop(8).Background("#EFF6FF").Padding(10).Column(legend =>
                        {
                            legend.Spacing(4);
                            legend.Item().Text("CHÚ GIẢI Ý NGHĨA PASS / FAIL").Bold().FontColor("#1E3A8A");
                            legend.Item().Text("• Positive test: PASS khi hệ thống thực hiện đúng luồng chính, lưu và hiển thị kết quả đúng như kịch bản; FAIL khi sai kết quả hoặc phát sinh lỗi.");
                            legend.Item().Text("• Negative test: PASS khi hệ thống từ chối thao tác không hợp lệ hoặc hiển thị thông báo lỗi đúng như kịch bản mong đợi; FAIL khi hệ thống cho phép sai quy tắc hoặc báo sai thông báo.");
                            legend.Item().Text("• SKIPPED / BLOCKED: Bỏ qua do test case tiền đề bị FAIL. MANUAL: Cần kiểm tra thủ công.");
                        });
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Trang ");
                        x.CurrentPageNumber();
                        x.Span(" / ");
                        x.TotalPages();
                    });
                });

                // 3. BẢNG CHI TIẾT TOÀN BỘ TEST CASE THEO THỨ TỰ CHẠY
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(22);
                    page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(8.5f).FontColor("#1F2937"));

                    page.Content().Column(col =>
                    {
                        col.Spacing(8);
                        col.Item().Text("2. BẢNG CHI TIẾT TOÀN BỘ TEST CASE THEO THỨ TỰ CHẠY").FontSize(13).Bold().FontColor("#1E3A8A");

                        col.Item().Table(t =>
                        {
                            t.ColumnsDefinition(c =>
                            {
                                c.ConstantColumn(32);  // STT
                                c.ConstantColumn(82);  // TC ID
                                c.ConstantColumn(44);  // UC
                                c.ConstantColumn(52);  // Luồng
                                c.RelativeColumn();    // Mô tả
                                c.ConstantColumn(60);  // Trạng thái
                                c.ConstantColumn(55);  // Thời lượng
                            });

                            t.Header(h =>
                            {
                                HeaderCell(h, "STT");
                                HeaderCell(h, "Mã TC");
                                HeaderCell(h, "UC");
                                HeaderCell(h, "Luồng");
                                HeaderCell(h, "Mô tả");
                                HeaderCell(h, "Trạng thái");
                                HeaderCell(h, "Thời lượng");
                            });

                            foreach (var r in run.Results)
                            {
                                BodyCell(t, r.ExecutionOrder.ToString());
                                BodyCell(t, SanitizeForPdf(r.TcId));
                                BodyCell(t, SanitizeForPdf(r.UseCase));
                                BodyCell(t, SanitizeForPdf(r.Flow));
                                BodyCell(t, SanitizeForPdf(r.Description));
                                StatusCell(t, r.Status);
                                BodyCell(t, $"{r.DurationMs:0} ms");
                            }
                        });
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Trang ");
                        x.CurrentPageNumber();
                        x.Span(" / ");
                        x.TotalPages();
                    });
                });

                // 4. CHI TIẾT CÁC TEST CASE FAIL & 5. LỊCH SỬ CÁC LẦN CHẠY
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(28);
                    page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(9.5f).FontColor("#1F2937"));

                    page.Content().Column(col =>
                    {
                        col.Spacing(10);
                        col.Item().Text("3. CHI TIẾT CÁC TEST CASE FAIL").FontSize(13).Bold().FontColor("#991B1B");

                        var failed = run.Results.Where(r => r.Status == "FAIL").ToList();
                        if (failed.Count == 0)
                        {
                            col.Item().Text("Không có test case nào FAIL trong lần chạy này.").Italic().FontColor("#065F46");
                        }
                        else
                        {
                            foreach (var f in failed)
                            {
                                col.Item().Border(1).BorderColor("#FCA5A5").Background("#FEF2F2").Padding(8).Column(box =>
                                {
                                    box.Spacing(3);
                                    box.Item().Text($"[{f.ExecutionOrder}] {SanitizeForPdf(f.TcId)} ({SanitizeForPdf(f.UseCase)} - {SanitizeForPdf(f.Flow)})").Bold().FontColor("#991B1B");
                                    box.Item().Text($"Mô tả: {SanitizeForPdf(f.Description)}");
                                    box.Item().Text($"Expected: {SanitizeForPdf(f.ExpectedResult)}");
                                    box.Item().Text($"Actual / Lỗi: {SanitizeForPdf(f.ActualResult)}");
                                    if (!string.IsNullOrWhiteSpace(f.ScreenshotPath) && File.Exists(f.ScreenshotPath))
                                    {
                                        box.Item().Text($"Ảnh chụp: {SanitizeForPdf(Path.GetFileName(f.ScreenshotPath))}").FontSize(8.5f).Italic();
                                        box.Item().MaxHeight(180).Image(f.ScreenshotPath).FitArea();
                                    }
                                });
                            }
                        }

                        col.Item().PaddingTop(14).Text("4. LỊCH SỬ CÁC LẦN CHẠY & SO SÁNH").FontSize(13).Bold().FontColor("#1E3A8A");
                        col.Item().Table(t =>
                        {
                            t.ColumnsDefinition(c =>
                            {
                                c.RelativeColumn(1.6f);
                                c.RelativeColumn(1.2f);
                                c.RelativeColumn(1.2f);
                                c.RelativeColumn(0.9f);
                                c.RelativeColumn(0.6f);
                                c.RelativeColumn(0.6f);
                                c.RelativeColumn(0.7f);
                                c.RelativeColumn(0.8f);
                            });

                            HeaderCell(t, "Run ID");
                            HeaderCell(t, "Bắt đầu");
                            HeaderCell(t, "Kết thúc");
                            HeaderCell(t, "Thời lượng");
                            HeaderCell(t, "PASS");
                            HeaderCell(t, "FAIL");
                            HeaderCell(t, "SKIP");
                            HeaderCell(t, "Tỷ lệ");

                            // Thêm lần chạy hiện tại lên đầu
                            BodyCell(t, run.RunId + " (Hiện tại)");
                            BodyCell(t, run.StartTime.ToString("dd/MM HH:mm:ss"));
                            BodyCell(t, run.EndTime.ToString("dd/MM HH:mm:ss"));
                            BodyCell(t, FormatDuration(run.DurationMs));
                            BodyCell(t, run.PassCount.ToString());
                            BodyCell(t, run.FailCount.ToString());
                            BodyCell(t, run.SkippedCount.ToString());
                            BodyCell(t, $"{run.PassRate:0.##}%");

                            foreach (var h in recentHistory)
                            {
                                BodyCell(t, h.RunId);
                                BodyCell(t, h.StartTime.ToString("dd/MM HH:mm:ss"));
                                BodyCell(t, h.EndTime.ToString("dd/MM HH:mm:ss"));
                                BodyCell(t, FormatDuration(h.DurationMs));
                                BodyCell(t, h.PassCount.ToString());
                                BodyCell(t, h.FailCount.ToString());
                                BodyCell(t, h.SkippedCount.ToString());
                                BodyCell(t, $"{h.PassRate:0.##}%");
                            }
                        });

                        col.Item().PaddingTop(6).Text("So sánh với lần chạy liền trước:").Bold();
                        if (previousRun == null)
                        {
                            col.Item().Text("Đây là lần chạy đầu tiên (chưa có dữ liệu lần chạy liền trước để so sánh).").Italic();
                        }
                        else
                        {
                            col.Item().Text($"So với {previousRun.RunId}:");
                            col.Item().Text($"• TC mới FAIL ({newlyFailed.Count}): {(newlyFailed.Count == 0 ? "Không có" : string.Join(", ", newlyFailed))}");
                            col.Item().Text($"• TC đã sửa được ({newlyFixed.Count}): {(newlyFixed.Count == 0 ? "Không có" : string.Join(", ", newlyFixed))}");
                        }
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Trang ");
                        x.CurrentPageNumber();
                        x.Span(" / ");
                        x.TotalPages();
                    });
                });
            }).GeneratePdf(pdfPath);
        }

        private static (List<string> newlyFailed, List<string> newlyFixed) ComputeStatusDiff(RunResult current, RunResult? previous)
        {
            var newlyFailed = new List<string>();
            var newlyFixed = new List<string>();
            if (previous == null) return (newlyFailed, newlyFixed);

            var prevMap = previous.Results.ToDictionary(r => r.TcId, r => r.Status, StringComparer.OrdinalIgnoreCase);
            foreach (var cur in current.Results)
            {
                if (!prevMap.TryGetValue(cur.TcId, out var prevStatus)) continue;
                if (prevStatus != "FAIL" && cur.Status == "FAIL") newlyFailed.Add(cur.TcId);
                if (prevStatus == "FAIL" && cur.Status == "PASS") newlyFixed.Add(cur.TcId);
            }
            return (newlyFailed, newlyFixed);
        }

        private static void HeaderCell(TableDescriptor t, string text)
        {
            t.Cell().Background("#1E3A8A").Padding(4).Text(text).Bold().FontColor("#FFFFFF").FontSize(8.5f);
        }

        private static void HeaderCell(TableCellDescriptor h, string text)
        {
            h.Cell().Background("#1E3A8A").Padding(4).Text(text).Bold().FontColor("#FFFFFF").FontSize(8.5f);
        }

        private static void BodyCell(TableDescriptor t, string text)
        {
            t.Cell().BorderBottom(0.5f).BorderColor("#E5E7EB").Padding(3.5f).Text(text);
        }

        private static void StatusCell(TableDescriptor t, string status)
        {
            var (bg, fg) = status switch
            {
                "PASS" => ("#DCFCE7", "#166534"),
                "FAIL" => ("#FEE2E2", "#991B1B"),
                "SKIPPED" => ("#FEF3C7", "#92400E"),
                _ => ("#E5E7EB", "#374151")
            };
            t.Cell().BorderBottom(0.5f).BorderColor("#E5E7EB").Background(bg).Padding(3.5f)
                .AlignCenter().Text(status).Bold().FontColor(fg);
        }

        private static void AddGroupRow(TableDescriptor t, string name, List<TestCaseResultRecord> items)
        {
            int total = items.Count;
            int pass = items.Count(x => x.Status == "PASS");
            int fail = items.Count(x => x.Status == "FAIL");
            int skip = items.Count(x => x.Status == "SKIPPED");
            int manual = items.Count(x => x.Status == "MANUAL");
            double rate = total == 0 ? 0 : Math.Round(pass * 100.0 / total, 2);

            BodyCell(t, name);
            BodyCell(t, total.ToString());
            BodyCell(t, pass.ToString());
            BodyCell(t, fail.ToString());
            BodyCell(t, skip.ToString());
            BodyCell(t, manual.ToString());
            BodyCell(t, $"{rate:0.##}%");
        }

        private static string FormatDuration(double ms)
        {
            var ts = TimeSpan.FromMilliseconds(ms);
            return ts.TotalMinutes >= 1 ? $"{(int)ts.TotalMinutes}m {ts.Seconds}s" : $"{ts.TotalSeconds:0.0}s";
        }
    }
}
