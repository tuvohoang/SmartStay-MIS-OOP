namespace SmartStay.Exceptions
{
    /// <summary>
    /// Ngoại lệ khi khách yêu cầu đổi lịch lưu trú vượt quá số lần đổi lịch tối đa theo chính sách (BR-11).
    /// </summary>
    public sealed class VuotGioiHanDoiLichException : SmartStayDomainException
    {
        public string MaDP { get; }
        public int GioiHanToiDa { get; }

        public VuotGioiHanDoiLichException(string maDP, int gioiHanToiDa)
            : base("BR-11", $"Hợp đồng {maDP} đã vượt giới hạn đổi lịch tối đa ({gioiHanToiDa} lần).")
        {
            MaDP = maDP;
            GioiHanToiDa = gioiHanToiDa;
        }
    }
}
