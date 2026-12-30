using System;
using System.Collections.Generic;
using SmartStay.Enums;
using SmartStay.Interfaces;
using SmartStay.Models;
using SmartStay.Observers;

namespace SmartStay.Observers
{
    /// <summary>
    /// Observer 1: Thực thi ILangNgheSuKienDatPhong để ghi nhật ký kiểm toán chuyển trạng thái (Audit Trail).
    /// </summary>
    public sealed class AuditLogObserver : ILangNgheSuKienDatPhong
    {
        private readonly List<string> _logs = new List<string>();

        public IReadOnlyList<string> NhatKy => _logs.AsReadOnly();

        public void DangKyTheoDoi(DatPhong datPhong)
        {
            datPhong.TrangThaiChanged -= OnTrangThaiChanged;
            datPhong.TrangThaiChanged += OnTrangThaiChanged;
        }

        private void OnTrangThaiChanged(object sender, BookingStatusChangedEventArgs e)
        {
            XuLySuKien(sender as DatPhong, e);
        }

        public void XuLySuKien(DatPhong hopDong, BookingStatusChangedEventArgs suKien)
        {
            string dong = $"[AUDIT {DateTime.Now:HH:mm:ss}] Hợp đồng {suKien.MaDP}: {suKien.TrangThaiCu} -> {suKien.TrangThaiMoi} | {suKien.GhiChu}";
            _logs.Add(dong);
        }

        public void XoaNhatKy() => _logs.Clear();
    }
}
