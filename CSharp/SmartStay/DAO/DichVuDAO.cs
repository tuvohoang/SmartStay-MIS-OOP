using System.Collections.Generic;
using System.Linq;

namespace SmartStay.DAO
{
    /// <summary>
    /// Lớp Truy cập Dữ liệu Nhóm Dịch vụ, Dịch vụ & Phiếu Sử dụng Dịch vụ (DAO).
    /// </summary>
    public static class DichVuDAO
    {
        public static List<NhomDichVu> LayTatCaNhomDichVu(SmartStayDataContext db) =>
            db.NhomDichVus.OrderBy(n => n.MaNhomDV).ToList();

        public static List<DichVu> LayTatCaDichVu(SmartStayDataContext db) =>
            db.DichVus.OrderBy(d => d.MaDV).ToList();

        public static List<DichVu> LayTatCaDichVu()
        {
            using (var db = new SmartStayDataContext(Properties.Settings.Default.SmartStayDBConnectionString))
            {
                return LayTatCaDichVu(db);
            }
        }

        public static List<SuDungDichVu> LayTatCaSuDungDichVu(SmartStayDataContext db) =>
            db.SuDungDichVus.OrderBy(s => s.MaSD).ToList();

        public static DichVu TimTheoMa(SmartStayDataContext db, string maDV) =>
            db.DichVus.FirstOrDefault(d => d.MaDV == maDV);

        public static void ThemSuDungDichVu(SmartStayDataContext db, SuDungDichVu phieuSD)
        {
            db.SuDungDichVus.InsertOnSubmit(phieuSD);
            db.SubmitChanges();
        }
    }
}
