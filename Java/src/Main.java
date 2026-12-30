import dao.DaoDemo;
import dao.DatPhongDAO;
import dao.KhachHangDAO;
import dao.SmartStayDatabase;
import java.io.PrintStream;
import java.nio.charset.StandardCharsets;
import java.util.Arrays;
import java.util.List;
import java.util.Scanner;
import model.datphong.DatPhong;
import query.TruyVan;
import reporting.HotelFolioFormatter;
import services.BookingService;
import testing.SmartStayUnitTests;

public final class Main {
    public static void main(String[] args) {
        System.setOut(new PrintStream(System.out, true, StandardCharsets.UTF_8));
        List<String> argList = args != null ? Arrays.asList(args) : List.of();

        SmartStayDatabase store = SmartStayDatabase.getDefault();
        BookingService svc = new BookingService(store);

        if (argList.contains("--run-tests")) {
            System.exit(SmartStayUnitTests.inKetQuaRaConsole());
            return;
        }

        if (argList.contains("--dao-demo")) {
            DaoDemo.chayDemo(store);
            return;
        }

        if (argList.contains("--queries-only")) {
            System.out.println("========================================================================================");
            System.out.println("   SMARTSTAY MIS — BỘ 30 TRUY VẤN NGHIỆP VỤ & PHÂN TÍCH (JAVA STREAM API)              ");
            System.out.println("========================================================================================");
            TruyVan.chayTatCa30Cau(store);
            System.out.println();
            System.out.println("========================================================================================");
            System.out.println("Đã hoàn tất 30 câu truy vấn.");
            return;
        }

        if (argList.contains("--all") || System.console() == null) {
            svc.chayDemoKienTrucOOP();
            DaoDemo.chayDemo(store);
            SmartStayUnitTests.inKetQuaRaConsole();
            System.out.println();
            System.out.println("==========================================================================================");
            System.out.println("   PHẦN C — KẾT QUẢ 30 CÂU TRUY VẤN JAVA STREAM API (Q01 -> Q30)                          ");
            System.out.println("==========================================================================================");
            TruyVan.chayTatCa30Cau(store);
            return;
        }

        // Menu trực tiếp kiểu SkyBooking: gõ thẳng 1..30 để đối chiếu song song với C# trên 2 cửa sổ!
        try (Scanner sc = new Scanner(System.in, StandardCharsets.UTF_8)) {
            while (true) {
                inMenuChinh();
                System.out.print("Chọn chức năng (1..30: Câu truy vấn | 31..34, 99, 0): ");

                String chon = sc.hasNextLine() ? sc.nextLine().trim() : "0";
                if ("0".equals(chon)) break;

                try {
                    int soCau = Integer.parseInt(chon);
                    if (soCau >= 1 && soCau <= 30) {
                        TruyVan.chayMotCau(store, soCau);
                        continue;
                    }
                } catch (NumberFormatException ignored) {}

                switch (chon) {
                    case "31":
                        DaoDemo.chayDemo(store);
                        break;
                    case "32":
                        svc.chayDemoKienTrucOOP();
                        break;
                    case "33":
                        SmartStayUnitTests.inKetQuaRaConsole();
                        break;
                    case "34":
                        System.out.print("Nhập Mã hợp đồng (VD: DP05, DP02): ");
                        String ma = sc.nextLine().trim().toUpperCase();
                        DatPhong dp = DatPhongDAO.timTheoMa(ma);
                        if (dp == null) System.out.println("Không tìm thấy hợp đồng " + ma);
                        else System.out.println(HotelFolioFormatter.taoBanInFolio(dp, KhachHangDAO.timTheoMa(dp.getMaKH()), store));
                        break;
                    case "99":
                        TruyVan.chayTatCa30Cau(store);
                        break;
                    default:
                        System.out.println("Lựa chọn không hợp lệ.");
                        break;
                }
            }
        }
    }

    private static void inMenuChinh() {
        System.out.println();
        System.out.println("=============== MENU TRUY VẤN SMARTSTAY MIS (JAVA STREAM API) ================");
        System.out.println("  [1..30] Gõ trực tiếp số câu (1 đến 30) để chạy nhanh từng câu truy vấn");
        System.out.println("  [31] Demo DAO (CRUD 5 bước: Insert/Read/Update/Stream/Delete)");
        System.out.println("  [32] Demo Kiến trúc OOP (2x TPH, DAO, Strategy & State Machine)");
        System.out.println("  [33] Chạy Bộ 24 Unit Tests Tự động (UT01 -> UT24)");
        System.out.println("  [34] In Hóa đơn Quyết toán (Hotel Guest Folio) theo Mã hợp đồng");
        System.out.println("  [99] Chạy toàn bộ 30 câu truy vấn (Q01 -> Q30)");
        System.out.println("  [0]  Thoát");
        System.out.println("==============================================================================");
    }
}
