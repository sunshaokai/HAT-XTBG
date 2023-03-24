using Newtonsoft.Json;
using NPOI.HPSF;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;

namespace LeaRun.Utilities
{
    /// <summary>
    /// 导出Excel帮助类
    /// </summary>
    public class DeriveExcel
    {
        /// <summary>
        /// IList导出Excel
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list">集合</param>
        /// <param name="DataColumn">字段</param>
        /// <param name="fileName"></param>
        public static void ListToExcel<T>(IList list, string[] DataColumn, string fileName)
        {
            HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
            HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.UTF8;
            HttpContext.Current.Response.Charset = "Utf-8";
            HttpContext.Current.Response.AppendHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(fileName + ".xls", System.Text.Encoding.UTF8));
            StringBuilder sbHtml = new StringBuilder();
            sbHtml.AppendLine("<meta http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\">");
            sbHtml.AppendLine("<table cellspacing=\"0\" cellpadding=\"5\" rules=\"all\" border=\"1\">");
            //写出列名
            sbHtml.AppendLine("<tr style=\"background-color: #FFE88C;font-weight: bold; white-space: nowrap;\">");
            foreach (string item in DataColumn)
            {
                string[] stritem = item.Split(':');
                sbHtml.AppendLine("<td>" + stritem[0] + "</td>");
            }
            sbHtml.AppendLine("</tr>");
            //写数据
            foreach (T entity in list)
            {
                Hashtable ht = HashtableHelper.GetModelToHashtable<T>(entity);
                sbHtml.Append("<tr>");
                foreach (string item in DataColumn)
                {
                    string[] stritem = item.Split(':');
                    sbHtml.Append("<td>").Append(ht[stritem[1]]).Append("</td>");
                }
                sbHtml.AppendLine("</tr>");
            }
            sbHtml.AppendLine("</table>");
            HttpContext.Current.Response.Write(sbHtml.ToString());
            HttpContext.Current.Response.End();
        }
        /// <summary>
        /// DataTable导出Excel
        /// </summary>
        /// <param name="data">集合</param>
        /// <param name="DataColumn">字段</param>
        /// <param name="fileName">文件名称</param>
        public static void DataTableToExcel(DataTable data, string[] DataColumn, string fileName)
        {
            HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
            HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.UTF8;
            HttpContext.Current.Response.Charset = "Utf-8";
            HttpContext.Current.Response.AppendHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(fileName + ".xls", System.Text.Encoding.UTF8));
            StringBuilder sbHtml = new StringBuilder();
            sbHtml.AppendLine("<meta http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\">");
            sbHtml.AppendLine("<table cellspacing=\"0\" cellpadding=\"5\" rules=\"all\" border=\"1\">");
            //写出列名
            sbHtml.AppendLine("<tr style=\"background-color: #FFE88C;font-weight: bold; white-space: nowrap;\">");
            foreach (string item in DataColumn)
            {
                sbHtml.AppendLine("<td>" + item + "</td>");
            }
            sbHtml.AppendLine("</tr>");
            //写数据
            foreach (DataRow row in data.Rows)
            {
                sbHtml.Append("<tr>");
                foreach (string item in DataColumn)
                {
                    sbHtml.Append("<td>").Append(row[item]).Append("</td>");
                }
                sbHtml.AppendLine("</tr>");
            }
            sbHtml.AppendLine("</table>");
            HttpContext.Current.Response.Write(sbHtml.ToString());
            HttpContext.Current.Response.End();
        }
        /// <summary>
        /// Table标签导出Excel
        /// </summary>
        /// <param name="sbHtml">html标签</param>
        /// <param name="fileName">文件名</param>
        public static void HtmlToExcel(StringBuilder sbHtml, string fileName)
        {
            if (sbHtml.Length > 0)
            {
                HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
                HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.UTF8;
                HttpContext.Current.Response.Charset = "Utf-8";
                HttpContext.Current.Response.AppendHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(fileName + ".xls", System.Text.Encoding.UTF8));
                HttpContext.Current.Response.Write(sbHtml.ToString());
                HttpContext.Current.Response.End();
            }
        }
        /// <summary>
        /// JqGrid导出Excel
        /// </summary>
        /// <param name="JsonColumn">表头</param>
        /// <param name="JsonData">数据</param>
        /// <param name="ExportField">导出字段</param>
        /// <param name="fileName">文件名</param>
        public static void JqGridToExcel(string JsonColumn, string JsonData, string ExportField, string fileName)
        {
            List<JqGridColumn> ListColumn = JsonConvert.DeserializeObject<List<JqGridColumn>>(JsonColumn);
            HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
            HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.UTF8;
            HttpContext.Current.Response.Charset = "Utf-8";
            HttpContext.Current.Response.AppendHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(fileName + ".xls", System.Text.Encoding.UTF8));
            StringBuilder sbHtml = new StringBuilder();
            sbHtml.AppendLine("<meta http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\">");
            sbHtml.AppendLine("<table cellspacing=\"0\" cellpadding=\"5\" rules=\"all\" border=\"1\">");
            //写出列名
            sbHtml.AppendLine("<tr style=\"background-color: #FFE88C;font-weight: bold; white-space: nowrap;\">");
            string[] FieldInfo = ExportField.Split(',');
            foreach (string item in FieldInfo)
            {
                IList list = ListColumn.FindAll(t => t.name == item);
                foreach (JqGridColumn jqgridcolumn in list)
                {
                    if (jqgridcolumn.hidden.ToLower() == "false" && jqgridcolumn.label != null)
                    {
                        sbHtml.AppendLine("<td style=\"width:" + jqgridcolumn.width + "px;text-align:" + jqgridcolumn.align + "\">" + jqgridcolumn.label + "</td>");
                    }
                }
            }
            sbHtml.AppendLine("</tr>");
            //写数据
            DataTable dt = JsonData.JsonToDataTable();
            foreach (DataRow row in dt.Rows)
            {
                sbHtml.Append("<tr>");
                foreach (string item in FieldInfo)
                {
                    IList list = ListColumn.FindAll(t => t.name == item);
                    foreach (JqGridColumn jqgridcolumn in list)
                    {
                        if (jqgridcolumn.hidden.ToLower() == "false" && jqgridcolumn.label != null)
                        {
                            object text = row[jqgridcolumn.name];
                            sbHtml.Append("<td style=\"width:" + jqgridcolumn.width + "px;text-align:" + jqgridcolumn.align + "\">").Append(text).Append("</td>");
                        }
                    }
                }
                sbHtml.AppendLine("</tr>");
            }
            sbHtml.AppendLine("</table>");
            HttpContext.Current.Response.Write(sbHtml.ToString());
            HttpContext.Current.Response.End();
        }

        public static MemoryStream ExportToExcel(DataSet ds, string excelType, string[] columnHeaders)
        {
            IWorkbook workbook = null;
            if (excelType == "xls")
            {
                workbook = new HSSFWorkbook();//2003
            }
            else
            {
                workbook = new XSSFWorkbook();//2007
            }

            #region 开始循环DS中的Table,DS中的每个表创建一个Sheet
            for (int p = 0; p < ds.Tables.Count; p++)
            {
                #region 创建一个sheet
                ISheet sheet = workbook.CreateSheet("sheet" + (p + 1));
                //设置大标题行   
                int rowCount = 0;


                //设置全局列宽和行高   
                sheet.DefaultColumnWidth = 14; //全局列宽   
                sheet.DefaultRowHeightInPoints = 15; //全局行高   
                //设置标题行数据   
                int a = 0;


                IRow row1 = sheet.CreateRow(rowCount); //创建报表表头标题列   
                                                       //for (int k = 0; k < ds.Tables[p].Columns.Count; k++)
                                                       //{ //将DataTable的列标题输出到Excel
                                                       //    columnName = ds.Tables[p].Columns[k].ColumnName;
                                                       //    row1.CreateCell(a).SetCellValue(columnName);
                                                       //    a++;
                                                       //}
                                                       // var style = SetCellBorder(workbook);

                for (int k = 0; k < columnHeaders.Length; k++)
                {  //将传递过来的字符串表头进行拆分到Excel

                    string columnName = columnHeaders[k];
                    ICell cell = row1.CreateCell(a);
                    cell.SetCellValue(columnName);

                    #region 设置单元格的边框
                    //    cell.CellStyle = style;
                    #endregion
                    a++;
                }

                //填写ds数据进excel   
                for (int i = 0; i < ds.Tables[p].Rows.Count; i++) //写行数据   
                {
                    IRow row2 = sheet.CreateRow(i + rowCount + 1);
                    int b = 0;
                    for (int j = 0; j < ds.Tables[p].Columns.Count; j++)
                    {
                        string dgvValue = string.Empty;
                        dgvValue = ds.Tables[p].Rows[i][j].ToString();
                        ICell cell = row2.CreateCell(b);
                        cell.SetCellValue(dgvValue);

                        #region 设置单元格的边框
                        //  cell.CellStyle = style;
                        #endregion
                        b++;
                    }
                }

                #endregion
            }
            #endregion

            //创建excel   
            MemoryStream memoryStream = new MemoryStream();
            workbook.Write(memoryStream);
            memoryStream.Seek(0, SeekOrigin.Begin);
            return memoryStream;
        }


        static HSSFWorkbook hssfworkbook;

        /// <summary>
        /// 拷贝现有格式，导入数据，包含图片（条形码）数据
        /// </summary>
        /// <returns></returns>
        public static bool DataToExcel(string filePath, Dictionary<int[], string> xyAxis, Dictionary<int[], DataTable> dtAxis)
        {
            bool result = false;
            FileStream fs = null;
            IRow row = null;
            ISheet sheet = null;
            ICell cell = null;

            FileStream file = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            hssfworkbook = new HSSFWorkbook(file);

            DocumentSummaryInformation dsi = PropertySetFactory.CreateDocumentSummaryInformation();
            hssfworkbook.DocumentSummaryInformation = dsi;

            SummaryInformation si = PropertySetFactory.CreateSummaryInformation();
            hssfworkbook.SummaryInformation = si;

            try
            {
                sheet = hssfworkbook.GetSheet("Sheet1");//创建一个名称为Sheet0的表
                if (xyAxis != null)
                {
                    foreach (KeyValuePair<int[], string> kv in xyAxis)
                    {
                        row = sheet.GetRow(kv.Key[0]);
                        if (row == null)
                        {
                            row = sheet.CreateRow(kv.Key[0]);
                        }
                        cell = row.GetCell(kv.Key[1]);
                        if (cell == null)
                        {
                            cell = row.CreateCell(kv.Key[1]);
                        }
                        if (kv.Value != null)
                        {
                            cell.SetCellValue(kv.Value.ToString().Contains("0:00:00") ? Convert.ToDateTime(kv.Value).ToShortDateString() : kv.Value);
                        }
                    }
                }
                if (dtAxis != null)
                {
                    foreach (KeyValuePair<int[], DataTable> kv in dtAxis)
                    {
                        for (int i = 0; i < kv.Value.Rows.Count; i++)
                        {
                            row = sheet.GetRow(kv.Key[0] + i);
                            if (row == null)
                            {
                                row = sheet.CreateRow(kv.Key[0] + i);
                            }

                            for (int j = 0; j < kv.Value.Columns.Count; j++)
                            {
                                cell = row.GetCell(kv.Key[1] + j);
                                if (cell == null)
                                {
                                    cell = row.CreateCell(kv.Key[1] + j);
                                }
                                if (kv.Value.Rows[i][j] != null)
                                {
                                    cell.SetCellValue(Convert.ToString(kv.Value.Rows[i][j]).Contains("0:00:00") ? Convert.ToDateTime(Convert.ToString(kv.Value.Rows[i][j])).ToShortDateString() : Convert.ToString(kv.Value.Rows[i][j]));
                                }
                            }
                        }
                    }
                }
                using (fs = File.OpenWrite(filePath))
                {
                    hssfworkbook.Write(fs);//向打开的这个xls文件中写入数据
                }
                return result;
            }
            catch (Exception)
            {
                if (fs != null)
                {
                    fs.Close();
                }
                return false;
            }
        }

        /// <summary>
        /// 拷贝现有格式，导入数据，包含图片（条形码）数据
        /// </summary>
        /// <returns></returns>
        public static bool DataToExcelAutoSheet(string filePath, string sheetName, Dictionary<int[], string> xyAxis, Dictionary<int[], DataTable> dtAxis)
        {
            bool result = false;
            FileStream fs = null;
            IRow row = null;
            ISheet sheet = null;
            ICell cell = null;

            FileStream file = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            hssfworkbook = new HSSFWorkbook(file);

            DocumentSummaryInformation dsi = PropertySetFactory.CreateDocumentSummaryInformation();
            hssfworkbook.DocumentSummaryInformation = dsi;

            SummaryInformation si = PropertySetFactory.CreateSummaryInformation();
            hssfworkbook.SummaryInformation = si;

            try
            {
                sheet = hssfworkbook.GetSheet(sheetName);//创建一个名称为Sheet0的表
                if (xyAxis != null)
                {
                    foreach (KeyValuePair<int[], string> kv in xyAxis)
                    {
                        row = sheet.GetRow(kv.Key[0]);
                        if (row == null)
                        {
                            row = sheet.CreateRow(kv.Key[0]);
                        }
                        cell = row.GetCell(kv.Key[1]);
                        if (cell == null)
                        {
                            cell = row.CreateCell(kv.Key[1]);
                        }
                        if (kv.Value != null)
                        {
                            ///如果是数字就用数字格式
                            if (StringHelper.IsNumberId(kv.Value))
                            {
                                cell.SetCellValue(Convert.ToDouble(kv.Value));
                            }
                            else
                            {
                                cell.SetCellValue(kv.Value.ToString().Contains("0:00:00") ? Convert.ToDateTime(kv.Value).ToShortDateString() : kv.Value.Replace("&nbsp;", ""));
                            }
                        }
                    }
                }
                if (dtAxis != null)
                {
                    foreach (KeyValuePair<int[], DataTable> kv in dtAxis)
                    {
                        for (int i = 0; i < kv.Value.Rows.Count; i++)
                        {
                            row = sheet.GetRow(kv.Key[0] + i);
                            if (row == null)
                            {
                                row = sheet.CreateRow(kv.Key[0] + i);
                            }

                            for (int j = 0; j < kv.Value.Columns.Count; j++)
                            {
                                cell = row.GetCell(kv.Key[1] + j);
                                if (cell == null)
                                {
                                    cell = row.CreateCell(kv.Key[1] + j);
                                }
                                try
                                {
                                    if (kv.Value.Rows[i][j] != DBNull.Value && !string.IsNullOrEmpty(kv.Value.Rows[i][j].ToString()) && kv.Value.Rows[i][j].ToString() != "&nbsp;")
                                    {
                                        ///如果是数字就用数字格式
                                        if (StringHelper.IsNumberId(kv.Value.Rows[i][j].ToString()))
                                        {
                                            cell.SetCellValue(Convert.ToDouble(kv.Value.Rows[i][j]));
                                        }
                                        else
                                        {
                                            cell.SetCellValue(Convert.ToString(kv.Value.Rows[i][j]).Contains("0:00:00") ? Convert.ToDateTime(Convert.ToString(kv.Value.Rows[i][j])).ToShortDateString() : Convert.ToString(kv.Value.Rows[i][j]));
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    string errorMessage = ex.Message;
                                }
                            }
                        }
                    }
                }
                sheet.ForceFormulaRecalculation = true;
                using (fs = File.OpenWrite(filePath))
                {
                    hssfworkbook.Write(fs);//向打开的这个xls文件中写入数据
                }
                return result;
            }
            catch (Exception)
            {
                if (fs != null)
                {
                    fs.Close();
                }
                return false;
            }
        }

        /// <summary>
        /// 拷贝现有格式，导入数据，包含图片（条形码）数据
        /// </summary>
        /// <returns></returns>
        public static bool DataToExcelDouble(string filePath, Dictionary<int[], double> xyAxis, Dictionary<int[], DataTable> dtAxis)
        {
            bool result = false;
            FileStream fs = null;
            IRow row = null;
            ISheet sheet = null;
            ICell cell = null;

            FileStream file = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            hssfworkbook = new HSSFWorkbook(file);

            DocumentSummaryInformation dsi = PropertySetFactory.CreateDocumentSummaryInformation();
            hssfworkbook.DocumentSummaryInformation = dsi;

            SummaryInformation si = PropertySetFactory.CreateSummaryInformation();
            hssfworkbook.SummaryInformation = si;

            try
            {
                sheet = hssfworkbook.GetSheet("Sheet1");//创建一个名称为Sheet0的表
                if (xyAxis != null)
                {
                    foreach (KeyValuePair<int[], double> kv in xyAxis)
                    {
                        row = sheet.GetRow(kv.Key[0]);
                        if (row == null)
                        {
                            row = sheet.CreateRow(kv.Key[0]);
                        }
                        cell = row.GetCell(kv.Key[1]);
                        if (cell == null)
                        {
                            cell = row.CreateCell(kv.Key[1]);
                        }
                        cell.SetCellValue(kv.Value);
                    }
                }
                if (dtAxis != null)
                {
                    foreach (KeyValuePair<int[], DataTable> kv in dtAxis)
                    {
                        for (int i = 0; i < kv.Value.Rows.Count; i++)
                        {
                            row = sheet.GetRow(kv.Key[0] + i);
                            if (row == null)
                            {
                                row = sheet.CreateRow(kv.Key[0] + i);
                            }

                            for (int j = 0; j < kv.Value.Columns.Count; j++)
                            {
                                cell = row.GetCell(kv.Key[1] + j);
                                if (cell == null)
                                {
                                    cell = row.CreateCell(kv.Key[1] + j);
                                }
                                if (kv.Value.Rows[i][j] != null)
                                {
                                    cell.SetCellValue(Convert.ToString(kv.Value.Rows[i][j]).Contains("0:00:00") ? Convert.ToDateTime(Convert.ToString(kv.Value.Rows[i][j])).ToShortDateString() : Convert.ToString(kv.Value.Rows[i][j]));
                                }
                            }
                        }
                    }
                }
                sheet.ForceFormulaRecalculation = true;
                ISheet sheet2 = null;
                sheet2 = hssfworkbook.GetSheet("绘图数据");//创建一个名称为Sheet0的表
                sheet2.ForceFormulaRecalculation = true;
                sheet.ForceFormulaRecalculation = true;
                using (fs = File.OpenWrite(filePath))
                {
                    hssfworkbook.Write(fs);//向打开的这个xls文件中写入数据
                }
                return result;
            }
            catch (Exception)
            {
                if (fs != null)
                {
                    fs.Close();
                }
                return false;
            }
        }

        public static int LoadImage(string path, HSSFWorkbook wb)
        {
            FileStream file = new FileStream(path, FileMode.Open, FileAccess.Read);
            byte[] buffer = new byte[file.Length];
            file.Read(buffer, 0, (int)file.Length);
            return wb.AddPicture(buffer, PictureType.JPEG);

        }
        /// <summary>
        /// 拷贝现有格式，导入数据，包含图片（条形码）数据
        /// </summary>
        /// <returns></returns>
        public static bool BarDataToExcel(string filePath, Dictionary<int[], string> barAxis, Dictionary<int[], string> xyAxis, Dictionary<int[], DataTable> dtAxis)
        {
            bool result = false;
            FileStream fs = null;
            IRow row = null;
            ISheet sheet = null;
            ICell cell = null;

            FileStream file = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            hssfworkbook = new HSSFWorkbook(file);

            DocumentSummaryInformation dsi = PropertySetFactory.CreateDocumentSummaryInformation();
            hssfworkbook.DocumentSummaryInformation = dsi;

            SummaryInformation si = PropertySetFactory.CreateSummaryInformation();
            hssfworkbook.SummaryInformation = si;
            string id = DateTime.Now.ToString("yyyyMMddHHmmss");
            try
            {
                sheet = hssfworkbook.GetSheet("Sheet1");//创建一个名称为Sheet0的表
                if (barAxis != null)
                {
                    foreach (KeyValuePair<int[], string> kv in barAxis)
                    {
                        row = sheet.GetRow(kv.Key[0]);
                        string dicPathNew = System.AppDomain.CurrentDomain.BaseDirectory + "\\Resource\\Document\\hr\\image\\" + id;
                        if (!Directory.Exists(dicPathNew))
                        {
                            Directory.CreateDirectory(dicPathNew);
                        }
                        #region 生成条形码
                        BarCodeHelper _Code = new BarCodeHelper();
                        _Code.ValueFont = new Font("宋体", 10);
                        string str = kv.Value;
                        string filePathNew = AppDomain.CurrentDomain.BaseDirectory + "\\Resource\\Document\\hr\\image\\" + id + "\\" + str.Replace("*", "").Replace("/", "") + ".gif";
                        if (!File.Exists(filePathNew))
                        {
                            Bitmap imgTemp = _Code.GetCodeImage(str.Replace("*", "").Replace("/", ""), BarCodeHelper.Encode.Code128A);
                            imgTemp.Save(filePathNew, System.Drawing.Imaging.ImageFormat.Gif);
                            imgTemp.Dispose();
                        }

                        #endregion

                        #region 插入图片
                        HSSFPatriarch patriarch = (HSSFPatriarch)sheet.CreateDrawingPatriarch();
                        HSSFClientAnchor anchor;
                        anchor = new HSSFClientAnchor(0, 0, 0, 255, kv.Key[1], kv.Key[0], kv.Key[1] + kv.Key[2], kv.Key[0]);
                        anchor.AnchorType = 2;
                        HSSFPicture picture = (HSSFPicture)patriarch.CreatePicture(anchor, LoadImage(filePathNew, hssfworkbook));

                        #endregion
                    }
                }
                if (xyAxis != null)
                {
                    foreach (KeyValuePair<int[], string> kv in xyAxis)
                    {
                        row = sheet.GetRow(kv.Key[0]);
                        if (row == null)
                        {
                            row = sheet.CreateRow(kv.Key[0]);
                        }
                        cell = row.GetCell(kv.Key[1]);
                        if (cell == null)
                        {
                            cell = row.CreateCell(kv.Key[1]);
                        }
                        if (kv.Value != null)
                        {
                            cell.SetCellValue(kv.Value.ToString().Contains("0:00:00") ? Convert.ToDateTime(kv.Value).ToShortDateString() : kv.Value);
                        }
                    }
                }
                if (dtAxis != null)
                {
                    foreach (KeyValuePair<int[], DataTable> kv in dtAxis)
                    {
                        for (int i = 0; i < kv.Value.Rows.Count; i++)
                        {
                            row = sheet.GetRow(kv.Key[0] + i);
                            if (row == null)
                            {
                                row = sheet.CreateRow(kv.Key[0] + i);
                            }

                            for (int j = 0; j < kv.Value.Columns.Count; j++)
                            {
                                cell = row.GetCell(kv.Key[1] + j);
                                if (cell == null)
                                {
                                    cell = row.CreateCell(kv.Key[1] + j);
                                }
                                if (kv.Value.Rows[i][j] != null)
                                {
                                    cell.SetCellValue(Convert.ToString(kv.Value.Rows[i][j]).Contains("0:00:00") ? Convert.ToDateTime(Convert.ToString(kv.Value.Rows[i][j])).ToShortDateString() : Convert.ToString(kv.Value.Rows[i][j]));
                                }
                            }
                        }
                    }
                }
                using (fs = File.OpenWrite(filePath))
                {
                    hssfworkbook.Write(fs);//向打开的这个xls文件中写入数据
                }
                return result;
            }
            catch (Exception)
            {
                if (fs != null)
                {
                    fs.Close();
                }
                return false;
            }
        }


    }
}
