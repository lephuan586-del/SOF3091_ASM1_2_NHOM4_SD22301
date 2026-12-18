using CoffeeShop.Tests.Config;

namespace CoffeeShop.Tests.Scenario
{
    /// <summary>
    /// Mô tả đầy đủ một test case để xuất báo cáo Excel:
    /// điều kiện tiên quyết, các bước thực hiện, dữ liệu kiểm thử, điều kiện sau khi chạy.
    /// </summary>
    public sealed record ScenarioDetail(string PreCondition, string Steps, string TestData, string PostCondition);

    /// <summary>
    /// Từ điển TcId -> ScenarioDetail cho toàn bộ 202 test case trong ScenarioCatalog.
    /// Nội dung được viết dựa trên mã nguồn test thực tế trong ScenarioTests/Phase1..Phase8.
    /// </summary>
    public static class ScenarioDetails
    {
        /// <summary>Tên chức năng hiển thị ở cột TEST SCENARIO, định dạng "UCxx - Tên".</summary>
        public static readonly IReadOnlyDictionary<string, string> ScenarioNames =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["UC01"] = "UC01 - Đăng nhập",
                ["UC02"] = "UC02 - Quên mật khẩu",
                ["UC03"] = "UC03 - Đổi mật khẩu",
                ["UC04"] = "UC04 - Sửa thông tin cá nhân",
                ["UC05"] = "UC05 - Lập phiếu bán hàng",
                ["UC06"] = "UC06 - Sửa phiếu bán hàng",
                ["UC07"] = "UC07 - Xem chi tiết hóa đơn",
                ["UC08"] = "UC08 - Xem hóa đơn của tôi",
                ["UC09"] = "UC09 - Quản lý loại đồ uống",
                ["UC10"] = "UC10 - Quản lý đồ uống",
                ["UC11"] = "UC11 - Quản lý nhân viên",
                ["UC12"] = "UC12 - Quản lý hóa đơn",
                ["UC13"] = "UC13 - Báo cáo thống kê",
                ["UC14"] = "UC14 - Tra cứu hội viên",
                ["UC15"] = "UC15 - Đăng ký hội viên",
                ["UC16"] = "UC16 - Sửa thông tin hội viên",
                ["UC17"] = "UC17 - Xem lịch sử hội viên",
                ["UC18"] = "UC18 - Quản lý hội viên",
                ["UC19"] = "UC19 - Quy tắc tích điểm",
                ["UC20"] = "UC20 - Báo cáo hội viên",
                ["UC21"] = "UC21 - Tìm nhanh đồ uống",
                ["UC22"] = "UC22 - Tìm theo loại đồ uống",
                ["UC23"] = "UC23 - Tùy chọn đường/đá",
                ["UC24"] = "UC24 - Thanh toán",
                ["UC25"] = "UC25 - Quản lý khuyến mãi",
                ["UC26"] = "UC26 - Quản lý ca làm việc",
                ["PQ"] = "PQ - Phân quyền",
                ["DX"] = "DX - Đăng xuất",
            };

        /// <summary>Lấy tên chức năng cho cột TEST SCENARIO theo mã UC/PQ/DX của TcId.</summary>
        public static string GetScenarioName(string tcId)
        {
            var uc = tcId.Split('-').ElementAtOrDefault(1) ?? string.Empty;
            return ScenarioNames.TryGetValue(uc, out var name) ? name : uc;
        }

        public static IReadOnlyDictionary<string, ScenarioDetail> All { get; }

        private static string AppUrl => ConfigReader.Settings.BaseUrl;

        private static string Num(params string[] lines)
            => string.Join("\n", lines.Select((l, i) => $"{i + 1}. {l}"));

        /// <summary>Pre-condition: tự động thêm dòng "Ứng dụng chạy tại ..." rồi đánh số.</summary>
        private static string Pre(params string[] lines)
            => Num(new[] { $"Ứng dụng chạy tại {AppUrl}" }.Concat(lines).ToArray());

        private static string Steps(params string[] lines) => Num(lines);

        private static string Data(params string[] lines) => string.Join("\n", lines);

        private static string Post(params string[] lines) => string.Join("\n", lines);

        private static ScenarioDetail D(string pre, string steps, string data, string post)
            => new(pre, steps, data, post);

        static ScenarioDetails()
        {
            var map = new Dictionary<string, ScenarioDetail>(StringComparer.OrdinalIgnoreCase);
            void Add(string tcId, string pre, string steps, string data, string post)
                => map[tcId] = D(pre, steps, data, post);

            // ==================== GIAI ĐOẠN 1: XÁC THỰC & TÀI KHOẢN CÁ NHÂN ====================
            Add("TC-UC01-P01",
                Pre("Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Mở trang /Login/Login",
                    $"Nhập Email {ScenarioData.Nv01Email} và mật khẩu {ScenarioData.Nv01Pass}",
                    "Nhấn Đăng nhập",
                    "Kiểm tra giao diện sau đăng nhập"),
                Data($"Email: {ScenarioData.Nv01Email}", $"Mật khẩu: {ScenarioData.Nv01Pass}"),
                Post("Phiên đăng nhập vai trò Employee được thiết lập",
                    "Điều hướng tới /Bills/Create (POS)",
                    "Không có menu quản lý (Users/Reports)"));

            Add("TC-UC01-P02",
                Pre("Tài khoản quản lý đang hoạt động"),
                Steps("Mở trang /Login/Login",
                    $"Nhập Email {ScenarioData.ManagerEmail} và mật khẩu {ScenarioData.ManagerPassword}",
                    "Nhấn Đăng nhập",
                    "Kiểm tra giao diện AdminDashboard"),
                Data($"Email: {ScenarioData.ManagerEmail}", $"Mật khẩu: {ScenarioData.ManagerPassword}"),
                Post("Phiên đăng nhập vai trò Manager được thiết lập",
                    "Điều hướng tới /Home/AdminDashboard",
                    "Hiển thị menu quản lý, thống kê, hội viên, khuyến mãi, ca làm việc"));

            Add("TC-UC01-P03",
                Pre("Tài khoản nv01 tồn tại trong bảng users"),
                Steps("Truy vấn DB lấy giá trị cột password của tài khoản nv01",
                    "Kiểm tra định dạng chuỗi hash"),
                Data("Bảng: users", "Cột: password", $"Tài khoản: {ScenarioData.Nv01Email}"),
                Post("Không thay đổi dữ liệu",
                    "Mật khẩu lưu dạng mã hóa (BCrypt $2... hoặc SHA-256 64 ký tự), không phải văn bản thuần"));

            Add("TC-UC01-N01",
                Pre("Tài khoản nv01 đang hoạt động"),
                Steps("Mở trang /Login/Login",
                    $"Nhập Email {ScenarioData.Nv01Email} và mật khẩu sai 'Sai@1234'",
                    "Nhấn Đăng nhập",
                    "Kiểm tra thông báo lỗi và URL"),
                Data($"Email: {ScenarioData.Nv01Email}", "Mật khẩu: Sai@1234 (sai)"),
                Post("Ở lại trang /Login/Login",
                    "Hiển thị 'Tên đăng nhập hoặc mật khẩu không đúng'"));

            Add("TC-UC01-N02",
                Pre("Tài khoản nv01 đang hoạt động"),
                Steps("Mở trang /Login/Login",
                    "Nhập Email không tồn tại 'khong.co@domixi.vn' và mật khẩu bất kỳ",
                    "Nhấn Đăng nhập",
                    "Kiểm tra thông báo lỗi và URL"),
                Data("Email: khong.co@domixi.vn", "Mật khẩu: BatKy@123"),
                Post("Ở lại trang /Login/Login",
                    "Cùng thông báo 'Tên đăng nhập hoặc mật khẩu không đúng', không tiết lộ tài khoản tồn tại"));

            Add("TC-UC01-N03",
                Pre("Tài khoản nv01 đang hoạt động"),
                Steps("Mở /Login/Login, để trống cả Email và Mật khẩu rồi nhấn Đăng nhập",
                    "Mở lại /Login/Login, nhập Email nhưng để trống Mật khẩu rồi nhấn Đăng nhập",
                    "Mở lại /Login/Login, để trống Email nhưng nhập Mật khẩu rồi nhấn Đăng nhập",
                    "Kiểm tra thông báo lỗi ở từng lần"),
                Data($"Email: {ScenarioData.Nv01Email}", $"Mật khẩu: {ScenarioData.Nv01Pass}"),
                Post("Không thực hiện xác thực",
                    "Cả 3 trường hợp đều báo bắt buộc nhập"));

            Add("TC-UC01-N05",
                Pre("Chưa đăng nhập (phiên ẩn danh)"),
                Steps("Mở trình duyệt ở trạng thái chưa đăng nhập",
                    "Gõ trực tiếp địa chỉ /Bills/Create",
                    "Chờ điều hướng và kiểm tra URL"),
                Data("URL: /Bills/Create"),
                Post("Bị chuyển hướng về trang /Login/Login",
                    "Không truy cập được trang Phiếu bán hàng"));

            Add("TC-UC02-P01",
                Pre("Tài khoản nv01 đang hoạt động"),
                Steps("Mở trang /ForgotPassword/Index",
                    $"Nhập Email {ScenarioData.Nv01Email} và gửi yêu cầu",
                    "Truy vấn DB đọc reset_code và reset_expired_at của users"),
                Data($"Email: {ScenarioData.Nv01Email}"),
                Post("Bảng users của nv01 có reset_code và reset_expired_at được ghi mới"));

            Add("TC-UC02-P02",
                Pre("Tài khoản nv01 đang hoạt động, đã chạy TC-UC02-P01 (có reset_code)"),
                Steps("Mở /ForgotPassword/Index và nhập email nv01 để lấy mã",
                    "Đọc reset_code từ DB",
                    "Nhập mã xác nhận, mật khẩu mới 'Nhanvien@456' và xác nhận rồi gửi",
                    "Đăng nhập bằng mật khẩu mới để kiểm tra",
                    "Đổi mật khẩu lại về chuẩn qua /Profile/ChangePassword",
                    "Khôi phục baseline tài khoản nv01"),
                Data($"Email: {ScenarioData.Nv01Email}", "Mã: reset_code đọc từ DB", "Mật khẩu mới: Nhanvien@456"),
                Post("Báo đặt lại mật khẩu thành công",
                    "Đăng nhập được bằng mật khẩu mới, mật khẩu cũ không dùng được",
                    "Mật khẩu được khôi phục về Nhanvien@123 sau test"));

            Add("TC-UC02-N01",
                Pre("Tài khoản nv01 đang hoạt động"),
                Steps("Mở /ForgotPassword/Index",
                    "Nhập Email không tồn tại 'khongtontai@domixi.vn' và gửi",
                    "Kiểm tra thông báo lỗi"),
                Data("Email: khongtontai@domixi.vn"),
                Post("Báo lỗi tài khoản không tồn tại",
                    "Cho nhập lại email"));

            Add("TC-UC02-N02",
                Pre("Tài khoản nv01 đang hoạt động"),
                Steps("Mở /ForgotPassword/Index, nhập email nv01 và gửi",
                    "Nhập mã xác nhận sai '000000' cùng mật khẩu mới",
                    "Kiểm tra thông báo lỗi"),
                Data($"Email: {ScenarioData.Nv01Email}", "Mã xác nhận: 000000 (sai)", "Mật khẩu mới: Nhanvien@456"),
                Post("Báo lỗi mã xác nhận sai",
                    "Mật khẩu không bị thay đổi"));

            Add("TC-UC02-N03",
                Pre("Tài khoản nv01 đang hoạt động, đã chạy TC-UC02-P01 (có reset_code)"),
                Steps("Mở /ForgotPassword/Index, nhập email nv01 và gửi",
                    "Đọc reset_code từ DB rồi chỉnh reset_expired_at về quá khứ",
                    "Nhập mã đúng kèm mật khẩu mới và gửi",
                    "Kiểm tra thông báo lỗi"),
                Data($"Email: {ScenarioData.Nv01Email}", "Mã: reset_code đọc từ DB (đã hết hạn)"),
                Post("Báo mã xác nhận đã hết hạn",
                    "Mật khẩu không bị thay đổi"));

            Add("TC-UC02-N04",
                Pre("Tài khoản nv01 đang hoạt động, đã chạy TC-UC02-P01 (có reset_code)"),
                Steps("Mở /ForgotPassword/Index, nhập email nv01 và gửi",
                    "Đọc reset_code từ DB",
                    "Nhập mã đúng nhưng mật khẩu mới '123' không đạt yêu cầu",
                    "Kiểm tra thông báo lỗi"),
                Data($"Email: {ScenarioData.Nv01Email}", "Mật khẩu mới: 123 (không đạt yêu cầu)"),
                Post("Báo lỗi mật khẩu mới không đạt yêu cầu",
                    "Mật khẩu không bị thay đổi"));

            Add("TC-UC02-N05",
                Pre("Tài khoản nv01 đang hoạt động, đã chạy TC-UC02-P01 (có reset_code)"),
                Steps("Đặt lại mật khẩu thành công bằng mã từ DB",
                    "Mở lại /ForgotPassword/Reset và dùng lại mã cũ",
                    "Kiểm tra thông báo lỗi",
                    "Đăng nhập bằng mật khẩu mới và đổi lại mật khẩu chuẩn",
                    "Khôi phục baseline tài khoản nv01"),
                Data($"Email: {ScenarioData.Nv01Email}", "Mã: reset_code đã dùng (tái sử dụng)"),
                Post("Không chấp nhận mã đã dùng",
                    "Mật khẩu được khôi phục về Nhanvien@123 sau test"));

            Add("TC-UC03-P01",
                Pre("Tài khoản nv01 đang hoạt động, mật khẩu chuẩn Nhanvien@123"),
                Steps("Đăng nhập nv01 rồi mở /Profile/ChangePassword",
                    $"Nhập mật khẩu hiện tại {ScenarioData.Nv01Pass}, mật khẩu mới 'Nhanvien@789' và xác nhận",
                    "Đăng xuất, đăng nhập lại bằng mật khẩu mới",
                    "Đổi mật khẩu lại về chuẩn Nhanvien@123",
                    "Khôi phục baseline tài khoản nv01"),
                Data($"Email: {ScenarioData.Nv01Email}", $"Mật khẩu hiện tại: {ScenarioData.Nv01Pass}", "Mật khẩu mới: Nhanvien@789"),
                Post("Báo đổi mật khẩu thành công",
                    "Đăng nhập được bằng mật khẩu mới, mật khẩu lưu dạng mã hóa",
                    "Mật khẩu được khôi phục về Nhanvien@123 sau test"));

            Add("TC-UC03-N01",
                Pre("Tài khoản nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Profile/ChangePassword",
                    "Nhập mật khẩu hiện tại sai 'Sai@1234' cùng mật khẩu mới",
                    "Kiểm tra thông báo lỗi"),
                Data("Mật khẩu hiện tại: Sai@1234 (sai)", "Mật khẩu mới: Nhanvien@789"),
                Post("Báo lỗi, mật khẩu không thay đổi"));

            Add("TC-UC03-N02",
                Pre("Tài khoản nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Profile/ChangePassword",
                    $"Nhập mật khẩu hiện tại {ScenarioData.Nv01Pass}, mật khẩu mới 'Nhanvien@789' nhưng xác nhận 'Nhanvien@000'",
                    "Kiểm tra thông báo lỗi"),
                Data($"Mật khẩu hiện tại: {ScenarioData.Nv01Pass}", "Mật khẩu mới: Nhanvien@789", "Xác nhận: Nhanvien@000 (không khớp)"),
                Post("Báo lỗi mật khẩu xác nhận không khớp"));

            Add("TC-UC03-N03",
                Pre("Tài khoản nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Profile/ChangePassword",
                    $"Nhập mật khẩu hiện tại {ScenarioData.Nv01Pass} và mật khẩu mới trùng mật khẩu cũ",
                    "Kiểm tra thông báo lỗi"),
                Data($"Mật khẩu hiện tại: {ScenarioData.Nv01Pass}", $"Mật khẩu mới: {ScenarioData.Nv01Pass} (trùng cũ)"),
                Post("Báo lỗi trùng mật khẩu cũ"));

            Add("TC-UC03-N04",
                Pre("Tài khoản nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Profile/ChangePassword",
                    $"Nhập mật khẩu hiện tại {ScenarioData.Nv01Pass}, mật khẩu mới 'abc'",
                    "Kiểm tra thông báo lỗi"),
                Data($"Mật khẩu hiện tại: {ScenarioData.Nv01Pass}", "Mật khẩu mới: abc (không đạt yêu cầu)"),
                Post("Báo lỗi mật khẩu mới không đạt yêu cầu"));

            Add("TC-UC03-N05",
                Pre("Tài khoản nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Profile/ChangePassword",
                    "Để trống cả 3 ô mật khẩu rồi nhấn Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data("Mật khẩu hiện tại: (trống)", "Mật khẩu mới: (trống)", "Xác nhận: (trống)"),
                Post("Báo bắt buộc nhập"));

            Add("TC-UC03-N06",
                Pre("Chưa đăng nhập (phiên ẩn danh)"),
                Steps("Mở trình duyệt ở trạng thái chưa đăng nhập",
                    "Gõ trực tiếp địa chỉ /Profile/ChangePassword",
                    "Chờ điều hướng và kiểm tra URL"),
                Data("URL: /Profile/ChangePassword"),
                Post("Bị chuyển hướng về trang /Login/Login"));

            Add("TC-UC04-P01",
                Pre("Tài khoản nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Profile/Edit",
                    "Sửa Họ tên 'Nguyễn Văn Nam', SĐT '0911111112', Email 'nv01.moi@domixi.vn' rồi Lưu",
                    "Mở lại /Profile/Edit kiểm tra dữ liệu mới",
                    "Khôi phục dữ liệu chuẩn, đăng xuất và đăng nhập lại bằng email chuẩn",
                    "Khôi phục baseline tài khoản nv01"),
                Data("Họ tên: Nguyễn Văn Nam", "SĐT: 0911111112", "Email: nv01.moi@domixi.vn"),
                Post("Báo lưu thành công, mở lại thấy dữ liệu mới",
                    "Đăng nhập được bằng email mới",
                    "Dữ liệu được khôi phục về chuẩn sau test"));

            Add("TC-UC04-P02",
                Pre("Tài khoản nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Profile/Edit",
                    "Sửa vài trường thông tin cá nhân rồi nhấn Hủy",
                    "Mở lại /Profile/Edit kiểm tra giá trị"),
                Data("Họ tên nháp: Tên Nháp Hủy", "SĐT nháp: 0999888777"),
                Post("Giữ nguyên thông tin cũ của tài khoản nv01"));

            Add("TC-UC04-N01",
                Pre("Tài khoản nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Profile/Edit",
                    "Xóa trống ô Họ tên rồi nhấn Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data("Họ tên: (trống)", $"SĐT: {ScenarioData.Nv01Phone}", $"Email: {ScenarioData.Nv01Email}"),
                Post("Báo lỗi bắt buộc, thông tin không được lưu"));

            Add("TC-UC04-N02",
                Pre("Tài khoản nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Profile/Edit",
                    "Nhập Email sai định dạng 'nv01@' rồi Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data($"Họ tên: {ScenarioData.Nv01Name}", $"SĐT: {ScenarioData.Nv01Phone}", "Email: nv01@ (sai định dạng)"),
                Post("Báo lỗi định dạng email, không lưu"));

            Add("TC-UC04-N03",
                Pre("Tài khoản nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Profile/Edit",
                    "Nhập SĐT sai định dạng 'abc123' rồi Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data($"Họ tên: {ScenarioData.Nv01Name}", "SĐT: abc123 (sai định dạng)", $"Email: {ScenarioData.Nv01Email}"),
                Post("Báo lỗi định dạng SĐT, không lưu"));

            Add("TC-UC04-N04",
                Pre("Tài khoản nv01 và quản lý đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Profile/Edit",
                    $"Nhập Email trùng tài khoản khác '{ScenarioData.ManagerEmail}' rồi Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data($"Họ tên: {ScenarioData.Nv01Name}", $"SĐT: {ScenarioData.Nv01Phone}", $"Email: {ScenarioData.ManagerEmail} (trùng)"),
                Post("Báo email đã được sử dụng, không lưu"));

            Add("TC-UC04-N05",
                Pre("Tài khoản nv01 và quản lý đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Profile/Edit",
                    $"Nhập SĐT trùng tài khoản khác '{ScenarioData.ManagerPhone}' rồi Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data($"Họ tên: {ScenarioData.Nv01Name}", $"SĐT: {ScenarioData.ManagerPhone} (trùng)", $"Email: {ScenarioData.Nv01Email}"),
                Post("Báo lỗi trùng SĐT, không lưu"));

            // ==================== GIAI ĐOẠN 2: DỮ LIỆU NỀN ====================
            Add("TC-UC09-P01",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Categories/Index",
                    "Nhấn Thêm loại, nhập tên và mô tả rồi Lưu",
                    "Lặp lại cho 4 loại đồ uống",
                    "Mở lại danh sách và kiểm tra"),
                Data($"Loại 1: {ScenarioData.CatCoffee} - Mô tả {ScenarioData.CatCoffee}",
                    $"Loại 2: {ScenarioData.CatTea} - Mô tả {ScenarioData.CatTea}",
                    $"Loại 3: {ScenarioData.CatSmoothie} - Mô tả {ScenarioData.CatSmoothie}",
                    $"Loại 4: {ScenarioData.CatTemp} - Mô tả {ScenarioData.CatTemp}"),
                Post("4 loại đồ uống lưu thành công và hiện trong danh sách"));

            Add("TC-UC09-P02",
                Pre("Đã chạy TC-UC09-P01 (đã tạo loại Trà)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Categories/Index",
                    $"Tìm dòng loại '{ScenarioData.CatTea}', mở màn sửa",
                    "Sửa mô tả thành 'Trà trái cây và trà sữa' rồi Lưu",
                    "Mở lại danh sách kiểm tra"),
                Data($"Loại: {ScenarioData.CatTea}", "Mô tả mới: Trà trái cây và trà sữa"),
                Post($"Danh sách cập nhật đúng mô tả mới của loại {ScenarioData.CatTea}"));

            Add("TC-UC09-P03",
                Pre("Đã chạy TC-UC09-P01 (đã có loại Cà phê)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Categories/Index",
                    "Nhập từ khóa 'Cà' vào ô tìm kiếm và nhấn Tìm",
                    "Kiểm tra các loại hiển thị"),
                Data("Từ khóa tìm kiếm: Cà"),
                Post($"Chỉ hiện các loại khớp từ khóa (có {ScenarioData.CatCoffee}, không có {ScenarioData.CatTea})"));

            Add("TC-UC09-P04",
                Pre("Đã chạy TC-UC09-P01 (đã có Loại tạm, chưa có đồ uống)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Categories/Index",
                    $"Tìm dòng '{ScenarioData.CatTemp}', nhấn Xóa và xác nhận",
                    "Mở lại danh sách kiểm tra"),
                Data($"Loại cần xóa: {ScenarioData.CatTemp}"),
                Post($"Loại {ScenarioData.CatTemp} bị xóa thành công, biến mất khỏi danh sách"));

            Add("TC-UC09-P05",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Categories/Index",
                    "Nhấn Thêm loại, nhập tên 'Loại Nháp Hủy' và mô tả",
                    "Nhấn Hủy/quay lại không lưu",
                    "Mở lại danh sách kiểm tra"),
                Data("Tên loại nháp: Loại Nháp Hủy"),
                Post("Không có loại mới nào được tạo, dữ liệu danh sách giữ nguyên"));

            Add("TC-UC09-N01",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Categories/Index",
                    "Nhấn Thêm loại, để trống ô Tên, nhập mô tả rồi Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data("Tên loại: (trống)", "Mô tả: Không tên"),
                Post("Báo lỗi bắt buộc nhập tên, không lưu loại mới"));

            Add("TC-UC09-N02",
                Pre("Đã chạy TC-UC09-P01 (đã có loại Cà phê)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Categories/Index",
                    "Nhấn Thêm loại, nhập tên 'cà phê' (trùng không phân biệt hoa thường)",
                    "Nhấn Lưu và kiểm tra thông báo lỗi"),
                Data($"Tên loại trùng: cà phê (đã có {ScenarioData.CatCoffee})"),
                Post("Báo trùng tên loại đồ uống, không lưu"));

            Add("TC-UC10-P01",
                Pre("Đã chạy TC-UC09-P01 (đã có đủ loại đồ uống)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Drinks/Index",
                    "Nhấn Thêm đồ uống, chọn loại, nhập tên, giá, mô tả rồi Lưu",
                    "Lặp lại cho 4 đồ uống chuẩn",
                    "Mở lại danh sách kiểm tra"),
                Data($"Đồ uống 1: {ScenarioData.DrinkMilkCoffee} - {ScenarioData.PriceMilkCoffee}đ - {ScenarioData.CatCoffee}",
                    $"Đồ uống 2: {ScenarioData.DrinkBlackCoffee} - {ScenarioData.PriceBlackCoffee}đ - {ScenarioData.CatCoffee}",
                    $"Đồ uống 3: {ScenarioData.DrinkPeachTea} - {ScenarioData.PricePeachTea}đ - {ScenarioData.CatTea}",
                    $"Đồ uống 4: {ScenarioData.DrinkAvocadoSmoothie} - {ScenarioData.PriceAvocadoSmoothie}đ - {ScenarioData.CatSmoothie}"),
                Post("4 đồ uống hiện trong danh sách đúng loại, đúng giá, đang kinh doanh"));

            Add("TC-UC09-N03",
                Pre("Đã chạy TC-UC10-P01 (loại Cà phê đã có đồ uống)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Categories/Index",
                    $"Tìm dòng '{ScenarioData.CatCoffee}', nhấn Xóa và xác nhận",
                    "Mở lại danh sách kiểm tra"),
                Data($"Loại cần xóa: {ScenarioData.CatCoffee}"),
                Post($"Từ chối xóa loại đã có đồ uống, yêu cầu xử lý đồ uống trước; {ScenarioData.CatCoffee} vẫn còn trong danh sách"));

            Add("TC-UC10-P02",
                Pre("Đã chạy TC-UC10-P01 (đã có Cà phê đen)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Drinks/Index",
                    $"Mở sửa '{ScenarioData.DrinkBlackCoffee}', đổi giá thành 26000 rồi Lưu",
                    "Kiểm tra giá mới trên danh sách",
                    "Sửa lại giá về 25000"),
                Data($"Đồ uống: {ScenarioData.DrinkBlackCoffee}", "Giá mới: 26000", $"Giá khôi phục: {ScenarioData.PriceBlackCoffee}"),
                Post("Giá cập nhật thành công rồi được khôi phục về giá chuẩn"));

            Add("TC-UC10-P03",
                Pre("Đã chạy TC-UC10-P01 (đã có đồ uống)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Drinks/Index",
                    "Nhập từ khóa 'trà' vào ô lọc tên và nhấn Lọc",
                    "Kiểm tra kết quả",
                    "Chọn loại 'Cà phê' trong bộ lọc danh mục và nhấn Lọc",
                    "Kiểm tra kết quả"),
                Data("Từ khóa: trà", $"Danh mục: {ScenarioData.CatCoffee}"),
                Post($"Kết quả đúng với từ khóa 'trà' (có {ScenarioData.DrinkPeachTea}) và đúng với bộ lọc loại {ScenarioData.CatCoffee}"));

            Add("TC-UC10-P04",
                Pre("Đã chạy TC-UC10-P01 (đã có Sinh tố bơ)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Drinks/Index",
                    $"Mở sửa '{ScenarioData.DrinkAvocadoSmoothie}', bỏ chọn Đang kinh doanh rồi Lưu",
                    "Kiểm tra trạng thái trên danh sách"),
                Data($"Đồ uống: {ScenarioData.DrinkAvocadoSmoothie}", "Trạng thái: Ngừng kinh doanh"),
                Post($"{ScenarioData.DrinkAvocadoSmoothie} chuyển sang ngừng bán, không hiện khi lập phiếu"));

            Add("TC-UC10-N01",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Drinks/Index",
                    "Nhấn Thêm đồ uống, để trống ô Tên, nhập giá và chọn loại rồi Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data("Tên: (trống)", "Giá: 25000", $"Loại: {ScenarioData.CatCoffee}"),
                Post("Báo lỗi bắt buộc nhập tên, không lưu"));

            Add("TC-UC10-N02",
                Pre("Đã chạy TC-UC10-P01 (đã có Cà phê sữa trong loại Cà phê)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Drinks/Index",
                    "Nhấn Thêm đồ uống, nhập lại tên 'Cà phê sữa' vào cùng loại Cà phê",
                    "Nhấn Lưu và kiểm tra thông báo lỗi"),
                Data($"Tên trùng: {ScenarioData.DrinkMilkCoffee}", $"Loại: {ScenarioData.CatCoffee}", "Giá: 29000"),
                Post("Báo trùng tên trong cùng loại đồ uống, không lưu"));

            Add("TC-UC10-N03",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Drinks/Index",
                    "Nhấn Thêm đồ uống, nhập tên 'Món Giá 0', giá 0, chọn loại rồi Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data("Tên: Món Giá 0", "Giá: 0", $"Loại: {ScenarioData.CatCoffee}"),
                Post("Báo lỗi giá bán phải lớn hơn 0, không lưu"));

            Add("TC-UC10-N04",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Drinks/Index",
                    "Nhấn Thêm đồ uống, nhập tên 'Món Giá Âm', giá -5000, chọn loại rồi Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data("Tên: Món Giá Âm", "Giá: -5000", $"Loại: {ScenarioData.CatCoffee}"),
                Post("Báo lỗi giá bán không hợp lệ, không lưu"));

            Add("TC-UC10-N05",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Drinks/Index",
                    "Nhấn Thêm đồ uống, nhập tên 'Món Giá Chữ', giá 'abc', chọn loại rồi Lưu",
                    "Kiểm tra trang không chuyển đi và thông báo lỗi"),
                Data("Tên: Món Giá Chữ", "Giá: abc (không phải số)", $"Loại: {ScenarioData.CatCoffee}"),
                Post("Báo lỗi định dạng giá, ở lại trang tạo, không lưu"));

            Add("TC-UC10-N06",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Drinks/Index",
                    "Nhấn Thêm đồ uống, xóa trắng ô chọn Loại",
                    "Nhập tên 'Món Thiếu Loại', giá 25000 rồi Lưu",
                    "Kiểm tra trang không chuyển đi"),
                Data("Tên: Món Thiếu Loại", "Giá: 25000", "Loại: (không chọn)"),
                Post("Báo lỗi bắt buộc chọn loại, ở lại trang tạo, không lưu"));

            Add("TC-UC11-P01",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Users/Index",
                    $"Kiểm tra nv02 đã có chưa; nếu chưa, nhấn Thêm và tạo tài khoản {ScenarioData.Nv02Name}",
                    "Mở lại danh sách kiểm tra nv01 và nv02",
                    "Đăng nhập thử nv02 để xác nhận dùng được"),
                Data($"Họ tên: {ScenarioData.Nv02Name}", $"SĐT: {ScenarioData.Nv02Phone}", $"Email: {ScenarioData.Nv02Email}", $"Mật khẩu: {ScenarioData.Nv02Pass}", "Vai trò: Nhân viên"),
                Post("Tài khoản nv02 lưu thành công", "Danh sách có nv01 và nv02", "nv02 đăng nhập được"));

            Add("TC-UC11-P02",
                Pre("Tài khoản nv01 và quản lý đang hoạt động"),
                Steps("Đăng nhập quản lý, mở /Users/Index",
                    "Mở sửa tài khoản nv01, đổi Họ tên thành 'Nguyễn Văn An Sửa' và SĐT rồi Lưu",
                    "Kiểm tra tên mới trên danh sách",
                    "Sửa lại Họ tên và SĐT về giá trị chuẩn",
                    "Khôi phục baseline tài khoản nv01"),
                Data($"Tài khoản: {ScenarioData.Nv01Email}", "Họ tên sửa: Nguyễn Văn An Sửa"),
                Post("Danh sách cập nhật đúng tên/SĐT mới", "Dữ liệu nv01 được khôi phục về chuẩn sau test"));

            Add("TC-UC11-P03",
                Pre("Đã chạy TC-UC11-P01 (đã có tài khoản nv02)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Users/Index",
                    $"Tìm dòng {ScenarioData.Nv02Email}, nhấn Khóa/Mở khóa",
                    "Kiểm tra trạng thái tài khoản"),
                Data($"Tài khoản: {ScenarioData.Nv02Email}"),
                Post($"{ScenarioData.Nv02Email} chuyển sang trạng thái Bị khóa (active = 0)", "nv02 không đăng nhập được"));

            Add("TC-UC01-N04",
                Pre("Đã chạy TC-UC11-P03 (nv02 đang bị khóa)", "Tài khoản nv02 tồn tại với mật khẩu đúng"),
                Steps("Mở trang /Login/Login",
                    $"Nhập Email {ScenarioData.Nv02Email} và mật khẩu đúng {ScenarioData.Nv02Pass}",
                    "Nhấn Đăng nhập",
                    "Kiểm tra thông báo lỗi và URL"),
                Data($"Email: {ScenarioData.Nv02Email}", $"Mật khẩu: {ScenarioData.Nv02Pass} (đúng)"),
                Post("Báo 'Tài khoản đã bị khóa'", "Ở lại trang /Login/Login, không vào được hệ thống"));

            Add("TC-UC11-P04",
                Pre("Đã chạy TC-UC11-P03 (nv02 đang bị khóa)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Users/Index",
                    $"Tìm dòng {ScenarioData.Nv02Email}, nhấn Mở khóa",
                    "Kiểm tra trạng thái tài khoản"),
                Data($"Tài khoản: {ScenarioData.Nv02Email}"),
                Post($"{ScenarioData.Nv02Email} chuyển sang Hoạt động (active = 1)", "nv02 đăng nhập lại được"));

            Add("TC-UC11-P05",
                Pre("Đăng nhập được bằng tài khoản quản lý, đã có nv01"),
                Steps("Đăng nhập quản lý, mở /Users/Index",
                    "Nhập từ khóa 'nv01' vào ô tìm kiếm và nhấn Tìm",
                    "Kiểm tra kết quả"),
                Data("Từ khóa tìm kiếm: nv01"),
                Post($"Hiện đúng nhân viên khớp từ khóa (có {ScenarioData.Nv01Email})"));

            Add("TC-UC11-N01",
                Pre("Đăng nhập được bằng tài khoản quản lý, đã có nv01"),
                Steps("Đăng nhập quản lý, mở /Users/Index",
                    "Nhấn Thêm nhân viên, nhập email trùng nv01 rồi Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data($"Họ tên: Trùng Email", "SĐT: 0988776611", $"Email: {ScenarioData.Nv01Email} (trùng)", "Mật khẩu: Nhanvien@123"),
                Post("Báo trùng email, không lưu tài khoản mới"));

            Add("TC-UC11-N02",
                Pre("Đăng nhập được bằng tài khoản quản lý, đã có nv01"),
                Steps("Đăng nhập quản lý, mở /Users/Index",
                    "Nhấn Thêm nhân viên, nhập SĐT trùng nv01 rồi Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data($"Họ tên: Trùng SĐT", $"SĐT: {ScenarioData.Nv01Phone} (trùng)", "Email: trungsdt@domixi.vn"),
                Post("Báo trùng SĐT, không lưu tài khoản mới"));

            Add("TC-UC11-N03",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Users/Index",
                    "Nhấn Thêm nhân viên, để trống Họ tên, Email và Mật khẩu rồi Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data("Họ tên: (trống)", "SĐT: (trống)", "Email: (trống)", "Mật khẩu: (trống)"),
                Post("Báo lỗi bắt buộc nhập, không lưu"));

            Add("TC-UC11-N04",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Users/Index",
                    "Nhấn Thêm nhân viên, nhập SĐT '123' và Email 'email_sai' sai định dạng rồi Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data("Họ tên: Sai Định Dạng", "SĐT: 123 (sai)", "Email: email_sai (sai)", $"Mật khẩu: {ScenarioData.Nv01Pass}"),
                Post("Báo lỗi định dạng, không lưu"));

            Add("TC-UC19-P01",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /PointRules/Index",
                    $"Nhập quy tắc: {ScenarioData.SpendPerPoint} / {ScenarioData.PointValue} / {ScenarioData.MinRedeemPts} / {ScenarioData.MaxRedeemPct} rồi Lưu",
                    "Mở lại trang kiểm tra giá trị đã lưu"),
                Data($"Số tiền cho 1 điểm: {ScenarioData.SpendPerPoint}", $"Giá trị 1 điểm: {ScenarioData.PointValue}", $"Điểm tối thiểu dùng: {ScenarioData.MinRedeemPts}", $"Tỷ lệ tối đa: {ScenarioData.MaxRedeemPct}%"),
                Post("Lưu thành công, giá trị quy tắc hiển thị đúng, updated_at được cập nhật"));

            Add("TC-UC19-P02",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /PointRules/Index",
                    "Đặt Tỷ lệ tối đa = 1 rồi Lưu, kiểm tra",
                    "Đặt Tỷ lệ tối đa = 100 rồi Lưu, kiểm tra",
                    "Đặt lại Tỷ lệ tối đa = 50"),
                Data("Tỷ lệ tối đa thử: 1 và 100 (biên hợp lệ)", "Tỷ lệ khôi phục: 50"),
                Post("Lưu được cả hai giá trị biên 1 và 100, sau đó khôi phục về 50"));

            Add("TC-UC19-P03",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /PointRules/Index",
                    "Sửa Số tiền cho 1 điểm thành 99000 rồi nhấn Hủy",
                    "Mở lại trang kiểm tra giá trị"),
                Data("Giá trị nháp: 99000 (không lưu)"),
                Post("Giữ nguyên quy tắc cũ (Số tiền cho 1 điểm vẫn là 10000)"));

            Add("TC-UC19-N01",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /PointRules/Index",
                    "Nhập Số tiền cho 1 điểm = 0, các ô còn lại hợp lệ rồi Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data("Số tiền cho 1 điểm: 0", "Giá trị 1 điểm: 1000", "Tỷ lệ tối đa: 50"),
                Post("Báo lỗi, quy tắc không được lưu"));

            Add("TC-UC19-N02",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /PointRules/Index",
                    "Nhập Giá trị quy đổi 1 điểm = -1000 rồi Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data("Giá trị quy đổi 1 điểm: -1000 (âm)"),
                Post("Báo lỗi, quy tắc không được lưu"));

            Add("TC-UC19-N03",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /PointRules/Index",
                    "Nhập Tỷ lệ tối đa = 101 rồi Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data("Tỷ lệ tối đa: 101 (vượt biên 100)"),
                Post("Báo lỗi, quy tắc không được lưu"));

            Add("TC-UC19-N04",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /PointRules/Index",
                    "Nhập Tỷ lệ tối đa = 0 rồi Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data("Tỷ lệ tối đa: 0 (dưới biên 1)"),
                Post("Báo lỗi khoảng hợp lệ 1-100, quy tắc không được lưu"));

            Add("TC-UC19-N05",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /PointRules/Index",
                    "Để trống ô Số tiền cho 1 điểm và nhập chữ 'abc' vào Giá trị 1 điểm rồi Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data("Số tiền cho 1 điểm: (trống)", "Giá trị 1 điểm: abc (không phải số)"),
                Post("Báo lỗi định dạng, quy tắc không được lưu"));

            Add("TC-UC25-P01",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Promotions/Index",
                    "Nhấn Thêm khuyến mãi, nhập ngày bắt đầu hôm nay, kết thúc +30 ngày, mức giảm tối đa 20000",
                    $"Nhập mã {ScenarioData.PromoKm10Code}, tên, loại giảm PERCENT 10%, đơn tối thiểu 50000 rồi Lưu",
                    "Mở lại danh sách kiểm tra"),
                Data($"Mã: {ScenarioData.PromoKm10Code}", $"Tên: {ScenarioData.PromoKm10Name}", "Loại: PERCENT", "Mức giảm: 10%", "Đơn tối thiểu: 50000", "Giảm tối đa: 20000", "Hiệu lực: hôm nay -> +30 ngày"),
                Post($"Khuyến mãi {ScenarioData.PromoKm10Code} lưu thành công và hiện trong danh sách"));

            Add("TC-UC25-P02",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Promotions/Index",
                    "Nhấn Thêm khuyến mãi, nhập ngày hôm nay -> +30 ngày",
                    $"Nhập mã {ScenarioData.PromoKm5kCode}, loại AMOUNT giảm 5000, đơn tối thiểu 30000 rồi Lưu",
                    "Mở lại danh sách kiểm tra"),
                Data($"Mã: {ScenarioData.PromoKm5kCode}", $"Tên: {ScenarioData.PromoKm5kName}", "Loại: AMOUNT", "Mức giảm: 5000", "Đơn tối thiểu: 30000"),
                Post($"Khuyến mãi {ScenarioData.PromoKm5kCode} lưu thành công"));

            Add("TC-UC25-P03",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Promotions/Index",
                    "Nhấn Thêm khuyến mãi, nhập ngày bắt đầu -30 ngày, kết thúc -1 ngày (đã hết hạn)",
                    $"Nhập mã {ScenarioData.PromoKmOldCode}, loại AMOUNT giảm 10000, đơn tối thiểu 0 rồi Lưu",
                    "Mở lại danh sách kiểm tra"),
                Data($"Mã: {ScenarioData.PromoKmOldCode}", $"Tên: {ScenarioData.PromoKmOldName}", "Loại: AMOUNT", "Mức giảm: 10000", "Hiệu lực: -30 ngày -> -1 ngày (hết hạn)"),
                Post($"Khuyến mãi {ScenarioData.PromoKmOldCode} lưu thành công nhưng không được áp dụng khi lập phiếu"));

            Add("TC-UC25-P04",
                Pre("Đã chạy TC-UC25-P02 (đã có KM5K)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Promotions/Index",
                    $"Mở sửa khuyến mãi {ScenarioData.PromoKm5kCode}",
                    "Đổi mức giảm từ 5000 lên 6000 rồi Lưu",
                    "Kiểm tra giá trị mới trên danh sách"),
                Data($"Mã: {ScenarioData.PromoKm5kCode}", "Mức giảm mới: 6000"),
                Post($"Mức giảm của {ScenarioData.PromoKm5kCode} cập nhật đúng thành 6000"));

            Add("TC-UC25-P05",
                Pre("Đã chạy TC-UC25-P02 (đã có KM5K)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Promotions/Index",
                    $"Mở sửa khuyến mãi {ScenarioData.PromoKm5kCode}",
                    "Bỏ chọn Đang áp dụng rồi Lưu",
                    "Kiểm tra trạng thái trên danh sách"),
                Data($"Mã: {ScenarioData.PromoKm5kCode}", "Trạng thái: Ngừng áp dụng"),
                Post($"{ScenarioData.PromoKm5kCode} chuyển sang ngừng áp dụng (active = 0), không áp dụng khi lập phiếu"));

            Add("TC-UC25-P06",
                Pre("Đăng nhập được bằng tài khoản quản lý, đã có khuyến mãi KM10"),
                Steps("Đăng nhập quản lý, mở /Promotions/Index",
                    "Nhập từ khóa 'KM10' vào ô tìm kiếm và nhấn Tìm",
                    "Kiểm tra kết quả hiển thị"),
                Data("Từ khóa tìm kiếm: KM10"),
                Post($"Hiện đúng khuyến mãi khớp từ khóa (có {ScenarioData.PromoKm10Code})"));

            Add("TC-UC25-N01",
                Pre("Đã chạy TC-UC25-P01 (đã có KM10)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Promotions/Index",
                    "Nhấn Thêm khuyến mãi, nhập lại mã KM10 cùng thông tin hợp lệ",
                    "Nhấn Lưu và kiểm tra thông báo lỗi"),
                Data($"Mã trùng: {ScenarioData.PromoKm10Code}", "Tên: Trùng KM10", "Loại: PERCENT", "Mức giảm: 10%"),
                Post("Báo trùng mã khuyến mãi, không lưu"));

            Add("TC-UC25-N02",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Promotions/Index",
                    "Nhấn Thêm khuyến mãi, nhập mã KMZERO, mức giảm = 0 rồi Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data("Mã: KMZERO", "Loại: AMOUNT", "Mức giảm: 0"),
                Post("Báo lỗi mức giảm phải lớn hơn 0, không lưu"));

            Add("TC-UC25-N03",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Promotions/Index",
                    "Nhấn Thêm khuyến mãi, nhập mã KM101, loại PERCENT mức 101% rồi Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data("Mã: KM101", "Loại: PERCENT", "Mức giảm: 101% (vượt 100)"),
                Post("Báo lỗi mức giảm % không được vượt 100, không lưu"));

            Add("TC-UC25-N04",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Promotions/Index",
                    "Nhấn Thêm khuyến mãi, nhập ngày kết thúc trước ngày bắt đầu rồi Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data("Mã: KMDATE", "Ngày bắt đầu: hôm nay + 5", "Ngày kết thúc: hôm nay (sớm hơn bắt đầu)"),
                Post("Báo lỗi khoảng ngày không hợp lệ, không lưu"));

            Add("TC-UC25-N05",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Promotions/Index",
                    "Nhấn Thêm khuyến mãi, để trống mã và tên, bỏ trống ngày rồi Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data("Mã: (trống)", "Tên: (trống)", "Loại: AMOUNT", "Mức giảm: 5000"),
                Post("Báo lỗi bắt buộc nhập, không lưu"));

            Add("TC-UC25-N06",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Promotions/Index",
                    "Nhập từ khóa 'KHONGTONTAI999' vào ô tìm kiếm và nhấn Tìm",
                    "Kiểm tra kết quả"),
                Data("Từ khóa tìm kiếm: KHONGTONTAI999"),
                Post("Hiển thị thông báo không tìm thấy khuyến mãi, danh sách trống"));

            Add("TC-UC26-P01",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Shifts/Index",
                    $"Nhấn Thêm ca, nhập ca '{ScenarioData.ShiftMorning}' 06:00-12:00 rồi Lưu",
                    $"Nhấn Thêm ca, nhập ca '{ScenarioData.ShiftAfternoon}' 12:00-18:00 rồi Lưu",
                    "Mở lại danh sách kiểm tra"),
                Data($"Ca 1: {ScenarioData.ShiftMorning} 06:00-12:00", $"Ca 2: {ScenarioData.ShiftAfternoon} 12:00-18:00"),
                Post($"2 ca {ScenarioData.ShiftMorning} và {ScenarioData.ShiftAfternoon} lưu thành công, hiện trong danh mục ca"));

            Add("TC-UC26-P02",
                Pre("Đã chạy TC-UC26-P01 (đã có ca Chiều)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Shifts/Index",
                    $"Mở sửa ca '{ScenarioData.ShiftAfternoon}', đổi giờ bắt đầu thành 13:00 rồi Lưu",
                    "Kiểm tra giờ mới",
                    "Sửa lại giờ bắt đầu về 12:00"),
                Data($"Ca: {ScenarioData.ShiftAfternoon}", "Giờ bắt đầu sửa: 13:00", "Giờ khôi phục: 12:00"),
                Post($"Giờ ca {ScenarioData.ShiftAfternoon} cập nhật đúng rồi khôi phục về 12:00-18:00"));

            Add("TC-UC26-P03",
                Pre("Đã chạy TC-UC26-P01 (đã có ca Sáng)", "Đăng nhập được bằng tài khoản quản lý, đã có nv01"),
                Steps("Đăng nhập quản lý, mở /Schedules/Index",
                    "Chọn ngày hôm nay, ca 'Sáng', nhân viên nv01 rồi nhấn Phân công",
                    "Kiểm tra bảng lịch trong ngày"),
                Data($"Ngày: hôm nay", $"Ca: {ScenarioData.ShiftMorning}", $"Nhân viên: {ScenarioData.Nv01Name}"),
                Post($"Phân công {ScenarioData.Nv01Name} ca {ScenarioData.ShiftMorning} ngày hôm nay lưu thành công, hiện trong lịch"));

            Add("TC-UC26-P04",
                Pre("Đã chạy TC-UC26-P01 (đã có các ca)", "Đăng nhập được bằng tài khoản quản lý, đã có nv01"),
                Steps("Đăng nhập quản lý, mở /Schedules/Index",
                    "Phân công nv01 ca 'Chiều' ngày hôm nay",
                    "Phân công nv01 ca 'Sáng' ngày mai",
                    "Lọc lịch theo ngày hôm nay và kiểm tra số dòng"),
                Data($"Phân công 1: {ScenarioData.ShiftAfternoon} - hôm nay - {ScenarioData.Nv01Name}",
                    $"Phân công 2: {ScenarioData.ShiftMorning} - ngày mai - {ScenarioData.Nv01Name}"),
                Post("Lưu được cả hai phân công", "Lọc ngày hôm nay hiển thị đủ các phân công trong ngày"));

            Add("TC-UC26-P05",
                Pre("Đã chạy TC-UC26-P03 (đã có phân công nv01)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Schedules/Index",
                    "Lọc lịch theo ngày hôm nay",
                    "Lọc thêm theo nhân viên nv01",
                    "Kiểm tra kết quả"),
                Data($"Ngày: hôm nay", $"Nhân viên: {ScenarioData.Nv01Name}"),
                Post("Hiện đúng lịch phân công của nv01 trong ngày"));

            Add("TC-UC26-P06",
                Pre("Đã chạy TC-UC26-P04 (đã có phân công ngày mai)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Schedules/Index",
                    "Lọc lịch theo ngày mai, đếm số dòng",
                    "Nhấn Hủy một phân công và xác nhận",
                    "Lọc lại ngày mai và đếm số dòng"),
                Data("Ngày lọc: ngày mai"),
                Post("Bản ghi phân công bị gỡ khỏi lịch, số dòng giảm"));

            Add("TC-UC26-P07",
                Pre("Đã chạy TC-UC26-P03 (đã có phân công ca có người dùng)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Shifts/Index",
                    $"Mở sửa ca '{ScenarioData.ShiftAfternoon}', bỏ chọn Đang dùng rồi Lưu",
                    "Kiểm tra trạng thái ca trên danh sách"),
                Data($"Ca: {ScenarioData.ShiftAfternoon}", "Trạng thái: Ngừng"),
                Post($"Ca {ScenarioData.ShiftAfternoon} chuyển sang ngừng, các phân công cũ giữ nguyên"));

            Add("TC-UC26-N01",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Shifts/Index",
                    "Nhấn Thêm ca, nhập tên 'Ca Sai Giờ', giờ bắt đầu 12:00, giờ kết thúc 08:00 rồi Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data("Tên ca: Ca Sai Giờ", "Giờ bắt đầu: 12:00", "Giờ kết thúc: 08:00 (sớm hơn bắt đầu)"),
                Post("Báo lỗi giờ kết thúc phải sau giờ bắt đầu, không lưu"));

            Add("TC-UC26-N02",
                Pre("Đã chạy TC-UC26-P03 (nv01 đã được phân công ca Sáng hôm nay)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Schedules/Index",
                    $"Phân công lại {ScenarioData.Nv01Name} ca '{ScenarioData.ShiftMorning}' ngày hôm nay",
                    "Kiểm tra thông báo lỗi trên trang"),
                Data($"Ngày: hôm nay", $"Ca: {ScenarioData.ShiftMorning}", $"Nhân viên: {ScenarioData.Nv01Name} (trùng)"),
                Post("Báo trùng phân công, không lưu thêm bản ghi"));

            Add("TC-UC26-N03",
                Pre("Đã chạy TC-UC11-P01 (đã có nv02)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Users/Index và khóa tài khoản nv02",
                    "Mở /Schedules/Index, kiểm tra nv02 có trong danh sách phân công không",
                    "Nếu có, thử phân công nv02 vào ca và kiểm tra kết quả"),
                Data($"Nhân viên bị khóa: {ScenarioData.Nv02Name}", $"Ca thử: {ScenarioData.ShiftMorning}", "Ngày: hôm nay"),
                Post("Không cho phân công nhân viên bị khóa (bị ẩn khỏi danh sách hoặc báo lỗi)"));

            Add("TC-UC26-N05",
                Pre("Đã chạy TC-UC26-P01 (đã có ca Sáng)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Shifts/Index",
                    $"Nhấn Thêm ca, nhập lại tên '{ScenarioData.ShiftMorning}' với giờ khác rồi Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data($"Tên ca trùng: {ScenarioData.ShiftMorning}", "Giờ bắt đầu: 07:00", "Giờ kết thúc: 11:00"),
                Post("Báo lỗi trùng tên ca, không lưu"));

            Add("TC-UC26-N06",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Schedules/Index",
                    "Xóa trắng ô Ngày làm việc trong form phân công",
                    "Chọn ca và nhân viên rồi nhấn Phân công",
                    "Kiểm tra trang kết quả"),
                Data("Ngày: (trống)", $"Ca: {ScenarioData.ShiftMorning}", $"Nhân viên: {ScenarioData.Nv01Name}"),
                Post("Báo lỗi hoặc giữ nguyên trang /Schedules, không tạo phân công"));

            // ==================== GIAI ĐOẠN 3: HỘI VIÊN ====================
            Add("TC-UC15-P01",
                Pre("Tài khoản nhân viên nv01 đang hoạt động", "SĐT 0901234567 chưa được đăng ký hội viên"),
                Steps("Đăng nhập nv01, mở /Members/Register",
                    $"Nhập họ tên '{ScenarioData.Hv1Name}', SĐT {ScenarioData.Hv1Phone}, email {ScenarioData.Hv1Email}, ngày sinh {ScenarioData.Hv1Birthday}",
                    "Tick đồng ý lưu trữ và nhấn Đăng ký",
                    "Kiểm tra hồ sơ hội viên vừa tạo và đọc mã hội viên từ DB"),
                Data($"Họ tên: {ScenarioData.Hv1Name}", $"SĐT: {ScenarioData.Hv1Phone}", $"Email: {ScenarioData.Hv1Email}", $"Ngày sinh: {ScenarioData.Hv1Birthday}", "Đồng ý: có"),
                Post("Tạo mã hội viên HV..., 0 điểm, ghi consent_at, trạng thái hoạt động"));

            Add("TC-UC15-P02",
                Pre("Tài khoản nhân viên nv01 đang hoạt động", "SĐT 0912345678 chưa được đăng ký hội viên"),
                Steps("Đăng nhập nv01, mở /Members/Register",
                    $"Nhập họ tên '{ScenarioData.Hv2Name}', SĐT {ScenarioData.Hv2Phone}, để trống email và ngày sinh",
                    "Tick đồng ý và nhấn Đăng ký",
                    "Kiểm tra hồ sơ hội viên vừa tạo"),
                Data($"Họ tên: {ScenarioData.Hv2Name}", $"SĐT: {ScenarioData.Hv2Phone}", "Email: (trống)", "Ngày sinh: (trống)"),
                Post($"Hội viên {ScenarioData.Hv2Name} lưu thành công (email, ngày sinh để trống được)"));

            Add("TC-UC15-N01",
                Pre("Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Members/Register",
                    "Nhập đủ họ tên, SĐT, email nhưng KHÔNG tick đồng ý lưu trữ",
                    "Nhấn Đăng ký và kiểm tra thông báo lỗi"),
                Data("Họ tên: Khách Không Đồng Ý", "SĐT: 0988776644", "Email: nodongy@gmail.com", "Đồng ý: không"),
                Post("Không tạo hồ sơ hội viên, báo lỗi bắt buộc đồng ý"));

            Add("TC-UC15-N02",
                Pre("Đã chạy TC-UC15-P01 (HV1 đã đăng ký)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Members/Register",
                    $"Nhập họ tên mới, SĐT trùng {ScenarioData.Hv1Phone}, tick đồng ý rồi Đăng ký",
                    "Kiểm tra thông báo lỗi"),
                Data($"Họ tên: Trùng SĐT", $"SĐT: {ScenarioData.Hv1Phone} (đã tồn tại)", "Đồng ý: có"),
                Post("Báo trùng SĐT, không tạo hồ sơ mới"));

            Add("TC-UC15-N03",
                Pre("Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Members/Register",
                    "Để trống ô Họ tên, nhập SĐT và tick đồng ý rồi Đăng ký",
                    "Kiểm tra thông báo lỗi"),
                Data("Họ tên: (trống)", "SĐT: 0988776633", "Đồng ý: có"),
                Post("Báo lỗi bắt buộc nhập họ tên, không lưu"));

            Add("TC-UC15-N04",
                Pre("Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Members/Register",
                    "Nhập họ tên, SĐT không hợp lệ '090123', tick đồng ý rồi Đăng ký",
                    "Kiểm tra thông báo lỗi"),
                Data("Họ tên: SĐT Sai", "SĐT: 090123 (không hợp lệ)", "Đồng ý: có"),
                Post("Báo lỗi định dạng SĐT, không lưu"));

            Add("TC-UC14-P01",
                Pre("Đã chạy TC-UC15-P01 (HV1 đã đăng ký)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Members/Lookup",
                    $"Nhập SĐT {ScenarioData.Hv1Phone} vào ô tra cứu và nhấn Tra cứu",
                    "Kiểm tra thông tin hội viên hiển thị"),
                Data($"Từ khóa tra cứu: {ScenarioData.Hv1Phone} (SĐT)"),
                Post($"Hiện đúng họ tên {ScenarioData.Hv1Name}, SĐT, số điểm hiện có và trạng thái hoạt động"));

            Add("TC-UC14-P02",
                Pre("Đã chạy TC-UC15-P01 (HV1 đã đăng ký, có mã hội viên)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Members/Lookup",
                    "Nhập mã hội viên HV1 (đọc từ DB) vào ô tra cứu và nhấn Tra cứu",
                    "Kiểm tra thông tin hội viên hiển thị"),
                Data("Từ khóa tra cứu: mã hội viên HV1 (VD: HV000001)"),
                Post($"Kết quả giống tra cứu theo SĐT: hiện {ScenarioData.Hv1Name}"));

            Add("TC-UC14-N01",
                Pre("Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Members/Lookup",
                    "Nhập SĐT chưa đăng ký '0999999999' và nhấn Tra cứu",
                    "Kiểm tra cảnh báo và liên kết gợi ý"),
                Data("Từ khóa tra cứu: 0999999999 (chưa đăng ký)"),
                Post("Thông báo không tìm thấy hội viên", "Hiển thị gợi ý đăng ký hội viên (/Members/Register)"));

            Add("TC-UC14-N02",
                Pre("Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Members/Lookup",
                    "Nhập từ khóa sai định dạng 'abc' và nhấn Tra cứu",
                    "Kiểm tra kết quả"),
                Data("Từ khóa tra cứu: abc (sai định dạng)"),
                Post("Báo lỗi định dạng hoặc không tìm thấy hội viên"));

            Add("TC-UC16-P01",
                Pre("Đã chạy TC-UC15-P01 (HV1 đã đăng ký)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Members/Lookup và tra cứu HV1",
                    "Nhấn Sửa, đổi họ tên 'Nguyễn Văn A Sửa', email 'a.sua@gmail.com' rồi Lưu",
                    "Kiểm tra hồ sơ sau sửa (điểm và lịch sử không đổi)",
                    "Sửa lại họ tên về 'Nguyễn Văn A' và email chuẩn"),
                Data($"Họ tên sửa: Nguyễn Văn A Sửa", "Email sửa: a.sua@gmail.com", $"Khôi phục: {ScenarioData.Hv1Name} / {ScenarioData.Hv1Email}"),
                Post("Báo lưu thành công, số điểm và lịch sử không đổi", "Họ tên HV1 được khôi phục về chuẩn"));

            Add("TC-UC16-P02",
                Pre("Đã chạy TC-UC15-P01 (HV1 đã đăng ký)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, tra cứu HV1 rồi mở Sửa",
                    "Đổi SĐT sang '0901234568' (chưa dùng) rồi Lưu",
                    "Tra cứu lại bằng SĐT mới để kiểm tra",
                    "Đổi SĐT lại về 0901234567"),
                Data("SĐT mới: 0901234568", $"SĐT khôi phục: {ScenarioData.Hv1Phone}"),
                Post("SĐT cập nhật đúng, tra cứu bằng số mới được", "SĐT được khôi phục về chuẩn sau test"));

            Add("TC-UC16-N01",
                Pre("Đã chạy TC-UC15-P01 và TC-UC15-P02 (có HV1 và HV2)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, tra cứu HV1 rồi mở Sửa",
                    $"Đổi SĐT HV1 thành SĐT của HV2 {ScenarioData.Hv2Phone} rồi Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data($"SĐT trùng HV2: {ScenarioData.Hv2Phone}"),
                Post("Báo trùng SĐT, không lưu"));

            Add("TC-UC16-N02",
                Pre("Đã chạy TC-UC15-P01 (HV1 đã đăng ký)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, tra cứu HV1 rồi mở Sửa",
                    "Xóa trống ô Họ tên rồi Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data("Họ tên: (trống)"),
                Post("Báo lỗi bắt buộc nhập họ tên, không lưu"));

            Add("TC-UC16-N03",
                Pre("Đã chạy TC-UC15-P01 (HV1 đã đăng ký)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, tra cứu HV1 rồi mở Sửa",
                    "Nhập SĐT không hợp lệ '123' rồi Lưu",
                    "Kiểm tra thông báo lỗi"),
                Data("SĐT: 123 (không hợp lệ)"),
                Post("Báo lỗi định dạng SĐT, không lưu"));

            Add("TC-UC18-P01",
                Pre("Đã chạy TC-UC15-P01 (HV1 đã đăng ký)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Members/Index",
                    $"Nhập SĐT {ScenarioData.Hv1Phone} vào ô tìm kiếm và nhấn Tìm",
                    "Kiểm tra danh sách kết quả"),
                Data($"Từ khóa: {ScenarioData.Hv1Phone}", "Bộ lọc trạng thái: (tùy chọn)"),
                Post($"Hiện đúng hội viên khớp (có {ScenarioData.Hv1Name})"));

            Add("TC-UC18-P02",
                Pre("Đã chạy TC-UC15-P01 (HV1 đã đăng ký, 0 điểm)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Members/Index",
                    $"Tìm dòng HV1, mở form điều chỉnh điểm",
                    "Nhập +50 điểm, lý do 'Tặng điểm test' rồi Lưu",
                    "Kiểm tra số điểm trong DB và lịch sử điểm"),
                Data("Điểm điều chỉnh: +50", "Lý do: Tặng điểm test"),
                Post("HV1 có 50 điểm", "Thêm dòng ADJUST +50 vào lịch sử điểm"));

            Add("TC-UC18-P03",
                Pre("Đã chạy TC-UC15-P01 (HV1 đã đăng ký)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Members/Index",
                    $"Tìm dòng HV1, nhấn Khóa tài khoản hội viên",
                    "Kiểm tra trạng thái trên danh sách (giữ nguyên trạng thái khóa cho test kế tiếp)"),
                Data($"Hội viên: {ScenarioData.Hv1Phone}"),
                Post($"HV1 chuyển sang trạng thái Bị khóa (active = 0)", "HV1 chưa được mở khóa lại trong test này"));

            Add("TC-UC14-N03",
                Pre("Đã chạy TC-UC18-P03 (HV1 đang bị khóa)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu /Bills/Create",
                    $"Nhập SĐT {ScenarioData.Hv1Phone} vào ô gắn hội viên và nhấn Gắn",
                    "Kiểm tra thông báo kết quả",
                    "Đăng nhập quản lý, mở /Members/Index và mở khóa lại HV1"),
                Data($"SĐT hội viên: {ScenarioData.Hv1Phone} (đang bị khóa)"),
                Post("Thông báo hội viên bị khóa, không cho gắn vào phiếu", "HV1 được mở khóa lại sau test"));

            Add("TC-UC18-P04",
                Pre("Đã chạy TC-UC15-P02 (HV2 đã đăng ký)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Members/Index",
                    $"Tìm dòng HV2, nhấn Ẩn danh hóa và xác nhận",
                    "Kiểm tra danh sách sau ẩn danh hóa"),
                Data($"Hội viên: {ScenarioData.Hv2Phone}"),
                Post("Thông tin cá nhân của HV2 bị ẩn (SĐT không còn hiển thị)", "Không khôi phục được"));

            Add("TC-UC16-N04",
                Pre("Đã chạy TC-UC18-P04 (HV2 đã ẩn danh hóa)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Members/Lookup",
                    "Tra cứu HV2 theo mã hoặc SĐT cũ",
                    "Nếu tìm thấy, kiểm tra có liên kết Sửa hay không"),
                Data($"Từ khóa: mã HV2 hoặc {ScenarioData.Hv2Phone}"),
                Post("Không cho sửa hồ sơ đã ẩn danh hóa (không có link Sửa hoặc không tra cứu được)"));

            Add("TC-UC18-N01",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Members/Index",
                    "Nhập SĐT không tồn tại '0999999998' vào ô tìm kiếm và nhấn Tìm",
                    "Kiểm tra kết quả"),
                Data("Từ khóa: 0999999998 (không tồn tại)"),
                Post("Hiển thị thông báo không tìm thấy, danh sách trống"));

            Add("TC-UC18-N02",
                Pre("Đã chạy TC-UC15-P01 (HV1 có 50 điểm sau TC-UC18-P02)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Members/Index",
                    $"Tìm dòng HV1, mở form điều chỉnh điểm",
                    "Nhập +10 điểm nhưng để trống lý do rồi Lưu",
                    "Kiểm tra số điểm trong DB"),
                Data("Điểm điều chỉnh: +10", "Lý do: (trống)"),
                Post("Yêu cầu nhập lý do, số điểm HV1 giữ nguyên 50"));

            Add("TC-UC18-N03",
                Pre("Đã chạy TC-UC15-P01 (HV1 có 50 điểm sau TC-UC18-P02)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Members/Index",
                    $"Tìm dòng HV1, mở form điều chỉnh điểm",
                    "Nhập -999 điểm, lý do 'Thử trừ âm' rồi Lưu",
                    "Kiểm tra số điểm trong DB"),
                Data("Điểm điều chỉnh: -999", "Lý do: Thử trừ âm"),
                Post("Báo lỗi không cho số điểm nhỏ hơn 0, số điểm HV1 giữ nguyên 50"));

            Add("TC-UC18-N04",
                Pre("Đã chạy TC-UC15-P01 (HV1 đã đăng ký)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Members/Index",
                    $"Tìm dòng HV1, nhấn Ẩn danh hóa nhưng chọn Hủy ở bước xác nhận",
                    "Kiểm tra danh sách vẫn còn SĐT HV1"),
                Data($"Hội viên: {ScenarioData.Hv1Phone}"),
                Post("Không thay đổi dữ liệu, HV1 vẫn hiển thị bình thường"));

            // ==================== GIAI ĐOẠN 4: BÁN HÀNG ====================
            Add("TC-UC21-P01",
                Pre("Đã hoàn tất Giai đoạn 2 (đồ uống đang kinh doanh)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu /Bills/Create",
                    "Gõ 'ca phe' (không dấu, chữ thường) vào ô tìm kiếm",
                    "Kiểm tra các đồ uống hiển thị kèm giá"),
                Data("Từ khóa: ca phe"),
                Post($"Hiện {ScenarioData.DrinkMilkCoffee} và {ScenarioData.DrinkBlackCoffee} kèm giá bán"));

            Add("TC-UC21-P02",
                Pre("Đã hoàn tất Giai đoạn 2 (đồ uống đang kinh doanh)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    "Gõ 'TRÀ' (chữ hoa) vào ô tìm kiếm",
                    "Kiểm tra đồ uống hiển thị"),
                Data("Từ khóa: TRÀ"),
                Post($"Hiện {ScenarioData.DrinkPeachTea} (tìm kiếm không phân biệt hoa thường)"));

            Add("TC-UC21-P03",
                Pre("Đã hoàn tất Giai đoạn 2 (đồ uống đang kinh doanh)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    "Đếm số đồ uống đang hiển thị",
                    "Gõ 'TRÀ' rồi xóa từ khóa tìm kiếm",
                    "Kiểm tra số đồ uống hiển thị trở lại"),
                Data("Từ khóa: TRÀ (sau đó xóa)"),
                Post("Hiện lại toàn bộ đồ uống đang kinh doanh"));

            Add("TC-UC21-N01",
                Pre("Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    "Gõ từ khóa không khớp 'xyz' vào ô tìm kiếm",
                    "Kiểm tra thông báo trong lưới đồ uống"),
                Data("Từ khóa: xyz"),
                Post("Hiển thị 'Không tìm thấy đồ uống'"));

            Add("TC-UC21-N02",
                Pre("Đã chạy TC-UC10-P04 (Sinh tố bơ đã ngừng bán)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    $"Gõ 'sinh tố' hoặc 'bơ' vào ô tìm kiếm",
                    "Kiểm tra danh sách kết quả"),
                Data("Từ khóa: sinh tố / bơ"),
                Post($"Không hiện {ScenarioData.DrinkAvocadoSmoothie} (đồ uống ngừng bán)"));

            Add("TC-UC22-P01",
                Pre("Đã hoàn tất Giai đoạn 2 (đồ uống đang kinh doanh)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    $"Chọn danh mục '{ScenarioData.CatTea}'",
                    "Kiểm tra các đồ uống hiển thị"),
                Data($"Danh mục: {ScenarioData.CatTea}"),
                Post($"Chỉ hiện đồ uống đang bán thuộc loại Trà ({ScenarioData.DrinkPeachTea}), không có đồ uống loại khác"));

            Add("TC-UC22-P02",
                Pre("Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    $"Chọn danh mục '{ScenarioData.CatTea}' rồi chọn lại 'Tất cả'",
                    "Kiểm tra số đồ uống hiển thị"),
                Data("Danh mục: Tất cả"),
                Post("Hiện toàn bộ đồ uống đang kinh doanh"));

            Add("TC-UC22-P03",
                Pre("Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    $"Chọn danh mục '{ScenarioData.CatCoffee}' rồi gõ 'đen' vào ô tìm kiếm",
                    "Kiểm tra các đồ uống hiển thị"),
                Data($"Danh mục: {ScenarioData.CatCoffee}", "Từ khóa: đen"),
                Post($"Chỉ hiện {ScenarioData.DrinkBlackCoffee}, không hiện {ScenarioData.DrinkMilkCoffee}"));

            Add("TC-UC22-N01",
                Pre("Đã chạy TC-UC10-P04 (Sinh tố bơ đã ngừng bán)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    $"Chọn danh mục '{ScenarioData.CatSmoothie}'",
                    "Kiểm tra thông báo trong lưới đồ uống"),
                Data($"Danh mục: {ScenarioData.CatSmoothie}"),
                Post("Hiển thị 'Loại này chưa có đồ uống' (chỉ còn đồ uống ngừng bán)"));

            Add("TC-UC23-P01",
                Pre("Đã hoàn tất Giai đoạn 2 (đồ uống đang kinh doanh)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    $"Mở tùy chọn của '{ScenarioData.DrinkMilkCoffee}', chọn đường 50%, đá ít, ghi chú 'ít ngọt' rồi xác nhận",
                    "Nhấn Lưu phiếu tạm và đọc mã phiếu từ DB"),
                Data($"Đồ uống: {ScenarioData.DrinkMilkCoffee}", "Đường: 50%", "Đá: ít (LESS)", "Ghi chú: ít ngọt"),
                Post("Phiếu PENDING được tạo với mã trong DB", "Dòng chi tiết lưu sugar_level=50, ice_level=LESS, note, đơn giá 29000"));

            Add("TC-UC23-P02",
                Pre("Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    $"Nhấn trực tiếp '{ScenarioData.DrinkMilkCoffee}' để thêm không tùy chọn",
                    "Kiểm tra giỏ hàng"),
                Data($"Đồ uống: {ScenarioData.DrinkMilkCoffee}", "Tùy chọn: mặc định"),
                Post("Thêm 1 dòng vào giỏ, dùng mặc định đường 100%, đá vừa (NORMAL)"));

            Add("TC-UC23-P03",
                Pre("Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    $"Mở tùy chọn '{ScenarioData.DrinkMilkCoffee}', chọn đường 0%, đá không đá rồi xác nhận",
                    $"Mở tùy chọn '{ScenarioData.DrinkMilkCoffee}' lần nữa, chọn đường 100%, đá nhiều rồi xác nhận",
                    "Kiểm tra số dòng trong giỏ"),
                Data($"Đồ uống: {ScenarioData.DrinkMilkCoffee} (2 lần)", "Dòng 1: đường 0%, đá NONE", "Dòng 2: đường 100%, đá MORE"),
                Post("Hiển thị 2 dòng riêng biệt, mỗi dòng giữ tùy chọn riêng"));

            Add("TC-UC23-P04",
                Pre("Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    "Lần lượt mở tùy chọn Cà phê sữa với các mức đường 0, 30, 50, 70, 100 (đá NORMAL) và xác nhận",
                    "Lần lượt mở tùy chọn Cà phê đen với các mức đá NONE, LESS, NORMAL, MORE (đường 100) và xác nhận",
                    "Kiểm tra số dòng trong giỏ"),
                Data("Đường thử: 0/30/50/70/100%", "Đá thử: NONE/LESS/NORMAL/MORE"),
                Post("Chọn được đủ các mức đường và đá, giỏ có 9 dòng riêng"));

            Add("TC-UC23-N01",
                Pre("Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    "Gửi request POST /Bills/SaveBill trực tiếp với sugarLevel=40 và iceLevel='SIEU_NHIEU' (ngoài danh sách)",
                    "Kiểm tra mã trạng thái phản hồi"),
                Data("sugarLevel: 40 (ngoài danh sách)", "iceLevel: SIEU_NHIEU (ngoài danh sách)", "drinkId: 1, quantity: 1"),
                Post("Server từ chối (HTTP >= 400) hoặc về giá trị mặc định, không lưu giá trị lạ"));

            Add("TC-UC05-P01",
                Pre("Đã hoàn tất Giai đoạn 2-3, KM10 đang áp dụng", "Tài khoản nhân viên nv01 đang hoạt động, chưa gắn hội viên"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    $"Thêm 2 x {ScenarioData.DrinkMilkCoffee} và 1 x {ScenarioData.DrinkPeachTea}",
                    "Kiểm tra tổng tiền sau khuyến mãi",
                    "Nhấn Thu tiền, nhập tiền mặt 100.000 qua bàn phím số rồi xác nhận",
                    "Kiểm tra thanh toán thành công và đọc mã phiếu từ DB"),
                Data($"Giỏ: 2x{ScenarioData.DrinkMilkCoffee} + 1x{ScenarioData.DrinkPeachTea}", "Khuyến mãi: KM10 (-9.300)", "Thanh toán: CASH 100.000"),
                Post("Tổng 83.700, tiền thừa 16.300", "Phiếu B1 trạng thái PAID, member_id trống (khách vãng lai)"));

            Add("TC-UC05-P02",
                Pre("Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    $"Thêm 1 x {ScenarioData.DrinkBlackCoffee}",
                    "Kiểm tra tổng tiền"),
                Data($"Giỏ: 1x{ScenarioData.DrinkBlackCoffee}"),
                Post("Không áp dụng KM10 (đơn dưới 50.000), tổng hiển thị 25.000"));

            Add("TC-UC05-P03",
                Pre("Tài khoản nhân viên nv01 đang hoạt động, KM10 đang áp dụng"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    $"Thêm 7 x {ScenarioData.DrinkMilkCoffee}",
                    "Kiểm tra tổng tiền"),
                Data($"Giỏ: 7x{ScenarioData.DrinkMilkCoffee}"),
                Post("KM10 giảm đúng 20.000 (chặn mức tối đa), tổng hiển thị 183.000"));

            Add("TC-UC05-P04",
                Pre("Đã chạy TC-UC18-P02 (HV1 có 50 điểm)", "KM10 đang áp dụng", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    $"Gắn hội viên bằng SĐT {ScenarioData.Hv1Phone}",
                    $"Thêm 2 x {ScenarioData.DrinkMilkCoffee} và 1 x {ScenarioData.DrinkPeachTea}",
                    "Mở thanh toán, chọn TRANSFER, tick đã nhận tiền rồi xác nhận",
                    "Kiểm tra điểm HV1 trong DB và đọc mã phiếu"),
                Data($"Hội viên: {ScenarioData.Hv1Phone}", "Giỏ: 2xCà phê sữa + 1xTrà đào", "Thanh toán: TRANSFER"),
                Post("Tổng 83.700 sau KM10", "Phiếu B2 PAID, HV1 cộng 8 điểm (50 -> 58), ghi EARN +8"));

            Add("TC-UC05-P05",
                Pre("Đã chạy TC-UC05-P04 (HV1 có 58 điểm)", "KM10 đang áp dụng", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    $"Gắn hội viên {ScenarioData.Hv1Phone}, thêm 2 x Cà phê sữa và 1 x Trà đào",
                    "Bật dùng điểm và nhập 20 điểm",
                    "Mở thanh toán, chọn CARD, tick đã nhận tiền rồi xác nhận",
                    "Kiểm tra điểm HV1 trong DB và đọc mã phiếu"),
                Data($"Hội viên: {ScenarioData.Hv1Phone}", "Điểm dùng: 20", "Thanh toán: CARD"),
                Post("Tổng 63.700 sau KM10 và trừ điểm", "Phiếu B3 PAID, ghi REDEEM -20 và EARN +6, HV1 còn 44 điểm"));

            Add("TC-UC05-P06",
                Pre("KM10 đang áp dụng", "Tài khoản nhân viên nv01 đang hoạt động", "SĐT 0933333333 chưa đăng ký hội viên"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    "Nhấn Đăng ký hội viên ngay, nhập họ tên và SĐT HV3, tick đồng ý rồi xác nhận",
                    $"Thêm 1 x {ScenarioData.DrinkPeachTea} và 1 x {ScenarioData.DrinkBlackCoffee}",
                    "Mở thanh toán, nhập tiền mặt 100.000 rồi xác nhận",
                    "Kiểm tra điểm HV3 và đọc mã phiếu"),
                Data($"Hội viên mới: {ScenarioData.Hv3Name} / {ScenarioData.Hv3Phone}", "Giỏ: 1xTrà đào + 1xCà phê đen", "Thanh toán: CASH 100.000"),
                Post("KM10 giảm 6.000, tổng 54.000, tiền thừa 46.000", "Phiếu B4 PAID, HV3 được cộng 5 điểm"));

            Add("TC-UC05-P07",
                Pre("Đã chạy TC-UC05-P05 (HV1 có 44 điểm)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    $"Gắn hội viên {ScenarioData.Hv1Phone}, thêm 1 x {ScenarioData.DrinkBlackCoffee}",
                    "Bật dùng điểm và nhập 12 điểm",
                    "Mở thanh toán, nhập tiền mặt 15.000 rồi xác nhận",
                    "Kiểm tra điểm HV1 trong DB và đọc mã phiếu"),
                Data($"Hội viên: {ScenarioData.Hv1Phone}", "Điểm dùng: 12", "Thanh toán: CASH 15.000"),
                Post("Tổng 13.000, tiền thừa 2.000", "Phiếu B5 PAID, HV1 còn 33 điểm (44 - 12 + 1)"));

            Add("TC-UC05-N01",
                Pre("Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu với giỏ trống",
                    "Kiểm tra trạng thái nút Thu tiền"),
                Data("Giỏ hàng: trống"),
                Post("Nút Thu tiền bị khóa, không thể xác nhận thanh toán"));

            Add("TC-UC05-N02",
                Pre("Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    "Gửi request POST /Bills/SaveBill với quantity = 0",
                    "Kiểm tra mã trạng thái phản hồi"),
                Data("items[0].quantity: 0", "items[0].drinkId: 1", "isPaid: false"),
                Post("Server từ chối (HTTP >= 400), không lưu phiếu"));

            Add("TC-UC05-N03",
                Pre("Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    $"Thêm 1 x {ScenarioData.DrinkBlackCoffee} vào giỏ",
                    "Nhấn nút Tạo phiếu mới (btnNew) và chấp nhận cảnh báo",
                    "Kiểm tra giỏ hàng và số phiếu trong ngày"),
                Data($"Đồ uống thêm: {ScenarioData.DrinkBlackCoffee}"),
                Post("Không lưu phiếu nào", "Giỏ hàng trống trở lại, số phiếu PAID trong ngày không đổi"));

            Add("TC-UC05-N04",
                Pre("HV1 tồn tại và đang hoạt động", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Khóa HV1 trực tiếp trong DB (active = 0)",
                    "Đăng nhập nv01, mở màn Tạo phiếu",
                    $"Nhập SĐT {ScenarioData.Hv1Phone} và nhấn Gắn hội viên",
                    "Kiểm tra thông báo kết quả",
                    "Mở khóa lại HV1 trong DB (active = 1)"),
                Data($"Hội viên: {ScenarioData.Hv1Phone} (active = 0)"),
                Post("Không cho gắn, tích hoặc dùng điểm cho hội viên bị khóa", "HV1 được mở khóa lại sau test"));

            Add("TC-UC05-N05",
                Pre("Đã chạy TC-UC05-P07 (HV1 còn 33 điểm)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    $"Gắn hội viên {ScenarioData.Hv1Phone}, thêm 2 x Cà phê sữa",
                    "Bật dùng điểm và nhập 500 điểm (vượt số dư)",
                    "Mở thanh toán, chọn TRANSFER, tick đã nhận tiền rồi xác nhận",
                    "Kiểm tra không có thanh toán thành công"),
                Data($"Hội viên: {ScenarioData.Hv1Phone}", "Điểm dùng: 500 (vượt 33)", "Thanh toán: TRANSFER"),
                Post("Báo lỗi dùng điểm vượt số dư, không cho thanh toán"));

            Add("TC-UC05-N06",
                Pre("Đã chạy TC-UC05-P07 (HV1 còn 33 điểm)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    $"Gắn hội viên {ScenarioData.Hv1Phone}, thêm 2 x Cà phê sữa",
                    "Bật dùng điểm và nhập 5 điểm (dưới mức tối thiểu 10)",
                    "Mở thanh toán, chọn TRANSFER, tick đã nhận tiền rồi xác nhận",
                    "Kiểm tra không có thanh toán thành công"),
                Data($"Hội viên: {ScenarioData.Hv1Phone}", "Điểm dùng: 5 (dưới tối thiểu 10)", "Thanh toán: TRANSFER"),
                Post("Báo lỗi dưới mức tối thiểu dùng điểm, không cho thanh toán"));

            Add("TC-UC05-N07",
                Pre("Đã chạy TC-UC05-P07 (HV1 còn 33 điểm)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    $"Gắn hội viên {ScenarioData.Hv1Phone}, thêm 1 x {ScenarioData.DrinkBlackCoffee} (25.000, không KM)",
                    "Bật dùng điểm và nhập 15 điểm (vượt 50% = 12.500)",
                    "Mở thanh toán, chọn TRANSFER, tick đã nhận tiền rồi xác nhận",
                    "Kiểm tra không có thanh toán thành công"),
                Data($"Hội viên: {ScenarioData.Hv1Phone}", "Điểm dùng: 15 (vượt 50% đơn)", "Thanh toán: TRANSFER"),
                Post("Báo lỗi vượt tỷ lệ tối đa 50%, không cho thanh toán"));

            Add("TC-UC05-N08",
                Pre("Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    "Nhập SĐT chưa đăng ký '0999999999' và nhấn Gắn hội viên",
                    "Kiểm tra thông báo kết quả (không đăng ký hội viên mới)"),
                Data("SĐT tra cứu: 0999999999 (không tồn tại)"),
                Post("Thông báo không tìm thấy / khách vãng lai", "Có thể lập phiếu như khách vãng lai, member_id trống"));

            Add("TC-UC05-N09",
                Pre("Đã có khuyến mãi KM10 trong DB", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Tạm ngừng KM10 trực tiếp trong DB (active = 0)",
                    "Đăng nhập nv01, mở màn Tạo phiếu",
                    $"Thêm 2 x {ScenarioData.DrinkMilkCoffee} và 1 x {ScenarioData.DrinkPeachTea}",
                    "Kiểm tra tổng tiền (không có khuyến mãi)",
                    "Bật lại KM10 trong DB (active = 1)"),
                Data($"Giỏ: 2xCà phê sữa + 1xTrà đào", "KM10: active = 0"),
                Post("Không có khuyến mãi nào áp dụng, tổng hiển thị 93.000", "KM10 được bật lại sau test"));

            Add("TC-UC24-P01",
                Pre("Đã chạy TC-UC05-P01 (đã tạo B1)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đọc thông tin thanh toán của phiếu B1 trong DB",
                    "Kiểm tra payment_method và cash_received"),
                Data($"Mã phiếu: B1 (từ TC-UC05-P01)", "Bảng: bills"),
                Post("payment_method = CASH, cash_received = 100000, phiếu PAID"));

            Add("TC-UC24-P02",
                Pre("Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    $"Thêm 1 x {ScenarioData.DrinkBlackCoffee}",
                    "Mở thanh toán, chọn tiền mặt đúng bằng tổng (nút Tiền đủ)",
                    "Xác nhận thanh toán",
                    "Đọc mã phiếu mới từ DB và xóa phiếu test này"),
                Data($"Giỏ: 1x{ScenarioData.DrinkBlackCoffee}", "Thanh toán: CASH đúng bằng tổng"),
                Post("Thanh toán thành công, tiền thừa 0", "Phiếu test được xóa khỏi DB sau khi kiểm tra"));

            Add("TC-UC24-P03",
                Pre("Đã chạy TC-UC05-P04 (đã tạo B2 bằng TRANSFER)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đọc payment_method của phiếu B2 trong DB",
                    "Kiểm tra trạng thái phiếu"),
                Data($"Mã phiếu: B2 (từ TC-UC05-P04)"),
                Post("payment_method = TRANSFER, phiếu PAID (đã tick nhận tiền)"));

            Add("TC-UC24-P04",
                Pre("Đã chạy TC-UC05-P05 (đã tạo B3 bằng CARD)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đọc payment_method của phiếu B3 trong DB",
                    "Kiểm tra trạng thái phiếu"),
                Data($"Mã phiếu: B3 (từ TC-UC05-P05)"),
                Post("payment_method = CARD, phiếu PAID (đã tick nhận tiền)"));

            Add("TC-UC24-N01",
                Pre("Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    $"Thêm 1 x {ScenarioData.DrinkBlackCoffee}, mở modal thanh toán",
                    "Không chọn phương thức, không nhập tiền rồi kiểm tra nút xác nhận"),
                Data($"Giỏ: 1x{ScenarioData.DrinkBlackCoffee}", "Phương thức: chưa chọn"),
                Post("Nút xác nhận bị disable, yêu cầu chọn phương thức trước, không chốt phiếu"));

            Add("TC-UC24-N02",
                Pre("KM10 đang áp dụng", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    $"Thêm 2 x {ScenarioData.DrinkMilkCoffee} và 1 x {ScenarioData.DrinkPeachTea} (tổng 83.700)",
                    "Mở thanh toán, nhập tiền mặt 50.000 qua bàn phím số",
                    "Kiểm tra nút xác nhận"),
                Data("Tiền khách đưa: 50.000 (nhỏ hơn tổng 83.700)", "Thanh toán: CASH"),
                Post("Nút xác nhận bị disable, báo thiếu tiền, không cho thanh toán"));

            Add("TC-UC24-N03",
                Pre("Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    $"Thêm 1 x {ScenarioData.DrinkBlackCoffee}, mở modal thanh toán",
                    "Chọn TRANSFER nhưng chưa tick đã nhận tiền, kiểm tra nút xác nhận",
                    "Chọn CARD nhưng chưa tick đã nhận tiền, kiểm tra nút xác nhận"),
                Data("Phương thức: TRANSFER / CARD", "Đã nhận tiền: chưa tick"),
                Post("Nút xác nhận bị disable, không cho hoàn tất hóa đơn"));

            Add("TC-UC24-N04",
                Pre("Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở màn Tạo phiếu",
                    "Gửi request POST /Bills/SaveBill với paymentMethod=CASH, cashReceived=-1000",
                    "Kiểm tra mã trạng thái phản hồi"),
                Data("cashReceived: -1000 (âm)", "paymentMethod: CASH", "items[0].quantity: 1"),
                Post("Server từ chối (HTTP >= 400), không xác nhận thanh toán"));

            // ==================== GIAI ĐOẠN 5: TRA CỨU, XEM VÀ SỬA PHIẾU ====================
            Add("TC-UC08-P01",
                Pre("Đã hoàn tất chuẩn bị Giai đoạn 5 (có B1-B5 của nv01, B6 của nv02, P1/P2)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở 'Hóa đơn của tôi' /Bills/MyBills",
                    "Đọc danh sách hóa đơn hiển thị",
                    "Kiểm tra có/không có các mã phiếu"),
                Data("Người lập: nv01"),
                Post("Chỉ hiện hóa đơn do nv01 lập (B1-B5, P1), mới nhất trước, không có B6 của nv02"));

            Add("TC-UC08-P02",
                Pre("Tài khoản nhân viên nv01 đang hoạt động, có hóa đơn trong ngày"),
                Steps("Đăng nhập nv01, mở /Bills/MyBills",
                    "Nhập ngày bắt đầu và kết thúc = hôm nay vào form lọc rồi nhấn Lọc",
                    "Kiểm tra số dòng kết quả"),
                Data($"Từ ngày: hôm nay ({DateTime.Today:yyyy-MM-dd})", $"Đến ngày: hôm nay ({DateTime.Today:yyyy-MM-dd})"),
                Post("Hiện đúng các hóa đơn trong ngày hôm nay"));

            Add("TC-UC08-P03",
                Pre("Đã chạy TC-UC05-P04 (đã có B2)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Bills/MyBills",
                    "Nhập mã hóa đơn B2 vào ô tìm kiếm và nhấn Lọc",
                    "Kiểm tra kết quả"),
                Data("Mã hóa đơn: B2"),
                Post("Hiện đúng phiếu B2"));

            Add("TC-UC08-P04",
                Pre("Tài khoản nhân viên nv01 đang hoạt động, có hóa đơn"),
                Steps("Đăng nhập nv01, mở /Bills/MyBills",
                    "Nhấn vào một hóa đơn trong danh sách",
                    "Kiểm tra trang chi tiết mở ra"),
                Data("Hành động: chọn 1 dòng hóa đơn"),
                Post("Mở trang chi tiết hóa đơn /Bills/Details (chức năng UC07)"));

            Add("TC-UC08-N01",
                Pre("Đã hoàn tất chuẩn bị Giai đoạn 5 (nv03 chưa lập phiếu nào)", "Tài khoản nhân viên nv03 đang hoạt động"),
                Steps("Đăng nhập nv03, mở /Bills/MyBills",
                    "Kiểm tra danh sách hóa đơn"),
                Data("Người lập: nv03"),
                Post("Hiển thị thông báo 'Chưa có hóa đơn', danh sách trống"));

            Add("TC-UC08-N02",
                Pre("Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Bills/MyBills",
                    "Lọc ngày không có hóa đơn (cách đây 1 năm)",
                    "Kiểm tra kết quả"),
                Data($"Từ ngày = Đến ngày: {DateTime.Today.AddYears(-1):yyyy-MM-dd} (1 năm trước)"),
                Post("Thông báo không tìm thấy hóa đơn, danh sách trống"));

            Add("TC-UC08-N03",
                Pre("Đã hoàn tất chuẩn bị Giai đoạn 5 (nv02 có B6, P2)", "Tài khoản nhân viên nv02 đang hoạt động"),
                Steps("Đăng nhập nv02, mở /Bills/MyBills",
                    "Đọc danh sách hóa đơn hiển thị",
                    "Kiểm tra có/không có các mã phiếu"),
                Data("Người lập: nv02"),
                Post("Chỉ thấy phiếu của chính nv02 (B6, P2), không thấy B1-B5 của nv01"));

            Add("TC-UC07-P01",
                Pre("Đã chạy TC-UC05-P01 (đã có B1)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, lấy id phiếu B1 từ DB",
                    $"Mở trực tiếp /Bills/Details/{{id B1}}",
                    "Kiểm tra nội dung chi tiết phiếu"),
                Data($"Mã phiếu: B1", "URL: /Bills/Details/{id}"),
                Post("Hiện mã phiếu, thời gian, nhân viên, các dòng, tổng tiền, trạng thái PAID"));

            Add("TC-UC07-P02",
                Pre("Đã chạy TC-UC23-P01 (đã có phiếu PENDING có tùy chọn món)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, lấy id phiếu tùy chọn từ DB",
                    $"Mở /Bills/Details/{{id phiếu tùy chọn}}",
                    "Kiểm tra hiển thị tùy chọn trên từng dòng"),
                Data("Đường: 50%", "Đá: ít", "Ghi chú: ít ngọt"),
                Post("Hiển thị mức đường 50%, mức đá ít và ghi chú 'ít ngọt' trên dòng chi tiết"));

            Add("TC-UC07-N01",
                Pre("Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01",
                    "Mở trực tiếp /Bills/Details/999999 (id không tồn tại)",
                    "Kiểm tra URL và thông báo sau điều hướng"),
                Data("URL: /Bills/Details/999999"),
                Post("Thông báo phiếu không tồn tại, quay về danh sách hóa đơn"));

            Add("TC-UC07-N02",
                Pre("Đã hoàn tất chuẩn bị Giai đoạn 5 (B6 là phiếu của nv02)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, lấy id phiếu B6 từ DB",
                    $"Mở trực tiếp /Bills/Details/{{id B6}} bằng URL",
                    "Kiểm tra URL và thông báo sau điều hướng"),
                Data($"Mã phiếu: B6 (của nv02)", "Người truy cập: nv01"),
                Post("Thông báo không thuộc quyền xem, quay về danh sách"));

            Add("TC-UC06-P01",
                Pre("Đã hoàn tất chuẩn bị Giai đoạn 5 (P1 là phiếu PENDING của nv01)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, lấy id phiếu P1 từ DB",
                    $"Mở /Bills/Edit/{{id P1}}",
                    $"Thêm 1 x {ScenarioData.DrinkMilkCoffee} vào giỏ rồi Lưu",
                    "Đọc subtotal của P1 trong DB"),
                Data($"Phiếu: P1", $"Thêm: 1x{ScenarioData.DrinkMilkCoffee}"),
                Post("Tổng trước KM tính lại 122.000, lưu thành công"));

            Add("TC-UC06-P02",
                Pre("Đã chạy TC-UC06-P01 (P1 đã sửa)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Bills/Edit/{id P1}",
                    $"Xóa dòng {ScenarioData.DrinkPeachTea} khỏi giỏ",
                    $"Thêm 1 x {ScenarioData.DrinkBlackCoffee} rồi Lưu",
                    "Đọc subtotal của P1 trong DB"),
                Data($"Xóa: 1x{ScenarioData.DrinkPeachTea}", $"Thêm: 1x{ScenarioData.DrinkBlackCoffee}"),
                Post("Tính lại đúng 3x29000 + 25000 = 112.000, lưu thành công"));

            Add("TC-UC06-P03",
                Pre("Đã chạy TC-UC06-P02 (P1 đang ở trạng thái đã sửa)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Bills/Edit/{id P1}",
                    "Chỉnh sửa ghi chú/tùy chọn món nếu có rồi nhấn Lưu",
                    "Kiểm tra thông báo lưu thành công"),
                Data($"Phiếu: P1"),
                Post("Cập nhật phiếu P1 lưu thành công"));

            Add("TC-UC06-P04",
                Pre("Đã chạy TC-UC06-P03 (P1 đang ở trạng thái đã sửa)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đọc subtotal hiện tại của P1 trong DB",
                    "Đăng nhập nv01, mở /Bills/Edit/{id P1}",
                    $"Thêm 1 x {ScenarioData.DrinkBlackCoffee} vào giỏ nhưng KHÔNG nhấn Lưu",
                    "Điều hướng sang /Bills/MyBills",
                    "Đọc lại subtotal của P1 trong DB"),
                Data($"Phiếu: P1", "Hành động: thêm món rồi thoát không lưu"),
                Post("Giữ nguyên phiếu, subtotal không đổi"));

            Add("TC-UC06-N01",
                Pre("Đã chạy TC-UC05-P01 (B1 đã chốt PAID)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, lấy id phiếu B1 từ DB",
                    $"Mở trực tiếp /Bills/Edit/{{id B1}}",
                    "Kiểm tra URL và thông báo sau điều hướng"),
                Data($"Mã phiếu: B1 (đã PAID)"),
                Post("Từ chối sửa phiếu đã chốt, nêu lý do, quay về danh sách"));

            Add("TC-UC06-N02",
                Pre("Đã hoàn tất chuẩn bị Giai đoạn 5 (P2 là phiếu của nv02)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, lấy id phiếu P2 từ DB",
                    $"Mở trực tiếp /Bills/Edit/{{id P2}}",
                    "Kiểm tra URL và thông báo sau điều hướng"),
                Data($"Mã phiếu: P2 (của nv02)", "Người truy cập: nv01"),
                Post("Từ chối sửa phiếu của nhân viên khác, nêu lý do"));

            Add("TC-UC06-N03",
                Pre("Đã chạy TC-UC06-P04 (P1 đang mở được)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Bills/Edit/{id P1}",
                    "Xóa hết các món trong giỏ",
                    "Kiểm tra trạng thái nút Lưu"),
                Data($"Phiếu: P1", "Giỏ sau khi xóa: trống"),
                Post("Báo lỗi phiếu không còn món, nút Lưu bị khóa, không lưu"));

            Add("TC-UC06-N04",
                Pre("Đã chạy các test UC06 trước (P1 tồn tại)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, lấy id phiếu P1 từ DB",
                    "Gửi request POST /Bills/UpdateBill/{id P1} với quantity = 0",
                    "Kiểm tra mã trạng thái phản hồi"),
                Data("items[0].quantity: 0", "items[0].drinkId: 1", "isPaid: false"),
                Post("Server từ chối (HTTP >= 400), không lưu"));

            Add("TC-UC17-P01",
                Pre("Đã chạy TC-UC05-P07 (HV1 có lịch sử B2, B3, B5 và 33 điểm)", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Members/Lookup và tra cứu HV1",
                    "Nhấn Xem lịch sử điểm và mua hàng",
                    "Kiểm tra các hóa đơn và biến động điểm hiển thị",
                    "Đối chiếu số dư điểm trong DB"),
                Data($"Hội viên: {ScenarioData.Hv1Phone}", "Kỳ vọng: ADJUST +50, EARN +8, REDEEM -20, EARN +6, REDEEM -12, EARN +1"),
                Post("Có B2, B3, B5 và đầy đủ biến động điểm, số dư HV1 = 33"));

            Add("TC-UC17-P02",
                Pre("HV1 đã có lịch sử giao dịch", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, tra cứu HV1 rồi mở Lịch sử",
                    "Nhập từ ngày = đến ngày = hôm nay vào form lọc rồi nhấn Lọc",
                    "Kiểm tra kết quả"),
                Data($"Từ ngày = Đến ngày: hôm nay ({DateTime.Today:yyyy-MM-dd})"),
                Post("Hiển thị đúng các giao dịch trong khoảng thời gian chọn"));

            Add("TC-UC17-P03",
                Pre("HV1 đã có lịch sử giao dịch", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, tra cứu HV1 rồi mở Lịch sử",
                    "Nhấn vào một hóa đơn trong danh sách lịch sử",
                    "Kiểm tra trang chi tiết mở ra"),
                Data("Hành động: chọn 1 hóa đơn trong lịch sử"),
                Post("Xem được chi tiết hóa đơn"));

            Add("TC-UC17-N01",
                Pre("Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, mở /Members/Register",
                    $"Đăng ký hội viên mới '{ScenarioData.Hv4Name}' SĐT {ScenarioData.Hv4Phone}, tick đồng ý",
                    "Mở Lịch sử điểm và mua hàng của hội viên vừa tạo",
                    "Kiểm tra thông báo"),
                Data($"Hội viên mới: {ScenarioData.Hv4Name} / {ScenarioData.Hv4Phone}"),
                Post("Hiển thị 'Chưa có lịch sử' (chưa phát sinh giao dịch)"));

            Add("TC-UC17-N02",
                Pre("HV1 đã có lịch sử giao dịch", "Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01, tra cứu HV1 rồi mở Lịch sử",
                    "Nhập từ ngày = hôm nay + 5, đến ngày = hôm nay rồi nhấn Lọc",
                    "Kiểm tra thông báo trên trang"),
                Data($"Từ ngày: {DateTime.Today.AddDays(5):yyyy-MM-dd} (sau đến ngày)", $"Đến ngày: {DateTime.Today:yyyy-MM-dd}"),
                Post("Báo lỗi khoảng thời gian không hợp lệ"));

            // ==================== GIAI ĐOẠN 6: QUẢN LÝ HÓA ĐƠN ====================
            Add("TC-UC12-P01",
                Pre("Đã hoàn tất Giai đoạn 4-5 (có B1-B6 và các phiếu PENDING)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /AdminBills/Index",
                    "Đọc danh sách hóa đơn hiển thị",
                    "Kiểm tra có các mã phiếu B1, B6, P1"),
                Data("Người xem: quản lý"),
                Post("Hiện toàn bộ hóa đơn của cửa hàng (B1-B6 và các phiếu PENDING)"));

            Add("TC-UC12-P02",
                Pre("Đăng nhập được bằng tài khoản quản lý, có hóa đơn của nv02"),
                Steps("Đăng nhập quản lý, mở /AdminBills/Index",
                    $"Chọn nhân viên '{ScenarioData.Nv02Name}' trong bộ lọc và nhấn Lọc",
                    "Kiểm tra kết quả"),
                Data($"Nhân viên lọc: {ScenarioData.Nv02Name}", "Bộ lọc khác: ngày, tổng tiền (tùy chọn)"),
                Post($"Hiển thị đúng hóa đơn theo bộ lọc (có B6 của {ScenarioData.Nv02Name})"));

            Add("TC-UC12-P03",
                Pre("Đã chạy TC-UC05-P05 (đã có B3 gắn HV1)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /AdminBills/Index",
                    "Tìm phiếu B3 và mở chi tiết",
                    "Kiểm tra thông tin khuyến mãi và điểm trên phiếu"),
                Data($"Mã phiếu: B3"),
                Post("Hiện đầy đủ thông tin, khuyến mãi, điểm đã dùng (20) và đã cộng (6)"));

            Add("TC-UC12-P04",
                Pre("Đã chạy TC-UC12-P03 (B3 đang PAID, HV1 có 33 điểm)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở chi tiết B3",
                    "Nhập lý do 'Khách trả hàng' vào form hủy và nhấn Hủy hóa đơn",
                    "Kiểm tra status và điểm HV1 trong DB"),
                Data($"Mã phiếu: B3", "Lý do hủy: Khách trả hàng"),
                Post("status = CANCELLED", "Hoàn 20 điểm, thu hồi 6 điểm, số dư HV1 từ 33 thành 47"));

            Add("TC-UC12-N01",
                Pre("Đã chạy TC-UC05-P04 (B2 đang PAID)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở chi tiết B2",
                    "Nhấn nút Hủy mà không nhập lý do",
                    "Kiểm tra status của B2 trong DB"),
                Data($"Mã phiếu: B2", "Lý do hủy: (trống)"),
                Post("Yêu cầu nhập lý do trước khi lưu, B2 vẫn giữ nguyên PAID"));

            Add("TC-UC12-N02",
                Pre("Đã chạy TC-UC12-P04 (B3 đã bị hủy)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở chi tiết B3 (đã CANCELLED)",
                    "Kiểm tra form hủy/điều chỉnh có còn hiển thị không"),
                Data($"Mã phiếu: B3 (đã hủy)"),
                Post("Không cho hủy/điều chỉnh lần nữa, không hiện form hủy"));

            Add("TC-UC12-N03",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /AdminBills/Index",
                    "Nhập mã 'KHONGTONTAI999' vào ô lọc mã và nhấn Lọc",
                    "Kiểm tra kết quả"),
                Data("Mã lọc: KHONGTONTAI999"),
                Post("Hiển thị thông báo không tìm thấy, danh sách trống"));

            // ==================== GIAI ĐOẠN 7: BÁO CÁO ====================
            Add("TC-UC13-P01",
                Pre("Đã chạy TC-UC12-P04 (B3 đã hủy)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Reports/Index (báo cáo doanh thu)",
                    "Chọn khoảng thời gian chứa hôm nay rồi nhấn Xem",
                    "Đối chiếu số liệu trên màn hình với truy vấn SQL"),
                Data($"Từ ngày: {DateTime.Today.AddDays(-1):yyyy-MM-dd}", $"Đến ngày: {DateTime.Today:yyyy-MM-dd}"),
                Post("Doanh thu 259.400, 5 hóa đơn PAID (B1,B2,B4,B5,B6)", "Bán chạy: Cà phê sữa 4, Trà đào 3, Cà phê đen 3", "nv01: 234.400, nv02: 25.000"));

            Add("TC-UC13-P02",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Reports/Index",
                    "Chọn từ ngày = đến ngày = hôm nay rồi nhấn Xem",
                    "Kiểm tra số liệu hiển thị"),
                Data($"Từ ngày = Đến ngày: {DateTime.Today:yyyy-MM-dd}"),
                Post("Kết quả giống TC-UC13-P01 (doanh thu 259.400)"));

            Add("TC-UC13-P03",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Reports/Index",
                    "Tìm nút/link xuất báo cáo (Export) trên trang",
                    "Nếu có, nhấn xuất và kiểm tra tệp tải về"),
                Data("Chức năng: Export báo cáo (nếu ứng dụng có)"),
                Post("Tệp xuất có số liệu khớp màn hình (hoặc ghi nhận ứng dụng chưa có chức năng xuất)"));

            Add("TC-UC13-N01",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Reports/Index",
                    "Chọn từ ngày = hôm nay + 5, đến ngày = hôm nay rồi nhấn Xem",
                    "Kiểm tra thông báo trên trang"),
                Data($"Từ ngày: {DateTime.Today.AddDays(5):yyyy-MM-dd} (sau đến ngày)", $"Đến ngày: {DateTime.Today:yyyy-MM-dd}"),
                Post("Báo lỗi khoảng thời gian không hợp lệ"));

            Add("TC-UC13-N02",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Reports/Index",
                    "Chọn khoảng không có hóa đơn (2 năm trước) rồi nhấn Xem",
                    "Kiểm tra thông báo trên trang"),
                Data($"Từ ngày = Đến ngày: {DateTime.Today.AddYears(-2):yyyy-MM-dd}"),
                Post("Hiển thị '0 ₫' hoặc 'Không có dữ liệu'"));

            Add("TC-UC13-N03",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Reports/Index",
                    "Để trống cả từ ngày và đến ngày rồi nhấn Xem",
                    "Kiểm tra trang báo cáo vẫn tải"),
                Data("Từ ngày: (trống)", "Đến ngày: (trống)"),
                Post("Hệ thống dùng khoảng mặc định rõ ràng hoặc yêu cầu chọn khoảng, trang báo cáo vẫn hiển thị"));

            Add("TC-UC20-P01",
                Pre("Đã hoàn tất Giai đoạn 4-6 (có dữ liệu bán hàng và hội viên hôm nay)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Reports/MemberReport",
                    "Chọn khoảng thời gian chứa hôm nay rồi nhấn Xem",
                    "Đối chiếu số liệu trên màn hình với truy vấn SQL"),
                Data($"Từ ngày = Đến ngày: {DateTime.Today:yyyy-MM-dd}"),
                Post("Doanh thu hội viên 150.700 (B2+B4+B5)", "Doanh thu vãng lai 108.700 (B1+B6)", "Tổng 259.400"));

            Add("TC-UC20-P02",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Reports/MemberReport",
                    "Chọn khoảng hôm nay rồi nhấn Xem",
                    "Kiểm tra điểm đã cấp/đã dùng và hội viên chi tiêu nhiều nhất"),
                Data($"Từ ngày = Đến ngày: {DateTime.Today:yyyy-MM-dd}"),
                Post("Điểm khớp point_transactions", $"Hội viên chi tiêu nhiều nhất: {ScenarioData.Hv1Name} (96.700)"));

            Add("TC-UC20-N01",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Reports/MemberReport",
                    "Chọn từ ngày = hôm nay + 5, đến ngày = hôm nay rồi nhấn Xem",
                    "Kiểm tra thông báo trên trang"),
                Data($"Từ ngày: {DateTime.Today.AddDays(5):yyyy-MM-dd} (sau đến ngày)", $"Đến ngày: {DateTime.Today:yyyy-MM-dd}"),
                Post("Báo lỗi khoảng thời gian không hợp lệ"));

            Add("TC-UC20-N02",
                Pre("Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Reports/MemberReport",
                    "Chọn khoảng không có dữ liệu (2 năm trước) rồi nhấn Xem",
                    "Kiểm tra thông báo trên trang"),
                Data($"Từ ngày = Đến ngày: {DateTime.Today.AddYears(-2):yyyy-MM-dd}"),
                Post("Hiển thị '0' hoặc 'Không có dữ liệu'"));

            // ==================== GIAI ĐOẠN 8: PHÂN QUYỀN, RÀNG BUỘC & ĐĂNG XUẤT ====================
            Add("TC-PQ-P01",
                Pre("Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01",
                    "Lần lượt mở /Members/Lookup, /Members/Register, /Profile/ChangePassword, /Profile/Edit",
                    "Kiểm tra mỗi trang truy cập được"),
                Data("Các trang: /Members/Lookup, /Members/Register, /Profile/ChangePassword, /Profile/Edit"),
                Post("Nhân viên truy cập bình thường các chức năng dùng chung"));

            Add("TC-PQ-P02",
                Pre("Tài khoản quản lý đang hoạt động"),
                Steps("Đăng nhập quản lý",
                    "Lần lượt mở /Members/Lookup, /Members/Register, /Profile/ChangePassword, /Profile/Edit",
                    "Kiểm tra mỗi trang truy cập được"),
                Data("Các trang: /Members/Lookup, /Members/Register, /Profile/ChangePassword, /Profile/Edit"),
                Post("Quản lý truy cập bình thường các chức năng dùng chung"));

            Add("TC-PQ-N01",
                Pre("Tài khoản nhân viên nv01 đang hoạt động"),
                Steps("Đăng nhập nv01",
                    "Lần lượt gõ trực tiếp URL các trang quản lý: /Categories, /Drinks, /Users, /AdminBills, /Reports, /Members/Index, /PointRules, /Promotions, /Shifts",
                    "Kiểm tra URL bị chuyển hướng ở từng trang"),
                Data("Các trang quản lý: Categories, Drinks, Users, AdminBills, Reports, Members/Index, PointRules, Promotions, Shifts"),
                Post("Mỗi trang đều bị chặn về /Home/AccessDenied hoặc /Login/Login, không lộ dữ liệu"));

            Add("TC-PQ-N02",
                Pre("Tài khoản quản lý đang hoạt động"),
                Steps("Đăng nhập quản lý",
                    "Gõ trực tiếp URL /Bills/Create (trang Tạo phiếu bán hàng)",
                    "Kiểm tra URL sau điều hướng"),
                Data("URL: /Bills/Create"),
                Post("Bị chặn tại /Home/AccessDenied (UC05 chỉ gán cho Nhân viên theo SRS)"));

            Add("TC-UC10-N07",
                Pre("Đã hoàn tất Giai đoạn 4 (Cà phê sữa đã xuất hiện trong hóa đơn)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Drinks/Index",
                    $"Thử xóa '{ScenarioData.DrinkMilkCoffee}' khỏi danh sách",
                    "Mở lại danh sách kiểm tra"),
                Data($"Đồ uống: {ScenarioData.DrinkMilkCoffee}"),
                Post($"Đồ uống chuyển sang ngừng kinh doanh thay vì xóa cứng, hóa đơn cũ còn nguyên; {ScenarioData.DrinkMilkCoffee} vẫn trong danh sách"));

            Add("TC-UC11-N05",
                Pre("Đã hoàn tất Giai đoạn 4 (nv01 đã lập hóa đơn)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Users/Index",
                    $"Tìm dòng {ScenarioData.Nv01Email}, kiểm tra có thao tác Xóa không"),
                Data($"Nhân viên: {ScenarioData.Nv01Email}"),
                Post("Chỉ cho khóa, không có thao tác xóa; lịch sử hóa đơn còn nguyên"));

            Add("TC-UC25-N07",
                Pre("Đã hoàn tất Giai đoạn 4 (KM10 đã dùng trong hóa đơn)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Promotions/Index",
                    $"Thử xóa khuyến mãi {ScenarioData.PromoKm10Code}",
                    "Mở lại danh sách kiểm tra"),
                Data($"Khuyến mãi: {ScenarioData.PromoKm10Code}"),
                Post($"Khuyến mãi chỉ được ngừng áp dụng, không xóa cứng; {ScenarioData.PromoKm10Code} vẫn trong danh sách"));

            Add("TC-UC26-N04",
                Pre("Đã hoàn tất Giai đoạn 2 (ca Sáng đã có phân công)", "Đăng nhập được bằng tài khoản quản lý"),
                Steps("Đăng nhập quản lý, mở /Shifts/Index",
                    $"Thử xóa ca '{ScenarioData.ShiftMorning}'",
                    "Mở lại danh sách kiểm tra"),
                Data($"Ca: {ScenarioData.ShiftMorning}"),
                Post($"Ca chỉ được ngừng dùng, không xóa cứng; {ScenarioData.ShiftMorning} vẫn trong danh sách"));

            Add("TC-DX-P01",
                Pre("Tài khoản quản lý đang đăng nhập"),
                Steps("Ở trang AdminDashboard, mở menu tài khoản",
                    "Nhấn Đăng xuất",
                    "Kiểm tra trang sau đăng xuất"),
                Data("Tài khoản: quản lý"),
                Post("Kết thúc phiên đăng nhập, về trang /Login/Login"));

            Add("TC-DX-N01",
                Pre("Tài khoản quản lý vừa đăng xuất"),
                Steps("Sau khi đăng xuất, nhấn nút Back của trình duyệt",
                    "Gõ trực tiếp URL /Home/AdminDashboard",
                    "Kiểm tra URL sau điều hướng"),
                Data("URL thử: /Home/AdminDashboard"),
                Post("Không vào lại được trang quản lý, bị chuyển về /Login/Login"));

            All = map;
        }

        public static ScenarioDetail? Get(string tcId)
            => All.TryGetValue(tcId, out var detail) ? detail : null;
    }
}
