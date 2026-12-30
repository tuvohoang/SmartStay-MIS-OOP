package observer;

import interfaces.LangNgheSuKienDatPhong;
import observer.SuKienDatPhong;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import model.datphong.DatPhong;

public final class AuditLogObserver implements LangNgheSuKienDatPhong {
    private static final DateTimeFormatter TIME_FMT = DateTimeFormatter.ofPattern("HH:mm:ss");
    private final List<String> logs = new ArrayList<>();

    public void dangKyTheoDoi(DatPhong dp) {
        dp.addTrangThaiListener((maDP, cu, moi, ghiChu) ->
                xuLy(new SuKienDatPhong(maDP, cu, moi, LocalDateTime.now(), ghiChu)));
    }

    @Override
    public void xuLy(SuKienDatPhong suKien) {
        logs.add("[AUDIT " + LocalTime.now().format(TIME_FMT) + "] Hợp đồng "
                + suKien.maDP() + ": " + suKien.trangThaiCu() + " -> " + suKien.trangThaiMoi()
                + " | " + suKien.ghiChu());
    }

    public List<String> getNhatKy() { return Collections.unmodifiableList(logs); }
}
