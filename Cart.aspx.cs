using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SBSM_GRP_PRJ_WEB.ServiceReference1;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Text;
using System.IO;

namespace SBSM_GRP_PRJ_WEB
{
    public partial class Cart : System.Web.UI.Page
    {
        Service1Client sc = new Service1Client();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DisplayCartItems();
            }
            var master = Master as LifeAssist;
            char type = Convert.ToChar(Session["UserType"]);
            if (type == 'C')
            {
                master.getLogOut.Visible = true;
                master.getAbout.Visible = true;
                master.getShopId.Visible = true;
                master.getContactID.Visible = true;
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

        private void DisplayCartItems()
        {
            int userId = Convert.ToInt32(Session["loggedUserID"]);
            int quantity = Convert.ToInt32(Session["Quantity"]);
            CartItem[] cartItems = sc.GetCartItems(userId);
            foreach(var item in cartItems)
            {
                item.Quantity = quantity;
            }
            rptCartItems.DataSource = cartItems;
            rptCartItems.DataBind();

            decimal subtotal = 0;
            foreach (var item in cartItems)
            {
                subtotal += item.Total;
            }
           
           
            decimal vat = subtotal * 0.15m;
            lblSubtotal.Text = "R" + subtotal.ToString("F2");
            lblVAT.Text = "R" + vat.ToString("F2");
            lblTotal.Text = "R" + (subtotal + vat).ToString("F2");
        }
        protected void UpdateCart_Click(object sender, EventArgs e)
        {
            foreach (RepeaterItem item in rptCartItems.Items)
            {
                int cartId = Convert.ToInt32(((LinkButton)item.FindControl("btnRemove")).CommandArgument);
                int quantity = Convert.ToInt32(((TextBox)item.FindControl("txtQuantity")).Text);
                if (quantity > 0)
                {
                    sc.UpdateCartItem(cartId, quantity);
                }
                else
                {
                    sc.RemoveFromCart(cartId);
                }
            }
            DisplayCartItems();
        }
        protected void btnRemove_Click(object sender, EventArgs e)
        {
            LinkButton btnRemove = (LinkButton)sender;
            int cartId = Convert.ToInt32(btnRemove.CommandArgument);
            sc.RemoveFromCart(cartId);
            DisplayCartItems();
        }

        protected void btnCheckout_Click(object sender, EventArgs e)
        {
                Response.Redirect("Checkout.aspx");
        }
    }
}