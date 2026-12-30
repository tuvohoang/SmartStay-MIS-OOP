using System;
using SmartStay.Enums;
using SmartStay.Interfaces;
using SmartStay.Models;
using SmartStay.Observers;

namespace SmartStay
{
    /// <summary>
    /// Thực thể Chi tiết Đặt phòng: lưu giá chốt lịch sử (Temporal Snapshot), thời điểm nhận/trả và điểm đánh giá.
    /// </summary>
    public partial class ChiTietDatPhong
    {
        public Result<bool> ChamDiemDomain(string trangThaiHopDong, decimal diem)
        {
            if (trangThaiHopDong != "HOAN_TAT")
                return Result<bool>.Fail("Chỉ được phép đánh giá phòng sau khi hợp đồng đã HOAN_TAT.");
            if (diem < 1.0m || diem > 10.0m)
                return Result<bool>.Fail("Điểm đánh giá phải nằm trong khoảng 1.0 đến 10.0.");

            DiemDanhGia = Math.Round(diem, 1);
            return Result<bool>.Ok(true);
        }

        public override string ToString() =>
            $"[{MaCTDP}] Phòng {SoPhong} ({SoKhach} khách) - Giá chốt: {DonGiaDemChot:#,##0} VNĐ/đêm";
    }
}
