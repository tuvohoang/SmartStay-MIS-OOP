package model;

import java.time.LocalDate;
import java.time.format.DateTimeFormatter;
import java.time.temporal.ChronoUnit;
import java.util.Objects;
import exceptions.SmartStayDomainException;

public final class KhoangNgayLuuTru implements Comparable<KhoangNgayLuuTru> {
    private static final DateTimeFormatter FMT = DateTimeFormatter.ofPattern("dd/MM/yyyy");

    private final LocalDate tuNgay;
    private final LocalDate denNgay;

    public KhoangNgayLuuTru(LocalDate tuNgay, LocalDate denNgay) {
        if (tuNgay == null || denNgay == null || !denNgay.isAfter(tuNgay)) {
            throw new SmartStayDomainException("BR-01", "Ngày trả dự kiến phải sau ngày nhận ít nhất 1 đêm.");
        }
        this.tuNgay = tuNgay;
        this.denNgay = denNgay;
    }

    public LocalDate getTuNgay() { return tuNgay; }
    public LocalDate getDenNgay() { return denNgay; }
    public int getSoDem() { return (int) ChronoUnit.DAYS.between(tuNgay, denNgay); }

    public boolean giaoNhauVoi(KhoangNgayLuuTru other) {
        return this.tuNgay.isBefore(other.denNgay) && other.tuNgay.isBefore(this.denNgay);
    }

    @Override
    public int compareTo(KhoangNgayLuuTru o) {
        int cmp = this.tuNgay.compareTo(o.tuNgay);
        return cmp != 0 ? cmp : this.denNgay.compareTo(o.denNgay);
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof KhoangNgayLuuTru that)) return false;
        return Objects.equals(tuNgay, that.tuNgay) && Objects.equals(denNgay, that.denNgay);
    }

    @Override
    public int hashCode() { return Objects.hash(tuNgay, denNgay); }

    @Override
    public String toString() {
        return "[" + tuNgay.format(FMT) + " -> " + denNgay.format(FMT) + ") (" + getSoDem() + " đêm)";
    }
}
