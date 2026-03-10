Imports System.Data
Imports DLAFormFactory.DLAFormfactory
Partial Class FrmMatrix
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not Me.IsPostBack Then
            If Me.Request.QueryString("mode").ToUpper() = "PACKAGE" Then
                ASPControlFactory.Sql2ListControl("SELECT [package_id], [name] FROM [t_package] WHERE package_id IN(SELECT distinct package_id FROM t_object) ORDER BY 2 ", Me.DropDownHorizontal, "package_id", "name", ConfigurationManager.AppSettings("eap_connection"))
                ASPControlFactory.Sql2ListControl("SELECT [package_id], [name] FROM [t_package] WHERE package_id IN(SELECT distinct package_id FROM t_object) ORDER BY 2 ", Me.DropDownVertical, "package_id", "name", ConfigurationManager.AppSettings("eap_connection"))

                If Not IsNothing(Me.Request.QueryString("sourcepackage")) _
                    And Not IsNothing(Me.Request.QueryString("targetpackage")) _
                    And Not IsNothing(Me.Request.QueryString("sourcetype")) _
                    And Not IsNothing(Me.Request.QueryString("targettype")) Then
                    ProcessMatrixItems(Me.Request.QueryString("sourcepackage"), Me.Request.QueryString("targetpackage"), Me.Request.QueryString("sourcetype"), Me.Request.QueryString("targettype"))
                End If
            End If
            If Me.Request.QueryString("mode").ToUpper() = "DIAGRAM" Then
                ASPControlFactory.Sql2ListControl("SELECT [diagram_id], t_diagram.[name] FROM [t_diagram] WHERE diagram_id IN(SELECT distinct diagram_id FROM t_diagramobjects) ORDER BY 2 ", Me.DropDownVertical, "diagram_id", "name", ConfigurationManager.AppSettings("eap_connection"))
                Me.DropDownHorizontal.Visible = False
                Me.HorizontalLabel.Visible = False
            End If
        End If
    End Sub
    Sub ProcessMatrixItems(strSourcePackage As String, strTargetPackage As String, strSourceType As String, strTargetType As String)
        Dim objVTable As DataTable
        Dim objHTable As DataTable
        Me.parameters.Visible = False
        Dim strHorizontalSQL As String = String.Format("SELECT t_object.object_id FROM t_object, t_package WHERE t_object.package_id = t_package.package_id AND t_package.ea_guid = '{0}' AND stereotype LIKE '%{1}%' ", strSourcePackage, strSourceType.Replace("<ALL>", ""))
        Dim strVerticalSQL As String = String.Format("SELECT t_object.object_id FROM t_object, t_package WHERE t_object.package_id = t_package.package_id AND t_package.ea_guid = '{0}' AND stereotype LIKE '%{1}%' ", strTargetPackage, strTargetType.Replace("<ALL>", ""))
        Try
            objVTable = ASPControlFactory.Statement2DataSet(strVerticalSQL, ConfigurationManager.AppSettings("eap_connection")).Tables(0)
            objHTable = ASPControlFactory.Statement2DataSet(strHorizontalSQL, ConfigurationManager.AppSettings("eap_connection")).Tables(0)
            Dim strVerticals As String = "-999,"
            Dim strHorizontals As String = "-999,"
            For Each VRow As DataRow In objVTable.Rows
                strVerticals += VRow("object_id").ToString() + ", "
            Next
            For Each HRow As DataRow In objHTable.Rows
                strHorizontals += HRow("object_id").ToString() + ", "
            Next
            Dim oMatrix As WPPMatrix = New WPPMatrix("ENTITY")
            Me.DisplayPanel.Controls.Clear()
            oMatrix.SetControls(Me.DisplayPanel.Controls)
            oMatrix.DisplayDetailAssociation = Me.CheckBoxAssociatieDetail.Checked
            oMatrix.CreateMatrix(strVerticals, strHorizontals)
        Catch ex As Exception
            DLAHelperClass.Error2Log(ex)
        End Try


        'Me.DropDownHorizontal.SelectedValue = objRow("package_id")
        'objRow = ASPControlFactory.Statement2DataSet(String.Format("SELECT package_id FROM t_package WHERE ea_guid ='{0}' ", strTargetPackage), ConfigurationManager.AppSettings("eap_connection")).Tables(0).Rows(0)
        'Me.DropDownVertical.SelectedValue = objRow("package_id")

        'DLAFormFactory.DLAFormfactory.ASPControlFactory.Sql2ListControl("SELECT [object_id], [name] FROM [t_object] WHERE package_id = " & Me.DropDownHorizontal.SelectedValue & " ORDER BY 2 ", Me.ListBoxHorizontal, "object_id", "name", ConfigurationManager.AppSettings("eap_connection"))
        'DLAFormFactory.DLAFormfactory.ASPControlFactory.Sql2ListControl("SELECT [object_id], [name] FROM [t_object] WHERE package_id = " & Me.DropDownVertical.SelectedValue & " ORDER BY 2 ", Me.ListBoxVertical, "object_id", "name", ConfigurationManager.AppSettings("eap_connection"))

    End Sub
    Protected Sub Page_PreInit(sender As Object, e As EventArgs) Handles Me.PreInit
        Me.MasterPageFile = ConfigurationManager.AppSettings("MasterPage")
    End Sub
    Public ReadOnly Property SelectedVerticals As String
        Get
            Dim Selected As String = "-999"
            For Each ListItem In Me.ListBoxVertical.Items
                If ListItem.Selected Then
                    Selected += ", " & ListItem.Value
                End If
            Next
            Return Selected
        End Get
    End Property
    Public ReadOnly Property SelectedHorizontals As String
        Get
            Dim Selected As String = "-999"
            For Each ListItem In Me.ListBoxHorizontal.Items
                If ListItem.Selected Then
                    Selected += ", " & ListItem.Value
                End If
            Next
            Return Selected
        End Get
    End Property

    Protected Sub DisplayButton_Click(sender As Object, e As EventArgs) Handles DisplayButton.Click
        Dim oMatrix As WPPMatrix = New WPPMatrix("ENTITY")
        Me.DisplayPanel.Controls.Clear()
        oMatrix.SetControls(Me.DisplayPanel.Controls)
        oMatrix.DisplayDetailAssociation = Me.CheckBoxAssociatieDetail.Checked
        oMatrix.CreateMatrix(Me.SelectedVerticals, Me.SelectedHorizontals)
    End Sub

    Protected Sub LoadButton_Click(sender As Object, e As EventArgs) Handles LoadButton.Click
        LoadListboxItems()

    End Sub

    Sub LoadListboxItems()
        Dim strVertical As String = Me.DropDownVertical.SelectedValue
        Dim strHorizontal As String = Me.DropDownHorizontal.SelectedValue
        If Me.IsPostBack Then
            If Me.Request.QueryString("MODE").ToUpper() = "PACKAGE" Then
                DLAFormFactory.DLAFormfactory.ASPControlFactory.Sql2ListControl("SELECT [object_id], [name] FROM [t_object] WHERE package_id = " & Me.DropDownHorizontal.SelectedValue & " ORDER BY 2 ", Me.ListBoxHorizontal, "object_id", "name", ConfigurationManager.AppSettings("eap_connection"))
                DLAFormFactory.DLAFormfactory.ASPControlFactory.Sql2ListControl("SELECT [object_id], [name] FROM [t_object] WHERE package_id = " & Me.DropDownVertical.SelectedValue & " ORDER BY 2 ", Me.ListBoxVertical, "object_id", "name", ConfigurationManager.AppSettings("eap_connection"))
            End If
            If Me.Request.QueryString("MODE").ToUpper() = "DIAGRAM" Then
                DLAFormFactory.DLAFormfactory.ASPControlFactory.Sql2ListControl("SELECT [t_object].[object_id],  [t_object].[name] FROM [t_object], [t_diagramobjects] WHERE [t_object].object_id = [t_diagramobjects].object_id AND [t_diagramobjects].diagram_id = " & Me.DropDownVertical.SelectedValue & " ORDER BY 2 ", Me.ListBoxHorizontal, "object_id", "name", ConfigurationManager.AppSettings("eap_connection"))
                DLAFormFactory.DLAFormfactory.ASPControlFactory.Sql2ListControl("SELECT [t_object].[object_id],  [t_object].[name] FROM [t_object], [t_diagramobjects] WHERE [t_object].object_id = [t_diagramobjects].object_id AND [t_diagramobjects].diagram_id = " & Me.DropDownVertical.SelectedValue & " ORDER BY 2 ", Me.ListBoxVertical, "object_id", "name", ConfigurationManager.AppSettings("eap_connection"))
            End If
        End If
    End Sub
End Class
