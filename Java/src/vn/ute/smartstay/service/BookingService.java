package vn.ute.smartstay.service;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.Comparator;
import java.util.Locale;
import vn.ute.smartstay.common.Result;
import vn.ute.smartstay.domain.*;
import vn.ute.smartstay.repository.InMemorySmartStayStore;
import vn.ute.smartstay.strategy.*;

public final class BookingService {
    private final InMemorySmartStayStore store;

    public BookingService(InMemorySmartStayStore store) {
        this.store = store;
    }

    public boolean kiemTraPhongTrong(String soPhong, LocalDate tuNgay, LocalDate denNgay) {
        if (!denNgay.isAfter(tuNgay)) return false;
        Phong p = store.phongs.getById(soPhong);
        if (p == null || !"SAN_SANG".equals(p.getTrangThaiPhong())) return false;

        return store.chiTietDatPhongs.getAll().stream()
                .filter(ct -> ct.getSoPhong().equals(soPhong))
                .map(ct -> store.datPhongs.getById(ct.getMaDP()))
                .noneMatch(dp -> !"DA_HUY".equals(dp.getTrangThaiDP())
                              && dp.getNgayNhanDuKien().isBefore(denNgay)
                              && tuNgay.isBefore(dp.getNgayTraDuKien()));
    }

    public void chayDemoKienTrucOOP() {
        System.out.println();
        System.out.println("==========================================================================================");
        System.out.println("   PHẦN A — DEMO KIẾN TRÚC OOP, ĐA HÌNH TPH, STRATEGY & STATE MACHINE (JAVA)  ");
        System.out.println("==========================================================================================");

        System.out.println("\n[1] ĐA HÌNH CÂY KẾ THỪA KHACHHANG (4 TÍNH CHẤT OOP):");
        System.out.printf("%-7s | %-18s | %-36s | %12s | %9s%n",
                "Mã KH", "Kiểu Runtime Java", "Mô tả phân hạng", "Giảm (3đ,3p)", "Tỷ lệ cọc");
        System.out.println("------------------------------------------------------------------------------------------");

        store.khachHangs.getAll().stream()
                .sorted(Comparator.comparing(KhachHang::getMaKH))
                .forEach(kh -> System.out.printf("%-7s | %-18s | %-36s | %12s | %9s%n",
                        kh.getMaKH(),
                        kh.getClass().getSimpleName(),
                        kh.moTaPhanHang(),
                        fmtPctClean(kh.tinhTyLeGiam(3, 3)),
                        fmtPctClean(kh.tinhTyLeCocYeuCau())));

        System.out.println("\n[2] DEMO VÒNG ĐỜI HỢP ĐỒNG (STATE MACHINE + LISTENER + STRATEGY + RESULT<T>):");
        KhachHang khachDN = store.khachHangs.getById("KH04");
        Phong p101 = store.phongs.getById("P101");
        Phong p203 = store.phongs.getById("P203");
        Phong p302 = store.phongs.getById("P302");
        DichVu dvBuffet = store.dichVus.getById("DV01");

        LocalDate tuNgay = LocalDate.of(2026, 12, 20);
        LocalDate denNgay = LocalDate.of(2026, 12, 22);

        DatPhong donDemo = new DatPhong("DP-DEMO", khachDN.getMaKH(), "NV01",
                LocalDateTime.of(2026, 12, 10, 9, 0), tuNgay, denNgay, 0, 0, "MOI_TAO");

        donDemo.addTrangThaiListener((maDP, cu, moi, ghiChu) ->
                System.out.println("   [EVENT] " + maDP + ": " + cu + " -> " + moi + " (" + ghiChu + ")"));

        IChinhSachGiaPhong muaCaoDiem = new GiaMuaCaoDiemStrategy(1.20);
        System.out.println("   • Kiểm tra phòng trống [20/12..22/12): P101=" + kiemTraPhongTrong("P101", tuNgay, denNgay)
                + ", P103(Bảo trì)=" + kiemTraPhongTrong("P103", tuNgay, denNgay));

        System.out.println("   • Thử đặt 5 người vào phòng Standard (tối đa 2): "
                + donDemo.themPhongDomain("CT-ERR", p101, store.hangPhongs.getById(p101.getMaHang()), 5, khachDN, muaCaoDiem));

        donDemo.themPhongDomain("CT-D1", p101, store.hangPhongs.getById(p101.getMaHang()), 2, khachDN, muaCaoDiem);
        donDemo.themPhongDomain("CT-D2", p203, store.hangPhongs.getById(p203.getMaHang()), 2, khachDN, muaCaoDiem);
        donDemo.themPhongDomain("CT-D3", p302, store.hangPhongs.getById(p302.getMaHang()), 3, khachDN, muaCaoDiem);
        System.out.printf(Locale.US, "   • Đã thêm 3 phòng với [%s] -> Chiết khấu chốt đa hình = %.2f%%, Cọc yêu cầu = %,d VNĐ%n",
                muaCaoDiem.getTenChinhSach(), donDemo.getTyLeGiamGiaChot(), donDemo.getTienCocYeuCau());

        System.out.println("   • Thử Check-in khi chưa đặt cọc: "
                + donDemo.nhanPhongCheckInDomain(LocalDateTime.of(2026, 12, 20, 14, 0)));

        PhuongThucThanhToan qrPay = new ChuyenKhoanQRPayment("VCB-QR-998811");
        Result<PhieuThu> phieuCoc = qrPay.lapPhieuThu("PT-D1", donDemo.getMaDP(), "NV02",
                donDemo.getTienCocYeuCau(), "DAT_COC", LocalDateTime.of(2026, 12, 10, 10, 0));
        donDemo.ghiNhanPhieuThuDomain(phieuCoc.getValue());

        donDemo.nhanPhongCheckInDomain(LocalDateTime.of(2026, 12, 20, 14, 0));
        donDemo.ghiNhanDichVuDomain("SD-D1", "P101", dvBuffet, 4, LocalDateTime.of(2026, 12, 21, 7, 30));

        System.out.println("   • Thử trả phòng khi còn công nợ: "
                + donDemo.quyetToanTraPhongDomain(LocalDateTime.of(2026, 12, 22, 11, 30)));

        PhuongThucThanhToan cardPay = new TheNganHangPayment("**** **** **** 4567");
        Result<PhieuThu> phieuQT = cardPay.lapPhieuThu("PT-D2", donDemo.getMaDP(), "NV02",
                donDemo.tinhConPhaiThu(), "QUYET_TOAN", LocalDateTime.of(2026, 12, 22, 11, 25));
        donDemo.ghiNhanPhieuThuDomain(phieuQT.getValue());
        donDemo.quyetToanTraPhongDomain(LocalDateTime.of(2026, 12, 22, 11, 30));

        ChiTietDatPhong ctD1 = donDemo.getChiTietPhongs().get(0);
        System.out.println("   • Chấm điểm phòng P101 sau HOAN_TAT: " + ctD1.chamDiem(donDemo.getTrangThaiDP(), 9.6)
                + " (Điểm = " + ctD1.getDiemDanhGia() + ")");
        System.out.println("   • Thử hủy đơn đã HOAN_TAT: " + donDemo.huyDatPhong("Đổi ý"));
        System.out.printf(Locale.US,
                "   => Tổng kết đơn %s: Tiền phòng=%,d | Tiền DV=%,d | Giảm=%,d | Phải thu=%,d | Còn nợ=%,d%n",
                donDemo.getMaDP(), donDemo.tinhTienPhong(), donDemo.tinhTienDichVu(),
                donDemo.tinhTienGiam(), donDemo.tinhTongPhaiThu(), donDemo.tinhConPhaiThu());
    }

    private static String fmtPctClean(double val) {
        return (val == (long) val)
                ? String.format(Locale.US, "%d%%", (long) val)
                : String.format(Locale.US, "%.2f%%", val);
    }
}
