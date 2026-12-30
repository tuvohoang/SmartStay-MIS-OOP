namespace SmartStay.Exceptions
{
    /// <summary>
    /// Ngoại lệ khi phòng đang bảo trì hoặc bị trùng lịch trong khoảng ngày yêu cầu (BR-02).
    /// </summary>
    public sealed class PhongKhongKhaDungException : SmartStayDomainException
    {
        public string SoPhong { get; }

        public PhongKhongKhaDungException(string soPhong, string message)
            : base("BR-02", message)
        {
            SoPhong = soPhong;
        }
    }
}
