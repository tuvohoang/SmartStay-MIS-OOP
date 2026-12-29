package vn.ute.smartstay.strategy;

import vn.ute.smartstay.common.Result;

public final class TienMatPayment extends PhuongThucThanhToan {
    @Override
    public String getMaPhuongThuc() { return "TIEN_MAT"; }

    @Override
    public String getTenHienThi() { return "Tiền mặt tại quầy"; }

    @Override
    protected Result<String> kiemTraHopLeRieng(long soTien) {
        return soTien > 20_000_000L
                ? Result.fail("Giao dịch tiền mặt tại quầy không vượt quá 20,000,000 VNĐ/lần.")
                : Result.ok("CASH-OK");
    }
}
