namespace SmartStay.Exceptions
{
    /// <summary>
    /// Ngoại lệ khi số khách vượt sức chứa tối đa của hạng phòng (BR-03).
    /// </summary>
    public sealed class VuotSucChuaPhongException : SmartStayDomainException
    {
        public string SoPhong { get; }
        public int SoKhachYeuCau { get; }
        public int SucChuaToiDa { get; }

        public VuotSucChuaPhongException(string soPhong, int soKhachYeuCau, int sucChuaToiDa)
            : base("BR-03", $"Phòng {soPhong} chỉ chứa tối đa {sucChuaToiDa} khách (yêu cầu: {soKhachYeuCau}).")
        {
            SoPhong = soPhong;
            SoKhachYeuCau = soKhachYeuCau;
            SucChuaToiDa = sucChuaToiDa;
        }
    }
}
