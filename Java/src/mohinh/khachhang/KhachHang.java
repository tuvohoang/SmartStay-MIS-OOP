package mohinh.khachhang;

import cotloi.Entity;
import cotloi.LoaiKhachHang;

public abstract class KhachHang extends Entity<String> {
    private final String hoTen;
    private final String cccdPassport;
    private final String soDienThoai;
    private final String loaiKhach;

    protected KhachHang(String maKH, String hoTen, String cccdPassport, String soDienThoai, String loaiKhach) {
        super(maKH);
        this.hoTen = hoTen;
        this.cccdPassport = cccdPassport;
        this.soDienThoai = soDienThoai;
        this.loaiKhach = loaiKhach;
    }

    public String getMaKH() { return getId(); }
    public String getHoTen() { return hoTen; }
    public String getCccdPassport() { return cccdPassport; }
    public String getSoDienThoai() { return soDienThoai; }
    public String getLoaiKhach() { return loaiKhach; }
    public LoaiKhachHang getPhanLoaiEnum() { return LoaiKhachHang.valueOf(loaiKhach); }

    public abstract double tinhTyLeGiam(int soDem, int soPhong);
    public abstract double tinhTyLeCocYeuCau();
    public abstract String moTaPhanHang();

    @Override
    public String toString() {
        return "[" + getMaKH() + "] " + hoTen + " - SĐT: " + soDienThoai + " | " + moTaPhanHang();
    }
}
