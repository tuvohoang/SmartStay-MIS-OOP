package vn.ute.smartstay.strategy;

import java.time.LocalDate;

public final class GiaNgayThuongStrategy implements IChinhSachGiaPhong {
    @Override
    public String getTenChinhSach() {
        return "Giá tiêu chuẩn ngày thường (x1.00)";
    }

    @Override
    public long tinhDonGiaDem(long giaNiemYet, LocalDate ngayNhan, LocalDate ngayTra) {
        return giaNiemYet;
    }
}
