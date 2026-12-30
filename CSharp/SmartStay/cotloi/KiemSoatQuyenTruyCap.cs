namespace SmartStay.CotLoi
{
    /// <summary>
    /// Hợp đồng kiểm soát quyền truy cập / đặt các hạng phòng đặc quyền VIP (VD: Penthouse VIP Lounge).
    /// </summary>
    public interface IKiemSoatQuyenTruyCap
    {
        bool CoQuyenTruyCap(KhachHang khach);
    }
}
