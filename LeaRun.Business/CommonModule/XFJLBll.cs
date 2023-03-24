//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2017
// Software Developers @ kyle.sun 2017
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Data.Common;
using System.Data;
using LeaRun.DataAccess;
using System;

namespace LeaRun.Business
{
    /// <summary>
    /// XFJL[下发记录监控表]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.11.15 10:05</date>
    /// </author>
    /// </summary>
    public class XFJLBll : RepositoryFactory<XFJL>
    {
        /// <summary>
        /// 公共删除子表方法
        /// </summary>
        /// <param name="KeyValue">主表Id</param>
        /// <param name="SonTable">子表名</param>
        /// <returns></returns>
        public String PublicDeleteSonSql(String KeyValue, String SonTable, DbTransaction transaction)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("delete " + SonTable + " where mainid='" + KeyValue + "'");
            int row = DataFactory.Database().ExecuteBySql(sb,transaction);
            if (row > 0)
            {
                return "删除成功";
            }
            else
            {
                return "删除失败";
            }
        }


        //查询下发记录
        public DataTable GetPageListData(String keywords, JqGridParam jqgridparam)
        {
            StringBuilder strsql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strsql.Append(@"select * from xfjl where state=0");
            if (!string.IsNullOrEmpty(keywords))
            {
                strsql.Append(@" and tablename like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(strsql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable GetPageListDatals(String keywords, JqGridParam jqgridparam)
        {
            StringBuilder strsql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strsql.Append(@"select * from xfjl where 1=1");
            if (!string.IsNullOrEmpty(keywords))
            {
                strsql.Append(@" and tablename like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(strsql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public void setXFJLC(string keywords, string starttime, string endtime, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select * from OA_BGSG WHERE Lead=3 and urgency=0 and (scxzsgd<>3  or scxzsgd is null )");
            if (!string.IsNullOrEmpty(starttime) && starttime != "")
            {
                strSql.Append(@" AND applicationdate >= '" + starttime + "'");
            }
            if (!string.IsNullOrEmpty(endtime) && endtime != " 23:59:59")
            {
                strSql.Append(@" AND applicationdate <= '" + endtime + "'");
            }
            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND (applicationname like '%" + keywords + "%' )");
            }

            Repository().ExecuteBySql(strSql);
        }

        public int saveSqlXFJL(string tablename, string sqlid, string jobnumber, string operation, string operationfield, string operationfieldvalue, string state, DbTransaction isOpenTrans)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"insert into XFJL(id,tablename,sqlid,jobnumber,operation,operationfield,operationfieldvalue,state,CreateDate,CreateUserId,CreateUserName) values
                                       (newid(),'" + tablename + "','" + sqlid + "','" + jobnumber + "','" + operation + "','" + operationfield + "','" + operationfieldvalue + "','" + state + "',getDate() ,'" + ManageProvider.Provider.Current().UserId + "','" + ManageProvider.Provider.Current().UserName + "')");

            if (!string.IsNullOrEmpty((isOpenTrans == null ? "" : isOpenTrans.ToString())))
            {
                int i = DataFactory.Database().ExecuteBySql(strSql, isOpenTrans);
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat(@"declare @count int
                            declare @work varchar(50)
                            declare @name varchar(50)
                            declare @dept varchar(50)
                            set @work = '{0}'
                            set @count=(SELECT count(InsID) FROM ART00121374634131153ITEM2 WHERE ITEM12 = @work)
                            if(@count>0)
	                        begin
	                        SELECT * FROM ART00121374634131153ITEM2 WHERE ITEM12 = @work and item20=year(GETDATE())
	                        end
                            else 
                            begin
	                        set @name=(select s.EUserName+'('+s.UserName+')' as name from myoa.dbo.S_User S JOIN MYOA.DBO.S_Department d on s.DeptId=d.ID where s.WorkNum=@work)
	                        set @dept=(select d.DeptName from myoa.dbo.S_User S JOIN MYOA.DBO.S_Department d on s.DeptId=d.ID where s.WorkNum=@work)
                            insert into ART00121374634131153ITEM2(InsID,ITEM1,ITEM12,ITEM11,ITEM14,ITEM10,ITEM8,ITEM15,ITEM7,ITEM6,ITEM5,ITEM4,ITEM3,ITEM17,ITEM20,ITEM9)
	                        values 
                            ('Verify',@dept,@work,@name,'0.00','0.00','0.00','0.00','0.00','0.00','0.00','0.00','0.00','0.00',year(GETDATE()),'0.00')
	                        SELECT * FROM ART00121374634131153ITEM2 WHERE ITEM12 = @work and item20=year(GETDATE())
	                        end",jobnumber);
                DataFactory.DatabaseMore("eFlow_SqlServer").ExecuteBySql(sb);
                return i;
            }
            else
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat(@"declare @count int
                            declare @work varchar(50)
                            declare @name varchar(50)
                            declare @dept varchar(50)
                            set @work = '{0}'
                            set @count=(SELECT count(InsID) FROM ART00121374634131153ITEM2 WHERE ITEM12 = @work)
                            if(@count>0)
	                        begin
	                        SELECT * FROM ART00121374634131153ITEM2 WHERE ITEM12 = @work and item20=year(GETDATE())
	                        end
                            else 
                            begin
	                        set @name=(select s.EUserName+'('+s.UserName+')' as name from myoa.dbo.S_User S JOIN MYOA.DBO.S_Department d on s.DeptId=d.ID where s.WorkNum=@work)
	                        set @dept=(select d.DeptName from myoa.dbo.S_User S JOIN MYOA.DBO.S_Department d on s.DeptId=d.ID where s.WorkNum=@work)
                            insert into ART00121374634131153ITEM2(InsID,ITEM1,ITEM12,ITEM11,ITEM14,ITEM10,ITEM8,ITEM15,ITEM7,ITEM6,ITEM5,ITEM4,ITEM3,ITEM17,ITEM20,ITEM9)
	                        values 
                            ('Verify',@dept,@work,@name,'0.00','0.00','0.00','0.00','0.00','0.00','0.00','0.00','0.00','0.00',year(GETDATE()),'0.00')
	                        SELECT * FROM ART00121374634131153ITEM2 WHERE ITEM12 = @work and item20=year(GETDATE())
	                        end", jobnumber);
                DataFactory.DatabaseMore("eFlow_SqlServer").ExecuteBySql(sb);
                int i = DataFactory.Database().ExecuteBySql(strSql);
                return i;
            }
        }

        //查询类型以及字段
        public XFJL findFieldstate(string key)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select * from xfjl where id='" + key + "' and state=0");
            XFJL xfjls = DataFactory.Database().FindEntityBySql<XFJL>(strSql.ToString());
            return xfjls;
        }
        //查询主表对应的子库表群
        public List<CHART> findSonTables(String tablename)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder strsql = new StringBuilder();
            strsql.Append(@"select * from chart where mainlibrarytable='" + tablename + "' and startUsing=1");
            List<CHART> charts = DataFactory.Database().FindListBySql<CHART>(strsql.ToString());
            return charts;
        }
        //查询每个子库关系表字段
        public List<CHARTSon> findCHARTSons(string mainid)
        {
            StringBuilder strsql = new StringBuilder();
            strsql.Append(@"select * from CHARTSon where mainid='" + mainid + "'");
            return DataFactory.Database().FindListBySql<CHARTSon>(strsql.ToString());
        }

        /// <summary>
        /// 替换子表的所有字段
        /// </summary>
        /// <param name="librarys">库名</param>
        /// <param name="table">表名</param>
        /// <param name="ACs">对应</param>
        /// <param name="Bs">初始</param>
        /// <param name="isOpenTransson">事务控制</param>
        /// <returns></returns>
        /// 
        public String insertChildFieldValue(String librarys, String table, Dictionary<String, String> ACs, Dictionary<String, String> Bs, Dictionary<String, String> D, DbTransaction isOpenTransson)
        {
            CHARTBll chartbll = new CHARTBll();
            List<string> test = new List<string>(ACs.Keys);
            for (int i = 0; i < ACs.Count; i++)
            {
                if (ACs[test[i]] == "null")
                {
                    DataTable dt = chartbll.findfieldstate(librarys, table, test[i]);
                    //求字段名 字段类型的值 一条数据
                    var d = dt.Columns[0].ColumnName;
                    var name = "";
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        name = dt.Rows[0][0].ToString();
                    }
                    if (name == "date" || name == "datetime")
                    {
                        ACs[test[i]] = DateTime.Now.ToString();
                    }
                    if (name == "int" || name == "decimal")
                    {
                        ACs.Remove(test[i]);
                    }
                }
            }

            StringBuilder strsql = new StringBuilder();
            strsql.Append(@"insert into " + table + "(");
            foreach (var b in Bs)
            {
                if (b.Value == "guid" || b.Value == "int" || b.Value == "year" || b.Value.Contains("MEM_"))
                {
                    strsql.Append(@"" + b.Key + ",");
                }
            }
            foreach (var b in Bs)
            {
                if (b.Value != "guid" && b.Value != "int" && b.Value != "year" && !b.Value.Contains("MEM_"))
                {
                    strsql.Append(@"" + b.Key + ",");
                }
            }
            foreach (var b in ACs)
            {
                strsql.Append(@"" + b.Key + ",");
            }
            string sql = strsql.ToString().Substring(0, strsql.Length - 1);
            StringBuilder iss = new StringBuilder();
            iss.Append(sql);

            iss.Append(@") values (");
            IDatabase dbMore = new DatabaseMore(librarys);
            foreach (var b in Bs)
            {
                if (b.Value == "guid")
                {
                    iss.Append(@"newid(),");
                }
                if (b.Value == "year")
                {
                    iss.Append(@"'" + DateTime.Now.ToString("yyyyMMddHHmmssffff") + "',");
                }
                if (b.Value.Contains("MEM_"))
                {
                    int custom=Convert.ToInt32(b.Value.Split(new char[] {'_'})[1]);
                    String guid=CommonHelper.CustomGuid("MEM", custom);
                    iss.Append(@"'" + guid + "',");
                }
                if (b.Value == "int")
                {
                    StringBuilder bs = new StringBuilder();
                    bs.Append(@"select max(" + b.Key + ")+1 from " + table + "");

                    object maxId = dbMore.FindMaxBySql(bs.ToString());

                    iss.Append(@"" + (maxId.ToString()==""|| maxId == null? 0:maxId) + ",");
                }
            }
            foreach (var b in Bs)
            {
                if (b.Value != "guid" && b.Value != "int" && b.Value != "year" && !b.Value.Contains("MEM_"))
                {
                    iss.Append(@"'" + b.Value + "',");
                }
            }
            foreach (var b in ACs)
            {
                iss.Append(@"'" + b.Value + "',");
            }
            string sql1 = iss.ToString().Substring(0, iss.Length - 1);
            StringBuilder sb = new StringBuilder();
            sb.Append(sql1);
            sb.Append(")");
            IDatabase I = new DatabaseMore(librarys);
            int successCount = I.ExecuteBySql(sb);
            if (successCount > 0)
            {
                //成功
                if (librarys == "eFlow_SqlServer")
                {
                    string str = "select memid,MainRoleID from mem_geninf where ";
                    foreach(var i in D)
                    {
                        str += i.Key+" = '"+i.Value+"'";
                    }
                    DataTable dt=I.FindTableBySql(str);
                    if (dt.Rows.Count > 0)
                    {
                        string str1 = "select * from Rol_Mem where memid='" + dt.Rows[0]["memid"] + "' and rolid='"+ dt.Rows[0]["MainRoleID"] + "'";
                        DataTable dt1=I.FindTableBySql(str1);
                        if (dt1.Rows.Count == 0 && !string.IsNullOrEmpty(dt.Rows[0]["MainRoleID"].ToString()))
                        {
                            StringBuilder str2 = new StringBuilder();
                            str2 .Append("insert into Rol_Mem (memid,rolid) values ('" + dt.Rows[0]["memid"] + "','" + dt.Rows[0]["MainRoleID"] + "')");
                            I.ExecuteBySql(str2);
                        }
                    }
                }
                return "新增成功";
            }
            else
            {
                //失败
                return "新增失败";
            }
        }

        public String UpdateChildFieldValue(String librarys, String table, Dictionary<String, String> ACs, Dictionary<String, String> C, Dictionary<String, String> Bs, DbTransaction isOpenTransson)
        {
            CHARTBll chartbll = new CHARTBll();
            List<string> test = new List<string>(ACs.Keys);
            for (int i = 0; i < ACs.Count; i++)
            {
                if (ACs[test[i]] == "null")
                {
                    DataTable dt = chartbll.findfieldstate(librarys, table, test[i]);
                    //求字段名 字段类型的值 一条数据
                    //var d = dt.Columns[0].ColumnName;
                    var name = "";
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        name = dt.Rows[0][0].ToString();
                    }
                    if (name == "date" || name == "datetime")
                    {
                        ACs[test[i]] = DateTime.Now.ToString();
                    }
                    if (name == "int" || name == "decimal")
                    {
                        ACs.Remove(test[i]);
                    }
                }
            }
            StringBuilder strsql = new StringBuilder();
            strsql.Append(@"update " + table + " set ");
            int k = 0;
            foreach (var b in Bs)
            {
                if (b.Value != "guid" && b.Value != "int" && b.Value != "year" && b.Value != "E10ADC3949BA59ABBE56E057F20F883E" && !b.Value.Contains("MEM_") && b.Value != "1B2M2Y8AsgTpgAmY7PhCfg==")
                {
                    k++;
                    strsql.Append(@"" + b.Key + "='" + b.Value + "',");
                }
            }
            foreach (var b in ACs)
            {
                k++;
                strsql.Append(@"" + b.Key + "='" + b.Value + "',");
            }

            if (k == 0)
            {
                return "修改成功";
            }

            string sql = strsql.ToString().Substring(0, strsql.Length - 1);
            StringBuilder iss = new StringBuilder();
            iss.Append(sql);
            iss.Append(@" where ");
            foreach (var i in C)
            {
                iss.Append(@"" + i.Key + "='" + i.Value + "'");
            }
            IDatabase I = new DatabaseMore(librarys);
            int l= 0;
            l = I.ExecuteBySql(iss);
            if (l > 0)
            {
                if (librarys == "eFlow_SqlServer")
                {
                    string str = "select memid,MainRoleID from mem_geninf where ";
                    foreach (var i in C)
                    {
                        str += i.Key + " = '" + i.Value + "'";
                    }
                    DataTable dt = I.FindTableBySql(str);
                    if (dt.Rows.Count > 0)
                    {
                        string str1 = "select * from Rol_Mem where memid='" + dt.Rows[0]["memid"] + "' and rolid='" + dt.Rows[0]["MainRoleID"] + "'";
                        DataTable dt1 = I.FindTableBySql(str1);
                        if (dt1.Rows.Count == 0 && string.IsNullOrEmpty(dt.Rows[0]["MainRoleID"].ToString()))
                        {
                            StringBuilder str2 = new StringBuilder();
                            str2.Append("insert into Rol_Mem (rolid,memid) values ('" + dt.Rows[0]["MainRoleID"] + "','" + dt.Rows[0]["memid"] + "')");
                            I.ExecuteBySql(str2);
                        }
                    }
                }
                return "修改成功";
            }
            else
            {
                return "修改失败";
            }
        }
        /// <summary>
        /// 查询主表数据是否已经插入子表（事务处理）
        /// </summary>
        /// <returns></returns>
        public String FindExist(String childLibrary, String childLibraryTable, String childlibraryfield, String mainfieldValue)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select count(*) from "+childLibraryTable+" where 1=1 and "+childlibraryfield+"='"+mainfieldValue+"'");
            int row=new DatabaseMore(childLibrary).FindCountBySql(sb.ToString());
            if (row > 0)
            {
                return "有数据";
            }
            else
            {
                return "无数据";
            }
        }

        //修改下发记录状态
        public int ustate(String KeyValue, DbTransaction isOpenTransson)
        {
            StringBuilder strsql = new StringBuilder();
            strsql.Append(@"update xfjl set state='1' where id='" + KeyValue + "'");
            int row = DataFactory.Database().ExecuteBySql(strsql, isOpenTransson);
            return row;
        }

        public int upstate(String KeyValue)
        {
            StringBuilder strsql = new StringBuilder();
            strsql.Append(@"update xfjl set state='3' where id='" + KeyValue + "'");
            int row = DataFactory.Database().ExecuteBySql(strsql);
            return row;
        }

        public String DelChildTableData(String librarys, String table, Dictionary<String, String> C, DbTransaction isOpenTransson)
        {
            StringBuilder strsql = new StringBuilder();
            strsql.Append(@"delete " + table + " where ");
            foreach (var v in C)
            {
                strsql.Append(@"" + v.Key + "='" + v.Value + "',");
            }
            String str = strsql.ToString().Substring(0, strsql.Length - 1);
            StringBuilder sb = new StringBuilder();
            sb.Append(str);

            IDatabase I = new DatabaseMore(librarys);
            int l = I.ExecuteBySql(sb);
            if (l > 0)
            {
                if (librarys == "eFlow_SqlServer")
                {
                    string strx = "select memid,MainRoleID from mem_geninf where ";
                    foreach (var i in C)
                    {
                        strx += i.Key + " = '" + i.Value + "'";
                    }
                    DataTable dt = I.FindTableBySql(strx);
                    if (dt.Rows.Count > 0)
                    {
                        StringBuilder str11 = new StringBuilder("delete Rol_Mem where memid='" + dt.Rows[0]["memid"] + "'");
                        I.ExecuteBySql(str11);
                    }
                }
                return "删除成功";
            }
            else
            {
                return "删除失败";
            }
        }
        public DataTable FindMainId(string childLibrary, string mainfieldValue, string table, string whereField, string returnField,string oldTable, string oldWhereField, string oldKeyValue)
        {
            StringBuilder sb = new StringBuilder();
            DataTable dt = new DataTable();
            if (oldTable != null && oldWhereField != null && oldKeyValue != null)
            {
                sb.Append(@"select " + oldKeyValue + " from " + oldTable + " where " + oldWhereField + "='" + mainfieldValue + "'");
                DataTable dtOld = DataFactory.Database().FindTableBySql(sb.ToString());
                sb.Clear();
                if (DataHelper.IsExistRows(dtOld))
                {
                    sb.Append(@"select " + returnField + " from " + table + " where " + whereField + "='" + dtOld.Rows[0][0].ToString() + "'");
                    dt = DataFactory.DatabaseMore(childLibrary).FindTableBySql(sb.ToString());
                }
            }
            else
            {
                sb.Append(@"select " + returnField + " from " + table + " where " + whereField + "='" + mainfieldValue + "'");
                dt = DataFactory.DatabaseMore(childLibrary).FindTableBySql(sb.ToString());
            }
            //寻找部门信息未找到,通过自连接查询父级
            if (dt.Rows.Count <= 0 && "S_Company".Equals(table.Trim()))
            {
                sb.Clear(); sb.Append("select distinct sd2.id,1 as 'ParentDeptId' from S_Department sd2 where sd2.DeptName='" + mainfieldValue + "'");
                dt = DataFactory.DatabaseMore(childLibrary).FindTableBySql(sb.ToString());
            }
            return dt;
        }
        public string FindMainOnlyOneDataValue(string state,string value,string cs4)
        {
            string values = "";
            StringBuilder sb = new StringBuilder();
            //if (state == "role")
            //{
            //    sb.Append(@"select DataDictionaryDetailId from Base_DataDictionaryDetail where DataDictionaryId='0092ae9c-6e51-48a3-9597-d8c5430e2b23' and Fullname='" + value+"'");
            //}
            //DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
            StringBuilder str = new StringBuilder();
            str.Append(@"select DepartmentId from Base_Department where FullName='"+cs4+"'");
            DataTable data = DataFactory.Database().FindTableBySql(str.ToString());
            if (!string.IsNullOrEmpty(value) &&data.Rows.Count>0)
            {
                //values= data.Rows[0][0].ToString() + "<==>" + dt.Rows[0][0].ToString();
                values = data.Rows[0][0].ToString() + "<==>" + value;
            }
            return values;
        }

        public DataTable FindOnlyOneDataValue(string state,string libraryState,string value)
        {
            StringBuilder sb = new StringBuilder();
            if (state == "role")
            {
                sb.Append(@"select childRoleID from rolerelation where mainRoleID='" + value + "' and system='"+ libraryState + "'");
            }
            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
            return dt;
        }
        public DataTable FindOaDataValue(string library,string id)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select Code from S_Code where CodeGroup='1024' and id='"+ id + "'");
            DataTable dt = DataFactory.DatabaseMore(library).FindTableBySql(sb.ToString());
            return dt;
        }
    }
}