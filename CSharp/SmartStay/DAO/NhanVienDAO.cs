using System.Collections.Generic;
using System.Linq;

namespace SmartStay.DAO
{
    /// <summary>
    /// Lớp Truy cập Dữ liệu Nhân viên (DAO): hỗ trợ truy xuất đa hình TPH (NvLeTan, NvThuNgan, NvQuanLy).
    /// </summary>
    public static class NhanVienDAO
    {
        public static List<NhanVien> LayTatCa(SmartStayDataContext db) =>
            db.NhanViens.OrderBy(n => n.MaNV).ToList();

        public static List<NhanVien> LayTatCa()
        {
            using (var db = new SmartStayDataContext(Properties.Settings.Default.SmartStayDBConnectionString))
            {
                return LayTatCa(db);
            }
        }

        public static NhanVien TimTheoMa(SmartStayDataContext db, string maNV) =>
            db.NhanViens.FirstOrDefault(n => n.MaNV == maNV);

        public static List<NvLeTan> LayNhanVienLeTan(SmartStayDataContext db) =>
            db.NhanViens.OfType<NvLeTan>().OrderBy(n => n.MaNV).ToList();

        public static List<NvThuNgan> LayNhanVienThuNgan(SmartStayDataContext db) =>
            db.NhanViens.OfType<NvThuNgan>().OrderBy(n => n.MaNV).ToList();

        public static List<NvQuanLy> LayNhanVienQuanLy(SmartStayDataContext db) =>
            db.NhanViens.OfType<NvQuanLy>().OrderBy(n => n.MaNV).ToList();
    }
}
