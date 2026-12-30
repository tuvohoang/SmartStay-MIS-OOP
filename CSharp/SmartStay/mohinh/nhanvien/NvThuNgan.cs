namespace SmartStay
{
    /// <summary>
    /// Nhân viên Thu ngân (THU_NGAN): Phụ trách lập phiếu thu đặt cọc, thanh toán đợt và đối soát công nợ.
    /// </summary>
    public partial class NvThuNgan : NhanVien
    {
        public const decimal LuongCoBanThuNgan = 10500000m;
        public const decimal PhuCapTrachNhiemQuy = 1500000m;

        public override decimal TinhLuongThang() =>
            LuongCoBanThuNgan + PhuCapTrachNhiemQuy;

        public override string MoTaChucDanh() => "Kế toán Thu ngân (THU_NGAN)";
    }
}
