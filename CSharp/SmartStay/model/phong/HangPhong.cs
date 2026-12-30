using System;
using SmartStay.Enums;
using SmartStay.Interfaces;
using SmartStay.Models;
using SmartStay.Observers;
using SmartStay.Exceptions;

namespace SmartStay
{
    /// <summary>
    /// Thực thể Hạng phòng: quản lý đơn giá niêm yết, sức chứa tối đa và kiểm soát đặc quyền VIP Executive Lounge.
    /// </summary>
    public partial class HangPhong : IKiemSoatQuyenTruyCap
    {
        public bool LaHangPenthouseVip =>
            string.Equals(MaHang, "PEN", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Kiểm tra khách hàng có đủ đặc quyền miễn phí phòng chờ VIP Lounge của hạng Penthouse hay không (BR-12).
        /// Chỉ áp dụng miễn phí cho Thành viên GOLD/PLATINUM hoặc Khách Doanh nghiệp đối tác.
        /// </summary>
        public bool CoQuyenTruyCap(KhachHang khach)
        {
            if (khach == null) return false;
            if (!LaHangPenthouseVip) return true;

            if (khach is KhachDoanhNghiep) return true;
            if (khach is KhachThanhVien tv && tv.LaHangVipCaoCap) return true;
            return false;
        }

        public void XacThucDacQuyenVipLounge(KhachHang khach)
        {
            if (!CoQuyenTruyCap(khach))
            {
                throw new KhongCoQuyenVipException(
                    khach != null ? khach.MaKH : "UNKNOWN",
                    MaHang,
                    $"Khách hàng {(khach != null ? khach.HoTen : "")} chưa đạt hạng GOLD/PLATINUM hoặc Doanh nghiệp để kích hoạt đặc quyền VIP Lounge của hạng {TenHang}.");
            }
        }

        public TieuChuanHangPhong LayTieuChuan() =>
            new TieuChuanHangPhong(MaHang, TenHang, SucChuaToiDa, DonGiaDemNiemYet, LaHangPenthouseVip);

        /// <summary>
        /// Nested Class đóng gói thông tin tiêu chuẩn kỹ thuật của hạng phòng.
        /// </summary>
        public sealed class TieuChuanHangPhong
        {
            public string MaHang { get; }
            public string TenHang { get; }
            public int SucChuaToiDa { get; }
            public decimal DonGiaNiemYet { get; }
            public bool CoDacQuyenVipLounge { get; }

            public TieuChuanHangPhong(string maHang, string tenHang, int sucChua, decimal donGia, bool vipLounge)
            {
                MaHang = maHang;
                TenHang = tenHang;
                SucChuaToiDa = sucChua;
                DonGiaNiemYet = donGia;
                CoDacQuyenVipLounge = vipLounge;
            }
        }
    }
}
