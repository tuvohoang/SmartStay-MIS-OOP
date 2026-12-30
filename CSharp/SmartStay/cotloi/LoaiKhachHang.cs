using System;

namespace SmartStay.CotLoi
{
    /// <summary>
    /// Phân loại khách hàng ánh xạ với cột phân biệt LoaiKhach (TPH) trong SQL Server.
    /// </summary>
    public enum LoaiKhachHang
    {
        Standard,
        Member,
        Corporate
    }

    public static class LoaiKhachHangExtensions
    {
        public static string ToDbCode(this LoaiKhachHang loai)
        {
            switch (loai)
            {
                case LoaiKhachHang.Member: return "MEMBER";
                case LoaiKhachHang.Corporate: return "CORPORATE";
                default: return "STANDARD";
            }
        }

        public static LoaiKhachHang FromDbCode(string code)
        {
            switch ((code ?? string.Empty).Trim().ToUpperInvariant())
            {
                case "MEMBER": return LoaiKhachHang.Member;
                case "CORPORATE": return LoaiKhachHang.Corporate;
                default: return LoaiKhachHang.Standard;
            }
        }
    }
}
