using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SBSM_GRP_PRJ_WEB.ServiceReference1;

namespace SBSM_GRP_PRJ_WEB
{
    public partial class AllReviews : System.Web.UI.Page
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

                int productId = Convert.ToInt32(idParam);
                LoadAllReviews(productId);

                var reviews = sc.GetProductReviews(productId);
                rptAllReviews.DataSource = reviews;
                rptAllReviews.DataBind();

                if (Session["loggedUserID"] != null)
                {
                    int userId = Convert.ToInt32(Session["loggedUserID"]);
                    
                    
                    var existingReview = sc.GetReview(userId, productId);
                    if (existingReview != null)
                    {
                        btnUpdateReview.Visible = true;
                    }
                }
            }
            var master = Master as LifeAssist;
            char type = Convert.ToChar(Session["UserType"]);
            if (type == 'C')
            {
                master.getLogOut.Visible = true;
                master.getAbout.Visible = true;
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
       
        private void LoadAllReviews(int productId)
        {
            var reviews = sc.GetProductReviews(productId);
            rptAllReviews.DataSource = reviews;
            rptAllReviews.DataBind();
        }

        protected void btnReviewProduct_Click(object sender, EventArgs e)
        {
            string idParam = Request.QueryString["ID"];
            Response.Redirect("ReviewProduct.aspx?ID=" + idParam);
        }
        protected void btnUpdateRev_Click(object sender, EventArgs e)
        {
            string idParam = Request.QueryString["ID"];
            Response.Redirect("UpdateReview.aspx?ID=" + idParam);
        }
    }
}