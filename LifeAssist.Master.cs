using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace SBSM_GRP_PRJ_WEB
{
    public partial class LifeAssist : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        public HtmlControl getHome
        {
            get { return HomeID; }
        }
        public HtmlControl getAbout
        {
            get { return AboutID; }
        }
        public HtmlControl getReg
        {
            get { return RegID; }
        }
        public HtmlControl getLogIn
        {
            get { return LogInID; }
        }
        public HtmlControl getLogOut
        {
            get { return LogOutID; }
        }
        public HtmlControl getShopId
        {
            get { return ShopID; }
        }
        public HtmlControl getAddProd
        {
            get { return AddProdID; }
        }
        public HtmlControl getDelProd
        {
            get { return DelProdID; }
        }
        public HtmlControl getUpId
        {
            get { return EditProdID; }
        }
        public HtmlControl getCartId
        {
            get { return CartID; }
        }
        public HtmlControl getSearchID
        {
            get { return CartID; }
        }
        public HtmlControl getPersonID
        {
            get { return PersonID; }
        }
        public HtmlControl getContactID
        {
            get { return ContactID; }
        }
        public HtmlControl getReportID
        {
            get { return ReportID; }
        }
    }
}