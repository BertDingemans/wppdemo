Imports DLAFormFactory
Imports DLAFormFactory.DLAFormfactory

Partial Class FrmExplorer
    Inherits System.Web.UI.Page
    Protected strFilter As String = ""

    Protected Sub ImageButtonElements_Click(sender As Object, e As System.Web.UI.ImageClickEventArgs) Handles ImageButtonElements.Click
        For Each item In Me.CheckBoxElements.Items
            item.Selected = Not item.Selected
        Next
    End Sub

    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        If Not Me.IsPostBack() Then
            Me.messagebox.Visible = True
            If CheckBoxRootOnly.Checked = True Then
                DLAFormFactory.DLAFormfactory.ASPControlFactory.Sql2ListControl("SELECT package_id,[name] FROM t_package WHERE parent_id = 0 ORDER BY 2", Me.package_id, "package_id", "name", ConfigurationManager.AppSettings("eap_connection"))
            Else
                DLAFormFactory.DLAFormfactory.ASPControlFactory.Sql2ListControl("SELECT package_id,[name] FROM t_package WHERE package_id in(select parent_id from t_package) ORDER BY 2", Me.package_id, "package_id", "name", ConfigurationManager.AppSettings("eap_connection"))
            End If

            DLAFormFactory.DLAFormfactory.ASPControlFactory.Sql2ListControl("SELECT [searchcode],[description] FROM WEBCODELIST WHERE [section]='explorer' AND blocked=0 ORDER BY 2 desc", Me.CheckBoxElements, "searchcode", "description")
            Me.CheckBoxElements.Items(0).Selected = True
            Me.CheckBoxElements.Items(2).Selected = True
            Me.package_id.SelectedIndex = 0
            Me.messagebox.Visible = False
        End If
        ' ReloadTree()
    End Sub
    Sub PopulateNode(ByVal sender As Object, ByVal e As TreeNodeEventArgs)
        Dim oTree As LoadTreeView = Me.GetTree()
        oTree.Connectionstring = ConfigurationManager.AppSettings("eap_connection")
        oTree.PopulateNode(e.Node, Me.IsPostBack)
    End Sub
    Protected Function GetTree() As LoadTreeView
        Dim oTree As New LoadTreeView()
        Me.strFilter = Me.TextBoxFilter.Text
        For Each item In Me.CheckBoxElements.Items
            If item.Selected Then
                oTree.AddElement(item.Value)
            End If
        Next
        oTree.strTarget = ""
        oTree.rootpackage_id = Me.package_id.SelectedValue
        oTree.SetFilter(Me.strFilter)
        Return oTree
    End Function

    Protected Sub LoadRepositoryTree(oNode As TreeNode)
        Dim oTree As LoadTreeView = Me.GetTree()
        Me.MessageBox.Visible = True
        Me.ElementsTreeView.Nodes.Clear()
        Me.ElementsTreeView.Nodes.Add(oNode)
        oTree.LoadRepositoryTree(oNode)

        Me.MessageBox.Visible = False
    End Sub

    Protected Sub ButtonFilter_Click(sender As Object, e As EventArgs) Handles ButtonFilter.Click
        ReloadTree()
    End Sub

    Private Sub ReloadTree()
        Dim oNode As New TreeNode("Repository", "Repository", "images/repository.gif")
        LoadRepositoryTree(oNode)
        oNode.Expand()
    End Sub

    Protected Sub Page_PreInit(sender As Object, e As EventArgs) Handles Me.PreInit
        '        Me.MasterPageFile = ConfigurationManager.AppSettings("PopupPage")
    End Sub

End Class
