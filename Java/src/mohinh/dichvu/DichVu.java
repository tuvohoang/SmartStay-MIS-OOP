package mohinh.dichvu;

import cotloi.Entity;

public final class DichVu extends Entity<String> {
    private final String tenDV;
    private final String donViTinh;
    private final long donGiaNiemYet;
    private final String maNhomDV;

    public DichVu(String maDV, String tenDV, String donViTinh, long donGiaNiemYet, String maNhomDV) {
        super(maDV);
        this.tenDV = tenDV;
        this.donViTinh = donViTinh;
        this.donGiaNiemYet = donGiaNiemYet;
        this.maNhomDV = maNhomDV;
    }

    public String getMaDV() { return getId(); }
    public String getTenDV() { return tenDV; }
    public String getDonViTinh() { return donViTinh; }
    public long getDonGiaNiemYet() { return donGiaNiemYet; }
    public String getMaNhomDV() { return maNhomDV; }
}
