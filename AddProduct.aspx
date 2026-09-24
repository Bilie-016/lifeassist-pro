<%@ Page Title="" Language="C#" MasterPageFile="~/LifeAssist.Master" AutoEventWireup="true" CodeBehind="AddProduct.aspx.cs" Inherits="SBSM_GRP_PRJ_WEB.AddProduct" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
	<div class="col-lg-8 offset-lg-2 text-center">
    <div class="container">
        <h3><span style="color:green">Add New</span> Product</h3>
            <p><asp:TextBox ID="txtProdName" runat="server" Placeholder="Product Name" Height="50px" Width="550px" /></p>
            <p><asp:TextBox ID="txtDescription" runat="server" Placeholder="Description" TextMode="MultiLine" Height="150px" Width="550px" /></p>
            <p><asp:TextBox ID="txtPrice" runat="server" Placeholder="Price" Height="50px" Width="550px" /></p>
            <p><asp:TextBox ID="txtImage" runat="server" Placeholder="Image URL" Height="50px" Width="550px" /></p>
            <p><asp:TextBox ID="txtImage1" runat="server" Placeholder="Image1 URL" Height="50px" Width="550px" /></p>
            <p><asp:TextBox ID="txtImage2" runat="server" Placeholder="Image2 URL" Height="50px" Width="550px" /></p>
            <p><asp:TextBox ID="txtImage3" runat="server" Placeholder="Image3 URL" Height="50px" Width="550px" /></p>
            <p><asp:TextBox ID="txtCategory" runat="server" Placeholder="Category" Height="50px" Width="550px" /></p>
            <p><asp:TextBox ID="txtQuantity" runat="server" Placeholder="Quantity" Height="50px" Width="550px" /></p>
		    <p><asp:Label ID="lblMessage" runat="server" visible="false" Text="Label"></asp:Label></p>
            <p><asp:Button ID="btnAddProduct" runat="server" CssClass="btn-success" Text="Add Product" OnClick="btnAddProduct_Click" Height="50px" Width="550px" /></p>
    </div>
</div>
</div>
</asp:Content>
