using System;
using System.Collections.Generic;

namespace ViVu.Admin.Models
{
    public class ApiResponseDto<T>
    {
        public int Code { get; set; }
        public string Message { get; set; }
        public string Detail { get; set; }
        public T Data { get; set; }
    }

    public class LoginResultDto
    {
        public string Token { get; set; }
        public string TenDangNhap { get; set; }
        public string HoTen { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public string VaiTro { get; set; }
    }

    public class LoaiXeDto
    {
        public string MaLoai { get; set; }
        public string TenLoai { get; set; }
        public int SoCho { get; set; }
    }

    public class XeDto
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

    public class DonThueDto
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

    public class ThongKeLoaiDto
    {
        public string MaLoai { get; set; }
        public string TenLoai { get; set; }
        public int SoCho { get; set; }
        public int SoLuongXe { get; set; }
    }

    public class ThongKeDto
    {
        public int TongXe { get; set; }
        public int XeSanSang { get; set; }
        public int XeDangThue { get; set; }
        public int TongDon { get; set; }
        public int DonChoDuyet { get; set; }
        public int DonDaDuyet { get; set; }
        public int DonHoanThanh { get; set; }
        public decimal DoanhThu { get; set; }
        public List<ThongKeLoaiDto> ThongKeTheoLoai { get; set; }
    }

    public class UploadResultDto
    {
        public string ImageUrl { get; set; }
    }
}
