
Imports System.Net.WebRequestMethods
Imports DLAFormFactory.DLAFormfactory

Partial Class ContactEN
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.PanelNieuwsBrief.Visible = False
        Me.PanelVraag.Visible = False
        If Not IsNothing(Request.QueryString("Cursus")) Then
            SetPaneel(ContactSoort.Vraag)
        End If
    End Sub


    Private Sub SetPaneel(soort As ContactSoort)
        ' Me.PanelDeelnemer.Visible = False
        Me.PanelNieuwsBrief.Visible = False
        ' Me.PanelPrijzen.Visible = False
        Me.PanelVraag.Visible = False

        Select Case soort
            Case ContactSoort.Deelnemer
               'Me.PanelDeelnemer.Visible = True
            Case ContactSoort.Vraag
                Me.PanelVraag.Visible = True
                Me.beschrijving.Text = "Ik heb interesse in de in-company of klassikale training " + Request.QueryString("Cursus") + vbCrLf + "Neem daarom contact met mij op via email of mijn telefoonnummer XXXX"
                Me.contacttitel.InnerText = "In-Company of klassikale  training" + Request.QueryString("Cursus")

            Case ContactSoort.NieuwsBrief
                Me.PanelNieuwsBrief.Visible = True
            Case ContactSoort.Prijzen
                'Me.PanelPrijzen.Visible = True

        End Select
    End Sub

    Private Sub ButtonVraagVersturen_Click(sender As Object, e As EventArgs) Handles ButtonVraagVersturen.Click

        Dim strControleGetal As String = Request.Form("controlegetal")
        If strControleGetal = "51256" Then
            Dim strMelding As String = ""
            ASPControlFactory.VerstuurMail(Request.Form("onderwerp"), Me.beschrijving.Text, "info@data-docent.nl", Request.Form("email"), strMelding)
            ASPControlFactory.VerstuurMail(Request.Form("onderwerp"), "Mail van " + Request.Form("email") + " Onderwerp " + Me.beschrijving.Text, "info@data-docent.nl", "info@data-docent.nl", strMelding)
            Me.reactieverwerken.InnerHtml += strMelding
        Else
            Me.reactieverwerken.InnerHtml = "<h1>Controle getal voor vraag is ONJUIST</h1>"
        End If
    End Sub

    Private Sub ButtonEmailing_Click(sender As Object, e As EventArgs) Handles ButtonEmailing.Click
        Dim strInsert As String = "INSERT INTO WEBMAILING (email) VALUES ('#email#')"
        Dim strEmailing As String = Request.Form("emailnieuwsbrief")
        Dim strControle As String = Request.Form("controlemailingetal")
        Dim strBericht As String = String.Format("Hartelijk bedankt voor je inschrijving. Je ontvangt nu nieuwsbrieven op {0} .<br>Thank you for registring. You will receive newsletters at {0}.", strEmailing)
        Dim strControleGetal As String = Request.Form("controlegetal")

        Try
            If strControle = "0123" Then
                If strEmailing.Length > 0 Then
                    strInsert = strInsert.Replace("#email#", strEmailing)
                    ASPControlFactory.ExecuteModifyService(strInsert)
                    Dim strMelding As String = ""
                    ASPControlFactory.VerstuurMail("Inschrijven voor de Data-Docent nieuwsbrief", strBericht, "info@data-docent.nl", strEmailing, strMelding)
                    Me.reactieverwerken.InnerHtml += strMelding
                Else
                    Me.reactieverwerken.InnerHtml += "<h1>Emailadres is verplicht</h1>"
                End If
            Else
                Me.reactieverwerken.InnerHtml = "<h1>Controle getal voor nieuwsbrief is ONJUIST</h1>"
            End If
        Catch ex As Exception
            DLAHelperClass.Error2Log(ex)

        End Try

    End Sub


    Private Sub ButtonVraag_Click(sender As Object, e As EventArgs) Handles ButtonVraag.Click
        SetPaneel(ContactSoort.Vraag)

    End Sub

    Private Sub ButtonNieuwsbrief_Click(sender As Object, e As EventArgs) Handles ButtonNieuwsbrief.Click
        SetPaneel(ContactSoort.NieuwsBrief)
    End Sub

    Public Enum ContactSoort
        Prijzen
        NieuwsBrief
        Deelnemer
        Vraag
    End Enum
End Class
