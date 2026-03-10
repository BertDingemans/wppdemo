<%@ Page Title="Search for content" Language="VB" MasterPageFile="~/bootstrap.master" EnableEventValidation="false" AutoEventWireup="false" CodeFile="SearchList.aspx.vb" Inherits="SearchList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <form id="entry" runat="server" >
         <asp:Label ID="LabelZoekNaar" for="Searchfor" runat="server" CssClass=" form-label" Text="Search for"></asp:Label>
        <asp:TextBox ID="SearchFor" class="form-control" TabIndex="1" runat="server" AccessKey="Z"></asp:TextBox>
        <div id="extracontentcontrols" visible="false" runat="server">
            <asp:Label ID="Labelwebsection" for="Searchfor" runat="server" CssClass=" form-label" Text="Subject"></asp:Label>
            <asp:DropDownList ID="websection" name="websection" class="form-control" runat="server"></asp:DropDownList>
            <asp:Label ID="LabelProjectsection" for="Searchfor" runat="server" CssClass=" form-label" Text="Type of content"></asp:Label>
            <asp:DropDownList ID="projectsection" Name="projectsection" class="form-control" runat="server"></asp:DropDownList>
        </div>
        <asp:Button ID="ButtonSearch" runat="server" CssClass="btn btn-primary " Text="Search for keyword" />
        <div id="Div1" runat="server">
        </div>
     
<div id="content" runat="server">

</div>


    </form>

</asp:Content>

