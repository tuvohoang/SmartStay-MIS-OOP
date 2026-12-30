using System.Collections.Generic;
using System.Linq;

namespace SmartStay.DAO
{
    /// <summary>
    /// Lớp Truy cập Dữ liệu Khách hàng (DAO): hỗ trợ truy xuất đa hình TPH (KhachVangLai, KhachThanhVien, KhachDoanhNghiep).
    /// </summary>
    public static class KhachHangDAO
    {
        public static List<KhachHang> LayTatCa(SmartStayDataContext db) =>
            db.KhachHangs.OrderBy(k => k.MaKH).ToList();

        public static List<KhachHang> LayTatCa()
        {
            using (var db = new SmartStayDataContext(Properties.Settings.Default.SmartStayDBConnectionString))
            {
                return LayTatCa(db);
            }
        }

        public static KhachHang TimTheoMa(SmartStayDataContext db, string maKH) =>
            db.KhachHangs.FirstOrDefault(k => k.MaKH == maKH);

        public static List<KhachVangLai> LayKhachVangLai(SmartStayDataContext db) =>
            db.KhachHangs.OfType<KhachVangLai>().OrderBy(k => k.MaKH).ToList();

        public static List<KhachThanhVien> LayKhachThanhVien(SmartStayDataContext db) =>
            db.KhachHangs.OfType<KhachThanhVien>().OrderBy(k => k.MaKH).ToList();

        public static List<KhachDoanhNghiep> LayKhachDoanhNghiep(SmartStayDataContext db) =>
            db.KhachHangs.OfType<KhachDoanhNghiep>().OrderBy(k => k.MaKH).ToList();
    }
}
