using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Web;

namespace LeaRun.WebApp.Classes
{
    public class ExcelOperator
    {
        public void CreateExcel(DataTable source, string path)
        {
            ExcelHelper helper = new ExcelHelper(path);
            string create = "create table "+source.TableName+"(";
            for (int j = 0; j < source.Columns.Count; j++)
            {
                create += source.Columns[j].ColumnName+" text null";
                if (j < source.Columns.Count - 1)
                {
                    create += ",";
                }
            }
            create += ")";
            helper.ExecuteNonQuery(create);
            StringBuilder sb = null;
            for (int i = 0; i < source.Rows.Count; i++)
            {
                sb = new StringBuilder();
                sb.Append("insert into "+source.TableName+"(");
                for (int j = 0; j < source.Columns.Count; j++)
                {
                    sb.Append(source.Columns[j].ColumnName);
                    if (j < source.Columns.Count - 1)
                    {
                        sb.Append(",");
                    }
                }
                sb.Append(") values (");
                for (int j = 0; j < source.Columns.Count; j++)
                {
                    sb.Append(source.Rows[i][j] != DBNull.Value?source.Rows[i][j].ToString():"");
                    if (j < source.Columns.Count - 1)
                    {
                        sb.Append(",");
                    }
                }
                sb.Append(")");
                helper.ExecuteNonQuery(sb.ToString());
            }
        }
    }
}