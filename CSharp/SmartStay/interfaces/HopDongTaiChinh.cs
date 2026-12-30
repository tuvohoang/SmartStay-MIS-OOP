using SmartStay.Models;

namespace SmartStay.Interfaces
{
    /// <summary>
    /// Interface năng lực tài chính của hợp đồng có thể tính cước, thanh toán và đối soát công nợ.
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
}
