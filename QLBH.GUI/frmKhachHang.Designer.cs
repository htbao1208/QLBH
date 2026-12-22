namespace QLBH.GUI
{
    partial class frmKhachHang
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTieuDe;
        private GroupBox grpThongTin;
        private Label lblMaKH;
        private Label lblTenKH;
        private Label lblDiaChi;
        private Label lblDienThoai;
        private Label lblPhai;
        private TextBox txtMaKH;
        private TextBox txtTenKH;
        private TextBox txtDiaChi;
        private TextBox txtDienThoai;
        private RadioButton rdoNam;
        private RadioButton rdoNu;
        private Button btnInsert;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnReset;
        private Button btnLoad;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Button btnSearch;
        private DataGridView dgvKhachHang;
        private Label lblThongTin;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            lblTieuDe = new Label();
            grpThongTin = new GroupBox();
            lblMaKH = new Label();
            lblTenKH = new Label();
            lblDiaChi = new Label();
            lblDienThoai = new Label();
            lblPhai = new Label();
            txtMaKH = new TextBox();
            txtTenKH = new TextBox();
            btnLoad = new Button();
            txtDiaChi = new TextBox();
            txtDienThoai = new TextBox();
            rdoNam = new RadioButton();
            rdoNu = new RadioButton();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnReset = new Button();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            btnSearch = new Button();
            dgvKhachHang = new DataGridView();
            lblThongTin = new Label();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTieuDe.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = Color.FromArgb(31, 41, 55);
            lblTieuDe.Location = new Point(118, 9);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(560, 56);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ KHÁCH HÀNG";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpThongTin
            // 
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpThongTin.Controls.Add(lblMaKH);
            grpThongTin.Controls.Add(lblTenKH);
            grpThongTin.Controls.Add(lblDiaChi);
            grpThongTin.Controls.Add(lblDienThoai);
            grpThongTin.Controls.Add(lblPhai);
            grpThongTin.Controls.Add(txtMaKH);
            grpThongTin.Controls.Add(txtTenKH);
            grpThongTin.Controls.Add(btnLoad);
            grpThongTin.Controls.Add(txtDiaChi);
            grpThongTin.Controls.Add(txtDienThoai);
            grpThongTin.Controls.Add(rdoNam);
            grpThongTin.Controls.Add(rdoNu);
            grpThongTin.Controls.Add(btnInsert);
            grpThongTin.Controls.Add(btnUpdate);
            grpThongTin.Controls.Add(btnDelete);
            grpThongTin.Controls.Add(btnReset);
            grpThongTin.Location = new Point(14, 77);
            grpThongTin.Margin = new Padding(3, 4, 3, 4);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Padding = new Padding(3, 4, 3, 4);
            grpThongTin.Size = new Size(770, 187);
            grpThongTin.TabIndex = 1;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin khách hàng";
            // 
            // lblMaKH
            // 
            lblMaKH.AutoSize = true;
            lblMaKH.Location = new Point(7, 38);
            lblMaKH.Name = "lblMaKH";
            lblMaKH.Size = new Size(54, 20);
            lblMaKH.TabIndex = 0;
            lblMaKH.Text = "Mã KH";
            // 
            // lblTenKH
            // 
            lblTenKH.AutoSize = true;
            lblTenKH.Location = new Point(298, 38);
            lblTenKH.Name = "lblTenKH";
            lblTenKH.Size = new Size(56, 20);
            lblTenKH.TabIndex = 1;
            lblTenKH.Text = "Tên KH";
            lblTenKH.Click += lblTenKH_Click;
            // 
            // lblDiaChi
            // 
            lblDiaChi.AutoSize = true;
            lblDiaChi.Location = new Point(6, 85);
            lblDiaChi.Name = "lblDiaChi";
            lblDiaChi.Size = new Size(55, 20);
            lblDiaChi.TabIndex = 2;
            lblDiaChi.Text = "Địa chỉ";
            // 
            // lblDienThoai
            // 
            lblDienThoai.AutoSize = true;
            lblDienThoai.Location = new Point(349, 85);
            lblDienThoai.Name = "lblDienThoai";
            lblDienThoai.Size = new Size(78, 20);
            lblDienThoai.TabIndex = 3;
            lblDienThoai.Text = "Điện thoại";
            // 
            // lblPhai
            // 
            lblPhai.AutoSize = true;
            lblPhai.Location = new Point(607, 85);
            lblPhai.Name = "lblPhai";
            lblPhai.Size = new Size(37, 20);
            lblPhai.TabIndex = 4;
            lblPhai.Text = "Phái";
            // 
            // txtMaKH
            // 
            txtMaKH.Location = new Point(61, 35);
            txtMaKH.Margin = new Padding(3, 4, 3, 4);
            txtMaKH.MaxLength = 10;
            txtMaKH.Name = "txtMaKH";
            txtMaKH.Size = new Size(213, 27);
            txtMaKH.TabIndex = 5;
            // 
            // txtTenKH
            // 
            txtTenKH.Location = new Point(362, 35);
            txtTenKH.Margin = new Padding(3, 4, 3, 4);
            txtTenKH.MaxLength = 50;
            txtTenKH.Name = "txtTenKH";
            txtTenKH.Size = new Size(402, 27);
            txtTenKH.TabIndex = 6;
            // 
            // btnLoad
            // 
            btnLoad.BackColor = Color.FromArgb(31, 41, 55);
            btnLoad.ForeColor = Color.GhostWhite;
            btnLoad.ImageAlign = ContentAlignment.MiddleRight;
            btnLoad.Location = new Point(690, 132);
            btnLoad.Margin = new Padding(3, 4, 3, 4);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(73, 45);
            btnLoad.TabIndex = 15;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(61, 79);
            txtDiaChi.Margin = new Padding(3, 4, 3, 4);
            txtDiaChi.MaxLength = 50;
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(268, 27);
            txtDiaChi.TabIndex = 7;
            // 
            // txtDienThoai
            // 
            txtDienThoai.Location = new Point(423, 79);
            txtDienThoai.Margin = new Padding(3, 4, 3, 4);
            txtDienThoai.MaxLength = 15;
            txtDienThoai.Name = "txtDienThoai";
            txtDienThoai.Size = new Size(168, 27);
            txtDienThoai.TabIndex = 8;
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Location = new Point(648, 83);
            rdoNam.Margin = new Padding(3, 4, 3, 4);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(62, 24);
            rdoNam.TabIndex = 9;
            rdoNam.Text = "Nam";
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(715, 83);
            rdoNu.Margin = new Padding(3, 4, 3, 4);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(50, 24);
            rdoNu.TabIndex = 10;
            rdoNu.Text = "Nữ";
            // 
            // btnInsert
            // 
            btnInsert.BackColor = Color.FromArgb(31, 41, 55);
            btnInsert.ForeColor = SystemColors.ButtonHighlight;
            btnInsert.Location = new Point(321, 132);
            btnInsert.Margin = new Padding(3, 4, 3, 4);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(92, 45);
            btnInsert.TabIndex = 11;
            btnInsert.Text = "Thêm";
            btnInsert.UseVisualStyleBackColor = false;
            btnInsert.Click += btnInsert_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(31, 41, 55);
            btnUpdate.ForeColor = SystemColors.ButtonHighlight;
            btnUpdate.Location = new Point(414, 132);
            btnUpdate.Margin = new Padding(3, 4, 3, 4);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(95, 45);
            btnUpdate.TabIndex = 12;
            btnUpdate.Text = "Sửa";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(31, 41, 55);
            btnDelete.ForeColor = SystemColors.ButtonHighlight;
            btnDelete.Location = new Point(510, 132);
            btnDelete.Margin = new Padding(3, 4, 3, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(83, 45);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.FromArgb(31, 41, 55);
            btnReset.ForeColor = SystemColors.ButtonHighlight;
            btnReset.Location = new Point(593, 132);
            btnReset.Margin = new Padding(3, 4, 3, 4);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(96, 45);
            btnReset.TabIndex = 14;
            btnReset.Text = "Làm mới";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Location = new Point(14, 273);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(110, 20);
            lblTimKiem.TabIndex = 2;
            lblTimKiem.Text = "Tìm mã/tên KH";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTimKiem.Location = new Point(118, 269);
            txtTimKiem.Margin = new Padding(3, 4, 3, 4);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(531, 27);
            txtTimKiem.TabIndex = 3;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.Location = new Point(654, 268);
            btnSearch.Margin = new Padding(3, 4, 3, 4);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(129, 29);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Tìm";
            btnSearch.Click += btnSearch_Click;
            // 
            // dgvKhachHang
            // 
            dgvKhachHang.AllowUserToAddRows = false;
            dgvKhachHang.AllowUserToDeleteRows = false;
            dgvKhachHang.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvKhachHang.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvKhachHang.ColumnHeadersHeight = 29;
            dgvKhachHang.Location = new Point(14, 306);
            dgvKhachHang.Margin = new Padding(3, 4, 3, 4);
            dgvKhachHang.MultiSelect = false;
            dgvKhachHang.Name = "dgvKhachHang";
            dgvKhachHang.ReadOnly = true;
            dgvKhachHang.RowHeadersWidth = 51;
            dgvKhachHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhachHang.Size = new Size(770, 349);
            dgvKhachHang.TabIndex = 5;
            dgvKhachHang.CellClick += dgvKhachHang_CellClick;
            // 
            // lblThongTin
            // 
            lblThongTin.ForeColor = Color.Maroon;
            lblThongTin.Location = new Point(18, 789);
            lblThongTin.Name = "lblThongTin";
            lblThongTin.Size = new Size(898, 34);
            lblThongTin.TabIndex = 6;
            // 
            // frmKhachHang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(794, 669);
            Controls.Add(lblTieuDe);
            Controls.Add(grpThongTin);
            Controls.Add(lblTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(btnSearch);
            Controls.Add(dgvKhachHang);
            Controls.Add(lblThongTin);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmKhachHang";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý khách hàng";
            Load += frmKhachHang_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
