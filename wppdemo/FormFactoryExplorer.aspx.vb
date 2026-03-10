Imports DLAFormFactory.DLAFormfactory
Imports DLAFormFactory
Partial Class FrmFactoryExplorer
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        Dim strMuteren As String = "formfactoryexplorer.aspx?entity=#entity#&webformid=#webformid#&mode=UPDATE&ffid=" + Request.QueryString("ffid")
        Dim strToevoegen As String = "formfactoryexplorer.aspx?entity=#entity#&webformid=#webformid#&mode=INSERT"
        Dim strVerwijderen As String = "formfactoryexplorer.aspx?entity=#entity#&webformid=#webformid#&mode=DELETE&ffid=" + Request.QueryString("ffid")
        Dim strDetail As String = ""
        Dim strError As String
        Try
            If Me.Request.QueryString.Count > 0 Then
                Dim strFormId As String = "-999"

                strMuteren = strMuteren.Replace("#entity#", Request.QueryString("entity"))
                strToevoegen = strToevoegen.Replace("#entity#", Request.QueryString("entity"))
                strVerwijderen = strVerwijderen.Replace("#entity#", Request.QueryString("entity"))
                strFormId = Request.QueryString("entity").ToUpper()
                Dim strId As String

                strId = Request.QueryString("ffid")
                strDetail = String.Format("SELECT * FROM {1} WHERE {1}id = {0}", strId, Request.QueryString("entity"))
                strMuteren = strMuteren.Replace("#webformid#", strFormId)
                strToevoegen = strToevoegen.Replace("#webformid#", strFormId)
                strVerwijderen = strVerwijderen.Replace("#webformid#", strFormId)

                ''wat als we alles hierheen halen
                Dim objFF18 As New FormFactory2018()
                Dim strFormaction As String = ""
                Dim strResult As String = ""
                Dim strMode As String = ""

                If Not IsNothing(Request.QueryString("mode")) Then
                    strFormaction = Request.QueryString("mode").ToUpper()
                End If

                If strFormaction = "DISPLAY" Then
                    Dim objControl As New DLAFormFactory.DLAFormfactory.DLAControl()
                    objControl.ControlName = "Detail"
                    objControl.ControlType = "DETAILVIEW"
                    objControl.ControlHTML = ""
                    objControl.SetControlSQL(strDetail)
                    Me.detailpagina.InnerHtml = objControl.CreateControlHTML("")
                    ButtonMuteren.PostBackUrl = strMuteren
                    ButtonToevoegen.PostBackUrl = strToevoegen
                    ButtonVerwijderen.PostBackUrl = strVerwijderen
                    ButtonToevoegen.Enabled = True
                    ButtonMuteren.Enabled = True
                    ButtonVerwijderen.Enabled = True
                    ButtonSave.Enabled = False
                Else
                    If Not strFormaction = "SAVE" Then
                        Me.formaction.Value = strFormaction.ToUpper()
                        objFF18.MakeForm(strFormId)
                        'Me.formjavacript.InnerHtml = DLAJavascriptHelper.MakeJavascripts(strFormId)
                        HttpContext.Current.Session("formfactory") = objFF18
                    End If
                    If strFormaction = "UPDATE" Then
                        objFF18.LoadSelectData2Control()
                    End If
                    If strFormaction = "INSERT" Then
                        objFF18.SetInitialValues()
                    End If
                    If "UPDATE,INSERT,EMAIL".Contains(strFormaction) Then
                        strResult = objFF18.Controls2HTML()
                        'ButtonSave.Visible = True
                        ButtonToevoegen.Enabled = False
                        ButtonMuteren.Enabled = False
                        ButtonVerwijderen.Enabled = False
                        ButtonSave.Enabled = True
                        Me.detailpagina.InnerHtml = strResult
                    End If

                    'eerst bewaren dan deleten
                    If strFormaction = "DELETE" Then
                        VerwerkFormulier()
                    End If

                End If
            End If
            Me.detailpagina.InnerHtml = Me.detailpagina.InnerHtml.Replace("-9999", "")

            ReloadTree()
        Catch ex As Exception
            strError = ex.ToString()
        End Try

    End Sub
    Protected Sub VerwerkFormulier()
        Dim objFF18 As New DLAFormFactory.DLAFormfactory.FormFactory2018()
        Dim colPara As New DlaParameterContainer()
        objFF18 = HttpContext.Current.Session("formfactory")
        Dim blnFormOnly As Boolean = False
        Dim strCommand As String = ""
        Select Case Me.formaction.Value
            Case "UPDATE"
                strCommand = objFF18.UpdateCommand
                blnFormOnly = True

            Case "DELETE"
                strCommand = objFF18.DeleteCommand
            Case "INSERT"
                strCommand = objFF18.InsertCommand
                blnFormOnly = True
        End Select
        Dim strResult As String
        Dim strVal As String = Request.Form("languagecode")

        If objFF18.ProcessSourceCode(strCommand, colPara, blnFormOnly) Then
            strResult = ConfigurationManager.AppSettings("mldSave")
        Else
            strResult = ConfigurationManager.AppSettings("mldNoSave")
        End If
        strResult += objFF18.ProcessEmail(colPara)
        Me.detailpagina.InnerHtml = strResult
    End Sub
    Sub PopulateNode(ByVal sender As Object, ByVal e As TreeNodeEventArgs)
        Dim oTree As LoadFactoryTreeView = Me.GetTree()
        oTree.SetTarget("_self")
        oTree.PopulateNode(e.Node, Me.IsPostBack)
    End Sub
    Protected Function GetTree() As LoadFactoryTreeView
        Dim oTree As New LoadFactoryTreeView()
        For Each item In Me.CheckBoxElements.Items
            If item.Selected Then
                oTree.AddElement(item.Value)
            End If
        Next
        For Each item In Me.CheckBoxOperations.Items
            If item.Selected Then
                oTree.AddOperation(item.Value)
            End If
        Next
        oTree.SetFilter(Me.TextBoxFilter.Text)
        Return oTree
    End Function

    Protected Sub LoadSearchTree(oNode As TreeNode)
        Dim oTree As LoadFactoryTreeView = Me.GetTree()
        Me.ElementsTreeView.Nodes.Clear()
        Me.ElementsTreeView.Nodes.Add(oNode)
        oTree.LoadRootTree(oNode, Me.CheckBoxElements.Items)
        If Me.CheckBoxOperations.Items(2).Selected Then
            oNode.ExpandAll()
        Else
            oNode.CollapseAll()
        End If
    End Sub

    Protected Sub ButtonElements_Click(sender As Object, e As System.Web.UI.ImageClickEventArgs) Handles ButtonElements.Click
        For Each item In Me.CheckBoxElements.Items
            item.Selected = Not item.Selected
        Next
    End Sub

    Private Sub ReloadTree()
        Dim oNode As New TreeNode("Form factory", "Formfactory")
        Me.ElementsTreeView.ShowExpandCollapse = True
        LoadSearchTree(oNode)
    End Sub

    Protected Sub Page_PreInit(sender As Object, e As EventArgs) Handles Me.PreInit
        Me.MasterPageFile = ConfigurationManager.AppSettings("MasterPage")
    End Sub
    Protected Sub ButtonFilter_Click(sender As Object, e As EventArgs) Handles ButtonFilter.Click
        ReloadTree()
    End Sub
    Protected Sub ButtonToevoegen_Click(sender As Object, e As EventArgs) Handles ButtonToevoegen.Click

    End Sub
    Protected Sub ButtonMuteren_Click(sender As Object, e As EventArgs) Handles ButtonMuteren.Click
    End Sub
    Protected Sub ButtonSave_Click(sender As Object, e As EventArgs) Handles ButtonSave.Click
        VerwerkFormulier()
    End Sub
End Class
