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
    /// 合同信息表
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.04.08 10:56</date>
    /// </author>
    /// </summary>
    public class PM_ContractInformationBll : RepositoryFactory<PM_ContractInformation>
    {
        /// <summary>
        /// 合同列按项目权限
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="ptid"></param>
        /// <param name="citype"></param>
        /// <param name="riqi1"></param>
        /// <param name="riqi2"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public DataTable GetPageList(string keywords, string ptid, string citype, string riqi1, string riqi2, ref JqGridParam jqgridparam)
        {
            
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT u.* ,d.pname as projectname,e.cname	as cjfname,f.wfsta,f.oid FROM PM_ContractInformation u
												LEFT JOIN PM_ProjecInfo d ON d.ptid = u.ptid
                                                LEFT JOIN PM_CustomerInfo e ON e.cid = u.cjfid
                                                LEFT JOIN ND148Rpt f  ON u.ciid = f.keyvalue and (f.WFState is null or f.WFState <>0)
                                                WHERE 1=1 ");
            //if (!ManageProvider.Provider.Current().IsSystem)
            //{
            //    strSql.Append(@" and u.CreateUserId = '" + ManageProvider.Provider.Current().UserId + "' ");
            //}
            strSql.Append(@" AND u.ptid in (select ptid from PM_ProjecInfo where 1=1 ");
            PM_ProjecInfoBll prjbll = new PM_ProjecInfoBll();
            prjbll.getProjectSqlFilter(ref strSql, ref parameter);
            strSql.Append(@") ");
            

            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND (u.ciname LIKE @keyword
                                  or  u.cicode like @keyword
                                    )");
                parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keywords + '%'));
            }
            if (!string.IsNullOrEmpty(ptid))
            {

                strSql.Append(@" and u.ptid=@ptid");
                parameter.Add(DbFactory.CreateDbParameter("@ptid", ptid));

            }
            if (!string.IsNullOrEmpty(citype))
            {

                strSql.Append(@" and u.citype = @citype");
                parameter.Add(DbFactory.CreateDbParameter("@citype",  citype ));

            }
            if (!string.IsNullOrEmpty(riqi1))
            {

                strSql.Append(@" and u.signtime>=@riqi1");
                parameter.Add(DbFactory.CreateDbParameter("@riqi1", riqi1));

            }
            if (!string.IsNullOrEmpty(riqi2))
            {

                strSql.Append(@" and u.signtime<=@riqi2");
                parameter.Add(DbFactory.CreateDbParameter("@riqi2", riqi2));

            }


            DataTable ListData = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);

            ListData.Columns.Add("iscando", typeof(bool));
            for (int i = 0; i < ListData.Rows.Count; i++)
            {
                if (ListData.Rows[i]["OID"]== System.DBNull.Value)
                {
                    continue;
                }
                int workID = (int)ListData.Rows[i]["OID"];
                ListData.Rows[i]["iscando"] = BP.WF.Dev2Interface.Flow_IsCanDoCurrentWork("148", workID, ManageProvider.Provider.Current().Account);
            }
            return ListData;
        }
        /// <summary>
        /// 获取我的合同列表
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="ptid"></param>
        /// <param name="citype"></param>
        /// <param name="riqi1"></param>
        /// <param name="riqi2"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public DataTable GetMyPageList(string keywords, string ptid, string citype, string riqi1, string riqi2, ref JqGridParam jqgridparam)
        {

            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT u.* ,d.pname as projectname,e.cname	as cjfname,f.wfsta,f.oid FROM PM_ContractInformation u
												LEFT JOIN PM_ProjecInfo d ON d.ptid = u.ptid
                                                LEFT JOIN PM_CustomerInfo e ON e.cid = u.cjfid
                                                LEFT JOIN ND148Rpt f  ON u.ciid = f.keyvalue and (f.WFState is null or f.WFState <>0)
                                                WHERE 1=1 ");
            //系统管理员不受限制
            if (!ManageProvider.Provider.Current().IsSystem)
            {
                strSql.Append(@" and u.CreateUserId = '" + ManageProvider.Provider.Current().UserId + "' ");
            }
            strSql.Append(@" AND u.ptid in (select ptid from PM_ProjecInfo where 1=1 ");
            PM_ProjecInfoBll prjbll = new PM_ProjecInfoBll();
            prjbll.getProjectSqlFilter(ref strSql, ref parameter);
            strSql.Append(@") ");


            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND (u.ciname LIKE @keyword
                                  or  u.cicode like @keyword
                                    )");
                parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keywords + '%'));
            }
            if (!string.IsNullOrEmpty(ptid))
            {

                strSql.Append(@" and u.ptid=@ptid");
                parameter.Add(DbFactory.CreateDbParameter("@ptid", ptid));

            }
            if (!string.IsNullOrEmpty(citype))
            {

                strSql.Append(@" and u.citype = @citype");
                parameter.Add(DbFactory.CreateDbParameter("@citype", citype));

            }
            if (!string.IsNullOrEmpty(riqi1))
            {

                strSql.Append(@" and u.signtime>=@riqi1");
                parameter.Add(DbFactory.CreateDbParameter("@riqi1", riqi1));

            }
            if (!string.IsNullOrEmpty(riqi2))
            {

                strSql.Append(@" and u.signtime<=@riqi2");
                parameter.Add(DbFactory.CreateDbParameter("@riqi2", riqi2));

            }


            DataTable ListData = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);

            ListData.Columns.Add("iscando", typeof(bool));
            for (int i = 0; i < ListData.Rows.Count; i++)
            {
                if (ListData.Rows[i]["OID"] == System.DBNull.Value)
                {
                    continue;
                }
                int workID = (int)ListData.Rows[i]["OID"];
                ListData.Rows[i]["iscando"] = BP.WF.Dev2Interface.Flow_IsCanDoCurrentWork("148", workID, ManageProvider.Provider.Current().Account);
            }
            return ListData;
        }


        /// <summary>
        /// 合同科目对应列表
        /// </summary>
        /// <param name="ciid"></param>
        /// <returns></returns>
        public DataTable GetKmList(string ciid)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT  * FROM PM_ContracItem WHERE ciid = @ciid");
            parameter.Add(DbFactory.CreateDbParameter("@ciid", ciid));
            return Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
        }
    }
}