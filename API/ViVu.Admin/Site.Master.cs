using System;
using System.Web.UI;

namespace ViVu.Admin
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string hoTen = Session["HoTen"] as string;
            bool isLoggedIn = !string.IsNullOrEmpty(Session["Token"] as string);
            lblAdminName.Text = isLoggedIn ? ("Xin chào, " + hoTen) : "";
            AdminNavigation.Visible = isLoggedIn;
            lnkLogout.Visible = isLoggedIn;
            lnkLogin.Visible = !isLoggedIn;
        }

        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("~/Login.aspx");
        }
    }
}
