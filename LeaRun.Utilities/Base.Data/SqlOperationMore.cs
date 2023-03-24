using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.SqlClient;
using System.Text;
using System.Text.RegularExpressions;

/// <summary>
/// SqlOperation 的摘要说明
/// </summary>
public class SqlOperationMore
{
    public static string connstr = "";
    public SqlOperationMore()
    {
        //
        // TODO: 在此处添加构造函数逻辑
        //
    }
    public SqlOperationMore(string connStr)
    {
        connstr = connStr;
    }
    #region 数据库连接
    /// <summary>
    /// 执行T-SQL语句,返回影响的行数i
    /// </summary>
    public static SqlConnection GetConnection()
    {
        return new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings[connstr].ConnectionString);
    }
    #endregion

    #region 返回影响的行数i
    /// <summary>
    /// 执行T-SQL语句,返回影响的行数i,参数化
    /// </summary>
    public int NumSQL(string cmdText, params SqlParameter[] cmdParameters)
    {
        SqlCommand cmd = new SqlCommand();

        using (SqlConnection cn = SqlOperationMore.GetConnection())
        {
            //通过PrePareCommand方法将参数逐个加入到SqlCommand的参数集合中
            PrepareCommand(cmd, cn, null, CommandType.Text, cmdText, cmdParameters);
            int i = cmd.ExecuteNonQuery();

            //清空SqlCommand中的参数列表
            cmd.Parameters.Clear();
            return i;
        }
    }

    /// <summary>
    /// 执行T-SQL语句,返回影响的行数i
    /// </summary>
    public int NumSQL(string cmdText)
    {
        SqlCommand cmd = new SqlCommand();

        using (SqlConnection cn = SqlOperationMore.GetConnection())
        {
            PrepareCommand(cmd, cn, null, CommandType.Text, cmdText, null);
            int i = cmd.ExecuteNonQuery();

            //清空SqlCommand中的参数列表
            cmd.Parameters.Clear();
            return i;
        }
    }

    /// <summary>
    /// 执行事务T-SQL语句,返回影响的行数i
    /// </summary>
    public int NumSQL(string[] cmdText)
    {
        SqlConnection cn = SqlOperationMore.GetConnection();
        cn.Open();
        SqlTransaction myTrans = cn.BeginTransaction();
        SqlCommand cmd = new SqlCommand();
        cmd.Transaction = myTrans;
        cmd.Connection = cn;
        try
        {
            for (int i = 0; i < cmdText.Length; i++)
            {
                cmd.CommandText = cmdText[i];
                cmd.ExecuteNonQuery();
            }
            myTrans.Commit();
            return 1;
        }
        catch (Exception )
        {
            myTrans.Rollback();
            return 0;
        }
        finally
        {
            cn.Close();
        }
    }

    /// <summary>
    /// 执行存储过程,返回影响的行数i
    /// </summary>
    public int S_NumSQL(string cmdText, params SqlParameter[] cmdParameters)
    {
        SqlCommand cmd = new SqlCommand();

        using (SqlConnection cn = SqlOperationMore.GetConnection())
        {
            //通过PrePareCommand方法将参数逐个加入到SqlCommand的参数集合中
            PrepareCommand(cmd, cn, null, CommandType.StoredProcedure, cmdText, cmdParameters);
            int i = cmd.ExecuteNonQuery();

            //清空SqlCommand中的参数列表
            cmd.Parameters.Clear();
            return i;
        }
    }
    #endregion

    #region 返回SQL执行的第一行第一列
    /// <summary>
    /// 返回SQL执行的第一行第一列，参数化
    /// </summary>
    public object ObjSQL(string cmdText, params SqlParameter[] cmdParameters)
    {
        SqlCommand cmd = new SqlCommand();

        using (SqlConnection cn = SqlOperationMore.GetConnection())
        {
            PrepareCommand(cmd, cn, null, CommandType.Text, cmdText, cmdParameters);
            object obj = cmd.ExecuteScalar();
            cmd.Parameters.Clear();
            return obj;
        }
    }

    /// <summary>
    /// 返回SQL执行的第一行第一列
    /// </summary>
    public object ObjSQL(string cmdText)
    {
        SqlCommand cmd = new SqlCommand();

        using (SqlConnection cn = SqlOperationMore.GetConnection())
        {
            PrepareCommand(cmd, cn, null, CommandType.Text, cmdText, null);
            object obj = cmd.ExecuteScalar();
            cmd.Parameters.Clear();
            return obj;
        }
    }

    /// <summary>
    /// 返回SQL执行的第一行第一列,存储过程
    /// </summary>
    public object S_ObjSQL(string cmdText, params SqlParameter[] cmdParameters)
    {
        SqlCommand cmd = new SqlCommand();

        using (SqlConnection cn = SqlOperationMore.GetConnection())
        {
            PrepareCommand(cmd, cn, null, CommandType.StoredProcedure, cmdText, cmdParameters);
            object obj = cmd.ExecuteScalar();
            cmd.Parameters.Clear();
            return obj;
        }
    }
    #endregion

    #region 返回DataTable
    /// <summary>
    /// 执行T-SQL语句,返回DataTable,参数化
    /// </summary>
    public DataTable DtSQL(string cmdText, params SqlParameter[] cmdParameters)
    {
        DataTable dt = new DataTable();

        using (SqlConnection cn = SqlOperationMore.GetConnection())
        {
            SqlCommand cmd = new SqlCommand();
            PrepareCommand(cmd, cn, null, CommandType.Text, cmdText, cmdParameters);
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd;
            da.Fill(dt);
            return dt;
        }
    }

    /// <summary>
    /// 执行T-SQL语句,返回DataTable
    /// </summary>
    public DataTable DtSQL(string cmdText)
    {
        DataTable dt = new DataTable();

        using (SqlConnection cn = SqlOperationMore.GetConnection())
        {
            SqlCommand cmd = new SqlCommand();
            PrepareCommand(cmd, cn, null, CommandType.Text, cmdText, null);
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd;
            da.Fill(dt);
            return dt;
        }
    }

    /// <summary>
    /// 执行存储过程,返回DataTable
    /// </summary>
    public DataTable S_DtSQL(string cmdText, params SqlParameter[] cmdParameters)
    {
        DataTable dt = new DataTable();

        using (SqlConnection cn = SqlOperationMore.GetConnection())
        {
            SqlCommand cmd = new SqlCommand();
            PrepareCommand(cmd, cn, null, CommandType.StoredProcedure, cmdText, cmdParameters);
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd;
            da.Fill(dt);
            return dt;
        }
    }
    #endregion

    #region 返回DataSet
    /// <summary>
    /// 执行T-SQL语句,返回DateSet,参数化
    /// </summary>
    public DataSet DataSet(string cmdText, params SqlParameter[] cmdParameters)
    {
        DataSet ds = new DataSet();
        SqlCommand cmd = new SqlCommand();
        using (SqlConnection cn = SqlOperationMore.GetConnection())
        {
            PrepareCommand(cmd, cn, null, CommandType.Text, cmdText, cmdParameters);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);
            return ds;
        }
    }

    /// <summary>
    /// 执行T-SQL语句,返回DateSet
    /// </summary>
    public DataSet DataSet(string cmdText)
    {
        DataSet ds = new DataSet();
        SqlCommand cmd = new SqlCommand();
        using (SqlConnection cn = SqlOperationMore.GetConnection())
        {
            PrepareCommand(cmd, cn, null, CommandType.Text, cmdText, null);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);
            return ds;
        }
    }

    /// <summary>
    /// 执行存储过程,返回DateSet
    /// </summary>
    public DataSet S_DataSet(string cmdText, params SqlParameter[] cmdParameters)
    {
        DataSet ds = new DataSet();
        SqlCommand cmd = new SqlCommand();
        using (SqlConnection cn = SqlOperationMore.GetConnection())
        {
            PrepareCommand(cmd, cn, null, CommandType.StoredProcedure, cmdText, cmdParameters);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);
            return ds;
        }
    }
    #endregion

    #region 为执行命令准备
    /// <summary>
    /// 为执行命令准备参数
    /// </summary>
    /// <param name="cmd">SqlCommand 命令</param>
    /// <param name="conn">已经存在的数据库连接</param>
    /// <param name="trans">数据库事物处理</param>
    /// <param name="cmdType">SqlCommand命令类型 (存储过程， T-SQL语句， 等等。)</param>
    /// <param name="cmdText">Command text，T-SQL语句 例如 Select * from Products</param>
    /// <param name="cmdParms">返回带参数的命令</param>
    private static void PrepareCommand(SqlCommand cmd, SqlConnection conn, SqlTransaction trans, CommandType cmdType, string cmdText, SqlParameter[] cmdParms)
    {

        //判断数据库连接状态
        if (conn.State != ConnectionState.Open)
            conn.Open();

        cmd.Connection = conn;
        cmd.CommandText = cmdText;

        //判断是否需要事物处理
        if (trans != null)
            cmd.Transaction = trans;

        cmd.CommandType = cmdType;

        if (cmdParms != null)
        {
            foreach (SqlParameter parm in cmdParms)
                cmd.Parameters.Add(parm);
        }
    }
    #endregion

    #region 过滤关键字
    /// <summary>
    /// 执行T-SQL语句,返回影响的行数i
    /// </summary>
    public string ToSql(string str)
    {
        string tempstr = str;
        string BadChar = ";|'|,|+|-|*|~|^|(|)|\"|#|$";
        string[] arrBadStr = BadChar.Split(new char[] { '|' });
        if (tempstr != null)
        {
            for (int i = 0; i < arrBadStr.Length; i++)
            {
                tempstr = tempstr.Replace(arrBadStr[i].ToString(), "");
            }
            return wipeScript(tempstr);
        }
        else
        {
            return null;
        }
    }

    public string wipeScript(string html)
    {
        if (html == null || html == "")
        {
            return html;
        }
        Regex regex1 = new Regex(@"<script[\s\S]+</script *>", RegexOptions.IgnoreCase);
        Regex regex2 = new Regex(@" href *= *[\s\S]*script *:", RegexOptions.IgnoreCase);
        Regex regex3 = new Regex(@" on[\s\S]*=", RegexOptions.IgnoreCase);
        Regex regex4 = new Regex(@"<iframe[\s\S]+</iframe *>", RegexOptions.IgnoreCase);
        Regex regex5 = new Regex(@"<frameset[\s\S]+</frameset *>", RegexOptions.IgnoreCase);
        Regex regex6 = new Regex(@"<[^>]+>", RegexOptions.IgnoreCase);
        html = regex1.Replace(html, ""); //过滤<script></script>标记
        html = regex2.Replace(html, ""); //过滤href=javascript: (<A>) 属性
        html = regex3.Replace(html, " _disibledevent="); //过滤其它控件的on...事件
        html = regex4.Replace(html, ""); //过滤iframe
        html = regex5.Replace(html, ""); //过滤frameset
        html = regex6.Replace(html, ""); //过滤frameset
        html = html.Replace("&nbsp;", "");
        return html;
    }
    #endregion
}
