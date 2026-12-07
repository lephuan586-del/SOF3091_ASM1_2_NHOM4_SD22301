# Bộ kiểm thử tự động Hệ thống Quản lý Quán Cà Phê (DoMixi Drink)

Bộ kiểm thử tự động sử dụng **Selenium WebDriver (C# / .NET 8)** và **NUnit 3**, áp dụng mô hình **Page Object Model (POM)**, **Data-Driven Testing (JSON)**, **Explicit Wait**, **chạy song song theo Fixture (`LevelOfParallelism(4)`)** và **tự động chụp ảnh màn hình khi test thất bại**.

## 1. Cấu trúc dự án

```text
CoffeeShop.sln
└── src/CoffeeShop.Tests/
    ├── appsettings.json              # Cấu hình BaseUrl, Browser, Timeout, Headless, Accounts
    ├── AssemblyInfo.cs               # Cấu hình chạy song song (ParallelScope.Fixtures, 4 luồng)
    ├── Base/BaseTest.cs              # Khởi tạo ChromeDriver, WebDriverWait, logging & chụp ảnh khi fail
    ├── Config/                       # ConfigReader & TestSettings
    ├── Pages/                        # Page Object Models (kế thừa BasePage)
    │   ├── BasePage.cs
    │   ├── LoginPage.cs
    │   ├── AdminDashboardPage.cs
    │   ├── StaffDashboardPage.cs
    │   ├── PosPage.cs
    │   ├── MyBillsPage.cs
    │   ├── CategoriesPage.cs
    │   ├── DrinksPage.cs
    │   ├── MembersPage.cs
    │   ├── PointRulesPage.cs
    │   ├── PromotionsPage.cs
    │   ├── UsersPage.cs
    │   ├── ShiftsPage.cs
    │   └── ReportsPage.cs
    ├── TestData/                     # Dữ liệu JSON cho Data-Driven Testing
    │   ├── login-data.json
    │   ├── category-data.json
    │   ├── drink-data.json
    │   └── member-data.json
    ├── Tests/                        # Các lớp kiểm thử theo chức năng & [Category]
    │   ├── SmokeTests.cs             # [Category("Smoke")]
    │   ├── LoginTests.cs             # [Category("Auth")]
    │   ├── ExplicitWaitTests.cs      # [Category("ExplicitWait")]
    │   ├── PosSalesTests.cs          # [Category("POS")]
    │   ├── CatalogAdminTests.cs      # [Category("Admin")]
    │   ├── MemberTests.cs            # [Category("Members")]
    │   └── ReportTests.cs            # [Category("Reports")]
    └── Utils/ScreenshotHelper.cs     # Lưu ảnh chụp lỗi vào TestResults/Screenshots/
```

## 2. Cách chạy ứng dụng cần kiểm thử (CoffeeApp)

1. Đảm bảo đã cài đặt **SQL Server LocalDB** (`(localdb)\MSSQLLocalDB`) và tạo CSDL `QuanLyQuanCafeDB` từ file `QuanLyQuanCafeDB.sql`.
2. Đảm bảo có tài khoản mẫu trong bảng `users` (hoặc để bảng `users` trống để `Program.cs` tự seed):
   - Quản lý: `manager@domixi.com` / `Manager@123`
   - Nhân viên: `staff@domixi.com` / `Staff@123`
3. Chạy ứng dụng web tại thư mục `..\CoffeeApp\NET108_LAB3_NHOM2_SD22301`:
   ```powershell
   dotnet run --launch-profile http
   ```
   Ứng dụng sẽ chạy tại `http://localhost:5027`.

## 3. Cách chạy bộ kiểm thử

```powershell
# Build solution
dotnet build CoffeeShop.sln

# Chạy toàn bộ test (hiển thị trình duyệt theo appsettings.json)
dotnet test CoffeeShop.sln --no-build

# Chạy toàn bộ test ở chế độ Headless
$env:TestSettings__Headless="true"; dotnet test CoffeeShop.sln --no-build --logger "console;verbosity=normal"

# Chạy theo Category (Smoke, Auth, POS, Admin, Members, Reports, ExplicitWait)
dotnet test CoffeeShop.sln --no-build --filter "TestCategory=Smoke"
```

## 4. Danh sách Test theo chức năng / Use Case

| Lớp Test | Category | Chức năng / Use Case | Số ca |
| :--- | :--- | :--- | :---: |
| `SmokeTests` | `Smoke` | Mở trang Login, các màn hình chính của Quản lý & Nhân viên | 3 |
| `LoginTests` | `Auth` | UC01: Đăng nhập (data-driven 7 ca), tài khoản bị khóa, phân quyền AccessDenied, chưa đăng nhập redirect, đăng xuất | 11 |
| `ExplicitWaitTests` | `ExplicitWait` | UC21, UC24: Minh họa Explicit Wait với tìm nhanh không dấu & mở modal thanh toán | 2 |
| `PosSalesTests` | `POS` | UC05–UC08, UC22–UC24: Lọc danh mục, tùy chọn đường/đá/số lượng, gắn hội viên, lưu phiếu chờ, thanh toán tiền mặt | 5 |
| `CatalogAdminTests` | `Admin` | UC09–UC11, UC25–UC26: CRUD danh mục (data-driven + sửa/xóa), đồ uống (data-driven), nhân viên, khuyến mãi, ca làm việc | 9 |
| `MemberTests` | `Members` | UC14–UC17, UC19: Đăng ký hội viên (data-driven 4 ca), tra cứu/sửa/lịch sử, cập nhật quy tắc điểm | 6 |
| `ReportTests` | `Reports` | UC13, UC20: Báo cáo doanh thu (lọc thời gian), báo cáo hội viên | 2 |
| **Tổng cộng** | | | **38** |
