<%@ Page Title="" Language="C#" MasterPageFile="~/LifeAssist.Master" AutoEventWireup="true" CodeBehind="UpdateReview.aspx.cs" Inherits="SBSM_GRP_PRJ_WEB.UpdateReview" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="review-section mt-150 mb-150">
    <div class="container">
        <div class="row">
            <div class="col-md-8">
                <div class="review-form">
                    <h3><span style="color:green">Update Your</span> Review</h3>
                    <asp:TextBox ID="txtReviewText" runat="server" TextMode="MultiLine" Rows="5" CssClass="form-control" />
                    <asp:DropDownList ID="ddlRating" runat="server" CssClass="form-control">
                        <asp:ListItem Value="1">1 Star</asp:ListItem>
                        <asp:ListItem Value="2">2 Stars</asp:ListItem>
                        <asp:ListItem Value="3">3 Stars</asp:ListItem>
                        <asp:ListItem Value="4">4 Stars</asp:ListItem>
                        <asp:ListItem Value="5">5 Stars</asp:ListItem>
                    </asp:DropDownList>
                    <asp:Label ID="lblNote" visible="false" runat="server" Text="Label"></asp:Label>
                    <asp:Button ID="btnUpdateReview" runat="server" class="btn-success"   Text="Update Review" OnClick="btnUpdateReview_Click" Width="400px" />
                </div>
            </div>
        </div>
    </div>
</div>
</asp:Content>
