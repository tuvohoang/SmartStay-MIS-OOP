using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SmartStay.Common;
using SmartStay.Queries;
using SmartStay.Reporting;
using SmartStay.Services;
using SmartStay.Strategies;
using SmartStay.Testing;

namespace SmartStay
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            string connStr = Properties.Settings.Default.SmartStayDBConnectionString;

            if (args != null && args.Contains("--queries-only"))
            {
                Console.WriteLine("========================================================================================");
                Console.WriteLine("   SMARTSTAY MIS — BỘ 30 TRUY VẤN NGHỆP VỤ & PHÂN TÍCH (C# LINQ to SQL)                ");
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

            // Menu Console tương tác đầy đủ (CRUD thật + Hóa đơn Folio + Xuất CSV + 20 Unit Tests + Reset DB)
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("==================================================================================");
                Console.WriteLine("   HỆ THỐNG QUẢN LÝ KHÁCH SẠN SMARTSTAY MIS — BẢN C# CONSOLE CHÍNH               ");
                Console.WriteLine("==================================================================================");
                Console.WriteLine("  [1] Chạy trọn bộ: Demo OOP + 20 Unit Tests + Tất cả 30 câu truy vấn LINQ to SQL");
                Console.WriteLine("  [2] Chạy Demo Kiến trúc OOP (TPH, Value Object, Observers, Policies, Folio)");
                Console.WriteLine("  [3] Chạy toàn bộ 30 câu truy vấn LINQ to SQL (Q01 -> Q30)");
                Console.WriteLine("  [4] Chọn chạy 1 câu truy vấn cụ thể (1..30) & tùy chọn xuất CSV");
                Console.WriteLine("  [5] In & Xuất file Hóa đơn Quyết toán (Hotel Folio) theo Mã hợp đồng");
                Console.WriteLine("  [6] Tác nghiệp CRUD thật xuống SQL Server (Đặt phòng mới & Thu tiền cọc)");
                Console.WriteLine("  [7] Khôi phục 93 bản ghi dữ liệu mẫu gốc (Reset Database 1 chạm)");
                Console.WriteLine("  [8] Chạy Bộ 20 Unit Tests Tự động kiểm định toàn hệ thống");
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
                                var dp = db.DatPhongs.FirstOrDefault(d => d.MaDP == maDP);
                                if (dp == null) Console.WriteLine($"Không tìm thấy hợp đồng {maDP}.");
                                else
                                {
                                    Console.WriteLine(HotelFolioFormatter.TaoBanInFolio(dp));
                                    string saved = HotelFolioFormatter.LuuFolioRaFile(dp, "Exports");
                                    Console.WriteLine($"   [OK] Đã lưu bản in Hóa đơn tại: {saved}");
                                }
                                break;
                            case "6":
                                ThucHienDatPhongNhanhConsole(svc);
                                break;
                            case "7":
                                DatabaseResetService.KhoiPhucDuLieuMauGoc(connStr);
                                Console.WriteLine("   [OK] Đã khôi phục nguyên trạng 93 bản ghi dữ liệu mẫu gốc trong SQL Server!");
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
                    Console.WriteLine($"   [LỖI NGHIỆP VỤ / HỆ THỐNG] ({ex.GetType().Name}): {ex.Message}");
                }
            }
        }

        private static void ThucHienDatPhongNhanhConsole(BookingService svc)
        {
            Console.Write("Nhập Mã KH (VD: KH01..KH08): ");
            string maKH = (Console.ReadLine() ?? "KH07").Trim().ToUpperInvariant();
            Console.Write("Ngày nhận (yyyy-MM-dd, VD 2026-11-10): ");
            DateTime nhan = DateTime.Parse((Console.ReadLine() ?? "2026-11-10").Trim());
            Console.Write("Ngày trả  (yyyy-MM-dd, VD 2026-11-13): ");
            DateTime tra = DateTime.Parse((Console.ReadLine() ?? "2026-11-13").Trim());

            var khoang = new KhoangNgayLuuTru(nhan, tra);
            var dsTrong = svc.LayDanhSachPhongTrong(khoang);
            Console.WriteLine("Phòng trống khả dụng: " + string.Join(", ", dsTrong.Select(p => $"{p.SoPhong}({p.MaHang}, tối đa {p.HangPhong.SucChuaToiDa})")));

            Console.Write("Chọn Số phòng muốn đặt: ");
            string soPhong = (Console.ReadLine() ?? "P302").Trim().ToUpperInvariant();
            Console.Write("Số khách ở: ");
            int soKhach = int.Parse((Console.ReadLine() ?? "2").Trim());

            var dpMoi = svc.TaoDatPhongMoiLuuDB(
                maKH,
                "NV01",
                khoang,
                new Dictionary<string, int> { { soPhong, soKhach } },
                new GiaNgayThuongStrategy());

            Console.WriteLine($"   [OK] Đã lưu hợp đồng mới {dpMoi.MaDP} vào SQL Server! Phải thu: {dpMoi.TinhTongPhaiThu():#,##0}, Cọc yêu cầu: {dpMoi.TienCocYeuCau:#,##0}");
            if (dpMoi.TienCocYeuCau > 0)
            {
                Console.Write("Thu luôn tiền đặt cọc bằng VietQR? (y/n): ");
                if (string.Equals((Console.ReadLine() ?? "").Trim(), "y", StringComparison.OrdinalIgnoreCase))
                {
                    var pt = svc.ThuTienHopDongLuuDB(dpMoi.MaDP, "NV02", dpMoi.TienCocYeuCau, "DAT_COC", new ChuyenKhoanQRPayment("VCB-LIVE"));
                    Console.WriteLine($"   [OK] Đã lập phiếu thu {pt.SoPhieu} ({pt.SoTien:#,##0} VNĐ) -> Trạng thái đơn: {dpMoi.TrangThaiDP}");
                }
            }
        }
    }
}
