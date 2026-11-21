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
        private readonly NhatKyHoatDongBUS _bus = new NhatKyHoatDongBUS();

        public FormNhatKy()
        {
            InitializeComponent();
        }

        private void FormNhatKy_Load(object sender, EventArgs e)
        {
            UIHelper.StyleDataGridView(dgvNhatKy);
            UIHelper.StyleDataGridView(dgvHieuSuat);
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                DateTime tu = dtpTuNgay.Value.Date;
                DateTime den = dtpDenNgay.Value.Date.AddDays(1);
                string kw = txtTimKiem.Text.Trim();

                var list = _bus.GetAll(tu, den, kw);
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

                DataTable hieuSuat = _bus.GetHieuSuat(tu, den);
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
                    "Tổng thao tác: {0}   |   Thất bại: {1}   |   Thời gian TB: {2:0.0} ms   |   Chậm nhất: {3} ms",
                    list.Count, soLoi, tb, chamNhat);
            }
            catch (Exception ex) { MessageHelper.ShowError(ex.Message); }
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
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
                        wb.SaveAs(sfd.FileName);
                    }
                    MessageHelper.ShowSuccess("Xuất nhật ký ra Excel thành công!");
                }
            }
            catch (Exception ex) { MessageHelper.ShowError("Lỗi xuất Excel: " + ex.Message); }
        }
    }
}
