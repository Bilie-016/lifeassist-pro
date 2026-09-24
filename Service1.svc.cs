using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace SBSM_GRP_PRJ
{
    public class Service1 : IService1
    {
        private SBSMDataContext db = new SBSMDataContext();

        public bool Register(DataUser user)
        {
            

            var userEntity = MapToUserEntity(user);
            var userindatabase = (from p in db.Users
                                  where p.Email == userEntity.Email
                                  select p).FirstOrDefault();
            if (userindatabase == null)
            {
                db.Users.InsertOnSubmit(userEntity);
                try
                {
                    db.SubmitChanges();
                    return true;
                }
                catch (Exception ex)
                {
                    ex.GetBaseException();
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        public bool CompletePurchase(int userId, int productId, int quantity)
        {
            var product = db.Products.SingleOrDefault(p => p.P_ID == productId);

            if (product == null)
            {
                throw new Exception("Product not found.");
            }
            if (product.Quantity < quantity)
            {
                throw new Exception("Not enough stock available.");
            }
            decimal pPrice = product.Price * quantity;
            decimal vatPrice = 0.15m * pPrice;
            decimal totalPrice = pPrice + vatPrice;

            Sale sale = new Sale
            {
                UserID = userId,
                ProductID = productId,
                Quantity = quantity,
                SalePrice = totalPrice,
                DateSold = DateTime.Now
            };

            db.Sales.InsertOnSubmit(sale);

            try
            {
                db.SubmitChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error completing purchase: " + ex.Message);
            }

            return true; 
        }
        public DataUser Login(string email, string password)
        {
            var userEntity = db.Users
                               .FirstOrDefault(u => u.Email == email && u.Password == password);
            return userEntity != null ? MapToDataUser(userEntity) : null;
        }

        public List<DataProduct> GetProducts()
        {
            return db.Products
                     .Where(p => p.Quantity > 0)
                     .Select(MapToDataProduct)
                     .ToList();
        }

        public DataProduct GetProduct(int id)
        {
            var prod = db.Products
                         .FirstOrDefault(p => p.P_ID == id);
            return prod != null ? MapToDataProduct(prod) : null;
        }

        public string GetUserName(int userId)
        {
            var user = db.Users.FirstOrDefault(u => u.U_ID == userId);

            if (user != null)
            {
                return user.Name;

            }
            else
            {
                return null;
            }
        }
        public bool AddProduct(DataProduct product)
        {
            var productEntity = MapToProductEntity(product);
            db.Products.InsertOnSubmit(productEntity);
            try
            {
                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                ex.GetBaseException();
                return false;
            }
        }

        public bool UpdateProduct(DataProduct updatedProduct)
        {
            try
            {
                var product = db.Products
                                .FirstOrDefault(p => p.P_ID == updatedProduct.P_ID);
                if (product != null)
                {
                    product.ProdName = updatedProduct.ProdName;
                    product.ProdDescription = updatedProduct.ProdDescription;
                    product.Price = updatedProduct.Price;
                    product.Image = updatedProduct.Image;
                    product.Category = updatedProduct.Category;
                    product.Quantity = updatedProduct.Quantity;
                    db.SubmitChanges();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                ex.GetBaseException();
                return false;
            }
        }

        public bool DeleteProduct(int productId)
        {
            try
            {
                var product = db.Products
                                .FirstOrDefault(p => p.P_ID == productId);
                if (product != null)
                {
                    db.Products.DeleteOnSubmit(product);
                    db.SubmitChanges();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                ex.GetBaseException();
                return false;
            }
        }

        public CartItem[] GetCartItems(int userId)
        {
            List<CartItem> cartItems = new List<CartItem>();

            foreach (var c in db.ShoppingCarts)
            {
                if (c.UserID == userId)
                {
                    foreach (var p in db.Products)
                    {
                        if (p.P_ID == c.ProductID)
                        {
                            CartItem item = new CartItem
                            {
                                CartID = c.CartID,
                                ProductName = p.ProdName,
                                ProductID = c.ProductID,
                                Price = c.Price,
                                Quantity = c.Quantity,
                                Total = c.Price * c.Quantity,
                                ImageUrl = p.Image
                            };
                            cartItems.Add(item);
                            break;
                        }
                    }
                }
            }

            return cartItems.ToArray();
        }


        public int AddToCart(int userId, int productId, int quantity)
        {
            if (CheckExistence(productId))
            {
                var product = GetProduct(productId);
                var cartprod = (from c in db.ShoppingCarts
                                where c.UserID.Equals(userId) && c.ProductID.Equals(productId)
                                select c).FirstOrDefault();
                if (cartprod != null)
                {
                    return -1;
                }
                else
                {
                    var cartItem = new ShoppingCart
                    {
                        UserID = userId,
                        ProductID = productId,
                        Quantity = quantity,
                        Price = product.Price,
                        DateAdded = DateTime.Now
                    };

                    db.ShoppingCarts.InsertOnSubmit(cartItem);
                    try
                    {
                        db.SubmitChanges();
                        return 1;
                    }
                    catch (Exception ex)
                    {
                        ex.GetBaseException();
                        return 0;
                    }
                }  
            }
            else
            {
                return -1;
            }
        }

        public void UpdateCartItem(int cartId, int quantity)
        {
            var cartItem = (from c in db.ShoppingCarts
                            where c.CartID.Equals(cartId)
                            select c).FirstOrDefault();
            if (cartItem != null)
            {
                cartItem.Quantity = quantity;
                try
                {
                    db.SubmitChanges();
                }
                catch (Exception ex)
                {
                    ex.GetBaseException();
                }
            }
        }


        public void RemoveFromCart(int cartId)
        {
            var cartItem = (from c in db.ShoppingCarts
                            where c.CartID.Equals(cartId)
                            select c).FirstOrDefault();
            if (cartItem != null)
            {
                db.ShoppingCarts.DeleteOnSubmit(cartItem);
                try
                {
                    db.SubmitChanges();
                }
                catch (Exception ex)
                {
                    ex.GetBaseException();
                }
            }
        }

        public decimal CalculateTotal(int userId)
        {
            var subtotal = (from c in db.ShoppingCarts
                            where c.UserID.Equals(userId)
                            select c.Price * c.Quantity).Sum();
            var vat = subtotal * 0.15M;
            return subtotal + vat;
        }

        public bool UserHasPurchasedProduct(int userId, int productId)
        {
            return (from c in db.ShoppingCarts
                    where c.UserID.Equals(userId) && c.ProductID.Equals(productId)
                    select c).Any();
        }

        public bool SaveReview(DataProductReview review)
        {
            if (DoesProductExist(review.ProdID) && DoesUserExist(review.UserID))
            {
                var reviewEntity = MapToProductReviewEntity(review);
                db.ProductReviews.InsertOnSubmit(reviewEntity);
                try
                {
                    db.SubmitChanges();
                    return true;
                }
                catch (Exception ex)
                {
                    ex.GetBaseException();
                }
            }
            return false;
        }

        public bool UpdateReview(DataProductReview review)
        {
            var existingReview = (from r in db.ProductReviews
                                  where r.UserID.Equals(review.UserID) && r.ProdID.Equals(review.ProdID)
                                  select r).FirstOrDefault();
            if (existingReview != null)
            {
                existingReview.Rating = review.Rating;
                existingReview.ReviewText = review.ReviewText;
                existingReview.DateReviewed = review.DateReviewed;

                try
                {
                    db.SubmitChanges();
                    return true;
                }
                catch (Exception ex)
                {
                    ex.GetBaseException();
                    return false;
                }
            }
            return false;
        }

        public List<DataProductReview> GetProductReviews(int productId)
        {

            return (from r in db.ProductReviews
                    where r.ProdID.Equals(productId)
                    select r).OrderByDescending(r => r.DateReviewed).Select(MapToDataProductReview).ToList();
        }

        public DataProductReview GetReview(int userId, int productId)
        {
            var review = (from r in db.ProductReviews
                          where r.UserID.Equals(userId) && r.ProdID.Equals(productId)
                          select r).FirstOrDefault();
            if (review != null)
            {
                return MapToDataProductReview(review);
            }
            else
            {
                return null;
            }
        }

        private User MapToUserEntity(DataUser dataUser)
        {
            User user = new User
            {
                U_ID = dataUser.U_ID,
                Name = dataUser.Name,
                Surname = dataUser.Surname,
                Email = dataUser.Email,
                Password = dataUser.Password,
                UserType = dataUser.UserType,
                PhoneNum = dataUser.PhoneNum
            };
            return user;
        }

        private DataUser MapToDataUser(User userEntity)
        {
            DataUser user = new DataUser
            {
                U_ID = userEntity.U_ID,
                Name = userEntity.Name,
                Surname = userEntity.Surname,
                Email = userEntity.Email,
                Password = userEntity.Password,
                UserType = userEntity.UserType,
                PhoneNum = userEntity.PhoneNum
            };
            return user;
        }

        private DataProduct MapToDataProduct(Product product)
        {
            DataProduct dproduct = new DataProduct
            {
                P_ID = product.P_ID,
                ProdName = product.ProdName,
                ProdDescription = product.ProdDescription,
                Image = product.Image,
                Image1 = product.Image1,
                Image2 = product.Image2,
                Image3 = product.Image3,
                Price = product.Price,
                Quantity = product.Quantity,
                Category = product.Category
            };
            return dproduct;
        }

        private Product MapToProductEntity(DataProduct dataProduct)
        {
            Product product = new Product
            {
                P_ID = dataProduct.P_ID,
                ProdName = dataProduct.ProdName,
                ProdDescription = dataProduct.ProdDescription,
                Image = dataProduct.Image,
                Image1 = dataProduct.Image1,
                Image2 = dataProduct.Image2,
                Image3 = dataProduct.Image3,
                Price = dataProduct.Price,
                Quantity = dataProduct.Quantity,
                Category = dataProduct.Category
            };
            return product;
        }
        private ProductReview MapToProductReviewEntity(DataProductReview review)
        {
            ProductReview rev = new ProductReview
            {
                ReviewID = review.ReviewID,
                UserID = review.UserID,
                UserName = GetUserName(review.UserID),
                ProdID = review.ProdID,
                Rating = review.Rating,
                ReviewText = review.ReviewText,
                DateReviewed = review.DateReviewed
            };
            return rev;
        }

        private DataProductReview MapToDataProductReview(ProductReview review)
        {
            DataProductReview dprodrev = new DataProductReview
            {
                ReviewID = review.ReviewID,
                UserID = review.UserID,
                UserName = review.UserName,
                ProdID = review.ProdID,
                Rating = review.Rating,
                ReviewText = review.ReviewText,
                DateReviewed = review.DateReviewed
            };
            return dprodrev;
        }

        private bool DoesProductExist(int productId)
        {
            return (from p in db.Products
                    where p.P_ID.Equals(productId)
                    select p).Any();
        }
        private bool DoesUserExist(int userId)
        {
            return (from u in db.Users
                    where u.U_ID.Equals(userId)
                    select u).Any();
        }
        private bool CheckExistence(int productId)
        {
            bool exists = DoesProductExist(productId);
            return exists;
        }

        public void decreaseQuantity(int id)
        {
            var prod = (from p in db.Products
                        where p.P_ID == id
                        select p).FirstOrDefault();
            if(prod!= null)
            {
                prod.Quantity -= 1;
               
                try
                {
                    db.SubmitChanges();
                   
                }catch(Exception ex)
                {
                    ex.GetBaseException();
                 
                }

            }
            else
            {
                return;
            }
           
        }

        public void ResetOtp(string email, string newpassword)
        {
            var user = (from u in db.Users
                        where u.Email == email
                        select u).FirstOrDefault();
            if(user!= null)
            {
                user.Password = newpassword;
                try
                {
                    db.SubmitChanges();
                }
                catch(Exception ex)
                {
                    ex.GetBaseException();
                }
            }
            else
            {
                return;
            }
        }

        public DataUser getUserbyemail(string email)
        {
            var userEntity = db.Users
                               .FirstOrDefault(u => u.Email == email );
            return userEntity != null ? MapToDataUser(userEntity) : null;
        }
    }
}
