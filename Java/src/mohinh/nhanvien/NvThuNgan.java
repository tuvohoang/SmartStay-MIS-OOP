package mohinh.nhanvien;

public final class NvThuNgan extends NhanVien {
    public static final long LUONG_CO_BAN = 10_500_000L;
    public static final long PHU_CAP_QUY = 1_500_000L;

    public NvThuNgan(String maNV, String hoTen, boolean dangLamViec) {
        super(maNV, hoTen, "THU_NGAN", dangLamViec);
    }

    @Override
    public long tinhLuongThang() {
        return LUONG_CO_BAN + PHU_CAP_QUY;
    }

    @Override
    public String moTaChucDanh() {
        return "Kế toán Thu ngân (THU_NGAN)";
    }
}
