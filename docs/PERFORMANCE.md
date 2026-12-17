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

_Sẽ cập nhật sau khi chạy đo lại._

## Danh sách thay đổi

_Sẽ cập nhật theo từng commit._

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

## Ghi chú song song hóa

Bộ test vẫn chạy tuần tự (`ParallelScope.None`, `LevelOfParallelism(1)`) vì 202 test case phụ thuộc dữ liệu chung theo thứ tự. Nếu cần nhanh hơn nữa, hướng khả thi là chạy nhiều DB + nhiều instance app theo cổng; chưa triển khai trong lần này.
