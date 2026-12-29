package vn.ute.smartstay.domain;

public final class KhachThanhVien extends KhachHang {
    private String hangThe; // SILVER | GOLD | PLATINUM

    public KhachThanhVien(String maKH, String hoTen, String cccdPassport, String soDienThoai, String hangThe) {
        super(maKH, hoTen, cccdPassport, soDienThoai, "MEMBER");
        this.hangThe = hangThe;
    }

    public String getHangThe() { return hangThe; }
    public void nangHangThe(String hangMoi) {
        if (hangMoi != null && !hangMoi.trim().isEmpty()) this.hangThe = hangMoi;
    }

    @Override
    public double tinhTyLeGiam(int soDem, int soPhong) {
        if ("PLATINUM".equalsIgnoreCase(hangThe)) return 15.0;
        if ("GOLD".equalsIgnoreCase(hangThe)) return 10.0;
        if ("SILVER".equalsIgnoreCase(hangThe)) return 5.0;
        return 0.0;
    }

    @Override
    public double tinhTyLeCocYeuCau() {
        return "PLATINUM".equalsIgnoreCase(hangThe) ? 0.0 : 15.0;
    }

    @Override
    public String moTaPhanHang() {
        return "Thành viên " + hangThe + " (MEMBER)";
    }
}
