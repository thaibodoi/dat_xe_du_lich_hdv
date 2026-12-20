using ViVu.Admin.Models;
using ViVu.Admin.Services;
using System;
using System.Web.UI;

namespace ViVu.Admin
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && !string.IsNullOrEmpty(Session["Token"] as string))
            {
                Response.Redirect("~/Default.aspx");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
            {
                lblMessage.Text = "Vui lòng nhập tên đăng nhập và mật khẩu!";
                return;
            }

            try
            {
                var res = ThueXeApiClient.Post<LoginResultDto>("/api/auth/login", new
                {
                    TenDangNhap = user,
                    MatKhau = pass
                });

                if (res.Code != 200 || res.Data == null)
                {
                    lblMessage.Text = res.Message;
                    return;
                }

                if (!string.Equals(res.Data.VaiTro, "Admin", StringComparison.OrdinalIgnoreCase))
                {
                    lblMessage.Text = "Trang này chỉ dành cho tài khoản Admin nhà xe!";
                    return;
                }

                Session["Token"] = res.Data.Token;
                Session["TenDangNhap"] = res.Data.TenDangNhap;
                Session["HoTen"] = res.Data.HoTen;
                Session["VaiTro"] = res.Data.VaiTro;

                Response.Redirect("~/Default.aspx");
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Không kết nối được tới API: " + Server.HtmlEncode(ex.Message);
            }
        }
    }
}
