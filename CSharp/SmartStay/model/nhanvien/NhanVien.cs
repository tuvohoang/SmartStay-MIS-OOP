using SmartStay.Enums;
using SmartStay.Interfaces;
using SmartStay.Models;
using SmartStay.Observers;

namespace SmartStay
{
    /// <summary>
    /// Lớp cơ sở trừu tượng Nhân viên (ánh xạ kế thừa đơn bảng TPH từ dbo.NhanVien theo cột VaiTro).
    /// </summary>
    public abstract partial class NhanVien
    {
        public VaiTroNhanVien VaiTroEnum => VaiTroNhanVienExtensions.FromDbCode(VaiTro);

        /// <summary>
        /// Tính lương tháng đa hình theo vị trí công tác và phụ cấp chuyên môn.
        /// </summary>
        public abstract decimal TinhLuongThang();

        /// <summary>
        /// Mô tả chức danh nghiệp vụ của từng nhóm nhân sự.
        /// </summary>
        public abstract string MoTaChucDanh();

        /// <summary>
        /// Quyền phê duyệt ngoại lệ chính sách (miễn phạt hủy / nâng hạng phòng đặc biệt).
        /// </summary>
        public virtual bool CoQuyenPheDuyetDacBiet() => false;

        public override string ToString() =>
            $"[{MaNV}] {HoTen} ({MoTaChucDanh()}) - {(DangLamViec ? "Đang làm việc" : "Đã nghỉ")}";
    }
}
