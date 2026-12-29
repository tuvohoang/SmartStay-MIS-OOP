using System;
using System.Globalization;
using SmartStay.Domain.Exceptions;

namespace SmartStay.Common
{
    /// <summary>
    /// Value Object bất biến biểu diễn khoảng ngày lưu trú nửa mở [TuNgay, DenNgay).
    /// Minh họa đầy đủ: Encapsulation, IEquatable, IComparable và Nạp chồng toán tử (Operator Overloading).
    /// </summary>
    public struct KhoangNgayLuuTru : IEquatable<KhoangNgayLuuTru>, IComparable<KhoangNgayLuuTru>
    {
        public DateTime TuNgay { get; }
        public DateTime DenNgay { get; }

        public int SoDem => (DenNgay - TuNgay).Days;

        public KhoangNgayLuuTru(DateTime tuNgay, DateTime denNgay)
        {
            DateTime d1 = tuNgay.Date;
            DateTime d2 = denNgay.Date;
            if (d2 <= d1)
            {
                throw new SmartStayDomainException(
                    "BR-01",
                    $"Khoảng lưu trú không hợp lệ: Ngày trả ({d2:dd/MM/yyyy}) phải sau Ngày nhận ({d1:dd/MM/yyyy}) ít nhất 1 đêm.");
            }
            TuNgay = d1;
            DenNgay = d2;
        }

        /// <summary>
        /// Kiểm tra hai khoảng ngày lưu trú nửa mở [A1, A2) và [B1, B2) có giao nhau không (BR-02).
        /// Cho phép khách sau nhận phòng đúng ngày khách trước trả phòng (A2 == B1 -> không giao nhau).
        /// </summary>
        public bool GiaoNhauVoi(KhoangNgayLuuTru other) =>
            TuNgay < other.DenNgay && other.TuNgay < DenNgay;

        public bool ChuaNgay(DateTime ngay)
        {
            DateTime d = ngay.Date;
            return d >= TuNgay && d < DenNgay;
        }

        // Nạp chồng toán tử & để kiểm tra nhanh 2 khoảng lưu trú có xung đột lịch hay không
        public static bool operator &(KhoangNgayLuuTru a, KhoangNgayLuuTru b) => a.GiaoNhauVoi(b);
        public static bool operator ==(KhoangNgayLuuTru a, KhoangNgayLuuTru b) => a.Equals(b);
        public static bool operator !=(KhoangNgayLuuTru a, KhoangNgayLuuTru b) => !a.Equals(b);

        public bool Equals(KhoangNgayLuuTru other) =>
            TuNgay == other.TuNgay && DenNgay == other.DenNgay;

        public override bool Equals(object obj) =>
            obj is KhoangNgayLuuTru other && Equals(other);

        public override int GetHashCode()
        {
            unchecked
            {
                return (TuNgay.GetHashCode() * 397) ^ DenNgay.GetHashCode();
            }
        }

        public int CompareTo(KhoangNgayLuuTru other)
        {
            int cmp = TuNgay.CompareTo(other.TuNgay);
            return cmp != 0 ? cmp : DenNgay.CompareTo(other.DenNgay);
        }

        public override string ToString() =>
            $"[{TuNgay.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)} -> {DenNgay.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)}, {SoDem} đêm)";
    }
}
