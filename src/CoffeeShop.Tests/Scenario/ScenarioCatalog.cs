namespace CoffeeShop.Tests.Scenario
{
    public record ScenarioItem(
        int ExecutionOrder,
        string TcId,
        int Phase,
        string UseCase,
        string Flow,
        string Description,
        string ExpectedResult,
        bool IsManual = false,
        string? ManualReason = null);

    /// <summary>
    /// Danh mục kịch bản tập trung (nguồn sự thật duy nhất cho thứ tự chạy và báo cáo PDF - đủ 202 TC).
    /// </summary>
    public static class ScenarioCatalog
    {
        public static readonly IReadOnlyList<ScenarioItem> All;
        private static readonly Dictionary<string, ScenarioItem> ById;

        static ScenarioCatalog()
        {
            var list = new List<ScenarioItem>();
            int seq = 1;
            void Add(string tcId, int phase, string uc, string flow, string desc, string expected, bool manual = false, string? reason = null)
                => list.Add(new ScenarioItem(seq++, tcId, phase, uc, flow, desc, expected, manual, reason));

            // ==================== GIAI ĐOẠN 1: XÁC THỰC & TÀI KHOẢN CÁ NHÂN ====================
            Add("TC-UC01-P01", 1, "UC01", "Positive", "Đăng nhập nhân viên nv01@domixi.vn / Nhanvien@123", "Vào giao diện chính của Nhân viên (POS), không có menu quản lý");
            Add("TC-UC01-P02", 1, "UC01", "Positive", "Đăng nhập quản lý quanly@domixi.vn / Quanly@123", "Vào giao diện chính của Quản lý với menu quản lý, thống kê, hội viên, khuyến mãi, ca");
            Add("TC-UC01-P03", 1, "UC01", "Positive", "Kiểm tra cột password trong bảng users sau đăng nhập", "Mật khẩu được lưu dạng mã hóa, không phải văn bản thuần");
            Add("TC-UC01-N01", 1, "UC01", "Negative", "Email đúng, mật khẩu sai (Sai@1234)", "Báo 'Tên đăng nhập hoặc mật khẩu không đúng', ở lại trang đăng nhập");
            Add("TC-UC01-N02", 1, "UC01", "Negative", "Email không tồn tại (khong.co@domixi.vn), mật khẩu bất kỳ", "Cùng thông báo như N01, không tiết lộ tài khoản tồn tại hay không");
            Add("TC-UC01-N03", 1, "UC01", "Negative", "Để trống cả hai ô, rồi để trống từng ô nhấn Đăng nhập", "Báo bắt buộc nhập, không thực hiện xác thực");
            Add("TC-UC01-N05", 1, "UC01", "Negative", "Chưa đăng nhập, gõ trực tiếp địa chỉ trang Phiếu bán hàng (/Bills/Create)", "Bị chuyển về trang đăng nhập");

            Add("TC-UC02-P01", 1, "UC02", "Positive", "Quên mật khẩu: nhập nv01@domixi.vn", "Hệ thống tạo reset_code và reset_expired_at trong bảng users");
            Add("TC-UC02-P02", 1, "UC02", "Positive", "Nhập mã nhận được từ DB và mật khẩu mới Nhanvien@456 (sau đó đặt lại Nhanvien@123)", "Báo thành công, đăng nhập được bằng mật khẩu mới, mật khẩu cũ không dùng được");
            Add("TC-UC02-N01", 1, "UC02", "Negative", "Quên mật khẩu với email không tồn tại", "Báo lỗi tài khoản không tồn tại, cho nhập lại");
            Add("TC-UC02-N02", 1, "UC02", "Negative", "Nhập mã xác nhận sai", "Báo mã sai, mật khẩu không đổi");
            Add("TC-UC02-N03", 1, "UC02", "Negative", "Chỉnh reset_expired_at quá hạn rồi nhập mã đúng", "Báo mã hết hạn");
            Add("TC-UC02-N04", 1, "UC02", "Negative", "Nhập mã đúng nhưng mật khẩu mới không đạt yêu cầu (123)", "Báo lỗi mật khẩu mới không đạt yêu cầu");
            Add("TC-UC02-N05", 1, "UC02", "Negative", "Dùng lại mã đã dùng thành công", "Không chấp nhận mã cũ");

            Add("TC-UC03-P01", 1, "UC03", "Positive", "nv01 đổi mật khẩu Nhanvien@123 -> Nhanvien@789 (sau đó đổi lại Nhanvien@123)", "Báo thành công, đăng nhập được bằng mật khẩu mới, lưu dạng mã hóa");
            Add("TC-UC03-N01", 1, "UC03", "Negative", "Đổi mật khẩu với mật khẩu hiện tại sai", "Báo lỗi, mật khẩu không đổi");
            Add("TC-UC03-N02", 1, "UC03", "Negative", "Mật khẩu mới và xác nhận không khớp", "Báo lỗi không khớp");
            Add("TC-UC03-N03", 1, "UC03", "Negative", "Mật khẩu mới trùng mật khẩu cũ", "Báo lỗi trùng mật khẩu cũ");
            Add("TC-UC03-N04", 1, "UC03", "Negative", "Mật khẩu mới không đạt yêu cầu (abc)", "Báo lỗi không đạt yêu cầu");
            Add("TC-UC03-N05", 1, "UC03", "Negative", "Để trống các ô đổi mật khẩu rồi nhấn Lưu", "Báo bắt buộc nhập");
            Add("TC-UC03-N06", 1, "UC03", "Negative", "Chưa đăng nhập, gõ trực tiếp địa chỉ trang Đổi mật khẩu", "Bị chuyển về trang đăng nhập");

            Add("TC-UC04-P01", 1, "UC04", "Positive", "Sửa họ tên 'Nguyễn Văn Nam', SĐT 0911111112, email nv01.moi@domixi.vn -> Lưu (sau đó khôi phục)", "Báo thành công, mở lại thấy dữ liệu mới, đăng nhập được bằng email mới");
            Add("TC-UC04-P02", 1, "UC04", "Positive", "Sửa vài trường thông tin cá nhân rồi nhấn Hủy", "Giữ nguyên thông tin cũ");
            Add("TC-UC04-N01", 1, "UC04", "Negative", "Xóa trống họ tên rồi Lưu", "Báo lỗi, không lưu");
            Add("TC-UC04-N02", 1, "UC04", "Negative", "Nhập email sai định dạng (nv01@, abc.com)", "Báo lỗi định dạng email");
            Add("TC-UC04-N03", 1, "UC04", "Negative", "Nhập SĐT sai định dạng (abc123, 09111, 11 chữ số)", "Báo lỗi định dạng SĐT");
            Add("TC-UC04-N04", 1, "UC04", "Negative", "Nhập email trùng tài khoản khác (quanly@domixi.vn)", "Báo email đã được sử dụng");
            Add("TC-UC04-N05", 1, "UC04", "Negative", "Nhập SĐT trùng tài khoản khác (0900000001)", "Báo lỗi trùng SĐT");

            // ==================== GIAI ĐOẠN 2: DỮ LIỆU NỀN ====================
            Add("TC-UC09-P01", 2, "UC09", "Positive", "Thêm 4 loại: Cà phê, Trà, Sinh tố, Loại tạm", "Lưu thành công, 4 loại hiện trong danh sách");
            Add("TC-UC09-P02", 2, "UC09", "Positive", "Sửa mô tả loại 'Trà'", "Danh sách cập nhật đúng");
            Add("TC-UC09-P03", 2, "UC09", "Positive", "Tìm kiếm loại đồ uống từ khóa 'Cà'", "Chỉ hiện các loại khớp từ khóa");
            Add("TC-UC09-P04", 2, "UC09", "Positive", "Xóa 'Loại tạm' (chưa có đồ uống)", "Xóa thành công, biến mất khỏi danh sách");
            Add("TC-UC09-P05", 2, "UC09", "Positive", "Nhấn Thêm loại, nhập dữ liệu rồi Hủy", "Không có loại mới, dữ liệu giữ nguyên");
            Add("TC-UC09-N01", 2, "UC09", "Negative", "Thêm loại để trống tên", "Báo lỗi, không lưu");
            Add("TC-UC09-N02", 2, "UC09", "Negative", "Thêm loại trùng tên 'Cà phê' và 'cà phê'", "Báo trùng tên, không lưu");

            Add("TC-UC10-P01", 2, "UC10", "Positive", "Thêm Cà phê sữa 29.000, Cà phê đen 25.000, Trà đào 35.000, Sinh tố bơ 45.000", "4 đồ uống hiện trong danh sách đúng loại, đúng giá");
            Add("TC-UC09-N03", 2, "UC09", "Negative", "Xóa loại 'Cà phê' khi đã có đồ uống (chạy sau TC-UC10-P01)", "Từ chối xóa, yêu cầu xử lý đồ uống trước");
            Add("TC-UC10-P02", 2, "UC10", "Positive", "Sửa giá Cà phê đen 25.000 -> 26.000 rồi sửa lại 25.000", "Cập nhật thành công");
            Add("TC-UC10-P03", 2, "UC10", "Positive", "Tìm 'trà', lọc theo loại 'Cà phê'", "Kết quả đúng với từ khóa và bộ lọc");
            Add("TC-UC10-P04", 2, "UC10", "Positive", "Đặt 'Sinh tố bơ' sang ngừng kinh doanh", "Trạng thái ngừng bán, không hiện khi lập phiếu");
            Add("TC-UC10-N01", 2, "UC10", "Negative", "Thêm đồ uống để trống tên", "Báo lỗi, không lưu");
            Add("TC-UC10-N02", 2, "UC10", "Negative", "Thêm 'Cà phê sữa' lần nữa vào loại Cà phê", "Báo trùng tên trong cùng loại");
            Add("TC-UC10-N03", 2, "UC10", "Negative", "Thêm đồ uống giá bán = 0", "Báo lỗi giá phải lớn hơn 0");
            Add("TC-UC10-N04", 2, "UC10", "Negative", "Thêm đồ uống giá bán âm (-5000)", "Báo lỗi, không lưu");
            Add("TC-UC10-N05", 2, "UC10", "Negative", "Thêm đồ uống giá bán không phải số ('abc')", "Báo lỗi định dạng, không lưu");
            Add("TC-UC10-N06", 2, "UC10", "Negative", "Thêm đồ uống nhưng không chọn loại", "Báo lỗi bắt buộc chọn loại");

            Add("TC-UC11-P01", 2, "UC11", "Positive", "Quản lý nhân viên: đảm bảo có nv01 và thêm nv02 (0922222222, nv02@domixi.vn)", "Lưu thành công, 2 nhân viên hiện trong danh sách, đăng nhập được");
            Add("TC-UC11-P02", 2, "UC11", "Positive", "Sửa họ tên và SĐT của nv01 (sau đó khôi phục lại tên/SĐT chuẩn)", "Danh sách cập nhật đúng");
            Add("TC-UC11-P03", 2, "UC11", "Positive", "Khóa tài khoản nv02", "active = 0, nv02 không đăng nhập được");
            Add("TC-UC01-N04", 1, "UC01", "Negative", "Đăng nhập nv02 (đã bị khóa) với mật khẩu đúng (chạy sau TC-UC11-P03)", "Thông báo tài khoản bị khóa, không vào được hệ thống");
            Add("TC-UC11-P04", 2, "UC11", "Positive", "Mở khóa tài khoản nv02", "active = 1, nv02 đăng nhập lại được");
            Add("TC-UC11-P05", 2, "UC11", "Positive", "Tìm kiếm nhân viên theo tên, email, SĐT", "Hiện đúng nhân viên khớp từ khóa");
            Add("TC-UC11-N01", 2, "UC11", "Negative", "Thêm nhân viên có email trùng nv01@domixi.vn", "Báo trùng, không lưu");
            Add("TC-UC11-N02", 2, "UC11", "Negative", "Thêm nhân viên có SĐT trùng 0911111111", "Báo trùng SĐT");
            Add("TC-UC11-N03", 2, "UC11", "Negative", "Để trống họ tên, email hoặc mật khẩu ban đầu", "Báo lỗi, không lưu");
            Add("TC-UC11-N04", 2, "UC11", "Negative", "Thêm nhân viên với email hoặc SĐT sai định dạng", "Báo lỗi, không lưu");

            Add("TC-UC19-P01", 2, "UC19", "Positive", "Cập nhật quy tắc điểm: 10000 / 1000 / 10 / 50 -> Lưu", "Lưu thành công, updated_at được cập nhật");
            Add("TC-UC19-P02", 2, "UC19", "Positive", "Biên hợp lệ: tỷ lệ tối đa = 1, rồi = 100 (sau đó đặt lại 50)", "Lưu được cả hai");
            Add("TC-UC19-P03", 2, "UC19", "Positive", "Sửa giá trị quy tắc điểm rồi nhấn Hủy", "Giữ nguyên quy tắc cũ");
            Add("TC-UC19-N01", 2, "UC19", "Negative", "Số tiền cho 1 điểm = 0", "Báo lỗi, không lưu");
            Add("TC-UC19-N02", 2, "UC19", "Negative", "Giá trị quy đổi 1 điểm âm (-1000)", "Báo lỗi, không lưu");
            Add("TC-UC19-N03", 2, "UC19", "Negative", "Tỷ lệ tối đa = 101", "Báo lỗi, không lưu");
            Add("TC-UC19-N04", 2, "UC19", "Negative", "Tỷ lệ tối đa = 0", "Báo lỗi (khoảng hợp lệ 1-100)");
            Add("TC-UC19-N05", 2, "UC19", "Negative", "Để trống hoặc nhập chữ vào ô số quy tắc điểm", "Báo lỗi định dạng, không lưu");

            Add("TC-UC25-P01", 2, "UC25", "Positive", "Thêm KM10: loại %, mức 10, tối thiểu 50.000, tối đa 20.000, hôm nay -> +30 ngày", "Lưu thành công, hiện trong danh sách");
            Add("TC-UC25-P02", 2, "UC25", "Positive", "Thêm KM5K: giảm số tiền 5.000, tối thiểu 30.000", "Lưu thành công");
            Add("TC-UC25-P03", 2, "UC25", "Positive", "Thêm KMOLD: bắt đầu 30 ngày trước, kết thúc hôm qua", "Lưu thành công, không được áp dụng khi lập phiếu");
            Add("TC-UC25-P04", 2, "UC25", "Positive", "Sửa mức giảm KM5K từ 5.000 lên 6.000", "Cập nhật đúng");
            Add("TC-UC25-P05", 2, "UC25", "Positive", "Ngừng áp dụng KM5K", "active = 0, không áp dụng khi lập phiếu");
            Add("TC-UC25-P06", 2, "UC25", "Positive", "Tìm kiếm / lọc khuyến mãi theo mã, tên, trạng thái", "Hiện đúng kết quả");
            Add("TC-UC25-N01", 2, "UC25", "Negative", "Thêm khuyến mãi trùng mã KM10", "Báo trùng, không lưu");
            Add("TC-UC25-N02", 2, "UC25", "Negative", "Mức giảm = 0 và mức giảm âm", "Báo lỗi, không lưu");
            Add("TC-UC25-N03", 2, "UC25", "Negative", "Giảm theo % với mức 101 (biên 100 hợp lệ)", "Báo lỗi với 101, lưu được với 100");
            Add("TC-UC25-N04", 2, "UC25", "Negative", "Ngày kết thúc trước ngày bắt đầu", "Báo lỗi, không lưu");
            Add("TC-UC25-N05", 2, "UC25", "Negative", "Để trống mã, tên hoặc ngày khuyến mãi", "Báo lỗi, không lưu");
            Add("TC-UC25-N06", 2, "UC25", "Negative", "Tìm khuyến mãi từ khóa không có kết quả", "Thông báo không tìm thấy");

            Add("TC-UC26-P01", 2, "UC26", "Positive", "Thêm ca Sáng 06:00-12:00 và Chiều 12:00-18:00", "Lưu thành công, hiện trong danh mục ca");
            Add("TC-UC26-P02", 2, "UC26", "Positive", "Sửa giờ ca Chiều thành 13:00-18:00 rồi sửa lại 12:00-18:00", "Cập nhật đúng");
            Add("TC-UC26-P03", 2, "UC26", "Positive", "Phân công nv01 ca Sáng ngày D (hôm nay)", "Lưu thành công, hiện trong lịch ngày D");
            Add("TC-UC26-P04", 2, "UC26", "Positive", "Phân công nv01 ca Chiều ngày D, và nv01 ca Sáng ngày D+1", "Lưu được cả hai");
            Add("TC-UC26-P05", 2, "UC26", "Positive", "Tìm lịch theo ngày; tìm lịch theo nhân viên", "Hiện đúng kết quả");
            Add("TC-UC26-P06", 2, "UC26", "Positive", "Hủy một phân công (ca Sáng ngày D+1)", "Bản ghi bị gỡ khỏi lịch");
            Add("TC-UC26-P07", 2, "UC26", "Positive", "Ngừng một ca đã có phân công (sau đó bật lại để dùng)", "Ca chuyển sang ngừng, các phân công cũ giữ nguyên");
            Add("TC-UC26-N01", 2, "UC26", "Negative", "Ca có giờ kết thúc bằng hoặc sớm hơn giờ bắt đầu", "Báo lỗi, không lưu");
            Add("TC-UC26-N02", 2, "UC26", "Negative", "Phân công lại nv01 ca Sáng ngày D lần nữa", "Báo trùng, không lưu");
            Add("TC-UC26-N03", 2, "UC26", "Negative", "Khóa lại nv02 rồi phân công nv02 vào ca", "Không cho phân công nhân viên bị khóa");
            Add("TC-UC26-N05", 2, "UC26", "Negative", "Thêm ca trùng tên 'Sáng'", "Báo lỗi trùng tên");
            Add("TC-UC26-N06", 2, "UC26", "Negative", "Phân công khi để trống ngày, ca hoặc nhân viên", "Báo lỗi, không lưu");

            // ==================== GIAI ĐOẠN 3: HỘI VIÊN ====================
            Add("TC-UC15-P01", 3, "UC15", "Positive", "Đăng ký HV1: Nguyễn Văn A, 0901234567, a@gmail.com, 01/01/2000, tick đồng ý", "Tạo mã hội viên, 0 điểm, ghi consent_at, trạng thái hoạt động");
            Add("TC-UC15-P02", 3, "UC15", "Positive", "Đăng ký HV2: Trần Thị B, 0912345678, chỉ nhập trường bắt buộc, tick đồng ý", "Lưu thành công (email, ngày sinh để trống)");
            Add("TC-UC15-N01", 3, "UC15", "Negative", "Nhập đủ thông tin nhưng không tick đồng ý lưu", "Không tạo hồ sơ");
            Add("TC-UC15-N02", 3, "UC15", "Negative", "Đăng ký với SĐT đã tồn tại (0901234567)", "Báo trùng, không tạo hồ sơ mới");
            Add("TC-UC15-N03", 3, "UC15", "Negative", "Đăng ký hội viên thiếu họ tên", "Báo lỗi, không lưu");
            Add("TC-UC15-N04", 3, "UC15", "Negative", "Đăng ký hội viên SĐT không hợp lệ (090123, chứa chữ, 11 chữ số)", "Báo lỗi, không lưu");

            Add("TC-UC14-P01", 3, "UC14", "Positive", "Tra cứu hội viên theo SĐT 0901234567", "Hiện họ tên, SĐT, số điểm hiện có, trạng thái hoạt động");
            Add("TC-UC14-P02", 3, "UC14", "Positive", "Tra cứu hội viên theo mã hội viên HV1", "Kết quả giống P01");
            Add("TC-UC14-N01", 3, "UC14", "Negative", "Tra cứu SĐT chưa đăng ký (0999999999)", "Thông báo không tìm thấy và gợi ý đăng ký hội viên");
            Add("TC-UC14-N02", 3, "UC14", "Negative", "Nhập SĐT hoặc mã sai định dạng (abc, 123)", "Báo lỗi định dạng hoặc không tìm thấy");

            Add("TC-UC16-P01", 3, "UC16", "Positive", "Sửa thông tin HV1: đổi họ tên, email, ngày sinh -> Lưu (rồi khôi phục họ tên Nguyễn Văn A)", "Báo thành công, số điểm và lịch sử không đổi");
            Add("TC-UC16-P02", 3, "UC16", "Positive", "Đổi SĐT HV1 sang số chưa dùng (0901234568) rồi đổi lại 0901234567", "Cập nhật đúng, tra cứu bằng số mới được");
            Add("TC-UC16-N01", 3, "UC16", "Negative", "Đổi SĐT HV1 thành SĐT của HV2 (0912345678)", "Báo trùng, không lưu");
            Add("TC-UC16-N02", 3, "UC16", "Negative", "Sửa thông tin HV1 xóa trống họ tên", "Báo lỗi, không lưu");
            Add("TC-UC16-N03", 3, "UC16", "Negative", "Sửa thông tin HV1 với SĐT không hợp lệ", "Báo lỗi, không lưu");

            Add("TC-UC18-P01", 3, "UC18", "Positive", "Quản lý xem danh sách hội viên; tìm theo tên, SĐT; lọc theo trạng thái", "Hiện đúng kết quả");
            Add("TC-UC18-P02", 3, "UC18", "Positive", "Điều chỉnh +50 điểm cho HV1, lý do 'Tặng điểm test'", "points = 50, thêm dòng ADJUST (+50) vào lịch sử điểm");
            Add("TC-UC18-P03", 3, "UC18", "Positive", "Khóa HV1 rồi mở khóa HV1", "Trạng thái chuyển 0 rồi 1; khi khóa không được tích/dùng điểm");
            Add("TC-UC14-N03", 3, "UC14", "Negative", "Khóa HV1 rồi tra cứu và thử gắn vào phiếu (chạy sau TC-UC18-P03, sau đó mở khóa HV1)", "Thông báo hội viên bị khóa, không cho gắn vào phiếu");
            Add("TC-UC18-P04", 3, "UC18", "Positive", "Ẩn danh hóa HV2 và xác nhận", "Thông tin cá nhân của HV2 bị ẩn, không khôi phục được");
            Add("TC-UC16-N04", 3, "UC16", "Negative", "Sửa hồ sơ HV2 sau khi đã ẩn danh hóa (chạy sau TC-UC18-P04)", "Không cho sửa");
            Add("TC-UC18-N01", 3, "UC18", "Negative", "Quản lý tìm SĐT hội viên không tồn tại", "Thông báo không tìm thấy");
            Add("TC-UC18-N02", 3, "UC18", "Negative", "Điều chỉnh điểm nhưng không nhập lý do", "Yêu cầu nhập lý do, không lưu");
            Add("TC-UC18-N03", 3, "UC18", "Negative", "Điều chỉnh trừ 999 điểm làm số điểm nhỏ hơn 0", "Báo lỗi, không lưu");
            Add("TC-UC18-N04", 3, "UC18", "Negative", "Ẩn danh hóa nhưng chọn Hủy ở bước xác nhận", "Không thay đổi dữ liệu");

            // ==================== GIAI ĐOẠN 4: BÁN HÀNG ====================
            Add("TC-UC21-P01", 4, "UC21", "Positive", "Ở màn Tạo phiếu, gõ 'ca phe' (không dấu, chữ thường)", "Hiện Cà phê sữa và Cà phê đen kèm giá bán");
            Add("TC-UC21-P02", 4, "UC21", "Positive", "Gõ 'TRÀ'", "Hiện Trà đào");
            Add("TC-UC21-P03", 4, "UC21", "Positive", "Xóa từ khóa tìm kiếm", "Hiện lại toàn bộ đồ uống đang kinh doanh");
            Add("TC-UC21-N01", 4, "UC21", "Negative", "Gõ từ khóa không khớp (xyz)", "Thông báo 'Không tìm thấy đồ uống'");
            Add("TC-UC21-N02", 4, "UC21", "Negative", "Gõ 'sinh tố' hoặc 'bơ' (đồ uống đã ngừng bán)", "Không hiện Sinh tố bơ");

            Add("TC-UC22-P01", 4, "UC22", "Positive", "Chọn loại 'Trà'", "Chỉ hiện đồ uống đang bán thuộc loại Trà (Trà đào)");
            Add("TC-UC22-P02", 4, "UC22", "Positive", "Chọn 'Tất cả'", "Hiện toàn bộ đồ uống đang kinh doanh");
            Add("TC-UC22-P03", 4, "UC22", "Positive", "Chọn loại 'Cà phê' rồi gõ 'đen'", "Chỉ hiện Cà phê đen");
            Add("TC-UC22-N01", 4, "UC22", "Negative", "Chọn loại 'Sinh tố' (chỉ còn đồ uống ngừng bán)", "Thông báo 'Loại này chưa có đồ uống'");

            Add("TC-UC23-P01", 4, "UC23", "Positive", "Thêm Cà phê sữa, chọn đường 50%, đá ít, ghi chú 'ít ngọt'", "Dòng chi tiết lưu sugar_level=50, ice_level=LESS, note, đơn giá 29.000");
            Add("TC-UC23-P02", 4, "UC23", "Positive", "Thêm đồ uống và không chọn tùy chọn nào", "Dùng mặc định đường 100%, đá vừa (NORMAL)");
            Add("TC-UC23-P03", 4, "UC23", "Positive", "Thêm 2 dòng Cà phê sữa với tùy chọn khác nhau", "Hiển thị 2 dòng riêng, mỗi dòng giữ tùy chọn riêng");
            Add("TC-UC23-P04", 4, "UC23", "Positive", "Duyệt đủ mức đường 0, 30, 50, 70, 100 và mức đá không đá, ít, vừa, nhiều", "Chọn được đủ các mức và lưu đúng");
            Add("TC-UC23-N01", 4, "UC23", "Negative", "Sửa request để gửi mức đường/đá ngoài danh sách (đường 40%, đá 'siêu nhiều')", "Bị từ chối hoặc về mặc định, không lưu giá trị lạ");

            Add("TC-UC05-P01", 4, "UC05", "Positive", "Khách vãng lai: 2 Cà phê sữa + 1 Trà đào (93.000) -> KM10 (-9.300) -> tiền mặt 100.000 -> B1", "Tổng 83.700, tiền thừa 16.300, phiếu PAID, member_id trống");
            Add("TC-UC05-P02", 4, "UC05", "Positive", "Phiếu nhỏ: 1 Cà phê đen (25.000), kiểm tổng rồi Hủy", "Không áp dụng KM10 (dưới 50.000), tổng 25.000");
            Add("TC-UC05-P03", 4, "UC05", "Positive", "7 Cà phê sữa (203.000), kiểm tổng rồi Hủy", "KM10 giảm đúng 20.000 (chặn mức tối đa), tổng 183.000");
            Add("TC-UC05-P04", 4, "UC05", "Positive", "HV1 không dùng điểm: giỏ 93.000 -> KM10 -> chuyển khoản -> B2", "Tổng 83.700, cộng 8 điểm (HV1: 50 -> 58), ghi EARN +8");
            Add("TC-UC05-P05", 4, "UC05", "Positive", "HV1 dùng điểm: giỏ 93.000, dùng 20 điểm, thanh toán thẻ -> B3", "Tổng 63.700, ghi REDEEM -20 và EARN +6, HV1 còn 44 điểm");
            Add("TC-UC05-P06", 4, "UC05", "Positive", "Đăng ký ngay Lê Văn C (0933333333) khi lập phiếu 60.000, tiền mặt 100.000 -> B4", "KM10 giảm 6.000, tổng 54.000, tiền thừa 46.000, cộng 5 điểm");
            Add("TC-UC05-P07", 4, "UC05", "Positive", "Biên dùng điểm: 1 Cà phê đen (25.000), HV1 dùng đúng 12 điểm, tiền mặt 15.000 -> B5", "Tổng 13.000, tiền thừa 2.000, cộng 1 điểm (HV1: 44 - 12 + 1 = 33)");
            Add("TC-UC05-N01", 4, "UC05", "Negative", "Không chọn đồ uống nào, nhấn xác nhận thanh toán", "Báo lỗi, không lưu phiếu");
            Add("TC-UC05-N02", 4, "UC05", "Negative", "Nhập số lượng 0, -1 hoặc 'abc'", "Báo lỗi số lượng không hợp lệ");
            Add("TC-UC05-N03", 4, "UC05", "Negative", "Thêm đồ uống rồi nhấn Hủy thao tác", "Không lưu phiếu, quay về trang chủ");
            Add("TC-UC05-N04", 4, "UC05", "Negative", "Khóa HV1, thử gắn và dùng điểm rồi mở khóa lại", "Không cho gắn, tích hoặc dùng điểm");
            Add("TC-UC05-N05", 4, "UC05", "Negative", "HV1 nhập dùng 500 điểm (vượt số dư)", "Báo lỗi, không cho dùng điểm");
            Add("TC-UC05-N06", 4, "UC05", "Negative", "HV1 nhập dùng 5 điểm (dưới mức tối thiểu 10)", "Báo lỗi dưới mức tối thiểu");
            Add("TC-UC05-N07", 4, "UC05", "Negative", "Giỏ 25.000 (không KM), HV1 dùng 15 điểm (vượt 50% = 12.500)", "Báo lỗi vượt tỷ lệ tối đa");
            Add("TC-UC05-N08", 4, "UC05", "Negative", "Tra cứu 0999999999, khách từ chối đăng ký, lập phiếu", "Lập như khách vãng lai, member_id trống");
            Add("TC-UC05-N09", 4, "UC05", "Negative", "Tạm ngừng KM10, lập giỏ 93.000 kiểm tổng rồi bật lại KM10", "Không có khuyến mãi nào áp dụng, tổng 93.000");

            Add("TC-UC24-P01", 4, "UC24", "Positive", "Kiểm chứng B1: tiền mặt tổng 83.700, khách đưa 100.000", "Tiền thừa 16.300, payment_method=CASH, cash_received=100.000, PAID");
            Add("TC-UC24-P02", 4, "UC24", "Positive", "Tiền mặt: khách đưa đúng bằng tổng (biên)", "Tiền thừa 0, xác nhận được");
            Add("TC-UC24-P03", 4, "UC24", "Positive", "Kiểm chứng B2: chuyển khoản / QR tick 'đã nhận tiền'", "payment_method=TRANSFER, hoàn tất hóa đơn");
            Add("TC-UC24-P04", 4, "UC24", "Positive", "Kiểm chứng B3: thẻ ngân hàng tick 'đã nhận tiền'", "payment_method=CARD, hoàn tất hóa đơn");
            Add("TC-UC24-N01", 4, "UC24", "Negative", "Nhấn xác nhận khi chưa chọn phương thức thanh toán", "Yêu cầu chọn phương thức trước, không chốt");
            Add("TC-UC24-N02", 4, "UC24", "Negative", "Tiền mặt: tổng 83.700, khách đưa 50.000", "Báo lỗi thiếu tiền, không cho xác nhận");
            Add("TC-UC24-N03", 4, "UC24", "Negative", "Chuyển khoản / QR hoặc thẻ nhưng chưa tick đã nhận tiền", "Không cho hoàn tất hóa đơn");
            Add("TC-UC24-N04", 4, "UC24", "Negative", "Tiền khách đưa nhập số âm hoặc chữ", "Báo lỗi, không xác nhận");

            // ==================== GIAI ĐOẠN 5: TRA CỨU, XEM VÀ SỬA PHIẾU ====================
            Add("TC-UC08-P01", 5, "UC08", "Positive", "nv01 chọn 'Hóa đơn của tôi' (sau khi chuẩn bị B6, nv03, P1, P2)", "Chỉ hiện hóa đơn do nv01 lập (B1-B5, P1), mới nhất trước, không có B6");
            Add("TC-UC08-P02", 5, "UC08", "Positive", "Lọc hóa đơn của tôi theo ngày hôm nay", "Hiện đúng các hóa đơn trong ngày");
            Add("TC-UC08-P03", 5, "UC08", "Positive", "Tìm theo mã hóa đơn của B2", "Hiện đúng B2");
            Add("TC-UC08-P04", 5, "UC08", "Positive", "Chọn một hóa đơn trong danh sách", "Mở chi tiết hóa đơn (UC07)");
            Add("TC-UC08-N01", 5, "UC08", "Negative", "Đăng nhập nv03 (chưa lập phiếu nào) mở Hóa đơn của tôi", "Hiển thị thông báo 'Chưa có hóa đơn'");
            Add("TC-UC08-N02", 5, "UC08", "Negative", "Lọc ngày không có hóa đơn (cách đây 1 năm) hoặc tìm mã không tồn tại", "Thông báo không tìm thấy");
            Add("TC-UC08-N03", 5, "UC08", "Negative", "Đăng nhập nv02, mở danh sách Hóa đơn của tôi", "Chỉ thấy phiếu của chính nv02 (B6, P2), không thấy B1-B5");

            Add("TC-UC07-P01", 5, "UC07", "Positive", "nv01 mở chi tiết B1", "Hiện mã phiếu, thời gian, nhân viên, các dòng, tổng tiền, trạng thái PAID");
            Add("TC-UC07-P02", 5, "UC07", "Positive", "Mở phiếu có tùy chọn món (phiếu từ TC-UC23-P01)", "Hiển thị mức đường, mức đá và ghi chú trên từng dòng");
            Add("TC-UC07-N01", 5, "UC07", "Negative", "Sửa mã phiếu trên URL thành mã không tồn tại", "Thông báo phiếu không tồn tại, quay về danh sách");
            Add("TC-UC07-N02", 5, "UC07", "Negative", "nv01 mở trực tiếp B6 (phiếu của nv02) bằng URL", "Thông báo không thuộc quyền xem, quay về danh sách");

            Add("TC-UC06-P01", 5, "UC06", "Positive", "nv01 sửa P1: đổi Cà phê sữa từ 2 lên 3 -> Lưu", "Tổng trước KM tính lại 122.000, lưu thành công");
            Add("TC-UC06-P02", 5, "UC06", "Positive", "Thêm 1 Cà phê đen vào P1 và xóa Trà đào", "Tính lại đúng 3*29.000 + 25.000 = 112.000");
            Add("TC-UC06-P03", 5, "UC06", "Positive", "Sửa ghi chú hoặc tùy chọn món của P1", "Lưu đúng");
            Add("TC-UC06-P04", 5, "UC06", "Positive", "Sửa P1 rồi nhấn Hủy", "Giữ nguyên phiếu");
            Add("TC-UC06-N01", 5, "UC06", "Negative", "Thử sửa B1 (đã chốt PAID)", "Từ chối sửa và nêu lý do");
            Add("TC-UC06-N02", 5, "UC06", "Negative", "nv01 thử sửa P2 (phiếu của nv02) bằng URL", "Từ chối sửa, nêu lý do");
            Add("TC-UC06-N03", 5, "UC06", "Negative", "Xóa hết món của P1 rồi Lưu", "Báo lỗi phiếu không còn món, không lưu");
            Add("TC-UC06-N04", 5, "UC06", "Negative", "Đổi số lượng một món thành 0 hoặc số âm", "Báo lỗi, không lưu");

            Add("TC-UC17-P01", 5, "UC17", "Positive", "Tra cứu HV1 -> Xem lịch sử điểm và mua hàng", "Có B2, B3, B5 và biến động điểm: ADJUST +50, EARN +8, REDEEM -20, EARN +6, REDEEM -12, EARN +1; số dư 33");
            Add("TC-UC17-P02", 5, "UC17", "Positive", "Lọc lịch sử HV1 theo khoảng thời gian chứa hôm nay", "Hiển thị đúng giao dịch trong khoảng");
            Add("TC-UC17-P03", 5, "UC17", "Positive", "Mở một hóa đơn trong lịch sử HV1", "Xem được chi tiết hóa đơn");
            Add("TC-UC17-N01", 5, "UC17", "Negative", "Hội viên mới chưa phát sinh giao dịch (0944444444) xem lịch sử", "Thông báo 'Chưa có lịch sử'");
            Add("TC-UC17-N02", 5, "UC17", "Negative", "Lọc lịch sử với từ ngày lớn hơn đến ngày", "Báo lỗi khoảng thời gian");

            // ==================== GIAI ĐOẠN 6: QUẢN LÝ HÓA ĐƠN ====================
            Add("TC-UC12-P01", 6, "UC12", "Positive", "Quản lý mở Quản lý hóa đơn", "Hiện toàn bộ hóa đơn của cửa hàng (B1-B6 và các phiếu PENDING)");
            Add("TC-UC12-P02", 6, "UC12", "Positive", "Lọc theo ngày, theo nhân viên nv02, theo tổng tiền", "Hiển thị đúng theo từng bộ lọc");
            Add("TC-UC12-P03", 6, "UC12", "Positive", "Mở chi tiết B3", "Hiện đầy đủ thông tin, khuyến mãi, điểm đã dùng và đã cộng");
            Add("TC-UC12-P04", 6, "UC12", "Positive", "Hủy B3 với lý do 'Khách trả hàng'", "status=CANCELLED, hoàn 20 điểm, thu hồi 6 điểm, số dư HV1 từ 33 thành 47");
            Add("TC-UC12-N01", 6, "UC12", "Negative", "Hủy B2 nhưng không nhập lý do", "Yêu cầu nhập lý do trước khi lưu, B2 vẫn giữ nguyên");
            Add("TC-UC12-N02", 6, "UC12", "Negative", "Hủy lần nữa hoặc điều chỉnh B3 (đã hủy)", "Không cho thực hiện");
            Add("TC-UC12-N03", 6, "UC12", "Negative", "Lọc hóa đơn theo điều kiện không có kết quả", "Thông báo không tìm thấy");

            // ==================== GIAI ĐOẠN 7: BÁO CÁO (SAU TC-UC12-P04) ====================
            Add("TC-UC13-P01", 7, "UC13", "Positive", "Báo cáo thống kê khoảng chứa hôm nay (đối chiếu SQL)", "Doanh thu 259.400, 5 hóa đơn (B1,B2,B4,B5,B6), bán chạy: Cà phê sữa 4, Trà đào 3, Cà phê đen 3; nv01 234.400, nv02 25.000");
            Add("TC-UC13-P02", 7, "UC13", "Positive", "Chọn từ ngày bằng đến ngày (hôm nay)", "Kết quả giống P01");
            Add("TC-UC13-P03", 7, "UC13", "Positive", "Xuất báo cáo (nếu có chức năng)", "Tệp xuất có số liệu khớp màn hình");
            Add("TC-UC13-N01", 7, "UC13", "Negative", "Từ ngày lớn hơn đến ngày", "Báo lỗi khoảng thời gian không hợp lệ");
            Add("TC-UC13-N02", 7, "UC13", "Negative", "Chọn khoảng không có hóa đơn (năm trước)", "Thông báo 'Không có dữ liệu'");
            Add("TC-UC13-N03", 7, "UC13", "Negative", "Để trống khoảng thời gian rồi xem", "Yêu cầu chọn khoảng thời gian hoặc dùng mặc định rõ ràng");

            Add("TC-UC20-P01", 7, "UC20", "Positive", "Báo cáo hội viên khoảng chứa hôm nay (đối chiếu SQL)", "Số hội viên mới khớp DB; doanh thu hội viên 150.700 (B2+B4+B5), vãng lai 108.700 (B1+B6), tổng 259.400");
            Add("TC-UC20-P02", 7, "UC20", "Positive", "Xem điểm đã cấp, đã dùng và hội viên chi tiêu nhiều nhất", "Điểm khớp point_transactions; hội viên chi tiêu nhiều nhất HV1 (96.700)");
            Add("TC-UC20-N01", 7, "UC20", "Negative", "Báo cáo hội viên từ ngày lớn hơn đến ngày", "Báo lỗi khoảng thời gian không hợp lệ");
            Add("TC-UC20-N02", 7, "UC20", "Negative", "Báo cáo hội viên chọn khoảng không có dữ liệu", "Thông báo 'Không có dữ liệu'");

            // ==================== GIAI ĐOẠN 8: PHÂN QUYỀN, RÀNG BUỘC DỮ LIỆU & ĐĂNG XUẤT ====================
            Add("TC-PQ-P01", 8, "PQ", "Positive", "Nhân viên mở các chức năng dùng chung: Hội viên (UC14-UC17), Đổi mật khẩu, Thông tin cá nhân", "Truy cập bình thường");
            Add("TC-PQ-P02", 8, "PQ", "Positive", "Quản lý mở Hội viên (UC14-UC17), Đổi mật khẩu, Thông tin cá nhân", "Truy cập bình thường");
            Add("TC-PQ-N01", 8, "PQ", "Negative", "nv01 gõ trực tiếp URL các trang quản lý (Loại, Đồ uống, Người dùng, Hóa đơn, Thống kê, QL Hội viên, Quy tắc điểm, Khuyến mãi, Ca)", "Mỗi trang đều bị chặn, không lộ dữ liệu");
            Add("TC-PQ-N02", 8, "PQ", "Negative", "Quản lý kiểm tra menu và URL Tạo phiếu bán hàng (/Bills/Create)", "Theo SRS, UC05 chỉ gán cho Nhân viên (ghi nhận hành vi thực tế)");

            Add("TC-UC10-N07", 8, "UC10", "Negative", "Xóa đồ uống đã xuất hiện trong hóa đơn (Cà phê sữa) - chạy sau Giai đoạn 4", "Chuyển sang ngừng kinh doanh thay vì xóa; hóa đơn cũ còn nguyên");
            Add("TC-UC11-N05", 8, "UC11", "Negative", "Xóa nv01 sau khi đã lập hóa đơn - chạy sau Giai đoạn 4", "Chỉ cho khóa, không cho xóa; lịch sử hóa đơn còn nguyên");
            Add("TC-UC25-N07", 8, "UC25", "Negative", "Xóa khuyến mãi đã dùng trong hóa đơn (KM10) - chạy sau Giai đoạn 4", "Chỉ cho ngừng áp dụng, không cho xóa");
            Add("TC-UC26-N04", 8, "UC26", "Negative", "Xóa ca đã có phân công (Sáng) - chạy sau Giai đoạn 4", "Chỉ cho ngừng, không cho xóa");

            Add("TC-DX-P01", 8, "DX", "Positive", "Nhấn Đăng xuất", "Kết thúc phiên, về trang đăng nhập");
            Add("TC-DX-N01", 8, "DX", "Negative", "Sau khi đăng xuất, nhấn nút Back hoặc gõ URL trang cũ", "Không vào lại được, bị chuyển về trang đăng nhập");

            All = list;
            ById = list.ToDictionary(x => x.TcId, StringComparer.OrdinalIgnoreCase);
        }

        public static ScenarioItem Get(string tcId) => ById[tcId];
    }
}
