using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace SBSM_GRP_PRJ
{
    [ServiceContract]
    public interface IService1
    {
        [OperationContract]
        bool Register(DataUser user);
       [OperationContract]
        void ResetOtp(string email, string newpassword);


        [OperationContract]
        bool CompletePurchase(int userId, int productId, int quantity);

        [OperationContract]
        DataUser Login(string email, string password);
        [OperationContract]
        DataUser getUserbyemail(string email);

        [OperationContract]
        string GetUserName(int userId);

        [OperationContract]
        List<DataProduct> GetProducts();

        [OperationContract]
        DataProduct GetProduct(int id);

        [OperationContract]
        bool AddProduct(DataProduct product);
        [OperationContract]
        void decreaseQuantity(int id);

        [OperationContract]
        bool UpdateProduct(DataProduct updatedProduct);

        [OperationContract]
        bool DeleteProduct(int productId);

        [OperationContract]
        int AddToCart(int userId, int productId, int quantity);

        [OperationContract]
        void UpdateCartItem(int cartId, int quantity);

        [OperationContract]
        void RemoveFromCart(int cartId);

        [OperationContract]
        decimal CalculateTotal(int userId);

        [OperationContract]
        bool UserHasPurchasedProduct(int userId, int productId);

        [OperationContract]
        bool SaveReview(DataProductReview review);

        [OperationContract]
        bool UpdateReview(DataProductReview review);

        [OperationContract]
        List<DataProductReview> GetProductReviews(int productId);

        [OperationContract]
        DataProductReview GetReview(int userId, int productId);

        [OperationContract]
        CartItem[] GetCartItems(int userId);
    }

    [DataContract]
    public class CartItem
    {
        [DataMember]
        public int CartID { get; set; }

        [DataMember]
        public int ProductID { get; set; }

        [DataMember]
        public string ProductName { get; set; }

        [DataMember]
        public decimal Price { get; set; }

        [DataMember]
        public int Quantity { get; set; }

        [DataMember]
        public decimal Total { get; set; }

        [DataMember]
        public string ImageUrl { get; set; }
    }
    [DataContract]
    public class DataUser
    {
        [DataMember]
        public int U_ID { get; set; }

        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public string Surname { get; set; }

        [DataMember]
        public string Email { get; set; }

        [DataMember]
        public string Password { get; set; }

        [DataMember]
        public char UserType { get; set; }

        [DataMember]
        public string PhoneNum { get; set; }

        [DataMember]
        public DateTime RegistrationDate { get; set; }
    }

    [DataContract]
    public class DataProduct
    {
        [DataMember]
        public int P_ID { get; set; }

        [DataMember]
        public string ProdName { get; set; }

        [DataMember]
        public string ProdDescription { get; set; }

        [DataMember]
        public string Image { get; set; }
        [DataMember]
        public string Image1 { get; set; }
        [DataMember]
        public string Image2 { get; set; }
        [DataMember]
        public string Image3 { get; set; }

        [DataMember]
        public decimal Price { get; set; }

        [DataMember]
        public int Quantity { get; set; }

        [DataMember]
        public string Category { get; set; }
    }

    [DataContract]
    public class DataProductReview
    {
        [DataMember]
        public int ReviewID { get; set; }

        [DataMember]
        public int UserID { get; set; }

        [DataMember]
        public string UserName { get; set; }

        [DataMember]
        public int ProdID { get; set; }

        [DataMember]
        public int Rating { get; set; }

        [DataMember]
        public string ReviewText { get; set; }

        [DataMember]
        public DateTime DateReviewed { get; set; }

    }
}
