<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="YDHBHZReport.aspx.cs" Inherits="LeaRun.WebApp.Content.Report.YDHBReport.YDHBHZReport" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
 <meta name="renderer" content="ie-stand" />
    <link href="/Content/Scripts/ChinaExcel/styles.css" rel="stylesheet" />
    <script src="/Content/Scripts/ChinaExcel/common.js"></script>
    <script language="JavaScript" event="onclick()" for="cbButton">
        return onCbClickEvent(this);
    </script>

</head>
<body bottommargin="0" leftmargin="0" topmargin="0" rightmargin="0" onload="init1();">
    <form id="form1" runat="server">
        <div>

            <table width="100%" border="0">
                <tr id="InsertCells">
                    <td>选择年月：<asp:DropDownList runat="server" ID="yearlist" AutoPostBack="true"  OnSelectedIndexChanged="yearlist_SelectedIndexChanged"></asp:DropDownList>
                    <asp:DropDownList runat="server" ID="monthlist" AutoPostBack="true" OnSelectedIndexChanged="monthlist_SelectedIndexChanged"></asp:DropDownList>
                    </td>
                    <td id="minelisttd">
                        <asp:TextBox
                            ID="RowCount" Text="1" runat="Server" Style="display: none"></asp:TextBox><asp:TextBox
                                ID="DigCount" Text="1" runat="Server" Style="display: none"></asp:TextBox><asp:TextBox
                                    ID="IsQuery" Text="0" runat="Server" Style="display: none"></asp:TextBox></td>
                    <td width="80px"></td>
                    <td>&nbsp;</td>
                    <td align="right">
                        <asp:Button ID="ButtonQuery" runat="server" CssClass="button" Text="查  询" OnClick="ButtonQuery_Click"></asp:Button></td>
                </tr>
            </table>
        </div>
        <table width="100%">
            <tr>
                <td>
                    <a class="tbButton" id="cmdPrintSetup" title="打印设置" href="" name="cbButton">
                        <img height="16" src="/Content/Scripts/ChinaExcel/printsetup.gif" width="16" align="absMiddle"></a>
                    <a class="tbButton" id="cmdFilePrint" title="打印" href="" name="cbButton">
                        <img height="16" src="/Content/Scripts/ChinaExcel/print.gif" width="16" align="absMiddle"></a>
                    <a class="tbButton" id="cmdFilePrintPreview" title="打印预览" href="" name="cbButton">
                        <img height="16" src="/Content/Scripts/ChinaExcel/printpreview.gif" width="16" align="absMiddle"></a>
                </td>
            </tr>
        </table>
        <div id="EXAMPLE_DIV_ID" style="width: 100%">
        </div>
        <script language="javascript">
            CreateControl("EXAMPLE_DIV_ID", "clsid:15261F9B-22CC-4692-9089-0C40ACBDFDD8", "ChinaExcel", "100%", "600px")
        </script>
        <script language="javascript">
            function init1() {
                document.forms[0].ChinaExcel.Login("TD_AUTO", "26d7bbcc1fa4d554300ebd02b0ebc387", "");
                document.forms[0].ChinaExcel.ReadHttpTabFile("/Content/Report/YDHBReport/YDHBHZReport.tab");
                var mydate = new Date();
                var year = mydate.getFullYear();
                var month = mydate.getMonth()+1;
                var day = mydate.getDate();
                var rowCount = document.forms[0].RowCount.value;

                if (document.forms[0].IsQuery.value > 0) {

                    document.forms[0].ChinaExcel.InsertFormatRows(4, rowCount * 1 - 1,4, 4);
                    document.forms[0].ChinaExcel.ReadHttpXMLCellData("YDHBHZReport.xml", 4, 1, true);
                    document.forms[0].ChinaExcel.SetCellShowVal(2, 1, "绿建区"+<%=this.monthlist.SelectedValue %>+"月份主要工作安排表");
                    document.forms[0].ChinaExcel.SetCellShowVal(8+rowCount * 1 - 1, 5, year+"年"+month+"月"+day+"日");
                    document.forms[0].IsQuery.value = 0;
               

                    var mainDataRow = rowCount * 1 +1;
                    var endRow = 0;
                    var startRow = 4;
                    document.forms[0].ChinaExcel.ReCalculate();
                    var firstRowValue = document.forms[0].ChinaExcel.GetCellValue(3, 1);
                   
              
                    for (var rowi = 4; rowi <= mainDataRow + 3; rowi++) {
                        var currentRowValue = document.forms[0].ChinaExcel.GetCellValue(rowi, 1);
                        if (currentRowValue != firstRowValue) {
                            endRow = rowi - 1;
                            document.forms[0].ChinaExcel.CombiNation(startRow, endRow, 1, 1);
                            firstRowValue = currentRowValue;
                            startRow = rowi;
                        }
                        if (rowi == mainDataRow + 3) {
                            document.forms[0].ChinaExcel.CombiNation(startRow, mainDataRow + 3, 1, 1);
                        }
                    }
                    var twoRowValue = document.forms[0].ChinaExcel.GetCellValue(3, 2);
                    for (var rowi = 4; rowi <= mainDataRow + 3; rowi++) {
                        var currentRowValue = document.forms[0].ChinaExcel.GetCellValue(rowi, 2);
                        if (currentRowValue != twoRowValue) {
                            endRow = rowi - 1;
                            document.forms[0].ChinaExcel.CombiNation(startRow, endRow, 2, 2);
                            twoRowValue = currentRowValue;
                            startRow = rowi;
                        }
                        if (rowi == mainDataRow + 3) {
                            document.forms[0].ChinaExcel.CombiNation(startRow, mainDataRow + 3, 2, 2);
                        }
                    }
                    var twoRowValue = document.forms[0].ChinaExcel.GetCellValue(3, 6);
                    for (var rowi = 4; rowi <= mainDataRow + 3; rowi++) {
                        var currentRowValue = document.forms[0].ChinaExcel.GetCellValue(rowi, 6);
                        if (currentRowValue != twoRowValue) {
                            endRow = rowi - 1;
                            document.forms[0].ChinaExcel.CombiNation(startRow, endRow, 6, 6);
                            twoRowValue = currentRowValue;
                            startRow = rowi;
                        }
                        if (rowi == mainDataRow + 3) {
                            document.forms[0].ChinaExcel.CombiNation(startRow, mainDataRow + 3, 6, 6);
                        }
                    }
                    var twoRowValue = document.forms[0].ChinaExcel.GetCellValue(3, 7);
                    for (var rowi = 4; rowi <= mainDataRow + 3; rowi++) {
                        var currentRowValue = document.forms[0].ChinaExcel.GetCellValue(rowi, 7);
                        if (currentRowValue != twoRowValue) {
                            endRow = rowi - 1;
                            document.forms[0].ChinaExcel.CombiNation(startRow, endRow, 7, 7);
                            twoRowValue = currentRowValue;
                            startRow = rowi;
                        }
                        if (rowi == mainDataRow + 3) {
                            document.forms[0].ChinaExcel.CombiNation(startRow, mainDataRow + 3, 7, 7);
                        }
                    }
                }
                document.forms[0].ChinaExcel.ShowHeader = false;
                document.forms[0].ChinaExcel.ShowGrid = false;
                document.forms[0].ChinaExcel.SetCellProtect(1, 1, 3 + parseInt(rowCount), 4, true);
                document.forms[0].ChinaExcel.DesignMode = false;
                document.forms[0].ChinaExcel.ReCalculate();
                document.forms[0].ChinaExcel.RefreshViewSize();
            }
        </script>

    </form>
</body>
</html>
