namespace CoffeeShop.Tests.Scenario
{
    /// <summary>
    /// Dữ liệu kiểm thử chuẩn theo Mục 2 của Kịch bản kiểm thử.
    /// Không hard-code rải rác trong các lớp test.
    /// </summary>
    public static class ScenarioData
    {
        // Tài khoản
        public const string ManagerEmail = "quanly@domixi.vn";
        public const string ManagerPass = "Quanly@123";
        public const string ManagerPassword = ManagerPass;
        public const string ManagerName = "Quản lý DoMixi";
        public const string ManagerPhone = "0900000001";

        public const string Nv01Email = "nv01@domixi.vn";
        public const string Nv01Pass = "Nhanvien@123";
        public const string Nv01Name = "Nguyễn Văn An";
        public const string Nv01Phone = "0911111111";

        public const string Nv02Email = "nv02@domixi.vn";
        public const string Nv02Pass = "Nhanvien@123";
        public const string Nv02Name = "Nhân viên 02";
        public const string Nv02Phone = "0922222222";

        public const string Nv03Email = "nv03@domixi.vn";
        public const string Nv03Pass = "Nhanvien@123";
        public const string Nv03Name = "Nhân viên 03";
        public const string Nv03Phone = "0933333330";

        // Loại đồ uống
        public const string CatCoffee = "Cà phê";
        public const string CatTea = "Trà";
        public const string CatSmoothie = "Sinh tố";
        public const string CatTemp = "Loại tạm";

        // Đồ uống
        public const string DrinkMilkCoffee = "Cà phê sữa";
        public const int PriceMilkCoffee = 29000;

        public const string DrinkBlackCoffee = "Cà phê đen";
        public const int PriceBlackCoffee = 25000;

        public const string DrinkPeachTea = "Trà đào";
        public const int PricePeachTea = 35000;

        public const string DrinkAvocadoSmoothie = "Sinh tố bơ";
        public const int PriceAvocadoSmoothie = 45000;

        // Quy tắc tích điểm
        public const int SpendPerPoint = 10000;
        public const int PointValue = 1000;
        public const int MinRedeemPts = 10;
        public const int MaxRedeemPct = 50;

        // Khuyến mãi
        public const string PromoKm10Code = "KM10";
        public const string PromoKm10Name = "Giảm 10% tối đa 20k";
        public const string PromoKm5kCode = "KM5K";
        public const string PromoKm5kName = "Giảm 5.000đ";
        public const string PromoKmOldCode = "KMOLD";
        public const string PromoKmOldName = "Khuyến mãi đã hết hạn";

        // Ca làm việc
        public const string ShiftMorning = "Sáng";
        public const string ShiftAfternoon = "Chiều";

        // Hội viên
        public const string Hv1Name = "Nguyễn Văn A";
        public const string Hv1Phone = "0901234567";
        public const string Hv1Email = "a@gmail.com";
        public const string Hv1Birthday = "2000-01-01";

        public const string Hv2Name = "Trần Thị B";
        public const string Hv2Phone = "0912345678";

        public const string Hv3Name = "Lê Văn C";
        public const string Hv3Phone = "0933333333";

        public const string Hv4Name = "Hội viên Chưa GD";
        public const string Hv4Phone = "0944444444";
    }
}
