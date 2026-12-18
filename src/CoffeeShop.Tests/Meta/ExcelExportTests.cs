using CoffeeShop.Tests.Reporting;

namespace CoffeeShop.Tests.Meta
{
    /// <summary>
    /// Kiểm tra ExcelReportExporter xuất lại được file .xlsx từ results.json
    /// của một lần chạy trước đó. Bỏ qua nếu chưa có lần chạy nào.
    /// </summary>
    [TestFixture]
    [Category("Meta")]
    public class ExcelExportTests
    {
        [Test]
        public void ExportFromResultsJson_ProducesWorkbook()
        {
            var root = ReportCollector.FindSolutionRoot();
            var reportsDir = Path.Combine(root, "TestReports");
            var resultsJson = Directory.Exists(reportsDir)
                ? Directory.GetFiles(reportsDir, "results.json", SearchOption.AllDirectories)
                    .OrderByDescending(File.GetLastWriteTimeUtc)
                    .FirstOrDefault()
                : null;

            if (resultsJson == null)
            {
                Assert.Ignore("Chưa có results.json nào trong TestReports để xuất thử.");
            }

            var outDir = Path.Combine(Path.GetTempPath(), "excel-export-meta-test");
            var excelPath = ExcelReportExporter.ExportFromResultsJson(resultsJson!, outDir);

            Assert.Multiple(() =>
            {
                Assert.That(File.Exists(excelPath), Is.True, "File Excel không được tạo");
                Assert.That(new FileInfo(excelPath!).Length, Is.GreaterThan(0));
                Assert.That(Path.GetFileName(excelPath!), Does.StartWith("TestCase_CoffeeShop_KetQua_"));
                Assert.That(Path.GetExtension(excelPath!), Is.EqualTo(".xlsx"));
            });

            // Mở lại bằng ClosedXML để chắc chắn file không lỗi và đủ sheet/dữ liệu.
            using var wb = new ClosedXML.Excel.XLWorkbook(excelPath);
            Assert.Multiple(() =>
            {
                Assert.That(wb.Worksheets.Select(w => w.Name).First(), Is.EqualTo("TestCase"));
                Assert.That(wb.Worksheet("TestCase").Cell(10, 1).GetString(), Is.Not.Empty);
                Assert.That(wb.Worksheet("Tổng hợp"), Is.Not.Null);
            });
        }
    }
}
