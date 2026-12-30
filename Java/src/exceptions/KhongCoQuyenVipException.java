package exceptions;

public final class KhongCoQuyenVipException extends SmartStayDomainException {
    private final String maKH;
    private final String maHangYeuCau;

    public KhongCoQuyenVipException(String maKH, String maHangYeuCau, String message) {
        super("BR-12", message);
        this.maKH = maKH;
        this.maHangYeuCau = maHangYeuCau;
    }

    public String getMaKH() { return maKH; }
    public String getMaHangYeuCau() { return maHangYeuCau; }
}
