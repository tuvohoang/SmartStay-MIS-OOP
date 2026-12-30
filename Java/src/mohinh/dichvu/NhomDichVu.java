package mohinh.dichvu;

import cotloi.Entity;

public final class NhomDichVu extends Entity<String> {
    private final String tenNhomDV;

    public NhomDichVu(String maNhomDV, String tenNhomDV) {
        super(maNhomDV);
        this.tenNhomDV = tenNhomDV;
    }

    public String getMaNhomDV() { return getId(); }
    public String getTenNhomDV() { return tenNhomDV; }
}
