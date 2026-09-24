<%@ Page Title="" Language="C#" MasterPageFile="~/LifeAssist.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="SBSM_GRP_PRJ_WEB.Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        body {
            background-color: #f8f9fa;
        }
        .form-control {
            background-color: #ffffff;
            border: 1px solid #ced4da;
            border-radius: 0.25rem;
        }
        .form-control:focus {
            border-color: #80bdff;
            box-shadow: 0 0 0 0.2rem rgba(38, 143, 255, 0.25);
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Login Form -->
    <div class="container py-5">
        <div class="row justify-content-center">
            <div class="col-md-8 col-lg-6">
                <h2 class="text-center">Login</h2>
                <p><asp:TextBox ID="txtEmail" runat="server" TextMode="Email" placeholder="Email" Height="50px" Width="550px" CssClass="form-control"></asp:TextBox></p>
                <p><asp:TextBox ID="txtPassword" runat="server" TextMode="Password" placeholder="Password" Height="50px" Width="550px" CssClass="form-control"></asp:TextBox></p>
                <p><asp:Label ID="lblMessage" runat="server" ForeColor="Red" Visible="false"></asp:Label></p>
                <p><asp:LinkButton ID="btnCLogin" runat="server" Text="Login" CssClass="btn btn-success" Height="50px" Width="550px" OnClick="btnLogin_Click"/></p>
                <p class="mt-3 text-center">Don't have an account? <a href="Register.aspx">Sign up here</a>.</p>
                <asp:LinkButton ID="forgotPasswordLink" runat="server" Text="Forgot Password?" OnClick="forgotPasswordLink_Click" CssClass="btn btn-link"/>
            </div>
        </div>
    </div>

    <!-- Forgot Password Section -->
    <asp:Panel ID="forgotPasswordPanel" runat="server" Visible="false">
        <div class="container py-5">
            <div class="row justify-content-center">
                <div class="col-md-8 col-lg-6">
                    <h2 class="text-center">Reset Password</h2>
                    <p><asp:TextBox ID="txtOtpEmail" runat="server" TextMode="Email" placeholder="Enter your email to get an OTP" Height="50px" Width="550px" CssClass="form-control"></asp:TextBox></p>
                    <p><asp:LinkButton ID="btnRequestOtp" runat="server" Text="Request OTP" CssClass="btn btn-warning" Height="50px" Width="550px" OnClick="btnRequestOtp_Click"/></p>
                    <p><asp:TextBox ID="txtOtp" runat="server" TextMode="SingleLine" placeholder="Enter OTP" Height="50px" Width="550px" CssClass="form-control"></asp:TextBox></p>
                    <p><asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password" placeholder="Enter New Password" Height="50px" Width="550px" CssClass="form-control"></asp:TextBox></p>
                    <p><asp:LinkButton ID="btnResetPassword" runat="server" Text="Reset Password" class="btn btn-primary" Height="50px" Width="550px" OnClick="btnResetPassword_Click"/></p>
                    <p><asp:Label ID="lblResetMessage" runat="server" ForeColor="Red" Visible="false"></asp:Label></p>
                </div>
            </div>
        </div>
    </asp:Panel>

    
</asp:Content>