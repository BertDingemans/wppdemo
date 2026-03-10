<%@ Page Title="" Language="VB" MasterPageFile="~/bootstrap.master" EnableEventValidation="false" AutoEventWireup="false" CodeFile="Search.aspx.vb" Inherits="Search" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <form id="entry" runat="server">
        <div class="form-group">
            <label class="control-label col-sm-2" for="searchfor">Search for:</label>
            <div class="col-sm-10">
                <asp:TextBox ID="SearchFor" TabIndex="1" runat="server" Width="100%" AccessKey="S"></asp:TextBox>
            </div>
        </div>
        <div class="form-group">
            <div class="col-sm-offset-10 col-sm-10">
                <asp:Button ID="ButtonSearch" runat="server" CssClass="btn btn-primary " Text="Search" />&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Button ID="ButtonAdvanced" runat="server" CssClass="btn btn-secondary "  Text="Advanced search" PostBackUrl="FrmAdvancedSearch.aspx" />

            </div>
            <div class="col-sm-offset-2 col-sm-2">
             </div>
        </div>
        <hr />
        <div id="content" runat="server">
            <br>
            <br>
            <div class="alert alert-info"><strong>Info! </strong>Please enter a search term and do a search to display results.</div>
        </div>
    </form>

</asp:Content>

