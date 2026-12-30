package testing;

import dao.*;
import reporting.HotelFolioFormatter;
import strategies.*;
import model.KhoangNgayLuuTru;
import model.Result;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.function.Supplier;
import model.datphong.*;
import model.khachhang.*;
import model.nhanvien.*;
import model.phong.*;
import services.BookingService;
import exceptions.*;
import observer.AuditLogObserver;
import observer.LoyaltyUpgradeObserver;

public final class SmartStayUnitTests {

    public static int inKetQuaRaConsole() {
        System.out.println();
        System.out.println("============================================================================================");
        System.out.println("   BỘ KIỂM THỬ ĐƠN VỊ TỰ ĐỘNG SMARTSTAY MIS — 24 AUTOMATED UNIT TESTS (JAVA) ");
        System.out.println("============================================================================================");

        List<String[]> results = new ArrayList<>();
        int passed = 0;

        SmartStayDatabase store = SmartStayDatabase.createSeededStore();

        passed += run(results, "UT01", "Value Object", "Chặn khoảng ngày Ngày trả <= Ngày nhận (BR-01)", () -> {
            boolean threw = false;
            try { new KhoangNgayLuuTru(LocalDate.of(2026,10,10), LocalDate.of(2026,10,10)); }
            catch (SmartStayDomainException ex) { threw = true; }
            check(threw, "Phải ném SmartStayDomainException");
            return "Đã bắt đúng SmartStayDomainException (BR-01)";
        });

        passed += run(results, "UT02", "Value Object", "Khoảng ngày nối tiếp [10..12) & [12..15) không xung đột", () -> {
            KhoangNgayLuuTru a = new KhoangNgayLuuTru(LocalDate.of(2026,10,10), LocalDate.of(2026,10,12));
            KhoangNgayLuuTru b = new KhoangNgayLuuTru(LocalDate.of(2026,10,12), LocalDate.of(2026,10,15));
            check(!a.giaoNhauVoi(b), "Nối tiếp không được trùng lịch");
            return "giaoNhauVoi = false, tổng " + (a.getSoDem() + b.getSoDem()) + " đêm";
        });

        passed += run(results, "UT03", "Value Object", "Khoảng ngày đè lịch [10..14) & [12..16) phát hiện xung đột", () -> {
            KhoangNgayLuuTru a = new KhoangNgayLuuTru(LocalDate.of(2026,10,10), LocalDate.of(2026,10,14));
            KhoangNgayLuuTru b = new KhoangNgayLuuTru(LocalDate.of(2026,10,12), LocalDate.of(2026,10,16));
            check(a.giaoNhauVoi(b), "Phải giao nhau");
            return "giaoNhauVoi = true";
        });

        passed += run(results, "UT04", "Đa hình TPH KH", "Khách vãng lai (STANDARD): <5 đêm giảm 0%, >=5 đêm giảm 3%, cọc 30%", () -> {
            KhachHang kh = new KhachVangLai("T1", "A", "1", "0");
            check(kh.tinhTyLeGiam(2,1) == 0.0 && kh.tinhTyLeGiam(5,1) == 3.0 && kh.tinhTyLeCocYeuCau() == 30.0, "Sai STANDARD");
            return "2 đêm=0%, 5 đêm=3%, Cọc=30%";
        });

        passed += run(results, "UT05", "Đa hình TPH KH", "Khách thành viên (MEMBER): Platinum 15% miễn cọc, Gold 10%", () -> {
            KhachHang plat = new KhachThanhVien("T2", "B", "2", "0", "PLATINUM");
            KhachHang gold = new KhachThanhVien("T3", "C", "3", "0", "GOLD");
            check(plat.tinhTyLeGiam(2,1) == 15.0 && plat.tinhTyLeCocYeuCau() == 0.0 && gold.tinhTyLeGiam(2,1) == 10.0, "Sai MEMBER");
            return "Platinum: Giảm 15%, Cọc 0% | Gold: Giảm 10%";
        });

        passed += run(results, "UT06", "Đa hình TPH KH", "Khách doanh nghiệp (CORPORATE): Cộng +2% khi đặt đoàn >= 3 phòng", () -> {
            KhachHang dn = new KhachDoanhNghiep("T4", "DN", "4", "0", "031", 12.0);
            check(dn.tinhTyLeGiam(2,2) == 12.0 && dn.tinhTyLeGiam(2,3) == 14.0, "Sai CORPORATE");
            return "2 phòng=12% | Đoàn 3 phòng=14%";
        });

        passed += run(results, "UT07", "Custom Exception", "Ném VuotSucChuaPhongException khi đặt quá số khách tối đa", () -> {
            DatPhong dp = taoDonMau();
            Phong p = new Phong("P101", 1, "STD", "SAN_SANG");
            HangPhong hp = new HangPhong("STD", "Standard", 800000, 2);
            boolean caught = false;
            try { dp.themPhongNgoaiLe("CT1", p, hp, 4, new KhachVangLai("K","K","1","0"), new GiaNgayThuongStrategy()); }
            catch (VuotSucChuaPhongException ex) { caught = true; }
            check(caught, "Phải ném VuotSucChuaPhongException");
            return "Bắt chính xác VuotSucChuaPhongException (4 > 2)";
        });

        passed += run(results, "UT08", "State Machine", "Chặn Check-in khi đơn chưa thu đủ tiền cọc yêu cầu", () -> {
            DatPhong dp = taoDonCoPhong();
            Result<Boolean> r = dp.nhanPhongCheckInDomain(LocalDateTime.of(2026,12,20,14,0));
            check(!r.isSuccess() && "MOI_TAO".equals(dp.getTrangThaiDP()), "Phải chặn Check-in");
            return "Chặn thành công Check-in ở trạng thái MOI_TAO";
        });

        passed += run(results, "UT09", "State Machine", "Chặn quyết toán trả phòng khi khách còn công nợ > 0", () -> {
            DatPhong dp = taoDonDangLuuTru();
            Result<Boolean> r = dp.quyetToanTraPhongDomain(LocalDateTime.of(2026,12,22,11,30));
            check(!r.isSuccess() && "DANG_LUU_TRU".equals(dp.getTrangThaiDP()), "Phải chặn trả phòng");
            return "Chặn trả phòng khi còn công nợ > 0";
        });

        passed += run(results, "UT10", "State Machine", "Chặn hủy đơn sau khi hợp đồng đã HOAN_TAT", () -> {
            DatPhong dp = taoDonHoanTat();
            Result<Boolean> r = dp.huyDatPhong("Đổi ý");
            check(!r.isSuccess() && "HOAN_TAT".equals(dp.getTrangThaiDP()), "Không được hủy đơn HOAN_TAT");
            return "Bảo toàn bất biến không hủy đơn HOAN_TAT";
        });

        passed += run(results, "UT11", "Strategy Pattern", "Chiến lược giá mùa cao điểm cộng đúng +20%", () -> {
            IChinhSachGiaPhong s = new GiaMuaCaoDiemStrategy(1.20);
            long gia = s.tinhDonGiaDem(1_500_000L, LocalDate.now(), LocalDate.now().plusDays(2));
            check(gia == 1_800_000L, "Phải bằng 1,800,000");
            return "1,500,000 -> Snapshot 1,800,000 VNĐ";
        });

        passed += run(results, "UT12", "Polymorphic Pay", "Phương thức Tiền mặt chặn giao dịch vượt 20,000,000 VNĐ/lần", () -> {
            PhuongThucThanhToan cash = new TienMatPayment();
            Result<PhieuThu> r = cash.lapPhieuThu("PT1", "DP1", "NV02", 25_000_000L, "QUYET_TOAN", LocalDateTime.now());
            check(!r.isSuccess(), "Phải từ chối > 20M");
            return "Từ chối giao dịch tiền mặt 25,000,000 VNĐ";
        });

        passed += run(results, "UT13", "Late Policy", "Phụ thu trả phòng trễ 3 bậc: <=12h (0%), 14h (30%), 17h (50%), 19h (100%)", () -> {
            ChinhSachTraTreTieuChuan p = new ChinhSachTraTreTieuChuan();
            LocalDate d = LocalDate.of(2026,10,10);
            check(p.tinhPhuThuTraTre(d, d.atTime(11,30), 1_000_000L) == 0L
               && p.tinhPhuThuTraTre(d, d.atTime(14,0),  1_000_000L) == 300_000L
               && p.tinhPhuThuTraTre(d, d.atTime(17,0),  1_000_000L) == 500_000L
               && p.tinhPhuThuTraTre(d, d.atTime(19,0),  1_000_000L) == 1_000_000L, "Sai bậc trả trễ");
            return "0% / 300k / 500k / 1,000k chính xác";
        });

        passed += run(results, "UT14", "Cancel Policy", "Chính sách hủy đơn 3 bậc: >=7 ngày (0%), 3-6 ngày (50%), <3 ngày (100%)", () -> {
            ChinhSachHuyDonTheoBac c = new ChinhSachHuyDonTheoBac();
            LocalDate nhan = LocalDate.of(2026,10,20);
            check(c.tinhPhiHuyVaHoanCoc(nhan, LocalDate.of(2026,10,12), 1_000_000L, 1_000_000L).getTienPhatHuyDon() == 0L
               && c.tinhPhiHuyVaHoanCoc(nhan, LocalDate.of(2026,10,16), 1_000_000L, 1_000_000L).getTienPhatHuyDon() == 500_000L
               && c.tinhPhiHuyVaHoanCoc(nhan, LocalDate.of(2026,10,19), 1_000_000L, 1_000_000L).getTienPhatHuyDon() == 1_000_000L, "Sai bậc hủy");
            return "Phạt 0đ / 500k / 1,000k chính xác";
        });

        passed += run(results, "UT15", "Observer Event", "Multi-cast Observer: AuditLog & Tự động nâng hạng SILVER -> GOLD", () -> {
            KhachThanhVien tv = new KhachThanhVien("KHU", "Test VIP", "9", "0", "SILVER");
            DatPhong dp = new DatPhong("DPU", tv.getMaKH(), "NV01", LocalDateTime.now(), LocalDate.of(2026,12,1), LocalDate.of(2026,12,3), 0, 0, "MOI_TAO");
            AuditLogObserver audit = new AuditLogObserver();
            LoyaltyUpgradeObserver loyalty = new LoyaltyUpgradeObserver(id -> 9_000_000L);
            audit.dangKyTheoDoi(dp);
            loyalty.dangKyTheoDoi(dp, tv);

            dp.themPhongDomain("CTU", new Phong("P201",2,"DLX","SAN_SANG"), new HangPhong("DLX","Deluxe",1_500_000L,3), 2, tv, new GiaNgayThuongStrategy());
            dp.ghiNhanPhieuThuDomain(new PhieuThu("PTU","DPU","NV02",LocalDateTime.now(), dp.tinhTongPhaiThu(), "QUYET_TOAN", "TIEN_MAT"));
            dp.nhanPhongCheckInDomain(LocalDateTime.of(2026,12,1,14,0));
            dp.quyetToanTraPhongDomain(LocalDateTime.of(2026,12,3,11,0));
            check(audit.getNhatKy().size() == 3 && "GOLD".equals(tv.getHangThe()), "Phải nâng hạng GOLD");
            return "Ghi 3 Audit Logs & nâng hạng thẻ thành GOLD";
        });

        passed += run(results, "UT16", "Guest Folio", "Kết xuất Hóa đơn Quyết toán Hotel Guest Folio", () -> {
            DatPhong dp = store.datPhongs.getById("DP05");
            String folio = HotelFolioFormatter.taoBanInFolio(dp, store.khachHangs.getById(dp.getMaKH()), store);
            check(folio.contains("GUEST FOLIO") && folio.contains("17,544,000"), "Sai nội dung Folio DP05");
            return "Folio DP05 khớp tổng phải thu 17,544,000 VNĐ";
        });

        passed += run(results, "UT17", "CoTheDoiLich", "Đổi lịch lưu trú tối đa 2 lần, lần 3 ném VuotGioiHanDoiLichException", () -> {
            KhachVangLai kh = new KhachVangLai("KHT","Khách","1","0");
            DatPhong dp = taoDonMau();
            dp.themPhongDomain("CT1", new Phong("P101",1,"STD","SAN_SANG"), new HangPhong("STD","Standard",800000,2), 2, kh, new GiaNgayThuongStrategy());
            dp.doiLichLuuTru(new KhoangNgayLuuTru(LocalDate.of(2026,12,21), LocalDate.of(2026,12,24)), kh);
            dp.doiLichLuuTru(new KhoangNgayLuuTru(LocalDate.of(2026,12,22), LocalDate.of(2026,12,27)), kh);
            boolean caught = false;
            try { dp.doiLichLuuTru(new KhoangNgayLuuTru(LocalDate.of(2026,12,23), LocalDate.of(2026,12,28)), kh); }
            catch (VuotGioiHanDoiLichException ex) { caught = true; }
            check(caught && dp.getSoLanDaDoiLich() == 2 && dp.getTyLeGiamGiaChot() == 3.0, "Phải chặn lần đổi thứ 3");
            return "Đổi lịch 2 lần thành công (tự cập nhật 5 đêm -> 3%), chặn lần 3";
        });

        passed += run(results, "UT18", "Quyền VIP Lounge", "KiemSoatQuyenTruyCap chặn khách thường kích hoạt VIP Lounge Penthouse", () -> {
            HangPhong pen = new HangPhong("PEN", "Penthouse", 6_000_000L, 6);
            KhachVangLai vl = new KhachVangLai("K1", "Khách lẻ", "1", "0");
            KhachThanhVien gold = new KhachThanhVien("K2", "Gold", "2", "0", "GOLD");
            boolean caught = false;
            try { pen.xacThucDacQuyenVipLounge(vl); }
            catch (KhongCoQuyenVipException ex) { caught = true; }
            check(caught && pen.coQuyenTruyCap(gold) && pen.layTieuChuan().isCoDacQuyenVipLounge(), "Sai quyền VIP");
            return "Chặn Khách lẻ (KhongCoQuyenVipException), cho phép GOLD/PLATINUM/DN";
        });

        passed += run(results, "UT19", "CoTheDatPhong", "Khóa bảo trì & mở khóa phòng vật lý + Nested Class ViTriPhong", () -> {
            Phong p = new Phong("P302", 3, "SUI", "SAN_SANG");
            p.duaVaoBaoTri();
            boolean ok = !p.coTheDatPhong() && "BAO_TRI".equals(p.layThongTinViTri().getTrangThai());
            p.moKhoaSanSang();
            check(ok && p.coTheDatPhong(), "Sai bảo trì phòng");
            return "duaVaoBaoTri() -> BAO_TRI, moKhoaSanSang() -> SAN_SANG";
        });

        passed += run(results, "UT20", "Đa hình TPH NV", "Đa hình lương & quyền phê duyệt trên cây NvLeTan, NvThuNgan, NvQuanLy", () -> {
            NhanVien lt = new NvLeTan("N1", "Lễ Tân", true, 2);
            NhanVien tn = new NvThuNgan("N2", "Thu Ngân", true);
            NhanVien ql = new NvQuanLy("N3", "Quản Lý", true);
            check(tn.tinhLuongThang() == 12_000_000L && ql.tinhLuongThang() == 23_000_000L && ql.coQuyenPheDuyetDacBiet() && !lt.coQuyenPheDuyetDacBiet(), "Sai đa hình NV");
            return "Lễ tân=9.3M, Thu ngân=12M, Quản lý=23M (Có quyền phê duyệt)";
        });

        passed += run(results, "UT21", "DAO & 2x TPH", "KhachHangDAO & NhanVienDAO quản lý đúng 2 cây kế thừa TPH", () -> {
            int v = KhachHangDAO.layKhachVangLai(store).size();
            int m = KhachHangDAO.layKhachThanhVien(store).size();
            int c = KhachHangDAO.layKhachDoanhNghiep(store).size();
            int lt = NhanVienDAO.layNhanVienLeTan(store).size();
            int tn = NhanVienDAO.layNhanVienThuNgan(store).size();
            int ql = NhanVienDAO.layNhanVienQuanLy(store).size();
            check(v == 2 && m == 4 && c == 2 && lt == 2 && tn == 1 && ql == 1, "Sai số lượng TPH từ DAO");
            return "KH(8): 2 VL, 4 TV, 2 DN | NV(4): 2 LT, 1 TN, 1 QL";
        });

        passed += run(results, "UT22", "Interval Q02", "Kiểm tra phòng trống nhận diện đúng nối tiếp ngày (P101 trống 10/10)", () -> {
            BookingService svc = new BookingService(store);
            boolean p101 = svc.kiemTraPhongTrong("P101", LocalDate.of(2026,10,10), LocalDate.of(2026,10,13));
            boolean p201 = !svc.kiemTraPhongTrong("P201", LocalDate.of(2026,10,10), LocalDate.of(2026,10,13));
            boolean p103 = !svc.kiemTraPhongTrong("P103", LocalDate.of(2026,10,10), LocalDate.of(2026,10,13));
            check(p101 && p201 && p103, "Sai kiểm tra phòng trống");
            return "P101(Nối tiếp)=Trống | P201(Đang ở)=Bận | P103(Bảo trì)=Bận";
        });

        passed += run(results, "UT23", "3NF Debt Check", "Mọi hợp đồng HOAN_TAT trong Seed Data đều có ConPhaiThu == 0", () -> {
            boolean allZero = DatPhongDAO.layTatCa(store).stream()
                    .filter(dp -> "HOAN_TAT".equals(dp.getTrangThaiDP()))
                    .allMatch(dp -> dp.tinhConPhaiThu() == 0L);
            check(allZero, "Đơn HOAN_TAT không được còn nợ");
            return "5/5 hợp đồng HOAN_TAT đều có dư nợ = 0 VNĐ";
        });

        passed += run(results, "UT24", "Rel.Division Q29", "Phép chia quan hệ tìm đúng khách VIP KH03 lưu trú đủ 4/4 hạng phòng", () -> {
            long cnt = DatPhongDAO.layTatCa(store).stream()
                    .filter(dp -> "KH03".equals(dp.getMaKH()) && "HOAN_TAT".equals(dp.getTrangThaiDP()))
                    .flatMap(dp -> dp.getChiTietPhongs().stream())
                    .map(ct -> store.phongs.getById(ct.getSoPhong()).getMaHang())
                    .distinct().count();
            check(cnt == PhongDAO.layTatCaHangPhong(store).size(), "KH03 phải đủ 4 hạng");
            return "KH03 (Lê Hoàng Bách) đạt 4/4 hạng phòng";
        });

        for (String[] r : results) {
            System.out.printf("%-6s | %-4s | %-16s | %-52s%n", r[0], r[1], r[2], r[3]);
            System.out.println("         -> " + r[4]);
        }
        System.out.println("--------------------------------------------------------------------------------------------");
        System.out.printf("TỔNG KẾT UNIT TESTS: %d/%d TESTS PASSED (%s)%n",
                passed, results.size(), passed == results.size() ? "100% XANH" : "CÓ LỖI");
        System.out.println("============================================================================================");
        return passed == results.size() ? 0 : 1;
    }

    private static int run(List<String[]> list, String id, String group, String name, Supplier<String> body) {
        try {
            String detail = body.get();
            list.add(new String[]{"[PASS]", id, group, name, detail});
            return 1;
        } catch (Exception ex) {
            list.add(new String[]{"[FAIL]", id, group, name, ex.getMessage()});
            return 0;
        }
    }

    private static void check(boolean cond, String msg) {
        if (!cond) throw new IllegalStateException(msg);
    }

    private static DatPhong taoDonMau() {
        return new DatPhong("DPT", "KHT", "NV01", LocalDateTime.now(),
                LocalDate.of(2026,12,20), LocalDate.of(2026,12,22), 0, 0, "MOI_TAO");
    }

    private static DatPhong taoDonCoPhong() {
        DatPhong dp = taoDonMau();
        dp.themPhongDomain("CT1", new Phong("P101",1,"STD","SAN_SANG"),
                new HangPhong("STD","Standard",800000,2), 2,
                new KhachVangLai("KHT","Khách","1","0"), new GiaNgayThuongStrategy());
        return dp;
    }

    private static DatPhong taoDonDangLuuTru() {
        DatPhong dp = taoDonCoPhong();
        dp.ghiNhanPhieuThuDomain(new PhieuThu("PT1","DPT","NV02",LocalDateTime.now(), dp.getTienCocYeuCau(),"DAT_COC","TIEN_MAT"));
        dp.nhanPhongCheckInDomain(LocalDateTime.of(2026,12,20,14,0));
        return dp;
    }

    private static DatPhong taoDonHoanTat() {
        DatPhong dp = taoDonDangLuuTru();
        dp.ghiNhanPhieuThuDomain(new PhieuThu("PT2","DPT","NV02",LocalDateTime.now(), dp.tinhConPhaiThu(),"QUYET_TOAN","THE_NGAN_HANG"));
        dp.quyetToanTraPhongDomain(LocalDateTime.of(2026,12,22,11,30));
        return dp;
    }
}
