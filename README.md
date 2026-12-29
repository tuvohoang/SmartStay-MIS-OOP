# SMARTSTAY MIS — HỆ THỐNG QUẢN LÝ ĐẶT PHÒNG KHÁCH SẠN & DỊCH VỤ LƯU TRÚ

**SmartStay MIS** là đồ án Hệ thống Thông tin Quản lý (Management Information System) kết hợp Lập trình Hướng đối tượng (OOP) và Truy vấn Dữ liệu khai báo, được thiết kế chuẩn hóa **3NF/BCNF** trên **Microsoft SQL Server**, triển khai phiên bản chính bằng **C# (.NET Framework 4.7.2 — LINQ to SQL `.dbml`, Console & WinForms)** và phiên bản đối chiếu độc lập bằng **Java (OOP Đa tầng & Java Stream API)**.

---

## 1. Tổng quan Kiến trúc & Điểm nhấn Kỹ thuật

| Hạng mục | Giải pháp Kỹ thuật Triển khai |
| :--- | :--- |
| **Cơ sở dữ liệu (SQL Server)** | 10 bảng chuẩn **3NF**, 10 liên kết `1 — 0..N`, ràng buộc toàn vẹn phân lớp `CK_KhachHang_TPH`, `UNIQUE(MaDP, SoPhong)`, kiểm tra miền giá trị `CHECK` và Covering Indexes cho truy vấn SARGable. |
| **Cầu nối ORM & Kế thừa TPH** | Ánh xạ trực tiếp bảng `KhachHang` sang cây kế thừa OOP (`abstract class KhachHang` → `KhachVangLai`, `KhachThanhVien`, `KhachDoanhNghiep`) qua `[InheritanceMapping]` tự sinh từ `SmartStay.dbml`. |
| **4 Trụ cột OOP & Ngôn ngữ** | Đóng gói bất biến (`IReadOnlyList<T>`), Trừu tượng hóa, Kế thừa, Đa hình chính sách giá/cọc/thanh toán, Cây ngoại lệ nghiệp vụ riêng (`SmartStayDomainException`), Value Object `KhoangNgayLuuTru` (`IEquatable`, `IComparable`, nạp chồng toán tử `&`, `==`, `!=`), Generic Constraint (`IReportExporter<T> where T : class`). |
| **Design Patterns áp dụng** | **State Machine** (bảo vệ vòng đời 5 trạng thái hợp đồng), **Strategy Pattern** (định giá mùa cao điểm, phụ thu trả phòng trễ 3 bậc, phí phạt hủy đơn 3 bậc), **Observer / Multi-cast Event** (`AuditLogObserver` & `LoyaltyUpgradeObserver` tự động nâng hạng thẻ VIP), **Repository & Service Layer**, **Result Pattern (`Result<T>`)**. |
| **Giao diện Ứng dụng** | **C# WinForms Desktop (4 Tab trực quan)** + **C# Console Menu tương tác** + **Java Console Menu**, hỗ trợ CRUD giao dịch thực tế xuống SQL Server, kết xuất Hóa đơn **Hotel Guest Folio (`.txt`)**, xuất báo cáo **Excel CSV (UTF-8 BOM)** và khôi phục dữ liệu gốc 1 chạm. |
| **Truy vấn & Kiểm định** | **30 câu truy vấn phân tích & vận hành (`Q01` → `Q30`)** chia 6 nhóm kỹ thuật, kèm **20 Automated Unit Tests** đạt `100% PASS` trên cả C# và Java, đối chiếu khớp `269/269` dòng kết quả giữa hai ngôn ngữ. |

---

## 2. Cấu trúc Thư mục Dự án

```text
DoAn_QLKhachSan_SmartStay/
├── README.md                                # Tài liệu hướng dẫn chính thức (file này)
├── BANG_THIET_KE_HE_THONG.md                # Đặc tả thiết kế hệ thống, 12 Business Rules & 30 truy vấn
├── ERD_SmartStay.puml / .svg                # Lược đồ ERD 10 thực thể chuẩn 3NF (PlantUML & Vector SVG)
├── UML_OOP_SmartStay.puml / .svg            # Sơ đồ kiến trúc lớp OOP & Design Patterns
├── database/
│   └── SmartStay.sql                        # Script T-SQL tạo CSDL SmartStayDB + 93 bản ghi dữ liệu mẫu
├── CSharp/                                  # PHIÊN BẢN CHÍNH — Visual Studio 2022 (.NET Framework 4.7.2)
│   ├── SmartStay.sln                        # Solution gồm 2 Project: Core/Console & WinForms GUI
│   ├── SmartStay/                           # Project lõi nghiệp vụ, LINQ to SQL & Console App
│   │   ├── Common/                          # Result<T>, Value Object KhoangNgayLuuTru (Operator &)
│   │   ├── Data/SmartStay.dbml              # O/R Mapping 10 bảng + Kế thừa TPH KhachHang
│   │   ├── Domain/                          # Đa hình KhachHang, Aggregate DatPhong, Custom Exceptions
│   │   ├── Observers/                       # AuditLogObserver, LoyaltyUpgradeObserver
│   │   ├── Strategies/                      # Định giá mùa, Phương thức thanh toán, Trả trễ & Hủy đơn
│   │   ├── Reporting/                       # HotelFolioFormatter, CsvReportExporter<T>
│   │   ├── Services/                        # BookingService (Live SQL CRUD), DatabaseResetService
│   │   ├── Queries/                         # SmartStayQueries (30 câu LINQ to SQL) & QueryCatalog
│   │   ├── Testing/SmartStayUnitTests.cs    # Bộ 20 Unit Tests tự động
│   │   └── Program.cs                       # Giao diện Console tương tác & CLI Runner
│   └── SmartStay.WinForms/                  # Project Giao diện Đồ họa Desktop (4 Tab chức năng)
│       ├── MainForm.cs                      # Màn hình điều hành trung tâm
│       └── Program.cs
└── Java/                                    # PHIÊN BẢN ĐỐI CHIẾU — JDK 17/21 (OOP & Java Stream API)
    ├── .vscode/                             # Cấu hình chạy UTF-8 trực tiếp trên VS Code / Antigravity IDE
    └── src/vn/ute/smartstay/                # 42 lớp Java phân tầng: common, domain, observer,
                                             # strategy, repository, reporting, service, query, testing
```

---

## 3. Yêu cầu Môi trường

- **Hệ điều hành:** Windows 10 / 11.
- **Cơ sở dữ liệu:** Microsoft SQL Server LocalDB (`(localdb)\MSSQLLocalDB`), SQL Server Express hoặc Developer Edition.
- **Môi trường C#:** Visual Studio 2022 (workload *.NET desktop development* + thành phần *LINQ to SQL tools*), `.NET Framework 4.7.2` trở lên.
- **Môi trường Java:** JDK 17 hoặc JDK 21 (tương thích từ Java 11+).

---

## 4. Hướng dẫn Cài đặt & Khởi chạy

### Bước 1: Khởi tạo Cơ sở dữ liệu SQL Server
Mở PowerShell hoặc Command Prompt tại thư mục gốc của dự án và chạy:

```powershell
sqllocaldb start MSSQLLocalDB
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -f 65001 -i "database\SmartStay.sql"
```

*(Nếu sử dụng SQL Server Express hoặc instance khác, mở `database\SmartStay.sql` trong SSMS nhấn `F5`, sau đó cập nhật `Data Source=...` trong `CSharp\SmartStay\App.config` và `CSharp\SmartStay.WinForms\App.config`).*

### Bước 2: Chạy Phiên bản C# Chính (WinForms GUI & Console)

#### Cách A — Mở trong Visual Studio 2022
1. Mở file `CSharp\SmartStay.sln`.
2. Project mặc định khởi chạy là **`SmartStay.WinForms`** — nhấn **`F5`** (hoặc **`Ctrl + F5`**) để mở giao diện đồ họa 4 Tab:
   - **Tab 1:** Thực thi trực tiếp 30 câu truy vấn LINQ to SQL trên `DataGridView`, lọc động khoảng ngày phòng trống cho `Q02` và xuất báo cáo ra CSV (Excel).
   - **Tab 2:** Quầy Lễ tân — lọc phòng trống theo ngày, tự động tính chiết khấu & tiền cọc đa hình theo loại khách TPH, lưu hợp đồng mới xuống SQL Server.
   - **Tab 3:** Quầy Thu ngân — lập phiếu thu đa phương thức, Check-in, gọi dịch vụ phụ trợ, Check-out tính phụ thu trả trễ, hủy đơn tính phí phạt, chấm điểm đánh giá và xem/xuất Hóa đơn **Guest Folio**.
   - **Tab 4:** Bấm chạy **20 Unit Tests tự động** và theo dõi nhật ký `AuditLogObserver` / `LoyaltyUpgradeObserver`.
3. Nếu muốn chạy giao diện **Console tương tác**: chuột phải vào project **`SmartStay`** trong Solution Explorer → chọn **Set as Startup Project** → nhấn **`Ctrl + F5`**.

#### Cách B — Biên dịch & Kiểm thử qua Dòng lệnh (MSBuild CLI)
```powershell
& "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" "CSharp\SmartStay.sln" /t:Build /p:Configuration=Release

# Chạy 20 Unit Tests tự động (C#)
.\CSharp\SmartStay\bin\Release\SmartStay.exe --run-tests

# Chạy toàn bộ 30 câu truy vấn LINQ to SQL
.\CSharp\SmartStay\bin\Release\SmartStay.exe --queries-only
```

### Bước 3: Chạy Phiên bản Java (OOP & Stream API)
Mở thư mục `Java/` trong VS Code / Antigravity IDE, mở `src/vn/ute/smartstay/App.java` và nhấn **Run**, hoặc thực thi qua dòng lệnh:

```powershell
cd Java
New-Item -ItemType Directory -Force -Path bin | Out-Null
javac -encoding UTF-8 -d bin (Get-ChildItem -Path src -Filter *.java -Recurse | ForEach-Object { $_.FullName })

# Chạy 20 Unit Tests tự động (Java)
java -Dfile.encoding=UTF-8 -cp bin vn.ute.smartstay.App --run-tests

# Chạy Menu tương tác hoặc toàn bộ Demo OOP + 30 câu truy vấn Stream API
java -Dfile.encoding=UTF-8 -cp bin vn.ute.smartstay.App
```

---

## 5. Tài liệu Thiết kế & Lược đồ Liên quan

- **Đặc tả thiết kế chi tiết:** [BANG_THIET_KE_HE_THONG.md](./BANG_THIET_KE_HE_THONG.md)
- **Lược đồ CSDL Quan hệ 3NF (ERD):** [ERD_SmartStay.puml](./ERD_SmartStay.puml) · [ERD_SmartStay.svg](./ERD_SmartStay.svg)
- **Sơ đồ Kiến trúc Lớp OOP & Design Patterns:** [UML_OOP_SmartStay.puml](./UML_OOP_SmartStay.puml) · [UML_OOP_SmartStay.svg](./UML_OOP_SmartStay.svg)
