<%@ Page Title="" Language="VB" MasterPageFile="~/Bootstrap.master" AutoEventWireup="false"
    CodeFile="FrmExplorer.aspx.vb" Inherits="FrmExplorer" EnableSessionState="False" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <form id="entryform" runat="server">
        <div>
            <table>
                <tr>
                    <td>
                        <div runat="server" id="messagebox" class="alert alert-warning" role="alert">
                            <h2>Explorer is loading!!</h2>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td style="width: 609px">
                        <h3>Parent and filter</h3>
                        <asp:CheckBox ID="CheckBoxRootOnly" runat="server" Text="Only load root elements" checked="true" /><br />
                        Domain:<asp:RadioButtonList ID="package_id" Width="100%" runat="server"></asp:RadioButtonList>
                        Filter: <asp:TextBox ID="TextBoxFilter" runat="server" Width="100%" Height="25px"></asp:TextBox>
                        <asp:Button CssClass="btn btn-primary" ID="ButtonFilter" runat="server" Text="Select a domain and load the explorer" />
                    </td>
                </tr>
            </table>
        </div>
        <asp:TreeView ID="ElementsTreeView" CssClass="DDControl" BackColor="#ffffcc" EnableClientScript="true"
            PopulateNodesFromClient="true" OnTreeNodePopulate="PopulateNode" BorderStyle="Solid"
            Target="Display" runat="server" SelectedNodeStyle-BackColor="#ffff66" ShowLines="true">
            <Nodes>
                <asp:TreeNode Text="Repository" Value="Repository" PopulateOnDemand="True" ImageUrl="images/help.gif"
                    NavigateUrl="~/frmBlank.aspx" />
            </Nodes>
        </asp:TreeView>


        <h3>Select elements</h3>
        <div>
            <table>

                <tr>
                    <td>

                        <asp:CheckBoxList ID="CheckBoxElements" runat="server" RepeatDirection="Vertical"
                            RepeatColumns="1" CellSpacing="5">
                        </asp:CheckBoxList>
                        <asp:ImageButton ID="ImageButtonElements" ImageUrl="Images/doc.gif" ToolTip="Switch" runat="server"></asp:ImageButton>
                    </td>
                </tr>
            </table>
        </div>
    </form>
</asp:Content>
