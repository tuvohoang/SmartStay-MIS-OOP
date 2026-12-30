# SMARTSTAY MIS — HỆ THỐNG QUẢN LÝ ĐẶT PHÒNG KHÁCH SẠN & DỊCH VỤ LƯU TRÚ

**SmartStay MIS** là đồ án cuối kỳ môn **Lập trình Hướng đối tượng (OOP)** kết hợp **Hệ thống Thông tin Quản lý (MIS)**, thiết kế Cơ sở dữ liệu chuẩn hóa **3NF/BCNF** trên **Microsoft SQL Server**, triển khai đồng bộ theo kiến trúc phân tầng chuẩn (`cotloi`, `mohinh`, `ngoaile`, `DAO` + các tầng mở rộng) trên cả hai ngôn ngữ:
- **Phiên bản chính C# (.NET Framework 4.7.2 — Visual Studio 2022):** Kết nối trực tiếp SQL Server qua **LINQ to SQL (`.dbml`)**, ánh xạ kế thừa đơn bảng (**2 cây TPH**: `KhachHang` & `NhanVien`), kèm **Giao diện Đồ họa Desktop WinForms 4 Tab** và **Console Runner**.
- **Phiên bản đối chiếu Java (JDK 17/21):** Kiến trúc package đồng nhất 1–1 với C#, xử lý bộ **30 câu truy vấn bằng Java Stream API & Lambdas**, cho kết quả khớp `100%` (`269/269` dòng) với C# LINQ to SQL.

---

## 1. Tổng quan Kiến trúc & Điểm nhấn Kỹ thuật

| Hạng mục | Giải pháp Kỹ thuật Triển khai |
| :--- | :--- |
| **Cơ sở dữ liệu (SQL Server 3NF)** | 10 bảng chuẩn **3NF**, 10 liên kết `1 — 0..N`, ràng buộc toàn vẹn phân lớp `CK_KhachHang_TPH`, `CK_NhanVien_VaiTro`, `UNIQUE(MaDP, SoPhong)`, kiểm tra miền giá trị `CHECK` và Covering Indexes tối ưu SARGable. |
| **Ánh xạ 2 Cây Kế thừa TPH** | Ánh xạ trực tiếp từ `SmartStay.dbml` sang 2 cây kế thừa đa hình:<br>• `abstract KhachHang` → `KhachVangLai`, `KhachThanhVien`, `KhachDoanhNghiep`<br>• `abstract NhanVien` → `NvLeTan`, `NvThuNgan`, `NvQuanLy` |
| **Tổ chức Mã nguồn Phân tầng** | Chuẩn hóa đồng bộ giữa C# và Java: `cotloi/` (Interfaces, Enums, Records/Policies, Value Object, Events), `mohinh/` (chia 5 phân hệ: `khachhang`, `nhanvien`, `phong`, `datphong`, `dichvu` kèm Nested Classes), `ngoaile/` (7 lớp ngoại lệ riêng biệt), `DAO/` (6 lớp DAO chuyên biệt). |
| **Design Patterns & Ngôn ngữ** | **State Machine** (5 trạng thái hợp đồng), **Strategy Pattern** (giá mùa cao điểm, phương thức thanh toán, phụ thu trả trễ 3 bậc, phí phạt hủy đơn 3 bậc), **Observer / Multi-cast Event** (`AuditLogObserver` & `LoyaltyUpgradeObserver` tự nâng hạng thẻ VIP), **Operator Overloading (`&`)** trên `KhoangNgayLuuTru`, **Generic Constraint** (`CsvReportExporter<T> where T : class`). |
| **Giao diện & Tiện ích Thực tế** | **C# WinForms Desktop (4 Tab)** + **C# Console** + **Java Console**, CRUD giao dịch sống xuống SQL Server, Đổi lịch có giới hạn (`ICoTheDoiLich`), Kiểm soát quyền VIP Lounge (`IKiemSoatQuyenTruyCap`), xuất Hóa đơn **Guest Folio (`.txt`)**, xuất **CSV (UTF-8 BOM)** và Reset 93 bản ghi gốc 1 chạm. |
| **Truy vấn & Kiểm thử Đơn vị** | **30 câu truy vấn nghiệp vụ & phân tích (`Q01` → `Q30`)** chia 6 nhóm kỹ thuật + **24 Automated Unit Tests (`UT01` → `UT24`)** đạt `100% PASS` trên cả C# và Java. |

---

## 2. Cấu trúc Thư mục Dự án

```text
DoAn_QLKhachSan_SmartStay/
├── BaoCaoSmartStay.docx                     # Báo cáo dự án cuối kỳ định dạng Word (.docx)
├── BAO_CAO_DU_AN_CUOI_KY.md                 # Báo cáo dự án cuối kỳ định dạng Markdown (kèm bảng 30 câu SQL/LINQ/Stream)
├── README.md                                # Tài liệu hướng dẫn chính thức (file này)
├── BANG_THIET_KE_HE_THONG.md                # Đặc tả thiết kế hệ thống, 12 Business Rules & 30 truy vấn
├── ERD_SmartStay.puml / .svg                # Lược đồ ERD 10 thực thể chuẩn 3NF (PlantUML & Vector SVG)
├── UML_OOP_SmartStay.puml / .svg            # Sơ đồ kiến trúc lớp OOP & Design Patterns
├── database/
│   └── SmartStay.sql                        # Script T-SQL tạo CSDL SmartStayDB + 93 bản ghi dữ liệu mẫu
├── CSharp/                                  # PHIÊN BẢN CHÍNH — Visual Studio 2022 (.NET Framework 4.7.2)
│   ├── SmartStay.sln                        # Solution gồm 2 Project: SmartStay (Core/Console) & SmartStay.WinForms
│   ├── SmartStay/
│   │   ├── cotloi/                          # Interfaces (ICoTheDatPhong, ICoTheDoiLich, IKiemSoatQuyenTruyCap,
│   │   │                                    # IBillable, ICancellable, ILangNgheSuKienDatPhong), Enums,
│   │   │                                    # ChinhSachDatPhong, KhoangNgayLuuTru (toán tử &), Result<T>
│   │   ├── mohinh/                          # 5 phân hệ thực thể nghiệp vụ (16 lớp):
│   │   │   ├── khachhang/                   # KhachHang (abstract), KhachVangLai, KhachThanhVien, KhachDoanhNghiep
│   │   │   ├── nhanvien/                    # NhanVien (abstract), NvLeTan, NvThuNgan, NvQuanLy
│   │   │   ├── phong/                       # HangPhong (+ TieuChuanHangPhong), Phong (+ ViTriPhong)
│   │   │   ├── datphong/                    # DatPhong (Aggregate Root), ChiTietDatPhong, PhieuThu
│   │   │   └── dichvu/                      # NhomDichVu, DichVu, SuDungDichVu
│   │   ├── ngoaile/                         # 7 lớp ngoại lệ nghiệp vụ tách riêng từng file
│   │   ├── DAO/                             # 6 lớp DAO: KhachHangDAO, NhanVienDAO, PhongDAO,
│   │   │                                    # DatPhongDAO, DichVuDAO, PhieuThuDAO
│   │   ├── Data/SmartStay.dbml              # LINQ to SQL ORM Mapping (10 bảng + 2 cây kế thừa TPH)
│   │   ├── chienluoc/                       # Chiến lược giá mùa, thanh toán, trả phòng trễ & hủy đơn
│   │   ├── sukien/                          # AuditLogObserver & LoyaltyUpgradeObserver
│   │   ├── nghiepvu/                        # BookingService (Live SQL CRUD) & DatabaseResetService
│   │   ├── truyvan/                         # SmartStayQueries (30 câu LINQ to SQL) & SmartStayQueryCatalog
│   │   ├── baocao/                          # HotelFolioFormatter & CsvReportExporter<T>
│   │   ├── kiemthu/SmartStayUnitTests.cs    # Bộ 24 Automated Unit Tests (UT01 -> UT24)
│   │   └── Main.cs                          # Điểm khởi chạy Console & CLI Runner
│   └── SmartStay.WinForms/                  # Giao diện Đồ họa Desktop 4 Tab (Startup Project mặc định)
│       ├── MainForm.cs
│       └── Program.cs
└── Java/                                    # PHIÊN BẢN ĐỐI CHIẾU — JDK 17/21 (OOP & Java Stream API)
    ├── .vscode/                             # Cấu hình chạy UTF-8 trực tiếp trên VS Code / Antigravity IDE
    └── src/
        ├── cotloi/                          # Đồng bộ hoàn toàn với CSharp/SmartStay/cotloi
        ├── mohinh/                          # Đồng bộ 5 phân hệ: khachhang, nhanvien, phong, datphong, dichvu
        ├── ngoaile/                         # Đồng bộ 7 lớp ngoại lệ nghiệp vụ
        ├── DAO/                             # SmartStayDatabase (93 bản ghi) + 6 lớp DAO tương ứng
        ├── chienluoc/                       # Các lớp Strategy định giá, thanh toán, trả trễ, hủy đơn
        ├── sukien/                          # AuditLogObserver & LoyaltyUpgradeObserver
        ├── nghiepvu/BookingService.java     # Điều phối nghiệp vụ & kịch bản Demo OOP
        ├── truyvan/SmartStayStreamQueries.java # 30 câu truy vấn Java Stream API & Lambdas
        ├── baocao/HotelFolioFormatter.java  # Trình xuất Hóa đơn Guest Folio
        ├── kiemthu/SmartStayUnitTests.java  # Bộ 24 Automated Unit Tests (UT01 -> UT24)
        └── Main.java                        # Điểm khởi chạy chính phiên bản Java
```

---

## 3. Yêu cầu Môi trường

- **Hệ điều hành:** Windows 10 / 11.
- **Cơ sở dữ liệu:** Microsoft SQL Server LocalDB (`(localdb)\MSSQLLocalDB`), SQL Server Express hoặc Developer Edition.
- **Môi trường C#:** Visual Studio 2022 (workload *.NET desktop development* + *LINQ to SQL tools*), `.NET Framework 4.7.2` trở lên.
- **Môi trường Java:** JDK 17 hoặc JDK 21.

---

## 4. Hướng dẫn Cài đặt & Khởi chạy

### Bước 1: Khởi tạo Cơ sở dữ liệu SQL Server
```powershell
sqllocaldb start MSSQLLocalDB
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -f 65001 -i "database\SmartStay.sql"
```

### Bước 2: Chạy Phiên bản C# Chính (WinForms GUI & Console)

#### Cách A — Mở trong Visual Studio 2022
1. Mở file `CSharp\SmartStay.sln`.
2. Nhấn **`F5`** để chạy ngay giao diện đồ họa **`SmartStay.WinForms`** (4 Tab: 30 Truy vấn LINQ & Xuất CSV, Quầy Lễ tân tạo đơn đa hình, Quầy Thu ngân & Hóa đơn Folio, Kiểm định 24 Unit Tests & Nhật ký Observer).
3. Để chạy giao diện **Console**: chuột phải project **`SmartStay`** → **Set as Startup Project** → **`Ctrl + F5`**.

#### Cách B — Biên dịch & Kiểm thử qua Dòng lệnh (MSBuild CLI)
```powershell
& "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" "CSharp\SmartStay.sln" /t:Build /p:Configuration=Release

# Chạy 24 Unit Tests tự động (C#)
.\CSharp\SmartStay\bin\Release\SmartStay.exe --run-tests

# Chạy toàn bộ 30 câu truy vấn LINQ to SQL
.\CSharp\SmartStay\bin\Release\SmartStay.exe --queries-only
```

### Bước 3: Chạy Phiên bản Java (OOP, DAO & Stream API)
```powershell
cd Java
New-Item -ItemType Directory -Force -Path bin | Out-Null
javac -encoding UTF-8 -d bin (Get-ChildItem -Path src -Filter *.java -Recurse | ForEach-Object { $_.FullName })

# Chạy 24 Unit Tests tự động (Java)
java -Dfile.encoding=UTF-8 -cp bin Main --run-tests

# Chạy toàn bộ 30 câu truy vấn Java Stream API
java -Dfile.encoding=UTF-8 -cp bin Main --queries-only

# Chạy Menu tương tác hoặc trọn bộ Demo OOP + 24 Tests + 30 Truy vấn
java -Dfile.encoding=UTF-8 -cp bin Main
```

---

## 5. Hồ sơ Thiết kế & Báo cáo Liên quan

- **Báo cáo cuối kỳ (Word & Markdown):** [BaoCaoSmartStay.docx](./BaoCaoSmartStay.docx) · [BAO_CAO_DU_AN_CUOI_KY.md](./BAO_CAO_DU_AN_CUOI_KY.md)
- **Đặc tả thiết kế chi tiết:** [BANG_THIET_KE_HE_THONG.md](./BANG_THIET_KE_HE_THONG.md)
- **Lược đồ CSDL Quan hệ 3NF (ERD):** [ERD_SmartStay.puml](./ERD_SmartStay.puml) · [ERD_SmartStay.svg](./ERD_SmartStay.svg)
- **Sơ đồ Kiến trúc Lớp OOP & Design Patterns:** [UML_OOP_SmartStay.puml](./UML_OOP_SmartStay.puml) · [UML_OOP_SmartStay.svg](./UML_OOP_SmartStay.svg)
