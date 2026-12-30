package exceptions;

public final class VuotGioiHanDoiLichException extends SmartStayDomainException {
    private final String maDP;
    private final int gioiHanToiDa;

    public VuotGioiHanDoiLichException(String maDP, int gioiHanToiDa) {
        super("BR-11", "Hợp đồng " + maDP + " đã vượt giới hạn đổi lịch tối đa (" + gioiHanToiDa + " lần).");
        this.maDP = maDP;
        this.gioiHanToiDa = gioiHanToiDa;
    }

    public String getMaDP() { return maDP; }
    public int getGioiHanToiDa() { return gioiHanToiDa; }
}
