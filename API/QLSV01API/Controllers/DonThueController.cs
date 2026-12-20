using QLSV01API.Infrastructure;
using QLSV01API.Models;
using System;
using System.Linq;
using System.Net;
using System.Web.Http;

namespace QLSV01API.Controllers
{
    [RoutePrefix("api/donthue")]
    public class DonThueController : ApiBaseController
    {
        private static readonly string[] BlockingStatuses = { "ChoDuyet", "DaDuyet", "DangThue" };
        private static readonly string[] ValidStatuses = { "ChoDuyet", "DaDuyet", "DangThue", "HoanThanh", "DaHuy" };

        private static IQueryable<DonThueViewDto> QueryDonView(ThueXeDataContext db)
        {
            return from d in db.DonThueXes
                   join x in db.XeDuLiches on d.MaXe equals x.MaXe
                   join t in db.TaiKhoans on d.TenDangNhap equals t.TenDangNhap
                   select new DonThueViewDto
                   {
                       MaDon = d.MaDon,
                       TenDangNhap = d.TenDangNhap,
                       TenKhachHang = t.HoTen,
                       SoDienThoai = t.SoDienThoai,
                       MaXe = d.MaXe,
                       TenXe = x.TenXe,
                       BienSo = x.BienSo,
                       NgayNhan = d.NgayNhan,
                       NgayTra = d.NgayTra,
                       TongTien = d.TongTien,
                       DiaDiemDon = d.DiaDiemDon,
                       GhiChu = d.GhiChu,
                       TrangThaiDon = d.TrangThaiDon,
                       NgayTao = d.NgayTao
                   };
        }

        [HttpPost]
        [Route("")]
        [RequireAuth]
        public IHttpActionResult DatXe([FromBody] DatXeRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.MaXe) || string.IsNullOrWhiteSpace(req.DiaDiemDon))
            {
                return JsonError(HttpStatusCode.BadRequest, "Vui lòng nhập đầy đủ mã xe, ngày thuê và điểm đón!");
            }

            DateTime start = req.NgayNhan.Date;
            DateTime end = req.NgayTra.Date;
            if (end < start)
            {
                return JsonError(HttpStatusCode.BadRequest, "Ngày trả xe phải lớn hơn hoặc bằng ngày nhận xe!");
            }
            if (start < DateTime.Today)
            {
                return JsonError(HttpStatusCode.BadRequest, "Ngày nhận xe không được ở quá khứ!");
            }

            string maXe = req.MaXe.Trim();
            try
            {
                using (var db = new ThueXeDataContext())
                {
                    var xe = db.XeDuLiches.FirstOrDefault(x => x.MaXe == maXe);
                    if (xe == null)
                    {
                        return JsonError(HttpStatusCode.NotFound, "Không tìm thấy xe du lịch!", maXe);
                    }
                    if (xe.TrangThai == "BaoTri")
                    {
                        return JsonError(HttpStatusCode.BadRequest, "Xe hiện đang bảo trì, không thể đặt!", maXe);
                    }

                    // Kiểm tra trùng lịch với các đơn chưa hủy / chưa hoàn thành
                    bool biTrungLich = db.DonThueXes.Any(d =>
                        d.MaXe == maXe &&
                        BlockingStatuses.Contains(d.TrangThaiDon) &&
                        d.NgayNhan <= end && d.NgayTra >= start);

                    if (biTrungLich)
                    {
                        return JsonError(HttpStatusCode.BadRequest, "Xe đã có người đặt trong khoảng ngày này, vui lòng chọn xe hoặc ngày khác!");
                    }

                    int soNgay = (end - start).Days + 1;
                    decimal tongTien = soNgay * xe.GiaThueNgay;

                    var don = new DonThueXe
                    {
                        TenDangNhap = CurrentUser.TenDangNhap,
                        MaXe = maXe,
                        NgayNhan = start,
                        NgayTra = end,
                        TongTien = tongTien,
                        DiaDiemDon = req.DiaDiemDon.Trim(),
                        GhiChu = string.IsNullOrWhiteSpace(req.GhiChu) ? null : req.GhiChu.Trim(),
                        TrangThaiDon = "ChoDuyet",
                        NgayTao = DateTime.Now
                    };

                    db.DonThueXes.InsertOnSubmit(don);
                    db.SubmitChanges();

                    return JsonCreated(don, "Đặt thuê xe thành công! Đơn đang chờ nhà xe duyệt.");
                }
            }
            catch (Exception ex)
            {
                return JsonError(HttpStatusCode.InternalServerError, "Đặt xe thất bại!", ex.Message);
            }
        }

        [HttpGet]
        [Route("cuatoi")]
        [RequireAuth]
        public IHttpActionResult DonCuaToi()
        {
            try
            {
                using (var db = new ThueXeDataContext())
                {
                    var list = QueryDonView(db)
                        .Where(d => d.TenDangNhap == CurrentUser.TenDangNhap)
                        .OrderByDescending(d => d.MaDon)
                        .ToList();

                    return JsonOk(list, "Lấy danh sách đơn thuê của bạn thành công!");
                }
            }
            catch (Exception ex)
            {
                return JsonError(HttpStatusCode.InternalServerError, "Lỗi lấy đơn thuê!", ex.Message);
            }
        }

        [HttpGet]
        [Route("")]
        [RequireAuth(Role = "Admin")]
        public IHttpActionResult GetAll(string trangThai = "")
        {
            try
            {
                using (var db = new ThueXeDataContext())
                {
                    var query = QueryDonView(db);
                    if (!string.IsNullOrWhiteSpace(trangThai))
                    {
                        string tt = trangThai.Trim();
                        query = query.Where(d => d.TrangThaiDon == tt);
                    }

                    var list = query.OrderByDescending(d => d.MaDon).ToList();
                    return JsonOk(list, "Lấy toàn bộ đơn thuê xe thành công!");
                }
            }
            catch (Exception ex)
            {
                return JsonError(HttpStatusCode.InternalServerError, "Lỗi lấy danh sách đơn thuê!", ex.Message);
            }
        }

        [HttpPut]
        [Route("{maDon:int}/trangthai")]
        [RequireAuth]
        public IHttpActionResult CapNhatTrangThai(int maDon, [FromBody] CapNhatTrangThaiDonRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.TrangThaiDon))
            {
                return JsonError(HttpStatusCode.BadRequest, "Vui lòng truyền trạng thái mới!");
            }

            string trangThaiMoi = req.TrangThaiDon.Trim();
            if (!ValidStatuses.Contains(trangThaiMoi))
            {
                return JsonError(HttpStatusCode.BadRequest, "Trạng thái không hợp lệ!", "Hợp lệ: ChoDuyet, DaDuyet, DangThue, HoanThanh, DaHuy");
            }

            try
            {
                using (var db = new ThueXeDataContext())
                {
                    var don = db.DonThueXes.FirstOrDefault(d => d.MaDon == maDon);
                    if (don == null)
                    {
                        return JsonError(HttpStatusCode.NotFound, "Không tìm thấy đơn thuê xe!", "MaDon = " + maDon);
                    }

                    bool isAdmin = string.Equals(CurrentUser.VaiTro, "Admin", StringComparison.OrdinalIgnoreCase);
                    if (!isAdmin)
                    {
                        if (don.TenDangNhap != CurrentUser.TenDangNhap)
                        {
                            return JsonError(HttpStatusCode.Unauthorized, "Bạn không có quyền thao tác đơn của người khác!");
                        }
                        if (trangThaiMoi != "DaHuy" || don.TrangThaiDon != "ChoDuyet")
                        {
                            return JsonError(HttpStatusCode.BadRequest, "Khách hàng chỉ có thể hủy đơn khi đang ở trạng thái Chờ duyệt!");
                        }
                    }

                    don.TrangThaiDon = trangThaiMoi;

                    // Đồng bộ trạng thái xe nếu bàn giao / hoàn thành
                    var xe = db.XeDuLiches.FirstOrDefault(x => x.MaXe == don.MaXe);
                    if (xe != null && xe.TrangThai != "BaoTri")
                    {
                        if (trangThaiMoi == "DangThue")
                        {
                            xe.TrangThai = "DangThue";
                        }
                        else if (trangThaiMoi == "HoanThanh" || trangThaiMoi == "DaHuy")
                        {
                            xe.TrangThai = "SanSang";
                        }
                    }

                    db.SubmitChanges();
                    return JsonOk(don, "Cập nhật trạng thái đơn thành công!");
                }
            }
            catch (Exception ex)
            {
                return JsonError(HttpStatusCode.InternalServerError, "Cập nhật trạng thái đơn thất bại!", ex.Message);
            }
        }
    }
}
