using QLSV01API.Infrastructure;
using QLSV01API.Models;
using System;
using System.Linq;
using System.Net;
using System.Web.Http;

namespace QLSV01API.Controllers
{
    [RoutePrefix("api/auth")]
    public class AuthController : ApiBaseController
    {
        [HttpPost]
        [Route("register")]
        public IHttpActionResult Register([FromBody] RegisterRequest req)
        {
            if (req == null ||
                string.IsNullOrWhiteSpace(req.TenDangNhap) ||
                string.IsNullOrWhiteSpace(req.MatKhau) ||
                string.IsNullOrWhiteSpace(req.HoTen) ||
                string.IsNullOrWhiteSpace(req.SoDienThoai))
            {
                return JsonError(HttpStatusCode.BadRequest, "Vui lòng nhập đầy đủ thông tin đăng ký!", "Yêu cầu TenDangNhap, MatKhau, HoTen, SoDienThoai");
            }

            string username = req.TenDangNhap.Trim();
            try
            {
                using (var db = new ThueXeDataContext())
                {
                    if (db.TaiKhoans.Any(t => t.TenDangNhap == username))
                    {
                        return JsonError(HttpStatusCode.BadRequest, "Tên đăng nhập đã tồn tại!", "TenDangNhap = " + username);
                    }

                    var account = new TaiKhoan
                    {
                        TenDangNhap = username,
                        MatKhau = TokenHelper.HashPassword(req.MatKhau),
                        HoTen = req.HoTen.Trim(),
                        SoDienThoai = req.SoDienThoai.Trim(),
                        Email = string.IsNullOrWhiteSpace(req.Email) ? null : req.Email.Trim(),
                        VaiTro = "KhachHang"
                    };

                    db.TaiKhoans.InsertOnSubmit(account);
                    db.SubmitChanges();

                    var result = new LoginResponse
                    {
                        Token = TokenHelper.CreateToken(account.TenDangNhap, account.HoTen, account.VaiTro),
                        TenDangNhap = account.TenDangNhap,
                        HoTen = account.HoTen,
                        SoDienThoai = account.SoDienThoai,
                        Email = account.Email,
                        VaiTro = account.VaiTro
                    };

                    return JsonCreated(result, "Đăng ký tài khoản thành công!");
                }
            }
            catch (Exception ex)
            {
                return JsonError(HttpStatusCode.InternalServerError, "Đăng ký thất bại!", ex.Message);
            }
        }

        [HttpPost]
        [Route("login")]
        public IHttpActionResult Login([FromBody] LoginRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.TenDangNhap) || string.IsNullOrWhiteSpace(req.MatKhau))
            {
                return JsonError(HttpStatusCode.BadRequest, "Vui lòng nhập tên đăng nhập và mật khẩu!");
            }

            try
            {
                using (var db = new ThueXeDataContext())
                {
                    string username = req.TenDangNhap.Trim();
                    string passwordHash = TokenHelper.HashPassword(req.MatKhau);

                    var user = db.TaiKhoans.FirstOrDefault(t => t.TenDangNhap == username && t.MatKhau == passwordHash);
                    if (user == null)
                    {
                        return JsonError(HttpStatusCode.Unauthorized, "Sai tên đăng nhập hoặc mật khẩu!");
                    }

                    var result = new LoginResponse
                    {
                        Token = TokenHelper.CreateToken(user.TenDangNhap, user.HoTen, user.VaiTro),
                        TenDangNhap = user.TenDangNhap,
                        HoTen = user.HoTen,
                        SoDienThoai = user.SoDienThoai,
                        Email = user.Email,
                        VaiTro = user.VaiTro
                    };

                    return JsonOk(result, "Đăng nhập thành công!");
                }
            }
            catch (Exception ex)
            {
                return JsonError(HttpStatusCode.InternalServerError, "Lỗi đăng nhập hệ thống!", ex.Message);
            }
        }

        [HttpGet]
        [Route("me")]
        [RequireAuth]
        public IHttpActionResult Me()
        {
            try
            {
                using (var db = new ThueXeDataContext())
                {
                    var user = db.TaiKhoans.FirstOrDefault(t => t.TenDangNhap == CurrentUser.TenDangNhap);
                    if (user == null)
                    {
                        return JsonError(HttpStatusCode.NotFound, "Không tìm thấy tài khoản!");
                    }

                    return JsonOk(new
                    {
                        user.TenDangNhap,
                        user.HoTen,
                        user.SoDienThoai,
                        user.Email,
                        user.VaiTro
                    }, "Lấy thông tin tài khoản thành công!");
                }
            }
            catch (Exception ex)
            {
                return JsonError(HttpStatusCode.InternalServerError, "Lỗi hệ thống!", ex.Message);
            }
        }
    }
}
