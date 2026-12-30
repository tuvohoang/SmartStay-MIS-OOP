using System.Collections.Generic;
using System.Linq;

namespace SmartStay.DAO
{
    /// <summary>
    /// Lớp Truy cập Dữ liệu Hợp đồng Đặt phòng & Chi tiết Đặt phòng (DAO).
    /// </summary>
    public static class DatPhongDAO
    {
        public static List<DatPhong> LayTatCa(SmartStayDataContext db) =>
            db.DatPhongs.OrderBy(d => d.MaDP).ToList();

        public static List<DatPhong> LayTatCa()
        {
            using (var db = new SmartStayDataContext(Properties.Settings.Default.SmartStayDBConnectionString))
            {
                return LayTatCa(db);
            }
        }

        public static List<ChiTietDatPhong> LayTatCaChiTiet(SmartStayDataContext db) =>
            db.ChiTietDatPhongs.OrderBy(c => c.MaCTDP).ToList();

        public static DatPhong TimTheoMa(SmartStayDataContext db, string maDP) =>
            db.DatPhongs.FirstOrDefault(d => d.MaDP == maDP);

        public static void ThemMoi(SmartStayDataContext db, DatPhong hopDong)
        {
            db.DatPhongs.InsertOnSubmit(hopDong);
            db.SubmitChanges();
        }
    }
}
