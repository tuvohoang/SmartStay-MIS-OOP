using System;

namespace SmartStay.Strategies
{
    // =========================================================================
    // STRATEGY 1: CHÍNH SÁCH PHỤ THU TRẢ PHÒNG TRỄ (LATE CHECK-OUT POLICY)
    // =========================================================================

    public interface IChinhSachPhuThuTraTre
    {
        string TenChinhSach { get; }
        decimal TinhPhuThuTraTre(DateTime ngayTraDuKien, DateTime thoiDiemCheckOutThucTe, decimal tongDonGiaMotDem);
        string DienGiaiMucPhuThu(DateTime ngayTraDuKien, DateTime thoiDiemCheckOutThucTe);
    }

    /// <summary>
    /// Quy chuẩn khách sạn quốc tế (giờ trả phòng tiêu chuẩn 12:00 trưa):
    /// - Trước hoặc đúng 12:00: 0%
    /// - Sau 12:00 đến 15:00:   Phụ thu 30% tổng giá 1 đêm
    /// - Sau 15:00 đến 18:00:   Phụ thu 50% tổng giá 1 đêm
    /// - Sau 18:00:             Phụ thu 100% tổng giá 1 đêm (tính thêm 1 đêm)
    /// </summary>
    public sealed class ChinhSachTraTreTieuChuan : IChinhSachPhuThuTraTre
    {
        public string TenChinhSach => "Quy chuẩn Check-out 12:00 (30% / 50% / 100%)";

        public decimal LayTyLePhuThu(DateTime ngayTraDuKien, DateTime thoiDiemCheckOutThucTe)
        {
            DateTime moc12h = ngayTraDuKien.Date.AddHours(12);
            if (thoiDiemCheckOutThucTe <= moc12h) return 0m;

            DateTime moc15h = ngayTraDuKien.Date.AddHours(15);
            if (thoiDiemCheckOutThucTe <= moc15h) return 0.30m;

            DateTime moc18h = ngayTraDuKien.Date.AddHours(18);
            if (thoiDiemCheckOutThucTe <= moc18h) return 0.50m;

            return 1.00m;
        }

        public decimal TinhPhuThuTraTre(DateTime ngayTraDuKien, DateTime thoiDiemCheckOutThucTe, decimal tongDonGiaMotDem)
        {
            decimal tyLe = LayTyLePhuThu(ngayTraDuKien, thoiDiemCheckOutThucTe);
            return Math.Round(tongDonGiaMotDem * tyLe, 0, MidpointRounding.AwayFromZero);
        }

        public string DienGiaiMucPhuThu(DateTime ngayTraDuKien, DateTime thoiDiemCheckOutThucTe)
        {
            decimal tyLe = LayTyLePhuThu(ngayTraDuKien, thoiDiemCheckOutThucTe);
            if (tyLe == 0m) return "Đúng giờ (0%)";
            return $"Trả trễ lúc {thoiDiemCheckOutThucTe:HH:mm dd/MM} (+{tyLe * 100:0}%)";
        }
    }

    // =========================================================================
    // STRATEGY 2: CHÍNH SÁCH PHÍ PHẠT & HOÀN CỌC KHI HỦY ĐƠN (CANCELLATION)
    // =========================================================================

    public struct KetQuaQuyetToanHuyDon
    {
        public int SoNgayBaoTruoc { get; }
        public decimal TienPhatHuyDon { get; }
        public decimal TienHoanTraKhach { get; }
        public string DienGiai { get; }

        public KetQuaQuyetToanHuyDon(int soNgayBaoTruoc, decimal tienPhat, decimal tienHoan, string dienGiai)
        {
            SoNgayBaoTruoc = soNgayBaoTruoc;
            TienPhatHuyDon = tienPhat;
            TienHoanTraKhach = tienHoan;
            DienGiai = dienGiai;
        }
    }

    public interface IChinhSachHuyDon
    {
        KetQuaQuyetToanHuyDon TinhPhiHuyVaHoanCoc(DateTime ngayNhanDuKien, DateTime thoiDiemBaoHuy, decimal tienCocYeuCau, decimal daThu);
    }

    /// <summary>
    /// Chính sách hủy đơn theo bậc thời gian báo trước:
    /// - Báo trước >= 7 ngày: Miễn phạt (0%), hoàn lại 100% số tiền khách đã đóng.
    /// - Báo trước 3..6 ngày: Phạt 50% tiền cọc yêu cầu (tối đa không vượt số đã thu).
    /// - Báo trước &lt; 3 ngày:  Phạt 100% tiền cọc yêu cầu (tối đa không vượt số đã thu).
    /// </summary>
    public sealed class ChinhSachHuyDonTheoBac : IChinhSachHuyDon
    {
        public KetQuaQuyetToanHuyDon TinhPhiHuyVaHoanCoc(
            DateTime ngayNhanDuKien,
            DateTime thoiDiemBaoHuy,
            decimal tienCocYeuCau,
            decimal daThu)
        {
            int soNgayTruoc = (ngayNhanDuKien.Date - thoiDiemBaoHuy.Date).Days;
            decimal mucPhatTheoQuyDinh;
            string lyDoMuc;

            if (soNgayTruoc >= 7)
            {
                mucPhatTheoQuyDinh = 0m;
                lyDoMuc = "Hủy sớm >= 7 ngày (Miễn phí phạt 0%)";
            }
            else if (soNgayTruoc >= 3)
            {
                mucPhatTheoQuyDinh = Math.Round(tienCocYeuCau * 0.50m, 0, MidpointRounding.AwayFromZero);
                lyDoMuc = "Hủy trước 3-6 ngày (Phạt 50% tiền cọc)";
            }
            else
            {
                mucPhatTheoQuyDinh = tienCocYeuCau;
                lyDoMuc = "Hủy sát ngày < 3 ngày (Phạt 100% tiền cọc)";
            }

            decimal phatThucTe = Math.Min(daThu, mucPhatTheoQuyDinh);
            decimal hoanKhach = Math.Max(0m, daThu - phatThucTe);
            return new KetQuaQuyetToanHuyDon(soNgayTruoc, phatThucTe, hoanKhach, lyDoMuc);
        }
    }
}
