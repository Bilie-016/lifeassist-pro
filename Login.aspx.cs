using System;
using System.Web.UI;
using SBSM_GRP_PRJ_WEB.ServiceReference1;
using System.Net.Mail;
using System.Net;

namespace SBSM_GRP_PRJ_WEB
{
    public partial class Login : Page
    {
        Service1Client sc = new Service1Client();
        Random random = new Random();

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
            if (!IsPostBack)
            {
                forgotPasswordPanel.Visible = false; // Initially hide the forgot password panel.
            }
        }

        // Login functionality
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text;
            string password = Secrecy.HashPassword(txtPassword.Text);
            var user = sc.Login(email, password);

            if (user != null)
            {
                Session["UserType"] = user.UserType;
                Session["Email"] = email;
                Session["loggedUserID"] = user.U_ID;
                Response.Redirect("Home.aspx");
            }
            else
            {
                lblMessage.Text = "Incorrect email or password!";
                lblMessage.Visible = true;
            }
        }

        // Request OTP for password reset
        protected void btnRequestOtp_Click(object sender, EventArgs e)
        {
            string email = txtOtpEmail.Text;  // Ensure you're getting the correct email textbox here
            var user = sc.getUserbyemail(email);  // Service call to fetch user by email

            if (user != null)
            {
                int otp = random.Next(100000, 999999);  // Generate 6-digit OTP
                // Store OTP and timestamp in session for later verification
                Session["OTP"] = otp;
                Session["Email"] = email;
                Session["OtpTimestamp"] = DateTime.Now;

                // Send OTP via email
                bool sent = SendConfirmationEmail(email, otp);
                if (sent)
                {
                    lblResetMessage.Text = "OTP has been sent to your email.";
                    lblResetMessage.Visible = true;
                    forgotPasswordPanel.Visible = true;  // Keep the panel visible after OTP request
                }
                else
                {
                    lblResetMessage.Text = "Could not send email.";
                    lblResetMessage.Visible = true;
                    forgotPasswordPanel.Visible = true;  // Keep the panel visible
                }
            }
            else
            {
                lblResetMessage.Text = "Email does not exist!";
                lblResetMessage.Visible = true;
                forgotPasswordPanel.Visible = true;  // Keep the panel visible
            }
        }

        // Verify OTP and reset password
        protected void btnResetPassword_Click(object sender, EventArgs e)
        {
            int enteredOtp;
            if (int.TryParse(txtOtp.Text, out enteredOtp))  // Validate OTP input
            {
                string newPassword = Secrecy.HashPassword(txtNewPassword.Text);
                string email = Session["Email"]?.ToString();

                // Validate OTP and timestamp
                if (Session["OTP"] != null && Session["OtpTimestamp"] != null)
                {
                    int storedOtp = (int)Session["OTP"];
                    DateTime otpTimestamp = (DateTime)Session["OtpTimestamp"];

                    if (enteredOtp == storedOtp && (DateTime.Now - otpTimestamp).Minutes <= 10)
                    {
                        // OTP is valid and not expired, reset password
                        sc.ResetOtp(email, newPassword);  // Service call to update password in database
                        lblResetMessage.Text = "Password reset successful!";
                        lblResetMessage.ForeColor = System.Drawing.Color.Green;
                    }
                    else
                    {
                        lblResetMessage.Text = "Invalid or expired OTP.";
                        lblResetMessage.ForeColor = System.Drawing.Color.Red;
                    }
                }
                else
                {
                    lblResetMessage.Text = "OTP session expired. Please request a new OTP.";
                    lblResetMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            else
            {
                lblResetMessage.Text = "Invalid OTP format.";
                lblResetMessage.ForeColor = System.Drawing.Color.Red;
            }

            lblResetMessage.Visible = true;
            forgotPasswordPanel.Visible = true;  // Keep the panel visible after postback
        }

        // Method to send OTP email
        private bool SendConfirmationEmail(string userEmail, int OTP)
        {
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("lifeassistpro03@gmail.com");
                mail.Subject = "Password Reset";
                mail.To.Add(new MailAddress(userEmail));
                mail.Body = $"<html><body>Your password reset OTP is {OTP}. Please enter this code within 10 minutes.</body></html>";
                mail.IsBodyHtml = true;

                SmtpClient smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential("lifeassistpro03@gmail.com", "yoyztmfgvkqxsyhk"),  // Use your app password if 2FA is enabled
                    EnableSsl = true
                };

                smtpClient.Send(mail);
                return true;
            }
            catch (Exception ex)
            {
                lblResetMessage.Text = "Error sending email: " + ex.Message;
                lblResetMessage.Visible = true;
                return false;
            }
        }
        protected void forgotPasswordLink_Click(object sender, EventArgs e)
        {
            forgotPasswordPanel.Visible = !forgotPasswordPanel.Visible; // Toggle visibility
        }
    }
}