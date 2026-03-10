<%@ Page Title="ArchiMate search" Language="VB" MasterPageFile="~/bootstrap.master" AutoEventWireup="false" CodeFile="FrmArchiMateSearch.aspx.vb" Inherits="FrmAdvancedSearch" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <form id="entry" runat="server">
        <div id="content" runat="server">
            <h3>Zoek naar...</h3>
            <div>
                <table>
                    <tr>
                        <td>ArchiMate zoeken:</td>
                        <td>
                            <asp:TextBox ID="SearchFor1" TabIndex="1" runat="server" Width="282px" AccessKey="Z"></asp:TextBox></td>
                        <td>
                        <td>
                            <asp:TextBox ID="SearchFor2" TabIndex="1" runat="server" Width="282px" AccessKey="Z"></asp:TextBox></td>
                        <td>
                            <asp:TextBox ID="SearchFor3" TabIndex="1" runat="server" Width="282px" AccessKey="Z"></asp:TextBox>
                            <asp:Button ID="ButtonSearch" runat="server" CssClass="btn btn-primary " Text="Zoeken" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="99">
                            <br>
                            <br>
                            <div class="alert alert-info"><strong>Info! </strong>Vul eerst je zoekopdracht in en klik op zoeken.</div>
                        </td>
                    </tr>
                </table>
            </div>

            <div class="mb-4" id="accordion" role="tablist" aria-multiselectable="true">
                <div class="card">
                    <div class="card-header" role="tab" id="headingThree">
                        <h5 class="mb-0">
                            <a class="collapsed" data-toggle="collapse" data-parent="#accordion" href="#collapseThree" aria-expanded="true" aria-controls="collapseThree">ArchiMate Stereotypes</a>
                        </h5>
                    </div>
                    <div id="collapseThree" class="collapse show" role="tabpanel" aria-labelledby="headingThree">
                        <div class="card-body">
                                     <asp:CheckBoxList ID="CheckBoxListStereoTypes" runat="server" RepeatColumns="3"></asp:CheckBoxList>
                                     <asp:ImageButton ID="ImageButtonStereoTypes" ImageUrl="~/Images/export.gif" ToolTip="Toggle selection in checkboxes" runat="server"></asp:ImageButton></td>
 
                        </div>
                    </div>
                </div>
                <div class="card">
                    <div class="card-header" role="tab" id="headingOne">
                        <h5 class="mb-0">
                            <a data-toggle="collapse" data-parent="#accordion" href="#collapseOne" aria-expanded="false" aria-controls="collapseOne">Operatoren</a>
                        </h5>
                    </div>

                    <div id="collapseOne" class="collapse" role="tabpanel" aria-labelledby="headingOne">
                        <div class="card-body">
                            <table>
                                <tr>
                                    <td>Filter criteria</td>
                                    <td>
                                        <asp:RadioButtonList ID="RadioButtonCombineer" runat="server" RepeatColumns="3">
                                            <asp:ListItem Selected="True" Value="And">EN</asp:ListItem>
                                            <asp:ListItem Value="And Not"> &nbsp;EN NIET</asp:ListItem>
                                            <asp:ListItem Value="Or"> &nbsp;OF</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">Meerdere zoektermen worden gecombineerd obv de criteria</td>
                                </tr>
                            </table>

                        </div>
                    </div>
                </div>
                <div class="card">
                    <div class="card-header" role="tab" id="headingTwo">
                        <h5 class="mb-0">
                            <a class="collapsed" data-toggle="collapse" data-parent="#accordion" href="#collapseTwo" aria-expanded="false" aria-controls="collapseTwo">Velden
                            </a>
                        </h5>
                    </div>
                    <div id="collapseTwo" class="collapse" role="tabpanel" aria-labelledby="headingTwo">
                        <div class="card-body">
                            <table>
                                <tr>
                                    <td>Velden waarin te zoeken</td>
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
            </div>
            <br />
            <div id="report" runat="server">
            </div>
        </div>
    </form>
</asp:Content>

