using System;

namespace SmartStay
{
    // =========================================================================
    // TRỪU TƯỢNG HÓA, KẾ THỪA TPH & ĐA HÌNH TRÊN CÂY PHÂN LỚP KHÁCH HÀNG
    // Ánh xạ trực tiếp với [InheritanceMapping] trong SmartStay.dbml
    // =========================================================================

    public abstract partial class KhachHang
    {
        /// <summary>
        /// Phương thức trừu tượng tính % giảm giá đa hình tùy theo từng phân khúc khách hàng (BR-05).
        /// </summary>
        public abstract decimal TinhTyLeGiam(int soDem, int soPhong);

        /// <summary>
        /// Phương thức trừu tượng tính tỷ lệ đặt cọc yêu cầu (%) trên tổng tiền phòng dự kiến (BR-05).
        /// </summary>
        public abstract decimal TinhTyLeCocYeuCau();

        /// <summary>
        /// Mô tả ngắn phân hạng khách hàng để hiển thị trên báo cáo / hóa đơn.
        /// </summary>
        public abstract string MoTaPhanHang();
    }

    /// <summary>
    /// Khách vãng lai (STANDARD): Giảm 0% (hoặc 3% nếu lưu trú >= 5 đêm), yêu cầu cọc 30%.
    /// </summary>
    public partial class KhachVangLai : KhachHang
    {
        public override decimal TinhTyLeGiam(int soDem, int soPhong) =>
            soDem >= 5 ? 3.0m : 0.0m;

        public override decimal TinhTyLeCocYeuCau() => 30.0m;

        public override string MoTaPhanHang() => "Khách vãng lai (STANDARD)";
    }

    /// <summary>
    /// Khách thành viên (MEMBER): Silver 5%, Gold 10%, Platinum 15%; cọc 15% (riêng Platinum miễn cọc 0%).
    /// </summary>
    public partial class KhachThanhVien : KhachHang
    {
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

    /// <summary>
    /// Khách doanh nghiệp (CORPORATE): Hưởng chiết khấu hợp đồng khung (+2% nếu đặt đoàn >= 3 phòng, tối đa 50%), cọc 20%.
    /// </summary>
    public partial class KhachDoanhNghiep : KhachHang
    {
        public override decimal TinhTyLeGiam(int soDem, int soPhong)
        {
            decimal goc = TyLeChietKhauHD ?? 0.0m;
            decimal congDoan = soPhong >= 3 ? 2.0m : 0.0m;
            return Math.Min(50.0m, goc + congDoan);
        }

        public override decimal TinhTyLeCocYeuCau() => 20.0m;

        public override string MoTaPhanHang() =>
            $"Doanh nghiệp MST:{MaSoThueDN} (HĐ {TyLeChietKhauHD ?? 0m:0.##}%)";
    }
}
