//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2015
// Software Developers @ kyle.sun 2015
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.Common;
using LeaRun.DataAccess;


namespace LeaRun.Business
{
    /// <summary>
    /// 工程检查表
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.04.08 08:59</date>
    /// </author>
    /// </summary>
    public class PM_gcjcBll : RepositoryFactory<PM_gcjc>
    {

        /// <summary>
        /// 判断编号是否重复
        /// </summary>
        /// <param name="CodeType">字段名称 1 工程检测 2整改通知 3 整改回执 4 整改复查</param>
        /// <param name="CodeValue">编号值</param>
        /// <returns></returns>
        public bool CheckCodeIsExis(int CodeType, string CodeValue)
        {
            string CodeField = "";
            if (CodeType == 1)
            {
                CodeField = "checklistid";
            }
            else if (CodeType == 2)
            {
                CodeField = "zglistid";
            }
            else if (CodeType == 3)
            {
                CodeField = "hzlistid";
            }
            else if (CodeType == 4)
            {
                CodeField = "fclistid";
            }
            else
            {
                CodeField = "checklistid";
            }

            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"  SELECT   * FROM      PM_gcjc     WHERE 1=1 ");
            if (!string.IsNullOrEmpty(CodeField))
            {
                if (CodeField.ToLower().Trim() == "checklistid")
                {
                    strSql.Append(@" AND checklistid ='" + CodeValue.Trim() + "'");        //整改通知列表
                }
                if (CodeField.ToLower().Trim() == "zglistid")
                {
                    strSql.Append(@" AND zglistid ='" + CodeValue.Trim() + "'");        //整改通知列表
                }
                if (CodeField.ToLower().Trim() == "hzlistid")
                {
                    strSql.Append(@" AND hzlistid ='" + CodeValue.Trim() + "'");        //整改回执列表
                }
                if (CodeField.ToLower().Trim() == "fclistid")
                {
                    strSql.Append(@" AND fclistid ='" + CodeValue.Trim() + "'");        //整改复查列表
                }
            }
            int iCount = Repository().FindListBySql(strSql.ToString()).Count;

            return iCount > 0 ? true : false;

        }

        public DataTable GetPageList(string keyword, string zgtz, ref JqGridParam jqgridparam)
        {

            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT  *
                            FROM    ( SELECT    u.pcid,
                                                u.pctype ,					
                                                u.ptid ,					
                                                u.checklistid ,
                                                u.zglistid,				
                                                u.cjfid,                    
                                                u.jcqk ,					
                                                u.result ,					
                                                u.operateid ,
                                                u.pctime,
                                                u.zgjsrid,
                                                u.zgguid,u.hzguid,u.fcguid,				
				                                u.hzlistid,u.hzjsrid,u.hzdate,
                                                u.fclistid,u.fcrid,u.fcdate,
                                                c.RealName AS RealName,
												d.pname	as projectname,
                                                e.cname	as customername,                                                
                                                f.RealName	as fcrname,
                                                '' as zgjsrName, '' as hzjsrName
                                                FROM      PM_gcjc u
                                                LEFT JOIN Base_User c ON c.UserId = u.operateid
												LEFT JOIN PM_ProjecInfo d ON d.ptid = u.ptid
                                                LEFT JOIN PM_CustomerInfo e ON e.cid = u.cjfid 
                                                LEFT JOIN Base_User f ON f.UserId = u.fcrid

                                    ) T WHERE 1=1 ");
            // strSql.Append(@" AND ptid in (select ptid from PM_ProjecInfo where 1=1 ");

            //PM_ProjecInfoBll prjbll = new PM_ProjecInfoBll();
            //prjbll.getProjectSqlFilter(ref strSql, ref parameter);
            // strSql.Append(@") "); 

            if (zgtz == "1")
            {
                strSql.Append(@" AND zglistid is not null");        //整改通知列表
            }
            if (zgtz == "2")
            {
                strSql.Append(@" AND zglistid is null AND result='整改'");                    //整改通知  新增列表
            }
            if (zgtz == "3")
            {
                strSql.Append(@" AND zglistid is not null AND hzlistid is not null");       //整改回执列表
            }
            if (zgtz == "4")
            {
                strSql.Append(@" AND zglistid is not null AND hzlistid is null AND result='整改'");           //整改回执  新增列表
            }
            if (zgtz == "5")
            {
                strSql.Append(@" AND zglistid is not null AND hzlistid is not null AND fclistid is not null");      //整改复查列表
            }
            if (zgtz == "6")
            {
                strSql.Append(@" AND zglistid is not null AND hzlistid is not null AND fclistid is null AND result='整改'");      //整改复查   新增列表
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND (projectname LIKE @keyword OR checklistid LIKE @keyword OR customername LIKE @keyword  OR pctype LIKE @keyword   OR zglistid LIKE @keyword   OR hzlistid LIKE @keyword   OR fclistid LIKE @keyword 
                                    OR RealName LIKE @keyword OR result LIKE @keyword )");
                parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keyword + '%'));
            }

            DataTable PM_gcrzDT = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            //查询 本日现场管理人员

            foreach (DataRow dr in PM_gcrzDT.Rows)
            {
                string zgjsrName = "";
                string zgjsrid = dr["zgjsrid"] != null ? dr["zgjsrid"].ToString() : "";

                string hzjsrName = "";
                string hzjsrid = dr["hzjsrid"] != null ? dr["hzjsrid"].ToString() : "";


                if (!string.IsNullOrEmpty(zgjsrid))
                {
                    foreach (string varbrguanlirenid in zgjsrid.Split(','))
                    {
                        if (!string.IsNullOrEmpty(varbrguanlirenid))
                        {
                            Base_User brguanlirenNameuser = DataFactory.Database().FindEntity<Base_User>(varbrguanlirenid);
                            zgjsrName += brguanlirenNameuser.RealName + ",";
                        }

                    }
                    if (!string.IsNullOrEmpty(zgjsrName))
                    {
                        zgjsrName = zgjsrName.Substring(0, zgjsrName.Length - 1);
                    }
                    dr["zgjsrName"] = zgjsrName;
                }
                if (!string.IsNullOrEmpty(hzjsrid))
                {
                    foreach (string varid in hzjsrid.Split(','))
                    {
                        if (!string.IsNullOrEmpty(varid))
                        {
                            Base_User Nameuser = DataFactory.Database().FindEntity<Base_User>(varid);
                            hzjsrName += Nameuser.RealName + ",";
                        }

                    }
                    if (!string.IsNullOrEmpty(hzjsrName))
                    {
                        hzjsrName = hzjsrName.Substring(0, hzjsrName.Length - 1);
                    }
                    dr["hzjsrName"] = hzjsrName;
                }
            }
            return PM_gcrzDT;

        }
        public DataTable GetPageList(string keyword, string zgtz, string ptid, string pctype, string result, string riqi1, string riqi2, ref JqGridParam jqgridparam)
        {

            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT  *
                            FROM    ( SELECT    u.pcid,
                                                u.pctype ,					
                                                u.ptid ,					
                                                u.checklistid ,
                                                u.zglistid,				
                                                u.cjfid,                    
                                                u.jcqk ,					
                                                u.result ,					
                                                u.operateid ,
                                                u.pctime,
                                                u.zgjsrid,
                                                u.zgguid,u.hzguid,u.fcguid,				
				                                u.hzlistid,u.hzjsrid,u.hzdate,
                                                u.fclistid,u.fcrid,u.fcdate,
                                                c.RealName AS RealName,
												d.pname	as projectname,
                                                e.cname	as customername,                                                
                                                f.RealName	as fcrname, 
                                                '' as zgjsrName, '' as hzjsrName
                                                FROM      PM_gcjc u
                                                LEFT JOIN Base_User c ON c.UserId = u.operateid
												LEFT JOIN PM_ProjecInfo d ON d.ptid = u.ptid
                                                LEFT JOIN PM_CustomerInfo e ON e.cid = u.cjfid 
                                                LEFT JOIN Base_User f ON f.UserId = u.fcrid

                                    ) T WHERE 1=1 ");
            // strSql.Append(@" AND ptid in (select ptid from PM_ProjecInfo where 1=1 ");

            //PM_ProjecInfoBll prjbll = new PM_ProjecInfoBll();
            //prjbll.getProjectSqlFilter(ref strSql, ref parameter);
            // strSql.Append(@") "); 

            if (zgtz == "1")
            {
                strSql.Append(@" AND zglistid is not null");        //整改通知列表
            }
            if (zgtz == "2")
            {
                strSql.Append(@" AND zglistid is null AND result='整改'");                    //整改通知  新增列表
            }
            if (zgtz == "3")
            {
                strSql.Append(@" AND zglistid is not null AND hzlistid is not null");       //整改回执列表
            }
            if (zgtz == "4")
            {
                strSql.Append(@" AND zglistid is not null AND hzlistid is null AND result='整改'");           //整改回执  新增列表
            }
            if (zgtz == "5")
            {
                strSql.Append(@" AND zglistid is not null AND hzlistid is not null AND fclistid is not null");      //整改复查列表
            }
            if (zgtz == "6")
            {
                strSql.Append(@" AND zglistid is not null AND hzlistid is not null AND fclistid is null AND result='整改'");      //整改复查   新增列表
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND (projectname LIKE @keyword
                                    OR RealName LIKE @keyword OR result LIKE @keyword )");
                parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keyword + '%'));
            }
            if (!string.IsNullOrEmpty(ptid))
            {

                strSql.Append(@" and ptid=@ptid");
                parameter.Add(DbFactory.CreateDbParameter("@ptid", ptid));

            }
            if (!string.IsNullOrEmpty(pctype))
            {

                strSql.Append(@" and pctype = @pctype");
                parameter.Add(DbFactory.CreateDbParameter("@pctype", pctype));

            }
            if (!string.IsNullOrEmpty(result))
            {

                strSql.Append(@" and result = @result");
                parameter.Add(DbFactory.CreateDbParameter("@result", result));

            }
            if (!string.IsNullOrEmpty(riqi1))
            {

                strSql.Append(@" and pctime>=@riqi1");
                parameter.Add(DbFactory.CreateDbParameter("@riqi1", riqi1));

            }
            if (!string.IsNullOrEmpty(riqi2))
            {

                strSql.Append(@" and pctime<=@riqi2");
                parameter.Add(DbFactory.CreateDbParameter("@riqi2", riqi2));

            }

            //return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);

            DataTable PM_gcjcDT = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            //查询 本日现场管理人员

            foreach (DataRow dr in PM_gcjcDT.Rows)
            {
                string zgjsrName = "";
                string zgjsrid = dr["zgjsrid"] != null ? dr["zgjsrid"].ToString() : "";

                string hzjsrName = "";
                string hzjsrid = dr["hzjsrid"] != null ? dr["hzjsrid"].ToString() : "";


                if (!string.IsNullOrEmpty(zgjsrid))
                {
                    foreach (string varzgid in zgjsrid.Split(','))
                    {
                        if (!string.IsNullOrEmpty(varzgid))
                        {
                            Base_User zgNameuser = DataFactory.Database().FindEntity<Base_User>(varzgid);
                            zgjsrName += zgNameuser.RealName + ",";
                        }

                    }
                    if (!string.IsNullOrEmpty(zgjsrName))
                    {
                        zgjsrName = zgjsrName.Substring(0, zgjsrName.Length - 1);
                    }
                    dr["zgjsrName"] = zgjsrName;
                }
                if (!string.IsNullOrEmpty(hzjsrid))
                {
                    foreach (string varid in hzjsrid.Split(','))
                    {
                        if (!string.IsNullOrEmpty(varid))
                        {
                            Base_User Nameuser = DataFactory.Database().FindEntity<Base_User>(varid);
                            hzjsrName += Nameuser.RealName + ",";
                        }

                    }
                    if (!string.IsNullOrEmpty(hzjsrName))
                    {
                        hzjsrName = hzjsrName.Substring(0, hzjsrName.Length - 1);
                    }
                    dr["hzjsrName"] = hzjsrName;
                }
            }
            return PM_gcjcDT;
        }

    }
}