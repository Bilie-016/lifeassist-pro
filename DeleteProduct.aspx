<%@ Page Title="" Language="C#" MasterPageFile="~/LifeAssist.Master" AutoEventWireup="true" CodeBehind="DeleteProduct.aspx.cs" Inherits="SBSM_GRP_PRJ_WEB.DeleteProduct" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
	   <div class="row">
		<div class="col-lg-8 offset-lg-2 text-center">
            <h3><span style="color:green">Delete</span>Product</h3>
			 <p><asp:TextBox ID="txtProdID" runat="server" Placeholder="Product ID" Height="50px" Width="400px" /></p>
			 <p><asp:Label ID="lblMessage" visible="false" runat="server" Text="Label"></asp:Label></p>
             <p><asp:Button ID="btnDeleteProduct" class="btn-success" runat="server" Text="Delete Product" OnClick="btnDeleteProduct_Click" Height="50px" Width="400px" /></p>
			</div>
		   </div>
		</div>
</asp:Content>
