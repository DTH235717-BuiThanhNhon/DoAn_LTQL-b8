-- ==============================
-- RESET DATABASE (KHÔNG LỖI TRÙNG)
-- ==============================
USE master;
GO

IF DB_ID('QuanLyBanHang') IS NOT NULL
BEGIN
    ALTER DATABASE QuanLyBanHang SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyBanHang;
END
GO

CREATE DATABASE QuanLyBanHang;
GO

USE QuanLyBanHang;
GO

-- ==============================
-- NHÂN VIÊN
-- ==============================
CREATE TABLE NhanVien (
    ID INT IDENTITY PRIMARY KEY,
    HoVaTen NVARCHAR(255),
    DienThoai NVARCHAR(50),
    DiaChi NVARCHAR(255),
    TenDangNhap NVARCHAR(100) UNIQUE,
    MatKhau NVARCHAR(255),
    QuyenHan NVARCHAR(50)
);

-- ==============================
-- LOẠI SẢN PHẨM
-- ==============================
CREATE TABLE LoaiSanPham (
    ID INT IDENTITY PRIMARY KEY,
    TenLoai NVARCHAR(255)
);

-- ==============================
-- NHÀ CUNG CẤP
-- ==============================
CREATE TABLE NhaCungCap (
    MaNCC INT IDENTITY PRIMARY KEY,
    TenNCC NVARCHAR(255),
    DiaChi NVARCHAR(255),
    SoDienThoai NVARCHAR(50),
    TrangThai NVARCHAR(50)
);

-- ==============================
-- KHÁCH HÀNG
-- ==============================
CREATE TABLE KhachHang (
    ID INT IDENTITY PRIMARY KEY,
    HoVaTen NVARCHAR(255),
    DienThoai NVARCHAR(50),
    DiaChi NVARCHAR(255),
    LoaiKhachHang NVARCHAR(50),
    CongNo DECIMAL(18,2) DEFAULT 0
);

-- ==============================
-- SẢN PHẨM (FIX CASCADE)
-- ==============================
CREATE TABLE SanPham (
    ID INT IDENTITY PRIMARY KEY,
    TenSanPham NVARCHAR(255),
    DonGia DECIMAL(18,2),
    SoLuong INT,
    HinhAnh NVARCHAR(500),
    DonViTinh NVARCHAR(50),
    GiaNhap DECIMAL(18,2),
    MaLoai INT,
    MaNCC INT,
    HanSuDung DATETIME,

    FOREIGN KEY (MaLoai) REFERENCES LoaiSanPham(ID) ON DELETE CASCADE,
    FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC) ON DELETE NO ACTION
);

-- ==============================
-- HÓA ĐƠN
-- ==============================
CREATE TABLE HoaDon (
    ID INT IDENTITY PRIMARY KEY,
    MaNhanVien INT,
    MaKhachHang INT NULL,
    NgayLap DATETIME,
    ThanhTien DECIMAL(18,2),
    LoaiHoaDon NVARCHAR(50),
    ChietKhau DECIMAL(18,2),
    ThucThu DECIMAL(18,2),
    GhiChu NVARCHAR(500),

    FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(ID) ON DELETE NO ACTION,
    FOREIGN KEY (MaKhachHang) REFERENCES KhachHang(ID) ON DELETE NO ACTION
);
ALTER TABLE HoaDon ADD TienKhachTra DECIMAL(18,2);
-- ==============================
-- CHI TIẾT HÓA ĐƠN
-- ==============================
CREATE TABLE HoaDon_ChiTiet (
    ID INT IDENTITY PRIMARY KEY,
    MaHoaDon INT,
    MaSanPham INT,
    DonGiaBan DECIMAL(18,2),
    SoLuongBan INT,
    ThanhTien DECIMAL(18,2),

    FOREIGN KEY (MaHoaDon) REFERENCES HoaDon(ID) ON DELETE CASCADE,
    FOREIGN KEY (MaSanPham) REFERENCES SanPham(ID) ON DELETE NO ACTION
);

-- ==============================
-- PHIẾU NHẬP
-- ==============================
CREATE TABLE PhieuNhap (
    MaPhieu INT IDENTITY PRIMARY KEY,
    MaNCC INT,
    NgayNhap DATETIME,
    TongTien DECIMAL(18,2),

    FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC) ON DELETE CASCADE
);

-- ==============================
-- CHI TIẾT PHIẾU NHẬP
-- ==============================
CREATE TABLE PhieuNhap_ChiTiet (
    ID INT IDENTITY PRIMARY KEY,
    MaPhieu INT,
    MaSanPham INT,
    SoLuong INT,
    GiaNhap DECIMAL(18,2),
    ThanhTien DECIMAL(18,2),

    FOREIGN KEY (MaPhieu) REFERENCES PhieuNhap(MaPhieu) ON DELETE CASCADE,
    FOREIGN KEY (MaSanPham) REFERENCES SanPham(ID) ON DELETE NO ACTION
);

-- ==============================
-- TỒN KHO
-- ==============================
CREATE TABLE TonKho (
    ID INT IDENTITY PRIMARY KEY,
    MaSanPham INT UNIQUE,
    SoLuongTon INT,
    SoLuongToiThieu INT,
    GiaNhapGanNhat DECIMAL(18,2),
    NgayCapNhat DATETIME,

    FOREIGN KEY (MaSanPham) REFERENCES SanPham(ID) ON DELETE CASCADE
);

-- ==============================
-- HẠN SỬ DỤNG
-- ==============================
CREATE TABLE HanSuDung (
    ID INT IDENTITY PRIMARY KEY,
    MaSanPham INT,
    MaPhieu INT NULL,
    NgaySanXuat DATETIME,
    NgayHetHan DATETIME,
    SoLuongLo INT,

    FOREIGN KEY (MaSanPham) REFERENCES SanPham(ID) ON DELETE NO ACTION,
    FOREIGN KEY (MaPhieu) REFERENCES PhieuNhap(MaPhieu) ON DELETE NO ACTION
);

-- ==============================
-- CÔNG NỢ
-- ==============================
CREATE TABLE CongNo (
    ID INT IDENTITY PRIMARY KEY,
    LoaiNo NVARCHAR(50),
    MaKhachHang INT NULL,
    MaNCC INT NULL,
    HoVaTen NVARCHAR(255),
    DienThoai NVARCHAR(50),
    TongNo DECIMAL(18,2),
    DaThanhToan DECIMAL(18,2),
    ConLai DECIMAL(18,2),
    NgayCapNhat DATETIME,

    FOREIGN KEY (MaKhachHang) REFERENCES KhachHang(ID) ON DELETE NO ACTION,
    FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC) ON DELETE NO ACTION
);

-- ==============================
-- PHIẾU THU CHI
-- ==============================
CREATE TABLE PhieuThuChi (
    MaPhieu INT IDENTITY PRIMARY KEY,
    LoaiPhieu NVARCHAR(50),
    DoiTuong NVARCHAR(255),
    MaDoiTuong INT NULL,
    Ten NVARCHAR(255),
    SoTien DECIMAL(18,2),
    NoiDung NVARCHAR(500),
    NgayTao DATETIME,
    MaNhanVien INT NULL,

    FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(ID) ON DELETE NO ACTION
);

-- ==============================
-- DATA TEST LOGIN
-- ==============================
INSERT INTO NhanVien (HoVaTen, TenDangNhap, MatKhau, QuyenHan)
VALUES (N'Admin', 'admin', '123', N'Admin');

-- ==============================
-- DATA DEMO
-- ==============================
INSERT INTO LoaiSanPham (TenLoai)
VALUES (N'Đồ ăn'), (N'Nước uống');

INSERT INTO NhaCungCap (TenNCC, TrangThai)
VALUES (N'Coca Cola', N'Hoạt động');

INSERT INTO SanPham (TenSanPham, DonGia, SoLuong, GiaNhap, MaLoai, MaNCC)
VALUES (N'Coca Cola lon', 10000, 50, 8000, 2, 1);

INSERT INTO TonKho (MaSanPham, SoLuongTon, SoLuongToiThieu, GiaNhapGanNhat, NgayCapNhat)
VALUES (1, 50, 10, 150000, GETDATE());

PRINT N'✅ DATABASE OK - LOGIN: admin / 123';    