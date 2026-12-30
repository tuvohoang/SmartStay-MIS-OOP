namespace SmartStay
{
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
}
