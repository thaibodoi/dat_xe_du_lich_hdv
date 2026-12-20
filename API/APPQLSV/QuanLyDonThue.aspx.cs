using APPQLSV.Models;
using APPQLSV.Services;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APPQLSV
{
    public partial class QuanLyDonThue : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Session["Token"] as string))
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadDonThue();
            }
        }

        private string Token
        {
            get { return Session["Token"] as string; }
        }

        private void ShowMessage(string msg, bool isError = false)
        {
            lblThongBao.Visible = true;
            lblThongBao.CssClass = isError ? "alert alert-danger" : "alert alert-success";
            lblThongBao.Text = Server.HtmlEncode(msg);
        }

        private void LoadDonThue()
        {
            string tt = ddlLocTrangThai.SelectedValue;
            string url = string.IsNullOrEmpty(tt)
                ? "/api/donthue"
                : "/api/donthue?trangThai=" + HttpUtility.UrlEncode(tt);

            var res = ThueXeApiClient.Get<List<DonThueDto>>(url, Token);
            if (res.Code != 200)
            {
                ShowMessage(res.Message, true);
                return;
            }

            gvDonThue.DataSource = res.Data ?? new List<DonThueDto>();
            gvDonThue.DataBind();
        }

        protected void btnLoc_Click(object sender, EventArgs e)
        {
            lblThongBao.Visible = false;
            LoadDonThue();
        }

        protected void gvDonThue_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "SetStatus") return;

            string arg = Convert.ToString(e.CommandArgument);
            string[] parts = arg.Split('|');
            if (parts.Length != 2) return;

            string maDon = parts[0];
            string trangThaiMoi = parts[1];

            var res = ThueXeApiClient.Put<DonThueDto>(
                "/api/donthue/" + maDon + "/trangthai",
                new { TrangThaiDon = trangThaiMoi },
                Token);

            ShowMessage(res.Message, res.Code >= 400);
            LoadDonThue();
        }
    }
}
