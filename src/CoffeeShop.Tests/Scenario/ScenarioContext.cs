using NUnit.Framework;

namespace CoffeeShop.Tests.Scenario
{
    /// <summary>
    /// Ngữ cảnh dùng chung xuyên suốt 202 test case (B1-B6, P1-P2, mã hội viên, điểm, trạng thái tiền đề).
    /// </summary>
    public static class ScenarioContext
    {
        public static string? BillB1 { get; set; }
        public static string? BillB2 { get; set; }
        public static string? BillB3 { get; set; }
        public static string? BillB4 { get; set; }
        public static string? BillB5 { get; set; }
        public static string? BillB6 { get; set; }
        public static string? BillP1 { get; set; }
        public static string? BillP2 { get; set; }
        public static string? BillWithOptions { get; set; }

        public static string? Hv1Code { get; set; }
        public static string? Hv2Code { get; set; }
        public static string? Hv3Code { get; set; }
        public static string? Hv4Code { get; set; }

        public static int Hv1ExpectedPoints { get; set; } = 0;

        // Cờ theo dõi các test case tiền đề bị FAIL để skip các bước phụ thuộc
        private static readonly HashSet<string> FailedTcIds = new(StringComparer.OrdinalIgnoreCase);

        public static void MarkFailed(string tcId)
        {
            lock (FailedTcIds)
            {
                FailedTcIds.Add(tcId);
            }
        }

        public static bool HasFailed(string tcId)
        {
            lock (FailedTcIds)
            {
                return FailedTcIds.Contains(tcId);
            }
        }

        public static void Require(bool condition, string reason)
        {
            if (!condition)
            {
                Assert.Ignore($"BLOCKED: {reason}");
            }
        }

        public static void RequireNotFailed(string prerequisiteTcId, string reason)
        {
            if (HasFailed(prerequisiteTcId))
            {
                Assert.Ignore($"BLOCKED (tiền đề {prerequisiteTcId} thất bại): {reason}");
            }
        }
    }
}
