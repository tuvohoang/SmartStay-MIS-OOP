package observer;

import java.time.LocalDateTime;

public record SuKienDatPhong(
        String maDP,
        String trangThaiCu,
        String trangThaiMoi,
        LocalDateTime thoiGianGiaoDich,
        String ghiChu
) {}
