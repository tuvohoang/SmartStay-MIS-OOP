namespace SmartStay
{
    /// <summary>
    /// Thực thể Phiếu sử dụng dịch vụ phát sinh theo từng phòng đang lưu trú.
    /// </summary>
    public partial class SuDungDichVu
    {
        public decimal ThanhTien => SoLuong * DonGiaChot;

        public override string ToString() =>
            $"[{MaSD}] DV:{MaDV} x{SoLuong} @ {DonGiaChot:#,##0} = {ThanhTien:#,##0} VNĐ";
    }
}
