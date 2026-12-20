<%@ Page Title="Quản lý Xe du lịch" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="QuanLyXe.aspx.cs" Inherits="ViVu.Admin.QuanLyXe" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header">
        <h2>Quản lý Xe du lịch</h2>
    </div>

    <asp:Label ID="lblThongBao" runat="server" CssClass="alert alert-info" Visible="false" style="display:block;" />

    <!-- Form Thêm / Sửa Xe -->
    <div class="panel panel-primary">
        <div class="panel-heading">
            <h4 class="panel-title">Thông tin Xe du lịch</h4>
        </div>
        <div class="panel-body">
            <div class="row">
                <div class="col-md-3 form-group">
                    <label>Mã xe (*)</label>
                    <asp:TextBox ID="txtMaXe" runat="server" CssClass="form-control" placeholder="VD: XE009" />
                </div>
                <div class="col-md-3 form-group">
                    <label>Tên xe (*)</label>
                    <asp:TextBox ID="txtTenXe" runat="server" CssClass="form-control" placeholder="VD: Kia Carnival 2024" />
                </div>
                <div class="col-md-3 form-group">
                    <label>Biển số (*)</label>
                    <asp:TextBox ID="txtBienSo" runat="server" CssClass="form-control" placeholder="VD: 51K-888.99" />
                </div>
                <div class="col-md-3 form-group">
                    <label>Loại xe (*)</label>
                    <asp:DropDownList ID="ddlLoaiXe" runat="server" CssClass="form-control" />
                </div>
            </div>

            <div class="row">
                <div class="col-md-3 form-group">
                    <label>Giá thuê / ngày (VNĐ) (*)</label>
                    <asp:TextBox ID="txtGiaThue" runat="server" CssClass="form-control" TextMode="Number" placeholder="1200000" />
                </div>
                <div class="col-md-3 form-group">
                    <label>Trạng thái</label>
                    <asp:DropDownList ID="ddlTrangThai" runat="server" CssClass="form-control">
                        <asp:ListItem Text="Sẵn sàng" Value="SanSang" />
                        <asp:ListItem Text="Đang thuê" Value="DangThue" />
                        <asp:ListItem Text="Bảo trì" Value="BaoTri" />
                    </asp:DropDownList>
                </div>
                <div class="col-md-3 form-group">
                    <label>Link hình ảnh (hoặc upload bên cạnh)</label>
                    <asp:TextBox ID="txtHinhAnh" runat="server" CssClass="form-control" placeholder="/images/xe/..." />
                </div>
                <div class="col-md-3 form-group">
                    <label>Upload ảnh từ máy</label>
                    <asp:FileUpload ID="fuHinhAnh" runat="server" CssClass="form-control" />
                </div>
            </div>

            <div class="form-group">
                <label>Mô tả tiện nghi</label>
                <asp:TextBox ID="txtMoTa" runat="server" CssClass="form-control" placeholder="Máy lạnh, Wifi, tài xế..." />
            </div>

            <asp:HiddenField ID="hfIsEdit" runat="server" Value="0" />
            <asp:Button ID="btnLuu" runat="server" Text="Thêm xe mới" CssClass="btn btn-primary" OnClick="btnLuu_Click" />
            <asp:Button ID="btnLamMoi" runat="server" Text="Làm mới form" CssClass="btn btn-default" OnClick="btnLamMoi_Click" />
        </div>
    </div>

    <!-- Tìm kiếm -->
    <div class="row" style="margin-bottom: 15px;">
        <div class="col-md-4">
            <asp:TextBox ID="txtTimKiem" runat="server" CssClass="form-control" placeholder="Tìm theo mã xe, tên xe, biển số..." />
        </div>
        <div class="col-md-2">
            <asp:Button ID="btnTim" runat="server" Text="Tìm kiếm" CssClass="btn btn-info" OnClick="btnTim_Click" />
        </div>
    </div>

    <!-- Bảng danh sách xe -->
    <div class="table-responsive">
    <asp:GridView ID="gvXe" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-hover"
        DataKeyNames="MaXe" OnRowCommand="gvXe_RowCommand" EmptyDataText="Không có xe phù hợp với tìm kiếm.">
        <Columns>
            <asp:BoundField DataField="MaXe" HeaderText="Mã xe" />
            <asp:BoundField DataField="TenXe" HeaderText="Tên xe" />
            <asp:BoundField DataField="BienSo" HeaderText="Biển số" />
            <asp:BoundField DataField="TenLoai" HeaderText="Loại xe" />
            <asp:BoundField DataField="GiaThueNgay" HeaderText="Giá/ngày" DataFormatString="{0:N0} đ" />
            <asp:BoundField DataField="TrangThai" HeaderText="Trạng thái" />
            <asp:TemplateField HeaderText="Hình ảnh">
                <ItemTemplate>
                    <img src='<%#: GetImageFullUrl(Eval("HinhAnh") as string) %>' class="vehicle-thumbnail" alt='<%#: Eval("TenXe") %>' loading="lazy"
                         onerror="this.style.display='none'" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Thao tác">
                <ItemTemplate>
                    <asp:Button runat="server" Text="Sửa" CommandName="ChonSua" CommandArgument='<%# Eval("MaXe") %>' CssClass="btn btn-warning btn-xs" />
                    <asp:Button runat="server" Text="Xóa" CommandName="XoaXe" CommandArgument='<%# Eval("MaXe") %>' CssClass="btn btn-danger btn-xs"
                        OnClientClick="return confirm('Bạn chắc chắn muốn xóa xe này?');" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
    </div>
</asp:Content>
