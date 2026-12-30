# SMARTSTAY MIS — HỆ THỐNG QUẢN LÝ ĐẶT PHÒNG KHÁCH SẠN & DỊCH VỤ LƯU TRÚ

**SmartStay MIS** là đồ án cuối kỳ môn **Lập trình Hướng đối tượng (OOP)** kết hợp **Hệ thống Thông tin Quản lý (MIS)**, thiết kế Cơ sở dữ liệu chuẩn hóa **3NF/BCNF** trên **Microsoft SQL Server**, triển khai đồng bộ theo kiến trúc phân tầng sạch (`dao`, `enums`, `interfaces`, `model`, `observer`, `query` + các tầng mở rộng) trên cả hai ngôn ngữ:
- **Phiên bản chính C# (.NET Framework 4.7.2 — Visual Studio 2022):** Kết nối trực tiếp SQL Server qua **LINQ to SQL (`.dbml`)**, ánh xạ kế thừa đơn bảng (**2 cây TPH**: `KhachHang` & `NhanVien`), kèm **Demo DAO CRUD 5 bước**, **Console Menu trực tiếp `1..30`** và **Giao diện Đồ họa Desktop WinForms 4 Tab**.
- **Phiên bản đối chiếu Java (JDK 17/21 — IntelliJ IDEA):** Kiến trúc package đồng nhất 1–1 với C#, xử lý bộ **30 câu truy vấn bằng Java Stream API & Lambdas**, cho kết quả khớp `100%` (`271/271` dòng) với C# LINQ to SQL.

---

## 1. Cấu trúc Thư mục Dự án (Đồng bộ 1–1 C# & Java)

```text
DoAn_QLKhachSan_SmartStay/
├── BaoCaoSmartStay.docx                        # Báo cáo dự án cuối kỳ định dạng Word (.docx)
├── BAO_CAO_DU_AN_CUOI_KY.md                    # Báo cáo dự án cuối kỳ định dạng Markdown (kèm bảng 30 câu)
├── KICH_BAN_THUYET_TRINH_VIDEO_SMARTSTAY.md    # Kịch bản thuyết trình video 6 phần chuẩn đối chiếu 2 màn hình
├── BANG_THIET_KE_HE_THONG.md                   # Đặc tả thiết kế hệ thống, 12 Business Rules & 30 truy vấn
├── ERD_SmartStay.puml / .svg                   # Lược đồ ERD 10 thực thể chuẩn 3NF (PlantUML & Vector SVG)
├── UML_OOP_SmartStay.puml / .svg               # Sơ đồ kiến trúc lớp OOP & Design Patterns
├── database/
│   └── SmartStay.sql                           # Script T-SQL tạo CSDL SmartStayDB + 93 bản ghi dữ liệu mẫu
├── CSharp/                                     # PHIÊN BẢN CHÍNH — Visual Studio 2022 (.NET Framework 4.7.2)
│   ├── SmartStay.sln                           # Solution gồm 2 Project: SmartStay & SmartStay.WinForms
│   ├── SmartStay/
│   │   ├── dao/                                # 6 lớp DAO (KhachHangDAO..PhieuThuDAO) + DaoDemo (CRUD 5 bước)
│   │   ├── enums/                              # LoaiKhachHang, TrangThaiDatPhong, VaiTroNhanVien
│   │   ├── interfaces/                         # IBillable, ICancellable, ICoTheDatPhong, ICoTheDoiLich,
│   │   │                                       # IKiemSoatQuyenTruyCap, ILangNgheSuKienDatPhong
│   │   ├── model/                              # 5 phân hệ (khachhang, nhanvien, phong, datphong, dichvu)
│   │   │                                       # + Value Object KhoangNgayLuuTru, ChinhSachDatPhong, Result<T>
│   │   ├── observer/                           # SuKienDatPhong, AuditLogObserver, LoyaltyUpgradeObserver
│   │   ├── query/                              # TruyVan.cs (30 câu LINQ to SQL) & SmartStayQueryCatalog.cs
│   │   ├── exceptions/                         # 7 lớp ngoại lệ nghiệp vụ kế thừa SmartStayDomainException
│   │   ├── strategies/                         # PricingStrategies, PaymentMethods, CheckoutAndCancelPolicies
│   │   ├── services/                           # BookingService (Live SQL CRUD) & DatabaseResetService
│   │   ├── reporting/                          # HotelFolioFormatter & CsvReportExporter<T>
│   │   ├── testing/SmartStayUnitTests.cs       # Bộ 24 Automated Unit Tests (UT01 -> UT24)
│   │   ├── Data/SmartStay.dbml                 # LINQ to SQL O/R Mapping (10 bảng + 2 cây kế thừa TPH)
│   │   └── Program.cs                          # Console Menu trực tiếp (1..30, 31: Demo DAO, 32..35, 99)
│   └── SmartStay.WinForms/                     # Giao diện Đồ họa Desktop 4 Tab (Startup Project mặc định)
└── Java/                                       # PHIÊN BẢN ĐỐI CHIẾU — IntelliJ IDEA / JDK 17–21
    └── src/
        ├── dao/                                # SmartStayDatabase (93 bản ghi) + 6 DAO + DaoDemo (CRUD 5 bước)
        ├── enums/                              # Đồng bộ 1-1 với CSharp/SmartStay/enums
        ├── interfaces/                         # Đồng bộ 1-1 với CSharp/SmartStay/interfaces
        ├── model/                              # Đồng bộ 5 phân hệ + Entity, KhoangNgayLuuTru, ChinhSachDatPhong, Result
        ├── observer/                           # SuKienDatPhong, AuditLogObserver, LoyaltyUpgradeObserver
        ├── query/TruyVan.java                  # 30 câu truy vấn Java Stream API & Lambdas
        ├── exceptions/                         # 7 lớp ngoại lệ nghiệp vụ
        ├── strategies/                         # Các chiến lược định giá, thanh toán, trả trễ & hủy đơn
        ├── services/BookingService.java        # Điều phối nghiệp vụ & Demo OOP
        ├── reporting/HotelFolioFormatter.java  # Kết xuất Hóa đơn Guest Folio
        ├── testing/SmartStayUnitTests.java     # Bộ 24 Automated Unit Tests (UT01 -> UT24)
        └── Main.java                           # Console Menu trực tiếp (1..30, 31: Demo DAO, 32..34, 99)
```

---

## 2. Hướng dẫn Cài đặt & Khởi chạy

### Bước 1: Khởi tạo Cơ sở dữ liệu SQL Server
```powershell
sqllocaldb start MSSQLLocalDB
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -f 65001 -i "database\SmartStay.sql"
```

### Bước 2: Chạy Phiên bản C# (Visual Studio 2022)
1. Mở `CSharp\SmartStay.sln`:
   - Nhấn **`F5`** để mở ngay giao diện đồ họa **`SmartStay.WinForms`** (4 Tab).
   - Hoặc chuột phải project **`SmartStay`** → **Set as Startup Project** → **`Ctrl + F5`** để mở Console Menu (gõ thẳng `1..30` cho từng câu truy vấn, gõ `31` để chạy **Demo DAO CRUD** trên SQL Server).
2. Chạy qua CLI:
```powershell
& "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" "CSharp\SmartStay.sln" /t:Build /p:Configuration=Release
.\CSharp\SmartStay\bin\Release\SmartStay.exe --dao-demo
.\CSharp\SmartStay\bin\Release\SmartStay.exe --run-tests
.\CSharp\SmartStay\bin\Release\SmartStay.exe --queries-only
```

### Bước 3: Chạy Phiên bản Java (IntelliJ IDEA hoặc CLI)
- Mở thư mục `Java/` trong **IntelliJ IDEA**, chọn SDK `21`, đánh dấu `src` là **Sources Root** và bấm **Run** trên `src/Main.java`.
- Hoặc chạy qua dòng lệnh:
```powershell
cd Java
New-Item -ItemType Directory -Force -Path bin | Out-Null
javac -encoding UTF-8 -d bin (Get-ChildItem -Path src -Filter *.java -Recurse | ForEach-Object { $_.FullName })
java -Dfile.encoding=UTF-8 -cp bin Main --dao-demo
java -Dfile.encoding=UTF-8 -cp bin Main --run-tests
java -Dfile.encoding=UTF-8 -cp bin Main --queries-only
```

---

## 3. Tài liệu & Kịch bản Báo cáo Liên quan

- **Báo cáo cuối kỳ (Word & Markdown):** [BaoCaoSmartStay.docx](./BaoCaoSmartStay.docx) · [BAO_CAO_DU_AN_CUOI_KY.md](./BAO_CAO_DU_AN_CUOI_KY.md)
- **Kịch bản thuyết trình video chuẩn đối chiếu 2 màn hình:** [KICH_BAN_THUYET_TRINH_VIDEO_SMARTSTAY.md](./KICH_BAN_THUYET_TRINH_VIDEO_SMARTSTAY.md)
- **Đặc tả thiết kế & Lược đồ:** [BANG_THIET_KE_HE_THONG.md](./BANG_THIET_KE_HE_THONG.md) · [ERD_SmartStay.svg](./ERD_SmartStay.svg) · [UML_OOP_SmartStay.svg](./UML_OOP_SmartStay.svg)
