<%@ Page Title="Đăng nhập quản trị" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ViVu.Admin.Login" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <section class="admin-sign-in" aria-labelledby="signInTitle">
        <div class="admin-sign-in-header">
            <span class="admin-sign-in-brand" aria-hidden="true">V</span>
            <h1 id="signInTitle">Đăng nhập quản trị</h1>
            <p>Quản lý đội xe và đơn thuê ViVu.</p>
        </div>
        <asp:Panel runat="server" DefaultButton="btnLogin">
            <div class="form-group">
                <asp:Label runat="server" AssociatedControlID="txtUsername" Text="Tên đăng nhập" />
                <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" autocomplete="username" required="required" />
            </div>
            <div class="form-group">
                <asp:Label runat="server" AssociatedControlID="txtPassword" Text="Mật khẩu" />
                <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" autocomplete="current-password" required="required" />
            </div>
            <asp:Button ID="btnLogin" runat="server" Text="Đăng nhập" CssClass="btn btn-primary btn-block" OnClick="btnLogin_Click" />
            <asp:Label ID="lblMessage" runat="server" CssClass="text-danger admin-sign-in-error" role="alert" />
        </asp:Panel>
    </section>
</asp:Content>
