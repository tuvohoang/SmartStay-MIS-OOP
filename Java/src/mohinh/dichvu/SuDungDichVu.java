package mohinh.dichvu;

import cotloi.Entity;
import java.time.LocalDateTime;

public final class SuDungDichVu extends Entity<String> {
    private final String maCTDP;
    private final String maDV;
    private final LocalDateTime thoiDiemSuDung;
    private final int soLuong;
    private final long donGiaChot;

    public SuDungDichVu(String maSD, String maCTDP, String maDV, LocalDateTime thoiDiemSuDung, int soLuong, long donGiaChot) {
        super(maSD);
        this.maCTDP = maCTDP;
        this.maDV = maDV;
        this.thoiDiemSuDung = thoiDiemSuDung;
        this.soLuong = soLuong;
        this.donGiaChot = donGiaChot;
    }

    public String getMaSD() { return getId(); }
    public String getMaCTDP() { return maCTDP; }
    public String getMaDV() { return maDV; }
    public LocalDateTime getThoiDiemSuDung() { return thoiDiemSuDung; }
    public int getSoLuong() { return soLuong; }
    public long getDonGiaChot() { return donGiaChot; }
    public long getThanhTien() { return (long) soLuong * donGiaChot; }
}
