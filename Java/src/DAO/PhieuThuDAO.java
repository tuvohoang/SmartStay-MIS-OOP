package DAO;

import java.util.List;
import mohinh.datphong.PhieuThu;

public final class PhieuThuDAO {
    private PhieuThuDAO() {}

    public static List<PhieuThu> layTatCa() {
        return SmartStayDatabase.getDefault().phieuThus.getAll();
    }

    public static List<PhieuThu> layTatCa(SmartStayDatabase db) {
        return db.phieuThus.getAll();
    }
}
