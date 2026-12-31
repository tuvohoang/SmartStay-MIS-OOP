# KỊCH BẢN THUYẾT TRÌNH VIDEO BÁO CÁO ĐỒ ÁN CUỐI KỲ — SMARTSTAY MIS
*(Xây dựng theo đúng cấu trúc 6 phần, nhịp dẫn trực quan và phong cách đối chiếu song song 2 cửa sổ **Java (IntelliJ IDEA — Trái)** & **C# (Visual Studio 2022 — Phải)** của video mẫu `videobaocaoSkyBooking.mp4` — thời lượng chuẩn: **22–25 phút**.)*

---

## 0. CHUẨN BỊ MÀN HÌNH & PHÂN CÔNG TRƯỚC KHI BẤM QUAY

### Bố trí màn hình (chuẩn 16:9 — 1080p hoặc 1440p)
1. **Khởi động trước SQL Server LocalDB:** Chạy `sqllocaldb start MSSQLLocalDB` và bấm Reset DB (`35` trên Console hoặc nút màu cam trên WinForms) để đảm bảo `SmartStayDB` ở đúng **93 bản ghi chuẩn**.
2. **Cửa sổ 1 (Dùng cho Phần 1 & 2):** Mở sẵn [BANG_THIET_KE_HE_THONG.md](./BANG_THIET_KE_HE_THONG.md) và [ERD_SmartStay.svg](./ERD_SmartStay.svg) / [UML_OOP_SmartStay.svg](./UML_OOP_SmartStay.svg) trên VS Code hoặc trình duyệt.
3. **Cửa sổ 2 — Chia đôi màn hình 50/50 (Dùng cho Phần 3, 4, 5, 6):**
   - **Nửa bên TRÁI:** **IntelliJ IDEA** mở thư mục `Java/`, mở sẵn cây thư mục `src/` (`dao`, `enums`, `interfaces`, `model`, `observer`, `query`, `exceptions`, `strategies`, `services`, `reporting`, `testing`, `Main.java`) và tab `query/TruyVan.java`.
   - **Nửa bên PHẢI:** **Visual Studio 2022** mở `CSharp\SmartStay.sln`, mở sẵn **Solution Explorer**, tab `query\TruyVan.cs` và tab `Data\SmartStay.dbml`.
4. **Cài đặt cỡ chữ code:** Phóng to font IDE lên `13pt–14pt` (giống SkyBooking zoom `118%`) để giảng viên đọc rõ từng dòng Lambda và LINQ.
5. **Gợi ý chia vai (linh hoạt 1–3 thành viên):**
   - **Thành viên A:** Phần 1 (Giới thiệu & Hiện trạng) + Phần 2 (5 bước phân tích ERD) + Phần 5 cụm `Q01–Q10`.
   - **Thành viên B:** Phần 3 (7 bước xây dựng Project OOP) + Phần 4 (Cấu trúc 2 ngôn ngữ, Demo DAO CRUD 5 bước & WinForms 4 Tab) + Phần 5 cụm `Q11–Q20`.
   - **Thành viên C:** Phần 5 cụm `Q21–Q30` + Phần 6 (Tổng kết & Lời cảm ơn).

---

## PHẦN 1: GIỚI THIỆU ĐỀ TÀI & KHẢO SÁT HIỆN TRẠNG (00:00 – 03:00)
**[Trên màn hình]:** Mở trang đầu [BAO_CAO_DU_AN_CUOI_KY.md](./BAO_CAO_DU_AN_CUOI_KY.md) hoặc [README.md](./README.md).

> **Lời thoại (Thành viên A):**
> "Dạ em xin chào thầy ạ. Hôm nay nhóm em xin phép trình bày video báo cáo đồ án cuối kỳ môn Lập trình Hướng đối tượng với đề tài: **Hệ thống Thông tin Quản lý Đặt phòng Khách sạn và Dịch vụ Lưu trú — SmartStay MIS**.
>
> Bài thuyết trình của nhóm em gồm **6 phần chính**:
> 1. Giới thiệu đề tài và khảo sát hiện trạng nghiệp vụ khách sạn.
> 2. 5 bước phân tích từ yêu cầu nghiệp vụ để xây dựng lược đồ ERD chuẩn 3NF.
> 3. Các bước thiết kế và xây dựng project hướng đối tượng đồng bộ trên cả C# và Java.
> 4. Trình bày cấu trúc mã nguồn song song giữa hai ngôn ngữ, chạy **Demo tầng DAO CRUD** trực tiếp trên SQL Server và giới thiệu nhanh **Giao diện Desktop WinForms 4 Tab**.
> 5. Chạy đối chiếu song song **30 câu truy vấn** bằng Java Stream API/Lambda và C# LINQ to SQL.
> 6. Tổng kết dự án.
>
> Về bối cảnh thực tế, trong vận hành một khách sạn boutique, công việc quản lý gồm **6 quy trình cốt lõi** gắn chặt với nhau:
> - **Thứ nhất:** Quản lý danh mục hạng phòng và trạng thái từng phòng vật lý (sẵn sàng hay đang bảo trì).
> - **Thứ hai:** Phân loại khách hàng theo 3 phân khúc khác nhau — khách vãng lai, khách thành viên (Silver, Gold, Platinum) và khách doanh nghiệp có hợp đồng khung — mỗi phân khúc áp dụng tỷ lệ chiết khấu và mức đặt cọc khác nhau.
> - **Thứ ba:** Quản lý đội ngũ nhân sự theo 3 vai trò lễ tân, thu ngân và quản lý điều hành.
> - **Thứ tư:** Tiếp nhận đặt phòng, kiểm tra phòng trống theo khoảng ngày để tuyệt đối tránh đặt trùng lịch (*overbooking*), đồng thời chốt đơn giá lịch sử theo mùa.
> - **Thứ năm:** Quản lý vòng đời hợp đồng từ lúc mới tạo, đặt cọc xác nhận, nhận phòng Check-in, phát sinh dịch vụ phụ trợ (Ẩm thực, Spa, Giặt ủi, Hội nghị) cho đến quyết toán trả phòng Check-out hoặc hủy đơn.
> - **Thứ sáu:** Ghi nhận dòng tiền thu ngân nhiều đợt, đối soát công nợ và chấm điểm đánh giá chất lượng phòng.
>
> Nhóm em đã khảo sát quy trình thực tế qua tài liệu nghiệp vụ khách sạn và các hệ thống quản lý lưu trú phổ biến để rút trích 12 quy tắc nghiệp vụ cốt lõi trước khi bước vào phân tích dữ liệu."

---

## PHẦN 2: 5 BƯỚC PHÂN TÍCH ĐỂ RA LƯỢC ĐỒ ERD CHUẨN 3NF (03:00 – 07:00)
**[Trên màn hình]:** Mở [BANG_THIET_KE_HE_THONG.md](./BANG_THIET_KE_HE_THONG.md) (mục thực thể & liên kết), sau đó chuyển sang [ERD_SmartStay.svg](./ERD_SmartStay.svg) phóng to rõ các bảng và đường nối.

> **Lời thoại (Thành viên A):**
> "Để thiết kế cơ sở dữ liệu chặt chẽ, nhóm em thực hiện theo đúng **5 bước phân tích chuẩn**:
>
> - **Bước 1 — Xác định Thực thể và Enum:** Từ mô tả 6 quy trình trên, nhóm em rút trích được **10 thực thể dữ liệu** (`HangPhong`, `Phong`, `KhachHang`, `NhanVien`, `DatPhong`, `ChiTietDatPhong`, `NhomDichVu`, `DichVu`, `SuDungDichVu`, `PhieuThu`) và **3 tập Enum** cốt lõi (`LoaiKhachHang`, `TrangThaiDatPhong`, `VaiTroNhanVien`).
> - **Bước 2 — Xác định Khóa chính (PK) và Thuộc tính mô tả:** Mỗi thực thể đều có mã định danh duy nhất không trùng lặp (`MaHang`, `SoPhong`, `MaKH`, `MaNV`, `MaDP`, `MaCTDP`, `MaNhomDV`, `MaDV`, `MaSD`, `SoPhieu`). Đặc biệt, bảng `KhachHang` thiết kế theo mô hình **kế thừa đơn bảng TPH** với cột phân biệt `LoaiKhach` và ràng buộc `CK_KhachHang_TPH` để đảm bảo mỗi phân khúc chỉ mang đúng thuộc tính riêng của nó; tương tự bảng `NhanVien` phân lớp theo cột `VaiTro`.
> - **Bước 3 — Xác định Mối liên kết và Bản số:** Toàn bộ hệ thống có đúng **10 mối liên kết `1 — 0..N`**. Hai quan hệ nhiều–nhiều phức tạp đã được tách triệt để sang 2 bảng trung gian chuẩn 3NF:
>   - `ChiTietDatPhong` giải quyết quan hệ `N–N` giữa `DatPhong` và `Phong`, có ràng buộc `UNIQUE(MaDP, SoPhong)` để một phòng không bị ghi trùng 2 dòng trong cùng 1 hợp đồng.
>   - `SuDungDichVu` giải quyết quan hệ `N–N` giữa `ChiTietDatPhong` và `DichVu`.
> - **Bước 4 — Xác định Phụ thuộc hàm và Ràng buộc nghiệp vụ quan trọng:** Nhóm em áp dụng 3 nguyên tắc quan trọng:
>   1. **Khoảng ngày nửa mở `[NgayNhan, NgayTra)`:** Vì khách cũ trả phòng 12h trưa, khách mới nhận 14h chiều cùng ngày là hoàn toàn hợp lệ, nên điều kiện trùng lịch chính xác là `NhanCu < TraMoi` VÀ `NhanMoi < TraCu`.
>   2. **Lưu giá lịch sử (Temporal Snapshot):** Cột `DonGiaDemChot` trong `ChiTietDatPhong` và `DonGiaChot` trong `SuDungDichVu` lưu cố định đơn giá tại thời điểm giao dịch (kể cả khi nhân phụ thu mùa cao điểm `+20%`), để khi khách sạn đổi bảng giá niêm yết thì hóa đơn cũ không bao giờ bị sai lệch.
>   3. **Công thức tính tài chính nhất quán:** `TongTruocGiam = TienPhong + TienDichVu`, `PhaiThu = TongTruocGiam * (1 - TyLeGiamGiaChot/100)`, `ConPhaiThu = PhaiThu - TongDaThu`.
> - **Bước 5 — Vẽ lược đồ ERD bằng PlantUML và ánh xạ sang SQL Server:** Đây là lược đồ [ERD_SmartStay.svg](./ERD_SmartStay.svg) của nhóm em với đầy đủ khóa chính, khóa ngoại, bản số và script [SmartStay.sql](./database/SmartStay.sql) khởi tạo sẵn **93 bản ghi dữ liệu mẫu** phủ đủ các ca biên (phòng bảo trì, phòng nối tiếp ngày, khách chưa đặt đơn, đơn hủy, điểm đánh giá `NULL` và đồng hạng)."

---

## PHẦN 3: CÁC BƯỚC XÂY DỰNG PROJECT OOP & KIẾN TRÚC PHÂN TẦNG (07:00 – 10:30)
**[Trên màn hình]:** Mở [UML_OOP_SmartStay.svg](./UML_OOP_SmartStay.svg), sau đó chuyển sang màn hình **chia đôi 50/50** (IntelliJ bên trái, Visual Studio bên phải) và mở lần lượt từng thư mục khi nói tới.

> **Lời thoại (Thành viên B):**
> "Dạ tiếp theo em xin trình bày **7 bước xây dựng project** được triển khai đồng bộ song song trên cả **Java (IntelliJ IDEA)** và **C# (Visual Studio 2022)**:
>
> - **Bước 1 (`enums/`):** Tạo 3 tập Enum `LoaiKhachHang`, `TrangThaiDatPhong`, `VaiTroNhanVien` giúp quản lý trạng thái và vai trò chặt chẽ thay vì chuỗi tự do.
> - **Bước 2 (`interfaces/`):** Khai báo các hợp đồng giao tiếp dùng chung gồm `IBillable`, `ICancellable`, `ICoTheDatPhong`, `ICoTheDoiLich`, `IKiemSoatQuyenTruyCap` và `ILangNgheSuKienDatPhong`.
> - **Bước 3 (`model/`):** Chuyển toàn bộ 10 thực thể thành **16 lớp Model** chia vào 5 phân hệ rõ ràng (`khachhang`, `nhanvien`, `phong`, `datphong`, `dichvu`), kết hợp Value Object bất biến `KhoangNgayLuuTru` (bên C# có nạp chồng toán tử `&` để kiểm tra đè lịch) và 2 Nested Class (`TieuChuanHangPhong`, `ViTriPhong`). Điểm nổi bật là hệ thống có **2 cây kế thừa đa hình TPH** ánh xạ thẳng từ [SmartStay.dbml](./CSharp/SmartStay/Data/SmartStay.dbml):
>   - `KhachHang` (`abstract`) → `KhachVangLai`, `KhachThanhVien`, `KhachDoanhNghiep` đa hình `TinhTyLeGiam()` và `TinhTyLeCocYeuCau()`.
>   - `NhanVien` (`abstract`) → `NvLeTan`, `NvThuNgan`, `NvQuanLy` đa hình `TinhLuongThang()` và quyền phê duyệt đặc biệt.
> - **Bước 4 (`exceptions/`):** Xây dựng cây **7 lớp ngoại lệ nghiệp vụ riêng** kế thừa `SmartStayDomainException` (vượt sức chứa, phòng không khả dụng, vi phạm trạng thái, vượt giới hạn đổi lịch quá 2 lần, chưa đủ quyền VIP Lounge...).
> - **Bước 5 (`observer/`):** Cài đặt **Observer Pattern** với sự kiện chuyển trạng thái `SuKienDatPhong` được 2 observer lắng nghe song song: `AuditLogObserver` tự ghi vết kiểm toán và `LoyaltyUpgradeObserver` tự động nâng hạng thẻ thành viên `SILVER → GOLD → PLATINUM` khi tổng chi tiêu đạt mốc.
> - **Bước 6 (`strategies/`):** Áp dụng **Strategy Pattern** tách rời chính sách định giá mùa cao điểm, phương thức thanh toán đa hình (Tiền mặt chặn > 20 triệu/lần, Thẻ, VietQR), phụ thu trả phòng trễ 3 bậc (30%/50%/100%) và phí phạt hủy đơn 3 bậc.
> - **Bước 7 (`dao/`, `query/`, `testing/` và `SmartStay.WinForms`):** Tách riêng **6 lớp DAO** (`KhachHangDAO`, `NhanVienDAO`, `PhongDAO`, `DatPhongDAO`, `DichVuDAO`, `PhieuThuDAO`), bộ **30 câu truy vấn** trong `query/TruyVan.cs` (C# LINQ to SQL) & `query/TruyVan.java` (Java Stream API), bộ **24 Automated Unit Tests** và giao diện **Desktop WinForms 4 Tab**."

---

## PHẦN 4: CẤU TRÚC PROJECT, DEMO DAO CRUD & GIAO DIỆN WINFORMS (10:30 – 14:30)
**[Trên màn hình]:**
1. Chỉ rõ cây thư mục đối xứng hai bên **IntelliJ (trái)** và **Visual Studio (phải)**: `dao`, `enums`, `interfaces`, `model`, `observer`, `query`, `exceptions`, `strategies`, `services`, `reporting`, `testing`, `Main.java` / `Program.cs`.
2. Mở file `dao/DaoDemo.java` (trái) và `dao/DaoDemo.cs` (phải), sau đó chạy Console ở cả 2 bên và **gõ `31`** để chạy **Demo DAO (CRUD 5 bước)**.

> **Lời thoại (Thành viên B — Demo DAO):**
> "Như thầy thấy trên màn hình, bên trái là project Java trên IntelliJ và bên phải là project C# trên Visual Studio — cấu trúc các thư mục `dao`, `enums`, `interfaces`, `model`, `observer`, `query` tương ứng 1–1 với nhau.
>
> Bây giờ em xin chạy chức năng số **`31` — Demo tầng DAO** ở cả hai bên để chứng minh đủ 5 thao tác CRUD. Bên C# kết nối trực tiếp xuống **SQL Server (`SmartStayDB`)** qua `SmartStayDataContext` và `PhongDAO`:
> 1. **CREATE:** Thêm mới phòng thử nghiệm `P999` (Tầng 4, hạng Penthouse, `SAN_SANG`) vào bảng `dbo.Phong`.
> 2. **READ ALL:** Đọc toàn bộ danh sách phòng — tổng số phòng tăng từ `10` lên `11`.
> 3. **READ BY ID:** Tra cứu đúng phòng `P999` kèm thông tin hạng phòng `Presidential Penthouse — 6,000,000 VNĐ/đêm`.
> 4. **UPDATE:** Gọi phương thức `DuaVaoBaoTri()` của interface `ICoTheDatPhong` cập nhật trạng thái xuống SQL Server thành `BAO_TRI`.
> 5. **Kết hợp truy vấn LINQ / Stream trên dữ liệu trả về từ DAO:** Lọc ra đúng `3` phòng đang bảo trì (`P103, P402, P999`).
> 6. **DELETE:** Tự động xóa phòng thử nghiệm `P999` để trả SQL Server về nguyên trạng `10` phòng / `93` bản ghi chuẩn."

**[Chuyển sang Visual Studio 2022, bấm `F5` mở cửa sổ `SmartStay.WinForms` — demo nhanh 90 giây]:**
> **Lời thoại (Thành viên B — Điểm cộng WinForms & 24 Unit Tests):**
> "Ngoài giao diện dòng lệnh, nhóm em còn phát triển thêm ứng dụng **Desktop WinForms 4 Tab** gọi trực tiếp vào cùng một lõi nghiệp vụ:
> - **Tab 1:** Chạy trực tiếp 30 câu LINQ to SQL trên bảng `DataGridView`, đổi ngày lọc phòng trống động cho `Q02` và bấm xuất báo cáo ra file Excel CSV (UTF-8).
> - **Tab 2 (Quầy Lễ tân):** Chọn khách doanh nghiệp `KH04`, khi em cố tình nhập `5` khách vào phòng Standard (tối đa 2 khách), hệ thống lập tức ném và bắt ngoại lệ `VuotSucChuaPhongException [BR-03]`.
> - **Tab 3 (Quầy Thu ngân):** Xem trực tiếp tờ hóa đơn **Hotel Guest Folio**, thực hiện thu tiền, Check-in, gọi dịch vụ, Check-out trả trễ và xuất hóa đơn `.txt`.
> - **Tab 4 (Kiểm định tự động):** Bấm **Chạy Toàn bộ 24 Unit Tests Tự động** — toàn bộ **`24/24 TESTS PASSED (100% XANH)`**, kiểm chứng từ Value Object, 2 cây TPH, State Machine, Observer đến các câu truy vấn SQL Server!"

---

## PHẦN 5: TRÌNH BÀY SONG SONG 30 CÂU TRUY VẤN — JAVA STREAM API vs C# LINQ TO SQL (14:30 – 24:00)
**[Trên màn hình]:** Đóng WinForms, chia đôi màn hình 50/50:
- **Trái:** IntelliJ mở `query/TruyVan.java` + Terminal đang chạy `Main.java` (menu gõ thẳng `1..30`).
- **Phải:** Visual Studio mở `query/TruyVan.cs` + Terminal đang chạy `SmartStay.exe` (menu gõ thẳng `1..30`).
- Với mỗi câu: cuộn code 2 bên tới đúng hàm `qXX` (Java) và `QXX` (C#), nói tự nhiên theo mạch **Ý nghĩa nghiệp vụ → Cách viết Java Stream vs C# LINQ to SQL → Bấm gõ số câu ở cả 2 Terminal → Đối chiếu con số kết quả khớp nhau 100%**.

---

### CỤM 1: CÂU Q01 → Q10 — LỌC SARGABLE, KHOẢNG NGÀY, NỐI ĐA BẢNG & ANTI-JOIN *(Thành viên A)*

> **Lời dẫn mở đầu Phần 5 (Thành viên A):**
> "Dạ, bây giờ nhóm em xin chuyển sang **Phần 5** — chạy chương trình song song trên hai cửa sổ **Java (bên trái)** và **C# (bên phải)** để đi chi tiết từng câu trong bộ **30 câu truy vấn**. Ở mỗi câu, em sẽ mở song song code `TruyVan.java` và `TruyVan.cs`, giải thích từng bước xử lý trên cả hai ngôn ngữ rồi bấm gõ trực tiếp số câu từ 1 đến 30 để thầy đối chiếu kết quả ngay tại chỗ. Em xin bắt đầu với 10 câu đầu tiên ạ."

#### Câu 1 (`Q01`): Hợp đồng nhận phòng trong tháng 10/2026
- **[Thao tác]:** Mở `q01` (`TruyVan.java` L80) bên trái và `Q01` (`TruyVan.cs` L82) bên phải → gõ `1` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "**Câu 1** yêu cầu liệt kê các hợp đồng có ngày nhận phòng dự kiến trong tháng 10 năm 2026, không tính đơn đã hủy.
  > - Đầu tiên ở cả hai bên, em khai báo hai mốc thời gian là `tu = 01/10/2026` và `den = 01/11/2026`. Em cố tình lọc theo khoảng nửa mở `>= 01/10` và `< 01/11` thay vì dùng hàm lấy `.Month == 10`, để khi C# dịch sang SQL Server thì cột `NgayNhanDuKien` vẫn dùng được chỉ mục SARGable.
  > - Nhìn sang **Java bên trái**: từ `s.datPhongs.getAll().stream()`, dòng `.filter(...)` giữ lại các đơn có trạng thái khác `"DA_HUY"`, ngày nhận không trước mốc `tu` (`!isBefore(tu)`) và nhỏ hơn mốc `den` (`isBefore(den)`). Tiếp theo dòng `.sorted(...)` dùng `Comparator.comparing` theo ngày nhận tăng dần, nếu trùng ngày thì `.thenComparing` theo mã `MaDP`. Cuối cùng trong `.forEach(...)`, em tra `KhachHang` theo `MaKH` để in đầy đủ họ tên khách.
  > - Nhìn sang **C# bên phải**: cấu trúc gần như đối xứng 1–1. Em gọi `db.DatPhongs.Where(...)` với đúng 3 điều kiện đó, nối tiếp `.OrderBy(dp => dp.NgayNhanDuKien).ThenBy(dp => dp.MaDP)`. Khác một chút là nhờ navigation property của LINQ to SQL, trong `.Select(...)` em lấy thẳng `TenKH = dp.KhachHang.HoTen` mà không cần tra thủ công.
  > - Giờ em gõ số **`1`** ở cả hai cửa sổ — thầy thấy hai bên đều trả ra khớp đúng **7 hợp đồng** từ `DP04` đến `DP11`, kể cả `DP11` nhận ngày `31/10` và trả sang tháng 11 ạ."

#### Câu 2 (`Q02`): Tra cứu phòng trống trong khoảng `[10/10/2026 -> 13/10/2026)`
- **[Thao tác]:** Cuộn tới `q02` (`TruyVan.java` L101) và `Q02` (`TruyVan.cs` L107) → gõ `2` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "Tiếp theo là **Câu 2** — nghiệp vụ tra cứu phòng trống cốt lõi của lễ tân trong khoảng từ `10/10` đến `13/10/2026`.
  > - Để một phòng được coi là trống, nó phải qua **2 lớp lọc**. Ở **Java bên trái**, dòng `.filter` đầu tiên giữ lại các phòng có `TrangThaiPhong` là `"SAN_SANG"` — bước này loại ngay hai phòng bảo trì `P103` và `P402`. Dòng `.filter` thứ hai kiểm tra lịch của phòng `p`: em lọc các chi tiết đặt phòng của đúng phòng `p`, `.map` sang đối tượng `DatPhong` tương ứng, rồi dùng `.noneMatch(...)` để đảm bảo **không tồn tại** đơn nào khác `"DA_HUY"` mà bị đè lịch theo điều kiện nửa mở `dp.NgayNhanDuKien < denNgay` và `tuNgay < dp.NgayTraDuKien`. Sau đó em `.sorted(...)` theo giá niêm yết của hạng phòng tăng dần rồi theo số phòng, cuối cùng in ra.
  > - Sang **C# bên phải**: em viết gom trong một lệnh `db.Phongs.Where(...)`: vế đầu kiểm `p.TrangThaiPhong == "SAN_SANG"`, vế sau là phủ định `!p.ChiTietDatPhongs.Any(...)` với đúng công thức kiểm tra giao nhau giữa hai khoảng ngày. Rồi `.OrderBy(p => p.HangPhong.DonGiaDemNiemYet).ThenBy(p => p.SoPhong)` và `.Select(...)` lấy các cột cần in.
  > - Em bấm chạy số **`2`** ở hai bên: cả Java và C# đều ra khớp **6 phòng trống** là `P101, P102, P203, P301, P302, P401`. Đáng chú ý là phòng **`P101`** có đơn `DP06` trả sáng ngày `10/10`, vì phép so sánh `10/10 < 10/10` trả về `false` nên không bị đè lịch và vẫn hiện chính xác là phòng trống ạ."

#### Câu 3 (`Q03`): Danh sách phòng hạng `DLX` kèm số lượt đặt hợp lệ
- **[Thao tác]:** Cuộn tới `q03` (`TruyVan.java` L127) và `Q03` (`TruyVan.cs` L136) → gõ `3` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "**Câu 3** liệt kê các phòng thuộc hạng Deluxe (`DLX`) kèm tổng số lượt đặt hợp lệ (bỏ qua đơn hủy).
  > - Bên **Java**: em đi từ `s.phongs.getAll().stream()`, dòng `.filter(p -> "DLX".equals(p.getMaHang()))` chỉ giữ lại phòng hạng `DLX`, rồi `.sorted` theo tầng tăng dần và số phòng. Trong `.forEach`, em lấy `HangPhong` để đọc tên hạng, đồng thời mở một stream con trên `chiTietDatPhongs` lọc đúng số phòng `p` và trạng thái đơn khác `"DA_HUY"`, rồi gọi `.count()` ra biến `soLuot`.
  > - Bên **C#**: em dùng `db.Phongs.Where(p => p.MaHang == "DLX")`, sắp theo `Tang` và `SoPhong`, rồi ngay trong `.Select(...)` em tính luôn `SoLuotDat = p.ChiTietDatPhongs.Count(ct => ct.DatPhong.TrangThaiDP != "DA_HUY")` — LINQ to SQL sẽ dịch thẳng thành subquery `COUNT(*)` trên SQL Server.
  > - Bấm chạy số **`3`**: hai bên khớp nhau hoàn toàn gồm **3 phòng** `P201` (3 lượt), `P202` (2 lượt) và `P203` (2 lượt)."

#### Câu 4 (`Q04`): Sổ tiêu dùng dịch vụ của hợp đồng `DP05` *(nối 4 bảng)*
- **[Thao tác]:** Cuộn tới `q04` (`TruyVan.java` L147) và `Q04` (`TruyVan.cs` L159) → gõ `4` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "**Câu 4** xuất sổ tiêu dùng dịch vụ chi tiết của hợp đồng đoàn `DP05`, đây là câu nối dữ liệu qua 4 bảng `SuDungDichVu → ChiTietDatPhong → DichVu → NhomDichVu`.
  > - Bên **Java**: từ `s.suDungDichVus.getAll().stream()`, dòng `.filter` tra `ChiTietDatPhong` theo `MaCTDP` để giữ các phiếu thuộc `"DP05"`. Sau đó `.sorted` theo `ThoiDiemSuDung` tăng dần, trùng giờ thì xếp theo `MaSD`. Trong `.forEach`, em tra `ct` lấy số phòng, tra `dv` lấy tên dịch vụ và gọi `sd.getThanhTien()` để in ra.
  > - Bên **C#**: ngắn gọn hơn nhờ quan hệ khóa ngoại trong `.dbml` — em lọc thẳng `db.SuDungDichVus.Where(sd => sd.ChiTietDatPhong.MaDP == "DP05")`, sắp theo `ThoiDiemSuDung` và `MaSD`, rồi trong `.Select(...)` lấy `SoPhong`, `TenDV`, `TenNhomDV`, `DonGiaChot` và tính `ThanhTien = sd.SoLuong * sd.DonGiaChot`.
  > - Chạy số **`4`** ở hai bên đều ra khớp **4 dòng dịch vụ**: `SD06` Buffet sáng 1,2 triệu, `SD05` Hải sản 1,8 triệu, `SD07` Massage 500 ngàn và `SD08` Giặt sấy 400 ngàn."

#### Câu 5 (`Q05`): Sổ thu chi tiết của hợp đồng `DP05`
- **[Thao tác]:** Cuộn tới `q05` (`TruyVan.java` L165) và `Q05` (`TruyVan.cs` L187) → gõ `5` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "**Câu 5** xem toàn bộ lịch sử thu tiền nhiều đợt của hợp đồng `DP05` kèm tên nhân viên trực tiếp lập phiếu.
  > - Bên **Java**: em đi từ `s.phieuThus.getAll().stream()`, `.filter(pt -> "DP05".equals(pt.getMaDP()))`, `.sorted` theo `NgayThu` rồi `SoPhieu`. Trong `.forEach` em tra `NhanVien` theo `MaNVThu` để lấy `HoTen` người thu.
  > - Bên **C#**: `db.PhieuThus.Where(pt => pt.MaDP == "DP05").OrderBy(pt => pt.NgayThu).ThenBy(pt => pt.SoPhieu)` và chiếu `NguoiThu = pt.NhanVien.HoTen`.
  > - Chạy số **`5`**: hai bên cùng in ra **3 phiếu thu**: `PT09` đặt cọc 3 triệu (Đỗ Thu Trang), `PT07` thanh toán đợt 5 triệu (Ngô Quang Huy) và `PT08` quyết toán 9 triệu 544 ngàn (Trịnh Mai Anh)."

#### Câu 6 (`Q06`): Phòng vật lý chưa từng có lượt đặt hợp lệ *(Anti-Join)*
- **[Thao tác]:** Cuộn tới `q06` (`TruyVan.java` L185) và `Q06` (`TruyVan.cs` L214) → gõ `6` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "Từ câu 6 đến câu 10 là nhóm **Anti-Join** — tìm những đối tượng chưa từng phát sinh giao dịch. Ở **Câu 6**, em cần tìm các phòng chưa từng có lượt đặt hợp lệ nào.
  > - Bên **Java**: em duyệt `s.phongs`, trong `.filter` em mở stream trên `chiTietDatPhongs` và dùng `.noneMatch(...)` kiểm tra không có chi tiết nào trùng `SoPhong` mà đơn đặt phòng khác `"DA_HUY"`, sau đó sắp theo `SoPhong`.
  > - Bên **C#**: tương ứng hoàn toàn với `!p.ChiTietDatPhongs.Any(ct => ct.DatPhong.TrangThaiDP != "DA_HUY")` — LINQ to SQL dịch câu này thành `NOT EXISTS` trên SQL Server.
  > - Chạy số **`6`**: hai bên đều ra **4 phòng** là `P102, P103, P302, P402`. Điểm thú vị là phòng **`P102`** từng có trong đơn `DP10`, nhưng vì `DP10` đã hủy nên điều kiện phủ định vẫn giữ đúng `P102` trong danh sách chưa từng có lượt đặt hợp lệ ạ."

#### Câu 7 (`Q07`): Dịch vụ phụ trợ chưa từng được sử dụng
- **[Thao tác]:** Cuộn tới `q07` (`TruyVan.java` L198) và `Q07` (`TruyVan.cs` L229) → gõ `7` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "**Câu 7** tìm các dịch vụ phụ trợ chưa từng có lượt tiêu dùng nào.
  > - Bên **Java**: em lọc `s.dichVus` bằng `s.suDungDichVus.getAll().stream().noneMatch(sd -> sd.getMaDV().equals(dv.getMaDV()))`, rồi sắp theo `MaDV` và nối `nhomDichVus` để hiện tên nhóm.
  > - Bên **C#**: cực kỳ súc tích, chỉ một dòng `.Where(dv => !dv.SuDungDichVus.Any())`, rồi `.OrderBy(dv => dv.MaDV)` và `.Select(...)`.
  > - Chạy số **`7`**: hai bên khớp nhau đúng **2 dịch vụ** là `DV08` Trị liệu Chăm sóc Da mặt (450,000) và `DV09` Thuê Phòng họp VIP nửa ngày (3,000,000)."

#### Câu 8 (`Q08`): Khách hàng chưa từng đặt phòng
- **[Thao tác]:** Cuộn tới `q08` (`TruyVan.java` L210) và `Q08` (`TruyVan.cs` L243) → gõ `8` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "**Câu 8** tìm những khách hàng đã có hồ sơ nhưng chưa từng tạo đơn đặt phòng nào.
  > - Bên **Java**: em lọc `s.khachHangs` với `s.datPhongs.getAll().stream().noneMatch(dp -> dp.getMaKH().equals(kh.getMaKH()))` rồi sắp theo `MaKH`.
  > - Bên **C#**: dùng `db.KhachHangs.Where(kh => !kh.DatPhongs.Any()).OrderBy(kh => kh.MaKH)`.
  > - Chạy số **`8`**: hai bên cùng trả về **2 khách hàng** là `KH07` Võ Ngọc Hân (`STANDARD`) và `KH08` Đặng Gia Bảo (`MEMBER`)."

#### Câu 9 (`Q09`): Hợp đồng lưu trú không sử dụng dịch vụ phụ trợ nào
- **[Thao tác]:** Cuộn tới `q09` (`TruyVan.java` L221) và `Q09` (`TruyVan.cs` L257) → gõ `9` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "**Câu 9** lọc các hợp đồng đang ở hoặc đã hoàn tất (`DANG_LUU_TRU` hoặc `HOAN_TAT`) nhưng không gọi bất kỳ dịch vụ phụ trợ nào.
  > - Ở câu này một hợp đồng có thể gồm nhiều phòng, nên phải trải phẳng dịch vụ của tất cả các phòng trong đơn: bên **Java** em gọi `dp.getChiTietPhongs().stream().flatMap(ct -> ct.getSuDungDichVus().stream()).findAny().isEmpty()`; còn bên **C#** em dùng `!dp.ChiTietDatPhongs.SelectMany(ct => ct.SuDungDichVus).Any()`. Hai toán tử `flatMap` và `SelectMany` là cặp đối xứng hoàn hảo giữa Java và C#.
  > - Chạy số **`9`**: hai bên khớp đúng **2 hợp đồng** là `DP02` (Lê Hoàng Bách — `HOAN_TAT`) và `DP07` (Công ty Á Châu — `DANG_LUU_TRU`)."

#### Câu 10 (`Q10`): Hạng phòng không có phòng nào đang bảo trì
- **[Thao tác]:** Cuộn tới `q10` (`TruyVan.java` L234) và `Q10` (`TruyVan.cs` L272) → gõ `10` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "**Câu 10** kiểm tra hạng phòng nào đang sẵn sàng 100%, không có phòng nào ở trạng thái `BAO_TRI`.
  > - Bên **Java**: từ `s.hangPhongs`, em lọc những hạng thỏa `s.phongs...noneMatch(p -> p.getMaHang().equals(hp.getMaHang()) && "BAO_TRI".equals(p.getTrangThaiPhong()))`, sau đó đếm tổng số phòng của từng hạng đạt chuẩn.
  > - Bên **C#**: `db.HangPhongs.Where(hp => !hp.Phongs.Any(p => p.TrangThaiPhong == "BAO_TRI"))`, rồi `.Select` kèm `TongSoPhong = hp.Phongs.Count()`.
  > - Chạy số **`10`**: hai bên đều ra **2 hạng phòng** là `DLX` (3 phòng) và `SUI` (2 phòng), còn `STD` và `PEN` bị loại vì có `P103` và `P402` đang bảo trì.
  >
  > Dạ đó là trọn bộ 10 câu đầu tiên của em, giải thích từng bước code trên cả hai ngôn ngữ và kết quả đều khớp nhau 100%. Em xin nhường lại cho bạn B trình bày từ câu 11 đến câu 20 ạ."

---

### CỤM 2: CÂU Q11 → Q20 — THỐNG KÊ GIỮ 0, `COUNT(DISTINCT)`, ĐỐI SOÁT CÔNG NỢ & DÒNG TIỀN *(Thành viên B)*

> **Lời dẫn nối tiếp (Thành viên B):**
> "Dạ em xin tiếp tục trình bày từ **Câu 11 đến Câu 20** — đây là cụm câu dùng nhiều cú pháp Query Syntax (`from ... let ... where ... orderby`) bên C# LINQ to SQL kết hợp `map / flatMap / groupingBy` bên Java Stream API để thống kê vận hành và đối soát kế toán ạ."

#### Câu 11 (`Q11`): Công suất khai thác của từng phòng *(giữ cả phòng 0 lượt)*
- **[Thao tác]:** Cuộn tới `q11` (`TruyVan.java` L253) và `Q11` (`TruyVan.cs` L291) → gõ `11` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "**Câu 11** thống kê công suất khai thác của toàn bộ 10 phòng (số lượt đặt và tổng số đêm bán được), yêu cầu bắt buộc giữ lại cả những phòng chưa có lượt đặt nào (tức `LEFT JOIN`).
  > - Bên **Java**: em đi từ `s.phongs`, trong `.map(p -> ...)` em lọc danh sách chi tiết đặt phòng hợp lệ `hopLe` của phòng `p`, lấy `soLuot = hopLe.size()`, rồi dùng `hopLe.stream().mapToInt(ct -> ...getSoDem()).sum()` ra `tongDem`, đóng gói thành mảng `Object[]{p, soLuot, tongDem}`. Sau đó em `.sorted` giảm dần theo `tongDem` rồi tăng dần theo `SoPhong`.
  > - Bên **C#**: em viết bằng cú pháp Query Syntax rất dễ đọc giống SQL: `from p in db.Phongs`, dùng `let hopLe = ...` lọc chi tiết khác `"DA_HUY"`, `let soLuot = hopLe.Count()`, và đặc biệt ở dòng `let tongDem = hopLe.Sum(ct => (int?)SqlMethods.DateDiffDay(...)) ?? 0` — em phải dùng `SqlMethods.DateDiffDay` và ép `(int?)` kèm `?? 0` để SQL Server dịch thành `COALESCE(SUM(DATEDIFF(DAY, ...)), 0)` không bị văng lỗi `NULL` với phòng 0 lượt.
  > - Chạy số **`11`**: hai bên khớp đủ **10 phòng**, dẫn đầu là `P101` (4 lượt, 12 đêm), và 4 phòng cuối `P102, P103, P302, P402` đều giữ chuẩn `0 lượt / 0 đêm`."

#### Câu 12 (`Q12`): Khối lượng đặt phòng & số hạng phòng khác nhau của từng khách hàng
- **[Thao tác]:** Cuộn tới `q12` (`TruyVan.java` L275) và `Q12` (`TruyVan.cs` L309) → gõ `12` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "**Câu 12** tổng hợp 3 chỉ số cho từng khách hàng: số hợp đồng hợp lệ, tổng lượt phòng đã đặt và số hạng phòng khác nhau (`COUNT DISTINCT`).
  > - Bên **Java**: em sắp `s.khachHangs` theo `MaKH`, trong `.forEach` em lọc `donHopLe` của khách đó, đếm `soDP = donHopLe.size()`, dùng `flatMap(dp -> dp.getChiTietPhongs().stream())` lấy danh sách tất cả lượt phòng `dsCT`, rồi `.map(...getMaHang()).distinct().count()` để đếm `soHang`.
  > - Bên **C#**: cũng dùng `from kh in db.KhachHangs`, gán biến trung gian `let donHopLe = kh.DatPhongs.Where(...)`, rồi trong `select new` tính thẳng `SoHopDong = donHopLe.Count()`, `TongLuotPhong = donHopLe.SelectMany(dp => dp.ChiTietDatPhongs).Count()` và `SoHangKhacNhau = ...Select(ct => ct.Phong.MaHang).Distinct().Count()`.
  > - Chạy số **`12`**: hai bên khớp đủ **8 khách hàng**, trong đó `KH03` Lê Hoàng Bách (3 đơn, 5 lượt, 4 hạng) và `KH04` Công ty Sao Việt (2 đơn, 4 lượt, 4 hạng), còn `KH07, KH08` giữ nguyên `0 - 0 - 0`."

#### Câu 13 (`Q13`): Khách hàng thân thiết (`>= 2` hợp đồng hợp lệ — `HAVING`)
- **[Thao tác]:** Cuộn tới `q13` (`TruyVan.java` L297) và `Q13` (`TruyVan.cs` L333) → gõ `13` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "**Câu 13** lọc nhóm khách hàng thân thiết có từ 2 hợp đồng hợp lệ trở lên — tương đương `HAVING COUNT >= 2`.
  > - Bên **Java**: em `.map` từng khách sang bộ 3 `{kh, soDon, tongDem}` (tính `tongDem` bằng `mapToInt(DatPhong::getSoDem).sum()`), tiếp theo `.filter(a -> (int) a[1] >= 2)` để loại khách đặt dưới 2 đơn, rồi `.sorted` giảm dần theo `soDon` và tăng theo `MaKH`.
  > - Bên **C#**: dùng `let soDon = donHopLe.Count()`, `let tongDem = donHopLe.Sum(dp => (int?)SqlMethods.DateDiffDay(...)) ?? 0`, sau đó mệnh đề `where soDon >= 2` và `orderby soDon descending, kh.MaKH`.
  > - Chạy số **`13`**: hai bên ra đúng **4 khách thân thiết**: `KH03` (3 đơn, 6 đêm), `KH01` (2 đơn, 7 đêm), `KH02` (2 đơn, 6 đêm) và `KH04` (2 đơn, 5 đêm)."

#### Câu 14 (`Q14`): Các lượt phòng đạt kín hoặc vượt sức chứa tối đa
- **[Thao tác]:** Cuộn tới `q14` (`TruyVan.java` L321) và `Q14` (`TruyVan.cs` L351) → gõ `14` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "**Câu 14** tìm các lượt đặt phòng mà số khách đạt kín hoặc vượt sức chứa tối đa của hạng phòng đó.
  > - Bên **Java**: từ `s.chiTietDatPhongs`, `.filter` thứ nhất bỏ đơn `"DA_HUY"`, `.filter` thứ hai tra `Phong → HangPhong` rồi so `ct.getSoKhach() >= hp.getSucChuaToiDa()`, tiếp theo `.sorted` theo `MaDP` và `SoPhong`.
  > - Bên **C#**: viết gọn qua navigation chain `ct.SoKhach >= ct.Phong.HangPhong.SucChuaToiDa` ngay trong `Where`, sau đó `OrderBy(ct => ct.MaDP).ThenBy(ct => ct.SoPhong)`.
  > - Chạy số **`14`**: cả hai bên cùng liệt kê **5 lượt phòng** ở kín 100% sức chứa: `DP01-P101 (2/2)`, `DP03-P202 (3/3)`, `DP05-P101 (2/2)`, `DP08-P301 (4/4)` và `DP09-P101 (2/2)`."

#### Câu 15 (`Q15`): Các lượt trả phòng trễ sau 12:00 trưa ngày trả dự kiến
- **[Thao tác]:** Cuộn tới `q15` (`TruyVan.java` L341) và `Q15` (`TruyVan.cs` L375) → gõ `15` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "**Câu 15** phát hiện các lượt trả phòng trễ quá mốc quy chuẩn 12 giờ trưa ngày trả dự kiến.
  > - Bên **Java**: em lọc `ct.getThoiDiemCheckOut() != null`, sau đó lấy `ngayTra` từ đơn `DatPhong` tương ứng và so `ct.getThoiDiemCheckOut().isAfter(ngayTra.atTime(12, 0))`, rồi sắp giảm dần theo thời điểm Check-out.
  > - Bên **C#**: vì LINQ to SQL dịch biểu thức xuống SQL Server, em dùng `SqlMethods.DateDiffSecond(ct.DatPhong.NgayTraDuKien, ct.ThoiDiemCheckOut.Value) > 12 * 3600` (tức quá 12 tiếng = 43,200 giây tính từ `00:00` ngày trả dự kiến).
  > - Chạy số **`15`**: hai bên khớp chính xác **2 lượt trả trễ**: `DP04` phòng `P203` trả `14:15` ngày `04/10` và `DP02` phòng `P401` trả `13:30` ngày `07/09`."

#### Câu 16 (`Q16`): Bảng đối soát công nợ phải thu theo hợp đồng (`ConPhaiThu > 0`)
- **[Thao tác]:** Cuộn tới `q16` (`TruyVan.java` L365) và `Q16` (`TruyVan.cs` L402) → gõ `16` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "**Câu 16** là câu kế toán tổng hợp đa nhánh khó nhất: lập bảng đối soát công nợ 6 cột cho các hợp đồng chưa hủy mà còn nợ lớn hơn 0.
  > - Bên **Java**: vì Aggregate Root `DatPhong` đã đóng gói sẵn các phương thức tài chính `tinhTienPhong()`, `tinhTienDichVu()`, `tinhTienGiam()`, `tinhTongPhaiThu()`, `tinhDaThu()` và `tinhConPhaiThu()`, nên trong Stream em chỉ cần `.filter(dp -> !"DA_HUY".equals(dp.getTrangThaiDP()) && dp.tinhConPhaiThu() > 0)` rồi `.sorted` giảm dần theo `tinhConPhaiThu` là xong — cực kỳ gọn nhờ OOP!
  > - Bên **C#**: em để **SQL Server tính trực tiếp toàn bộ công thức ngay trong câu truy vấn** bằng chuỗi biến `let`:
  >   - `let soDem = SqlMethods.DateDiffDay(dp.NgayNhanDuKien, dp.NgayTraDuKien)`
  >   - `let tienPhong = (dp.ChiTietDatPhongs.Sum(ct => (decimal?)ct.DonGiaDemChot) ?? 0m) * soDem`
  >   - `let tienDV = dp.ChiTietDatPhongs.SelectMany(ct => ct.SuDungDichVus).Sum(sd => (decimal?)(sd.SoLuong * sd.DonGiaChot)) ?? 0m`
  >   - Dòng tính giảm giá `let tienGiam = Math.Floor(tongTruocGiam * dp.TyLeGiamGiaChot / 100m + 0.5m)` là mẹo xử lý đặc biệt vì LINQ to SQL trên .NET Framework không dịch `Math.Round(decimal, 0)` xuống SQL, dùng `Math.Floor(x + 0.5m)` vừa dịch mượt thành `FLOOR()` vừa làm tròn chuẩn VNĐ.
  >   - Sau đó tính `phaiThu`, `daThu`, `conNo = phaiThu - daThu`, lọc `where conNo > 0` và `orderby conNo descending, dp.MaDP`.
  > - Chạy số **`16`**: hai bên khớp nhau đến từng đồng cho **6 hợp đồng còn nợ**, dẫn đầu là **`DP11` (8,940,000)**, `DP08` (6,560,000), `DP07` (6,100,000), `DP09` (3,880,000), `DP06` (2,065,000) và `DP12` (1,805,000) ạ."

#### Câu 17 (`Q17`): Hợp đồng thanh toán đủ qua nhiều đợt (`>= 2` phiếu & `Đã thu == Phải thu`)
- **[Thao tác]:** Cuộn tới `q17` (`TruyVan.java` L381) và `Q17` (`TruyVan.cs` L427) → gõ `17` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "**Câu 17** tìm các hợp đồng đã thanh toán đủ 100% nhưng chia thành từ 2 đợt phiếu thu trở lên.
  > - Bên **Java**: em lọc `s.datPhongs` theo 3 điều kiện: khác `"DA_HUY"`, `dp.getPhieuThus().size() >= 2` và `dp.tinhDaThu() == dp.tinhTongPhaiThu()`, rồi sắp theo `MaDP`.
  > - Bên **C#**: tái sử dụng cùng khối `let` tính `phaiThu` và `daThu` trên SQL Server như câu 16, bổ sung `let soPhieu = dp.PhieuThus.Count()` rồi lọc `where soPhieu >= 2 && daThu == phaiThu`.
  > - Chạy số **`17`**: hai bên cùng in ra **3 hợp đồng**: `DP02` (2 phiếu — 14,960,000), `DP03` (2 phiếu — 4,600,000) và `DP05` (3 phiếu — 17,544,000)."

#### Câu 18 (`Q18`): Cảnh báo hợp đồng chưa đóng đủ tiền cọc yêu cầu
- **[Thao tác]:** Cuộn tới `q18` (`TruyVan.java` L396) và `Q18` (`TruyVan.cs` L452) → gõ `18` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "**Câu 18** cảnh báo sớm các đơn `MOI_TAO` hoặc `DA_XAC_NHAN` có yêu cầu đặt cọc mà khách vẫn chưa đóng đủ cọc.
  > - Bên **Java**: `.filter` giữ đơn thuộc 2 trạng thái trên có `TienCocYeuCau > 0` và `TienCocYeuCau - tinhDaThu() > 0`, rồi `.sorted` giảm dần theo số tiền thiếu cọc.
  > - Bên **C#**: tính `let daThu = dp.PhieuThus.Sum(pt => (decimal?)pt.SoTien) ?? 0m` và `let thieuCoc = dp.TienCocYeuCau - daThu`, lọc `where thieuCoc > 0`, sắp giảm dần theo `thieuCoc`.
  > - Chạy số **`18`**: hai bên khớp đúng **2 hợp đồng**: `DP09` (Nguyễn Minh Quân — thiếu `1,200,000`) và `DP08` (Trần Thảo Vy — thiếu `500,000`)."

#### Câu 19 (`Q19`): Báo cáo thực thu hằng tháng *(khóa kép Năm – Tháng)*
- **[Thao tác]:** Cuộn tới `q19` (`TruyVan.java` L416) và `Q19` (`TruyVan.cs` L473) → gõ `19` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "**Câu 19** gom tổng tiền thực thu theo từng mốc Năm – Tháng.
  > - Bên **Java**: em dùng `Collectors.groupingBy(pt -> YearMonth.from(pt.getNgayThu()))` để gom phiếu thu theo cặp năm-tháng, mở `entrySet().stream()`, `.sorted(Map.Entry.comparingByKey())` theo thứ tự thời gian, rồi với mỗi nhóm dùng `mapToLong(PhieuThu::getSoTien).sum()` để tính tổng.
  > - Bên **C#**: dùng `db.PhieuThus.GroupBy(pt => new { pt.NgayThu.Year, pt.NgayThu.Month })`, sắp theo `g.Key.Year` rồi `g.Key.Month`, và chiếu `SoPhieu = g.Count()`, `TongThu = g.Sum(pt => pt.SoTien)`.
  > - Chạy số **`19`**: hai bên khớp đủ **4 mốc**: `08/2026` (5,610,000), `09/2026` (19,560,000), `10/2026` (9 phiếu — 28,454,000) và `01/2027` (1,000,000)."

#### Câu 20 (`Q20`): Cơ cấu dòng tiền theo phương thức thanh toán
- **[Thao tác]:** Cuộn tới `q20` (`TruyVan.java` L432) và `Q20` (`TruyVan.cs` L496) → gõ `20` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "**Câu 20** phân tích cơ cấu phần trăm dòng tiền theo từng phương thức thanh toán.
  > - Ở bước đầu của cả hai ngôn ngữ, em tính `tongToanCuc` — tổng tiền tất cả phiếu thu trong hệ thống — để làm mẫu số tính tỷ trọng.
  > - Bên **Java**: em `Collectors.groupingBy(PhieuThu::getPhuongThuc)`, map ra `{phuongThuc, soGD, tongTien}`, sắp giảm dần theo `tongTien`, rồi dùng `BigDecimal` làm tròn `HALF_UP` 2 chữ số thập phân để khớp tuyệt đối với C#.
  > - Bên **C#**: em `GroupBy(pt => pt.PhuongThuc)`, `OrderByDescending(x => x.TongTien)` rồi trong vòng `foreach` tính `Math.Round(x.TongTien * 100m / tongToanCuc, 2, MidpointRounding.AwayFromZero)`.
  > - Chạy số **`20`**: cả hai bên khớp tới từng số lẻ phần trăm: `QR_CHUYEN_KHOAN` dẫn đầu **49.16%** (26,854,000), `THE_NGAN_HANG` **42.23%** (23,070,000) và `TIEN_MAT` chỉ **8.60%** (4,700,000).
  >
  > Dạ em xin kết thúc cụm câu 11 đến 20 tại đây, mời bạn C trình bày 10 câu phân tích nâng cao cuối cùng từ câu 21 đến câu 30 ạ."

---

### CỤM 3: CÂU Q21 → Q30 — PHÂN TÍCH TPH, `NULL`-SAFE, TOP-N ĐỒNG HẠNG & PHÉP CHIA QUAN HỆ *(Thành viên C)*

> **Lời dẫn nối tiếp (Thành viên C):**
> "Dạ em xin tiếp nối 10 câu nâng cao cuối cùng từ **Câu 21 đến Câu 30**. Ở cụm này em sẽ chỉ rõ cách nhóm xử lý truy vấn 2 bước, xử lý `NULL` an toàn, giữ trọn đồng hạng `MAX` và cài đặt Phép chia quan hệ trên cả Java Stream và C# LINQ to SQL ạ."

#### Câu 21 (`Q21`): Doanh thu & giá trị trung bình đơn hoàn tất theo phân khúc khách hàng (TPH)
- **[Thao tác]:** Cuộn tới `q21` (`TruyVan.java` L458) và `Q21` (`TruyVan.cs` L526) → gõ `21` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "**Câu 21** phân tích tổng doanh thu và giá trị trung bình mỗi hợp đồng hoàn tất theo đúng 3 phân khúc kế thừa TPH (`MEMBER`, `CORPORATE`, `STANDARD`).
  > - Bên **Java**: em lọc `s.datPhongs` có trạng thái `"HOAN_TAT"`, rồi `Collectors.groupingBy(dp -> s.khachHangs.getById(dp.getMaKH()).getLoaiKhach())`. Với từng nhóm, em cộng `DatPhong::tinhTongPhaiThu` ra tổng và chia cho kích thước nhóm bằng `BigDecimal` làm tròn `HALF_UP`, sau đó sắp giảm dần theo tổng doanh thu.
  > - Bên **C#**: em tách làm **2 bước rất tường minh** — bước 1 đẩy xuống SQL Server tính `PhaiThu` của từng đơn `HOAN_TAT` rồi `.ToList()` về bộ nhớ; bước 2 mới `GroupBy(x => x.LoaiKhach)` để tính `SoDon`, `TongDoanhThu` và `Math.Round(g.Average(...), 0)`.
  > - Chạy số **`21`**: hai bên khớp tuyệt đối: `MEMBER` dẫn đầu `24,980,000` (3 đơn, TB `8,326,667`), `CORPORATE` có 1 đơn đoàn nhưng giá trị TB cao nhất `17,544,000`, và `STANDARD` `4,600,000`."

#### Câu 22 (`Q22`): Doanh thu dịch vụ phụ trợ theo từng nhóm dịch vụ *(giữ nhóm 0)*
- **[Thao tác]:** Cuộn tới `q22` (`TruyVan.java` L480) và `Q22` (`TruyVan.cs` L563) → gõ `22` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "**Câu 22** thống kê số lượt, tổng số lượng và doanh thu theo từng nhóm dịch vụ, bắt buộc giữ cả nhóm chưa có doanh thu.
  > - Bên **Java**: em đi từ gốc `s.nhomDichVus`, trong `.map(ndv -> ...)` em lọc tất cả phiếu `SuDungDichVu` mà dịch vụ thuộc `ndv`, rồi tính `soLuot`, `tongSL` và `doanhThu`, cuối cùng `.sorted` giảm dần theo doanh thu.
  > - Bên **C#**: `from ndv in db.NhomDichVus`, dùng `let phieu = ndv.DichVus.SelectMany(dv => dv.SuDungDichVus)` trải phẳng phiếu dùng của cả nhóm, rồi tính `tongSL` và `doanhThu` với ép kiểu nullable `?? 0` để nhóm rỗng không bị lỗi `NULL`.
  > - Chạy số **`22`**: hai bên hiện đủ **4 nhóm**: `FNB` 4,6 triệu, `SPA` 3 triệu, `LAU` 800 ngàn và riêng nhóm `MICE` Hội nghị vẫn giữ đầy đủ `0 lượt / 0 SL / 0 VNĐ`."

#### Câu 23 (`Q23`): Các lượt đặt phòng áp dụng giá mùa cao điểm (`DonGiaDemChot > DonGiaDemNiemYet`)
- **[Thao tác]:** Cuộn tới `q23` (`TruyVan.java` L503) và `Q23` (`TruyVan.cs` L581) → gõ `23` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "**Câu 23** kiểm toán chênh lệch giữa đơn giá lịch sử đã chốt (`DonGiaDemChot`) và giá niêm yết hiện hành (`DonGiaDemNiemYet`) để thống kê các lượt bán mùa cao điểm.
  > - Bên **Java**: từ `s.chiTietDatPhongs`, em `.map` ra `{ct, hp, chenh = ct.getDonGiaDemChot() - hp.getDonGiaDemNiemYet()}`, sau đó `.filter(a -> (long) a[2] > 0)` và `.sorted` giảm dần theo mức chênh lệch.
  > - Bên **C#**: viết bằng `let giaNY = ct.Phong.HangPhong.DonGiaDemNiemYet`, `let chenhLech = ct.DonGiaDemChot - giaNY`, `where chenhLech > 0` và `orderby chenhLech descending`.
  > - Chạy số **`23`**: hai bên cùng lọc ra **4 lượt phòng** tăng giá mùa cao điểm: `DP11-P401` (+500,000), `DP05-P301` (+400,000), `DP03-P202` (+300,000) và `DP12-P203` (+150,000)."

#### Câu 24 (`Q24`): Điểm đánh giá trung bình theo từng hạng phòng *(NULL-safe)*
- **[Thao tác]:** Cuộn tới `q24` (`TruyVan.java` L526) và `Q24` (`TruyVan.cs` L607) → gõ `24` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "**Câu 24** tính điểm đánh giá trung bình cho từng hạng phòng và xử lý chuẩn giá trị `NULL` khi hạng phòng chưa có ai chấm điểm.
  > - Bên **Java**: với mỗi `HangPhong`, em lọc danh sách `coDiem` gồm các chi tiết thuộc hạng đó có `DiemDanhGia != null`, rồi gọi `.mapToDouble(ChiTietDatPhong::getDiemDanhGia).average()` trả về `OptionalDouble`. Nếu `avg.isPresent()` thì lấy điểm, ngược lại gán `null` để hàm `fmtScore` in chữ **`NULL`** thay vì ép sai thành `0.00`.
  > - Bên **C#**: dùng `let danhGia = hp.Phongs.SelectMany(p => p.ChiTietDatPhongs).Where(ct => ct.DiemDanhGia != null)`, rồi `DiemTB = danhGia.Average(ct => ct.DiemDanhGia)` — vì `DiemDanhGia` là `decimal?`, LINQ to SQL tự trả `null` khi tập rỗng.
  > - Chạy số **`24`**: hai bên khớp từng dòng: `DLX = 9.25`, `STD = 8.80`, `SUI = 9.30` và riêng `PEN` Penthouse có 0 lượt chấm hiển thị chuẩn **`NULL`** ạ."

#### Câu 25 (`Q25`): Khách hàng có tổng chi tiêu hoàn tất `>=` mức trung bình hệ thống
- **[Thao tác]:** Cuộn tới `q25` (`TruyVan.java` L545) và `Q25` (`TruyVan.cs` L629) → gõ `25` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "**Câu 25** là truy vấn so sánh với ngưỡng trung bình toàn hệ thống (tương đương Subquery hai tầng).
  > - Ở **Bước 1**, cả Java (dùng `groupingBy(DatPhong::getMaKH)`) và C# (tính `PhaiThu` từ SQL Server rồi `GroupBy` theo khách) đều tổng hợp ra `chiTieuTheoKhach` của các khách đã có đơn `HOAN_TAT`.
  > - Ở **Bước 2**, em tính trung bình cộng của danh sách này ra biến `mucTB = 11,781,000 VNĐ` (làm tròn nguyên VNĐ bằng `BigDecimal` bên Java và `Math.Round` bên C#).
  > - Ở **Bước 3**, em mới lọc `.filter` / `.Where(c => c.TongChiTieu >= mucTB)` và sắp giảm dần.
  > - Chạy số **`25`**: hai bên cùng in ngưỡng trung bình `11,781,000 VNĐ` và lọc ra đúng **2 khách hàng vượt chuẩn**: `KH03` Lê Hoàng Bách (`20,570,000`) và `KH04` Công ty Sao Việt (`17,544,000`)."

#### Câu 26 (`Q26`): Phòng đạt điểm đánh giá TB cao nhất mỗi hạng phòng *(giữ đồng hạng)*
- **[Thao tác]:** Cuộn tới `q26` (`TruyVan.java` L581) và `Q26` (`TruyVan.cs` L676) → gõ `26` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "Từ câu 26 đến câu 28 là cụm **Top-N giữ đồng hạng**. Ở **Câu 26**, em tìm phòng có điểm trung bình cao nhất trong mỗi hạng phòng mà không làm rớt các phòng đồng hạng.
  > - Bước 1: em tính `diemPhong` — danh sách các phòng có ít nhất 1 lượt đánh giá kèm `DiemTB` làm tròn 2 chữ số thập phân. Bên **Java** em dùng `flatMap` trả về `Stream.empty()` nếu phòng chưa có điểm, hoặc `Stream.<Object[]>of(...)` nếu có; bên **C#** em lọc `p.ChiTietDatPhongs.Any(ct => ct.DiemDanhGia != null)` rồi `Average`.
  > - Bước 2 (điểm ăn tiền giữ đồng hạng): thay vì dùng `Take(1)`, với từng phòng `x`, em tính `maxHang` bằng `diemPhong.Where(y => y.MaHang == x.MaHang).Max(y => y.DiemTB)` rồi giữ tất cả phòng thỏa `x.DiemTB == maxHang` (bên Java so bằng `Double.compare == 0`).
  > - Chạy số **`26`**: thầy thấy ở hạng Deluxe `DLX`, cả hai phòng **`P201` và `P202`** cùng đạt **`9.50`** nên đều được giữ nguyên, cùng với `P101 (8.80)` và `P301 (9.30)` ạ."

#### Câu 27 (`Q27`): Dịch vụ có doanh thu cao nhất trong từng nhóm dịch vụ *(giữ đồng hạng)*
- **[Thao tác]:** Cuộn tới `q27` (`TruyVan.java` L612) và `Q27` (`TruyVan.cs` L711) → gõ `27` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "**Câu 27** áp dụng đúng kỹ thuật giữ đồng hạng của câu 26 cho doanh thu từng dịch vụ trong mỗi nhóm dịch vụ.
  > - Bước 1 tính bảng `dtDichVu` gồm các dịch vụ có tổng doanh thu `> 0` (tự động bỏ qua nhóm `MICE` chưa có doanh thu).
  > - Bước 2 với mỗi dòng `x`, tìm `maxNhom` là doanh thu lớn nhất trong cùng `MaNhomDV` rồi lọc `x.DoanhThu == maxNhom`, sắp theo `MaNhomDV` và `MaDV`.
  > - Chạy số **`27`**: cả Java và C# đều khớp 5 dòng rất đẹp: `FNB` có `DV01` (2,200,000), `LAU` giữ đủ cặp đồng hạng `DV06` & `DV07` (cùng **400,000**), và `SPA` giữ đủ cặp đồng hạng `DV04` & `DV05` (cùng **1,500,000**)."

#### Câu 28 (`Q28`): Top 3 mức số lượng dịch vụ bán chạy nhất *(giữ đồng hạng)*
- **[Thao tác]:** Cuộn tới `q28` (`TruyVan.java` L639) và `Q28` (`TruyVan.cs` L738) → gõ `28` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "**Câu 28** tìm Top 3 **mức số lượng** dịch vụ bán chạy nhất (tương đương `DENSE_RANK <= 3`).
  > - Bước 1: em tổng hợp `thongKeDV` gồm `tongSL` và `doanhThu` của từng dịch vụ bán được (`tongSL > 0`).
  > - Bước 2: để không cắt mất dịch vụ đồng hạng ở vị trí thứ 3, em trích tập **3 mức số lượng lớn nhất không trùng nhau**: bên **Java** là `.map(...).distinct().sorted(Comparator.reverseOrder()).limit(3).collect(Collectors.toSet())`; bên **C#** là `.Select(x => x.tongSL).Distinct().OrderByDescending(sl => sl).Take(3).ToList()` — bước này lấy ra đúng 3 mốc là `10`, `6` và `4`.
  > - Bước 3: lọc mọi dịch vụ có `tongSL` nằm trong tập 3 mốc đó (`top3Muc.contains(...)` / `top3MucSL.Contains(...)`).
  > - Chạy số **`28`**: hai bên khớp đúng **4 dịch vụ**: `DV01` (10 suất), `DV05` (6 lượt), và đồng hạng mức thứ 3 là `DV03` và `DV07` (cùng 4 đơn vị)."

#### Câu 29 (`Q29`): Phép chia quan hệ — Khách hàng đã lưu trú ở TẤT CẢ các hạng phòng
- **[Thao tác]:** Cuộn tới `q29` (`TruyVan.java` L671) và `Q29` (`TruyVan.cs` L766) → gõ `29` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "**Câu 29** cài đặt **Phép chia quan hệ (Relational Division)** — tìm khách hàng đã thực sự lưu trú qua **tất cả** các hạng phòng của khách sạn.
  > - Dòng đầu tiên, em đếm tổng số hạng phòng toàn khách sạn `tongSoHang = 4` (`db.HangPhongs.Count()` / `s.hangPhongs.getAll().size()`).
  > - Tiếp theo, với từng khách hàng `kh`, em chỉ lấy các đơn có trạng thái `"DANG_LUU_TRU"` hoặc `"HOAN_TAT"` (tức là đã thực sự ở, không tính đơn mới đặt trước hay đơn hủy), sau đó trải phẳng sang `ChiTietDatPhong` (`flatMap` bên Java / `SelectMany` bên C#), ánh xạ sang mã hạng phòng `MaHang`, loại trùng bằng `distinct()`, rồi đếm `soHangDaO`.
  > - Cuối cùng so sánh `soHangDaO == tongSoHang`.
  > - Chạy số **`29`**: hai bên tìm ra **duy nhất 1 khách hàng** là anh **`KH03` — Lê Hoàng Bách (`4/4`)**. Riêng Công ty `KH04` ở câu 12 có 4 hạng nhưng hạng Penthouse ở đơn `DP11` mới ở trạng thái `DA_XAC_NHAN` chưa nhận phòng, nên bị loại hoàn toàn chính xác ạ."

#### Câu 30 (`Q30`): Báo cáo hiệu suất nhân sự đa vai trò *(Lập đơn vs Thu ngân)*
- **[Thao tác]:** Cuộn tới `q30` (`TruyVan.java` L695) và `Q30` (`TruyVan.cs` L789) → gõ `30` ở cả 2 Terminal.
- **Lời thoại chi tiết từng dòng:**
  > "Và cuối cùng là **Câu 30**: báo cáo hiệu suất nhân sự đa vai trò, gộp hai nhánh nghiệp vụ độc lập là lập hợp đồng (`DatPhong`) và thu ngân (`PhieuThu`) trên cùng một bảng nhân viên, vẫn giữ cả nhân viên mới chưa phát sinh giao dịch.
  > - Bên **Java**: em duyệt `s.nhanViens`, trong `.map(nv -> ...)` nhánh 1 đếm `soDonLap` từ `datPhongs` theo `MaNVTao` (khác `"DA_HUY"`), nhánh 2 lọc `phieuNV` từ `phieuThus` theo `MaNVThu` để lấy `soPhieuThu` và cộng `tongThu`, rồi sắp giảm dần theo `tongThu` và tăng theo `MaNV`.
  > - Bên **C#**: rất gọn nhờ 2 quan hệ 1–N riêng biệt `nv.DatPhongs` và `nv.PhieuThus`: `let soDonLap = nv.DatPhongs.Count(dp => dp.TrangThaiDP != "DA_HUY")`, `let soPhieuThu = nv.PhieuThus.Count()`, và `let tongTienThu = nv.PhieuThus.Sum(pt => (decimal?)pt.SoTien) ?? 0m`, rồi `orderby tongTienThu descending, nv.MaNV`.
  > - Chạy số **`30`**: hai bên khớp trọn vẹn **4 nhân viên**: anh `NV02` Ngô Quang Huy thu nhiều nhất (`10` phiếu — `30,220,000 VNĐ`, kiêm lập `1` đơn), quản lý `NV03` Trịnh Mai Anh lập `3` đơn và thu `20,504,000 VNĐ`, lễ tân `NV01` Đỗ Thu Trang lập nhiều đơn nhất (`7` đơn, kiêm thu cọc `3,900,000 VNĐ`), và nhân viên mới `NV04` Bùi Minh Khôi vẫn hiển thị đầy đủ `0 - 0 - 0` ạ."

---

## PHẦN 6: TỔNG KẾT & LỜI CẢM ƠN (24:00 – 25:00)
**[Trên màn hình]:** Giữ màn hình chia đôi hiển thị menu `Main.java` (trái) và `Program.cs` (phải).

> **Lời thoại (Thành viên C):**
> "Tổng kết lại, nhóm em đã xây dựng hoàn chỉnh hệ thống **SmartStay MIS** gồm:
> - Cơ sở dữ liệu **SQL Server chuẩn 3NF** với 10 thực thể, 10 liên kết, đầy đủ ràng buộc toàn vẹn và 93 bản ghi mẫu.
> - Một project **Java (IntelliJ IDEA)** và một project **C# (Visual Studio 2022)** có cấu trúc thư mục tương ứng 1–1 (`dao`, `enums`, `interfaces`, `model`, `observer`, `query`, `exceptions`, `strategies`, `services`, `reporting`, `testing`), tích hợp **2 cây kế thừa TPH**, **Observer**, **Strategy**, **State Machine** và bộ **24 Automated Unit Tests** đạt 100%.
> - Về mặt kỹ thuật, phiên bản C# kết nối và thực thi trực tiếp **30 câu truy vấn bằng LINQ to SQL trên SQL Server**, đi kèm **Demo DAO CRUD 5 bước** và **Giao diện Desktop WinForms 4 Tab**; đồng thời đối chiếu với phiên bản **Java Stream API** cho kết quả khớp tuyệt đối **271/271 dòng**.
>
> Nhóm em xin chân thành cảm ơn thầy đã dành thời gian theo dõi video báo cáo. Nhóm em rất mong nhận được những góp ý của thầy để hoàn thiện hệ thống tốt hơn ạ. Dạ nhóm em xin chào thầy!"
