using QLSV01API.Infrastructure;
using QLSV01API.Models;
using System;
using System.Linq;
using System.Net;
using System.Web.Http;

namespace QLSV01API.Controllers
{
    [RoutePrefix("api/thongke")]
    public class ThongKeController : ApiBaseController
    {
        [HttpGet]
        [Route("tongquan")]
        [RequireAuth(Role = "Admin")]
        public IHttpActionResult TongQuan()
        {
            try
            {
                using (var db = new ThueXeDataContext())
                {
                    int tongXe = db.XeDuLiches.Count();
                    int xeSanSang = db.XeDuLiches.Count(x => x.TrangThai == "SanSang");
                    int xeDangThue = db.XeDuLiches.Count(x => x.TrangThai == "DangThue");
                    int tongDon = db.DonThueXes.Count();
                    int donChoDuyet = db.DonThueXes.Count(d => d.TrangThaiDon == "ChoDuyet");
                    int donDaDuyet = db.DonThueXes.Count(d => d.TrangThaiDon == "DaDuyet");
                    int donHoanThanh = db.DonThueXes.Count(d => d.TrangThaiDon == "HoanThanh");

                    decimal doanhThu = db.DonThueXes
                        .Where(d => d.TrangThaiDon == "HoanThanh" || d.TrangThaiDon == "DangThue")
                        .Select(d => (decimal?)d.TongTien)
                        .Sum() ?? 0;

                    var theoLoai = (from l in db.LoaiXes
                                    join x in db.XeDuLiches on l.MaLoai equals x.MaLoai into gx
                                    select new
                                    {
                                        l.MaLoai,
                                        l.TenLoai,
                                        l.SoCho,
                                        SoLuongXe = gx.Count()
                                    }).OrderBy(k => k.SoCho).ToList();

                    return JsonOk(new
                    {
                        TongXe = tongXe,
                        XeSanSang = xeSanSang,
                        XeDangThue = xeDangThue,
                        TongDon = tongDon,
                        DonChoDuyet = donChoDuyet,
                        DonDaDuyet = donDaDuyet,
                        DonHoanThanh = donHoanThanh,
                        DoanhThu = doanhThu,
                        ThongKeTheoLoai = theoLoai
                    }, "Lấy thống kê tổng quan thành công!");
                }
            }
            catch (Exception ex)
            {
                return JsonError(HttpStatusCode.InternalServerError, "Lỗi lấy thống kê!", ex.Message);
            }
        }
    }
}
