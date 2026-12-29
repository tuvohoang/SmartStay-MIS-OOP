package vn.ute.smartstay.domain;

import java.util.Locale;

public final class KhachDoanhNghiep extends KhachHang {
    private final String maSoThueDN;
    private final double tyLeChietKhauHD;

    public KhachDoanhNghiep(String maKH, String hoTen, String cccdPassport, String soDienThoai,
                            String maSoThueDN, double tyLeChietKhauHD) {
        super(maKH, hoTen, cccdPassport, soDienThoai, "CORPORATE");
        this.maSoThueDN = maSoThueDN;
        this.tyLeChietKhauHD = tyLeChietKhauHD;
    }

    public String getMaSoThueDN() { return maSoThueDN; }
    public double getTyLeChietKhauHD() { return tyLeChietKhauHD; }

    @Override
    public double tinhTyLeGiam(int soDem, int soPhong) {
        double congDoan = soPhong >= 3 ? 2.0 : 0.0;
        return Math.min(50.0, tyLeChietKhauHD + congDoan);
    }

    @Override
    public double tinhTyLeCocYeuCau() {
        return 20.0;
    }

    @Override
    public String moTaPhanHang() {
        String pct = (tyLeChietKhauHD == (long) tyLeChietKhauHD)
                ? String.format(Locale.US, "%d", (long) tyLeChietKhauHD)
                : String.format(Locale.US, "%.2f", tyLeChietKhauHD);
        return "Doanh nghiệp MST:" + maSoThueDN + " (HĐ " + pct + "%)";
    }
}
