<%@ Page Title="" Language="VB" MasterPageFile="~/Bootstrap.master" AutoEventWireup="false" ValidateRequest="false" CodeFile="FrmEntry.aspx.vb" Inherits="FrmEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="formjavacript" runat="server"></div>
    <form id="entryform" name="entryform" action="frmentry.aspx?mode=save" runat="server">
        
        <asp:Button ID="ButtonToevoegen" CssClass="btn btn-primary" runat="server" Text="Add" />
        <asp:Button ID="ButtonMuteren" CssClass="btn btn-primary" runat="server" Text="Modify" />
        <asp:Button ID="ButtonVerwijderen" CssClass="btn btn-primary" runat="server" Text="Delete" />

        <asp:HiddenField ID="formaction" runat="server" Value="UPDATE" />
        <div id="tekst" runat="server">
        </div>
        <asp:Button ID="ButtonSave" CssClass="btn btn-primary btn-block" runat="server" Text="Save" />

        <br />
        <div id="resultaat" runat="server">
        </div>

    </form>
</asp:Content>

