using System;
using SmartStay.Exceptions;

namespace SmartStay.Models
{
    /// <summary>
    /// Value Object bất biến biểu diễn khoảng ngày lưu trú nửa mở [TuNgay, DenNgay).
    /// Thực thi IEquatable, IComparable và nạp chồng toán tử & để kiểm tra giao/đè lịch (BR-01, BR-02).
    /// </summary>
    public struct KhoangNgayLuuTru : IEquatable<KhoangNgayLuuTru>, IComparable<KhoangNgayLuuTru>
    {
        public DateTime TuNgay { get; }
        public DateTime DenNgay { get; }

        public int SoDem => (DenNgay - TuNgay).Days;

        public KhoangNgayLuuTru(DateTime tuNgay, DateTime denNgay)
        {
            var tu = tuNgay.Date;
            var den = denNgay.Date;
            if (den <= tu)
                throw new SmartStayDomainException("BR-01", $"Ngày trả dự kiến ({den:dd/MM/yyyy}) phải sau ngày nhận ({tu:dd/MM/yyyy}) ít nhất 1 đêm.");

            TuNgay = tu;
            DenNgay = den;
        }

        public bool GiaoNhauVoi(KhoangNgayLuuTru other) =>
            TuNgay < other.DenNgay && other.TuNgay < DenNgay;

        /// <summary>
        /// Nạp chồng toán tử &: trả về true nếu hai khoảng ngày lưu trú có giao nhau (xung đột lịch phòng).
        /// </summary>
        public static bool operator &(KhoangNgayLuuTru a, KhoangNgayLuuTru b) => a.GiaoNhauVoi(b);

        public static bool operator ==(KhoangNgayLuuTru a, KhoangNgayLuuTru b) => a.Equals(b);
        public static bool operator !=(KhoangNgayLuuTru a, KhoangNgayLuuTru b) => !a.Equals(b);

        public bool Equals(KhoangNgayLuuTru other) =>
            TuNgay == other.TuNgay && DenNgay == other.DenNgay;

        public override bool Equals(object obj) =>
            obj is KhoangNgayLuuTru other && Equals(other);

        public override int GetHashCode() =>
            unchecked((TuNgay.GetHashCode() * 397) ^ DenNgay.GetHashCode());

        public int CompareTo(KhoangNgayLuuTru other)
        {
            int cmp = TuNgay.CompareTo(other.TuNgay);
            return cmp != 0 ? cmp : DenNgay.CompareTo(other.DenNgay);
        }

        public override string ToString() =>
            $"[{TuNgay:dd/MM/yyyy} -> {DenNgay:dd/MM/yyyy}) ({SoDem} đêm)";
    }
}
