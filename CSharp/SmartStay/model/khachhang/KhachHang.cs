using SmartStay.Enums;
using SmartStay.Interfaces;
using SmartStay.Models;
using SmartStay.Observers;

namespace SmartStay
{
    /// <summary>
    /// Lớp cơ sở trừu tượng Khách hàng (ánh xạ kế thừa đơn bảng TPH từ dbo.KhachHang).
    /// </summary>
    public abstract partial class KhachHang
    {
        public LoaiKhachHang PhanLoaiEnum => LoaiKhachHangExtensions.FromDbCode(LoaiKhach);

        /// <summary>
        /// Phương thức trừu tượng tính % giảm giá đa hình tùy theo từng phân khúc khách hàng (BR-05).
        /// </summary>
        public abstract decimal TinhTyLeGiam(int soDem, int soPhong);

        /// <summary>
        /// Phương thức trừu tượng tính tỷ lệ đặt cọc yêu cầu (%) trên tổng tiền phòng dự kiến (BR-05).
        /// </summary>
        public abstract decimal TinhTyLeCocYeuCau();

        /// <summary>
        /// Mô tả ngắn phân hạng khách hàng hiển thị trên báo cáo và hóa đơn.
        /// </summary>
        public abstract string MoTaPhanHang();

        public override string ToString() =>
            $"[{MaKH}] {HoTen} - SĐT: {SoDienThoai} | {MoTaPhanHang()}";
    }
}
