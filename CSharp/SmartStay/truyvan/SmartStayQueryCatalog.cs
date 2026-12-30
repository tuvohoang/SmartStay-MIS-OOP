using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;

namespace SmartStay.TruyVan
{
    public sealed class QueryDescriptor
    {
        public int SoCau { get; }
        public string Nhom { get; }
        public string TieuDe { get; }
        public string KyThuatCotLoi { get; }

        public QueryDescriptor(int soCau, string nhom, string tieuDe, string kyThuatCotLoi)
        {
            SoCau = soCau;
            Nhom = nhom;
            TieuDe = tieuDe;
            KyThuatCotLoi = kyThuatCotLoi;
        }

        public override string ToString() => $"Q{SoCau:D2} — {TieuDe}";
    }

    /// <summary>
    /// Danh mục Metadata 30 câu truy vấn & Bộ chuyển đổi sang DataTable phục vụ WinForms DataGridView và Xuất CSV.
    /// Đảm bảo dùng chung 100% logic LINQ to SQL đã kiểm chứng của SmartStayQueries (không trùng lặp code).
    /// </summary>
    public static class SmartStayQueryCatalog
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public static IReadOnlyList<QueryDescriptor> DanhSach30Cau { get; } = new List<QueryDescriptor>
        {
            new QueryDescriptor(1,  "Nhóm 1: Lọc & Nối đa bảng", "Hợp đồng nhận phòng trong tháng 10/2026", "Khoảng nửa mở [01/10, 01/11) + OrderBy/ThenBy"),
            new QueryDescriptor(2,  "Nhóm 1: Lọc & Nối đa bảng", "Tra cứu phòng trống theo khoảng ngày [D1, D2)", "Chống giao khoảng: !(NhanCu < D2 && D1 < TraCu)"),
            new QueryDescriptor(3,  "Nhóm 1: Lọc & Nối đa bảng", "Danh sách phòng hạng DLX kèm số lượt đặt hợp lệ", "Nối HangPhong + Count có điều kiện"),
            new QueryDescriptor(4,  "Nhóm 1: Lọc & Nối đa bảng", "Sổ tiêu dùng dịch vụ của hợp đồng DP05", "Nối chuỗi 4 bảng SuDungDV -> ChiTietDP -> DichVu -> NhomDV"),
            new QueryDescriptor(5,  "Nhóm 1: Lọc & Nối đa bảng", "Sổ thu chi tiết của hợp đồng DP05", "Nối PhieuThu -> NhanVien (MaNVThu), sắp NgayThu, SoPhieu"),
            new QueryDescriptor(6,  "Nhóm 2: Anti-join (Chưa phát sinh)", "Phòng vật lý chưa từng có lượt đặt hợp lệ", "Anti-join có điều kiện (!Any đơn != DA_HUY)"),
            new QueryDescriptor(7,  "Nhóm 2: Anti-join (Chưa phát sinh)", "Dịch vụ phụ trợ chưa từng được sử dụng", "Anti-join (!dv.SuDungDichVus.Any())"),
            new QueryDescriptor(8,  "Nhóm 2: Anti-join (Chưa phát sinh)", "Khách hàng đã có hồ sơ nhưng chưa đặt phòng", "Anti-join (!kh.DatPhongs.Any())"),
            new QueryDescriptor(9,  "Nhóm 2: Anti-join (Chưa phát sinh)", "Hợp đồng lưu trú không gọi dịch vụ phụ trợ nào", "Anti-join 2 cấp (!SelectMany(SuDungDichVus).Any())"),
            new QueryDescriptor(10, "Nhóm 2: Anti-join (Chưa phát sinh)", "Hạng phòng không có phòng nào đang bảo trì", "!hp.Phongs.Any(BAO_TRI) + Count()"),
            new QueryDescriptor(11, "Nhóm 3: Giữ 0 & COUNT(DISTINCT)", "Công suất khai thác từng phòng (giữ phòng 0 lượt)", "Left-outer từ Phong + NULL-safe Sum(DateDiffDay)"),
            new QueryDescriptor(12, "Nhóm 3: Giữ 0 & COUNT(DISTINCT)", "Khối lượng đặt phòng & độ đa dạng hạng phòng mỗi khách", "Từ KhachHang + Select(MaHang).Distinct().Count()"),
            new QueryDescriptor(13, "Nhóm 3: Giữ 0 & COUNT(DISTINCT)", "Khách hàng thân thiết (>= 2 hợp đồng hợp lệ)", "Lọc sau tổng hợp (Having >= 2) + sắp 2 cấp"),
            new QueryDescriptor(14, "Nhóm 3: Giữ 0 & COUNT(DISTINCT)", "Các lượt phòng đạt kín hoặc vượt sức chứa tối đa", "So sánh SoKhach >= HangPhong.SucChuaToiDa"),
            new QueryDescriptor(15, "Nhóm 3: Giữ 0 & COUNT(DISTINCT)", "Các lượt trả phòng trễ sau 12:00 trưa ngày trả DK", "DateDiffSecond(NgayTraDuKien, ThoiDiemCheckOut) > 43200"),
            new QueryDescriptor(16, "Nhóm 4: Kế toán & Công nợ", "Bảng đối soát công nợ phải thu theo hợp đồng", "Tổng hợp đa nhánh NULL-safe ((decimal?)x ?? 0m)"),
            new QueryDescriptor(17, "Nhóm 4: Kế toán & Công nợ", "Hợp đồng thanh toán đủ qua nhiều đợt (>= 2 phiếu)", "soPhieu >= 2 && DaThu == TongPhaiThu"),
            new QueryDescriptor(18, "Nhóm 4: Kế toán & Công nợ", "Cảnh báo hợp đồng chưa đóng đủ tiền cọc yêu cầu", "Đối soát TienCocYeuCau > DaThu trên đơn mới/xác nhận"),
            new QueryDescriptor(19, "Nhóm 4: Kế toán & Công nợ", "Báo cáo thực thu hằng tháng (khóa kép Năm - Tháng)", "GroupBy(new { Year, Month }) chỉ hiện tháng có phát sinh"),
            new QueryDescriptor(20, "Nhóm 4: Kế toán & Công nợ", "Cơ cấu dòng tiền theo phương thức thanh toán", "GroupBy(PhuongThuc) + tính tỷ trọng % trên tổng thu"),
            new QueryDescriptor(21, "Nhóm 5: Phân tích TPH & Đánh giá", "Doanh thu & TB đơn hoàn tất theo phân khúc TPH", "GroupBy(LoaiKhach TPH) + Sum + Average"),
            new QueryDescriptor(22, "Nhóm 5: Phân tích TPH & Đánh giá", "Doanh thu dịch vụ theo từng nhóm dịch vụ (giữ nhóm 0)", "Từ NhomDichVu -> SelectMany + NULL-safe Sum"),
            new QueryDescriptor(23, "Nhóm 5: Phân tích TPH & Đánh giá", "Các lượt đặt phòng áp dụng giá mùa cao điểm (> niêm yết)", "So sánh Temporal Snapshot DonGiaDemChot > DonGiaDemNiemYet"),
            new QueryDescriptor(24, "Nhóm 5: Phân tích TPH & Đánh giá", "Điểm đánh giá trung bình theo từng hạng phòng (NULL-safe)", "Average(decimal?) trả NULL cho hạng chưa có đánh giá"),
            new QueryDescriptor(25, "Nhóm 5: Phân tích TPH & Đánh giá", "Khách hàng có tổng chi tiêu hoàn tất >= mức TB hệ thống", "Tổng hợp 2 bước: Sum theo khách -> lọc >= Average toàn cục"),
            new QueryDescriptor(26, "Nhóm 6: Đồng hạng & Phép chia QH", "Phòng có điểm đánh giá TB cao nhất mỗi hạng (giữ đồng hạng)", "Top-1 per group with ties (DiemTB == Max của hạng)"),
            new QueryDescriptor(27, "Nhóm 6: Đồng hạng & Phép chia QH", "Dịch vụ doanh thu cao nhất mỗi nhóm DV (giữ đồng hạng)", "Top-1 per group with ties trên doanh thu dịch vụ"),
            new QueryDescriptor(28, "Nhóm 6: Đồng hạng & Phép chia QH", "Top 3 mức số lượng dịch vụ bán chạy nhất (giữ đồng hạng)", "Distinct().OrderByDescending().Take(3) làm ngưỡng lọc"),
            new QueryDescriptor(29, "Nhóm 6: Đồng hạng & Phép chia QH", "Phép chia quan hệ: Khách VIP đã ở TẤT CẢ các hạng phòng", "Relational Division: SoHangDistinct == TongSoHang"),
            new QueryDescriptor(30, "Nhóm 6: Đồng hạng & Phép chia QH", "Hiệu suất nhân sự đa vai trò (Lập đơn vs Thu ngân)", "Tổng hợp song song 2 FK độc lập (MaNVTao & MaNVThu)")
        };

        /// <summary>
        /// Thực thi câu truy vấn bất kỳ (1..30) và chuyển kết quả thành DataTable chuẩn để gắn trực tiếp lên WinForms DataGridView.
        /// Riêng câu Q02 cho phép truyền khoảng ngày tùy chọn từ DateTimePicker trên giao diện.
        /// </summary>
        public static DataTable ThucThiDataTable(
            SmartStayDataContext db,
            int soCau,
            DateTime? tuNgayQ02,
            DateTime? denNgayQ02,
            out string ghiChuPhu)
        {
            ghiChuPhu = string.Empty;

            if (soCau == 2 && tuNgayQ02.HasValue && denNgayQ02.HasValue && denNgayQ02.Value.Date > tuNgayQ02.Value.Date)
            {
                return ThucThiQ02TuyChonNgay(db, tuNgayQ02.Value.Date, denNgayQ02.Value.Date, out ghiChuPhu);
            }

            string text;
            TextWriter oldOut = Console.Out;
            using (var sw = new StringWriter())
            {
                try
                {
                    Console.SetOut(sw);
                    SmartStayQueries.ChayMotCau(db, soCau);
                }
                finally
                {
                    Console.SetOut(oldOut);
                }
                text = sw.ToString();
            }

            return PhanTichBangTuConsoleText(text, out ghiChuPhu);
        }

        private static DataTable ThucThiQ02TuyChonNgay(SmartStayDataContext db, DateTime tuNgay, DateTime denNgay, out string ghiChu)
        {
            ghiChu = $"Khoảng tra cứu động: [{tuNgay:dd/MM/yyyy} -> {denNgay:dd/MM/yyyy}) ({(denNgay - tuNgay).Days} đêm)";
            var dt = new DataTable();
            dt.Columns.Add("Phòng");
            dt.Columns.Add("Tầng");
            dt.Columns.Add("Hạng phòng");
            dt.Columns.Add("Giá niêm yết");
            dt.Columns.Add("Sức chứa");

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

            foreach (var x in kq)
            {
                dt.Rows.Add(x.SoPhong, x.Tang, x.TenHang, x.DonGiaDemNiemYet.ToString("#,##0", Inv), x.SucChuaToiDa);
            }
            return dt;
        }

        private static DataTable PhanTichBangTuConsoleText(string raw, out string ghiChuPhu)
        {
            ghiChuPhu = string.Empty;
            var dt = new DataTable();
            var lines = raw
                .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                .Select(l => l.Trim())
                .Where(l => !l.StartsWith("===") && !l.StartsWith("---"))
                .ToList();

            // Bỏ dòng tiêu đề Qxx...
            if (lines.Count > 0 && lines[0].StartsWith("Q"))
                lines.RemoveAt(0);

            // Nếu có dòng ghi chú trong ngoặc đơn (VD Q25 mức chi tiêu TB)
            if (lines.Count > 0 && lines[0].StartsWith("("))
            {
                ghiChuPhu = lines[0];
                lines.RemoveAt(0);
            }

            var tableLines = lines.Where(l => l.Contains("|")).ToList();
            if (tableLines.Count == 0) return dt;

            var headers = tableLines[0].Split('|').Select(h => h.Trim()).ToArray();
            foreach (var h in headers)
            {
                dt.Columns.Add(string.IsNullOrEmpty(h) ? "Cột" : h);
            }

            for (int i = 1; i < tableLines.Count; i++)
            {
                var cells = tableLines[i].Split('|').Select(c => c.Trim()).ToArray();
                var row = dt.NewRow();
                for (int c = 0; c < Math.Min(headers.Length, cells.Length); c++)
                {
                    row[c] = cells[c];
                }
                dt.Rows.Add(row);
            }

            return dt;
        }
    }
}

