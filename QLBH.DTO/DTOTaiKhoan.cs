using System;
namespace QLBH.DTO
{
    public class DTOTaiKhoan
    {
        public string TenDangNhap { get; set; } = "";
        public string MaNV { get; set; } = "";
        public byte[] MatKhauHash { get; set; } = Array.Empty<byte>();
        public byte[] Muoi { get; set; } = Array.Empty<byte>();
        public byte[] KhoiPhucHash { get; set; } = Array.Empty<byte>();
        public bool QuanTri { get; set; }
        public bool HoatDong { get; set; } = true;
    }
}
