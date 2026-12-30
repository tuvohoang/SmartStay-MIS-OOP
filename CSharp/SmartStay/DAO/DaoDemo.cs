using System;
using System.Linq;

namespace SmartStay.DAO
{
    /// <summary>
    /// Lớp Demo CRUD 5 bước trực tiếp trên SQL Server (Create -> Read All -> Read By ID -> Update -> Delete -> LINQ)
    /// phục vụ trình diễn tầng DAO song song với bản Java (tự dọn sạch dữ liệu thử nghiệm sau khi chạy xong).
    /// </summary>
    public static class DaoDemo
    {
        public static void ChayDemo(string connectionString)
        {
            Console.WriteLine();
            Console.WriteLine("==================================================================================");
            Console.WriteLine("   DEMO TẦNG DAO (CRUD 5 BƯỚC TRỰC TIẾP TRÊN SQL SERVER — SmartStayDB)           ");
            Console.WriteLine("==================================================================================");

            using (var db = new SmartStayDataContext(connectionString))
            {
                const string maTest = "P999";

                // Dọn sẵn nếu lần trước bị ngắt ngang
                var cu = db.Phongs.FirstOrDefault(p => p.SoPhong == maTest);
                if (cu != null)
                {
                    db.Phongs.DeleteOnSubmit(cu);
                    db.SubmitChanges();
                }

                // 1. CREATE (INSERT)
                Console.WriteLine("\n[1] CREATE (Insert) — Thêm mới phòng thử nghiệm P999 (Tầng 4, Hạng PEN, SAN_SANG):");
                var phongMoi = new Phong { SoPhong = maTest, Tang = 4, MaHang = "PEN", TrangThaiPhong = "SAN_SANG" };
                db.Phongs.InsertOnSubmit(phongMoi);
                db.SubmitChanges();
                Console.WriteLine("   -> Đã INSERT thành công vào bảng dbo.Phong trên SQL Server.");

                // 2. READ ALL
                var dsAll = PhongDAO.LayTatCaPhong(db);
                Console.WriteLine($"\n[2] READ ALL (PhongDAO.LayTatCaPhong) — Tổng số phòng hiện có trong SQL Server: {dsAll.Count}");
                Console.WriteLine("   -> Danh sách: " + string.Join(", ", dsAll.Select(p => $"{p.SoPhong}({p.TrangThaiPhong})")));

                // 3. READ BY ID
                var timThay = PhongDAO.TimPhong(db, maTest);
                Console.WriteLine($"\n[3] READ BY ID (PhongDAO.TimPhong('{maTest}')):");
                Console.WriteLine($"   -> {timThay.LayThongTinViTri()} | Hạng: {timThay.HangPhong.TenHang} ({timThay.HangPhong.DonGiaDemNiemYet:#,##0} VNĐ/đêm)");

                // 4. UPDATE
                Console.WriteLine($"\n[4] UPDATE — Đưa phòng {maTest} vào trạng thái BAO_TRI qua ICoTheDatPhong:");
                timThay.DuaVaoBaoTri();
                db.SubmitChanges();
                var sauUpdate = PhongDAO.TimPhong(db, maTest);
                Console.WriteLine($"   -> Trạng thái sau UPDATE trong SQL Server: {sauUpdate.SoPhong} = {sauUpdate.TrangThaiPhong} (CoTheDatPhong={sauUpdate.CoTheDatPhong()})");

                // 5. KẾT HỢP LINQ TRÊN KẾT QUẢ TRẢ VỀ TỪ DAO
                var dsBaoTri = PhongDAO.LayTatCaPhong(db).Where(p => !p.CoTheDatPhong()).Select(p => p.SoPhong).ToList();
                Console.WriteLine($"\n[5] TRUY VẤN LINQ TRÊN DANH SÁCH DAO — Các phòng đang BAO_TRI ({dsBaoTri.Count} phòng): {string.Join(", ", dsBaoTri)}");

                // 6. DELETE (Dọn sạch bản ghi thử nghiệm để giữ nguyên 93 dòng dữ liệu mẫu)
                Console.WriteLine($"\n[6] DELETE — Xóa phòng thử nghiệm {maTest} để bảo toàn nguyên trạng 93 bản ghi gốc:");
                db.Phongs.DeleteOnSubmit(sauUpdate);
                db.SubmitChanges();
                Console.WriteLine($"   -> Đã DELETE thành công! Tổng số phòng còn lại trong SQL Server: {PhongDAO.LayTatCaPhong(db).Count} (Khôi phục nguyên bản).");
            }
        }
    }
}
