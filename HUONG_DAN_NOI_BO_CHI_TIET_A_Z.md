# CẨM NANG NỘI BỘ CHI TIẾT TỪ A ĐẾN Z — ĐỒ ÁN SMARTSTAY MIS
*(Tài liệu lưu hành nội bộ cho các thành viên trong nhóm — giải thích cặn kẽ từng file, từng dòng logic ngầm, kịch bản bấm demo trước mặt thầy và cách ứng biến sửa code tại bàn chấm trong 3 phút!)*

---

## MỤC LỤC NHANH CHO NHÓM
1. [Bức tranh toàn cảnh: Hệ thống có mấy phần & nối với nhau thế nào?](#1-bức-tranh-toàn-cảnh-hệ-thống-có-mấy-phần--nối-với-nhau-thế-nào)
2. [Giải phẫu từng file trong dự án (hỏi tới đâu biết mở đúng file đó!)](#2-giải-phẫu-từng-file-trong-dự-án-hỏi-tới-đâu-biết-mở-đúng-file-đó)
3. [Bảng "Chỉ điểm" 12 Tiêu chí ăn điểm OOP Cuối kỳ (File nào? Hàm nào?)](#3-bảng-chỉ-điểm-12-tiêu-chí-ăn-điểm-oop-cuối-kỳ-file-nào-hàm-nào)
4. [Giải thích những chỗ logic "tinh vi" thầy chắc chắn sẽ hỏi](#4-giải-thích-những-chỗ-logic-tinh-vi-thầy-chắc-chắn-sẽ-hỏi)
5. [Kịch bản Bấm Demo WinForms 5 Phút mượt như chuyên gia](#5-kịch-bản-bấm-demo-winforms-5-phút-mượt-như-chuyên-gia)
6. [Bí kíp Ứng biến tại bàn chấm: Thầy bảo thêm đề trực tiếp thì sửa ở đâu?](#6-bí-kíp-ứng-biến-tại-bàn-chấm-thầy-bảo-thêm-đề-trực-tiếp-thì-sửa-ở-đâu)
7. [Xử lý mọi lỗi vặt nhỏ nhặt nhất trên máy Windows trước giờ thi](#7-xử-lý-mọi-lỗi-vặt-nhỏ-nhặt-nhất-trên-máy-windows-trước-giờ-thi)

---

## 1. Bức tranh toàn cảnh: Hệ thống có mấy phần & nối với nhau thế nào?

Hãy nhớ đúng sơ đồ 3 khối này để không bao giờ bị rối:

1. **Khối 1 — SQL Server (`SmartStayDB` trên `(localdb)\MSSQLLocalDB`):**
   - Nằm thật trong SQL Server của máy, tạo từ file `database/SmartStay.sql`.
   - Có **10 bảng** và đúng **93 dòng dữ liệu mẫu gốc**.
2. **Khối 2 — Bản C# Chính (`CSharp/SmartStay.sln` mở bằng Visual Studio 2022):**
   - Bên trong `.sln` này có **2 project dùng chung 1 lõi**:
     - Project **`SmartStay`** (Lõi nghiệp vụ + `.dbml` nối SQL Server + 30 câu LINQ + 20 Unit Tests + Menu Console).
     - Project **`SmartStay.WinForms`** (Giao diện cửa sổ 4 Tab). **Quan trọng:** WinForms **KHÔNG** viết lại logic nghiệp vụ hay truy vấn nào cả — nó gọi thẳng sang các lớp của project `SmartStay`! Nếu thầy hỏi *"Kiến trúc phân tầng của nhóm em là gì?"*, trả lời ngay: *"Tầng UI WinForms và Console hoàn toàn tách rời khỏi tầng Domain/Services/Data; cả hai cùng gọi vào một lõi nghiệp vụ duy nhất."* — câu này cực kỳ ăn điểm!
3. **Khối 3 — Bản Java Đối chiếu (`Java/src/vn/ute/smartstay/...`):**
   - Gồm **42 file `.java`** viết thuần OOP + **Java Stream API** trên bộ dữ liệu 93 bản ghi giống hệt SQL Server.
   - Dùng để chứng minh nhóm nắm vững cả **LINQ (C#)** lẫn **Stream API (Java)**, kết quả 30 câu in ra giống C# đến từng dấu phẩy (`269/269` dòng)!

> **LƯU Ý VÀNG:** File nộp cho thầy là `README.md` và `BANG_THIET_KE_HE_THONG.md`. Còn file `HUONG_DAN_NOI_BO_CHI_TIET_A_Z.md` này là "phao ôn tập nội bộ" của nhóm — trước khi nén `.zip` nộp thầy, nhớ cất file này ra ngoài Desktop nếu muốn giữ riêng cho nhóm!

---

## 2. Giải phẫu từng file trong dự án (hỏi tới đâu biết mở đúng file đó!)

### A. Bên trong `CSharp/SmartStay/` (Project Lõi & Console)
- **`App.config` & `Properties/Settings.Designer.cs`:** Chứa chuỗi kết nối (`ConnectionString`) trỏ tới `(localdb)\MSSQLLocalDB` → database `SmartStayDB`.
- **`Data/SmartStay.dbml` & `Data/SmartStay.designer.cs`:**
  - Nhấp đúp `SmartStay.dbml` trong Visual Studio 2022 sẽ mở sơ đồ 10 bảng.
  - Đặc biệt: Bảng `KhachHang` trong `.dbml` đã được cấu hình **kế thừa đơn bảng (TPH)**: `KhachHang` là lớp trừu tượng (`Abstract`), bên dưới chĩa mũi tên ra 3 lớp con `KhachVangLai` (`STANDARD`), `KhachThanhVien` (`MEMBER`), `KhachDoanhNghiep` (`CORPORATE`).
  - **Cấm kỵ:** Đừng xóa bảng `KhachHang` trên `.dbml` rồi kéo lại từ Server Explorer, vì kéo lại mặc định sẽ mất cấu hình 3 lớp con TPH (nếu lỡ tay thì bấm `Ctrl + Z` hoặc `git checkout`).
- **`Common/Result.cs`:** Struct `Result<T>` gói kết quả thành công (`Ok`) hoặc thất bại (`Fail`) kèm thông báo lỗi.
- **`Common/KhoangNgayLuuTru.cs`:** Value Object gói cặp `[TuNgay, DenNgay)`. Có cài `IEquatable`, `IComparable` và **nạp chồng toán tử `&`** (`khoangA & khoangB` trả về `true` nếu 2 khoảng ngày đè lịch nhau!).
- **`Domain/DomainContracts.cs`:** Chứa 2 interface `IBillable` (tính tiền/công nợ) và `ICancellable` (kiểm tra & hủy đơn), cùng class `BookingStatusChangedEventArgs` cho sự kiện.
- **`Domain/DomainExceptions.cs`:** Cây **5 class ngoại lệ tự định nghĩa** kế thừa từ `Exception`:
  - `SmartStayDomainException` (cha) → `PhongKhongKhaDungException`, `VuotSucChuaPhongException`, `ViPhamTrangThaiDonException`, `ThanhToanKhongHopLeException`.
- **`Domain/KhachHangPolymorphism.cs`:** Viết tiếp (`partial class`) cho 4 lớp `KhachHang`, `KhachVangLai`, `KhachThanhVien`, `KhachDoanhNghiep`. Chứa hàm `abstract TinhTyLeGiam(soDem, soPhong)` và `TinhTyLeCocYeuCau()` được `override` khác nhau ở từng loại khách.
- **`Domain/DatPhongAggregate.cs`:** Trái tim nghiệp vụ của hợp đồng đặt phòng!
  - Cài `IBillable`, `ICancellable`.
  - Chứa `event EventHandler<BookingStatusChangedEventArgs> TrangThaiChanged`.
  - Chứa **State Machine** kiểm soát chặt chuyển trạng thái: `MOI_TAO -> DA_XAC_NHAN -> DANG_LUU_TRU -> HOAN_TAT` (hoặc `DA_HUY`).
  - Chứa toàn bộ công thức tính `SoDem`, `TinhTienPhong()`, `TinhTienDichVu()`, `TinhTienGiam()`, `TinhTongPhaiThu()`, `TinhDaThu()`, `TinhConPhaiThu()`.
- **`Strategies/PricingStrategies.cs`:** **Strategy Pattern** tính giá phòng: `IChinhSachGiaPhong` → `GiaNgayThuongStrategy` (`x1.0`) và `GiaMuaCaoDiemStrategy` (`x1.2`).
- **`Strategies/PaymentMethods.cs`:** Cây kế thừa **Đa hình phương thức thanh toán**: `PhuongThucThanhToan` (`abstract`) → `TienMatPayment` (chặn thu tiền mặt > 20 triệu/lần!), `TheNganHangPayment`, `ChuyenKhoanQRPayment`.
- **`Strategies/CheckoutAndCancelPolicies.cs`:**
  - `ChinhSachTraTreTieuChuan`: Trả phòng trước 12:00 (`0%`), `12:00–15:00` (`+30%`), `15:00–18:00` (`+50%`), sau `18:00` (`+100%`).
  - `ChinhSachHuyDonTheoBac`: Báo hủy trước `>= 7` ngày (phạt `0%`, hoàn đủ cọc), `3–6` ngày (phạt `50%` cọc), `< 3` ngày (phạt `100%` cọc).
- **`Observers/BookingObservers.cs`:** 2 người lắng nghe sự kiện `TrangThaiChanged`:
  - `AuditLogObserver`: Ghi lại lịch sử giờ giấc chuyển trạng thái.
  - `LoyaltyUpgradeObserver`: Hễ thấy đơn chuyển sang `HOAN_TAT` của khách thành viên thì cộng dồn chi tiêu lịch sử — đạt `>= 10 triệu` tự nâng thẻ lên `GOLD`, đạt `>= 20 triệu` tự nâng lên `PLATINUM`!
- **`Reporting/HotelFolioAndExporters.cs`:**
  - `CsvReportExporter<T> where T : class`: Xuất danh sách hoặc `DataTable` ra file `.csv` có BOM UTF-8 (mở bằng Excel tiếng Việt đẹp ngay, không bị chữ tượng hình!).
  - `HotelFolioFormatter`: Vẽ tờ hóa đơn khách sạn `GUEST FOLIO` cực đẹp và xuất ra `Exports/Folio_DPxx.txt`.
- **`Services/BookingService.cs`:** Điều phối kiểm tra phòng trống trên SQL Server và chứa toàn bộ các hàm **CRUD lưu thật xuống SQL Server** (`TaoDatPhongMoiLuuDB`, `ThuTienHopDongLuuDB`, `CheckInHopDongLuuDB`, `GoiDichVuLuuDB`, `TraPhongQuyetToanLuuDB`, `HuyHopDongLuuDB`, `ChamDiemPhongLuuDB`).
- **`Services/DatabaseResetService.cs`:** Cứu tinh khi demo! Gọi 1 phát là xóa sạch dữ liệu thử nghiệm và nạp lại đúng **93 dòng dữ liệu mẫu chuẩn** trong 0.1 giây.
- **`Queries/SmartStayQueries.cs` & `SmartStayQueryCatalog.cs`:**
  - `SmartStayQueries.cs`: Chứa code gốc của **30 câu truy vấn LINQ to SQL (`Q01` → `Q30`)**.
  - `SmartStayQueryCatalog.cs`: Bọc 30 câu đó thành `DataTable` để đổ lên bảng `DataGridView` của WinForms (không phải viết lặp lại 30 câu lần 2!).
- **`Testing/SmartStayUnitTests.cs`:** Bộ **20 Unit Tests tự động (`UT01` → `UT20`)** kiểm tra từ đầu đến cuối.

### B. Bên trong `CSharp/SmartStay.WinForms/` (Giao diện Đồ họa)
- **`MainForm.cs`:** Chứa toàn bộ giao diện 4 Tab viết bằng code C# thuần (`SplitContainer`, `TableLayoutPanel`, `DataGridView`) nên tự co giãn theo mọi màn hình laptop mà không bao giờ bị lệch form Designer!

---

## 3. Bảng "Chỉ điểm" 12 Tiêu chí ăn điểm OOP Cuối kỳ (File nào? Hàm nào?)

Khi thầy hỏi *"Trong bài em chỗ nào thể hiện tính chất X?"*, mở đúng file ở bảng này chỉ thẳng vào màn hình:

| STT | Tiêu chí giám khảo hỏi | Mở file nào? | Chỉ vào đâu & nói gì? |
| :-: | :--- | :--- | :--- |
| 1 | **Trừu tượng hóa (Abstraction)** | `Domain/KhachHangPolymorphism.cs`<br>`Strategies/PaymentMethods.cs` | `abstract partial class KhachHang` có hàm `abstract TinhTyLeGiam(...)`; `abstract class PhuongThucThanhToan` có `KiemTraHopLeRieng(...)`. |
| 2 | **Kế thừa + Ánh xạ xuống SQL (TPH)** | `Data/SmartStay.dbml`<br>`Data/SmartStay.designer.cs` | `[InheritanceMapping]` nối cột `LoaiKhach` trong SQL thành 3 class con `KhachVangLai`, `KhachThanhVien`, `KhachDoanhNghiep`. |
| 3 | **Đa hình (Polymorphism)** | `Domain/DatPhongAggregate.cs` (hàm `ThemPhongDomain`) | Dòng `KhachHang.TinhTyLeGiam(SoDem, ChiTietDatPhongs.Count)` — gọi trên kiểu cha `KhachHang`, lúc chạy tự rẽ nhánh vào công thức của đúng lớp con mà không dùng `if/else` kiểm tra loại khách! |
| 4 | **Đóng gói (Encapsulation)** | `Domain/DatPhongAggregate.cs` | Thuộc tính `DanhSachPhongChiDoc` trả `IReadOnlyList<ChiTietDatPhong>`, không cho code bên ngoài tự ý `.Add()`/`.Clear()` phá vỡ trạng thái đơn. |
| 5 | **Interface** | `Domain/DomainContracts.cs`<br>`Strategies/PricingStrategies.cs` | `DatPhong` thực thi `IBillable`, `ICancellable`; chiến lược giá thực thi `IChinhSachGiaPhong`. |
| 6 | **Nạp chồng toán tử (Operator Overloading)** | `Common/KhoangNgayLuuTru.cs` | `public static bool operator &(KhoangNgayLuuTru a, KhoangNgayLuuTru b)` — viết `khoang1 & khoang2` để kiểm tra đè lịch phòng. |
| 7 | **Cây ngoại lệ riêng (Custom Exceptions)** | `Domain/DomainExceptions.cs` | 4 ngoại lệ con kế thừa `SmartStayDomainException` có mã quy tắc (`BR-02`, `BR-03`, `BR-06`, `BR-07`), được bắt `catch` hiện hộp thoại trên WinForms. |
| 8 | **Delegate & Multi-cast Event (Observer)** | `Domain/DatPhongAggregate.cs`<br>`Observers/BookingObservers.cs` | Sự kiện `TrangThaiChanged` có **2 Observer** cùng đăng ký (`+=`): 1 anh ghi nhật ký Audit, 1 anh tự động nâng hạng thẻ thành viên `SILVER -> GOLD -> PLATINUM` và lưu xuống SQL! |
| 9 | **Strategy Pattern (Open/Closed)** | `Strategies/PricingStrategies.cs`<br>`CheckoutAndCancelPolicies.cs` | Tách riêng thuật toán giá mùa cao điểm, phụ thu trả trễ, phí phạt hủy đơn — muốn thêm chính sách lễ Tết mới chỉ cần tạo class mới, không sửa class `DatPhong`. |
| 10 | **State Machine (Máy trạng thái)** | `Domain/DatPhongAggregate.cs` | Chặn chặt: chưa đủ cọc không cho Check-in; chưa Check-in không cho gọi dịch vụ; còn nợ `> 0` không cho Check-out; đã `HOAN_TAT` không cho Hủy! |
| 11 | **Generics & Ràng buộc kiểu** | `Reporting/HotelFolioAndExporters.cs`<br>`Common/Result.cs` | `IReportExporter<T> where T : class` + `CsvReportExporter<T>` dùng Reflection xuất mọi kiểu đối tượng ra CSV UTF-8; `Result<T>`. |
| 12 | **Unit Testing tự động** | `Testing/SmartStayUnitTests.cs` | 20 kịch bản tự động `UT01..UT20` kiểm chứng cả OOP lẫn truy vấn SQL Server. |

---

## 4. Giải thích những chỗ logic "tinh vi" thầy chắc chắn sẽ hỏi

### Câu hỏi 1: *"Làm sao em kiểm tra phòng trống mà không bị sót trường hợp đè lịch?"*
- **Trả lời:** Em dùng quy ước **khoảng nửa mở `[Ngày nhận, Ngày trả)`** (vì khách cũ trả phòng trưa 12h ngày `10/10`, khách mới nhận phòng chiều 14h ngày `10/10` trên cùng phòng đó là hoàn toàn hợp lệ!).
- Hai khoảng `[NhanCu, TraCu)` và `[NhanMoi, TraMoi)` chỉ giao nhau khi và chỉ khi:
  **`NhanCu < TraMoi` VÀ `NhanMoi < TraCu`**.
- Bằng chứng trong dữ liệu mẫu: Phòng `P101` có đơn `DP06` ở từ `08/10 -> 10/10`. Khi chạy câu **`Q02`** tìm phòng trống từ `10/10 -> 13/10`, điều kiện `10/10 < 10/10` là `False` (không giao nhau), nên **`P101` được nhận diện chính xác là TRỐNG**!

### Câu hỏi 2: *"Tại sao bảng `Phong` có `DonGiaDemNiemYet`, mà bảng `ChiTietDatPhong` lại có thêm `DonGiaDemChot`? Có bị dư thừa dữ liệu (vi phạm 3NF) không?"*
- **Trả lời:** Hoàn toàn **không vi phạm 3NF**!
  - `HangPhong.DonGiaDemNiemYet` là giá bảng hiệu **hiện tại** của khách sạn.
  - `ChiTietDatPhong.DonGiaDemChot` là **giá lịch sử đã chốt trên hợp đồng** tại thời điểm khách đặt (có thể đã nhân `+20%` mùa cao điểm, và giữ cố định mãi mãi). Nếu sang năm khách sạn tăng giá niêm yết mà không có cột `DonGiaDemChot`, toàn bộ hóa đơn năm ngoái sẽ bị nhảy tiền sai hết! Kỹ thuật này gọi là **Temporal Snapshot**.
  - Bằng chứng: Câu **`Q23`** dùng chính độ chênh lệch `DonGiaDemChot - DonGiaDemNiemYet > 0` để thống kê các lượt bán giá mùa cao điểm (`DP11`, `DP05`, `DP03`, `DP12`).

### Câu hỏi 3: *"Tại sao trong LINQ to SQL (Q16, Q17, Q18) chỗ tính `Sum` em cứ phải ép `(decimal?)pt.SoTien ?? 0m`?"*
- **Trả lời:** Trong SQL Server, hàm `SUM()` trên một tập rỗng (ví dụ hợp đồng `DP09` mới tạo chưa đóng tờ phiếu thu nào) sẽ trả về giá trị **`NULL`** chứ không phải `0`. Nếu bên C# nhận bằng kiểu `decimal` không nullable, LINQ to SQL sẽ văng lỗi `InvalidOperationException` ngay lúc chạy! Ép sang `(decimal?)` rồi dùng `?? 0m` giúp SQL dịch thành `COALESCE(SUM(...), 0)` an toàn tuyệt đối.

### Câu hỏi 4: *"Tại sao khách `KH04` (Công ty Sao Việt) ở câu Q12 hiện `Số hạng phòng = 4`, nhưng sang câu Q29 (Khách đã ở TẤT CẢ 4 hạng phòng) lại chỉ có mỗi `KH03` (Lê Hoàng Bách)?"*
- **Trả lời:** Cực kỳ chặt chẽ về nghiệp vụ!
  - Câu **Q12** thống kê các đơn **đã đặt hợp lệ** (`!= DA_HUY`): Công ty `KH04` đã ở 3 hạng ở đơn `DP05` (`HOAN_TAT`) và mới **đặt trước** hạng Penthouse ở đơn `DP11` (`DA_XAC_NHAN` ngày `31/10/2026`, chưa tới ngày nhận phòng!).
  - Còn câu **Q29** hỏi khách **đã thực sự lưu trú** (`DANG_LUU_TRU` hoặc `HOAN_TAT`) đủ tất cả 4 hạng phòng — nên chỉ có duy nhất anh `KH03` (`Lê Hoàng Bách`) đã ở xong `DP01` (`STD, DLX`) và `DP02` (`SUI, PEN`) thỏa mãn `4/4`!

---

## 5. Kịch bản Bấm Demo WinForms 5 Phút mượt như chuyên gia

Khi ngồi trước mặt thầy, mở `CSharp\SmartStay.sln` trong Visual Studio 2022 và bấm **`F5`** để lên cửa sổ **WinForms**:

1. **Phút 1 — Tab 1 (Trung tâm 30 Câu Truy vấn):**
   - Bấm qua vài câu tiêu biểu: **`Q02`** (đổi thử ngày trên 2 ô lịch rồi bấm *Lọc Q02*), **`Q16`** (bảng đối soát công nợ đa nhánh), **`Q24`** (điểm TB có `PEN = NULL`), **`Q26`** (đồng hạng `P201` & `P202` cùng `9.50`), **`Q29`** (phép chia quan hệ `KH03` `4/4`), **`Q30`** (nhân viên đa vai trò).
   - Bấm nút **"Xuất bảng này ra CSV (Excel)"** để thầy thấy tính năng xuất báo cáo Generic.
2. **Phút 2 — Tab 2 (Quầy Lễ tân — Demo Đa hình TPH & Bắt Ngoại lệ OOP):**
   - Chọn khách **`KH04 — Công ty Sao Việt [KhachDoanhNghiep]`**: chỉ vào khung màu xanh lá cho thầy thấy lớp Runtime là `KhachDoanhNghiep`, đặt lẻ 1 phòng giảm `12%`, đặt đoàn `>= 3` phòng tự nhảy lên `14%`!
   - Cố tình chỉnh ô **Số khách mỗi phòng = `5`**, tích chọn phòng `P101` (Standard tối đa 2 khách) → bấm **Tạo & Lưu Hợp Đồng** → hộp thoại **`VuotSucChuaPhongException [BR-03]`** bật lên chặn lại ngay!
   - Chỉnh lại Số khách = `2`, chọn chiến lược **Giá mùa cao điểm (x1.20)**, tích chọn **3 phòng** (`P101`, `P102`, `P203`) → bấm **Tạo & Lưu Hợp Đồng** → tạo thành công hợp đồng **`DP13`** với chiết khấu đoàn `14%` lưu thẳng vào SQL Server!
3. **Phút 3 — Tab 3 (Quầy Thu ngân, State Machine, Folio & Nâng hạng thẻ tự động):**
   - Thầy sẽ thấy **`DP13`** vừa tạo nằm ngay đầu bảng! Bên phải là tờ hóa đơn **`GUEST FOLIO`** tự động tính từng đồng.
   - Cố tình bấm ngay nút **`Check-in Nhận phòng`** khi chưa thu cọc → hộp thoại **`State Machine Guard [BR-06]`** chặn lại vì đơn đang `MOI_TAO` chưa đóng cọc!
   - Để demo **tự động nâng hạng thẻ VIP**, chọn khách **`KH05` (Phạm Quốc Tuấn — đang thẻ `SILVER`, đơn `DP06` đang lưu trú)**:
     - Hoặc trên chính đơn `DP06`: bấm **`Gọi Dịch vụ cho phòng`** → bấm **`Điền bằng Còn nợ`** → bấm **`Lập Phiếu Thu`** → tích chọn **`Trả trễ 14:30 (+30%)`** → bấm **`Check-out Quyết toán`** → bấm **`Chấm điểm phòng (9.5)`** → bấm **`Xuất Hóa đơn Folio (.txt)`**!
4. **Phút 4 — Tab 4 (20 Unit Tests & Sổ Nhật ký Multi-cast Observer):**
   - Mở Tab 4: chỉ xuống khung dưới cùng cho thầy xem **Sổ nhật ký Observer** đã tự động ghi lại toàn bộ các dòng `[AUDIT ...]` và `[LOYALTY UPGRADE ...]` vừa thao tác!
   - Bấm nút **Khôi phục Dữ liệu Mẫu Gốc (93 bản ghi)** trên góc phải trên cùng → xác nhận Yes → bấm **Chạy Toàn bộ 20 Unit Tests Tự động** → hiện **`20/20 UNIT TESTS PASSED (100% XANH)`**!
5. **Phút 5 — Mở nhanh `App.java` bên IDE chạy đối chiếu Java:**
   - Cho thầy thấy bên Java cũng chạy **`20/20 TESTS PASSED`** và **30 câu Stream API ra kết quả y hệt C#**.

---

## 6. Bí kíp Ứng biến tại bàn chấm: Thầy bảo thêm đề trực tiếp thì sửa ở đâu?

Giảng viên chấm đồ án OOP rất hay ra "đề mở tại chỗ" để kiểm tra xem nhóm có tự hiểu code không. Đây là 4 tình huống hay gặp nhất và chỗ sửa chỉ mất **2 phút**:

### Tình huống 1: *"Em thêm cho thầy 1 chiến lược giá mới: Giảm giá Mùa Thấp Điểm giảm 15%!"*
- Mở `CSharp/SmartStay/Strategies/PricingStrategies.cs`, viết thêm đúng 1 class 6 dòng (nhờ Strategy Pattern không cần đụng vào `DatPhong`!):
  ```csharp
  public sealed class GiaMuaThapDiemStrategy : IChinhSachGiaPhong
  {
      public string TenChinhSach => "Giá khuyến mãi mùa thấp điểm (x0.85)";
      public decimal TinhDonGiaDem(decimal giaNiemYet, DateTime ngayNhan, DateTime ngayTra) =>
          Math.Round(giaNiemYet * 0.85m, 0, MidpointRounding.AwayFromZero);
  }
  ```
- Nếu muốn chọn trên WinForms: mở `MainForm.cs`, tìm `_cboStrategyGia.Items.AddRange` thêm 1 dòng tên chiến lược là xong!

### Tình huống 2: *"Em thêm phương thức thanh toán mới là Ví điện tử MoMo (chặn tối đa 50 triệu/lần)!"*
- Mở `CSharp/SmartStay/Strategies/PaymentMethods.cs`, thêm 1 class kế thừa `PhuongThucThanhToan`:
  ```csharp
  public sealed class ViMoMoPayment : PhuongThucThanhToan
  {
      public override string MaPhuongThuc => "QR_CHUYEN_KHOAN"; // hoặc thêm vào CHECK SQL nếu đổi mã mới
      public override string TenHienThi => "Ví điện tử MoMo";
      protected override Result<string> KiemTraHopLeRieng(decimal soTien) =>
          soTien > 50000000m ? Result<string>.Fail("Ví MoMo tối đa 50 triệu/lần.") : Result<string>.Ok("MOMO-OK");
  }
  ```
  *(Lưu ý cực khôn: trong SQL Server cột `PhuongThuc` có ràng buộc `CHECK IN ('TIEN_MAT', 'THE_NGAN_HANG', 'QR_CHUYEN_KHOAN')` — nếu không muốn chạy lại SQL sửa `CHECK`, cứ để `MaPhuongThuc => "QR_CHUYEN_KHOAN"` hoặc vào SQL sửa dòng `CK_PhieuThu_PhuongThuc` thêm `'VI_MOMO'`!).*

### Tình huống 3: *"Đổi quy tắc giảm giá của Khách Vãng Lai: ở từ 3 đêm đã được giảm 5%!"*
- Mở `CSharp/SmartStay/Domain/KhachHangPolymorphism.cs` → lớp `KhachVangLai` → sửa dòng `soDem >= 5 ? 3.0m : 0.0m` thành `soDem >= 3 ? 5.0m : 0.0m`. (Nhớ cập nhật kỳ vọng trong `UT04` của `SmartStayUnitTests.cs` nếu chạy lại Unit Test).

### Tình huống 4: *"Viết thêm Câu truy vấn số 31 tại chỗ!"*
- Mở `CSharp/SmartStay/Queries/SmartStayQueries.cs` → viết thêm hàm `public static void Q31(SmartStayDataContext db)` ở cuối file (copy khung `Header(...)` của `Q30` là nhanh nhất), thêm `case 31: Q31(db); break;` trong `ChayMotCau`, và thêm 1 dòng `new QueryDescriptor(31, ...)` vào `SmartStayQueryCatalog.cs` là **cả Console lẫn WinForms tự động xuất hiện câu `Q31` ngay lập tức**!!

---

## 7. Xử lý mọi lỗi vặt nhỏ nhặt nhất trên máy Windows trước giờ thi

1. **Mới bật máy lên bấm chạy báo lỗi *"Cannot connect to `(localdb)\MSSQLLocalDB`"*:**
   - Do LocalDB tự tắt khi khởi động lại Windows. Chỉ cần mở Terminal gõ:
     `sqllocaldb start MSSQLLocalDB` → chạy lại là ăn ngay 100%.
2. **Đem sang máy phòng lab của trường chưa có database `SmartStayDB`:**
   - Chỉ cần chạy 2 dòng lệnh:
     ```powershell
     sqllocaldb start MSSQLLocalDB
     sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -f 65001 -i "database\SmartStay.sql"
     ```
   - Nếu máy trường dùng SQL Server Express (`.\SQLEXPRESS`): mở `SmartStay.sql` trong SSMS bấm `F5`, rồi mở **2 file `App.config`** (trong `SmartStay` và `SmartStay.WinForms`) sửa `(localdb)\MSSQLLocalDB` thành `.\SQLEXPRESS`.
3. **Cách đổi qua lại giữa chạy WinForms và chạy Console trong Visual Studio 2022:**
   - Mở **Solution Explorer** (bên phải):
     - Muốn chạy cửa sổ đồ họa: Chuột phải **`SmartStay.WinForms`** → **Set as Startup Project** → bấm `F5`.
     - Muốn chạy màn hình đen Console: Chuột phải **`SmartStay`** → **Set as Startup Project** → bấm `Ctrl + F5`.
4. **Lỡ tay thêm/hủy/sửa nhiều đơn làm kết quả 30 câu khác với báo cáo và khác với bản Java:**
   - Bấm nút màu cam **"Khôi phục Dữ liệu Mẫu Gốc (93 bản ghi)"** ngay góc trên bên phải cửa sổ WinForms (hoặc phím `[7]` trên menu Console) → mọi thứ quay về nguyên trạng ban đầu trong tích tắc!
5. **Trước khi nén `.zip` nộp bài:**
   - Bấm Reset DB 1 lần cho sạch.
   - Xóa các thư mục tạm `bin/` và `obj/` (và `Java/bin/`) nếu hệ thống nộp bài của trường giới hạn dung lượng file upload hoặc chặn file `.exe`. Khi thầy mở `.sln` bấm Build là Visual Studio tự sinh lại `bin/obj` trong 1 giây.
