using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SmartStay.DAO;
using SmartStay.Models;
using SmartStay.Query;
using SmartStay.Reporting;
using SmartStay.Services;
using SmartStay.Strategies;
using SmartStay.Testing;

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
                    TruyVan.ChayTatCa30Cau(db);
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

            if (args != null && args.Contains("--dao-demo"))
            {
                DaoDemo.ChayDemo(connStr);
                return;
            }

            if (Console.IsInputRedirected || (args != null && args.Contains("--all")))
            {
                using (var db = new SmartStayDataContext(connStr))
                {
                    var svc = new BookingService(db);
                    svc.ChayDemoKienTrucOOP();
                    DaoDemo.ChayDemo(connStr);
                    SmartStayUnitTests.InKetQuaRaConsole(connStr);

                    Console.WriteLine();
                    Console.WriteLine(new string('=', 90));
                    Console.WriteLine("   PHẦN C — KẾT QUẢ 30 CÂU TRUY VẤN LINQ TO SQL TRÊN SQL SERVER (Q01 -> Q30)  ");
                    Console.WriteLine(new string('=', 90));
                    TruyVan.ChayTatCa30Cau(db);
                }
                return;
            }

            // Menu trực tiếp kiểu SkyBooking: gõ thẳng 1..30 để chạy từng câu truy vấn hoặc chọn các chức năng demo!
            while (true)
            {
                InMenuChinh();
                Console.Write("Chọn chức năng (1..30: Câu truy vấn | 31..35, 99, 0): ");

                string chon = (Console.ReadLine() ?? string.Empty).Trim();
                if (chon == "0") break;

                try
                {
                    using (var db = new SmartStayDataContext(connStr))
                    {
                        var svc = new BookingService(db);
                        if (int.TryParse(chon, out int soCau) && soCau >= 1 && soCau <= 30)
                        {
                            TruyVan.ChayMotCau(db, soCau);
                            continue;
                        }

                        switch (chon)
                        {
                            case "31":
                                DaoDemo.ChayDemo(connStr);
                                break;
                            case "32":
                                svc.ChayDemoKienTrucOOP();
                                break;
                            case "33":
                                SmartStayUnitTests.InKetQuaRaConsole(connStr);
                                break;
                            case "34":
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
                            case "35":
                                DatabaseResetService.KhoiPhucDuLieuMauGoc(connStr);
                                Console.WriteLine("   [OK] Đã khôi phục hoàn toàn 93 bản ghi dữ liệu mẫu gốc!");
                                break;
                            case "99":
                                TruyVan.ChayTatCa30Cau(db);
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

        private static void InMenuChinh()
        {
            Console.WriteLine();
            Console.WriteLine("================ MENU TRUY VẤN SMARTSTAY MIS (C# LINQ TO SQL) ================");
            Console.WriteLine("  [1..30] Gõ trực tiếp số câu (1 đến 30) để chạy nhanh từng câu truy vấn");
            Console.WriteLine("  [31] Demo DAO (CRUD 5 bước trực tiếp trên SQL Server: Insert/Read/Update/Delete)");
            Console.WriteLine("  [32] Demo Kiến trúc OOP (2x TPH, Value Object, Observers, Policies, Folio)");
            Console.WriteLine("  [33] Chạy Bộ 24 Unit Tests Tự động (UT01 -> UT24)");
            Console.WriteLine("  [34] In & Xuất Hóa đơn Quyết toán (Hotel Guest Folio) theo Mã hợp đồng");
            Console.WriteLine("  [35] Khôi phục 93 bản ghi dữ liệu mẫu gốc (Reset Database 1 chạm)");
            Console.WriteLine("  [99] Chạy toàn bộ 30 câu truy vấn (Q01 -> Q30)");
            Console.WriteLine("  [0]  Thoát");
            Console.WriteLine("==============================================================================");
        }
    }
}
