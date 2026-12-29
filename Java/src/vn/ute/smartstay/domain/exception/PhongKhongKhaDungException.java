package vn.ute.smartstay.domain.exception;

public final class PhongKhongKhaDungException extends SmartStayDomainException {
    private final String soPhong;

    public PhongKhongKhaDungException(String soPhong, String message) {
        super("BR-02", message);
        this.soPhong = soPhong;
    }

    public String getSoPhong() { return soPhong; }
}
