package vn.ute.smartstay.domain;

public abstract class KhachHang extends Entity<String> {
    private String hoTen;
    private String cccdPassport;
    private String soDienThoai;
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

    public abstract double tinhTyLeGiam(int soDem, int soPhong);
    public abstract double tinhTyLeCocYeuCau();
    public abstract String moTaPhanHang();
}
