using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;

namespace LeaRun.Utilities.Base.Document.Excel
{
    public class ExcelHelper
    {
        OleDbConnection myConn = null;

        public ExcelHelper(string ppFileFullName)
        {
            myConn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + ppFileFullName + ";Extended Properties=Excel 8.0;");
        }

        public int ExecuteNonQuery(string ppSQL, params OleDbParameter[] ppParameters)
        {
            try
            {
                OleDbCommand cmd = new OleDbCommand(ppSQL, myConn);
                myConn.Open();
                return cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                myConn.Close();
            }
        }
    }
}
