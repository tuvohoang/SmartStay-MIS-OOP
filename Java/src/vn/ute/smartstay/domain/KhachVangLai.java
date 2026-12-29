package vn.ute.smartstay.domain;

public final class KhachVangLai extends KhachHang {
    public KhachVangLai(String maKH, String hoTen, String cccdPassport, String soDienThoai) {
        super(maKH, hoTen, cccdPassport, soDienThoai, "STANDARD");
    }

    @Override
    public double tinhTyLeGiam(int soDem, int soPhong) {
        return soDem >= 5 ? 3.0 : 0.0;
    }

    @Override
    public double tinhTyLeCocYeuCau() {
        return 30.0;
    }

    @Override
    public String moTaPhanHang() {
        return "Khách vãng lai (STANDARD)";
    }
}
