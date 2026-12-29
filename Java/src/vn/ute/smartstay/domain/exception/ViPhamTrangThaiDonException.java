package vn.ute.smartstay.domain.exception;

public final class ViPhamTrangThaiDonException extends SmartStayDomainException {
    private final String maDP;
    private final String trangThaiHienTai;

    public ViPhamTrangThaiDonException(String maDP, String trangThaiHienTai, String message) {
        super("BR-06", message);
        this.maDP = maDP;
        this.trangThaiHienTai = trangThaiHienTai;
    }

    public String getMaDP() { return maDP; }
    public String getTrangThaiHienTai() { return trangThaiHienTai; }
}
