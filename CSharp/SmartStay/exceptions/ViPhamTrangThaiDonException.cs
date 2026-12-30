namespace SmartStay.Exceptions
{
    /// <summary>
    /// Ngoại lệ khi thực hiện thao tác không hợp lệ với trạng thái hiện tại của State Machine (BR-06).
    /// </summary>
    public sealed class ViPhamTrangThaiDonException : SmartStayDomainException
    {
        public string MaDP { get; }
        public string TrangThaiHienTai { get; }

        public ViPhamTrangThaiDonException(string maDP, string trangThaiHienTai, string message)
            : base("BR-06", message)
        {
            MaDP = maDP;
            TrangThaiHienTai = trangThaiHienTai;
        }
    }
}
