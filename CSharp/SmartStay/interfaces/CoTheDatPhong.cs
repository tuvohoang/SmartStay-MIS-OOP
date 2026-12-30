namespace SmartStay.Interfaces
{
    /// <summary>
    /// Hợp đồng giao tiếp cho các tài nguyên phòng vật lý có thể kiểm tra sẵn sàng, tạm giữ chỗ hoặc nhả bảo trì.
    /// </summary>
    public interface ICoTheDatPhong
    {
        bool CoTheDatPhong();
        void DuaVaoBaoTri();
        void MoKhoaSanSang();
    }
}
