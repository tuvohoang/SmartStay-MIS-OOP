using System;
using SmartStay.Common;

namespace SmartStay.Domain
{
    /// <summary>
    /// Interface năng lực tài chính của một hợp đồng có thể thanh toán & đối soát công nợ.
    /// </summary>
    public interface IBillable
    {
        decimal TinhTienPhong();
        decimal TinhTienDichVu();
        decimal TinhTienGiam();
        decimal TinhTongPhaiThu();
        decimal TinhDaThu();
        decimal TinhConPhaiThu();
    }

    /// <summary>
    /// Interface năng lực hủy hợp đồng có kiểm soát vòng đời trạng thái.
    /// </summary>
    public interface ICancellable
    {
        bool CoTheHuy();
        Result<bool> HuyDatPhongDomain(string lyDo);
    }

    /// <summary>
    /// Dữ liệu sự kiện phát ra mỗi khi hợp đồng chuyển trạng thái trong State Machine (Observer Pattern).
    /// </summary>
    public sealed class BookingStatusChangedEventArgs : EventArgs
    {
        public string MaDP { get; }
        public string TrangThaiCu { get; }
        public string TrangThaiMoi { get; }
        public string GhiChu { get; }

        public BookingStatusChangedEventArgs(string maDP, string trangThaiCu, string trangThaiMoi, string ghiChu)
        {
            MaDP = maDP;
            TrangThaiCu = trangThaiCu;
            TrangThaiMoi = trangThaiMoi;
            GhiChu = ghiChu;
        }
    }
}
