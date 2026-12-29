package vn.ute.smartstay.domain.exception;

public final class ThanhToanKhongHopLeException extends SmartStayDomainException {
    private final long soTienGiaoDich;

    public ThanhToanKhongHopLeException(long soTien, String message) {
        super("BR-07", message);
        this.soTienGiaoDich = soTien;
    }

    public long getSoTienGiaoDich() { return soTienGiaoDich; }
}
