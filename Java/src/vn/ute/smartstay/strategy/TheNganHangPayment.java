package vn.ute.smartstay.strategy;

import vn.ute.smartstay.common.Result;

public final class TheNganHangPayment extends PhuongThucThanhToan {
    private final String soTheChe;

    public TheNganHangPayment(String soTheChe) {
        this.soTheChe = soTheChe;
    }

    @Override
    public String getMaPhuongThuc() { return "THE_NGAN_HANG"; }

    @Override
    public String getTenHienThi() { return "Thẻ ngân hàng (" + soTheChe + ")"; }

    @Override
    protected Result<String> kiemTraHopLeRieng(long soTien) {
        return (soTheChe == null || soTheChe.trim().isEmpty())
                ? Result.fail("Thiếu thông tin thẻ thanh toán.")
                : Result.ok("POS-" + soTheChe);
    }
}
