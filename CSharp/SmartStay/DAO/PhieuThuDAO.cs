using System.Collections.Generic;
using System.Linq;

namespace SmartStay.DAO
{
    /// <summary>
    /// Lớp Truy cập Dữ liệu Phiếu thu tài chính (DAO).
    /// </summary>
    public static class PhieuThuDAO
    {
        public static List<PhieuThu> LayTatCa(SmartStayDataContext db) =>
            db.PhieuThus.OrderBy(p => p.SoPhieu).ToList();

        public static List<PhieuThu> LayTatCa()
        {
            using (var db = new SmartStayDataContext(Properties.Settings.Default.SmartStayDBConnectionString))
            {
                return LayTatCa(db);
            }
        }

        public static List<PhieuThu> LayTheoHopDong(SmartStayDataContext db, string maDP) =>
            db.PhieuThus.Where(p => p.MaDP == maDP).OrderBy(p => p.NgayThu).ThenBy(p => p.SoPhieu).ToList();

        public static void ThemMoi(SmartStayDataContext db, PhieuThu phieuThu)
        {
            db.PhieuThus.InsertOnSubmit(phieuThu);
            db.SubmitChanges();
        }
    }
}
