<%@ Page Title="" Language="VB" MasterPageFile="~/Bootstrap.master" AutoEventWireup="false" CodeFile="FileExplorer.aspx.vb" Inherits="FileExplorer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <form id="ëntryform" runat="server" >
        <h1>File Explorer</h1>
    <asp:Button CssClass="btn  btn-primary" ID="UploadFilesButton" runat="server" Text="Upload directory" />
        <asp:Button CssClass="btn btn-primary" ID="ImagesFilesButton" runat="server" Text="Images directory" />
         <a href="FrmUploadFotos.aspx" class="btn btn-primary" >Upload files</a>
        <asp:CheckBox ID="CheckBoxImages" runat="server" Text="Display as image" />
    <div id="listFiles" runat ="server" ></div>
       
        </form>
</asp:Content>

