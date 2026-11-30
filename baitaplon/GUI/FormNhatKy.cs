using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using baitaplon.BUS;
using baitaplon.Helpers;
using baitaplon.Models;
using ClosedXML.Excel;

namespace baitaplon.GUI
{
    /// <summary>
    /// Trang quản trị: xem nhật ký người dùng và hiệu năng nghiệp vụ.
    /// Chỉ mở cho tài khoản có quyền XEM_NHAT_KY.
    /// </summary>
    public partial class FormNhatKy : Form
    {
        private readonly INhatKyService _bus = new NhatKyHoatDongBUS();

        public FormNhatKy()
        {
            InitializeComponent();
        }

        public FormNhatKy(int maTK) : this()
        {
            _maTKBanDau = maTK;
        }

        private readonly int? _maTKBanDau;

        private void FormNhatKy_Load(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            if (!TaiKhoanBUS.HasPermission("XEM_NHAT_KY")) { Close(); return; }
            UIHelper.StyleDataGridView(dgvNhatKy);
            UIHelper.StyleDataGridView(dgvHieuSuat);
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;
            try
            {
                cmbNguoiDung.Items.Add(new TaiKhoan { TenDangNhap = "Tất cả tài khoản" });
                foreach (var tk in new TaiKhoanBUS().GetAll().OrderBy(t => t.TenDangNhap))
                {
                    var muc = new TaiKhoan { MaTK = tk.MaTK, TenDangNhap = tk.TenDangNhap };
                    cmbNguoiDung.Items.Add(muc);
                    if (tk.MaTK == _maTKBanDau) cmbNguoiDung.SelectedItem = muc;
                }
                if (cmbNguoiDung.SelectedIndex < 0) cmbNguoiDung.SelectedIndex = 0;
                LoadData();
            }
            catch (Exception ex) { MessageHelper.ShowError("Không tải được danh sách tài khoản: " + ex.Message); }
        }

        private void LoadData()
        {
            try
            {
                DateTime tu = dtpTuNgay.Value.Date;
                DateTime den = dtpDenNgay.Value.Date;
                string kw = txtTimKiem.Text.Trim();

                var tk = cmbNguoiDung.SelectedItem as TaiKhoan;
                int? maTK = tk != null && tk.MaTK > 0 ? (int?)tk.MaTK : null;
                string ten = maTK.HasValue ? tk.TenDangNhap : null;
                bool chiDangNhap = chkLichSuDangNhap.Checked;
                var list = _bus.GetAll(tu, den, kw, maTK, ten, chiDangNhap);
                DataTable hieuSuat = _bus.GetHieuSuat(tu, den, kw, maTK, ten, chiDangNhap);
                dgvNhatKy.Rows.Clear();
                foreach (NhatKyHoatDong nk in list)
                {
                    int idx = dgvNhatKy.Rows.Add(
                        nk.ThoiGian.ToString("dd/MM/yyyy HH:mm:ss"),
                        nk.TenDangNhap,
                        nk.HanhDong,
                        nk.DoiTuong,
                        nk.ChiTiet,
                        nk.KetQua,
                        nk.ThoiGianXuLyMs + " ms");
                    dgvNhatKy.Rows[idx].Tag = nk;
                    if (nk.KetQua == "THAT_BAI")
                        dgvNhatKy.Rows[idx].DefaultCellStyle.ForeColor = Color.FromArgb(244, 67, 54);
                }

                dgvHieuSuat.Rows.Clear();
                foreach (DataRow r in hieuSuat.Rows)
                {
                    dgvHieuSuat.Rows.Add(r["HanhDong"], r["SoLan"], r["TrungBinhMs"] + " ms",
                        r["NhanhNhatMs"] + " ms", r["ChamNhatMs"] + " ms", r["SoLoi"]);
                }

                int soLoi = list.Count(x => x.KetQua == "THAT_BAI");
                double tb = list.Count == 0 ? 0 : list.Average(x => x.ThoiGianXuLyMs);
                int chamNhat = list.Count == 0 ? 0 : list.Max(x => x.ThoiGianXuLyMs);
                lblTongQuan.Text = string.Format(
                    "Hiển thị: {0}/tối đa 1.000 dòng   |   Thất bại: {1}   |   Thời gian TB: {2:0.0} ms   |   Chậm nhất: {3} ms",
                    list.Count, soLoi, tb, chamNhat);
            }
            catch (Exception ex) { MessageHelper.ShowError(ex.Message); }
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        /// <summary>Đọc file log sử dụng ứng dụng của người dùng đang chọn.</summary>
        private void btnDocLogFile_Click(object sender, EventArgs e)
        {
            if (!TaiKhoanBUS.HasPermission("XEM_NHAT_KY")) return;
            var tk = cmbNguoiDung.SelectedItem as TaiKhoan;
            string ten = tk != null && tk.MaTK > 0 ? tk.TenDangNhap : null;
            try
            {
                using (var frm = new FormXemLog(ten, dtpTuNgay.Value.Date, dtpDenNgay.Value.Date))
                    frm.ShowDialog(this);
            }
            catch (Exception ex) { MessageHelper.ShowError("Không đọc được log: " + ex.Message); }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (!TaiKhoanBUS.HasPermission("XEM_NHAT_KY")) return;
            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Excel Files|*.xlsx";
                    sfd.FileName = "NhatKyHoatDong_" + DateTime.Now.ToString("yyyyMMdd") + ".xlsx";
                    if (sfd.ShowDialog() != DialogResult.OK) return;

                    using (var wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add("Nhật ký");
                        for (int c = 0; c < dgvNhatKy.Columns.Count; c++)
                        {
                            ws.Cell(1, c + 1).Value = dgvNhatKy.Columns[c].HeaderText;
                            ws.Cell(1, c + 1).Style.Font.Bold = true;
                        }
                        for (int r = 0; r < dgvNhatKy.Rows.Count; r++)
                            for (int c = 0; c < dgvNhatKy.Columns.Count; c++)
                                ws.Cell(r + 2, c + 1).Value = dgvNhatKy.Rows[r].Cells[c].Value == null
                                    ? "" : dgvNhatKy.Rows[r].Cells[c].Value.ToString();

                        var ws2 = wb.Worksheets.Add("Hiệu năng");
                        for (int c = 0; c < dgvHieuSuat.Columns.Count; c++)
                        {
                            ws2.Cell(1, c + 1).Value = dgvHieuSuat.Columns[c].HeaderText;
                            ws2.Cell(1, c + 1).Style.Font.Bold = true;
                        }
                        for (int r = 0; r < dgvHieuSuat.Rows.Count; r++)
                            for (int c = 0; c < dgvHieuSuat.Columns.Count; c++)
                                ws2.Cell(r + 2, c + 1).Value = dgvHieuSuat.Rows[r].Cells[c].Value == null
                                    ? "" : dgvHieuSuat.Rows[r].Cells[c].Value.ToString();

                        ws.Columns().AdjustToContents();
                        ws2.Columns().AdjustToContents();
                        AppLogger.Do("Xuất nhật ký Excel", "Nhật ký", "Số dòng: " + dgvNhatKy.Rows.Count,
                            () => wb.SaveAs(sfd.FileName));
                    }
                    MessageHelper.ShowSuccess("Xuất nhật ký ra Excel thành công!");
                }
            }
            catch (Exception ex) { MessageHelper.ShowError("Lỗi xuất Excel: " + ex.Message); }
        }
    }
}
