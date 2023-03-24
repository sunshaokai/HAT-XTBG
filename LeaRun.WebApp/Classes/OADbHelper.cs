using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace LeaRun.WebApp.Classes
{
    public class OADbHelper
    {
        static string constr = "server=10.2.50.27;database=MYOA;uid=sa;pwd=H@tDat3;";
        static SqlConnection conn = new SqlConnection(constr);
        public static DataTable GetDataTable(string sql)
        {
            try
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                conn.Open();
                adp.Fill(dt);
                return dt;
                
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

        public static object GetScalar(string sql)
        {
            try
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                return cmd.ExecuteScalar();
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