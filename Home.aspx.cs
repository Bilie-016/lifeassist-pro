using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SBSM_GRP_PRJ_WEB
{
    public partial class Home : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var master = Master as LifeAssist;
            char type = Convert.ToChar(Session["UserType"]);
            if (type == 'C')
            {
                master.getLogOut.Visible = true;
                master.getAbout.Visible = true;
                master.getContactID.Visible = true;
                master.getShopId.Visible = true;
               
           
            }
            else if (type == 'M')
            {
                master.getAddProd.Visible = true;
                master.getDelProd.Visible = true;
                master.getUpId.Visible = true;
                master.getLogOut.Visible = true;
            }
            else
            {
                master.getAbout.Visible = true;
                master.getContactID.Visible = true;
                master.getShopId.Visible = true;
                master.getReg.Visible = true;
                master.getLogIn.Visible = true;
            }
        }

    }
}