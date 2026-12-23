using System;
using QLBH.DAL;
using QLBH.DTO;
using System.Data;
using System.Security.Cryptography;

namespace QLBH.BLL
{
    public class BLLTaiKhoan
    {
        private DALTaiKhoan dalTaiKhoan = new DALTaiKhoan();
        private DALNhanVien dalNhanVien = new DALNhanVien();

        private static readonly byte[] MuoiMacDinh = RandomNumberGenerator.GetBytes(16);

        public (string TenDangNhap, bool QuanTri)? DangNhap(string tenDangNhap, string matKhau)
        {
            tenDangNhap = tenDangNhap.Trim();
            if (tenDangNhap.Length == 0 || tenDangNhap.Length > 40 || string.IsNullOrEmpty(matKhau))
                return null;

            var thongTin = dalTaiKhoan.LayThongTinDangNhap(tenDangNhap);
            byte[] maBam = BamBiMat(matKhau, thongTin?.Muoi ?? MuoiMacDinh);
            if (thongTin is { } taiKhoan && CryptographicOperations.FixedTimeEquals(maBam, taiKhoan.MatKhauHash))
                return (taiKhoan.TenDangNhap, taiKhoan.QuanTri);

            return null;
        }

        public DataTable loadTaiKhoan()
        {
            return dalTaiKhoan.loadTaiKhoan();
        }

        public DataTable loadNhanVien()
        {
            return dalNhanVien.loadNhanVien();
        }

        private void KiemTraDuLieu(DTOTaiKhoan tk)
        {
            tk.TenDangNhap = tk.TenDangNhap.Trim();
            if (tk.TenDangNhap == "" || tk.TenDangNhap.Length > 40)
                throw new ArgumentException("Tên đăng nhập không được trống và tối đa 40 ký tự.");
            foreach (char c in tk.TenDangNhap)
                if (!(c >= 'A' && c <= 'Z') && !(c >= 'a' && c <= 'z') && !(c >= '0' && c <= '9') && c != '.' && c != '_' && c != '-')
                    throw new ArgumentException("Tên đăng nhập chỉ gồm chữ không dấu, số, dấu chấm, gạch ngang hoặc gạch dưới.");
            if (tk.MaNV == "" || !dalNhanVien.KiemTraTonTai(tk.MaNV))
                throw new ArgumentException("Vui lòng chọn nhân viên hợp lệ.");
        }

        private static byte[] BamBiMat(string biMat, byte[] muoi)
        {
            return Rfc2898DeriveBytes.Pbkdf2(biMat, muoi, 600000, HashAlgorithmName.SHA256, 32);
        }

        private void TaoMatKhau(DTOTaiKhoan tk, string matKhau, string maKhoiPhuc)
        {
            if (string.IsNullOrWhiteSpace(matKhau) || matKhau.Length < 8)
                throw new ArgumentException("Mật khẩu phải có ít nhất 8 ký tự.");
            if (string.IsNullOrWhiteSpace(maKhoiPhuc) || maKhoiPhuc.Length < 8)
                throw new ArgumentException("Mã khôi phục phải có ít nhất 8 ký tự.");
            if (matKhau == maKhoiPhuc)
                throw new ArgumentException("Mã khôi phục phải khác mật khẩu.");
            tk.Muoi = RandomNumberGenerator.GetBytes(16);
            tk.MatKhauHash = BamBiMat(matKhau, tk.Muoi);
            tk.KhoiPhucHash = BamBiMat("khoi-phuc:" + maKhoiPhuc, tk.Muoi);
        }

        public bool InsertTaiKhoan(DTOTaiKhoan tk, string matKhau, string maKhoiPhuc)
        {
            KiemTraDuLieu(tk);
            if (dalTaiKhoan.KiemTraTenDangNhap(tk.TenDangNhap))
                throw new InvalidOperationException("Tên đăng nhập đã tồn tại.");
            if (dalTaiKhoan.NhanVienDaCoTaiKhoan(tk.MaNV))
                throw new InvalidOperationException("Nhân viên này đã có tài khoản.");
            TaoMatKhau(tk, matKhau, maKhoiPhuc);
            return dalTaiKhoan.InsertTaiKhoan(tk);
        }

        public bool UpdateTaiKhoan(DTOTaiKhoan tk, string matKhau, string maKhoiPhuc)
        {
            KiemTraDuLieu(tk);
            if (matKhau != "" || maKhoiPhuc != "")
                TaoMatKhau(tk, matKhau, maKhoiPhuc);
            return dalTaiKhoan.UpdateTaiKhoan(tk);
        }

        public bool UpdateTrangThai(string tenDangNhap, bool hoatDongCu)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap))
                throw new ArgumentException("Vui lòng chọn tài khoản.");
            return dalTaiKhoan.UpdateTrangThai(tenDangNhap, hoatDongCu);
        }
    }
}
