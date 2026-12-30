using System;

namespace SmartStay.CotLoi
{
    /// <summary>
    /// Phân loại vai trò nhân viên ánh xạ với cột phân biệt VaiTro (TPH) trong bảng NhanVien.
    /// </summary>
    public enum VaiTroNhanVien
    {
        LeTan,
        ThuNgan,
        QuanLy
    }

    public static class VaiTroNhanVienExtensions
    {
        public static string ToDbCode(this VaiTroNhanVien vt)
        {
            switch (vt)
            {
                case VaiTroNhanVien.ThuNgan: return "THU_NGAN";
                case VaiTroNhanVien.QuanLy: return "QUAN_LY";
                default: return "LE_TAN";
            }
        }

        public static VaiTroNhanVien FromDbCode(string code)
        {
            switch ((code ?? string.Empty).Trim().ToUpperInvariant())
            {
                case "THU_NGAN": return VaiTroNhanVien.ThuNgan;
                case "QUAN_LY": return VaiTroNhanVien.QuanLy;
                default: return VaiTroNhanVien.LeTan;
            }
        }
    }
}
