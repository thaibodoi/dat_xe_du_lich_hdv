using QLSV01API.Infrastructure;
using QLSV01API.Models;
using System;
using System.Linq;
using System.Net;
using System.Web.Http;

namespace QLSV01API.Controllers
{
    [RoutePrefix("api/loaixe")]
    public class LoaiXeController : ApiBaseController
    {
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                using (var db = new ThueXeDataContext())
                {
                    var list = db.LoaiXes.OrderBy(l => l.SoCho).ToList();
                    return JsonOk(list, "Lấy danh sách loại xe thành công!");
                }
            }
            catch (Exception ex)
            {
                return JsonError(HttpStatusCode.InternalServerError, "Lỗi lấy danh sách loại xe!", ex.Message);
            }
        }

        [HttpPost]
        [Route("")]
        [RequireAuth(Role = "Admin")]
        public IHttpActionResult Create([FromBody] LoaiXe input)
        {
            if (input == null || string.IsNullOrWhiteSpace(input.MaLoai) || string.IsNullOrWhiteSpace(input.TenLoai) || input.SoCho <= 0)
            {
                return JsonError(HttpStatusCode.BadRequest, "Thông tin loại xe không hợp lệ!", "Yêu cầu MaLoai, TenLoai và SoCho > 0");
            }

            string ma = input.MaLoai.Trim();
            try
            {
                using (var db = new ThueXeDataContext())
                {
                    if (db.LoaiXes.Any(l => l.MaLoai == ma))
                    {
                        return JsonError(HttpStatusCode.BadRequest, "Mã loại xe đã tồn tại!", ma);
                    }

                    var item = new LoaiXe
                    {
                        MaLoai = ma,
                        TenLoai = input.TenLoai.Trim(),
                        SoCho = input.SoCho
                    };
                    db.LoaiXes.InsertOnSubmit(item);
                    db.SubmitChanges();

                    return JsonCreated(item, "Thêm loại xe thành công!");
                }
            }
            catch (Exception ex)
            {
                return JsonError(HttpStatusCode.InternalServerError, "Thêm loại xe thất bại!", ex.Message);
            }
        }

        [HttpPut]
        [Route("{maLoai}")]
        [RequireAuth(Role = "Admin")]
        public IHttpActionResult Update(string maLoai, [FromBody] LoaiXe input)
        {
            if (input == null || string.IsNullOrWhiteSpace(input.TenLoai) || input.SoCho <= 0)
            {
                return JsonError(HttpStatusCode.BadRequest, "Dữ liệu cập nhật loại xe không hợp lệ!");
            }

            try
            {
                using (var db = new ThueXeDataContext())
                {
                    var item = db.LoaiXes.FirstOrDefault(l => l.MaLoai == maLoai.Trim());
                    if (item == null)
                    {
                        return JsonError(HttpStatusCode.NotFound, "Không tìm thấy loại xe!", maLoai);
                    }

                    item.TenLoai = input.TenLoai.Trim();
                    item.SoCho = input.SoCho;
                    db.SubmitChanges();

                    return JsonOk(item, "Cập nhật loại xe thành công!");
                }
            }
            catch (Exception ex)
            {
                return JsonError(HttpStatusCode.InternalServerError, "Cập nhật loại xe thất bại!", ex.Message);
            }
        }

        [HttpDelete]
        [Route("{maLoai}")]
        [RequireAuth(Role = "Admin")]
        public IHttpActionResult Delete(string maLoai)
        {
            try
            {
                using (var db = new ThueXeDataContext())
                {
                    string ma = maLoai.Trim();
                    var item = db.LoaiXes.FirstOrDefault(l => l.MaLoai == ma);
                    if (item == null)
                    {
                        return JsonError(HttpStatusCode.NotFound, "Không tìm thấy loại xe!", ma);
                    }

                    if (db.XeDuLiches.Any(x => x.MaLoai == ma))
                    {
                        return JsonError(HttpStatusCode.BadRequest, "Không thể xóa loại xe đang có xe sử dụng!", ma);
                    }

                    db.LoaiXes.DeleteOnSubmit(item);
                    db.SubmitChanges();

                    return JsonOk(item, "Xóa loại xe thành công!");
                }
            }
            catch (Exception ex)
            {
                return JsonError(HttpStatusCode.InternalServerError, "Xóa loại xe thất bại!", ex.Message);
            }
        }
    }
}
