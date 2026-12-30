using System;
using System.Data.SqlClient;

namespace SmartStay.Services
{
    /// <summary>
    /// Dịch vụ khôi phục nguyên trạng 93 bản ghi dữ liệu mẫu chuẩn trong 1 giao dịch (Transaction),
    /// giúp sinh viên thoải mái thêm/sửa/hủy đơn thật trên Console hoặc WinForms rồi Reset về chuẩn ban đầu trong 0.1 giây.
    /// </summary>
    public static class DatabaseResetService
    {
        public static void KhoiPhucDuLieuMauGoc(string connectionString)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = SeedResetSql;
                    cmd.ExecuteNonQuery();
                    tx.Commit();
                }
            }
        }

        private const string SeedResetSql = @"
DELETE FROM dbo.PhieuThu;
DELETE FROM dbo.SuDungDichVu;
DELETE FROM dbo.ChiTietDatPhong;
DELETE FROM dbo.DatPhong;
DELETE FROM dbo.DichVu;
DELETE FROM dbo.NhomDichVu;
DELETE FROM dbo.NhanVien;
DELETE FROM dbo.KhachHang;
DELETE FROM dbo.Phong;
DELETE FROM dbo.HangPhong;

INSERT INTO dbo.HangPhong (MaHang, TenHang, DonGiaDemNiemYet, SucChuaToiDa) VALUES
('STD', N'Standard City View',     800000,  2),
('DLX', N'Deluxe Ocean View',      1500000, 3),
('SUI', N'Executive Suite',        2800000, 4),
('PEN', N'Presidential Penthouse', 6000000, 6);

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

INSERT INTO dbo.KhachHang (MaKH, HoTen, CCCD_Passport, SoDienThoai, LoaiKhach, HangThe, MaSoThueDN, TyLeChietKhauHD) VALUES
('KH01', N'Nguyễn Minh Quân',                  '079099001101', '0901112233', 'STANDARD',  NULL,       NULL,         NULL),
('KH02', N'Trần Thảo Vy',                      '079098002202', '0902223344', 'MEMBER',    'GOLD',     NULL,         NULL),
('KH03', N'Lê Hoàng Bách',                     '079095003303', '0903334455', 'MEMBER',    'PLATINUM', NULL,         NULL),
('KH04', N'Công ty TNHH Giải Pháp Số Sao Việt','0315889900',   '02838889999','CORPORATE', NULL,       '0315889900', 12.00),
('KH05', N'Phạm Quốc Tuấn',                    '079097005505', '0905556677', 'MEMBER',    'SILVER',   NULL,         NULL),
('KH06', N'Công ty CP Thương Mại Á Châu',      '0316778899',   '02837778888','CORPORATE', NULL,       '0316778899', 10.00),
('KH07', N'Võ Ngọc Hân',                       '079101007707', '0907778899', 'STANDARD',  NULL,       NULL,         NULL),
('KH08', N'Đặng Gia Bảo',                      '079100008808', '0908889900', 'MEMBER',    'SILVER',   NULL,         NULL);

INSERT INTO dbo.NhanVien (MaNV, HoTen, VaiTro, DangLamViec) VALUES
('NV01', N'Đỗ Thu Trang',   'LE_TAN',   1),
('NV02', N'Ngô Quang Huy',  'THU_NGAN', 1),
('NV03', N'Trịnh Mai Anh',  'QUAN_LY',  1),
('NV04', N'Bùi Minh Khôi',  'LE_TAN',   1);

INSERT INTO dbo.NhomDichVu (MaNhomDV, TenNhomDV) VALUES
('FNB',  N'Ẩm thực & Nhà hàng'),
('SPA',  N'Spa & Trị liệu'),
('LAU',  N'Giặt ủi cao cấp'),
('MICE', N'Hội nghị & Phòng họp');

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
";
    }
}

