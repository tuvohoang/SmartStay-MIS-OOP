package model.phong;

import model.Entity;
import interfaces.KiemSoatQuyenTruyCap;
import model.khachhang.KhachDoanhNghiep;
import model.khachhang.KhachHang;
import model.khachhang.KhachThanhVien;
import exceptions.KhongCoQuyenVipException;

public final class HangPhong extends Entity<String> implements KiemSoatQuyenTruyCap {
    private final String tenHang;
    private final long donGiaDemNiemYet;
    private final int sucChuaToiDa;

    public HangPhong(String maHang, String tenHang, long donGiaDemNiemYet, int sucChuaToiDa) {
        super(maHang);
        this.tenHang = tenHang;
        this.donGiaDemNiemYet = donGiaDemNiemYet;
        this.sucChuaToiDa = sucChuaToiDa;
    }

    public String getMaHang() { return getId(); }
    public String getTenHang() { return tenHang; }
    public long getDonGiaDemNiemYet() { return donGiaDemNiemYet; }
    public int getSucChuaToiDa() { return sucChuaToiDa; }

    public boolean laHangPenthouseVip() {
        return "PEN".equalsIgnoreCase(getMaHang());
    }

    @Override
    public boolean coQuyenTruyCap(KhachHang khach) {
        if (khach == null) return false;
        if (!laHangPenthouseVip()) return true;
        if (khach instanceof KhachDoanhNghiep) return true;
        if (khach instanceof KhachThanhVien tv && tv.laHangVipCaoCap()) return true;
        return false;
    }

    public void xacThucDacQuyenVipLounge(KhachHang khach) {
        if (!coQuyenTruyCap(khach)) {
            throw new KhongCoQuyenVipException(
                    khach != null ? khach.getMaKH() : "UNKNOWN",
                    getMaHang(),
                    "Khách hàng chưa đạt hạng GOLD/PLATINUM hoặc Doanh nghiệp để kích hoạt đặc quyền VIP Lounge của hạng " + tenHang + ".");
        }
    }

    public TieuChuanHangPhong layTieuChuan() {
        return new TieuChuanHangPhong(getMaHang(), tenHang, sucChuaToiDa, donGiaDemNiemYet, laHangPenthouseVip());
    }

    public static final class TieuChuanHangPhong {
        private final String maHang;
        private final String tenHang;
        private final int sucChuaToiDa;
        private final long donGiaNiemYet;
        private final boolean coDacQuyenVipLounge;

        public TieuChuanHangPhong(String maHang, String tenHang, int sucChuaToiDa, long donGiaNiemYet, boolean coDacQuyenVipLounge) {
            this.maHang = maHang;
            this.tenHang = tenHang;
            this.sucChuaToiDa = sucChuaToiDa;
            this.donGiaNiemYet = donGiaNiemYet;
            this.coDacQuyenVipLounge = coDacQuyenVipLounge;
        }

        public String getMaHang() { return maHang; }
        public String getTenHang() { return tenHang; }
        public int getSucChuaToiDa() { return sucChuaToiDa; }
        public long getDonGiaNiemYet() { return donGiaNiemYet; }
        public boolean isCoDacQuyenVipLounge() { return coDacQuyenVipLounge; }
    }
}
