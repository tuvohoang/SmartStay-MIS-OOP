using System;
using SmartStay.Common;

namespace SmartStay.Strategies
{
    /// <summary>
    /// Lớp cơ sở trừu tượng cho các phương thức thanh toán (Polymorphic Payment).
    /// </summary>
    public abstract class PhuongThucThanhToan
    {
        public abstract string MaPhuongThuc { get; }
        public abstract string TenHienThi { get; }

        protected abstract Result<string> KiemTraHopLeRieng(decimal soTien);

        public Result<PhieuThu> LapPhieuThu(
            string soPhieu,
            string maDP,
            string maNVThu,
            decimal soTien,
            string loaiPhieu,
            DateTime ngayThu)
        {
            if (soTien <= 0)
                return Result<PhieuThu>.Fail("Số tiền thanh toán phải lớn hơn 0.");

            var check = KiemTraHopLeRieng(soTien);
            if (!check.IsSuccess)
                return Result<PhieuThu>.Fail(check.Error);

            var pt = new PhieuThu
            {
                SoPhieu = soPhieu,
                MaDP = maDP,
                MaNVThu = maNVThu,
                NgayThu = ngayThu,
                SoTien = soTien,
                LoaiPhieu = loaiPhieu,
                PhuongThuc = MaPhuongThuc
            };
            return Result<PhieuThu>.Ok(pt);
        }
    }

    public sealed class TienMatPayment : PhuongThucThanhToan
    {
        public override string MaPhuongThuc => "TIEN_MAT";
        public override string TenHienThi => "Tiền mặt tại quầy";

        // Quy định phòng chống rủi ro tiền mặt tại quầy: tối đa 20,000,000 VNĐ / lần thu tiền mặt
        protected override Result<string> KiemTraHopLeRieng(decimal soTien) =>
            soTien > 20000000m
                ? Result<string>.Fail("Giao dịch tiền mặt tại quầy không vượt quá 20,000,000 VNĐ/lần.")
                : Result<string>.Ok("CASH-OK");
    }

    public sealed class TheNganHangPayment : PhuongThucThanhToan
    {
        public string SoTheChe { get; }

        public TheNganHangPayment(string soTheChe = "**** **** **** 8899")
        {
            SoTheChe = soTheChe;
        }

        public override string MaPhuongThuc => "THE_NGAN_HANG";
        public override string TenHienThi => $"Thẻ ngân hàng ({SoTheChe})";

        protected override Result<string> KiemTraHopLeRieng(decimal soTien) =>
            string.IsNullOrWhiteSpace(SoTheChe)
                ? Result<string>.Fail("Thiếu thông tin thẻ thanh toán.")
                : Result<string>.Ok($"POS-{SoTheChe}");
    }

    public sealed class ChuyenKhoanQRPayment : PhuongThucThanhToan
    {
        public string MaThamChieuNH { get; }

        public ChuyenKhoanQRPayment(string maThamChieuNH = "VCB-QR-2026")
        {
            MaThamChieuNH = maThamChieuNH;
        }

        public override string MaPhuongThuc => "QR_CHUYEN_KHOAN";
        public override string TenHienThi => $"Chuyển khoản VietQR ({MaThamChieuNH})";

        protected override Result<string> KiemTraHopLeRieng(decimal soTien) =>
            string.IsNullOrWhiteSpace(MaThamChieuNH)
                ? Result<string>.Fail("Chuyển khoản QR cần mã đối soát ngân hàng.")
                : Result<string>.Ok(MaThamChieuNH);
    }
}
