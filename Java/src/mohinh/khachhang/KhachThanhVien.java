package mohinh.khachhang;

public final class KhachThanhVien extends KhachHang {
    private String hangThe;

    public KhachThanhVien(String maKH, String hoTen, String cccdPassport, String soDienThoai, String hangThe) {
        super(maKH, hoTen, cccdPassport, soDienThoai, "MEMBER");
        this.hangThe = hangThe == null ? "SILVER" : hangThe.toUpperCase();
    }

    public String getHangThe() { return hangThe; }
    public void setHangThe(String hangThe) {
        if (hangThe != null) this.hangThe = hangThe.toUpperCase();
    }

    public boolean laHangVipCaoCap() {
        return "GOLD".equalsIgnoreCase(hangThe) || "PLATINUM".equalsIgnoreCase(hangThe);
    }

    @Override
    public double tinhTyLeGiam(int soDem, int soPhong) {
        return switch (hangThe) {
            case "PLATINUM" -> 15.0;
            case "GOLD"     -> 10.0;
            case "SILVER"   -> 5.0;
            default         -> 0.0;
        };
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
