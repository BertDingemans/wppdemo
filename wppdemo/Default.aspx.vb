
Partial Class _Default
    Inherits System.Web.UI.Page

    Private Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If ConfigurationManager.AppSettings("ErrorBeheerPagina") = "Ja" Then
            Response.Redirect("frmBeheer.aspx")
        Else
            Response.Redirect(ConfigurationManager.AppSettings("starturl"))
        End If
    End Sub
End Class
