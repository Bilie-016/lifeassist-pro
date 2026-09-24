using System;
using System.Linq;
using System.Web.UI.WebControls;
using SBSM_GRP_PRJ_WEB.ServiceReference1;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;

namespace SBSM_GRP_PRJ_WEB
{
    public partial class Checkout : System.Web.UI.Page
    {
        Service1Client sc = new Service1Client();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DisplayOrderDetails();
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

        private void DisplayOrderDetails()
        {
            int userId = Convert.ToInt32(Session["loggedUserID"]);
            CartItem[] cartItems = sc.GetCartItems(userId);
            //Offer a discount if quantity is more than 4
            decimal dicP = 0;
            decimal totaldic = 0;
            foreach(CartItem c in cartItems)
            {
                if(c.Quantity > 4)
                {
                     dicP = c.Total / 10;
                    c.Total = c.Total - dicP;
                    totaldic += dicP;
                }
                else { c.Total = c.Total; }
                 
            }
            rptOrderDetails.DataSource = cartItems;
            rptOrderDetails.DataBind();
            decimal subtotal = cartItems.Sum(item => item.Total);
            decimal shippingfee = 0;
            if (subtotal > 5000)
            {
                shippingfee = 0;
            }
            else
            {
                shippingfee = subtotal / 4; 
            }
                if( totaldic > 0)
            {
                discount.Visible = true;
                discount.Text = totaldic.ToString("F2");
            }
            else
            {
                discount.Visible = true;
                discount.Text = "0" ;
            }
                lblSubtotal.Text = (subtotal-totaldic).ToString("F2");
                fee.InnerText = "R" + shippingfee.ToString("F2");
                lblTotal.Text = (subtotal + shippingfee).ToString("F2");
            
           
        }

        protected void PlaceOrder_Click(object sender, EventArgs e)
        {
            int userId = Convert.ToInt32(Session["loggedUserID"]);
            CartItem[] cartItems = sc.GetCartItems(userId);
           
            GenerateInvoice(userId, cartItems);

            foreach (var item in cartItems)
            {
                sc.CompletePurchase(userId, item.ProductID,item.Quantity);

                sc.RemoveFromCart(item.CartID);

                for (int i = 0; i < item.Quantity; i++) {
                    sc.decreaseQuantity(item.ProductID);
                }
            }
            

            Response.Redirect("Invoice.aspx");
        }


        
       private void GenerateInvoice(int userId, CartItem[] cartItems)
        {
            // Create PDF document
            Document doc = new Document(PageSize.A4, 50f, 50f, 50f, 50f);
            string filePath = Server.MapPath("~/Invoices/Invoice_" + userId + "_" + DateTime.Now.Ticks + ".pdf");
            PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
            doc.Open();

           

            Paragraph title = new Paragraph("Invoice", new Font(Font.FontFamily.HELVETICA, 24, Font.BOLD));
            title.Alignment = Element.ALIGN_CENTER;
            doc.Add(title);

            doc.Add(new Paragraph("Invoice"));

            // Add User and Invoice Information
            PdfPTable userTable = new PdfPTable(2);
            userTable.SpacingBefore = 20f;
            userTable.DefaultCell.Border = PdfPCell.NO_BORDER;

            userTable.AddCell(new Phrase("User ID:", new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD)));
            userTable.AddCell(userId.ToString());

            userTable.AddCell(new Phrase("Date:", new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD)));
            userTable.AddCell(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            doc.Add(userTable);
            doc.Add(new Paragraph(" "));

            // Billing and Shipping Information
            PdfPTable infoTable = new PdfPTable(1);
            infoTable.SpacingBefore = 20f;

            infoTable.AddCell(new Phrase("Billing Information:", new Font(Font.FontFamily.HELVETICA, 14, Font.BOLD)));
            infoTable.AddCell("Name: " + txtName.Text);
            infoTable.AddCell("Email: " + txtEmail.Text);
            infoTable.AddCell("Billing Address: " + txtAddress.Text);
            infoTable.AddCell("Phone: " + txtPhone.Text);

            if (!string.IsNullOrWhiteSpace(txtShippingAddress.Text))
            {
                infoTable.AddCell(new Paragraph(" "));
                infoTable.AddCell(new Phrase("Shipping Information:", new Font(Font.FontFamily.HELVETICA, 14, Font.BOLD)));
                infoTable.AddCell("Shipping Address: " + txtShippingAddress.Text);
            }
            else
            {
                infoTable.AddCell(new Paragraph(" "));
                infoTable.AddCell(new Phrase("Shipping Information:", new Font(Font.FontFamily.HELVETICA, 14, Font.BOLD)));
                infoTable.AddCell("Shipping Address: " + txtAddress.Text);
            }

            doc.Add(infoTable);

            // Add Product Table
            PdfPTable productTable = new PdfPTable(4);
            productTable.SpacingBefore = 20f;
            productTable.WidthPercentage = 100;
            productTable.SetWidths(new float[] { 40f, 15f, 15f, 15f });

            PdfPCell headerCell;

            headerCell = new PdfPCell(new Phrase("Product Name", new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD)));
            headerCell.BackgroundColor = BaseColor.LIGHT_GRAY;
            productTable.AddCell(headerCell);

            headerCell = new PdfPCell(new Phrase("Price", new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD)));
            headerCell.BackgroundColor = BaseColor.LIGHT_GRAY;
            productTable.AddCell(headerCell);

            headerCell = new PdfPCell(new Phrase("Quantity", new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD)));
            headerCell.BackgroundColor = BaseColor.LIGHT_GRAY;
            productTable.AddCell(headerCell);

            headerCell = new PdfPCell(new Phrase("Total", new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD)));
            headerCell.BackgroundColor = BaseColor.LIGHT_GRAY;
            productTable.AddCell(headerCell);

            decimal subtotal = 0;

            foreach (var item in cartItems)
            {
                productTable.AddCell(item.ProductName);
                productTable.AddCell("R" + item.Price.ToString("F2"));
                productTable.AddCell(item.Quantity.ToString());
                productTable.AddCell("R" + item.Total.ToString("F2"));
                subtotal += item.Total;
            }

            doc.Add(productTable);

            // Add Subtotal, VAT, and Shipping Fee
            decimal vat = subtotal * 0.15m;
            decimal shippingfee = subtotal > 5000 ? 0 : subtotal / 4;

            PdfPTable totalTable = new PdfPTable(1);
            totalTable.SpacingBefore = 20f;

            totalTable.AddCell(new Phrase("Subtotal: R" + subtotal.ToString("F2"), new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD)));
            totalTable.AddCell(new Phrase("VAT (15%): R" + vat.ToString("F2"), new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD)));
            totalTable.AddCell(new Phrase("Shipping Fee: R" + shippingfee.ToString("F2"), new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD)));
            totalTable.AddCell(new Phrase("Total: R" + (subtotal + vat + shippingfee).ToString("F2"), new Font(Font.FontFamily.HELVETICA, 14, Font.BOLD)));

            doc.Add(totalTable);

            // Footer
            Paragraph footer = new Paragraph("Thank you for shopping with LifeAssist Pro!", new Font(Font.FontFamily.HELVETICA, 12, Font.ITALIC));
            footer.Alignment = Element.ALIGN_CENTER;
            footer.SpacingBefore = 50f;
            doc.Add(footer);

            // Close the document
            doc.Close();
        }


    }
}
