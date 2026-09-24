<%@ Page Title="Checkout" Language="C#" MasterPageFile="~/LifeAssist.Master" AutoEventWireup="true" CodeBehind="Checkout.aspx.cs" Inherits="SBSM_GRP_PRJ_WEB.Checkout" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<!-- Checkout Section -->
<div class="checkout-section mt-150 mb-150">
    <div class="container">
        <div class="row">
            <div class="col-lg-8">
                <div class="checkout-accordion-wrap">
                    <div class="accordion" id="accordionExample">
                        <!-- Billing Address Section -->
                        <div class="card single-accordion">
                            <div class="card-header" id="headingOne">
                                <h5 class="mb-0">
                                    <button class="btn btn-link" type="button" data-toggle="collapse" data-target="#collapseOne" aria-expanded="true" aria-controls="collapseOne">
                                        Billing Address
                                    </button>
                                </h5>
                            </div>
                            <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                                <div class="card-body">
                                    <div class="billing-address-form">
                                        <asp:TextBox ID="txtName" runat="server" Placeholder="Name" CssClass="form-control mb-2" />
                                        <asp:TextBox ID="txtEmail" runat="server" Placeholder="Email" CssClass="form-control mb-2" TextMode="Email" />
                                        <asp:TextBox ID="txtAddress" runat="server" Placeholder="Address" CssClass="form-control mb-2" />
                                        <asp:TextBox ID="txtPhone" runat="server" Placeholder="Phone" CssClass="form-control mb-2" TextMode="Phone" />
                                    </div>
                                </div>
                            </div>
                        </div>
                        <!-- Shipping Address Section -->
                        <div class="card single-accordion">
                            <div class="card-header" id="headingTwo">
                                <h5 class="mb-0">
                                    <button class="btn btn-link collapsed" type="button" data-toggle="collapse" data-target="#collapseTwo" aria-expanded="false" aria-controls="collapseTwo">
                                        Shipping Address
                                    </button>
                                </h5>
                            </div>
                            <div id="collapseTwo" class="collapse" aria-labelledby="headingTwo" data-parent="#accordionExample">
                                <div class="card-body">
                                    <div class="shipping-address-form">
                                        <p>Enter shipping details if different from billing.</p>
                                        <asp:TextBox ID="txtShippingAddress" runat="server" Placeholder="Shipping Address" CssClass="form-control mb-2" />
                                    </div>
                                </div>
                            </div>
                        </div>
                        <!-- Card Details Section -->
                        <div class="card single-accordion">
                            <div class="card-header" id="headingThree">
                                <h5 class="mb-0">
                                    <button class="btn btn-link collapsed" type="button" data-toggle="collapse" data-target="#collapseThree" aria-expanded="false" aria-controls="collapseThree">
                                        Card Details
                                    </button>
                                </h5>
                            </div>
                            <div id="collapseThree" class="collapse" aria-labelledby="headingThree" data-parent="#accordionExample">
                                <div class="card-body">
                                    <div class="card-details-form">
                                        <asp:TextBox ID="txtCardNumber" runat="server" Placeholder="Card Number" CssClass="form-control mb-2" />
                                        <asp:TextBox ID="txtExpiryDate" runat="server" Placeholder="Expiry Date (MM/YY)" CssClass="form-control mb-2" />
                                        <asp:TextBox ID="txtCVV" runat="server" Placeholder="CVV" CssClass="form-control mb-2" TextMode="Password" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <!-- Order Summary Section -->
            <div class="col-lg-4">
                <div class="order-details-wrap">
                    <table class="order-details">
                        <thead>
                            <tr>
                                <th>Your Order Details</th>
                                <th>Price</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptOrderDetails" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td><%# Eval("ProductName") %></td>
                                        <td>R<%# Eval("Total", "{0:F2}") %></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                        <tfoot>
                            <tr>
                                <td>Subtotal</td>
                                <td>R<asp:Label ID="lblSubtotal" runat="server" Text="0"></asp:Label></td>
                            </tr>
                            <tr>
                                <td>Disount</td>
                                <td>R<asp:Label ID="discount" runat="server" Text="0" Visible="false"></asp:Label></td>
                            </tr>
                            <tr>
                                <td>Shipping</td>
                                <td id="fee" runat="server"></td>
                            </tr>
                            <tr>
                                <td>Total</td>
                                <td>R<asp:Label ID="lblTotal" runat="server" Text="0"></asp:Label></td>
                            </tr>
                        </tfoot>
                    </table>
                    <asp:LinkButton ID="btnPlaceOrder" runat="server" CssClass="btn btn-success" Text="Place Order" OnClick="PlaceOrder_Click" />
                </div>
            </div>
        </div>
    </div>
</div>
<!-- End Checkout Section -->

</asp:Content>

