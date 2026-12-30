# CẨM NANG NỘI BỘ CHI TIẾT TỪ A ĐẾN Z — ĐỒ ÁN SMARTSTAY MIS
*(Tài liệu lưu hành nội bộ cho các thành viên trong nhóm — đã cập nhật đồng bộ 100% theo cấu trúc mã nguồn chuẩn dự án cuối kỳ `cotloi / mohinh / ngoaile / DAO / Main` + WinForms + 24 Unit Tests + Báo cáo Word!)*

---

## 1. Bức tranh toàn cảnh: Hệ thống gồm những gì & vì sao cực mạnh?

Dự án của nhóm mình vừa tuân thủ **khớp 100% cách tổ chức gói mã nguồn của bài mẫu dự án cuối kỳ** (`cotloi`, `mohinh` chia 5 phân hệ con, `ngoaile` tách từng file, `DAO` gồm 6 lớp DAO riêng, `Main.cs` / `Main.java` và file báo cáo `BaoCaoSmartStay.docx`), vừa **vượt trội hơn hẳn** nhờ các vũ khí nâng cao:
1. **Kết nối SQL Server thật (`SmartStayDB` — 10 bảng 3NF, 93 bản ghi)** qua LINQ to SQL `.dbml` với **2 cây kế thừa đơn bảng TPH thật** (`KhachHang` → 3 lớp con VÀ `NhanVien` → 3 lớp con) chứ không chỉ dùng `List` tĩnh trong RAM!
2. **Giao diện Đồ họa Desktop `SmartStay.WinForms` 4 Tab** tác nghiệp CRUD sống xuống SQL Server + xem/xuất tờ hóa đơn `GUEST FOLIO` + xuất Excel CSV + nút Reset 93 dòng dữ liệu gốc 1 chạm.
3. **30 câu truy vấn thực chiến sâu** (từ lọc khoảng ngày SARGable, `LEFT ANTI JOIN`, đối soát công nợ đa nhánh, `GROUP BY` thời gian, giữ đồng hạng `MAX` tie-breaking cho tới **Phép chia quan hệ** `Q29` và đối soát nhân sự đa vai trò `Q30`) chạy khớp `269/269` dòng giữa C# LINQ to SQL và Java Stream API.
4. **Bộ 24 Automated Unit Tests (`UT01` → `UT24`)** kiểm định tự động 100% xanh trên cả C# và Java.

> **LƯU Ý TRƯỚC KHI NỘP BÀI:** Các file chính thức để nộp gồm `BaoCaoSmartStay.docx`, `README.md`, `BANG_THIET_KE_HE_THONG.md`, `database/`, `CSharp/`, `Java/`, sơ đồ `.puml/.svg`. File `HUONG_DAN_NOI_BO_CHI_TIET_A_Z.md` này là cẩm nang ôn tập nội bộ cho nhóm — nhớ cất riêng ra Desktop trước khi nén `.zip` nộp nếu muốn giữ làm bí kíp riêng!

---

## 2. Giải phẫu từng thư mục theo cấu trúc mới (C# & Java giống hệt nhau!)

| Thư mục / Package | Vai trò | Các file bên trong (C# & Java đối xứng 1–1) |
| :--- | :--- | :--- |
| **`cotloi/`** | Hợp đồng giao tiếp (Interfaces), Enum, Cấu hình chính sách bất biến, Value Object, Sự kiện | • **Enums:** `LoaiKhachHang`, `TrangThaiDatPhong`, `VaiTroNhanVien`<br>• **Interfaces:** `ICoTheDatPhong` (`CoTheDatPhong`), `ICoTheDoiLich` (`CoTheDoiLich`), `IKiemSoatQuyenTruyCap` (`KiemSoatQuyenTruyCap`), `ILangNgheSuKienDatPhong`, `IBillable`, `ICancellable`<br>• **Policy / Record:** `ChinhSachDatPhong` (số phòng tối đa, giới hạn đổi lịch tối đa 2 lần, giờ Check-in 14:00 / Check-out 12:00)<br>• **Value Object & Event:** `KhoangNgayLuuTru` (nạp chồng toán tử `&`), `SuKienDatPhong` (`BookingStatusChangedEventArgs`), `Result<T>` |
| **`mohinh/khachhang/`** | Cây kế thừa TPH số 1: Khách hàng (4 file riêng) | `KhachHang` (`abstract`) → `KhachVangLai` (`STANDARD`), `KhachThanhVien` (`MEMBER`), `KhachDoanhNghiep` (`CORPORATE`). Đa hình `TinhTyLeGiam(soDem, soPhong)` & `TinhTyLeCocYeuCau()`. |
| **`mohinh/nhanvien/`** | Cây kế thừa TPH số 2: Nhân viên (4 file riêng) | `NhanVien` (`abstract`) → `NvLeTan` (`LE_TAN`), `NvThuNgan` (`THU_NGAN`), `NvQuanLy` (`QUAN_LY`). Đa hình `TinhLuongThang()`, `MoTaChucDanh()`, `CoQuyenPheDuyetDacBiet()`. |
| **`mohinh/phong/`** | Phân hệ Hạng phòng & Phòng vật lý | • `HangPhong`: cài `IKiemSoatQuyenTruyCap` kiểm quyền VIP Lounge Penthouse + **Nested Class** `TieuChuanHangPhong`.<br>• `Phong`: cài `ICoTheDatPhong` (`DuaVaoBaoTri()`, `MoKhoaSanSang()`) + **Nested Class** `ViTriPhong`. |
| **`mohinh/datphong/`** | Phân hệ Hợp đồng Đặt phòng (Aggregate Root) | • `DatPhong`: cài `IBillable`, `ICancellable`, `ICoTheDoiLich` (`DoiLichLuuTruDomain` giới hạn 2 lần), State Machine 5 trạng thái + sự kiện `TrangThaiChanged`.<br>• `ChiTietDatPhong` (`ChamDiemDomain`), `PhieuThu`. |
| **`mohinh/dichvu/`** | Phân hệ Dịch vụ phụ trợ | `NhomDichVu`, `DichVu`, `SuDungDichVu` (`ThanhTien`). |
| **`ngoaile/`** | Cây 7 lớp ngoại lệ nghiệp vụ (mỗi lớp 1 file riêng) | `SmartStayDomainException` (lớp cha) → `PhongKhongKhaDungException` (`BR-02`), `VuotSucChuaPhongException` (`BR-03`), `ViPhamTrangThaiDonException` (`BR-06`), `ThanhToanKhongHopLeException` (`BR-07`), `VuotGioiHanDoiLichException` (`BR-11`), `KhongCoQuyenVipException` (`BR-12`). |
| **`DAO/`** | 6 lớp Data Access Object tách biệt theo phân hệ | `KhachHangDAO`, `NhanVienDAO`, `PhongDAO`, `DatPhongDAO`, `DichVuDAO`, `PhieuThuDAO` (bên C# truy vấn thẳng `SmartStayDataContext` SQL Server; bên Java truy vấn `SmartStayDatabase` 93 bản ghi). |
| **`Data/`** *(riêng C#)* | Sơ đồ O/R Designer `.dbml` | `SmartStay.dbml` & `SmartStay.designer.cs` (ánh xạ `[InheritanceMapping]` tự động cho **cả `KhachHang` lẫn `NhanVien`**!). |
| **`chienluoc/`** | Strategy Pattern mở rộng | `PricingStrategies` (giá thường `x1.0`, mùa cao điểm `x1.2`), `PaymentMethods` (Tiền mặt chặn >20M, Thẻ, VietQR), `CheckoutAndCancelPolicies` (trả trễ 3 bậc, hủy đơn 3 bậc). |
| **`sukien/`** | Multi-cast Observers | `AuditLogObserver` (ghi vết kiểm toán) & `LoyaltyUpgradeObserver` (tự động nâng hạng thẻ `SILVER -> GOLD -> PLATINUM` khi hoàn tất đơn). |
| **`nghiepvu/`** | Điều phối giao dịch & Reset DB | `BookingService` (CRUD lưu SQL Server thật qua DAO + chạy Demo OOP) & `DatabaseResetService` (khôi phục 93 dòng mẫu trong 0.1 giây). |
| **`truyvan/`** | Bộ 30 câu truy vấn | `SmartStayQueries` + `SmartStayQueryCatalog` (C# LINQ to SQL) / `SmartStayStreamQueries` (Java Stream API). |
| **`baocao/`** | Xuất Hóa đơn & Báo cáo | `HotelFolioFormatter` (xuất tờ `GUEST FOLIO .txt`) & `CsvReportExporter<T> where T : class` (xuất Excel CSV UTF-8 BOM). |
| **`kiemthu/`** | Bộ 24 Unit Tests tự động | `SmartStayUnitTests` (`UT01` → `UT24`). |
| **`Main.cs` / `Main.java`** | Điểm khởi chạy chính | Hỗ trợ menu tương tác hoặc tham số `--run-tests`, `--queries-only`, `--all`. |
| **`SmartStay.WinForms/`** | Giao diện Desktop 4 Tab *(C#)* | `MainForm.cs` gọi trực tiếp xuống tầng `nghiepvu`, `DAO`, `truyvan`, `kiemthu` của project lõi `SmartStay`. |

---

## 3. Bảng "Chỉ điểm nhanh" khi Vấn đáp trước Giảng viên

| Câu hỏi của Giảng viên | Mở đúng file này chỉ ngay trên màn hình |
| :--- | :--- |
| *"Đâu là Trừu tượng hóa & Đa hình?"* | Mở `mohinh/khachhang/KhachHang.cs` (`TinhTyLeGiam`, `TinhTyLeCocYeuCau`), `mohinh/nhanvien/NhanVien.cs` (`TinhLuongThang`, `CoQuyenPheDuyetDacBiet`) và `chienluoc/PaymentMethods.cs`. |
| *"Làm sao ánh xạ Kế thừa OOP xuống bảng SQL Server?"* | Mở `Data/SmartStay.dbml` trên Visual Studio 2022: chỉ vào **2 cây kế thừa đơn bảng (TPH)** trên cả bảng `KhachHang` (`LoaiKhach`) và bảng `NhanVien` (`VaiTro`)! Kiểm chứng bằng `UT21` trong `kiemthu/SmartStayUnitTests.cs`. |
| *"Đâu là Đóng gói, Nested Class & Value Object?"* | • Đóng gói `IReadOnlyList`: `mohinh/datphong/DatPhong.cs` (`DanhSachPhongChiDoc`).<br>• Nested Class: `mohinh/phong/HangPhong.cs` (`TieuChuanHangPhong`) và `Phong.cs` (`ViTriPhong`).<br>• Value Object & Nạp chồng toán tử `&`: `cotloi/KhoangNgayLuuTru.cs`. |
| *"Nhóm có tách tầng DAO giống chuẩn kiến trúc không?"* | Mở thư mục `DAO/`: chỉ ra đủ **6 lớp DAO** (`KhachHangDAO`, `NhanVienDAO`, `PhongDAO`, `DatPhongDAO`, `DichVuDAO`, `PhieuThuDAO`) có mặt đồng bộ ở cả C# và Java! |
| *"Ngoại lệ riêng (Custom Exceptions) dùng ở đâu?"* | Mở thư mục `ngoaile/` gồm **7 file ngoại lệ riêng**: thử nhập quá số khách trên Tab 2 WinForms (`VuotSucChuaPhongException`), đổi lịch quá 2 lần (`VuotGioiHanDoiLichException` — `UT17`), hoặc khách lẻ đòi kích hoạt VIP Lounge Penthouse (`KhongCoQuyenVipException` — `UT18`). |
| *"Design Patterns nào được áp dụng?"* | 1. **State Machine:** `mohinh/datphong/DatPhong.cs`<br>2. **Strategy Pattern:** `chienluoc/`<br>3. **Observer / Multi-cast Event:** `sukien/AuditLogObserver.cs` & `LoyaltyUpgradeObserver.cs`<br>4. **DAO & Service Layer:** `DAO/` + `nghiepvu/BookingService.cs` |

---

## 4. Kịch bản Demo 5 Phút Ăn Trọn Điểm Tuyệt Đối

1. **Mở `BaoCaoSmartStay.docx` (30 giây):** Lướt nhanh mục lục 5 chương, bảng phân tích thực thể PK/FK, sơ đồ ERD/UML và bảng đối chiếu 4 cột của 30 câu truy vấn (SQL — C# LINQ — Java Stream).
2. **Mở `CSharp\SmartStay.sln` trong Visual Studio 2022 & nhấn `F5` lên WinForms (3 phút):**
   - **Tab 1:** Bấm chạy các câu đinh `Q02` (đổi ngày lọc động), `Q16` (công nợ đa nhánh), `Q24` (`NULL` an toàn), `Q26` (giữ đồng hạng `9.50`), `Q29` (phép chia quan hệ `KH03` ở đủ `4/4` hạng phòng), `Q30` (nhân viên đa vai trò) → bấm **Xuất CSV**.
   - **Tab 2:** Chọn `KH04` (Doanh nghiệp), cố tình nhập `5` khách vào phòng `P101` để bật hộp thoại bắt ngoại lệ `VuotSucChuaPhongException [BR-03]`, sau đó chỉnh về `2` khách, tích chọn 3 phòng để hưởng thưởng đoàn `14%` và lưu thẳng hợp đồng `DP13` xuống SQL Server.
   - **Tab 3:** Xem trực tiếp tờ hóa đơn **`GUEST FOLIO`**, thử bấm Check-in ngay để thấy **State Machine** chặn đơn chưa cọc, sau đó thu tiền, Check-in, gọi dịch vụ, Check-out trả trễ 14:30 (+30%) và xuất file Folio `.txt`.
   - **Tab 4:** Xem nhật ký `AuditLogObserver` / `LoyaltyUpgradeObserver`, bấm **Khôi phục Dữ liệu Mẫu Gốc (93 bản ghi)** trên góc phải, rồi bấm **Chạy Toàn bộ 24 Unit Tests Tự động** → hiện **`24/24 UNIT TESTS PASSED (100% XANH)`**!
3. **Chạy bản Java đối chiếu (1 phút):** Chạy `Main.java` (`--run-tests` và `--queries-only`) để chứng minh Java cũng đạt **`24/24 TESTS PASSED`** và kết quả 30 câu khớp 100% với C#.

---

## 5. Bí kíp sửa nhanh khi Giảng viên ra đề mở tại bàn chấm

- **Thêm chiến lược giá mới (VD: Giảm 15% mùa thấp điểm):** Mở `CSharp/SmartStay/chienluoc/PricingStrategies.cs`, viết thêm 1 class thực thi `IChinhSachGiaPhong` (6 dòng code, không đụng vào `DatPhong` nhờ Open/Closed Principle!).
- **Đổi công thức giảm giá khách hàng hoặc lương nhân viên:** Mở đúng file lớp con trong `mohinh/khachhang/` hoặc `mohinh/nhanvien/` sửa 1 dòng `override`.
- **Thêm câu truy vấn Q31:** Mở `truyvan/SmartStayQueries.cs` thêm hàm `Q31(SmartStayDataContext db)` + đăng ký thêm 1 dòng vào `truyvan/SmartStayQueryCatalog.cs` → tự động lên cả Console lẫn bảng `DataGridView` của WinForms!
- **Nếu máy mới bật báo lỗi kết nối LocalDB:** Mở Terminal chạy `sqllocaldb start MSSQLLocalDB` là chạy mượt ngay lập tức.
