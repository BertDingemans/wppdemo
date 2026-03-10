Imports DLAFormFactory
Imports DLAFormFactory.DLAFormfactory
Imports System.Data

Partial Class FrmChart
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        Dim strSql As String
        Dim oDS As DataSet
        If Not Me.IsPostBack Then
            LoadQueries()
            LoadStyles()
        End If
        strSql = Me.RadioButtonListQuery.SelectedValue
        oDS = DLAFormFactory.DLAFormfactory.ASPControlFactory.Statement2DataSet(strSql, ConfigurationManager.AppSettings("EAP_Connection"))
        If oDS.Tables.Count > 0 Then
            Dim oDT As DataTable
            oDT = oDS.Tables(0)
            'Dim x As String() = New String(oDT.Rows.Count - 1) {}
            'Dim y As Integer() = New Integer(oDT.Rows.Count - 1) {}
            'Dim oRow As DataRow
            'Dim iPos As Int32 = 0
            'For Each oRow In oDT.Rows
            '    x(iPos) = oRow(0)
            '    y(iPos) = Convert.ToInt32(oRow(1))
            '    iPos += 1
            'Next
            'Me.WPPChart.Series("Default").Points.DataBindXY(x, y)
            Me.WPPChart.DataSource = oDT
            Me.WPPChart.DataBind()
            Me.WPPChart.Series("Default").XValueMember = "categorie"
            Me.WPPChart.Series("Default").YValueMembers = "aantal"
            Me.WPPChart.ChartAreas(0).Area3DStyle.Enable3D = True
            Me.WPPChart.Series("Default").ChartType = DataVisualization.Charting.SeriesChartType.Column
            Me.WPPChart.Legends(0).Enabled = True
        End If

    End Sub
    Sub LoadQueries()
        Me.RadioButtonListQuery.Items.Add(New ListItem("Repository Elements per author", "Select author as categorie, count(t_object.object_id) as aantal from t_object group by author"))
        Me.RadioButtonListQuery.Items.Add(New ListItem("Repository Elements per type", "Select object_type as categorie, count(t_object.object_id) as aantal from t_object group by object_type"))
        Me.RadioButtonListQuery.Items.Add(New ListItem("Repository Elements per type and stereotype", "Select object_type + stereotype as categorie, count(t_object.object_id) as aantal from t_object group by object_type + stereotype"))
        Me.RadioButtonListQuery.Items.Add(New ListItem("Repository Elements per version", "Select version as categorie, count(t_object.object_id) as aantal from t_object group by version"))
        Me.RadioButtonListQuery.Items.Add(New ListItem("Repository  Elementen per status", "Select status as categorie, count(t_object.object_id) as aantal from t_object group by status"))
        Me.RadioButtonListQuery.Items.Add(New ListItem("Repository Diagrams per author", "Select author as categorie, count(t_diagram.diagram_id) as aantal from t_diagram group by author"))
        Me.RadioButtonListQuery.Items.Add(New ListItem("Content per language", "Select languagecode as categorie, count(webcontentid) as aantal from webcontent group by languagecode"))
        Me.RadioButtonListQuery.Items.Add(New ListItem("Content per section", "Select websection as categorie, count(webcontentid) as aantal from webcontent group by websection"))
        Me.RadioButtonListQuery.Items.Add(New ListItem("Content per type", "Select projectsection as categorie, count(webcontentid) as aantal from webcontent group by projectsection"))
        Me.RadioButtonListQuery.Items.Add(New ListItem("Course per language", "Select languagecode as categorie, count(webcourseid) as aantal from webcourse group by languagecode"))
        Me.RadioButtonListQuery.Items.Add(New ListItem("Course per section", "Select websection as categorie, count(webcourseid) as aantal from webcourse group by websection"))
        Me.RadioButtonListQuery.Items.Add(New ListItem("Course per type", "Select projectsection as categorie, count(webcourseid) as aantal from webcourse group by projectsection"))






        Me.RadioButtonListQuery.SelectedIndex = 0

    End Sub
    Sub LoadStyles()
        Me.RadioButtonListStyle.Items.Add(New ListItem("Pie chart", "17"))
        Me.RadioButtonListStyle.Items.Add(New ListItem("Bar chart", "7"))
        Me.RadioButtonListStyle.Items.Add(New ListItem("Circle chart", "18"))
        Me.RadioButtonListStyle.Items.Add(New ListItem("Column chart", "10"))
        Me.RadioButtonListStyle.SelectedValue = "17"

    End Sub
    Protected Sub ButtonLoad_Click(sender As Object, e As EventArgs) Handles ButtonLoad.Click
        Me.WPPChart.Series("Default").ChartType = Convert.ToInt32(Me.RadioButtonListStyle.SelectedValue)
        'DataVisualization.Charting.SeriesChartType.Bar
    End Sub
End Class
