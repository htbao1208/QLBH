using Microsoft.Data.SqlClient;
using QLBH.BLL;
using QLBH.DTO;

namespace QLBH.GUI
{
    public partial class frmThietLap : Form
    {
        private readonly BLLThietLap bllThietLap;
        private DTOThietLap? thietLapDaLuu;
        private byte[]? logoMoi;
        private string? tenTepLogoMoi;

        internal event Action<byte[]>? LogoDaLuu;

        public frmThietLap() : this(new BLLThietLap())
        {
        }

        internal frmThietLap(BLLThietLap bllThietLap)
        {
            this.bllThietLap = bllThietLap;
            InitializeComponent();
        }

        private void frmThietLap_Load(object? sender, EventArgs e)
        {
            try
            {
                thietLapDaLuu = bllThietLap.LayThietLap();
                HienThiThietLap(thietLapDaLuu);
                btnLuu.Enabled = true;
                btnChonLogo.Enabled = true;
            }
            catch (SqlException ex)
            {
                BaoLoiSql(ex, "tải");
            }
        }

        private void HienThiThietLap(DTOThietLap thietLap)
        {
            txtTenCuaHang.Text = thietLap.TenCuaHang;
            txtDiaChi.Text = thietLap.DiaChi;
            txtDienThoai.Text = thietLap.DienThoai;
            nudCanhBaoTon.Value = thietLap.CanhBaoTon;
            lblTenTepLogo.Text = thietLap.CoLogo
                ? thietLap.TenTepLogo ?? "Logo đã lưu"
                : "Logo mặc định";
        }

        private void btnChonLogo_Click(object? sender, EventArgs e)
        {
            using var hopThoai = new OpenFileDialog
            {
                Title = "Chọn ảnh logo",
                Filter = "Ảnh PNG hoặc JPG (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg",
                CheckFileExists = true
            };

            if (hopThoai.ShowDialog(this) == DialogResult.OK)
                ChonLogo(hopThoai.FileName);
        }

        private void ChonLogo(string duongDanAnh)
        {
            try
            {
                byte[] anh = LogoCuaHang.DocTepLogo(duongDanAnh);
                tenTepLogoMoi = Path.GetFileName(duongDanAnh);
                logoMoi = anh;
                lblTenTepLogo.Text = tenTepLogoMoi;
            }
            catch (InvalidDataException ex)
            {
                BaoLoi(ex.Message);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                BaoLoi("Không thể đọc tệp ảnh. Vui lòng chọn lại.");
            }
        }

        private void btnLuu_Click(object? sender, EventArgs e)
        {
            LuuThietLap(hienThongBao: true);
        }

        private bool LuuThietLap(bool hienThongBao)
        {
            if (thietLapDaLuu == null)
                return false;

            var thietLap = new DTOThietLap
            {
                TenCuaHang = txtTenCuaHang.Text,
                DiaChi = txtDiaChi.Text,
                DienThoai = txtDienThoai.Text,
                CanhBaoTon = (int)nudCanhBaoTon.Value,
                CoLogo = logoMoi != null || thietLapDaLuu.CoLogo,
                TenTepLogo = tenTepLogoMoi ?? thietLapDaLuu.TenTepLogo
            };

            try
            {
                byte[]? logoDaLuu = logoMoi;
                bllThietLap.LuuThietLap(thietLap, logoDaLuu);
                thietLapDaLuu = thietLap;
                logoMoi = null;
                tenTepLogoMoi = null;
                HienThiThietLap(thietLap);
                if (logoDaLuu != null)
                    LogoDaLuu?.Invoke(logoDaLuu);

                if (hienThongBao)
                    MessageBox.Show(this, "Đã lưu thiết lập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (ArgumentException ex)
            {
                BaoLoi(ex.Message);
                if (string.IsNullOrWhiteSpace(txtTenCuaHang.Text))
                    txtTenCuaHang.Focus();
            }
            catch (SqlException ex)
            {
                BaoLoiSql(ex, "lưu");
            }
            return false;
        }

        private bool CoThayDoi =>
            thietLapDaLuu != null && (logoMoi != null
                || txtTenCuaHang.Text != thietLapDaLuu.TenCuaHang
                || txtDiaChi.Text != thietLapDaLuu.DiaChi
                || txtDienThoai.Text != thietLapDaLuu.DienThoai
                || nudCanhBaoTon.Value != thietLapDaLuu.CanhBaoTon);

        internal bool XacNhanRoiKhoi()
        {
            if (!CoThayDoi)
                return true;

            DialogResult ketQua = MessageBox.Show(this,
                "Bạn có thay đổi chưa lưu. Bạn có muốn lưu trước khi rời Thiết lập không?",
                "Xác nhận", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button3);

            return ketQua switch
            {
                DialogResult.Yes => LuuThietLap(hienThongBao: false),
                DialogResult.No => true,
                _ => false
            };
        }

        private void BaoLoiSql(SqlException ex, string thaoTac)
        {
            BaoLoi(ex.Number is 207 or 208
                ? "Cơ sở dữ liệu chưa có cấu trúc Thiết lập mới. Hãy chạy Database/QLBH.sql trên máy chủ dùng chung."
                : $"Không thể {thaoTac} thiết lập. Vui lòng kiểm tra SQL Server và thử lại.");
        }

        private void BaoLoi(string thongBao)
        {
            MessageBox.Show(this, thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
