using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Web;

namespace LeaRun.WebApp.Classes
{
    public class ExcelHelper
    {
        OleDbConnection conn = null;
        public ExcelHelper(string path)
        {
            conn = new OleDbConnection("provider=microsoft.jet.oledb.4.0;data source=" + path + "extended properties=excel 8.0");
        }

        public int? ExecuteNonQuery(string text, params OleDbParameter[] parameters)
        {
            if (!string.IsNullOrEmpty(text))
            {
                return null;
            }
            try
            {
                OleDbCommand cmd = new OleDbCommand();
                cmd.Connection = conn;
                cmd.CommandText = text;
                cmd.CommandType = System.Data.CommandType.Text;
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                conn.Close();
            }
        }
    }
}