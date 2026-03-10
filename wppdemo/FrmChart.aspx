<%@ Page Title="" Language="VB" MasterPageFile="~/Bootstrap.master" AutoEventWireup="false" CodeFile="FrmChart.aspx.vb" Inherits="FrmChart" %>
<%@ Register Assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI.DataVisualization.Charting" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <form runat="server" id="chartform">
        <div class="row" >            
            <div class="col-lg-8" >
                <div class="card h-100">
                    <h4 class="card-header">Graph view</h4>
                    <asp:Chart ID="WPPChart" runat="server" Width="600px" Height="800px">
                        <Titles>
                            <asp:Title ShadowOffset="53" Name="WPP chart" />
                        </Titles>
                        <Legends>
                            <asp:Legend Alignment="Center" Docking="Right" IsTextAutoFit="False" Name="Default" LegendStyle="Table" />
                        </Legends>
                        <Series>
                            <asp:Series Name="Default" IsValueShownAsLabel="true" IsVisibleInLegend="true" IsXValueIndexed="true">
<SmartLabelStyle Enabled="False" ></SmartLabelStyle></asp:Series>
                        </Series>
                        <ChartAreas>
                            <asp:ChartArea Name="ChartDefault"></asp:ChartArea>
                        </ChartAreas>
                    </asp:Chart>
                </div>
            </div>
            <div class="col-lg-4 col-md-3" >
                <div class="card h-100" >
                    <h4 class="card-header">Graph data</h4>
                    <asp:RadioButtonList ID="RadioButtonListQuery" runat="server"></asp:RadioButtonList>
                    <br />
                    <h4 class="card-header">Graphstyle</h4>
                    <asp:RadioButtonList ID="RadioButtonListStyle" runat="server"></asp:RadioButtonList>
                    <br />
                    <asp:Button ID="ButtonLoad" runat="server" Text="Display graph" class="btn btn-lg btn-primary btn-block" />
                </div>
            </div>
      </div>
    </form>
</asp:Content>
