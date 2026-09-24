using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SBSM_GRP_PRJ_WEB
{
    public partial class Logout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Session["UserType"] = null;
            Session["Email"] = null;
            Session["loggedUserID"] = null;
            Response.Redirect(Request.UrlReferrer.ToString());
        }
    }
}