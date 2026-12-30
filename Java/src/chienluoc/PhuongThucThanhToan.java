package chienluoc;

import java.time.LocalDateTime;
import cotloi.Result;
import mohinh.datphong.PhieuThu;

public abstract class PhuongThucThanhToan {
    public abstract String getMaPhuongThuc();
    public abstract String getTenHienThi();
    protected abstract Result<String> kiemTraHopLeRieng(long soTien);

    public Result<PhieuThu> lapPhieuThu(String soPhieu, String maDP, String maNVThu,
                                        long soTien, String loaiPhieu, LocalDateTime ngayThu) {
        if (soTien <= 0) return Result.fail("Số tiền thanh toán phải lớn hơn 0.");
        Result<String> check = kiemTraHopLeRieng(soTien);
        if (!check.isSuccess()) return Result.fail(check.getError());

        return Result.ok(new PhieuThu(soPhieu, maDP, maNVThu, ngayThu, soTien, loaiPhieu, getMaPhuongThuc()));
    }
}

