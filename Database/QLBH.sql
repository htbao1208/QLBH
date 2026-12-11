-- QLBH. Chạy toàn bộ tệp trong SSMS để tạo mới hoặc bổ sung cấu trúc còn thiếu.
-- Chỉ thêm dữ liệu mẫu khi chưa có các bảng nghiệp vụ.
-- Không chứa tài khoản đăng nhập, mật khẩu, mã khôi phục hoặc bản sao dữ liệu cục bộ.
USE [master];
GO
IF DB_ID(N'QLBH') IS NULL
    EXEC(N'CREATE DATABASE [QLBH];');
GO
USE [QLBH];
GO

SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;
SET XACT_ABORT ON;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @TaoDuLieuMau bit = CASE
        WHEN OBJECT_ID(N'dbo.LoaiSanPham', N'U') IS NULL
         AND OBJECT_ID(N'dbo.NhanVien', N'U') IS NULL
         AND OBJECT_ID(N'dbo.KhachHang', N'U') IS NULL
         AND OBJECT_ID(N'dbo.SanPham', N'U') IS NULL
         AND OBJECT_ID(N'dbo.HoaDon', N'U') IS NULL
         AND OBJECT_ID(N'dbo.ChiTietHoaDon', N'U') IS NULL
         AND OBJECT_ID(N'dbo.PhieuKho', N'U') IS NULL
         AND OBJECT_ID(N'dbo.ChiTietPhieuKho', N'U') IS NULL
         AND OBJECT_ID(N'dbo.TaiKhoan', N'U') IS NULL
         AND OBJECT_ID(N'dbo.ThietLap', N'U') IS NULL THEN 1
        ELSE 0
    END;

    IF OBJECT_ID(N'dbo.LoaiSanPham', N'U') IS NULL
        CREATE TABLE dbo.LoaiSanPham (
            MaLoai varchar(10) NOT NULL CONSTRAINT PK_LoaiSanPham PRIMARY KEY,
            TenLoai nvarchar(50) NULL
        );

    IF OBJECT_ID(N'dbo.NhanVien', N'U') IS NULL
        CREATE TABLE dbo.NhanVien (
            MaNV varchar(10) NOT NULL CONSTRAINT PK_NhanVien PRIMARY KEY,
            TenNV nvarchar(50) NOT NULL,
            GioiTinh bit NULL,
            DiaChi nvarchar(50) NULL,
            DienThoai varchar(15) NULL
        );

    IF OBJECT_ID(N'dbo.KhachHang', N'U') IS NULL
        CREATE TABLE dbo.KhachHang (
            MaKH varchar(10) NOT NULL CONSTRAINT PK_KhachHang PRIMARY KEY,
            TenKH nvarchar(50) NULL,
            DiaChi nvarchar(50) NULL,
            DienThoai varchar(15) NULL,
            Phai varchar(1) NULL
        );

    IF OBJECT_ID(N'dbo.SanPham', N'U') IS NULL
        CREATE TABLE dbo.SanPham (
            MaSP varchar(10) NOT NULL CONSTRAINT PK_SanPham PRIMARY KEY,
            TenSP nvarchar(50) NOT NULL,
            DVTinh nvarchar(50) NULL,
            DonGia int NULL,
            MaLoai varchar(10) NOT NULL CONSTRAINT FK_SanPham_LoaiSanPham REFERENCES dbo.LoaiSanPham(MaLoai)
        );

    IF OBJECT_ID(N'dbo.HoaDon', N'U') IS NULL
        CREATE TABLE dbo.HoaDon (
            MaHD varchar(10) NOT NULL CONSTRAINT PK_HoaDon PRIMARY KEY,
            MaKH varchar(10) NOT NULL CONSTRAINT FK_HoaDon_KhachHang REFERENCES dbo.KhachHang(MaKH),
            MaNV varchar(10) NOT NULL CONSTRAINT FK_HoaDon_NhanVien REFERENCES dbo.NhanVien(MaNV),
            NgayHD datetime NULL,
            NgayNhan datetime NULL,
            ThanhTien int NULL
        );

    IF OBJECT_ID(N'dbo.ChiTietHoaDon', N'U') IS NULL
        CREATE TABLE dbo.ChiTietHoaDon (
            MaHD varchar(10) NOT NULL CONSTRAINT FK_ChiTietHoaDon_HoaDon REFERENCES dbo.HoaDon(MaHD),
            MaSP varchar(10) NOT NULL CONSTRAINT FK_ChiTietHoaDon_SanPham REFERENCES dbo.SanPham(MaSP),
            SoLuong int NULL,
            GiaBan int NULL,
            CONSTRAINT PK_ChiTietHoaDon PRIMARY KEY (MaHD, MaSP)
        );

    IF OBJECT_ID(N'dbo.ThietLap', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.ThietLap (
            Id tinyint NOT NULL CONSTRAINT PK_ThietLap PRIMARY KEY CONSTRAINT CK_ThietLap_Id CHECK (Id = 1),
            TenCuaHang nvarchar(100) NOT NULL,
            DiaChi nvarchar(150) NOT NULL,
            DienThoai varchar(20) NOT NULL,
            CanhBaoTon int NOT NULL CONSTRAINT CK_ThietLap_CanhBao CHECK (CanhBaoTon >= 0),
            Logo varbinary(max) NULL,
            TenTepLogo nvarchar(255) NULL
        );

        INSERT dbo.ThietLap (Id, TenCuaHang, DiaChi, DienThoai, CanhBaoTon)
            VALUES (1, N'Toybox', N'', '', 5);
    END
    ELSE
    BEGIN
        IF COL_LENGTH(N'dbo.ThietLap', N'Logo') IS NULL
            ALTER TABLE dbo.ThietLap ADD Logo varbinary(max) NULL;
        IF COL_LENGTH(N'dbo.ThietLap', N'TenTepLogo') IS NULL
            ALTER TABLE dbo.ThietLap ADD TenTepLogo nvarchar(255) NULL;
    END;

    IF OBJECT_ID(N'dbo.TaiKhoan', N'U') IS NULL
        CREATE TABLE dbo.TaiKhoan (
            TenDangNhap varchar(40) COLLATE Latin1_General_100_CI_AS NOT NULL CONSTRAINT PK_TaiKhoan PRIMARY KEY,
            MaNV varchar(10) NOT NULL CONSTRAINT UQ_TaiKhoan_MaNV UNIQUE
                CONSTRAINT FK_TaiKhoan_NhanVien REFERENCES dbo.NhanVien(MaNV),
            MatKhauHash binary(32) NOT NULL,
            Muoi binary(16) NOT NULL,
            KhoiPhucHash binary(32) NOT NULL,
            QuanTri bit NOT NULL,
            HoatDong bit NOT NULL CONSTRAINT DF_TaiKhoan_HoatDong DEFAULT (1),
            SoLanSai int NOT NULL CONSTRAINT DF_TaiKhoan_SoLanSai DEFAULT (0),
            KhoaDen datetime2(0) NULL,
            SaiKhoiPhuc int NOT NULL CONSTRAINT DF_TaiKhoan_SaiKhoiPhuc DEFAULT (0),
            KhoaKhoiPhucDen datetime2(0) NULL
        );

    IF OBJECT_ID(N'dbo.PhieuKho', N'U') IS NULL
        CREATE TABLE dbo.PhieuKho (
            Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_PhieuKho PRIMARY KEY,
            Loai char(1) NOT NULL,
            Ngay datetime2(0) NOT NULL,
            MaHD varchar(10) NULL CONSTRAINT FK_PhieuKho_HoaDon REFERENCES dbo.HoaDon(MaHD),
            MaNV varchar(10) NULL CONSTRAINT FK_PhieuKho_NhanVien REFERENCES dbo.NhanVien(MaNV),
            GhiChu nvarchar(200) NOT NULL CONSTRAINT DF_PhieuKho_GhiChu DEFAULT (N''),
            CONSTRAINT CK_PhieuKho_Loai CHECK ((Loai = 'N' AND MaHD IS NULL) OR (Loai = 'X' AND MaHD IS NOT NULL))
        );

    IF OBJECT_ID(N'dbo.ChiTietPhieuKho', N'U') IS NULL
        CREATE TABLE dbo.ChiTietPhieuKho (
            PhieuId int NOT NULL CONSTRAINT FK_ChiTietPhieuKho_PhieuKho REFERENCES dbo.PhieuKho(Id) ON DELETE CASCADE,
            MaSP varchar(10) NOT NULL CONSTRAINT FK_ChiTietPhieuKho_SanPham REFERENCES dbo.SanPham(MaSP),
            SoLuong int NOT NULL CONSTRAINT CK_ChiTietPhieuKho_SoLuong CHECK (SoLuong > 0),
            DonGia int NOT NULL CONSTRAINT CK_ChiTietPhieuKho_DonGia CHECK (DonGia >= 0),
            CONSTRAINT PK_ChiTietPhieuKho PRIMARY KEY (PhieuId, MaSP)
        );

    IF NOT EXISTS (SELECT 1 FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.PhieuKho') AND name = N'UX_PhieuKho_MaHD')
        CREATE UNIQUE INDEX UX_PhieuKho_MaHD ON dbo.PhieuKho(MaHD) WHERE MaHD IS NOT NULL;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.ChiTietPhieuKho') AND name = N'IX_ChiTietPhieuKho_MaSP')
        CREATE INDEX IX_ChiTietPhieuKho_MaSP ON dbo.ChiTietPhieuKho(MaSP) INCLUDE (SoLuong, DonGia);

    IF OBJECT_ID(N'dbo.vw_TonKho', N'V') IS NULL
        EXEC(N'CREATE VIEW dbo.vw_TonKho AS
            SELECT sp.MaSP,
                COALESCE(SUM(CASE
                    WHEN p.Loai = ''N'' THEN CONVERT(bigint, ct.SoLuong)
                    WHEN p.Loai = ''X'' THEN -CONVERT(bigint, ct.SoLuong)
                    ELSE CONVERT(bigint, 0)
                END), 0) AS TonKho
            FROM dbo.SanPham AS sp
            LEFT JOIN dbo.ChiTietPhieuKho AS ct ON ct.MaSP = sp.MaSP
            LEFT JOIN dbo.PhieuKho AS p ON p.Id = ct.PhieuId
            GROUP BY sp.MaSP;');

    IF @TaoDuLieuMau = 1
    BEGIN
        INSERT [dbo].[LoaiSanPham] ([MaLoai], [TenLoai]) VALUES (N'L001', N'Thời trang');
        INSERT [dbo].[LoaiSanPham] ([MaLoai], [TenLoai]) VALUES (N'L002', N'Báo');
        INSERT [dbo].[LoaiSanPham] ([MaLoai], [TenLoai]) VALUES (N'L003', N'Sách');
        INSERT [dbo].[LoaiSanPham] ([MaLoai], [TenLoai]) VALUES (N'L004', N'Đồ công nghệ');

        INSERT [dbo].[NhanVien] ([MaNV], [TenNV], [GioiTinh], [DiaChi], [DienThoai]) VALUES (N'NV001', N'Phung', 0, N'HCM', N'8888');
        INSERT [dbo].[NhanVien] ([MaNV], [TenNV], [GioiTinh], [DiaChi], [DienThoai]) VALUES (N'NV002', N'Tram', 0, N'Binh Dinh', N'9999');
        INSERT [dbo].[NhanVien] ([MaNV], [TenNV], [GioiTinh], [DiaChi], [DienThoai]) VALUES (N'NV003', N'Trung', 1, N'Bac Ninh', N'7777');
        INSERT [dbo].[NhanVien] ([MaNV], [TenNV], [GioiTinh], [DiaChi], [DienThoai]) VALUES (N'NV004', N'Trinh', 0, N'Binh Dinh', N'6666');
        INSERT [dbo].[NhanVien] ([MaNV], [TenNV], [GioiTinh], [DiaChi], [DienThoai]) VALUES (N'NV005', N'Thuy', 0, N'Quang Nam', N'1234');

        INSERT [dbo].[KhachHang] ([MaKH], [TenKH], [DiaChi], [DienThoai], [Phai]) VALUES (N'KH00001', N'Le Huu Thanh Tung', N'HCM', N'0909111334', N'M');
        INSERT [dbo].[KhachHang] ([MaKH], [TenKH], [DiaChi], [DienThoai], [Phai]) VALUES (N'KH00002', N'Nguyen Nhu Quynh', N'Binh Dinh', N'0909888777', N'F');
        INSERT [dbo].[KhachHang] ([MaKH], [TenKH], [DiaChi], [DienThoai], [Phai]) VALUES (N'KH00003', N'Vo Nguyen Hoai Linh', N'Binh Dinh', N'0878456876', N'M');
        INSERT [dbo].[KhachHang] ([MaKH], [TenKH], [DiaChi], [DienThoai], [Phai]) VALUES (N'KH00004', N'Nguyen Do Ai Linh', N'Binh Dinh', N'0989076567', N'F');
        INSERT [dbo].[KhachHang] ([MaKH], [TenKH], [DiaChi], [DienThoai], [Phai]) VALUES (N'KH00005', N'Nguyen Tan Hao', N'Quang Nam', N'0123546789', N'M');

        INSERT [dbo].[SanPham] ([MaSP], [TenSP], [DVTinh], [DonGia], [MaLoai]) VALUES (N'SP001', N'Giáo trình Tin học đại cương', N'quyển', 45000, N'L003');
        INSERT [dbo].[SanPham] ([MaSP], [TenSP], [DVTinh], [DonGia], [MaLoai]) VALUES (N'SP002', N'Giáo trình C# toàn tập', N'quyển', 70000, N'L003');
        INSERT [dbo].[SanPham] ([MaSP], [TenSP], [DVTinh], [DonGia], [MaLoai]) VALUES (N'SP003', N'Thiết kế Web chuyên nghiệp', N'quyển', 30000, N'L003');
        INSERT [dbo].[SanPham] ([MaSP], [TenSP], [DVTinh], [DonGia], [MaLoai]) VALUES (N'SP004', N'Áo thun 3 lỗ', N'cái', 50000, N'L001');
        INSERT [dbo].[SanPham] ([MaSP], [TenSP], [DVTinh], [DonGia], [MaLoai]) VALUES (N'SP005', N'Quần Jean', N'cái', 200000, N'L001');
        INSERT [dbo].[SanPham] ([MaSP], [TenSP], [DVTinh], [DonGia], [MaLoai]) VALUES (N'SP006', N'Giáo trình OOP1', N'quyển', 40000, N'L003');
        INSERT [dbo].[SanPham] ([MaSP], [TenSP], [DVTinh], [DonGia], [MaLoai]) VALUES (N'SP007', N'Giáo trình OOP2', N'quyển', 50000, N'L003');
        INSERT [dbo].[SanPham] ([MaSP], [TenSP], [DVTinh], [DonGia], [MaLoai]) VALUES (N'SP008', N'Giáo trình Kế toán', N'quyển', 45000, N'L003');
        INSERT [dbo].[SanPham] ([MaSP], [TenSP], [DVTinh], [DonGia], [MaLoai]) VALUES (N'SP009', N'Iphone 4s', N'cái', 4500000, N'L004');
        INSERT [dbo].[SanPham] ([MaSP], [TenSP], [DVTinh], [DonGia], [MaLoai]) VALUES (N'SP010', N'Iphone 5', N'cái', 8000000, N'L004');
        INSERT [dbo].[SanPham] ([MaSP], [TenSP], [DVTinh], [DonGia], [MaLoai]) VALUES (N'SP011', N'Iphone 5s', N'cái', 11000000, N'L004');
        INSERT [dbo].[SanPham] ([MaSP], [TenSP], [DVTinh], [DonGia], [MaLoai]) VALUES (N'SP012', N'Máy tính bảng S', N'cái', 7000000, N'L004');

        INSERT [dbo].[HoaDon] ([MaHD], [MaKH], [MaNV], [NgayHD], [NgayNhan], [ThanhTien]) VALUES (N'HD00001', N'KH00001', N'NV003', CAST(N'2023-10-12T00:00:00.000' AS DateTime), NULL, NULL);
        INSERT [dbo].[HoaDon] ([MaHD], [MaKH], [MaNV], [NgayHD], [NgayNhan], [ThanhTien]) VALUES (N'HD00002', N'KH00001', N'NV002', CAST(N'2023-10-15T00:00:00.000' AS DateTime), NULL, NULL);
        INSERT [dbo].[HoaDon] ([MaHD], [MaKH], [MaNV], [NgayHD], [NgayNhan], [ThanhTien]) VALUES (N'HD00003', N'KH00002', N'NV002', CAST(N'2023-11-01T00:00:00.000' AS DateTime), NULL, NULL);
        INSERT [dbo].[HoaDon] ([MaHD], [MaKH], [MaNV], [NgayHD], [NgayNhan], [ThanhTien]) VALUES (N'HD00004', N'KH00001', N'NV005', CAST(N'2023-11-14T00:00:00.000' AS DateTime), NULL, NULL);
        INSERT [dbo].[HoaDon] ([MaHD], [MaKH], [MaNV], [NgayHD], [NgayNhan], [ThanhTien]) VALUES (N'HD00005', N'KH00003', N'NV005', CAST(N'2023-11-20T00:00:00.000' AS DateTime), NULL, NULL);

        INSERT [dbo].[ChiTietHoaDon] ([MaHD], [MaSP], [SoLuong], [GiaBan]) VALUES (N'HD00001', N'SP001', 1, 50000);
        INSERT [dbo].[ChiTietHoaDon] ([MaHD], [MaSP], [SoLuong], [GiaBan]) VALUES (N'HD00001', N'SP002', 2, 65000);
        INSERT [dbo].[ChiTietHoaDon] ([MaHD], [MaSP], [SoLuong], [GiaBan]) VALUES (N'HD00002', N'SP001', 1, 50000);
        INSERT [dbo].[ChiTietHoaDon] ([MaHD], [MaSP], [SoLuong], [GiaBan]) VALUES (N'HD00002', N'SP007', 10, 55000);
        INSERT [dbo].[ChiTietHoaDon] ([MaHD], [MaSP], [SoLuong], [GiaBan]) VALUES (N'HD00002', N'SP009', 5, 4500000);
        INSERT [dbo].[ChiTietHoaDon] ([MaHD], [MaSP], [SoLuong], [GiaBan]) VALUES (N'HD00003', N'SP012', 2, 7000000);
        INSERT [dbo].[ChiTietHoaDon] ([MaHD], [MaSP], [SoLuong], [GiaBan]) VALUES (N'HD00004', N'SP012', 1, 7000000);
        INSERT [dbo].[ChiTietHoaDon] ([MaHD], [MaSP], [SoLuong], [GiaBan]) VALUES (N'HD00005', N'SP011', 2, 12000000);

        INSERT dbo.PhieuKho (Loai, Ngay, GhiChu)
            VALUES ('N', '2023-10-01T08:00:00', N'Nhập tồn đầu kỳ cho dữ liệu mẫu');

        DECLARE @PhieuMoKho int = CONVERT(int, SCOPE_IDENTITY());

        INSERT dbo.ChiTietPhieuKho (PhieuId, MaSP, SoLuong, DonGia)
            SELECT @PhieuMoKho, MaSP, 40, COALESCE(DonGia, 0)
            FROM dbo.SanPham;

        INSERT dbo.PhieuKho (Loai, Ngay, MaHD, MaNV, GhiChu)
            SELECT 'X', COALESCE(NgayHD, SYSDATETIME()), MaHD, MaNV, N'Xuất theo hóa đơn mẫu'
            FROM dbo.HoaDon;

        INSERT dbo.ChiTietPhieuKho (PhieuId, MaSP, SoLuong, DonGia)
            SELECT p.Id, ct.MaSP, ct.SoLuong, COALESCE(ct.GiaBan, 0)
            FROM dbo.ChiTietHoaDon AS ct
            INNER JOIN dbo.PhieuKho AS p ON p.MaHD = ct.MaHD
            WHERE ct.SoLuong > 0;

        UPDATE hd SET ThanhTien = totals.Tong
        FROM dbo.HoaDon AS hd
        CROSS APPLY (
            SELECT SUM(ct.SoLuong * ct.GiaBan) AS Tong
            FROM dbo.ChiTietHoaDon AS ct
            WHERE ct.MaHD = hd.MaHD
        ) AS totals;
    END;

    COMMIT TRANSACTION;
    PRINT N'Đã cập nhật cấu trúc QLBH.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
