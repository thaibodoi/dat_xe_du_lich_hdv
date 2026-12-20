-- =====================================================================
-- DATABASE: QLThueXeDuLich
-- DO AN MON LAP TRINH HUONG DICH VU - HE THONG THUE XE DU LICH
-- Instance mac dinh: localhost\SQLEXPRESS
-- =====================================================================

IF DB_ID(N'QLThueXeDuLich') IS NULL
BEGIN
    CREATE DATABASE QLThueXeDuLich;
END
GO

USE QLThueXeDuLich;
GO

-- 1. Bang LoaiXe
IF OBJECT_ID(N'dbo.LoaiXe', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LoaiXe (
        MaLoai  VARCHAR(20)   NOT NULL PRIMARY KEY,
        TenLoai NVARCHAR(100) NOT NULL,
        SoCho   INT           NOT NULL
    );
END
GO

-- 2. Bang XeDuLich
IF OBJECT_ID(N'dbo.XeDuLich', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.XeDuLich (
        MaXe        VARCHAR(20)   NOT NULL PRIMARY KEY,
        TenXe       NVARCHAR(150) NOT NULL,
        BienSo      VARCHAR(20)   NOT NULL UNIQUE,
        MaLoai      VARCHAR(20)   NOT NULL,
        GiaThueNgay DECIMAL(18,0) NOT NULL,
        TrangThai   NVARCHAR(50)  NOT NULL CONSTRAINT DF_XeDuLich_TrangThai DEFAULT N'SanSang',
        HinhAnh     NVARCHAR(500) NULL,
        MoTa        NVARCHAR(500) NULL,
        CONSTRAINT FK_XeDuLich_LoaiXe FOREIGN KEY (MaLoai) REFERENCES dbo.LoaiXe(MaLoai)
    );
END
GO

-- 3. Bang TaiKhoan (Mat khau demo '123456' luu dang SHA-256 hex)
IF OBJECT_ID(N'dbo.TaiKhoan', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TaiKhoan (
        TenDangNhap VARCHAR(50)   NOT NULL PRIMARY KEY,
        MatKhau     VARCHAR(255)  NOT NULL,
        HoTen       NVARCHAR(100) NOT NULL,
        SoDienThoai VARCHAR(15)   NOT NULL,
        Email       NVARCHAR(150) NULL,
        VaiTro      VARCHAR(20)   NOT NULL -- 'Admin' hoac 'KhachHang'
    );
END
GO

-- 4. Bang DonThueXe
IF OBJECT_ID(N'dbo.DonThueXe', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DonThueXe (
        MaDon        INT           IDENTITY(1,1) NOT NULL PRIMARY KEY,
        TenDangNhap  VARCHAR(50)   NOT NULL,
        MaXe         VARCHAR(20)   NOT NULL,
        NgayNhan     DATE          NOT NULL,
        NgayTra      DATE          NOT NULL,
        TongTien     DECIMAL(18,0) NOT NULL,
        DiaDiemDon   NVARCHAR(250) NOT NULL,
        GhiChu       NVARCHAR(300) NULL,
        TrangThaiDon NVARCHAR(50)  NOT NULL CONSTRAINT DF_DonThueXe_TrangThai DEFAULT N'ChoDuyet',
        NgayTao      DATETIME      NOT NULL CONSTRAINT DF_DonThueXe_NgayTao DEFAULT GETDATE(),
        CONSTRAINT FK_DonThueXe_TaiKhoan FOREIGN KEY (TenDangNhap) REFERENCES dbo.TaiKhoan(TenDangNhap),
        CONSTRAINT FK_DonThueXe_XeDuLich FOREIGN KEY (MaXe) REFERENCES dbo.XeDuLich(MaXe)
    );
END
GO

-- Thong tin hanh trinh. Don cu van giu nguyen du lieu.
IF COL_LENGTH(N'dbo.DonThueXe', N'DiaDiemDen') IS NULL
    ALTER TABLE dbo.DonThueXe ADD DiaDiemDen NVARCHAR(250) NULL;
IF COL_LENGTH(N'dbo.DonThueXe', N'GioDon') IS NULL
    ALTER TABLE dbo.DonThueXe ADD GioDon TIME(0) NULL;
IF COL_LENGTH(N'dbo.DonThueXe', N'SoKhach') IS NULL
    ALTER TABLE dbo.DonThueXe ADD SoKhach INT NULL;
IF COL_LENGTH(N'dbo.DonThueXe', N'SoDienThoaiLienHe') IS NULL
    ALTER TABLE dbo.DonThueXe ADD SoDienThoaiLienHe NVARCHAR(20) NULL;
GO

-- =====================================================================
-- DU LIEU MAU (Chi chen neu bang dang rong)
-- =====================================================================

IF NOT EXISTS (SELECT 1 FROM dbo.LoaiXe)
BEGIN
    INSERT INTO dbo.LoaiXe (MaLoai, TenLoai, SoCho) VALUES
    ('LX04', N'Xe 4 chỗ du lịch', 4),
    ('LX07', N'Xe 7 chỗ gia đình', 7),
    ('LX16', N'Xe 16 chỗ nhóm bạn', 16),
    ('LX29', N'Xe 29 chỗ đoàn vừa', 29),
    ('LX45', N'Xe 45 chỗ đoàn lớn', 45);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.XeDuLich)
BEGIN
    INSERT INTO dbo.XeDuLich (MaXe, TenXe, BienSo, MaLoai, GiaThueNgay, TrangThai, HinhAnh, MoTa) VALUES
    ('XE001', N'Toyota Vios 2024',       '51A-112.23', 'LX04', 750000,  N'SanSang', N'/images/xe/vios.jpg',     N'Số tự động, tiết kiệm xăng, điều hòa mát sâu'),
    ('XE002', N'Honda City RS 2024',     '51K-345.67', 'LX04', 850000,  N'SanSang', N'/images/xe/city.jpg',     N'Màn hình giải trí, camera lùi, cốp rộng'),
    ('XE003', N'Toyota Fortuner 2023',   '51H-678.90', 'LX07', 1200000, N'SanSang', N'/images/xe/fortuner.jpg', N'SUV 7 chỗ gầm cao, phù hợp đường đèo dốc'),
    ('XE004', N'Mitsubishi Xpander 2024','51G-223.44', 'LX07', 950000,  N'SanSang', N'/images/xe/xpander.jpg',  N'7 chỗ rộng rãi, êm ái cho gia đình'),
    ('XE005', N'Ford Transit 2023',      '51B-445.56', 'LX16', 1800000, N'SanSang', N'/images/xe/transit.jpg',  N'16 chỗ cửa lùa điện, kèm tài xế kinh nghiệm'),
    ('XE006', N'Hyundai Solati 2024',    '51B-778.89', 'LX16', 2100000, N'SanSang', N'/images/xe/solati.jpg',   N'Trần cao thoáng, ghế ngả êm, có Wifi'),
    ('XE007', N'Thaco Town 29 chỗ',      '51B-990.11', 'LX29', 3200000, N'SanSang', N'/images/xe/thaco29.jpg',  N'Hệ thống treo bầu hơi, micro hướng dẫn viên'),
    ('XE008', N'Hyundai Universe 45 chỗ','51B-556.67', 'LX45', 4500000, N'SanSang', N'/images/xe/universe.jpg', N'Khoang hành lý lớn, TV LED, chuyên tour dài ngày');
END
GO

-- SHA-256 cua chuoi '123456' = 8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92
IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan)
BEGIN
    INSERT INTO dbo.TaiKhoan (TenDangNhap, MatKhau, HoTen, SoDienThoai, Email, VaiTro) VALUES
    ('admin',   '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', N'Quản trị Nhà xe',  '0901000111', 'admin@thuexedulich.vn',  'Admin'),
    ('khach01', '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', N'Nguyễn Minh Tuấn', '0909123456', 'tuan.nguyen@gmail.com',  'KhachHang'),
    ('khach02', '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', N'Trần Thị Lan Anh', '0918654321', 'lananh.tran@gmail.com',  'KhachHang');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.DonThueXe)
BEGIN
    INSERT INTO dbo.DonThueXe (TenDangNhap, MaXe, NgayNhan, NgayTra, TongTien, DiaDiemDon, GhiChu, TrangThaiDon) VALUES
    ('khach01', 'XE003', DATEADD(DAY, 3, CAST(GETDATE() AS DATE)), DATEADD(DAY, 5, CAST(GETDATE() AS DATE)), 3600000, N'123 Nguyễn Văn Cừ, Q.5, TP.HCM', N'Đi Đà Lạt 3 ngày 2 đêm', N'ChoDuyet'),
    ('khach02', 'XE005', DATEADD(DAY, 7, CAST(GETDATE() AS DATE)), DATEADD(DAY, 8, CAST(GETDATE() AS DATE)), 3600000, N'Bến xe Miền Đông mới',         N'Đoàn công ty đi Vũng Tàu', N'DaDuyet'),
    ('khach01', 'XE001', DATEADD(DAY,-5, CAST(GETDATE() AS DATE)), DATEADD(DAY,-3, CAST(GETDATE() AS DATE)), 2250000, N'Sân bay Tân Sơn Nhất',          N'Đã thanh toán đủ',        N'HoanThanh');
END
GO
