using Microsoft.CSharp.RuntimeBinder;
using Microsoft.Office.Interop.Excel;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
namespace HAWebMvc.Util
{
    public class ExportUtil
    {
        [System.Runtime.CompilerServices.CompilerGenerated]
        private static class SiteContainer0
        {
            public static CallSite<Func<CallSite, object, Worksheet>> p__Site1;
            public static CallSite<Func<CallSite, object, object, object>> p__Site2;
        }
        [System.Runtime.CompilerServices.CompilerGenerated]
        private static class SiteContainer3
        {
            public static CallSite<Func<CallSite, object, Worksheet>> p__Site4;
            public static CallSite<Func<CallSite, object, object, object>> p__Site5;
        }
        public static string ExportExcel(System.Data.DataTable dt)
        {
            System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
            if (dt != null)
            {
                int count = dt.Columns.Count;
                int count2 = dt.Rows.Count;
                stringBuilder.Append("<?xml version=\"1.0\"?>");
                stringBuilder.Append("<?mso-application progid=\"Excel.Sheet\"?>");
                stringBuilder.Append("<Workbook xmlns=\"urn:schemas-microsoft-com:office:spreadsheet\" xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\" xmlns:ss=\"urn:schemas-microsoft-com:office:spreadsheet\" xmlns:html=\"http://www.w3.org/TR/REC-html40\">");
                stringBuilder.Append("<Worksheet ss:Name=\"Sheet1\">");
                stringBuilder.Append("<Table>");
                for (int i = 0; i < count; i++)
                {
                    stringBuilder.Append("<Column ss:AutoFitWidth=\"0\" ss:Width=\"120\"/>");
                }
                stringBuilder.Append("<Row>");
                for (int i = 0; i < count; i++)
                {
                    stringBuilder.AppendFormat("<Cell><Data ss:Type=\"String\">{0}</Data></Cell>", dt.Columns[i].ColumnName);
                }
                stringBuilder.Append("</Row>");
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < count2; i++)
                    {
                        stringBuilder.Append("<Row>");
                        for (int j = 0; j < count; j++)
                        {
                            stringBuilder.AppendFormat("<Cell><Data ss:Type=\"String\">{0}</Data></Cell>", dt.Rows[i][j]);
                        }
                        stringBuilder.Append("</Row>");
                    }
                }
                stringBuilder.Append("</Table>");
                stringBuilder.Append("</Worksheet>");
                stringBuilder.Append("</Workbook>");
            }
            return stringBuilder.ToString();
        }
        public static bool ExportExcelFile(System.Data.DataTable dt, string filePathName, int startRowNum, string columnChar)
        {
            return ExportUtil.ExportExcelFile(dt, filePathName, startRowNum, columnChar, 1);
        }
        public static bool ExportExcelFile(System.Data.DataTable dt, string filePathName, int startRowNum, string columnChar, int sheetIndex)
        {
            if (sheetIndex < 1)
            {
                sheetIndex = 1;
            }
            object value = System.Reflection.Missing.Value;
            Application application = (Application)System.Activator.CreateInstance(System.Type.GetTypeFromCLSID(new System.Guid("00024500-0000-0000-C000-000000000046")));
            Workbook workbook = application.Workbooks.Open(filePathName, false, value, value, value, value, value, value, value, value, value, value, value, value, value);
            application.Visible = false;
            if (ExportUtil.SiteContainer0.p__Site1 == null)
            {
                ExportUtil.SiteContainer0.p__Site1 = CallSite<Func<CallSite, object, Worksheet>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(Worksheet), typeof(ExportUtil)));
            }
            Worksheet worksheet = ExportUtil.SiteContainer0.p__Site1.Target(ExportUtil.SiteContainer0.p__Site1, workbook.Worksheets.get_Item(sheetIndex));
            if (dt != null && dt.Rows.Count > 0)
            {
                Range range = worksheet.get_Range("A" + startRowNum, columnChar + (dt.Rows.Count + startRowNum - 1));
                range.Borders.Color = ColorTranslator.ToOle(Color.Black);
                range.Borders.get_Item(XlBordersIndex.xlEdgeTop).Weight = 2;
                range.Borders.get_Item(XlBordersIndex.xlEdgeRight).Weight = 2;
                range.Borders.get_Item(XlBordersIndex.xlEdgeBottom).Weight = 2;
                range.Borders.get_Item(XlBordersIndex.xlEdgeLeft).Weight = 2;
                range.WrapText = true;
                Range range2 = worksheet.get_Range(columnChar + startRowNum, columnChar + (dt.Rows.Count + startRowNum - 1));
                range2.Borders.get_Item(XlBordersIndex.xlEdgeRight).Weight = 3;
                Range range3 = worksheet.get_Range("A" + (dt.Rows.Count + startRowNum - 1), columnChar + (dt.Rows.Count + startRowNum - 1));
                range3.Borders.get_Item(XlBordersIndex.xlEdgeBottom).Weight = 3;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        if (ExportUtil.SiteContainer0.p__Site2 == null)
                        {
                            ExportUtil.SiteContainer0.p__Site2 = CallSite<Func<CallSite, object, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.SetMember(CSharpBinderFlags.None, "Value", typeof(ExportUtil), new CSharpArgumentInfo[]
                            {
                                CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
                                CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
                            }));
                        }
                        ExportUtil.SiteContainer0.p__Site2.Target(ExportUtil.SiteContainer0.p__Site2, worksheet.Cells[startRowNum + i, j + 1], dt.Rows[i][j]);
                    }
                }
            }
            workbook.Save();
            workbook.Close(false, value, value);
            application.Workbooks.Close();
            application.Application.Quit();
            application.Quit();
            System.Runtime.InteropServices.Marshal.ReleaseComObject(worksheet);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(application);
            System.GC.Collect();
            return true;
        }
        public static bool ExportExcelFile(System.Data.DataTable dt, string filePathName, int startRowNum, int startColumnNum, string startColumnChar, string columnChar, int sheetIndex)
        {
            if (sheetIndex < 1)
            {
                sheetIndex = 1;
            }
            if (startColumnNum < 1)
            {
                startColumnNum = 1;
            }
            if (startColumnChar == "")
            {
                startColumnChar = "A";
            }
            object value = System.Reflection.Missing.Value;
            Application application = (Application)System.Activator.CreateInstance(System.Type.GetTypeFromCLSID(new System.Guid("00024500-0000-0000-C000-000000000046")));
            Workbook workbook = application.Workbooks.Open(filePathName, false, value, value, value, value, value, value, value, value, value, value, value, value, value);
            application.Visible = false;
            if (ExportUtil.SiteContainer3.p__Site4 == null)
            {
                ExportUtil.SiteContainer3.p__Site4 = CallSite<Func<CallSite, object, Worksheet>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(Worksheet), typeof(ExportUtil)));
            }
            Worksheet worksheet = ExportUtil.SiteContainer3.p__Site4.Target(ExportUtil.SiteContainer3.p__Site4, workbook.Worksheets.get_Item(sheetIndex));
            if (dt != null && dt.Rows.Count > 0)
            {
                Range range = worksheet.get_Range(startColumnChar + startRowNum, columnChar + (dt.Rows.Count + startRowNum - 1));
                range.Borders.Color = ColorTranslator.ToOle(Color.Black);
                range.Borders.get_Item(XlBordersIndex.xlEdgeTop).Weight = 2;
                range.Borders.get_Item(XlBordersIndex.xlEdgeRight).Weight = 2;
                range.Borders.get_Item(XlBordersIndex.xlEdgeBottom).Weight = 2;
                range.Borders.get_Item(XlBordersIndex.xlEdgeLeft).Weight = 2;
                range.WrapText = true;
                Range range2 = worksheet.get_Range(columnChar + startRowNum, columnChar + (dt.Rows.Count + startRowNum - 1));
                range2.Borders.get_Item(XlBordersIndex.xlEdgeRight).Weight = 3;
                Range range3 = worksheet.get_Range(startColumnChar + (dt.Rows.Count + startRowNum - 1), columnChar + (dt.Rows.Count + startRowNum - 1));
                range3.Borders.get_Item(XlBordersIndex.xlEdgeBottom).Weight = 3;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        if (ExportUtil.SiteContainer3.p__Site5 == null)
                        {
                            ExportUtil.SiteContainer3.p__Site5 = CallSite<Func<CallSite, object, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.SetMember(CSharpBinderFlags.None, "Value", typeof(ExportUtil), new CSharpArgumentInfo[]
                            {
                                CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
                                CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
                            }));
                        }
                        ExportUtil.SiteContainer3.p__Site5.Target(ExportUtil.SiteContainer3.p__Site5, worksheet.Cells[startRowNum + i, startColumnNum + j], dt.Rows[i][j]);
                    }
                }
            }
            workbook.Save();
            workbook.Close(false, value, value);
            application.Workbooks.Close();
            application.Application.Quit();
            application.Quit();
            System.Runtime.InteropServices.Marshal.ReleaseComObject(worksheet);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(application);
            System.GC.Collect();
            return true;
        }
        public static bool ExportExcelFileNpoi(System.Data.DataTable dt, string filePathName)
        {
            HSSFWorkbook hSSFWorkbook = new HSSFWorkbook();
            ISheet sheet = hSSFWorkbook.CreateSheet("test_01");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    IRow row = sheet.CreateRow(i);
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        row.CreateCell(i).SetCellValue(dt.Rows[i][j].ToString());
                    }
                }
            }
            System.IO.FileStream fileStream = new System.IO.FileStream(filePathName, System.IO.FileMode.OpenOrCreate);
            hSSFWorkbook.Write(fileStream);
            fileStream.Flush();
            fileStream.Close();
            return true;
        }
    }
}

