Imports DLAFormfactory
Imports DLAFormfactory.DLAFormfactory


Partial Class FrmAdvancedSearch
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not Me.IsPostBack() Then
            Dim strSql As String
            strSql = "SELECT package_id, name FROM t_package ORDER BY name"
            DLAFormFactory.DLAFormfactory.ASPControlFactory.Sql2ListControl(strSql, Me.CheckBoxListPackages, "package_id", "name", ConfigurationManager.AppSettings("eap_connection"))
            For Each item In Me.CheckBoxListPackages.Items
                item.Selected = True
            Next
            DLAFormFactory.DLAFormfactory.ASPControlFactory.Sql2ListControl("SELECT DISTINCT [stereotype] as id, [stereotype] as naam FROM t_object ORDER BY [stereotype]", Me.CheckBoxListStereoTypes, "id", "naam", ConfigurationManager.AppSettings("eap_connection"))
            For Each item In Me.CheckBoxListStereoTypes.Items
                item.Selected = True
            Next
            Me.report.InnerHtml = "<br><br><div class=""alert alert-info"" ><strong>Info! </strong>No results yet, add search first.</div>"
        End If
    End Sub
    Protected Function MakeSql() As String
        Dim strSelect As String
        Dim strFrom As String
        Dim strWhere As String
        Dim strWhereFields As String
        Dim item As ListItem

        strWhereFields = ""
        For Each item In Me.CheckBoxListWhereFields.Items
            If item.Selected = True Then
                If strWhereFields.Length > 0 Then
                    strWhereFields += " + "
                End If
                strWhereFields += " isnull(t_object.[" & item.Value & "], '{empty}') "
            End If
        Next

        strSelect = "SELECT object_id, t_object.name, t_object.note as description, t_package.name as package "
        strFrom = " FROM t_object, t_package "
        strWhere = " WHERE t_object.package_id = t_package.package_id AND ( " & strWhereFields & " LIKE '%" & Me.SearchFor1.Text & "%' "
        If Me.SearchFor2.Text.Length > 0 Then
            strWhere += Me.RadioButtonCombineer.Text
            strWhere += " ( " + strWhereFields & " LIKE '%" & Me.SearchFor2.Text & "%' ) "
        End If
        If Me.SearchFor3.Text.Length > 0 Then
            strWhere += Me.RadioButtonCombineer.Text
            strWhere += " ( " + strWhereFields & " LIKE '%" & Me.SearchFor3.Text & "%'  )"
        End If
        'opbouwen van een instatement zodat alle geselecteerde elementen in de lijst komen, let op hoe het met de haakjes gaat dat is essentieel
        strWhere += " ) AND t_object.package_id IN(-999 "
        For Each item In Me.CheckBoxListPackages.Items
            If item.Selected Then
                strWhere += ", " + item.Value
            End If
        Next
        strWhere += ") "
        'opbouwen van een instatement zodat alle geselecteerde elementen in de lijst komen, let op hoe het met de haakjes gaat dat is essentieel
        strWhere += " AND stereotype IN('-999' "
        For Each item In Me.CheckBoxListStereoTypes.Items
            If item.Selected Then
                strWhere += ", '" + item.Value + "'"
            End If
        Next
        strWhere += ") "
        Return strSelect + strFrom + strWhere + " ORDER BY t_object.name"
    End Function
    Protected Sub ImageButtonStereoTypes_Click(sender As Object, e As ImageClickEventArgs) Handles ImageButtonStereoTypes.Click
        For Each item In Me.CheckBoxListStereoTypes.Items
            item.Selected = Not item.Selected
        Next
    End Sub

    Protected Sub ImageButtonPackages_Click(sender As Object, e As ImageClickEventArgs) Handles ImageButtonPackages.Click
        For Each item In Me.CheckBoxListPackages.Items
            item.Selected = Not item.Selected
        Next
    End Sub

    Protected Sub Page_PreInit(sender As Object, e As EventArgs) Handles Me.PreInit
        Me.MasterPageFile = ConfigurationManager.AppSettings("MasterPage")
    End Sub
    Protected Sub ButtonSearch_Click(sender As Object, e As EventArgs) Handles ButtonSearch.Click
        If Me.SearchFor1.Text.Length > 0 Then
            Dim objControl As DLAControl

            Try
                Me.report.InnerHtml = "<br><br><div class=""alert alert-info"" ><strong>Info! </strong>Query is running, please wait.</div>"
                objControl = New DLAControl()
                objControl.ControlName = "AdvancedSearch"
                objControl.ControlType = "Template Report"
                objControl.ControlText = "<h1>Advanced search</h1><hr>"
                objControl.ControlHyperlink = "FrmDetail.aspx?module=element&id="
                objControl.ControlConnectionString = "eap_connection"
                objControl.ControlHTML = "<div class=""col-lg-4 mb-4""><div class=""card h-100""><h4 class=""card-header""><a href=""FrmDetail.aspx?module=element&id=#object_id#"" >#name#</a></h4><div class=""card-body"">#description#</div><div class=""card-footer""><i>Repository element</i></div></div></div>"
                objControl.SetControlSQL(Me.MakeSql())
                Dim strText As String = "<div class=""row"" > " & objControl.CreateControlHTML("#control#") & "</div>"
                Me.report.InnerHtml = strText
            Catch ex As Exception
                Me.report.InnerHtml = ex.Message
            End Try
        End If
    End Sub

End Class
