Imports Microsoft.VisualBasic
Imports DLAFormFactory.DLAFormfactory
Imports System.Data

''' <summary>
''' Helper routines for all kinds of small functions within the WPP
''' </summary>
Public Class WPPHelper
    ''' <summary>
    ''' Make HTML tags for the search words in the various search screens. 
    ''' </summary>
    ''' <param name="Text"></param>
    ''' <param name="Search1"></param>
    ''' <param name="Search2"></param>
    ''' <param name="Search3"></param>
    ''' <returns></returns>
    Public Shared Function HtmlAndSearch(Text As String, Search1 As String, Search2 As String, Search3 As String) As String
        Dim ReturnText As String = Text
        Dim Searches As String() = {Search1, Search2, Search3}
        'For Each Search As String In Searches
        '    ReturnText = If(Search.Length > 0, Regex.Replace(ReturnText, Search, "<mark>" + Search + "</mark>", RegexOptions.IgnoreCase), ReturnText)
        'Next
        Return ReturnText
    End Function
    ''' <summary>
    ''' References in EA have specific tags here they are replaced by WPP relevant tags
    ''' </summary>
    ''' <param name="strText"></param>
    ''' <returns></returns>
    Public Shared Function VerwerkVerwijzingen(strText As String) As String
        strText = strText.Replace("$package://", "FrmDetail.aspx?module=package&id=")
        strText = strText.Replace("$element://", "FrmDetail.aspx?module=element&id=")
        strText = strText.Replace("$diagram://", "FrmDetail.aspx?module=diagram&id=")
        'strText = strText.Replace("<p> </p>", "")
        strText = strText.Replace(ConfigurationManager.AppSettings("eap_inet"), "")
        strText = strText.Replace("ArchiMate_", "")
        strText = strText.Replace("Req_", "")
        strText = strText.Replace("<br><br>", "<br>")
        strText = strText.Replace("[br]", "")
        strText = strText.Replace("<br>", "")

        Return strText
    End Function
    ''' <summary>
    ''' Routine for processing the various diagram elements to clickable items in a HTML Map construction
    ''' </summary>
    ''' <param name="id"></param>
    ''' <param name="strCon"></param>
    ''' <returns></returns>
    Public Shared Function Diagram2Map(id As String, strCon As String) As String
        Dim strResult As String = ""
        Dim objDB As DLADatabase
        Dim objSupplier As DLASupplier
        Dim objMinSupplier As DLASupplier
        Dim strTemplate As String = ""

        Dim objPC As DlaParameterContainer
        Dim strSql As String
        Dim strMinSql As String
        Dim intMinTop As Integer
        Dim intMinLeft As Integer

        strMinSql = "select min(rectleft)-10 as minleft, min(abs(recttop))-10 as mintop from t_diagramobjects where diagram_id = " & id
        strSql = "select rectleft as rleft, abs(recttop) as rtop, rectright+20 as rright, abs(rectbottom)+20 as rbottom, t_diagramobjects.object_id, t_object.stereotype, t_object.pdata1,  t_object.name, t_object.note " +
        "from t_diagramobjects, t_object where t_diagramobjects.object_id = t_object.object_id and t_diagramobjects.diagram_id = " & id +
        " order by rectright - rectleft "
        strMinSql = DLAHelperClass.ProcessSQL(strMinSql, False, False)
        Try
            strSql = DLAHelperClass.ProcessSQL(strSql, False, False)
            objDB = DLAHelperClass.GetConnection(strCon)
            objDB.OpenConnection(False)
            objMinSupplier = objDB.ExecuteSupply(strMinSql)
            If objMinSupplier.Read() Then
                objPC = objMinSupplier.GetCurrentRow()
                intMinTop = Convert.ToInt16(objPC.GetItemValue("mintop")) '- 40
                intMinLeft = Convert.ToInt16(objPC.GetItemValue("minleft")) '- 20
                objSupplier = objDB.ExecuteSupply(strSql)
                strResult = "<MAP name='wpp' >"
                Do While objSupplier.Read()
                    objPC = objSupplier.GetCurrentRow()
                    Dim intLeft, intTop, intRight, intBottom As Integer

                    intLeft = (Convert.ToInt16(objPC.GetItemValue("rleft")) * 1.05) - intMinLeft
                    intTop = (Convert.ToInt16(objPC.GetItemValue("rtop")) * 1.05) - intMinTop
                    intRight = Convert.ToInt16(objPC.GetItemValue("rright")) - intMinLeft
                    intBottom = Convert.ToInt16(objPC.GetItemValue("rbottom")) - intMinTop
                    Select Case objPC.GetItemValue("stereotype").ToUpper()
                        Case = "NAVIGATIONCELL"
                            strResult += "<area shape='rect' coords='" & intLeft.ToString() & "," & intTop.ToString() & "," & intRight.ToString() & "," & intBottom.ToString() & "' href='FrmDetail.aspx?module=diagram&id=" & objPC.GetItemValue("pdata1") & "'  target='_self' >" & vbCrLf
                        Case = "EAMATRIXSPECIFICATION"
                            Dim strMatrixSQL As String = String.Format("select t_objectproperties.notes from t_objectproperties where t_objectproperties.object_id = {0} ", objPC.GetItemValue("object_id"))
                            Dim objRow As DataRow
                            objRow = ASPControlFactory.Statement2DataSet(strMatrixSQL, ConfigurationManager.AppSettings("eap_connection")).Tables(0).Rows(0)
                            Dim XMLItems As String() = objRow("Notes").ToUpper().Split(" ")
                            Dim strRegel As String = "<area shape='rect' coords='" & intLeft.ToString() & "," & intTop.ToString() & "," & intRight.ToString() & "," & intBottom.ToString() & "' href='FrmMatrix.aspx?mode=Package&sourcepackage=#sourceguid#&targetpackage=#targetguid#&sourcetype=#source#&targettype=#target#'  target='_self' >" & vbCrLf
                            For Each XMLItem As String In XMLItems
                                XMLItem = XMLItem.Replace("<br>", "")
                                If XMLItem.Contains("TARGETPACKAGE=") Then
                                    strRegel = strRegel.Replace("#targetguid#", XMLItem.Replace("TARGETPACKAGE=", "").Replace("""", ""))
                                End If
                                If XMLItem.Contains("TARGET=") Then
                                    strRegel = strRegel.Replace("#target#", XMLItem.Replace("TARGET=", "").Replace("""", ""))
                                End If

                                If XMLItem.Contains("SOURCEPACKAGE=") Then
                                    strRegel = strRegel.Replace("#sourceguid#", XMLItem.Replace("SOURCEPACKAGE=", "").Replace("""", ""))
                                End If
                                If XMLItem.Contains("SOURCE=") Then
                                    strRegel = strRegel.Replace("#source#", XMLItem.Replace("SOURCE=", "").Replace("""", ""))
                                End If
                            Next
                            strResult += strRegel.Replace("<br>", "").Replace(vbCrLf, "")
                        Case Else
                            Dim strDiagramSQL As String = String.Format("select d.Diagram_ID from t_object o ,t_xref x, t_diagram d where x.Supplier = d.ea_guid and o.ea_guid = x.Client and o.Object_ID = {0} union select pdata1 from t_object where pdata1 is not null and object_id = {0} ", objPC.GetItemValue("object_id"))
                            Dim objDS As DataSet = ASPControlFactory.Statement2DataSet(strDiagramSQL, ConfigurationManager.AppSettings("eap_connection"))
                            strTemplate = "<area shape='rect' coords='#rleft#,#rtop#,#rright#,#rbottom#' data-toggle='tooltip' href='FrmDetail.aspx?module=element&id=#object_id#' title='#name#: #note#'  target='_self' >" & vbCrLf
                            If objDS.Tables.Count > 0 Then
                                If objDS.Tables(0).Rows.Count > 0 Then
                                    Dim objRow As DataRow = objDS.Tables(0).Rows(0)
                                    strTemplate = "<area shape='rect' coords='#rleft#,#rtop#,#rright#,#rbottom#' data-toggle='tooltip' href='FrmDetail.aspx?module=diagram&id=#diagram_id#' title='#name#: #note#'  target='_self' >" & vbCrLf
                                    Dim strDiagramID As String = objRow("diagram_id").ToString()
                                    strTemplate = strTemplate.Replace("#diagram_id#", strDiagramID)
                                End If
                            End If
                            Dim strRegel = strTemplate.Replace("#rleft#", intLeft.ToString()).Replace("#rtop#", intTop.ToString()).Replace("#rright#", intRight.ToString()).Replace("#rbottom#", intBottom.ToString())
                            strResult += objPC.ProcessStatement(strRegel)
                    End Select
                Loop
                strResult += "</MAP>"
            End If
            objDB.CloseConnection(True)
        Catch ex As Exception

        End Try

        Return strResult
    End Function

    ''' <summary>
    ''' Transform a guid reference to the relevant id for the element. This makes navigation more simple
    ''' </summary>
    ''' <param name="id"></param>
    ''' <returns></returns>

    Public Shared Function Guid2Id(id As String) As String
        If id.Contains("{") Then
            Dim strSql As String
            strSql = " select object_id as id, 'Object' as type from t_object where ea_guid = '" + id + "' union "
            strSql += " select package_id as id, 'Package' as type from t_package where ea_guid = '" + id + "' union "
            strSql += " select diagram_id as id, 'Diagram' as type from t_diagram where ea_guid = '" + id + "' "
            Dim colPara As New DlaParameterContainer()
            colPara = ASPControlFactory.Statement2SingleRow(strSql, ConfigurationManager.AppSettings("eap_connection"))
            If colPara.GetItemCount > 0 Then
                Return colPara.GetItemValue("id")
            Else
                Return id
            End If
        Else
            Return id
        End If

    End Function
End Class
