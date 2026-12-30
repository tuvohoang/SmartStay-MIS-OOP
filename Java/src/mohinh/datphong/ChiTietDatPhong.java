package mohinh.datphong;

import cotloi.Entity;
import cotloi.Result;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import mohinh.dichvu.SuDungDichVu;

public final class ChiTietDatPhong extends Entity<String> {
    private final String maDP;
    private final String soPhong;
    private final int soKhach;
    private final long donGiaDemChot;
    private LocalDateTime thoiDiemCheckIn;
    private LocalDateTime thoiDiemCheckOut;
    private Double diemDanhGia;
    private final List<SuDungDichVu> suDungDichVus = new ArrayList<>();

    public ChiTietDatPhong(String maCTDP, String maDP, String soPhong, int soKhach, long donGiaDemChot,
                           LocalDateTime thoiDiemCheckIn, LocalDateTime thoiDiemCheckOut, Double diemDanhGia) {
        super(maCTDP);
        this.maDP = maDP;
        this.soPhong = soPhong;
        this.soKhach = soKhach;
        this.donGiaDemChot = donGiaDemChot;
        this.thoiDiemCheckIn = thoiDiemCheckIn;
        this.thoiDiemCheckOut = thoiDiemCheckOut;
        this.diemDanhGia = diemDanhGia;
    }

    public String getMaCTDP() { return getId(); }
    public String getMaDP() { return maDP; }
    public String getSoPhong() { return soPhong; }
    public int getSoKhach() { return soKhach; }
    public long getDonGiaDemChot() { return donGiaDemChot; }
    public LocalDateTime getThoiDiemCheckIn() { return thoiDiemCheckIn; }
    public void setThoiDiemCheckIn(LocalDateTime thoiDiemCheckIn) { this.thoiDiemCheckIn = thoiDiemCheckIn; }
    public LocalDateTime getThoiDiemCheckOut() { return thoiDiemCheckOut; }
    public void setThoiDiemCheckOut(LocalDateTime thoiDiemCheckOut) { this.thoiDiemCheckOut = thoiDiemCheckOut; }
    public Double getDiemDanhGia() { return diemDanhGia; }

    public List<SuDungDichVu> getSuDungDichVus() {
        return Collections.unmodifiableList(suDungDichVus);
    }

    public void addSuDungDichVuInternal(SuDungDichVu sd) {
        suDungDichVus.add(sd);
    }

    public Result<Boolean> chamDiem(String trangThaiHopDong, double diem) {
        if (!"HOAN_TAT".equals(trangThaiHopDong))
            return Result.fail("Chỉ được phép đánh giá phòng sau khi hợp đồng đã HOAN_TAT.");
        if (diem < 1.0 || diem > 10.0)
            return Result.fail("Điểm đánh giá phải nằm trong khoảng 1.0 đến 10.0.");

        this.diemDanhGia = Math.round(diem * 10.0) / 10.0;
        return Result.ok(true);
    }
}
