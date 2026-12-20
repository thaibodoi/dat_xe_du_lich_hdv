<%@ Page Title="Đăng nhập Admin" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ViVu.Admin.Login" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row" style="margin-top: 40px;">
        <div class="col-md-4 col-md-offset-4">
            <div class="panel panel-primary">
                <div class="panel-heading">
                    <h3 class="panel-title">Đăng nhập Quản trị Nhà xe</h3>
                </div>
                <div class="panel-body">
                    <div class="form-group">
                        <label>Tên đăng nhập</label>
                        <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" Text="admin" />
                    </div>
                    <div class="form-group">
                        <label>Mật khẩu</label>
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" />
                    </div>
                    <asp:Button ID="btnLogin" runat="server" Text="Đăng nhập" CssClass="btn btn-primary btn-block" OnClick="btnLogin_Click" />
                    <br />
                    <asp:Label ID="lblMessage" runat="server" CssClass="text-danger" />
                    <p class="text-muted small" style="margin-top:10px;">Tài khoản Admin mẫu: <code>admin</code> / <code>123456</code></p>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
