# Performance baseline và tối ưu bộ test Selenium

## Trước tối ưu

Nguồn dữ liệu: `TestReports/Run_20261210_212108/results.json` (202 test case, Chrome headless, chạy tuần tự).

### Tổng quan

| Chỉ số | Giá trị |
|---|---:|
| Tổng thời gian run | 42,19 phút |
| Tổng thời lượng các test | 40,05 phút |
| PASS | 61 |
| FAIL | 100 |
| SKIPPED | 41 |

### Theo giai đoạn

| Giai đoạn | Số test | Thời gian | PASS | FAIL | SKIPPED |
|---:|---:|---:|---:|---:|---:|
| 1 | 29 | 8,29 phút | 13 | 16 | 0 |
| 2 | 59 | 6,47 phút | 30 | 22 | 7 |
| 3 | 25 | 4,23 phút | 1 | 9 | 15 |
| 4 | 38 | 12,89 phút | 3 | 31 | 4 |
| 5 | 24 | 5,45 phút | 2 | 10 | 12 |
| 6 | 7 | 0,43 phút | 2 | 2 | 3 |
| 7 | 10 | 0,80 phút | 2 | 8 | 0 |
| 8 | 10 | 1,49 phút | 8 | 2 | 0 |

### Top 15 test chậm nhất

| TcId | Phase | Trạng thái | Thời gian |
|---|---:|---|---:|
| TC-UC01-N03 | 1 | PASS | 47,7s |
| TC-UC08-P01 | 5 | FAIL | 37,0s |
| TC-UC01-P01 | 1 | FAIL | 35,0s |
| TC-UC08-N01 | 5 | FAIL | 34,7s |
| TC-UC08-N03 | 5 | FAIL | 34,6s |
| TC-UC03-N04 | 1 | FAIL | 26,4s |
| TC-UC14-N02 | 3 | FAIL | 26,3s |
| TC-UC04-N05 | 1 | FAIL | 26,1s |
| TC-UC04-N04 | 1 | FAIL | 26,0s |
| TC-UC04-P02 | 1 | FAIL | 25,9s |
| TC-UC05-P02 | 4 | FAIL | 25,9s |
| TC-UC22-P01 | 4 | FAIL | 25,8s |
| TC-UC05-P04 | 4 | FAIL | 25,7s |
| TC-UC04-N02 | 1 | FAIL | 25,6s |
| TC-UC24-N03 | 4 | FAIL | 25,5s |

### Nguyên nhân chính

- `BasePage.IsDisplayed` dùng `WebDriverWait` đầy đủ 10 giây cho cả trường hợp phần tử không xuất hiện; các hàm kiểm tra lỗi/validation vì vậy có thể mất hàng chục giây mỗi test.
- Tài khoản dùng chung (`nv01`, `nv02`) bị đổi mật khẩu/thông tin/trạng thái mà không khôi phục chắc chắn trong `finally`, gây lỗi dây chuyền ở các giai đoạn sau.
- Mỗi test tạo một ChromeDriver mới ở chế độ incognito, phải tải lại toàn bộ tài nguyên web.
- Đăng nhập qua UI lặp lại gần như mọi test.
- `WebDriverWait` dùng polling interval mặc định 500ms.

## Sau tối ưu

Các lần chạy đo lại (Chrome headless, `Scripts/run-all.ps1`, reset DB mỗi lần):

| Lần chạy | Thời gian | PASS | FAIL | SKIPPED | Ghi chú |
|---|---:|---:|---:|---:|---|
| Run_20261217_175837 | 12,21 phút | 125 | 58 | 19 | Trước loạt sửa race/locator |
| Run_20261217_194251 | 16,57 phút | 131 | 52 | 19 | App bị stall ngẫu nhiên (ping 10-30s) trong các cửa sổ ~5 phút |
| Run_20261217_204435 | 14,39 phút | 131 | 52 | 19 | Sau sửa locator + logout dropdown; vẫn còn cửa sổ stall của app |
| Run_20261217_213837 | 16,23 phút | 138 | 52 | 12 | Thêm stall window trùng UC19/UC25 |
| Run_20261217_221844 | **11,79 phút** | **145** | **45** | **12** | Sau tự chữa HV1 + ExtraChromeArgs; chỉ còn 1 stall window ở UC26 (~3 phút) |
| Run_20261217_223249 | 14,02 phút | 140 | 49 | 13 | Cùng code 221844; thêm stall window UC10/UC26 + flake UC25-N06/UC26-P04 |
| Run_20261217_225411 | 14,05 phút | 145 | 45 | 12 | Sau fix GET-form navigation + UnknownErrorException; trạng thái giống hệt 221844 |
| Run_20261217_231538 | **10,92 phút** | **146** | **44** | **12** | Sau fix alert UC05-N03; stall window dời sang UC15 (~2 phút); UC18-P01 flake stale-element (đã fix selector) |
| Run_20261217_233058 | 11,70 phút | 146 | 44 | 12 | Sau fix GET-filter UC18; flake UC18-N04 (race dialog confirm) |
| Run_20261217_234557 | 12,98 phút | 145 | 45 | 12 | Lần chạy cuối nghiệm thu; cascade từ UC18-P02 (đã fix chờ modal) |

### So với baseline (Run_20261210_212108)

- PASS tăng 61 → **145**; FAIL giảm 100 → **45** nhờ hết lỗi dây chuyền và chờ timeout lãng phí.
- Chỉ 1 test baseline-PASS chuyển FAIL: **TC-PQ-N01** — do thay đổi chính sách phân quyền phía app (`CategoriesController` cho phép EmployeeOrManager), kỳ vọng test đã lỗi thời so với app hiện tại, không phải do tối ưu hạ tầng.
- Thời gian chưa đạt mục tiêu ≤8 phút trên máy này: nguyên nhân chính là **ứng dụng bị stall ngẫu nhiên** (request `/Login/Login` mất 10-30 giây trong các cửa sổ vài phút, đo bằng monitor độc lập — lần chạy 221844 có 1 cửa sổ ~3 phút ngay UC26) cộng RAM máy chỉ 8GB (còn trống ~2GB). Khi không có stall, phần lớn test chạy 0,5-3 giây và tổng thời lượng test chỉ ~9,7 phút.

### FAIL còn lại sau tối ưu (45) — phần lớn là bug/lệch phiên bản app thật

- **UC19 (7 test):** app đang chạy thiếu các trường `#MaxRedeemPct`, `#SpendPerPoint` trên form PointRules và không hiển thị lỗi validation → test FAIL đúng.
- **UC05-P01/P04 + UC24:** bug "successBody" trong pos.js — màn hình thanh toán thành công không hiển thị → `WaitForPaymentSuccess` False (đúng yêu cầu nghiệm thu: vẫn phải FAIL).
- **UC05-N04:** app báo lỗi hội viên khóa qua toast, `#memberResult` vẫn "Khách vãng lai" → assert kỳ vọng text lỗi trong memberResult.
- **UC10-N02:** app đang chạy thiếu `asp-validation-summary` trong Drinks/Form → lỗi trùng tên không hiển thị.
- **UC11-P02/P05, UC12, UC13, UC16-N04, UC17, UC18-N04, UC20, UC26-N04, UC09-N03, UC02/UC04 lẻ:** chủ yếu lệch markup/label giữa bản app deploy và kỳ vọng test, hoặc flake stale-element còn sót.

### Top test chậm sau tối ưu (Run_20261217_221844)

| TcId | Trạng thái | Thời gian | Nguyên nhân |
|---|---|---:|---|
| TC-UC26-P01 | PASS | ~40s | App stall window |
| TC-UC26-P03 | PASS | ~36s | App stall window + recycle browser |
| TC-UC26-P02 | PASS | ~27s | App stall window |
| TC-DX-P01/N01 | PASS | ~6s mỗi test | Logout UI thật qua dropdown |
| Phần lớn test khác | — | 0,3-3s | — |

## Danh sách thay đổi

- **B — gốc rễ timeout:** `BasePage.IsDisplayedQuick`/`WaitAnyVisible` cho mọi kiểm tra "không hiển thị"; `PollingIntervalMs=100`; fail-fast sau đăng nhập; `ScenarioBaseline.RestoreUser` + gọi trong `finally`/TearDown + tự chữa 1 lần khi login fail (`AutoRestoreUserOnLoginFailure`).
- **C — tái sử dụng trình duyệt:** `BrowserSession` giữ 1 ChromeDriver cho cả run (tắt incognito, `PageLoadStrategy=Eager`, tắt ảnh/extension/background networking); cleanup mỗi test = đóng cửa sổ phụ + dismiss alert + xóa storage/cookie; tự phục hồi driver chết; `SlowTestRecycleBrowserMs` recycle khi test treo.
- **D — cookie-cache login:** `SessionCache`/`SessionLogin.AsEmployee|AsManager` cho test không kiểm thử đăng nhập; `Invalidate` khi test đổi tài khoản; giữ UI login thật ở UC01/UC02/UC03/UC04/UC11/DX/PQ.
- **E — đóng gói:** `Scripts/run-all.ps1` (reset DB → chờ app → build → test → tổng kết), `Scripts/run-demo.ps1 -Phases`, `ConfigReader` bind đầy đủ `TestSettings`, README cập nhật 202 test chạy tuần tự.
- **Sửa race/locator (commit a3cb416, 82b1daf):** `WaitForSubmitOutcome`/`WaitForGetSubmit` cho form POST/GET (Drinks, Promotions, AdminBills, Reports, Schedules); `PosPage.Logout` mở dropdown; selector `form[method='get'] button` cho các form lọc; `DbHelper` retry đọc member; `SchedulesPage.GetTableText` retry stale; `BrowserSession` bỏ `about:blank` + `SessionLogin` bỏ qua trang trung gian khi đã ở domain app (tiết kiệm ~1-2 page load/test).

## Công tắc cấu hình

Các cấu hình nằm trong `src/CoffeeShop.Tests/appsettings.json` section `TestSettings` và có thể ghi đè bằng biến môi trường dạng `TestSettings__<Tên>`:

- `NegativeCheckTimeoutMs` (mặc định 1500): timeout ngắn cho kiểm tra phần tử/lỗi không xuất hiện.
- `PollingIntervalMs` (mặc định 100): polling interval của `WebDriverWait`.
- `ReuseBrowser` (mặc định true): tái sử dụng ChromeDriver giữa các test.
- `UseIncognito` (mặc định false khi tái sử dụng): bật lại incognito để quay về hành vi cũ.
- `DisableExtensions`, `DisableBackgroundNetworking`, `NoFirstRun`, `DisableDefaultApps`, `DisableImages`.
- `PageLoadStrategy` (mặc định `Eager`).
- `SessionCacheEnabled` (mặc định true): đăng nhập cookie-cache cho test không kiểm thử đăng nhập.
- `AutoRestoreUserOnLoginFailure` (mặc định true): tự khôi phục tài khoản chuẩn và đăng nhập lại một lần khi cookie/session bị lệch.
- `SlowTestRecycleBrowserMs` (mặc định 30000, 0 = tắt): test chạy quá ngưỡng sẽ khiến browser được khởi động lại cho test tiếp theo.
- `ReuseBrowser=false`: quay về hành vi cũ — ChromeDriver mới cho mỗi test (kèm `UseIncognito`, `PageLoadStrategy=Normal` nếu cần).

## Ghi chú song song hóa

Bộ test vẫn chạy tuần tự (`ParallelScope.None`, `LevelOfParallelism(1)`) vì 202 test case phụ thuộc dữ liệu chung theo thứ tự. Nếu cần nhanh hơn nữa, hướng khả thi là chạy nhiều DB + nhiều instance app theo cổng; chưa triển khai trong lần này.
