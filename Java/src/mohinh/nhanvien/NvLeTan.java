package mohinh.nhanvien;

public final class NvLeTan extends NhanVien {
    public static final long LUONG_CO_BAN = 9_000_000L;
    public static final long THUONG_MOI_HOP_DONG = 150_000L;
    private final int soHopDongPhuTrach;

    public NvLeTan(String maNV, String hoTen, boolean dangLamViec) {
        this(maNV, hoTen, dangLamViec, 0);
    }

    public NvLeTan(String maNV, String hoTen, boolean dangLamViec, int soHopDongPhuTrach) {
        super(maNV, hoTen, "LE_TAN", dangLamViec);
        this.soHopDongPhuTrach = Math.max(0, soHopDongPhuTrach);
    }

    @Override
    public long tinhLuongThang() {
        return LUONG_CO_BAN + soHopDongPhuTrach * THUONG_MOI_HOP_DONG;
    }

    @Override
    public String moTaChucDanh() {
        return "Chuyên viên Lễ tân (LE_TAN)";
    }
}
