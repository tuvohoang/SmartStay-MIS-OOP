package vn.ute.smartstay.strategy;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

public final class ChinhSachTraTreTieuChuan {
    private static final DateTimeFormatter FMT = DateTimeFormatter.ofPattern("HH:mm dd/MM");

    public double layTyLePhuThu(LocalDate ngayTraDuKien, LocalDateTime checkOutThucTe) {
        LocalDateTime moc12h = ngayTraDuKien.atTime(12, 0);
        if (!checkOutThucTe.isAfter(moc12h)) return 0.0;
        if (!checkOutThucTe.isAfter(ngayTraDuKien.atTime(15, 0))) return 0.30;
        if (!checkOutThucTe.isAfter(ngayTraDuKien.atTime(18, 0))) return 0.50;
        return 1.00;
    }

    public long tinhPhuThuTraTre(LocalDate ngayTraDuKien, LocalDateTime checkOutThucTe, long tongDonGiaMotDem) {
        return Math.round(tongDonGiaMotDem * layTyLePhuThu(ngayTraDuKien, checkOutThucTe));
    }

    public String dienGiaiMucPhuThu(LocalDate ngayTraDuKien, LocalDateTime checkOutThucTe) {
        double tyLe = layTyLePhuThu(ngayTraDuKien, checkOutThucTe);
        if (tyLe == 0.0) return "Đúng giờ (0%)";
        return "Trả trễ lúc " + checkOutThucTe.format(FMT) + " (+" + Math.round(tyLe * 100) + "%)";
    }
}
