using QLBH.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace QLBH.BLL
{
    public class BLLLichSuNhapXuat
    {
        private readonly DALLichSuNhapXuat dal = new DALLichSuNhapXuat();
        public DataTable LoadTheoMaSP(string maSP)
        {
            if (string.IsNullOrWhiteSpace(maSP))
            {
                throw new ArgumentException("Mã sản phẩm không được để trống.", nameof(maSP));
            }
            return dal.LoadTheoMaSP(maSP);
        }
    }
}
