using System;

namespace SmartStay
{
    /// <summary>
    /// Khách thành viên (MEMBER): Silver 5%, Gold 10%, Platinum 15%; cọc 15% (riêng Platinum miễn cọc 0%).
    /// </summary>
    public partial class KhachThanhVien : KhachHang
    {
        public bool LaHangVipCaoCap =>
            string.Equals(HangThe, "GOLD", StringComparison.OrdinalIgnoreCase)
            || string.Equals(HangThe, "PLATINUM", StringComparison.OrdinalIgnoreCase);

        public override decimal TinhTyLeGiam(int soDem, int soPhong)
        {
            switch ((HangThe ?? string.Empty).ToUpperInvariant())
            {
                case "PLATINUM": return 15.0m;
                case "GOLD":     return 10.0m;
                case "SILVER":   return 5.0m;
                default:         return 0.0m;
            }
        }

        public override decimal TinhTyLeCocYeuCau() =>
            string.Equals(HangThe, "PLATINUM", StringComparison.OrdinalIgnoreCase) ? 0.0m : 15.0m;

        public override string MoTaPhanHang() => $"Thành viên {HangThe} (MEMBER)";
    }
}
