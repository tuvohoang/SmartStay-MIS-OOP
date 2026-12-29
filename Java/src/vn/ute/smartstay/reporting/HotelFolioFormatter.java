package vn.ute.smartstay.reporting;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.Comparator;
import java.util.List;
import java.util.Locale;
import java.util.stream.Collectors;
import vn.ute.smartstay.domain.*;
import vn.ute.smartstay.repository.InMemorySmartStayStore;
import vn.ute.smartstay.strategy.ChinhSachTraTreTieuChuan;

public final class HotelFolioFormatter {
    private static final DateTimeFormatter DATE_FMT = DateTimeFormatter.ofPattern("dd/MM/yyyy");
    private static final DateTimeFormatter DT_FMT = DateTimeFormatter.ofPattern("dd/MM/yyyy HH:mm");

    private HotelFolioFormatter() {}

    private static String money(long v) { return String.format(Locale.US, "%,d", v); }

    public static String taoBanInFolio(DatPhong dp, KhachHang kh, InMemorySmartStayStore store) {
        ChinhSachTraTreTieuChuan latePolicy = new ChinhSachTraTreTieuChuan();
        StringBuilder sb = new StringBuilder();
        String tenKH = kh != null ? kh.getHoTen() : dp.getMaKH();
        String hangKH = kh != null ? kh.moTaPhanHang() : "N/A";

        sb.append("==========================================================================\n");
        sb.append("                 SMARTSTAY BOUTIQUE HOTEL — GUEST FOLIO                   \n");
        sb.append("==========================================================================\n");
        sb.append(String.format("Mã hợp đồng : %-18s | Trạng thái : %s%n", dp.getMaDP(), dp.getTrangThaiDP()));
        sb.append(String.format("Khách hàng  : %s%n", tenKH));
        sb.append(String.format("Phân hạng   : %s%n", hangKH));
        sb.append(String.format("Lưu trú     : %s -> %s (%d đêm)%n",
                dp.getNgayNhanDuKien().format(DATE_FMT), dp.getNgayTraDuKien().format(DATE_FMT), dp.getSoDem()));
        sb.append("--------------------------------------------------------------------------\n");
        sb.append("1. CHI TIẾT TIỀN PHÒNG:\n");

        LocalDateTime maxCheckOut = null;
        long tongMotDem = 0L;
        List<ChiTietDatPhong> phongs = dp.getChiTietPhongs().stream()
                .sorted(Comparator.comparing(ChiTietDatPhong::getSoPhong)).collect(Collectors.toList());
        for (ChiTietDatPhong ct : phongs) {
            long thanhTien = ct.getDonGiaDemChot() * dp.getSoDem();
            tongMotDem += ct.getDonGiaDemChot();
            if (ct.getThoiDiemCheckOut() != null && (maxCheckOut == null || ct.getThoiDiemCheckOut().isAfter(maxCheckOut))) {
                maxCheckOut = ct.getThoiDiemCheckOut();
            }
            String diemStr = ct.getDiemDanhGia() != null
                    ? String.format(Locale.US, " | Đánh giá: %.1f/10", ct.getDiemDanhGia()) : "";
            sb.append(String.format("   • Phòng %-5s (%d khách) : %11s x %d đêm = %13s VNĐ%s%n",
                    ct.getSoPhong(), ct.getSoKhach(), money(ct.getDonGiaDemChot()), dp.getSoDem(), money(thanhTien), diemStr));
        }

        sb.append("--------------------------------------------------------------------------\n");
        sb.append("2. DỊCH VỤ PHỤ TRỢ ĐÃ SỬ DỤNG:\n");
        List<Object[]> dsDV = dp.getChiTietPhongs().stream()
                .flatMap(c -> c.getSuDungDichVus().stream().map(sd -> new Object[]{c.getSoPhong(), sd}))
                .sorted(Comparator.comparing(a -> ((SuDungDichVu) a[1]).getThoiDiemSuDung()))
                .collect(Collectors.toList());
        if (dsDV.isEmpty()) {
            sb.append("   (Không phát sinh dịch vụ phụ trợ)\n");
        } else {
            for (Object[] item : dsDV) {
                SuDungDichVu sd = (SuDungDichVu) item[1];
                DichVu dv = store != null ? store.dichVus.getById(sd.getMaDV()) : null;
                String tenDV = dv != null ? dv.getTenDV() : sd.getMaDV();
                sb.append(String.format("   • [%s] %-26s : %2d x %10s = %13s VNĐ%n",
                        item[0], tenDV, sd.getSoLuong(), money(sd.getDonGiaChot()), money(sd.getThanhTien())));
            }
        }

        long phuThuTre = maxCheckOut != null
                ? latePolicy.tinhPhuThuTraTre(dp.getNgayTraDuKien(), maxCheckOut, tongMotDem) : 0L;

        sb.append("--------------------------------------------------------------------------\n");
        sb.append("3. LỊCH SỬ PHIẾU THU:\n");
        if (dp.getPhieuThus().isEmpty()) {
            sb.append("   (Chưa có phiếu thu nào)\n");
        } else {
            dp.getPhieuThus().stream()
                    .sorted(Comparator.comparing(PhieuThu::getNgayThu).thenComparing(PhieuThu::getSoPhieu))
                    .forEach(pt -> sb.append(String.format("   • %-7s | %s | %-15s | %-16s | %12s VNĐ%n",
                            pt.getSoPhieu(), pt.getNgayThu().format(DT_FMT), pt.getLoaiPhieu(), pt.getPhuongThuc(), money(pt.getSoTien()))));
        }

        sb.append("--------------------------------------------------------------------------\n");
        sb.append(String.format("   Tổng tiền phòng                    : %15s VNĐ%n", money(dp.tinhTienPhong())));
        sb.append(String.format("   Tổng tiền dịch vụ                  : %15s VNĐ%n", money(dp.tinhTienDichVu())));
        sb.append(String.format(Locale.US, "   Chiết khấu (%-6s)                : -%14s VNĐ%n",
                String.format(Locale.US, "%.0f%%", dp.getTyLeGiamGiaChot()), money(dp.tinhTienGiam())));
        sb.append(String.format("   Tổng phải thu hợp đồng             : %15s VNĐ%n", money(dp.tinhTongPhaiThu())));
        if (phuThuTre > 0) {
            sb.append(String.format("   Phụ thu trả trễ tham chiếu         : +%14s VNĐ (%s)%n",
                    money(phuThuTre), latePolicy.dienGiaiMucPhuThu(dp.getNgayTraDuKien(), maxCheckOut)));
        }
        sb.append(String.format("   Tổng đã thu                        : %15s VNĐ%n", money(dp.tinhDaThu())));
        sb.append(String.format("   CÒN PHẢI THU (CÔNG NỢ HỢP ĐỒNG)    : %15s VNĐ%n", money(dp.tinhConPhaiThu())));
        sb.append("==========================================================================");
        return sb.toString();
    }
}
