package vn.ute.smartstay.observer;

import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.Locale;
import java.util.function.ToLongFunction;
import vn.ute.smartstay.domain.DatPhong;
import vn.ute.smartstay.domain.KhachHang;
import vn.ute.smartstay.domain.KhachThanhVien;

public final class LoyaltyUpgradeObserver {
    private final ToLongFunction<String> traCuuChiTieuLichSu;
    private final List<String> thongBao = new ArrayList<>();

    public LoyaltyUpgradeObserver(ToLongFunction<String> traCuuChiTieuLichSu) {
        this.traCuuChiTieuLichSu = traCuuChiTieuLichSu != null ? traCuuChiTieuLichSu : (id -> 0L);
    }

    public void dangKyTheoDoi(DatPhong dp, KhachHang khach) {
        dp.addTrangThaiListener((maDP, cu, moi, ghiChu) -> {
            if (!"HOAN_TAT".equals(moi) || !(khach instanceof KhachThanhVien)) return;
            KhachThanhVien tv = (KhachThanhVien) khach;
            long tichLuy = traCuuChiTieuLichSu.applyAsLong(tv.getMaKH()) + dp.tinhTongPhaiThu();
            String hangCu = tv.getHangThe().toUpperCase(Locale.ROOT);
            String hangMoi = hangCu;

            if (tichLuy >= 20_000_000L && !"PLATINUM".equals(hangCu)) hangMoi = "PLATINUM";
            else if (tichLuy >= 10_000_000L && "SILVER".equals(hangCu)) hangMoi = "GOLD";

            if (!hangMoi.equals(hangCu)) {
                tv.nangHangThe(hangMoi);
                thongBao.add(String.format(Locale.US,
                        "[LOYALTY UPGRADE] Khách thành viên %s (%s) đạt tích lũy %,d VNĐ -> Tự động nâng hạng %s -> %s!",
                        tv.getMaKH(), tv.getHoTen(), tichLuy, hangCu, hangMoi));
            }
        });
    }

    public List<String> getLichSuNangHang() { return Collections.unmodifiableList(thongBao); }
}
