Imports DLAFormFactory.DLAFormfactory
Imports DLAFormFactory
Partial Class FrmList
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        'Dim objVW As New ViewerFactory()
        'Dim objFF18 As New FormFactory2018()

        'objFF18.MakeForm("LIST_" & Request.QueryString("module"))
        'Me.content.InnerHtml = objFF18.Controls2HTML()

        ''Me.content.InnerHtml = objVW.List(Request.QueryString("module"))
        ''Me.Title = "List for " & Request.QueryString("module")
        Dim objFF18 As New FormFactory2018()

        objFF18.MakeForm("List_" & Request.QueryString("module"), ASPControlFactory.Controls2ParameterContainer(Me.Form.Controls))
        Me.content.InnerHtml = objFF18.Controls2HTML()
    End Sub

    Protected Sub Page_PreInit(sender As Object, e As EventArgs) Handles Me.PreInit
        Me.MasterPageFile = ConfigurationManager.AppSettings("MasterPage")
    End Sub
End Class
