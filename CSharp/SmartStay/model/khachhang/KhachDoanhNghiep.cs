using System;

namespace SmartStay
{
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
