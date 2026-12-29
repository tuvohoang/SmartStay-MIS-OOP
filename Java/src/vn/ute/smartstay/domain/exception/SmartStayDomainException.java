package vn.ute.smartstay.domain.exception;

public class SmartStayDomainException extends RuntimeException {
    private final String maQuyTac;

    public SmartStayDomainException(String maQuyTac, String message) {
        super(message);
        this.maQuyTac = maQuyTac;
    }

    public String getMaQuyTac() { return maQuyTac; }
}
