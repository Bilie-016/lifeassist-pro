using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SBSM_GRP_PRJ_WEB.ServiceReference1;

namespace SBSM_GRP_PRJ_WEB
{
    public partial class AddProduct : System.Web.UI.Page
    {
        Service1Client sc = new Service1Client();
        protected void Page_Load(object sender, EventArgs e)
        {
            var master = Master as LifeAssist;
            {
                master.getReg.Visible = true;
                master.getLogOut.Visible = true;
                master.getDelProd.Visible = true;
                master.getUpId.Visible = true;
                master.getReportID.Visible = true;
                master.getAbout.Visible = false;
                master.getContactID.Visible = false;
            }
        }

        protected void btnAddProduct_Click(object sender, EventArgs e)
        {
            DataProduct newProduct = new DataProduct
            {
                ProdName = txtProdName.Text,
                ProdDescription = txtDescription.Text,
                Price = Convert.ToDecimal(txtPrice.Text),
                Image = txtImage.Text,
                Category = txtCategory.Text,
                Quantity = Convert.ToInt32(txtQuantity.Text)
            };
            bool result = sc.AddProduct(newProduct);
            if (result)
            {
                lblMessage.Text = "Product added successfully!";
                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Visible = true;
            }
            else
            {
                lblMessage.Text = "Failed to add product.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Visible = true;
            }
        }
    }
}