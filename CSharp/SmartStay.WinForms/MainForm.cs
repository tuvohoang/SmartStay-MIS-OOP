using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using SmartStay.Reporting;
using SmartStay.Strategies;
using SmartStay.Enums;
using SmartStay.Interfaces;
using SmartStay.Models;
using SmartStay.DAO;
using SmartStay.Testing;
using SmartStay.Services;
using SmartStay.Exceptions;
using SmartStay.Query;

namespace SmartStay.WinForms
{
    public sealed class MainForm : Form
    {
        private readonly string _connStr = SmartStay.Properties.Settings.Default.SmartStayDBConnectionString;
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        private readonly List<string> _sessionEvents = new List<string>();

        // Tab 1: 30 Queries
        private ComboBox _cboNhomQuery;
        private ListBox _lstQueries;
        private Panel _pnlQ02Dates;
        private DateTimePicker _dtpQ02Tu;
        private DateTimePicker _dtpQ02Den;
        private Label _lblQueryTitle;
        private Label _lblQueryTech;
        private DataGridView _dgvQuery;
        private DataTable _currentQueryTable;
        private QueryDescriptor _currentQueryDesc;

        // Tab 2: Reception Booking
        private ComboBox _cboKhachHang;
        private Label _lblThongTinKhachDaHinh;
        private ComboBox _cboNhanVienTao;
        private DateTimePicker _dtpNhanMoi;
        private DateTimePicker _dtpTraMoi;
        private ComboBox _cboStrategyGia;
        private NumericUpDown _nudSoKhachMoiPhong;
        private DataGridView _dgvPhongTrong;

        // Tab 3: Cashier & State Machine & Folio
        private DataGridView _dgvHopDong;
        private TextBox _txtFolio;
        private NumericUpDown _nudSoTienThu;
        private ComboBox _cboLoaiPhieu;
        private ComboBox _cboPhuongThucTT;
        private ComboBox _cboDichVu;
        private NumericUpDown _nudSLDichVu;
        private ComboBox _cboPhongTrongDon;
        private CheckBox _chkTraTre14h30;
        private NumericUpDown _nudDiemDanhGia;

        // Tab 4: Unit Tests & Observer Logs
        private Label _lblTestSummary;
        private DataGridView _dgvTests;
        private ListBox _lstEventLogs;

        public MainForm()
        {
            Text = "SmartStay Boutique Hotel MIS — Hệ thống Quản lý Đặt phòng, Tài chính & 30 Truy vấn LINQ to SQL";
            Size = new Size(1380, 840);
            MinimumSize = new Size(1120, 700);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            BackColor = Color.FromArgb(248, 250, 252);

            KhoiTaoGiaoDien();
            TaiDuLieuKhoiDau();
        }

        private void KhoiTaoGiaoDien()
        {
            // Banner trên cùng
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(15, 23, 42),
                Padding = new Padding(18, 10, 18, 10)
            };

            var lblBanner = new Label
            {
                Text = "SMARTSTAY MIS  |  C# LINQ TO SQL (.dbml TPH) • 4 TÍNH CHẤT OOP • DESIGN PATTERNS • 30 TRUY VẤN",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(18, 17)
            };

            var btnResetDB = TaoNut("Khôi phục Dữ liệu Mẫu Gốc (93 bản ghi)", Color.FromArgb(180, 83, 9), 285);
            btnResetDB.Dock = DockStyle.Right;
            btnResetDB.Click += (s, e) => ThucHienResetDB();

            header.Controls.Add(lblBanner);
            header.Controls.Add(btnResetDB);

            var tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10f, FontStyle.Regular),
                Padding = new Point(14, 6)
            };

            tabs.TabPages.Add(TaoTab1_30TruyVan());
            tabs.TabPages.Add(TaoTab2_DatPhongMoi());
            tabs.TabPages.Add(TaoTab3_ThuNganVaFolio());
            tabs.TabPages.Add(TaoTab4_UnitTestsVaLogs());

            Controls.Add(tabs);
            Controls.Add(header);
        }

        // =====================================================================
        // TAB 1: TRUNG TÂM 30 CÂU TRUY VẤN LINQ TO SQL & XUẤT CSV
        // =====================================================================
        private TabPage TaoTab1_30TruyVan()
        {
            var page = new TabPage("1. Trung tâm 30 Truy vấn (LINQ to SQL)");
            var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 390, BackColor = Color.FromArgb(226, 232, 240) };
            split.Panel1.BackColor = Color.White;
            split.Panel1.Padding = new Padding(10);
            split.Panel2.BackColor = Color.FromArgb(248, 250, 252);
            split.Panel2.Padding = new Padding(12);

            var lblLoc = new Label { Text = "Lọc theo nhóm kỹ thuật:", Dock = DockStyle.Top, Height = 24, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            _cboNhomQuery = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList };
            _cboNhomQuery.Items.Add("Tất cả 6 nhóm (Q01 -> Q30)");
            foreach (var g in SmartStayQueryCatalog.DanhSach30Cau.Select(x => x.Nhom).Distinct())
                _cboNhomQuery.Items.Add(g);
            _cboNhomQuery.SelectedIndex = 0;
            _cboNhomQuery.SelectedIndexChanged += (s, e) => NapDanhSachCauHoi();

            _pnlQ02Dates = new Panel { Dock = DockStyle.Bottom, Height = 92, BackColor = Color.FromArgb(239, 246, 255), Padding = new Padding(8), Visible = false };
            var lblQ02 = new Label { Text = "Tham số khoảng ngày cho Q02 [Nhận -> Trả):", Dock = DockStyle.Top, Height = 22, Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.FromArgb(30, 64, 175) };
            var flwQ02 = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            _dtpQ02Tu = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Width = 108, Value = new DateTime(2026, 10, 10) };
            _dtpQ02Den = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Width = 108, Value = new DateTime(2026, 10, 13) };
            var btnChayQ02 = TaoNut("Lọc Q02", Color.FromArgb(37, 99, 235), 95, 28);
            btnChayQ02.Click += (s, e) => ChayCauTruyVanDangChon(true);
            flwQ02.Controls.AddRange(new Control[] { _dtpQ02Tu, _dtpQ02Den, btnChayQ02 });
            _pnlQ02Dates.Controls.Add(flwQ02);
            _pnlQ02Dates.Controls.Add(lblQ02);

            _lstQueries = new ListBox { Dock = DockStyle.Fill, IntegralHeight = false, Font = new Font("Segoe UI", 9.5f) };
            _lstQueries.SelectedIndexChanged += (s, e) => ChayCauTruyVanDangChon(false);

            split.Panel1.Controls.Add(_lstQueries);
            split.Panel1.Controls.Add(_pnlQ02Dates);
            split.Panel1.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
            split.Panel1.Controls.Add(_cboNhomQuery);
            split.Panel1.Controls.Add(lblLoc);

            // Panel phải: Thông tin câu + Xuất CSV + DataGridView
            var topCard = new Panel { Dock = DockStyle.Top, Height = 74, BackColor = Color.White, Padding = new Padding(12, 8, 12, 8) };
            _lblQueryTitle = new Label { Text = "Chọn câu truy vấn bên trái", Font = new Font("Segoe UI", 11.5f, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), AutoSize = true, Location = new Point(12, 10) };
            _lblQueryTech = new Label { Text = "Kỹ thuật LINQ to SQL", Font = new Font("Segoe UI", 9.5f, FontStyle.Italic), ForeColor = Color.FromArgb(71, 85, 105), AutoSize = true, Location = new Point(12, 40) };
            var btnExportCsv = TaoNut("Xuất bảng này ra CSV (Excel)", Color.FromArgb(15, 118, 110), 230);
            btnExportCsv.Dock = DockStyle.Right;
            btnExportCsv.Click += (s, e) => XuatBangHienTaiRaCsv();
            topCard.Controls.Add(_lblQueryTitle);
            topCard.Controls.Add(_lblQueryTech);
            topCard.Controls.Add(btnExportCsv);

            _dgvQuery = TaoBangChuan();
            split.Panel2.Controls.Add(_dgvQuery);
            split.Panel2.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10 });
            split.Panel2.Controls.Add(topCard);

            page.Controls.Add(split);
            return page;
        }

        // =====================================================================
        // TAB 2: QUẦY LỄ TÂN — ĐẶT PHÒNG MỚI ĐA HÌNH & LƯU SQL SERVER
        // =====================================================================
        private TabPage TaoTab2_DatPhongMoi()
        {
            var page = new TabPage("2. Quầy Lễ tân — Đặt phòng mới (CRUD SQL)");
            var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 450, BackColor = Color.FromArgb(226, 232, 240) };
            split.Panel1.BackColor = Color.White;
            split.Panel1.Padding = new Padding(16);
            split.Panel2.BackColor = Color.FromArgb(248, 250, 252);
            split.Panel2.Padding = new Padding(14);

            var tbl = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 14, AutoScroll = true };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

            _cboKhachHang = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList };
            _cboKhachHang.SelectedIndexChanged += (s, e) => CapNhatNhanKhachDaHinh();
            _lblThongTinKhachDaHinh = new Label
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Color.FromArgb(240, 253, 244),
                ForeColor = Color.FromArgb(22, 101, 52),
                Padding = new Padding(8),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };

            _cboNhanVienTao = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList };
            _dtpNhanMoi = new DateTimePicker { Dock = DockStyle.Top, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Value = new DateTime(2026, 11, 10) };
            _dtpTraMoi = new DateTimePicker { Dock = DockStyle.Top, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Value = new DateTime(2026, 11, 13) };

            var btnTimPhong = TaoNut("1. Kiểm tra & Lọc Phòng Trống Khả Dụng", Color.FromArgb(37, 99, 235), 390, 36);
            btnTimPhong.Dock = DockStyle.Top;
            btnTimPhong.Click += (s, e) => NapDanhSachPhongTrongTab2();

            _cboStrategyGia = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList };
            _cboStrategyGia.Items.AddRange(new object[]
            {
                "Giá tiêu chuẩn ngày thường (x1.00 — GiaNgayThuongStrategy)",
                "Giá mùa cao điểm / Lễ Tết (x1.20 — GiaMuaCaoDiemStrategy)"
            });
            _cboStrategyGia.SelectedIndex = 0;

            _nudSoKhachMoiPhong = new NumericUpDown { Dock = DockStyle.Top, Minimum = 1, Maximum = 10, Value = 2 };

            var btnLuuDon = TaoNut("2. Tạo & Lưu Hợp Đồng Mới Vào SQL Server", Color.FromArgb(124, 58, 237), 390, 42);
            btnLuuDon.Dock = DockStyle.Top;
            btnLuuDon.Click += (s, e) => ThucHienTaoDatPhongMoi();

            ThemDongForm(tbl, "Khách hàng (Ánh xạ đa hình TPH từ SQL Server):", _cboKhachHang);
            tbl.Controls.Add(_lblThongTinKhachDaHinh);
            ThemDongForm(tbl, "Nhân viên lập hợp đồng (MaNVTao):", _cboNhanVienTao);
            ThemDongForm(tbl, "Ngày nhận phòng dự kiến:", _dtpNhanMoi);
            ThemDongForm(tbl, "Ngày trả phòng dự kiến:", _dtpTraMoi);
            tbl.Controls.Add(new Panel { Height = 8 });
            tbl.Controls.Add(btnTimPhong);
            ThemDongForm(tbl, "Chiến lược định giá phòng (Strategy Pattern):", _cboStrategyGia);
            ThemDongForm(tbl, "Số khách mỗi phòng (thử nhập 5 cho phòng STD để test Exception):", _nudSoKhachMoiPhong);
            tbl.Controls.Add(new Panel { Height = 10 });
            tbl.Controls.Add(btnLuuDon);

            split.Panel1.Controls.Add(tbl);

            var lblGrid = new Label
            {
                Text = " tích chọn 1 hoặc nhiều phòng trống bên dưới (Đặt >= 3 phòng cho Khách Doanh nghiệp sẽ tự động cộng thêm +2% chiết khấu đoàn!):",
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 64, 175)
            };

            _dgvPhongTrong = TaoBangChuan(false);
            _dgvPhongTrong.Columns.Add(new DataGridViewCheckBoxColumn { Name = "Chon", HeaderText = "Chọn", Width = 55 });
            _dgvPhongTrong.Columns.Add("SoPhong", "Số phòng");
            _dgvPhongTrong.Columns.Add("Tang", "Tầng");
            _dgvPhongTrong.Columns.Add("TenHang", "Hạng phòng");
            _dgvPhongTrong.Columns.Add("GiaNiemYet", "Giá niêm yết / đêm");
            _dgvPhongTrong.Columns.Add("SucChua", "Sức chứa tối đa");
            for (int i = 1; i < _dgvPhongTrong.Columns.Count; i++) _dgvPhongTrong.Columns[i].ReadOnly = true;

            split.Panel2.Controls.Add(_dgvPhongTrong);
            split.Panel2.Controls.Add(lblGrid);
            page.Controls.Add(split);
            return page;
        }

        // =====================================================================
        // TAB 3: QUẦY THU NGÂN, VÒNG ĐỜI STATE MACHINE & HÓA ĐƠN GUEST FOLIO
        // =====================================================================
        private TabPage TaoTab3_ThuNganVaFolio()
        {
            var page = new TabPage("3. Thu ngân, Lưu trú & Hóa đơn Folio");
            var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 740, BackColor = Color.FromArgb(226, 232, 240) };
            split.Panel1.BackColor = Color.FromArgb(248, 250, 252);
            split.Panel1.Padding = new Padding(10);
            split.Panel2.BackColor = Color.White;
            split.Panel2.Padding = new Padding(10);

            _dgvHopDong = TaoBangChuan();
            _dgvHopDong.SelectionChanged += (s, e) => HienThiChiTietHopDongDangChon();

            // Khung tác nghiệp State Machine ở dưới bảng hợp đồng
            var pnlActions = new Panel { Dock = DockStyle.Bottom, Height = 235, BackColor = Color.White, Padding = new Padding(10) };

            var flwThu = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, WrapContents = false };
            _nudSoTienThu = new NumericUpDown { Width = 135, Maximum = 500000000, Increment = 100000, ThousandsSeparator = true, Value = 1000000 };
            _cboLoaiPhieu = new ComboBox { Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
            _cboLoaiPhieu.Items.AddRange(new object[] { "DAT_COC", "THANH_TOAN_DOT", "QUYET_TOAN" });
            _cboLoaiPhieu.SelectedIndex = 0;
            _cboPhuongThucTT = new ComboBox { Width = 175, DropDownStyle = ComboBoxStyle.DropDownList };
            _cboPhuongThucTT.Items.AddRange(new object[] { "QR_CHUYEN_KHOAN", "THE_NGAN_HANG", "TIEN_MAT" });
            _cboPhuongThucTT.SelectedIndex = 0;
            var btnThuTien = TaoNut("Lập Phiếu Thu", Color.FromArgb(22, 163, 74), 135, 31);
            btnThuTien.Click += (s, e) => ThucHienThuTienTab3();
            var btnDienDuNo = TaoNut("Điền bằng Còn nợ", Color.FromArgb(71, 85, 105), 140, 31);
            btnDienDuNo.Click += (s, e) => DienSoTienConNo();
            flwThu.Controls.AddRange(new Control[] { _nudSoTienThu, _cboLoaiPhieu, _cboPhuongThucTT, btnThuTien, btnDienDuNo });

            var flwDV = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, WrapContents = false };
            _cboPhongTrongDon = new ComboBox { Width = 90, DropDownStyle = ComboBoxStyle.DropDownList };
            _cboDichVu = new ComboBox { Width = 285, DropDownStyle = ComboBoxStyle.DropDownList };
            _nudSLDichVu = new NumericUpDown { Width = 65, Minimum = 1, Maximum = 50, Value = 2 };
            var btnGoiDV = TaoNut("Gọi Dịch vụ cho phòng", Color.FromArgb(180, 83, 9), 185, 31);
            btnGoiDV.Click += (s, e) => ThucHienGoiDichVuTab3();
            flwDV.Controls.AddRange(new Control[] { _cboPhongTrongDon, _cboDichVu, _nudSLDichVu, btnGoiDV });

            var flwState = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, WrapContents = false };
            var btnCheckIn = TaoNut("Check-in Nhận phòng", Color.FromArgb(37, 99, 235), 165, 33);
            btnCheckIn.Click += (s, e) => ThucHienCheckInTab3();
            _chkTraTre14h30 = new CheckBox { Text = "Trả trễ 14:30 (+30%)", AutoSize = true, Padding = new Padding(4, 6, 4, 0) };
            var btnCheckOut = TaoNut("Check-out Quyết toán", Color.FromArgb(15, 118, 110), 175, 33);
            btnCheckOut.Click += (s, e) => ThucHienCheckOutTab3();
            var btnHuyDon = TaoNut("Hủy đơn (Tính phạt cọc)", Color.FromArgb(220, 38, 38), 185, 33);
            btnHuyDon.Click += (s, e) => ThucHienHuyDonTab3();
            flwState.Controls.AddRange(new Control[] { btnCheckIn, _chkTraTre14h30, btnCheckOut, btnHuyDon });

            var flwRate = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, WrapContents = false };
            _nudDiemDanhGia = new NumericUpDown { Width = 75, DecimalPlaces = 1, Increment = 0.5m, Minimum = 1.0m, Maximum = 10.0m, Value = 9.5m };
            var btnChamDiem = TaoNut("Chấm điểm phòng đang chọn", Color.FromArgb(124, 58, 237), 215, 31);
            btnChamDiem.Click += (s, e) => ThucHienChamDiemTab3();
            var btnXuatFolio = TaoNut("Xuất Hóa đơn Folio (.txt)", Color.FromArgb(30, 41, 59), 205, 31);
            btnXuatFolio.Click += (s, e) => XuatFolioDangChon();
            var btnTaiLai = TaoNut("Làm mới danh sách", Color.FromArgb(100, 116, 139), 155, 31);
            btnTaiLai.Click += (s, e) => NapDanhSachHopDongTab3();
            flwRate.Controls.AddRange(new Control[] { _nudDiemDanhGia, btnChamDiem, btnXuatFolio, btnTaiLai });

            var lblActTitle = new Label { Text = "Tác nghiệp Vòng đời State Machine (lưu trực tiếp SQL Server & phát sự kiện Observer):", Dock = DockStyle.Top, Height = 24, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            pnlActions.Controls.Add(flwRate);
            pnlActions.Controls.Add(flwState);
            pnlActions.Controls.Add(flwDV);
            pnlActions.Controls.Add(flwThu);
            pnlActions.Controls.Add(lblActTitle);

            split.Panel1.Controls.Add(_dgvHopDong);
            split.Panel1.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 8 });
            split.Panel1.Controls.Add(pnlActions);

            var lblFolio = new Label { Text = "HÓA ĐƠN QUYẾT TOÁN KHÁCH SẠN (HOTEL GUEST FOLIO):", Dock = DockStyle.Top, Height = 26, Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42) };
            _txtFolio = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Both,
                WordWrap = false,
                Font = new Font("Consolas", 9.5f),
                BackColor = Color.FromArgb(248, 250, 252)
            };

            split.Panel2.Controls.Add(_txtFolio);
            split.Panel2.Controls.Add(lblFolio);
            page.Controls.Add(split);
            return page;
        }

        // =====================================================================
        // TAB 4: BỘ 24 UNIT TESTS TỰ ĐỘNG & NHẬT KÝ SỰ KIỆN OBSERVER
        // =====================================================================
        private TabPage TaoTab4_UnitTestsVaLogs()
        {
            var page = new TabPage("4. Kiểm định 24 Unit Tests & Nhật ký Observer");
            var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 470, Padding = new Padding(12) };

            var topBar = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.White, Padding = new Padding(10) };
            var btnRunTests = TaoNut("Chạy Toàn bộ 24 Unit Tests Tự động", Color.FromArgb(22, 163, 74), 275, 32);
            btnRunTests.Dock = DockStyle.Left;
            btnRunTests.Click += (s, e) => Chay20UnitTestsTrenUI();

            _lblTestSummary = new Label
            {
                Text = "Nhấn nút để chạy kiểm định tự động 24 kịch bản OOP, DAO & SQL...",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.FromArgb(22, 101, 52),
                AutoSize = true,
                Location = new Point(295, 13)
            };
            topBar.Controls.Add(_lblTestSummary);
            topBar.Controls.Add(btnRunTests);

            _dgvTests = TaoBangChuan();
            split.Panel1.Controls.Add(_dgvTests);
            split.Panel1.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
            split.Panel1.Controls.Add(topBar);

            var lblLog = new Label
            {
                Text = "SỔ NHẬT KÝ SỰ KIỆN MULTI-CAST OBSERVER (AuditLogObserver & LoyaltyUpgradeObserver):",
                Dock = DockStyle.Top,
                Height = 26,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(109, 40, 217)
            };
            _lstEventLogs = new ListBox { Dock = DockStyle.Fill, Font = new Font("Consolas", 9.5f), BackColor = Color.FromArgb(250, 245, 255) };
            split.Panel2.Controls.Add(_lstEventLogs);
            split.Panel2.Controls.Add(lblLog);

            page.Controls.Add(split);
            return page;
        }

        // =====================================================================
        // XỬ LÝ SỰ KIỆN & KẾT NỐI DỮ LIỆU SQL SERVER
        // =====================================================================

        private void TaiDuLieuKhoiDau()
        {
            NapDanhSachCauHoi();
            NapDanhMucTab2VaTab3();
            NapDanhSachPhongTrongTab2();
            NapDanhSachHopDongTab3();
            Chay20UnitTestsTrenUI();
        }

        private void NapDanhSachCauHoi()
        {
            _lstQueries.Items.Clear();
            string nhomChon = _cboNhomQuery.SelectedItem?.ToString() ?? "";
            var ds = _cboNhomQuery.SelectedIndex <= 0
                ? SmartStayQueryCatalog.DanhSach30Cau
                : SmartStayQueryCatalog.DanhSach30Cau.Where(x => x.Nhom == nhomChon).ToList();

            foreach (var q in ds) _lstQueries.Items.Add(q);
            if (_lstQueries.Items.Count > 0) _lstQueries.SelectedIndex = 0;
        }

        private void ChayCauTruyVanDangChon(bool dungNgayDongQ02)
        {
            if (!(_lstQueries.SelectedItem is QueryDescriptor desc)) return;
            _currentQueryDesc = desc;
            _pnlQ02Dates.Visible = desc.SoCau == 2;

            using (var db = new SmartStayDataContext(_connStr))
            {
                DateTime? tu = (desc.SoCau == 2 && dungNgayDongQ02) ? _dtpQ02Tu.Value.Date : (DateTime?)null;
                DateTime? den = (desc.SoCau == 2 && dungNgayDongQ02) ? _dtpQ02Den.Value.Date : (DateTime?)null;

                _currentQueryTable = SmartStayQueryCatalog.ThucThiDataTable(db, desc.SoCau, tu, den, out string ghiChu);
                _dgvQuery.DataSource = _currentQueryTable;
                _lblQueryTitle.Text = $"Q{desc.SoCau:D2}. {desc.TieuDe}  ({ _currentQueryTable.Rows.Count } dòng)";
                _lblQueryTech.Text = $"[{desc.Nhom}] Kỹ thuật: {desc.KyThuatCotLoi}" + (string.IsNullOrEmpty(ghiChu) ? "" : $"  •  {ghiChu}");
            }
        }

        private void XuatBangHienTaiRaCsv()
        {
            if (_currentQueryTable == null || _currentQueryDesc == null) return;
            using (var sfd = new SaveFileDialog
            {
                Filter = "CSV Excel UTF-8 (*.csv)|*.csv",
                FileName = $"SmartStay_Q{_currentQueryDesc.SoCau:D2}.csv"
            })
            {
                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    string path = CsvReportExporter<object>.XuatDataTableRaCsv(_currentQueryTable, sfd.FileName);
                    MessageBox.Show($"Đã xuất thành công ra file CSV:\n{path}", "Xuất CSV thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void NapDanhMucTab2VaTab3()
        {
            using (var db = new SmartStayDataContext(_connStr))
            {
                _cboKhachHang.Items.Clear();
                foreach (var kh in db.KhachHangs.OrderBy(k => k.MaKH))
                    _cboKhachHang.Items.Add(new ComboItem(kh.MaKH, $"{kh.MaKH} — {kh.HoTen} [{kh.GetType().Name}]"));
                if (_cboKhachHang.Items.Count > 0) _cboKhachHang.SelectedIndex = 0;

                _cboNhanVienTao.Items.Clear();
                foreach (var nv in db.NhanViens.OrderBy(n => n.MaNV))
                    _cboNhanVienTao.Items.Add(new ComboItem(nv.MaNV, $"{nv.MaNV} — {nv.HoTen} ({nv.VaiTro})"));
                if (_cboNhanVienTao.Items.Count > 0) _cboNhanVienTao.SelectedIndex = 0;

                _cboDichVu.Items.Clear();
                foreach (var dv in db.DichVus.OrderBy(d => d.MaDV))
                    _cboDichVu.Items.Add(new ComboItem(dv.MaDV, $"{dv.MaDV} — {dv.TenDV} ({dv.DonGiaNiemYet.ToString("#,##0", Inv)}/{dv.DonViTinh})"));
                if (_cboDichVu.Items.Count > 0) _cboDichVu.SelectedIndex = 0;
            }
        }

        private void CapNhatNhanKhachDaHinh()
        {
            if (!(_cboKhachHang.SelectedItem is ComboItem item)) return;
            using (var db = new SmartStayDataContext(_connStr))
            {
                var kh = db.KhachHangs.FirstOrDefault(k => k.MaKH == item.Value);
                if (kh == null) return;
                _lblThongTinKhachDaHinh.Text =
                    $"Lớp C# Runtime: {kh.GetType().Name}  |  {kh.MoTaPhanHang()}\n" +
                    $"Chiết khấu (1 phòng, 3 đêm): {kh.TinhTyLeGiam(3, 1):0.##}%  |  Đoàn >=3 phòng: {kh.TinhTyLeGiam(3, 3):0.##}%  |  Cọc yêu cầu: {kh.TinhTyLeCocYeuCau():0.##}%";
            }
        }

        private void NapDanhSachPhongTrongTab2()
        {
            try
            {
                var khoang = new KhoangNgayLuuTru(_dtpNhanMoi.Value, _dtpTraMoi.Value);
                _dgvPhongTrong.Rows.Clear();
                using (var db = new SmartStayDataContext(_connStr))
                {
                    var svc = new BookingService(db);
                    foreach (var p in svc.LayDanhSachPhongTrong(khoang))
                    {
                        _dgvPhongTrong.Rows.Add(false, p.SoPhong, p.Tang, p.HangPhong.TenHang, p.HangPhong.DonGiaDemNiemYet.ToString("#,##0", Inv), p.HangPhong.SucChuaToiDa);
                    }
                }
            }
            catch (SmartStayDomainException ex)
            {
                MessageBox.Show($"[{ex.MaQuyTac}] {ex.Message}", "Khoảng ngày không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ThucHienTaoDatPhongMoi()
        {
            try
            {
                if (!(_cboKhachHang.SelectedItem is ComboItem khItem) || !(_cboNhanVienTao.SelectedItem is ComboItem nvItem))
                    return;

                var khoang = new KhoangNgayLuuTru(_dtpNhanMoi.Value, _dtpTraMoi.Value);
                var chonPhongs = new Dictionary<string, int>();
                int soKhach = (int)_nudSoKhachMoiPhong.Value;

                foreach (DataGridViewRow row in _dgvPhongTrong.Rows)
                {
                    bool isChecked = row.Cells["Chon"].Value is bool b && b;
                    if (isChecked)
                    {
                        chonPhongs[row.Cells["SoPhong"].Value.ToString()] = soKhach;
                    }
                }

                IChinhSachGiaPhong strategy = _cboStrategyGia.SelectedIndex == 1
                    ? (IChinhSachGiaPhong)new GiaMuaCaoDiemStrategy(1.20m)
                    : new GiaNgayThuongStrategy();

                using (var db = new SmartStayDataContext(_connStr))
                {
                    var svc = new BookingService(db);
                    var dp = svc.TaoDatPhongMoiLuuDB(khItem.Value, nvItem.Value, khoang, chonPhongs, strategy);
                    GhiLogObserverVaoUI(svc, $"[CREATE] Đã tạo mới hợp đồng {dp.MaDP} ({chonPhongs.Count} phòng) cho {khItem.Value}, Phải thu = {dp.TinhTongPhaiThu():#,##0} VNĐ.");

                    NapDanhSachPhongTrongTab2();
                    NapDanhSachHopDongTab3(dp.MaDP);
                    ChayCauTruyVanDangChon(false);

                    MessageBox.Show(
                        $"Đã tạo và lưu thành công Hợp đồng {dp.MaDP} vào SQL Server!\n\n" +
                        $"• Số đêm: {dp.SoDem} đêm ({chonPhongs.Count} phòng)\n" +
                        $"• Chiết khấu đa hình đã chốt: {dp.TyLeGiamGiaChot:0.##}%\n" +
                        $"• Tiền đặt cọc yêu cầu: {dp.TienCocYeuCau:#,##0} VNĐ\n" +
                        $"• Tổng phải thu: {dp.TinhTongPhaiThu():#,##0} VNĐ\n\n" +
                        "Bạn có thể sang Tab 3 để Thu cọc, Check-in, Gọi dịch vụ và Quyết toán!",
                        "Tạo Hợp đồng thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (SmartStayDomainException ex)
            {
                MessageBox.Show($"Vi phạm quy tắc [{ex.MaQuyTac}] ({ex.GetType().Name}):\n{ex.Message}", "Chốt chặn Nghiệp vụ OOP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NapDanhSachHopDongTab3(string chonMaDP = null)
        {
            using (var db = new SmartStayDataContext(_connStr))
            {
                var dt = new DataTable();
                dt.Columns.Add("Mã ĐP");
                dt.Columns.Add("Khách hàng");
                dt.Columns.Add("Phân loại");
                dt.Columns.Add("Nhận -> Trả");
                dt.Columns.Add("Trạng thái");
                dt.Columns.Add("Cọc YC");
                dt.Columns.Add("Phải thu");
                dt.Columns.Add("Đã thu");
                dt.Columns.Add("Còn nợ");

                foreach (var dp in db.DatPhongs.OrderByDescending(d => d.MaDP).ToList())
                {
                    dt.Rows.Add(
                        dp.MaDP,
                        dp.KhachHang.HoTen,
                        dp.KhachHang.LoaiKhach,
                        $"{dp.NgayNhanDuKien:dd/MM} -> {dp.NgayTraDuKien:dd/MM/yyyy}",
                        dp.TrangThaiDP,
                        dp.TienCocYeuCau.ToString("#,##0", Inv),
                        dp.TinhTongPhaiThu().ToString("#,##0", Inv),
                        dp.TinhDaThu().ToString("#,##0", Inv),
                        dp.TinhConPhaiThu().ToString("#,##0", Inv));
                }

                _dgvHopDong.DataSource = dt;

                if (!string.IsNullOrEmpty(chonMaDP))
                {
                    foreach (DataGridViewRow r in _dgvHopDong.Rows)
                    {
                        if (r.Cells[0].Value?.ToString() == chonMaDP)
                        {
                            r.Selected = true;
                            _dgvHopDong.CurrentCell = r.Cells[0];
                            break;
                        }
                    }
                }
            }
            HienThiChiTietHopDongDangChon();
        }

        private string LayMaDPDangChon() =>
            _dgvHopDong.CurrentRow?.Cells[0]?.Value?.ToString();

        private void HienThiChiTietHopDongDangChon()
        {
            string maDP = LayMaDPDangChon();
            if (string.IsNullOrEmpty(maDP)) return;

            using (var db = new SmartStayDataContext(_connStr))
            {
                var dp = db.DatPhongs.FirstOrDefault(d => d.MaDP == maDP);
                if (dp == null) return;

                _txtFolio.Text = HotelFolioFormatter.TaoBanInFolio(dp);
                _cboPhongTrongDon.Items.Clear();
                foreach (var ct in dp.ChiTietDatPhongs.OrderBy(c => c.SoPhong))
                    _cboPhongTrongDon.Items.Add(ct.SoPhong);
                if (_cboPhongTrongDon.Items.Count > 0) _cboPhongTrongDon.SelectedIndex = 0;
            }
        }

        private void DienSoTienConNo()
        {
            string maDP = LayMaDPDangChon();
            if (string.IsNullOrEmpty(maDP)) return;
            using (var db = new SmartStayDataContext(_connStr))
            {
                var dp = db.DatPhongs.FirstOrDefault(d => d.MaDP == maDP);
                if (dp != null && dp.TinhConPhaiThu() > 0)
                {
                    _nudSoTienThu.Value = dp.TinhConPhaiThu();
                    _cboLoaiPhieu.SelectedItem = "QUYET_TOAN";
                }
            }
        }

        private void ThucHienThuTienTab3()
        {
            string maDP = LayMaDPDangChon();
            if (string.IsNullOrEmpty(maDP)) return;

            try
            {
                PhuongThucThanhToan method;
                switch (_cboPhuongThucTT.SelectedItem?.ToString())
                {
                    case "TIEN_MAT": method = new TienMatPayment(); break;
                    case "THE_NGAN_HANG": method = new TheNganHangPayment("**** **** **** 6868"); break;
                    default: method = new ChuyenKhoanQRPayment("VCB-QR-LIVE"); break;
                }

                using (var db = new SmartStayDataContext(_connStr))
                {
                    var svc = new BookingService(db);
                    var pt = svc.ThuTienHopDongLuuDB(maDP, "NV02", _nudSoTienThu.Value, _cboLoaiPhieu.SelectedItem.ToString(), method);
                    GhiLogObserverVaoUI(svc, $"[PAYMENT] Lập phiếu {pt.SoPhieu} cho {maDP}: +{pt.SoTien:#,##0} VNĐ ({method.TenHienThi})");
                }
                NapDanhSachHopDongTab3(maDP);
                ChayCauTruyVanDangChon(false);
            }
            catch (SmartStayDomainException ex)
            {
                MessageBox.Show($"[{ex.MaQuyTac}] ({ex.GetType().Name}):\n{ex.Message}", "Chặn giao dịch thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ThucHienCheckInTab3()
        {
            string maDP = LayMaDPDangChon();
            if (string.IsNullOrEmpty(maDP)) return;
            try
            {
                using (var db = new SmartStayDataContext(_connStr))
                {
                    var dp = db.DatPhongs.First(d => d.MaDP == maDP);
                    var svc = new BookingService(db);
                    svc.CheckInHopDongLuuDB(maDP, dp.NgayNhanDuKien.Date.AddHours(14));
                    GhiLogObserverVaoUI(svc);
                }
                NapDanhSachHopDongTab3(maDP);
                ChayCauTruyVanDangChon(false);
            }
            catch (SmartStayDomainException ex)
            {
                MessageBox.Show($"[{ex.MaQuyTac}] {ex.Message}", "State Machine Guard", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ThucHienGoiDichVuTab3()
        {
            string maDP = LayMaDPDangChon();
            string soPhong = _cboPhongTrongDon.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(maDP) || string.IsNullOrEmpty(soPhong) || !(_cboDichVu.SelectedItem is ComboItem dvItem)) return;

            try
            {
                using (var db = new SmartStayDataContext(_connStr))
                {
                    var dp = db.DatPhongs.First(d => d.MaDP == maDP);
                    var svc = new BookingService(db);
                    var sd = svc.GoiDichVuLuuDB(maDP, soPhong, dvItem.Value, (int)_nudSLDichVu.Value, dp.NgayNhanDuKien.Date.AddDays(1).AddHours(10));
                    GhiLogObserverVaoUI(svc, $"[SERVICE] Phòng {soPhong} ({maDP}) gọi {sd.SoLuong} x {dvItem.Value} = {sd.ThanhTien:#,##0} VNĐ");
                }
                NapDanhSachHopDongTab3(maDP);
                ChayCauTruyVanDangChon(false);
            }
            catch (SmartStayDomainException ex)
            {
                MessageBox.Show($"[{ex.MaQuyTac}] {ex.Message}", "State Machine Guard", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ThucHienCheckOutTab3()
        {
            string maDP = LayMaDPDangChon();
            if (string.IsNullOrEmpty(maDP)) return;
            try
            {
                using (var db = new SmartStayDataContext(_connStr))
                {
                    var dp = db.DatPhongs.First(d => d.MaDP == maDP);
                    DateTime gioRa = _chkTraTre14h30.Checked
                        ? dp.NgayTraDuKien.Date.AddHours(14).AddMinutes(30)
                        : dp.NgayTraDuKien.Date.AddHours(11).AddMinutes(30);

                    var svc = new BookingService(db);
                    svc.TraPhongQuyetToanLuuDB(maDP, gioRa);
                    GhiLogObserverVaoUI(svc);
                }
                NapDanhMucTab2VaTab3(); // cập nhật nếu khách được tự động nâng hạng thẻ!
                NapDanhSachHopDongTab3(maDP);
                ChayCauTruyVanDangChon(false);
            }
            catch (SmartStayDomainException ex)
            {
                MessageBox.Show($"[{ex.MaQuyTac}] {ex.Message}", "Chưa đủ điều kiện trả phòng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ThucHienHuyDonTab3()
        {
            string maDP = LayMaDPDangChon();
            if (string.IsNullOrEmpty(maDP)) return;
            try
            {
                KetQuaQuyetToanHuyDon kqHuy;
                using (var db = new SmartStayDataContext(_connStr))
                {
                    var dp = db.DatPhongs.First(d => d.MaDP == maDP);
                    var svc = new BookingService(db);
                    kqHuy = svc.HuyHopDongLuuDB(maDP, dp.NgayNhanDuKien.AddDays(-4), "Khách yêu cầu hủy tại quầy");
                    GhiLogObserverVaoUI(svc);
                }
                NapDanhSachHopDongTab3(maDP);
                NapDanhSachPhongTrongTab2();
                ChayCauTruyVanDangChon(false);

                MessageBox.Show(
                    $"Đã hủy hợp đồng {maDP}!\n\n" +
                    $"• Chính sách áp dụng: {kqHuy.DienGiai}\n" +
                    $"• Phí phạt giữ lại: {kqHuy.TienPhatHuyDon:#,##0} VNĐ\n" +
                    $"• Số tiền hoàn lại khách: {kqHuy.TienHoanTraKhach:#,##0} VNĐ",
                    "Quyết toán Hủy Hợp đồng", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SmartStayDomainException ex)
            {
                MessageBox.Show($"[{ex.MaQuyTac}] {ex.Message}", "Không thể hủy hợp đồng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ThucHienChamDiemTab3()
        {
            string maDP = LayMaDPDangChon();
            string soPhong = _cboPhongTrongDon.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(maDP) || string.IsNullOrEmpty(soPhong)) return;

            try
            {
                using (var db = new SmartStayDataContext(_connStr))
                {
                    var svc = new BookingService(db);
                    svc.ChamDiemPhongLuuDB(maDP, soPhong, _nudDiemDanhGia.Value);
                    GhiLogObserverVaoUI(svc, $"[RATING] Khách chấm điểm phòng {soPhong} ({maDP}): {_nudDiemDanhGia.Value:0.0}/10");
                }
                HienThiChiTietHopDongDangChon();
                ChayCauTruyVanDangChon(false);
            }
            catch (SmartStayDomainException ex)
            {
                MessageBox.Show($"[{ex.MaQuyTac}] {ex.Message}", "Chặn đánh giá khi chưa hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void XuatFolioDangChon()
        {
            string maDP = LayMaDPDangChon();
            if (string.IsNullOrEmpty(maDP)) return;

            using (var db = new SmartStayDataContext(_connStr))
            {
                var dp = db.DatPhongs.FirstOrDefault(d => d.MaDP == maDP);
                if (dp == null) return;
                string path = HotelFolioFormatter.LuuFolioRaFile(dp, "Exports");
                MessageBox.Show($"Đã xuất Hóa đơn Guest Folio ra file:\n{path}", "Xuất Folio thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ThucHienResetDB()
        {
            if (MessageBox.Show(
                "Khôi phục toàn bộ CSDL SmartStayDB về đúng 93 bản ghi dữ liệu mẫu gốc ban đầu?",
                "Xác nhận Reset Database", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            DatabaseResetService.KhoiPhucDuLieuMauGoc(_connStr);
            _sessionEvents.Insert(0, $"[RESET {DateTime.Now:HH:mm:ss}] Đã khôi phục nguyên trạng 93 bản ghi dữ liệu mẫu chuẩn trong SQL Server.");
            CapNhatListBoxLog();
            TaiDuLieuKhoiDau();
            MessageBox.Show("Đã khôi phục nguyên trạng 93 bản ghi dữ liệu mẫu chuẩn!", "Reset hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Chay20UnitTestsTrenUI()
        {
            var results = SmartStayUnitTests.ChayTatCa20Tests(_connStr);
            var dt = new DataTable();
            dt.Columns.Add("Kết quả");
            dt.Columns.Add("Mã");
            dt.Columns.Add("Nhóm Kiểm thử");
            dt.Columns.Add("Kịch bản Kiểm định");
            dt.Columns.Add("Chi tiết Đối chứng");

            foreach (var r in results)
            {
                dt.Rows.Add(r.Passed ? "PASS" : "FAIL", r.MaTest, r.NhomKiemThu, r.TenKichBan, r.ChiTiet);
            }

            _dgvTests.DataSource = dt;
            int passed = results.Count(x => x.Passed);
            _lblTestSummary.Text = $"KẾT QUẢ: {passed}/{results.Count} UNIT TESTS PASSED ({(passed == results.Count ? "100% XANH — ĐẠT CHUẨN" : "CÓ TEST LỖI — HÃY RESET DB")})";
            _lblTestSummary.ForeColor = passed == results.Count ? Color.FromArgb(22, 101, 52) : Color.FromArgb(185, 28, 28);
        }

        private void GhiLogObserverVaoUI(BookingService svc, string extra = null)
        {
            foreach (var upg in svc.LoyaltyObserver.LichSuNangHang) _sessionEvents.Insert(0, upg);
            foreach (var log in svc.AuditObserver.NhatKy) _sessionEvents.Insert(0, log);
            if (!string.IsNullOrEmpty(extra)) _sessionEvents.Insert(0, extra);
            CapNhatListBoxLog();
        }

        private void CapNhatListBoxLog()
        {
            _lstEventLogs.Items.Clear();
            foreach (var line in _sessionEvents) _lstEventLogs.Items.Add(line);
        }

        // =====================================================================
        // UI HELPERS
        // =====================================================================
        private static DataGridView TaoBangChuan(bool readOnly = true)
        {
            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = readOnly,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(241, 245, 249) },
                ColumnHeadersHeight = 34,
                RowTemplate = { Height = 28 }
            };
            return dgv;
        }

        private static Button TaoNut(string text, Color bg, int width, int height = 34)
        {
            return new Button
            {
                Text = text,
                BackColor = bg,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                Size = new Size(width, height),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
        }

        private static void ThemDongForm(TableLayoutPanel tbl, string nhan, Control ctrl)
        {
            tbl.Controls.Add(new Label
            {
                Text = nhan,
                AutoSize = true,
                Padding = new Padding(0, 8, 0, 2),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85)
            });
            tbl.Controls.Add(ctrl);
        }

        private sealed class ComboItem
        {
            public string Value { get; }
            public string Text { get; }
            public ComboItem(string value, string text) { Value = value; Text = text; }
            public override string ToString() => Text;
        }
    }
}
