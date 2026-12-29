using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using SmartStay.Strategies;

namespace SmartStay.Reporting
{
    /// <summary>
    /// Generic Interface xuất báo cáo với ràng buộc kiểu (Generic Type Constraint where T : class).
    /// </summary>
    public interface IReportExporter<T> where T : class
    {
        string DinhDang { get; }
        string XuatRaFile(IEnumerable<T> danhSach, string duongDanFile);
    }

    /// <summary>
    /// Trình xuất dữ liệu Generic sang CSV chuẩn UTF-8 BOM (mở trực tiếp bằng Microsoft Excel không lỗi tiếng Việt).
    /// </summary>
    public sealed class CsvReportExporter<T> : IReportExporter<T> where T : class
    {
        public string DinhDang => "CSV (UTF-8 with BOM)";

        public string XuatRaFile(IEnumerable<T> danhSach, string duongDanFile)
        {
            if (danhSach == null) throw new ArgumentNullException(nameof(danhSach));

            string thuMuc = Path.GetDirectoryName(duongDanFile);
            if (!string.IsNullOrEmpty(thuMuc)) Directory.CreateDirectory(thuMuc);

            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", props.Select(p => EscapeCsv(p.Name))));

            foreach (var item in danhSach)
            {
                var vals = props.Select(p =>
                {
                    object v = p.GetValue(item, null);
                    if (v == null) return "";
                    if (v is DateTime dt) return EscapeCsv(dt.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture));
                    if (v is decimal dec) return EscapeCsv(dec.ToString("0.##", CultureInfo.InvariantCulture));
                    return EscapeCsv(v.ToString());
                });
                sb.AppendLine(string.Join(",", vals));
            }

            File.WriteAllText(duongDanFile, sb.ToString(), new UTF8Encoding(true));
            return Path.GetFullPath(duongDanFile);
        }

        public static string XuatDataTableRaCsv(DataTable table, string duongDanFile)
        {
            string thuMuc = Path.GetDirectoryName(duongDanFile);
            if (!string.IsNullOrEmpty(thuMuc)) Directory.CreateDirectory(thuMuc);

            var sb = new StringBuilder();
            var cols = table.Columns.Cast<DataColumn>().ToList();
            sb.AppendLine(string.Join(",", cols.Select(c => EscapeCsv(c.ColumnName))));

            foreach (DataRow row in table.Rows)
            {
                sb.AppendLine(string.Join(",", cols.Select(c =>
                {
                    object v = row[c];
                    return v == null || v == DBNull.Value ? "" : EscapeCsv(v.ToString());
                })));
            }

            File.WriteAllText(duongDanFile, sb.ToString(), new UTF8Encoding(true));
            return Path.GetFullPath(duongDanFile);
        }

        private static string EscapeCsv(string input)
        {
            if (string.IsNullOrEmpty(input)) return "";
            if (input.Contains(",") || input.Contains("\"") || input.Contains("\n") || input.Contains("\r"))
            {
                return "\"" + input.Replace("\"", "\"\"") + "\"";
            }
            return input;
        }
    }

    /// <summary>
    /// Trình kết xuất Hóa đơn Quyết toán Khách sạn chi tiết (Hotel Guest Folio).
    /// </summary>
    public static class HotelFolioFormatter
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        private static string Money(decimal v) => v.ToString("#,##0", Inv);

        public static string TaoBanInFolio(DatPhong dp, IChinhSachPhuThuTraTre latePolicy = null)
        {
            latePolicy = latePolicy ?? new ChinhSachTraTreTieuChuan();
            var sb = new StringBuilder();
            string tenKH = dp.KhachHang != null ? dp.KhachHang.HoTen : dp.MaKH;
            string hangKH = dp.KhachHang != null ? dp.KhachHang.MoTaPhanHang() : "N/A";

            sb.AppendLine("==========================================================================");
            sb.AppendLine("                 SMARTSTAY BOUTIQUE HOTEL — GUEST FOLIO                   ");
            sb.AppendLine("==========================================================================");
            sb.AppendLine($"Mã hợp đồng : {dp.MaDP,-18} | Trạng thái : {dp.TrangThaiDP}");
            sb.AppendLine($"Khách hàng  : {tenKH}");
            sb.AppendLine($"Phân hạng   : {hangKH}");
            sb.AppendLine($"Lưu trú     : {dp.NgayNhanDuKien:dd/MM/yyyy} -> {dp.NgayTraDuKien:dd/MM/yyyy} ({dp.SoDem} đêm)");
            sb.AppendLine("--------------------------------------------------------------------------");
            sb.AppendLine("1. CHI TIẾT TIỀN PHÒNG:");

            DateTime? maxCheckOut = null;
            decimal tongMotDem = 0m;
            foreach (var ct in dp.ChiTietDatPhongs.OrderBy(c => c.SoPhong))
            {
                decimal thanhTienPhong = ct.DonGiaDemChot * dp.SoDem;
                tongMotDem += ct.DonGiaDemChot;
                if (ct.ThoiDiemCheckOut.HasValue && (!maxCheckOut.HasValue || ct.ThoiDiemCheckOut > maxCheckOut))
                    maxCheckOut = ct.ThoiDiemCheckOut;

                string diemStr = ct.DiemDanhGia.HasValue ? $" | Đánh giá: {ct.DiemDanhGia.Value.ToString("0.0", Inv)}/10" : "";
                sb.AppendLine($"   • Phòng {ct.SoPhong,-5} ({ct.SoKhach} khách) : {Money(ct.DonGiaDemChot),11} x {dp.SoDem} đêm = {Money(thanhTienPhong),13} VNĐ{diemStr}");
            }

            sb.AppendLine("--------------------------------------------------------------------------");
            sb.AppendLine("2. DỊCH VỤ PHỤ TRỢ ĐÃ SỬ DỤNG:");
            var dsDV = dp.ChiTietDatPhongs.SelectMany(c => c.SuDungDichVus.Select(sd => new { c.SoPhong, sd })).OrderBy(x => x.sd.ThoiDiemSuDung).ToList();
            if (!dsDV.Any())
            {
                sb.AppendLine("   (Không phát sinh dịch vụ phụ trợ)");
            }
            else
            {
                foreach (var item in dsDV)
                {
                    string tenDV = item.sd.DichVu != null ? item.sd.DichVu.TenDV : item.sd.MaDV;
                    sb.AppendLine($"   • [{item.SoPhong}] {tenDV,-26} : {item.sd.SoLuong,2} x {Money(item.sd.DonGiaChot),10} = {Money(item.sd.ThanhTien),13} VNĐ");
                }
            }

            decimal phuThuTre = maxCheckOut.HasValue
                ? latePolicy.TinhPhuThuTraTre(dp.NgayTraDuKien, maxCheckOut.Value, tongMotDem)
                : 0m;

            sb.AppendLine("--------------------------------------------------------------------------");
            sb.AppendLine("3. LỊCH SỬ PHIẾU THU:");
            if (!dp.PhieuThus.Any())
            {
                sb.AppendLine("   (Chưa có phiếu thu nào)");
            }
            else
            {
                foreach (var pt in dp.PhieuThus.OrderBy(p => p.NgayThu).ThenBy(p => p.SoPhieu))
                {
                    sb.AppendLine($"   • {pt.SoPhieu,-7} | {pt.NgayThu:dd/MM/yyyy HH:mm} | {pt.LoaiPhieu,-15} | {pt.PhuongThuc,-16} | {Money(pt.SoTien),12} VNĐ");
                }
            }

            sb.AppendLine("--------------------------------------------------------------------------");
            sb.AppendLine($"   Tổng tiền phòng                    : {Money(dp.TinhTienPhong()),15} VNĐ");
            sb.AppendLine($"   Tổng tiền dịch vụ                  : {Money(dp.TinhTienDichVu()),15} VNĐ");
            sb.AppendLine($"   Chiết khấu ({dp.TyLeGiamGiaChot.ToString("0.##", Inv) + "%",-6})                : -{Money(dp.TinhTienGiam()),14} VNĐ");
            sb.AppendLine($"   Tổng phải thu hợp đồng             : {Money(dp.TinhTongPhaiThu()),15} VNĐ");
            if (phuThuTre > 0)
            {
                string dienGiaiTre = latePolicy.DienGiaiMucPhuThu(dp.NgayTraDuKien, maxCheckOut.Value);
                sb.AppendLine($"   Phụ thu trả trễ tham chiếu         : +{Money(phuThuTre),14} VNĐ ({dienGiaiTre})");
            }
            sb.AppendLine($"   Tổng đã thu                        : {Money(dp.TinhDaThu()),15} VNĐ");
            sb.AppendLine($"   CÒN PHẢI THU (CÔNG NỢ HỢP ĐỒNG)    : {Money(dp.TinhConPhaiThu()),15} VNĐ");
            sb.AppendLine("==========================================================================");
            return sb.ToString();
        }

        public static string LuuFolioRaFile(DatPhong dp, string thuMucXuat)
        {
            Directory.CreateDirectory(thuMucXuat);
            string path = Path.Combine(thuMucXuat, $"Folio_{dp.MaDP}.txt");
            File.WriteAllText(path, TaoBanInFolio(dp), new UTF8Encoding(true));
            return Path.GetFullPath(path);
        }
    }
}
