using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace LeaRun.Utilities.DataAccess
{
    /// <summary>
    /// 操作OA库
    /// </summary>
    public class DbHelper
    {
        private const string CONSTR = "server=10.2.50.27;database=MYOA;uid=sa;pwd=H@tDat3;";
        private static SqlConnection conn = conn = new SqlConnection(CONSTR);
        
        public string ExecuteScalar(string sql)
        {
            try
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                return cmd.ExecuteScalar() as string;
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

        public DataTable ExecuteQueryTable(string sql)
        {
            try
            {
                DataTable dt = new DataTable();
                SqlDataAdapter adp = new SqlDataAdapter(sql, conn);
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

        public int ExecuteNonQuery(string sql)
        {
            try
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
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
