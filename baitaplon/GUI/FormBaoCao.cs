using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using baitaplon.BUS;
using baitaplon.Helpers;
using baitaplon.Reports;
using ClosedXML.Excel;

namespace baitaplon.GUI
{
    public partial class FormBaoCao : Form
    {
        private ThongKeBUS _tkBUS = new ThongKeBUS();
        private PhieuNhapBUS _pnBUS = new PhieuNhapBUS();
        private PhieuXuatBUS _pxBUS = new PhieuXuatBUS();
        private SanPhamBUS _spBUS = new SanPhamBUS();

        public FormBaoCao()
        {
            InitializeComponent();
        }

        private void FormBaoCao_Load(object sender, EventArgs e)
        {
            UIHelper.StyleDataGridView(dgvData);
            SetDefaultDateRange();
            LoadBieuDo();
            LoadBang();
        }

        /// <summary>
        /// Mặc định lọc theo đúng khoảng thời gian có giao dịch trong DB.
        /// </summary>
        private void SetDefaultDateRange()
        {
            DateTime tu = _tkBUS.GetNgayGiaoDichDauTien() ?? DateTime.Today.AddYears(-1);
            DateTime den = _tkBUS.GetNgayGiaoDichCuoiCung() ?? DateTime.Today;
            if (den < DateTime.Today) den = DateTime.Today;
            if (den < tu) den = tu;
            if (tu < dtpTuNgay.MinDate) tu = dtpTuNgay.MinDate;
            if (den > dtpDenNgay.MaxDate) den = dtpDenNgay.MaxDate;
            dtpTuNgay.Value = tu;
            dtpDenNgay.Value = den;
        }

        private void LoadBieuDo()
        {
            try
            {
                chartDoanhThu.Series.Clear();
                chartDoanhThu.ChartAreas.Clear();
                ChartArea area = new ChartArea("Main");
                area.AxisX.Title = "Tháng";
                area.AxisY.Title = "Giá trị (VNĐ)";
                area.AxisX.Interval = 1;
                area.AxisY.LabelStyle.Format = "#,##0";
                chartDoanhThu.ChartAreas.Add(area);

                Series sNhap = new Series("Nhập");
                sNhap.ChartType = SeriesChartType.Column;
                sNhap.Color = Color.FromArgb(25, 118, 210);
                Series sXuat = new Series("Xuất");
                sXuat.ChartType = SeriesChartType.Column;
                sXuat.Color = Color.FromArgb(255, 152, 0);

                DataTable dt = _tkBUS.GetThongKeNhapXuatTheoThang(GetNamBaoCao());
                foreach (DataRow r in dt.Rows)
                {
                    int thang = Convert.ToInt32(r["Thang"]);
                    decimal nhap = Convert.ToDecimal(r["TongNhap"]);
                    decimal xuat = Convert.ToDecimal(r["TongXuat"]);
                    sNhap.Points.AddXY("T" + thang, (double)nhap);
                    sXuat.Points.AddXY("T" + thang, (double)xuat);
                }
                chartDoanhThu.Series.Add(sNhap);
                chartDoanhThu.Series.Add(sXuat);
            }
            catch (Exception ex) { MessageHelper.ShowError("Lỗi biểu đồ: " + ex.Message); }
        }

        /// <summary>
        /// Năm dùng cho báo cáo theo khoảng ngày đang chọn.
        /// </summary>
        private int GetNamBaoCao()
        {
            return dtpTuNgay.Value.Year;
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            LoadBieuDo();
            LoadBang();
        }

        /// <summary>
        /// Nạp bảng thống kê nhập/xuất theo tháng trong năm.
        /// </summary>
        private void LoadBang()
        {
            try
            {
                dgvData.Rows.Clear();
                dgvData.Columns.Clear();
                dgvData.Columns.Add("colThang", "Tháng");
                dgvData.Columns.Add("colNhap", "Tổng nhập");
                dgvData.Columns.Add("colXuat", "Tổng xuất");
                dgvData.Columns.Add("colLoiNhuan", "Chênh lệch");
                DataTable dt = _tkBUS.GetThongKeNhapXuatTheoThang(GetNamBaoCao());
                foreach (DataRow r in dt.Rows)
                {
                    int thang = Convert.ToInt32(r["Thang"]);
                    decimal nhap = Convert.ToDecimal(r["TongNhap"]);
                    decimal xuat = Convert.ToDecimal(r["TongXuat"]);
                    decimal loiNhuan = xuat - nhap;
                    dgvData.Rows.Add(thang, FormatHelper.FormatCurrency(nhap), FormatHelper.FormatCurrency(xuat), FormatHelper.FormatCurrency(loiNhuan));
                }
            }
            catch (Exception ex) { MessageHelper.ShowError(ex.Message); }
        }

        private void btnTopSP_Click(object sender, EventArgs e)
        {
            try
            {
                dgvData.Columns.Clear();
                dgvData.Rows.Clear();
                DataTable dt = _tkBUS.GetTopSanPhamTonKho(20);
                dgvData.Columns.Add("colTen", "Tên SP");
                dgvData.Columns.Add("colTon", "Tồn kho");
                dgvData.Columns.Add("colGiaTri", "Giá trị tồn");
                foreach (DataRow r in dt.Rows)
                {
                    dgvData.Rows.Add(r["TenSP"], r["SoLuongTon"], FormatHelper.FormatCurrency(Convert.ToDecimal(r["GiaTriTon"])));
                }
            }
            catch (Exception ex) { MessageHelper.ShowError(ex.Message); }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Excel Files|*.xlsx";
                sfd.FileName = "BaoCao_" + DateTime.Now.ToString("yyyyMMdd") + ".xlsx";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var wb = new XLWorkbook();
                    var ws = wb.Worksheets.Add("Báo cáo");
                    // Headers from dgv
                    for (int c = 0; c < dgvData.Columns.Count; c++)
                    {
                        ws.Cell(1, c + 1).Value = dgvData.Columns[c].HeaderText;
                        ws.Cell(1, c + 1).Style.Font.Bold = true;
                        ws.Cell(1, c + 1).Style.Fill.BackgroundColor = XLColor.FromArgb(25, 118, 210);
                        ws.Cell(1, c + 1).Style.Font.FontColor = XLColor.White;
                    }
                    for (int r = 0; r < dgvData.Rows.Count; r++)
                    {
                        for (int c = 0; c < dgvData.Columns.Count; c++)
                        {
                            ws.Cell(r + 2, c + 1).Value = dgvData.Rows[r].Cells[c].Value?.ToString() ?? "";
                        }
                    }
                    ws.Columns().AdjustToContents();
                    wb.SaveAs(sfd.FileName);
                    AppLogger.GhiNhatKy("Xuất Excel", "Báo cáo", sfd.FileName, "THANH_CONG", 0);
                    MessageHelper.ShowSuccess("Xuất Excel thành công!");
                }
            }
            catch (Exception ex) { MessageHelper.ShowError("Lỗi xuất Excel: " + ex.Message); }
        }

        // ===== Xuất báo cáo qua IReportRenderer (PDF / Crystal) =====
        private BangBaoCao TaoBangBaoCao()
        {
            var bc = new BangBaoCao
            {
                TieuDe = "BÁO CÁO NHẬP XUẤT KHO NĂM " + GetNamBaoCao(),
                PhuDe = string.Format("Kỳ báo cáo: {0:dd/MM/yyyy} - {1:dd/MM/yyyy}   |   Người lập: {2}",
                    dtpTuNgay.Value, dtpDenNgay.Value,
                    TaiKhoanBUS.CurrentUser == null ? "" : TaiKhoanBUS.CurrentUser.DisplayName)
            };
            foreach (DataGridViewColumn col in dgvData.Columns)
                bc.Cot.Add(new CotBaoCao(col.HeaderText, Math.Max(1, col.Width), LaCotSo(col.HeaderText)));
            foreach (DataGridViewRow row in dgvData.Rows)
            {
                var dong = new string[dgvData.Columns.Count];
                for (int i = 0; i < dong.Length; i++)
                    dong[i] = row.Cells[i].Value == null ? "" : row.Cells[i].Value.ToString();
                bc.Dong.Add(dong);
            }
            return bc;
        }

        private static bool LaCotSo(string tieuDe)
        {
            return tieuDe.Contains("nhập") || tieuDe.Contains("xuất") || tieuDe.Contains("lệch")
                || tieuDe.Contains("kho") || tieuDe.Contains("Giá trị");
        }

        private string ChonTepLuu(string dinhDang, string moRong, string tienTo)
        {
            using (var sfd = new SaveFileDialog { Filter = dinhDang + "|*" + moRong })
            {
                sfd.FileName = tienTo + "_" + DateTime.Now.ToString("yyyyMMdd") + moRong;
                return sfd.ShowDialog() == DialogResult.OK ? sfd.FileName : null;
            }
        }

        private void XuatBang(IReportRenderer boXuat, string tep)
        {
            try
            {
                AppLogger.Do("Xuất " + boXuat.DinhDang, "Báo cáo", tep, () => boXuat.Xuat(TaoBangBaoCao(), tep));
                MessageHelper.ShowSuccess("Xuất " + boXuat.DinhDang + " thành công!");
            }
            catch (Exception ex) { MessageHelper.ShowError("Lỗi xuất " + boXuat.DinhDang + ": " + ex.Message); }
        }

        private void btnXuatPDF_Click(object sender, EventArgs e)
        {
            string tep = ChonTepLuu("PDF", ".pdf", "BaoCao");
            if (tep != null) XuatBang(new PdfReportRenderer(), tep);
        }

        private void btnCrystal_Click(object sender, EventArgs e)
        {
            if (!CrystalReportBridge.SanSang() || !CrystalReportBridge.CoMau())
            {
                MessageHelper.ShowWarning("Cần SAP Crystal Reports runtime và mẫu Reports/Crystal/template.rpt. Xem hướng dẫn trong docs/CrystalReports.md.");
                return;
            }
            if (dgvData.Columns.Count != 4 || dgvData.Columns[0].Name != "colThang")
            {
                MessageHelper.ShowWarning("Bấm Xem để nạp báo cáo nhập xuất theo tháng trước khi xuất Crystal.");
                return;
            }
            string tep = ChonTepLuu("PDF", ".pdf", "Crystal");
            if (tep == null) return;
            string loi = CrystalReportBridge.Xuat(TaoBangBaoCao(), tep);
            if (loi == null)
            {
                AppLogger.GhiNhatKy("Xuất Crystal", "Báo cáo", tep, "THANH_CONG", 0);
                MessageHelper.ShowSuccess("Đã xuất báo cáo bằng Crystal Reports!");
            }
            else
                MessageHelper.ShowError(loi);
        }
    }
}
