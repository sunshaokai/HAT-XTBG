//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2015
// Software Developers @ kyle.sun 2015
//=====================================================================================
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.Common;


namespace LeaRun.Business
{
    /// <summary>
    /// 4D协同管理表
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.09.10 10:17</date>
    /// </author>
    /// </summary>
    public class PM_4dxtglBll : RepositoryFactory<PM_4dxtgl>
    {
        /// <summary>
        /// 获取工作项具体内容列表
        /// </summary>
        /// <param name="keyword">模块查询</param>
        /// <param name="CompanyId">公司ID</param>
        /// <param name="DepartmentId">部门ID</param>
        /// <param name="ParameterJson">高级查询条件JSON</param>
        /// <param name="jqgridparam">分页条件</param>
        /// <returns></returns>
        public DataTable GetPageList(string keyword, string gongzuoxiangid, string ptid, string ParameterJson, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT a.*,c.WFSta,b.pname as suoshuxiangmu,d.FullName as gongzuoxiangmingcheng
                              FROM PM_4dxtgl a
                             inner JOIN PM_ProjecInfo b ON a.FK_Project = b.ptid
                             inner join ND141Rpt c on a.OID=c.OID 
                             left join Base_DataDictionaryDetail d on a.FK_gzx = d.Code and d.DataDictionaryId = '76fb4d9f-48ae-4ece-9cab-22a7efd0fed8'  WHERE 1=1 ");
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND (GongZuoXiangMingCheng LIKE @keyword
                                    OR SuoShuXiangMu LIKE @keyword
                                    OR ZhuTiMiaoShu LIKE @keyword
                                    OR FaQiRen LIKE @keyword
                                    OR FaQiBuMen LIKE @keyword)");
                parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keyword + '%'));
            }
            if (!string.IsNullOrEmpty(gongzuoxiangid))
            {
                strSql.Append(@" AND FK_gzx in( ");
                string[] arr_gongzuoxiangid = gongzuoxiangid.Split(',');
                //DatabaseCommon.GetParameter(arr_gongzuoxiangid, "gongzuoxiangid");
                //parameter.AddRange(DatabaseCommon.GetParameter(arr_gongzuoxiangid, "gongzuoxiangid"));
                strSql.Append(@"@FK_gzx0");
                parameter.Add(DbFactory.CreateDbParameter("@FK_gzx0", arr_gongzuoxiangid[0]));
                for (int i = 1; i < arr_gongzuoxiangid.Length; i++)
                {
                    strSql.Append(@",@FK_gzx" + i);
                    parameter.Add(DbFactory.CreateDbParameter("@FK_gzx" + i, arr_gongzuoxiangid[i]));
                }
                strSql.Append(@" )");
                
            }            
            if (!string.IsNullOrEmpty(ParameterJson))
            {
                List<DbParameter> outparameter = new List<DbParameter>();
                strSql.Append(ConditionBuilder.GetWhereSql(ParameterJson.JonsToList<Condition>(), out outparameter));
                parameter.AddRange(outparameter);
            }
            
            if (!string.IsNullOrEmpty(ptid))
            {
                strSql.Append(@" AND a.FK_Project = @ptid");
                parameter.Add(DbFactory.CreateDbParameter("@ptid", ptid));
            }
            //关联数据权限
            strSql.Append(@" AND a.FK_Project in (select ptid from PM_ProjecInfo where 1=1 ");
            PM_ProjecInfoBll prjbll = new PM_ProjecInfoBll();
            prjbll.getProjectSqlFilter(ref strSql, ref parameter);
            strSql.Append(@" )");

            

            int workID;
            //bool IsCanDoCurrentWork;
           DataTable ListData = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
           ListData.Columns.Add("iscando", typeof(bool)); 
            for (int i = 0; i < ListData.Rows.Count; i++)
            {
                workID = (int)ListData.Rows[i]["OID"];
                ListData.Rows[i]["iscando"] = BP.WF.Dev2Interface.Flow_IsCanDoCurrentWork("141", workID, ManageProvider.Provider.Current().Account);
            }
            return ListData;
        }
    }
}