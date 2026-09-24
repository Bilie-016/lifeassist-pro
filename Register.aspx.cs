using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;
using System.Net.Mail;
using SBSM_GRP_PRJ_WEB.ServiceReference1;

namespace SBSM_GRP_PRJ_WEB
{
    public partial class Register : System.Web.UI.Page
    {
        Service1Client sc = new Service1Client();

        protected void Page_Load(object sender, EventArgs e)
        {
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

        private char GetUserType()
        {
            if (Session["UserType"] != null)
            {
                char userType = Convert.ToChar(Session["UserType"]);

                if (userType == 'M')
                {
                    return 'M';
                }
            }
            return 'C';
        }

        protected void btnRegister_Click1(object sender, EventArgs e)
        {
            // Check if all fields have information 
            if (ValidateInput() != true)
            {
                lblErrorMessage.Text = "Please ensure all fields have the required information to register.";
                lblErrorMessage.Visible = true;
                return;
            }

            // Server-side validation for email format
            if (!IsValidEmail(txtCEmail.Text))
            {
                lblErrorMessage.Text = "Invalid email address.";
                lblErrorMessage.Visible = true;
                return; // Prevent further processing
            }

            char userType = GetUserType();
            var cust = new DataUser()
            {
                Name = txtCName.Text,
                Surname = txtCSurname.Text,
                Email = txtCEmail.Text,
                PhoneNum = txtCPhone.Text,
                Password = Secrecy.HashPassword(txtPass.Text),
                UserType = userType,
                RegistrationDate = DateTime.Now
            };

            if (sc.Register(cust) == true)
            {
                // Generate a random 6-digit OTP
                int otp = GenerateOTP();

                // Store OTP in session to validate later
                Session["OTP"] = otp;
                Session["Email"] = cust.Email;

                if (SendConfirmationEmail(cust.Email, otp) == true)
                {
                    lblErrorMessage.ForeColor = System.Drawing.Color.Green;
                    lblErrorMessage.Text = "Successfully Registered. Please check your email for the OTP.";
                }
                else
                {
                    lblErrorMessage.Text = "Could not send Email.";
                }
                lblErrorMessage.Visible = true;

                // Show OTP input panel (for confirmation)
                pnlOtpConfirmation.Visible = true;
               
            }
            else
            {
                lblErrorMessage.Text = "This Email already exists.";
                lblErrorMessage.Visible = true;
            }
        }

        private int GenerateOTP()
        {
            Random random = new Random();
            return random.Next(100000, 999999); // Generates a 6-digit OTP
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new MailAddress(email);
                return addr.Address == email; // Check if the email matches the format
            }
            catch
            {
                return false; // Invalid format
            }
        }

        private bool SendConfirmationEmail(string userEmail, int OTP)
        {
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("lifeassistpro03@gmail.com");
                mail.Subject = "Registration Confirmation";
                mail.To.Add(new MailAddress(userEmail));
                mail.Body = $"<html><body>Thank you for registering with us! Your OTP is {OTP}. Please enter this code to complete your registration.</body></html>";
                mail.IsBodyHtml = true;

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
                lblErrorMessage.Text = "Error sending email: " + ex.Message;
                lblErrorMessage.Visible = true;
                return false;
            }
        }

        protected void btnConfirmOtp_Click(object sender, EventArgs e)
        {
            int enteredOtp = int.Parse(txtOtp.Text);
            int sentOtp = (int)Session["OTP"];
            string email = Session["Email"].ToString();

            if (enteredOtp == sentOtp)
            {
                lblOtpMessage.ForeColor = System.Drawing.Color.Green;
                lblOtpMessage.Text = "OTP verified successfully. You can now log in.";
                // Optionally redirect to the login page
                Response.Redirect("Login.aspx");
            }
            else
            {
                lblOtpMessage.Text = "Incorrect OTP. Please try again.";
                lblOtpMessage.Visible = true;
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrEmpty(txtCName.Text) ||
                string.IsNullOrEmpty(txtCSurname.Text) ||
                string.IsNullOrEmpty(txtCEmail.Text) ||
                string.IsNullOrEmpty(txtCPhone.Text) ||
                string.IsNullOrEmpty(txtPass.Text))
            {
                return false;
            }
            else
            {
                return true;
            }
        }
    }
}

