<%@ Page Title="" Language="C#" MasterPageFile="~/LifeAssist.Master" AutoEventWireup="true" CodeBehind="SingleProduct.aspx.cs" Inherits="SBSM_GRP_PRJ_WEB.SingleProduct" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Open Content -->
    <section class="bg-light">
        <div class="container pb-5">
            <div class="row">
                <div class="col-lg-5 mt-5">
                    <div class="card mb-3">
                        <asp:Image ID="ProdImage" runat="server" CssClass="card-img img-fluid" AlternateText="Product Image" />
                    </div>
                    <div class="row">
                        <!--Start Controls-->
                        <div class="col-1 align-self-center">
                            <a href="#multi-item-example" role="button" data-bs-slide="prev">
                                <i class="text-dark fas fa-chevron-left"></i>
                                <span class="sr-only">Previous</span>
                            </a>
                        </div>
                        <!--End Controls-->
                        <!--Start Carousel Wrapper-->
                        <div id="multi-item-example" class="col-10 carousel slide carousel-multi-item" data-bs-ride="carousel">
                            <!--Start Slides-->
                            <div class="carousel-inner product-links-wap" role="listbox">

                                <!--First slide-->
                                <div class="carousel-item active">
                                    <div class="row">
                                        <div class="col-4">
                                           <asp:Image ID="Image1" runat="server" CssClass="card-img img-fluid" AlternateText="Image 1" />
                                        </div>
                                        <div class="col-4">
                                                <asp:Image ID="Image2" runat="server" CssClass="card-img img-fluid" AlternateText="Image 2" />
                                        </div>
                                        <div class="col-4">
                                               <asp:Image ID="Image3" runat="server" CssClass="card-img img-fluid" AlternateText="Image 3" />
                                        </div>
                                    </div>
                                </div>
                                <!--/.First slide-->
                            </div>
                            <!--End Slides-->
                        </div>
                        <!--End Carousel Wrapper-->
                        <!--Start Controls-->
                        <div class="col-1 align-self-center">
                            <a href="#multi-item-example" role="button" data-bs-slide="next">
                                <i class="text-dark fas fa-chevron-right"></i>
                                <span class="sr-only">Next</span>
                            </a>
                        </div>
                        <!--End Controls-->
                    </div>
                </div>
                <!-- col end -->
                <div class="col-lg-7 mt-5">
                    <div class="card">
                        <div class="card-body">
                            <h1 class="h2"><asp:Label ID="lblName" runat="server" Text="Label"></asp:Label></h1>
                            <p class="h3 py-2"><asp:Label ID="lblPrice" runat="server" Text="Label"></asp:Label></p>
                            <p class="py-2">
                                <i class="fa fa-star text-warning"></i>
                                <i class="fa fa-star text-warning"></i>
                                <i class="fa fa-star text-warning"></i>
                                <i class="fa fa-star text-warning"></i>
                                <i class="fa fa-star text-secondary"></i>
                            </p>
                            <h6>Description:</h6>
                            <p><asp:Label ID="lblDescription" runat="server" Text="Label"></asp:Label></p>
                                <input type="hidden" name="product-title" value="Activewear">
                                <div class="row">
                                    <div class="col-auto">
                                        <ul class="list-inline pb-3">
    <li class="list-inline-item text-right">
        Quantity
        <input type="hidden" name="product-quanity" id="product-quanity" value="1">
    </li>
    <li class="list-inline-item">
        <asp:Button ID="btnMinus" runat="server" Text="-" OnClick="DecreaseQuantity" CssClass="btn btn-success" />
    </li>
    <li class="list-inline-item">
        <asp:TextBox ID="txtQuan" runat="server" CssClass="form-control text-center" Text="1" Width="50px"></asp:TextBox>
    </li>
    <li class="list-inline-item">
        <asp:Button ID="btnPlus" runat="server" Text="+" OnClick="IncreaseQuantity" CssClass="btn btn-success" />
    </li>
</ul>
                                    </div>
                                </div>
                                <div class="row pb-3">
                                    <div class="col d-grid">
                                        <asp:LinkButton ID="btnCCart" class="btn btn-success btn-lg" runat="server" Text="Add To Cart" OnClick="btnAddToCart_Click"/>
                                    </div>
                                    
                                    <asp:Label ID="lblCart" visible="false" runat="server" Text="Label"></asp:Label>
                                </div>
                                <!-- Reviews Section -->
                    <h4>Customer Reviews</h4>
                    <asp:Repeater ID="rptReviews" runat="server">
                        <ItemTemplate>
                            <div class="review-item">
                                <p><%# Eval("UserName") %></p>
                                <p>Rating: <%# Eval("Rating") %> / 5</p>
                                <p><%# Eval("ReviewText") %></p>
                                <p><em><%# Eval("DateReviewed", "{0:MMMM dd, yyyy}") %></em></p>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                    <asp:LinkButton ID="btnSeeMore" runat="server" Text="See More" OnClick="btnSeeMore_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>
    <!-- Close Content -->
</asp:Content>
