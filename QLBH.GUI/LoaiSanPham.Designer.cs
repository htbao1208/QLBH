namespace QLBH.GUI
{
    partial class frmLoaiSanPham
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
            label1 = new Label();
            groupBox1 = new GroupBox();
            lblThongTin = new Label();
            btnSearch = new Button();
            txtTimKiem = new TextBox();
            lbTimKiem = new Label();
            btnLoad = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnInsert = new Button();
            btnReset = new Button();
            txtTenLoai = new TextBox();
            lbTenLoai = new Label();
            txtMaLoai = new TextBox();
            lbMaLoai = new Label();
            dgvLoaiSanPham = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoaiSanPham).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(31, 41, 55);
            label1.Location = new Point(245, 20);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(382, 32);
            label1.TabIndex = 0;
            label1.Text = "QUẢN LÝ LOẠI SẢN PHẨM";
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(lblThongTin);
            groupBox1.Controls.Add(btnSearch);
            groupBox1.Controls.Add(txtTimKiem);
            groupBox1.Controls.Add(lbTimKiem);
            groupBox1.Controls.Add(btnLoad);
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(btnUpdate);
            groupBox1.Controls.Add(btnInsert);
            groupBox1.Controls.Add(btnReset);
            groupBox1.Controls.Add(txtTenLoai);
            groupBox1.Controls.Add(lbTenLoai);
            groupBox1.Controls.Add(txtMaLoai);
            groupBox1.Controls.Add(lbMaLoai);
            groupBox1.Location = new Point(10, 71);
            groupBox1.Margin = new Padding(2, 3, 2, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(2, 3, 2, 3);
            groupBox1.Size = new Size(774, 176);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Group Loại sản phẩm";
            // 
            // lblThongTin
            // 
            lblThongTin.AutoSize = true;
            lblThongTin.ForeColor = Color.DimGray;
            lblThongTin.Location = new Point(12, 181);
            lblThongTin.Margin = new Padding(2, 0, 2, 0);
            lblThongTin.Name = "lblThongTin";
            lblThongTin.Size = new Size(0, 20);
            lblThongTin.TabIndex = 12;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(690, 131);
            btnSearch.Margin = new Padding(2, 3, 2, 3);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(79, 32);
            btnSearch.TabIndex = 11;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(79, 131);
            txtTimKiem.Margin = new Padding(2, 3, 2, 3);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(606, 27);
            txtTimKiem.TabIndex = 10;
            // 
            // lbTimKiem
            // 
            lbTimKiem.AutoSize = true;
            lbTimKiem.Location = new Point(12, 131);
            lbTimKiem.Margin = new Padding(2, 0, 2, 0);
            lbTimKiem.Name = "lbTimKiem";
            lbTimKiem.Size = new Size(70, 20);
            lbTimKiem.TabIndex = 9;
            lbTimKiem.Text = "Tìm kiếm";
            // 
            // btnLoad
            // 
            btnLoad.BackColor = Color.FromArgb(31, 41, 55);
            btnLoad.ForeColor = SystemColors.ButtonHighlight;
            btnLoad.Location = new Point(466, 72);
            btnLoad.Margin = new Padding(2, 3, 2, 3);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(110, 41);
            btnLoad.TabIndex = 8;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(31, 41, 55);
            btnDelete.ForeColor = SystemColors.ButtonHighlight;
            btnDelete.Location = new Point(366, 72);
            btnDelete.Margin = new Padding(2, 3, 2, 3);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(95, 41);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(31, 41, 55);
            btnUpdate.ForeColor = SystemColors.ButtonHighlight;
            btnUpdate.Location = new Point(265, 72);
            btnUpdate.Margin = new Padding(2, 3, 2, 3);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(96, 41);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click_1;
            // 
            // btnInsert
            // 
            btnInsert.BackColor = Color.FromArgb(31, 41, 55);
            btnInsert.ForeColor = SystemColors.ButtonHighlight;
            btnInsert.Location = new Point(177, 72);
            btnInsert.Margin = new Padding(2, 3, 2, 3);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(83, 41);
            btnInsert.TabIndex = 5;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = false;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.FromArgb(31, 41, 55);
            btnReset.ForeColor = SystemColors.ButtonHighlight;
            btnReset.Location = new Point(80, 72);
            btnReset.Margin = new Padding(2, 3, 2, 3);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(92, 41);
            btnReset.TabIndex = 4;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = false;
            // 
            // txtTenLoai
            // 
            txtTenLoai.Location = new Point(330, 27);
            txtTenLoai.Margin = new Padding(2, 3, 2, 3);
            txtTenLoai.MaxLength = 50;
            txtTenLoai.Name = "txtTenLoai";
            txtTenLoai.Size = new Size(441, 27);
            txtTenLoai.TabIndex = 3;
            // 
            // lbTenLoai
            // 
            lbTenLoai.AutoSize = true;
            lbTenLoai.Location = new Point(264, 33);
            lbTenLoai.Margin = new Padding(2, 0, 2, 0);
            lbTenLoai.Name = "lbTenLoai";
            lbTenLoai.Size = new Size(64, 20);
            lbTenLoai.TabIndex = 2;
            lbTenLoai.Text = "Tên Loại";
            // 
            // txtMaLoai
            // 
            txtMaLoai.Location = new Point(80, 27);
            txtMaLoai.Margin = new Padding(2, 3, 2, 3);
            txtMaLoai.MaxLength = 10;
            txtMaLoai.Name = "txtMaLoai";
            txtMaLoai.Size = new Size(161, 27);
            txtMaLoai.TabIndex = 1;
            // 
            // lbMaLoai
            // 
            lbMaLoai.AutoSize = true;
            lbMaLoai.Location = new Point(12, 33);
            lbMaLoai.Margin = new Padding(2, 0, 2, 0);
            lbMaLoai.Name = "lbMaLoai";
            lbMaLoai.Size = new Size(62, 20);
            lbMaLoai.TabIndex = 0;
            lbMaLoai.Text = "Mã Loại";
            // 
            // dgvLoaiSanPham
            // 
            dgvLoaiSanPham.AllowUserToAddRows = false;
            dgvLoaiSanPham.AllowUserToDeleteRows = false;
            dgvLoaiSanPham.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvLoaiSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLoaiSanPham.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLoaiSanPham.Location = new Point(10, 253);
            dgvLoaiSanPham.Margin = new Padding(2, 3, 2, 3);
            dgvLoaiSanPham.MultiSelect = false;
            dgvLoaiSanPham.Name = "dgvLoaiSanPham";
            dgvLoaiSanPham.ReadOnly = true;
            dgvLoaiSanPham.RowHeadersWidth = 51;
            dgvLoaiSanPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLoaiSanPham.Size = new Size(774, 397);
            dgvLoaiSanPham.TabIndex = 2;
            // 
            // frmLoaiSanPham
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(794, 662);
            Controls.Add(dgvLoaiSanPham);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Margin = new Padding(2, 3, 2, 3);
            Name = "frmLoaiSanPham";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Loại Sản Phẩm";
            Load += frmLoaiSanPham_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoaiSanPham).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private Label lblThongTin;
        private Button btnSearch;
        private TextBox txtTimKiem;
        private Label lbTimKiem;
        private Button btnLoad;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnInsert;
        private Button btnReset;
        private TextBox txtTenLoai;
        private Label lbTenLoai;
        private TextBox txtMaLoai;
        private Label lbMaLoai;
        private DataGridView dgvLoaiSanPham;
    }
}
