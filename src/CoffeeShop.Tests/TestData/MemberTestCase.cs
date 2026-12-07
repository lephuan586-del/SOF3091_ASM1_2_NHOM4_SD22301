namespace CoffeeShop.Tests.TestData
{
    public class MemberTestCase
    {
        public string Name { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool Consent { get; set; }
        public string ExpectedOutcome { get; set; } = string.Empty;
        public string ExpectedMessage { get; set; } = string.Empty;
    }
}
