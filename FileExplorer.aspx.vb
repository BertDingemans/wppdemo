Imports System.Web
Imports System.IO

Partial Class FileExplorer
    Inherits System.Web.UI.Page


    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub

    Private Sub ImagesFilesButton_Click(sender As Object, e As EventArgs) Handles ImagesFilesButton.Click

        ListDir("images/")
    End Sub

    Private Sub ListDir(dir As String)
        Dim strDirectory As String = Server.MapPath(dir)
        Dim strFiles As IEnumerable = Directory.EnumerateFiles(strDirectory)
        Dim strTotal As String = "<h2>" + dir + "</h2><ul>"
        For Each file As String In strFiles
            If CheckBoxImages.Checked() And
                (file.ToLower().Contains(".png") Or
                file.ToLower().Contains(".jpg") Or
                               file.ToLower().Contains(".jpeg") Or
                                              file.ToLower().Contains(".gif")) Then
                strTotal += "<li><img height=200px' src='" + file.Replace(strDirectory, dir) + "' > "
                strTotal += "<a href='" + file.Replace(strDirectory, dir) + "' target='_blank' >" + file + "</a></li>"
            Else
                strTotal += "<li><a href='" + file.Replace(strDirectory, dir) + "' target='_blank' >" + file + "</a></li>"
            End If
            strTotal += "<li><a href='" + file.Replace(strDirectory, dir) + "' target='_blank' >" + file + "</a></li>"
        Next
        strTotal += "</ul>"
        Me.listFiles.InnerHtml = strTotal
    End Sub

    Private Sub UploadFilesButton_Click(sender As Object, e As EventArgs) Handles UploadFilesButton.Click
        ListDir("upload/")
    End Sub
End Class
