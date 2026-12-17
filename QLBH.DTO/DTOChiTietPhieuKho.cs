namespace QLBH.DTO
{
    public class DTOChiTietPhieuKho
    {
        public string MaSP { get; set; } = string.Empty;
        public string TenSP { get; set; } = string.Empty;
        public string DVTinh { get; set; } = string.Empty;
        public int SoLuong { get; set; }
        public int DonGia { get; set; }
        public decimal ThanhTien => (decimal)SoLuong * DonGia;
    }
}
