package vn.ute.smartstay.strategy;

import java.time.LocalDate;
import java.time.temporal.ChronoUnit;

public final class ChinhSachHuyDonTheoBac {

    public static final class KetQuaQuyetToanHuyDon {
        private final int soNgayBaoTruoc;
        private final long tienPhatHuyDon;
        private final long tienHoanTraKhach;
        private final String dienGiai;

        public KetQuaQuyetToanHuyDon(int soNgayBaoTruoc, long phat, long hoan, String dienGiai) {
            this.soNgayBaoTruoc = soNgayBaoTruoc;
            this.tienPhatHuyDon = phat;
            this.tienHoanTraKhach = hoan;
            this.dienGiai = dienGiai;
        }

        public int getSoNgayBaoTruoc() { return soNgayBaoTruoc; }
        public long getTienPhatHuyDon() { return tienPhatHuyDon; }
        public long getTienHoanTraKhach() { return tienHoanTraKhach; }
        public String getDienGiai() { return dienGiai; }
    }

    public KetQuaQuyetToanHuyDon tinhPhiHuyVaHoanCoc(LocalDate ngayNhanDuKien, LocalDate ngayBaoHuy,
                                                     long tienCocYeuCau, long daThu) {
        int soNgay = (int) ChronoUnit.DAYS.between(ngayBaoHuy, ngayNhanDuKien);
        long mucPhat;
        String lyDo;
        if (soNgay >= 7) {
            mucPhat = 0L;
            lyDo = "Hủy sớm >= 7 ngày (Miễn phí phạt 0%)";
        } else if (soNgay >= 3) {
            mucPhat = Math.round(tienCocYeuCau * 0.50);
            lyDo = "Hủy trước 3-6 ngày (Phạt 50% tiền cọc)";
        } else {
            mucPhat = tienCocYeuCau;
            lyDo = "Hủy sát ngày < 3 ngày (Phạt 100% tiền cọc)";
        }
        long phatThucTe = Math.min(daThu, mucPhat);
        long hoanKhach = Math.max(0L, daThu - phatThucTe);
        return new KetQuaQuyetToanHuyDon(soNgay, phatThucTe, hoanKhach, lyDo);
    }
}
