package DAO;

import java.util.List;
import mohinh.dichvu.*;

public final class DichVuDAO {
    private DichVuDAO() {}

    public static List<NhomDichVu> layTatCaNhomDichVu() {
        return SmartStayDatabase.getDefault().nhomDichVus.getAll();
    }

    public static List<DichVu> layTatCaDichVu() {
        return SmartStayDatabase.getDefault().dichVus.getAll();
    }

    public static List<SuDungDichVu> layTatCaSuDungDichVu() {
        return SmartStayDatabase.getDefault().suDungDichVus.getAll();
    }

    public static DichVu timTheoMa(String maDV) {
        return SmartStayDatabase.getDefault().dichVus.getById(maDV);
    }
}
