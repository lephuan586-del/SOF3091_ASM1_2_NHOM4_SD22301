# Bộ kiểm thử tự động Hệ thống Quản lý Quán Cà Phê (DoMixi Drink)

Bộ kiểm thử tự động sử dụng **Selenium WebDriver (C# / .NET 8)** và **NUnit 3**, áp dụng mô hình **Page Object Model (POM)**, **Explicit Wait**, **chạy TUẦN TỰ (`ParallelScope.None`)** vì 202 test case dùng chung dữ liệu (hóa đơn B1–B6, phiếu P1–P2, hội viên HV1–HV4, tài khoản nv01–nv03), và **tự động chụp ảnh màn hình khi test thất bại**.

Báo cáo sau mỗi lần chạy: `TestReports/Run_<timestamp>/` gồm `results.json`, `BaoCaoKiemThu_*.pdf`, `TestCase_CoffeeShop_KetQua_*.xlsx` và `Screenshots/` (cập nhật `TestReports/run-history.json`). Bản sao mới nhất của Excel: `TestReports/TestCase_CoffeeShop_KetQua_Latest.xlsx`.

## 1. Cấu trúc dự án

```text
CoffeeShop.sln
├── Scripts/
│   ├── ResetTestDb.sql            # Reset CSDL test (LocalDB)
│   ├── run-all.ps1                # Reset DB + kiểm tra app + build + chạy 202 TC
│   └── run-demo.ps1               # Chạy một nhóm giai đoạn tự đóng gói (< 2 phút)
└── src/CoffeeShop.Tests/
    ├── appsettings.json           # TestSettings: BaseUrl, Timeout, Headless, SessionCache, Accounts
    ├── AssemblyInfo.cs            # ParallelScope.None, LevelOfParallelism(1)
    ├── Base/BaseTest.cs           # Browser dùng chung, log thời gian từng test, chụp ảnh khi fail
    ├── Config/                    # ConfigReader & TestSettings (đọc section TestSettings + env TestSettings__*)
    ├── Pages/                     # Page Object Models (kế thừa BasePage)
    ├── Scenario/                  # ScenarioCatalog (202 TC), ScenarioContext, ScenarioData, ScenarioBaseline
    ├── ScenarioTests/             # Phase1..Phase8: cài đặt 202 TC theo TcId + Order
    ├── Utils/                     # BrowserSession, SessionLogin, DbHelper, ScreenshotHelper...
    └── Tests/                     # Bộ test legacy (tự skip, không thuộc 202 TC)
```

## 2. Cách chạy ứng dụng cần kiểm thử (CoffeeApp)

1. Cài **SQL Server LocalDB** (`(localdb)\MSSQLLocalDB`). CSDL test: `QuanLyQuanCafeDB_Test` (reset bằng `Scripts/ResetTestDb.sql`).
2. Chạy ứng dụng web (repo `CoffeeApp/NET108_LAB3_NHOM2_SD22301`) tại `http://localhost:5027`:
   ```powershell
   dotnet run --launch-profile http
   ```
3. Tài khoản dùng trong kịch bản (đã có sau reset):
   - Quản lý: `quanly@domixi.vn` / `Quanly@123`
   - Nhân viên: `nv01@domixi.vn` / `Nhanvien@123` (nv02, nv03 do test tạo)

## 3. Cách chạy bộ kiểm thử

```powershell
# Chạy toàn bộ 202 TC (tự reset DB, build, in tổng kết + đường dẫn báo cáo)
powershell -ExecutionPolicy Bypass -File Scripts\run-all.ps1

# Hiện trình duyệt (không headless)
powershell -ExecutionPolicy Bypass -File Scripts\run-all.ps1 -Show

# Chạy demo một nhóm giai đoạn (tự kéo theo các giai đoạn tiền đề)
powershell -ExecutionPolicy Bypass -File Scripts\run-demo.ps1 -Phases 3        # ~1 phút
powershell -ExecutionPolicy Bypass -File Scripts\run-demo.ps1 -Phases 1,2     # auth + master data
```

Hoặc trực tiếp:

```powershell
dotnet build CoffeeShop.sln
dotnet test src/CoffeeShop.Tests/CoffeeShop.Tests.csproj --no-build --logger "console;verbosity=normal"
dotnet test src/CoffeeShop.Tests/CoffeeShop.Tests.csproj --no-build --filter "TestCategory=Phase4"
```

### Cấu hình (appsettings.json / biến môi trường `TestSettings__*`)

| Khóa | Mặc định | Ý nghĩa |
| :--- | :--- | :--- |
| `BaseUrl` | `http://localhost:5027` | URL ứng dụng |
| `TimeoutSeconds` | `5` | Timeout Explicit Wait chính |
| `NegativeCheckTimeoutMs` | `1500` | Timeout chờ ngắn cho kiểm tra "không hiển thị/lỗi" |
| `PollingIntervalMs` | `100` | Chu kỳ poll của WebDriverWait |
| `Headless` | `true` | Chạy Chrome headless |
| `ReuseBrowser` | `true` | Dùng chung 1 ChromeDriver cho cả lần chạy (đặt `false` để quay về 1 driver/test) |
| `UseIncognito` | `false` | Bật lại `--incognito` (tắt cache) |
| `DisableImages` | `true` | Chặn tải ảnh sản phẩm (đặt `false` nếu cần ảnh trong screenshot lỗi) |
| `SessionCacheEnabled` | `true` | Đăng nhập cookie 1 lần/tài khoản cho test không kiểm thử auth (đặt `false` để mọi test login UI) |
| `AutoRestoreUserOnLoginFailure` | `true` | Tự khôi phục baseline khi login tài khoản chuẩn thất bại |

Chi tiết tối ưu hiệu năng và cách quay về hành vi cũ: `docs/PERFORMANCE.md`.

## 3b. Báo cáo Excel

Sau mỗi lần chạy, hệ thống tự động điền kết quả vào file Excel theo mẫu `src/CoffeeShop.Tests/Templates/TestCase_CoffeeShop.xlsx` (ClosedXML, không ghi đè file mẫu) và xuất:

- `TestReports/Run_<timestamp>/TestCase_CoffeeShop_KetQua_<RunId>.xlsx` — sheet `TestCase` (đủ 202 TC: PRE-CONDITION, TEST STEPS, TEST DATA, EXPECTED/ACTUAL RESULT, STATUS), kèm sheet `Tổng hợp` (thống kê theo chức năng, công thức tự cập nhật) và `Bug` (danh sách test FAIL).
- `TestReports/TestCase_CoffeeShop_KetQua_Latest.xlsx` — bản sao mới nhất để tiện mở khi demo.

Lỗi xuất Excel được ghi vào `excel-error.log` trong thư mục lần chạy và **không** ảnh hưởng PDF, `results.json` hay `run-history.json`.

### Cấu hình (section `Report` trong appsettings.json)

| Khóa | Mặc định | Ý nghĩa |
| :--- | :--- | :--- |
| `ProjectName` | `Hệ thống quản lý quán cà phê DoMixi Drink` | Điền vào ô Project Name |
| `ReferenceDocument` | `NET108_LAB2_NHOM2_SD22301_CapNhat.docx` | Điền vào ô Reference Document |
| `CreatedBy` | `Nhóm 4 - SD22301` | Điền vào ô Created by |
| `IncludeNotRun` | `false` | `true`: liệt kê cả TC chưa chạy với STATUS `N/A` |
| `IncludeSummarySheets` | `true` | `false`: chỉ xuất sheet `TestCase` |

### Xuất lại Excel từ kết quả cũ

Không cần chạy lại bộ test — dùng `ExcelReportExporter.ExportFromResultsJson`:

```csharp
// Trong test/code C# bất kỳ:
var path = ExcelReportExporter.ExportFromResultsJson(
    @"TestReports\Run_20261210_212108\results.json"); // output mặc định cạnh results.json
```

## 4. Danh sách Test theo giai đoạn (202 TC)

| Phase | Use Case | Số TC |
| :--- | :--- | ---: |
| 1 | UC01–UC04: Đăng nhập, quên/đổi mật khẩu, hồ sơ | 29 |
| 2 | UC09–UC11, UC19, UC25–UC26: Danh mục, đồ uống, nhân viên, quy tắc điểm, khuyến mãi, ca làm việc | 59 |
| 3 | UC14–UC18: Hội viên | 25 |
| 4 | UC05, UC21–UC24: Bán hàng POS, tìm nhanh, tùy chọn, thanh toán | 38 |
| 5 | UC06–UC08, UC17: Phiếu chờ, hóa đơn cá nhân, lịch sử | 24 |
| 6 | UC12: Quản lý hóa đơn | 7 |
| 7 | UC13, UC20: Báo cáo | 10 |
| 8 | PQ, DX, ràng buộc dữ liệu | 10 |
| **Tổng** | | **202** |
