package mohinh.datphong;

import cotloi.Entity;
import java.time.LocalDateTime;

public final class PhieuThu extends Entity<String> {
    private final String maDP;
    private final String maNVThu;
    private final LocalDateTime ngayThu;
    private final long soTien;
    private final String loaiPhieu;
    private final String phuongThuc;

    public PhieuThu(String soPhieu, String maDP, String maNVThu, LocalDateTime ngayThu,
                    long soTien, String loaiPhieu, String phuongThuc) {
        super(soPhieu);
        this.maDP = maDP;
        this.maNVThu = maNVThu;
        this.ngayThu = ngayThu;
        this.soTien = soTien;
        this.loaiPhieu = loaiPhieu;
        this.phuongThuc = phuongThuc;
    }

    public String getSoPhieu() { return getId(); }
    public String getMaDP() { return maDP; }
    public String getMaNVThu() { return maNVThu; }
    public LocalDateTime getNgayThu() { return ngayThu; }
    public long getSoTien() { return soTien; }
    public String getLoaiPhieu() { return loaiPhieu; }
    public String getPhuongThuc() { return phuongThuc; }
}
