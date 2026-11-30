using System;
using System.IO;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using baitaplon.BUS;
using baitaplon.Helpers;

namespace baitaplon.GUI
{
    /// <summary>
    /// Xem nội dung file log sử dụng ứng dụng (bin\logs\log-yyyyMMdd.txt),
    /// lọc theo người dùng và khoảng ngày.
    /// </summary>
    public static class LogFileReader
    {
        public static string Doc(DateTime tu, DateTime den, string tenDangNhap)
        {
            if (TaiKhoanBUS.CurrentUser == null || !TaiKhoanBUS.HasPermission("XEM_NHAT_KY"))
                throw new UnauthorizedAccessException("Bạn không có quyền đọc log hệ thống.");
            if (tu.Date > den.Date) throw new ArgumentException("Khoảng ngày không hợp lệ.");
            string thuMuc = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
            if (!Directory.Exists(thuMuc)) return "(Chưa có file log tại " + thuMuc + ")";

            var sb = new StringBuilder();
            foreach (string file in Directory.GetFiles(thuMuc, "log-*.txt"))
            {
                string ngay = Path.GetFileNameWithoutExtension(file).Substring(4);
                if (!DateTime.TryParseExact(ngay, "yyyyMMdd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var d) || d < tu.Date || d > den.Date) continue;
                foreach (string dong in File.ReadLines(file, Encoding.UTF8))
                {
                    string[] cot = dong.Split(new[] { '\t' }, 5);
                    if (string.IsNullOrEmpty(tenDangNhap) || (cot.Length == 5 &&
                        string.Equals(cot[2], tenDangNhap, StringComparison.OrdinalIgnoreCase)))
                        sb.AppendLine(dong);
                }
            }
            return sb.Length == 0 ? "(Không có dòng log nào khớp bộ lọc)" : sb.ToString();
        }
    }

    /// <summary>Hộp thoại đọc log (dựng bằng code, không cần file Designer).</summary>
    public class FormXemLog : Form
    {
        private readonly RichTextBox _txt;

        public FormXemLog(string tenNguoiDung, DateTime tu, DateTime den)
        {
            Text = "Log sử dụng ứng dụng - " + (string.IsNullOrEmpty(tenNguoiDung) ? "tất cả người dùng" : tenNguoiDung);
            ClientSize = new System.Drawing.Size(940, 560);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            Font = new System.Drawing.Font("Segoe UI", 9F);
            Padding = new Padding(12);

            _txt = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                WordWrap = false,
                Font = new System.Drawing.Font("Consolas", 9F),
                BackColor = System.Drawing.Color.White,
                BorderStyle = BorderStyle.None
            };
            var pnl = new Panel { Dock = DockStyle.Bottom, Height = 46 };
            var btnLuu = new Button
            {
                Text = "💾 Lưu thành file .txt",
                Location = new System.Drawing.Point(0, 8),
                Size = new System.Drawing.Size(180, 30),
                FlatStyle = FlatStyle.Flat,
                ForeColor = System.Drawing.Color.White
            };
            btnLuu.FlatAppearance.BorderSize = 0;
            UIHelper.StyleSuccessButton(btnLuu);
            btnLuu.Click += (s, e) =>
            {
                using (var sfd = new SaveFileDialog { Filter = "Text|*.txt" })
                {
                    sfd.FileName = "log-" + DateTime.Now.ToString("yyyyMMdd-HHmm") + ".txt";
                    if (sfd.ShowDialog(this) == DialogResult.OK)
                        File.WriteAllText(sfd.FileName, _txt.Text, Encoding.UTF8);
                }
            };
            pnl.Controls.Add(btnLuu);

            var lblGoiY = new Label
            {
                Dock = DockStyle.Top,
                Height = 40,
                Text = "Định dạng mỗi dòng: Thời gian | Mức | Người dùng | Hành động | Chi tiết | Thời gian xử lý\nKhoảng: "
                    + tu.ToString("dd/MM/yyyy") + " - " + den.ToString("dd/MM/yyyy"),
                ForeColor = System.Drawing.Color.FromArgb(108, 117, 125)
            };

            Controls.Add(_txt);
            Controls.Add(lblGoiY);
            Controls.Add(pnl);

            _txt.Text = LogFileReader.Doc(tu, den, tenNguoiDung);
        }
    }
}
