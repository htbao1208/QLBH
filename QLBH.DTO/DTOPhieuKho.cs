namespace QLBH.DTO
{
    public class DTOPhieuKho
    {
        public int Id { get; set; }
        public string Loai { get; set; } = "N";
        public DateTime Ngay { get; set; } = DateTime.Today;
        public string? MaHD { get; set; }
        public string MaNV { get; set; } = string.Empty;
        public string GhiChu { get; set; } = string.Empty;
        public List<DTOChiTietPhieuKho> ChiTiet { get; set; } = new();

        public int TongTien
        {
            get
            {
                decimal tong = 0;
                foreach (var dong in ChiTiet) tong += dong.ThanhTien;
                return (int)tong;
            }
        }

        // Chưa có cột mã phiếu riêng trong PhieuKho (nhóm chưa chốt cách sinh mã nghiệp vụ),
        // nên tạm hiển thị theo Id để người dùng phân biệt được các phiếu trong danh sách.
        public string MaPhieuHienThi
        {
            get
            {
                if (Id <= 0) return "(Sẽ có mã sau khi lưu)";
                string tenLoai = Loai == "N" ? "Nhập kho" : "Xuất kho";
                return "#" + Id + " - " + tenLoai + " - " + Ngay.ToString("dd/MM/yyyy");
            }
        }
    }
}
