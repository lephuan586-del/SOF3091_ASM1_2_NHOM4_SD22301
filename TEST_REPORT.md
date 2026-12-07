# BÁO CÁO KIỂM THỬ TỰ ĐỘNG (TEST_REPORT)

- **Dự án kiểm thử**: `CoffeeShop.Tests` (.NET 8, Selenium WebDriver 4.52, NUnit 3.14)
- **Ứng dụng được kiểm thử**: Hệ thống quản lý quán cà phê **DoMixi Drink** (`NET108_LAB3_NHOM2_SD22301`, ASP.NET Core MVC .NET 10, `http://localhost:5027`)
- **Chế độ chạy**: Song song theo Fixture (`LevelOfParallelism(4)`), Chrome Headless
- **Kết quả xác minh (2 lần chạy liên tiếp song song)**:
  - **Lần 1**: Tổng `38` | Đạt `36` | Trượt `2` | Bỏ qua `0` (3 phút 03 giây)
  - **Lần 2**: Tổng `38` | Đạt `36` | Trượt `2` | Bỏ qua `0` (3 phút 13 giây)

---

## 1. Bảng kết quả Test Case

| Mã | Lớp Test | Tên Test Case | Chức năng / UC | Kết quả |
| :--- | :--- | :--- | :--- | :---: |
| TC01 | `SmokeTests` | `Smoke_TrangDangNhap_HienThiDayDu` | Smoke Login | Đạt |
| TC02 | `SmokeTests` | `Smoke_QuanLy_MoCacManHinhChinh` | Smoke Manager | Đạt |
| TC03 | `SmokeTests` | `Smoke_NhanVien_MoCacManHinhChinh` | Smoke Employee | Đạt |
| TC04 | `LoginTests` | `CaKiemThu_DangNhap_QuanLy_HopLe` | UC01 (Data-Driven) | Đạt |
| TC05 | `LoginTests` | `CaKiemThu_DangNhap_NhanVien_HopLe` | UC01 (Data-Driven) | Đạt |
| TC06 | `LoginTests` | `CaKiemThu_DangNhap_SaiMatKhau_BaoLoi` | UC01 (Data-Driven) | Đạt |
| TC07 | `LoginTests` | `CaKiemThu_DangNhap_EmailKhongTonTai_BaoLoi` | UC01 (Data-Driven) | Đạt |
| TC08 | `LoginTests` | `CaKiemThu_DangNhap_EmailSaiDinhDang_BaoLoi` | UC01 (Data-Driven) | Đạt |
| TC09 | `LoginTests` | `CaKiemThu_DangNhap_BoTrongEmail_BaoLoi` | UC01 (Data-Driven) | Đạt |
| TC10 | `LoginTests` | `CaKiemThu_DangNhap_BoTrongMatKhau_BaoLoi` | UC01 (Data-Driven) | Đạt |
| TC11 | `LoginTests` | `DangNhap_TaiKhoanBiKhoa_HienThiThongBaoBiKhoa` | UC01 (Tài khoản khóa) | Đạt |
| TC12 | `LoginTests` | `PhanQuyen_NhanVienTruyCapTrangQuanLy_BiChanAccessDenied` | Phân quyền Role | Đạt |
| TC13 | `LoginTests` | `PhanQuyen_ChuaDangNhapVaoTrangBaoVe_ChuyenVeLogin` | Cookie Auth | Đạt |
| TC14 | `LoginTests` | `DangXuat_QuanLy_ChuyenVeTrangLogin` | UC01 (Đăng xuất) | Đạt |
| TC15 | `ExplicitWaitTests` | `ExplicitWait_TimNhanhDoUongKhongDau_ChoKetQuaHienThi` | UC21 (Explicit Wait) | Đạt |
| TC16 | `ExplicitWaitTests` | `ExplicitWait_MoModalThanhToan_ChoNutXacNhanKhaDung` | UC24 (Explicit Wait) | Đạt |
| TC17 | `PosSalesTests` | `BanHang_LocTheoDanhMuc_HienThiDungNhomDoUong` | UC22 | Đạt |
| TC18 | `PosSalesTests` | `BanHang_TuyChonDuongDaVaSoLuong_CapNhatGioVaTongTien` | UC05, UC23 | Đạt |
| TC19 | `PosSalesTests` | `BanHang_GanHoiVien_HienThiTenHoiVienTrenPhieu` | UC24 | Đạt |
| TC20 | `PosSalesTests` | `BanHang_LuuPhieuChoThanhToan_XuatHienTrongMyBills` | UC05, UC08 | Đạt |
| TC21 | `PosSalesTests` | `BanHang_ThanhToanTienMatNgay_HienThiManHinhThanhCong` | UC24 | **Trượt (Bug #1)** |
| TC22 | `CatalogAdminTests` | `CaKiemThu_ThemDanhMuc_HopLe` | UC09 (Data-Driven) | Đạt |
| TC23 | `CatalogAdminTests` | `CaKiemThu_ThemDanhMuc_BoTrongTen_BaoLoi` | UC09 (Data-Driven) | Đạt |
| TC24 | `CatalogAdminTests` | `DanhMuc_SuaVaXoa_ThanhCong` | UC09 | Đạt |
| TC25 | `CatalogAdminTests` | `CaKiemThu_ThemDoUong_HopLe` | UC10 (Data-Driven) | Đạt |
| TC26 | `CatalogAdminTests` | `CaKiemThu_ThemDoUong_BoTrongTen_BaoLoi` | UC10 (Data-Driven) | Đạt |
| TC27 | `CatalogAdminTests` | `CaKiemThu_ThemDoUong_GiaBangKhong_BaoLoi` | UC10 (Data-Driven) | Đạt |
| TC28 | `CatalogAdminTests` | `NhanVien_ThemMoiVaKhoaMoTaiKhoan_ThanhCong` | UC11 | **Trượt (Bug #2)** |
| TC29 | `CatalogAdminTests` | `KhuyenMai_ThemVaXoa_ThanhCong` | UC25 | Đạt |
| TC30 | `CatalogAdminTests` | `CaLamViec_ThemVaXoa_ThanhCong` | UC26 | Đạt |
| TC31 | `MemberTests` | `CaKiemThu_DangKyHoiVien_HopLe` | UC15 (Data-Driven) | Đạt |
| TC32 | `MemberTests` | `CaKiemThu_DangKyHoiVien_BoTrongHoTen_BaoLoi` | UC15 (Data-Driven) | Đạt |
| TC33 | `MemberTests` | `CaKiemThu_DangKyHoiVien_SoDienThoaiSai_BaoLoi` | UC15 (Data-Driven) | Đạt |
| TC34 | `MemberTests` | `CaKiemThu_DangKyHoiVien_ChuaDongYLuuThongTin_BaoLoi` | UC15 (Data-Driven) | Đạt |
| TC35 | `MemberTests` | `HoiVien_TraCuuSuaVaXemLichSu_ThanhCong` | UC14, UC16, UC17 | Đạt |
| TC36 | `MemberTests` | `QuyTacDiem_XemVaCapNhat_ThanhCong` | UC19 | Đạt |
| TC37 | `ReportTests` | `BaoCao_DoanhThu_MoVaLocTheoKhoangThoiGian` | UC13 | Đạt |
| TC38 | `ReportTests` | `BaoCao_HoiVien_MoThanhCong` | UC20 | Đạt |

---

## 2. Danh sách lỗi thật (Bugs) phát hiện trong ứng dụng CoffeeApp

1. **Bug #1 — Màn hình thanh toán thành công trên POS bị lỗi JavaScript (`successBody` không tồn tại)**
   - **Test case phát hiện**: `BanHang_ThanhToanTienMatNgay_HienThiManHinhThanhCong`
   - **Vị trí**: `CoffeeApp\NET108_LAB3_NHOM2_SD22301\wwwroot\js\pos.js` (dòng 586) và `Views\Bills\_Pos.cshtml` (dòng 185).
   - **Mô tả**: Hàm `showSuccess(j)` trong `pos.js` gán `$('successBody').innerHTML = ...`, nhưng trong `_Pos.cshtml` chỉ có `<div id="successWrap" class="d-none"></div>` mà không có phần tử `id="successBody"`. Khi thanh toán thành công từ server, JS ném `TypeError` và rơi vào `catch`, hiển thị thông báo *"Mất kết nối, thử lại"* thay vì màn hình *"Thanh toán thành công"*.

2. **Bug #2 — Tạo/sửa nhân viên luôn bị lưu trạng thái "Bị khóa" dù đã chọn "Hoạt động"**
   - **Test case phát hiện**: `NhanVien_ThemMoiVaKhoaMoTaiKhoan_ThanhCong`
   - **Vị trí**: `CoffeeApp\NET108_LAB3_NHOM2_SD22301\Views\Users\Form.cshtml` (dòng 37–45).
   - **Mô tả**: Form đặt `<input type="hidden" name="Active" value="false" />` **trước** `<input type="checkbox" name="Active" value="true" ... />` (tương tự với `Role`). Theo cơ chế Model Binding của ASP.NET Core MVC, giá trị đầu tiên (`"false"`) được ưu tiên bind, khiến `model.Active` luôn là `false` (*Bị khóa*) khi tạo mới nhân viên dù checkbox *Hoạt động* đang được chọn.

3. **Ghi chú thêm về seed DB (`QuanLyQuanCafeDB.sql` vs `AuthUtil.VerifyPassword`)**:
   - File `QuanLyQuanCafeDB.sql` hash mật khẩu các tài khoản mẫu (`quanly@quancafe.vn`, `mai.tt@quancafe.vn`, ...) bằng `HASHBYTES('SHA2_256', '123456')`, trong khi `Utils\FileUtil.cs` (`AuthUtil.VerifyPassword`) chỉ kiểm tra BCrypt (`$2...`) hoặc plain text. Ngoài ra, `Program.cs` chỉ seed `manager@domixi.com` / `staff@domixi.com` khi bảng `users` trống.

---

## 3. Danh sách file đã sửa trong dự án cà phê (`CoffeeApp`)

- **Không có file source code nào trong `CoffeeApp` bị sửa đổi.** Toàn bộ locator trong bộ test được viết trực tiếp dựa trên `id`, `name`, `class` có sẵn trong các file `.cshtml` và `.js` của `CoffeeApp`.
