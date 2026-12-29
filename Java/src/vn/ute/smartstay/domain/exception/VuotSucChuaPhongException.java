package vn.ute.smartstay.domain.exception;

public final class VuotSucChuaPhongException extends SmartStayDomainException {
    private final String soPhong;
    private final int soKhachYeuCau;
    private final int sucChuaToiDa;

    public VuotSucChuaPhongException(String soPhong, int soKhachYeuCau, int sucChuaToiDa) {
        super("BR-03", "Phòng " + soPhong + " chỉ chứa tối đa " + sucChuaToiDa + " khách (yêu cầu: " + soKhachYeuCau + ").");
        this.soPhong = soPhong;
        this.soKhachYeuCau = soKhachYeuCau;
        this.sucChuaToiDa = sucChuaToiDa;
    }

    public String getSoPhong() { return soPhong; }
    public int getSoKhachYeuCau() { return soKhachYeuCau; }
    public int getSucChuaToiDa() { return sucChuaToiDa; }
}
