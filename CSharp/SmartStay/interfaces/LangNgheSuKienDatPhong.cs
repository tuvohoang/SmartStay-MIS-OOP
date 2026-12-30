using SmartStay.Observers;

namespace SmartStay.Interfaces
{
    /// <summary>
    /// Hợp đồng Observer lắng nghe sự kiện thay đổi trạng thái đặt phòng.
    /// </summary>
    public interface ILangNgheSuKienDatPhong
    {
        void XuLySuKien(DatPhong hopDong, BookingStatusChangedEventArgs suKien);
    }
}
