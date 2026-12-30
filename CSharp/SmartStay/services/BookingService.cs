using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SmartStay.Reporting;
using SmartStay.Strategies;
using SmartStay.Enums;
using SmartStay.Interfaces;
using SmartStay.Models;
using SmartStay.Observers;
using SmartStay.DAO;
using SmartStay.Exceptions;

namespace SmartStay.Services
{
    /// <summary>
    /// Service trung tâm điều phối nghiệp vụ Đặt phòng, Thu ngân, Đổi lịch, Check-in/Check-out thông qua tầng DAO
    /// (dùng chung cho cả giao diện Console Main.cs lẫn giao diện đồ họa WinForms).
    /// </summary>
    public sealed class BookingService
    {
        private readonly SmartStayDataContext _db;
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public AuditLogObserver AuditObserver { get; } = new AuditLogObserver();
        public LoyaltyUpgradeObserver LoyaltyObserver { get; }

        public BookingService(SmartStayDataContext db)
        {
            _db = db;
            LoyaltyObserver = new LoyaltyUpgradeObserver(TinhChiTieuHoanTatLichSu);
        }

        public decimal TinhChiTieuHoanTatLichSu(string maKH)
        {
            var donCu = _db.DatPhongs
                .Where(d => d.MaKH == maKH && d.TrangThaiDP == "HOAN_TAT")
                .ToList();
            return donCu.Sum(d => d.TinhTongPhaiThu());
        }

        public bool KiemTraPhongTrong(string soPhong, KhoangNgayLuuTru khoangYeuCau)
        {
            DateTime tuNgay = khoangYeuCau.TuNgay;
            DateTime denNgay = khoangYeuCau.DenNgay;

            return _db.Phongs.Any(p =>
                p.SoPhong == soPhong
                && p.TrangThaiPhong == "SAN_SANG"
                && !p.ChiTietDatPhongs.Any(ct =>
                    ct.DatPhong.TrangThaiDP != "DA_HUY"
                    && ct.DatPhong.NgayNhanDuKien < denNgay
                    && tuNgay < ct.DatPhong.NgayTraDuKien));
        }

        public bool KiemTraPhongTrong(string soPhong, DateTime tuNgay, DateTime denNgay) =>
            denNgay > tuNgay && KiemTraPhongTrong(soPhong, new KhoangNgayLuuTru(tuNgay, denNgay));

        public List<Phong> LayDanhSachPhongTrong(KhoangNgayLuuTru khoang)
        {
            DateTime tu = khoang.TuNgay;
            DateTime den = khoang.DenNgay;
            return _db.Phongs
                .Where(p => p.TrangThaiPhong == "SAN_SANG"
                         && !p.ChiTietDatPhongs.Any(ct =>
                                ct.DatPhong.TrangThaiDP != "DA_HUY"
                             && ct.DatPhong.NgayNhanDuKien < den
                             && tu < ct.DatPhong.NgayTraDuKien))
                .OrderBy(p => p.HangPhong.DonGiaDemNiemYet)
                .ThenBy(p => p.SoPhong)
                .ToList();
        }

        public string SinhMaDatPhongMoi()
        {
            int max = DatPhongDAO.LayTatCa(_db).Select(x => x.MaDP)
                .Where(m => m.StartsWith("DP") && int.TryParse(m.Substring(2), out _))
                .Select(m => int.Parse(m.Substring(2)))
                .DefaultIfEmpty(0).Max();
            return $"DP{max + 1:D2}";
        }

        public string SinhMaChiTietMoi(int offset = 1)
        {
            int max = DatPhongDAO.LayTatCaChiTiet(_db).Select(x => x.MaCTDP)
                .Where(m => m.StartsWith("CT") && int.TryParse(m.Substring(2), out _))
                .Select(m => int.Parse(m.Substring(2)))
                .DefaultIfEmpty(0).Max();
            return $"CT{max + offset:D2}";
        }

        public string SinhSoPhieuThuMoi()
        {
            int max = PhieuThuDAO.LayTatCa(_db).Select(x => x.SoPhieu)
                .Where(m => m.StartsWith("PT") && int.TryParse(m.Substring(2), out _))
                .Select(m => int.Parse(m.Substring(2)))
                .DefaultIfEmpty(0).Max();
            return $"PT{max + 1:D2}";
        }

        public string SinhMaSuDungDVMoi()
        {
            int max = DichVuDAO.LayTatCaSuDungDichVu(_db).Select(x => x.MaSD)
                .Where(m => m.StartsWith("SD") && int.TryParse(m.Substring(2), out _))
                .Select(m => int.Parse(m.Substring(2)))
                .DefaultIfEmpty(0).Max();
            return $"SD{max + 1:D2}";
        }

        public DatPhong TaoDatPhongMoiLuuDB(
            string maKH,
            string maNVTao,
            KhoangNgayLuuTru khoangLuuTru,
            IDictionary<string, int> danhSachPhongVaSoKhach,
            IChinhSachGiaPhong pricingStrategy)
        {
            if (danhSachPhongVaSoKhach == null || danhSachPhongVaSoKhach.Count == 0)
                throw new SmartStayDomainException("BR-03", "Hợp đồng phải chọn ít nhất 1 phòng.");

            var khach = KhachHangDAO.TimTheoMa(_db, maKH)
                ?? throw new SmartStayDomainException("BR-KH", $"Không tìm thấy khách hàng {maKH}.");

            string maDPMoi = SinhMaDatPhongMoi();
            var dp = new DatPhong
            {
                MaDP = maDPMoi,
                MaKH = khach.MaKH,
                KhachHang = khach,
                MaNVTao = maNVTao,
                NgayTao = DateTime.Now,
                NgayNhanDuKien = khoangLuuTru.TuNgay,
                NgayTraDuKien = khoangLuuTru.DenNgay,
                TrangThaiDP = "MOI_TAO"
            };

            GanObservers(dp);

            int idx = 1;
            foreach (var kv in danhSachPhongVaSoKhach)
            {
                string soPhong = kv.Key;
                int soKhach = kv.Value;

                var phong = PhongDAO.TimPhong(_db, soPhong)
                    ?? throw new PhongKhongKhaDungException(soPhong, $"Không tồn tại phòng {soPhong}.");

                if (!KiemTraPhongTrong(soPhong, khoangLuuTru))
                    throw new PhongKhongKhaDungException(soPhong, $"Phòng {soPhong} không khả dụng hoặc đã trùng lịch trong khoảng {khoangLuuTru}.");

                dp.ThemPhongNgoaiLe(SinhMaChiTietMoi(idx++), phong, phong.HangPhong, soKhach, pricingStrategy);
            }

            DatPhongDAO.ThemMoi(_db, dp);
            return dp;
        }

        public PhieuThu ThuTienHopDongLuuDB(
            string maDP,
            string maNVThu,
            decimal soTien,
            string loaiPhieu,
            PhuongThucThanhToan paymentMethod)
        {
            var dp = LayHopDongGanObserver(maDP);
            var kqLap = paymentMethod.LapPhieuThu(SinhSoPhieuThuMoi(), dp.MaDP, maNVThu, soTien, loaiPhieu, DateTime.Now);
            if (!kqLap.IsSuccess)
                throw new ThanhToanKhongHopLeException(soTien, kqLap.Error);

            var kqGhi = dp.GhiNhanPhieuThuDomain(kqLap.Value);
            if (!kqGhi.IsSuccess)
                throw new ThanhToanKhongHopLeException(soTien, kqGhi.Error);

            PhieuThuDAO.ThemMoi(_db, kqLap.Value);
            return kqLap.Value;
        }

        public void CheckInHopDongLuuDB(string maDP, DateTime thoiDiemCheckIn)
        {
            var dp = LayHopDongGanObserver(maDP);
            var kq = dp.NhanPhongCheckInDomain(thoiDiemCheckIn);
            if (!kq.IsSuccess)
                throw new ViPhamTrangThaiDonException(dp.MaDP, dp.TrangThaiDP, kq.Error);

            _db.SubmitChanges();
        }

        public SuDungDichVu GoiDichVuLuuDB(string maDP, string soPhong, string maDV, int soLuong, DateTime thoiDiem)
        {
            var dp = LayHopDongGanObserver(maDP);
            var dv = DichVuDAO.TimTheoMa(_db, maDV)
                ?? throw new SmartStayDomainException("BR-DV", $"Không tìm thấy dịch vụ {maDV}.");

            var kq = dp.GhiNhanDichVuDomain(SinhMaSuDungDVMoi(), soPhong, dv, soLuong, thoiDiem);
            if (!kq.IsSuccess)
                throw new ViPhamTrangThaiDonException(dp.MaDP, dp.TrangThaiDP, kq.Error);

            DichVuDAO.ThemSuDungDichVu(_db, kq.Value);
            return kq.Value;
        }

        public void TraPhongQuyetToanLuuDB(string maDP, DateTime thoiDiemCheckOut)
        {
            var dp = LayHopDongGanObserver(maDP);
            var kq = dp.QuyetToanTraPhongDomain(thoiDiemCheckOut);
            if (!kq.IsSuccess)
                throw new ViPhamTrangThaiDonException(dp.MaDP, dp.TrangThaiDP, kq.Error);

            _db.SubmitChanges();
        }

        public KetQuaQuyetToanHuyDon HuyHopDongLuuDB(string maDP, DateTime thoiDiemBaoHuy, string lyDo, IChinhSachHuyDon cancelPolicy = null)
        {
            cancelPolicy = cancelPolicy ?? new ChinhSachHuyDonTheoBac();
            var dp = LayHopDongGanObserver(maDP);
            if (!dp.CoTheHuy())
                throw new ViPhamTrangThaiDonException(dp.MaDP, dp.TrangThaiDP, $"Không thể hủy đơn ở trạng thái {dp.TrangThaiDP}.");

            var quyetToanHuy = cancelPolicy.TinhPhiHuyVaHoanCoc(dp.NgayNhanDuKien, thoiDiemBaoHuy, dp.TienCocYeuCau, dp.TinhDaThu());
            dp.HuyDatPhongDomain($"{lyDo} | {quyetToanHuy.DienGiai}");
            _db.SubmitChanges();
            return quyetToanHuy;
        }

        public void ChamDiemPhongLuuDB(string maDP, string soPhong, decimal diem)
        {
            var dp = LayHopDongGanObserver(maDP);
            var ct = dp.ChiTietDatPhongs.FirstOrDefault(x => x.SoPhong == soPhong)
                ?? throw new SmartStayDomainException("BR-09", $"Phòng {soPhong} không thuộc hợp đồng {maDP}.");

            var kq = ct.ChamDiemDomain(dp.TrangThaiDP, diem);
            if (!kq.IsSuccess)
                throw new ViPhamTrangThaiDonException(dp.MaDP, dp.TrangThaiDP, kq.Error);

            _db.SubmitChanges();
        }

        private DatPhong LayHopDongGanObserver(string maDP)
        {
            var dp = DatPhongDAO.TimTheoMa(_db, maDP)
                ?? throw new SmartStayDomainException("BR-DP", $"Không tìm thấy hợp đồng {maDP}.");
            GanObservers(dp);
            return dp;
        }

        private void GanObservers(DatPhong dp)
        {
            AuditObserver.DangKyTheoDoi(dp);
            LoyaltyObserver.DangKyTheoDoi(dp);
        }

        public void ChayDemoKienTrucOOP()
        {
            Console.WriteLine();
            Console.WriteLine(new string('=', 90));
            Console.WriteLine("   PHẦN A — DEMO KIẾN TRÚC OOP, ĐA HÌNH TPH (KH & NV), DAO, OBSERVERS & FOLIO (C#)   ");
            Console.WriteLine(new string('=', 90));

            Console.WriteLine("\n[1] ĐA HÌNH TPH KHÁCH HÀNG (Qua KhachHangDAO -> SQL Server):");
            Console.WriteLine($"{"Mã KH",-7} | {"Kiểu Runtime C#",-18} | {"Mô tả phân hạng",-36} | {"Giảm (3đ,3p)",12} | {"Tỷ lệ cọc",9}");
            Console.WriteLine(new string('-', 90));

            foreach (var kh in KhachHangDAO.LayTatCa(_db))
            {
                Console.WriteLine(
                    $"{kh.MaKH,-7} | {kh.GetType().Name,-18} | {kh.MoTaPhanHang(),-36} | " +
                    $"{kh.TinhTyLeGiam(3, 3).ToString("0.##", Inv) + "%",12} | {kh.TinhTyLeCocYeuCau().ToString("0.##", Inv) + "%",9}");
            }

            Console.WriteLine("\n[2] ĐA HÌNH TPH NHÂN VIÊN (Qua NhanVienDAO -> SQL Server):");
            Console.WriteLine($"{"Mã NV",-7} | {"Kiểu Runtime C#",-14} | {"Họ tên",-22} | {"Chức danh",-28} | {"Lương tháng",13}");
            Console.WriteLine(new string('-', 90));

            foreach (var nv in NhanVienDAO.LayTatCa(_db))
            {
                Console.WriteLine(
                    $"{nv.MaNV,-7} | {nv.GetType().Name,-14} | {nv.HoTen,-22} | {nv.MoTaChucDanh(),-28} | {nv.TinhLuongThang().ToString("#,##0", Inv),13}");
            }

            var k1 = new KhoangNgayLuuTru(new DateTime(2026, 12, 20), new DateTime(2026, 12, 22));
            var k2 = new KhoangNgayLuuTru(new DateTime(2026, 12, 22), new DateTime(2026, 12, 25));
            var k3 = new KhoangNgayLuuTru(new DateTime(2026, 12, 21), new DateTime(2026, 12, 23));
            Console.WriteLine($"\n[3] VALUE OBJECT & NẠP CHỒNG TOÁN TỬ (&): {k1} & {k2} (Nối tiếp) = {k1 & k2} | {k1} & {k3} (Đè lịch) = {k1 & k3}");

            Console.WriteLine("\n[4] VÒNG ĐỜI HỢP ĐỒNG + ĐỔI LỊCH + MULTI-CAST OBSERVERS (AUDIT & NÂNG HẠNG THẺ VIP):");
            var tvSilver = new KhachThanhVien
            {
                MaKH = "KH-VIP",
                HoTen = "Lâm Minh Nhật",
                CCCD_Passport = "079099887766",
                SoDienThoai = "0912345678",
                LoaiKhach = "MEMBER",
                HangThe = "SILVER"
            };
            var p301 = PhongDAO.TimPhong(_db, "P301");
            var p401 = PhongDAO.TimPhong(_db, "P401");
            var dvSpa = DichVuDAO.TimTheoMa(_db, "DV04");

            var donDemo = new DatPhong
            {
                MaDP = "DP-DEMO",
                MaKH = tvSilver.MaKH,
                KhachHang = tvSilver,
                MaNVTao = "NV01",
                NgayTao = new DateTime(2026, 12, 10, 9, 0, 0),
                NgayNhanDuKien = k1.TuNgay,
                NgayTraDuKien = k1.DenNgay,
                TrangThaiDP = "MOI_TAO"
            };

            var demoAudit = new AuditLogObserver();
            var demoLoyalty = new LoyaltyUpgradeObserver(_ => 0m);
            demoAudit.DangKyTheoDoi(donDemo);
            demoLoyalty.DangKyTheoDoi(donDemo);

            try
            {
                donDemo.ThemPhongNgoaiLe("CT-ERR", p301, p301.HangPhong, 9, new GiaNgayThuongStrategy());
            }
            catch (VuotSucChuaPhongException ex)
            {
                Console.WriteLine($"   • Bắt ngoại lệ [{ex.GetType().Name} - {ex.MaQuyTac}]: {ex.Message}");
            }

            try
            {
                p401.HangPhong.XacThucDacQuyenVipLounge(tvSilver);
            }
            catch (KhongCoQuyenVipException ex)
            {
                Console.WriteLine($"   • Bắt ngoại lệ [{ex.GetType().Name} - {ex.MaQuyTac}]: {ex.Message}");
            }

            IChinhSachGiaPhong muaLe = new GiaMuaCaoDiemStrategy(1.20m);
            donDemo.ThemPhongNgoaiLe("CT-D1", p301, p301.HangPhong, 2, muaLe);
            donDemo.ThemPhongNgoaiLe("CT-D2", p401, p401.HangPhong, 4, muaLe);

            PhuongThucThanhToan qrPay = new ChuyenKhoanQRPayment("VCB-QR-998811");
            donDemo.GhiNhanPhieuThuDomain(qrPay.LapPhieuThu("PT-D1", donDemo.MaDP, "NV02", donDemo.TienCocYeuCau, "DAT_COC", new DateTime(2026, 12, 10, 10, 0, 0)).Value);
            donDemo.NhanPhongCheckInDomain(new DateTime(2026, 12, 20, 14, 0, 0));
            donDemo.GhiNhanDichVuDomain("SD-D1", "P401", dvSpa, 2, new DateTime(2026, 12, 21, 16, 0, 0));

            PhuongThucThanhToan cardPay = new TheNganHangPayment("**** **** **** 4567");
            donDemo.GhiNhanPhieuThuDomain(cardPay.LapPhieuThu("PT-D2", donDemo.MaDP, "NV02", donDemo.TinhConPhaiThu(), "QUYET_TOAN", new DateTime(2026, 12, 22, 14, 20, 0)).Value);

            donDemo.QuyetToanTraPhongDomain(new DateTime(2026, 12, 22, 14, 30, 0));
            donDemo.DanhSachPhongChiDoc.First().ChamDiemDomain(donDemo.TrangThaiDP, 9.8m);

            foreach (var log in demoAudit.NhatKy) Console.WriteLine("   " + log);
            foreach (var upg in demoLoyalty.LichSuNangHang) Console.WriteLine("   " + upg);

            var cancelPolicy = new ChinhSachHuyDonTheoBac();
            var phat2Ngay = cancelPolicy.TinhPhiHuyVaHoanCoc(new DateTime(2026, 12, 20), new DateTime(2026, 12, 19), 2000000m, 2000000m);
            var phat5Ngay = cancelPolicy.TinhPhiHuyVaHoanCoc(new DateTime(2026, 12, 20), new DateTime(2026, 12, 15), 2000000m, 2000000m);
            Console.WriteLine($"\n[5] CHÍNH SÁCH HỦY ĐƠN: Báo trước 5 ngày -> Phạt {phat5Ngay.TienPhatHuyDon:#,##0}, Hoàn {phat5Ngay.TienHoanTraKhach:#,##0} | Báo trước 1 ngày -> Phạt {phat2Ngay.TienPhatHuyDon:#,##0}");

            Console.WriteLine("\n[6] BẢN IN HÓA ĐƠN QUYẾT TOÁN CHI TIẾT (HOTEL GUEST FOLIO):");
            Console.WriteLine(HotelFolioFormatter.TaoBanInFolio(donDemo));
        }
    }
}
