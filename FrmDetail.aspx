<%@ Page Title="" Language="VB" MasterPageFile="~/bootstrap.master" AutoEventWireup="false" CodeFile="FrmDetail.aspx.vb" Inherits="FrmDetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <form id="form1" runat="server">
        <div class="col-lg-12 mb-12">

            <div class="alert alert-success " id="KruimelspoorTop" runat="server">
            </div>

            <div id="content" runat="server">
            </div>

        </div>
        <hr />
    </form>
    <script>
        $(document).ready(function () {
            $('[data-toggle="tooltip"]').tooltip();
        });
    </script>
</asp:Content>

