namespace SmartStay.Interfaces
{
    /// <summary>
    /// Hợp đồng năng lực cho phép thay đổi lịch ngày nhận/trả dự kiến có kiểm soát giới hạn số lần đổi.
    /// </summary>
    public interface ICoTheDoiLich
    {
        int SoLanDaDoiLich { get; }
        bool CoTheDoiLich();
    }
}
