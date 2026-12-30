package DAO;

import java.util.List;
import mohinh.nhanvien.*;

public final class NhanVienDAO {
    private NhanVienDAO() {}

    public static List<NhanVien> layTatCa() {
        return SmartStayDatabase.getDefault().nhanViens.getAll();
    }

    public static List<NhanVien> layTatCa(SmartStayDatabase db) {
        return db.nhanViens.getAll();
    }

    public static NhanVien timTheoMa(String maNV) {
        return SmartStayDatabase.getDefault().nhanViens.getById(maNV);
    }

    public static List<NvLeTan> layNhanVienLeTan(SmartStayDatabase db) {
        return db.nhanViens.getAll().stream()
                .filter(NvLeTan.class::isInstance)
                .map(NvLeTan.class::cast)
                .toList();
    }

    public static List<NvThuNgan> layNhanVienThuNgan(SmartStayDatabase db) {
        return db.nhanViens.getAll().stream()
                .filter(NvThuNgan.class::isInstance)
                .map(NvThuNgan.class::cast)
                .toList();
    }

    public static List<NvQuanLy> layNhanVienQuanLy(SmartStayDatabase db) {
        return db.nhanViens.getAll().stream()
                .filter(NvQuanLy.class::isInstance)
                .map(NvQuanLy.class::cast)
                .toList();
    }
}
