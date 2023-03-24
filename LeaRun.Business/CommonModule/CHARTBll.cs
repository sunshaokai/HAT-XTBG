//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2017
// Software Developers @ kyle.sun 2017
//=====================================================================================

using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// CHART[CHART]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.11.21 12:31</date>
    /// </author>
    /// </summary>
    public class CHARTBll : RepositoryFactory<CHART>
    {

        /// <summary>
        /// 获取数据库表结构
        /// <param name="tableName">表</param>
        /// </summary>
        /// <returns></returns>
        public DataTable GetList(string tableName = "")
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"DECLARE @TableInfo TABLE
                            (
                              name VARCHAR(50) ,
                              sumrows VARCHAR(11) ,
                              reserved VARCHAR(50) ,
                              data VARCHAR(50) ,
                              index_size VARCHAR(50) ,
                              unused VARCHAR(50) ,
                              pk VARCHAR(50)
                            )
                        DECLARE @TableName TABLE ( name VARCHAR(50) )
                        DECLARE @name VARCHAR(50)
                        DECLARE @pk VARCHAR(50)
                        INSERT  INTO @TableName
                                ( name
                                )
                                SELECT  o.name
                                FROM    sysobjects o ,
                                        sysindexes i
                                WHERE   o.id = i.id
                                        AND o.Xtype = 'U'
                                        --AND i.indid < 2
										and i.name like '%Base%'
                                ORDER BY i.rows DESC ,
                                        o.name
                        WHILE EXISTS ( SELECT   1
                                       FROM     @TableName ) 
                            BEGIN
                                SELECT TOP 1
                                        @name = name
                                FROM    @TableName 
                                DELETE  @TableName
                                WHERE   name = @name
                                DECLARE @objectid INT
                                SET @objectid = OBJECT_ID(@name)
                                SELECT  @pk = COL_NAME(@objectid, colid)
                                FROM    sysobjects AS o
                                        INNER JOIN sysindexes AS i ON i.name = o.name
                                        INNER JOIN sysindexkeys AS k ON k.indid = i.indid
                                WHERE   o.xtype = 'PK'
                                        AND parent_obj = @objectid
                                        AND k.id = @objectid
                                INSERT  INTO @TableInfo
                                        ( name ,
                                          sumrows ,
                                          reserved ,
                                          data ,
                                          index_size ,
                                          unused                         
                                        )
                                        EXEC sys.sp_spaceused @name
                                UPDATE  @TableInfo
                                SET     pk = @pk
                                WHERE   name = @name
                            END   
                                   
                        SELECT  F.name ,
                                F.reserved ,
                                F.data ,
                                F.index_size ,
                                RTRIM(F.sumrows) AS sumrows ,
                                F.unused ,
                                ISNULL(p.tdescription,f.name) AS tdescription,
                                F.pk
                        FROM    @TableInfo F
                                LEFT JOIN ( SELECT  name = CASE WHEN A.COLORDER = 1 THEN D.NAME
                                                                ELSE ''
                                                           END ,
                                                    tdescription = CASE WHEN A.COLORDER = 1
                                                                        THEN ISNULL(F.VALUE, '')
                                                                        ELSE ''
                                                                   END
                                            FROM    SYSCOLUMNS A
                                                    LEFT JOIN SYSTYPES B ON A.XUSERTYPE = B.XUSERTYPE
                                                    INNER JOIN SYSOBJECTS D ON A.ID = D.ID
                                                                               AND D.XTYPE = 'U'
                                                                               AND D.NAME <> 'DTPROPERTIES'
                                                    LEFT JOIN sys.extended_properties F ON D.ID = F.major_id
                                            WHERE   a.COLORDER = 1
                                                    AND F.minor_id = 0
                                          ) P ON F.name = p.name WHERE   1 = 1");
            List<DbParameter> parameter = new List<DbParameter>();
            if (!string.IsNullOrEmpty(tableName))
            {
                strSql.Append(" AND CAST(F.name AS VARCHAR(100)) like @tableCode  or CAST(p.tdescription  AS VARCHAR(100)) like @remark");
                parameter.Add(DbFactory.CreateDbParameter("@tableCode", '%' + tableName + '%'));
                parameter.Add(DbFactory.CreateDbParameter("@remark", '%' + tableName + '%'));
            }
            strSql.Append(" order by F.name ");

            DataTable dt = DataFactory.Database().FindTableBySql(strSql.ToString(), parameter.ToArray());
            return dt;
        }


        public DataTable Getlibrarys(String KeyValue)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@" SELECT Name FROM Master..SysDatabases ORDER BY Name");
            List<DbParameter> parameter = new List<DbParameter>();

            DataTable dt = new DatabaseMore(KeyValue).FindTableBySql(strSql.ToString(), parameter.ToArray());
            return dt;
        }


        public DataTable getchildlibrarys(string server, string tableName = "")
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"DECLARE @TableInfo TABLE
                            (
                              name VARCHAR(50) ,
                              sumrows VARCHAR(11) ,
                              reserved VARCHAR(50) ,
                              data VARCHAR(50) ,
                              index_size VARCHAR(50) ,
                              unused VARCHAR(50) ,
                              pk VARCHAR(50)
                            )
                        DECLARE @TableName TABLE ( name VARCHAR(50) )
                        DECLARE @name VARCHAR(50)
                        DECLARE @pk VARCHAR(50)
                        INSERT  INTO @TableName
                                ( name
                                )
                                SELECT  o.name
                                FROM    sysobjects o ,
                                        sysindexes i
                                WHERE   o.id = i.id
                                        AND o.Xtype = 'U'
                                        AND i.indid < 2
                                ORDER BY i.rows DESC ,
                                        o.name
                        WHILE EXISTS ( SELECT   1
                                       FROM     @TableName ) 
                            BEGIN
                                SELECT TOP 1
                                        @name = name
                                FROM    @TableName 
                                DELETE  @TableName
                                WHERE   name = @name
                                DECLARE @objectid INT
                                SET @objectid = OBJECT_ID(@name)
                                SELECT  @pk = COL_NAME(@objectid, colid)
                                FROM    sysobjects AS o
                                        INNER JOIN sysindexes AS i ON i.name = o.name
                                        INNER JOIN sysindexkeys AS k ON k.indid = i.indid
                                WHERE   o.xtype = 'PK'
                                        AND parent_obj = @objectid
                                        AND k.id = @objectid
                                INSERT  INTO @TableInfo
                                        ( name ,
                                          sumrows ,
                                          reserved ,
                                          data ,
                                          index_size ,
                                          unused                         
                                        )
                                        EXEC sys.sp_spaceused @name
                                UPDATE  @TableInfo
                                SET     pk = @pk
                                WHERE   name = @name
                            END   
                                   
                        SELECT  F.name ,
                                F.reserved ,
                                F.data ,
                                F.index_size ,
                                RTRIM(F.sumrows) AS sumrows ,
                                F.unused ,
                                ISNULL(p.tdescription,f.name) AS tdescription,
                                F.pk
                        FROM    @TableInfo F
                                LEFT JOIN ( SELECT  name = CASE WHEN A.COLORDER = 1 THEN D.NAME
                                                                ELSE ''
                                                           END ,
                                                    tdescription = CASE WHEN A.COLORDER = 1
                                                                        THEN ISNULL(F.VALUE, '')
                                                                        ELSE ''
                                                                   END
                                            FROM    SYSCOLUMNS A
                                                    LEFT JOIN SYSTYPES B ON A.XUSERTYPE = B.XUSERTYPE
                                                    INNER JOIN SYSOBJECTS D ON A.ID = D.ID
                                                                               AND D.XTYPE = 'U'
                                                                               AND D.NAME <> 'DTPROPERTIES'
                                                    LEFT JOIN sys.extended_properties F ON D.ID = F.major_id
                                            WHERE   a.COLORDER = 1
                                                    AND F.minor_id = 0
                                          ) P ON F.name = p.name WHERE   1 = 1");
            List<DbParameter> parameter = new List<DbParameter>();
            if (!string.IsNullOrEmpty(tableName))
            {
                strSql.Append(" AND CAST(F.name AS VARCHAR(100)) like @tableCode  or CAST(p.tdescription  AS VARCHAR(100)) like @remark");
                parameter.Add(DbFactory.CreateDbParameter("@tableCode", '%' + tableName + '%'));
                parameter.Add(DbFactory.CreateDbParameter("@remark", '%' + tableName + '%'));
            }
            strSql.Append(" order by F.name ");
            IDatabase db = DataFactory.DatabaseMore(server);
            DataTable dt = db.FindTableBySql(strSql.ToString(), parameter.ToArray());
            return dt;
        }


        public DataTable getMainField(string KeyValue)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"SELECT * FROM INFORMATION_SCHEMA.columns WHERE TABLE_NAME='" + KeyValue + "' ");
            List<DbParameter> parameter = new List<DbParameter>();

            DataTable dt = DataFactory.Database().FindTableBySql(strSql.ToString(), parameter.ToArray());
            return dt;
        }

        public List<CHARTSon> FindChartSon(String id)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select * from CHARTSon where 1=1 and mainid='" + id + "'");
            List<CHARTSon> sons = DataFactory.Database().FindListBySql<CHARTSon>(sb.ToString());
            return sons;
        }

        public DataTable findfieldstate(string Server, string LibraryTable, string Fild)
        {
            StringBuilder sb = new StringBuilder();
            if (string.IsNullOrEmpty(Server))
            {
                sb.Append(@"select a.name 表名,b.name 字段名,c.name 字段类型,c.length 字段长度 from sysobjects a,syscolumns b,systypes c where a.id=b.id and a.name='" + LibraryTable + "' and a.xtype='U' and b.xtype=c.xtype and b.name='" + Fild + "'");
                DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
                return dt;
            }

            sb.Append(@"select c.name 字段类型 from sysobjects a,syscolumns b,systypes c where a.id=b.id and a.name='" + LibraryTable + "' and a.xtype='U' and b.xtype=c.xtype and b.name='" + Fild + "'");
            DataTable lli = new DatabaseMore(Server).FindTableBySql(sb.ToString());
            return lli;

        }
        public DataTable GetColumnList(String Library, string TableName)
        {
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append(@"SELECT
                             [number]=a.colorder,
                             [column] =a.name,
							 [datatype]=b.name,
							 [length]=COLUMNPROPERTY(a.id,a.name,'PRECISION'),
							 [identity]=case when COLUMNPROPERTY( a.id,a.name,'IsIdentity')=1 then '√'else '' end,
                             [key]=case when exists(SELECT 1 FROM sysobjects where xtype='PK' and parent_obj=a.id and name in (
                             SELECT name FROM sysindexes WHERE indid in(
                             SELECT indid FROM sysindexkeys WHERE id = a.id AND colid=a.colid
                             ))) then '√' else '' end,
                             [isnullable]=case when a.isnullable=1 then '√'else '' end,
                             [default]=isnull(e.text,''),
                             [remark]=isnull(g.[value],a.name)
                             FROM syscolumns a
                             left join systypes b on a.xusertype=b.xusertype
                             inner join sysobjects d on a.id=d.id  and d.xtype='U' and  d.name<>'dtproperties'
                             left join syscomments e on a.cdefault=e.id
                             left join sys.extended_properties g on a.id=g.major_id and a.colid=g.minor_id 
                             left join sys.extended_properties f on d.id=f.major_id and f.minor_id=0");
                strSql.Append("where d.name='" + TableName + "' order by a.id,a.colorder");
                IDatabase ib = DataFactory.DatabaseMore(Library);

                return ib.FindTableBySql(strSql.ToString());
            }

        }

        public int GetRowsFindData(string Mvals, string Lib, String KeyValue)
        {
            StringBuilder strsql = new StringBuilder();
            strsql.Append(@"select count(*) from chart where mainlibrarytable='" + Mvals + "' and childlibrarytable='" + KeyValue + "' and childlibrary='" + Lib + "'");
            int row = DataFactory.Database().FindCountBySql(strsql.ToString());
            return row;
        }


        /// <summary>
        /// 获取字段数据列表
        /// </summary>
        /// <param name="table"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        public DataTable FindValueTable(String table, String field)
        {
            StringBuilder sb = new StringBuilder();
            if (table.ToLower() == "base_user")
            {
                sb.Append(@"select " + field + " from " + table + " where State<>'已离职'");
                return DataFactory.Database().FindTableBySql(sb.ToString());
            }
            sb.Append(@"select " + field + " from " + table + "");
            return DataFactory.Database().FindTableBySql(sb.ToString());
        }

        public int FindExistField(String server, String childtable)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select count(*) from " + childtable + "");
            return DataFactory.DatabaseMore(server).FindCountBySql(sb.ToString());
        }

        /// <summary>
        /// 获取主表长度
        /// </summary>
        /// <param name="table"></param>
        /// <returns></returns>
        public int FindRowsField(String table)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select count(*) from " + table + "");
            return DataFactory.Database().FindCountBySql(sb.ToString());
        }
        public void InsertAllTable(String server, String childreTable, Dictionary<String, List<String>> asconnect, int count)
        {
            if (count == 0)
            {
                return;
            }
            CHARTBll chartbll = new CHARTBll();
            List<string> test = new List<string>(asconnect.Keys);
            List<List<String>> testval = new List<List<String>>(asconnect.Values);
            for (int i = 0; i < count; i++)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(@"insert into " + childreTable + "(");
                for (int k = 0; k < asconnect.Count; k++)
                {
                    DataTable dt = chartbll.findfieldstate(server, childreTable, test[k]);
                    var name = "";
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        name = dt.Rows[0][0].ToString();
                    }
                    if (name == "date" || name == "datetime")
                    {
                        for (int d = 0; d < testval[k].Count; d++)
                        {
                            if (asconnect[test[k]][d] == "null" || asconnect[test[k]][d] == "")
                            {
                                asconnect[test[k]][d] = DateTime.Now.ToString();
                            }
                        }
                    }
                    if (name == "int" || name == "decimal")
                    {
                        for (int d = 0; d < testval[k].Count; d++)
                        {
                            if (asconnect[test[k]][d] == "null")
                            {
                                asconnect[test[k]][d] = "0";
                            }
                        }
                    }
                }
                foreach (var v in asconnect)
                {
                    sb.Append(@"" + v.Key + ",");
                }
                String s = sb.ToString().Substring(0, sb.Length - 1);
                StringBuilder str = new StringBuilder();
                str.Append(s + ") values (");
                foreach (var v in asconnect)
                {
                    if (v.Value[i] == "guid_唯一标识")
                    {
                        str.Append(@"newid(),");
                        continue;
                    }
                    if (v.Value[i].Contains("year") && v.Value[i].Contains("_唯一标识"))
                    {
                        str.Append(@"'" + DateTime.Now.ToString("yyyyMMddHHmmssffff") + "',");
                        continue;
                    }
                    if (v.Value[i] == "int_唯一标识")
                    {
                        StringBuilder bs = new StringBuilder();
                        bs.Append(@"select max(" + v.Key + ")+1 from " + childreTable + "");
                        object maxId = DataFactory.DatabaseMore(server).FindMaxBySql(bs.ToString());
                        str.Append(@"" + (maxId.ToString() == "" || maxId == null ? 0 : maxId) + ",");
                        continue;
                    }
                    str.Append(@"'" + v.Value[i] + "',");
                }
                String s1 = str.ToString().Substring(0, str.Length - 1);
                StringBuilder str1 = new StringBuilder();
                str1.Append(s1 + ")");
                DataFactory.DatabaseMore(server).ExecuteBySql(str1);
            }
        }

        /// <summary>
        /// 获取子表已有主外键数据信息
        /// </summary>
        /// <param name="server">服务器名</param>
        /// <param name="tablename">表名</param>
        /// <param name="externalKey">外键字段</param>
        /// <returns></returns>
        public DataTable FindDataShow(string server, string tablename, String externalKey)
        {
            if (string.IsNullOrEmpty(externalKey))
            {
                return null;
            }
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select " + externalKey + " from " + tablename + "");
            DataTable dt = DataFactory.DatabaseMore(server).FindTableBySql(sb.ToString());
            return dt;
        }

        /// <summary>
        /// 依据字段查询值
        /// </summary>
        /// <param name="tablename">表名</param>
        /// <param name="mainKey">主键字段</param>
        /// <param name="fieldValue">字段值</param>
        /// <returns></returns>
        public DataTable FindAllFieldValue(String tablename, String mainKey, String fieldValue)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("select * from " + tablename + " where " + mainKey + "='" + fieldValue + "'");
            return DataFactory.Database().FindTableBySql(sb.ToString());
        }

        /// <summary>
        /// 获取子表所有字段
        /// </summary>
        /// <param name="server">服务器</param>
        /// <param name="tableName">表名</param>
        /// <returns></returns>
        public DataTable FindChildTableAllField(String server, String tableName)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(@"SELECT column_name FROM INFORMATION_SCHEMA.columns WHERE TABLE_NAME='" + tableName + "'");
            DataTable dt = DataFactory.DatabaseMore(server).FindTableBySql(sb.ToString());
            return dt;
        }
        /// <summary>
        /// 获取主外键字段值
        /// </summary>
        /// <param name="factory">库</param>
        /// <param name="tablename">表</param>
        /// <param name="field">字段</param>
        /// <returns></returns>
        public DataTable GetMasterField(string factory, string tablename, string field)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select " + field + " from " + tablename + "");
            DataTable df = DataFactory.DatabaseMore(factory).FindTableBySql(sb.ToString());
            return df;
        }
        /// <summary>
        /// 获取所有字段值
        /// </summary>
        /// <param name="factory">库</param>
        /// <param name="tablename">表</param>
        /// <param name="dy">对应</param>
        /// <param name="value">值</param>
        /// <returns></returns>
        public DataTable GetAllFieldValue(string factory, string tablename, string mainlibraryfield, List<string> dy, string value)
        {
            if (dy.Count == 0)
            {
                return null;
            }
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select ");
            for (var i = 0; i < dy.Count; i++)
            {
                sb.Append(@"" + dy[i] + ",");
            }
            string s1 = sb.ToString().Substring(0, sb.Length - 1);
            sb.Clear();
            sb.Append(s1);
            sb.Append(@" from " + tablename + " where " + mainlibraryfield + "='" + value + "'");
            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
            return dt;
        }
        /// <summary>
        /// 进行更新
        /// </summary>
        /// <param name="factory">库</param>
        /// <param name="tablename">表</param>
        /// <param name="childfield">字段</param>
        /// <param name="value">值</param>
        /// <param name="fieldValue">字段值</param>
        public void SetChildValue(string factory, string tablename, string childfield, string value, Dictionary<String, String> fieldValue)
        {
            if (fieldValue.Count == 0)
            {
                return;
            }
            StringBuilder sb = new StringBuilder();
            sb.Append(@"update " + tablename + " set ");
            foreach (var fv in fieldValue)
            {
                sb.Append(@"" + fv.Key + "='" + fv.Value + "',");
            }
            string s1 = sb.ToString().Substring(0, sb.Length - 1);
            sb.Clear();
            sb.Append(s1);
            sb.Append(" where " + childfield + "='" + value + "'");
            DataFactory.DatabaseMore(factory).ExecuteBySql(sb);

        }
        public DataTable GetAllValueNotIn(string mainlibrary, string mainlibrarytable, string mainlibraryfield, List<string> dy, List<string> list)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select ");
            for (var i = 0; i < dy.Count; i++)
            {
                sb.Append(@"" + dy[i] + ",");
            }
            sb.Append(@"" + mainlibraryfield + " ");
            sb.Append("from " + mainlibrarytable + " where " + mainlibraryfield + " not in (");
            for (var i = 0; i < list.Count; i++)
            {
                sb.Append(@"'" + list[i] + "',");
            }
            string s2 = sb.ToString().Substring(0, sb.Length - 1);
            sb.Clear();
            sb.Append(s2);
            sb.Append(@")");
            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
            return dt;
        }
        public int GetRowsFindData(string mainlibrary, string mainlibrarytable, string mainlibraryfield, List<string> list)
        {
            StringBuilder strsql = new StringBuilder();
            strsql.Append(@"select count(*) from " + mainlibrarytable + " where  " + mainlibraryfield + " not in (");
            for (var i = 0; i < list.Count; i++)
            {
                strsql.Append(@"'" + list[i] + "',");
            }
            string s2 = strsql.ToString().Substring(0, strsql.Length - 1);
            strsql.Clear();
            strsql.Append(s2);
            strsql.Append(@")");
            int row = DataFactory.Database().FindCountBySql(strsql.ToString());
            return row;
        }

    }
}