package DAO;

import java.util.List;
import mohinh.phong.*;

public final class PhongDAO {
    private PhongDAO() {}

    public static List<HangPhong> layTatCaHangPhong() {
        return SmartStayDatabase.getDefault().hangPhongs.getAll();
    }

    public static List<HangPhong> layTatCaHangPhong(SmartStayDatabase db) {
        return db.hangPhongs.getAll();
    }

    public static List<Phong> layTatCaPhong() {
        return SmartStayDatabase.getDefault().phongs.getAll();
    }

    public static List<Phong> layTatCaPhong(SmartStayDatabase db) {
        return db.phongs.getAll();
    }

    public static Phong timPhong(String soPhong) {
        return SmartStayDatabase.getDefault().phongs.getById(soPhong);
    }
}
