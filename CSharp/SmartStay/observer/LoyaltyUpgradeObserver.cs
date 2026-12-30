using System;
using System.Collections.Generic;
using System.Globalization;
using SmartStay.Enums;
using SmartStay.Interfaces;
using SmartStay.Models;
using SmartStay.Observers;

namespace SmartStay.Observers
{
    /// <summary>
    /// Observer 2: Thực thi ILangNgheSuKienDatPhong để tự động nâng hạng thẻ thành viên (SILVER -> GOLD -> PLATINUM)
    /// khi hợp đồng chuyển sang HOAN_TAT và đạt ngưỡng tích lũy (>= 10M -> GOLD, >= 20M -> PLATINUM).
    /// </summary>
    public sealed class LoyaltyUpgradeObserver : ILangNgheSuKienDatPhong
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
            datPhong.TrangThaiChanged -= OnTrangThaiChanged;
            datPhong.TrangThaiChanged += OnTrangThaiChanged;
        }

        private void OnTrangThaiChanged(object sender, BookingStatusChangedEventArgs e)
        {
            if (sender is DatPhong dp) XuLySuKien(dp, e);
        }

        public void XuLySuKien(DatPhong dp, BookingStatusChangedEventArgs e)
        {
            if (dp == null || e.TrangThaiMoi != "HOAN_TAT") return;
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
