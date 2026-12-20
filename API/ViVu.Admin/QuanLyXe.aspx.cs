using ViVu.Admin.Models;
using ViVu.Admin.Services;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ViVu.Admin
{
    public partial class QuanLyXe : Page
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
                LoadLoaiXe();
                LoadDanhSachXe();
            }
        }

        private string Token
        {
            get { return Session["Token"] as string; }
        }

        protected string GetImageFullUrl(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return "";
            if (path.StartsWith("http", StringComparison.OrdinalIgnoreCase)) return path;
            return ThueXeApiClient.BaseUrl + (path.StartsWith("/") ? path : "/" + path);
        }

        private void ShowMessage(string msg, bool isError = false)
        {
            lblThongBao.Visible = true;
            lblThongBao.CssClass = isError ? "alert alert-danger" : "alert alert-success";
            lblThongBao.Text = Server.HtmlEncode(msg);
        }

        private void LoadLoaiXe()
        {
            var res = ThueXeApiClient.Get<List<LoaiXeDto>>("/api/loaixe");
            ddlLoaiXe.DataSource = res.Data ?? new List<LoaiXeDto>();
            ddlLoaiXe.DataTextField = "TenLoai";
            ddlLoaiXe.DataValueField = "MaLoai";
            ddlLoaiXe.DataBind();
        }

        private void LoadDanhSachXe(string keyword = "")
        {
            string url = string.IsNullOrWhiteSpace(keyword)
                ? "/api/xe"
                : "/api/xe/search?keyword=" + HttpUtility.UrlEncode(keyword.Trim());

            var res = ThueXeApiClient.Get<List<XeDto>>(url);
            if (res.Code != 200)
            {
                ShowMessage(res.Message, true);
                return;
            }

            gvXe.DataSource = res.Data ?? new List<XeDto>();
            gvXe.DataBind();
        }

        private void ResetForm()
        {
            txtMaXe.Text = "";
            txtMaXe.ReadOnly = false;
            txtTenXe.Text = "";
            txtBienSo.Text = "";
            txtGiaThue.Text = "";
            txtHinhAnh.Text = "";
            txtMoTa.Text = "";
            ddlTrangThai.SelectedValue = "SanSang";
            hfIsEdit.Value = "0";
            btnLuu.Text = "Thêm xe mới";
        }

        protected void btnLuu_Click(object sender, EventArgs e)
        {
            decimal giaThue;
            if (string.IsNullOrWhiteSpace(txtMaXe.Text) ||
                string.IsNullOrWhiteSpace(txtTenXe.Text) ||
                string.IsNullOrWhiteSpace(txtBienSo.Text) ||
                !decimal.TryParse(txtGiaThue.Text.Trim(), out giaThue) || giaThue <= 0)
            {
                ShowMessage("Vui lòng nhập đầy đủ Mã xe, Tên xe, Biển số và Giá thuê > 0!", true);
                return;
            }

            try
            {
                string hinhAnh = txtHinhAnh.Text.Trim();
                if (fuHinhAnh.HasFile)
                {
                    var uploadRes = ThueXeApiClient.UploadImage(fuHinhAnh.PostedFile.InputStream, fuHinhAnh.FileName, Token);
                    if (uploadRes != null && uploadRes.Code == 200 && uploadRes.Data != null)
                    {
                        hinhAnh = uploadRes.Data.ImageUrl;
                    }
                    else
                    {
                        ShowMessage(uploadRes != null ? uploadRes.Message : "Upload ảnh thất bại!", true);
                        return;
                    }
                }

                var body = new
                {
                    MaXe = txtMaXe.Text.Trim(),
                    TenXe = txtTenXe.Text.Trim(),
                    BienSo = txtBienSo.Text.Trim(),
                    MaLoai = ddlLoaiXe.SelectedValue,
                    GiaThueNgay = giaThue,
                    TrangThai = ddlTrangThai.SelectedValue,
                    HinhAnh = hinhAnh,
                    MoTa = txtMoTa.Text.Trim()
                };

                bool isEdit = hfIsEdit.Value == "1";
                var res = isEdit
                    ? ThueXeApiClient.Put<XeDto>("/api/xe/" + HttpUtility.UrlEncode(txtMaXe.Text.Trim()), body, Token)
                    : ThueXeApiClient.Post<XeDto>("/api/xe", body, Token);

                if (res.Code >= 400)
                {
                    ShowMessage(res.Message + (string.IsNullOrEmpty(res.Detail) ? "" : " (" + res.Detail + ")"), true);
                    return;
                }

                ShowMessage(res.Message);
                ResetForm();
                LoadDanhSachXe(txtTimKiem.Text);
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi gọi API: " + ex.Message, true);
            }
        }

        protected void btnLamMoi_Click(object sender, EventArgs e)
        {
            ResetForm();
            lblThongBao.Visible = false;
        }

        protected void btnTim_Click(object sender, EventArgs e)
        {
            LoadDanhSachXe(txtTimKiem.Text);
        }

        protected void gvXe_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string maXe = Convert.ToString(e.CommandArgument);
            if (string.IsNullOrWhiteSpace(maXe)) return;

            if (e.CommandName == "ChonSua")
            {
                var res = ThueXeApiClient.Get<XeDto>("/api/xe/" + HttpUtility.UrlEncode(maXe));
                if (res.Code == 200 && res.Data != null)
                {
                    txtMaXe.Text = res.Data.MaXe;
                    txtMaXe.ReadOnly = true;
                    txtTenXe.Text = res.Data.TenXe;
                    txtBienSo.Text = res.Data.BienSo;
                    ddlLoaiXe.SelectedValue = res.Data.MaLoai;
                    txtGiaThue.Text = res.Data.GiaThueNgay.ToString("0");
                    ddlTrangThai.SelectedValue = res.Data.TrangThai;
                    txtHinhAnh.Text = res.Data.HinhAnh;
                    txtMoTa.Text = res.Data.MoTa;

                    hfIsEdit.Value = "1";
                    btnLuu.Text = "Cập nhật xe";
                    lblThongBao.Visible = false;
                }
                else
                {
                    ShowMessage(res.Message, true);
                }
            }
            else if (e.CommandName == "XoaXe")
            {
                var res = ThueXeApiClient.Delete<XeDto>("/api/xe/" + HttpUtility.UrlEncode(maXe), Token);
                ShowMessage(res.Message, res.Code >= 400);
                LoadDanhSachXe(txtTimKiem.Text);
            }
        }
    }
}
