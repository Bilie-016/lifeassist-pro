using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SBSM_GRP_PRJ_WEB.ServiceReference1;

namespace SBSM_GRP_PRJ_WEB
{
    public partial class DeleteProduct : System.Web.UI.Page
    {
        Service1Client sc = new Service1Client();
        protected void Page_Load(object sender, EventArgs e)
        {
            var master = Master as LifeAssist;
            {
                master.getReg.Visible = true;
                master.getLogOut.Visible = true;
                master.getAddProd.Visible = true;
                master.getReportID.Visible = true;
                master.getUpId.Visible = true;
                master.getAbout.Visible = false;
                master.getContactID.Visible = false;
            }
        }

        protected void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            int productId = Convert.ToInt32(txtProdID.Text);

            bool result = sc.DeleteProduct(productId);
            if (result)
            {
                lblMessage.Text = "Product deleted successfully!";
                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Visible = true;
            }
            else
            {
                lblMessage.Text = "No product exists with that ID";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Visible = true;
            }
        }
    }
}