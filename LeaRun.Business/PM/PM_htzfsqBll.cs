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
    /// PM_htzfsq
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.05.30 16:38</date>
    /// </author>
    /// </summary>
    public class PM_htzfsqBll : RepositoryFactory<PM_htzfsq>
    {
        /// <summary>
        /// 列表，只显示自己的数据，超级管理员除外
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public DataTable GetPageList(string keyword, string ptid, string riqi1, string riqi2, ref JqGridParam jqgridparam)
        {
            
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@" SELECT u.*,d.ciname as htname,d.amount,
                                   f.wfsta,
                                   f.oid  
                             FROM PM_htzfsq u
							 LEFT JOIN PM_ContractInformation d ON d.ciid = u.ciid 
                             LEFT JOIN ND151Rpt f  ON u.autoid = f.keyvalue and (f.WFState is null or f.WFState <>0) WHERE 1=1 ");
            strSql.Append(@" AND u.ciid in(select ciid from PM_ContractInformation where ptid in (select ptid from PM_ProjecInfo where 1=1 ");
            PM_ProjecInfoBll prjbll = new PM_ProjecInfoBll();
            prjbll.getProjectSqlFilter(ref strSql, ref parameter);
            strSql.Append(@" ))");
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND (d.ciname LIKE @keyword
                                  or  d.cicode like @keyword
                                    )");
                parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keyword + '%'));
            }
            if (!string.IsNullOrEmpty(ptid))
            {

                strSql.Append(@" and d.ptid=@ptid");
                parameter.Add(DbFactory.CreateDbParameter("@ptid", ptid));

            }

            if (!string.IsNullOrEmpty(riqi1))
            {

                strSql.Append(@" and u.addtime>=@riqi1");
                parameter.Add(DbFactory.CreateDbParameter("@riqi1", riqi1));

            }
            if (!string.IsNullOrEmpty(riqi2))
            {

                strSql.Append(@" and u.addtime<=@riqi2");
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
                ListData.Rows[i]["iscando"] = BP.WF.Dev2Interface.Flow_IsCanDoCurrentWork("151", workID, ManageProvider.Provider.Current().Account);
            }
            return ListData;

        }
    }
}