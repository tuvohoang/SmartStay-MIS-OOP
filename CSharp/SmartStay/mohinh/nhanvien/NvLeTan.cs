namespace SmartStay
{
    /// <summary>
    /// Nhân viên Lễ tân (LE_TAN): Phụ trách tư vấn, tạo hợp đồng đặt phòng và thủ tục Check-in/Check-out.
    /// </summary>
    public partial class NvLeTan : NhanVien
    {
        public const decimal LuongCoBanLeTan = 9000000m;
        public const decimal ThuongMoiHopDong = 150000m;

        public override decimal TinhLuongThang() =>
            LuongCoBanLeTan + (DatPhongs != null ? DatPhongs.Count * ThuongMoiHopDong : 0m);

        public override string MoTaChucDanh() => "Chuyên viên Lễ tân (LE_TAN)";
    }
}
