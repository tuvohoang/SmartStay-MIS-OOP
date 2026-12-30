using System;

namespace SmartStay.Observers
{
    /// <summary>
    /// Dữ liệu sự kiện bất biến phát ra mỗi khi Hợp đồng Đặt phòng chuyển trạng thái trong State Machine.
    /// </summary>
    public sealed class BookingStatusChangedEventArgs : EventArgs
    {
        public string MaDP { get; }
        public string TrangThaiCu { get; }
        public string TrangThaiMoi { get; }
        public DateTime ThoiGianGiaoDich { get; }
        public string GhiChu { get; }

        public BookingStatusChangedEventArgs(string maDP, string trangThaiCu, string trangThaiMoi, string ghiChu)
        {
            MaDP = maDP;
            TrangThaiCu = trangThaiCu;
            TrangThaiMoi = trangThaiMoi;
            ThoiGianGiaoDich = DateTime.Now;
            GhiChu = ghiChu;
        }
    }
}
