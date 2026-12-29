`# BẢN ĐẶC TẢ THIẾT KẾ HỆ THỐNG (SYSTEM DESIGN SPECIFICATION)
## ĐỀ TÀI: HỆ THỐNG QUẢN LÝ ĐẶT PHÒNG KHÁCH SẠN & DỊCH VỤ LƯU TRÚ — SMARTSTAY MIS

- **Loại đồ án:** Hệ thống thông tin quản lý (MIS) kết hợp Lập trình Hướng đối tượng (OOP) & Truy vấn Dữ liệu khai báo
- **Nền tảng mục tiêu:**
  - **Cơ sở dữ liệu:** Microsoft SQL Server (chuẩn hóa **3NF / BCNF**, toàn vẹn tham chiếu & miền giá trị)
  - **Phiên bản C#:** `.NET Framework 4.7.2/4.8` hoặc `.NET 8` · **LINQ to SQL (`.dbml` + `[InheritanceMapping]`) & LINQ to Objects**
  - **Phiên bản Java:** JDK 17/21 (tương thích Java 8+) · **OOP chuẩn 4 tính chất + Design Patterns + Java Stream API**

---

## Mục lục
1. [Bối cảnh bài toán, Tác nhân & Phạm vi hệ thống](#1-bối-cảnh-bài-toán-tác-nhân--phạm-vi-hệ-thống)
2. [Danh mục Quy tắc Nghiệp vụ Bất biến (Business Rules)](#2-danh-mục-quy-tắc-nghiệp-vụ-bất-biến-business-rules)
3. [Thiết kế Cơ sở dữ liệu Quan hệ & Lược đồ ERD (Chuẩn 3NF)](#3-thiết-kế-cơ-sở-dữ-liệu-quan-hệ--lược-đồ-erd-chuẩn-3nf)
4. [Thiết kế Kiến trúc Hướng đối tượng (OOP) & Design Patterns](#4-thiết-kế-kiến-trúc-hướng-đối-tượng-oop--design-patterns)
5. [Đặc tả 30 Truy vấn Nghiệp vụ & Phân tích (C# LINQ & Java Stream API)](#5-đặc-tả-30-truy-vấn-nghiệp-vụ--phân-tích-c-linq--java-stream-api)
6. [Ma trận Thiết kế Dữ liệu Mẫu Kiểm thử (Test Data Matrix)](#6-ma-trận-thiết-kế-dữ-liệu-mẫu-kiểm-thử-test-data-matrix)
7. [Lộ trình Triển khai sau khi Duyệt Thiết kế](#7-lộ-trình-triển-khai-sau-khi-duyệt-thiết-kế)

---

## 1. Bối cảnh bài toán, Tác nhân & Phạm vi hệ thống

### 1.1. Đặt vấn đề
Trong vận hành khách sạn quy mô vừa (Boutique Hotel / Resort), ba luồng dữ liệu thường bị rời rạc nếu thiết kế thiếu chuẩn hóa:
1. **Điều phối phòng theo thời gian:** Trước khi nhận đơn đặt phòng mới, lễ tân phải biết chính xác phòng nào thực sự trống trong khoảng ngày `[Ngày nhận, Ngày trả)` mà khách yêu cầu (không đang bảo trì và không giao lịch với đơn hợp lệ khác).
2. ** Hợp đồng lưu trú nhiều phòng & dịch vụ phát sinh:** Một hợp đồng đặt phòng (`DatPhong`) có thể đặt một hoặc nhiều phòng cụ thể (`ChiTietDatPhong`); trong quá trình ở, từng phòng phát sinh các phiếu sử dụng dịch vụ phụ trợ như nhà hàng, giặt ủi, spa, đưa đón sân bay (`SuDungDichVu`). Giá phòng và giá dịch vụ niêm yết có thể thay đổi theo thời gian, nhưng hóa đơn lịch sử không được phép bị biến đổi theo giá mới.
3. **Thu tiền nhiều đợt & đánh giá chất lượng sau lưu trú:** Kế toán cần theo dõi riêng từng lần thu cọc, thu tạm ứng và quyết toán khi trả phòng (`PhieuThu`), tính chiết khấu tự động theo phân hạng khách hàng (`KhachHang`), kiểm soát công nợ còn phải thu và thống kê điểm đánh giá trải nghiệm (`DiemDanhGia`) theo từng phòng / hạng phòng.

Hệ thống **SmartStay MIS** giải quyết trọn vẹn 3 bài toán trên bằng một mô hình thống nhất gồm **10 thực thể quan hệ chuẩn 3NF** ánh xạ sang **kiến trúc OOP đa tầng**.

### 1.2. Các tác nhân chính (Actors)
| Tác nhân | Trách nhiệm chính trên hệ thống |
| :--- | :--- |
| **Lễ tân (`LE_TAN`)** | Tra cứu phòng trống theo khoảng ngày, tiếp nhận hồ sơ khách hàng, lập đơn đặt phòng, thực hiện nhận phòng (Check-in), ghi nhận dịch vụ phụ trợ và ghi nhận điểm đánh giá sau khi trả phòng. |
| **Thu ngân / Kế toán (`THU_NGAN`)** | Lập phiếu thu đặt cọc, thu thanh toán từng đợt, kiểm tra công nợ còn phải thu để quyết toán trả phòng (Check-out), đối soát sổ thu theo phương thức thanh toán và kỳ kế toán. |
| **Quản lý (`QUAN_LY`)** | Quản trị danh mục hạng phòng, phòng vật lý, bảng giá dịch vụ; theo dõi báo cáo công suất khai thác phòng, doanh thu thực thu hằng tháng, hiệu suất nhân sự và xếp hạng chất lượng phòng / khách hàng VIP. |

### 1.3. Ranh giới phạm vi (Scope)
- **Trong phạm vi (In-scope):** Quản lý danh mục phòng & dịch vụ; phân loại khách hàng đa hình; vòng đời đơn đặt phòng (`MOI_TAO` → `DA_XAC_NHAN` → `DANG_LUU_TRU` → `HOAN_TAT` / `DA_HUY`); kiểm tra chống trùng lịch phòng; ghi nhận dịch vụ theo từng phòng lưu trú; thu tiền đa đợt & đa phương thức; đánh giá sau lưu trú; bộ **30 truy vấn phân tích & nghiệp vụ** trên C# LINQ và Java Stream API.
- **Ngoài phạm vi (Out-of-scope):** Tích hợp cổng thanh toán ngân hàng trực tuyến thời gian thực (mô phỏng qua Strategy/Polymorphism), quản lý kho nguyên vật liệu nhà bếp, chấm công ca kíp nhân sự.

---

## 2. Danh mục Quy tắc Nghiệp vụ Bất biến (Business Rules)

Mọi tầng của hệ thống (Ràng buộc SQL, Domain Model OOP và Service Layer) đều tuân thủ nghiêm ngặt 12 quy tắc sau:

- **`BR-01` (Khoảng lưu trú hợp lệ):** Mọi đơn đặt phòng phải có `NgayTraDuKien > NgayNhanDuKien` (tối thiểu 1 đêm lưu trú; `SoDem = NgayTraDuKien - NgayNhanDuKien`).
- **`BR-02` (Chống trùng lịch phòng — Interval Overlap Invariant):** Một phòng `P` chỉ được phép đưa vào đơn mới trong khoảng `[NhanMoi, TraMoi)` khi `P.TrangThaiPhong == 'SAN_SANG'` và **không tồn tại** đơn đặt phòng nào khác của phòng `P` có `TrangThaiDP != 'DA_HUY'` thỏa điều kiện giao khoảng:
  $$\text{NgayNhanCu} < \text{NgayTraMoi} \quad \land \quad \text{NgayNhanMoi} < \text{NgayTraCu}$$
  *(Quy ước nửa mở `[CheckIn, CheckOut)` cho phép khách cũ trả phòng sáng ngày `D` và khách mới nhận chính phòng đó chiều ngày `D`).*
- **`BR-03` (Không trùng phòng trong cùng hợp đồng):** Mỗi cặp `(MaDP, SoPhong)` xuất hiện tối đa 1 lần trong `ChiTietDatPhong`, và `SoKhach` ở mỗi phòng không được vượt quá `HangPhong.SucChuaToiDa`.
- **`BR-04` (Snapshot giá & chiết khấu lịch sử):** Khi thêm phòng vào đơn hoặc ghi nhận dịch vụ, hệ thống bắt buộc chốt `DonGiaDemChot` (đã nhân hệ số mùa/cuối tuần) và `DonGiaChot` tại thời điểm giao dịch, đồng thời chốt `TyLeGiamGiaChot` trên `DatPhong`. Việc điều chỉnh `DonGiaNiemYet` trong danh mục về sau tuyệt đối không làm sai lệch chứng từ cũ.
- **`BR-05` (Đa hình chính sách khách hàng):**
  - *Khách vãng lai (`STANDARD`):* Giảm `0%` (hoặc `3%` nếu lưu trú từ 5 đêm trở lên), yêu cầu cọc `30%`.
  - *Khách thành viên (`MEMBER`):* Giảm theo hạng thẻ (`SILVER`: `5%`, `GOLD`: `10%`, `PLATINUM`: `15%`), yêu cầu cọc `15%` (`PLATINUM` miễn cọc `0%`).
  - *Khách doanh nghiệp (`CORPORATE`):* Có mã số thuế, hưởng `TyLeChietKhauHD` theo hợp đồng khung (cộng thêm `2%` nếu đặt đoàn từ 3 phòng trở lên, tối đa `50%`), yêu cầu cọc `20%`.
- **`BR-06` (Vòng đời trạng thái đơn chặt chẽ):**
  - Chỉ được thêm/bớt phòng khi đơn ở trạng thái `MOI_TAO`.
  - Chuyển sang `DA_XAC_NHAN` khi tổng tiền các phiếu thu đã đóng `>= TienCocYeuCau` (và đơn có ít nhất 1 phòng).
  - Chỉ phát sinh `SuDungDichVu` khi đơn đang ở trạng thái `DANG_LUU_TRU`.
  - Chỉ chuyển sang `HOAN_TAT` khi đã ghi nhận `ThoiDiemCheckOut` cho tất cả phòng trong đơn và **công nợ còn phải thu bằng `0`** (`ConPhaiThu == 0`).
  - Chỉ được hủy (`DA_HUY`) khi đơn ở `MOI_TAO` hoặc `DA_XAC_NHAN`; tuyệt đối không hủy đơn đã `HOAN_TAT`.
- **`BR-07` (Thanh toán nhiều đợt):** Một đơn đặt phòng có thể có `0..N` phiếu thu (`DAT_COC`, `THANH_TOAN_DOT`, `QUYET_TOAN`). Mỗi phiếu thu có `SoTien > 0`, tham chiếu đúng 1 `DatPhong` và 1 `NhanVien` thu ngân, không cho phép thu vượt số tiền còn phải thu.
- **`BR-08` (Quy tắc hạch toán đơn hủy):** Các truy vấn công nợ phải thu và doanh thu lưu trú chỉ tính trên các đơn không bị hủy (`TrangThaiDP != 'DA_HUY'`). Các phiếu thu đặt cọc của đơn bị hủy vẫn được giữ nguyên trong sổ thu thực tế (`PhieuThu`) để đối soát dòng tiền kế toán minh bạch.
- **`BR-09` (Đánh giá sau lưu trú):** Điểm đánh giá `DiemDanhGia` (thang `1.0` đến `10.0`) thuộc về từng dòng `ChiTietDatPhong`, cho phép `NULL` khi chưa hoàn tất hoặc khách không đánh giá, và chỉ được phép ghi nhận khi `DatPhong.TrangThaiDP == 'HOAN_TAT'`.
- **`BR-10` (Bảo vệ lịch sử chứng từ):** Tất cả khóa ngoại sử dụng `ON DELETE NO ACTION` — không cho phép xóa cứng danh mục phòng, dịch vụ, khách hàng hay nhân viên đã phát sinh giao dịch (nhân viên nghỉ việc dùng cờ `DangLamViec = 0`, phòng sửa chữa dùng `TrangThaiPhong = 'BAO_TRI'`).

---

## 3. Thiết kế Cơ sở dữ liệu Quan hệ & Lược đồ ERD (Chuẩn 3NF)

### 3.1. Lược đồ ERD trực quan (PlantUML & SVG)

- **File mã nguồn PlantUML:** [ERD_SmartStay.puml](./ERD_SmartStay.puml) *(mở trong VS Code bấm `Alt + D` với extension PlantUML, hoặc dán vào [PlantUML Online Server](https://www.plantuml.com/plantuml/uml) để xuất ảnh PNG/SVG)*.

![Lược đồ ERD — SmartStay MIS](./ERD_SmartStay.svg)

<details>
<summary>Xem nhanh mã PlantUML ERD (copy dán trực tiếp vào PlantUML)</summary>

```plantuml
@startuml ERD_SmartStay
hide circle
skinparam linetype ortho

entity "HangPhong" as HangPhong {
    * MaHang : VARCHAR(10) <<PK>>
    --
    * TenHang : NVARCHAR(80) <<UQ>>
    * DonGiaDemNiemYet : DECIMAL(18,0)
    * SucChuaToiDa : INT
}
entity "Phong" as Phong {
    * SoPhong : VARCHAR(10) <<PK>>
    --
    * Tang : INT
    * MaHang : VARCHAR(10) <<FK>>
    * TrangThaiPhong : VARCHAR(20)
}
entity "KhachHang" as KhachHang {
    * MaKH : VARCHAR(10) <<PK>>
    --
    * HoTen : NVARCHAR(100)
    * CCCD_Passport : VARCHAR(20) <<UQ>>
    * SoDienThoai : VARCHAR(15)
    * LoaiKhach : VARCHAR(15) <<DISC>>
    HangThe : VARCHAR(15) <<NULL>>
    MaSoThueDN : VARCHAR(20) <<NULL>>
    TyLeChietKhauHD : DECIMAL(4,2) <<NULL>>
}
entity "NhanVien" as NhanVien {
    * MaNV : VARCHAR(10) <<PK>>
    --
    * HoTen : NVARCHAR(100)
    * VaiTro : VARCHAR(20)
    * DangLamViec : BIT
}
entity "DatPhong" as DatPhong {
    * MaDP : VARCHAR(12) <<PK>>
    --
    * MaKH : VARCHAR(10) <<FK>>
    * MaNVTao : VARCHAR(10) <<FK>>
    * NgayTao : DATETIME2(0)
    * NgayNhanDuKien : DATE
    * NgayTraDuKien : DATE
    * TienCocYeuCau : DECIMAL(18,0)
    * TyLeGiamGiaChot : DECIMAL(5,2)
    * TrangThaiDP : VARCHAR(20)
}
entity "ChiTietDatPhong" as ChiTietDatPhong {
    * MaCTDP : VARCHAR(12) <<PK>>
    --
    * MaDP : VARCHAR(12) <<FK, UQ>>
    * SoPhong : VARCHAR(10) <<FK, UQ>>
    * SoKhach : INT
    * DonGiaDemChot : DECIMAL(18,0)
    ThoiDiemCheckIn : DATETIME2(0) <<NULL>>
    ThoiDiemCheckOut : DATETIME2(0) <<NULL>>
    DiemDanhGia : DECIMAL(3,1) <<NULL>>
}
entity "NhomDichVu" as NhomDichVu {
    * MaNhomDV : VARCHAR(10) <<PK>>
    --
    * TenNhomDV : NVARCHAR(80) <<UQ>>
}
entity "DichVu" as DichVu {
    * MaDV : VARCHAR(10) <<PK>>
    --
    * TenDV : NVARCHAR(100)
    * DonViTinh : NVARCHAR(20)
    * DonGiaNiemYet : DECIMAL(18,0)
    * MaNhomDV : VARCHAR(10) <<FK>>
}
entity "SuDungDichVu" as SuDungDichVu {
    * MaSD : VARCHAR(12) <<PK>>
    --
    * MaCTDP : VARCHAR(12) <<FK>>
    * MaDV : VARCHAR(10) <<FK>>
    * ThoiDiemSuDung : DATETIME2(0)
    * SoLuong : INT
    * DonGiaChot : DECIMAL(18,0)
}
entity "PhieuThu" as PhieuThu {
    * SoPhieu : VARCHAR(12) <<PK>>
    --
    * MaDP : VARCHAR(12) <<FK>>
    * MaNVThu : VARCHAR(10) <<FK>>
    * NgayThu : DATETIME2(0)
    * SoTien : DECIMAL(18,0)
    * LoaiPhieu : VARCHAR(20)
    * PhuongThuc : VARCHAR(20)
}

HangPhong       ||--o{ Phong           : "MaHang"
Phong           ||--o{ ChiTietDatPhong : "SoPhong"
KhachHang       ||--o{ DatPhong        : "MaKH"
NhanVien        ||--o{ DatPhong        : "MaNVTao"
DatPhong        ||--o{ ChiTietDatPhong : "MaDP"
DatPhong        ||--o{ PhieuThu        : "MaDP"
NhanVien        ||--o{ PhieuThu        : "MaNVThu"
ChiTietDatPhong ||--o{ SuDungDichVu    : "MaCTDP"
NhomDichVu      ||--o{ DichVu          : "MaNhomDV"
DichVu          ||--o{ SuDungDichVu    : "MaDV"
@enduml
```

</details>

### 3.2. Kiểm chứng chuẩn hóa 3NF / BCNF & Giải trình thiết kế
1. **Đạt chuẩn 1NF:** Mọi thuộc tính đều nguyên tử, không có nhóm lặp (danh sách phòng đặt tách ra `ChiTietDatPhong`, danh sách dịch vụ tách ra `SuDungDichVu`, các đợt thanh toán tách ra `PhieuThu`).
2. **Đạt chuẩn 2NF:** Các bảng giao dịch dùng khóa đơn định danh (`MaCTDP`, `MaSD`, `SoPhieu`) kèm ràng buộc khóa tự nhiên `UNIQUE(MaDP, SoPhong)`. Mọi thuộc tính không khóa phụ thuộc hàm đầy đủ vào toàn bộ khóa ứng viên.
3. **Đạt chuẩn 3NF / BCNF:**
   - Không lưu trạng thái *"Đang có khách ở"* trên bảng `Phong` (vì thông tin đó phụ thuộc bắc cầu vào các bản ghi `DatPhong` theo thời gian — lưu trùng sẽ gây dị thường cập nhật). `Phong.TrangThaiPhong` chỉ phản ánh tình trạng vật lý (`SAN_SANG` / `BAO_TRI`).
   - Không lưu các cột dẫn xuất có thể biến động như `SoDem`, `TongTienPhong`, `TongTienDichVu`, `DaThu`, `ConNo` trong bảng `DatPhong` — toàn bộ được tính nhất quán từ công thức chuẩn ở Mục 3.4.
   - **Lý giải các cột `*Chot` (`DonGiaDemChot`, `DonGiaChot`, `TyLeGiamGiaChot`):** Đây **không** phải vi phạm 3NF mà là **thuộc tính lịch sử theo thời điểm giao dịch (Temporal Snapshot)** — phụ thuộc trực tiếp vào `MaCTDP` / `MaSD` / `MaDP` tại thời điểm ký kết, tách biệt hoàn toàn với giá niêm yết hiện hành (`DonGiaNiemYet`).
4. **Kiểm soát chặt kế thừa đơn bảng (TPH) cho `KhachHang`:** Sử dụng cột phân loại `LoaiKhach` kèm ràng buộc chéo `CK_KhachHang_TPH` bắt buộc các cột không thuộc phân loại tương ứng phải là `NULL`, triệt tiêu hoàn toàn nguy cơ dữ liệu mâu thuẫn trong mô hình TPH.

### 3.3. Từ điển Dữ liệu (Data Dictionary) — 10 Bảng

#### (1) `HangPhong` — Danh mục hạng phòng
| Cột | Kiểu SQL Server | Null | Ràng buộc & Ý nghĩa |
| :--- | :--- | :-: | :--- |
| `MaHang` | `VARCHAR(10)` | Không | **PK** (VD: `'STD'`, `'DLX'`, `'SUI'`, `'PEN'`) |
| `TenHang` | `NVARCHAR(80)` | Không | `UNIQUE` (Standard, Deluxe, Executive Suite, Penthouse) |
| `DonGiaDemNiemYet` | `DECIMAL(18,0)` | Không | `CHECK (DonGiaDemNiemYet > 0)` — Giá gốc 1 đêm (VNĐ) |
| `SucChuaToiDa` | `INT` | Không | `CHECK (SucChuaToiDa > 0)` — Số khách tối đa / phòng |

#### (2) `Phong` — Danh mục phòng vật lý
| Cột | Kiểu SQL Server | Null | Ràng buộc & Ý nghĩa |
| :--- | :--- | :-: | :--- |
| `SoPhong` | `VARCHAR(10)` | Không | **PK** (VD: `'P101'`, `'P202'`, `'P501'`) |
| `Tang` | `INT` | Không | `CHECK (Tang > 0)` |
| `MaHang` | `VARCHAR(10)` | Không | **FK** → `HangPhong(MaHang)` |
| `TrangThaiPhong` | `VARCHAR(20)` | Không | `DEFAULT 'SAN_SANG'`, `CHECK IN ('SAN_SANG', 'BAO_TRI')` |

#### (3) `KhachHang` — Hồ sơ khách hàng (Ánh xạ TPH sang cây kế thừa OOP)
| Cột | Kiểu SQL Server | Null | Ràng buộc & Ý nghĩa |
| :--- | :--- | :-: | :--- |
| `MaKH` | `VARCHAR(10)` | Không | **PK** (VD: `'KH01'`) |
| `HoTen` | `NVARCHAR(100)` | Không | Họ tên khách hoặc tên pháp nhân đại diện |
| `CCCD_Passport` | `VARCHAR(20)` | Không | `UNIQUE` — Giấy tờ định danh duy nhất |
| `SoDienThoai` | `VARCHAR(15)` | Không | Số điện thoại liên hệ |
| `LoaiKhach` | `VARCHAR(15)` | Không | **Discriminator TPH**: `CHECK IN ('STANDARD', 'MEMBER', 'CORPORATE')` |
| `HangThe` | `VARCHAR(15)` | Có | Chỉ khác `NULL` khi `MEMBER`: `IN ('SILVER', 'GOLD', 'PLATINUM')` |
| `MaSoThueDN` | `VARCHAR(20)` | Có | Chỉ khác `NULL` khi `CORPORATE` |
| `TyLeChietKhauHD` | `DECIMAL(4,2)` | Có | Chỉ khác `NULL` khi `CORPORATE` (`0 <= x <= 50`) |

#### (4) `NhanVien` — Nhân sự vận hành
| Cột | Kiểu SQL Server | Null | Ràng buộc & Ý nghĩa |
| :--- | :--- | :-: | :--- |
| `MaNV` | `VARCHAR(10)` | Không | **PK** (VD: `'NV01'`) |
| `HoTen` | `NVARCHAR(100)` | Không | Họ và tên nhân viên |
| `VaiTro` | `VARCHAR(20)` | Không | `CHECK IN ('LE_TAN', 'THU_NGAN', 'QUAN_LY')` |
| `DangLamViec` | `BIT` | Không | `DEFAULT 1` (Soft-active flag) |

#### (5) `DatPhong` — Hợp đồng đặt phòng (Master)
| Cột | Kiểu SQL Server | Null | Ràng buộc & Ý nghĩa |
| :--- | :--- | :-: | :--- |
| `MaDP` | `VARCHAR(12)` | Không | **PK** (VD: `'DP01'`) |
| `MaKH` | `VARCHAR(10)` | Không | **FK** → `KhachHang(MaKH)` |
| `MaNVTao` | `VARCHAR(10)` | Không | **FK** → `NhanVien(MaNV)` (Vai trò người lập đơn) |
| `NgayTao` | `DATETIME2(0)` | Không | Thời điểm tạo đơn |
| `NgayNhanDuKien` | `DATE` | Không | Ngày nhận phòng dự kiến |
| `NgayTraDuKien` | `DATE` | Không | `CHECK (NgayTraDuKien > NgayNhanDuKien)` |
| `TienCocYeuCau` | `DECIMAL(18,0)` | Không | `DEFAULT 0`, `CHECK (>= 0)` |
| `TyLeGiamGiaChot` | `DECIMAL(5,2)` | Không | `DEFAULT 0`, `CHECK (0..100)` — % chiết khấu đã chốt |
| `TrangThaiDP` | `VARCHAR(20)` | Không | `CHECK IN ('MOI_TAO', 'DA_XAC_NHAN', 'DANG_LUU_TRU', 'HOAN_TAT', 'DA_HUY')` |

#### (6) `ChiTietDatPhong` — Chi tiết phòng thuộc hợp đồng (Detail)
| Cột | Kiểu SQL Server | Null | Ràng buộc & Ý nghĩa |
| :--- | :--- | :-: | :--- |
| `MaCTDP` | `VARCHAR(12)` | Không | **PK** (VD: `'CTDP01'`) |
| `MaDP` | `VARCHAR(12)` | Không | **FK** → `DatPhong(MaDP)` — kết hợp `UNIQUE(MaDP, SoPhong)` |
| `SoPhong` | `VARCHAR(10)` | Không | **FK** → `Phong(SoPhong)` — kết hợp `UNIQUE(MaDP, SoPhong)` |
| `SoKhach` | `INT` | Không | `CHECK (SoKhach > 0)` |
| `DonGiaDemChot` | `DECIMAL(18,0)` | Không | `CHECK (DonGiaDemChot > 0)` — Snapshot đơn giá / đêm |
| `ThoiDiemCheckIn` | `DATETIME2(0)` | Có | Thời điểm nhận phòng thực tế |
| `ThoiDiemCheckOut` | `DATETIME2(0)` | Có | `CHECK (IS NULL OR (ThoiDiemCheckIn IS NOT NULL AND ThoiDiemCheckOut > ThoiDiemCheckIn))` |
| `DiemDanhGia` | `DECIMAL(3,1)` | Có | `CHECK (IS NULL OR DiemDanhGia BETWEEN 1.0 AND 10.0)` |

#### (7) `NhomDichVu` — Nhóm dịch vụ phụ trợ
| Cột | Kiểu SQL Server | Null | Ràng buộc & Ý nghĩa |
| :--- | :--- | :-: | :--- |
| `MaNhomDV` | `VARCHAR(10)` | Không | **PK** (VD: `'FNB'`, `'SPA'`, `'LAU'`, `'TRN'`) |
| `TenNhomDV` | `NVARCHAR(80)` | Không | `UNIQUE` (Ẩm thực, Spa & Trị liệu, Giặt ủi, Vận chuyển) |

#### (8) `DichVu` — Danh mục dịch vụ phụ trợ
| Cột | Kiểu SQL Server | Null | Ràng buộc & Ý nghĩa |
| :--- | :--- | :-: | :--- |
| `MaDV` | `VARCHAR(10)` | Không | **PK** (VD: `'DV01'`) |
| `TenDV` | `NVARCHAR(100)` | Không | Tên dịch vụ |
| `DonViTinh` | `NVARCHAR(20)` | Không | Suất, Lượt, Kg, Chuyến... |
| `DonGiaNiemYet` | `DECIMAL(18,0)` | Không | `CHECK (DonGiaNiemYet > 0)` |
| `MaNhomDV` | `VARCHAR(10)` | Không | **FK** → `NhomDichVu(MaNhomDV)` |

#### (9) `SuDungDichVu` — Phiếu ghi nhận tiêu dùng dịch vụ theo phòng
| Cột | Kiểu SQL Server | Null | Ràng buộc & Ý nghĩa |
| :--- | :--- | :-: | :--- |
| `MaSD` | `VARCHAR(12)` | Không | **PK** (VD: `'SD01'`) |
| `MaCTDP` | `VARCHAR(12)` | Không | **FK** → `ChiTietDatPhong(MaCTDP)` |
| `MaDV` | `VARCHAR(10)` | Không | **FK** → `DichVu(MaDV)` |
| `ThoiDiemSuDung` | `DATETIME2(0)` | Không | Thời điểm gọi dịch vụ |
| `SoLuong` | `INT` | Không | `CHECK (SoLuong > 0)` |
| `DonGiaChot` | `DECIMAL(18,0)` | Không | `CHECK (DonGiaChot >= 0)` — Snapshot giá lúc sử dụng |

#### (10) `PhieuThu` — Chứng từ thu tiền (Cọc / Đợt / Quyết toán)
| Cột | Kiểu SQL Server | Null | Ràng buộc & Ý nghĩa |
| :--- | :--- | :-: | :--- |
| `SoPhieu` | `VARCHAR(12)` | Không | **PK** (VD: `'PT01'`) |
| `MaDP` | `VARCHAR(12)` | Không | **FK** → `DatPhong(MaDP)` |
| `MaNVThu` | `VARCHAR(10)` | Không | **FK** → `NhanVien(MaNV)` (Vai trò người thu tiền) |
| `NgayThu` | `DATETIME2(0)` | Không | Ngày giờ lập phiếu thu |
| `SoTien` | `DECIMAL(18,0)` | Không | `CHECK (SoTien > 0)` |
| `LoaiPhieu` | `VARCHAR(20)` | Không | `CHECK IN ('DAT_COC', 'THANH_TOAN_DOT', 'QUYET_TOAN')` |
| `PhuongThuc` | `VARCHAR(20)` | Không | `CHECK IN ('TIEN_MAT', 'THE_NGAN_HANG', 'QR_CHUYEN_KHOAN')` |

### 3.4. Ràng buộc SQL nâng cao, Index & Công thức Tài chính Chuẩn

**1. Ràng buộc toàn vẹn TPH trên bảng `KhachHang` (`CK_KhachHang_TPH`):**
```sql
CONSTRAINT CK_KhachHang_TPH CHECK (
    (LoaiKhach = 'STANDARD'  AND HangThe IS NULL     AND MaSoThueDN IS NULL     AND TyLeChietKhauHD IS NULL) OR
    (LoaiKhach = 'MEMBER'    AND HangThe IS NOT NULL AND MaSoThueDN IS NULL     AND TyLeChietKhauHD IS NULL) OR
    (LoaiKhach = 'CORPORATE' AND HangThe IS NULL     AND MaSoThueDN IS NOT NULL AND TyLeChietKhauHD IS NOT NULL)
)
```

**2. Chiến lược đánh chỉ mục (Indexing cho truy vấn LINQ to SQL SARGable):**
- `IX_DatPhong_Ngay_TrangThai ON DatPhong(NgayNhanDuKien, NgayTraDuKien, TrangThaiDP)` — tối ưu tìm phòng trống và lọc đơn theo kỳ.
- `IX_ChiTietDatPhong_SoPhong ON ChiTietDatPhong(SoPhong) INCLUDE (MaDP, DonGiaDemChot, DiemDanhGia)` — tối ưu kiểm tra trùng lịch và tính điểm đánh giá phòng.
- `IX_PhieuThu_NgayThu_MaDP ON PhieuThu(NgayThu, MaDP) INCLUDE (SoTien, PhuongThuc)` — tối ưu báo cáo thực thu theo tháng và tổng hợp công nợ.

**3. Công thức chuẩn tính giá trị hợp đồng `dp` (dùng thống nhất giữa C# LINQ và Java Stream):**
- $\text{SoDem} = \text{DATEDIFF}(\text{day}, \text{NgayNhanDuKien}, \text{NgayTraDuKien})$
- $\text{TienPhong}(dp) = \sum_{ct \in dp} (\text{ct.DonGiaDemChot} \times \text{SoDem})$
- $\text{TienDichVu}(dp) = \sum_{ct \in dp} \sum_{sd \in ct} (\text{sd.SoLuong} \times \text{sd.DonGiaChot})$ *(nếu chưa dùng dịch vụ thì bằng `0`)*
- $\text{TongTruocGiam}(dp) = \text{TienPhong}(dp) + \text{TienDichVu}(dp)$
- $\text{TienGiam}(dp) = \text{ROUND}\left(\text{TongTruocGiam}(dp) \times \frac{\text{dp.TyLeGiamGiaChot}}{100}, 0\right)$
- $\text{TongPhaiThu}(dp) = \text{TongTruocGiam}(dp) - \text{TienGiam}(dp)$
- $\text{DaThu}(dp) = \sum_{pt \in dp} \text{pt.SoTien}$ *(nếu chưa có phiếu thu thì bằng `0`)*
- $\text{ConPhaiThu}(dp) = \text{TongPhaiThu}(dp) - \text{DaThu}(dp)$

---

## 4. Thiết kế Kiến trúc Hướng đối tượng (OOP) & Design Patterns

Thiết kế OOP của **SmartStay MIS** kết hợp trực tiếp các điểm mạnh từ các dự án mẫu (`SmartCanteen`, `MiniECommerce`, `QLCHXE`), tránh hoàn toàn lỗi *"Anemic Domain Model"* (chỉ có class chứa getter/setter rỗng).

### 4.1. Sơ đồ Kiến trúc Lớp & Design Patterns (PlantUML & SVG)

- **File mã nguồn PlantUML:** [UML_OOP_SmartStay.puml](./UML_OOP_SmartStay.puml) *(mở bằng VS Code PlantUML extension `Alt + D` hoặc dán vào [PlantUML Online Server](https://www.plantuml.com/plantuml/uml))*.

![Sơ đồ Kiến trúc OOP & Design Patterns](./UML_OOP_SmartStay.svg)

### 4.2. Áp dụng thực chất 4 Trụ cột OOP

1. **Đóng gói (Encapsulation) & Bảo toàn Bất biến (Invariants):**
   - Trong `DatPhong`, các tập hợp con `_chiTietPhongs` và `_phieuThus` được khai báo `private readonly List<...>` và chỉ phơi bày ra ngoài dưới dạng chỉ đọc (`IReadOnlyList<T>` trong C# / `Collections.unmodifiableList(...)` trong Java).
   - Mọi thay đổi trạng thái bắt buộc đi qua các phương thức nghiệp vụ có chốt chặn (`ThemPhong`, `XacNhanDatCoc`, `NhanPhongCheckIn`, `QuyetToanTraPhong`, `HuyDatPhong`), trả về đối tượng kết quả `Result<T>` rõ ràng.
2. **Trừu tượng hóa (Abstraction):**
   - Lớp cơ sở trừu tượng `Entity<TId>` chuẩn hóa định danh và so sánh đồng nhất (`Equals`/`GetHashCode` theo khóa chính).
   - Lớp trừu tượng `KhachHang` định nghĩa giao ước chung của mọi khách hàng (`TinhTyLeGiam(BookingContext)`, `TinhTyLeCocYeuCau()`).
   - Lớp trừu tượng `PhuongThucThanhToan` chuẩn hóa quy trình xác thực hạn mức và sinh phiếu thu.
3. **Kế thừa (Inheritance):**
   - `KhachVangLai`, `KhachThanhVien`, `KhachDoanhNghiep` kế thừa `KhachHang`.
   - `TienMatPayment`, `TheNganHangPayment`, `ChuyenKhoanQRPayment` kế thừa `PhuongThucThanhToan`.
4. **Đa hình (Polymorphism) & Interface:**
   - Khi `BookingService` chốt đơn, nó gọi `khach.TinhTyLeGiam(context)` mà không cần bất kỳ khối `if/else` kiểm tra loại khách nào — runtime tự điều phối đến đúng công thức của hạng thẻ thành viên hoặc hợp đồng doanh nghiệp.
   - Các interface năng lực (`IBillable`, `ICancellable`) và interface chiến lược giá (`IChinhSachGiaPhong`: `GiaNgayThuongStrategy`, `GiaMuaCaoDiemStrategy`) tuân thủ nguyên lý **Open/Closed (OCP)** trong SOLID.

### 4.3. Cầu nối Ánh xạ OOP ↔ SQL Server (Giải quyết Impedance Mismatch)
- **Bên C# (LINQ to SQL `.dbml`):** LINQ to SQL hỗ trợ sẵn cơ chế kế thừa đơn bảng (**TPH**) thông qua thuộc tính `[InheritanceMapping]` trên `partial class KhachHang`:
  ```csharp
  [InheritanceMapping(Code = "STANDARD",  Type = typeof(KhachVangLai),    IsDefault = true)]
  [InheritanceMapping(Code = "MEMBER",    Type = typeof(KhachThanhVien))]
  [InheritanceMapping(Code = "CORPORATE", Type = typeof(KhachDoanhNghiep))]
  public abstract partial class KhachHang
  {
      [Column(IsDiscriminator = true)]
      public string LoaiKhach { get; set; }
      public abstract decimal TinhTyLeGiam(int soDem, int soPhong);
  }
  ```
  Nhờ đó, `db.KhachHangs.OfType<KhachDoanhNghiep>()` vừa là đa hình OOP thuần khiết, vừa được dịch tự động xuống SQL `WHERE LoaiKhach = 'CORPORATE'`!
- **Bên Java (OOP + Stream API):** Các đối tượng `KhachVangLai`, `KhachThanhVien`, `KhachDoanhNghiep` cùng nằm trong `List<KhachHang> dsKhachHang`, lọc đa hình tự nhiên bằng `.filter(KhachDoanhNghiep.class::isInstance).map(KhachDoanhNghiep.class::cast)`.

### 4.4. Cấu trúc Thư mục Dự án Chuẩn (C# & Java)

```text
DoAn_QLKhachSan_SmartStay/
├── BANG_THIET_KE_HE_THONG.md         # Tài liệu đặc tả thiết kế (file này)
├── ERD_SmartStay.puml                # Mã nguồn PlantUML lược đồ ERD (10 bảng chuẩn 3NF)
├── ERD_SmartStay.svg                 # Ảnh vector ERD xem nhanh không cần extension
├── UML_OOP_SmartStay.puml            # Mã nguồn PlantUML sơ đồ lớp OOP & Design Patterns
├── UML_OOP_SmartStay.svg             # Ảnh vector UML xem nhanh không cần extension
├── database/
│   └── SmartStay.sql                 # DDL 10 bảng + CHECK/UNIQUE/INDEX + Seed Data chuẩn
├── CSharp/                           # Visual Studio 2022 (.NET Framework 4.7.2/4.8)
│   └── SmartStay/
│       ├── Common/Result.cs
│       ├── Data/SmartStay.dbml       # LINQ to SQL Mapping
│       ├── Domain/                   # Partial classes + State Machine + TPH Polymorphism
│       ├── Strategies/               # IChinhSachGiaPhong, PhuongThucThanhToan
│       ├── Services/                 # BookingService, BillingService
│       ├── Queries/SmartStayQueries.cs  # 30 truy vấn LINQ to SQL
│       └── Program.cs
└── Java/                             # VS Code / IntelliJ (JDK 17/21)
    └── src/vn/ute/smartstay/
        ├── common/Result.java
        ├── domain/                   # 10 thực thể + cây kế thừa KhachHang + Enums
        ├── strategy/                 # PricingStrategy, PaymentMethod
        ├── repository/               # IRepository, InMemorySmartStayStore
        ├── service/                  # BookingService, BillingService
        ├── query/SmartStayStreamQueries.java  # 30 truy vấn Java Stream API
        └── App.java
```

---

## 5. Đặc tả 30 Truy vấn Nghiệp vụ & Phân tích (C# LINQ & Java Stream API)

Bộ **30 câu truy vấn** được thiết kế đầy đủ, không trùng lặp nghiệp vụ, chia thành **6 nhóm kỹ thuật tăng dần độ khó (mỗi nhóm 5 câu)**, khai thác trọn vẹn tất cả 10 bảng trong lược đồ ERD chuẩn 3NF và đảm bảo **kết quả đầu ra khớp 100% giữa C# LINQ to SQL và Java Stream API**.

---

### 5.1. Nhóm 1 — Lọc điều kiện, Khoảng thời gian & Nối đa bảng (Q01 – Q05)

- **Q01. Hợp đồng nhận phòng trong tháng 10/2026**
  - *Yêu cầu:* Lọc các `DatPhong` có `NgayNhanDuKien` từ `01/10/2026` đến hết `31/10/2026` và `TrangThaiDP != 'DA_HUY'`. In `MaDP`, tên khách hàng, `NgayNhanDuKien`, `NgayTraDuKien`, `TrangThaiDP`. Sắp ngày nhận tăng dần, rồi theo `MaDP`.
  - *Kỹ thuật:* Khoảng nửa mở `[01/10/2026, 01/11/2026)` (SARGable), `OrderBy().ThenBy()`.
- **Q02. Tra cứu phòng trống theo khoảng ngày yêu cầu `[tuNgay, denNgay)`**
  - *Yêu cầu:* Cho trước khoảng ngày nhận–trả (VD `10/10/2026` → `13/10/2026`), tìm các phòng có `TrangThaiPhong == 'SAN_SANG'` và **không bị giao lịch** với bất kỳ đơn `!= 'DA_HUY'` nào (`NgayNhanCu < denNgay && tuNgay < NgayTraCu`). In `SoPhong`, `Tang`, `TenHang`, `DonGiaDemNiemYet`, `SucChuaToiDa`. Sắp đơn giá tăng dần, rồi `SoPhong`.
  - *Kỹ thuật:* Chống giao khoảng thời gian nửa mở bằng `!Any(...)` / `noneMatch(...)`.
- **Q03. Danh sách phòng thuộc hạng `DLX` kèm số lượt đặt hợp lệ**
  - *Yêu cầu:* Lọc các phòng thuộc hạng phòng `DLX` (`Phong → HangPhong`). In `SoPhong`, `Tang`, `TenHang`, `TrangThaiPhong` và số lượt đặt hợp lệ (`TrangThaiDP != 'DA_HUY'`). Sắp theo `Tang` tăng dần, rồi `SoPhong`.
  - *Kỹ thuật:* Nối bảng cha `HangPhong` + đếm có điều kiện trên tập con `ChiTietDatPhongs`.
- **Q04. Sổ tiêu dùng dịch vụ chi tiết của một hợp đồng (`DP05`)**
  - *Yêu cầu:* Với hợp đồng `DP05`, lần theo chuỗi 4 bảng `SuDungDichVu → ChiTietDatPhong → DichVu → NhomDichVu`. In `MaSD`, `SoPhong`, `TenDV`, `TenNhomDV`, `ThoiDiemSuDung`, `SoLuong`, `DonGiaChot`, `ThanhTien` (`SoLuong * DonGiaChot`). Sắp `ThoiDiemSuDung` tăng dần, rồi `MaSD`.
  - *Kỹ thuật:* Nối đa bảng 4 cấp (`INNER JOIN` / tra cứu chuỗi FK).
- **Q05. Sổ thu chi tiết của một hợp đồng (`DP05`)**
  - *Yêu cầu:* Với `DP05`, liệt kê mọi phiếu thu: `SoPhieu`, `NgayThu`, `LoaiPhieu`, `PhuongThuc`, `SoTien`, họ tên nhân viên thu (`NhanVien`). Sắp theo `NgayThu` tăng dần, rồi theo `SoPhieu`.
  - *Kỹ thuật:* Lọc `PhieuThu` + nối `NhanVien` theo vai trò `MaNVThu`.

---

### 5.2. Nhóm 2 — Anti-join: Phát hiện đối tượng chưa phát sinh giao dịch (Q06 – Q10)

- **Q06. Phòng vật lý chưa từng có lượt đặt hợp lệ**
  - *Yêu cầu:* Tìm các `Phong` chưa có bản ghi nào trong `ChiTietDatPhong` thuộc đơn `!= 'DA_HUY'` (gồm cả phòng mới hoặc phòng chỉ từng dính đơn bị hủy). In `SoPhong`, `Tang`, `TenHang`, `TrangThaiPhong`. Sắp theo `SoPhong`.
  - *Kỹ thuật:* Anti-join có điều kiện (`!p.ChiTietDatPhongs.Any(ct => ct.DatPhong.TrangThaiDP != "DA_HUY")`).
- **Q07. Dịch vụ phụ trợ chưa từng được khách sử dụng**
  - *Yêu cầu:* Từ danh mục `DichVu`, tìm các dịch vụ chưa xuất hiện trong `SuDungDichVu`. In `MaDV`, `TenDV`, `TenNhomDV`, `DonGiaNiemYet`. Sắp theo `MaDV`.
  - *Kỹ thuật:* Anti-join (`!dv.SuDungDichVus.Any()` / `noneMatch`).
- **Q08. Khách hàng đã có hồ sơ nhưng chưa từng đặt phòng**
  - *Yêu cầu:* Tìm các `KhachHang` chưa có bản ghi nào trong `DatPhong`. In `MaKH`, `HoTen`, `LoaiKhach`, `SoDienThoai`. Sắp theo `MaKH`.
  - *Kỹ thuật:* Anti-join (`!kh.DatPhongs.Any()` / `noneMatch`).
- **Q09. Hợp đồng đã/đang lưu trú nhưng chưa gọi dịch vụ phụ trợ nào**
  - *Yêu cầu:* Tìm các `DatPhong` có `TrangThaiDP` là `DANG_LUU_TRU` hoặc `HOAN_TAT` mà mọi phòng trong đơn đều không có phiếu `SuDungDichVu`. In `MaDP`, tên khách hàng, `NgayNhanDuKien`, `TrangThaiDP`. Sắp theo `MaDP`.
  - *Kỹ thuật:* Anti-join 2 cấp (`!dp.ChiTietDatPhongs.SelectMany(ct => ct.SuDungDichVus).Any()` / `flatMap` + `noneMatch`).
- **Q10. Hạng phòng không có phòng nào đang bảo trì**
  - *Yêu cầu:* Tìm các `HangPhong` không có phòng nào mang trạng thái `BAO_TRI` (giữ cả hạng phòng chưa có phòng). In `MaHang`, `TenHang`, tổng số phòng hiện có. Sắp theo `MaHang`.
  - *Kỹ thuật:* `!hp.Phongs.Any(p => p.TrangThaiPhong == "BAO_TRI")` + `Count()`.

---

### 5.3. Nhóm 3 — Thống kê giữ `0`, `COUNT(DISTINCT)` & Kiểm tra vận hành (Q11 – Q15)

- **Q11. Công suất khai thác của từng phòng (giữ phòng `0` lượt)**
  - *Yêu cầu:* Với tất cả `Phong`, tính số lượt đặt hợp lệ (`TrangThaiDP != 'DA_HUY'`) và tổng số đêm đã khai thác (`SUM(SoDem)`). Phòng chưa có lượt đặt hiện `0` và `0`. In `SoPhong`, `TenHang`, `SoLuotDat`, `TongSoDem`. Sắp `TongSoDem` giảm dần, rồi `SoPhong`.
  - *Kỹ thuật:* Left-outer aggregation từ bảng cha `Phong` + `Sum` kiểu nullable `(int?)... ?? 0`.
- **Q12. Khối lượng đặt phòng & độ đa dạng hạng phòng của từng khách hàng**
  - *Yêu cầu:* Theo từng `KhachHang` (giữ cả khách chưa đặt), đếm số hợp đồng hợp lệ, tổng số lượt phòng đã đặt và **số hạng phòng khác nhau** (`Distinct MaHang`) đã trải nghiệm. In `MaKH`, `HoTen`, `LoaiKhach` và 3 số đếm. Sắp theo `MaKH`.
  - *Kỹ thuật:* `SelectMany` + `Select(MaHang).Distinct().Count()` xuất phát từ bảng cha `KhachHang`.
- **Q13. Khách hàng thân thiết đặt từ 2 hợp đồng hợp lệ trở lên**
  - *Yêu cầu:* Tìm các `KhachHang` có ít nhất 2 đơn `TrangThaiDP != 'DA_HUY'`. In `MaKH`, `HoTen`, `LoaiKhach`, số hợp đồng và tổng số đêm lưu trú. Sắp số hợp đồng giảm dần, rồi theo `MaKH`.
  - *Kỹ thuật:* Lọc sau tổng hợp (`Having soDon >= 2`) + sắp xếp 2 tiêu chí.
- **Q14. Phát hiện lượt đặt phòng kín hoặc vượt sức chứa tối đa**
  - *Yêu cầu:* Tìm các dòng `ChiTietDatPhong` (đơn `!= 'DA_HUY'`) có `SoKhach >= HangPhong.SucChuaToiDa`. In `MaDP`, `SoPhong`, `TenHang`, `SoKhach`, `SucChuaToiDa`. Sắp theo `MaDP`, rồi `SoPhong`.
  - *Kỹ thuật:* Nối `ChiTietDatPhong → Phong → HangPhong` và so sánh ngưỡng sức chứa.
- **Q15. Phát hiện các lượt trả phòng trễ sau 12:00 trưa**
  - *Yêu cầu:* Tìm các `ChiTietDatPhong` có `ThoiDiemCheckOut != null` mà thời điểm trả phòng thực tế trễ hơn `12:00:00` của ngày `DatPhong.NgayTraDuKien` (theo quy định checkout 12h trưa). In `MaDP`, `SoPhong`, `NgayTraDuKien`, `ThoiDiemCheckOut`. Sắp theo `ThoiDiemCheckOut` giảm dần.
  - *Kỹ thuật:* So sánh mốc `DateTime` (`ThoiDiemCheckOut > NgayTraDuKien.AddHours(12)` / `ngayTra.atTime(12, 0)`).

---

### 5.4. Nhóm 4 — Kế toán, Đối soát Công nợ & Dòng tiền Tài chính (Q16 – Q20)

- **Q16. Bảng đối soát công nợ phải thu theo hợp đồng**
  - *Yêu cầu:* Với từng `DatPhong` (`TrangThaiDP != 'DA_HUY'`), tính đủ các cột: `TienPhong`, `TienDichVu` (`0` nếu chưa dùng), `TienGiam`, `TongPhaiThu`, `DaThu` (`0` nếu chưa có phiếu thu) và `ConPhaiThu`. Chỉ xuất các hợp đồng còn nợ (`ConPhaiThu > 0`), sắp `ConPhaiThu` giảm dần, rồi `MaDP`.
  - *Kỹ thuật:* Tổng hợp đa nhánh `NULL`-safe (`(decimal?)... ?? 0m` trong LINQ to SQL; `mapToLong().sum()` trong Java).
- **Q17. Hợp đồng thanh toán đủ qua nhiều đợt (`>= 2` phiếu thu)**
  - *Yêu cầu:* Tìm các `DatPhong` (`!= 'DA_HUY'`) có ít nhất 2 phiếu thu và `DaThu == TongPhaiThu`. In `MaDP`, tên khách hàng, số phiếu thu, `TongPhaiThu`. Sắp theo `MaDP`.
  - *Kỹ thuật:* Lọc kết hợp `soPhieu >= 2 && daThu == tongPhaiThu`, loại đơn đóng 1 lần hoặc còn nợ.
- **Q18. Cảnh báo hợp đồng chưa đóng đủ tiền cọc yêu cầu**
  - *Yêu cầu:* Tìm các `DatPhong` đang ở trạng thái `MOI_TAO` hoặc `DA_XAC_NHAN` có `TienCocYeuCau > 0` nhưng tổng tiền đã thu (`DaThu`, mặc định `0`) `< TienCocYeuCau`. In `MaDP`, tên khách hàng, `TrangThaiDP`, `TienCocYeuCau`, `DaThu`, `ConThieuCoc`. Sắp `ConThieuCoc` giảm dần.
  - *Kỹ thuật:* Kiểm tra đối soát tiền cọc trên tập `PhieuThu` có thể rỗng.
- **Q19. Báo cáo thực thu hằng tháng (theo Năm & Tháng)**
  - *Yêu cầu:* Nhóm `PhieuThu` theo cả **năm và tháng** của `NgayThu`. In `Nam`, `Thang`, `SoPhieu`, `TongThucThu`. Sắp tăng dần theo thời gian và chỉ hiển thị tháng có phát sinh.
  - *Kỹ thuật:* `GroupBy(pt => new { pt.NgayThu.Year, pt.NgayThu.Month })` / `YearMonth.from(...)`.
- **Q20. Cơ cấu dòng tiền theo phương thức thanh toán**
  - *Yêu cầu:* Nhóm `PhieuThu` theo `PhuongThuc` (`TIEN_MAT`, `THE_NGAN_HANG`, `QR_CHUYEN_KHOAN`). In `PhuongThuc`, `SoGiaoDich`, `TongTien` và `TyTrongPhanTram` (% trên tổng thực thu toàn hệ thống, làm tròn 2 chữ số). Sắp `TongTien` giảm dần.
  - *Kỹ thuật:* `GroupBy(PhuongThuc)` kết hợp tỷ trọng trên tổng toàn cục (bảo vệ chia cho `0`).

---

### 5.5. Nhóm 5 — Phân tích Kinh doanh, Giá lịch sử & Đánh giá Chất lượng (Q21 – Q25)

- **Q21. Doanh thu & giá trị đơn trung bình theo phân khúc khách hàng (TPH)**
  - *Yêu cầu:* Xét các hợp đồng `HOAN_TAT`, nhóm theo `KhachHang.LoaiKhach` (`STANDARD`, `MEMBER`, `CORPORATE`). In `LoaiKhach`, số đơn hoàn tất, tổng doanh thu (`SUM(TongPhaiThu)`), và giá trị trung bình mỗi đơn. Sắp tổng doanh thu giảm dần.
  - *Kỹ thuật:* Khai thác trực tiếp cột phân loại TPH `LoaiKhach` kết hợp `GroupBy` + `Sum` + `Average`.
- **Q22. Doanh thu dịch vụ phụ trợ theo từng nhóm dịch vụ (giữ nhóm `0`)**
  - *Yêu cầu:* Với mọi `NhomDichVu`, tính số lượt sử dụng, tổng số lượng và tổng doanh thu (`SUM(SoLuong * DonGiaChot)`). Nhóm chưa phát sinh vẫn xuất hiện với `0, 0, 0`. In `MaNhomDV`, `TenNhomDV` và 3 chỉ số. Sắp doanh thu giảm dần, rồi `MaNhomDV`.
  - *Kỹ thuật:* Xuất phát từ `NhomDichVu` → `SelectMany(dv => dv.SuDungDichVus)` + `NULL`-safe `Sum`.
- **Q23. Phát hiện lượt đặt phòng áp dụng giá cao hơn giá niêm yết hiện hành (Mùa cao điểm)**
  - *Yêu cầu:* Tìm các `ChiTietDatPhong` có `DonGiaDemChot > HangPhong.DonGiaDemNiemYet`. In `MaDP`, `SoPhong`, `TenHang`, `DonGiaDemNiemYet`, `DonGiaDemChot`, `ChenhLech`. Sắp `ChenhLech` giảm dần, rồi `MaDP`.
  - *Kỹ thuật:* So sánh cột **Temporal Snapshot** (`DonGiaDemChot`) với giá danh mục (`DonGiaDemNiemYet`).
- **Q24. Điểm đánh giá trung bình theo từng hạng phòng (`NULL`-safe)**
  - *Yêu cầu:* Với mỗi `HangPhong`, in `MaHang`, `TenHang`, số lượt phòng đã có đánh giá (`DiemDanhGia != null`) và điểm trung bình của các lượt này. Hạng phòng chưa có đánh giá vẫn xuất hiện với số lượng `0` và điểm trung bình `NULL`. Sắp theo `MaHang`.
  - *Kỹ thuật:* `Average(ct => ct.DiemDanhGia)` kiểu nullable `decimal?` (C#) / `OptionalDouble` (Java).
- **Q25. Khách hàng có tổng chi tiêu lớn hơn hoặc bằng mức trung bình toàn hệ thống**
  - *Yêu cầu:* Tính tổng `TongPhaiThu` trên các đơn `HOAN_TAT` cho từng khách hàng có ít nhất 1 đơn hoàn tất; tính mức chi tiêu trung bình của nhóm khách này rồi liệt kê các khách đạt `>= TrungBinh`. In `MaKH`, `HoTen`, `LoaiKhach`, `TongChiTieu`. Sắp `TongChiTieu` giảm dần, rồi `MaKH`.
  - *Kỹ thuật:* Truy vấn 2 bước (tổng hợp theo khách → tính `Average` toàn cục → lọc `>= avg`), kế thừa bài toán tiêu chuẩn của `QLCHXE`.

---

### 5.6. Nhóm 6 — Truy vấn Nâng cao: Top-N Đồng hạng, Phép chia Quan hệ & Đa vai trò (Q26 – Q30)

- **Q26. Tuyên dương phòng có điểm đánh giá TB cao nhất mỗi hạng phòng (giữ đồng hạng)**
  - *Yêu cầu:* Với mỗi `HangPhong` đã có ít nhất 1 lượt đánh giá, tính điểm trung bình của từng phòng rồi tìm **tất cả** các phòng đạt điểm TB cao nhất ngay trong hạng phòng đó. **Giữ mọi phòng đồng hạng** và **bỏ qua hạng phòng chưa có đánh giá**. In `MaHang`, `TenHang`, `SoPhong`, `DiemTBPhong`. Sắp `MaHang`, `SoPhong`.
  - *Kỹ thuật:* Top-1 per group with ties (tuyệt đối không dùng `.First()`).
- **Q27. Dịch vụ đạt doanh thu cao nhất trong từng nhóm dịch vụ (giữ đồng hạng)**
  - *Yêu cầu:* Với mỗi `NhomDichVu` đã phát sinh tiêu dùng, tính doanh thu từng `DichVu` (`SUM(SoLuong * DonGiaChot)`) và xuất tất cả dịch vụ đạt doanh thu cao nhất trong nhóm đó. Giữ đồng hạng, bỏ nhóm chưa phát sinh. In `MaNhomDV`, `TenNhomDV`, `MaDV`, `TenDV`, `DoanhThuDV`. Sắp `MaNhomDV`, `MaDV`.
  - *Kỹ thuật:* Top-1 per group with ties trên tổng doanh thu tích lũy.
- **Q28. Top 3 dịch vụ phụ trợ bán chạy nhất theo tổng số lượng (giữ đồng hạng ở hạng 3)**
  - *Yêu cầu:* Tính tổng `SoLuong` đã tiêu dùng cho từng `DichVu`, tìm 3 mức số lượng cao nhất (distinct top 3) và xuất tất cả dịch vụ đạt các mức đó (nếu đồng hạng 3 thì giữ tất cả). In `MaDV`, `TenDV`, `TongSoLuong`, `DoanhThuDV`. Sắp `TongSoLuong` giảm dần, rồi `MaDV`.
  - *Kỹ thuật:* `Distinct().OrderByDescending().Take(3)` làm ngưỡng lọc Top-N giữ đồng hạng.
- **Q29. Phép chia quan hệ (Relational Division) — Khách VIP đã lưu trú ở TẤT CẢ các hạng phòng**
  - *Yêu cầu:* Tìm các `KhachHang` đã từng lưu trú (`TrangThaiDP` là `DANG_LUU_TRU` hoặc `HOAN_TAT`) qua đủ **tất cả** các `HangPhong` hiện có trong danh mục của khách sạn. In `MaKH`, `HoTen`, `LoaiKhach`, số hạng phòng đã trải nghiệm. Sắp theo `MaKH`.
  - *Kỹ thuật:* Phép chia quan hệ (`SoHangDistinct == db.HangPhongs.Count()`), nâng tầm từ Câu 08 của mẫu `QLCHXE`.
- **Q30. Báo cáo hiệu suất nhân sự đa vai trò (Lập đơn vs Thu ngân)**
  - *Yêu cầu:* Với mọi `NhanVien` (kể cả nhân viên mới chưa phát sinh nghiệp vụ), thống kê song song từ **2 liên kết khóa ngoại độc lập** (`DatPhong.MaNVTao` và `PhieuThu.MaNVThu`): số đơn đặt phòng đã lập (không tính đơn hủy), số phiếu thu đã lập và tổng số tiền đã thu (`0` nếu chưa thu). In `MaNV`, `HoTen`, `VaiTro`, `SoDonLap`, `SoPhieuThu`, `TongTienThu`. Sắp `TongTienThu` giảm dần, rồi `MaNV`.
  - *Kỹ thuật:* Tổng hợp song song trên 2 Association độc lập cùng trỏ về `NhanVien`, `NULL`-safe `Sum`.

---

### 5.7. Mẫu Code Đối chiếu Song song (C# LINQ to SQL vs Java Stream API) cho 4 Truy vấn Tiêu biểu Nhất

#### Mẫu 1 — Q02: Tìm phòng trống trong khoảng `[tuNgay, denNgay)` (Giao khoảng thời gian)
```csharp
// C# (LINQ to SQL) — SARGable NOT EXISTS với quy tắc giao khoảng (NhanCu < denNgay && tuNgay < TraCu)
var phongTrong = db.Phongs
    .Where(p => p.TrangThaiPhong == "SAN_SANG"
             && !p.ChiTietDatPhongs.Any(ct =>
                    ct.DatPhong.TrangThaiDP != "DA_HUY"
                 && ct.DatPhong.NgayNhanDuKien < denNgay
                 && tuNgay < ct.DatPhong.NgayTraDuKien))
    .OrderBy(p => p.HangPhong.DonGiaDemNiemYet)
    .ThenBy(p => p.SoPhong)
    .Select(p => new { p.SoPhong, p.Tang, p.HangPhong.TenHang, p.HangPhong.DonGiaDemNiemYet });
```
```java
// Java (Stream API) — Tương đương 1-1 bằng noneMatch
List<Phong> phongTrong = store.getDsPhong().stream()
    .filter(p -> p.getTrangThaiPhong() == TrangThaiPhong.SAN_SANG)
    .filter(p -> store.getDsChiTietDP().stream()
        .filter(ct -> ct.getSoPhong().equals(p.getSoPhong()))
        .map(ct -> store.getDatPhongById(ct.getMaDP()))
        .noneMatch(dp -> dp.getTrangThaiDP() != TrangThaiDP.DA_HUY
                      && dp.getNgayNhanDuKien().isBefore(denNgay)
                      && tuNgay.isBefore(dp.getNgayTraDuKien())))
    .sorted(Comparator.comparing((Phong p) -> store.getHangPhong(p.getMaHang()).getDonGiaDemNiemYet())
                      .thenComparing(Phong::getSoPhong))
    .collect(Collectors.toList());
```

#### Mẫu 2 — Q16: Đối soát công nợ đa nhánh `NULL`-safe (Tiền phòng + Dịch vụ - Giảm giá - Đã thu)
```csharp
// C# (LINQ to SQL) — Ép kiểu (decimal?)... ?? 0m ở mọi nhánh SUM để không bao giờ crash vì SQL NULL
var congNo = from dp in db.DatPhongs
             where dp.TrangThaiDP != "DA_HUY"
             let soDem = DbMethods.DateDiffDay(dp.NgayNhanDuKien, dp.NgayTraDuKien) ?? 1
             let tienPhong = (dp.ChiTietDatPhongs.Sum(ct => (decimal?)ct.DonGiaDemChot) ?? 0m) * soDem
             let tienDV = dp.ChiTietDatPhongs
                 .SelectMany(ct => ct.SuDungDichVus)
                 .Sum(sd => (decimal?)(sd.SoLuong * sd.DonGiaChot)) ?? 0m
             let tongTruocGiam = tienPhong + tienDV
             let tienGiam = Math.Round(tongTruocGiam * dp.TyLeGiamGiaChot / 100m, 0)
             let phaiThu = tongTruocGiam - tienGiam
             let daThu = dp.PhieuThus.Sum(pt => (decimal?)pt.SoTien) ?? 0m
             let conNo = phaiThu - daThu
             where conNo > 0
             orderby conNo descending, dp.MaDP
             select new { dp.MaDP, dp.KhachHang.HoTen, tienPhong, tienDV, tienGiam, phaiThu, daThu, conNo };
```
```java
// Java (Stream API) — Tận dụng phương thức đóng gói sẵn trên Aggregate Root DatPhong
store.getDsDatPhong().stream()
    .filter(dp -> dp.getTrangThaiDP() != TrangThaiDP.DA_HUY)
    .filter(dp -> dp.tinhConPhaiThu() > 0)
    .sorted(Comparator.comparingLong(DatPhong::tinhConPhaiThu).reversed()
                      .thenComparing(DatPhong::getMaDP))
    .forEach(dp -> /* In MaDP, HoTen, TienPhong, TienDV, TienGiam, PhaiThu, DaThu, ConPhaiThu */);
```

#### Mẫu 3 — Q26: Tuyên dương phòng có điểm đánh giá TB cao nhất mỗi hạng phòng (Giữ đồng hạng)
```csharp
// C# — Tính ĐTB cho từng phòng đã có đánh giá, rồi lọc các phòng đạt Max ngay trong MaHang của mình
var diemTheoPhong = from p in db.Phongs
                    where p.ChiTietDatPhongs.Any(ct => ct.DiemDanhGia != null)
                    select new
                    {
                        p.MaHang,
                        p.HangPhong.TenHang,
                        p.SoPhong,
                        DiemTB = p.ChiTietDatPhongs.Average(ct => ct.DiemDanhGia) // decimal?
                    };

var topPhongMoiHang = from x in diemTheoPhong
                      where x.DiemTB == diemTheoPhong
                          .Where(y => y.MaHang == x.MaHang)
                          .Max(y => y.DiemTB)
                      orderby x.MaHang, x.SoPhong
                      select x;
```
```java
// Java (Stream API) — Gom theo MaHang, tìm maxOpt và giữ toàn bộ phòng đồng hạng (Double.compare == 0)
Map<String, Double> diemTBTheoPhong = store.getDsPhong().stream()
    .flatMap(p -> {
        OptionalDouble avg = store.getDsChiTietDP().stream()
            .filter(ct -> ct.getSoPhong().equals(p.getSoPhong()) && ct.getDiemDanhGia() != null)
            .mapToDouble(ChiTietDatPhong::getDiemDanhGia)
            .average();
        return avg.isPresent() ? Stream.of(Map.entry(p, avg.getAsDouble())) : Stream.empty();
    })
    .collect(Collectors.toMap(e -> e.getKey().getSoPhong(), Map.Entry::getValue));
```

#### Mẫu 4 — Q29: Phép chia quan hệ — Khách hàng đã từng ở TẤT CẢ các hạng phòng
```csharp
// C# (LINQ to SQL) — Đếm số MaHang phân biệt khách đã ở và so sánh với tổng số HangPhong toàn khách sạn
int tongSoHang = db.HangPhongs.Count();

var khachTraiNghiemDu = from kh in db.KhachHangs
                        where tongSoHang > 0
                        let soHangDaO = kh.DatPhongs
                            .Where(dp => dp.TrangThaiDP == "DANG_LUU_TRU" || dp.TrangThaiDP == "HOAN_TAT")
                            .SelectMany(dp => dp.ChiTietDatPhongs)
                            .Select(ct => ct.Phong.MaHang)
                            .Distinct()
                            .Count()
                        where soHangDaO == tongSoHang
                        orderby kh.MaKH
                        select new { kh.MaKH, kh.HoTen, kh.LoaiKhach, soHangDaO };
```
```java
// Java (Stream API) — Kiểm tra tập MaHang đã lưu trú phủ đủ toàn bộ danh mục HangPhong
int tongSoHang = store.getDsHangPhong().size();
List<KhachHang> khachTraiNghiemDu = store.getDsKhachHang().stream()
    .filter(kh -> tongSoHang > 0 && store.getDsDatPhong().stream()
        .filter(dp -> dp.getMaKH().equals(kh.getMaKH()) && dp.daThucSuLuuTru())
        .flatMap(dp -> dp.getChiTietPhongs().stream())
        .map(ct -> store.getPhong(ct.getSoPhong()).getMaHang())
        .distinct()
        .count() == tongSoHang)
    .sorted(Comparator.comparing(KhachHang::getMaKH))
    .collect(Collectors.toList());
```

---

## 6. Ma trận Thiết kế Dữ liệu Mẫu Kiểm thử (Test Data Matrix)

Để toàn bộ 30 câu truy vấn đều cho kết quả tường minh, dễ kiểm tra tay và bắt được mọi lỗi logic tiềm ẩn, bộ dữ liệu mẫu khi cài đặt sẽ bao gồm khoảng **80–90 bản ghi** thỏa mãn ma trận sau:

| Thực thể | Quy mô mẫu | Các tình huống biên bắt buộc cài sẵn trong Seed Data |
| :--- | :---: | :--- |
| `HangPhong` | 4 hạng | `STD`, `DLX`, `SUI`, `PEN` — trong đó hạng `PEN` chưa có lượt chấm điểm nào (`Q24`, `Q26`), và có hạng không có phòng bảo trì (`Q10`). |
| `Phong` | 10 phòng | Có 1 phòng `BAO_TRI` (`Q02`, `Q10`), 1 phòng `SAN_SANG` chưa từng có đơn đặt (`Q06`, `Q11`), 1 phòng chỉ từng có đơn `DA_HUY` (`Q06`). |
| `KhachHang` | 8 khách | Đủ cả 3 lớp con TPH (`STANDARD`, `MEMBER` Silver/Gold/Platinum, `CORPORATE`); có 1 khách chưa đặt đơn nào (`Q08`, `Q12`), và 1 khách VIP đã lưu trú đủ cả 4 hạng phòng (`Q29`). |
| `NhanVien` | 4 nhân viên | Đủ 3 vai trò; có 1 nhân viên vừa lập đơn vừa thu tiền và 1 nhân viên mới nhận việc có chỉ số `0, 0, 0` (`Q30`). |
| `DatPhong` | 12 hợp đồng | Đủ 5 trạng thái (`MOI_TAO`, `DA_XAC_NHAN`, `DANG_LUU_TRU`, `HOAN_TAT`, `DA_HUY`); có đơn nối tiếp ngày trả = ngày nhận đơn sau (`Q02`); có đơn `DANG_LUU_TRU`/`HOAN_TAT` không dùng dịch vụ (`Q09`, `Q16`); có đơn thiếu cọc (`Q18`). |
| `ChiTietDatPhong` | 16 dòng | Có phòng kín sức chứa `SoKhach == SucChuaToiDa` (`Q14`), có lượt checkout sau `12:00` (`Q15`), có giá mùa cao điểm `DonGiaDemChot > DonGiaDemNiemYet` (`Q23`), có 2 phòng cùng hạng `DLX` đồng hạng ĐTB `9.5` (`Q26`). |
| `NhomDichVu` & `DichVu` | 4 nhóm, 9 DV | Có 1 nhóm dịch vụ chưa phát sinh (`Q22`, `Q27`), 1 dịch vụ chưa từng được gọi (`Q07`), dịch vụ có `DonGiaChot` khác `DonGiaNiemYet`, và có 2 dịch vụ đồng hạng ở Top 3 (`Q28`). |
| `SuDungDichVu` | 16 phiếu | Tập trung trên đơn `DANG_LUU_TRU` và `HOAN_TAT`, nhiều lần gọi dịch vụ trên cùng 1 hợp đồng `DP05` (`Q04`, `Q16`, `Q27`, `Q28`). |
| `PhieuThu` | 18 phiếu | Đủ 3 phương thức (`TIEN_MAT`, `THE_NGAN_HANG`, `QR_CHUYEN_KHOAN`) và 3 loại phiếu (`Q05`, `Q20`); có đơn `0` phiếu (`Q16`), đơn `>= 2` phiếu đóng vừa đủ (`Q17`), và phiếu trải qua 2 năm `2026`–`2027` (`Q19`). |

---

## 7. Lộ trình Triển khai sau khi Duyệt Thiết kế

Ngay sau khi giảng viên phê duyệt bản thiết kế này, đồ án sẽ được hiện thực theo 4 chặng kiểm soát chất lượng:

- [x] **Chặng 1 — Cơ sở dữ liệu SQL Server:** Đã hoàn thành `database/SmartStay.sql` (DDL 10 bảng + `CK_KhachHang_TPH` + Indexes + 93 bản ghi Seed Data) và khởi tạo trên `(localdb)\MSSQLLocalDB` (`SmartStayDB`).
- [x] **Chặng 2 — Phiên bản C# chính (Visual Studio 2022):** Đã hoàn thành `CSharp/SmartStay.sln` với ánh xạ kế thừa TPH trực tiếp trong `Data/SmartStay.dbml`, State Machine `DatPhong`, Strategy giá/thanh toán, Menu tương tác và đủ 30 truy vấn LINQ to SQL (`Queries/SmartStayQueries.cs`).
- [x] **Chặng 3 — Phiên bản Java (Antigravity IDE / VS Code):** Đã hoàn thành 30 lớp Java OOP chuẩn đa tầng (`vn.ute.smartstay.*`) và đủ 30 truy vấn bằng Java Stream API (`SmartStayStreamQueries.java`).
- [x] **Chặng 4 — Kiểm thử Đối chiếu Tự động:** Đã chạy `Diff Check` tự động 269 dòng kết quả trên toàn bộ 30 câu truy vấn (`Q01` → `Q30`), xác nhận **C# (SQL Server) và Java (Stream API) khớp 100% từng ký tự**.
