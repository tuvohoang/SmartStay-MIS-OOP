package DAO;

import cotloi.Entity;
import cotloi.IRepository;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collections;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import mohinh.datphong.*;
import mohinh.dichvu.*;
import mohinh.khachhang.*;
import mohinh.nhanvien.*;
import mohinh.phong.*;

/**
 * Kho dữ liệu trung tâm 93 bản ghi chuẩn hóa 3NF cho tầng DAO phiên bản Java (đồng bộ 100% với SmartStay.sql).
 */
public final class SmartStayDatabase {

    private static SmartStayDatabase defaultInstance = createSeededStore();

    public static SmartStayDatabase getDefault() { return defaultInstance; }

    public static void resetDefault() { defaultInstance = createSeededStore(); }

    public static final class MapRepository<T extends Entity<String>> implements IRepository<T, String> {
        private final Map<String, T> map = new LinkedHashMap<>();

        @Override
        public void add(T entity) { map.put(entity.getId(), entity); }

        @Override
        public T getById(String id) { return map.get(id); }

        @Override
        public List<T> getAll() { return Collections.unmodifiableList(new ArrayList<>(map.values())); }
    }

    public final IRepository<HangPhong, String> hangPhongs = new MapRepository<>();
    public final IRepository<Phong, String> phongs = new MapRepository<>();
    public final IRepository<KhachHang, String> khachHangs = new MapRepository<>();
    public final IRepository<NhanVien, String> nhanViens = new MapRepository<>();
    public final IRepository<NhomDichVu, String> nhomDichVus = new MapRepository<>();
    public final IRepository<DichVu, String> dichVus = new MapRepository<>();
    public final IRepository<DatPhong, String> datPhongs = new MapRepository<>();
    public final IRepository<ChiTietDatPhong, String> chiTietDatPhongs = new MapRepository<>();
    public final IRepository<SuDungDichVu, String> suDungDichVus = new MapRepository<>();
    public final IRepository<PhieuThu, String> phieuThus = new MapRepository<>();

    public static SmartStayDatabase createSeededStore() {
        SmartStayDatabase s = new SmartStayDatabase();
        s.seedAll();
        return s;
    }

    private void seedAll() {
        // 1. HangPhong (4)
        hangPhongs.add(new HangPhong("STD", "Standard City View",     800000,  2));
        hangPhongs.add(new HangPhong("DLX", "Deluxe Ocean View",      1500000, 3));
        hangPhongs.add(new HangPhong("SUI", "Executive Suite",        2800000, 4));
        hangPhongs.add(new HangPhong("PEN", "Presidential Penthouse", 6000000, 6));

        // 2. Phong (10)
        phongs.add(new Phong("P101", 1, "STD", "SAN_SANG"));
        phongs.add(new Phong("P102", 1, "STD", "SAN_SANG"));
        phongs.add(new Phong("P103", 1, "STD", "BAO_TRI"));
        phongs.add(new Phong("P201", 2, "DLX", "SAN_SANG"));
        phongs.add(new Phong("P202", 2, "DLX", "SAN_SANG"));
        phongs.add(new Phong("P203", 3, "DLX", "SAN_SANG"));
        phongs.add(new Phong("P301", 3, "SUI", "SAN_SANG"));
        phongs.add(new Phong("P302", 3, "SUI", "SAN_SANG"));
        phongs.add(new Phong("P401", 4, "PEN", "SAN_SANG"));
        phongs.add(new Phong("P402", 4, "PEN", "BAO_TRI"));

        // 3. KhachHang (8 — Đa hình 3 lớp con TPH)
        khachHangs.add(new KhachVangLai("KH01", "Nguyễn Minh Quân", "079099001101", "0901112233"));
        khachHangs.add(new KhachThanhVien("KH02", "Trần Thảo Vy", "079098002202", "0902223344", "GOLD"));
        khachHangs.add(new KhachThanhVien("KH03", "Lê Hoàng Bách", "079095003303", "0903334455", "PLATINUM"));
        khachHangs.add(new KhachDoanhNghiep("KH04", "Công ty TNHH Giải Pháp Số Sao Việt", "0315889900", "02838889999", "0315889900", 12.00));
        khachHangs.add(new KhachThanhVien("KH05", "Phạm Quốc Tuấn", "079097005505", "0905556677", "SILVER"));
        khachHangs.add(new KhachDoanhNghiep("KH06", "Công ty CP Thương Mại Á Châu", "0316778899", "02837778888", "0316778899", 10.00));
        khachHangs.add(new KhachVangLai("KH07", "Võ Ngọc Hân", "079101007707", "0907778899"));
        khachHangs.add(new KhachThanhVien("KH08", "Đặng Gia Bảo", "079100008808", "0908889900", "SILVER"));

        // 4. NhanVien (4 — Đa hình 3 lớp con TPH: NvLeTan, NvThuNgan, NvQuanLy)
        nhanViens.add(new NvLeTan("NV01", "Đỗ Thu Trang",   true, 7));
        nhanViens.add(new NvThuNgan("NV02", "Ngô Quang Huy", true));
        nhanViens.add(new NvQuanLy("NV03", "Trịnh Mai Anh", true));
        nhanViens.add(new NvLeTan("NV04", "Bùi Minh Khôi",  true, 0));

        // 5. NhomDichVu (4)
        nhomDichVus.add(new NhomDichVu("FNB",  "Ẩm thực & Nhà hàng"));
        nhomDichVus.add(new NhomDichVu("SPA",  "Spa & Trị liệu"));
        nhomDichVus.add(new NhomDichVu("LAU",  "Giặt ủi cao cấp"));
        nhomDichVus.add(new NhomDichVu("MICE", "Hội nghị & Phòng họp"));

        // 6. DichVu (9)
        dichVus.add(new DichVu("DV01", "Buffet Sáng Quốc tế",         "Suất",  250000,  "FNB"));
        dichVus.add(new DichVu("DV02", "Set Hải sản Tối Thượng hạng", "Set",   600000,  "FNB"));
        dichVus.add(new DichVu("DV03", "Minibar Combo Đồ uống",       "Combo", 150000,  "FNB"));
        dichVus.add(new DichVu("DV04", "Massage Đá nóng 90 phút",     "Lượt",  500000,  "SPA"));
        dichVus.add(new DichVu("DV05", "Xông hơi Thảo dược",          "Lượt",  250000,  "SPA"));
        dichVus.add(new DichVu("DV06", "Giặt hấp Vest/Đầm dạ hội",    "Bộ",    200000,  "LAU"));
        dichVus.add(new DichVu("DV07", "Giặt sấy nhanh lấy ngay",     "Kg",    100000,  "LAU"));
        dichVus.add(new DichVu("DV08", "Trị liệu Chăm sóc Da mặt",    "Lượt",  450000,  "SPA"));
        dichVus.add(new DichVu("DV09", "Thuê Phòng họp VIP nửa ngày", "Buổi",  3000000, "MICE"));

        // 7. DatPhong (12)
        datPhongs.add(new DatPhong("DP01", "KH03", "NV01", dt(2026,8,5,9,0),   d(2026,8,10),  d(2026,8,12),  0,       15.00, "HOAN_TAT"));
        datPhongs.add(new DatPhong("DP02", "KH03", "NV03", dt(2026,9,1,10,30), d(2026,9,5),   d(2026,9,7),   0,       15.00, "HOAN_TAT"));
        datPhongs.add(new DatPhong("DP03", "KH01", "NV01", dt(2026,9,14,15,0), d(2026,9,18),  d(2026,9,20),  900000,  0.00,  "HOAN_TAT"));
        datPhongs.add(new DatPhong("DP04", "KH02", "NV01", dt(2026,9,25,11,0), d(2026,10,1),  d(2026,10,4),  600000,  10.00, "HOAN_TAT"));
        datPhongs.add(new DatPhong("DP05", "KH04", "NV03", dt(2026,10,1,8,30), d(2026,10,5),  d(2026,10,8),  3000000, 14.00, "HOAN_TAT"));
        datPhongs.add(new DatPhong("DP06", "KH05", "NV01", dt(2026,10,7,14,0), d(2026,10,8),  d(2026,10,10), 500000,  5.00,  "DANG_LUU_TRU"));
        datPhongs.add(new DatPhong("DP07", "KH06", "NV02", dt(2026,10,8,10,0), d(2026,10,9),  d(2026,10,12), 2000000, 10.00, "DANG_LUU_TRU"));
        datPhongs.add(new DatPhong("DP08", "KH02", "NV01", dt(2026,10,9,16,0), d(2026,10,15), d(2026,10,18), 1500000, 10.00, "DA_XAC_NHAN"));
        datPhongs.add(new DatPhong("DP09", "KH01", "NV01", dt(2026,10,11,9,15),d(2026,10,15), d(2026,10,20), 1200000, 3.00,  "MOI_TAO"));
        datPhongs.add(new DatPhong("DP10", "KH05", "NV02", dt(2026,10,4,13,20),d(2026,10,11), d(2026,10,14), 700000,  5.00,  "DA_HUY"));
        datPhongs.add(new DatPhong("DP11", "KH04", "NV03", dt(2026,10,24,10,45),d(2026,10,31),d(2026,11,2),  2500000, 12.00, "DA_XAC_NHAN"));
        datPhongs.add(new DatPhong("DP12", "KH03", "NV01", dt(2027,1,2,9,30),  d(2027,1,10),  d(2027,1,12),  0,       15.00, "DA_XAC_NHAN"));

        // 8. ChiTietDatPhong (17)
        seedCT(new ChiTietDatPhong("CT01", "DP01", "P101", 2, 800000,  dt(2026,8,10,14,0),  dt(2026,8,12,11,30), 9.0));
        seedCT(new ChiTietDatPhong("CT02", "DP01", "P201", 2, 1500000, dt(2026,8,10,14,5),  dt(2026,8,12,11,30), 9.5));
        seedCT(new ChiTietDatPhong("CT03", "DP02", "P301", 2, 2800000, dt(2026,9,5,14,0),   dt(2026,9,7,11,45),  9.2));
        seedCT(new ChiTietDatPhong("CT04", "DP02", "P401", 4, 6000000, dt(2026,9,5,14,0),   dt(2026,9,7,13,30),  null));
        seedCT(new ChiTietDatPhong("CT05", "DP03", "P202", 3, 1800000, dt(2026,9,18,14,0),  dt(2026,9,20,11,0),  9.5));
        seedCT(new ChiTietDatPhong("CT06", "DP04", "P203", 2, 1500000, dt(2026,10,1,14,0),  dt(2026,10,4,14,15), 8.5));
        seedCT(new ChiTietDatPhong("CT07", "DP05", "P101", 2, 800000,  dt(2026,10,5,13,45), dt(2026,10,8,11,20), 8.6));
        seedCT(new ChiTietDatPhong("CT08", "DP05", "P201", 2, 1500000, dt(2026,10,5,13,50), dt(2026,10,8,11,20), 9.5));
        seedCT(new ChiTietDatPhong("CT09", "DP05", "P301", 3, 3200000, dt(2026,10,5,13,55), dt(2026,10,8,11,30), 9.4));
        seedCT(new ChiTietDatPhong("CT10", "DP06", "P101", 1, 800000,  dt(2026,10,8,14,10), null, null));
        seedCT(new ChiTietDatPhong("CT11", "DP07", "P201", 2, 1500000, dt(2026,10,9,14,0),  null, null));
        seedCT(new ChiTietDatPhong("CT12", "DP07", "P202", 2, 1500000, dt(2026,10,9,14,0),  null, null));
        seedCT(new ChiTietDatPhong("CT13", "DP08", "P301", 4, 2800000, null, null, null));
        seedCT(new ChiTietDatPhong("CT14", "DP09", "P101", 2, 800000,  null, null, null));
        seedCT(new ChiTietDatPhong("CT15", "DP10", "P102", 2, 800000,  null, null, null));
        seedCT(new ChiTietDatPhong("CT16", "DP11", "P401", 4, 6500000, null, null, null));
        seedCT(new ChiTietDatPhong("CT17", "DP12", "P203", 2, 1650000, null, null, null));

        // 9. SuDungDichVu (10)
        seedSD(new SuDungDichVu("SD01", "CT01", "DV01", dt(2026,8,11,7,30),  4, 250000));
        seedSD(new SuDungDichVu("SD02", "CT02", "DV04", dt(2026,8,11,16,0),  2, 500000));
        seedSD(new SuDungDichVu("SD03", "CT05", "DV05", dt(2026,9,19,17,0),  4, 250000));
        seedSD(new SuDungDichVu("SD04", "CT06", "DV06", dt(2026,10,2,9,0),   2, 200000));
        seedSD(new SuDungDichVu("SD05", "CT09", "DV02", dt(2026,10,6,19,30), 3, 600000));
        seedSD(new SuDungDichVu("SD06", "CT07", "DV01", dt(2026,10,6,7,15),  6, 200000));
        seedSD(new SuDungDichVu("SD07", "CT08", "DV04", dt(2026,10,7,15,0),  1, 500000));
        seedSD(new SuDungDichVu("SD08", "CT09", "DV07", dt(2026,10,7,15,0),  4, 100000));
        seedSD(new SuDungDichVu("SD09", "CT10", "DV03", dt(2026,10,9,21,0),  4, 150000));
        seedSD(new SuDungDichVu("SD10", "CT10", "DV05", dt(2026,10,9,18,0),  2, 250000));

        // 10. PhieuThu (15)
        seedPT(new PhieuThu("PT01", "DP01", "NV02", dt(2026,8,12,11,25), 5610000, "QUYET_TOAN",     "THE_NGAN_HANG"));
        seedPT(new PhieuThu("PT02", "DP02", "NV02", dt(2026,9,5,14,10),  5000000, "THANH_TOAN_DOT", "QR_CHUYEN_KHOAN"));
        seedPT(new PhieuThu("PT03", "DP02", "NV03", dt(2026,9,7,13,25),  9960000, "QUYET_TOAN",     "THE_NGAN_HANG"));
        seedPT(new PhieuThu("PT04", "DP03", "NV01", dt(2026,9,15,10,0),  900000,  "DAT_COC",        "QR_CHUYEN_KHOAN"));
        seedPT(new PhieuThu("PT05", "DP03", "NV02", dt(2026,9,20,10,55), 3700000, "QUYET_TOAN",     "TIEN_MAT"));
        seedPT(new PhieuThu("PT06", "DP04", "NV02", dt(2026,10,4,14,10), 4410000, "QUYET_TOAN",     "QR_CHUYEN_KHOAN"));
        seedPT(new PhieuThu("PT07", "DP05", "NV02", dt(2026,10,6,20,0),  5000000, "THANH_TOAN_DOT", "THE_NGAN_HANG"));
        seedPT(new PhieuThu("PT08", "DP05", "NV03", dt(2026,10,8,11,25), 9544000, "QUYET_TOAN",     "QR_CHUYEN_KHOAN"));
        seedPT(new PhieuThu("PT09", "DP05", "NV01", dt(2026,10,2,9,0),   3000000, "DAT_COC",        "QR_CHUYEN_KHOAN"));
        seedPT(new PhieuThu("PT10", "DP06", "NV02", dt(2026,10,7,16,0),  500000,  "DAT_COC",        "TIEN_MAT"));
        seedPT(new PhieuThu("PT11", "DP07", "NV02", dt(2026,10,8,15,0),  2000000, "DAT_COC",        "QR_CHUYEN_KHOAN"));
        seedPT(new PhieuThu("PT12", "DP08", "NV02", dt(2026,10,10,9,30), 1000000, "DAT_COC",        "QR_CHUYEN_KHOAN"));
        seedPT(new PhieuThu("PT13", "DP10", "NV02", dt(2026,10,5,11,0),  500000,  "DAT_COC",        "TIEN_MAT"));
        seedPT(new PhieuThu("PT14", "DP11", "NV02", dt(2026,10,25,16,30),2500000, "DAT_COC",        "THE_NGAN_HANG"));
        seedPT(new PhieuThu("PT15", "DP12", "NV03", dt(2027,1,3,10,15),  1000000, "THANH_TOAN_DOT", "QR_CHUYEN_KHOAN"));
    }

    private void seedCT(ChiTietDatPhong ct) {
        chiTietDatPhongs.add(ct);
        datPhongs.getById(ct.getMaDP()).addChiTietSeedInternal(ct);
    }

    private void seedSD(SuDungDichVu sd) {
        suDungDichVus.add(sd);
        chiTietDatPhongs.getById(sd.getMaCTDP()).addSuDungDichVuInternal(sd);
    }

    private void seedPT(PhieuThu pt) {
        phieuThus.add(pt);
        datPhongs.getById(pt.getMaDP()).addPhieuThuSeedInternal(pt);
    }

    private static LocalDate d(int y, int m, int day) { return LocalDate.of(y, m, day); }
    private static LocalDateTime dt(int y, int m, int day, int h, int min) { return LocalDateTime.of(y, m, day, h, min); }
}
