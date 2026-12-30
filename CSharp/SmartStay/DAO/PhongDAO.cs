using System.Collections.Generic;
using System.Linq;

namespace SmartStay.DAO
{
    /// <summary>
    /// Lớp Truy cập Dữ liệu Phòng & Hạng phòng (DAO).
    /// </summary>
    public static class PhongDAO
    {
        public static List<HangPhong> LayTatCaHangPhong(SmartStayDataContext db) =>
            db.HangPhongs.OrderBy(h => h.DonGiaDemNiemYet).ToList();

        public static List<HangPhong> LayTatCaHangPhong()
        {
            using (var db = new SmartStayDataContext(Properties.Settings.Default.SmartStayDBConnectionString))
            {
                return LayTatCaHangPhong(db);
            }
        }

        public static List<Phong> LayTatCaPhong(SmartStayDataContext db) =>
            db.Phongs.OrderBy(p => p.SoPhong).ToList();

        public static List<Phong> LayTatCaPhong()
        {
            using (var db = new SmartStayDataContext(Properties.Settings.Default.SmartStayDBConnectionString))
            {
                return LayTatCaPhong(db);
            }
        }

        public static Phong TimPhong(SmartStayDataContext db, string soPhong) =>
            db.Phongs.FirstOrDefault(p => p.SoPhong == soPhong);
    }
}
