namespace QLBH.DTO
{
    public class DTOHoaDon
    {
        public string MaHD { get; set; } = string.Empty;
        public string MaKH { get; set; } = string.Empty;
        public string TenKH { get; set; } = string.Empty;
        public string MaNV { get; set; } = string.Empty;
        public string TenNV { get; set; } = string.Empty;
        public DateTime? NgayLap { get; set; } = DateTime.Today;

        // Tổng quan dùng ngày mặc định cho hóa đơn cũ chưa ghi ngày lập.
        public DateTime NgayHD
        {
            get => NgayLap ?? DateTime.Today;
            set => NgayLap = value;
        }
        public int ThanhTien { get; set; }
        public string TenCuaHang { get; set; } = "Toybox";
        public string DiaChiCuaHang { get; set; } = string.Empty;
        public string DienThoaiCuaHang { get; set; } = string.Empty;
        public List<DTOChiTietHoaDon> ChiTiet { get; set; } = new();
    }
}
