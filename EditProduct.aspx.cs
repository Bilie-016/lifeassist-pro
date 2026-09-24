using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SBSM_GRP_PRJ_WEB.ServiceReference1;

namespace SBSM_GRP_PRJ_WEB
{
    public partial class EditProduct : System.Web.UI.Page
    {
        Service1Client sc = new Service1Client();
        protected void Page_Load(object sender, EventArgs e)
        {
            var master = Master as LifeAssist;
            {
                master.getReg.Visible = true;
                master.getLogOut.Visible = true;
                master.getAddProd.Visible = true;
                master.getDelProd.Visible = true;
                master.getReportID.Visible = true;
                master.getAbout.Visible = false;
                master.getContactID.Visible = false;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            int productId = int.Parse(txtProductID.Text);
            var product = sc.GetProduct(productId);
            if (product != null)
            {
                txtProdName.Text = product.ProdName;
                txtDescription.Text = product.ProdDescription;
                txtPrice.Text = product.Price.ToString("F2");
                txtImage.Text = product.Image;
                txtCategory.Text = product.Category;
                txtQuantity.Text = product.Quantity.ToString();
            }
            else
            {
                lblMessage.Text = "Product not found";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Visible = true;
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            DataProduct updatedProduct = new DataProduct
            {
                ProdName = txtProdName.Text,
                ProdDescription = txtDescription.Text,
                Price = Convert.ToDecimal(txtPrice.Text),
                Image = txtImage.Text,
                Category = txtCategory.Text,
                Quantity = Convert.ToInt32(txtQuantity.Text)
            };

            bool result = sc.UpdateProduct(updatedProduct);
            if (result)
            {
                lblNote.Text = "Product updated successfully!";
                lblNote.ForeColor = System.Drawing.Color.Green;
                lblNote.Visible = true;
            }
            else
            {
                lblNote.Text = "Failed to update product.";
                lblNote.ForeColor = System.Drawing.Color.Red;
                lblNote.Visible = true;
            }
        }
    }
}