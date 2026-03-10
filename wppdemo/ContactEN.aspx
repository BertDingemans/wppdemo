<%@ Page Title="" Language="VB" MasterPageFile="~/Bootstrap.master" AutoEventWireup="false" CodeFile="ContactEN.aspx.vb" Inherits="ContactEN" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <form id='contactform' name='contactform' method="post" runat="server" class="consultation">
                       <div class="col-12 justify-content-center mb-4">
                            <h2 id="Keuze" class="mb-4">I want to?</h2>
                            <asp:Button CssClass="btn btn-primary btn-block" ID="ButtonNieuwsbrief" runat="server" Text="Subscribe me to the newsletter" />
                            <asp:Button CssClass="btn btn-primary btn-block" ID="ButtonVraag" runat="server" Text="I have a question" />

                        </div>
 
        <section class="ftco-consultation ftco-section img" style="background-image: url(images/ibg02.JPG);">
            <div class="container">
                <div class="row d-md-flex justify-content-end">
                    <div class="col-12 ">
                        <div id="reactieverwerken" class="bg-light" runat="server"></div>
 
                        <asp:Panel ID="PanelNieuwsBrief" runat="server">
                            <h4 id="mailing" class="mb-4">Subscribe for the newsletter</h4>
                            <div class="form-group">
                                <input type="text" name="emailnieuwsbrief" class="form-control" placeholder="Your email address">
                            </div>
                            <div class="form-group">
                                <label class="col-form-label" id="controlemailing" style="color: black;">Give the digits from 0 to 3</label>
                                <input type="text" name="controlemailingetal" class="form-control" placeholder="Type, 0,1,2,3">
                            </div>

                            <div class="form-group">
                                <asp:Button class="btn btn-primary btn-block" ID="ButtonEmailing" runat="server" Text="Subscribe for mailinglist" />
                            </div>
                        </asp:Panel>

                        <asp:Panel ID="PanelVraag" runat="server">
                            <h4 id="contacttitel" runat="server" class="mb-4">I have a question</h4>
                            <h4><a href="mailto:bert@data-docent.nl">Send a direct mail to bert@data-docent.nl</a></h4>
                            <div class="form-group">
                                <input type="text" name="naam" class="form-control" placeholder="Name">
                            </div>
                            <div class="form-group">
                                <input type="text" name="email" class="form-control" placeholder="Email address">
                            </div>
                            <div class="form-group">
                                <input type="text" name="onderwerp" class="form-control" placeholder="Subject">
                            </div>
                            <div class="form-group">
                                <label class="col-form-label" id="controle" style="color: black;">Give the last five digits of31451256</label>
                                <input type="text" name="controlegetal" class="form-control" placeholder="Last digits of 31451256">
                            </div>

                            <div class="form-group"
                                <label class="col-form-label" id="vraag" style="color: black;">What is your question or remark</label>
                               <asp:TextBox ID="beschrijving" runat="server" CssClass="form-control" Rows="5" TextMode="MultiLine"></asp:TextBox>
                            </div>
                            <div class="form-group">
                                <asp:Button class="btn btn-secondary btn-block" ID="ButtonVraagVersturen" runat="server" Text="Send question" />
                            </div>
                        </asp:Panel>
                    </div>
                </div>
            </div>
        </section>
    </form>


</asp:Content>

