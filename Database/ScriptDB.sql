-- ============================================================================
-- BÀI 6.8: HỆ THỐNG QUẢN LÝ BÀN BIDA & DỊCH VỤ GIẢI TRÍ (BILLIARDS CLUB)
-- Sinh viên: Đỗ Việt Hoàng - MSV: 24810310199
-- Cơ sở dữ liệu: BilliardsDB (SQL Server)
-- ============================================================================

IF DB_ID(N'BilliardsDB') IS NULL
BEGIN
    CREATE DATABASE BilliardsDB;
END
GO

USE BilliardsDB;
GO

-- Xóa bảng cũ theo thứ tự khóa ngoại (nếu chạy lại script)
IF OBJECT_ID(N'dbo.ChiTietHoaDon', N'U') IS NOT NULL DROP TABLE dbo.ChiTietHoaDon;
IF OBJECT_ID(N'dbo.HoaDon', N'U') IS NOT NULL DROP TABLE dbo.HoaDon;
IF OBJECT_ID(N'dbo.MenuDichVu', N'U') IS NOT NULL DROP TABLE dbo.MenuDichVu;
IF OBJECT_ID(N'dbo.BanBida', N'U') IS NOT NULL DROP TABLE dbo.BanBida;
GO

-- ============================================================================
-- 1.1. Bảng BanBida (Danh sách bàn chơi)
-- ============================================================================
CREATE TABLE dbo.BanBida (
    MaBan       INT IDENTITY(1,1) PRIMARY KEY,
    TenBan      NVARCHAR(50) NOT NULL,
    LoaiBan     NVARCHAR(30) NOT NULL,
    GiaTheoGio  DECIMAL(18,2) NOT NULL CHECK (GiaTheoGio > 0),
    TrangThai   NVARCHAR(20) NOT NULL CONSTRAINT DF_BanBida_TrangThai DEFAULT N'Trống',
    CONSTRAINT CK_BanBida_TrangThai CHECK (TrangThai IN (N'Trống', N'Đang chơi', N'Bảo trì'))
);
GO

-- ============================================================================
-- 1.2. Bảng MenuDichVu (Đồ ăn, nước uống, phụ kiện)
-- ============================================================================
CREATE TABLE dbo.MenuDichVu (
    MaDV        INT IDENTITY(1,1) PRIMARY KEY,
    TenDV       NVARCHAR(100) NOT NULL,
    LoaiDV      NVARCHAR(30) NOT NULL,
    DonGia      DECIMAL(18,2) NOT NULL CHECK (DonGia >= 0),
    TonKho      INT NOT NULL CONSTRAINT DF_MenuDichVu_TonKho DEFAULT 0 CHECK (TonKho >= 0),
    CONSTRAINT CK_MenuDichVu_LoaiDV CHECK (LoaiDV IN (N'Đồ uống', N'Đồ ăn', N'Phụ kiện'))
);
GO

-- ============================================================================
-- 1.3. Bảng HoaDon (Hóa đơn tính tiền)
-- ============================================================================
CREATE TABLE dbo.HoaDon (
    MaHD        INT IDENTITY(1,1) PRIMARY KEY,
    MaBan       INT NOT NULL CONSTRAINT FK_HoaDon_BanBida FOREIGN KEY REFERENCES dbo.BanBida(MaBan),
    GioBatDau   DATETIME NOT NULL,
    GioKetThuc  DATETIME NULL,
    TienGioChoi DECIMAL(18,2) NOT NULL CONSTRAINT DF_HoaDon_TienGio DEFAULT 0,
    TienDichVu  DECIMAL(18,2) NOT NULL CONSTRAINT DF_HoaDon_TienDV DEFAULT 0,
    GiamGia     DECIMAL(18,2) NOT NULL CONSTRAINT DF_HoaDon_GiamGia DEFAULT 0,
    TrangThai   BIT NOT NULL CONSTRAINT DF_HoaDon_TrangThai DEFAULT 0 -- 0: Đang mở, 1: Đã thanh toán
);
GO

-- ============================================================================
-- 1.4. Bảng ChiTietHoaDon (Chi tiết dịch vụ gọi thêm)
-- ============================================================================
CREATE TABLE dbo.ChiTietHoaDon (
    MaHD        INT NOT NULL CONSTRAINT FK_CTHD_HoaDon FOREIGN KEY REFERENCES dbo.HoaDon(MaHD) ON DELETE CASCADE,
    MaDV        INT NOT NULL CONSTRAINT FK_CTHD_MenuDichVu FOREIGN KEY REFERENCES dbo.MenuDichVu(MaDV),
    SoLuong     INT NOT NULL CHECK (SoLuong > 0),
    DonGia      DECIMAL(18,2) NOT NULL CHECK (DonGia >= 0),
    CONSTRAINT PK_ChiTietHoaDon PRIMARY KEY (MaHD, MaDV)
);
GO

-- ============================================================================
-- 2. DỮ LIỆU MẪU (10 Bàn Bida, 12 Dịch vụ & Phụ kiện, Hóa đơn 7 ngày + Bàn đang chơi)
-- ============================================================================
INSERT INTO dbo.BanBida (TenBan, LoaiBan, GiaTheoGio, TrangThai) VALUES
(N'Bàn Lỗ 01',          N'Pool (Lỗ)',      60000,  N'Đang chơi'),
(N'Bàn Lỗ 02',          N'Pool (Lỗ)',      60000,  N'Trống'),
(N'Bàn Lỗ 03',          N'Pool (Lỗ)',      60000,  N'Đang chơi'),
(N'Bàn Lỗ 04',          N'Pool (Lỗ)',      60000,  N'Trống'),
(N'Bàn Carom 01',       N'Carom (Phăng)',  80000,  N'Đang chơi'),
(N'Bàn Carom 02',       N'Carom (Phăng)',  80000,  N'Trống'),
(N'Bàn Carom 03',       N'Carom (Phăng)',  80000,  N'Bảo trì'),
(N'Bàn Snooker VIP 01', N'Snooker',       120000,  N'Trống'),
(N'Bàn Snooker VIP 02', N'Snooker',       120000,  N'Trống');
GO

INSERT INTO dbo.MenuDichVu (TenDV, LoaiDV, DonGia, TonKho) VALUES
(N'Nước tăng lực Sting Dâu',     N'Đồ uống', 15000,  4),  -- Cảnh báo nguy hiểm (<= 5)
(N'Bò húc (RedBull Thái)',       N'Đồ uống', 18000,  7),  -- Sắp hết hàng (<= 10)
(N'Trà chanh mật ong',           N'Đồ uống', 20000, 35),
(N'Nước suối Aquafina',          N'Đồ uống', 10000, 48),
(N'Cà phê sữa đá',               N'Đồ uống', 25000, 22),
(N'Mì xào bò trứng',             N'Đồ ăn',   35000,  5),  -- Cảnh báo nguy hiểm (<= 5)
(N'Khoai tây chiên lắc phô mai', N'Đồ ăn',   30000,  8),  -- Sắp hết hàng (<= 10)
(N'Xúc xích Đức nướng',          N'Đồ ăn',   25000,  9),  -- Sắp hết hàng (<= 10)
(N'Khô gà lá chanh',             N'Đồ ăn',   35000, 26),
(N'Thuê gậy Carbon Pro',         N'Phụ kiện',50000, 12),  -- Phụ kiện: KHÔNG trừ tồn kho
(N'Găng tay thi đấu Bida',       N'Phụ kiện',20000, 30),  -- Phụ kiện: KHÔNG trừ tồn kho
(N'Phấn bida Master (lượt)',     N'Phụ kiện',10000, 50);  -- Phụ kiện: KHÔNG trừ tồn kho
GO

-- Hóa đơn lịch sử 7 ngày gần nhất (TrangThai = 1) để phục vụ frmStatistics
DECLARE @Today DATE = CAST(GETDATE() AS DATE);

INSERT INTO dbo.HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
-- 6 ngày trước
(1, DATEADD(HOUR, 9,  CAST(DATEADD(DAY, -6, @Today) AS DATETIME)), DATEADD(HOUR, 11, CAST(DATEADD(DAY, -6, @Today) AS DATETIME)), 120000,  85000,     0, 1),
(5, DATEADD(HOUR, 14, CAST(DATEADD(DAY, -6, @Today) AS DATETIME)), DATEADD(HOUR, 17, CAST(DATEADD(DAY, -6, @Today) AS DATETIME)), 240000, 145000, 20000, 1),
(8, DATEADD(HOUR, 19, CAST(DATEADD(DAY, -6, @Today) AS DATETIME)), DATEADD(HOUR, 22, CAST(DATEADD(DAY, -6, @Today) AS DATETIME)), 360000, 210000, 30000, 1),
-- 5 ngày trước
(2, DATEADD(HOUR, 10, CAST(DATEADD(DAY, -5, @Today) AS DATETIME)), DATEADD(HOUR, 12, CAST(DATEADD(DAY, -5, @Today) AS DATETIME)), 120000,  95000,     0, 1),
(3, DATEADD(HOUR, 15, CAST(DATEADD(DAY, -5, @Today) AS DATETIME)), DATEADD(HOUR, 18, CAST(DATEADD(DAY, -5, @Today) AS DATETIME)), 180000, 130000,     0, 1),
(6, DATEADD(HOUR, 19, CAST(DATEADD(DAY, -5, @Today) AS DATETIME)), DATEADD(HOUR, 22, CAST(DATEADD(DAY, -5, @Today) AS DATETIME)), 240000, 195000, 15000, 1),
(9, DATEADD(HOUR, 20, CAST(DATEADD(DAY, -5, @Today) AS DATETIME)), DATEADD(HOUR, 23, CAST(DATEADD(DAY, -5, @Today) AS DATETIME)), 360000, 255000, 25000, 1),
-- 4 ngày trước
(1, DATEADD(HOUR, 13, CAST(DATEADD(DAY, -4, @Today) AS DATETIME)), DATEADD(HOUR, 16, CAST(DATEADD(DAY, -4, @Today) AS DATETIME)), 180000, 140000,     0, 1),
(4, DATEADD(HOUR, 19, CAST(DATEADD(DAY, -4, @Today) AS DATETIME)), DATEADD(HOUR, 22, CAST(DATEADD(DAY, -4, @Today) AS DATETIME)), 180000, 165000, 10000, 1),
(5, DATEADD(HOUR, 20, CAST(DATEADD(DAY, -4, @Today) AS DATETIME)), DATEADD(HOUR, 23, CAST(DATEADD(DAY, -4, @Today) AS DATETIME)), 240000, 180000,     0, 1),
-- 3 ngày trước
(2, DATEADD(HOUR, 9,  CAST(DATEADD(DAY, -3, @Today) AS DATETIME)), DATEADD(HOUR, 11, CAST(DATEADD(DAY, -3, @Today) AS DATETIME)), 120000, 105000,     0, 1),
(5, DATEADD(HOUR, 15, CAST(DATEADD(DAY, -3, @Today) AS DATETIME)), DATEADD(HOUR, 18, CAST(DATEADD(DAY, -3, @Today) AS DATETIME)), 240000, 190000, 20000, 1),
(8, DATEADD(HOUR, 19, CAST(DATEADD(DAY, -3, @Today) AS DATETIME)), DATEADD(HOUR, 22, CAST(DATEADD(DAY, -3, @Today) AS DATETIME)), 360000, 240000,     0, 1),
(3, DATEADD(HOUR, 20, CAST(DATEADD(DAY, -3, @Today) AS DATETIME)), DATEADD(HOUR, 23, CAST(DATEADD(DAY, -3, @Today) AS DATETIME)), 180000, 155000,     0, 1),
-- 2 ngày trước
(1, DATEADD(HOUR, 14, CAST(DATEADD(DAY, -2, @Today) AS DATETIME)), DATEADD(HOUR, 17, CAST(DATEADD(DAY, -2, @Today) AS DATETIME)), 180000, 160000,     0, 1),
(6, DATEADD(HOUR, 18, CAST(DATEADD(DAY, -2, @Today) AS DATETIME)), DATEADD(HOUR, 21, CAST(DATEADD(DAY, -2, @Today) AS DATETIME)), 240000, 205000, 15000, 1),
(8, DATEADD(HOUR, 19, CAST(DATEADD(DAY, -2, @Today) AS DATETIME)), DATEADD(HOUR, 23, CAST(DATEADD(DAY, -2, @Today) AS DATETIME)), 480000, 315000, 40000, 1),
-- 1 ngày trước
(2, DATEADD(HOUR, 10, CAST(DATEADD(DAY, -1, @Today) AS DATETIME)), DATEADD(HOUR, 12, CAST(DATEADD(DAY, -1, @Today) AS DATETIME)), 120000, 115000,     0, 1),
(4, DATEADD(HOUR, 15, CAST(DATEADD(DAY, -1, @Today) AS DATETIME)), DATEADD(HOUR, 18, CAST(DATEADD(DAY, -1, @Today) AS DATETIME)), 180000, 170000,     0, 1),
(5, DATEADD(HOUR, 19, CAST(DATEADD(DAY, -1, @Today) AS DATETIME)), DATEADD(HOUR, 22, CAST(DATEADD(DAY, -1, @Today) AS DATETIME)), 240000, 220000, 20000, 1),
(9, DATEADD(HOUR, 20, CAST(DATEADD(DAY, -1, @Today) AS DATETIME)), DATEADD(HOUR, 23, CAST(DATEADD(DAY, -1, @Today) AS DATETIME)), 360000, 275000, 30000, 1),
-- Hôm nay (đã thanh toán buổi sáng/trưa)
(2, DATEADD(HOUR, 9,  CAST(@Today AS DATETIME)), DATEADD(HOUR, 11, CAST(@Today AS DATETIME)), 120000, 110000, 0, 1),
(6, DATEADD(HOUR, 13, CAST(@Today AS DATETIME)), DATEADD(HOUR, 15, CAST(@Today AS DATETIME)), 160000, 140000, 0, 1);

-- 3 hóa đơn đang mở (TrangThai = 0) tương ứng Bàn Lỗ 01, Bàn Lỗ 03, Bàn Carom 01
INSERT INTO dbo.HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
(1, DATEADD(MINUTE, -82, GETDATE()), NULL, 0, 165000, 0, 0),
(3, DATEADD(MINUTE, -47, GETDATE()), NULL, 0,  86000, 0, 0),
(5, DATEADD(MINUTE, -115, GETDATE()), NULL, 0, 148000, 0, 0);
GO

-- Chi tiết hóa đơn mẫu cho lịch sử (MaHD 1..23) + đang mở (MaHD 24..26)
INSERT INTO dbo.ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia) VALUES
(1, 1, 3, 15000), (1, 3, 2, 20000),
(2, 1, 4, 15000), (2, 6, 2, 35000), (2, 4, 1, 10000),
(3, 2, 4, 18000), (3, 6, 2, 35000), (3, 10, 1, 50000), (3, 4, 2, 10000),
(4, 1, 3, 15000), (4, 5, 2, 25000),
(5, 1, 4, 15000), (5, 7, 2, 30000), (5, 4, 1, 10000),
(6, 2, 5, 18000), (6, 6, 3, 35000),
(7, 1, 5, 15000), (7, 6, 3, 35000), (7, 10, 1, 50000), (7, 5, 1, 25000),
(8, 1, 4, 15000), (8, 3, 4, 20000),
(9, 2, 4, 18000), (9, 7, 2, 30000), (9, 1, 2, 15000),
(10, 1, 4, 15000), (10, 6, 2, 35000), (10, 10, 1, 50000),
(11, 3, 3, 20000), (11, 1, 3, 15000),
(12, 1, 4, 15000), (12, 6, 2, 35000), (12, 7, 2, 30000),
(13, 2, 5, 18000), (13, 6, 2, 35000), (13, 10, 1, 50000), (13, 7, 1, 30000),
(14, 1, 5, 15000), (14, 3, 4, 20000),
(15, 1, 4, 15000), (15, 5, 4, 25000),
(16, 2, 5, 18000), (16, 6, 2, 35000), (16, 1, 3, 15000),
(17, 1, 6, 15000), (17, 6, 3, 35000), (17, 10, 2, 50000), (17, 4, 2, 10000),
(18, 1, 3, 15000), (18, 6, 2, 35000),
(19, 3, 4, 20000), (19, 7, 3, 30000),
(20, 2, 5, 18000), (20, 6, 2, 35000), (20, 7, 2, 30000),
(21, 1, 8, 15000), (21, 6, 3, 35000), (21, 10, 1, 50000),
(22, 1, 4, 15000), (22, 5, 2, 25000),
(23, 2, 4, 18000), (23, 6, 2, 35000),
-- Đơn đang mở:
(24, 1, 3, 15000), (24, 6, 2, 35000), (24, 10, 1, 50000),
(25, 2, 2, 18000), (25, 5, 2, 25000),
(26, 2, 3, 18000), (26, 7, 2, 30000), (26, 11, 1, 20000), (26, 4, 1, 10000);
GO
