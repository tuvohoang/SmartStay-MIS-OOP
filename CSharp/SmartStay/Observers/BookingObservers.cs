using System;
using System.Collections.Generic;
using System.Globalization;
using SmartStay.Domain;

namespace SmartStay.Observers
{
    /// <summary>
    /// Observer 1: Tự động ghi nhận mọi biến động trạng thái hợp đồng vào Sổ nhật ký kiểm toán (Audit Trail).
    /// </summary>
    public sealed class AuditLogObserver
    {
        private readonly List<string> _logs = new List<string>();

        public IReadOnlyList<string> NhatKy => _logs.AsReadOnly();

        public void DangKyTheoDoi(DatPhong datPhong)
        {
            datPhong.TrangThaiChanged += OnTrangThaiChanged;
        }

        private void OnTrangThaiChanged(object sender, BookingStatusChangedEventArgs e)
        {
            string dong = $"[AUDIT {DateTime.Now:HH:mm:ss}] Hợp đồng {e.MaDP}: {e.TrangThaiCu} -> {e.TrangThaiMoi} | {e.GhiChu}";
            _logs.Add(dong);
        }

        public void XoaNhatKy() => _logs.Clear();
    }

    /// <summary>
    /// Observer 2: Tự động xét nâng hạng thẻ thành viên (SILVER -> GOLD -> PLATINUM)
    /// ngay khi hợp đồng chuyển sang trạng thái HOAN_TAT dựa trên tổng chi tiêu tích lũy.
    /// Ngưỡng nâng hạng: >= 10,000,000 VNĐ -> GOLD; >= 20,000,000 VNĐ -> PLATINUM.
    /// </summary>
    public sealed class LoyaltyUpgradeObserver
    {
        private readonly Func<string, decimal> _traCuuChiTieuLichSu;
        private readonly List<string> _thongBaoNangHang = new List<string>();

        public IReadOnlyList<string> LichSuNangHang => _thongBaoNangHang.AsReadOnly();

        public LoyaltyUpgradeObserver(Func<string, decimal> traCuuChiTieuLichSu = null)
        {
            _traCuuChiTieuLichSu = traCuuChiTieuLichSu ?? (_ => 0m);
        }

        public void DangKyTheoDoi(DatPhong datPhong)
        {
            datPhong.TrangThaiChanged += OnTrangThaiChanged;
        }

        private void OnTrangThaiChanged(object sender, BookingStatusChangedEventArgs e)
        {
            if (e.TrangThaiMoi != "HOAN_TAT") return;
            if (!(sender is DatPhong dp)) return;
            if (!(dp.KhachHang is KhachThanhVien tv)) return;

            decimal tichLuy = _traCuuChiTieuLichSu(tv.MaKH) + dp.TinhTongPhaiThu();
            string hangCu = (tv.HangThe ?? "SILVER").ToUpperInvariant();
            string hangMoi = hangCu;

            if (tichLuy >= 20000000m && hangCu != "PLATINUM")
            {
                hangMoi = "PLATINUM";
            }
            else if (tichLuy >= 10000000m && hangCu == "SILVER")
            {
                hangMoi = "GOLD";
            }

            if (hangMoi != hangCu)
            {
                tv.HangThe = hangMoi;
                string tb = string.Format(
                    CultureInfo.InvariantCulture,
                    "[LOYALTY UPGRADE] Khách thành viên {0} ({1}) đạt tích lũy {2:#,##0} VNĐ -> Tự động nâng hạng {3} -> {4}!",
                    tv.MaKH, tv.HoTen, tichLuy, hangCu, hangMoi);
                _thongBaoNangHang.Add(tb);
            }
        }
    }
}
