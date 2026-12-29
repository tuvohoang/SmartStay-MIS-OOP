package vn.ute.smartstay.strategy;

import java.time.LocalDate;

public interface IChinhSachGiaPhong {
    String getTenChinhSach();
    long tinhDonGiaDem(long giaNiemYet, LocalDate ngayNhan, LocalDate ngayTra);
}
