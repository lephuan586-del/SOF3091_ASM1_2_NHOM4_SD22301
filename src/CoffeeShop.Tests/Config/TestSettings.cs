namespace CoffeeShop.Tests.Config
{
    public class TestSettings
    {
        public string BaseUrl { get; set; } = "http://localhost:5027";
        public string Browser { get; set; } = "Chrome";
        public int TimeoutSeconds { get; set; } = 10;
        public int NegativeCheckTimeoutMs { get; set; } = 1500;
        public int PollingIntervalMs { get; set; } = 100;
        public bool Headless { get; set; } = true;
        public bool ReuseBrowser { get; set; } = true;
        public bool UseIncognito { get; set; } = false;
        public bool DisableExtensions { get; set; } = true;
        public bool DisableBackgroundNetworking { get; set; } = true;
        public bool NoFirstRun { get; set; } = true;
        public bool DisableDefaultApps { get; set; } = true;
        public bool DisableImages { get; set; } = true;
        public string PageLoadStrategy { get; set; } = "Eager";
        /// <summary>Các tham số Chrome bổ sung, phân tách bằng dấu cách. Đặt rỗng để tắt.</summary>
        public string ExtraChromeArgs { get; set; } = "--mute-audio --disable-sync --disable-breakpad --disable-component-update --disable-renderer-backgrounding --disable-background-timer-throttling";
        public string ConnectionString { get; set; } = "Server=(localdb)\\MSSQLLocalDB;Database=QuanLyQuanCafeDB_Test;Trusted_Connection=True;TrustServerCertificate=True;";

        public bool SessionCacheEnabled { get; set; } = true;
        public string SessionCookieName { get; set; } = ".AspNetCore.Cookies";
        public bool AutoRestoreUserOnLoginFailure { get; set; } = true;
        /// <summary>Nếu một test chạy lâu hơn ngưỡng này (ms), ChromeDriver sẽ được khởi tạo lại cho test kế tiếp. 0 = tắt.</summary>
        public int SlowTestRecycleBrowserMs { get; set; } = 30000;

        public string ManagerEmail { get; set; } = "quanly@domixi.vn";
        public string ManagerPassword { get; set; } = "Quanly@123";
        public string StaffEmail { get; set; } = "nv01@domixi.vn";
        public string StaffPassword { get; set; } = "Nhanvien@123";
        public string Staff2Email { get; set; } = "nv02@domixi.vn";
        public string Staff2Password { get; set; } = "Nhanvien@123";
        public string Staff3Email { get; set; } = "nv03@domixi.vn";
        public string Staff3Password { get; set; } = "Nhanvien@123";
    }

    /// <summary>Cấu hình xuất báo cáo Excel (section "Report" trong appsettings.json).</summary>
    public class ReportSettings
    {
        public string ProjectName { get; set; } = "Hệ thống quản lý quán cà phê DoMixi Drink";
        public string ReferenceDocument { get; set; } = "NET108_LAB2_NHOM2_SD22301_CapNhat.docx";
        public string CreatedBy { get; set; } = "Nhóm 4 - SD22301";
        /// <summary>true: liệt kê cả test case chưa chạy trong lần này với STATUS = N/A.</summary>
        public bool IncludeNotRun { get; set; } = false;
        /// <summary>true: tạo thêm sheet "Tổng hợp" và "Bug" cạnh sheet "TestCase".</summary>
        public bool IncludeSummarySheets { get; set; } = true;
    }
}
