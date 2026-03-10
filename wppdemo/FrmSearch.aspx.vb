Imports DLAFormfactory
Imports DLAFormfactory.DLAFormfactory


Partial Class FrmSearch
    Inherits System.Web.UI.Page

    Protected Sub ButtonSearch_Click(sender As Object, e As EventArgs) Handles ButtonSearch.Click
        ExecuteSearch()
    End Sub

    Protected Sub ExecuteSearch()
        Dim objFF18 As New FormFactory2018()

        objFF18.MakeForm("Search_" & Request.QueryString("module"), ASPControlFactory.Controls2ParameterContainer(Me.Form.Controls))
        'Me.content.InnerHtml = WPPHelper.HtmlAndSearch("<div class=""row"">" & objFF18.Controls2HTML() & "</div>", Me.SearchFor.Text, "", "")
        Me.content.InnerHtml = "<div class=""row"">" & objFF18.Controls2HTML() & "</div>"

    End Sub

    Protected Sub Page_PreInit(sender As Object, e As EventArgs) Handles Me.PreInit
        Me.MasterPageFile = ConfigurationManager.AppSettings("MasterPage")
    End Sub
End Class
