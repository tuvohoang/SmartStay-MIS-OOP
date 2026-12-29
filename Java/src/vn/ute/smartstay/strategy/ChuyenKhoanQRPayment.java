package vn.ute.smartstay.strategy;

import vn.ute.smartstay.common.Result;

public final class ChuyenKhoanQRPayment extends PhuongThucThanhToan {
    private final String maThamChieuNH;

    public ChuyenKhoanQRPayment(String maThamChieuNH) {
        this.maThamChieuNH = maThamChieuNH;
    }

    @Override
    public String getMaPhuongThuc() { return "QR_CHUYEN_KHOAN"; }

    @Override
    public String getTenHienThi() { return "Chuyển khoản VietQR (" + maThamChieuNH + ")"; }

    @Override
    protected Result<String> kiemTraHopLeRieng(long soTien) {
        return (maThamChieuNH == null || maThamChieuNH.trim().isEmpty())
                ? Result.fail("Chuyển khoản QR cần mã đối soát ngân hàng.")
                : Result.ok(maThamChieuNH);
    }
}
