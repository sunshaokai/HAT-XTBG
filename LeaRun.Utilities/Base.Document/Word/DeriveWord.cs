using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace LeaRun.Utilities
{
    /// <summary>
    /// 导出Word文件
    /// </summary>
    public class DeriveWord
    {
        /// <summary>
        /// 把DataTable导出为Word文件
        /// </summary>
        /// <param name="page">Page</param>
        /// <param name="fileName">Word文件名(不包括后缀*.doc)</param>
        /// <param name="dtbl">将要被导出的DataTable对象</param>
        /// <returns></returns>
        public static bool DataTableToWord(System.Web.HttpResponse response, string fileName, DataTable dtbl)
        {
            response.Clear();
            response.Buffer = true;
            response.Charset = "UTF-8";
            response.AppendHeader("Content-Disposition", "attachment;filename=" + fileName + ".doc");
            response.ContentEncoding = System.Text.Encoding.GetEncoding("UTF-8");
            response.ContentType = "application/ms-word";
            //page.EnableViewState = false;
            response.Write(DataTableToHtmlTable(dtbl));
            response.End();
            return true;
        }

        /// <summary>
        /// 把DataTable转换成Html的Table
        /// </summary>
        /// <param name="dataTable">DataTable对象</param>
        /// <returns></returns>
        public static string DataTableToHtmlTable(DataTable dataTable)
        {
            StringBuilder sBuilder = new StringBuilder();

            sBuilder.Append("<table cellspacing=\"0\" rules=\"all\" border=\"1\" style=\"border-collapse:collapse;\">");
            foreach (DataRow dr in dataTable.Rows)
            {
                sBuilder.Append("<tr>");
                foreach (DataColumn dc in dataTable.Columns)
                {
                    if (dc.ColumnName.Equals(""))
                    {
                        sBuilder.Append(string.Format("<td>{0}</td>", dr[dc].ToString()));
                    }
                    else
                    {
                        sBuilder.Append(string.Format("<td>{0}</td>", dr[dc].ToString()));// style='vnd.ms-excel.numberformat:@'
                    }
                }
                sBuilder.Append("</tr>");
            }
            sBuilder.Append("</table");
            return sBuilder.ToString();
        }

        public static string HandleWord<T>(string sourPath, string destPath, List<T> e)
        {
            object oMissing = System.Reflection.Missing.Value;
            Microsoft.Office.Interop.Word._Application oWord = new Microsoft.Office.Interop.Word.Application();
            oWord.Visible = false;
            object oTemplate = sourPath;
            Microsoft.Office.Interop.Word._Document oDoc = oWord.Documents.Add(ref oTemplate, ref oMissing, ref oMissing, ref oMissing);
            List<string> bookmark = new List<string>();
            foreach (Microsoft.Office.Interop.Word.Bookmark B in oDoc.Bookmarks)
            {
                string s = B.Name;
                bookmark.Add(s);
            }
            Hashtable ht = new Hashtable();
            foreach (var i in e)
            {
                Type t = i.GetType();
                PropertyInfo[] k = t.GetProperties();
                foreach (PropertyInfo pi in k)
                {
                    if (ht.Contains(pi.Name))
                    {
                        Object o = ht[pi.Name];
                        ht.Remove(pi.Name);
                        ht.Add(pi.Name, o.ToString() + pi.GetValue(i, null));
                    }
                    ht.Add(pi.Name, pi.GetValue(i, null));
                }
            }
            foreach (var i in bookmark)
            {
                if (ht.Contains(i.ToString()))
                {
                    object o = i;
                    if (ht[i.ToString()] != null)
                    {
                        oDoc.Bookmarks.get_Item(ref o).Range.Text = ht[i.ToString()].ToString();
                    }
                }
            }

            //string basePath = AppDomain.CurrentDomain.BaseDirectory;
            //object filename = basePath + @"Upload\module\工作汇报1.docx";
            object filename = destPath;

            oDoc.SaveAs(ref filename, ref oMissing, ref oMissing, ref oMissing,
            ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing,
            ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing,
            ref oMissing, ref oMissing);
            oDoc.Close(ref oMissing, ref oMissing, ref oMissing);
            //关闭word  
            oWord.Quit(ref oMissing, ref oMissing, ref oMissing);

            return filename.ToString();
        }
    }
}
