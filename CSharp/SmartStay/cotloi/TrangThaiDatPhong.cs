using System;

namespace SmartStay.CotLoi
{
    /// <summary>
    /// Trạng thái vòng đời của Hợp đồng Đặt phòng trong State Machine (BR-06).
    /// </summary>
    public enum TrangThaiDatPhong
    {
        MoiTao,
        DaXacNhan,
        DangLuuTru,
        HoanTat,
        DaHuy
    }

    public static class TrangThaiDatPhongExtensions
    {
        public static string ToDbCode(this TrangThaiDatPhong tt)
        {
            switch (tt)
            {
                case TrangThaiDatPhong.MoiTao: return "MOI_TAO";
                case TrangThaiDatPhong.DaXacNhan: return "DA_XAC_NHAN";
                case TrangThaiDatPhong.DangLuuTru: return "DANG_LUU_TRU";
                case TrangThaiDatPhong.HoanTat: return "HOAN_TAT";
                case TrangThaiDatPhong.DaHuy: return "DA_HUY";
                default: return "MOI_TAO";
            }
        }

        public static TrangThaiDatPhong FromDbCode(string code)
        {
            switch ((code ?? string.Empty).Trim().ToUpperInvariant())
            {
                case "DA_XAC_NHAN": return TrangThaiDatPhong.DaXacNhan;
                case "DANG_LUU_TRU": return TrangThaiDatPhong.DangLuuTru;
                case "HOAN_TAT": return TrangThaiDatPhong.HoanTat;
                case "DA_HUY": return TrangThaiDatPhong.DaHuy;
                default: return TrangThaiDatPhong.MoiTao;
            }
        }
    }
}
