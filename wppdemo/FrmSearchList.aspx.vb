Imports DLAFormFactory.DLAFormfactory

Partial Class FrmSearchGlossary
    Inherits System.Web.UI.Page

    Protected Sub Page_Init(sender As Object, e As EventArgs) Handles Me.Init
        'Dim objVW As New ViewerFactory()
        'Me.content.InnerHtml = objVW.Search(Request.QueryString("Module").ToUpper(), "")
        Me.SearchFor.ToolTip = "Zoeken op trefwoord"
        Me.LabelZoekNaar.Text = "Zoek trefwoord in " & Request.QueryString("Module").ToLower()
        Me.content.InnerHtml = "<br><br><div class=""alert alert-info"" ><strong>Info!</strong>Geef een trefwoord voor filteren of toon alle elementen.</div>"
        If Not IsNothing(Request.QueryString("SearchFor")) Then
            Me.SearchFor.Text = Request.QueryString("SearchFor")
        End If
        If Not IsNothing(Request.QueryString("Mode")) Then
            If Request.QueryString("Mode").ToUpper() = "DIRECT" Then
                ExecuteSearch()
            End If
        End If



    End Sub

    Protected Sub Page_PreInit(sender As Object, e As EventArgs) Handles Me.PreInit
        Me.MasterPageFile = ConfigurationManager.AppSettings("MasterPage")
    End Sub
    Protected Sub ExecuteSearch()
        Dim objFF18 As New FormFactory2018()

        objFF18.MakeForm("Search_" & Request.QueryString("module"), ASPControlFactory.Controls2ParameterContainer(Me.Form.Controls))
        'Me.content.InnerHtml = WPPHelper.HtmlAndSearch("<div class=""row"">" & objFF18.Controls2HTML() & "</div>", Me.SearchFor.Text, "", "")
        Me.content.InnerHtml = "<div class=""row"">" & objFF18.Controls2HTML() & "</div>"

    End Sub

    Protected Sub ButtonSearch_Click(sender As Object, e As EventArgs) Handles ButtonSearch.Click
        ExecuteSearch()
    End Sub
End Class
