<%@ Page Title="Tổng quan Quản trị" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="APPQLSV._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header">
        <h2>Tổng quan Hệ thống Thuê xe du lịch</h2>
        <p class="text-muted">Dữ liệu thống kê được gọi trực tiếp từ dịch vụ <code>ThueXeAPI</code> qua HTTP/JSON.</p>
    </div>

    <asp:Label ID="lblError" runat="server" CssClass="text-danger" />

    <div class="row">
        <div class="col-md-3">
            <div class="panel panel-primary">
                <div class="panel-heading">Tổng số xe</div>
                <div class="panel-body"><h3><asp:Label ID="lblTongXe" runat="server" Text="0" /></h3></div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="panel panel-success">
                <div class="panel-heading">Xe sẵn sàng</div>
                <div class="panel-body"><h3><asp:Label ID="lblXeSanSang" runat="server" Text="0" /></h3></div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="panel panel-warning">
                <div class="panel-heading">Đơn chờ duyệt</div>
                <div class="panel-body"><h3><asp:Label ID="lblDonChoDuyet" runat="server" Text="0" /></h3></div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="panel panel-info">
                <div class="panel-heading">Doanh thu (VNĐ)</div>
                <div class="panel-body"><h3><asp:Label ID="lblDoanhThu" runat="server" Text="0" /></h3></div>
            </div>
        </div>
    </div>

    <div class="row">
        <div class="col-md-8">
            <h4>Thống kê số lượng xe theo loại</h4>
            <asp:GridView ID="gvLoaiXe" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-striped">
                <Columns>
                    <asp:BoundField DataField="MaLoai" HeaderText="Mã loại" />
                    <asp:BoundField DataField="TenLoai" HeaderText="Tên loại xe" />
                    <asp:BoundField DataField="SoCho" HeaderText="Số chỗ" />
                    <asp:BoundField DataField="SoLuongXe" HeaderText="Số lượng xe" />
                </Columns>
            </asp:GridView>
        </div>
        <div class="col-md-4">
            <h4>Thao tác nhanh</h4>
            <div class="list-group">
                <a runat="server" href="~/QuanLyXe.aspx" class="list-group-item">Quản lý danh sách Xe du lịch &raquo;</a>
                <a runat="server" href="~/QuanLyDonThue.aspx" class="list-group-item">Duyệt đơn đặt thuê xe &raquo;</a>
            </div>
        </div>
    </div>
</asp:Content>
