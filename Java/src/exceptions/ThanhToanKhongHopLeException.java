package exceptions;

public final class ThanhToanKhongHopLeException extends SmartStayDomainException {
    private final long soTienGiaoDich;

    public ThanhToanKhongHopLeException(long soTienGiaoDich, String message) {
        super("BR-07", message);
        this.soTienGiaoDich = soTienGiaoDich;
    }

    public long getSoTienGiaoDich() { return soTienGiaoDich; }
}
