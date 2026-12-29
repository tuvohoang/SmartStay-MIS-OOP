using System;

namespace SmartStay.Domain.Exceptions
{
    /// <summary>
    /// Lớp ngoại lệ nghiệp vụ gốc của hệ thống SmartStay MIS (Custom Exception Hierarchy).
    /// Giúp phân tách rõ lỗi vi phạm quy tắc nghiệp vụ với lỗi hệ thống / hạ tầng.
    /// </summary>
    public class SmartStayDomainException : Exception
    {
        public string MaQuyTac { get; }

        public SmartStayDomainException(string maQuyTac, string message)
            : base(message)
        {
            MaQuyTac = maQuyTac;
        }
    }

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
