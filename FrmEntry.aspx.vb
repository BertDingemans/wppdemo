Imports DLAFormFactory.DLAFormfactory
Imports DLAFormFactory
Partial Class FrmEntry
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim objFF18 As New FormFactory2018()
        Dim strResult As String = ""
        Dim strMode As String = ""
        Dim strFormaction As String = ""
        Dim Key As String = "-999"

        If Not IsNothing(Request.QueryString("id")) Then
            Key = Request.QueryString("id")
        End If
        If Not IsNothing(Request.QueryString("mode")) Then
            strFormaction = Request.QueryString("mode").ToUpper()
            If Not strFormaction = "SAVE" Then
                Me.formaction.Value = strFormaction.ToUpper()
                objFF18.MakeForm(Request.QueryString("webformid"),
                                 DLAHelperClass.VerwerkCollections(HttpContext.Current.Request.Form(),
                                 HttpContext.Current.Request.QueryString()))
                'Me.formjavacript.InnerHtml = DLAJavascriptHelper.MakeJavascripts(Request.QueryString("webformid"))
                HttpContext.Current.Session("formfactory") = objFF18
            End If
        End If
        If strFormaction = "DISPLAY" Then
            Dim objControl As New DLAControl()
            objControl.ControlName = "Display"
            objControl.ControlType = "Detailview"
            objControl.ControlHTML = ""
            objControl.SetControlSQL(objFF18.SelectCommand)
            objControl.ControlConnectionString = "connectionstring"
            Me.tekst.InnerHtml = objControl.CreateControlHTML("")
            Dim strMuteren As String = String.Format("frmentry.aspx?webformid={0}&mode=UPDATE&id={1}", Request.QueryString("webformid"), Key)
            Dim strToevoegen As String = String.Format("frmentry.aspx?webformid={0}&mode=INSERT", Request.QueryString("webformid"))
            Dim strVerwijderen As String = String.Format("frmentry.aspx?webformid={0}&mode=DELETE&id={1}", Request.QueryString("webformid"), Key)
            ButtonMuteren.PostBackUrl = strMuteren
            ButtonToevoegen.PostBackUrl = strToevoegen
            ButtonVerwijderen.PostBackUrl = strVerwijderen
            ButtonSave.Visible = False
            ButtonToevoegen.Visible = True
            ButtonMuteren.Visible = True
            ButtonVerwijderen.Visible = True
        Else
            If strFormaction = "UPDATE" Then
                objFF18.LoadSelectData2Control()
            End If
            If strFormaction = "INSERT" Then
                objFF18.SetInitialValues()
            End If

            If "UPDATE,INSERT,EMAIL".Contains(strFormaction) Then
                strResult = objFF18.Controls2HTML()
                ButtonSave.Visible = True
                ButtonToevoegen.Visible = False
                ButtonMuteren.Visible = False
                ButtonVerwijderen.Visible = False
                Me.tekst.InnerHtml = strResult
            End If

            'eerst bewaren dan deleten
            If strFormaction = "DELETE" Then
                VerwerkFormulier()
            End If
        End If
        Me.tekst.InnerHtml = Me.tekst.InnerHtml.Replace("-9999", "")

    End Sub
    Protected Sub ButtonSave_Click(sender As Object, e As EventArgs) Handles ButtonSave.Click
        VerwerkFormulier()
    End Sub
    Protected Sub VerwerkFormulier()
        Dim objFF18 As New DLAFormFactory.DLAFormfactory.FormFactory2018()
        Dim colPara As DlaParameterContainer
        objFF18 = HttpContext.Current.Session("formfactory")
        colPara = objFF18.ProcessCollections()

        Dim strCommand As String = ""
        Select Case Me.formaction.Value
            Case "UPDATE"
                strCommand = objFF18.UpdateCommand
            Case "DELETE"
                strCommand = objFF18.DeleteCommand
            Case "INSERT"
                strCommand = objFF18.InsertCommand
        End Select
        Dim strResult As String
        If objFF18.ProcessSourceCode(strCommand, colPara, False) Then
            strResult = ConfigurationManager.AppSettings("mldSave")
        Else
            strResult = ConfigurationManager.AppSettings("mldNoSave")
        End If
        strResult += objFF18.ProcessEmail(colPara)
        Me.tekst.InnerHtml = ""
        Me.resultaat.InnerHtml = strResult
    End Sub
End Class
