package mohinh.nhanvien;

public final class NvQuanLy extends NhanVien {
    public static final long LUONG_CO_BAN = 18_000_000L;
    public static final long PHU_CAP_QUAN_LY = 5_000_000L;

    public NvQuanLy(String maNV, String hoTen, boolean dangLamViec) {
        super(maNV, hoTen, "QUAN_LY", dangLamViec);
    }

    @Override
    public long tinhLuongThang() {
        return LUONG_CO_BAN + PHU_CAP_QUAN_LY;
    }

    @Override
    public String moTaChucDanh() {
        return "Quản lý Điều hành (QUAN_LY)";
    }

    @Override
    public boolean coQuyenPheDuyetDacBiet() {
        return true;
    }
}
