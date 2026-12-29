package vn.ute.smartstay.query;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.YearMonth;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.stream.Collectors;
import java.util.stream.Stream;
import vn.ute.smartstay.domain.*;
import vn.ute.smartstay.repository.InMemorySmartStayStore;

public final class SmartStayStreamQueries {
    private static final DateTimeFormatter DATE_FMT = DateTimeFormatter.ofPattern("dd/MM/yyyy");
    private static final DateTimeFormatter DT_FMT = DateTimeFormatter.ofPattern("dd/MM/yyyy HH:mm");

    private SmartStayStreamQueries() {}

    private static String fmtMoney(long v) { return String.format(Locale.US, "%,d", v); }
    private static String fmtDate(LocalDate d) { return d.format(DATE_FMT); }
    private static String fmtDateTime(LocalDateTime dt) { return dt.format(DT_FMT); }
    private static String fmtScore(Double s) { return s != null ? String.format(Locale.US, "%.2f", s) : "NULL"; }
    private static String fmtPct(double p) { return String.format(Locale.US, "%.2f%%", p); }

    private static void header(String title) {
        System.out.println();
        System.out.println("========================================================================================");
        System.out.println(title);
        System.out.println("----------------------------------------------------------------------------------------");
    }

    public static void chayTatCa30Cau(InMemorySmartStayStore s) {
        for (int i = 1; i <= 30; i++) chayMotCau(s, i);
    }

    public static void chayMotCau(InMemorySmartStayStore s, int soCau) {
        switch (soCau) {
            case 1: q01(s); break;
            case 2: q02(s); break;
            case 3: q03(s); break;
            case 4: q04(s); break;
            case 5: q05(s); break;
            case 6: q06(s); break;
            case 7: q07(s); break;
            case 8: q08(s); break;
            case 9: q09(s); break;
            case 10: q10(s); break;
            case 11: q11(s); break;
            case 12: q12(s); break;
            case 13: q13(s); break;
            case 14: q14(s); break;
            case 15: q15(s); break;
            case 16: q16(s); break;
            case 17: q17(s); break;
            case 18: q18(s); break;
            case 19: q19(s); break;
            case 20: q20(s); break;
            case 21: q21(s); break;
            case 22: q22(s); break;
            case 23: q23(s); break;
            case 24: q24(s); break;
            case 25: q25(s); break;
            case 26: q26(s); break;
            case 27: q27(s); break;
            case 28: q28(s); break;
            case 29: q29(s); break;
            case 30: q30(s); break;
            default: System.out.println("Câu " + soCau + " không hợp lệ (chọn 1..30)."); break;
        }
    }

    // =========================================================================
    // NHÓM 1: LỌC ĐIỀU KIỆN, KHOẢNG THỜI GIAN & NỐI ĐA BẢNG (Q01 - Q05)
    // =========================================================================

    public static void q01(InMemorySmartStayStore s) {
        header("Q01. Hợp đồng nhận phòng trong tháng 10/2026");
        LocalDate tu = LocalDate.of(2026, 10, 1);
        LocalDate den = LocalDate.of(2026, 11, 1);

        System.out.printf("%-6s | %-36s | %-10s | %-10s | %s%n",
                "Mã ĐP", "Khách hàng", "Ngày nhận", "Ngày trả", "Trạng thái");

        s.datPhongs.getAll().stream()
                .filter(dp -> !"DA_HUY".equals(dp.getTrangThaiDP())
                           && !dp.getNgayNhanDuKien().isBefore(tu)
                           && dp.getNgayNhanDuKien().isBefore(den))
                .sorted(Comparator.comparing(DatPhong::getNgayNhanDuKien).thenComparing(DatPhong::getMaDP))
                .forEach(dp -> {
                    KhachHang kh = s.khachHangs.getById(dp.getMaKH());
                    System.out.printf("%-6s | %-36s | %-10s | %-10s | %s%n",
                            dp.getMaDP(), kh.getHoTen(), fmtDate(dp.getNgayNhanDuKien()),
                            fmtDate(dp.getNgayTraDuKien()), dp.getTrangThaiDP());
                });
    }

    public static void q02(InMemorySmartStayStore s) {
        header("Q02. Phòng trống trong khoảng [10/10/2026 -> 13/10/2026)");
        LocalDate tuNgay = LocalDate.of(2026, 10, 10);
        LocalDate denNgay = LocalDate.of(2026, 10, 13);

        System.out.printf("%-7s | %4s | %-24s | %14s | %8s%n",
                "Phòng", "Tầng", "Hạng phòng", "Giá niêm yết", "Sức chứa");

        s.phongs.getAll().stream()
                .filter(p -> "SAN_SANG".equals(p.getTrangThaiPhong()))
                .filter(p -> s.chiTietDatPhongs.getAll().stream()
                        .filter(ct -> ct.getSoPhong().equals(p.getSoPhong()))
                        .map(ct -> s.datPhongs.getById(ct.getMaDP()))
                        .noneMatch(dp -> !"DA_HUY".equals(dp.getTrangThaiDP())
                                      && dp.getNgayNhanDuKien().isBefore(denNgay)
                                      && tuNgay.isBefore(dp.getNgayTraDuKien())))
                .sorted(Comparator.comparingLong((Phong p) -> s.hangPhongs.getById(p.getMaHang()).getDonGiaDemNiemYet())
                        .thenComparing(Phong::getSoPhong))
                .forEach(p -> {
                    HangPhong hp = s.hangPhongs.getById(p.getMaHang());
                    System.out.printf("%-7s | %4d | %-24s | %14s | %8d%n",
                            p.getSoPhong(), p.getTang(), hp.getTenHang(),
                            fmtMoney(hp.getDonGiaDemNiemYet()), hp.getSucChuaToiDa());
                });
    }

    public static void q03(InMemorySmartStayStore s) {
        header("Q03. Danh sách phòng hạng DLX kèm số lượt đặt hợp lệ");
        System.out.printf("%-7s | %4s | %-22s | %-12s | %11s%n",
                "Phòng", "Tầng", "Tên hạng", "Trạng thái", "Số lượt đặt");

        s.phongs.getAll().stream()
                .filter(p -> "DLX".equals(p.getMaHang()))
                .sorted(Comparator.comparingInt(Phong::getTang).thenComparing(Phong::getSoPhong))
                .forEach(p -> {
                    HangPhong hp = s.hangPhongs.getById(p.getMaHang());
                    long soLuot = s.chiTietDatPhongs.getAll().stream()
                            .filter(ct -> ct.getSoPhong().equals(p.getSoPhong())
                                       && !"DA_HUY".equals(s.datPhongs.getById(ct.getMaDP()).getTrangThaiDP()))
                            .count();
                    System.out.printf("%-7s | %4d | %-22s | %-12s | %11d%n",
                            p.getSoPhong(), p.getTang(), hp.getTenHang(), p.getTrangThaiPhong(), soLuot);
                });
    }

    public static void q04(InMemorySmartStayStore s) {
        header("Q04. Sổ tiêu dùng dịch vụ của hợp đồng DP05");
        System.out.printf("%-6s | %-5s | %-26s | %-16s | %3s | %12s | %12s%n",
                "Mã SD", "Phòng", "Tên dịch vụ", "Thời điểm", "SL", "Đơn giá chốt", "Thành tiền");

        s.suDungDichVus.getAll().stream()
                .filter(sd -> "DP05".equals(s.chiTietDatPhongs.getById(sd.getMaCTDP()).getMaDP()))
                .sorted(Comparator.comparing(SuDungDichVu::getThoiDiemSuDung).thenComparing(SuDungDichVu::getMaSD))
                .forEach(sd -> {
                    ChiTietDatPhong ct = s.chiTietDatPhongs.getById(sd.getMaCTDP());
                    DichVu dv = s.dichVus.getById(sd.getMaDV());
                    System.out.printf("%-6s | %-5s | %-26s | %-16s | %3d | %12s | %12s%n",
                            sd.getMaSD(), ct.getSoPhong(), dv.getTenDV(), fmtDateTime(sd.getThoiDiemSuDung()),
                            sd.getSoLuong(), fmtMoney(sd.getDonGiaChot()), fmtMoney(sd.getThanhTien()));
                });
    }

    public static void q05(InMemorySmartStayStore s) {
        header("Q05. Sổ thu chi tiết của hợp đồng DP05");
        System.out.printf("%-8s | %-16s | %-15s | %-16s | %12s | %s%n",
                "Số phiếu", "Ngày giờ thu", "Loại phiếu", "Phương thức", "Số tiền", "Người thu");

        s.phieuThus.getAll().stream()
                .filter(pt -> "DP05".equals(pt.getMaDP()))
                .sorted(Comparator.comparing(PhieuThu::getNgayThu).thenComparing(PhieuThu::getSoPhieu))
                .forEach(pt -> {
                    NhanVien nv = s.nhanViens.getById(pt.getMaNVThu());
                    System.out.printf("%-8s | %-16s | %-15s | %-16s | %12s | %s%n",
                            pt.getSoPhieu(), fmtDateTime(pt.getNgayThu()), pt.getLoaiPhieu(),
                            pt.getPhuongThuc(), fmtMoney(pt.getSoTien()), nv.getHoTen());
                });
    }

    // =========================================================================
    // NHÓM 2: ANTI-JOIN — ĐỐI TƯỢNG CHƯA PHÁT SINH GIAO DỊCH (Q06 - Q10)
    // =========================================================================

    public static void q06(InMemorySmartStayStore s) {
        header("Q06. Phòng vật lý chưa từng có lượt đặt hợp lệ");
        System.out.printf("%-7s | %4s | %-24s | %s%n", "Phòng", "Tầng", "Hạng phòng", "Trạng thái");

        s.phongs.getAll().stream()
                .filter(p -> s.chiTietDatPhongs.getAll().stream()
                        .noneMatch(ct -> ct.getSoPhong().equals(p.getSoPhong())
                                      && !"DA_HUY".equals(s.datPhongs.getById(ct.getMaDP()).getTrangThaiDP())))
                .sorted(Comparator.comparing(Phong::getSoPhong))
                .forEach(p -> System.out.printf("%-7s | %4d | %-24s | %s%n",
                        p.getSoPhong(), p.getTang(), s.hangPhongs.getById(p.getMaHang()).getTenHang(), p.getTrangThaiPhong()));
    }

    public static void q07(InMemorySmartStayStore s) {
        header("Q07. Dịch vụ phụ trợ chưa từng được sử dụng");
        System.out.printf("%-6s | %-30s | %-22s | %14s%n", "Mã DV", "Tên dịch vụ", "Nhóm dịch vụ", "Giá niêm yết");

        s.dichVus.getAll().stream()
                .filter(dv -> s.suDungDichVus.getAll().stream().noneMatch(sd -> sd.getMaDV().equals(dv.getMaDV())))
                .sorted(Comparator.comparing(DichVu::getMaDV))
                .forEach(dv -> System.out.printf("%-6s | %-30s | %-22s | %14s%n",
                        dv.getMaDV(), dv.getTenDV(), s.nhomDichVus.getById(dv.getMaNhomDV()).getTenNhomDV(),
                        fmtMoney(dv.getDonGiaNiemYet())));
    }

    public static void q08(InMemorySmartStayStore s) {
        header("Q08. Khách hàng chưa từng đặt phòng");
        System.out.printf("%-7s | %-28s | %-12s | %s%n", "Mã KH", "Họ tên khách hàng", "Loại khách", "Số ĐT");

        s.khachHangs.getAll().stream()
                .filter(kh -> s.datPhongs.getAll().stream().noneMatch(dp -> dp.getMaKH().equals(kh.getMaKH())))
                .sorted(Comparator.comparing(KhachHang::getMaKH))
                .forEach(kh -> System.out.printf("%-7s | %-28s | %-12s | %s%n",
                        kh.getMaKH(), kh.getHoTen(), kh.getLoaiKhach(), kh.getSoDienThoai()));
    }

    public static void q09(InMemorySmartStayStore s) {
        header("Q09. Hợp đồng lưu trú không sử dụng dịch vụ phụ trợ nào");
        System.out.printf("%-7s | %-36s | %-12s | %s%n", "Mã ĐP", "Khách hàng", "Ngày nhận", "Trạng thái");

        s.datPhongs.getAll().stream()
                .filter(dp -> ("DANG_LUU_TRU".equals(dp.getTrangThaiDP()) || "HOAN_TAT".equals(dp.getTrangThaiDP()))
                           && dp.getChiTietPhongs().stream().flatMap(ct -> ct.getSuDungDichVus().stream()).findAny().isEmpty())
                .sorted(Comparator.comparing(DatPhong::getMaDP))
                .forEach(dp -> System.out.printf("%-7s | %-36s | %-12s | %s%n",
                        dp.getMaDP(), s.khachHangs.getById(dp.getMaKH()).getHoTen(),
                        fmtDate(dp.getNgayNhanDuKien()), dp.getTrangThaiDP()));
    }

    public static void q10(InMemorySmartStayStore s) {
        header("Q10. Hạng phòng không có phòng nào đang bảo trì");
        System.out.printf("%-8s | %-26s | %14s%n", "Mã hạng", "Tên hạng phòng", "Tổng số phòng");

        s.hangPhongs.getAll().stream()
                .filter(hp -> s.phongs.getAll().stream()
                        .noneMatch(p -> p.getMaHang().equals(hp.getMaHang()) && "BAO_TRI".equals(p.getTrangThaiPhong())))
                .sorted(Comparator.comparing(HangPhong::getMaHang))
                .forEach(hp -> {
                    long cnt = s.phongs.getAll().stream().filter(p -> p.getMaHang().equals(hp.getMaHang())).count();
                    System.out.printf("%-8s | %-26s | %14d%n", hp.getMaHang(), hp.getTenHang(), cnt);
                });
    }

    // =========================================================================
    // NHÓM 3: THỐNG KÊ GIỮ 0, COUNT(DISTINCT) & VẬN HÀNH (Q11 - Q15)
    // =========================================================================

    public static void q11(InMemorySmartStayStore s) {
        header("Q11. Công suất khai thác của từng phòng (giữ cả phòng 0 lượt)");
        System.out.printf("%-7s | %-24s | %12s | %12s%n", "Phòng", "Hạng phòng", "Số lượt đặt", "Tổng số đêm");

        s.phongs.getAll().stream()
                .map(p -> {
                    List<ChiTietDatPhong> hopLe = s.chiTietDatPhongs.getAll().stream()
                            .filter(ct -> ct.getSoPhong().equals(p.getSoPhong())
                                       && !"DA_HUY".equals(s.datPhongs.getById(ct.getMaDP()).getTrangThaiDP()))
                            .collect(Collectors.toList());
                    int soLuot = hopLe.size();
                    int tongDem = hopLe.stream().mapToInt(ct -> s.datPhongs.getById(ct.getMaDP()).getSoDem()).sum();
                    return new Object[]{p, soLuot, tongDem};
                })
                .sorted(Comparator.<Object[]>comparingInt(a -> (int) a[2]).reversed()
                        .thenComparing(a -> ((Phong) a[0]).getSoPhong()))
                .forEach(a -> {
                    Phong p = (Phong) a[0];
                    System.out.printf("%-7s | %-24s | %12d | %12d%n",
                            p.getSoPhong(), s.hangPhongs.getById(p.getMaHang()).getTenHang(), (int) a[1], (int) a[2]);
                });
    }

    public static void q12(InMemorySmartStayStore s) {
        header("Q12. Khối lượng đặt phòng & số hạng phòng khác nhau của từng khách hàng");
        System.out.printf("%-6s | %-36s | %-10s | %6s | %10s | %8s%n",
                "Mã KH", "Họ tên khách hàng", "Loại", "Số ĐP", "Lượt phòng", "Số hạng");

        s.khachHangs.getAll().stream()
                .sorted(Comparator.comparing(KhachHang::getMaKH))
                .forEach(kh -> {
                    List<DatPhong> donHopLe = s.datPhongs.getAll().stream()
                            .filter(dp -> dp.getMaKH().equals(kh.getMaKH()) && !"DA_HUY".equals(dp.getTrangThaiDP()))
                            .collect(Collectors.toList());
                    int soDP = donHopLe.size();
                    List<ChiTietDatPhong> dsCT = donHopLe.stream()
                            .flatMap(dp -> dp.getChiTietPhongs().stream())
                            .collect(Collectors.toList());
                    long soHang = dsCT.stream().map(ct -> s.phongs.getById(ct.getSoPhong()).getMaHang()).distinct().count();
                    System.out.printf("%-6s | %-36s | %-10s | %6d | %10d | %8d%n",
                            kh.getMaKH(), kh.getHoTen(), kh.getLoaiKhach(), soDP, dsCT.size(), soHang);
                });
    }

    public static void q13(InMemorySmartStayStore s) {
        header("Q13. Khách hàng thân thiết (>= 2 hợp đồng hợp lệ)");
        System.out.printf("%-6s | %-36s | %-10s | %6s | %12s%n",
                "Mã KH", "Họ tên khách hàng", "Loại", "Số ĐP", "Tổng đêm ĐP");

        s.khachHangs.getAll().stream()
                .map(kh -> {
                    List<DatPhong> donHopLe = s.datPhongs.getAll().stream()
                            .filter(dp -> dp.getMaKH().equals(kh.getMaKH()) && !"DA_HUY".equals(dp.getTrangThaiDP()))
                            .collect(Collectors.toList());
                    int soDon = donHopLe.size();
                    int tongDem = donHopLe.stream().mapToInt(DatPhong::getSoDem).sum();
                    return new Object[]{kh, soDon, tongDem};
                })
                .filter(a -> (int) a[1] >= 2)
                .sorted(Comparator.<Object[]>comparingInt(a -> (int) a[1]).reversed()
                        .thenComparing(a -> ((KhachHang) a[0]).getMaKH()))
                .forEach(a -> {
                    KhachHang kh = (KhachHang) a[0];
                    System.out.printf("%-6s | %-36s | %-10s | %6d | %12d%n",
                            kh.getMaKH(), kh.getHoTen(), kh.getLoaiKhach(), (int) a[1], (int) a[2]);
                });
    }

    public static void q14(InMemorySmartStayStore s) {
        header("Q14. Các lượt phòng đạt kín hoặc vượt sức chứa tối đa");
        System.out.printf("%-7s | %-7s | %-24s | %9s | %9s%n",
                "Mã ĐP", "Phòng", "Hạng phòng", "Số khách", "Sức chứa");

        s.chiTietDatPhongs.getAll().stream()
                .filter(ct -> !"DA_HUY".equals(s.datPhongs.getById(ct.getMaDP()).getTrangThaiDP()))
                .filter(ct -> {
                    HangPhong hp = s.hangPhongs.getById(s.phongs.getById(ct.getSoPhong()).getMaHang());
                    return ct.getSoKhach() >= hp.getSucChuaToiDa();
                })
                .sorted(Comparator.comparing(ChiTietDatPhong::getMaDP).thenComparing(ChiTietDatPhong::getSoPhong))
                .forEach(ct -> {
                    HangPhong hp = s.hangPhongs.getById(s.phongs.getById(ct.getSoPhong()).getMaHang());
                    System.out.printf("%-7s | %-7s | %-24s | %9d | %9d%n",
                            ct.getMaDP(), ct.getSoPhong(), hp.getTenHang(), ct.getSoKhach(), hp.getSucChuaToiDa());
                });
    }

    public static void q15(InMemorySmartStayStore s) {
        header("Q15. Các lượt trả phòng trễ sau 12:00 trưa ngày trả dự kiến");
        System.out.printf("%-7s | %-7s | %-12s | %-18s%n",
                "Mã ĐP", "Phòng", "Ngày trả DK", "Check-out thực tế");

        s.chiTietDatPhongs.getAll().stream()
                .filter(ct -> ct.getThoiDiemCheckOut() != null)
                .filter(ct -> {
                    LocalDate ngayTra = s.datPhongs.getById(ct.getMaDP()).getNgayTraDuKien();
                    return ct.getThoiDiemCheckOut().isAfter(ngayTra.atTime(12, 0));
                })
                .sorted(Comparator.comparing(ChiTietDatPhong::getThoiDiemCheckOut).reversed()
                        .thenComparing(ChiTietDatPhong::getMaCTDP))
                .forEach(ct -> {
                    LocalDate ngayTra = s.datPhongs.getById(ct.getMaDP()).getNgayTraDuKien();
                    System.out.printf("%-7s | %-7s | %-12s | %-18s%n",
                            ct.getMaDP(), ct.getSoPhong(), fmtDate(ngayTra), fmtDateTime(ct.getThoiDiemCheckOut()));
                });
    }

    // =========================================================================
    // NHÓM 4: KẾ TOÁN, CÔNG NỢ & DÒNG TIỀN TÀI CHÍNH (Q16 - Q20)
    // =========================================================================

    public static void q16(InMemorySmartStayStore s) {
        header("Q16. Bảng đối soát công nợ phải thu theo hợp đồng (ConPhaiThu > 0)");
        System.out.printf("%-6s | %-12s | %11s | %9s | %10s | %11s | %10s | %11s%n",
                "Mã ĐP", "Trạng thái", "Tiền phòng", "Tiền DV", "Giảm giá", "Phải thu", "Đã thu", "Còn nợ");

        s.datPhongs.getAll().stream()
                .filter(dp -> !"DA_HUY".equals(dp.getTrangThaiDP()) && dp.tinhConPhaiThu() > 0)
                .sorted(Comparator.comparingLong(DatPhong::tinhConPhaiThu).reversed()
                        .thenComparing(DatPhong::getMaDP))
                .forEach(dp -> System.out.printf("%-6s | %-12s | %11s | %9s | %10s | %11s | %10s | %11s%n",
                        dp.getMaDP(), dp.getTrangThaiDP(), fmtMoney(dp.tinhTienPhong()), fmtMoney(dp.tinhTienDichVu()),
                        fmtMoney(dp.tinhTienGiam()), fmtMoney(dp.tinhTongPhaiThu()), fmtMoney(dp.tinhDaThu()),
                        fmtMoney(dp.tinhConPhaiThu())));
    }

    public static void q17(InMemorySmartStayStore s) {
        header("Q17. Hợp đồng thanh toán đủ qua nhiều đợt (>= 2 phiếu & Đã thu == Phải thu)");
        System.out.printf("%-6s | %-36s | %8s | %14s%n", "Mã ĐP", "Khách hàng", "Số phiếu", "Tổng thực thu");

        s.datPhongs.getAll().stream()
                .filter(dp -> !"DA_HUY".equals(dp.getTrangThaiDP())
                           && dp.getPhieuThus().size() >= 2
                           && dp.tinhDaThu() == dp.tinhTongPhaiThu())
                .sorted(Comparator.comparing(DatPhong::getMaDP))
                .forEach(dp -> System.out.printf("%-6s | %-36s | %8d | %14s%n",
                        dp.getMaDP(), s.khachHangs.getById(dp.getMaKH()).getHoTen(),
                        dp.getPhieuThus().size(), fmtMoney(dp.tinhDaThu())));
    }

    public static void q18(InMemorySmartStayStore s) {
        header("Q18. Cảnh báo hợp đồng chưa đóng đủ tiền cọc yêu cầu");
        System.out.printf("%-6s | %-24s | %-12s | %12s | %11s | %11s%n",
                "Mã ĐP", "Khách hàng", "Trạng thái", "Cọc yêu cầu", "Đã thu", "Thiếu cọc");

        s.datPhongs.getAll().stream()
                .filter(dp -> ("MOI_TAO".equals(dp.getTrangThaiDP()) || "DA_XAC_NHAN".equals(dp.getTrangThaiDP()))
                           && dp.getTienCocYeuCau() > 0
                           && dp.getTienCocYeuCau() - dp.tinhDaThu() > 0)
                .sorted(Comparator.comparingLong((DatPhong dp) -> dp.getTienCocYeuCau() - dp.tinhDaThu()).reversed()
                        .thenComparing(DatPhong::getMaDP))
                .forEach(dp -> {
                    long daThu = dp.tinhDaThu();
                    long thieu = dp.getTienCocYeuCau() - daThu;
                    System.out.printf("%-6s | %-24s | %-12s | %12s | %11s | %11s%n",
                            dp.getMaDP(), s.khachHangs.getById(dp.getMaKH()).getHoTen(), dp.getTrangThaiDP(),
                            fmtMoney(dp.getTienCocYeuCau()), fmtMoney(daThu), fmtMoney(thieu));
                });
    }

    public static void q19(InMemorySmartStayStore s) {
        header("Q19. Báo cáo thực thu hằng tháng (khóa kép Năm - Tháng)");
        System.out.printf("%-6s | %-6s | %10s | %16s%n", "Năm", "Tháng", "Số phiếu", "Tổng thực thu");

        s.phieuThus.getAll().stream()
                .collect(Collectors.groupingBy(pt -> YearMonth.from(pt.getNgayThu())))
                .entrySet().stream()
                .sorted(Map.Entry.comparingByKey())
                .forEach(e -> {
                    YearMonth ym = e.getKey();
                    long tong = e.getValue().stream().mapToLong(PhieuThu::getSoTien).sum();
                    System.out.printf("%-6d |     %02d | %10d | %16s%n",
                            ym.getYear(), ym.getMonthValue(), e.getValue().size(), fmtMoney(tong));
                });
    }

    public static void q20(InMemorySmartStayStore s) {
        header("Q20. Cơ cấu dòng tiền theo phương thức thanh toán");
        long tongToanCuc = s.phieuThus.getAll().stream().mapToLong(PhieuThu::getSoTien).sum();

        System.out.printf("%-18s | %7s | %16s | %10s%n",
                "Phương thức", "Số GD", "Tổng tiền thu", "Tỷ trọng");

        s.phieuThus.getAll().stream()
                .collect(Collectors.groupingBy(PhieuThu::getPhuongThuc))
                .entrySet().stream()
                .map(e -> new Object[]{e.getKey(), e.getValue().size(), e.getValue().stream().mapToLong(PhieuThu::getSoTien).sum()})
                .sorted(Comparator.<Object[]>comparingLong(a -> (long) a[2]).reversed()
                        .thenComparing(a -> (String) a[0]))
                .forEach(a -> {
                    long tien = (long) a[2];
                    double pct = tongToanCuc > 0
                            ? BigDecimal.valueOf(tien * 100.0 / tongToanCuc).setScale(2, RoundingMode.HALF_UP).doubleValue()
                            : 0.0;
                    System.out.printf("%-18s | %7d | %16s | %10s%n",
                            a[0], (int) a[1], fmtMoney(tien), fmtPct(pct));
                });
    }

    // =========================================================================
    // NHÓM 5: PHÂN TÍCH KINH DOANH, GIÁ LỊCH SỬ & ĐÁNH GIÁ (Q21 - Q25)
    // =========================================================================

    public static void q21(InMemorySmartStayStore s) {
        header("Q21. Doanh thu & giá trị trung bình đơn hoàn tất theo phân khúc khách hàng (TPH)");
        System.out.printf("%-15s | %10s | %16s | %16s%n",
                "Phân khúc TPH", "Số đơn HT", "Tổng doanh thu", "TB / Hợp đồng");

        s.datPhongs.getAll().stream()
                .filter(dp -> "HOAN_TAT".equals(dp.getTrangThaiDP()))
                .collect(Collectors.groupingBy(dp -> s.khachHangs.getById(dp.getMaKH()).getLoaiKhach()))
                .entrySet().stream()
                .map(e -> {
                    long tong = e.getValue().stream().mapToLong(DatPhong::tinhTongPhaiThu).sum();
                    long tb = BigDecimal.valueOf(tong)
                            .divide(BigDecimal.valueOf(e.getValue().size()), 0, RoundingMode.HALF_UP)
                            .longValue();
                    return new Object[]{e.getKey(), e.getValue().size(), tong, tb};
                })
                .sorted(Comparator.<Object[]>comparingLong(a -> (long) a[2]).reversed()
                        .thenComparing(a -> (String) a[0]))
                .forEach(a -> System.out.printf("%-15s | %10d | %16s | %16s%n",
                        a[0], (int) a[1], fmtMoney((long) a[2]), fmtMoney((long) a[3])));
    }

    public static void q22(InMemorySmartStayStore s) {
        header("Q22. Doanh thu dịch vụ phụ trợ theo từng nhóm dịch vụ (giữ nhóm 0)");
        System.out.printf("%-8s | %-24s | %8s | %8s | %15s%n",
                "Mã nhóm", "Tên nhóm dịch vụ", "Số lượt", "Tổng SL", "Doanh thu DV");

        s.nhomDichVus.getAll().stream()
                .map(ndv -> {
                    List<SuDungDichVu> ds = s.suDungDichVus.getAll().stream()
                            .filter(sd -> s.dichVus.getById(sd.getMaDV()).getMaNhomDV().equals(ndv.getMaNhomDV()))
                            .collect(Collectors.toList());
                    int soLuot = ds.size();
                    int tongSL = ds.stream().mapToInt(SuDungDichVu::getSoLuong).sum();
                    long dt = ds.stream().mapToLong(SuDungDichVu::getThanhTien).sum();
                    return new Object[]{ndv, soLuot, tongSL, dt};
                })
                .sorted(Comparator.<Object[]>comparingLong(a -> (long) a[3]).reversed()
                        .thenComparing(a -> ((NhomDichVu) a[0]).getMaNhomDV()))
                .forEach(a -> {
                    NhomDichVu ndv = (NhomDichVu) a[0];
                    System.out.printf("%-8s | %-24s | %8d | %8d | %15s%n",
                            ndv.getMaNhomDV(), ndv.getTenNhomDV(), (int) a[1], (int) a[2], fmtMoney((long) a[3]));
                });
    }

    public static void q23(InMemorySmartStayStore s) {
        header("Q23. Các lượt đặt phòng áp dụng giá mùa cao điểm (> giá niêm yết)");
        System.out.printf("%-6s | %-6s | %-24s | %13s | %13s | %12s%n",
                "Mã ĐP", "Phòng", "Hạng phòng", "Giá niêm yết", "Giá chốt", "Chênh lệch");

        s.chiTietDatPhongs.getAll().stream()
                .map(ct -> {
                    HangPhong hp = s.hangPhongs.getById(s.phongs.getById(ct.getSoPhong()).getMaHang());
                    long chenh = ct.getDonGiaDemChot() - hp.getDonGiaDemNiemYet();
                    return new Object[]{ct, hp, chenh};
                })
                .filter(a -> (long) a[2] > 0)
                .sorted(Comparator.<Object[]>comparingLong(a -> (long) a[2]).reversed()
                        .thenComparing(a -> ((ChiTietDatPhong) a[0]).getMaDP())
                        .thenComparing(a -> ((ChiTietDatPhong) a[0]).getSoPhong()))
                .forEach(a -> {
                    ChiTietDatPhong ct = (ChiTietDatPhong) a[0];
                    HangPhong hp = (HangPhong) a[1];
                    System.out.printf("%-6s | %-6s | %-24s | %13s | %13s | %12s%n",
                            ct.getMaDP(), ct.getSoPhong(), hp.getTenHang(),
                            fmtMoney(hp.getDonGiaDemNiemYet()), fmtMoney(ct.getDonGiaDemChot()), fmtMoney((long) a[2]));
                });
    }

    public static void q24(InMemorySmartStayStore s) {
        header("Q24. Điểm đánh giá trung bình theo từng hạng phòng (NULL-safe)");
        System.out.printf("%-8s | %-26s | %13s | %15s%n",
                "Mã hạng", "Tên hạng phòng", "Số lượt chấm", "Điểm trung bình");

        s.hangPhongs.getAll().stream()
                .sorted(Comparator.comparing(HangPhong::getMaHang))
                .forEach(hp -> {
                    List<ChiTietDatPhong> coDiem = s.chiTietDatPhongs.getAll().stream()
                            .filter(ct -> s.phongs.getById(ct.getSoPhong()).getMaHang().equals(hp.getMaHang())
                                       && ct.getDiemDanhGia() != null)
                            .collect(Collectors.toList());
                    OptionalDouble avg = coDiem.stream().mapToDouble(ChiTietDatPhong::getDiemDanhGia).average();
                    Double tb = avg.isPresent() ? avg.getAsDouble() : null;
                    System.out.printf("%-8s | %-26s | %13d | %15s%n",
                            hp.getMaHang(), hp.getTenHang(), coDiem.size(), fmtScore(tb));
                });
    }

    public static void q25(InMemorySmartStayStore s) {
        header("Q25. Khách hàng có tổng chi tiêu hoàn tất >= mức trung bình hệ thống");

        List<Object[]> chiTieuTheoKhach = s.datPhongs.getAll().stream()
                .filter(dp -> "HOAN_TAT".equals(dp.getTrangThaiDP()))
                .collect(Collectors.groupingBy(DatPhong::getMaKH))
                .entrySet().stream()
                .map(e -> {
                    KhachHang kh = s.khachHangs.getById(e.getKey());
                    long tong = e.getValue().stream().mapToLong(DatPhong::tinhTongPhaiThu).sum();
                    return new Object[]{kh, tong};
                })
                .collect(Collectors.toList());

        long sumAll = chiTieuTheoKhach.stream().mapToLong(a -> (long) a[1]).sum();
        long mucTB = chiTieuTheoKhach.isEmpty() ? 0L
                : BigDecimal.valueOf(sumAll)
                        .divide(BigDecimal.valueOf(chiTieuTheoKhach.size()), 0, RoundingMode.HALF_UP)
                        .longValue();

        System.out.printf("(Mức chi tiêu trung bình của khách đã hoàn tất lưu trú: %s VNĐ)%n", fmtMoney(mucTB));
        System.out.printf("%-6s | %-36s | %-12s | %15s%n",
                "Mã KH", "Họ tên khách hàng", "Loại khách", "Tổng chi tiêu");

        chiTieuTheoKhach.stream()
                .filter(a -> (long) a[1] >= mucTB)
                .sorted(Comparator.<Object[]>comparingLong(a -> (long) a[1]).reversed()
                        .thenComparing(a -> ((KhachHang) a[0]).getMaKH()))
                .forEach(a -> {
                    KhachHang kh = (KhachHang) a[0];
                    System.out.printf("%-6s | %-36s | %-12s | %15s%n",
                            kh.getMaKH(), kh.getHoTen(), kh.getLoaiKhach(), fmtMoney((long) a[1]));
                });
    }

    // =========================================================================
    // NHÓM 6: TOP-N ĐỒNG HẠNG, PHÉP CHIA QUAN HỆ & ĐA VAI TRÒ (Q26 - Q30)
    // =========================================================================

    public static void q26(InMemorySmartStayStore s) {
        header("Q26. Phòng đạt điểm đánh giá TB cao nhất mỗi hạng phòng (giữ đồng hạng)");
        System.out.printf("%-8s | %-26s | %-7s | %16s%n",
                "Mã hạng", "Tên hạng phòng", "Phòng", "Điểm TB cao nhất");

        List<Object[]> diemPhong = s.phongs.getAll().stream()
                .flatMap(p -> {
                    OptionalDouble avg = s.chiTietDatPhongs.getAll().stream()
                            .filter(ct -> ct.getSoPhong().equals(p.getSoPhong()) && ct.getDiemDanhGia() != null)
                            .mapToDouble(ChiTietDatPhong::getDiemDanhGia)
                            .average();
                    if (avg.isEmpty()) return Stream.<Object[]>empty();
                    double rounded = BigDecimal.valueOf(avg.getAsDouble()).setScale(2, RoundingMode.HALF_UP).doubleValue();
                    return Stream.<Object[]>of(new Object[]{p.getMaHang(), s.hangPhongs.getById(p.getMaHang()).getTenHang(), p.getSoPhong(), rounded});
                })
                .collect(Collectors.toList());

        diemPhong.stream()
                .filter(x -> {
                    double maxHang = diemPhong.stream()
                            .filter(y -> y[0].equals(x[0]))
                            .mapToDouble(y -> (double) y[3])
                            .max().orElse(0.0);
                    return Double.compare((double) x[3], maxHang) == 0;
                })
                .sorted(Comparator.<Object[], String>comparing(x -> (String) x[0])
                        .thenComparing(x -> (String) x[2]))
                .forEach(x -> System.out.printf("%-8s | %-26s | %-7s | %16s%n",
                        x[0], x[1], x[2], fmtScore((Double) x[3])));
    }

    public static void q27(InMemorySmartStayStore s) {
        header("Q27. Dịch vụ có doanh thu cao nhất trong từng nhóm dịch vụ (giữ đồng hạng)");
        System.out.printf("%-8s | %-22s | %-6s | %-28s | %13s%n",
                "Mã nhóm", "Tên nhóm", "Mã DV", "Tên dịch vụ", "Doanh thu");

        List<Object[]> dtDichVu = s.dichVus.getAll().stream()
                .map(dv -> {
                    long dt = s.suDungDichVus.getAll().stream()
                            .filter(sd -> sd.getMaDV().equals(dv.getMaDV()))
                            .mapToLong(SuDungDichVu::getThanhTien).sum();
                    return new Object[]{dv.getMaNhomDV(), s.nhomDichVus.getById(dv.getMaNhomDV()).getTenNhomDV(), dv.getMaDV(), dv.getTenDV(), dt};
                })
                .filter(x -> (long) x[4] > 0)
                .collect(Collectors.toList());

        dtDichVu.stream()
                .filter(x -> {
                    long maxNhom = dtDichVu.stream()
                            .filter(y -> y[0].equals(x[0]))
                            .mapToLong(y -> (long) y[4]).max().orElse(0L);
                    return (long) x[4] == maxNhom;
                })
                .sorted(Comparator.<Object[], String>comparing(x -> (String) x[0])
                        .thenComparing(x -> (String) x[2]))
                .forEach(x -> System.out.printf("%-8s | %-22s | %-6s | %-28s | %13s%n",
                        x[0], x[1], x[2], x[3], fmtMoney((long) x[4])));
    }

    public static void q28(InMemorySmartStayStore s) {
        header("Q28. Top 3 mức số lượng dịch vụ bán chạy nhất (giữ đồng hạng)");
        System.out.printf("%-6s | %-32s | %12s | %15s%n",
                "Mã DV", "Tên dịch vụ", "Tổng SL bán", "Doanh thu DV");

        List<Object[]> thongKeDV = s.dichVus.getAll().stream()
                .map(dv -> {
                    List<SuDungDichVu> ds = s.suDungDichVus.getAll().stream()
                            .filter(sd -> sd.getMaDV().equals(dv.getMaDV()))
                            .collect(Collectors.toList());
                    int sl = ds.stream().mapToInt(SuDungDichVu::getSoLuong).sum();
                    long dt = ds.stream().mapToLong(SuDungDichVu::getThanhTien).sum();
                    return new Object[]{dv.getMaDV(), dv.getTenDV(), sl, dt};
                })
                .filter(x -> (int) x[2] > 0)
                .collect(Collectors.toList());

        Set<Integer> top3Muc = thongKeDV.stream()
                .map(x -> (int) x[2])
                .distinct()
                .sorted(Comparator.reverseOrder())
                .limit(3)
                .collect(Collectors.toSet());

        thongKeDV.stream()
                .filter(x -> top3Muc.contains((int) x[2]))
                .sorted(Comparator.<Object[]>comparingInt(x -> (int) x[2]).reversed()
                        .thenComparing(x -> (String) x[0]))
                .forEach(x -> System.out.printf("%-6s | %-32s | %12d | %15s%n",
                        x[0], x[1], (int) x[2], fmtMoney((long) x[3])));
    }

    public static void q29(InMemorySmartStayStore s) {
        header("Q29. Phép chia quan hệ: Khách hàng đã lưu trú ở TẤT CẢ các hạng phòng");
        int tongSoHang = s.hangPhongs.getAll().size();

        System.out.printf("%-7s | %-32s | %-12s | %14s%n",
                "Mã KH", "Họ tên khách hàng", "Loại khách", "Số hạng đã ở");

        s.khachHangs.getAll().stream()
                .sorted(Comparator.comparing(KhachHang::getMaKH))
                .forEach(kh -> {
                    long soHangDaO = s.datPhongs.getAll().stream()
                            .filter(dp -> dp.getMaKH().equals(kh.getMaKH())
                                       && ("DANG_LUU_TRU".equals(dp.getTrangThaiDP()) || "HOAN_TAT".equals(dp.getTrangThaiDP())))
                            .flatMap(dp -> dp.getChiTietPhongs().stream())
                            .map(ct -> s.phongs.getById(ct.getSoPhong()).getMaHang())
                            .distinct()
                            .count();
                    if (tongSoHang > 0 && soHangDaO == tongSoHang) {
                        System.out.printf("%-7s | %-32s | %-12s | %14s%n",
                                kh.getMaKH(), kh.getHoTen(), kh.getLoaiKhach(), soHangDaO + "/" + tongSoHang);
                    }
                });
    }

    public static void q30(InMemorySmartStayStore s) {
        header("Q30. Báo cáo hiệu suất nhân sự đa vai trò (Lập đơn vs Thu ngân)");
        System.out.printf("%-6s | %-22s | %-10s | %10s | %12s | %15s%n",
                "Mã NV", "Họ tên nhân viên", "Vai trò", "Số đơn lập", "Số phiếu thu", "Tổng tiền thu");

        s.nhanViens.getAll().stream()
                .map(nv -> {
                    long soDonLap = s.datPhongs.getAll().stream()
                            .filter(dp -> dp.getMaNVTao().equals(nv.getMaNV()) && !"DA_HUY".equals(dp.getTrangThaiDP()))
                            .count();
                    List<PhieuThu> phieuNV = s.phieuThus.getAll().stream()
                            .filter(pt -> pt.getMaNVThu().equals(nv.getMaNV()))
                            .collect(Collectors.toList());
                    long tongThu = phieuNV.stream().mapToLong(PhieuThu::getSoTien).sum();
                    return new Object[]{nv, soDonLap, phieuNV.size(), tongThu};
                })
                .sorted(Comparator.<Object[]>comparingLong(a -> (long) a[3]).reversed()
                        .thenComparing(a -> ((NhanVien) a[0]).getMaNV()))
                .forEach(a -> {
                    NhanVien nv = (NhanVien) a[0];
                    System.out.printf("%-6s | %-22s | %-10s | %10d | %12d | %15s%n",
                            nv.getMaNV(), nv.getHoTen(), nv.getVaiTro(), (long) a[1], (int) a[2], fmtMoney((long) a[3]));
                });
    }
}
