using QLBH.BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QLBH.GUI
{
    public partial class frmLichSuNhapXuat : Form
    {
        private readonly string maSP;
        private readonly string tenSP;
        private readonly BLLLichSuNhapXuat bll = new BLLLichSuNhapXuat();
        public frmLichSuNhapXuat(string maSP, string tenSP)
        {
            InitializeComponent();
            this.maSP = maSP;
            this.tenSP = tenSP;
            
            lblTieuDe.Text = $"Lịch sử nhập xuất của sản phẩm: {maSP} - {tenSP}";
            dgvLichSu.AutoGenerateColumns = true;
            dgvLichSu.ReadOnly = true;
            dgvLichSu.AllowUserToAddRows = false;
            dgvLichSu.MultiSelect = false;
            dgvLichSu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLichSu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            LoadLichSu();
        }
        private void LoadLichSu()
        {
            try
            {
                DataTable data = bll.LoadTheoMaSP(maSP);
                dgvLichSu.DataSource = data;

                DatTenCot("PhieuId", "Mã phiếu");
                DatTenCot("MaSP", "Mã sản phẩm");
                DatTenCot("LoaiGiaoDich", "Loại giao dịch");
                DatTenCot("Ngay", "Ngày");
                DatTenCot("SoLuong", "Số lượng");
                DatTenCot("DonGia", "Đơn giá");
                DatTenCot("MaHD", "Mã hóa đơn");
                DatTenCot("MaNV", "Mã nhân viên");
                DatTenCot("GhiChu", "Ghi chú");

                if (dgvLichSu.Columns["Ngay"] != null)
                {
                    dgvLichSu.Columns["Ngay"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
                if (dgvLichSu.Columns["DonGia"] != null)
                {
                    dgvLichSu.Columns["DonGia"].DefaultCellStyle.Format = "N0";
                }
                if (data.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để hiển thị.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void DatTenCot(string tenCot, string tieuDe)
        {
            if (dgvLichSu.Columns[tenCot] != null)
            {
                dgvLichSu.Columns[tenCot].HeaderText = tieuDe;
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
