namespace QLBH.GUI
{
    partial class frmLichSuNhapXuat
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTieuDe = new Label();
            dgvLichSu = new DataGridView();
            btnDong = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvLichSu).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("SF Pro Text Medium", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.Location = new Point(12, 19);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(383, 27);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "LỊCH SỬ NHẬP XUẤT SẢN PHẨM";
            // 
            // dgvLichSu
            // 
            dgvLichSu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLichSu.Location = new Point(12, 62);
            dgvLichSu.Name = "dgvLichSu";
            dgvLichSu.RowHeadersWidth = 51;
            dgvLichSu.Size = new Size(1168, 298);
            dgvLichSu.TabIndex = 1;
            // 
            // btnDong
            // 
            btnDong.Location = new Point(1035, 376);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(145, 44);
            btnDong.TabIndex = 2;
            btnDong.Text = "Đóng";
            btnDong.UseVisualStyleBackColor = true;
            btnDong.Click += btnDong_Click;
            // 
            // frmLichSuNhapXuat
            // 
            AutoScaleDimensions = new SizeF(10F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1192, 429);
            Controls.Add(btnDong);
            Controls.Add(dgvLichSu);
            Controls.Add(lblTieuDe);
            Name = "frmLichSuNhapXuat";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmLichSuNhapXuat";
            ((System.ComponentModel.ISupportInitialize)dgvLichSu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private DataGridView dgvLichSu;
        private Button btnDong;
    }
}