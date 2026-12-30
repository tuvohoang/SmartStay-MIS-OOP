namespace SmartStay.Exceptions
{
    /// <summary>
    /// Ngoại lệ khi giao dịch thanh toán không hợp lệ: số tiền <= 0, vượt công nợ, hoặc vượt hạn mức tiền mặt (BR-07).
    /// </summary>
    public sealed class ThanhToanKhongHopLeException : SmartStayDomainException
    {
        public decimal SoTienGiaoDich { get; }

        public ThanhToanKhongHopLeException(decimal soTien, string message)
            : base("BR-07", message)
        {
            SoTienGiaoDich = soTien;
        }
    }
}
