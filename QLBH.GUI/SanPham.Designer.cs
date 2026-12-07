namespace QLBH.GUI
{
    partial class frmSanPham
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            cboMaLoaiSP = new ComboBox();
            lbMaLoai = new Label();
            lbMaSP = new Label();
            lbTenSP = new Label();
            txtMaSP = new TextBox();
            txtTenSP = new TextBox();
            lbDVT = new Label();
            txtDVTinh = new TextBox();
            lbDonGia = new Label();
            nudDonGia = new NumericUpDown();
            groupBox1 = new GroupBox();
            btnLSNhapXuat = new Button();
            btnLoad = new Button();
            btnSearch = new Button();
            txtTimKiem = new TextBox();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnInsert = new Button();
            btnReset = new Button();
            dgvSanPham = new DataGridView();
            colSoLuongTon = new DataGridViewTextBoxColumn();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)nudDonGia).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSanPham).BeginInit();
            SuspendLayout();
            // 
            // cboMaLoaiSP
            // 
            cboMaLoaiSP.FormattingEnabled = true;
            cboMaLoaiSP.Location = new Point(693, 73);
            cboMaLoaiSP.Name = "cboMaLoaiSP";
            cboMaLoaiSP.Size = new Size(269, 27);
            cboMaLoaiSP.TabIndex = 0;
            // 
            // lbMaLoai
            // 
            lbMaLoai.AutoSize = true;
            lbMaLoai.Location = new Point(619, 77);
            lbMaLoai.Name = "lbMaLoai";
            lbMaLoai.Size = new Size(68, 19);
            lbMaLoai.TabIndex = 1;
            lbMaLoai.Text = "Mã Loại";
            // 
            // lbMaSP
            // 
            lbMaSP.AutoSize = true;
            lbMaSP.Location = new Point(15, 31);
            lbMaSP.Name = "lbMaSP";
            lbMaSP.Size = new Size(57, 19);
            lbMaSP.TabIndex = 2;
            lbMaSP.Text = "Mã SP";
            // 
            // lbTenSP
            // 
            lbTenSP.AutoSize = true;
            lbTenSP.Location = new Point(368, 34);
            lbTenSP.Name = "lbTenSP";
            lbTenSP.Size = new Size(61, 19);
            lbTenSP.TabIndex = 3;
            lbTenSP.Text = "Tên SP";
            lbTenSP.Click += lbTenSP_Click;
            // 
            // txtMaSP
            // 
            txtMaSP.Location = new Point(87, 26);
            txtMaSP.Name = "txtMaSP";
            txtMaSP.Size = new Size(256, 27);
            txtMaSP.TabIndex = 4;
            txtMaSP.TextChanged += txtMaSP_TextChanged;
            // 
            // txtTenSP
            // 
            txtTenSP.Location = new Point(435, 28);
            txtTenSP.Name = "txtTenSP";
            txtTenSP.Size = new Size(527, 27);
            txtTenSP.TabIndex = 5;
            // 
            // lbDVT
            // 
            lbDVT.AutoSize = true;
            lbDVT.Location = new Point(15, 73);
            lbDVT.Name = "lbDVT";
            lbDVT.Size = new Size(42, 19);
            lbDVT.TabIndex = 6;
            lbDVT.Text = "ĐVT";
            // 
            // txtDVTinh
            // 
            txtDVTinh.Location = new Point(87, 70);
            txtDVTinh.Name = "txtDVTinh";
            txtDVTinh.Size = new Size(173, 27);
            txtDVTinh.TabIndex = 7;
            // 
            // lbDonGia
            // 
            lbDonGia.AutoSize = true;
            lbDonGia.Location = new Point(274, 77);
            lbDonGia.Name = "lbDonGia";
            lbDonGia.Size = new Size(69, 19);
            lbDonGia.TabIndex = 8;
            lbDonGia.Text = "Đơn Giá";
            // 
            // nudDonGia
            // 
            nudDonGia.Location = new Point(349, 73);
            nudDonGia.Name = "nudDonGia";
            nudDonGia.Size = new Size(244, 27);
            nudDonGia.TabIndex = 9;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnLSNhapXuat);
            groupBox1.Controls.Add(btnLoad);
            groupBox1.Controls.Add(btnSearch);
            groupBox1.Controls.Add(txtTimKiem);
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(btnUpdate);
            groupBox1.Controls.Add(btnInsert);
            groupBox1.Controls.Add(cboMaLoaiSP);
            groupBox1.Controls.Add(lbMaLoai);
            groupBox1.Controls.Add(nudDonGia);
            groupBox1.Controls.Add(btnReset);
            groupBox1.Controls.Add(lbDonGia);
            groupBox1.Controls.Add(lbMaSP);
            groupBox1.Controls.Add(txtDVTinh);
            groupBox1.Controls.Add(txtMaSP);
            groupBox1.Controls.Add(lbDVT);
            groupBox1.Controls.Add(lbTenSP);
            groupBox1.Controls.Add(txtTenSP);
            groupBox1.Location = new Point(12, 67);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(968, 206);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Group Sản phẩm";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // btnLSNhapXuat
            // 
            btnLSNhapXuat.BackColor = Color.FromArgb(31, 41, 55);
            btnLSNhapXuat.ForeColor = Color.White;
            btnLSNhapXuat.Location = new Point(714, 112);
            btnLSNhapXuat.Name = "btnLSNhapXuat";
            btnLSNhapXuat.Size = new Size(248, 35);
            btnLSNhapXuat.TabIndex = 16;
            btnLSNhapXuat.Text = "Lịch sử nhập/xuất";
            btnLSNhapXuat.UseVisualStyleBackColor = false;
            // 
            // btnLoad
            // 
            btnLoad.BackColor = Color.FromArgb(31, 41, 55);
            btnLoad.ForeColor = Color.White;
            btnLoad.Location = new Point(592, 112);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(116, 35);
            btnLoad.TabIndex = 15;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(856, 163);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(106, 27);
            btnSearch.TabIndex = 14;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(15, 163);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(835, 27);
            txtTimKiem.TabIndex = 13;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(31, 41, 55);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(463, 112);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(123, 35);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click_1;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(31, 41, 55);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(349, 112);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(108, 35);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnInsert
            // 
            btnInsert.BackColor = Color.FromArgb(31, 41, 55);
            btnInsert.ForeColor = Color.White;
            btnInsert.Location = new Point(226, 112);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(117, 35);
            btnInsert.TabIndex = 10;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = false;
            btnInsert.Click += btnInsert_Click;
            // 
            // btnReset
            // 
            btnReset.AutoSize = true;
            btnReset.BackColor = Color.FromArgb(31, 41, 55);
            btnReset.ForeColor = Color.White;
            btnReset.Location = new Point(87, 112);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(133, 35);
            btnReset.TabIndex = 6;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // dgvSanPham
            // 
            dgvSanPham.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSanPham.Columns.AddRange(new DataGridViewColumn[] { colSoLuongTon });
            dgvSanPham.Location = new Point(12, 279);
            dgvSanPham.Name = "dgvSanPham";
            dgvSanPham.RowHeadersWidth = 51;
            dgvSanPham.Size = new Size(968, 338);
            dgvSanPham.TabIndex = 11;
            dgvSanPham.CellClick += dgvSanPham_CellClick_1;
            dgvSanPham.CellContentClick += dgvSanPham_CellContentClick;
            dgvSanPham.DataBindingComplete += dgvSanPham_DataBindingComplete;
            // 
            // colSoLuongTon
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle1.NullValue = "—";
            colSoLuongTon.DefaultCellStyle = dataGridViewCellStyle1;
            colSoLuongTon.HeaderText = "Số lượng tồn";
            colSoLuongTon.MinimumWidth = 110;
            colSoLuongTon.Name = "colSoLuongTon";
            colSoLuongTon.ReadOnly = true;
            colSoLuongTon.SortMode = DataGridViewColumnSortMode.NotSortable;
            colSoLuongTon.Width = 125;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("SF Pro Text Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(31, 41, 55);
            label1.Location = new Point(351, 21);
            label1.Name = "label1";
            label1.Size = new Size(297, 33);
            label1.TabIndex = 12;
            label1.Text = "QUẢN LÝ SẢN PHẨM";
            label1.Click += label1_Click;
            // 
            // frmSanPham
            // 
            AutoScaleDimensions = new SizeF(10F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(992, 629);
            Controls.Add(label1);
            Controls.Add(dgvSanPham);
            Controls.Add(groupBox1);
            Name = "frmSanPham";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sản Phẩm";
            Load += frmSanPham_Load;
            ((System.ComponentModel.ISupportInitialize)nudDonGia).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSanPham).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        /*private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            throw new NotImplementedException();
        }*/

        #endregion

        private ComboBox cboMaLoaiSP;
        private Label lbMaLoai;
        private Label lbMaSP;
        private Label lbTenSP;
        private TextBox txtMaSP;
        private TextBox txtTenSP;
        private Label lbDVT;
        private TextBox txtDVTinh;
        private Label lbDonGia;
        private NumericUpDown nudDonGia;
        private GroupBox groupBox1;
        private Button btnReset;
        private Button btnSearch;
        private TextBox txtTimKiem;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnInsert;
        private DataGridView dgvSanPham;
        private DataGridViewTextBoxColumn colSoLuongTon;
        private Button btnLoad;
        private Label label1;
        private Button btnLSNhapXuat;
    }
}
