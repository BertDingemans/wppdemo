Imports System.Web
Imports DLAFormFactory
Imports DLAFormFactory.DLAFormfactory
Partial Class Login
    Inherits System.Web.UI.Page

    Private Sub ButtonLogin_Click(sender As Object, e As EventArgs) Handles ButtonLogin.Click
        Dim objPara As DlaParameterContainer

        Try
            'objPara = DLAHelperClass.GetLoginData(Me.loginname.Value, ASPControlFactory.Encrypt(password.Value))
            DLASessionCookie.SetLoginLevel("0", "Unknown")
            objPara = DLAHelperClass.GetLoginData(Me.loginname.Value, password.Value)
            If objPara.GetItemCount > 0 Then
                DLASessionCookie.SetLoginLevel(objPara.GetItemValue("weblevelid"), Me.loginname.Value)
                DLASessionCookie.SetParameters(objPara)
                If objPara.GetItemValue("loginstatus").Contains("verlopen") Then
                    Me.labelmelding.InnerHtml = "<h2 class='text-warning'>" & objPara.GetItemValue("loginstatus") & "</h2>"
                Else
                    Me.labelmelding.InnerHtml = "<h2 class='text-success'>You are now logged in</h2>"

                End If
            Else
                Me.labelmelding.InnerHtml = "<h2 class='text-warning'>Wrong user and password combination</h2>"
            End If
        Catch ex As Exception
            DLAHelperClass.Error2Log("Login " + ex.Message)
        End Try
    End Sub

    Private Sub ButtonUitloggen_Click(sender As Object, e As EventArgs) Handles ButtonUitloggen.Click
        Try

            DLASessionCookie.SetLoginLevel("0", "Unknown")
            Me.labelmelding.InnerHtml = "<h2 class='text-success'>Je bent nu uitgelogd</h2>"
        Catch ex As Exception
            DLAHelperClass.Error2Log("Login " + ex.Message)
        End Try
    End Sub

    Private Sub ButtonUpDateWachtwoord_Click(sender As Object, e As EventArgs) Handles ButtonUpDateWachtwoord.Click
        Dim strSQL As String = "UPDATE WEBMEMBER SET password = '#newpassword#' WHERE email = '#loginname#' AND password= '#oldpassword#' "

        Dim strLoginName As String = Me.loginname.Value
        Dim strOldPassword As String = Me.oldpassword.Value
        Dim strNewPassword As String = Me.newpassword.Value
        Dim strCheckPassword As String = Me.checkpassword.Value
        Try
            If strNewPassword <> strCheckPassword Then
                Me.labelmelding.InnerHtml = "<h2 class='text-warning'>Nieuwe wachtwoord en controle wachtwoord niet gelijk</h2>"
            Else
                strSQL = strSQL.Replace("#loginname#", strLoginName)
                strSQL = strSQL.Replace("#oldpassword#", strOldPassword)
                strSQL = strSQL.Replace("#newpassword#", strNewPassword)
                DLAFormFactory.DLAFormfactory.ASPControlFactory.ExecuteModifyService(strSQL)
                Me.labelmelding.InnerHtml = "<h2 class='text-success'>Wachtwoord gewijzigd, log nu in</h2>"

            End If
        Catch ex As Exception
            DLAHelperClass.Error2Log("Login " + ex.Message)
        End Try


    End Sub

    Private Sub ButtonGeneratePassword_Click(sender As Object, e As EventArgs) Handles ButtonGeneratePassword.Click

        Dim strSql As String = "UPDATE WEBMEMBER SET password = '#newpassword#' WHERE Email = '#loginname#' "
        Dim strLoginName As String = Me.loginname.Value
        Dim strNewPassWord As String = System.Guid.NewGuid().ToString.Substring(2, 10)
        Dim strBericht As String = "Hallo #loginname#, <br>Je hebt verzocht om je wachtwoord te wijzen. Je nieuwe wachtwoord is #newpassword# Dat kan via <a href=''https://data-docent.nl/login.aspx'' >Wachtwoord wijzigen</a>.<br>Met vriendelijke groet<br><br>Bert"
        strSql = strSQL.Replace("#loginname#", strLoginName)
        strSQL = strSQL.Replace("#newpassword#", strNewPassWord)
        strBericht = strBericht.Replace("#loginname#", strLoginName)
        strBericht = strBericht.Replace("#newpassword#", strNewPassWord)
        Dim strUrl = "https://interactory.nl/verwerkformulier.aspx?onderwerp=#onderwerp#&tekst=#tekst#&email=#email#"
        strUrl = strUrl.Replace("#tekst#", strBericht)
        strUrl = strUrl.Replace("#onderwerp#", "Nieuw wachtwoord aangevraagd")
        strUrl = strUrl.Replace("#email#", strLoginName)
        Try
            ASPControlFactory.ExecuteModifyService(strSql)
            Dim Melding As String = ""
            ASPControlFactory.VerstuurMail("Nieuw wachtwoord aangevraagd", strBericht, "info@data-docent.nl", strLoginName, Melding)
            Dim strMelding As String = ""
            Me.labelmelding.InnerHtml = "<h2 class='text-success'>Je hebt een nieuw wachtwoord aangevraagd. Er is een mail met extra informatie verzonden. Check eventueel je spam box</h2>"

        Catch ex As Exception
            DLAHelperClass.Error2Log(ex)
        End Try

    End Sub

    Private Sub Login_Load(sender As Object, e As EventArgs) Handles Me.Load
        'Me.loginname.Value = DLASessionCookie.GetLoginName().Replace("Unknown", "")
        Me.NewPasswordpanel.Visible = False
    End Sub

    Private Sub ButtonSwitchNewPanel_Click(sender As Object, e As EventArgs) Handles ButtonSwitchNewPanel.Click
        Me.NewPasswordpanel.Visible = Not Me.NewPasswordpanel.Visible
    End Sub
End Class
