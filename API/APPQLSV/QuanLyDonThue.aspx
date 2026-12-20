<%@ Page Title="Quản lý Đơn thuê xe" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="QuanLyDonThue.aspx.cs" Inherits="APPQLSV.QuanLyDonThue" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header">
        <h2>Quản lý Đơn đặt thuê xe</h2>
    </div>

    <asp:Label ID="lblThongBao" runat="server" CssClass="alert alert-info" Visible="false" style="display:block;" />

    <div class="row" style="margin-bottom: 15px;">
        <div class="col-md-3">
            <asp:DropDownList ID="ddlLocTrangThai" runat="server" CssClass="form-control">
                <asp:ListItem Text="-- Tất cả trạng thái --" Value="" />
                <asp:ListItem Text="Chờ duyệt (ChoDuyet)" Value="ChoDuyet" />
                <asp:ListItem Text="Đã duyệt (DaDuyet)" Value="DaDuyet" />
                <asp:ListItem Text="Đang thuê (DangThue)" Value="DangThue" />
                <asp:ListItem Text="Hoàn thành (HoanThanh)" Value="HoanThanh" />
                <asp:ListItem Text="Đã hủy (DaHuy)" Value="DaHuy" />
            </asp:DropDownList>
        </div>
        <div class="col-md-2">
            <asp:Button ID="btnLoc" runat="server" Text="Lọc đơn" CssClass="btn btn-primary" OnClick="btnLoc_Click" />
        </div>
    </div>

    <asp:GridView ID="gvDonThue" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-striped"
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
            <asp:BoundField DataField="DiaDiemDon" HeaderText="Điểm đón" />
            <asp:BoundField DataField="TrangThaiDon" HeaderText="Trạng thái" />
            <asp:TemplateField HeaderText="Xử lý đơn">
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
</asp:Content>
