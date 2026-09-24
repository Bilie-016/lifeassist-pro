<%@ Page Title="" Language="C#" MasterPageFile="~/LifeAssist.Master" AutoEventWireup="true" CodeBehind="Invoice.aspx.cs" Inherits="SBSM_GRP_PRJ_WEB.Invoice" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
         <div>
            <h1>Purchase History</h1>
            <asp:Repeater ID="rptPurchaseHistory" runat="server">
                <ItemTemplate>
                    <table>
                        <tr>
                            <td>
                                <asp:LinkButton ID="btnDownload" runat="server" CommandArgument='<%# Eval("FileName") %>' Text="Download" OnClick="btnDownload_Click" />
                            </td>
                            <td>
                            <asp:LinkButton ID="btnSendInvoice" runat="server" CommandArgument='<%# Eval("FileName") %>' Text="Send Invoice To email" OnClick="btnSendInvoice_Click" />
                            </td>
                            <td><%# Eval("Date", "{0:yyyy-MM-dd HH:mm:ss}") %></td>
                            <td><%# Eval("Size", "{0:N0}") %> bytes</td>

                        </tr>
                    </table>
                </ItemTemplate>
            </asp:Repeater>
        </div>
</asp:Content>
