Imports DLAFormFactory.DLAFormfactory

Partial Class FrmDetail
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim objFF18 As New FormFactory2018()
        Dim strForm As String = ""
        Dim strDiagram As String = ""
        Dim strModule As String = Request.QueryString("module").ToUpper

        If Not IsNothing(Request.QueryString("module")) Then
            strForm = "Detail_" & Request.QueryString("module")
            If Request.QueryString("module").ToUpper = "DIAGRAM" Then
                strDiagram = WPPHelper.Diagram2Map(Request.QueryString("id"), ConfigurationManager.AppSettings("eap_connection"))
            End If
        End If
        If Not IsNothing(Request.QueryString("webformid")) Then
            strForm = Request.QueryString("webformid")
        End If
        If Not IsNothing(Request.QueryString("webpage")) Then
            objFF18.MakeContent(strForm, Request.QueryString("webpage"))
        Else
            objFF18.MakeForm(strForm, DLAHelperClass.VerwerkCollections(HttpContext.Current.Request.Form(), HttpContext.Current.Request.QueryString()))
        End If


        Dim strText As String
        strText = objFF18.Controls2HTML("<div class=""col-lg-12 mb-12""><div class=""card h-100""><h4 class=""card-header"">#controllabel#</h4><div class=""card-body"">#control#</div></div></div>")
        'strText = objFF18.Controls2HTML("<h4 class=""card-header"">#controllabel#</h4><div>#control#</div></div></div>")

        Dim strKruimelspoor = DLAHelperClass.KruimelSpoor(strModule, Request.QueryString("id"))
        If strModule.ToUpper().Contains("GLOSSARY") = False Then
            Me.KruimelspoorTop.InnerHtml = "<div class=""row"" >" & strKruimelspoor & "</div>"
        Else
            Me.KruimelspoorTop.Visible = False
        End If

        strText += strDiagram
        strText = WPPHelper.VerwerkVerwijzingen(strText)
        Me.content.InnerHtml = "<div class=""row"" >" & strText & "</div>"
        If strText.Length < 400 Then
            Me.content.InnerHtml = "<h1>Ben je geautoriseerd om deze content te bekijken? Log in of ga naar de <a href='contactnl.aspx' >Contactpagina</a> voor inschrijven<h1><h2>Not found are you authorized to view the content</h2>"
        End If
        If Not Request.Browser.IsMobileDevice Then
            'trefwoorden toevoegen
            Me.MetaKeywords = objFF18.Trefwoorden
            Me.MetaDescription = objFF18.Samenvatting
        End If
    End Sub

    Protected Sub Page_PreInit(sender As Object, e As EventArgs) Handles Me.PreInit
        Me.MasterPageFile = ConfigurationManager.AppSettings("MasterPage")
    End Sub

    Private Sub FrmDetail_LoadComplete(sender As Object, e As EventArgs) Handles Me.LoadComplete

    End Sub
End Class
