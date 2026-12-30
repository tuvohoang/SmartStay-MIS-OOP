package mohinh.nhanvien;

import cotloi.Entity;
import cotloi.VaiTroNhanVien;

public abstract class NhanVien extends Entity<String> {
    private final String hoTen;
    private final String vaiTro;
    private final boolean dangLamViec;

    protected NhanVien(String maNV, String hoTen, String vaiTro, boolean dangLamViec) {
        super(maNV);
        this.hoTen = hoTen;
        this.vaiTro = vaiTro;
        this.dangLamViec = dangLamViec;
    }

    public String getMaNV() { return getId(); }
    public String getHoTen() { return hoTen; }
    public String getVaiTro() { return vaiTro; }
    public boolean isDangLamViec() { return dangLamViec; }
    public VaiTroNhanVien getVaiTroEnum() { return VaiTroNhanVien.valueOf(vaiTro); }

    public abstract long tinhLuongThang();
    public abstract String moTaChucDanh();

    public boolean coQuyenPheDuyetDacBiet() { return false; }

    @Override
    public String toString() {
        return "[" + getMaNV() + "] " + hoTen + " (" + moTaChucDanh() + ")";
    }
}
