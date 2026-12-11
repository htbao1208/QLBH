# Project Quản Lý Bán Hàng (QLBH)

Ứng dụng WinForms (C#) quản lý bán hàng, xây dựng theo mô hình nhiều lớp.

## 1. Cấu trúc solution

```
QuanLyBanHang/
├── GUI/        # Giao diện WinForms (các Form)
├── BLL/        # Business Logic Layer - xử lý nghiệp vụ, kiểm tra dữ liệu
├── DAL/        # Data Access Layer - truy cập SQL Server
├── DTO/        # Data Transfer Object - các lớp dữ liệu
├── Database/
│   └── QLBH.sql   # Script tạo CSDL + dữ liệu mẫu
├── .gitignore
└── README.md
```

Luồng gọi: **GUI → BLL → DAL → SQL Server** (DTO dùng chung cho các lớp).

Tham chiếu giữa project: GUI → BLL, DTO | BLL → DAL, DTO | DAL → DTO.

## 2. Hướng dẫn chạy

1. Cài **Visual Studio** (workload *.NET desktop development*) và **SQL Server**.
2. Mở SQL Server Management Studio, chạy file `Database/QLBH.sql` để tạo CSDL `QLBH`.
3. Mở file `.slnx` bằng Visual Studio.
4. Mặc định ứng dụng dùng SQL Server tại `.\SQLEXPRESS`. Nếu các máy dùng chung một máy chủ, đặt biến môi trường `QLBH_SQL_SERVER` thành tên máy chủ SQL và mở lại ứng dụng.
5. Build solution (`Ctrl + Shift + B`) rồi chạy (`F5`).


### Logo dùng chung

Chạy lại `Database/QLBH.sql` trên cơ sở dữ liệu dùng chung để thêm cột logo nếu còn thiếu. Trong **Thiết lập**, chọn ảnh PNG hoặc JPG rồi bấm **Lưu** để ghi ảnh và tên tệp vào cơ sở dữ liệu dùng chung. Nếu chưa lưu logo riêng, ứng dụng hiển thị logo Toybox có sẵn.

Tất cả máy cần kết nối vào cùng một cơ sở dữ liệu `QLBH` và có quyền truy cập bằng tài khoản Windows. Ví dụ đặt máy chủ trong PowerShell rồi đóng và mở lại Visual Studio hoặc ứng dụng.

```powershell
[Environment]::SetEnvironmentVariable('QLBH_SQL_SERVER', 'MAYCHU\SQLEXPRESS', 'User')
```

## 3. Quy ước nhóm

### Đặt tên Form (bắt buộc, để dễ gom bài)
`frmDangNhap`, `frmMain`, `frmLoaiSanPham`, `frmSanPham`, `frmKhachHang`, `frmHoaDon`

### Đặt tên DTO / BLL / DAL
Ví dụ: `DTOLoaiSanPham`, `BLLLoaiSanPham`, `DALLoaiSanPham`.

### Tên cột dùng thống nhất
- Sản phẩm: `MaSP, TenSP, DVTinh, DonGia, MaLoai`
- Loại sản phẩm: `MaLoai, TenLoai`

### Cơ sở dữ liệu
- **Giữ đúng cấu trúc file SQL mẫu**, không tự sửa bảng/cột.
- Sửa cấu trúc có thể làm các bảng khác lỗi hoặc không truy vấn được.
