using System;

namespace SmartStay.Strategies
{
    /// <summary>
    /// Strategy Pattern: Chính sách định giá phòng theo mùa / thời điểm lưu trú (Open/Closed Principle).
    /// </summary>
    public interface IChinhSachGiaPhong
    {
        string TenChinhSach { get; }
        decimal TinhDonGiaDem(decimal giaNiemYet, DateTime ngayNhan, DateTime ngayTra);
    }

    /// <summary>
    /// Chiến lược 1: Giá tiêu chuẩn ngày thường (giữ nguyên 100% giá niêm yết).
    /// </summary>
    public sealed class GiaNgayThuongStrategy : IChinhSachGiaPhong
    {
        public string TenChinhSach => "Giá tiêu chuẩn ngày thường (x1.00)";

        public decimal TinhDonGiaDem(decimal giaNiemYet, DateTime ngayNhan, DateTime ngayTra) => giaNiemYet;
    }

    /// <summary>
    /// Chiến lược 2: Giá mùa cao điểm / Lễ Tết / Cuối tuần (+20% phụ thu mùa cao điểm).
    /// </summary>
    public sealed class GiaMuaCaoDiemStrategy : IChinhSachGiaPhong
    {
        private readonly decimal _heSoPhuThu;

        public GiaMuaCaoDiemStrategy(decimal heSoPhuThu = 1.20m)
        {
            _heSoPhuThu = heSoPhuThu < 1.0m ? 1.0m : heSoPhuThu;
        }

        public string TenChinhSach => $"Giá mùa cao điểm (x{_heSoPhuThu:0.00})";

        public decimal TinhDonGiaDem(decimal giaNiemYet, DateTime ngayNhan, DateTime ngayTra) =>
            Math.Round(giaNiemYet * _heSoPhuThu, 0, MidpointRounding.AwayFromZero);
    }
}
