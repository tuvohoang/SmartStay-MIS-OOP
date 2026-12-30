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
- Với mỗi câu: cuộn code 2 bên tới đúng hàm `Qxx`, giải thích ngắn **Nghiệp vụ + Toán tử Java vs C#**, rồi **gõ số câu** ở cả 2 Terminal để thầy thấy kết quả khớp 100%!

### Cụm 1: Câu Q01 → Q10 (Lọc SARGable, Khoảng ngày, Anti-Join & Cảnh báo — Thành viên A)
- **Q01 (Đơn nhận phòng tháng 10/2026):** Lọc khoảng nửa mở `[01/10, 01/11)` để tối ưu chỉ mục SARGable. Java dùng `filter` + `sorted`; C# dùng `Where` + `OrderBy/ThenBy`. → Gõ `1` cả 2 bên: khớp đúng **6 hợp đồng** (`DP04` → `DP11`).
- **Q02 (Tìm phòng trống `[10/10, 13/10)`):** Dùng phép kiểm tra không giao lịch nửa mở `!(NhanCu < DenMoi && TuMoi < TraCu)` kết hợp loại phòng bảo trì (`P103`, `P402`). Java dùng `noneMatch`, C# dùng `!Any(...)`. → Gõ `2`: khớp **5 phòng trống**, đặc biệt **`P101` được nhận diện trống** dù `DP06` trả sáng `10/10`!
- **Q03 (Chi tiết phòng hợp đồng `DP05`):** Kết nối `ChiTietDatPhong → Phong → HangPhong`. → Gõ `3`: khớp 3 phòng đoàn công ty Sao Việt (`P101, P201, P301`).
- **Q04 (Sổ thu ngân hợp đồng `DP05`):** Nối `PhieuThu → NhanVien`, sắp xếp theo thời điểm thu. → Gõ `4`: khớp 3 phiếu (`PT09` cọc 3M, `PT07` đợt 5M, `PT08` quyết toán 9.544M).
- **Q05 (Phân lớp khách hàng `MEMBER` & `CORPORATE`):** Minh họa đa hình phân lớp TPH (`!(k instanceof KhachVangLai)` bên Java vs `LoaiKhach != "STANDARD"` bên C#). → Gõ `5`: khớp 6 khách hàng (4 Thành viên, 2 Doanh nghiệp).
- **Q06 (Phòng sẵn sàng chưa từng có lượt đặt hợp lệ — Anti-Join):** Loại đơn `DA_HUY`. → Gõ `6`: khớp đúng **`P102`** (chỉ từng dính đơn hủy `DP10`) và **`P302`** (chưa từng đặt).
- **Q07 (Khách hàng chưa từng đặt đơn nào — Left Anti-Join):** → Gõ `7`: khớp **`KH07` (Võ Ngọc Hân)** và **`KH08` (Đặng Gia Bảo)**.
- **Q08 (Dịch vụ chưa từng được sử dụng):** → Gõ `8`: khớp **`DV08`** và **`DV09`** (Phòng họp VIP MICE).
- **Q09 (Hợp đồng quá hạn chưa thu đủ tiền cọc):** Dùng `COALESCE` / `(decimal?)Sum ?? 0` để xử lý hợp đồng chưa có phiếu thu nào. → Gõ `9`: khớp đúng **`DP09`** (cọc yêu cầu `1,200,000`, đã thu `0`).
- **Q10 (Cảnh báo lượt trả phòng trễ sau 12:00 trưa):** Java dùng `isAfter(12:00)`, C# LINQ to SQL dùng `SqlMethods.DateDiffSecond(...) > 0`. → Gõ `10`: khớp **`CT04` (`P401` — 13:30)** và **`CT06` (`P203` — 14:15)**.

### Cụm 2: Câu Q11 → Q20 (Tổng hợp `GROUP BY`, `HAVING`, Đối soát công nợ & Dòng tiền — Thành viên B)
- **Q11 (Công suất theo Hạng phòng — `LEFT JOIN`):** Đếm số phòng vật lý, số lượt đặt hợp lệ và tổng đêm bán. → Gõ `11`: khớp đủ 4 hạng (`STD, DLX, SUI, PEN`).
- **Q12 (Khách hàng thân thiết có `>= 2` đơn hợp lệ — `HAVING`):** Đếm số hợp đồng và số hạng phòng distinct. → Gõ `12`: khớp 4 khách (`KH03`, `KH02`, `KH04`, `KH01`).
- **Q13 (Thống kê tiêu thụ & doanh thu từng Dịch vụ):** Giữ nguyên cả dịch vụ có doanh thu `0` (`DV08, DV09`). → Gõ `13`: khớp đủ 9 dịch vụ.
- **Q14 (Khối lượng công việc từng Nhân viên):** Tổng hợp từ 2 nhánh `DatPhong` và `PhieuThu`, giữ nguyên **`NV04` (0 đơn, 0 phiếu)**. → Gõ `14`: khớp đủ 4 nhân viên.
- **Q15 (Thống kê tỷ lệ sẵn sàng theo Tầng):** Java `Collectors.groupingBy(Phong::getTang)`, C# `GroupBy(p => p.Tang)`. → Gõ `15`: khớp 4 tầng (Tầng 1–4).
- **Q16 (Bảng đối soát công nợ toàn diện các đơn còn nợ > 0):** Tính đa nhánh Tiền phòng + Tiền DV − Giảm giá − Đã thu (bên C# dùng `Math.Floor(expr + 0.5m)` tương thích SQL Server). → Gõ `16`: khớp đúng 5 hợp đồng đang còn công nợ, sắp giảm dần từ **`DP11` (`8,940,000`)** xuống **`DP06` (`2,065,000`)**.
- **Q17 (Hợp đồng tất toán đủ 100% qua `>= 2` phiếu thu):** → Gõ `17`: khớp đúng 3 hợp đồng **`DP02`**, **`DP03`**, **`DP05`**.
- **Q18 (Báo cáo thực thu theo Năm – Tháng):** Java nhóm theo `YearMonth`, C# nhóm theo `new { Year, Month }`. → Gõ `18`: khớp 4 mốc thời gian (`08/2026`, `09/2026`, `10/2026`, `01/2027`).
- **Q19 (Đối soát dòng tiền theo Phương thức thanh toán & tỷ trọng %):** → Gõ `19`: khớp 3 phương thức (`QR_CHUYEN_KHOAN`, `THE_NGAN_HANG`, `TIEN_MAT`) với tổng tỷ trọng 100%.
- **Q20 (Doanh thu bình quân mỗi đêm phòng — ADR theo hạng):** → Gõ `20`: khớp ADR cả 4 hạng (từ Standard `800,000` đến Penthouse `6,250,000`).

### Cụm 3: Câu Q21 → Q30 (Phân tích chuyên sâu, Xử lý `NULL`, Giữ đồng hạng & Phép chia quan hệ — Thành viên C)
- **Q21 (Xếp hạng tổng chi tiêu thực tế khách hàng từ đơn `HOAN_TAT`):** → Gõ `21`: dẫn đầu là **`KH03` (`20,570,000`)**, kế tiếp **`KH04` (`17,544,000`)**, giữ nguyên các khách `0 VNĐ` cuối bảng.
- **Q22 (Tỷ trọng doanh thu theo Nhóm dịch vụ):** Giữ nguyên nhóm `MICE = 0 VNĐ (0.00%)`. → Gõ `22`: khớp đủ 4 nhóm (`FNB`, `SPA`, `LAU`, `MICE`).
- **Q23 (Kiểm toán chênh lệch Giá chốt Snapshot vs Giá niêm yết):** So sánh `DonGiaDemChot != DonGiaDemNiemYet` để phát hiện các lượt bán mùa cao điểm. → Gõ `23`: khớp đúng 4 lượt (`DP11`, `DP05`, `DP03`, `DP12`).
- **Q24 (Điểm đánh giá trung bình từng Hạng phòng — xử lý `NULL` an toàn):** Riêng hạng `PEN` chưa có khách chấm điểm nên trả **`NULL`** thay vì `0.00`. → Gõ `24`: khớp 4 hạng (`DLX: 9.25`, `SUI: 9.30`, `STD: 8.80`, `PEN: NULL`).
- **Q25 (Hợp đồng có tiền dịch vụ phụ trợ > 25% tiền phòng):** → Gõ `25`: khớp đúng **`DP06` (`68.75%`)**, **`DP03` (`27.78%`)**, **`DP01` (`43.48%`)**.
- **Q26 (Phòng có điểm đánh giá TB cao nhất mỗi hạng — giữ đồng hạng):** Không dùng `Take(1)` làm rơi đồng hạng mà so sánh bằng `Max`. → Gõ `26`: giữ trọn cặp đồng hạng **`P201` và `P202` cùng `9.50`** ở hạng Deluxe!
- **Q27 (Dịch vụ bán chạy nhất mỗi Nhóm dịch vụ — giữ đồng hạng):** → Gõ `27`: khớp đúng top từng nhóm (`DV01`, `DV05`, `DV07`), bỏ qua nhóm `MICE` chưa bán.
- **Q28 (Hợp đồng có giá trị quyết toán cao nhất theo từng phân khúc khách TPH):** → Gõ `28`: khớp đại diện cao nhất mỗi phân khúc (`CORPORATE: DP05`, `MEMBER: DP02`, `STANDARD: DP03`).
- **Q29 (Phép chia quan hệ — Khách hàng đã lưu trú đủ TẤT CẢ 4/4 hạng phòng):** Đếm số mã hạng phòng distinct trên các đơn `DANG_LUU_TRU`/`HOAN_TAT` bằng tổng số hạng phòng toàn khách sạn. → Gõ `29`: khớp duy nhất **`KH03` (Lê Hoàng Bách — `4/4` hạng phòng)**!
- **Q30 (Đối soát nhân sự đa vai trò — vừa lập hợp đồng vừa thu tiền):** Phân loại tự động `Đa vai trò` / `Chuyên lễ tân` / `Chuyên thu ngân` / `Chưa phát sinh`. → Gõ `30`: khớp đủ 4 nhân viên (`NV01, NV02, NV03` đa vai trò, `NV04` chưa phát sinh).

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
