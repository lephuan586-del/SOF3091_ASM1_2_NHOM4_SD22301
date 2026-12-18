using CoffeeShop.Tests.Scenario;

namespace CoffeeShop.Tests.Meta
{
    /// <summary>
    /// Kiểm tra tính đầy đủ của ScenarioDetails: mọi TcId trong ScenarioCatalog
    /// phải có đủ Pre-condition, Steps, TestData, PostCondition và tên Scenario;
    /// không được có TcId thừa. Không mở trình duyệt, không gắn Property TcId.
    /// </summary>
    [TestFixture]
    [Category("Meta")]
    public class ScenarioDetailsCompletenessTests
    {
        [Test]
        public void ScenarioDetails_CoversEveryCatalogTcId()
        {
            var catalogIds = ScenarioCatalog.All.Select(i => i.TcId).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var detailIds = ScenarioDetails.All.Keys.ToHashSet(StringComparer.OrdinalIgnoreCase);

            var missing = catalogIds.Except(detailIds, StringComparer.OrdinalIgnoreCase).OrderBy(x => x).ToList();
            var extra = detailIds.Except(catalogIds, StringComparer.OrdinalIgnoreCase).OrderBy(x => x).ToList();

            Assert.Multiple(() =>
            {
                Assert.That(missing, Is.Empty,
                    $"Thiếu ScenarioDetail cho {missing.Count} TcId: {string.Join(", ", missing.Take(10))}");
                Assert.That(extra, Is.Empty,
                    $"ScenarioDetails có {extra.Count} TcId không có trong catalog: {string.Join(", ", extra.Take(10))}");
            });
        }

        [Test]
        public void ScenarioDetails_AllFieldsNonEmpty()
        {
            var problems = new List<string>();
            foreach (var item in ScenarioCatalog.All)
            {
                var detail = ScenarioDetails.Get(item.TcId);
                if (detail == null)
                {
                    problems.Add($"{item.TcId}: không có ScenarioDetail");
                    continue;
                }
                if (string.IsNullOrWhiteSpace(detail.PreCondition)) problems.Add($"{item.TcId}: PreCondition rỗng");
                if (string.IsNullOrWhiteSpace(detail.Steps)) problems.Add($"{item.TcId}: Steps rỗng");
                if (string.IsNullOrWhiteSpace(detail.TestData)) problems.Add($"{item.TcId}: TestData rỗng");
                if (string.IsNullOrWhiteSpace(detail.PostCondition)) problems.Add($"{item.TcId}: PostCondition rỗng");
                if (string.IsNullOrWhiteSpace(ScenarioDetails.GetScenarioName(item.TcId)))
                    problems.Add($"{item.TcId}: không có tên Scenario");
            }

            Assert.That(problems, Is.Empty,
                $"{problems.Count} trường mô tả bị thiếu:\n{string.Join("\n", problems.Take(20))}");
        }

        [Test]
        public void ScenarioNames_CoverAllUseCasesInCatalog()
        {
            var useCases = ScenarioCatalog.All.Select(i => i.UseCase).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            var missing = useCases
                .Where(uc => !ScenarioDetails.ScenarioNames.ContainsKey(uc))
                .OrderBy(x => x)
                .ToList();

            Assert.That(missing, Is.Empty,
                $"Thiếu tên Scenario cho các nhóm: {string.Join(", ", missing)}");
        }
    }
}
