
Imports DLAFormFactory.DLAFormfactory
Partial Class InteractoryWPPEN
    Inherits System.Web.UI.Page

    Public Sub New()

    End Sub

    Private Sub InteractoryWPPEN_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim objFF18 As New FormFactory2018()
        objFF18.MakeContent("Detail_webcontent", "WelcomeEN")
        Me.text.InnerHtml = objFF18.Controls2HTML("#control#")

    End Sub
End Class
