using System;

namespace ViVu.Api.Models
{
    public class RegisterRequest
    {
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string HoTen { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
    }

    public class LoginRequest
    {
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
    }

    public class LoginResponse
    {
        public string Token { get; set; }
        public string TenDangNhap { get; set; }
        public string HoTen { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public string VaiTro { get; set; }
    }

    public class XeViewDto
    {
        public string MaXe { get; set; }
        public string TenXe { get; set; }
        public string BienSo { get; set; }
        public string MaLoai { get; set; }
        public string TenLoai { get; set; }
        public int SoCho { get; set; }
        public decimal GiaThueNgay { get; set; }
        public string TrangThai { get; set; }
        public string HinhAnh { get; set; }
        public string MoTa { get; set; }
    }

    public class DatXeRequest
    {
        public string MaXe { get; set; }
        public DateTime NgayNhan { get; set; }
        public DateTime NgayTra { get; set; }
        public string DiaDiemDon { get; set; }
        public string DiaDiemDen { get; set; }
        public string GioDon { get; set; }
        public int? SoKhach { get; set; }
        public string SoDienThoaiLienHe { get; set; }
        public string GhiChu { get; set; }
    }

    public class CapNhatTrangThaiDonRequest
    {
        public string TrangThaiDon { get; set; }
    }

    public class DonThueViewDto
    {
        public int MaDon { get; set; }
        public string TenDangNhap { get; set; }
        public string TenKhachHang { get; set; }
        public string SoDienThoai { get; set; }
        public string MaXe { get; set; }
        public string TenXe { get; set; }
        public string BienSo { get; set; }
        public DateTime NgayNhan { get; set; }
        public DateTime NgayTra { get; set; }
        public decimal TongTien { get; set; }
        public string DiaDiemDon { get; set; }
        public string DiaDiemDen { get; set; }
        public TimeSpan? GioDon { get; set; }
        public int? SoKhach { get; set; }
        public string SoDienThoaiLienHe { get; set; }
        public string GhiChu { get; set; }
        public string TrangThaiDon { get; set; }
        public DateTime NgayTao { get; set; }
    }
}
