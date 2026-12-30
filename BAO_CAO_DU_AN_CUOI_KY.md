# BÁO CÁO DỰ ÁN CUỐI KỲ — BỘ MÔN LẬP TRÌNH HƯỚNG ĐỐI TƯỢNG
## ĐỀ TÀI: THIẾT KẾ VÀ PHÁT TRIỂN HỆ THỐNG THÔNG TIN QUẢN LÝ ĐẶT PHÒNG KHÁCH SẠN & DỊCH VỤ LƯU TRÚ (SMARTSTAY MIS)

---

## 1. Giới Thiệu Về Hệ Thống Thông Tin Quản Lý Khách Sạn SmartStay MIS

### 1.1 Bối Cảnh Và Mức Độ Cần Thiết
Hoạt động kinh doanh lưu trú khách sạn hiện đại là sự kết hợp chặt chẽ giữa quản trị quỹ phòng vật lý theo thời gian thực, chính sách định giá linh hoạt theo mùa, chăm sóc phân hạng khách hàng thân thiết/doanh nghiệp, cung ứng dịch vụ phụ trợ (Ẩm thực, Spa, Giặt ủi, Hội nghị) và kiểm soát dòng tiền thu ngân nhiều đợt. Quản lý rời rạc hoặc thiếu chuẩn hóa thường gây ra các sai sót nghiêm trọng như: đặt trùng lịch phòng (*overbooking*), áp sai tỷ lệ chiết khấu và mức đặt cọc theo hạng thẻ khách hàng, thất thoát doanh thu dịch vụ phát sinh tại phòng, hoặc lệch công nợ khi quyết toán trả phòng.

**Hệ thống Thông tin Quản lý Khách sạn SmartStay MIS** được xây dựng nhằm chuẩn hóa toàn diện dữ liệu ở mức **3NF/BCNF** trên **Microsoft SQL Server**, kết hợp mô hình Lập trình Hướng đối tượng (**OOP**) giàu hành vi, kiến trúc **DAO** phân tầng rõ ràng và bộ **30 câu truy vấn phân tích điều hành** triển khai song song bằng **C# LINQ to SQL** và **Java Stream API / Lambdas**.

### 1.2 Các Quy Trình Nghiệp Vụ Cốt Lõi
1. **Quản lý Khách hàng & Đa hình Chính sách Ưu đãi / Đặt cọc (TPH):** Phân lớp khách hàng thành 3 nhóm (`KhachVangLai`, `KhachThanhVien` hạng Silver/Gold/Platinum, `KhachDoanhNghiep` có hợp đồng khung và thưởng đặt đoàn >= 3 phòng). Tự động tính chiết khấu và mức đặt cọc yêu cầu thông qua đa hình OOP.
2. **Quản lý Nhân sự Đa vai trò (TPH):** Phân lớp đội ngũ nhân sự thành `NvLeTan`, `NvThuNgan` và `NvQuanLy` với công thức lương thưởng đa hình và kiểm soát quyền phê duyệt đặc biệt.
3. **Quản lý Quỹ phòng, Kiểm soát Đè lịch & Đặc quyền VIP:** Kiểm tra phòng trống theo quy ước khoảng ngày nửa mở `[Ngày nhận, Ngày trả)` thông qua Value Object `KhoangNgayLuuTru` (nạp chồng toán tử `&`), khóa/mở bảo trì (`ICoTheDatPhong`), kiểm tra sức chứa hạng phòng và xác thực đặc quyền VIP Lounge Penthouse (`IKiemSoatQuyenTruyCap`).
4. **Quản lý Vòng đời Hợp đồng Đặt phòng (State Machine & Đổi lịch):** Kiểm soát chặt 5 trạng thái (`MOI_TAO` → `DA_XAC_NHAN` → `DANG_LUU_TRU` → `HOAN_TAT` / `DA_HUY`), cho phép đổi lịch lưu trú tối đa 2 lần trước khi Check-in (`ICoTheDoiLich`).
5. **Quản lý Dịch vụ Phụ trợ, Thu ngân Đa phương thức & Quyết toán Folio:** Ghi nhận dịch vụ theo từng phòng đang ở, thu tiền qua Tiền mặt (chặn hạn mức > 20 triệu/lần), Thẻ ngân hàng hoặc VietQR, tính phụ thu trả phòng trễ 3 bậc (30%/50%/100%), phí phạt hủy đơn 3 bậc (0%/50%/100%), tự động nâng hạng thẻ thành viên qua **Observer Pattern** và kết xuất tờ hóa đơn **Hotel Guest Folio**.

### 1.3 Phạm Vi Triển Khai Kiến Trúc Hệ Thống
- **Cơ sở dữ liệu:** Microsoft SQL Server (`SmartStayDB` — 10 bảng chuẩn 3NF, 93 bản ghi dữ liệu mẫu bao phủ mọi trường hợp biên).
- **Phiên bản chính C# (.NET Framework 4.7.2 — Visual Studio 2022):** Gồm project lõi & Console (`SmartStay`) kết nối SQL Server qua LINQ to SQL (`.dbml`) ánh xạ trực tiếp **2 cây kế thừa TPH**, và project giao diện đồ họa Desktop 4 Tab (`SmartStay.WinForms`).
- **Phiên bản đối chiếu Java (JDK 17/21):** Tổ chức package đồng nhất 1–1 (`cotloi`, `mohinh`, `ngoaile`, `DAO` + mở rộng), thực thi 30 truy vấn bằng **Java Stream API & Lambdas**, kèm bộ **24 Automated Unit Tests** đạt `100% PASS` trên cả hai ngôn ngữ.

---

## 2. Phân Tích Cơ Sở Dữ Liệu & Lược Đồ ERD

### 2.1 Danh Sách Thực Thể Chi Tiết

| Tên Thực Thể | Khóa Chính | Thuộc Tính Mô Tả | Phân Loại / Kế Thừa OOP |
| :--- | :--- | :--- | :--- |
| **`HangPhong`** | `MaHang` | `TenHang`, `DonGiaDemNiemYet`, `SucChuaToiDa` | Thực thi `IKiemSoatQuyenTruyCap`, chứa Nested Class `TieuChuanHangPhong` |
| **`Phong`** | `SoPhong` | `Tang`, `TrangThaiPhong`, `MaHang (FK)` | Thực thi `ICoTheDatPhong`, chứa Nested Class `ViTriPhong` |
| **`KhachHang`** | `MaKH` | `HoTen`, `CCCD_Passport`, `SoDienThoai`, `LoaiKhach` | Lớp cha trừu tượng TPH (`KhachVangLai`, `KhachThanhVien`, `KhachDoanhNghiep`) |
| **`NhanVien`** | `MaNV` | `HoTen`, `VaiTro`, `DangLamViec` | Lớp cha trừu tượng TPH (`NvLeTan`, `NvThuNgan`, `NvQuanLy`) |
| **`DatPhong`** | `MaDP` | `NgayTao`, `NgayNhanDuKien`, `NgayTraDuKien`, `TienCocYeuCau`, `TyLeGiamGiaChot`, `TrangThaiDP` | Aggregate Root thực thi `IBillable`, `ICancellable`, `ICoTheDoiLich` |
| **`ChiTietDatPhong`** | `MaCTDP` | `SoKhach`, `DonGiaDemChot`, `ThoiDiemCheckIn`, `ThoiDiemCheckOut`, `DiemDanhGia` | Thực thể giao dịch phân giải `N-N` giữa `DatPhong` và `Phong` (`UNIQUE(MaDP, SoPhong)`) |
| **`NhomDichVu`** | `MaNhomDV` | `TenNhomDV` | Danh mục phân nhóm dịch vụ khách sạn (Ẩm thực, Spa, Giặt ủi, Hội nghị) |
| **`DichVu`** | `MaDV` | `TenDV`, `DonViTinh`, `DonGiaNiemYet`, `MaNhomDV (FK)` | Danh mục dịch vụ phụ trợ niêm yết |
| **`SuDungDichVu`** | `MaSD` | `ThoiDiemSuDung`, `SoLuong`, `DonGiaChot` | Phiếu tiêu dùng dịch vụ gắn với `ChiTietDatPhong` và `DichVu` |
| **`PhieuThu`** | `SoPhieu` | `NgayThu`, `SoTien`, `LoaiPhieu`, `PhuongThuc` | Chứng từ thu ngân gắn với `DatPhong` và `NhanVien` thu tiền |

### 2.2 Mối Liên Kết Giữa Các Thực Thể (10 Liên Kết `1 — 0..N`)
- `HangPhong (1) — Phân hạng — (0..N) Phong`: Một hạng phòng có nhiều phòng vật lý.
- `KhachHang (1) — Đứng tên — (0..N) DatPhong`: Một khách hàng có thể đặt nhiều hợp đồng (hoặc chưa đặt hợp đồng nào).
- `NhanVien (1) — Lập đơn — (0..N) DatPhong`: Một nhân viên tạo nhiều hợp đồng đặt phòng.
- `DatPhong (1) — Bao gồm — (1..N) ChiTietDatPhong`: Mỗi hợp đồng đặt một hoặc nhiều phòng cụ thể.
- `Phong (1) — Xuất hiện trong — (0..N) ChiTietDatPhong`: Một phòng được đặt qua nhiều lượt lưu trú khác nhau theo thời gian.
- `NhomDichVu (1) — Phân loại — (0..N) DichVu`: Một nhóm dịch vụ gồm nhiều dịch vụ cụ thể.
- `ChiTietDatPhong (1) — Phát sinh — (0..N) SuDungDichVu`: Một phòng đang ở có thể gọi nhiều lượt dịch vụ.
- `DichVu (1) — Được gọi trong — (0..N) SuDungDichVu`: Một dịch vụ xuất hiện trên nhiều phiếu sử dụng.
- `DatPhong (1) — Thanh toán qua — (0..N) PhieuThu`: Một hợp đồng thanh toán qua nhiều đợt phiếu thu (đặt cọc, thanh toán đợt, quyết toán).
- `NhanVien (1) — Thu tiền — (0..N) PhieuThu`: Một nhân viên thu ngân lập nhiều phiếu thu.

### 2.3 Mô Tả Thực Thể — Khóa Chính, Khóa Ngoại Và Thuộc Tính Phụ Thuộc

| Tên Thực Thể / Lớp | Khóa Chính / Khóa Ngoại (PK / FK) | Thuộc Tính Phụ Thuộc |
| :--- | :--- | :--- |
| **`KhachHang`** *(Bảng gốc TPH)* | `MaKH` (PK) | `HoTen`, `CCCD_Passport (UNIQUE)`, `SoDienThoai`, `LoaiKhach (Discriminator)` |
| **`KhachVangLai`** *(Lớp con TPH)* | Kế thừa `MaKH` (`LoaiKhach = 'STANDARD'`) | Chính sách giảm 3% khi ở >= 5 đêm, cọc 30% |
| **`KhachThanhVien`** *(Lớp con TPH)* | Kế thừa `MaKH` (`LoaiKhach = 'MEMBER'`) | `HangThe` (`SILVER` / `GOLD` / `PLATINUM`) |
| **`KhachDoanhNghiep`** *(Lớp con TPH)* | Kế thừa `MaKH` (`LoaiKhach = 'CORPORATE'`) | `MaSoThueDN`, `TyLeChietKhauHD` (+2% khi đặt đoàn >= 3 phòng) |
| **`NhanVien`** *(Bảng gốc TPH)* | `MaNV` (PK) | `HoTen`, `VaiTro (Discriminator)`, `DangLamViec` |
| **`NvLeTan` / `NvThuNgan` / `NvQuanLy`** | Kế thừa `MaNV` (`LE_TAN`, `THU_NGAN`, `QUAN_LY`) | Đa hình `TinhLuongThang()`, `MoTaChucDanh()`, `CoQuyenPheDuyetDacBiet()` |
| **`HangPhong`** | `MaHang` (PK) | `TenHang`, `DonGiaDemNiemYet`, `SucChuaToiDa` |
| **`Phong`** | `SoPhong` (PK), `MaHang` (FK) | `Tang`, `TrangThaiPhong` (`SAN_SANG` / `BAO_TRI`) |
| **`DatPhong`** | `MaDP` (PK), `MaKH` (FK), `MaNVTao` (FK) | `NgayTao`, `NgayNhanDuKien`, `NgayTraDuKien`, `TienCocYeuCau`, `TyLeGiamGiaChot`, `TrangThaiDP` |
| **`ChiTietDatPhong`** | `MaCTDP` (PK), `MaDP` (FK), `SoPhong` (FK) | `SoKhach`, `DonGiaDemChot`, `ThoiDiemCheckIn`, `ThoiDiemCheckOut`, `DiemDanhGia` |
| **`NhomDichVu`** | `MaNhomDV` (PK) | `TenNhomDV` |
| **`DichVu`** | `MaDV` (PK), `MaNhomDV` (FK) | `TenDV`, `DonViTinh`, `DonGiaNiemYet` |
| **`SuDungDichVu`** | `MaSD` (PK), `MaCTDP` (FK), `MaDV` (FK) | `ThoiDiemSuDung`, `SoLuong`, `DonGiaChot` |
| **`PhieuThu`** | `SoPhieu` (PK), `MaDP` (FK), `MaNVThu` (FK) | `NgayThu`, `SoTien`, `LoaiPhieu`, `PhuongThuc` |

### 2.4 Lược Đồ ERD & Sơ Đồ Kiến Trúc Lớp OOP
- Lược đồ ERD chuẩn 3NF: Xem file vector [ERD_SmartStay.svg](./ERD_SmartStay.svg) (nguồn PlantUML: [ERD_SmartStay.puml](./ERD_SmartStay.puml)).
- Sơ đồ Kiến trúc Lớp OOP & Design Patterns: Xem file vector [UML_OOP_SmartStay.svg](./UML_OOP_SmartStay.svg) (nguồn PlantUML: [UML_OOP_SmartStay.puml](./UML_OOP_SmartStay.puml)).

---

## 3. Mã Nguồn Cấu Trúc Mô Hình Lớp Và Tầng DAO (C# & Java)

### 3.1 Cấu Trúc Thư Mục Mã Nguồn Đồng Bộ (C# & Java)

```text
CSharp/SmartStay/  (tương ứng 1-1 với Java/src/)
├── cotloi/
│   ├── ChinhSachDatPhong.(cs/java)
│   ├── CoTheDatPhong.(cs/java)
│   ├── CoTheDoiLich.(cs/java)
│   ├── HopDongTaiChinh.cs / IBillable.java, ICancellable.java
│   ├── KhoangNgayLuuTru.(cs/java)
│   ├── KiemSoatQuyenTruyCap.(cs/java)
│   ├── LangNgheSuKienDatPhong.(cs/java)
│   ├── LoaiKhachHang.(cs/java)
│   ├── Result.(cs/java)
│   ├── SuKienDatPhong.(cs/java)
│   ├── TrangThaiDatPhong.(cs/java)
│   └── VaiTroNhanVien.(cs/java)
├── mohinh/
│   ├── khachhang/  (KhachHang, KhachVangLai, KhachThanhVien, KhachDoanhNghiep)
│   ├── nhanvien/   (NhanVien, NvLeTan, NvThuNgan, NvQuanLy)
│   ├── phong/      (HangPhong + TieuChuanHangPhong, Phong + ViTriPhong)
│   ├── datphong/   (DatPhong, ChiTietDatPhong, PhieuThu)
│   └── dichvu/     (NhomDichVu, DichVu, SuDungDichVu)
├── ngoaile/
│   ├── SmartStayDomainException.(cs/java)
│   ├── PhongKhongKhaDungException.(cs/java)
│   ├── VuotSucChuaPhongException.(cs/java)
│   ├── ViPhamTrangThaiDonException.(cs/java)
│   ├── ThanhToanKhongHopLeException.(cs/java)
│   ├── VuotGioiHanDoiLichException.(cs/java)
│   └── KhongCoQuyenVipException.(cs/java)
├── DAO/
│   ├── KhachHangDAO.(cs/java)
│   ├── NhanVienDAO.(cs/java)
│   ├── PhongDAO.(cs/java)
│   ├── DatPhongDAO.(cs/java)
│   ├── DichVuDAO.(cs/java)
│   └── PhieuThuDAO.(cs/java)
├── chienluoc/      (PricingStrategies, PaymentMethods, CheckoutAndCancelPolicies)
├── sukien/         (AuditLogObserver, LoyaltyUpgradeObserver)
├── nghiepvu/       (BookingService, DatabaseResetService)
├── truyvan/        (SmartStayQueries, SmartStayQueryCatalog / SmartStayStreamQueries)
├── baocao/         (HotelFolioFormatter, CsvReportExporter<T>)
├── kiemthu/        (SmartStayUnitTests — 24 Automated Unit Tests)
└── Main.(cs/java)  (+ Project giao diện đồ họa CSharp/SmartStay.WinForms/)
```

---

## 4. Tổng Hợp 30 Câu Truy Vấn Nghiệp Vụ (SQL, C# LINQ to SQL & Java Stream API)

Bảng dưới đây đối chiếu toàn bộ 30 câu truy vấn từ cơ bản đến nâng cao trên tập 93 bản ghi chuẩn:

| Câu & Yêu Cầu Nghiệp Vụ | Mô Tả / SQL Tương Đương | Truy Vấn C# LINQ to SQL | Truy Vấn Java Stream API / Lambdas |
| :--- | :--- | :--- | :--- |
| **Q01.** Hợp đồng nhận phòng trong tháng 10/2026 | `SELECT * FROM DatPhong WHERE NgayNhanDuKien >= '2026-10-01' AND NgayNhanDuKien < '2026-11-01' ORDER BY NgayNhanDuKien, MaDP` | `db.DatPhongs.Where(dp => dp.NgayNhanDuKien >= tu && dp.NgayNhanDuKien < den).OrderBy(dp => dp.NgayNhanDuKien).ThenBy(dp => dp.MaDP)` | `s.datPhongs.getAll().stream().filter(dp -> !dp.getNgayNhanDuKien().isBefore(tu) && dp.getNgayNhanDuKien().isBefore(den)).sorted(...)` |
| **Q02.** Tìm phòng trống trong khoảng `[10/10, 13/10)` | `SELECT * FROM Phong p WHERE TrangThaiPhong='SAN_SANG' AND NOT EXISTS (SELECT 1 FROM ChiTietDatPhong ct JOIN DatPhong dp ... WHERE dp.TrangThaiDP<>'DA_HUY' AND dp.NgayNhanDuKien < @Den AND @Tu < dp.NgayTraDuKien)` | `db.Phongs.Where(p => p.TrangThaiPhong == "SAN_SANG" && !p.ChiTietDatPhongs.Any(ct => ct.DatPhong.TrangThaiDP != "DA_HUY" && ct.DatPhong.NgayNhanDuKien < den && tu < ct.DatPhong.NgayTraDuKien))` | `s.phongs.getAll().stream().filter(p -> "SAN_SANG".equals(p.getTrangThaiPhong()) && s.chiTietDatPhongs.getAll().stream().noneMatch(...))` |
| **Q03.** Hồ sơ chi tiết các phòng thuộc hợp đồng `DP05` | `SELECT ct.*, p.Tang, hp.TenHang, kh.HoTen FROM ChiTietDatPhong ct JOIN Phong p ... JOIN HangPhong hp ... WHERE ct.MaDP='DP05'` | `db.ChiTietDatPhongs.Where(ct => ct.MaDP == "DP05").OrderBy(ct => ct.SoPhong).Select(ct => new { ct.SoPhong, ct.Phong.HangPhong.TenHang, ... })` | `dp05.getChiTietPhongs().stream().sorted(Comparator.comparing(ChiTietDatPhong::getSoPhong)).forEach(...)` |
| **Q04.** Sổ thu ngân của hợp đồng `DP05` | `SELECT pt.*, nv.HoTen FROM PhieuThu pt JOIN NhanVien nv ON pt.MaNVThu=nv.MaNV WHERE pt.MaDP='DP05' ORDER BY NgayThu, SoPhieu` | `db.PhieuThus.Where(pt => pt.MaDP == "DP05").OrderBy(pt => pt.NgayThu).ThenBy(pt => pt.SoPhieu)` | `s.phieuThus.getAll().stream().filter(pt -> "DP05".equals(pt.getMaDP())).sorted(Comparator.comparing(PhieuThu::getNgayThu)...)` |
| **Q05.** Tra cứu khách hàng phân lớp `MEMBER` / `CORPORATE` | `SELECT * FROM KhachHang WHERE LoaiKhach IN ('MEMBER','CORPORATE') ORDER BY LoaiKhach, MaKH` | `db.KhachHangs.Where(k => k.LoaiKhach != "STANDARD") /* hoặc OfType<KhachThanhVien>() */` | `s.khachHangs.getAll().stream().filter(k -> !(k instanceof KhachVangLai)).sorted(...)` |
| **Q06.** Phòng sẵn sàng chưa từng có lượt đặt hợp lệ | `SELECT p.* FROM Phong p WHERE TrangThaiPhong='SAN_SANG' AND NOT EXISTS (SELECT 1 FROM ChiTietDatPhong ct JOIN DatPhong dp ... WHERE dp.TrangThaiDP<>'DA_HUY')` | `db.Phongs.Where(p => p.TrangThaiPhong == "SAN_SANG" && !p.ChiTietDatPhongs.Any(ct => ct.DatPhong.TrangThaiDP != "DA_HUY"))` | `s.phongs.getAll().stream().filter(p -> "SAN_SANG".equals(p.getTrangThaiPhong()) && ...noneMatch(...))` |
| **Q07.** Khách hàng đã tạo hồ sơ nhưng chưa đặt đơn nào | `SELECT kh.* FROM KhachHang kh LEFT JOIN DatPhong dp ON kh.MaKH=dp.MaKH WHERE dp.MaDP IS NULL` | `db.KhachHangs.Where(kh => !kh.DatPhongs.Any()).OrderBy(kh => kh.MaKH)` | `s.khachHangs.getAll().stream().filter(kh -> s.datPhongs.getAll().stream().noneMatch(dp -> dp.getMaKH().equals(kh.getMaKH())))` |
| **Q08.** Dịch vụ phụ trợ chưa từng được tiêu dùng | `SELECT dv.* FROM DichVu dv WHERE NOT EXISTS (SELECT 1 FROM SuDungDichVu sd ... WHERE dp.TrangThaiDP<>'DA_HUY')` | `db.DichVus.Where(dv => !dv.SuDungDichVus.Any(sd => sd.ChiTietDatPhong.DatPhong.TrangThaiDP != "DA_HUY"))` | `s.dichVus.getAll().stream().filter(dv -> s.suDungDichVus.getAll().stream().noneMatch(...))` |
| **Q09.** Hợp đồng quá hạn chưa thu đủ tiền cọc yêu cầu | `SELECT * FROM DatPhong dp WHERE TrangThaiDP='MOI_TAO' AND ISNULL(SUM(PhieuThu),0) < TienCocYeuCau` | `db.DatPhongs.Where(dp => dp.TrangThaiDP == "MOI_TAO" && ((decimal?)dp.PhieuThus.Sum(p => (decimal?)p.SoTien) ?? 0m) < dp.TienCocYeuCau)` | `s.datPhongs.getAll().stream().filter(dp -> "MOI_TAO".equals(dp.getTrangThaiDP()) && dp.tinhDaThu() < dp.getTienCocYeuCau())` |
| **Q10.** Cảnh báo các lượt trả phòng trễ sau 12:00 trưa | `SELECT * FROM ChiTietDatPhong WHERE DATEPART(HOUR, ThoiDiemCheckOut)*60 + DATEPART(MINUTE, ThoiDiemCheckOut) > 720` | `db.ChiTietDatPhongs.Where(ct => ct.ThoiDiemCheckOut != null && SqlMethods.DateDiffSecond(ct.DatPhong.NgayTraDuKien.AddHours(12), ct.ThoiDiemCheckOut.Value) > 0)` | `s.chiTietDatPhongs.getAll().stream().filter(ct -> ct.getThoiDiemCheckOut() != null && ct.getThoiDiemCheckOut().isAfter(dp.getNgayTraDuKien().atTime(12,0)))` |
| **Q11.** Thống kê công suất từng hạng phòng (`LEFT JOIN`) | `SELECT hp.MaHang, COUNT(DISTINCT p.SoPhong), COUNT(ct.MaCTDP) FROM HangPhong hp LEFT JOIN Phong p ...` | `db.HangPhongs.Select(hp => new { hp.MaHang, TongPhong = hp.Phongs.Count(), SoLuot = hp.Phongs.SelectMany(p => p.ChiTietDatPhongs).Count(...) })` | `s.hangPhongs.getAll().stream().map(hp -> ...)` |
| **Q12.** Khách hàng thân thiết có từ 2 hợp đồng hợp lệ trở lên | `SELECT kh.MaKH, COUNT(dp.MaDP), COUNT(DISTINCT p.MaHang) FROM KhachHang kh JOIN DatPhong dp ... GROUP BY kh.MaKH HAVING COUNT(dp.MaDP) >= 2` | `db.KhachHangs.Select(kh => new { kh, SoDon = kh.DatPhongs.Count(d => d.TrangThaiDP != "DA_HUY"), ... }).Where(x => x.SoDon >= 2)` | `s.khachHangs.getAll().stream().filter(kh -> validBookings.size() >= 2)...` |
| **Q13.** Thống kê lượng tiêu thụ và doanh thu từng dịch vụ | `SELECT dv.MaDV, COALESCE(SUM(sd.SoLuong),0), COALESCE(SUM(sd.SoLuong*sd.DonGiaChot),0) FROM DichVu dv LEFT JOIN SuDungDichVu sd ...` | `db.DichVus.Select(dv => new { dv.MaDV, TongSL = dv.SuDungDichVus.Where(...).Sum(s => (int?)s.SoLuong) ?? 0, ... })` | `s.dichVus.getAll().stream().map(dv -> ... mapToLong(SuDungDichVu::getThanhTien).sum())` |
| **Q14.** Khối lượng công việc của từng nhân viên (giữ cả NV 0 đơn) | `SELECT nv.MaNV, COUNT(DISTINCT dp.MaDP), COUNT(DISTINCT pt.SoPhieu) FROM NhanVien nv LEFT JOIN ...` | `db.NhanViens.Select(nv => new { nv.MaNV, SoDon = nv.DatPhongs.Count(), SoPhieu = nv.PhieuThus.Count() })` | `s.nhanViens.getAll().stream().map(nv -> ...)` |
| **Q15.** Phân tích tỷ lệ lấp đầy phòng theo từng tầng | `SELECT Tang, COUNT(*), SUM(CASE WHEN TrangThaiPhong='SAN_SANG' THEN 1 ELSE 0 END) FROM Phong GROUP BY Tang` | `db.Phongs.GroupBy(p => p.Tang).Select(g => new { Tang = g.Key, Tong = g.Count(), SanSang = g.Count(x => x.TrangThaiPhong == "SAN_SANG") })` | `s.phongs.getAll().stream().collect(Collectors.groupingBy(Phong::getTang, TreeMap::new, Collectors.toList()))` |
| **Q16.** Bảng đối soát công nợ toàn diện cho các đơn còn nợ | `SELECT dp.MaDP, TienPhong, TienDV, TienGiam, PhaiThu, DaThu, (PhaiThu - DaThu) AS ConNo FROM DatPhong dp ... WHERE ConNo > 0 ORDER BY ConNo DESC` | `db.DatPhongs.Where(dp => dp.TrangThaiDP != "DA_HUY").Select(dp => new { ..., ConNo = PhaiThu - DaThu }).Where(x => x.ConNo > 0).OrderByDescending(x => x.ConNo)` | `s.datPhongs.getAll().stream().filter(dp -> !"DA_HUY".equals(dp.getTrangThaiDP()) && dp.tinhConPhaiThu() > 0).sorted(...)` |
| **Q17.** Hợp đồng đã tất toán đủ 100% qua từ 2 phiếu thu trở lên | `SELECT dp.MaDP, COUNT(pt.SoPhieu), SUM(pt.SoTien) FROM DatPhong dp JOIN PhieuThu pt ... GROUP BY dp.MaDP HAVING COUNT(*)>=2 AND SUM(pt.SoTien)=PhaiThu` | `db.DatPhongs.Where(dp => dp.PhieuThus.Count() >= 2 && DaThu == PhaiThu)` | `s.datPhongs.getAll().stream().filter(dp -> dp.getPhieuThus().size() >= 2 && dp.tinhConPhaiThu() == 0)` |
| **Q18.** Báo cáo thực thu theo từng Năm – Tháng phát sinh | `SELECT YEAR(NgayThu), MONTH(NgayThu), COUNT(*), SUM(SoTien) FROM PhieuThu GROUP BY YEAR(NgayThu), MONTH(NgayThu) ORDER BY 1, 2` | `db.PhieuThus.GroupBy(pt => new { pt.NgayThu.Year, pt.NgayThu.Month }).OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)` | `s.phieuThus.getAll().stream().collect(Collectors.groupingBy(pt -> YearMonth.from(pt.getNgayThu())))` |
| **Q19.** Đối soát dòng tiền theo Phương thức thanh toán | `SELECT PhuongThuc, COUNT(*), SUM(SoTien), SUM(SoTien)*100.0/Total FROM PhieuThu GROUP BY PhuongThuc` | `db.PhieuThus.GroupBy(pt => pt.PhuongThuc).Select(g => new { PhuongThuc = g.Key, SoGD = g.Count(), Tong = g.Sum(x => x.SoTien) })` | `s.phieuThus.getAll().stream().collect(Collectors.groupingBy(PhieuThu::getPhuongThuc))` |
| **Q20.** Doanh thu bình quân mỗi đêm phòng bán được (ADR) theo hạng | `SELECT hp.MaHang, TongTienPhong / NULLIF(TongDemPhong, 0) AS ADR FROM HangPhong hp LEFT JOIN ...` | `db.HangPhongs.Select(hp => new { hp.MaHang, TongDem = ..., TongDoanhThu = ... })` | `s.hangPhongs.getAll().stream().map(hp -> /* tổng tiền phòng / tổng đêm phòng */)` |
| **Q21.** Xếp hạng tổng chi tiêu thực tế của khách hàng (`HOAN_TAT`) | `SELECT kh.MaKH, COALESCE(SUM(PhaiThu), 0) AS ChiTieu FROM KhachHang kh LEFT JOIN DatPhong dp ON ... AND dp.TrangThaiDP='HOAN_TAT' GROUP BY kh.MaKH ORDER BY ChiTieu DESC` | `db.KhachHangs.Select(kh => new { kh.MaKH, ChiTieu = ... }).OrderByDescending(x => x.ChiTieu).ThenBy(x => x.MaKH)` | `s.khachHangs.getAll().stream().sorted(Comparator.comparingLong(chiTieu).reversed().thenComparing(KhachHang::getMaKH))` |
| **Q22.** Tỷ trọng doanh thu từng Nhóm dịch vụ trên toàn khách sạn | `SELECT ndv.MaNhomDV, COALESCE(SUM(sd.SoLuong*sd.DonGiaChot),0) FROM NhomDichVu ndv LEFT JOIN ...` | `db.NhomDichVus.Select(n => new { n.MaNhomDV, DoanhThu = ... }).OrderByDescending(x => x.DoanhThu)` | `s.nhomDichVus.getAll().stream().map(ndv -> ...)` |
| **Q23.** Kiểm toán chênh lệch Giá chốt Snapshot so với Giá niêm yết | `SELECT ct.MaDP, ct.SoPhong, hp.DonGiaDemNiemYet, ct.DonGiaDemChot FROM ChiTietDatPhong ct JOIN Phong p ... WHERE ct.DonGiaDemChot <> hp.DonGiaDemNiemYet` | `db.ChiTietDatPhongs.Where(ct => ct.DatPhong.TrangThaiDP != "DA_HUY" && ct.DonGiaDemChot != ct.Phong.HangPhong.DonGiaDemNiemYet)` | `s.chiTietDatPhongs.getAll().stream().filter(ct -> ct.getDonGiaDemChot() != hp.getDonGiaDemNiemYet())` |
| **Q24.** Điểm đánh giá trung bình theo từng Hạng phòng (giữ `NULL`) | `SELECT hp.MaHang, COUNT(ct.DiemDanhGia), AVG(ct.DiemDanhGia) FROM HangPhong hp LEFT JOIN ... GROUP BY hp.MaHang` | `db.HangPhongs.Select(hp => new { hp.MaHang, SoDG = ..., DiemTB = (decimal?)hp.Phongs.SelectMany(p => p.ChiTietDatPhongs).Average(c => c.DiemDanhGia) })` | `s.hangPhongs.getAll().stream().map(hp -> /* OptionalDouble average -> NULL nếu rỗng */)` |
| **Q25.** Hợp đồng có tiền dịch vụ phụ trợ vượt > 25% tiền phòng | `SELECT dp.MaDP, TienPhong, TienDV FROM DatPhong dp ... WHERE TienDV > 0.25 * TienPhong` | `db.DatPhongs.Where(dp => dp.TrangThaiDP != "DA_HUY" && TienDV > TienPhong * 0.25m)` | `s.datPhongs.getAll().stream().filter(dp -> !"DA_HUY".equals(dp.getTrangThaiDP()) && dp.tinhTienDichVu() * 4 > dp.tinhTienPhong())` |
| **Q26.** Tuyên dương phòng có điểm TB cao nhất mỗi hạng (giữ đồng hạng) | `WITH AvgRoom AS (...) SELECT * FROM AvgRoom r WHERE r.DiemTB = (SELECT MAX(DiemTB) FROM AvgRoom r2 WHERE r2.MaHang = r.MaHang)` | `var roomScores = ...; roomScores.GroupBy(r => r.MaHang).SelectMany(g => { var max = g.Max(x => x.DiemTB); return g.Where(x => x.DiemTB == max); })` | `roomScores.stream().collect(Collectors.groupingBy(MaHang)) -> giữ mọi phòng có diemTB == maxScore` |
| **Q27.** Dịch vụ bán chạy nhất trong từng Nhóm dịch vụ (giữ đồng hạng) | `WITH DvQty AS (...) SELECT * FROM DvQty d WHERE d.TongSL > 0 AND d.TongSL = (SELECT MAX(TongSL) FROM DvQty d2 WHERE d2.MaNhomDV = d.MaNhomDV)` | `dvStats.Where(x => x.TongSL > 0).GroupBy(x => x.MaNhomDV).SelectMany(g => g.Where(x => x.TongSL == g.Max(y => y.TongSL)))` | `dvStats.stream().filter(x -> x.tongSL > 0).collect(groupingBy(MaNhomDV)) -> giữ đồng hạng max` |
| **Q28.** Hợp đồng có giá trị quyết toán cao nhất theo từng phân khúc khách | `WITH OrderVal AS (...) SELECT * FROM OrderVal o WHERE o.PhaiThu = (SELECT MAX(PhaiThu) FROM OrderVal o2 WHERE o2.LoaiKhach = o.LoaiKhach)` | `donHoanTat.GroupBy(x => x.LoaiKhach).SelectMany(g => g.Where(x => x.PhaiThu == g.Max(y => y.PhaiThu)))` | `donHoanTat.stream().collect(groupingBy(LoaiKhach)) -> lọc tất cả đơn đạt max PhaiThu` |
| **Q29.** Khách hàng VIP đã lưu trú đủ **TẤT CẢ** các hạng phòng *(Phép chia quan hệ)* | `SELECT kh.* FROM KhachHang kh WHERE NOT EXISTS (SELECT 1 FROM HangPhong hp WHERE NOT EXISTS (SELECT 1 FROM DatPhong dp JOIN ChiTietDatPhong ct ... WHERE dp.MaKH=kh.MaKH AND p.MaHang=hp.MaHang))` | `int tongHang = db.HangPhongs.Count(); db.KhachHangs.Where(kh => kh.DatPhongs.Where(d => d.TrangThaiDP == "HOAN_TAT" \|\| d.TrangThaiDP == "DANG_LUU_TRU").SelectMany(d => d.ChiTietDatPhongs).Select(c => c.Phong.MaHang).Distinct().Count() == tongHang)` | `int tongHang = s.hangPhongs.getAll().size(); s.khachHangs.getAll().stream().filter(kh -> distinctStayedCategories(kh).size() == tongHang)` |
| **Q30.** Đối soát nhân sự đa vai trò (vừa lập hợp đồng vừa trực tiếp thu tiền) | `SELECT nv.MaNV, SoDonTao, DoanhSoDon, SoPhieuThu, TongTienThu, PhanLoaiVaiTro FROM NhanVien nv LEFT JOIN ...` | `db.NhanViens.Select(nv => new { nv.MaNV, nv.HoTen, nv.VaiTro, SoDon = nv.DatPhongs.Count(), SoPhieu = nv.PhieuThus.Count(), TongThu = ... })` | `s.nhanViens.getAll().stream().map(nv -> /* tổng hợp 2 nhánh DatPhong & PhieuThu */)` |

---

## 5. Kết Luận Và Hướng Phát Triển

Đồ án Cuối kỳ **Hệ thống Thông tin Quản lý Đặt phòng Khách sạn & Dịch vụ Lưu trú (SmartStay MIS)** đã hoàn thành trọn vẹn các mục tiêu học thuật và thực tiễn:
1. Thiết kế lược đồ cơ sở dữ liệu **10 thực thể chuẩn 3NF** chặt chẽ trên **SQL Server**, tích hợp **2 cây kế thừa đơn bảng (TPH)** cho cả `KhachHang` và `NhanVien`.
2. Tổ chức mã nguồn phân tầng đồng bộ (`cotloi`, `mohinh` 5 phân hệ, `ngoaile` 7 lớp ngoại lệ, `DAO` 6 lớp truy cập dữ liệu, cùng các tầng `chienluoc`, `sukien`, `nghiepvu`, `truyvan`, `baocao`, `kiemthu`) trên cả **C#** và **Java**.
3. Xây dựng hoàn chỉnh **Giao diện Đồ họa Desktop `SmartStay.WinForms` 4 Tab**, hỗ trợ CRUD giao dịch thật xuống SQL Server, xuất hóa đơn **Guest Folio**, xuất báo cáo **Excel CSV** và tự động kiểm định qua **24 Automated Unit Tests (`100% PASS`)** cùng **30 câu truy vấn** đối chiếu khớp tuyệt đối giữa hai ngôn ngữ.

**Hướng phát triển tiếp theo:** Mở rộng tầng dịch vụ lên kiến trúc Web API (`ASP.NET Core` / `Spring Boot`), tích hợp thanh toán cổng VietQR Webhook thời gian thực và ứng dụng di động tự Check-in bằng mã QR cho khách lưu trú.
