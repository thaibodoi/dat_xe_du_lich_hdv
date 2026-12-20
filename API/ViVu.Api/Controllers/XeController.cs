using ViVu.Api.Infrastructure;
using ViVu.Api.Models;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Http;

namespace ViVu.Api.Controllers
{
    [RoutePrefix("api/xe")]
    public class XeController : ApiBaseController
    {
        private static readonly string[] ActiveOrderStatuses = { "ChoDuyet", "DaDuyet", "DangThue" };

        private static IQueryable<XeViewDto> QueryXeView(ThueXeDataContext db)
        {
            return from x in db.XeDuLiches
                   join l in db.LoaiXes on x.MaLoai equals l.MaLoai
                   select new XeViewDto
                   {
                       MaXe = x.MaXe,
                       TenXe = x.TenXe,
                       BienSo = x.BienSo,
                       MaLoai = x.MaLoai,
                       TenLoai = l.TenLoai,
                       SoCho = l.SoCho,
                       GiaThueNgay = x.GiaThueNgay,
                       TrangThai = x.TrangThai,
                       HinhAnh = x.HinhAnh,
                       MoTa = x.MoTa
                   };
        }

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                using (var db = new ThueXeDataContext())
                {
                    var list = QueryXeView(db).OrderBy(x => x.SoCho).ThenBy(x => x.TenXe).ToList();
                    return JsonOk(list, "Lấy danh sách xe du lịch thành công!");
                }
            }
            catch (Exception ex)
            {
                return JsonError(HttpStatusCode.InternalServerError, "Lỗi lấy danh sách xe!", ex.Message);
            }
        }

        [HttpGet]
        [Route("search")]
        public IHttpActionResult Search(string keyword = "", string maLoai = "", DateTime? ngayNhan = null, DateTime? ngayTra = null, int? soKhach = null)
        {
            if (!ModelState.IsValid || (soKhach.HasValue && soKhach.Value < 1))
            {
                return JsonError(HttpStatusCode.BadRequest, "Số khách hoặc ngày thuê không hợp lệ.");
            }

            if (ngayNhan.HasValue && ngayTra.HasValue && ngayTra.Value.Date < ngayNhan.Value.Date)
            {
                return JsonError(HttpStatusCode.BadRequest, "Ngày trả xe phải lớn hơn hoặc bằng ngày nhận xe!");
            }

            try
            {
                using (var db = new ThueXeDataContext())
                {
                    var query = QueryXeView(db);

                    if (!string.IsNullOrWhiteSpace(keyword))
                    {
                        string kw = keyword.Trim().ToLower();
                        query = query.Where(x => x.TenXe.ToLower().Contains(kw) ||
                                                 x.BienSo.ToLower().Contains(kw) ||
                                                 x.MaXe.ToLower().Contains(kw));
                    }

                    if (!string.IsNullOrWhiteSpace(maLoai))
                    {
                        string ml = maLoai.Trim();
                        query = query.Where(x => x.MaLoai == ml);
                    }

                    if (soKhach.HasValue)
                    {
                        int soChoToiThieu = soKhach.Value;
                        query = query.Where(x => x.SoCho >= soChoToiThieu);
                    }

                    if (ngayNhan.HasValue && ngayTra.HasValue)
                    {
                        DateTime start = ngayNhan.Value.Date;
                        DateTime end = ngayTra.Value.Date;

                        // Loại bỏ xe đang bảo trì hoặc có đơn trùng lịch
                        var busyCarIds = db.DonThueXes
                            .Where(d => ActiveOrderStatuses.Contains(d.TrangThaiDon) &&
                                        d.NgayNhan <= end && d.NgayTra >= start)
                            .Select(d => d.MaXe)
                            .Distinct();

                        query = query.Where(x => x.TrangThai != "BaoTri" && !busyCarIds.Contains(x.MaXe));
                    }

                    var list = query.OrderBy(x => x.GiaThueNgay).ToList();
                    return JsonOk(list, "Tìm kiếm xe thành công!");
                }
            }
            catch (Exception ex)
            {
                return JsonError(HttpStatusCode.InternalServerError, "Lỗi tìm kiếm xe!", ex.Message);
            }
        }

        [HttpGet]
        [Route("{maXe}")]
        public IHttpActionResult GetById(string maXe)
        {
            try
            {
                using (var db = new ThueXeDataContext())
                {
                    string id = maXe.Trim();
                    var xe = QueryXeView(db).FirstOrDefault(x => x.MaXe == id);
                    if (xe == null)
                    {
                        return JsonError(HttpStatusCode.NotFound, "Không tìm thấy xe du lịch!", id);
                    }
                    return JsonOk(xe, "Lấy chi tiết xe thành công!");
                }
            }
            catch (Exception ex)
            {
                return JsonError(HttpStatusCode.InternalServerError, "Lỗi lấy chi tiết xe!", ex.Message);
            }
        }

        [HttpPost]
        [Route("")]
        [RequireAuth(Role = "Admin")]
        public IHttpActionResult Create([FromBody] XeDuLich input)
        {
            if (input == null ||
                string.IsNullOrWhiteSpace(input.MaXe) ||
                string.IsNullOrWhiteSpace(input.TenXe) ||
                string.IsNullOrWhiteSpace(input.BienSo) ||
                string.IsNullOrWhiteSpace(input.MaLoai) ||
                input.GiaThueNgay <= 0)
            {
                return JsonError(HttpStatusCode.BadRequest, "Thông tin xe không hợp lệ!", "Yêu cầu MaXe, TenXe, BienSo, MaLoai và GiaThueNgay > 0");
            }

            string ma = input.MaXe.Trim();
            string bienSo = input.BienSo.Trim();
            string maLoai = input.MaLoai.Trim();

            try
            {
                using (var db = new ThueXeDataContext())
                {
                    if (db.XeDuLiches.Any(x => x.MaXe == ma))
                    {
                        return JsonError(HttpStatusCode.BadRequest, "Mã xe đã tồn tại!", ma);
                    }
                    if (db.XeDuLiches.Any(x => x.BienSo == bienSo))
                    {
                        return JsonError(HttpStatusCode.BadRequest, "Biển số xe đã tồn tại!", bienSo);
                    }
                    if (!db.LoaiXes.Any(l => l.MaLoai == maLoai))
                    {
                        return JsonError(HttpStatusCode.BadRequest, "Loại xe không tồn tại!", maLoai);
                    }

                    var entity = new XeDuLich
                    {
                        MaXe = ma,
                        TenXe = input.TenXe.Trim(),
                        BienSo = bienSo,
                        MaLoai = maLoai,
                        GiaThueNgay = input.GiaThueNgay,
                        TrangThai = string.IsNullOrWhiteSpace(input.TrangThai) ? "SanSang" : input.TrangThai.Trim(),
                        HinhAnh = string.IsNullOrWhiteSpace(input.HinhAnh) ? "/images/xe/default.jpg" : input.HinhAnh.Trim(),
                        MoTa = string.IsNullOrWhiteSpace(input.MoTa) ? null : input.MoTa.Trim()
                    };

                    db.XeDuLiches.InsertOnSubmit(entity);
                    db.SubmitChanges();

                    return JsonCreated(entity, "Thêm xe du lịch thành công!");
                }
            }
            catch (Exception ex)
            {
                return JsonError(HttpStatusCode.InternalServerError, "Thêm xe thất bại!", ex.Message);
            }
        }

        [HttpPut]
        [Route("{maXe}")]
        [RequireAuth(Role = "Admin")]
        public IHttpActionResult Update(string maXe, [FromBody] XeDuLich input)
        {
            if (input == null ||
                string.IsNullOrWhiteSpace(input.TenXe) ||
                string.IsNullOrWhiteSpace(input.BienSo) ||
                string.IsNullOrWhiteSpace(input.MaLoai) ||
                input.GiaThueNgay <= 0)
            {
                return JsonError(HttpStatusCode.BadRequest, "Dữ liệu cập nhật xe không hợp lệ!");
            }

            string id = maXe.Trim();
            string bienSo = input.BienSo.Trim();
            string maLoai = input.MaLoai.Trim();

            try
            {
                using (var db = new ThueXeDataContext())
                {
                    var xe = db.XeDuLiches.FirstOrDefault(x => x.MaXe == id);
                    if (xe == null)
                    {
                        return JsonError(HttpStatusCode.NotFound, "Không tìm thấy xe để cập nhật!", id);
                    }
                    if (db.XeDuLiches.Any(x => x.BienSo == bienSo && x.MaXe != id))
                    {
                        return JsonError(HttpStatusCode.BadRequest, "Biển số xe đã thuộc về xe khác!", bienSo);
                    }
                    if (!db.LoaiXes.Any(l => l.MaLoai == maLoai))
                    {
                        return JsonError(HttpStatusCode.BadRequest, "Loại xe không tồn tại!", maLoai);
                    }

                    // Không sửa khóa chính MaXe (fix lỗi từ code mẫu)
                    xe.TenXe = input.TenXe.Trim();
                    xe.BienSo = bienSo;
                    xe.MaLoai = maLoai;
                    xe.GiaThueNgay = input.GiaThueNgay;
                    xe.TrangThai = string.IsNullOrWhiteSpace(input.TrangThai) ? xe.TrangThai : input.TrangThai.Trim();
                    xe.HinhAnh = string.IsNullOrWhiteSpace(input.HinhAnh) ? xe.HinhAnh : input.HinhAnh.Trim();
                    xe.MoTa = string.IsNullOrWhiteSpace(input.MoTa) ? null : input.MoTa.Trim();

                    db.SubmitChanges();
                    return JsonOk(xe, "Cập nhật xe du lịch thành công!");
                }
            }
            catch (Exception ex)
            {
                return JsonError(HttpStatusCode.InternalServerError, "Cập nhật xe thất bại!", ex.Message);
            }
        }

        [HttpDelete]
        [Route("{maXe}")]
        [RequireAuth(Role = "Admin")]
        public IHttpActionResult Delete(string maXe)
        {
            string id = maXe.Trim();
            try
            {
                using (var db = new ThueXeDataContext())
                {
                    var xe = db.XeDuLiches.FirstOrDefault(x => x.MaXe == id);
                    if (xe == null)
                    {
                        return JsonError(HttpStatusCode.NotFound, "Không tìm thấy xe để xóa!", id);
                    }

                    if (db.DonThueXes.Any(d => d.MaXe == id))
                    {
                        return JsonError(HttpStatusCode.BadRequest, "Không thể xóa xe đã có lịch sử đơn thuê! Hãy chuyển trạng thái sang Bảo trì.", id);
                    }

                    db.XeDuLiches.DeleteOnSubmit(xe);
                    db.SubmitChanges();

                    return JsonOk(xe, "Xóa xe du lịch thành công!");
                }
            }
            catch (Exception ex)
            {
                return JsonError(HttpStatusCode.InternalServerError, "Xóa xe thất bại!", ex.Message);
            }
        }

        [HttpPost]
        [Route("upload")]
        [RequireAuth(Role = "Admin")]
        public IHttpActionResult UploadImage()
        {
            var httpRequest = HttpContext.Current.Request;
            if (httpRequest.Files.Count == 0)
            {
                return JsonError(HttpStatusCode.BadRequest, "Không có file ảnh được gửi lên!");
            }

            var file = httpRequest.Files[0];
            if (file == null || file.ContentLength <= 0)
            {
                return JsonError(HttpStatusCode.BadRequest, "File ảnh rỗng!");
            }

            string ext = Path.GetExtension(file.FileName ?? string.Empty).ToLowerInvariant();
            string[] allowed = { ".jpg", ".jpeg", ".png", ".webp" };
            if (!allowed.Contains(ext))
            {
                return JsonError(HttpStatusCode.BadRequest, "Chỉ hỗ trợ ảnh .jpg, .jpeg, .png, .webp!");
            }

            try
            {
                string folder = HttpContext.Current.Server.MapPath("~/images/xe");
                Directory.CreateDirectory(folder);

                string fileName = "xe_" + Guid.NewGuid().ToString("N") + ext;
                string fullPath = Path.Combine(folder, fileName);
                file.SaveAs(fullPath);

                return JsonOk(new { ImageUrl = "/images/xe/" + fileName }, "Upload ảnh thành công!");
            }
            catch (Exception ex)
            {
                return JsonError(HttpStatusCode.InternalServerError, "Upload ảnh thất bại!", ex.Message);
            }
        }
    }
}
