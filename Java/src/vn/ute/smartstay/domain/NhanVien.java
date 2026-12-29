package vn.ute.smartstay.domain;

public final class NhanVien extends Entity<String> {
    private final String hoTen;
    private final String vaiTro;
    private final boolean dangLamViec;

    public NhanVien(String maNV, String hoTen, String vaiTro, boolean dangLamViec) {
        super(maNV);
        this.hoTen = hoTen;
        this.vaiTro = vaiTro;
        this.dangLamViec = dangLamViec;
    }

    public String getMaNV() { return getId(); }
    public String getHoTen() { return hoTen; }
    public String getVaiTro() { return vaiTro; }
    public boolean isDangLamViec() { return dangLamViec; }
}
