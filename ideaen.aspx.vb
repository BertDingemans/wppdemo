Imports DLAFormFactory.DLAFormfactory

Partial Class ideanl
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim objFF18 As New FormFactory2018()
        Dim colPara As New DlaParameterContainer()
        colPara.AddParameter("SearchFor", "IDEA", "String")
        colPara.AddParameter("Languagecode", "EN", "String")
        objFF18.MakeForm("Search_Webcontent", colPara)
        Me.articles.InnerHtml = "<div class=""row"">" & objFF18.Controls2HTML() & "</div>"
    End Sub
End Class
