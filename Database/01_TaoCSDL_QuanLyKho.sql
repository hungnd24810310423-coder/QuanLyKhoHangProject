/* ================================================================
   DE TAI: XAY DUNG PHAN MEM QUAN LY KHO HANG
   SQL Server - instance: DESKTOP-TSRKH98\SQLEXPRESS
   Database: QuanLyKhoDB
   Chay file nay trong SSMS bang tai khoan co quyen tao database.
   ================================================================ */
USE master;
GO
IF DB_ID(N'QuanLyKhoDB') IS NULL
BEGIN
    CREATE DATABASE QuanLyKhoDB;
END;
GO
USE QuanLyKhoDB;
GO

/* 1. Tai khoan dang nhap he thong */
IF OBJECT_ID(N'dbo.TaiKhoan', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TaiKhoan
    (
        TenDangNhap  VARCHAR(50) NOT NULL CONSTRAINT PK_TaiKhoan PRIMARY KEY,
        MatKhauHash  NVARCHAR(100) NOT NULL,
        Salt         NVARCHAR(100) NOT NULL,
        HoTen        NVARCHAR(100) NOT NULL,
        VaiTro       NVARCHAR(20) NOT NULL CONSTRAINT DF_TaiKhoan_VaiTro DEFAULT N'NhanVien',
        TrangThai    BIT NOT NULL CONSTRAINT DF_TaiKhoan_TrangThai DEFAULT 1,
        NgayTao      DATETIME2(0) NOT NULL CONSTRAINT DF_TaiKhoan_NgayTao DEFAULT SYSDATETIME(),
        CONSTRAINT CK_TaiKhoan_VaiTro CHECK (VaiTro IN (N'Admin', N'NhanVien'))
    );
END;
GO

/* 2. Nha cung cap */
IF OBJECT_ID(N'dbo.NhaCungCap', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.NhaCungCap
    (
        MaNCC       VARCHAR(20) NOT NULL CONSTRAINT PK_NhaCungCap PRIMARY KEY,
        TenNCC      NVARCHAR(150) NOT NULL,
        SDT         VARCHAR(20) NULL,
        Email       VARCHAR(120) NULL,
        DiaChi      NVARCHAR(250) NULL,
        TrangThai   BIT NOT NULL CONSTRAINT DF_NhaCungCap_TrangThai DEFAULT 1,
        NgayTao     DATETIME2(0) NOT NULL CONSTRAINT DF_NhaCungCap_NgayTao DEFAULT SYSDATETIME()
    );
END;
GO

/* 3. Vat tu / hang hoa trong kho */
IF OBJECT_ID(N'dbo.VatTu', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.VatTu
    (
        MaVT          VARCHAR(20) NOT NULL CONSTRAINT PK_VatTu PRIMARY KEY,
        TenVT         NVARCHAR(150) NOT NULL,
        DonViTinh     NVARCHAR(30) NOT NULL,
        DonGiaNhap    DECIMAL(18,2) NOT NULL CONSTRAINT DF_VatTu_DonGiaNhap DEFAULT 0,
        TonToiThieu   DECIMAL(18,2) NOT NULL CONSTRAINT DF_VatTu_TonToiThieu DEFAULT 0,
        TrangThai     BIT NOT NULL CONSTRAINT DF_VatTu_TrangThai DEFAULT 1,
        NgayTao       DATETIME2(0) NOT NULL CONSTRAINT DF_VatTu_NgayTao DEFAULT SYSDATETIME(),
        CONSTRAINT CK_VatTu_DonGia CHECK (DonGiaNhap >= 0),
        CONSTRAINT CK_VatTu_TonToiThieu CHECK (TonToiThieu >= 0)
    );
END;
GO

/* 4. Phieu nhap kho */
IF OBJECT_ID(N'dbo.PhieuNhap', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PhieuNhap
    (
        MaPN          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PhieuNhap PRIMARY KEY,
        MaNCC         VARCHAR(20) NOT NULL,
        TenDangNhap   VARCHAR(50) NOT NULL,
        NgayNhap      DATETIME2(0) NOT NULL CONSTRAINT DF_PhieuNhap_NgayNhap DEFAULT SYSDATETIME(),
        GhiChu        NVARCHAR(300) NULL,
        CONSTRAINT FK_PhieuNhap_NhaCungCap FOREIGN KEY (MaNCC) REFERENCES dbo.NhaCungCap(MaNCC),
        CONSTRAINT FK_PhieuNhap_TaiKhoan FOREIGN KEY (TenDangNhap) REFERENCES dbo.TaiKhoan(TenDangNhap)
    );
END;
GO

/* 5. Chi tiet phieu nhap */
IF OBJECT_ID(N'dbo.ChiTietPhieuNhap', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ChiTietPhieuNhap
    (
        MaPN       INT NOT NULL,
        MaVT       VARCHAR(20) NOT NULL,
        SoLuong    DECIMAL(18,2) NOT NULL,
        DonGia     DECIMAL(18,2) NOT NULL,
        CONSTRAINT PK_ChiTietPhieuNhap PRIMARY KEY (MaPN, MaVT),
        CONSTRAINT FK_CTPN_PhieuNhap FOREIGN KEY (MaPN) REFERENCES dbo.PhieuNhap(MaPN),
        CONSTRAINT FK_CTPN_VatTu FOREIGN KEY (MaVT) REFERENCES dbo.VatTu(MaVT),
        CONSTRAINT CK_CTPN_SoLuong CHECK (SoLuong > 0),
        CONSTRAINT CK_CTPN_DonGia CHECK (DonGia >= 0)
    );
END;
GO

/* 6. Phieu xuat kho */
IF OBJECT_ID(N'dbo.PhieuXuat', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PhieuXuat
    (
        MaPX          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PhieuXuat PRIMARY KEY,
        TenDangNhap   VARCHAR(50) NOT NULL,
        NgayXuat      DATETIME2(0) NOT NULL CONSTRAINT DF_PhieuXuat_NgayXuat DEFAULT SYSDATETIME(),
        NguoiNhan     NVARCHAR(150) NOT NULL,
        LyDo          NVARCHAR(300) NULL,
        CONSTRAINT FK_PhieuXuat_TaiKhoan FOREIGN KEY (TenDangNhap) REFERENCES dbo.TaiKhoan(TenDangNhap)
    );
END;
GO

/* 7. Chi tiet phieu xuat */
IF OBJECT_ID(N'dbo.ChiTietPhieuXuat', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ChiTietPhieuXuat
    (
        MaPX        INT NOT NULL,
        MaVT        VARCHAR(20) NOT NULL,
        SoLuong     DECIMAL(18,2) NOT NULL,
        DonGiaXuat  DECIMAL(18,2) NOT NULL CONSTRAINT DF_CTPX_DonGia DEFAULT 0,
        CONSTRAINT PK_ChiTietPhieuXuat PRIMARY KEY (MaPX, MaVT),
        CONSTRAINT FK_CTPX_PhieuXuat FOREIGN KEY (MaPX) REFERENCES dbo.PhieuXuat(MaPX),
        CONSTRAINT FK_CTPX_VatTu FOREIGN KEY (MaVT) REFERENCES dbo.VatTu(MaVT),
        CONSTRAINT CK_CTPX_SoLuong CHECK (SoLuong > 0),
        CONSTRAINT CK_CTPX_DonGia CHECK (DonGiaXuat >= 0)
    );
END;
GO

/* 8. View tinh ton kho tu phieu nhap - phieu xuat, khong can cap nhat tay */
CREATE OR ALTER VIEW dbo.vw_TonKho
AS
    SELECT  vt.MaVT,
            vt.TenVT,
            vt.DonViTinh,
            vt.DonGiaNhap,
            vt.TonToiThieu,
            vt.TrangThai,
            CAST(ISNULL(n.TongNhap, 0) - ISNULL(x.TongXuat, 0) AS DECIMAL(18,2)) AS TonKho
    FROM dbo.VatTu AS vt
    LEFT JOIN
    (
        SELECT MaVT, SUM(SoLuong) AS TongNhap
        FROM dbo.ChiTietPhieuNhap GROUP BY MaVT
    ) AS n ON n.MaVT = vt.MaVT
    LEFT JOIN
    (
        SELECT MaVT, SUM(SoLuong) AS TongXuat
        FROM dbo.ChiTietPhieuXuat GROUP BY MaVT
    ) AS x ON x.MaVT = vt.MaVT;
GO

/* 9. Index ho tro tim kiem va bao cao */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_PhieuNhap_NgayNhap' AND object_id = OBJECT_ID(N'dbo.PhieuNhap'))
    CREATE INDEX IX_PhieuNhap_NgayNhap ON dbo.PhieuNhap(NgayNhap);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_PhieuXuat_NgayXuat' AND object_id = OBJECT_ID(N'dbo.PhieuXuat'))
    CREATE INDEX IX_PhieuXuat_NgayXuat ON dbo.PhieuXuat(NgayXuat);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VatTu_TenVT' AND object_id = OBJECT_ID(N'dbo.VatTu'))
    CREATE INDEX IX_VatTu_TenVT ON dbo.VatTu(TenVT);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ChiTietPhieuNhap_MaVT' AND object_id = OBJECT_ID(N'dbo.ChiTietPhieuNhap'))
    CREATE INDEX IX_ChiTietPhieuNhap_MaVT ON dbo.ChiTietPhieuNhap(MaVT, MaPN) INCLUDE (SoLuong, DonGia);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ChiTietPhieuXuat_MaVT' AND object_id = OBJECT_ID(N'dbo.ChiTietPhieuXuat'))
    CREATE INDEX IX_ChiTietPhieuXuat_MaVT ON dbo.ChiTietPhieuXuat(MaVT, MaPX) INCLUDE (SoLuong, DonGiaXuat);
GO

/* 10. Tai khoan quan tri mac dinh
   Ten dang nhap: admin
   Mat khau: Admin@12345
   Mat khau duoc bam PBKDF2-SHA256 (150.000 vong), co salt rieng.
*/
IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE TenDangNhap = 'admin')
BEGIN
    INSERT INTO dbo.TaiKhoan(TenDangNhap, MatKhauHash, Salt, HoTen, VaiTro, TrangThai)
    VALUES
    (
        'admin',
        N'm9gWp8bbZlokrV03jQ7n5ZMmCkG5PvdL8B91tMT27M0=',
        N'7VJ/hDg1xxgJOzw+Cp1pOw==',
        N'Quản trị viên',
        N'Admin',
        1
    );
END;
GO

/* 11. Du lieu mau de mo giao dien va thu nghiem */
IF NOT EXISTS (SELECT 1 FROM dbo.NhaCungCap WHERE MaNCC = 'NCC001')
BEGIN
    INSERT INTO dbo.NhaCungCap(MaNCC, TenNCC, SDT, Email, DiaChi)
    VALUES
    ('NCC001', N'Công ty TNHH Thiết bị Minh Phát', '0901234567', 'minhphat@example.com', N'Hà Nội'),
    ('NCC002', N'Công ty Vật tư An Khang', '0912345678', 'ankhang@example.com', N'Bắc Ninh');
END;
GO
IF NOT EXISTS (SELECT 1 FROM dbo.VatTu WHERE MaVT = 'VT001')
BEGIN
    INSERT INTO dbo.VatTu(MaVT, TenVT, DonViTinh, DonGiaNhap, TonToiThieu)
    VALUES
    ('VT001', N'Giấy in A4', N'Ream', 68000, 10),
    ('VT002', N'Mực in laser', N'Hộp', 320000, 5),
    ('VT003', N'Bút bi xanh', N'Cây', 3500, 50),
    ('VT004', N'Ổ cứng SSD 512GB', N'Cái', 950000, 3);
END;
GO

/* Nhap ton dau ky thong qua phieu nhap de so ton duoc tinh nhat quan */
IF NOT EXISTS (SELECT 1 FROM dbo.PhieuNhap WHERE GhiChu = N'Phiếu nhập khởi tạo dữ liệu mẫu')
BEGIN
    DECLARE @MaPNMau INT;
    INSERT INTO dbo.PhieuNhap(MaNCC, TenDangNhap, NgayNhap, GhiChu)
    VALUES ('NCC001', 'admin', SYSDATETIME(), N'Phiếu nhập khởi tạo dữ liệu mẫu');
    SET @MaPNMau = SCOPE_IDENTITY();
    INSERT INTO dbo.ChiTietPhieuNhap(MaPN, MaVT, SoLuong, DonGia)
    VALUES
    (@MaPNMau, 'VT001', 100, 68000),
    (@MaPNMau, 'VT002', 20, 320000),
    (@MaPNMau, 'VT003', 300, 3500),
    (@MaPNMau, 'VT004', 10, 950000);
END;
GO

PRINT N'Đã tạo xong database QuanLyKhoDB và dữ liệu mẫu.';
PRINT N'Tài khoản mặc định: admin | Mật khẩu: Admin@12345';
GO
