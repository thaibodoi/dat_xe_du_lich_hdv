using System;
using System.Configuration;
using System.Data.Linq;
using System.Data.Linq.Mapping;

namespace ViVu.Api.Models
{
    /// <summary>
    /// LINQ to SQL DataContext kết nối tới CSDL QLThueXeDuLich.
    /// </summary>
    [Database(Name = "QLThueXeDuLich")]
    public class ThueXeDataContext : DataContext
    {
        private static readonly MappingSource SharedMapping = new AttributeMappingSource();

        public ThueXeDataContext()
            : base(ConfigurationManager.ConnectionStrings["QLThueXeDuLichConnectionString"].ConnectionString, SharedMapping)
        {
        }

        public Table<LoaiXe> LoaiXes { get { return GetTable<LoaiXe>(); } }
        public Table<XeDuLich> XeDuLiches { get { return GetTable<XeDuLich>(); } }
        public Table<TaiKhoan> TaiKhoans { get { return GetTable<TaiKhoan>(); } }
        public Table<DonThueXe> DonThueXes { get { return GetTable<DonThueXe>(); } }
    }

    [Table(Name = "dbo.LoaiXe")]
    public class LoaiXe
    {
        [Column(IsPrimaryKey = true, CanBeNull = false)]
        public string MaLoai { get; set; }

        [Column(CanBeNull = false)]
        public string TenLoai { get; set; }

        [Column(CanBeNull = false)]
        public int SoCho { get; set; }
    }

    [Table(Name = "dbo.XeDuLich")]
    public class XeDuLich
    {
        [Column(IsPrimaryKey = true, CanBeNull = false)]
        public string MaXe { get; set; }

        [Column(CanBeNull = false)]
        public string TenXe { get; set; }

        [Column(CanBeNull = false)]
        public string BienSo { get; set; }

        [Column(CanBeNull = false)]
        public string MaLoai { get; set; }

        [Column(CanBeNull = false)]
        public decimal GiaThueNgay { get; set; }

        [Column(CanBeNull = false)]
        public string TrangThai { get; set; }

        [Column(CanBeNull = true)]
        public string HinhAnh { get; set; }

        [Column(CanBeNull = true)]
        public string MoTa { get; set; }
    }

    [Table(Name = "dbo.TaiKhoan")]
    public class TaiKhoan
    {
        [Column(IsPrimaryKey = true, CanBeNull = false)]
        public string TenDangNhap { get; set; }

        [Column(CanBeNull = false)]
        public string MatKhau { get; set; }

        [Column(CanBeNull = false)]
        public string HoTen { get; set; }

        [Column(CanBeNull = false)]
        public string SoDienThoai { get; set; }

        [Column(CanBeNull = true)]
        public string Email { get; set; }

        [Column(CanBeNull = false)]
        public string VaiTro { get; set; }
    }

    [Table(Name = "dbo.DonThueXe")]
    public class DonThueXe
    {
        [Column(IsPrimaryKey = true, IsDbGenerated = true, AutoSync = AutoSync.OnInsert)]
        public int MaDon { get; set; }

        [Column(CanBeNull = false)]
        public string TenDangNhap { get; set; }

        [Column(CanBeNull = false)]
        public string MaXe { get; set; }

        [Column(CanBeNull = false)]
        public DateTime NgayNhan { get; set; }

        [Column(CanBeNull = false)]
        public DateTime NgayTra { get; set; }

        [Column(CanBeNull = false)]
        public decimal TongTien { get; set; }

        [Column(CanBeNull = false)]
        public string DiaDiemDon { get; set; }

        [Column(CanBeNull = true)]
        public string DiaDiemDen { get; set; }

        [Column(CanBeNull = true, DbType = "Time(0)")]
        public TimeSpan? GioDon { get; set; }

        [Column(CanBeNull = true)]
        public int? SoKhach { get; set; }

        [Column(CanBeNull = true)]
        public string SoDienThoaiLienHe { get; set; }

        [Column(CanBeNull = true)]
        public string GhiChu { get; set; }

        [Column(CanBeNull = false)]
        public string TrangThaiDon { get; set; }

        [Column(IsDbGenerated = true, AutoSync = AutoSync.OnInsert)]
        public DateTime NgayTao { get; set; }
    }
}
