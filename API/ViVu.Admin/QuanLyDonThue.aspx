<%@ Page Title="Quản lý Đơn thuê xe" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="QuanLyDonThue.aspx.cs" Inherits="ViVu.Admin.QuanLyDonThue" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header">
        <h2>Quản lý đơn thuê xe</h2>
    </div>

    <asp:Label ID="lblThongBao" runat="server" CssClass="alert alert-info" Visible="false" style="display:block;" />

    <div class="row" style="margin-bottom: 15px;">
        <div class="col-md-3">
            <asp:DropDownList ID="ddlLocTrangThai" runat="server" CssClass="form-control">
                <asp:ListItem Text="-- Tất cả trạng thái --" Value="" />
                <asp:ListItem Text="Chờ duyệt" Value="ChoDuyet" />
                <asp:ListItem Text="Đã duyệt" Value="DaDuyet" />
                <asp:ListItem Text="Đang thuê" Value="DangThue" />
                <asp:ListItem Text="Hoàn thành" Value="HoanThanh" />
                <asp:ListItem Text="Đã hủy" Value="DaHuy" />
            </asp:DropDownList>
        </div>
        <div class="col-md-2">
            <asp:Button ID="btnLoc" runat="server" Text="Lọc đơn" CssClass="btn btn-primary" OnClick="btnLoc_Click" />
        </div>
    </div>

    <div class="table-responsive">
    <asp:GridView ID="gvDonThue" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-striped"
        EmptyDataText="Không có đơn thuê phù hợp với bộ lọc."
        OnRowCommand="gvDonThue_RowCommand">
        <Columns>
            <asp:BoundField DataField="MaDon" HeaderText="Mã đơn" />
            <asp:BoundField DataField="TenKhachHang" HeaderText="Khách hàng" />
            <asp:BoundField DataField="SoDienThoai" HeaderText="SĐT" />
            <asp:BoundField DataField="TenXe" HeaderText="Xe thuê" />
            <asp:BoundField DataField="BienSo" HeaderText="Biển số" />
            <asp:BoundField DataField="NgayNhan" HeaderText="Ngày nhận" DataFormatString="{0:dd/MM/yyyy}" />
            <asp:BoundField DataField="NgayTra" HeaderText="Ngày trả" DataFormatString="{0:dd/MM/yyyy}" />
            <asp:BoundField DataField="TongTien" HeaderText="Tổng tiền" DataFormatString="{0:N0} đ" />
            <asp:TemplateField HeaderText="Hành trình" ItemStyle-CssClass="order-itinerary">
                <ItemTemplate>
                    <div><strong>Đón</strong> <%#: Eval("DiaDiemDon") %></div>
                    <asp:PlaceHolder runat="server" Visible='<%# !string.IsNullOrWhiteSpace(Convert.ToString(Eval("DiaDiemDen"))) %>'>
                        <div><strong>Đến</strong> <%#: Eval("DiaDiemDen") %></div>
                    </asp:PlaceHolder>
                    <asp:PlaceHolder runat="server" Visible='<%# Eval("GioDon") != null || Eval("SoKhach") != null %>'>
                        <div><%#: GetPickupSummary(Eval("GioDon"), Eval("SoKhach")) %></div>
                    </asp:PlaceHolder>
                    <asp:PlaceHolder runat="server" Visible='<%# !string.IsNullOrWhiteSpace(Convert.ToString(Eval("GhiChu"))) %>'>
                        <div class="text-muted"><strong>Ghi chú</strong> <%#: Eval("GhiChu") %></div>
                    </asp:PlaceHolder>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Trạng thái">
                <ItemTemplate><%#: GetStatusLabel(Eval("TrangThaiDon")) %></ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Xử lý đơn" ItemStyle-CssClass="order-actions">
                <ItemTemplate>
                    <asp:Button runat="server" Text="Duyệt" CommandName="SetStatus" CommandArgument='<%# Eval("MaDon") + "|DaDuyet" %>'
                        CssClass="btn btn-primary btn-xs" Visible='<%# Convert.ToString(Eval("TrangThaiDon")) == "ChoDuyet" %>' />
                    <asp:Button runat="server" Text="Giao xe" CommandName="SetStatus" CommandArgument='<%# Eval("MaDon") + "|DangThue" %>'
                        CssClass="btn btn-info btn-xs" Visible='<%# Convert.ToString(Eval("TrangThaiDon")) == "DaDuyet" %>' />
                    <asp:Button runat="server" Text="Hoàn thành" CommandName="SetStatus" CommandArgument='<%# Eval("MaDon") + "|HoanThanh" %>'
                        CssClass="btn btn-success btn-xs" Visible='<%# Convert.ToString(Eval("TrangThaiDon")) == "DangThue" %>' />
                    <asp:Button runat="server" Text="Hủy" CommandName="SetStatus" CommandArgument='<%# Eval("MaDon") + "|DaHuy" %>'
                        CssClass="btn btn-danger btn-xs"
                        Visible='<%# Convert.ToString(Eval("TrangThaiDon")) == "ChoDuyet" || Convert.ToString(Eval("TrangThaiDon")) == "DaDuyet" %>'
                        OnClientClick="return confirm('Xác nhận hủy đơn thuê xe này?');" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
    </div>
</asp:Content>
