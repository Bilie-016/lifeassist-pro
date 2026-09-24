using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SBSM_GRP_PRJ_WEB.ServiceReference1;

namespace SBSM_GRP_PRJ_WEB
{
    public partial class ReviewProduct : System.Web.UI.Page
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
                ViewState["ProductID"] = id;

                LoadExistingReview(id);
            }
            var master = Master as LifeAssist;
           
            master.getLogOut.Visible = true;
            master.getShopId.Visible = true;
        }
        private void LoadExistingReview(int productId)
        {
            int userId = Convert.ToInt32(Session["loggedUserID"]);
            var review = sc.GetReview(userId, productId);

            if (review != null)
            {
                txtReviewText.Text = review.ReviewText;
                ddlRating.SelectedValue = review.Rating.ToString();
            }
        }
       

        protected void btnSubmitReview_Click(object sender, EventArgs e)
        {
            if (Session["loggedUserID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            int productId = Convert.ToInt32(ViewState["ProductID"]);
            int userId = Convert.ToInt32(Session["loggedUserID"]);

            if (!sc.UserHasPurchasedProduct(userId, productId))
            {
                lblNote.Text = "You can only review products you have purchased.";
                lblNote.ForeColor = System.Drawing.Color.Red;
                lblNote.Visible = true;
                return;
            }

            var review = new DataProductReview()
            {
                UserID = userId,
                ProdID = productId,
                Rating = int.Parse(ddlRating.SelectedValue),
                ReviewText = txtReviewText.Text,
                DateReviewed = DateTime.Now
            };

            if ((sc.GetReview(userId, productId) == null))
            {
                if (sc.SaveReview(review))
                {
                    lblNote.Text = "Review submitted successfully";
                    lblNote.ForeColor = System.Drawing.Color.Green;
                    lblNote.Visible = true;
                }
            }
            else
            {
                lblNote.Text = "Review exists. You can update it down below";
                lblNote.ForeColor = System.Drawing.Color.Red;
                lblNote.Visible = true;
            }

        }
    }
}