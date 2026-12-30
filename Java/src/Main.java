import DAO.DatPhongDAO;
import DAO.KhachHangDAO;
import DAO.SmartStayDatabase;
import baocao.HotelFolioFormatter;
import java.io.PrintStream;
import java.nio.charset.StandardCharsets;
import java.util.Arrays;
import java.util.List;
import java.util.Scanner;
import kiemthu.SmartStayUnitTests;
import mohinh.datphong.DatPhong;
import nghiepvu.BookingService;
import truyvan.SmartStayStreamQueries;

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

        if (argList.contains("--queries-only")) {
            System.out.println("========================================================================================");
            System.out.println("   SMARTSTAY MIS — BỘ 30 TRUY VẤN NGHIỆP VỤ & PHÂN TÍCH (JAVA STREAM API)              ");
            System.out.println("========================================================================================");
            SmartStayStreamQueries.chayTatCa30Cau(store);
            System.out.println();
            System.out.println("========================================================================================");
            System.out.println("Đã hoàn tất 30 câu truy vấn.");
            return;
        }

        if (argList.contains("--all") || System.console() == null) {
            svc.chayDemoKienTrucOOP();
            SmartStayUnitTests.inKetQuaRaConsole();
            System.out.println();
            System.out.println("==========================================================================================");
            System.out.println("   PHẦN C — KẾT QUẢ 30 CÂU TRUY VẤN JAVA STREAM API (Q01 -> Q30)                          ");
            System.out.println("==========================================================================================");
            SmartStayStreamQueries.chayTatCa30Cau(store);
            return;
        }

        try (Scanner sc = new Scanner(System.in, StandardCharsets.UTF_8)) {
            while (true) {
                System.out.println();
                System.out.println("==============================================================================");
                System.out.println("   HỆ THỐNG QUẢN LÝ ĐẶT PHÒNG KHÁCH SẠN SMARTSTAY MIS (BẢN JAVA)              ");
                System.out.println("==============================================================================");
                System.out.println("  [1] Chạy trọn bộ: Demo OOP + 24 Unit Tests + Tất cả 30 câu Stream API");
                System.out.println("  [2] Chỉ chạy Demo Kiến trúc OOP (2x TPH, DAO, Design Patterns)");
                System.out.println("  [3] Chạy toàn bộ 30 câu truy vấn Java Stream API (Q01 -> Q30)");
                System.out.println("  [4] Chọn chạy 1 câu truy vấn cụ thể (nhập từ 1 đến 30)");
                System.out.println("  [5] In Hóa đơn Quyết toán (Hotel Guest Folio) theo Mã hợp đồng");
                System.out.println("  [6] Chạy Bộ 24 Unit Tests Tự động");
                System.out.println("  [0] Thoát");
                System.out.print("Chọn chức năng: ");

                String chon = sc.hasNextLine() ? sc.nextLine().trim() : "0";
                if ("0".equals(chon)) break;

                switch (chon) {
                    case "1":
                        svc.chayDemoKienTrucOOP();
                        SmartStayUnitTests.inKetQuaRaConsole();
                        SmartStayStreamQueries.chayTatCa30Cau(store);
                        break;
                    case "2":
                        svc.chayDemoKienTrucOOP();
                        break;
                    case "3":
                        SmartStayStreamQueries.chayTatCa30Cau(store);
                        break;
                    case "4":
                        System.out.print("Nhập số thứ tự câu (1..30): ");
                        try {
                            int cau = Integer.parseInt(sc.nextLine().trim());
                            SmartStayStreamQueries.chayMotCau(store, cau);
                        } catch (NumberFormatException ex) {
                            System.out.println("Số câu không hợp lệ!");
                        }
                        break;
                    case "5":
                        System.out.print("Nhập Mã hợp đồng (VD: DP05, DP02): ");
                        String ma = sc.nextLine().trim().toUpperCase();
                        DatPhong dp = DatPhongDAO.timTheoMa(ma);
                        if (dp == null) System.out.println("Không tìm thấy hợp đồng " + ma);
                        else System.out.println(HotelFolioFormatter.taoBanInFolio(dp, KhachHangDAO.timTheoMa(dp.getMaKH()), store));
                        break;
                    case "6":
                        SmartStayUnitTests.inKetQuaRaConsole();
                        break;
                    default:
                        System.out.println("Lựa chọn không hợp lệ.");
                        break;
                }
            }
        }
    }
}
