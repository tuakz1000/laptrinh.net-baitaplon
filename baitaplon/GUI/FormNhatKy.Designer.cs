namespace baitaplon.GUI
{
    partial class FormNhatKy
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle h = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTu = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDen = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnLoc = new System.Windows.Forms.Button();
            this.btnXuatExcel = new System.Windows.Forms.Button();
            this.lblTongQuan = new System.Windows.Forms.Label();
            this.cmbNguoiDung = new System.Windows.Forms.ComboBox();
            this.chkLichSuDangNhap = new System.Windows.Forms.CheckBox();
            this.btnDocLogFile = new System.Windows.Forms.Button();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.dgvNhatKy = new System.Windows.Forms.DataGridView();
            this.pnlPerf = new System.Windows.Forms.Panel();
            this.lblPerf = new System.Windows.Forms.Label();
            this.dgvHieuSuat = new System.Windows.Forms.DataGridView();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhatKy)).BeginInit();
            this.pnlPerf.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHieuSuat)).BeginInit();
            this.SuspendLayout();
            //
            // pnlTop
            //
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.lblTongQuan);
            this.pnlTop.Controls.Add(this.cmbNguoiDung);
            this.pnlTop.Controls.Add(this.chkLichSuDangNhap);
            this.pnlTop.Controls.Add(this.btnDocLogFile);
            this.pnlTop.Controls.Add(this.btnXuatExcel);
            this.pnlTop.Controls.Add(this.btnLoc);
            this.pnlTop.Controls.Add(this.txtTimKiem);
            this.pnlTop.Controls.Add(this.dtpDenNgay);
            this.pnlTop.Controls.Add(this.lblDen);
            this.pnlTop.Controls.Add(this.dtpTuNgay);
            this.pnlTop.Controls.Add(this.lblTu);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Size = new System.Drawing.Size(1000, 118);
            // lblTitle
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(15, 8);
            this.lblTitle.Size = new System.Drawing.Size(400, 28);
            this.lblTitle.Text = "📜 Nhật ký người dùng & Hiệu năng nghiệp vụ";
            // lblTu
            this.lblTu.AutoSize = true;
            this.lblTu.Location = new System.Drawing.Point(15, 42);
            this.lblTu.Text = "Từ";
            // dtpTuNgay
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTuNgay.Location = new System.Drawing.Point(40, 39);
            this.dtpTuNgay.Size = new System.Drawing.Size(110, 22);
            // lblDen
            this.lblDen.AutoSize = true;
            this.lblDen.Location = new System.Drawing.Point(160, 42);
            this.lblDen.Text = "đến";
            // dtpDenNgay
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDenNgay.Location = new System.Drawing.Point(190, 39);
            this.dtpDenNgay.Size = new System.Drawing.Size(110, 22);
            // txtTimKiem
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTimKiem.Location = new System.Drawing.Point(320, 39);
            this.txtTimKiem.Size = new System.Drawing.Size(220, 23);
            // btnLoc
            this.btnLoc.BackColor = System.Drawing.Color.FromArgb(25, 118, 210);
            this.btnLoc.FlatAppearance.BorderSize = 0;
            this.btnLoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLoc.ForeColor = System.Drawing.Color.White;
            this.btnLoc.Location = new System.Drawing.Point(550, 36);
            this.btnLoc.Size = new System.Drawing.Size(80, 30);
            this.btnLoc.Text = "🔍 Lọc";
            this.btnLoc.Click += new System.EventHandler(this.btnLoc_Click);
            // btnXuatExcel
            this.btnXuatExcel.BackColor = System.Drawing.Color.FromArgb(76, 175, 80);
            this.btnXuatExcel.FlatAppearance.BorderSize = 0;
            this.btnXuatExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatExcel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnXuatExcel.ForeColor = System.Drawing.Color.White;
            this.btnXuatExcel.Location = new System.Drawing.Point(640, 36);
            this.btnXuatExcel.Size = new System.Drawing.Size(120, 30);
            this.btnXuatExcel.Text = "📥 Xuất Excel";
            this.btnXuatExcel.Click += new System.EventHandler(this.btnXuatExcel_Click);
            // cmbNguoiDung
            this.cmbNguoiDung.Name = "cmbNguoiDung";
            this.cmbNguoiDung.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNguoiDung.DisplayMember = "TenDangNhap";
            this.cmbNguoiDung.AccessibleName = "Lọc theo tài khoản";
            this.cmbNguoiDung.Location = new System.Drawing.Point(15, 68);
            this.cmbNguoiDung.Size = new System.Drawing.Size(210, 23);
            // chkLichSuDangNhap
            this.chkLichSuDangNhap.Name = "chkLichSuDangNhap";
            this.chkLichSuDangNhap.AutoSize = true;
            this.chkLichSuDangNhap.Location = new System.Drawing.Point(240, 69);
            this.chkLichSuDangNhap.Text = "Chỉ xem lịch sử đăng nhập";
            // btnDocLogFile
            this.btnDocLogFile.Name = "btnDocLogFile";
            this.btnDocLogFile.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnDocLogFile.FlatAppearance.BorderSize = 0;
            this.btnDocLogFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDocLogFile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDocLogFile.ForeColor = System.Drawing.Color.White;
            this.btnDocLogFile.Location = new System.Drawing.Point(430, 64);
            this.btnDocLogFile.Size = new System.Drawing.Size(160, 30);
            this.btnDocLogFile.Text = "📄 Đọc log file";
            this.btnDocLogFile.Click += new System.EventHandler(this.btnDocLogFile_Click);
            // lblTongQuan
            this.lblTongQuan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTongQuan.ForeColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.lblTongQuan.Location = new System.Drawing.Point(15, 96);
            this.lblTongQuan.Size = new System.Drawing.Size(960, 18);
            this.lblTongQuan.Text = "Tổng thao tác: 0";
            //
            // splitContainer1
            //
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(15, 105);
            this.splitContainer1.Size = new System.Drawing.Size(970, 530);
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitContainer1.SplitterDistance = 340;
            this.splitContainer1.Panel1.Controls.Add(this.dgvNhatKy);
            this.splitContainer1.Panel2.Controls.Add(this.dgvHieuSuat);
            this.splitContainer1.Panel2.Controls.Add(this.pnlPerf);
            //
            // dgvNhatKy
            this.dgvNhatKy.Name = "dgvNhatKy";
            //
            this.dgvNhatKy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNhatKy.AllowUserToAddRows = false;
            this.dgvNhatKy.AllowUserToDeleteRows = false;
            this.dgvNhatKy.ReadOnly = true;
            this.dgvNhatKy.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNhatKy.MultiSelect = false;
            this.dgvNhatKy.RowHeadersVisible = false;
            this.dgvNhatKy.BackgroundColor = System.Drawing.Color.White;
            this.dgvNhatKy.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvNhatKy.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNhatKy.ColumnHeadersHeight = 38;
            this.dgvNhatKy.RowTemplate.Height = 32;
            this.dgvNhatKy.EnableHeadersVisualStyles = false;
            h.BackColor = System.Drawing.Color.FromArgb(25, 118, 210);
            h.ForeColor = System.Drawing.Color.White;
            h.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvNhatKy.ColumnHeadersDefaultCellStyle = h;
            this.dgvNhatKy.Columns.Add("colThoiGian", "Thời gian");
            this.dgvNhatKy.Columns.Add("colNguoiDung", "Người dùng");
            this.dgvNhatKy.Columns.Add("colHanhDong", "Hành động");
            this.dgvNhatKy.Columns.Add("colDoiTuong", "Đối tượng");
            this.dgvNhatKy.Columns.Add("colChiTiet", "Chi tiết");
            this.dgvNhatKy.Columns.Add("colKetQua", "Kết quả");
            this.dgvNhatKy.Columns.Add("colThoiGianXuLy", "Thời gian xử lý");
            //
            // pnlPerf
            //
            this.pnlPerf.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPerf.Size = new System.Drawing.Size(970, 32);
            this.pnlPerf.BackColor = System.Drawing.Color.White;
            this.pnlPerf.Controls.Add(this.lblPerf);
            // lblPerf
            this.lblPerf.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPerf.Location = new System.Drawing.Point(10, 6);
            this.lblPerf.Size = new System.Drawing.Size(400, 20);
            this.lblPerf.Text = "⚡ Thống kê hiệu năng theo thao tác";
            //
            // dgvHieuSuat
            this.dgvHieuSuat.Name = "dgvHieuSuat";
            //
            this.dgvHieuSuat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHieuSuat.AllowUserToAddRows = false;
            this.dgvHieuSuat.AllowUserToDeleteRows = false;
            this.dgvHieuSuat.ReadOnly = true;
            this.dgvHieuSuat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHieuSuat.MultiSelect = false;
            this.dgvHieuSuat.RowHeadersVisible = false;
            this.dgvHieuSuat.BackgroundColor = System.Drawing.Color.White;
            this.dgvHieuSuat.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvHieuSuat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHieuSuat.ColumnHeadersHeight = 34;
            this.dgvHieuSuat.RowTemplate.Height = 30;
            this.dgvHieuSuat.EnableHeadersVisualStyles = false;
            this.dgvHieuSuat.ColumnHeadersDefaultCellStyle = h;
            this.dgvHieuSuat.Columns.Add("colHanhDong", "Hành động");
            this.dgvHieuSuat.Columns.Add("colSoLan", "Số lần");
            this.dgvHieuSuat.Columns.Add("colTrungBinh", "Trung bình");
            this.dgvHieuSuat.Columns.Add("colNhanhNhat", "Nhanh nhất");
            this.dgvHieuSuat.Columns.Add("colChamNhat", "Chậm nhất");
            this.dgvHieuSuat.Columns.Add("colSoLoi", "Số lỗi");
            //
            // FormNhatKy
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormNhatKy";
            this.Padding = new System.Windows.Forms.Padding(15);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Nhật ký & Hiệu năng - Quản lý Kho hàng";
            this.Load += new System.EventHandler(this.FormNhatKy_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhatKy)).EndInit();
            this.pnlPerf.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHieuSuat)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTu;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDen;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnLoc;
        private System.Windows.Forms.Button btnXuatExcel;
        private System.Windows.Forms.Label lblTongQuan;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.DataGridView dgvNhatKy;
        private System.Windows.Forms.Panel pnlPerf;
        private System.Windows.Forms.Label lblPerf;
        private System.Windows.Forms.DataGridView dgvHieuSuat;
        private System.Windows.Forms.ComboBox cmbNguoiDung;
        private System.Windows.Forms.CheckBox chkLichSuDangNhap;
        private System.Windows.Forms.Button btnDocLogFile;
    }
}
