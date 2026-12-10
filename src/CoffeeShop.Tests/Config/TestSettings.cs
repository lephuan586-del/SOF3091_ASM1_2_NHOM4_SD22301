namespace CoffeeShop.Tests.Config
{
    public class TestSettings
    {
        public string BaseUrl { get; set; } = "http://localhost:5027";
        public string Browser { get; set; } = "Chrome";
        public int TimeoutSeconds { get; set; } = 10;
        public bool Headless { get; set; } = true;
        public string ConnectionString { get; set; } = "Server=(localdb)\\MSSQLLocalDB;Database=QuanLyQuanCafeDB_Test;Trusted_Connection=True;TrustServerCertificate=True;";

        public string ManagerEmail { get; set; } = "quanly@domixi.vn";
        public string ManagerPassword { get; set; } = "Quanly@123";
        public string StaffEmail { get; set; } = "nv01@domixi.vn";
        public string StaffPassword { get; set; } = "Nhanvien@123";
        public string Staff2Email { get; set; } = "nv02@domixi.vn";
        public string Staff2Password { get; set; } = "Nhanvien@123";
    }
}
