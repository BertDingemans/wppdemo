<%@ Page Title="" Language="VB" MasterPageFile="~/bootstrap.master" AutoEventWireup="false" CodeFile="FrmContentSearch.aspx.vb" Inherits="FrmContentSearch" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <form id="entry" runat="server">
        <div id="content" runat="server">
            <h3>Search in content for...</h3>
            <div class="mb-4" id="accordion" role="tablist" aria-multiselectable="true">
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
                                    <td>Filter criteria</td>
                                    <td>
                                        <asp:RadioButtonList ID="RadioButtonCombineer" runat="server" RepeatColumns="3">
                                            <asp:ListItem Selected="True" Value="And">EN</asp:ListItem>
                                            <asp:ListItem Value="And Not">&nbsp;EN NIET</asp:ListItem>
                                            <asp:ListItem Value="Or">&nbsp;OF</asp:ListItem>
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
                            <a class="collapsed" data-toggle="collapse" data-parent="#accordion" href="#collapseTwo" aria-expanded="false" aria-controls="collapseTwo">Subjects
                            </a>
                        </h5>
                    </div>
                    <div id="collapseTwo" class="collapse show" role="tabpanel" aria-labelledby="headingTwo">
                        <div class="card-body">
                            <table>
                                <tr>
                                    <td>
                                        <asp:CheckBoxList ID="CheckBoxListWebSection" runat="server" RepeatColumns="4">
                                        </asp:CheckBoxList>
                                </tr>
                                <tr>
                                    </td>
                                                                        <td style="vertical-align: top;">
                                                                            <asp:ImageButton ID="ImageButtonWebSection" ImageUrl="~/Images/export.gif" ToolTip="Toggle selectie in checkboxes" runat="server"></asp:ImageButton>
                                                                        </td>

                                </tr>
                            </table>
                        </div>
                    </div>
                </div>
                <div class="card">
                    <div class="card-header" role="tab" id="headingThree">
                        <h5 class="mb-0">
                            <a class="collapsed" data-toggle="collapse" data-parent="#accordion" href="#collapseThree" aria-expanded="false" aria-controls="collapseThree">Soorten</a>
                        </h5>
                    </div>
                    <div id="collapseThree" class="collapse show" role="tabpanel" aria-labelledby="headingThree">
                        <div class="card-body">
                            <table>
                                <tr>
                                    <td>
                                        <asp:CheckBoxList ID="CheckBoxListProjectSection" runat="server" RepeatColumns="4"></asp:CheckBoxList>
                                    </td>
                                </tr>
                                <tr>

                                    <td style="vertical-align: top;">
                                        <asp:ImageButton ID="ImageButtonProjectSection" ImageUrl="~/Images/export.gif" ToolTip="Toggle selectie in checkboxes" runat="server"></asp:ImageButton>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                </div>
            </div>
            <div>
                <table>
                    <tr>
                        <td>Content search:</td>
                        <td>
                            <asp:TextBox ID="SearchFor1" TabIndex="1" runat="server" Width="282px" AccessKey="Z"></asp:TextBox>
                        </td>
                        <td>
                        <td>
                            <asp:TextBox ID="SearchFor2" TabIndex="1" runat="server" Width="282px" AccessKey="Z"></asp:TextBox>
                        </td>
                        <td>
                            <asp:TextBox ID="SearchFor3" TabIndex="1" runat="server" Width="282px" AccessKey="Z"></asp:TextBox>

                        </td>
                    </tr>
                    <tr>
                        <td colspan="99">
                            <asp:Button ID="ButtonSearch" runat="server" CssClass="btn btn-primary btn-block  " Text="Search" />
                            <div class="alert alert-info"><strong>Info! </strong>Give a keyword and press search.</div>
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

