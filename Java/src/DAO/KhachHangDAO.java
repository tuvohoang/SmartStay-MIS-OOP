package DAO;

import java.util.List;
import mohinh.khachhang.*;

public final class KhachHangDAO {
    private KhachHangDAO() {}

    public static List<KhachHang> layTatCa() {
        return SmartStayDatabase.getDefault().khachHangs.getAll();
    }

    public static List<KhachHang> layTatCa(SmartStayDatabase db) {
        return db.khachHangs.getAll();
    }

    public static KhachHang timTheoMa(String maKH) {
        return SmartStayDatabase.getDefault().khachHangs.getById(maKH);
    }

    public static List<KhachVangLai> layKhachVangLai(SmartStayDatabase db) {
        return db.khachHangs.getAll().stream()
                .filter(KhachVangLai.class::isInstance)
                .map(KhachVangLai.class::cast)
                .toList();
    }

    public static List<KhachThanhVien> layKhachThanhVien(SmartStayDatabase db) {
        return db.khachHangs.getAll().stream()
                .filter(KhachThanhVien.class::isInstance)
                .map(KhachThanhVien.class::cast)
                .toList();
    }

    public static List<KhachDoanhNghiep> layKhachDoanhNghiep(SmartStayDatabase db) {
        return db.khachHangs.getAll().stream()
                .filter(KhachDoanhNghiep.class::isInstance)
                .map(KhachDoanhNghiep.class::cast)
                .toList();
    }
}
