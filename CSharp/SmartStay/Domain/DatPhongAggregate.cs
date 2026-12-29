using System;
using System.Collections.Generic;
using System.Linq;
using SmartStay.Common;
using SmartStay.Domain;
using SmartStay.Domain.Exceptions;
using SmartStay.Strategies;

namespace SmartStay
{
    // =========================================================================
    // AGGREGATE ROOT DATPHONG: ĐÓNG GÓI, STATE MACHINE & SỰ KIỆN (OBSERVER)
    // =========================================================================

    public partial class DatPhong : IBillable, ICancellable
    {
        public event EventHandler<BookingStatusChangedEventArgs> TrangThaiChanged;

        /// <summary>
        /// Value Object biểu diễn khoảng ngày lưu trú nửa mở [NgayNhanDuKien, NgayTraDuKien).
        /// </summary>
        public KhoangNgayLuuTru KhoangLuuTru => new KhoangNgayLuuTru(NgayNhanDuKien, NgayTraDuKien);

        /// <summary>
        /// Kiểm tra và ném ngoại lệ nghiệp vụ tường minh (Custom Exceptions) khi thêm phòng.
        /// </summary>
        public ChiTietDatPhong ThemPhongNgoaiLe(
            string maCTDP,
            Phong phong,
            HangPhong hangPhong,
            int soKhach,
            IChinhSachGiaPhong pricingStrategy)
        {
            if (TrangThaiDP != "MOI_TAO")
                throw new ViPhamTrangThaiDonException(MaDP, TrangThaiDP, $"Không thể thêm phòng khi đơn đang ở trạng thái {TrangThaiDP}.");
            if (phong.TrangThaiPhong != "SAN_SANG")
                throw new PhongKhongKhaDungException(phong.SoPhong, $"Phòng {phong.SoPhong} đang bảo trì.");
            if (soKhach <= 0 || soKhach > hangPhong.SucChuaToiDa)
                throw new VuotSucChuaPhongException(phong.SoPhong, soKhach, hangPhong.SucChuaToiDa);

            var res = ThemPhongDomain(maCTDP, phong, hangPhong, soKhach, pricingStrategy);
            if (!res.IsSuccess)
                throw new SmartStayDomainException("BR-03", res.Error);
            return res.Value;
        }

        /// <summary>
        /// Đóng gói danh sách chi tiết phòng dưới dạng chỉ đọc (IReadOnlyList).
        /// </summary>
        public IReadOnlyList<ChiTietDatPhong> DanhSachPhongChiDoc =>
            ChiTietDatPhongs.ToList().AsReadOnly();

        /// <summary>
        /// Đóng gói danh sách phiếu thu dưới dạng chỉ đọc (IReadOnlyList).
        /// </summary>
        public IReadOnlyList<PhieuThu> DanhSachPhieuThuChiDoc =>
            PhieuThus.ToList().AsReadOnly();

        public int SoDem => Math.Max(1, (NgayTraDuKien.Date - NgayNhanDuKien.Date).Days);

        public decimal TinhTienPhong() =>
            ChiTietDatPhongs.Sum(ct => ct.DonGiaDemChot) * SoDem;

        public decimal TinhTienDichVu() =>
            ChiTietDatPhongs
                .SelectMany(ct => ct.SuDungDichVus)
                .Sum(sd => sd.SoLuong * sd.DonGiaChot);

        public decimal TinhTongTruocGiam() => TinhTienPhong() + TinhTienDichVu();

        public decimal TinhTienGiam() =>
            Math.Round(TinhTongTruocGiam() * TyLeGiamGiaChot / 100m, 0, MidpointRounding.AwayFromZero);

        public decimal TinhTongPhaiThu() => TinhTongTruocGiam() - TinhTienGiam();

        public decimal TinhDaThu() => PhieuThus.Sum(pt => pt.SoTien);

        public decimal TinhConPhaiThu() => TinhTongPhaiThu() - TinhDaThu();

        public bool CoTheHuy() =>
            TrangThaiDP == "MOI_TAO" || TrangThaiDP == "DA_XAC_NHAN";

        private void ChuyenTrangThai(string trangThaiMoi, string ghiChu)
        {
            string cu = TrangThaiDP;
            if (cu == trangThaiMoi) return;
            TrangThaiDP = trangThaiMoi;
            TrangThaiChanged?.Invoke(this, new BookingStatusChangedEventArgs(MaDP, cu, trangThaiMoi, ghiChu));
        }

        /// <summary>
        /// Thêm phòng vào hợp đồng (chỉ cho phép khi MOI_TAO, kiểm tra sức chứa và chốt giá qua Strategy).
        /// </summary>
        public Result<ChiTietDatPhong> ThemPhongDomain(
            string maCTDP,
            Phong phong,
            HangPhong hangPhong,
            int soKhach,
            IChinhSachGiaPhong pricingStrategy)
        {
            if (TrangThaiDP != "MOI_TAO")
                return Result<ChiTietDatPhong>.Fail($"Không thể thêm phòng khi đơn đang ở trạng thái {TrangThaiDP}.");
            if (phong.TrangThaiPhong != "SAN_SANG")
                return Result<ChiTietDatPhong>.Fail($"Phòng {phong.SoPhong} đang bảo trì.");
            if (soKhach <= 0 || soKhach > hangPhong.SucChuaToiDa)
                return Result<ChiTietDatPhong>.Fail($"Số khách ({soKhach}) vượt sức chứa tối đa ({hangPhong.SucChuaToiDa}) của hạng {hangPhong.TenHang}.");
            if (ChiTietDatPhongs.Any(x => x.SoPhong == phong.SoPhong))
                return Result<ChiTietDatPhong>.Fail($"Phòng {phong.SoPhong} đã có sẵn trong hợp đồng {MaDP}.");

            decimal giaChot = pricingStrategy.TinhDonGiaDem(hangPhong.DonGiaDemNiemYet, NgayNhanDuKien, NgayTraDuKien);
            var ct = new ChiTietDatPhong
            {
                MaCTDP = maCTDP,
                MaDP = MaDP,
                SoPhong = phong.SoPhong,
                SoKhach = soKhach,
                DonGiaDemChot = giaChot
            };
            ChiTietDatPhongs.Add(ct);

            // Nếu đã gắn đối tượng KhachHang đa hình thì tự động cập nhật chiết khấu & tiền cọc yêu cầu
            if (KhachHang != null)
            {
                TyLeGiamGiaChot = KhachHang.TinhTyLeGiam(SoDem, ChiTietDatPhongs.Count);
                TienCocYeuCau = Math.Round(TinhTienPhong() * KhachHang.TinhTyLeCocYeuCau() / 100m, 0);
            }

            return Result<ChiTietDatPhong>.Ok(ct);
        }

        /// <summary>
        /// Ghi nhận phiếu thu vào hợp đồng và tự động chuyển MOI_TAO -> DA_XAC_NHAN nếu đủ cọc (BR-06, BR-07).
        /// </summary>
        public Result<PhieuThu> GhiNhanPhieuThuDomain(PhieuThu phieu)
        {
            if (TrangThaiDP == "DA_HUY" || TrangThaiDP == "HOAN_TAT")
                return Result<PhieuThu>.Fail($"Không thể thu thêm tiền cho đơn ở trạng thái {TrangThaiDP}.");
            if (phieu.SoTien <= 0)
                return Result<PhieuThu>.Fail("Số tiền phiếu thu phải lớn hơn 0.");
            if (phieu.SoTien > TinhConPhaiThu())
                return Result<PhieuThu>.Fail($"Số tiền thu ({phieu.SoTien:#,##0}) vượt số còn phải thu ({TinhConPhaiThu():#,##0}).");

            PhieuThus.Add(phieu);

            if (TrangThaiDP == "MOI_TAO" && ChiTietDatPhongs.Any() && TinhDaThu() >= TienCocYeuCau)
            {
                ChuyenTrangThai("DA_XAC_NHAN", $"Đã thu đủ tiền cọc yêu cầu ({TinhDaThu():#,##0} >= {TienCocYeuCau:#,##0})");
            }

            return Result<PhieuThu>.Ok(phieu);
        }

        /// <summary>
        /// Nhận phòng Check-in: yêu cầu đơn đã xác nhận (hoặc miễn cọc = 0 và có phòng).
        /// </summary>
        public Result<bool> NhanPhongCheckInDomain(DateTime thoiDiemCheckIn)
        {
            if (!ChiTietDatPhongs.Any())
                return Result<bool>.Fail("Hợp đồng chưa có phòng nào để Check-in.");
            if (TrangThaiDP == "MOI_TAO" && TienCocYeuCau == 0)
                ChuyenTrangThai("DA_XAC_NHAN", "Khách VIP miễn đặt cọc");

            if (TrangThaiDP != "DA_XAC_NHAN")
                return Result<bool>.Fail($"Chỉ được Check-in khi đơn ở trạng thái DA_XAC_NHAN (hiện tại: {TrangThaiDP}).");

            foreach (var ct in ChiTietDatPhongs)
            {
                ct.ThoiDiemCheckIn = thoiDiemCheckIn;
            }
            ChuyenTrangThai("DANG_LUU_TRU", $"Khách nhận {ChiTietDatPhongs.Count} phòng lúc {thoiDiemCheckIn:dd/MM/yyyy HH:mm}");
            return Result<bool>.Ok(true);
        }

        /// <summary>
        /// Ghi nhận dịch vụ phụ trợ cho một phòng cụ thể trong hợp đồng (chỉ khi DANG_LUU_TRU - BR-06).
        /// </summary>
        public Result<SuDungDichVu> GhiNhanDichVuDomain(string maSD, string soPhong, DichVu dv, int soLuong, DateTime thoiDiem)
        {
            if (TrangThaiDP != "DANG_LUU_TRU")
                return Result<SuDungDichVu>.Fail($"Chỉ được gọi dịch vụ khi đang lưu trú (hiện tại: {TrangThaiDP}).");
            var ct = ChiTietDatPhongs.FirstOrDefault(x => x.SoPhong == soPhong);
            if (ct == null)
                return Result<SuDungDichVu>.Fail($"Phòng {soPhong} không thuộc hợp đồng {MaDP}.");
            if (soLuong <= 0)
                return Result<SuDungDichVu>.Fail("Số lượng dịch vụ phải lớn hơn 0.");

            var sd = new SuDungDichVu
            {
                MaSD = maSD,
                MaCTDP = ct.MaCTDP,
                MaDV = dv.MaDV,
                ThoiDiemSuDung = thoiDiem,
                SoLuong = soLuong,
                DonGiaChot = dv.DonGiaNiemYet
            };
            ct.SuDungDichVus.Add(sd);
            return Result<SuDungDichVu>.Ok(sd);
        }

        /// <summary>
        /// Quyết toán trả phòng: yêu cầu đang lưu trú và công nợ còn phải thu == 0 (BR-06).
        /// </summary>
        public Result<bool> QuyetToanTraPhongDomain(DateTime thoiDiemCheckOut)
        {
            if (TrangThaiDP != "DANG_LUU_TRU")
                return Result<bool>.Fail($"Chỉ có thể trả phòng khi đơn đang DANG_LUU_TRU (hiện tại: {TrangThaiDP}).");
            decimal conNo = TinhConPhaiThu();
            if (conNo > 0)
                return Result<bool>.Fail($"Chưa thể hoàn tất trả phòng: khách còn nợ {conNo:#,##0} VNĐ.");

            foreach (var ct in ChiTietDatPhongs)
            {
                ct.ThoiDiemCheckOut = thoiDiemCheckOut;
            }
            ChuyenTrangThai("HOAN_TAT", $"Trả phòng & quyết toán hoàn tất lúc {thoiDiemCheckOut:dd/MM/yyyy HH:mm}");
            return Result<bool>.Ok(true);
        }

        /// <summary>
        /// Hủy đơn đặt phòng: chỉ cho phép khi MOI_TAO hoặc DA_XAC_NHAN (BR-06).
        /// </summary>
        public Result<bool> HuyDatPhongDomain(string lyDo)
        {
            if (!CoTheHuy())
                return Result<bool>.Fail($"Không thể hủy hợp đồng khi đang ở trạng thái {TrangThaiDP}.");

            ChuyenTrangThai("DA_HUY", $"Hủy đơn: {lyDo}");
            return Result<bool>.Ok(true);
        }
    }

    public partial class ChiTietDatPhong
    {
        /// <summary>
        /// Chấm điểm đánh giá phòng (1.0 .. 10.0), chỉ hợp lệ sau khi hợp đồng đã HOAN_TAT (BR-09).
        /// </summary>
        public Result<bool> ChamDiemDomain(string trangThaiHopDong, decimal diem)
        {
            if (trangThaiHopDong != "HOAN_TAT")
                return Result<bool>.Fail("Chỉ được phép đánh giá phòng sau khi hợp đồng đã HOAN_TAT.");
            if (diem < 1.0m || diem > 10.0m)
                return Result<bool>.Fail("Điểm đánh giá phải nằm trong khoảng 1.0 đến 10.0.");

            DiemDanhGia = Math.Round(diem, 1);
            return Result<bool>.Ok(true);
        }
    }

    public partial class SuDungDichVu
    {
        public decimal ThanhTien => SoLuong * DonGiaChot;
    }
}
