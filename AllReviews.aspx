<%@ Page Title="" Language="C#" MasterPageFile="~/LifeAssist.Master" AutoEventWireup="true" CodeBehind="AllReviews.aspx.cs" Inherits="SBSM_GRP_PRJ_WEB.AllReviews" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="reviews-section mt-150 mb-150">
    <div class="container">
        <div class="row">
            <div class="col-md-12">
                <h3>All Reviews</h3>
                <asp:Repeater ID="rptAllReviews" runat="server">
                    <ItemTemplate>
                        <div class="review-item">
                            <p><%# Eval("UserName") %></p>
                            <p>Rating: <%# Eval("Rating") %> / 5</p>
                            <p><%# Eval("ReviewText") %></p>
                            <p><em><%# Eval("DateReviewed", "{0:MMMM dd, yyyy}") %></em></p>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:Button ID="btnCReviewProduct" runat="server" Text="Review Product" OnClick="btnReviewProduct_Click" class="btn-success" />
                <asp:Button ID="btnUpdateReview"  runat="server" Text="Update Review" OnClick="btnUpdateRev_Click" class="btn-success" visible="false" />
            </div>
        </div>
    </div>
</div>
</asp:Content>
