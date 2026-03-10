<%@ Page Title="" Language="VB" MasterPageFile="~/bootstrap.master" AutoEventWireup="false" ValidateRequest="false" CodeFile="FormFactoryExplorer.aspx.vb" Inherits="FrmFactoryExplorer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <form id="entryform" runat="server" method="post">

        <div class="row">
            <div class="col-lg-4 mb-4">
                <asp:TreeView ID="ElementsTreeView" BackColor="#ffffcc" EnableClientScript="true"
                    PopulateNodesFromClient="true" OnTreeNodePopulate="PopulateNode" BorderStyle="Solid" Target="Display"
                    runat="server" SelectedNodeStyle-BackColor="#ffff66" ShowLines="true" Width="100%">
                    <Nodes>
                        <asp:TreeNode Text="Repository" Value="Repository" PopulateOnDemand="True"  ImageUrl="images/help.gif"
                            NavigateUrl="~/frmBlank.aspx" />
                    </Nodes>
                </asp:TreeView>

                <div class="mb-4" id="accordion" role="tablist" aria-multiselectable="true">
                    <div class="card">
                        <div class="card-header" role="tab" id="headingOne">
                            <h5 class="mb-0">
                                <a data-toggle="collapse" data-parent="#accordion" href="#collapseOne" aria-expanded="true" aria-controls="collapseOne">Search</a>
                            </h5>
                        </div>
                    </div>
                    <div id="collapseOne" class="collapse show" role="tabpanel" aria-labelledby="headingOne">
                        <div class="card-body">
                            <table>
                                <tr>
                                    <td>
                                        <h3>Filter</h3>
                                        <asp:TextBox ID="TextBoxFilter" runat="server" Width="100%" Height="25px"></asp:TextBox>
                                        <asp:Button ID="ButtonFilter" CausesValidation="False" runat="server" CssClass="btn btn-primary " Text="Filter and Load" />

                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                    <div class="card">
                        <div class="card-header" role="tab" id="headingTwo">
                            <h5 class="mb-0">
                                <a data-toggle="collapse" data-parent="#accordion" href="#collapseTwo" aria-expanded="false" aria-controls="collapseTwo">Selected modules</a>
                            </h5>
                        </div>
                    </div>
                    <div id="collapseTwo" class="collapse show" role="tabpanel" aria-labelledby="headingTwo">
                        <div class="card-body">
                            <table>
                                <tr>
                                    <td>
                                        <h3>Selected</h3>
                                        <asp:CheckBoxList ID="CheckBoxElements" runat="server" RepeatDirection="Horizontal"
                                            RepeatColumns="2" CellSpacing="5">
                                            <asp:ListItem Value="Content" Text="Content" Selected="True" />
                                            <asp:ListItem Value="Menu" Text="Menus" Selected="False" />
                                            <asp:ListItem Value="Formulier" Text="Forms" Selected="False" />
                                            <asp:ListItem Value="Control" Text="Controls" Selected="False" />
                                            <asp:ListItem Value="Gebruiker" Text="Users" Selected="False" />
                                            <asp:ListItem Value="Niveau" Text="Levels" Selected="False" />
                                            <asp:ListItem Value="Opzoeklijst" Text="Codelists" Selected="False" />
                                        </asp:CheckBoxList>

                                    </td>
                                    <td>
                                        <asp:ImageButton ID="ButtonElements" ImageUrl="~/Images/export.gif" ToolTip="Toggle selection in checkboxes" CausesValidation="false" runat="server"></asp:ImageButton></td>
                                </tr>
                            </table>
                        </div>
                    </div>
                    <div class="card">
                        <div class="card-header" role="tab" id="headingThree">
                            <h5 class="mb-0">
                                <a data-toggle="collapse" data-parent="#accordion" href="#collapseThree" aria-expanded="false" aria-controls="collapseThree">Functions</a>
                            </h5>
                        </div>
                    </div>
                    <div id="collapseThree" class="collapse show" role="tabpanel" aria-labelledby="headingThree">
                        <div class="card-body">
                            <table>
                                <tr>
                                    <td>
                                        <asp:CheckBoxList ID="CheckBoxOperations" runat="server" RepeatDirection="Horizontal"
                                            RepeatColumns="2" CellSpacing="5">
                                            <asp:ListItem Value="Add" Text="Add newn" Selected="True" />
                                            <asp:ListItem Value="Children" Text="Load siblings" Selected="False" />
                                            <asp:ListItem Value="Expand" Text="Auto expand" Selected="True" />
                                        </asp:CheckBoxList>
                                    </td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <asp:Button ID="Button1" runat="server" Text="Explorer view for selection" OnClientClick="window.open('FrmExplorer.aspx', 'Repo expolor', 'width=300,height=600.left=1,top=1');" /></td>
                                </tr>
                            </table>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-lg-8 mb-8">
                <div class="card h-100">
                    <h4 class="card-header">Formfactory detail</h4>
                    <div class="card-body">
                        <asp:HiddenField ID="formaction" runat="server" Value="UPDATE" />
                        <asp:Button ID="ButtonToevoegen" CssClass="btn btn-primary" runat="server" Text="Add" />
                        <asp:Button ID="ButtonMuteren" CssClass="btn btn-primary" runat="server" Text="Modify" />
                        <asp:Button ID="ButtonVerwijderen" CssClass="btn btn-primary" runat="server" Text="Delete" />
                        <hr />
                        <div id="formjavacript" runat="server"></div>

                        <div id="detailpagina" runat="server">
                        </div>
                        <asp:Button ID="ButtonSave" CssClass="btn btn-primary" runat="server" Text="Save" OnClientClick="return validateForm();" />
                        <asp:Button ID="ButtonAnnuleren" CausesValidation="false"  CssClass="btn btn-secondary" runat="server" Text="Cancel" OnClientClick="document.entryform.reset()" />

                    </div>
                    <div class="card-footer">
                                         
 
                    </div>
                </div>
            </div>
        </div>
    </form>
</asp:Content>

