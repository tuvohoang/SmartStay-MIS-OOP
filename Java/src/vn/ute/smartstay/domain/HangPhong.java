package vn.ute.smartstay.domain;

public final class HangPhong extends Entity<String> {
    private final String tenHang;
    private final long donGiaDemNiemYet;
    private final int sucChuaToiDa;

    public HangPhong(String maHang, String tenHang, long donGiaDemNiemYet, int sucChuaToiDa) {
        super(maHang);
        this.tenHang = tenHang;
        this.donGiaDemNiemYet = donGiaDemNiemYet;
        this.sucChuaToiDa = sucChuaToiDa;
    }

    public String getMaHang() { return getId(); }
    public String getTenHang() { return tenHang; }
    public long getDonGiaDemNiemYet() { return donGiaDemNiemYet; }
    public int getSucChuaToiDa() { return sucChuaToiDa; }
}
