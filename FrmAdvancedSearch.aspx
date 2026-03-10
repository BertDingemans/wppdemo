<%@ Page Title="" Language="VB" MasterPageFile="~/bootstrap.master" AutoEventWireup="false" CodeFile="FrmAdvancedSearch.aspx.vb" Inherits="FrmAdvancedSearch" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <form id="entry" runat="server">
        <div id="content" runat="server">
            <h3>Search for...</h3>

            <div class="mb-4" id="accordion" role="tablist" aria-multiselectable="true">
                <div class="card">
                    <div class="card-header" role="tab" id="headingThree">
                        <h5 class="mb-0">
                            <a class="collapsed" data-toggle="collapse" data-parent="#accordion" href="#collapseThree" aria-expanded="false" aria-controls="collapseThree">Stereotypes</a>
                        </h5>
                    </div>
                    <div id="collapseThree" class="collapse show" role="tabpanel" aria-labelledby="headingThree">
                        <div class="card-body">
                            <table>
                                <tr>
                                    <td>
                                        <asp:CheckBoxList ID="CheckBoxListStereoTypes" runat="server" RepeatColumns="3"></asp:CheckBoxList>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="vertical-align: top;">
                                        <asp:ImageButton ID="ImageButtonStereoTypes" ImageUrl="~/Images/export.gif" ToolTip="Toggle selection in checkboxes" runat="server"></asp:ImageButton></td>
                                </tr>
                            </table>
                        </div>
                    </div>
                </div>

                <div class="card">
                    <div class="card-header" role="tab" id="headingOne">
                        <h5 class="mb-0">
                            <a data-toggle="collapse" data-parent="#accordion" href="#collapseOne" aria-expanded="false" aria-controls="collapseOne">Operators</a>
                        </h5>
                    </div>

                    <div id="collapseOne" class="collapse" role="tabpanel" aria-labelledby="headingOne">
                        <div class="card-body">
                            <table>
                                <tr>
                                    <td>
                                        <asp:RadioButtonList ID="RadioButtonCombineer" runat="server" RepeatColumns="3">
                                            <asp:ListItem Selected="True" Value="And">AND</asp:ListItem>
                                            <asp:ListItem Value="And Not"> &nbsp;AND NOT</asp:ListItem>
                                            <asp:ListItem Value="Or"> &nbsp;OR</asp:ListItem>
                                            <asp:ListItem Value="Or Not"> &nbsp;OR NOT</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                </tr>
                            </table>

                        </div>
                    </div>
                </div>
                <div class="card">
                    <div class="card-header" role="tab" id="headingTwo">
                        <h5 class="mb-0">
                            <a class="collapsed" data-toggle="collapse" data-parent="#accordion" href="#collapseTwo" aria-expanded="false" aria-controls="collapseTwo">Fields
                            </a>
                        </h5>
                    </div>
                    <div id="collapseTwo" class="collapse" role="tabpanel" aria-labelledby="headingTwo">
                        <div class="card-body">
                            <table>
                                <tr>
                                    <td>Zoek in velden</td>
                                    <td>
                                        <asp:CheckBoxList ID="CheckBoxListWhereFields" runat="server" RepeatColumns="5">
                                            <asp:ListItem Selected="True" Value="Name">Name</asp:ListItem>
                                            <asp:ListItem Selected="True" Value="Note">Notes</asp:ListItem>
                                            <asp:ListItem Selected="True" Value="Stereotype">Stereotype</asp:ListItem>
                                            <asp:ListItem Selected="True" Value="Alias">Alias</asp:ListItem>
                                        </asp:CheckBoxList>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                </div>
                <div class="card">
                    <div class="card-header" role="tab" id="headingFour">
                        <h5 class="mb-0">
                            <a class="collapsed" data-toggle="collapse" data-parent="#accordion" href="#collapseFour" aria-expanded="false" aria-controls="collapseFour">Packages</a>
                        </h5>
                    </div>
                    <div id="collapseFour" class="collapse shadow" role="tabpanel" aria-labelledby="headingFour">
                        <div class="card-body">
                            <table>
                                <tr>
                                    <td>
                                        <asp:CheckBoxList ID="CheckBoxListPackages" runat="server" RepeatColumns="3"></asp:CheckBoxList>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="vertical-align: top;">
                                        <asp:ImageButton ID="ImageButtonPackages" ImageUrl="~/Images/export.gif" ToolTip="Toggle selection in checkboxes" runat="server"></asp:ImageButton></td>
                                </tr>
                            </table>
                        </div>
                    </div>
                </div>
            </div>
            <div>
                <table>
                    <tr>
                        <td>Advanced search:</td>
                        <td>
                            <asp:TextBox ID="SearchFor1" TabIndex="1" runat="server" Width="282px" AccessKey="Z"></asp:TextBox></td>
                        <td>
                        <td>
                            <asp:TextBox ID="SearchFor2" TabIndex="1" runat="server" Width="282px" AccessKey="Z"></asp:TextBox></td>
                        <td>
                            <asp:TextBox ID="SearchFor3" TabIndex="1" runat="server" Width="282px" AccessKey="Z"></asp:TextBox>

                        </td>
                    </tr>
                    <tr>
                        <td colspan="99">
                            <asp:Button ID="ButtonSearch" runat="server" CssClass="btn btn-primary btn-block  " Text="Search" />
                            <div class="alert alert-info"><strong>Info! </strong>Give a search value.</div>
                        </td>
                    </tr>
                </table>
            </div>
            <br />
            <div id="report" runat="server">
            </div>
        </div>
    </form>
</asp:Content>

