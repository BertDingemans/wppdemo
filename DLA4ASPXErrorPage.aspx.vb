
Partial Class DLA4ASPXErrorPage
    Inherits System.Web.UI.Page

    Protected Sub Page_PreInit(sender As Object, e As EventArgs) Handles Me.PreInit
        Me.MasterPageFile = ConfigurationManager.AppSettings("MasterPage")
    End Sub
End Class
