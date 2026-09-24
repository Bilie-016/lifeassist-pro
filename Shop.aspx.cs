using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SBSM_GRP_PRJ_WEB.ServiceReference1;

namespace SBSM_GRP_PRJ_WEB
{
    public partial class Shop : System.Web.UI.Page
    {
        Service1Client sc = new Service1Client();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["AddID"] != null)
                {
                    AddToWishlist(int.Parse(Request.QueryString["AddID"]));
                }
                if (Request.QueryString["RemoveID"] != null)
                {
                    RemoveFromWishlist(int.Parse(Request.QueryString["RemoveID"]));
                }
                if (Request.QueryString["AddToCartID"] != null)
                {
                    AddToCart(int.Parse(Request.QueryString["AddToCartID"]));
                }
                DisplayProducts();
                DisplayWishlist();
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
        private void DisplayProducts()
        {
            DataProduct[] products = sc.GetProducts();
            List<DataProduct> ProdList = products.ToList();
            string All = "";

            if (ProdList != null)
            {

                foreach (DataProduct p in ProdList)
                {
                    string productDisplay = "<div class=\"col-md-4 product\" data-category=\"" + p.Category + "\">";
                    productDisplay += "<div class=\"card mb-4 product-wap rounded-0\">";
                    productDisplay += "<div class=\"card rounded-0\">";
                    productDisplay += "<a href='SingleProduct.aspx?ID=" + p.P_ID + "'>";
                    productDisplay += "<img class=\"card-img rounded-0 img-fluid\" src=\"" + p.Image + "\" style=\"width: 300px; height: 300px;  object-fit: contain;\">";
                    productDisplay += "</a>";
                    productDisplay += "<div class=\"card-img-overlay rounded-0 product-overlay d-flex align-items-center justify-content-center\">";
                    productDisplay += "<ul class=\"list-unstyled\">";
                    productDisplay += "<li><a class=\"btn btn-success text-white\" href=\"Shop.aspx?AddID=" + p.P_ID + "\"><i class=\"far fa-heart\"></i></a></li>";
                    productDisplay += "<li><a class=\"btn btn-success text-white mt-2\" href=\"SingleProduct.aspx?ID=" + p.P_ID + "\"><i class=\"far fa-eye\"></i></a></li>";
                    productDisplay += "<li><a class=\"btn btn-success text-white mt-2\" href=\"Shop.aspx?AddToCartID=" + p.P_ID + "\"><i class=\"fas fa-cart-plus\"></i></a></li>";
                    productDisplay += "</ul>";
                    productDisplay += "</div>";
                    productDisplay += "</div>";
                    productDisplay += "<div class=\"card-body\">";
                    productDisplay += "<a href=\"SingleProduct.aspx?ID=" + p.P_ID + "\" class=\"h3 text-decoration-none\">" + p.ProdName + "</a>";
                    productDisplay += "<ul class=\"w-100 list-unstyled d-flex justify-content-center mb-0\">";
                    productDisplay += "<li class=\"pt-2\">";
                    productDisplay += "<span class=\"product-color-dot color-dot-red float-left rounded-circle ml-1\"></span>";
                    productDisplay += "<span class=\"product-color-dot color-dot-blue float-left rounded-circle ml-1\"></span>";
                    productDisplay += "<span class=\"product-color-dot color-dot-black float-left rounded-circle ml-1\"></span>";
                    productDisplay += "<span class=\"product-color-dot color-dot-light float-left rounded-circle ml-1\"></span>";
                    productDisplay += "<span class=\"product-color-dot color-dot-green float-left rounded-circle ml-1\"></span>";
                    productDisplay += "</li>";
                    productDisplay += "</ul>";
                    productDisplay += "<ul class=\"list-unstyled d-flex justify-content-center mb-1\">";
                    productDisplay += "<li>";
                    productDisplay += "<i class=\"text-warning fa fa-star\"></i>";
                    productDisplay += "<i class=\"text-warning fa fa-star\"></i>";
                    productDisplay += "<i class=\"text-warning fa fa-star\"></i>";
                    productDisplay += "<i class=\"text-warning fa fa-star\"></i>";
                    productDisplay += "<i class=\"text-muted fa fa-star\"></i>";
                    productDisplay += "</li>";
                    productDisplay += "</ul>";
                    productDisplay += "<p class=\"text-center mb-0\">R" + p.Price.ToString("F2") + "</p>";
                    productDisplay += "</div>";
                    productDisplay += "</div>";
                    productDisplay += "</div>";

                    All += productDisplay;
                }
                AllDisplay.InnerHtml = All;
            }

        }
        private void AddToCart(int productId)
        {
            int userId = Convert.ToInt32(Session["loggedUserID"]);
            int quantity = 1;

            if (Session["loggedUserID"] != null)
            {
                sc.AddToCart(userId, productId, quantity);
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
        }
        private void AddToWishlist(int productId)
        {
            List<int> wishlist = Session["Wishlist"] as List<int>;

            if (wishlist == null)
            {
                wishlist = new List<int>();
            }

            if (!wishlist.Contains(productId))
            {
                wishlist.Add(productId);
            }
            Session["Wishlist"] = wishlist;
        }
        private void RemoveFromWishlist(int productId)
        {
            List<int> wishlist = Session["Wishlist"] as List<int>;

            if (wishlist != null && wishlist.Contains(productId))
            {
                wishlist.Remove(productId);
            }
            Session["Wishlist"] = wishlist;
        }
        private void DisplayWishlist()
        {
            List<int> wishlist = Session["Wishlist"] as List<int>;

            string wishlistDisplay = "";

            if (wishlist != null && wishlist.Count > 0)
            {
                foreach (int productId in wishlist)
                {
                    DataProduct p = sc.GetProduct(productId);

                    if (p != null)
                    {
                        string productDisplay = "<div class=\"col-md-4 product\" data-category=\"" + p.Category + "\">";
                        productDisplay += "<div class=\"card mb-4 product-wap rounded-0\">";
                        productDisplay += "<div class=\"card rounded-0\">";
                        productDisplay += "<a href='SingleProduct.aspx?ID=" + p.P_ID + "'>";
                        productDisplay += "<img class=\"card-img rounded-0 img-fluid\" src=\"" + p.Image + "\" style=\"width: 300px; height: 300px;  object-fit: contain;\">";
                        productDisplay += "</a>";
                        productDisplay += "<div class=\"card-img-overlay rounded-0 product-overlay d-flex align-items-center justify-content-center\">";
                        productDisplay += "<ul class=\"list-unstyled\">";
                        productDisplay += "<li><a class=\"btn btn-success text-white\" href=\"Shop.aspx?RemoveID=" + p.P_ID + "\"><i class=\"far fa-window-close\"></i></a></li>";
                        productDisplay += "<li><a class=\"btn btn-success text-white mt-2\" href=\"SingleProduct.aspx?ID=" + p.P_ID + "\"><i class=\"far fa-eye\"></i></a></li>";
                        productDisplay += "<li><a class=\"btn btn-success text-white mt-2\" href=\"Shop.aspx?AddToCartID=" + p.P_ID + "\"><i class=\"fas fa-cart-plus\"></i></a></li>";
                        productDisplay += "</ul>";
                        productDisplay += "</div>";
                        productDisplay += "</div>";
                        productDisplay += "<div class=\"card-body\">";
                        productDisplay += "<a href=\"SingleProduct.aspx?ID=" + p.P_ID + "\" class=\"h3 text-decoration-none\">" + p.ProdName + "</a>";
                        productDisplay += "<ul class=\"w-100 list-unstyled d-flex justify-content-center mb-0\">";
                        productDisplay += "<li class=\"pt-2\">";
                        productDisplay += "<span class=\"product-color-dot color-dot-red float-left rounded-circle ml-1\"></span>";
                        productDisplay += "<span class=\"product-color-dot color-dot-blue float-left rounded-circle ml-1\"></span>";
                        productDisplay += "<span class=\"product-color-dot color-dot-black float-left rounded-circle ml-1\"></span>";
                        productDisplay += "<span class=\"product-color-dot color-dot-light float-left rounded-circle ml-1\"></span>";
                        productDisplay += "<span class=\"product-color-dot color-dot-green float-left rounded-circle ml-1\"></span>";
                        productDisplay += "</li>";
                        productDisplay += "</ul>";
                        productDisplay += "<ul class=\"list-unstyled d-flex justify-content-center mb-1\">";
                        productDisplay += "<li>";
                        productDisplay += "<i class=\"text-warning fa fa-star\"></i>";
                        productDisplay += "<i class=\"text-warning fa fa-star\"></i>";
                        productDisplay += "<i class=\"text-warning fa fa-star\"></i>";
                        productDisplay += "<i class=\"text-warning fa fa-star\"></i>";
                        productDisplay += "<i class=\"text-muted fa fa-star\"></i>";
                        productDisplay += "</li>";
                        productDisplay += "</ul>";
                        productDisplay += "<p class=\"text-center mb-0\">R" + p.Price.ToString("F2") + "</p>";
                        productDisplay += "</div>";
                        productDisplay += "</div>";
                        productDisplay += "</div>";
                        wishlistDisplay += productDisplay;
                    }
                }
            }

            WishlistProducts.InnerHtml = wishlistDisplay;
        }
    }
}
                                
                                    
                                    
                                        
                                        
                                        
                                        
                                        
                                    
                                
                                
                                    
                                        
                                        
                                        
                                        
                                        
                                    
                                
                                
                            
                        
                    