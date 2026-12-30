package cotloi;

import java.time.LocalTime;

public record ChinhSachDatPhong(
        int soPhongToiDaMoiDon,
        int gioiHanSoLanDoiLich,
        double tyLePhatHuySatNgay,
        LocalTime gioCheckInTieuChuan,
        LocalTime gioCheckOutTieuChuan
) {
    public static final ChinhSachDatPhong MAC_DINH =
            new ChinhSachDatPhong(10, 2, 100.0, LocalTime.of(14, 0), LocalTime.of(12, 0));
}
