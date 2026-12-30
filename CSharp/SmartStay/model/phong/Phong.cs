using System;
using SmartStay.Enums;
using SmartStay.Interfaces;
using SmartStay.Models;
using SmartStay.Observers;

namespace SmartStay
{
    /// <summary>
    /// Thực thể Phòng vật lý: thực thi ICoTheDatPhong để kiểm soát trạng thái sẵn sàng / bảo trì.
    /// </summary>
    public partial class Phong : ICoTheDatPhong
    {
        public bool CoTheDatPhong() =>
            string.Equals(TrangThaiPhong, "SAN_SANG", StringComparison.OrdinalIgnoreCase);

        public void DuaVaoBaoTri() => TrangThaiPhong = "BAO_TRI";

        public void MoKhoaSanSang() => TrangThaiPhong = "SAN_SANG";

        public ViTriPhong LayThongTinViTri() => new ViTriPhong(SoPhong, Tang, TrangThaiPhong);

        /// <summary>
        /// Nested Class mô tả tọa độ tầng và trạng thái vận hành của phòng trên sơ đồ khách sạn.
        /// </summary>
        public sealed class ViTriPhong
        {
            public string SoPhong { get; }
            public int Tang { get; }
            public string TrangThai { get; }

            public ViTriPhong(string soPhong, int tang, string trangThai)
            {
                SoPhong = soPhong;
                Tang = tang;
                TrangThai = trangThai;
            }

            public override string ToString() => $"Phòng {SoPhong} (Tầng {Tang}) - {TrangThai}";
        }
    }
}
