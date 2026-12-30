namespace SmartStay
{
    /// <summary>
    /// Thực thể Dịch vụ phụ trợ kèm đơn vị tính và đơn giá niêm yết.
    /// </summary>
    public partial class DichVu
    {
        public override string ToString() =>
            $"[{MaDV}] {TenDV} ({DonViTinh}) - {DonGiaNiemYet:#,##0} VNĐ";
    }
}
