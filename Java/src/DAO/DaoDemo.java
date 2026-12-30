package dao;

import java.util.List;
import java.util.Locale;
import java.util.stream.Collectors;
import model.phong.HangPhong;
import model.phong.Phong;

/**
 * Lớp Demo CRUD 5 bước trên tầng DAO phiên bản Java (Create -> Read All -> Read By ID -> Update -> Stream -> Delete)
 * đồng bộ 1-1 với DaoDemo.cs để trình diễn song song hai màn hình.
 */
public final class DaoDemo {
    private DaoDemo() {}

    public static void chayDemo(SmartStayDatabase db) {
        System.out.println();
        System.out.println("==================================================================================");
        System.out.println("   DEMO TẦNG DAO (CRUD 5 BƯỚC — PHIÊN BẢN JAVA ĐỐI CHIẾU)                        ");
        System.out.println("==================================================================================");

        final String maTest = "P999";

        // 1. CREATE (INSERT)
        System.out.println("\n[1] CREATE (Insert) — Thêm mới phòng thử nghiệm P999 (Tầng 4, Hạng PEN, SAN_SANG):");
        Phong phongMoi = new Phong(maTest, 4, "PEN", "SAN_SANG");
        db.phongs.add(phongMoi);
        System.out.println("   -> Đã INSERT thành công vào kho dữ liệu PhongDAO.");

        // 2. READ ALL
        List<Phong> dsAll = PhongDAO.layTatCaPhong(db);
        System.out.println("\n[2] READ ALL (PhongDAO.layTatCaPhong) — Tổng số phòng hiện có: " + dsAll.size());
        System.out.println("   -> Danh sách: " + dsAll.stream()
                .map(p -> p.getSoPhong() + "(" + p.getTrangThaiPhong() + ")")
                .collect(Collectors.joining(", ")));

        // 3. READ BY ID
        Phong timThay = db.phongs.getById(maTest);
        HangPhong hp = db.hangPhongs.getById(timThay.getMaHang());
        System.out.println("\n[3] READ BY ID (PhongDAO.timPhong('" + maTest + "')):");
        System.out.printf(Locale.US, "   -> Phòng %s (Tầng %d) - %s | Hạng: %s (%,d VNĐ/đêm)%n",
                timThay.getSoPhong(), timThay.getTang(), timThay.getTrangThaiPhong(),
                hp.getTenHang(), hp.getDonGiaDemNiemYet());

        // 4. UPDATE
        System.out.println("\n[4] UPDATE — Đưa phòng " + maTest + " vào trạng thái BAO_TRI qua CoTheDatPhong:");
        timThay.duaVaoBaoTri();
        Phong sauUpdate = db.phongs.getById(maTest);
        System.out.println("   -> Trạng thái sau UPDATE: " + sauUpdate.getSoPhong() + " = "
                + sauUpdate.getTrangThaiPhong() + " (coTheDatPhong=" + sauUpdate.coTheDatPhong() + ")");

        // 5. KẾT HỢP JAVA STREAM API TRÊN KẾT QUẢ TRẢ VỀ TỪ DAO
        List<String> dsBaoTri = PhongDAO.layTatCaPhong(db).stream()
                .filter(p -> !p.coTheDatPhong())
                .map(Phong::getSoPhong)
                .toList();
        System.out.println("\n[5] TRUY VẤN JAVA STREAM TRÊN DANH SÁCH DAO — Các phòng đang BAO_TRI ("
                + dsBaoTri.size() + " phòng): " + String.join(", ", dsBaoTri));

        // 6. DELETE (Khôi phục nguyên trạng 93 bản ghi gốc)
        System.out.println("\n[6] DELETE — Xóa phòng thử nghiệm " + maTest + " để bảo toàn nguyên trạng 93 bản ghi gốc:");
        SmartStayDatabase.resetDefault();
        System.out.println("   -> Đã DELETE thành công! Tổng số phòng còn lại: "
                + PhongDAO.layTatCaPhong().size() + " (Khôi phục nguyên bản).");
    }
}
