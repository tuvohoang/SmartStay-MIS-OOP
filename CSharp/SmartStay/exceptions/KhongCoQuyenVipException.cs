namespace SmartStay.Exceptions
{
    /// <summary>
    /// Ngoại lệ khi khách hàng không đủ phân hạng để sử dụng gói đặc quyền VIP Lounge / Penthouse riêng (BR-12).
    /// </summary>
    public sealed class KhongCoQuyenVipException : SmartStayDomainException
    {
        public string MaKH { get; }
        public string MaHangYeuCau { get; }

        public KhongCoQuyenVipException(string maKH, string maHangYeuCau, string message)
            : base("BR-12", message)
        {
            MaKH = maKH;
            MaHangYeuCau = maHangYeuCau;
        }
    }
}
