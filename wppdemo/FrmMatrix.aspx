<%@ Page Title="" Language="VB" MasterPageFile="~/bootstrap.master" AutoEventWireup="false" CodeFile="FrmMatrix.aspx.vb" ValidateRequest="False" Inherits="FrmMatrix" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <form id="entry" runat="server">
        <div id="content" runat="server">
            <div class="panel panel-default" id="parameters" runat="server">
                <div class="panel-heading" style="background-color:azure;"><h3>Parameters</h3></div>
            <div class="panel-body">
                 <table>
                    <tr>
                        <td width="50%">
                            <asp:Label ID="VerticalLabel" Text="Filter Vertical" runat="server"></asp:Label><br />
                            <asp:DropDownList ID="DropDownVertical" Width="380px" runat="server"></asp:DropDownList>
                        </td>
                        <td>
                            <asp:Label ID="HorizontalLabel" Text="Filter Horizontal" runat="server"></asp:Label><br />
                            <asp:DropDownList ID="DropDownHorizontal" Width="380px" runat="server"></asp:DropDownList>
                        </td>
                        <td>
                            <asp:Button ID="LoadButton" CssClass="btn btn-primary" runat="server" Text="Load selections" />
                        </td>
                    </tr>
                    <tr>
                        <td width="50%" valign="top">
                            <asp:Label ID="vertical" Text="Vertical" runat="server"></asp:Label><br />
                            <asp:ListBox ID="ListBoxVertical" runat="server" Width="380px" Height="200px" SelectionMode="Multiple"></asp:ListBox><br />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Vertical element is required"
                                ControlToValidate="ListboxVertical" ValidationGroup="Display"></asp:RequiredFieldValidator>
                        </td>
                        <td width="50%" valign="top">
                            <asp:Label ID="Horizontal" Text="Horizontal" runat="server"></asp:Label><br />
                            <asp:ListBox ID="ListBoxHorizontal" runat="server" Width="380px" Height="200px" SelectionMode="Multiple"></asp:ListBox><br />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Horizontal element is required"
                                ControlToValidate="ListboxHorizontal" ValidationGroup="Display"></asp:RequiredFieldValidator>
                            <br />
                        </td>
                        <td>
                            <asp:Button ID="DisplayButton" CssClass="btn btn-primary" runat="server" Text="Display matrix" ValidationGroup="Display" OnClientClick="selectMatrix();" />
                            <br />
                            <asp:CheckBox ID="CheckBoxAssociatieDetail" runat="server" />
                            <asp:Label ID="Label3" runat="server" Text="Display connector type" AssociatedControlID="CheckBoxAssociatieDetail"></asp:Label>
                            <br />
                            <br />
                        </td>
                    </tr>
                </table>
                </div>
            </div>
            <h3>Matrix</h3>
            <div id="matrix" runat="server">
                <asp:Panel ID="DisplayPanel" runat="server" ScrollBars="Auto">
                </asp:Panel>
            </div>

        </div>
    </form>
</asp:Content>
