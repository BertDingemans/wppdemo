<%@ Page Title="Search for content" Language="VB" MasterPageFile="~/bootstrap.master" EnableEventValidation="false" AutoEventWireup="false" CodeFile="FrmSearchList.aspx.vb" Inherits="FrmSearchGlossary" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <form id="entry" runat="server" >
        <table>
            
            <tr><td>
                <asp:Label ID="LabelZoekNaar" runat="server" Text="Zoek naar"></asp:Label></td>
                <td><asp:TextBox ID="SearchFor" TabIndex="1"  runat="server" Width="282px" AccessKey="Z"></asp:TextBox>
                            <asp:Button ID="ButtonSearch" runat="server" CssClass="btn btn-primary " Text="Search on keyword" />
                </td>
            </tr>
         </table>
     
<div id="content" runat="server">

</div>


    </form>

</asp:Content>

