package model.phong;

import interfaces.CoTheDatPhong;
import model.Entity;

public final class Phong extends Entity<String> implements CoTheDatPhong {
    private final int tang;
    private final String maHang;
    private String trangThaiPhong;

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

    @Override
    public boolean coTheDatPhong() {
        return "SAN_SANG".equalsIgnoreCase(trangThaiPhong);
    }

    @Override
    public void duaVaoBaoTri() {
        this.trangThaiPhong = "BAO_TRI";
    }

    @Override
    public void moKhoaSanSang() {
        this.trangThaiPhong = "SAN_SANG";
    }

    public ViTriPhong layThongTinViTri() {
        return new ViTriPhong(getSoPhong(), tang, trangThaiPhong);
    }

    public static final class ViTriPhong {
        private final String soPhong;
        private final int tang;
        private final String trangThai;

        public ViTriPhong(String soPhong, int tang, String trangThai) {
            this.soPhong = soPhong;
            this.tang = tang;
            this.trangThai = trangThai;
        }

        public String getSoPhong() { return soPhong; }
        public int getTang() { return tang; }
        public String getTrangThai() { return trangThai; }
    }
}
