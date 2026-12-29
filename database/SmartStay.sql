-- ============================================================================
-- HỆ THỐNG QUẢN LÝ ĐẶT PHÒNG KHÁCH SẠN & DỊCH VỤ LƯU TRÚ — SMARTSTAY MIS
-- Chuẩn hóa 3NF/BCNF • 10 Thực thể • Ràng buộc TPH • Covering Indexes • Seed Data
-- Tương thích: SQL Server / SQL Server Express / LocalDB ((localdb)\MSSQLLocalDB)
-- Chạy qua CLI: sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -f 65001 -i SmartStay.sql
-- ============================================================================

USE master;
GO

IF DB_ID(N'SmartStayDB') IS NOT NULL
BEGIN
    ALTER DATABASE SmartStayDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE SmartStayDB;
END
GO

CREATE DATABASE SmartStayDB;
GO

USE SmartStayDB;
GO

-- 1. Bảng Hạng phòng
CREATE TABLE dbo.HangPhong (
    MaHang           VARCHAR(10)   NOT NULL,
    TenHang          NVARCHAR(80)  NOT NULL,
    DonGiaDemNiemYet DECIMAL(18,0) NOT NULL,
    SucChuaToiDa     INT           NOT NULL,
    CONSTRAINT PK_HangPhong PRIMARY KEY (MaHang),
    CONSTRAINT UQ_HangPhong_TenHang UNIQUE (TenHang),
    CONSTRAINT CK_HangPhong_DonGia CHECK (DonGiaDemNiemYet > 0),
    CONSTRAINT CK_HangPhong_SucChua CHECK (SucChuaToiDa > 0)
);

-- 2. Bảng Phòng vật lý
CREATE TABLE dbo.Phong (
    SoPhong        VARCHAR(10) NOT NULL,
    Tang           INT         NOT NULL,
    MaHang         VARCHAR(10) NOT NULL,
    TrangThaiPhong VARCHAR(20) NOT NULL CONSTRAINT DF_Phong_TrangThai DEFAULT ('SAN_SANG'),
    CONSTRAINT PK_Phong PRIMARY KEY (SoPhong),
    CONSTRAINT FK_Phong_HangPhong FOREIGN KEY (MaHang) REFERENCES dbo.HangPhong(MaHang),
    CONSTRAINT CK_Phong_Tang CHECK (Tang > 0),
    CONSTRAINT CK_Phong_TrangThai CHECK (TrangThaiPhong IN ('SAN_SANG', 'BAO_TRI'))
);

-- 3. Bảng Khách hàng (Ánh xạ kế thừa đơn bảng TPH sang OOP)
CREATE TABLE dbo.KhachHang (
    MaKH            VARCHAR(10)   NOT NULL,
    HoTen           NVARCHAR(100) NOT NULL,
    CCCD_Passport   VARCHAR(20)   NOT NULL,
    SoDienThoai     VARCHAR(15)   NOT NULL,
    LoaiKhach       VARCHAR(15)   NOT NULL,
    HangThe         VARCHAR(15)   NULL,
    MaSoThueDN      VARCHAR(20)   NULL,
    TyLeChietKhauHD DECIMAL(4,2)  NULL,
    CONSTRAINT PK_KhachHang PRIMARY KEY (MaKH),
    CONSTRAINT UQ_KhachHang_CCCD UNIQUE (CCCD_Passport),
    CONSTRAINT CK_KhachHang_Loai CHECK (LoaiKhach IN ('STANDARD', 'MEMBER', 'CORPORATE')),
    CONSTRAINT CK_KhachHang_HangThe CHECK (HangThe IS NULL OR HangThe IN ('SILVER', 'GOLD', 'PLATINUM')),
    CONSTRAINT CK_KhachHang_TyLeHD CHECK (TyLeChietKhauHD IS NULL OR (TyLeChietKhauHD >= 0 AND TyLeChietKhauHD <= 50)),
    CONSTRAINT CK_KhachHang_TPH CHECK (
        (LoaiKhach = 'STANDARD'  AND HangThe IS NULL     AND MaSoThueDN IS NULL     AND TyLeChietKhauHD IS NULL) OR
        (LoaiKhach = 'MEMBER'    AND HangThe IS NOT NULL AND MaSoThueDN IS NULL     AND TyLeChietKhauHD IS NULL) OR
        (LoaiKhach = 'CORPORATE' AND HangThe IS NULL     AND MaSoThueDN IS NOT NULL AND TyLeChietKhauHD IS NOT NULL)
    )
);

-- 4. Bảng Nhân viên
CREATE TABLE dbo.NhanVien (
    MaNV        VARCHAR(10)   NOT NULL,
    HoTen       NVARCHAR(100) NOT NULL,
    VaiTro      VARCHAR(20)   NOT NULL,
    DangLamViec BIT           NOT NULL CONSTRAINT DF_NhanVien_Active DEFAULT (1),
    CONSTRAINT PK_NhanVien PRIMARY KEY (MaNV),
    CONSTRAINT CK_NhanVien_VaiTro CHECK (VaiTro IN ('LE_TAN', 'THU_NGAN', 'QUAN_LY'))
);

-- 5. Bảng Hợp đồng Đặt phòng (Master)
CREATE TABLE dbo.DatPhong (
    MaDP            VARCHAR(12)   NOT NULL,
    MaKH            VARCHAR(10)   NOT NULL,
    MaNVTao         VARCHAR(10)   NOT NULL,
    NgayTao         DATETIME2(0)  NOT NULL,
    NgayNhanDuKien  DATE          NOT NULL,
    NgayTraDuKien   DATE          NOT NULL,
    TienCocYeuCau   DECIMAL(18,0) NOT NULL CONSTRAINT DF_DatPhong_Coc DEFAULT (0),
    TyLeGiamGiaChot DECIMAL(5,2)  NOT NULL CONSTRAINT DF_DatPhong_Giam DEFAULT (0),
    TrangThaiDP     VARCHAR(20)   NOT NULL,
    CONSTRAINT PK_DatPhong PRIMARY KEY (MaDP),
    CONSTRAINT FK_DatPhong_KhachHang FOREIGN KEY (MaKH) REFERENCES dbo.KhachHang(MaKH),
    CONSTRAINT FK_DatPhong_NhanVienTao FOREIGN KEY (MaNVTao) REFERENCES dbo.NhanVien(MaNV),
    CONSTRAINT CK_DatPhong_Ngay CHECK (NgayTraDuKien > NgayNhanDuKien),
    CONSTRAINT CK_DatPhong_Coc CHECK (TienCocYeuCau >= 0),
    CONSTRAINT CK_DatPhong_Giam CHECK (TyLeGiamGiaChot >= 0 AND TyLeGiamGiaChot <= 100),
    CONSTRAINT CK_DatPhong_TrangThai CHECK (TrangThaiDP IN ('MOI_TAO', 'DA_XAC_NHAN', 'DANG_LUU_TRU', 'HOAN_TAT', 'DA_HUY'))
);

-- 6. Bảng Chi tiết Đặt phòng (Detail)
CREATE TABLE dbo.ChiTietDatPhong (
    MaCTDP           VARCHAR(12)   NOT NULL,
    MaDP             VARCHAR(12)   NOT NULL,
    SoPhong          VARCHAR(10)   NOT NULL,
    SoKhach          INT           NOT NULL,
    DonGiaDemChot    DECIMAL(18,0) NOT NULL,
    ThoiDiemCheckIn  DATETIME2(0)  NULL,
    ThoiDiemCheckOut DATETIME2(0)  NULL,
    DiemDanhGia      DECIMAL(3,1)  NULL,
    CONSTRAINT PK_ChiTietDatPhong PRIMARY KEY (MaCTDP),
    CONSTRAINT UQ_ChiTietDatPhong_DP_Phong UNIQUE (MaDP, SoPhong),
    CONSTRAINT FK_ChiTietDatPhong_DatPhong FOREIGN KEY (MaDP) REFERENCES dbo.DatPhong(MaDP),
    CONSTRAINT FK_ChiTietDatPhong_Phong FOREIGN KEY (SoPhong) REFERENCES dbo.Phong(SoPhong),
    CONSTRAINT CK_ChiTietDatPhong_SoKhach CHECK (SoKhach > 0),
    CONSTRAINT CK_ChiTietDatPhong_DonGia CHECK (DonGiaDemChot > 0),
    CONSTRAINT CK_ChiTietDatPhong_CheckInOut CHECK (
        ThoiDiemCheckOut IS NULL OR (ThoiDiemCheckIn IS NOT NULL AND ThoiDiemCheckOut > ThoiDiemCheckIn)
    ),
    CONSTRAINT CK_ChiTietDatPhong_Diem CHECK (
        DiemDanhGia IS NULL OR (DiemDanhGia >= 1.0 AND DiemDanhGia <= 10.0)
    )
);

-- 7. Bảng Nhóm Dịch vụ phụ trợ
CREATE TABLE dbo.NhomDichVu (
    MaNhomDV  VARCHAR(10)  NOT NULL,
    TenNhomDV NVARCHAR(80) NOT NULL,
    CONSTRAINT PK_NhomDichVu PRIMARY KEY (MaNhomDV),
    CONSTRAINT UQ_NhomDichVu_Ten UNIQUE (TenNhomDV)
);

-- 8. Bảng Dịch vụ phụ trợ
CREATE TABLE dbo.DichVu (
    MaDV          VARCHAR(10)   NOT NULL,
    TenDV         NVARCHAR(100) NOT NULL,
    DonViTinh     NVARCHAR(20)  NOT NULL,
    DonGiaNiemYet DECIMAL(18,0) NOT NULL,
    MaNhomDV      VARCHAR(10)   NOT NULL,
    CONSTRAINT PK_DichVu PRIMARY KEY (MaDV),
    CONSTRAINT FK_DichVu_NhomDichVu FOREIGN KEY (MaNhomDV) REFERENCES dbo.NhomDichVu(MaNhomDV),
    CONSTRAINT CK_DichVu_DonGia CHECK (DonGiaNiemYet > 0)
);

-- 9. Bảng Phiếu Sử dụng Dịch vụ theo phòng đang ở
CREATE TABLE dbo.SuDungDichVu (
    MaSD           VARCHAR(12)   NOT NULL,
    MaCTDP         VARCHAR(12)   NOT NULL,
    MaDV           VARCHAR(10)   NOT NULL,
    ThoiDiemSuDung DATETIME2(0)  NOT NULL,
    SoLuong        INT           NOT NULL,
    DonGiaChot     DECIMAL(18,0) NOT NULL,
    CONSTRAINT PK_SuDungDichVu PRIMARY KEY (MaSD),
    CONSTRAINT FK_SuDungDichVu_ChiTietDP FOREIGN KEY (MaCTDP) REFERENCES dbo.ChiTietDatPhong(MaCTDP),
    CONSTRAINT FK_SuDungDichVu_DichVu FOREIGN KEY (MaDV) REFERENCES dbo.DichVu(MaDV),
    CONSTRAINT CK_SuDungDichVu_SoLuong CHECK (SoLuong > 0),
    CONSTRAINT CK_SuDungDichVu_DonGia CHECK (DonGiaChot >= 0)
);

-- 10. Bảng Phiếu thu tài chính (Đặt cọc / Thanh toán đợt / Quyết toán)
CREATE TABLE dbo.PhieuThu (
    SoPhieu    VARCHAR(12)   NOT NULL,
    MaDP       VARCHAR(12)   NOT NULL,
    MaNVThu    VARCHAR(10)   NOT NULL,
    NgayThu    DATETIME2(0)  NOT NULL,
    SoTien     DECIMAL(18,0) NOT NULL,
    LoaiPhieu  VARCHAR(20)   NOT NULL,
    PhuongThuc VARCHAR(20)   NOT NULL,
    CONSTRAINT PK_PhieuThu PRIMARY KEY (SoPhieu),
    CONSTRAINT FK_PhieuThu_DatPhong FOREIGN KEY (MaDP) REFERENCES dbo.DatPhong(MaDP),
    CONSTRAINT FK_PhieuThu_NhanVienThu FOREIGN KEY (MaNVThu) REFERENCES dbo.NhanVien(MaNV),
    CONSTRAINT CK_PhieuThu_SoTien CHECK (SoTien > 0),
    CONSTRAINT CK_PhieuThu_Loai CHECK (LoaiPhieu IN ('DAT_COC', 'THANH_TOAN_DOT', 'QUYET_TOAN')),
    CONSTRAINT CK_PhieuThu_PhuongThuc CHECK (PhuongThuc IN ('TIEN_MAT', 'THE_NGAN_HANG', 'QR_CHUYEN_KHOAN'))
);
GO

-- Chỉ mục tối ưu truy vấn SARGable (LINQ to SQL)
CREATE NONCLUSTERED INDEX IX_DatPhong_Ngay_TrangThai
    ON dbo.DatPhong(NgayNhanDuKien, NgayTraDuKien, TrangThaiDP) INCLUDE (MaKH, MaNVTao, TyLeGiamGiaChot);

CREATE NONCLUSTERED INDEX IX_ChiTietDatPhong_SoPhong
    ON dbo.ChiTietDatPhong(SoPhong) INCLUDE (MaDP, DonGiaDemChot, DiemDanhGia);

CREATE NONCLUSTERED INDEX IX_PhieuThu_NgayThu_MaDP
    ON dbo.PhieuThu(NgayThu, MaDP) INCLUDE (SoTien, PhuongThuc, LoaiPhieu);
GO

-- ============================================================================
-- DỮ LIỆU MẪU CHUẨN KIỂM THỬ TOÀN BỘ 30 CÂU TRUY VẤN (ĐỒNG BỘ 100% C# & JAVA)
-- ============================================================================

-- 1. HangPhong (4)
INSERT INTO dbo.HangPhong (MaHang, TenHang, DonGiaDemNiemYet, SucChuaToiDa) VALUES
('STD', N'Standard City View',     800000,  2),
('DLX', N'Deluxe Ocean View',      1500000, 3),
('SUI', N'Executive Suite',        2800000, 4),
('PEN', N'Presidential Penthouse', 6000000, 6);

-- 2. Phong (10 — P103, P402 bảo trì; P302 chưa từng đặt; P102 chỉ từng dính đơn hủy)
INSERT INTO dbo.Phong (SoPhong, Tang, MaHang, TrangThaiPhong) VALUES
('P101', 1, 'STD', 'SAN_SANG'),
('P102', 1, 'STD', 'SAN_SANG'),
('P103', 1, 'STD', 'BAO_TRI'),
('P201', 2, 'DLX', 'SAN_SANG'),
('P202', 2, 'DLX', 'SAN_SANG'),
('P203', 3, 'DLX', 'SAN_SANG'),
('P301', 3, 'SUI', 'SAN_SANG'),
('P302', 3, 'SUI', 'SAN_SANG'),
('P401', 4, 'PEN', 'SAN_SANG'),
('P402', 4, 'PEN', 'BAO_TRI');

-- 3. KhachHang (8 — đủ 3 phân lớp TPH; KH03 ở đủ 4 hạng; KH07, KH08 chưa đặt đơn nào)
INSERT INTO dbo.KhachHang (MaKH, HoTen, CCCD_Passport, SoDienThoai, LoaiKhach, HangThe, MaSoThueDN, TyLeChietKhauHD) VALUES
('KH01', N'Nguyễn Minh Quân',                  '079099001101', '0901112233', 'STANDARD',  NULL,       NULL,         NULL),
('KH02', N'Trần Thảo Vy',                      '079098002202', '0902223344', 'MEMBER',    'GOLD',     NULL,         NULL),
('KH03', N'Lê Hoàng Bách',                     '079095003303', '0903334455', 'MEMBER',    'PLATINUM', NULL,         NULL),
('KH04', N'Công ty TNHH Giải Pháp Số Sao Việt','0315889900',   '02838889999','CORPORATE', NULL,       '0315889900', 12.00),
('KH05', N'Phạm Quốc Tuấn',                    '079097005505', '0905556677', 'MEMBER',    'SILVER',   NULL,         NULL),
('KH06', N'Công ty CP Thương Mại Á Châu',      '0316778899',   '02837778888','CORPORATE', NULL,       '0316778899', 10.00),
('KH07', N'Võ Ngọc Hân',                       '079101007707', '0907778899', 'STANDARD',  NULL,       NULL,         NULL),
('KH08', N'Đặng Gia Bảo',                      '079100008808', '0908889900', 'MEMBER',    'SILVER',   NULL,         NULL);

-- 4. NhanVien (4 — NV04 mới nhận việc chưa lập đơn/thu tiền -> 0, 0, 0 ở Q30)
INSERT INTO dbo.NhanVien (MaNV, HoTen, VaiTro, DangLamViec) VALUES
('NV01', N'Đỗ Thu Trang',   'LE_TAN',   1),
('NV02', N'Ngô Quang Huy',  'THU_NGAN', 1),
('NV03', N'Trịnh Mai Anh',  'QUAN_LY',  1),
('NV04', N'Bùi Minh Khôi',  'LE_TAN',   1);

-- 5. NhomDichVu (4 — MICE chưa có lượt dùng nào -> Q22, Q27)
INSERT INTO dbo.NhomDichVu (MaNhomDV, TenNhomDV) VALUES
('FNB',  N'Ẩm thực & Nhà hàng'),
('SPA',  N'Spa & Trị liệu'),
('LAU',  N'Giặt ủi cao cấp'),
('MICE', N'Hội nghị & Phòng họp');

-- 6. DichVu (9 — DV08, DV09 chưa từng được sử dụng -> Q07)
INSERT INTO dbo.DichVu (MaDV, TenDV, DonViTinh, DonGiaNiemYet, MaNhomDV) VALUES
('DV01', N'Buffet Sáng Quốc tế',          N'Suất', 250000,  'FNB'),
('DV02', N'Set Hải sản Tối Thượng hạng',  N'Set',  600000,  'FNB'),
('DV03', N'Minibar Combo Đồ uống',        N'Combo',150000,  'FNB'),
('DV04', N'Massage Đá nóng 90 phút',      N'Lượt', 500000,  'SPA'),
('DV05', N'Xông hơi Thảo dược',           N'Lượt', 250000,  'SPA'),
('DV06', N'Giặt hấp Vest/Đầm dạ hội',     N'Bộ',   200000,  'LAU'),
('DV07', N'Giặt sấy nhanh lấy ngay',      N'Kg',   100000,  'LAU'),
('DV08', N'Trị liệu Chăm sóc Da mặt',     N'Lượt', 450000,  'SPA'),
('DV09', N'Thuê Phòng họp VIP nửa ngày',  N'Buổi', 3000000, 'MICE');

-- 7. DatPhong (12 hợp đồng DP01..DP12)
INSERT INTO dbo.DatPhong (MaDP, MaKH, MaNVTao, NgayTao, NgayNhanDuKien, NgayTraDuKien, TienCocYeuCau, TyLeGiamGiaChot, TrangThaiDP) VALUES
('DP01', 'KH03', 'NV01', '2026-08-05 09:00:00', '2026-08-10', '2026-08-12', 0,       15.00, 'HOAN_TAT'),
('DP02', 'KH03', 'NV03', '2026-09-01 10:30:00', '2026-09-05', '2026-09-07', 0,       15.00, 'HOAN_TAT'),
('DP03', 'KH01', 'NV01', '2026-09-14 15:00:00', '2026-09-18', '2026-09-20', 900000,  0.00,  'HOAN_TAT'),
('DP04', 'KH02', 'NV01', '2026-09-25 11:00:00', '2026-10-01', '2026-10-04', 600000,  10.00, 'HOAN_TAT'),
('DP05', 'KH04', 'NV03', '2026-10-01 08:30:00', '2026-10-05', '2026-10-08', 3000000, 14.00, 'HOAN_TAT'),
('DP06', 'KH05', 'NV01', '2026-10-07 14:00:00', '2026-10-08', '2026-10-10', 500000,  5.00,  'DANG_LUU_TRU'),
('DP07', 'KH06', 'NV02', '2026-10-08 10:00:00', '2026-10-09', '2026-10-12', 2000000, 10.00, 'DANG_LUU_TRU'),
('DP08', 'KH02', 'NV01', '2026-10-09 16:00:00', '2026-10-15', '2026-10-18', 1500000, 10.00, 'DA_XAC_NHAN'),
('DP09', 'KH01', 'NV01', '2026-10-11 09:15:00', '2026-10-15', '2026-10-20', 1200000, 3.00,  'MOI_TAO'),
('DP10', 'KH05', 'NV02', '2026-10-04 13:20:00', '2026-10-11', '2026-10-14', 700000,  5.00,  'DA_HUY'),
('DP11', 'KH04', 'NV03', '2026-10-24 10:45:00', '2026-10-31', '2026-11-02', 2500000, 12.00, 'DA_XAC_NHAN'),
('DP12', 'KH03', 'NV01', '2027-01-02 09:30:00', '2027-01-10', '2027-01-12', 0,       15.00, 'DA_XAC_NHAN');

-- 8. ChiTietDatPhong (17 dòng CT01..CT17)
INSERT INTO dbo.ChiTietDatPhong (MaCTDP, MaDP, SoPhong, SoKhach, DonGiaDemChot, ThoiDiemCheckIn, ThoiDiemCheckOut, DiemDanhGia) VALUES
('CT01', 'DP01', 'P101', 2, 800000,  '2026-08-10 14:00:00', '2026-08-12 11:30:00', 9.0),
('CT02', 'DP01', 'P201', 2, 1500000, '2026-08-10 14:05:00', '2026-08-12 11:30:00', 9.5),
('CT03', 'DP02', 'P301', 2, 2800000, '2026-09-05 14:00:00', '2026-09-07 11:45:00', 9.2),
('CT04', 'DP02', 'P401', 4, 6000000, '2026-09-05 14:00:00', '2026-09-07 13:30:00', NULL),
('CT05', 'DP03', 'P202', 3, 1800000, '2026-09-18 14:00:00', '2026-09-20 11:00:00', 9.5),
('CT06', 'DP04', 'P203', 2, 1500000, '2026-10-01 14:00:00', '2026-10-04 14:15:00', 8.5),
('CT07', 'DP05', 'P101', 2, 800000,  '2026-10-05 13:45:00', '2026-10-08 11:20:00', 8.6),
('CT08', 'DP05', 'P201', 2, 1500000, '2026-10-05 13:50:00', '2026-10-08 11:20:00', 9.5),
('CT09', 'DP05', 'P301', 3, 3200000, '2026-10-05 13:55:00', '2026-10-08 11:30:00', 9.4),
('CT10', 'DP06', 'P101', 1, 800000,  '2026-10-08 14:10:00', NULL,                  NULL),
('CT11', 'DP07', 'P201', 2, 1500000, '2026-10-09 14:00:00', NULL,                  NULL),
('CT12', 'DP07', 'P202', 2, 1500000, '2026-10-09 14:00:00', NULL,                  NULL),
('CT13', 'DP08', 'P301', 4, 2800000, NULL,                  NULL,                  NULL),
('CT14', 'DP09', 'P101', 2, 800000,  NULL,                  NULL,                  NULL),
('CT15', 'DP10', 'P102', 2, 800000,  NULL,                  NULL,                  NULL),
('CT16', 'DP11', 'P401', 4, 6500000, NULL,                  NULL,                  NULL),
('CT17', 'DP12', 'P203', 2, 1650000, NULL,                  NULL,                  NULL);

-- 9. SuDungDichVu (10 phiếu SD01..SD10)
INSERT INTO dbo.SuDungDichVu (MaSD, MaCTDP, MaDV, ThoiDiemSuDung, SoLuong, DonGiaChot) VALUES
('SD01', 'CT01', 'DV01', '2026-08-11 07:30:00', 4, 250000),
('SD02', 'CT02', 'DV04', '2026-08-11 16:00:00', 2, 500000),
('SD03', 'CT05', 'DV05', '2026-09-19 17:00:00', 4, 250000),
('SD04', 'CT06', 'DV06', '2026-10-02 09:00:00', 2, 200000),
('SD05', 'CT09', 'DV02', '2026-10-06 19:30:00', 3, 600000),
('SD06', 'CT07', 'DV01', '2026-10-06 07:15:00', 6, 200000),
('SD07', 'CT08', 'DV04', '2026-10-07 15:00:00', 1, 500000),
('SD08', 'CT09', 'DV07', '2026-10-07 15:00:00', 4, 100000),
('SD09', 'CT10', 'DV03', '2026-10-09 21:00:00', 4, 150000),
('SD10', 'CT10', 'DV05', '2026-10-09 18:00:00', 2, 250000);

-- 10. PhieuThu (15 phiếu PT01..PT15)
INSERT INTO dbo.PhieuThu (SoPhieu, MaDP, MaNVThu, NgayThu, SoTien, LoaiPhieu, PhuongThuc) VALUES
('PT01', 'DP01', 'NV02', '2026-08-12 11:25:00', 5610000, 'QUYET_TOAN',     'THE_NGAN_HANG'),
('PT02', 'DP02', 'NV02', '2026-09-05 14:10:00', 5000000, 'THANH_TOAN_DOT', 'QR_CHUYEN_KHOAN'),
('PT03', 'DP02', 'NV03', '2026-09-07 13:25:00', 9960000, 'QUYET_TOAN',     'THE_NGAN_HANG'),
('PT04', 'DP03', 'NV01', '2026-09-15 10:00:00', 900000,  'DAT_COC',        'QR_CHUYEN_KHOAN'),
('PT05', 'DP03', 'NV02', '2026-09-20 10:55:00', 3700000, 'QUYET_TOAN',     'TIEN_MAT'),
('PT06', 'DP04', 'NV02', '2026-10-04 14:10:00', 4410000, 'QUYET_TOAN',     'QR_CHUYEN_KHOAN'),
('PT07', 'DP05', 'NV02', '2026-10-06 20:00:00', 5000000, 'THANH_TOAN_DOT', 'THE_NGAN_HANG'),
('PT08', 'DP05', 'NV03', '2026-10-08 11:25:00', 9544000, 'QUYET_TOAN',     'QR_CHUYEN_KHOAN'),
('PT09', 'DP05', 'NV01', '2026-10-02 09:00:00', 3000000, 'DAT_COC',        'QR_CHUYEN_KHOAN'),
('PT10', 'DP06', 'NV02', '2026-10-07 16:00:00', 500000,  'DAT_COC',        'TIEN_MAT'),
('PT11', 'DP07', 'NV02', '2026-10-08 15:00:00', 2000000, 'DAT_COC',        'QR_CHUYEN_KHOAN'),
('PT12', 'DP08', 'NV02', '2026-10-10 09:30:00', 1000000, 'DAT_COC',        'QR_CHUYEN_KHOAN'),
('PT13', 'DP10', 'NV02', '2026-10-05 11:00:00', 500000,  'DAT_COC',        'TIEN_MAT'),
('PT14', 'DP11', 'NV02', '2026-10-25 16:30:00', 2500000, 'DAT_COC',        'THE_NGAN_HANG'),
('PT15', 'DP12', 'NV03', '2027-01-03 10:15:00', 1000000, 'THANH_TOAN_DOT', 'QR_CHUYEN_KHOAN');
GO
