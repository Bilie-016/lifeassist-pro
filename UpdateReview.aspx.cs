using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SBSM_GRP_PRJ_WEB.ServiceReference1;

namespace SBSM_GRP_PRJ_WEB
{
    public partial class UpdateReview : System.Web.UI.Page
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

                if (Session["loggedUserID"] == null)
                {
                    Response.Redirect("Login.aspx");
                    return;
                }

                int userId = Convert.ToInt32(Session["loggedUserID"]);

                var review = sc.GetReview(userId, productId);
                if (review != null)
                {
                    txtReviewText.Text = review.ReviewText;
                    ddlRating.SelectedValue = review.Rating.ToString();
                }
                else
                {
                    lblNote.Text = "No review found to update.";
                    lblNote.ForeColor = System.Drawing.Color.Red;
                    lblNote.Visible = true;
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

        protected void btnUpdateReview_Click(object sender, EventArgs e)
        {
            if (Session["loggedUserID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            int userId = Convert.ToInt32(Session["loggedUserID"]);
            int productId = Convert.ToInt32(Request.QueryString["ID"]);

            var review = new DataProductReview()
            {
                UserID = userId,
                ProdID = productId,
                Rating = int.Parse(ddlRating.SelectedValue),
                ReviewText = txtReviewText.Text,
                DateReviewed = DateTime.Now
            };

            if (sc.UpdateReview(review))
            {
                lblNote.Text = "Review updated successfully!";
                lblNote.ForeColor = System.Drawing.Color.Green;
                lblNote.Visible = true;
            }
            else
            {
                lblNote.Text = "Failed to update review.";
                lblNote.ForeColor = System.Drawing.Color.Red;
                lblNote.Visible = true;
            }
        
        }
    }
}