Imports DLAFormFactory.DLAFormfactory
''' <summary>
''' Helper class for generating the Matrix screens
''' It inherits from the generic Matrix routines in the framework
''' </summary>
Public Class WPPMatrix
    Inherits DLAMatrixPresentation

    Protected strType As String

    Sub New(sType As String)
        Me.SetType(sType)
    End Sub

    Public Sub SetType(sType As String)
        Me.strType = sType.ToUpper()
    End Sub
    ''' <summary>
    ''' creat the matrix defines on the specified horizontal en vertical elements
    ''' </summary>
    ''' <param name="oV"></param>
    ''' <param name="oH"></param>
    ''' <returns></returns>
    Public Function CreateMatrix(oV As String, oH As String) As String
        Me.SetVerticalsAndHorizontals(oV, oH)
        Me.BuildContent()
        Return Me.Script
    End Function
    ''' <summary>
    ''' Build the content of the cells based on select statements in the database
    ''' This must be transferred to the config file in a later phase
    ''' </summary>
    Public Sub BuildContent()
        Dim objDB As DLADatabase
        Dim objSB As New StringBuilder()
        objDB = DLAHelperClass.GetConnection(ConfigurationManager.AppSettings("eap_connection"))
        objDB.OpenConnection(False)
        Dim strHorizontalSql As String = ""
        Dim strVerticalSql As String = ""
        Dim strCellSql As String = ""
        Select Case strType
            Case "ENTITY"
                strHorizontalSql = "SELECT [object_id] as sleutel, name as [title] FROM [t_object] WHERE [object_id] IN(" & Me.horizontals & " -999) ORDER BY 2"
                strVerticalSql = "SELECT [object_id] as sleutel, name as [title] FROM [t_object] WHERE [object_id] IN(" & Me.verticals & " -999) ORDER BY 2"
                strCellSql = "SELECT '[V' + cast([start_object_id] as varchar(10)) + 'H' + cast([end_object_id] as varchar(10)) + ']' as sleutels, [connector_type] as weergave FROM t_connector WHERE start_object_id IN(" + Me.verticals + " -999)  AND end_object_id  IN(" + Me.horizontals + " -999)  "
                strCellSql += " UNION SELECT '[V' + cast([end_object_id] as varchar(10)) + 'H' + cast([start_object_id] as varchar(10)) + ']' as sleutels, [connector_type] as weergave FROM t_connector WHERE end_object_id IN(" + Me.verticals + " -999)  AND start_object_id  IN(" + Me.horizontals + " -999)  "

                Me.blnCheckBox = False
                'Me.MakeOptions()
        End Select

        Me.SetHeader()
        Me.BuildCellsList(objDB.ExecuteSupply(strCellSql))
        Me.BuildHeader(objDB.ExecuteSupply(strHorizontalSql))
        Me.BuildRows(objDB.ExecuteSupply(strVerticalSql))
        Me.SetFooter()
        objDB.CloseConnection(True)
    End Sub

    Private Sub BuildRows(objSupplier As DLASupplier)
        Dim objPC As DlaParameterContainer
        Do While objSupplier.Read()
            objPC = objSupplier.GetCurrentRow()
            Me.CreateRowElement(objPC.GetItemValue("sleutel"), objPC.GetItemValue("title"))
        Loop
    End Sub


End Class
