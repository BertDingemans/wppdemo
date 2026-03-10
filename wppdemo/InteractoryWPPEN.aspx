<%@ Page Title="" Language="VB" MasterPageFile="~/Bootstrap.master" AutoEventWireup="false" CodeFile="InteractoryWPPEN.aspx.vb" Inherits="InteractoryWPPEN" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="hero-wrap justify-content-center" style="background-image: url('images/ibg02.jpg');" data-stellar-background-ratio="0.4">
        <div class="overlay"></div>
        <div class="container-fluid px-md-12">
            <div class="row no-gutters slider-text js-fullheight align-items-center justify-content-start" data-scrollax-parent="true">
                <div class="col-md-12 ftco-animate">
                    <br />
                    <br />
                    <br />
                    <br />
                    <br />
                    <h2 class="my-4 text-white ">Welcome at the Publication Platform of the Sparx WPP</h2>
                    <br />
                    <br />
                </div>
            </div>
        </div>
    </div>
    <hr class="p-1 mb-2 bg-white text-white" />
    <div class="row">
        <div class="col-lg-12" runat="server" id="text">
            <br />
        </div>
    </div>
    <div class="row">
        <div class="col-lg-6 mb-6">
            <div class="card h-100">
                <h4 class="card-header">Web content</h4>
                <div class="card-body">
                    This website is based on both content and a repository. The webcontent has the following types of documents:
                    <ul>
                        <li><a href="frmSearchList.aspx?module=webcontent&mode=direct&languagecode=EN&searchfor=webvideo">Webvideos</a></li>
                        <li><a href="frmSearchList.aspx?module=webcontent&mode=direct&languagecode=EN&searchfor=whitepaper">Whitepapers</a></li>
                        <li><a href="frmSearchList.aspx?module=webcontent&mode=direct&languagecode=EN&searchfor=addin">Addins for Enterprise Architect</a></li>
                        <li><a href="frmSearchList.aspx?module=webcontent&mode=direct&languagecode=EN&searchfor=script">Scripts for Enterprise Architect</a></li>
                        <li><a href="frmSearchList.aspx?module=webcontent&mode=direct&languagecode=EN&searchfor=repository">Models</a></li>
                    </ul>
                </div>
                <div class="card-footer">
                    <a href="frmSearchList.aspx?module=webcontent&mode=direct"><i>All content</i></a>
                </div>
            </div>
        </div>
        <div class="col-lg-6 mb-6">
            <div class="card h-100">
                <h4 class="card-header">Repository content</h4>
                <div class="card-body">
                    This website is based on both content and a repository. The Repository content is based on samples of models, architectural building blocks, code samples etc. The following entries apply:
                    <ul>
                        <li><a href="FrmDetail.aspx?module=diagram&id=61">Navigation for Architecture Repository</a></li>
                        <li><a href="frmSearchList.aspx?module=package&mode=direct">Package in repository</a></li>
                        <li><a href="frmSearchList.aspx?module=diagram&mode=direct">Diagrams in repository</a></li>
                        <li><a href="frmSearch.aspx?module=element">Elements in repository</a></li>
                        <li><a href="frmExplorer.aspx">Repository explorer</a></li>
                    </ul>
                </div>
                <div class="card-footer">
                    <a href="frmSearch.aspx?module=element">Search all repository elements</a>
                </div>
            </div>
        </div>
    </div>
    <div class="row">
        <hr />
        <div class="col-lg-6">
            <div class="card h-100">
                <h4 class="card-header"><a href="wppen.aspx">Web Viewer for EA</a></h4>
                <img class="img-fluid rounded" src="upload/wpp1.png" alt="" />
            </div>
        </div>

        <div class="col-lg-6">
            <div class="card h-100">
                <h4 class="card-header"><a href="ideaen.aspx">IDEA Open Source AddOn</a></h4>
                <img class="img-fluid rounded" src="upload/ideamapper.png" alt="" />
            </div>
        </div>
    </div>
</asp:Content>

