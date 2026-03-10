Imports System.IO

Partial Class frmUploadFotos
    Inherits System.Web.UI.Page

    Protected Sub UploadButton_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles UploadButton.ServerClick
        Dim strLocation As String

        Me.melding.InnerHtml = ""
        strLocation = Server.MapPath(Me.RadioButtonListUpload.SelectedValue) & "\"
        If File1.PostedFile.FileName <> "" Then
            File1.PostedFile.SaveAs(strLocation & System.IO.Path.GetFileName(File1.PostedFile.FileName))
        End If

        If File2.PostedFile.FileName <> "" Then
            File2.PostedFile.SaveAs(strLocation & System.IO.Path.GetFileName(File2.PostedFile.FileName))
        End If

        If File3.PostedFile.FileName <> "" Then
            File3.PostedFile.SaveAs(strLocation & System.IO.Path.GetFileName(File3.PostedFile.FileName))
        End If

        If File4.PostedFile.FileName <> "" Then
            File4.PostedFile.SaveAs(strLocation & System.IO.Path.GetFileName(File4.PostedFile.FileName))
        End If

        If File5.PostedFile.FileName <> "" Then
            File5.PostedFile.SaveAs(strLocation & System.IO.Path.GetFileName(File5.PostedFile.FileName))
        End If
        '        MaakTinyMCEImageList()
        Response.Redirect(ConfigurationManager.AppSettings("starturl"))
    End Sub

    Sub MaakTinyMCEImageList()

    End Sub

    Protected Sub Page_PreInit(sender As Object, e As EventArgs) Handles Me.PreInit
        Me.MasterPageFile = ConfigurationManager.AppSettings("MasterPage")
    End Sub
End Class
