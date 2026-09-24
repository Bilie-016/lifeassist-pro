<%@ Page Title="" Language="C#" MasterPageFile="~/LifeAssist.Master" AutoEventWireup="true" CodeBehind="ReviewProduct.aspx.cs" Inherits="SBSM_GRP_PRJ_WEB.ReviewProduct" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="review-section mt-150 mb-150">
    <div class="container">
        <div class="row">
            <div class="col-md-8">
                <div class="review-form">
                    <h3><span style="color:green">Write a</span> Review</h3>
                    <asp:TextBox ID="txtReviewText" runat="server" TextMode="MultiLine" Rows="5" CssClass="form-control" />
                    <asp:DropDownList ID="ddlRating" runat="server" CssClass="form-control">
                        <asp:ListItem Value="1">1 Star</asp:ListItem>
                        <asp:ListItem Value="2">2 Stars</asp:ListItem>
                        <asp:ListItem Value="3">3 Stars</asp:ListItem>
                        <asp:ListItem Value="4">4 Stars</asp:ListItem>
                        <asp:ListItem Value="5">5 Stars </asp:ListItem>
                    </asp:DropDownList>

                      <asp:Label ID="lblNote" visible="false" runat="server" Text="Label"></asp:Label>
                    <asp:Button ID="btnSubmitReview" runat="server" Text="Submit Review" OnClick="btnSubmitReview_Click" CssClass="btn-success" Width="400px" />
                </div>
            </div>
        </div>
    </div>
</div>
</asp:Content>
