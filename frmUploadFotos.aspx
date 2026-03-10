<%@ Page Language="VB" MasterPageFile="~/bootstrap.master" AutoEventWireup="false" ValidateRequest="false" CodeFile="frmUploadFotos.aspx.vb" Inherits="frmUploadFotos" Title="DLA" %>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="formframe">
        <form id="FORM1" method="post" enctype="multipart/form-data" runat="server">
            <div class="row">
                <div class="card h-100">
                    <h4 class="card-header">Upload Files</h4>
                    <div class="card-body">
                        <table>
                            <tr>
                                <th colspan='2'>Select your files</th>
                            </tr>
                            <tr>
                                <td>File 1
                                </td>
                                <td>
                                    <input type="file" name="FILE1" id="File1" runat="server" style="width: 392px" />
                                </td>
                                <td rowspan="5">&nbsp;Upload to?
                                    <asp:RadioButtonList ID="RadioButtonListUpload" runat="server">
                                        <asp:ListItem Selected="True" Value="Upload">Upload directory</asp:ListItem>
                                        <asp:ListItem  Value="App_Data">Data directory</asp:ListItem>
                                        <asp:ListItem Value="Images">Image directory</asp:ListItem>
                                        <asp:ListItem Value="Documenten">Document directory</asp:ListItem>
                                        <asp:ListItem Value="Diagrams">Diagram directory</asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                            </tr>
                            <tr>
                                <td>File 2
                                </td>
                                <td>
                                    <input type="file" name="FILE2" id="File2" runat="server" style="width: 392px" />
                                </td>
                            </tr>
                            <tr>
                                <td>File 3
                                </td>
                                <td>
                                    <input type="file" name="FILE3" id="File3" runat="server" style="width: 392px" />
                                </td>
                            </tr>
                            <tr>
                                <td>File 4
                                </td>
                                <td>
                                    <input type="file" name="FILE4" id="File4" runat="server" style="width: 392px" />
                                </td>
                            </tr>
                            <tr>
                                <td>File 5
                                </td>
                                <td>
                                    <input type="file" name="FILE5" id="File5" runat="server" style="width: 392px" />
                                </td>


                            </tr>
                            <tr>
                                <td colspan='3'>
                                    <span id='melding' runat="server" />
                                </td>
                            </tr>
                        </table>
                        <div class="card-footer">
                            <input type="button" id="UploadButton" value="Upload" name="UploadButton"
                                runat="server" class="btn btn-primary btn-block" onserverclick="UploadButton_ServerClick" />
                        </div>
                    </div>


                </div>

            </div>




        </form>
    </div>

</asp:Content>
