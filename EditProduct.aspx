<%@ Page Title="" Language="C#" MasterPageFile="~/LifeAssist.Master" AutoEventWireup="true" CodeBehind="EditProduct.aspx.cs" Inherits="SBSM_GRP_PRJ_WEB.EditProduct" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
       <div class="container">
	   <div class="row">
		<div class="col-lg-8 offset-lg-2 text-center">
            <h3><span style="color:green">Edit</span>Product</h3>
     <p><asp:TextBox ID="txtProductID" runat="server" Placeholder="Product ID" Height="50px" Width="550px" /></p>
     <p><asp:Button ID="btnSearch" runat="server" class="btn-success" Text="Search" OnClick="btnSearch_Click" Height="50px" Width="550px" /></p>
     <p><asp:Label ID="lblMessage" visible="false" runat="server" Text="Label"></asp:Label></p>
     <p><asp:TextBox ID="txtProdName" runat="server" Placeholder="Product Name" Height="50px" Width="550px" /></p>
     <p><asp:TextBox ID="txtDescription" runat="server" Placeholder="Description" TextMode="MultiLine" Height="150px" Width="550px" /></p>
     <p><asp:TextBox ID="txtPrice" runat="server" Placeholder="Price" Height="50px" Width="550px" /></p>
     <p><asp:TextBox ID="txtImage" runat="server" Placeholder="Image URL" Height="50px" Width="550px" /></p>
     <p><asp:TextBox ID="txtCategory" runat="server" Placeholder="Category" Height="50px" Width="550px" /></p>
     <p><asp:TextBox ID="txtQuantity" runat="server" Placeholder="Quantity" Height="50px" Width="550px" /></p>
     <p><asp:Label ID="lblNote" visible="false" runat="server" Text="Label"></asp:Label></p>
     <p><asp:Button ID="btnUpdate" runat="server" class="btn-success" Text="Update Product" OnClick="btnUpdate_Click" Height="50px" Width="550px" /></p>
    </div>
   </div>
</div>
</asp:Content>
