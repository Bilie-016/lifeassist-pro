<%@ Page Title="" Language="C#" MasterPageFile="~/LifeAssist.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="SBSM_GRP_PRJ_WEB.Register" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    
   

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Sign Up Form -->
<div class="container py-5">
        <div class="row justify-content-center">
            <div class="col-md-8 col-lg-6" >
                <h2 class="text-center">Sign Up</h2>
                    <p><asp:TextBox ID="txtCName" runat="server" placeholder="Name" Height="50px" Width="600px"></asp:TextBox></p>
                    <p><asp:TextBox ID="txtCSurname" runat="server" placeholder="Surname" Height="50px" Width="600px"></asp:TextBox></p>
                    <p><asp:TextBox ID="txtCEmail" runat="server" TextMode="Email"  placeholder="Email" Height="50px" Width="600px" ></asp:TextBox></p>
                    <p><asp:TextBox ID="txtCPhone" runat="server" TextMode="Phone" placeholder="Phone" Height="50px" Width="600px"></asp:TextBox></p>
                    <p><asp:TextBox ID="txtPass" runat="server" TextMode="Password" placeholder="Password" Height="50px" Width="600px"></asp:TextBox></p>
                    <p><asp:TextBox ID="txtConfPass" runat="server" TextMode="Password" placeholder="Confirm Password" Height="50px" Width="600px"></asp:TextBox></p>
                    <p><asp:CompareValidator ID="cvConfirmPass" runat="server" ControlToCompare="txtPass" ControlToValidate="txtConfPass" ErrorMessage="Passwords do not match." ForeColor="Red" Display="Dynamic" Operator="Equal" Type="String"></asp:CompareValidator></p>
					<p><asp:Label ID="lblErrorMessage" runat="server" ForeColor="Red" Visible="false" Text="Label"></asp:Label></p>
				    <p><asp:LinkButton ID="btnRegister" runat="server" Text="Register" CssClass="btn btn-success" Height="50px" Width="600px" OnClick="btnRegister_Click1" /></p>
                    <p class="mt-3 text-center">Already have an account? <a href="Login.aspx">Log in here</a>.</p>
                    <h2 class="text-center">OTP Verification</h2>
                    <asp:Panel ID="pnlOtpConfirmation" runat="server" Visible="false">
                  
                    <p><asp:TextBox ID="txtOtp" runat="server" placeholder="Enter OTP" CssClass="form-control" Height="50px" Width="600px"></asp:TextBox></p>
                    <p>
                        <asp:Label ID="lblOtpMessage" runat="server" ForeColor="Red" Visible="false"></asp:Label>
                    </p>
                    <p>
                        <asp:Button ID="btnConfirmOtp" runat="server" Text="Confirm OTP" class="btn-success" Height="50px" Width="600px" OnClick="btnConfirmOtp_Click" />
                    </p>
                </asp:Panel>
            </div>
      </div>
</div>
</asp:Content>
