using ViVu.Admin.Models;
using ViVu.Admin.Services;
using System;
using System.Web.UI;

namespace ViVu.Admin
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string token = Session["Token"] as string;
            if (string.IsNullOrEmpty(token))
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadThongKe(token);
            }
        }

        private void LoadThongKe(string token)
        {
            try
            {
                var res = ThueXeApiClient.Get<ThongKeDto>("/api/thongke/tongquan", token);
                if (res.Code != 200 || res.Data == null)
                {
                    lblError.Text = res.Message;
                    return;
                }

                lblTongXe.Text = res.Data.TongXe.ToString();
                lblXeSanSang.Text = res.Data.XeSanSang.ToString();
                lblDonChoDuyet.Text = res.Data.DonChoDuyet.ToString();
                lblDoanhThu.Text = res.Data.DoanhThu.ToString("N0") + " đ";

                gvLoaiXe.DataSource = res.Data.ThongKeTheoLoai;
                gvLoaiXe.DataBind();
            }
            catch (Exception ex)
            {
                lblError.Text = "Lỗi gọi API thống kê: " + Server.HtmlEncode(ex.Message);
            }
        }
    }
}
