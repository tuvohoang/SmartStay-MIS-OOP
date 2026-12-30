package DAO;

import java.util.List;
import mohinh.datphong.*;

public final class DatPhongDAO {
    private DatPhongDAO() {}

    public static List<DatPhong> layTatCa() {
        return SmartStayDatabase.getDefault().datPhongs.getAll();
    }

    public static List<DatPhong> layTatCa(SmartStayDatabase db) {
        return db.datPhongs.getAll();
    }

    public static List<ChiTietDatPhong> layTatCaChiTiet() {
        return SmartStayDatabase.getDefault().chiTietDatPhongs.getAll();
    }

    public static DatPhong timTheoMa(String maDP) {
        return SmartStayDatabase.getDefault().datPhongs.getById(maDP);
    }
}
