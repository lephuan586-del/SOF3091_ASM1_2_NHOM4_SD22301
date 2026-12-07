namespace CoffeeShop.Tests.Config
{
    public class TestSettings
    {
        public string BaseUrl { get; set; } = "http://localhost:5027";
        public string Browser { get; set; } = "Chrome";
        public int TimeoutSeconds { get; set; } = 10;
        public bool Headless { get; set; } = false;

        public string ManagerEmail { get; set; } = "manager@domixi.com";
        public string ManagerPassword { get; set; } = "Manager@123";
        public string StaffEmail { get; set; } = "staff@domixi.com";
        public string StaffPassword { get; set; } = "Staff@123";
    }
}
