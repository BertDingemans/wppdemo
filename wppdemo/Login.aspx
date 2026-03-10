<%@ Page Title="" Language="VB" MasterPageFile="~/Bootstrap.master" AutoEventWireup="false" CodeFile="Login.aspx.vb" Inherits="Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="ftco-consultation ftco-section img" style="background-image: url(images/ibg02.JPG);">
        <div class="overlay"></div>
        <div class="container">
            <div class="row d-md-flex justify-content-end">
                <div class="col-md-6 half ftco-animate heading-section">
                    <form id='contactform' name='contactform' method="post" runat="server" class="consultation">
                        <div id="reactieverwerken" class="bg-light" runat="server"></div>
                        <div id="labelmelding" name="labelmelding" runat="server"></div>
                        <asp:Panel ID="Login" runat="server">
                            <h4 id="login" class="mb-4">Login</h4>
                            <div class="form-group">
                                <label class="col-form-label" id="logintext" style="color: white;">Give email and password</label>
                                <input type="text" name="loginname" id="loginname" class="form-control" runat="server" required placeholder="Email">
                            </div>
                            <div class="form-group">
                                <label class="col-form-label" id="passwordtext" style="color: white;">Give password</label>
                                <input type="password" name="password" id="password" class="form-control" runat="server" placeholder="Password">
                            </div>
                            <div class="form-group">
                                <Label style="color: white;" >By logging in you agree with functional cookies</Label>
                                <asp:Button class="btn btn-primary btn-block" ID="ButtonLogin" runat="server" Text="Login" />
                                <asp:Button class="btn btn-primary btn-block" ID="ButtonSwitchNewPanel" runat="server" Text="Change password" />
                                <asp:Button class="btn btn-primary btn-block" ID="ButtonGeneratePassword" runat="server" Text="Generate new password" ToolTip="Genereer een nieuw wachtwoord als je je huidige vergeten bent, je krijgt dan een mail" />
                                <asp:Button class="btn btn-primary btn-block" ID="ButtonUitloggen" CausesValidation="false" runat="server" Text="Logout" ToolTip="Door uit te loggen wissen we je sessie data" />
                            </div>
                        </asp:Panel>
                                
 
                        <asp:Panel ID="NewPasswordpanel" runat="server">
                            <h4 id="nieuwwachtwoordmelding" class="mb-4">New password</h4>
                            <div class="form-group">
                                <label class="col-form-label" id="oldpasswordtxt" style="color: white;">Give old password</label>
                                <input type="password" name="oldpassword" id="oldpassword" class="form-control" runat="server">
                            </div>
                            <div class="form-group">
                                <label class="col-form-label" id="newpasswordtxt" style="color: white;">Give new password</label>
                                <input type="password" name="newpassword" id="newpassword" class="form-control" runat="server">
                            </div>
                            <div class="form-group">
                                <label class="col-form-label" id="checkpasswordtxt" style="color: white;">Reenter new password</label>
                                <input type="password" name="checkpassword" id="checkpassword" class="form-control" runat="server">
                            </div>

                            <div class="form-group">
                                <asp:Button class="btn btn-primary btn-block" ID="ButtonUpDateWachtwoord" runat="server" Text="Set new password" />
                            </div>
                        </asp:Panel>
                    </form>
                </div>
            </div>
        </div>
    </section>

</asp:Content>

