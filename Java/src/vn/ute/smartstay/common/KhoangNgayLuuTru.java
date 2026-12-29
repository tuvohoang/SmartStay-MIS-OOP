package vn.ute.smartstay.common;

import java.time.LocalDate;
import java.time.format.DateTimeFormatter;
import java.time.temporal.ChronoUnit;
import java.util.Objects;
import vn.ute.smartstay.domain.exception.SmartStayDomainException;

public final class KhoangNgayLuuTru implements Comparable<KhoangNgayLuuTru> {
    private static final DateTimeFormatter FMT = DateTimeFormatter.ofPattern("dd/MM/yyyy");
    private final LocalDate tuNgay;
    private final LocalDate denNgay;

    public KhoangNgayLuuTru(LocalDate tuNgay, LocalDate denNgay) {
        if (tuNgay == null || denNgay == null || !denNgay.isAfter(tuNgay)) {
            throw new SmartStayDomainException("BR-01",
                    "Khoảng lưu trú không hợp lệ: Ngày trả phải sau Ngày nhận ít nhất 1 đêm.");
        }
        this.tuNgay = tuNgay;
        this.denNgay = denNgay;
    }

    public LocalDate getTuNgay() { return tuNgay; }
    public LocalDate getDenNgay() { return denNgay; }
    public int getSoDem() { return (int) ChronoUnit.DAYS.between(tuNgay, denNgay); }

    public boolean giaoNhauVoi(KhoangNgayLuuTru other) {
        return tuNgay.isBefore(other.denNgay) && other.tuNgay.isBefore(denNgay);
    }

    public boolean chuaNgay(LocalDate d) {
        return !d.isBefore(tuNgay) && d.isBefore(denNgay);
    }

    @Override
    public int compareTo(KhoangNgayLuuTru o) {
        int c = tuNgay.compareTo(o.tuNgay);
        return c != 0 ? c : denNgay.compareTo(o.denNgay);
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof KhoangNgayLuuTru)) return false;
        KhoangNgayLuuTru that = (KhoangNgayLuuTru) o;
        return Objects.equals(tuNgay, that.tuNgay) && Objects.equals(denNgay, that.denNgay);
    }

    @Override
    public int hashCode() {
        return Objects.hash(tuNgay, denNgay);
    }

    @Override
    public String toString() {
        return "[" + tuNgay.format(FMT) + " -> " + denNgay.format(FMT) + ", " + getSoDem() + " đêm)";
    }
}
