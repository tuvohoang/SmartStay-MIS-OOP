using System;
using System.Data.Linq.SqlClient;
using System.Globalization;
using System.Linq;

namespace SmartStay.TruyVan
{
    /// <summary>
    /// Bộ 30 câu truy vấn nghiệp vụ & phân tích (Q01 -> Q30) viết bằng C# LINQ to SQL,
    /// chia làm 6 nhóm kỹ thuật từ cơ bản đến nâng cao, định dạng đồng nhất 100% với bản Java.
    /// </summary>
    public static class SmartStayQueries
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        private static string FmtMoney(decimal v) => v.ToString("#,##0", Inv);
        private static string FmtDate(DateTime d) => d.ToString("dd/MM/yyyy", Inv);
        private static string FmtDateTime(DateTime d) => d.ToString("dd/MM/yyyy HH:mm", Inv);
        private static string FmtScore(decimal? s) => s.HasValue ? s.Value.ToString("0.00", Inv) : "NULL";
        private static string FmtPct(decimal p) => p.ToString("0.00", Inv) + "%";

        private static void Header(string title)
        {
            Console.WriteLine();
            Console.WriteLine(new string('=', 88));
            Console.WriteLine(title);
            Console.WriteLine(new string('-', 88));
        }

        public static void ChayTatCa30Cau(SmartStayDataContext db)
        {
            for (int i = 1; i <= 30; i++)
            {
                ChayMotCau(db, i);
            }
        }

        public static void ChayMotCau(SmartStayDataContext db, int soCau)
        {
            switch (soCau)
            {
                case 1: Q01(db); break;
                case 2: Q02(db); break;
                case 3: Q03(db); break;
                case 4: Q04(db); break;
                case 5: Q05(db); break;
                case 6: Q06(db); break;
                case 7: Q07(db); break;
                case 8: Q08(db); break;
                case 9: Q09(db); break;
                case 10: Q10(db); break;
                case 11: Q11(db); break;
                case 12: Q12(db); break;
                case 13: Q13(db); break;
                case 14: Q14(db); break;
                case 15: Q15(db); break;
                case 16: Q16(db); break;
                case 17: Q17(db); break;
                case 18: Q18(db); break;
                case 19: Q19(db); break;
                case 20: Q20(db); break;
                case 21: Q21(db); break;
                case 22: Q22(db); break;
                case 23: Q23(db); break;
                case 24: Q24(db); break;
                case 25: Q25(db); break;
                case 26: Q26(db); break;
                case 27: Q27(db); break;
                case 28: Q28(db); break;
                case 29: Q29(db); break;
                case 30: Q30(db); break;
                default: Console.WriteLine($"Câu {soCau} không hợp lệ (chọn 1..30)."); break;
            }
        }

        // =====================================================================
        // NHÓM 1: LỌC ĐIỀU KIỆN, KHOẢNG THỜI GIAN & NỐI ĐA BẢNG (Q01 - Q05)
        // =====================================================================

        // Q01. Hợp đồng nhận phòng trong tháng 10/2026 (không tính đơn hủy)
        public static void Q01(SmartStayDataContext db)
        {
            Header("Q01. Hợp đồng nhận phòng trong tháng 10/2026");
            var tu = new DateTime(2026, 10, 1);
            var den = new DateTime(2026, 11, 1);

            var kq = db.DatPhongs
                .Where(dp => dp.TrangThaiDP != "DA_HUY"
                          && dp.NgayNhanDuKien >= tu && dp.NgayNhanDuKien < den)
                .OrderBy(dp => dp.NgayNhanDuKien)
                .ThenBy(dp => dp.MaDP)
                .Select(dp => new
                {
                    dp.MaDP,
                    TenKH = dp.KhachHang.HoTen,
                    dp.NgayNhanDuKien,
                    dp.NgayTraDuKien,
                    dp.TrangThaiDP
                });

            Console.WriteLine($"{"Mã ĐP",-6} | {"Khách hàng",-36} | {"Ngày nhận",-10} | {"Ngày trả",-10} | {"Trạng thái"}");
            foreach (var x in kq)
                Console.WriteLine($"{x.MaDP,-6} | {x.TenKH,-36} | {FmtDate(x.NgayNhanDuKien),-10} | {FmtDate(x.NgayTraDuKien),-10} | {x.TrangThaiDP}");
        }

        // Q02. Tra cứu phòng trống trong khoảng [10/10/2026, 13/10/2026)
        public static void Q02(SmartStayDataContext db)
        {
            Header("Q02. Phòng trống trong khoảng [10/10/2026 -> 13/10/2026)");
            var tuNgay = new DateTime(2026, 10, 10);
            var denNgay = new DateTime(2026, 10, 13);

            var kq = db.Phongs
                .Where(p => p.TrangThaiPhong == "SAN_SANG"
                         && !p.ChiTietDatPhongs.Any(ct =>
                                ct.DatPhong.TrangThaiDP != "DA_HUY"
                             && ct.DatPhong.NgayNhanDuKien < denNgay
                             && tuNgay < ct.DatPhong.NgayTraDuKien))
                .OrderBy(p => p.HangPhong.DonGiaDemNiemYet)
                .ThenBy(p => p.SoPhong)
                .Select(p => new
                {
                    p.SoPhong,
                    p.Tang,
                    p.HangPhong.TenHang,
                    p.HangPhong.DonGiaDemNiemYet,
                    p.HangPhong.SucChuaToiDa
                });

            Console.WriteLine($"{"Phòng",-7} | {"Tầng",4} | {"Hạng phòng",-24} | {"Giá niêm yết",14} | {"Sức chứa",8}");
            foreach (var x in kq)
                Console.WriteLine($"{x.SoPhong,-7} | {x.Tang,4} | {x.TenHang,-24} | {FmtMoney(x.DonGiaDemNiemYet),14} | {x.SucChuaToiDa,8}");
        }

        // Q03. Danh sách phòng thuộc hạng DLX kèm số lượt đặt hợp lệ
        public static void Q03(SmartStayDataContext db)
        {
            Header("Q03. Danh sách phòng hạng DLX kèm số lượt đặt hợp lệ");

            var kq = db.Phongs
                .Where(p => p.MaHang == "DLX")
                .OrderBy(p => p.Tang)
                .ThenBy(p => p.SoPhong)
                .Select(p => new
                {
                    p.SoPhong,
                    p.Tang,
                    p.HangPhong.TenHang,
                    p.TrangThaiPhong,
                    SoLuotDat = p.ChiTietDatPhongs.Count(ct => ct.DatPhong.TrangThaiDP != "DA_HUY")
                });

            Console.WriteLine($"{"Phòng",-7} | {"Tầng",4} | {"Tên hạng",-22} | {"Trạng thái",-12} | {"Số lượt đặt",11}");
            foreach (var x in kq)
                Console.WriteLine($"{x.SoPhong,-7} | {x.Tang,4} | {x.TenHang,-22} | {x.TrangThaiPhong,-12} | {x.SoLuotDat,11}");
        }

        // Q04. Sổ tiêu dùng dịch vụ chi tiết của hợp đồng DP05 (nối 4 bảng)
        public static void Q04(SmartStayDataContext db)
        {
            Header("Q04. Sổ tiêu dùng dịch vụ của hợp đồng DP05");

            var kq = db.SuDungDichVus
                .Where(sd => sd.ChiTietDatPhong.MaDP == "DP05")
                .OrderBy(sd => sd.ThoiDiemSuDung)
                .ThenBy(sd => sd.MaSD)
                .Select(sd => new
                {
                    sd.MaSD,
                    sd.ChiTietDatPhong.SoPhong,
                    sd.DichVu.TenDV,
                    sd.DichVu.NhomDichVu.TenNhomDV,
                    sd.ThoiDiemSuDung,
                    sd.SoLuong,
                    sd.DonGiaChot,
                    ThanhTien = sd.SoLuong * sd.DonGiaChot
                });

            Console.WriteLine($"{"Mã SD",-6} | {"Phòng",-5} | {"Tên dịch vụ",-26} | {"Thời điểm",-16} | {"SL",3} | {"Đơn giá chốt",12} | {"Thành tiền",12}");
            foreach (var x in kq)
                Console.WriteLine($"{x.MaSD,-6} | {x.SoPhong,-5} | {x.TenDV,-26} | {FmtDateTime(x.ThoiDiemSuDung),-16} | {x.SoLuong,3} | {FmtMoney(x.DonGiaChot),12} | {FmtMoney(x.ThanhTien),12}");
        }

        // Q05. Sổ thu chi tiết của hợp đồng DP05
        public static void Q05(SmartStayDataContext db)
        {
            Header("Q05. Sổ thu chi tiết của hợp đồng DP05");

            var kq = db.PhieuThus
                .Where(pt => pt.MaDP == "DP05")
                .OrderBy(pt => pt.NgayThu)
                .ThenBy(pt => pt.SoPhieu)
                .Select(pt => new
                {
                    pt.SoPhieu,
                    pt.NgayThu,
                    pt.LoaiPhieu,
                    pt.PhuongThuc,
                    pt.SoTien,
                    NguoiThu = pt.NhanVien.HoTen
                });

            Console.WriteLine($"{"Số phiếu",-8} | {"Ngày giờ thu",-16} | {"Loại phiếu",-15} | {"Phương thức",-16} | {"Số tiền",12} | {"Người thu"}");
            foreach (var x in kq)
                Console.WriteLine($"{x.SoPhieu,-8} | {FmtDateTime(x.NgayThu),-16} | {x.LoaiPhieu,-15} | {x.PhuongThuc,-16} | {FmtMoney(x.SoTien),12} | {x.NguoiThu}");
        }

        // =====================================================================
        // NHÓM 2: ANTI-JOIN — ĐỐI TƯỢNG CHƯA PHÁT SINH GIAO DỊCH (Q06 - Q10)
        // =====================================================================

        // Q06. Phòng vật lý chưa từng có lượt đặt hợp lệ
        public static void Q06(SmartStayDataContext db)
        {
            Header("Q06. Phòng vật lý chưa từng có lượt đặt hợp lệ");

            var kq = db.Phongs
                .Where(p => !p.ChiTietDatPhongs.Any(ct => ct.DatPhong.TrangThaiDP != "DA_HUY"))
                .OrderBy(p => p.SoPhong)
                .Select(p => new { p.SoPhong, p.Tang, p.HangPhong.TenHang, p.TrangThaiPhong });

            Console.WriteLine($"{"Phòng",-7} | {"Tầng",4} | {"Hạng phòng",-24} | {"Trạng thái"}");
            foreach (var x in kq)
                Console.WriteLine($"{x.SoPhong,-7} | {x.Tang,4} | {x.TenHang,-24} | {x.TrangThaiPhong}");
        }

        // Q07. Dịch vụ phụ trợ chưa từng được khách sử dụng
        public static void Q07(SmartStayDataContext db)
        {
            Header("Q07. Dịch vụ phụ trợ chưa từng được sử dụng");

            var kq = db.DichVus
                .Where(dv => !dv.SuDungDichVus.Any())
                .OrderBy(dv => dv.MaDV)
                .Select(dv => new { dv.MaDV, dv.TenDV, dv.NhomDichVu.TenNhomDV, dv.DonGiaNiemYet });

            Console.WriteLine($"{"Mã DV",-6} | {"Tên dịch vụ",-30} | {"Nhóm dịch vụ",-22} | {"Giá niêm yết",14}");
            foreach (var x in kq)
                Console.WriteLine($"{x.MaDV,-6} | {x.TenDV,-30} | {x.TenNhomDV,-22} | {FmtMoney(x.DonGiaNiemYet),14}");
        }

        // Q08. Khách hàng đã có hồ sơ nhưng chưa từng đặt phòng
        public static void Q08(SmartStayDataContext db)
        {
            Header("Q08. Khách hàng chưa từng đặt phòng");

            var kq = db.KhachHangs
                .Where(kh => !kh.DatPhongs.Any())
                .OrderBy(kh => kh.MaKH)
                .Select(kh => new { kh.MaKH, kh.HoTen, kh.LoaiKhach, kh.SoDienThoai });

            Console.WriteLine($"{"Mã KH",-7} | {"Họ tên khách hàng",-28} | {"Loại khách",-12} | {"Số ĐT"}");
            foreach (var x in kq)
                Console.WriteLine($"{x.MaKH,-7} | {x.HoTen,-28} | {x.LoaiKhach,-12} | {x.SoDienThoai}");
        }

        // Q09. Hợp đồng đã/đang lưu trú nhưng không gọi dịch vụ phụ trợ nào
        public static void Q09(SmartStayDataContext db)
        {
            Header("Q09. Hợp đồng lưu trú không sử dụng dịch vụ phụ trợ nào");

            var kq = db.DatPhongs
                .Where(dp => (dp.TrangThaiDP == "DANG_LUU_TRU" || dp.TrangThaiDP == "HOAN_TAT")
                          && !dp.ChiTietDatPhongs.SelectMany(ct => ct.SuDungDichVus).Any())
                .OrderBy(dp => dp.MaDP)
                .Select(dp => new { dp.MaDP, TenKH = dp.KhachHang.HoTen, dp.NgayNhanDuKien, dp.TrangThaiDP });

            Console.WriteLine($"{"Mã ĐP",-7} | {"Khách hàng",-36} | {"Ngày nhận",-12} | {"Trạng thái"}");
            foreach (var x in kq)
                Console.WriteLine($"{x.MaDP,-7} | {x.TenKH,-36} | {FmtDate(x.NgayNhanDuKien),-12} | {x.TrangThaiDP}");
        }

        // Q10. Hạng phòng không có phòng nào đang bảo trì
        public static void Q10(SmartStayDataContext db)
        {
            Header("Q10. Hạng phòng không có phòng nào đang bảo trì");

            var kq = db.HangPhongs
                .Where(hp => !hp.Phongs.Any(p => p.TrangThaiPhong == "BAO_TRI"))
                .OrderBy(hp => hp.MaHang)
                .Select(hp => new { hp.MaHang, hp.TenHang, TongSoPhong = hp.Phongs.Count() });

            Console.WriteLine($"{"Mã hạng",-8} | {"Tên hạng phòng",-26} | {"Tổng số phòng",14}");
            foreach (var x in kq)
                Console.WriteLine($"{x.MaHang,-8} | {x.TenHang,-26} | {x.TongSoPhong,14}");
        }

        // =====================================================================
        // NHÓM 3: THỐNG KÊ GIỮ 0, COUNT(DISTINCT) & VẬN HÀNH (Q11 - Q15)
        // =====================================================================

        // Q11. Công suất khai thác từng phòng (giữ phòng 0 lượt)
        public static void Q11(SmartStayDataContext db)
        {
            Header("Q11. Công suất khai thác của từng phòng (giữ cả phòng 0 lượt)");

            var kq = from p in db.Phongs
                     let hopLe = p.ChiTietDatPhongs.Where(ct => ct.DatPhong.TrangThaiDP != "DA_HUY")
                     let soLuot = hopLe.Count()
                     let tongDem = hopLe.Sum(ct => (int?)SqlMethods.DateDiffDay(ct.DatPhong.NgayNhanDuKien, ct.DatPhong.NgayTraDuKien)) ?? 0
                     orderby tongDem descending, p.SoPhong
                     select new { p.SoPhong, p.HangPhong.TenHang, soLuot, tongDem };

            Console.WriteLine($"{"Phòng",-7} | {"Hạng phòng",-24} | {"Số lượt đặt",12} | {"Tổng số đêm",12}");
            foreach (var x in kq)
                Console.WriteLine($"{x.SoPhong,-7} | {x.TenHang,-24} | {x.soLuot,12} | {x.tongDem,12}");
        }

        // Q12. Khối lượng đặt phòng & độ đa dạng hạng phòng của từng khách hàng
        public static void Q12(SmartStayDataContext db)
        {
            Header("Q12. Khối lượng đặt phòng & số hạng phòng khác nhau của từng khách hàng");

            var kq = from kh in db.KhachHangs
                     let donHopLe = kh.DatPhongs.Where(dp => dp.TrangThaiDP != "DA_HUY")
                     orderby kh.MaKH
                     select new
                     {
                         kh.MaKH,
                         kh.HoTen,
                         kh.LoaiKhach,
                         SoHopDong = donHopLe.Count(),
                         TongLuotPhong = donHopLe.SelectMany(dp => dp.ChiTietDatPhongs).Count(),
                         SoHangKhacNhau = donHopLe.SelectMany(dp => dp.ChiTietDatPhongs).Select(ct => ct.Phong.MaHang).Distinct().Count()
                     };

            Console.WriteLine($"{"Mã KH",-6} | {"Họ tên khách hàng",-36} | {"Loại",-10} | {"Số ĐP",6} | {"Lượt phòng",10} | {"Số hạng",8}");
            foreach (var x in kq)
                Console.WriteLine($"{x.MaKH,-6} | {x.HoTen,-36} | {x.LoaiKhach,-10} | {x.SoHopDong,6} | {x.TongLuotPhong,10} | {x.SoHangKhacNhau,8}");
        }

        // Q13. Khách hàng thân thiết đặt từ 2 hợp đồng hợp lệ trở lên
        public static void Q13(SmartStayDataContext db)
        {
            Header("Q13. Khách hàng thân thiết (>= 2 hợp đồng hợp lệ)");

            var kq = from kh in db.KhachHangs
                     let donHopLe = kh.DatPhongs.Where(dp => dp.TrangThaiDP != "DA_HUY")
                     let soDon = donHopLe.Count()
                     let tongDem = donHopLe.Sum(dp => (int?)SqlMethods.DateDiffDay(dp.NgayNhanDuKien, dp.NgayTraDuKien)) ?? 0
                     where soDon >= 2
                     orderby soDon descending, kh.MaKH
                     select new { kh.MaKH, kh.HoTen, kh.LoaiKhach, soDon, tongDem };

            Console.WriteLine($"{"Mã KH",-6} | {"Họ tên khách hàng",-36} | {"Loại",-10} | {"Số ĐP",6} | {"Tổng đêm ĐP",12}");
            foreach (var x in kq)
                Console.WriteLine($"{x.MaKH,-6} | {x.HoTen,-36} | {x.LoaiKhach,-10} | {x.soDon,6} | {x.tongDem,12}");
        }

        // Q14. Phát hiện lượt đặt phòng kín hoặc vượt sức chứa tối đa
        public static void Q14(SmartStayDataContext db)
        {
            Header("Q14. Các lượt phòng đạt kín hoặc vượt sức chứa tối đa");

            var kq = db.ChiTietDatPhongs
                .Where(ct => ct.DatPhong.TrangThaiDP != "DA_HUY"
                          && ct.SoKhach >= ct.Phong.HangPhong.SucChuaToiDa)
                .OrderBy(ct => ct.MaDP)
                .ThenBy(ct => ct.SoPhong)
                .Select(ct => new
                {
                    ct.MaDP,
                    ct.SoPhong,
                    ct.Phong.HangPhong.TenHang,
                    ct.SoKhach,
                    ct.Phong.HangPhong.SucChuaToiDa
                });

            Console.WriteLine($"{"Mã ĐP",-7} | {"Phòng",-7} | {"Hạng phòng",-24} | {"Số khách",9} | {"Sức chứa",9}");
            foreach (var x in kq)
                Console.WriteLine($"{x.MaDP,-7} | {x.SoPhong,-7} | {x.TenHang,-24} | {x.SoKhach,9} | {x.SucChuaToiDa,9}");
        }

        // Q15. Phát hiện các lượt trả phòng trễ sau 12:00 trưa ngày trả dự kiến
        public static void Q15(SmartStayDataContext db)
        {
            Header("Q15. Các lượt trả phòng trễ sau 12:00 trưa ngày trả dự kiến");

            var kq = db.ChiTietDatPhongs
                .Where(ct => ct.ThoiDiemCheckOut != null
                          && SqlMethods.DateDiffSecond(ct.DatPhong.NgayTraDuKien, ct.ThoiDiemCheckOut.Value) > 12 * 3600)
                .OrderByDescending(ct => ct.ThoiDiemCheckOut)
                .ThenBy(ct => ct.MaCTDP)
                .Select(ct => new
                {
                    ct.MaDP,
                    ct.SoPhong,
                    ct.DatPhong.NgayTraDuKien,
                    CheckOut = ct.ThoiDiemCheckOut.Value
                });

            Console.WriteLine($"{"Mã ĐP",-7} | {"Phòng",-7} | {"Ngày trả DK",-12} | {"Check-out thực tế",-18}");
            foreach (var x in kq)
                Console.WriteLine($"{x.MaDP,-7} | {x.SoPhong,-7} | {FmtDate(x.NgayTraDuKien),-12} | {FmtDateTime(x.CheckOut),-18}");
        }

        // =====================================================================
        // NHÓM 4: KẾ TOÁN, CÔNG NỢ & DÒNG TIỀN TÀI CHÍNH (Q16 - Q20)
        // =====================================================================

        // Q16. Bảng đối soát công nợ phải thu theo hợp đồng (NULL-safe)
        public static void Q16(SmartStayDataContext db)
        {
            Header("Q16. Bảng đối soát công nợ phải thu theo hợp đồng (ConPhaiThu > 0)");

            var kq = from dp in db.DatPhongs
                     where dp.TrangThaiDP != "DA_HUY"
                     let soDem = SqlMethods.DateDiffDay(dp.NgayNhanDuKien, dp.NgayTraDuKien)
                     let tienPhong = (dp.ChiTietDatPhongs.Sum(ct => (decimal?)ct.DonGiaDemChot) ?? 0m) * soDem
                     let tienDV = dp.ChiTietDatPhongs.SelectMany(ct => ct.SuDungDichVus)
                                    .Sum(sd => (decimal?)(sd.SoLuong * sd.DonGiaChot)) ?? 0m
                     let tongTruocGiam = tienPhong + tienDV
                     let tienGiam = Math.Floor(tongTruocGiam * dp.TyLeGiamGiaChot / 100m + 0.5m)
                     let phaiThu = tongTruocGiam - tienGiam
                     let daThu = dp.PhieuThus.Sum(pt => (decimal?)pt.SoTien) ?? 0m
                     let conNo = phaiThu - daThu
                     where conNo > 0
                     orderby conNo descending, dp.MaDP
                     select new { dp.MaDP, dp.TrangThaiDP, tienPhong, tienDV, tienGiam, phaiThu, daThu, conNo };

            Console.WriteLine($"{"Mã ĐP",-6} | {"Trạng thái",-12} | {"Tiền phòng",11} | {"Tiền DV",9} | {"Giảm giá",10} | {"Phải thu",11} | {"Đã thu",10} | {"Còn nợ",11}");
            foreach (var x in kq)
                Console.WriteLine($"{x.MaDP,-6} | {x.TrangThaiDP,-12} | {FmtMoney(x.tienPhong),11} | {FmtMoney(x.tienDV),9} | {FmtMoney(x.tienGiam),10} | {FmtMoney(x.phaiThu),11} | {FmtMoney(x.daThu),10} | {FmtMoney(x.conNo),11}");
        }

        // Q17. Hợp đồng thanh toán đủ qua nhiều đợt (>= 2 phiếu thu)
        public static void Q17(SmartStayDataContext db)
        {
            Header("Q17. Hợp đồng thanh toán đủ qua nhiều đợt (>= 2 phiếu & Đã thu == Phải thu)");

            var kq = from dp in db.DatPhongs
                     where dp.TrangThaiDP != "DA_HUY"
                     let soDem = SqlMethods.DateDiffDay(dp.NgayNhanDuKien, dp.NgayTraDuKien)
                     let tienPhong = (dp.ChiTietDatPhongs.Sum(ct => (decimal?)ct.DonGiaDemChot) ?? 0m) * soDem
                     let tienDV = dp.ChiTietDatPhongs.SelectMany(ct => ct.SuDungDichVus)
                                    .Sum(sd => (decimal?)(sd.SoLuong * sd.DonGiaChot)) ?? 0m
                     let tongTruocGiam = tienPhong + tienDV
                     let phaiThu = tongTruocGiam - Math.Floor(tongTruocGiam * dp.TyLeGiamGiaChot / 100m + 0.5m)
                     let soPhieu = dp.PhieuThus.Count()
                     let daThu = dp.PhieuThus.Sum(pt => (decimal?)pt.SoTien) ?? 0m
                     where soPhieu >= 2 && daThu == phaiThu
                     orderby dp.MaDP
                     select new { dp.MaDP, TenKH = dp.KhachHang.HoTen, soPhieu, daThu };

            Console.WriteLine($"{"Mã ĐP",-6} | {"Khách hàng",-36} | {"Số phiếu",8} | {"Tổng thực thu",14}");
            foreach (var x in kq)
                Console.WriteLine($"{x.MaDP,-6} | {x.TenKH,-36} | {x.soPhieu,8} | {FmtMoney(x.daThu),14}");
        }

        // Q18. Cảnh báo hợp đồng chưa đóng đủ tiền cọc yêu cầu
        public static void Q18(SmartStayDataContext db)
        {
            Header("Q18. Cảnh báo hợp đồng chưa đóng đủ tiền cọc yêu cầu");

            var kq = from dp in db.DatPhongs
                     where (dp.TrangThaiDP == "MOI_TAO" || dp.TrangThaiDP == "DA_XAC_NHAN")
                        && dp.TienCocYeuCau > 0
                     let daThu = dp.PhieuThus.Sum(pt => (decimal?)pt.SoTien) ?? 0m
                     let thieuCoc = dp.TienCocYeuCau - daThu
                     where thieuCoc > 0
                     orderby thieuCoc descending, dp.MaDP
                     select new { dp.MaDP, TenKH = dp.KhachHang.HoTen, dp.TrangThaiDP, dp.TienCocYeuCau, daThu, thieuCoc };

            Console.WriteLine($"{"Mã ĐP",-6} | {"Khách hàng",-24} | {"Trạng thái",-12} | {"Cọc yêu cầu",12} | {"Đã thu",11} | {"Thiếu cọc",11}");
            foreach (var x in kq)
                Console.WriteLine($"{x.MaDP,-6} | {x.TenKH,-24} | {x.TrangThaiDP,-12} | {FmtMoney(x.TienCocYeuCau),12} | {FmtMoney(x.daThu),11} | {FmtMoney(x.thieuCoc),11}");
        }

        // Q19. Báo cáo thực thu hằng tháng (theo Năm & Tháng)
        public static void Q19(SmartStayDataContext db)
        {
            Header("Q19. Báo cáo thực thu hằng tháng (khóa kép Năm - Tháng)");

            var kq = db.PhieuThus
                .GroupBy(pt => new { pt.NgayThu.Year, pt.NgayThu.Month })
                .OrderBy(g => g.Key.Year)
                .ThenBy(g => g.Key.Month)
                .Select(g => new
                {
                    Nam = g.Key.Year,
                    Thang = g.Key.Month,
                    SoPhieu = g.Count(),
                    TongThu = g.Sum(pt => pt.SoTien)
                });

            Console.WriteLine($"{"Năm",-6} | {"Tháng",-6} | {"Số phiếu",10} | {"Tổng thực thu",16}");
            foreach (var x in kq)
                Console.WriteLine($"{x.Nam,-6} | {x.Thang,6:D2} | {x.SoPhieu,10} | {FmtMoney(x.TongThu),16}");
        }

        // Q20. Cơ cấu dòng tiền theo phương thức thanh toán
        public static void Q20(SmartStayDataContext db)
        {
            Header("Q20. Cơ cấu dòng tiền theo phương thức thanh toán");

            decimal tongToanCuc = db.PhieuThus.Sum(pt => (decimal?)pt.SoTien) ?? 0m;

            var nhom = db.PhieuThus
                .GroupBy(pt => pt.PhuongThuc)
                .Select(g => new
                {
                    PhuongThuc = g.Key,
                    SoGD = g.Count(),
                    TongTien = g.Sum(pt => pt.SoTien)
                })
                .OrderByDescending(x => x.TongTien)
                .ThenBy(x => x.PhuongThuc)
                .ToList();

            Console.WriteLine($"{"Phương thức",-18} | {"Số GD",7} | {"Tổng tiền thu",16} | {"Tỷ trọng",10}");
            foreach (var x in nhom)
            {
                decimal tyTrong = tongToanCuc > 0 ? Math.Round(x.TongTien * 100m / tongToanCuc, 2, MidpointRounding.AwayFromZero) : 0m;
                Console.WriteLine($"{x.PhuongThuc,-18} | {x.SoGD,7} | {FmtMoney(x.TongTien),16} | {FmtPct(tyTrong),10}");
            }
        }

        // =====================================================================
        // NHÓM 5: PHÂN TÍCH KINH DOANH, GIÁ LỊCH SỬ & ĐÁNH GIÁ (Q21 - Q25)
        // =====================================================================

        // Q21. Doanh thu & giá trị đơn trung bình theo phân khúc khách hàng (TPH)
        public static void Q21(SmartStayDataContext db)
        {
            Header("Q21. Doanh thu & giá trị trung bình đơn hoàn tất theo phân khúc khách hàng (TPH)");

            // Bước 1: SQL Server tính giá trị từng hợp đồng hoàn tất
            var donHoanTat = (from dp in db.DatPhongs
                              where dp.TrangThaiDP == "HOAN_TAT"
                              let soDem = SqlMethods.DateDiffDay(dp.NgayNhanDuKien, dp.NgayTraDuKien)
                              let tienPhong = (dp.ChiTietDatPhongs.Sum(ct => (decimal?)ct.DonGiaDemChot) ?? 0m) * soDem
                              let tienDV = dp.ChiTietDatPhongs.SelectMany(ct => ct.SuDungDichVus)
                                             .Sum(sd => (decimal?)(sd.SoLuong * sd.DonGiaChot)) ?? 0m
                              let truocGiam = tienPhong + tienDV
                              select new
                              {
                                  dp.KhachHang.LoaiKhach,
                                  PhaiThu = truocGiam - Math.Floor(truocGiam * dp.TyLeGiamGiaChot / 100m + 0.5m)
                              }).ToList();

            var kq = donHoanTat
                .GroupBy(x => x.LoaiKhach)
                .Select(g => new
                {
                    LoaiKhach = g.Key,
                    SoDon = g.Count(),
                    TongDoanhThu = g.Sum(x => x.PhaiThu),
                    TrungBinhDon = Math.Round(g.Average(x => x.PhaiThu), 0, MidpointRounding.AwayFromZero)
                })
                .OrderByDescending(x => x.TongDoanhThu)
                .ThenBy(x => x.LoaiKhach);

            Console.WriteLine($"{"Phân khúc TPH",-15} | {"Số đơn HT",10} | {"Tổng doanh thu",16} | {"TB / Hợp đồng",16}");
            foreach (var x in kq)
                Console.WriteLine($"{x.LoaiKhach,-15} | {x.SoDon,10} | {FmtMoney(x.TongDoanhThu),16} | {FmtMoney(x.TrungBinhDon),16}");
        }

        // Q22. Doanh thu dịch vụ phụ trợ theo từng nhóm dịch vụ (giữ nhóm 0)
        public static void Q22(SmartStayDataContext db)
        {
            Header("Q22. Doanh thu dịch vụ phụ trợ theo từng nhóm dịch vụ (giữ nhóm 0)");

            var kq = from ndv in db.NhomDichVus
                     let phieu = ndv.DichVus.SelectMany(dv => dv.SuDungDichVus)
                     let soLuot = phieu.Count()
                     let tongSL = phieu.Sum(sd => (int?)sd.SoLuong) ?? 0
                     let doanhThu = phieu.Sum(sd => (decimal?)(sd.SoLuong * sd.DonGiaChot)) ?? 0m
                     orderby doanhThu descending, ndv.MaNhomDV
                     select new { ndv.MaNhomDV, ndv.TenNhomDV, soLuot, tongSL, doanhThu };

            Console.WriteLine($"{"Mã nhóm",-8} | {"Tên nhóm dịch vụ",-24} | {"Số lượt",8} | {"Tổng SL",8} | {"Doanh thu DV",15}");
            foreach (var x in kq)
                Console.WriteLine($"{x.MaNhomDV,-8} | {x.TenNhomDV,-24} | {x.soLuot,8} | {x.tongSL,8} | {FmtMoney(x.doanhThu),15}");
        }

        // Q23. Phát hiện lượt đặt phòng áp dụng giá cao hơn giá niêm yết hiện hành
        public static void Q23(SmartStayDataContext db)
        {
            Header("Q23. Các lượt đặt phòng áp dụng giá mùa cao điểm (> giá niêm yết)");

            var kq = from ct in db.ChiTietDatPhongs
                     let giaNY = ct.Phong.HangPhong.DonGiaDemNiemYet
                     let chenhLech = ct.DonGiaDemChot - giaNY
                     where chenhLech > 0
                     orderby chenhLech descending, ct.MaDP, ct.SoPhong
                     select new
                     {
                         ct.MaDP,
                         ct.SoPhong,
                         ct.Phong.HangPhong.TenHang,
                         giaNY,
                         ct.DonGiaDemChot,
                         chenhLech
                     };

            Console.WriteLine($"{"Mã ĐP",-6} | {"Phòng",-6} | {"Hạng phòng",-24} | {"Giá niêm yết",13} | {"Giá chốt",13} | {"Chênh lệch",12}");
            foreach (var x in kq)
                Console.WriteLine($"{x.MaDP,-6} | {x.SoPhong,-6} | {x.TenHang,-24} | {FmtMoney(x.giaNY),13} | {FmtMoney(x.DonGiaDemChot),13} | {FmtMoney(x.chenhLech),12}");
        }

        // Q24. Điểm đánh giá trung bình theo từng hạng phòng (NULL-safe)
        public static void Q24(SmartStayDataContext db)
        {
            Header("Q24. Điểm đánh giá trung bình theo từng hạng phòng (NULL-safe)");

            var kq = from hp in db.HangPhongs
                     let danhGia = hp.Phongs.SelectMany(p => p.ChiTietDatPhongs).Where(ct => ct.DiemDanhGia != null)
                     orderby hp.MaHang
                     select new
                     {
                         hp.MaHang,
                         hp.TenHang,
                         SoLuotCoDiem = danhGia.Count(),
                         DiemTB = danhGia.Average(ct => ct.DiemDanhGia)
                     };

            Console.WriteLine($"{"Mã hạng",-8} | {"Tên hạng phòng",-26} | {"Số lượt chấm",13} | {"Điểm trung bình",15}");
            foreach (var x in kq)
                Console.WriteLine($"{x.MaHang,-8} | {x.TenHang,-26} | {x.SoLuotCoDiem,13} | {FmtScore(x.DiemTB),15}");
        }

        // Q25. Khách hàng có tổng chi tiêu hoàn tất >= mức trung bình toàn hệ thống
        public static void Q25(SmartStayDataContext db)
        {
            Header("Q25. Khách hàng có tổng chi tiêu hoàn tất >= mức trung bình hệ thống");

            var donHT = (from dp in db.DatPhongs
                         where dp.TrangThaiDP == "HOAN_TAT"
                         let soDem = SqlMethods.DateDiffDay(dp.NgayNhanDuKien, dp.NgayTraDuKien)
                         let tienPhong = (dp.ChiTietDatPhongs.Sum(ct => (decimal?)ct.DonGiaDemChot) ?? 0m) * soDem
                         let tienDV = dp.ChiTietDatPhongs.SelectMany(ct => ct.SuDungDichVus)
                                        .Sum(sd => (decimal?)(sd.SoLuong * sd.DonGiaChot)) ?? 0m
                         let truocGiam = tienPhong + tienDV
                         select new
                         {
                             dp.MaKH,
                             dp.KhachHang.HoTen,
                             dp.KhachHang.LoaiKhach,
                             PhaiThu = truocGiam - Math.Floor(truocGiam * dp.TyLeGiamGiaChot / 100m + 0.5m)
                         }).ToList();

            var chiTieuTheoKhach = donHT
                .GroupBy(x => new { x.MaKH, x.HoTen, x.LoaiKhach })
                .Select(g => new
                {
                    g.Key.MaKH,
                    g.Key.HoTen,
                    g.Key.LoaiKhach,
                    TongChiTieu = g.Sum(x => x.PhaiThu)
                })
                .ToList();

            decimal mucTB = chiTieuTheoKhach.Any()
                ? Math.Round(chiTieuTheoKhach.Average(x => x.TongChiTieu), 0, MidpointRounding.AwayFromZero)
                : 0m;

            Console.WriteLine($"(Mức chi tiêu trung bình của khách đã hoàn tất lưu trú: {FmtMoney(mucTB)} VNĐ)");
            Console.WriteLine($"{"Mã KH",-6} | {"Họ tên khách hàng",-36} | {"Loại khách",-12} | {"Tổng chi tiêu",15}");
            foreach (var x in chiTieuTheoKhach.Where(c => c.TongChiTieu >= mucTB).OrderByDescending(c => c.TongChiTieu).ThenBy(c => c.MaKH))
                Console.WriteLine($"{x.MaKH,-6} | {x.HoTen,-36} | {x.LoaiKhach,-12} | {FmtMoney(x.TongChiTieu),15}");
        }

        // =====================================================================
        // NHÓM 6: TOP-N ĐỒNG HẠNG, PHÉP CHIA QUAN HỆ & ĐA VAI TRÒ (Q26 - Q30)
        // =====================================================================

        // Q26. Tuyên dương phòng có điểm đánh giá TB cao nhất mỗi hạng phòng (giữ đồng hạng)
        public static void Q26(SmartStayDataContext db)
        {
            Header("Q26. Phòng đạt điểm đánh giá TB cao nhất mỗi hạng phòng (giữ đồng hạng)");

            var diemPhong = (from p in db.Phongs
                             where p.ChiTietDatPhongs.Any(ct => ct.DiemDanhGia != null)
                             select new
                             {
                                 p.MaHang,
                                 p.HangPhong.TenHang,
                                 p.SoPhong,
                                 DiemTB = p.ChiTietDatPhongs.Where(ct => ct.DiemDanhGia != null).Average(ct => ct.DiemDanhGia)
                             })
                            .ToList()
                            .Select(x => new
                            {
                                x.MaHang,
                                x.TenHang,
                                x.SoPhong,
                                DiemTB = Math.Round(x.DiemTB ?? 0m, 2, MidpointRounding.AwayFromZero)
                            })
                            .ToList();

            var kq = from x in diemPhong
                     let maxHang = diemPhong.Where(y => y.MaHang == x.MaHang).Max(y => y.DiemTB)
                     where x.DiemTB == maxHang
                     orderby x.MaHang, x.SoPhong
                     select x;

            Console.WriteLine($"{"Mã hạng",-8} | {"Tên hạng phòng",-26} | {"Phòng",-7} | {"Điểm TB cao nhất",16}");
            foreach (var x in kq)
                Console.WriteLine($"{x.MaHang,-8} | {x.TenHang,-26} | {x.SoPhong,-7} | {FmtScore(x.DiemTB),16}");
        }

        // Q27. Dịch vụ mang lại doanh thu cao nhất trong từng nhóm dịch vụ (giữ đồng hạng)
        public static void Q27(SmartStayDataContext db)
        {
            Header("Q27. Dịch vụ có doanh thu cao nhất trong từng nhóm dịch vụ (giữ đồng hạng)");

            var dtDichVu = (from dv in db.DichVus
                            let dt = dv.SuDungDichVus.Sum(sd => (decimal?)(sd.SoLuong * sd.DonGiaChot)) ?? 0m
                            where dt > 0
                            select new
                            {
                                dv.MaNhomDV,
                                dv.NhomDichVu.TenNhomDV,
                                dv.MaDV,
                                dv.TenDV,
                                DoanhThu = dt
                            }).ToList();

            var kq = from x in dtDichVu
                     let maxNhom = dtDichVu.Where(y => y.MaNhomDV == x.MaNhomDV).Max(y => y.DoanhThu)
                     where x.DoanhThu == maxNhom
                     orderby x.MaNhomDV, x.MaDV
                     select x;

            Console.WriteLine($"{"Mã nhóm",-8} | {"Tên nhóm",-22} | {"Mã DV",-6} | {"Tên dịch vụ",-28} | {"Doanh thu",13}");
            foreach (var x in kq)
                Console.WriteLine($"{x.MaNhomDV,-8} | {x.TenNhomDV,-22} | {x.MaDV,-6} | {x.TenDV,-28} | {FmtMoney(x.DoanhThu),13}");
        }

        // Q28. Top 3 dịch vụ bán chạy nhất theo tổng số lượng (giữ đồng hạng ở hạng 3)
        public static void Q28(SmartStayDataContext db)
        {
            Header("Q28. Top 3 mức số lượng dịch vụ bán chạy nhất (giữ đồng hạng)");

            var thongKeDV = (from dv in db.DichVus
                             let tongSL = dv.SuDungDichVus.Sum(sd => (int?)sd.SoLuong) ?? 0
                             let doanhThu = dv.SuDungDichVus.Sum(sd => (decimal?)(sd.SoLuong * sd.DonGiaChot)) ?? 0m
                             where tongSL > 0
                             select new { dv.MaDV, dv.TenDV, tongSL, doanhThu }).ToList();

            var top3MucSL = thongKeDV
                .Select(x => x.tongSL)
                .Distinct()
                .OrderByDescending(sl => sl)
                .Take(3)
                .ToList();

            var kq = thongKeDV
                .Where(x => top3MucSL.Contains(x.tongSL))
                .OrderByDescending(x => x.tongSL)
                .ThenBy(x => x.MaDV);

            Console.WriteLine($"{"Mã DV",-6} | {"Tên dịch vụ",-32} | {"Tổng SL bán",12} | {"Doanh thu DV",15}");
            foreach (var x in kq)
                Console.WriteLine($"{x.MaDV,-6} | {x.TenDV,-32} | {x.tongSL,12} | {FmtMoney(x.doanhThu),15}");
        }

        // Q29. Phép chia quan hệ (Relational Division): Khách VIP đã lưu trú ở TẤT CẢ các hạng phòng
        public static void Q29(SmartStayDataContext db)
        {
            Header("Q29. Phép chia quan hệ: Khách hàng đã lưu trú ở TẤT CẢ các hạng phòng");

            int tongSoHang = db.HangPhongs.Count();

            var kq = from kh in db.KhachHangs
                     where tongSoHang > 0
                     let soHangDaO = kh.DatPhongs
                         .Where(dp => dp.TrangThaiDP == "DANG_LUU_TRU" || dp.TrangThaiDP == "HOAN_TAT")
                         .SelectMany(dp => dp.ChiTietDatPhongs)
                         .Select(ct => ct.Phong.MaHang)
                         .Distinct()
                         .Count()
                     where soHangDaO == tongSoHang
                     orderby kh.MaKH
                     select new { kh.MaKH, kh.HoTen, kh.LoaiKhach, soHangDaO };

            Console.WriteLine($"{"Mã KH",-7} | {"Họ tên khách hàng",-32} | {"Loại khách",-12} | {"Số hạng đã ở",14}");
            foreach (var x in kq)
                Console.WriteLine($"{x.MaKH,-7} | {x.HoTen,-32} | {x.LoaiKhach,-12} | {x.soHangDaO + "/" + tongSoHang,14}");
        }

        // Q30. Báo cáo hiệu suất nhân sự đa vai trò (Lập đơn vs Thu ngân)
        public static void Q30(SmartStayDataContext db)
        {
            Header("Q30. Báo cáo hiệu suất nhân sự đa vai trò (Lập đơn vs Thu ngân)");

            var kq = from nv in db.NhanViens
                     let soDonLap = nv.DatPhongs.Count(dp => dp.TrangThaiDP != "DA_HUY")
                     let soPhieuThu = nv.PhieuThus.Count()
                     let tongTienThu = nv.PhieuThus.Sum(pt => (decimal?)pt.SoTien) ?? 0m
                     orderby tongTienThu descending, nv.MaNV
                     select new { nv.MaNV, nv.HoTen, nv.VaiTro, soDonLap, soPhieuThu, tongTienThu };

            Console.WriteLine($"{"Mã NV",-6} | {"Họ tên nhân viên",-22} | {"Vai trò",-10} | {"Số đơn lập",10} | {"Số phiếu thu",12} | {"Tổng tiền thu",15}");
            foreach (var x in kq)
                Console.WriteLine($"{x.MaNV,-6} | {x.HoTen,-22} | {x.VaiTro,-10} | {x.soDonLap,10} | {x.soPhieuThu,12} | {FmtMoney(x.tongTienThu),15}");
        }
    }
}

