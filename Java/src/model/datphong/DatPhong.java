package model.datphong;

import strategies.IChinhSachGiaPhong;
import interfaces.BookingStatusListener;
import model.ChinhSachDatPhong;
import interfaces.CoTheDoiLich;
import model.Entity;
import interfaces.IBillable;
import interfaces.ICancellable;
import model.KhoangNgayLuuTru;
import model.Result;
import enums.TrangThaiDatPhong;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.time.temporal.ChronoUnit;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.Locale;
import model.dichvu.DichVu;
import model.dichvu.SuDungDichVu;
import model.khachhang.KhachHang;
import model.phong.HangPhong;
import model.phong.Phong;
import exceptions.PhongKhongKhaDungException;
import exceptions.SmartStayDomainException;
import exceptions.ViPhamTrangThaiDonException;
import exceptions.VuotGioiHanDoiLichException;
import exceptions.VuotSucChuaPhongException;

public final class DatPhong extends Entity<String> implements IBillable, ICancellable, CoTheDoiLich {
    private static final DateTimeFormatter DT_FMT = DateTimeFormatter.ofPattern("dd/MM/yyyy HH:mm");

    private final String maKH;
    private final String maNVTao;
    private final LocalDateTime ngayTao;
    private LocalDate ngayNhanDuKien;
    private LocalDate ngayTraDuKien;
    private long tienCocYeuCau;
    private double tyLeGiamGiaChot;
    private String trangThaiDP;
    private int soLanDaDoiLich;

    private final List<ChiTietDatPhong> chiTietPhongs = new ArrayList<>();
    private final List<PhieuThu> phieuThus = new ArrayList<>();
    private final List<BookingStatusListener> listeners = new ArrayList<>();

    public DatPhong(String maDP, String maKH, String maNVTao, LocalDateTime ngayTao,
                    LocalDate ngayNhanDuKien, LocalDate ngayTraDuKien,
                    long tienCocYeuCau, double tyLeGiamGiaChot, String trangThaiDP) {
        super(maDP);
        this.maKH = maKH;
        this.maNVTao = maNVTao;
        this.ngayTao = ngayTao;
        this.ngayNhanDuKien = ngayNhanDuKien;
        this.ngayTraDuKien = ngayTraDuKien;
        this.tienCocYeuCau = tienCocYeuCau;
        this.tyLeGiamGiaChot = tyLeGiamGiaChot;
        this.trangThaiDP = trangThaiDP;
    }

    public String getMaDP() { return getId(); }
    public String getMaKH() { return maKH; }
    public String getMaNVTao() { return maNVTao; }
    public LocalDateTime getNgayTao() { return ngayTao; }
    public LocalDate getNgayNhanDuKien() { return ngayNhanDuKien; }
    public LocalDate getNgayTraDuKien() { return ngayTraDuKien; }
    public long getTienCocYeuCau() { return tienCocYeuCau; }
    public double getTyLeGiamGiaChot() { return tyLeGiamGiaChot; }
    public String getTrangThaiDP() { return trangThaiDP; }
    public TrangThaiDatPhong getTrangThaiEnum() { return TrangThaiDatPhong.valueOf(trangThaiDP); }

    @Override
    public int getSoLanDaDoiLich() { return soLanDaDoiLich; }

    @Override
    public boolean coTheDoiLich() {
        return ("MOI_TAO".equals(trangThaiDP) || "DA_XAC_NHAN".equals(trangThaiDP))
                && soLanDaDoiLich < ChinhSachDatPhong.MAC_DINH.gioiHanSoLanDoiLich();
    }

    public void doiLichLuuTru(KhoangNgayLuuTru khoangMoi, KhachHang khachDaHinh) {
        if (!"MOI_TAO".equals(trangThaiDP) && !"DA_XAC_NHAN".equals(trangThaiDP)) {
            throw new ViPhamTrangThaiDonException(getMaDP(), trangThaiDP,
                    "Chỉ được đổi lịch khi hợp đồng chưa Check-in (hiện tại: " + trangThaiDP + ").");
        }
        int gioiHan = ChinhSachDatPhong.MAC_DINH.gioiHanSoLanDoiLich();
        if (soLanDaDoiLich >= gioiHan) {
            throw new VuotGioiHanDoiLichException(getMaDP(), gioiHan);
        }
        this.ngayNhanDuKien = khoangMoi.getTuNgay();
        this.ngayTraDuKien = khoangMoi.getDenNgay();
        this.soLanDaDoiLich++;
        if (khachDaHinh != null) {
            this.tyLeGiamGiaChot = khachDaHinh.tinhTyLeGiam(getSoDem(), chiTietPhongs.size());
            this.tienCocYeuCau = Math.round(tinhTienPhong() * khachDaHinh.tinhTyLeCocYeuCau() / 100.0);
        }
    }

    public List<ChiTietDatPhong> getChiTietPhongs() { return Collections.unmodifiableList(chiTietPhongs); }
    public List<PhieuThu> getPhieuThus() { return Collections.unmodifiableList(phieuThus); }

    public void addChiTietSeedInternal(ChiTietDatPhong ct) { chiTietPhongs.add(ct); }
    public void addPhieuThuSeedInternal(PhieuThu pt) { phieuThus.add(pt); }

    public void addTrangThaiListener(BookingStatusListener listener) {
        if (listener != null) listeners.add(listener);
    }

    public int getSoDem() {
        return (int) Math.max(1L, ChronoUnit.DAYS.between(ngayNhanDuKien, ngayTraDuKien));
    }

    public KhoangNgayLuuTru getKhoangLuuTru() {
        return new KhoangNgayLuuTru(ngayNhanDuKien, ngayTraDuKien);
    }

    public ChiTietDatPhong themPhongNgoaiLe(
            String maCTDP, Phong phong, HangPhong hangPhong, int soKhach,
            KhachHang khachDaHinh, IChinhSachGiaPhong pricingStrategy) {
        if (!"MOI_TAO".equals(trangThaiDP))
            throw new ViPhamTrangThaiDonException(getMaDP(), trangThaiDP, "Không thể thêm phòng khi đơn ở trạng thái " + trangThaiDP + ".");
        if (!phong.coTheDatPhong())
            throw new PhongKhongKhaDungException(phong.getSoPhong(), "Phòng " + phong.getSoPhong() + " đang bảo trì.");
        if (soKhach <= 0 || soKhach > hangPhong.getSucChuaToiDa())
            throw new VuotSucChuaPhongException(phong.getSoPhong(), soKhach, hangPhong.getSucChuaToiDa());

        Result<ChiTietDatPhong> res = themPhongDomain(maCTDP, phong, hangPhong, soKhach, khachDaHinh, pricingStrategy);
        if (!res.isSuccess()) throw new SmartStayDomainException("BR-03", res.getError());
        return res.getValue();
    }

    @Override
    public long tinhTienPhong() {
        long tong1Dem = chiTietPhongs.stream().mapToLong(ChiTietDatPhong::getDonGiaDemChot).sum();
        return tong1Dem * getSoDem();
    }

    @Override
    public long tinhTienDichVu() {
        return chiTietPhongs.stream()
                .flatMap(ct -> ct.getSuDungDichVus().stream())
                .mapToLong(SuDungDichVu::getThanhTien)
                .sum();
    }

    public long tinhTongTruocGiam() { return tinhTienPhong() + tinhTienDichVu(); }

    @Override
    public long tinhTienGiam() {
        return Math.round(tinhTongTruocGiam() * tyLeGiamGiaChot / 100.0);
    }

    @Override
    public long tinhTongPhaiThu() { return tinhTongTruocGiam() - tinhTienGiam(); }

    @Override
    public long tinhDaThu() {
        return phieuThus.stream().mapToLong(PhieuThu::getSoTien).sum();
    }

    @Override
    public long tinhConPhaiThu() { return tinhTongPhaiThu() - tinhDaThu(); }

    @Override
    public boolean coTheHuy() {
        return "MOI_TAO".equals(trangThaiDP) || "DA_XAC_NHAN".equals(trangThaiDP);
    }

    private void chuyenTrangThai(String moi, String ghiChu) {
        String cu = this.trangThaiDP;
        if (cu.equals(moi)) return;
        this.trangThaiDP = moi;
        for (BookingStatusListener l : listeners) {
            l.onStatusChanged(getMaDP(), cu, moi, ghiChu);
        }
    }

    public Result<ChiTietDatPhong> themPhongDomain(
            String maCTDP, Phong phong, HangPhong hangPhong, int soKhach,
            KhachHang khachDaHinh, IChinhSachGiaPhong pricingStrategy) {
        if (!"MOI_TAO".equals(trangThaiDP))
            return Result.fail("Không thể thêm phòng khi đơn đang ở trạng thái " + trangThaiDP + ".");
        if (!phong.coTheDatPhong())
            return Result.fail("Phòng " + phong.getSoPhong() + " đang bảo trì.");
        if (soKhach <= 0 || soKhach > hangPhong.getSucChuaToiDa())
            return Result.fail("Số khách (" + soKhach + ") vượt sức chứa tối đa (" + hangPhong.getSucChuaToiDa() + ") của hạng " + hangPhong.getTenHang() + ".");
        if (chiTietPhongs.stream().anyMatch(x -> x.getSoPhong().equals(phong.getSoPhong())))
            return Result.fail("Phòng " + phong.getSoPhong() + " đã có sẵn trong hợp đồng " + getMaDP() + ".");

        long giaChot = pricingStrategy.tinhDonGiaDem(hangPhong.getDonGiaDemNiemYet(), ngayNhanDuKien, ngayTraDuKien);
        ChiTietDatPhong ct = new ChiTietDatPhong(maCTDP, getMaDP(), phong.getSoPhong(), soKhach, giaChot, null, null, null);
        chiTietPhongs.add(ct);

        if (khachDaHinh != null) {
            this.tyLeGiamGiaChot = khachDaHinh.tinhTyLeGiam(getSoDem(), chiTietPhongs.size());
            this.tienCocYeuCau = Math.round(tinhTienPhong() * khachDaHinh.tinhTyLeCocYeuCau() / 100.0);
        }
        return Result.ok(ct);
    }

    public Result<PhieuThu> ghiNhanPhieuThuDomain(PhieuThu phieu) {
        if ("DA_HUY".equals(trangThaiDP) || "HOAN_TAT".equals(trangThaiDP))
            return Result.fail("Không thể thu thêm tiền cho đơn ở trạng thái " + trangThaiDP + ".");
        if (phieu.getSoTien() <= 0)
            return Result.fail("Số tiền phiếu thu phải lớn hơn 0.");
        if (phieu.getSoTien() > tinhConPhaiThu())
            return Result.fail("Số tiền thu vượt số còn phải thu.");

        phieuThus.add(phieu);
        if ("MOI_TAO".equals(trangThaiDP) && !chiTietPhongs.isEmpty() && tinhDaThu() >= tienCocYeuCau) {
            chuyenTrangThai("DA_XAC_NHAN", String.format(Locale.US,
                    "Đã thu đủ tiền cọc yêu cầu (%,d >= %,d)", tinhDaThu(), tienCocYeuCau));
        }
        return Result.ok(phieu);
    }

    public Result<Boolean> nhanPhongCheckInDomain(LocalDateTime thoiDiemCheckIn) {
        if (chiTietPhongs.isEmpty())
            return Result.fail("Hợp đồng chưa có phòng nào để Check-in.");
        if ("MOI_TAO".equals(trangThaiDP) && tienCocYeuCau == 0)
            chuyenTrangThai("DA_XAC_NHAN", "Khách VIP miễn đặt cọc");
        if (!"DA_XAC_NHAN".equals(trangThaiDP))
            return Result.fail("Chỉ được Check-in khi đơn ở trạng thái DA_XAC_NHAN (hiện tại: " + trangThaiDP + ").");

        for (ChiTietDatPhong ct : chiTietPhongs) ct.setThoiDiemCheckIn(thoiDiemCheckIn);
        chuyenTrangThai("DANG_LUU_TRU", "Khách nhận " + chiTietPhongs.size() + " phòng lúc " + thoiDiemCheckIn.format(DT_FMT));
        return Result.ok(true);
    }

    public Result<SuDungDichVu> ghiNhanDichVuDomain(String maSD, String soPhong, DichVu dv, int soLuong, LocalDateTime thoiDiem) {
        if (!"DANG_LUU_TRU".equals(trangThaiDP))
            return Result.fail("Chỉ được gọi dịch vụ khi đang lưu trú (hiện tại: " + trangThaiDP + ").");
        ChiTietDatPhong ct = chiTietPhongs.stream().filter(x -> x.getSoPhong().equals(soPhong)).findFirst().orElse(null);
        if (ct == null) return Result.fail("Phòng " + soPhong + " không thuộc hợp đồng " + getMaDP() + ".");
        if (soLuong <= 0) return Result.fail("Số lượng dịch vụ phải lớn hơn 0.");

        SuDungDichVu sd = new SuDungDichVu(maSD, ct.getMaCTDP(), dv.getMaDV(), thoiDiem, soLuong, dv.getDonGiaNiemYet());
        ct.addSuDungDichVuInternal(sd);
        return Result.ok(sd);
    }

    public Result<Boolean> quyetToanTraPhongDomain(LocalDateTime thoiDiemCheckOut) {
        if (!"DANG_LUU_TRU".equals(trangThaiDP))
            return Result.fail("Chỉ có thể trả phòng khi đơn đang DANG_LUU_TRU (hiện tại: " + trangThaiDP + ").");
        long conNo = tinhConPhaiThu();
        if (conNo > 0)
            return Result.fail(String.format(Locale.US, "Chưa thể hoàn tất trả phòng: khách còn nợ %,d VNĐ.", conNo));

        for (ChiTietDatPhong ct : chiTietPhongs) ct.setThoiDiemCheckOut(thoiDiemCheckOut);
        chuyenTrangThai("HOAN_TAT", "Trả phòng & quyết toán hoàn tất lúc " + thoiDiemCheckOut.format(DT_FMT));
        return Result.ok(true);
    }

    @Override
    public Result<Boolean> huyDatPhong(String lyDo) {
        if (!coTheHuy())
            return Result.fail("Không thể hủy hợp đồng khi đang ở trạng thái " + trangThaiDP + ".");
        chuyenTrangThai("DA_HUY", "Hủy đơn: " + lyDo);
        return Result.ok(true);
    }
}
