using System;

namespace SmartStay.Models
{
    /// <summary>
    /// Cấu hình bất biến các thông số chính sách đặt phòng cốt lõi của khách sạn.
    /// </summary>
    public sealed class ChinhSachDatPhong
    {
        public int SoPhongToiDaMoiDon { get; }
        public int GioiHanSoLanDoiLich { get; }
        public decimal TyLePhatHuySatNgay { get; }
        public TimeSpan GioCheckInTieuChuan { get; }
        public TimeSpan GioCheckOutTieuChuan { get; }

        public static ChinhSachDatPhong MacDinh { get; } =
            new ChinhSachDatPhong(10, 2, 100.0m, new TimeSpan(14, 0, 0), new TimeSpan(12, 0, 0));

        public ChinhSachDatPhong(
            int soPhongToiDaMoiDon,
            int gioiHanSoLanDoiLich,
            decimal tyLePhatHuySatNgay,
            TimeSpan gioCheckInTieuChuan,
            TimeSpan gioCheckOutTieuChuan)
        {
            SoPhongToiDaMoiDon = soPhongToiDaMoiDon;
            GioiHanSoLanDoiLich = gioiHanSoLanDoiLich;
            TyLePhatHuySatNgay = tyLePhatHuySatNgay;
            GioCheckInTieuChuan = gioCheckInTieuChuan;
            GioCheckOutTieuChuan = gioCheckOutTieuChuan;
        }
    }
}
