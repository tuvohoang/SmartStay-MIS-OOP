package vn.ute.smartstay.strategy;

import java.time.LocalDate;
import java.util.Locale;

public final class GiaMuaCaoDiemStrategy implements IChinhSachGiaPhong {
    private final double heSoPhuThu;

    public GiaMuaCaoDiemStrategy(double heSoPhuThu) {
        this.heSoPhuThu = Math.max(1.0, heSoPhuThu);
    }

    @Override
    public String getTenChinhSach() {
        return String.format(Locale.US, "Giá mùa cao điểm (x%.2f)", heSoPhuThu);
    }

    @Override
    public long tinhDonGiaDem(long giaNiemYet, LocalDate ngayNhan, LocalDate ngayTra) {
        return Math.round(giaNiemYet * heSoPhuThu);
    }
}
