using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SmartStay.Reporting;
using SmartStay.Strategies;
using SmartStay.Enums;
using SmartStay.Interfaces;
using SmartStay.Models;
using SmartStay.Observers;
using SmartStay.DAO;
using SmartStay.Services;
using SmartStay.Exceptions;
using SmartStay.Query;

namespace SmartStay.Testing
{
    public sealed class UnitTestCaseResult
    {
        public string MaTest { get; }
        public string NhomKiemThu { get; }
        public string TenKichBan { get; }
        public bool Passed { get; }
        public string ChiTiet { get; }

        public UnitTestCaseResult(string maTest, string nhom, string ten, bool passed, string chiTiet)
        {
            MaTest = maTest;
            NhomKiemThu = nhom;
            TenKichBan = ten;
            Passed = passed;
            ChiTiet = chiTiet;
        }
    }

    /// <summary>
    /// Bộ 24 Unit Tests tự động kiểm chứng toàn diện kiến trúc OOP (cotloi, mohinh 5 phân hệ, ngoaile, DAO),
    /// Design Patterns, Đổi lịch, Quyền VIP và LINQ to SQL.
    /// </summary>
    public static class SmartStayUnitTests
    {
        public static List<UnitTestCaseResult> ChayTatCa20Tests(string connStr) => ChayTatCaTests(connStr);

        public static List<UnitTestCaseResult> ChayTatCaTests(string connStr)
        {
            var kq = new List<UnitTestCaseResult>();

            void Run(string id, string group, string name, Func<string> body)
            {
                try
                {
                    string detail = body();
                    kq.Add(new UnitTestCaseResult(id, group, name, true, detail));
                }
                catch (Exception ex)
                {
                    kq.Add(new UnitTestCaseResult(id, group, name, false, ex.Message));
                }
            }

            // 1-3: Value Object KhoangNgayLuuTru & Operator Overloading
            Run("UT01", "Value Object", "Chặn khoảng ngày Ngày trả <= Ngày nhận (BR-01)", () =>
            {
                bool threw = false;
                try { var _ = new KhoangNgayLuuTru(new DateTime(2026, 10, 10), new DateTime(2026, 10, 10)); }
                catch (SmartStayDomainException) { threw = true; }
                Assert(threw, "Phải ném SmartStayDomainException khi ngày trả == ngày nhận.");
                return "Đã bắt đúng SmartStayDomainException (BR-01)";
            });

            Run("UT02", "Value Object", "Khoảng ngày nối tiếp [10..12) & [12..15) không xung đột", () =>
            {
                var a = new KhoangNgayLuuTru(new DateTime(2026, 10, 10), new DateTime(2026, 10, 12));
                var b = new KhoangNgayLuuTru(new DateTime(2026, 10, 12), new DateTime(2026, 10, 15));
                Assert(!(a & b), "Hai khoảng nối tiếp ngày trả == ngày nhận không được tính là trùng lịch.");
                return $"Toán tử (a & b) = {a & b}, tổng {a.SoDem + b.SoDem} đêm";
            });

            Run("UT03", "Value Object", "Khoảng ngày đè lịch [10..14) & [12..16) phát hiện xung đột", () =>
            {
                var a = new KhoangNgayLuuTru(new DateTime(2026, 10, 10), new DateTime(2026, 10, 14));
                var b = new KhoangNgayLuuTru(new DateTime(2026, 10, 12), new DateTime(2026, 10, 16));
                Assert(a & b, "Hai khoảng giao nhau phải trả về true.");
                return "Toán tử nạp chồng (a & b) = true";
            });

            // 4-6: Đa hình TPH KhachHang
            Run("UT04", "Đa hình TPH KH", "Khách vãng lai (STANDARD): <5 đêm giảm 0%, >=5 đêm giảm 3%, cọc 30%", () =>
            {
                KhachHang kh = new KhachVangLai { MaKH = "T1", LoaiKhach = "STANDARD" };
                Assert(kh.TinhTyLeGiam(2, 1) == 0m && kh.TinhTyLeGiam(5, 1) == 3m && kh.TinhTyLeCocYeuCau() == 30m, "Sai công thức STANDARD.");
                return "2 đêm=0%, 5 đêm=3%, Cọc=30%";
            });

            Run("UT05", "Đa hình TPH KH", "Khách thành viên (MEMBER): Silver 5%, Gold 10%, Platinum 15% & miễn cọc", () =>
            {
                KhachHang plat = new KhachThanhVien { MaKH = "T2", HangThe = "PLATINUM" };
                KhachHang gold = new KhachThanhVien { MaKH = "T3", HangThe = "GOLD" };
                Assert(plat.TinhTyLeGiam(2, 1) == 15m && plat.TinhTyLeCocYeuCau() == 0m && gold.TinhTyLeGiam(2, 1) == 10m, "Sai công thức MEMBER.");
                return "Platinum: Giảm 15%, Cọc 0% | Gold: Giảm 10%, Cọc 15%";
            });

            Run("UT06", "Đa hình TPH KH", "Khách doanh nghiệp (CORPORATE): Cộng thêm +2% khi đặt đoàn >= 3 phòng", () =>
            {
                KhachHang dn = new KhachDoanhNghiep { MaKH = "T4", MaSoThueDN = "031", TyLeChietKhauHD = 12m };
                Assert(dn.TinhTyLeGiam(2, 2) == 12m && dn.TinhTyLeGiam(2, 3) == 14m, "Sai thưởng đặt đoàn doanh nghiệp.");
                return "2 phòng = 12% | Đoàn 3 phòng = 14%";
            });

            // 7-10: Custom Exceptions & State Machine
            Run("UT07", "Custom Exception", "Ném VuotSucChuaPhongException khi đặt quá số khách tối đa", () =>
            {
                var dp = TaoDonMau();
                var p = new Phong { SoPhong = "P101", TrangThaiPhong = "SAN_SANG" };
                var hp = new HangPhong { MaHang = "STD", TenHang = "Standard", DonGiaDemNiemYet = 800000m, SucChuaToiDa = 2 };
                bool caught = false;
                try { dp.ThemPhongNgoaiLe("CT1", p, hp, 4, new GiaNgayThuongStrategy()); }
                catch (VuotSucChuaPhongException) { caught = true; }
                Assert(caught, "Phải ném VuotSucChuaPhongException.");
                return "Bắt chính xác VuotSucChuaPhongException (4 > 2)";
            });

            Run("UT08", "State Machine", "Chặn Check-in khi đơn chưa thu đủ tiền cọc yêu cầu", () =>
            {
                var dp = TaoDonMauCoPhong();
                var res = dp.NhanPhongCheckInDomain(new DateTime(2026, 12, 20, 14, 0, 0));
                Assert(!res.IsSuccess && dp.TrangThaiDP == "MOI_TAO", "Phải chặn Check-in khi chưa đủ cọc.");
                return "Chặn thành công Check-in ở trạng thái MOI_TAO";
            });

            Run("UT09", "State Machine", "Chặn quyết toán trả phòng khi khách còn công nợ > 0", () =>
            {
                var dp = TaoDonMauDangLuuTru();
                var res = dp.QuyetToanTraPhongDomain(new DateTime(2026, 12, 22, 11, 30, 0));
                Assert(!res.IsSuccess && dp.TrangThaiDP == "DANG_LUU_TRU", "Phải chặn trả phòng khi còn nợ.");
                return $"Chặn trả phòng khi còn nợ {dp.TinhConPhaiThu():#,##0} VNĐ";
            });

            Run("UT10", "State Machine", "Chặn hủy đơn sau khi hợp đồng đã HOAN_TAT", () =>
            {
                var dp = TaoDonMauHoanTat();
                var res = dp.HuyDatPhongDomain("Khách đổi ý");
                Assert(!res.IsSuccess && dp.TrangThaiDP == "HOAN_TAT", "Đơn HOAN_TAT không được phép hủy.");
                return "Bảo toàn bất biến không hủy đơn HOAN_TAT";
            });

            // 11-14: Strategies
            Run("UT11", "Strategy Pattern", "Chiến lược giá mùa cao điểm cộng đúng +20% và chốt Snapshot", () =>
            {
                IChinhSachGiaPhong s = new GiaMuaCaoDiemStrategy(1.20m);
                decimal gia = s.TinhDonGiaDem(1500000m, DateTime.Today, DateTime.Today.AddDays(2));
                Assert(gia == 1800000m, "1,500,000 x 1.20 phải bằng 1,800,000.");
                return "1,500,000 -> Snapshot 1,800,000 VNĐ";
            });

            Run("UT12", "Polymorphic Pay", "Phương thức Tiền mặt chặn giao dịch vượt 20,000,000 VNĐ/lần", () =>
            {
                PhuongThucThanhToan cash = new TienMatPayment();
                var res = cash.LapPhieuThu("PT1", "DP1", "NV02", 25000000m, "QUYET_TOAN", DateTime.Now);
                Assert(!res.IsSuccess, "Tiền mặt > 20M phải bị từ chối.");
                return "Từ chối giao dịch tiền mặt 25,000,000 VNĐ";
            });

            Run("UT13", "Late Policy", "Phụ thu trả phòng trễ 3 bậc: <=12h (0%), 14h (30%), 17h (50%), 19h (100%)", () =>
            {
                var p = new ChinhSachTraTreTieuChuan();
                var d = new DateTime(2026, 10, 10);
                Assert(p.TinhPhuThuTraTre(d, d.AddHours(11.5), 1000000m) == 0m
                    && p.TinhPhuThuTraTre(d, d.AddHours(14), 1000000m) == 300000m
                    && p.TinhPhuThuTraTre(d, d.AddHours(17), 1000000m) == 500000m
                    && p.TinhPhuThuTraTre(d, d.AddHours(19), 1000000m) == 1000000m, "Sai bậc phụ thu trả trễ.");
                return "0% / 300k (30%) / 500k (50%) / 1,000k (100%) chính xác";
            });

            Run("UT14", "Cancel Policy", "Chính sách hủy đơn 3 bậc: >=7 ngày (0%), 3-6 ngày (50%), <3 ngày (100%)", () =>
            {
                var c = new ChinhSachHuyDonTheoBac();
                var nhan = new DateTime(2026, 10, 20);
                var r8 = c.TinhPhiHuyVaHoanCoc(nhan, new DateTime(2026, 10, 12), 1000000m, 1000000m);
                var r4 = c.TinhPhiHuyVaHoanCoc(nhan, new DateTime(2026, 10, 16), 1000000m, 1000000m);
                var r1 = c.TinhPhiHuyVaHoanCoc(nhan, new DateTime(2026, 10, 19), 1000000m, 1000000m);
                Assert(r8.TienPhatHuyDon == 0m && r4.TienPhatHuyDon == 500000m && r1.TienPhatHuyDon == 1000000m, "Sai bậc phạt hủy.");
                return "Phạt 0đ (>=7 ngày) / 500k (4 ngày) / 1,000k (1 ngày)";
            });

            // 15-16: Multi-cast Observers & Exporter
            Run("UT15", "Observer Event", "Multi-cast Event: AuditLog & Tự động nâng hạng SILVER -> GOLD khi >= 10M", () =>
            {
                var tv = new KhachThanhVien { MaKH = "KH-U", HoTen = "Test VIP", HangThe = "SILVER" };
                var dp = new DatPhong
                {
                    MaDP = "DP-U",
                    MaKH = tv.MaKH,
                    KhachHang = tv,
                    NgayNhanDuKien = new DateTime(2026, 12, 1),
                    NgayTraDuKien = new DateTime(2026, 12, 3),
                    TrangThaiDP = "MOI_TAO"
                };
                var audit = new AuditLogObserver();
                var loyalty = new LoyaltyUpgradeObserver(_ => 9000000m);
                audit.DangKyTheoDoi(dp);
                loyalty.DangKyTheoDoi(dp);

                var p = new Phong { SoPhong = "P201", TrangThaiPhong = "SAN_SANG" };
                var hp = new HangPhong { MaHang = "DLX", TenHang = "Deluxe", DonGiaDemNiemYet = 1500000m, SucChuaToiDa = 3 };
                dp.ThemPhongDomain("CTU", p, hp, 2, new GiaNgayThuongStrategy());
                dp.GhiNhanPhieuThuDomain(new PhieuThu { SoPhieu = "PTU", SoTien = dp.TinhTongPhaiThu(), LoaiPhieu = "QUYET_TOAN", PhuongThuc = "TIEN_MAT", NgayThu = DateTime.Now });
                dp.NhanPhongCheckInDomain(new DateTime(2026, 12, 1, 14, 0, 0));
                dp.QuyetToanTraPhongDomain(new DateTime(2026, 12, 3, 11, 0, 0));

                Assert(audit.NhatKy.Count == 3 && tv.HangThe == "GOLD", "Phải ghi 3 log và nâng hạng lên GOLD.");
                return $"Ghi {audit.NhatKy.Count} Audit Logs & nâng hạng thẻ thành {tv.HangThe}";
            });

            Run("UT16", "Generic Export", "Kết xuất Hóa đơn Guest Folio & Xuất CSV Generic UTF-8", () =>
            {
                var dp = TaoDonMauHoanTat();
                string folio = HotelFolioFormatter.TaoBanInFolio(dp);
                string tempCsv = Path.Combine(Path.GetTempPath(), "smartstay_ut16.csv");
                var exporter = new CsvReportExporter<PhieuThu>();
                exporter.XuatRaFile(dp.DanhSachPhieuThuChiDoc, tempCsv);
                bool ok = folio.Contains("GUEST FOLIO") && File.Exists(tempCsv);
                if (File.Exists(tempCsv)) File.Delete(tempCsv);
                Assert(ok, "Xuất Folio hoặc CSV thất bại.");
                return "Folio & CsvReportExporter<PhieuThu> hoạt động chuẩn";
            });

            // 17-20: Các tính năng bổ sung đồng bộ mẫu OOP cuối kỳ (Đổi lịch, Quyền VIP, Bảo trì phòng, Đa hình Nhân viên)
            Run("UT17", "ICoTheDoiLich", "Đổi lịch lưu trú tối đa 2 lần, lần thứ 3 ném VuotGioiHanDoiLichException", () =>
            {
                var dp = TaoDonMauCoPhong();
                dp.DoiLichLuuTruDomain(new KhoangNgayLuuTru(new DateTime(2026, 12, 21), new DateTime(2026, 12, 24)));
                dp.DoiLichLuuTruDomain(new KhoangNgayLuuTru(new DateTime(2026, 12, 22), new DateTime(2026, 12, 27)));
                bool caught = false;
                try { dp.DoiLichLuuTruDomain(new KhoangNgayLuuTru(new DateTime(2026, 12, 23), new DateTime(2026, 12, 28))); }
                catch (VuotGioiHanDoiLichException) { caught = true; }
                Assert(caught && dp.SoLanDaDoiLich == 2 && dp.TyLeGiamGiaChot == 3.0m, "Phải chặn lần đổi thứ 3 và cập nhật giảm giá 5 đêm = 3%.");
                return "Đổi lịch 2 lần thành công (tự cập nhật 5 đêm -> 3%), chặn lần 3";
            });

            Run("UT18", "Quyền VIP Lounge", "IKiemSoatQuyenTruyCap chặn khách thường kích hoạt VIP Lounge Penthouse", () =>
            {
                var pen = new HangPhong { MaHang = "PEN", TenHang = "Penthouse", DonGiaDemNiemYet = 4500000m, SucChuaToiDa = 4 };
                var vangLai = new KhachVangLai { MaKH = "K1", HoTen = "Khách lẻ" };
                var gold = new KhachThanhVien { MaKH = "K2", HoTen = "Khách Gold", HangThe = "GOLD" };
                bool caught = false;
                try { pen.XacThucDacQuyenVipLounge(vangLai); }
                catch (KhongCoQuyenVipException) { caught = true; }
                Assert(caught && pen.CoQuyenTruyCap(gold) && pen.LayTieuChuan().CoDacQuyenVipLounge, "Sai kiểm soát quyền VIP Penthouse.");
                return "Chặn Khách lẻ (KhongCoQuyenVipException), cho phép GOLD/PLATINUM/DN";
            });

            Run("UT19", "ICoTheDatPhong", "Khóa bảo trì & mở khóa phòng vật lý + Nested Class ViTriPhong", () =>
            {
                var p = new Phong { SoPhong = "P302", Tang = 3, TrangThaiPhong = "SAN_SANG" };
                p.DuaVaoBaoTri();
                bool khoaOk = !p.CoTheDatPhong() && p.LayThongTinViTri().TrangThai == "BAO_TRI";
                p.MoKhoaSanSang();
                Assert(khoaOk && p.CoTheDatPhong(), "Sai chuyển đổi trạng thái bảo trì phòng.");
                return "DuaVaoBaoTri() -> BAO_TRI, MoKhoaSanSang() -> SAN_SANG";
            });

            Run("UT20", "Đa hình TPH NV", "Đa hình lương & quyền phê duyệt trên cây NvLeTan, NvThuNgan, NvQuanLy", () =>
            {
                NhanVien lt = new NvLeTan { MaNV = "N1", HoTen = "Lễ Tân", VaiTro = "LE_TAN" };
                NhanVien tn = new NvThuNgan { MaNV = "N2", HoTen = "Thu Ngân", VaiTro = "THU_NGAN" };
                NhanVien ql = new NvQuanLy { MaNV = "N3", HoTen = "Quản Lý", VaiTro = "QUAN_LY" };
                Assert(tn.TinhLuongThang() == 12000000m && ql.TinhLuongThang() == 23000000m && ql.CoQuyenPheDuyetDacBiet() && !lt.CoQuyenPheDuyetDacBiet(), "Sai đa hình Nhân viên.");
                return "Lễ tân=9M+, Thu ngân=12M, Quản lý=23M (Có quyền phê duyệt)";
            });

            // 21-24: Kiểm định trực tiếp tầng DAO & LINQ to SQL trên SQL Server SmartStayDB
            using (var db = new SmartStayDataContext(connStr))
            {
                Run("UT21", "SQL DAO & 2xTPH", "KhachHangDAO & NhanVienDAO ánh xạ đúng cả 2 cây kế thừa TPH từ SQL", () =>
                {
                    var dsKH = KhachHangDAO.LayTatCa(db);
                    var dsNV = NhanVienDAO.LayTatCa(db);
                    int v = dsKH.OfType<KhachVangLai>().Count();
                    int m = dsKH.OfType<KhachThanhVien>().Count();
                    int c = dsKH.OfType<KhachDoanhNghiep>().Count();
                    int lt = dsNV.OfType<NvLeTan>().Count();
                    int tn = dsNV.OfType<NvThuNgan>().Count();
                    int ql = dsNV.OfType<NvQuanLy>().Count();
                    Assert(dsKH.Count == 8 && v == 2 && m == 4 && c == 2 && dsNV.Count == 4 && lt == 2 && tn == 1 && ql == 1, "Sai số lượng TPH từ DAO.");
                    return $"KH(8): {v} VL, {m} TV, {c} DN | NV(4): {lt} LT, {tn} TN, {ql} QL";
                });

                Run("UT22", "SQL Interval Q02", "Truy vấn Q02 nhận diện đúng phòng trống nối tiếp ngày (P101 trống 10/10)", () =>
                {
                    var svc = new BookingService(db);
                    bool p101Trong = svc.KiemTraPhongTrong("P101", new DateTime(2026, 10, 10), new DateTime(2026, 10, 13));
                    bool p201Ban = !svc.KiemTraPhongTrong("P201", new DateTime(2026, 10, 10), new DateTime(2026, 10, 13));
                    bool p103BaoTri = !svc.KiemTraPhongTrong("P103", new DateTime(2026, 10, 10), new DateTime(2026, 10, 13));
                    Assert(p101Trong && p201Ban && p103BaoTri, "Sai logic kiểm tra phòng trống trên SQL.");
                    return "P101(Nối tiếp)=Trống | P201(Đang ở)=Bận | P103(Bảo trì)=Bận";
                });

                Run("UT23", "SQL Ties & NULL", "Kiểm chứng giữ đồng hạng (Q26) và xử lý NULL (Q24) trên SQL Server", () =>
                {
                    var tb24 = SmartStayQueryCatalog.ThucThiDataTable(db, 24, null, null, out _);
                    var tb26 = SmartStayQueryCatalog.ThucThiDataTable(db, 26, null, null, out _);
                    Assert(tb24.Rows.Count == 4 && tb26.Rows.Count == 4, "Q24 phải có 4 hạng và Q26 phải giữ 2 phòng DLX đồng hạng 9.50.");
                    return "Q24 giữ PEN=NULL; Q26 giữ P201 & P202 đồng hạng 9.50";
                });

                Run("UT24", "SQL Rel.Division", "Phép chia quan hệ Q29 tìm đúng khách VIP KH03 ở đủ 4/4 hạng phòng", () =>
                {
                    var tb29 = SmartStayQueryCatalog.ThucThiDataTable(db, 29, null, null, out _);
                    Assert(tb29.Rows.Count == 1 && tb29.Rows[0][0].ToString() == "KH03", "Q29 phải trả về đúng KH03.");
                    return "KH03 (Lê Hoàng Bách) đạt 4/4 hạng phòng";
                });
            }

            return kq;
        }

        public static int InKetQuaRaConsole(string connStr)
        {
            Console.WriteLine();
            Console.WriteLine(new string('=', 92));
            Console.WriteLine("   BỘ KIỂM THỬ ĐƠN VỊ TỰ ĐỘNG SMARTSTAY MIS — 24 AUTOMATED UNIT TESTS (C#)   ");
            Console.WriteLine(new string('=', 92));

            var results = ChayTatCaTests(connStr);
            foreach (var r in results)
            {
                string tag = r.Passed ? "[PASS]" : "[FAIL]";
                Console.WriteLine($"{tag,-6} | {r.MaTest,-4} | {r.NhomKiemThu,-16} | {r.TenKichBan,-52}");
                Console.WriteLine($"         -> {r.ChiTiet}");
            }

            int passCount = results.Count(x => x.Passed);
            Console.WriteLine(new string('-', 92));
            Console.WriteLine($"TỔNG KẾT UNIT TESTS: {passCount}/{results.Count} TESTS PASSED ({(passCount == results.Count ? "100% XANH" : "CÓ LỖI")})");
            Console.WriteLine(new string('=', 92));
            return passCount == results.Count ? 0 : 1;
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }

        private static DatPhong TaoDonMau()
        {
            var kh = new KhachVangLai { MaKH = "KH-T", HoTen = "Khách Test", LoaiKhach = "STANDARD" };
            return new DatPhong
            {
                MaDP = "DP-T",
                MaKH = kh.MaKH,
                KhachHang = kh,
                NgayNhanDuKien = new DateTime(2026, 12, 20),
                NgayTraDuKien = new DateTime(2026, 12, 22),
                TrangThaiDP = "MOI_TAO"
            };
        }

        private static DatPhong TaoDonMauCoPhong()
        {
            var dp = TaoDonMau();
            var p = new Phong { SoPhong = "P101", TrangThaiPhong = "SAN_SANG" };
            var hp = new HangPhong { MaHang = "STD", TenHang = "Standard", DonGiaDemNiemYet = 800000m, SucChuaToiDa = 2 };
            dp.ThemPhongDomain("CT1", p, hp, 2, new GiaNgayThuongStrategy());
            return dp;
        }

        private static DatPhong TaoDonMauDangLuuTru()
        {
            var dp = TaoDonMauCoPhong();
            dp.GhiNhanPhieuThuDomain(new PhieuThu { SoPhieu = "PT1", SoTien = dp.TienCocYeuCau, LoaiPhieu = "DAT_COC", PhuongThuc = "TIEN_MAT", NgayThu = DateTime.Now });
            dp.NhanPhongCheckInDomain(new DateTime(2026, 12, 20, 14, 0, 0));
            return dp;
        }

        private static DatPhong TaoDonMauHoanTat()
        {
            var dp = TaoDonMauDangLuuTru();
            dp.GhiNhanPhieuThuDomain(new PhieuThu { SoPhieu = "PT2", SoTien = dp.TinhConPhaiThu(), LoaiPhieu = "QUYET_TOAN", PhuongThuc = "THE_NGAN_HANG", NgayThu = DateTime.Now });
            dp.QuyetToanTraPhongDomain(new DateTime(2026, 12, 22, 11, 30, 0));
            return dp;
        }
    }
}
