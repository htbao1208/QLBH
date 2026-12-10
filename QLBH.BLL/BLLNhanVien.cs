using System;
using QLBH.DAL;
using QLBH.DTO;
using System.Data;

namespace QLBH.BLL
{
    public class BLLNhanVien
    {
        private DALNhanVien dalNhanVien = new DALNhanVien();

        public DataTable loadNhanVien()
        {
            return dalNhanVien.loadNhanVien();
        }

        public DataTable SearchNhanVien(string tuKhoa)
        {
            return dalNhanVien.SearchNhanVien(tuKhoa.Trim());
        }

        private void KiemTraDuLieu(DTONhanVien nv)
        {
            nv.MaNV = nv.MaNV.Trim();
            nv.TenNV = nv.TenNV.Trim();
            nv.DiaChi = nv.DiaChi.Trim();
            nv.DienThoai = nv.DienThoai.Trim();
            if (nv.MaNV == "" || nv.MaNV.Length > 10)
                throw new ArgumentException("Mã nhân viên không được trống và tối đa 10 ký tự.");
            foreach (char c in nv.MaNV)
                if (!(c >= 'A' && c <= 'Z') && !(c >= 'a' && c <= 'z') && !(c >= '0' && c <= '9') && c != '-' && c != '_')
                    throw new ArgumentException("Mã nhân viên chỉ gồm chữ không dấu, số, dấu gạch ngang hoặc gạch dưới.");
            if (nv.TenNV == "" || nv.TenNV.Length > 50)
                throw new ArgumentException("Tên nhân viên không được trống và tối đa 50 ký tự.");
            if (nv.DiaChi.Length > 50)
                throw new ArgumentException("Địa chỉ tối đa 50 ký tự.");
            if (nv.DienThoai.Length > 15)
                throw new ArgumentException("Điện thoại tối đa 15 ký tự.");
            foreach (char c in nv.DienThoai)
                if (c < '0' || c > '9')
                    throw new ArgumentException("Số điện thoại chỉ được nhập chữ số.");
        }

        public bool InsertNhanVien(DTONhanVien nv)
        {
            KiemTraDuLieu(nv);
            if (dalNhanVien.KiemTraTonTai(nv.MaNV))
                throw new InvalidOperationException("Mã nhân viên đã tồn tại.");
            return dalNhanVien.InsertNhanVien(nv);
        }

        public bool UpdateNhanVien(DTONhanVien nv)
        {
            KiemTraDuLieu(nv);
            if (!dalNhanVien.KiemTraTonTai(nv.MaNV))
                throw new InvalidOperationException("Không tìm thấy nhân viên cần sửa.");
            return dalNhanVien.UpdateNhanVien(nv);
        }

        public bool DeleteNhanVien(string maNV)
        {
            if (string.IsNullOrWhiteSpace(maNV))
                throw new ArgumentException("Vui lòng chọn nhân viên cần xóa.");
            return dalNhanVien.DeleteNhanVien(maNV);
        }
    }
}
