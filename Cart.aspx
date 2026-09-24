<%@ Page Title="" Language="C#" MasterPageFile="~/LifeAssist.Master" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="SBSM_GRP_PRJ_WEB.Cart" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Cart Section -->
    <div class="cart-section mt-150 mb-150">
            <div class="container">
                <div class="row">
                    <div class="col-lg-8 col-md-12">
                        <div class="cart-table-wrap">
                            <table class="cart-table">
                                <thead class="cart-table-head">
                                    <tr class="table-head-row">
                                        <th class="product-remove"></th>
                                        <th class="product-image">Product Image</th>
                                        <th class="product-name">Name</th>
                                        <th class="product-price">Price</th>
                                        
                                        <th class="product-quantity">Quantity</th>
                                        <th class="product-total">Total</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptCartItems" runat="server">
                                        <ItemTemplate>
                                            <tr class="table-body-row">
                                                <td class="product-remove">
                                                    <asp:LinkButton ID="btnRemove" runat="server" CommandArgument='<%# Eval("CartID") %>' CommandName="Remove" OnClick="btnRemove_Click">
                                                        <i class="far fa-window-close"></i>
                                                    </asp:LinkButton>
                                                </td>
                                                <td class="product-image">
                                                    <asp:Image ID="imgProduct" runat="server" ImageUrl='<%# Eval("ImageUrl") %>' AlternateText="Product Image" CssClass="img-fluid" />
                                                </td>
                                                <td class="product-name">
                                                    <asp:Label ID="lblProductName" runat="server" Text='<%# Eval("ProductName") %>' />
                                                </td>
                                                <td class="product-price">
                                                    <asp:Label ID="lblPrice" runat="server" Text='<%# "R" + Eval("Price", "{0:F2}") %>' />
                                                </td>
                                                <td class="product-quantity">
                                                    <asp:TextBox ID="txtQuantity" runat="server" Text='<%# Eval("Quantity") %>' CssClass="form-control" />
                                                </td>
                                                <td class="product-total">
                                                    <asp:Label ID="lblTotal" runat="server" Text='<%# "R" + Eval("Total", "{0:F2}") %>' />
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </tbody>
                            </table>
                        </div>
                    </div>

                    <div class="col-lg-4">
                        <div class="total-section">
                            <table class="total-table">
                                <thead class="total-table-head">
                                    <tr class="table-total-row">
                                        <th>Total</th>
                                        <th>Price</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr class="total-data">
                                        <td><strong>Subtotal: </strong></td>
                                        <td><asp:Label ID="lblSubtotal" runat="server" Text="0" /></td>
                                    </tr>
                                    
                                    <tr class="total-data">
                                        <td><strong>VAT (15%): </strong></td>
                                        <td><asp:Label ID="lblVAT" runat="server" Text="0" /></td>
                                    </tr>
                                    <tr class="total-data">
                                        <td><strong>Total: </strong></td>
                                        <td><asp:Label ID="lblTotal" runat="server" Text="0" /></td>
                                    </tr>
                                </tbody>
                            </table>
                            <div class="cart-buttons">
                                <asp:LinkButton ID="btnUpdateCart" runat="server" CssClass="btn btn-success" Text="Update Cart" OnClick="UpdateCart_Click" />
                                <asp:LinkButton ID="btnCheckout" runat="server" CssClass="btn btn-success" Text="Check Out" OnClick="btnCheckout_Click" />
                            </div>
                        </div>

                    </div>
                </div>
            </div>
        </div>
<!-- End Cart Section -->
</asp:Content>
