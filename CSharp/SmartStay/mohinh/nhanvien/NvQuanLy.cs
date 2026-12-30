namespace SmartStay
{
    /// <summary>
    /// Nhân viên Quản lý (QUAN_LY): Điều hành toàn bộ ca trực, có quyền phê duyệt đặc biệt và kiêm nhiệm đa vai trò.
    /// </summary>
    public partial class NvQuanLy : NhanVien
    {
        public const decimal LuongCoBanQuanLy = 18000000m;
        public const decimal PhuCapQuanLy = 5000000m;

        public override decimal TinhLuongThang() =>
            LuongCoBanQuanLy + PhuCapQuanLy;

        public override string MoTaChucDanh() => "Quản lý Điều hành (QUAN_LY)";

        public override bool CoQuyenPheDuyetDacBiet() => true;
    }
}
