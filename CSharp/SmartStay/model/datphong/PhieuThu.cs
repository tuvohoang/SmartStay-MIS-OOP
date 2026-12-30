namespace SmartStay
{
    /// <summary>
    /// Thực thể Phiếu thu tài chính (Đặt cọc, Thanh toán đợt, Quyết toán).
    /// </summary>
    public partial class PhieuThu
    {
        public override string ToString() =>
            $"[{SoPhieu}] HĐ:{MaDP} | {NgayThu:dd/MM/yyyy HH:mm} | {LoaiPhieu} ({PhuongThuc}) | {SoTien:#,##0} VNĐ";
    }
}
