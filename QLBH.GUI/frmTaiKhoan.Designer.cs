using System.Drawing;
using System.Windows.Forms;

namespace QLBH.GUI
{
    partial class frmTaiKhoan
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            tblMain = new TableLayoutPanel();
            btnNhanVien = new Button();
            lblTieuDe = new Label();
            grpThongTin = new GroupBox();
            tblNhom = new TableLayoutPanel();
            tblThongTin = new TableLayoutPanel();
            lblTenDangNhap = new Label();
            txtTenDangNhap = new TextBox();
            lblNhanVien = new Label();
            cboNhanVien = new ComboBox();
            lblMatKhau = new Label();
            txtMatKhau = new TextBox();
            lblKhoiPhuc = new Label();
            txtKhoiPhuc = new TextBox();
            chkQuanTri = new CheckBox();
            lblTrangThaiTen = new Label();
            cboTrangThai = new ComboBox();
            lblGhiChu = new Label();
            pnlNut = new TableLayoutPanel();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnTrangThai = new Button();
            btnReset = new Button();
            btnLoad = new Button();
            dgvTaiKhoan = new DataGridView();
            tblMain.SuspendLayout();
            grpThongTin.SuspendLayout();
            tblNhom.SuspendLayout();
            tblThongTin.SuspendLayout();
            pnlNut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTaiKhoan).BeginInit();
            SuspendLayout();
            // 
            // tblMain
            // 
            tblMain.ColumnCount = 1;
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblMain.Controls.Add(btnNhanVien, 0, 3);
            tblMain.Controls.Add(lblTieuDe, 0, 0);
            tblMain.Controls.Add(grpThongTin, 0, 1);
            tblMain.Controls.Add(dgvTaiKhoan, 0, 2);
            tblMain.Dock = DockStyle.Fill;
            tblMain.Location = new Point(0, 0);
            tblMain.Name = "tblMain";
            tblMain.Padding = new Padding(16, 8, 16, 12);
            tblMain.RowCount = 4;
            tblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 276F));
            tblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tblMain.Size = new Size(820, 570);
            tblMain.TabIndex = 0;
            // 
            // btnNhanVien
            // 
            btnNhanVien.Anchor = AnchorStyles.Right;
            btnNhanVien.BackColor = Color.FromArgb(31, 41, 55);
            btnNhanVien.Font = new Font("Segoe UI", 9F);
            btnNhanVien.ForeColor = SystemColors.ButtonHighlight;
            btnNhanVien.Location = new Point(722, 525);
            btnNhanVien.Margin = new Padding(3, 6, 0, 0);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Size = new Size(82, 29);
            btnNhanVien.TabIndex = 0;
            btnNhanVien.Text = "Quay lại";
            btnNhanVien.UseVisualStyleBackColor = false;
            btnNhanVien.Click += btnNhanVien_Click;
            // 
            // lblTieuDe
            // 
            lblTieuDe.Dock = DockStyle.Fill;
            lblTieuDe.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(31, 41, 55);
            lblTieuDe.Location = new Point(16, 8);
            lblTieuDe.Margin = new Padding(0, 0, 0, 5);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(788, 51);
            lblTieuDe.TabIndex = 1;
            lblTieuDe.Text = "QUẢN LÝ TÀI KHOẢN";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(tblNhom);
            grpThongTin.Dock = DockStyle.Fill;
            grpThongTin.Location = new Point(16, 64);
            grpThongTin.Margin = new Padding(0, 0, 0, 6);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Padding = new Padding(10, 8, 10, 8);
            grpThongTin.Size = new Size(788, 270);
            grpThongTin.TabIndex = 2;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin tài khoản";
            // 
            // tblNhom
            // 
            tblNhom.ColumnCount = 1;
            tblNhom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblNhom.Controls.Add(tblThongTin, 0, 0);
            tblNhom.Controls.Add(lblGhiChu, 0, 1);
            tblNhom.Controls.Add(pnlNut, 0, 2);
            tblNhom.Dock = DockStyle.Fill;
            tblNhom.Location = new Point(10, 28);
            tblNhom.Name = "tblNhom";
            tblNhom.RowCount = 3;
            tblNhom.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
            tblNhom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblNhom.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tblNhom.Size = new Size(768, 234);
            tblNhom.TabIndex = 0;
            // 
            // tblThongTin
            // 
            tblThongTin.ColumnCount = 4;
            tblThongTin.ColumnStyles.Add(new ColumnStyle());
            tblThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblThongTin.ColumnStyles.Add(new ColumnStyle());
            tblThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblThongTin.Controls.Add(lblTenDangNhap, 0, 0);
            tblThongTin.Controls.Add(txtTenDangNhap, 1, 0);
            tblThongTin.Controls.Add(lblNhanVien, 2, 0);
            tblThongTin.Controls.Add(cboNhanVien, 3, 0);
            tblThongTin.Controls.Add(lblMatKhau, 0, 1);
            tblThongTin.Controls.Add(txtMatKhau, 1, 1);
            tblThongTin.Controls.Add(lblKhoiPhuc, 2, 1);
            tblThongTin.Controls.Add(txtKhoiPhuc, 3, 1);
            tblThongTin.Controls.Add(chkQuanTri, 0, 2);
            tblThongTin.Controls.Add(lblTrangThaiTen, 2, 2);
            tblThongTin.Controls.Add(cboTrangThai, 3, 2);
            tblThongTin.Dock = DockStyle.Fill;
            tblThongTin.Location = new Point(0, 0);
            tblThongTin.Margin = new Padding(0);
            tblThongTin.Name = "tblThongTin";
            tblThongTin.RowCount = 3;
            tblThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tblThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tblThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34F));
            tblThongTin.Size = new Size(768, 110);
            tblThongTin.TabIndex = 0;
            // 
            // lblTenDangNhap
            // 
            lblTenDangNhap.Anchor = AnchorStyles.Left;
            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.Location = new Point(3, 8);
            lblTenDangNhap.Margin = new Padding(3, 0, 12, 0);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Size = new Size(107, 20);
            lblTenDangNhap.TabIndex = 0;
            lblTenDangNhap.Text = "Tên đăng nhập";
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTenDangNhap.Location = new Point(122, 4);
            txtTenDangNhap.Margin = new Padding(0, 2, 12, 2);
            txtTenDangNhap.MaxLength = 40;
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(254, 27);
            txtTenDangNhap.TabIndex = 1;
            // 
            // lblNhanVien
            // 
            lblNhanVien.Anchor = AnchorStyles.Left;
            lblNhanVien.AutoSize = true;
            lblNhanVien.Location = new Point(391, 8);
            lblNhanVien.Margin = new Padding(3, 0, 12, 0);
            lblNhanVien.Name = "lblNhanVien";
            lblNhanVien.Size = new Size(75, 20);
            lblNhanVien.TabIndex = 2;
            lblNhanVien.Text = "Nhân viên";
            // 
            // cboNhanVien
            // 
            cboNhanVien.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhanVien.Location = new Point(501, 4);
            cboNhanVien.Margin = new Padding(0, 2, 12, 2);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(255, 28);
            cboNhanVien.TabIndex = 3;
            // 
            // lblMatKhau
            // 
            lblMatKhau.Anchor = AnchorStyles.Left;
            lblMatKhau.AutoSize = true;
            lblMatKhau.Location = new Point(3, 44);
            lblMatKhau.Margin = new Padding(3, 0, 12, 0);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Size = new Size(70, 20);
            lblMatKhau.TabIndex = 4;
            lblMatKhau.Text = "Mật khẩu";
            // 
            // txtMatKhau
            // 
            txtMatKhau.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtMatKhau.Location = new Point(122, 40);
            txtMatKhau.Margin = new Padding(0, 2, 12, 2);
            txtMatKhau.MaxLength = 128;
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(254, 27);
            txtMatKhau.TabIndex = 5;
            txtMatKhau.UseSystemPasswordChar = true;
            // 
            // lblKhoiPhuc
            // 
            lblKhoiPhuc.Anchor = AnchorStyles.Left;
            lblKhoiPhuc.AutoSize = true;
            lblKhoiPhuc.Location = new Point(391, 44);
            lblKhoiPhuc.Margin = new Padding(3, 0, 12, 0);
            lblKhoiPhuc.Name = "lblKhoiPhuc";
            lblKhoiPhuc.Size = new Size(98, 20);
            lblKhoiPhuc.TabIndex = 6;
            lblKhoiPhuc.Text = "Mã khôi phục";
            // 
            // txtKhoiPhuc
            // 
            txtKhoiPhuc.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtKhoiPhuc.Location = new Point(501, 40);
            txtKhoiPhuc.Margin = new Padding(0, 2, 12, 2);
            txtKhoiPhuc.MaxLength = 128;
            txtKhoiPhuc.Name = "txtKhoiPhuc";
            txtKhoiPhuc.Size = new Size(255, 27);
            txtKhoiPhuc.TabIndex = 7;
            txtKhoiPhuc.UseSystemPasswordChar = true;
            // 
            // chkQuanTri
            // 
            chkQuanTri.Anchor = AnchorStyles.Left;
            chkQuanTri.AutoSize = true;
            tblThongTin.SetColumnSpan(chkQuanTri, 2);
            chkQuanTri.Location = new Point(3, 79);
            chkQuanTri.Margin = new Padding(3, 0, 0, 0);
            chkQuanTri.Name = "chkQuanTri";
            chkQuanTri.Size = new Size(128, 24);
            chkQuanTri.TabIndex = 8;
            chkQuanTri.Text = "Quyền quản trị";
            // 
            // lblTrangThaiTen
            // 
            lblTrangThaiTen.Anchor = AnchorStyles.Left;
            lblTrangThaiTen.AutoSize = true;
            lblTrangThaiTen.Location = new Point(391, 81);
            lblTrangThaiTen.Margin = new Padding(3, 0, 12, 0);
            lblTrangThaiTen.Name = "lblTrangThaiTen";
            lblTrangThaiTen.Size = new Size(75, 20);
            lblTrangThaiTen.TabIndex = 9;
            lblTrangThaiTen.Text = "Trạng thái";
            // 
            // cboTrangThai
            // 
            cboTrangThai.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Items.AddRange(new object[] { "Đang hoạt động", "Ngừng hoạt động" });
            cboTrangThai.Location = new Point(501, 77);
            cboTrangThai.Margin = new Padding(0, 2, 12, 2);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(255, 28);
            cboTrangThai.TabIndex = 10;
            // 
            // lblGhiChu
            // 
            lblGhiChu.Dock = DockStyle.Fill;
            lblGhiChu.ForeColor = Color.DimGray;
            lblGhiChu.Location = new Point(3, 110);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(762, 86);
            lblGhiChu.TabIndex = 1;
            lblGhiChu.Text = "Khi sửa: để trống mật khẩu và mã khôi phục để giữ nguyên.\r\nMuốn thay đổi trạng thái, chọn trạng thái mới rồi bấm Đổi trạng thái.";
            lblGhiChu.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlNut
            // 
            pnlNut.ColumnCount = 7;
            pnlNut.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlNut.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 84F));
            pnlNut.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 84F));
            pnlNut.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
            pnlNut.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92F));
            pnlNut.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 84F));
            pnlNut.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlNut.Controls.Add(btnInsert, 1, 0);
            pnlNut.Controls.Add(btnUpdate, 2, 0);
            pnlNut.Controls.Add(btnTrangThai, 3, 0);
            pnlNut.Controls.Add(btnReset, 4, 0);
            pnlNut.Controls.Add(btnLoad, 5, 0);
            pnlNut.Dock = DockStyle.Fill;
            pnlNut.Location = new Point(0, 196);
            pnlNut.Margin = new Padding(0);
            pnlNut.Name = "pnlNut";
            pnlNut.RowCount = 1;
            pnlNut.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlNut.Size = new Size(768, 38);
            pnlNut.TabIndex = 2;
            // 
            // btnInsert
            // 
            btnInsert.Anchor = AnchorStyles.None;
            btnInsert.BackColor = Color.FromArgb(31, 41, 55);
            btnInsert.Font = new Font("Segoe UI", 9F);
            btnInsert.ForeColor = Color.GhostWhite;
            btnInsert.Location = new Point(149, 4);
            btnInsert.Margin = new Padding(3, 2, 3, 2);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(78, 29);
            btnInsert.TabIndex = 0;
            btnInsert.Text = "Thêm";
            btnInsert.UseVisualStyleBackColor = false;
            btnInsert.Click += btnInsert_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Anchor = AnchorStyles.None;
            btnUpdate.BackColor = Color.FromArgb(31, 41, 55);
            btnUpdate.Font = new Font("Segoe UI", 9F);
            btnUpdate.ForeColor = Color.GhostWhite;
            btnUpdate.Location = new Point(233, 4);
            btnUpdate.Margin = new Padding(3, 2, 3, 2);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(78, 29);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "Sửa";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnTrangThai
            // 
            btnTrangThai.Anchor = AnchorStyles.None;
            btnTrangThai.BackColor = Color.FromArgb(31, 41, 55);
            btnTrangThai.Font = new Font("Segoe UI", 9F);
            btnTrangThai.ForeColor = Color.GhostWhite;
            btnTrangThai.Location = new Point(317, 4);
            btnTrangThai.Margin = new Padding(3, 2, 3, 2);
            btnTrangThai.Name = "btnTrangThai";
            btnTrangThai.Size = new Size(126, 29);
            btnTrangThai.TabIndex = 2;
            btnTrangThai.Text = "Đổi trạng thái";
            btnTrangThai.UseVisualStyleBackColor = false;
            btnTrangThai.Click += btnTrangThai_Click;
            // 
            // btnReset
            // 
            btnReset.Anchor = AnchorStyles.None;
            btnReset.BackColor = Color.FromArgb(31, 41, 55);
            btnReset.Font = new Font("Segoe UI", 9F);
            btnReset.ForeColor = Color.GhostWhite;
            btnReset.Location = new Point(449, 4);
            btnReset.Margin = new Padding(3, 2, 3, 2);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(86, 29);
            btnReset.TabIndex = 3;
            btnReset.Text = "Làm mới";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // btnLoad
            // 
            btnLoad.Anchor = AnchorStyles.None;
            btnLoad.BackColor = Color.FromArgb(31, 41, 55);
            btnLoad.Font = new Font("Segoe UI", 9F);
            btnLoad.ForeColor = Color.GhostWhite;
            btnLoad.Location = new Point(541, 4);
            btnLoad.Margin = new Padding(3, 2, 3, 2);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(78, 29);
            btnLoad.TabIndex = 4;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;
            // 
            // dgvTaiKhoan
            // 
            dgvTaiKhoan.AllowUserToAddRows = false;
            dgvTaiKhoan.AllowUserToDeleteRows = false;
            dgvTaiKhoan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTaiKhoan.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvTaiKhoan.BackgroundColor = SystemColors.AppWorkspace;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvTaiKhoan.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvTaiKhoan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvTaiKhoan.DefaultCellStyle = dataGridViewCellStyle2;
            dgvTaiKhoan.Dock = DockStyle.Fill;
            dgvTaiKhoan.Location = new Point(16, 340);
            dgvTaiKhoan.Margin = new Padding(0);
            dgvTaiKhoan.MultiSelect = false;
            dgvTaiKhoan.Name = "dgvTaiKhoan";
            dgvTaiKhoan.ReadOnly = true;
            dgvTaiKhoan.RowHeadersVisible = false;
            dgvTaiKhoan.RowHeadersWidth = 51;
            dgvTaiKhoan.RowTemplate.Height = 24;
            dgvTaiKhoan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTaiKhoan.Size = new Size(788, 176);
            dgvTaiKhoan.TabIndex = 3;
            dgvTaiKhoan.CellClick += dgvTaiKhoan_CellClick;
            dgvTaiKhoan.CellFormatting += dgvTaiKhoan_CellFormatting;
            dgvTaiKhoan.DataBindingComplete += dgvTaiKhoan_DataBindingComplete;
            // 
            // frmTaiKhoan
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 244, 246);
            CancelButton = btnNhanVien;
            ClientSize = new Size(820, 570);
            Controls.Add(tblMain);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.FromArgb(31, 41, 55);
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(760, 480);
            Name = "frmTaiKhoan";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý tài khoản";
            Load += frmTaiKhoan_Load;
            tblMain.ResumeLayout(false);
            grpThongTin.ResumeLayout(false);
            tblNhom.ResumeLayout(false);
            tblThongTin.ResumeLayout(false);
            tblThongTin.PerformLayout();
            pnlNut.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTaiKhoan).EndInit();
            ResumeLayout(false);
        }

        private TableLayoutPanel tblMain = null!;
        private TableLayoutPanel tblThongTin = null!;
        private TableLayoutPanel tblNhom = null!;
        private TableLayoutPanel pnlNut = null!;
        private Label lblTieuDe = null!;
        private GroupBox grpThongTin = null!;
        private Label lblTenDangNhap = null!;
        private Label lblNhanVien = null!;
        private Label lblMatKhau = null!;
        private Label lblKhoiPhuc = null!;
        private Label lblTrangThaiTen = null!;
        private ComboBox cboTrangThai = null!;
        private Label lblGhiChu = null!;
        private TextBox txtTenDangNhap = null!;
        private TextBox txtMatKhau = null!;
        private TextBox txtKhoiPhuc = null!;
        private Button btnNhanVien = null!;
        private Button btnInsert = null!;
        private Button btnUpdate = null!;
        private Button btnTrangThai = null!;
        private Button btnReset = null!;
        private Button btnLoad = null!;
        private DataGridView dgvTaiKhoan = null!;
        private ComboBox cboNhanVien = null!;
        private CheckBox chkQuanTri = null!;
    }
}
