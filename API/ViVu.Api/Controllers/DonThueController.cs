using ViVu.Api.Infrastructure;
using ViVu.Api.Models;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Linq;
using System.Net;
using System.Web.Http;

namespace ViVu.Api.Controllers
{
    [RoutePrefix("api/donthue")]
    public class DonThueController : ApiBaseController
    {
        private static readonly string[] BlockingStatuses = { "ChoDuyet", "DaDuyet", "DangThue" };
        private static readonly string[] ValidStatuses = { "ChoDuyet", "DaDuyet", "DangThue", "HoanThanh", "DaHuy" };

        private static bool CanChangeStatus(string current, string next)
        {
            switch (current)
            {
                case "ChoDuyet":
                    return next == "DaDuyet" || next == "DaHuy";
                case "DaDuyet":
                    return next == "DangThue" || next == "DaHuy";
                case "DangThue":
                    return next == "HoanThanh";
                default:
                    return false;
            }
        }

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
                       SoDienThoai = d.SoDienThoaiLienHe ?? t.SoDienThoai,
                       MaXe = d.MaXe,
                       TenXe = x.TenXe,
                       BienSo = x.BienSo,
                       NgayNhan = d.NgayNhan,
                       NgayTra = d.NgayTra,
                       TongTien = d.TongTien,
                       DiaDiemDon = d.DiaDiemDon,
                       DiaDiemDen = d.DiaDiemDen,
                       GioDon = d.GioDon,
                       SoKhach = d.SoKhach,
                       SoDienThoaiLienHe = d.SoDienThoaiLienHe,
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
            if (!ModelState.IsValid || req == null || string.IsNullOrWhiteSpace(req.MaXe) || string.IsNullOrWhiteSpace(req.DiaDiemDon))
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
            string diemDon = req.DiaDiemDon.Trim();
            string ghiChu = string.IsNullOrWhiteSpace(req.GhiChu) ? null : req.GhiChu.Trim();
            if (maXe.Length > 20 || diemDon.Length > 250 || (ghiChu != null && ghiChu.Length > 300))
            {
                return JsonError(HttpStatusCode.BadRequest, "Mã xe, điểm đón hoặc ghi chú vượt quá độ dài cho phép.");
            }

            string diemDen = req.DiaDiemDen?.Trim();
            string soDienThoai = req.SoDienThoaiLienHe?.Trim();
            TimeSpan? gioDon = null;
            bool hasTrip = req.DiaDiemDen != null || req.GioDon != null ||
                req.SoKhach.HasValue || req.SoDienThoaiLienHe != null;

            // Các client cũ vẫn có thể gửi đơn với thông tin cơ bản.
            if (hasTrip)
            {
                if (string.IsNullOrWhiteSpace(diemDen) || diemDen.Length > 250 ||
                    !req.SoKhach.HasValue || req.SoKhach.Value < 1 ||
                    !TimeSpan.TryParseExact(req.GioDon, @"hh\:mm", CultureInfo.InvariantCulture, out var time) ||
                    string.IsNullOrWhiteSpace(soDienThoai) ||
                    !Regex.IsMatch(soDienThoai, @"^\+?[0-9]{9,15}$"))
                {
                    return JsonError(HttpStatusCode.BadRequest, "Nhập điểm đến, giờ đón, số khách và số điện thoại hợp lệ.");
                }
                gioDon = time;
            }

            try
            {
                using (var db = new ThueXeDataContext())
                {
                    db.Connection.Open();
                    using (var transaction = db.Connection.BeginTransaction(IsolationLevel.Serializable))
                    {
                        db.Transaction = transaction;
                        var xe = db.XeDuLiches.FirstOrDefault(x => x.MaXe == maXe);
                        if (xe == null)
                        {
                            return JsonError(HttpStatusCode.NotFound, "Không tìm thấy xe du lịch!", maXe);
                        }
                        if (xe.TrangThai == "BaoTri")
                        {
                            return JsonError(HttpStatusCode.BadRequest, "Xe hiện đang bảo trì, không thể đặt!", maXe);
                        }

                        if (req.SoKhach.HasValue)
                        {
                            int soCho = db.LoaiXes.Where(l => l.MaLoai == xe.MaLoai).Select(l => l.SoCho).Single();
                            if (req.SoKhach.Value > soCho)
                            {
                                return JsonError(HttpStatusCode.BadRequest, "Số khách vượt quá số chỗ của xe đã chọn.");
                            }
                        }

                        // Serializable giữ khóa trên phạm vi kiểm tra cho đến khi đơn được lưu.
                        bool biTrungLich = db.DonThueXes.Any(d =>
                            d.MaXe == maXe &&
                            BlockingStatuses.Contains(d.TrangThaiDon) &&
                            d.NgayNhan <= end && d.NgayTra >= start);

                        if (biTrungLich)
                        {
                            return JsonError(HttpStatusCode.Conflict, "Xe đã có người đặt trong khoảng ngày này, vui lòng chọn xe hoặc ngày khác!");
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
                            DiaDiemDon = diemDon,
                            DiaDiemDen = diemDen,
                            GioDon = gioDon,
                            SoKhach = req.SoKhach,
                            SoDienThoaiLienHe = soDienThoai,
                            GhiChu = ghiChu,
                            TrangThaiDon = "ChoDuyet",
                            NgayTao = DateTime.Now
                        };

                        db.DonThueXes.InsertOnSubmit(don);
                        db.SubmitChanges();

                        transaction.Commit();
                        return JsonCreated(don, "Đặt thuê xe thành công! Đơn đang chờ nhà xe duyệt.");
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 1205)
            {
                return JsonError(HttpStatusCode.Conflict, "Đang có yêu cầu khác xử lý cùng dữ liệu. Hãy tải lại và thử lại.");
            }
            catch (Exception ex)
            {
                Trace.TraceError(ex.ToString());
                return JsonError(HttpStatusCode.InternalServerError, "Đặt xe thất bại!");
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
            catch (SqlException ex) when (ex.Number == 207 &&
                new[] { "DiaDiemDen", "GioDon", "SoKhach", "SoDienThoaiLienHe" }
                    .Any(column => ex.Message.Contains(column)))
            {
                return JsonError(HttpStatusCode.InternalServerError,
                    "Database chưa có đủ cột hành trình. Hãy chạy Database/QLThueXeDuLich.sql từ bản ViVu mới.");
            }
            catch (Exception ex)
            {
                Trace.TraceError(ex.ToString());
                return JsonError(HttpStatusCode.InternalServerError, "Lỗi lấy danh sách đơn thuê!");
            }
        }

        [HttpPut]
        [Route("{maDon:int}/trangthai")]
        [RequireAuth]
        public IHttpActionResult CapNhatTrangThai(int maDon, [FromBody] CapNhatTrangThaiDonRequest req)
        {
            if (!ModelState.IsValid || req == null || string.IsNullOrWhiteSpace(req.TrangThaiDon))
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
                    db.Connection.Open();
                    using (var transaction = db.Connection.BeginTransaction(IsolationLevel.Serializable))
                    {
                        db.Transaction = transaction;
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
                                return JsonError(HttpStatusCode.Forbidden, "Bạn không có quyền thao tác đơn của người khác!");
                            }
                            if (trangThaiMoi != "DaHuy" || don.TrangThaiDon != "ChoDuyet")
                            {
                                return JsonError(HttpStatusCode.BadRequest, "Khách hàng chỉ có thể hủy đơn khi đang ở trạng thái Chờ duyệt!");
                            }
                        }

                        if (!CanChangeStatus(don.TrangThaiDon, trangThaiMoi))
                        {
                            return JsonError(HttpStatusCode.Conflict, "Đơn đã đổi trạng thái hoặc không thể chuyển sang trạng thái này. Hãy tải lại danh sách.");
                        }

                        if (trangThaiMoi == "DangThue" || trangThaiMoi == "HoanThanh")
                        {
                            var xe = db.XeDuLiches.Single(x => x.MaXe == don.MaXe);
                            bool coDonDangThueKhac = db.DonThueXes.Any(d =>
                                d.MaXe == don.MaXe && d.MaDon != maDon && d.TrangThaiDon == "DangThue");

                            if (trangThaiMoi == "DangThue")
                            {
                                if (xe.TrangThai == "BaoTri" || coDonDangThueKhac)
                                {
                                    return JsonError(HttpStatusCode.Conflict, "Xe đang bảo trì hoặc chưa được trả. Chưa thể giao xe.");
                                }
                                xe.TrangThai = "DangThue";
                            }
                            else if (xe.TrangThai != "BaoTri" && !coDonDangThueKhac)
                            {
                                xe.TrangThai = "SanSang";
                            }
                        }

                        don.TrangThaiDon = trangThaiMoi;
                        db.SubmitChanges();
                        transaction.Commit();
                        return JsonOk(don, "Cập nhật trạng thái đơn thành công!");
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 1205)
            {
                return JsonError(HttpStatusCode.Conflict, "Đang có yêu cầu khác xử lý cùng dữ liệu. Hãy tải lại và thử lại.");
            }
            catch (Exception ex)
            {
                Trace.TraceError(ex.ToString());
                return JsonError(HttpStatusCode.InternalServerError, "Cập nhật trạng thái đơn thất bại!");
            }
        }
    }
}
