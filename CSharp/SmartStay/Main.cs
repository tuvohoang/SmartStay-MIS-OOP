using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SmartStay.BaoCao;
using SmartStay.ChienLuoc;
using SmartStay.CotLoi;
using SmartStay.DAO;
using SmartStay.KiemThu;
using SmartStay.NghiepVu;
using SmartStay.TruyVan;

namespace SmartStay
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            string connStr = Properties.Settings.Default.SmartStayDBConnectionString;

            if (args != null && args.Contains("--queries-only"))
            {
                Console.WriteLine("========================================================================================");
                Console.WriteLine("   SMARTSTAY MIS — BỘ 30 TRUY VẤN NGHIỆP VỤ & PHÂN TÍCH (C# LINQ to SQL)               ");
                Console.WriteLine("========================================================================================");
                using (var db = new SmartStayDataContext(connStr))
                {
                    SmartStayQueries.ChayTatCa30Cau(db);
                }
                Console.WriteLine();
                Console.WriteLine("========================================================================================");
                Console.WriteLine("Đã hoàn tất 30 câu truy vấn.");
                return;
            }

            if (args != null && args.Contains("--run-tests"))
            {
                Environment.ExitCode = SmartStayUnitTests.InKetQuaRaConsole(connStr);
                return;
            }

            if (Console.IsInputRedirected || (args != null && args.Contains("--all")))
            {
                using (var db = new SmartStayDataContext(connStr))
                {
                    var svc = new BookingService(db);
                    svc.ChayDemoKienTrucOOP();
                    SmartStayUnitTests.InKetQuaRaConsole(connStr);

                    Console.WriteLine();
                    Console.WriteLine(new string('=', 90));
                    Console.WriteLine("   PHẦN C — KẾT QUẢ 30 CÂU TRUY VẤN LINQ TO SQL TRÊN SQL SERVER (Q01 -> Q30)  ");
                    Console.WriteLine(new string('=', 90));
                    SmartStayQueries.ChayTatCa30Cau(db);
                }
                return;
            }

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("==================================================================================");
                Console.WriteLine("   HỆ THỐNG QUẢN LÝ KHÁCH SẠN SMARTSTAY MIS — BẢN C# CONSOLE CHÍNH               ");
                Console.WriteLine("==================================================================================");
                Console.WriteLine("  [1] Chạy trọn bộ: Demo OOP + 24 Unit Tests + Tất cả 30 câu truy vấn LINQ to SQL");
                Console.WriteLine("  [2] Chạy Demo Kiến trúc OOP (2x TPH, DAO, Value Object, Observers, Policies, Folio)");
                Console.WriteLine("  [3] Chạy toàn bộ 30 câu truy vấn LINQ to SQL (Q01 -> Q30)");
                Console.WriteLine("  [4] Chọn chạy 1 câu truy vấn cụ thể (1..30) & tùy chọn xuất CSV");
                Console.WriteLine("  [5] In & Xuất file Hóa đơn Quyết toán (Hotel Folio) theo Mã hợp đồng");
                Console.WriteLine("  [6] Tác nghiệp CRUD thật xuống SQL Server (Đặt phòng mới & Thu tiền cọc)");
                Console.WriteLine("  [7] Khôi phục 93 bản ghi dữ liệu mẫu gốc (Reset Database 1 chạm)");
                Console.WriteLine("  [8] Chạy Bộ 24 Unit Tests Tự động kiểm định toàn hệ thống");
                Console.WriteLine("  [0] Thoát chương trình");
                Console.Write("Chọn chức năng: ");

                string chon = (Console.ReadLine() ?? string.Empty).Trim();
                if (chon == "0") break;

                try
                {
                    using (var db = new SmartStayDataContext(connStr))
                    {
                        var svc = new BookingService(db);
                        switch (chon)
                        {
                            case "1":
                                svc.ChayDemoKienTrucOOP();
                                SmartStayUnitTests.InKetQuaRaConsole(connStr);
                                SmartStayQueries.ChayTatCa30Cau(db);
                                break;
                            case "2":
                                svc.ChayDemoKienTrucOOP();
                                break;
                            case "3":
                                SmartStayQueries.ChayTatCa30Cau(db);
                                break;
                            case "4":
                                Console.Write("Nhập số thứ tự câu (1..30): ");
                                if (int.TryParse(Console.ReadLine(), out int cau) && cau >= 1 && cau <= 30)
                                {
                                    SmartStayQueries.ChayMotCau(db, cau);
                                    Console.Write("Bạn có muốn xuất kết quả câu này ra file CSV không? (y/n): ");
                                    if (string.Equals((Console.ReadLine() ?? "").Trim(), "y", StringComparison.OrdinalIgnoreCase))
                                    {
                                        var dt = SmartStayQueryCatalog.ThucThiDataTable(db, cau, null, null, out _);
                                        string file = CsvReportExporter<object>.XuatDataTableRaCsv(dt, Path.Combine("Exports", $"Query_Q{cau:D2}.csv"));
                                        Console.WriteLine($"   [OK] Đã xuất CSV tại: {file}");
                                    }
                                }
                                else Console.WriteLine("Số câu không hợp lệ!");
                                break;
                            case "5":
                                Console.Write("Nhập Mã hợp đồng (VD: DP05, DP02, DP06): ");
                                string maDP = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
                                var dp = DatPhongDAO.TimTheoMa(db, maDP);
                                if (dp == null) Console.WriteLine($"Không tìm thấy hợp đồng {maDP}.");
                                else
                                {
                                    Console.WriteLine(HotelFolioFormatter.TaoBanInFolio(dp));
                                    string saved = HotelFolioFormatter.LuuFolioRaFile(dp, "Exports");
                                    Console.WriteLine($"   [OK] Đã lưu file hóa đơn tại: {saved}");
                                }
                                break;
                            case "6":
                                ThucHienTaoDonTrucTiepConsole(db, svc);
                                break;
                            case "7":
                                DatabaseResetService.KhoiPhucDuLieuMauGoc(connStr);
                                Console.WriteLine("   [OK] Đã khôi phục hoàn toàn 93 bản ghi dữ liệu mẫu gốc!");
                                break;
                            case "8":
                                SmartStayUnitTests.InKetQuaRaConsole(connStr);
                                break;
                            default:
                                Console.WriteLine("Lựa chọn không hợp lệ.");
                                break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"   [CẢNH BÁO / LỖI NGHIỆP VỤ] {ex.GetType().Name}: {ex.Message}");
                }
            }
        }

        private static void ThucHienTaoDonTrucTiepConsole(SmartStayDataContext db, BookingService svc)
        {
            Console.WriteLine("\n--- TẠO HỢP ĐỒNG ĐẶT PHÒNG MỚI LƯU TRỰC TIẾP XUỐNG SQL SERVER ---");
            foreach (var k in KhachHangDAO.LayTatCa(db))
                Console.WriteLine($"  {k.MaKH} - {k.HoTen} [{k.MoTaPhanHang()}]");

            Console.Write("Nhập Mã khách hàng (VD: KH03, KH04): ");
            string maKH = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();

            Console.Write("Ngày nhận (yyyy-MM-dd, VD 2026-11-10): ");
            DateTime nhan = DateTime.Parse((Console.ReadLine() ?? "").Trim());
            Console.Write("Ngày trả  (yyyy-MM-dd, VD 2026-11-12): ");
            DateTime tra = DateTime.Parse((Console.ReadLine() ?? "").Trim());

            var khoang = new KhoangNgayLuuTru(nhan, tra);
            var dsTrong = svc.LayDanhSachPhongTrong(khoang);
            Console.WriteLine($"Danh sách phòng trống trong {khoang}:");
            foreach (var p in dsTrong)
                Console.WriteLine($"  {p.SoPhong} ({p.HangPhong.TenHang}, tối đa {p.HangPhong.SucChuaToiDa} khách, giá {p.HangPhong.DonGiaDemNiemYet:#,##0}/đêm)");

            Console.Write("Nhập Số phòng muốn đặt (VD: P203): ");
            string soPhong = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
            Console.Write("Nhập Số khách ở phòng này: ");
            int soKhach = int.Parse((Console.ReadLine() ?? "2").Trim());

            var map = new Dictionary<string, int> { [soPhong] = soKhach };
            var dpMoi = svc.TaoDatPhongMoiLuuDB(maKH, "NV01", khoang, map, new GiaNgayThuongStrategy());
            Console.WriteLine($"   [THÀNH CÔNG] Đã lưu hợp đồng {dpMoi.MaDP} xuống SQL Server! Tổng phải thu: {dpMoi.TinhTongPhaiThu():#,##0} VNĐ, Cọc yêu cầu: {dpMoi.TienCocYeuCau:#,##0} VNĐ.");
        }
    }
}
