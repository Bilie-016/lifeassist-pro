using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SBSM_GRP_PRJ_WEB.ServiceReference1;

namespace SBSM_GRP_PRJ_WEB
{
    public partial class SingleProduct : System.Web.UI.Page
    {
        Service1Client sc = new Service1Client();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
         
              
                string idParam = Request.QueryString["ID"];

                if (string.IsNullOrEmpty(idParam))
                {
                    Response.Redirect("Home.aspx");
                    return;
                }

                int id = Convert.ToInt32(idParam);
                var prod = sc.GetProduct(id);

                if (prod != null)
                {
                    ProdImage.ImageUrl = prod.Image;
                    Image1.ImageUrl = prod.Image1;
                    Image2.ImageUrl = prod.Image2;
                    Image3.ImageUrl = prod.Image3;
                    lblName.Text = prod.ProdName;
                    lblDescription.Text = prod.ProdDescription;
                    lblPrice.Text = "R" + prod.Price.ToString("F2");

                    LoadReviews(id);
                }
                else
                {
                    Response.Redirect("Home.aspx");
                }
            }
            var master = Master as LifeAssist;
            char type = Convert.ToChar(Session["UserType"]);
            if (type == 'C')
            {
                master.getAbout.Visible = true;
                master.getContactID.Visible = true;
                master.getShopId.Visible = true;
                master.getLogOut.Visible = true;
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
        private void LoadReviews(int productId)
        {
            var reviews = sc.GetProductReviews(productId);
            List<DataProductReview> revList = reviews.ToList();

            if (revList != null && revList.Count > 0)
            {
                var latestReviews = revList.OrderByDescending(r => r.DateReviewed).Take(3).ToList();
                rptReviews.DataSource = latestReviews;
                rptReviews.DataBind();
            }
        }

        protected void btnSeeMore_Click(object sender, EventArgs e)
        {
            string idParam = Request.QueryString["ID"];
            Response.Redirect("AllReviews.aspx?ID=" + idParam);
        }
        protected void btnAddToCart_Click(object sender, EventArgs e)
        {
            int productId = Convert.ToInt32(Request.QueryString["ID"]);
            int quan = Convert.ToInt32(txtQuan.Text);
            Session["Quantity"] = quan;
            int quantity = 1;

            if (Session["loggedUserID"] != null)
            {
                int userId = Convert.ToInt32(Session["loggedUserID"]);
                int verify = sc.AddToCart(userId, productId, quantity);
                if (verify.Equals(1))
                {
                   
                    lblCart.Text = "Product added to cart";
                    lblCart.ForeColor = System.Drawing.Color.Green;
                    lblCart.Visible = true;
                }
                else if(verify.Equals(-1))
                {
                    lblCart.Text = "Product already exists in cart ";
                    lblCart.ForeColor = System.Drawing.Color.Red;
                    lblCart.Visible = true;
                }
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
        }

        protected void DecreaseQuantity(object sender, EventArgs e)
        {
            int currentQuantity = int.Parse(txtQuan.Text);
            if (currentQuantity > 1)
            {
                txtQuan.Text = (currentQuantity - 1).ToString();
            }
        }

        protected void IncreaseQuantity(object sender, EventArgs e)
        {
            int currentQuantity = int.Parse(txtQuan.Text);
            txtQuan.Text = (currentQuantity + 1).ToString();
        }
    }
}