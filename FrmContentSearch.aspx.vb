Imports DLAFormfactory
Imports DLAFormfactory.DLAFormfactory


Partial Class FrmContentSearch
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not Me.IsPostBack() Then
            Dim strSql As String
            strSql = "SELECT [searchcode],[description] FROM [WEBCODELIST] WHERE [Section] = 'Projectsection' AND blocked = 0 ORDER BY 2"
            DLAFormFactory.DLAFormfactory.ASPControlFactory.Sql2ListControl(strSql, Me.CheckBoxListProjectSection, "searchcode", "description", ConfigurationManager.AppSettings("eap_connection"))
            For Each item In Me.CheckBoxListProjectSection.Items
                item.Selected = True
            Next
            strSql = "SELECT [searchcode],[description] FROM [WEBCODELIST] WHERE [Section] = 'Websection' AND blocked = 0 ORDER BY 2"
            DLAFormFactory.DLAFormfactory.ASPControlFactory.Sql2ListControl(strSql, Me.CheckBoxListWebSection, "searchcode", "description", ConfigurationManager.AppSettings("eap_connection"))
            For Each item In Me.CheckBoxListWebSection.Items
                item.Selected = True
            Next

            Me.report.InnerHtml = "<br><br><div class=""alert alert-info"" ><strong>Info! </strong>Nog geen resultaat gevonden, eerst een zoekopdracht uitvoeren.</div>"
        End If
    End Sub
    Protected Function MakeSql() As String
        Dim strSelect As String
        Dim strFrom As String
        Dim strWhere As String
        Dim strWhereFields As String
        Dim item As ListItem

        strWhereFields = " isnull(WEBCONTENT.[pagetitle], '{empty}') + isnull(convert(nvarchar, WEBCONTENT.[trefwoorden]), '{empty}')  "

        strSelect = "SELECT webcontentid, webpage, pagetitle, samenvatting as description "
        strFrom = " FROM WEBCONTENT "
        strWhere = " WHERE [websection] IN('-999' "
        For Each item In Me.CheckBoxListWebSection.Items
            If item.Selected Then
                strWhere += ", '" + item.Value + "' "
            End If
        Next
        strWhere += ") "
        'opbouwen van een instatement zodat alle geselecteerde elementen in de lijst komen, let op hoe het met de haakjes gaat dat is essentieel
        strWhere += " AND [projectsection] IN('-999' "
        For Each item In Me.CheckBoxListProjectSection.Items
            If item.Selected Then
                strWhere += ", '" + item.Value + "'"
            End If
        Next
        strWhere += ") "
        If Me.SearchFor1.Text.Length > 0 Or Me.SearchFor2.Text.Length > 0 Or Me.SearchFor3.Text.Length > 0 Then
            strWhere += "AND ( "
        End If

        'opbouwen van een instatement zodat alle geselecteerde elementen in de lijst komen, let op hoe het met de haakjes gaat dat is essentieel
        If Me.SearchFor1.Text.Length > 0 Then
            strWhere += strWhereFields & " Like '%" & Me.SearchFor1.Text & "%' "
        End If
        If Me.SearchFor2.Text.Length > 0 Then
            strWhere += Me.RadioButtonCombineer.Text
            strWhere += " ( " + strWhereFields & " LIKE '%" & Me.SearchFor2.Text & "%' ) "
        End If
        If Me.SearchFor3.Text.Length > 0 Then
            strWhere += Me.RadioButtonCombineer.Text
            strWhere += " ( " + strWhereFields & " LIKE '%" & Me.SearchFor3.Text & "%'  )"
        End If
        If Me.SearchFor1.Text.Length > 0 Or Me.SearchFor2.Text.Length > 0 Or Me.SearchFor3.Text.Length > 0 Then
            strWhere += ") "
        End If

        Return strSelect + strFrom + strWhere + " ORDER BY pagetitle "
    End Function
    Protected Sub ImageButtonWebSection_Click(sender As Object, e As ImageClickEventArgs) Handles ImageButtonWebSection.Click
        For Each item In Me.CheckBoxListWebSection.Items
            item.Selected = Not item.Selected
        Next
    End Sub

    Protected Sub Page_PreInit(sender As Object, e As EventArgs) Handles Me.PreInit
        Me.MasterPageFile = ConfigurationManager.AppSettings("MasterPage")
    End Sub
    Protected Sub ButtonSearch_Click(sender As Object, e As EventArgs) Handles ButtonSearch.Click
        Dim objControl As DLAControl

        Try
            Me.report.InnerHtml = "<br><br><div class=""alert alert-info"" ><strong>Info! </strong>Query is running, please wait.</div>"
            objControl = New DLAControl()
            objControl.ControlName = "AdvancedSearch"
            objControl.ControlType = "Template Report"
            objControl.ControlText = "<h1>Content search</h1><hr>"
            objControl.ControlHyperlink = "FrmDetail.aspx?module=webcontent&webpage="
            objControl.ControlConnectionString = "eap_connection"
            objControl.ControlHTML = "<div class=""col-lg-4 mb-4""><div class=""card h-100""><h4 class=""card-header""><a href=""FrmDetail.aspx?module=webcontent&webpage=#webpage#"" >#pagetitle#</a></h4><div class=""card-body"">#description#</div><div class=""card-footer""><i>Repository element</i></div></div></div>"
            objControl.SetControlSQL(Me.MakeSql())
            Dim strText As String = "<div class=""row"" > " & objControl.CreateControlHTML("#control#") & "</div>"
            Me.report.InnerHtml = strText
        Catch ex As Exception
            Me.report.InnerHtml = ex.Message
        End Try
    End Sub

    Private Sub ImageButtonProjectSection_Click(sender As Object, e As ImageClickEventArgs) Handles ImageButtonProjectSection.Click
        For Each item In Me.CheckBoxListProjectSection.Items
            item.Selected = Not item.Selected
        Next
    End Sub
End Class
