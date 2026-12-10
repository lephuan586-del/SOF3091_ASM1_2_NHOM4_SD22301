/* =====================================================================
   SCRIPT KHỞI TẠO & RESET CSDL KIỂM THỬ TỰ ĐỘNG: QuanLyQuanCafeDB_Test
   Connection string:
   Server=(localdb)\MSSQLLocalDB;Database=QuanLyQuanCafeDB_Test;Trusted_Connection=True;TrustServerCertificate=True;
   Lưu ý: KHÔNG chạm tới CSDL thật QuanLyQuanCafeDB.
   ===================================================================== */

USE master;
GO

IF DB_ID(N'QuanLyQuanCafeDB_Test') IS NOT NULL
BEGIN
    ALTER DATABASE QuanLyQuanCafeDB_Test SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyQuanCafeDB_Test;
END
GO

CREATE DATABASE QuanLyQuanCafeDB_Test;
GO

USE QuanLyQuanCafeDB_Test;
GO

-- 1. Loại đồ uống (UC09)
CREATE TABLE categories (
    id          INT PRIMARY KEY IDENTITY,
    name        NVARCHAR(250) NOT NULL UNIQUE,
    description NVARCHAR(250) NULL,
    active      BIT NOT NULL DEFAULT 1
);
GO

-- 2. Đồ uống (UC10)
CREATE TABLE drinks (
    id          INT PRIMARY KEY IDENTITY,
    category_id INT NOT NULL FOREIGN KEY REFERENCES categories(id),
    name        NVARCHAR(250) NOT NULL,
    price       INT NOT NULL CHECK (price > 0),
    image       NVARCHAR(500) NULL,
    description NVARCHAR(MAX) NULL,
    active      BIT NOT NULL DEFAULT 1
);
GO

-- 3. Người dùng: Nhân viên + Quản lý (UC01, UC02, UC03, UC04, UC11)
CREATE TABLE users (
    id               INT PRIMARY KEY IDENTITY,
    email            VARCHAR(100) NOT NULL UNIQUE,
    password         VARCHAR(255) NOT NULL,
    full_name        NVARCHAR(100) NOT NULL,
    phone            VARCHAR(10) NOT NULL UNIQUE,
    role             BIT NOT NULL,
    active           BIT NOT NULL DEFAULT 1,
    reset_code       VARCHAR(10) NULL,
    reset_expired_at DATETIME NULL
);
GO

-- 4. Thẻ gắn với phiếu bán hàng (UC05)
CREATE TABLE cards (
    id     INT PRIMARY KEY IDENTITY,
    code   INT NOT NULL UNIQUE,
    status BIT NOT NULL DEFAULT 1
);
GO

-- 5. Hội viên (UC14, UC15, UC16, UC17, UC18, UC20)
CREATE TABLE members (
    id          INT PRIMARY KEY IDENTITY,
    code        VARCHAR(10) NOT NULL UNIQUE,
    full_name   NVARCHAR(100) NOT NULL,
    phone       VARCHAR(10) NOT NULL UNIQUE,
    email       VARCHAR(100) NULL,
    birthday    DATE NULL,
    points      INT NOT NULL DEFAULT 0,
    total_spent INT NOT NULL DEFAULT 0,
    joined_at   DATETIME NOT NULL DEFAULT GETDATE(),
    consent_at  DATETIME NOT NULL DEFAULT GETDATE(),
    active      BIT NOT NULL DEFAULT 1,
    CONSTRAINT CK_members_points CHECK (points >= 0)
);
GO

-- 6. Quy tắc tích điểm (UC19)
CREATE TABLE point_rules (
    id              INT PRIMARY KEY IDENTITY,
    spend_per_point INT NOT NULL CHECK (spend_per_point > 0),
    point_value     INT NOT NULL CHECK (point_value > 0),
    min_redeem_pts  INT NOT NULL,
    max_redeem_pct  INT NOT NULL,
    updated_at      DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT CK_point_rules_min CHECK (min_redeem_pts >= 0),
    CONSTRAINT CK_point_rules_pct CHECK (max_redeem_pct BETWEEN 1 AND 100)
);
GO

-- 7. Khuyến mãi (UC25)
CREATE TABLE promotions (
    id             INT PRIMARY KEY IDENTITY,
    code           VARCHAR(20) NOT NULL UNIQUE,
    name           NVARCHAR(100) NOT NULL,
    discount_type  VARCHAR(10) NOT NULL,
    discount_value INT NOT NULL CHECK (discount_value > 0),
    min_order      INT NOT NULL DEFAULT 0,
    max_discount   INT NULL,
    start_date     DATETIME NOT NULL,
    end_date       DATETIME NOT NULL,
    active         BIT NOT NULL DEFAULT 1,
    CONSTRAINT CK_promotions_type  CHECK (discount_type IN ('PERCENT', 'AMOUNT')),
    CONSTRAINT CK_promotions_pct   CHECK (discount_type <> 'PERCENT' OR discount_value <= 100),
    CONSTRAINT CK_promotions_dates CHECK (end_date > start_date)
);
GO

-- 8. Ca làm việc (UC26)
CREATE TABLE shifts (
    id         INT PRIMARY KEY IDENTITY,
    name       NVARCHAR(50) NOT NULL UNIQUE,
    start_time TIME NOT NULL,
    end_time   TIME NOT NULL,
    active     BIT NOT NULL DEFAULT 1,
    CONSTRAINT CK_shifts_time CHECK (end_time > start_time)
);
GO

-- 9. Phiếu bán hàng / Hóa đơn (UC05, UC06, UC07, UC08, UC12, UC13)
CREATE TABLE bills (
    id              INT PRIMARY KEY IDENTITY,
    user_id         INT NOT NULL FOREIGN KEY REFERENCES users(id),
    card_id         INT NULL FOREIGN KEY REFERENCES cards(id),
    code            VARCHAR(10) NOT NULL UNIQUE,
    created_at      DATETIME NOT NULL DEFAULT GETDATE(),
    total           INT NOT NULL DEFAULT 0,
    status          VARCHAR(10) NOT NULL DEFAULT 'PENDING',
    cancel_reason   NVARCHAR(250) NULL,
    subtotal        INT NOT NULL CONSTRAINT DF_bills_subtotal DEFAULT 0,
    discount_amount INT NOT NULL CONSTRAINT DF_bills_discount DEFAULT 0,
    points_used     INT NOT NULL CONSTRAINT DF_bills_points_used DEFAULT 0,
    points_earned   INT NOT NULL CONSTRAINT DF_bills_points_earned DEFAULT 0,
    payment_method  VARCHAR(10) NULL,
    cash_received   INT NULL,
    member_id       INT NULL CONSTRAINT FK_bills_members    FOREIGN KEY REFERENCES members(id),
    promotion_id    INT NULL CONSTRAINT FK_bills_promotions FOREIGN KEY REFERENCES promotions(id),
    CONSTRAINT CK_bills_status CHECK (status IN ('PENDING', 'PAID', 'CANCELLED')),
    CONSTRAINT CK_bills_payment_method CHECK (payment_method IN ('CASH', 'TRANSFER', 'CARD')),
    CONSTRAINT CK_bills_amounts CHECK (subtotal >= 0 AND discount_amount >= 0 AND points_used >= 0 AND points_earned >= 0)
);
GO

-- 10. Chi tiết phiếu bán hàng
CREATE TABLE bill_details (
    id          INT PRIMARY KEY IDENTITY,
    bill_id     INT NOT NULL FOREIGN KEY REFERENCES bills(id),
    drink_id    INT NOT NULL FOREIGN KEY REFERENCES drinks(id),
    quantity    INT NOT NULL CHECK (quantity > 0),
    price       INT NOT NULL,
    note        NVARCHAR(250) NULL,
    sugar_level INT NULL CONSTRAINT DF_bill_details_sugar DEFAULT 100,
    ice_level   VARCHAR(10) NULL CONSTRAINT DF_bill_details_ice DEFAULT 'NORMAL',
    CONSTRAINT CK_bill_details_sugar CHECK (sugar_level IN (0, 30, 50, 70, 100)),
    CONSTRAINT CK_bill_details_ice   CHECK (ice_level IN ('NONE', 'LESS', 'NORMAL', 'MORE'))
);
GO

-- 11. Lịch sử điểm
CREATE TABLE point_transactions (
    id         INT PRIMARY KEY IDENTITY,
    member_id  INT NOT NULL FOREIGN KEY REFERENCES members(id),
    bill_id    INT NULL FOREIGN KEY REFERENCES bills(id),
    points     INT NOT NULL,
    type       VARCHAR(10) NOT NULL,
    created_at DATETIME NOT NULL DEFAULT GETDATE(),
    note       NVARCHAR(250) NULL,
    CONSTRAINT CK_point_transactions_type CHECK (type IN ('EARN', 'REDEEM', 'REVERSE', 'ADJUST')),
    CONSTRAINT CK_point_transactions_adjust_note CHECK (type <> 'ADJUST' OR note IS NOT NULL)
);
GO

-- 12. Phân công ca làm việc
CREATE TABLE work_schedules (
    id        INT PRIMARY KEY IDENTITY,
    work_date DATE NOT NULL,
    shift_id  INT NOT NULL FOREIGN KEY REFERENCES shifts(id),
    user_id   INT NOT NULL FOREIGN KEY REFERENCES users(id),
    CONSTRAINT UQ_work_schedules UNIQUE (work_date, shift_id, user_id)
);
GO

/* =====================================================================
   SEED DỮ LIỆU BAN ĐẦU CHO KỊCH BẢN 202 TEST CASE
   - Tài khoản Quản lý chuẩn: quanly@domixi.vn / Quanly@123 (role = 1)
   - Tài khoản Nhân viên 1 (dùng ở Giai đoạn 1 trước khi UC11 chạy):
     nv01@domixi.vn / Nhanvien@123 (role = 0, phone = 0911111111)
     Lưu ý: Ở UC11 (TC-UC11-P01), nếu nv01 đã tồn tại từ GĐ1 thì kiểm tra hoặc tạo nv02,
     hoặc chỉ seed quanly@domixi.vn nếu GĐ1 dùng quanly/nv01.
     Theo Giai đoạn 1 (TC-UC01-P01) cần đăng nhập nv01@domixi.vn, nên seed sẵn
     quanly@domixi.vn và nv01@domixi.vn; ở TC-UC11-P01 sẽ xử lý tạo nv02 (và nv01 nếu chưa có).
   ===================================================================== */
INSERT INTO users (email, password, full_name, phone, role, active) VALUES
('quanly@domixi.vn', 'Quanly@123', N'Quản lý DoMixi', '0900000001', 1, 1),
('nv01@domixi.vn',   'Nhanvien@123', N'Nguyễn Văn An', '0911111111', 0, 1);
GO

INSERT INTO cards (code, status) VALUES
(1, 1), (2, 1), (3, 1), (4, 1), (5, 1),
(6, 1), (7, 1), (8, 1), (9, 1), (10, 1);
GO

INSERT INTO point_rules (spend_per_point, point_value, min_redeem_pts, max_redeem_pct, updated_at) VALUES
(10000, 1000, 10, 50, GETDATE());
GO
