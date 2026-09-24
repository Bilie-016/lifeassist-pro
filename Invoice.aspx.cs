using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SBSM_GRP_PRJ_WEB.ServiceReference1;

namespace SBSM_GRP_PRJ_WEB
{
    public partial class Invoice : System.Web.UI.Page
    {
        Service1Client sc = new Service1Client();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DisplayPurchaseHistory();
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
        }

        private void DisplayPurchaseHistory()
        {
            int userId = Convert.ToInt32(Session["loggedUserID"]);
            string invoicesFolder = Server.MapPath("~/Invoices/");
            string[] invoiceFiles = Directory.GetFiles(invoicesFolder, "*.pdf");

            rptPurchaseHistory.DataSource = invoiceFiles
                .Where(f => f.Contains($"Invoice_{userId}_"))
                .Select(f => new
                {
                    FileName = Path.GetFileName(f),
                    Date = File.GetCreationTime(f),
                    Size = new FileInfo(f).Length
                })
                .OrderByDescending(f => f.Date)
                .ToList();
            rptPurchaseHistory.DataBind();
        }

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            LinkButton btnDownload = (LinkButton)sender;
            string filePath = Server.MapPath("~/Invoices/") + btnDownload.CommandArgument;

            if (File.Exists(filePath))
            {
                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(filePath));
                Response.WriteFile(filePath);
                Response.End();
            }
        }
        protected void btnSendInvoice_Click(object sender, EventArgs e)
        {
            LinkButton btnSendInvoice = (LinkButton)sender;
            string filePath = Server.MapPath("~/Invoices/") + btnSendInvoice.CommandArgument;
            string userEmail = Session["Email"].ToString();

            if (File.Exists(filePath))
            {
                bool emailSent = SendInvoiceEmail(userEmail, filePath);

                if (emailSent)
                {
                    // Optionally, display a success message to the user
                    Response.Write("<script>alert('Invoice sent successfully.');</script>");
                }
                else
                {
                    Response.Write("<script>alert('Failed to send invoice.');</script>");
                }
            }
        }

        // Method to Send Invoice via Email
        private bool SendInvoiceEmail(string userEmail, string filePath)
        {
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("lifeassistpro03@gmail.com");
                mail.Subject = "Your Purchase Invoice";
                mail.To.Add(new MailAddress(userEmail));
                mail.Body = "<html><body>Please find attached your invoice for the recent purchase.</body></html>";
                mail.IsBodyHtml = true;

                // Attach the invoice PDF
                Attachment attachment = new Attachment(filePath);
                mail.Attachments.Add(attachment);

                SmtpClient smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential("lifeassistpro03@gmail.com", "yoyztmfgvkqxsyhk"), // Use your app password if 2FA is enabled
                    EnableSsl = true
                };

                smtpClient.Send(mail);
                return true;
            }
            catch (Exception ex)
            {
                // Handle the error (log it, display a message, etc.)
                Response.Write("<script>alert('Error sending email: " + ex.Message + "');</script>");
                return false;
            }
        }
    }
}