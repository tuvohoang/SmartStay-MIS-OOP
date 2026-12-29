package vn.ute.smartstay.observer;

import java.time.LocalTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import vn.ute.smartstay.domain.DatPhong;

public final class AuditLogObserver {
    private static final DateTimeFormatter TIME_FMT = DateTimeFormatter.ofPattern("HH:mm:ss");
    private final List<String> logs = new ArrayList<>();

    public void dangKyTheoDoi(DatPhong dp) {
        dp.addTrangThaiListener((maDP, cu, moi, ghiChu) ->
                logs.add("[AUDIT " + LocalTime.now().format(TIME_FMT) + "] Hợp đồng " + maDP + ": " + cu + " -> " + moi + " | " + ghiChu));
    }

    public List<String> getNhatKy() { return Collections.unmodifiableList(logs); }
}
