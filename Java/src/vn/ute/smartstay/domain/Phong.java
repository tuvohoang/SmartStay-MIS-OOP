package vn.ute.smartstay.domain;

public final class Phong extends Entity<String> {
    private final int tang;
    private final String maHang;
    private String trangThaiPhong; // SAN_SANG | BAO_TRI

    public Phong(String soPhong, int tang, String maHang, String trangThaiPhong) {
        super(soPhong);
        this.tang = tang;
        this.maHang = maHang;
        this.trangThaiPhong = trangThaiPhong;
    }

    public String getSoPhong() { return getId(); }
    public int getTang() { return tang; }
    public String getMaHang() { return maHang; }
    public String getTrangThaiPhong() { return trangThaiPhong; }
    public void setTrangThaiPhong(String trangThaiPhong) { this.trangThaiPhong = trangThaiPhong; }
}
