//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// EM_InspectionPlanDistribution[消防巡检-巡检计划分配]
    /// </summary>
    public class EM_InspectionPlanDistributionBll : RepositoryFactory<EM_InspectionPlanDistribution>
    {
        public DataTable GetPageList(string keyword, string StartTime, string EndTime, string KindInfo, string FlowID, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            if (!string.IsNullOrEmpty(FlowID))
            {
                strSql.Append(@"select '' as xtry,f.wfsta,f.oid,a.id,a.distributionplanname,b.inspectionplanname,realname=(select realname from Base_User where a.userid=UserId),a.planimplementdate ,a.plancompletedate,
inspectionpointcount=(select count(*) from EM_InspectionPlanPoint where b.id = inspectionplanid),
a.isdownload,a.isinspection,a.downtime,a.writetime,a.xtryuserid from EM_InspectionPlanDistribution a
LEFT JOIN EM_InspectionPlan b  on a.inspectionplanid = b.id LEFT JOIN ND" + FlowID + "Rpt f  ON a.id = f.keyvalue where 1=1");
            }
            else
            {
                strSql.Append(@"select '' as xtry,a.id,a.distributionplanname,b.inspectionplanname,realname=(select realname from Base_User where a.userid=UserId),a.planimplementdate ,a.plancompletedate,
inspectionpointcount=(select count(*) from EM_InspectionPlanPoint where b.id = inspectionplanid),
a.isdownload,a.isinspection,a.downtime,a.writetime,a.xtryuserid from EM_InspectionPlanDistribution a
LEFT JOIN EM_InspectionPlan b   on a.inspectionplanid = b.id where 1=1");

            }
          

            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND ( a.distributionplanname like '%" + keyword + "%' or a.distributionplanname like '%" + keyword + "%') ");
            }
            if (!string.IsNullOrEmpty(StartTime))
            {
                strSql.Append(@" AND a.planimplementdate>= '" + StartTime + "'");
            }
            if (!string.IsNullOrEmpty(EndTime))
            {
                strSql.Append(@" AND a.planimplementdate<= '" + EndTime + "'");
            }
            if (!string.IsNullOrEmpty(KindInfo))
            {
                if (KindInfo == "0")
                {
                    strSql.Append(@" AND  ( a.isinspection= '0' or a.isinspection= '1'  or a.isinspection= '2'   )");
                }
                else if (KindInfo == "1")
                {
                    strSql.Append(@" AND  ( a.isinspection= '3' or a.isinspection= '4'  or a.isinspection= '2'      )");
                }
            }
            DataTable dt= Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            foreach (DataRow dr in dt.Rows)
            {
                string xtryuserid = Convert.ToString(dr["xtryuserid"]);
                string xtryuserName = "";
                if (!string.IsNullOrEmpty(xtryuserid))
                {
                    foreach (string varid in  xtryuserid.Split(','))
                    {
                        if (!string.IsNullOrEmpty(varid))
                        {
                            Base_User Nameuser = DataFactory.Database().FindEntity<Base_User>(varid);
                            xtryuserName += Nameuser.RealName + ",";
                        }

                    }
                    if (!string.IsNullOrEmpty(xtryuserName))
                    {
                        xtryuserName = xtryuserName.Substring(0, xtryuserName.Length - 1);
                    }
                    dr["xtry"] = xtryuserName;
                }
            }

            return dt;
        }
        //审批通过后，生成巡检详细信息
        // 
        /// <summary>
        /// 审批状态变更 0未巡检1审批中2审批结束3巡检中4已巡检
        /// </summary>
        /// <returns></returns>
        public bool SetisinspectionState(string keyword ,string state)
        {
            StringBuilder strSql = new StringBuilder();

            try
            {
                strSql.Append(@"update EM_InspectionPlanDistribution set  isinspection='"+ state + "' where inspectionplanid='" + keyword + "'");
                return Repository().ExecuteBySql(strSql) > 0 ? true : false;
            }
            catch (Exception )
            {
                return false;
            }
        }

        public DataTable GetXJCSData(int year)
        {
            StringBuilder strSql = new StringBuilder();
          
                strSql.Append(@"SELECT * FROM (
select cs=count(*) from EM_InspectionPlanDistribution where year(planimplementdate)='"+year+@"' and month(planimplementdate) = '1'
union all
select cs=count(*) from EM_InspectionPlanDistribution where year(planimplementdate)='" + year + @"' and month(planimplementdate) = '2'
union all
select cs=count(*) from EM_InspectionPlanDistribution where year(planimplementdate)='" + year + @"' and month(planimplementdate) = '3'
union all
select cs=count(*) from EM_InspectionPlanDistribution where year(planimplementdate)='" + year + @"' and month(planimplementdate) = '4'
union all
select cs=count(*) from EM_InspectionPlanDistribution where year(planimplementdate)='" + year + @"' and month(planimplementdate) = '5'
union all
select cs=count(*) from EM_InspectionPlanDistribution where year(planimplementdate)='" + year + @"' and month(planimplementdate) = '6'
union all
select cs=count(*) from EM_InspectionPlanDistribution where year(planimplementdate)='" + year + @"' and month(planimplementdate) = '7'
union all
select cs=count(*) from EM_InspectionPlanDistribution where year(planimplementdate)='" + year + @"' and month(planimplementdate) = '8'
union all
select cs=count(*) from EM_InspectionPlanDistribution where year(planimplementdate)='" + year + @"' and month(planimplementdate) = '9'
union all
select cs=count(*) from EM_InspectionPlanDistribution where year(planimplementdate)='" + year + @"' and month(planimplementdate) = '10'
union all
select cs=count(*) from EM_InspectionPlanDistribution where year(planimplementdate)='" + year + @"' and month(planimplementdate) = '11'
union all
select cs=count(*) from EM_InspectionPlanDistribution where year(planimplementdate)='" + year + @"' and month(planimplementdate) = '12'
) t");
       
            DataTable dt = Repository().FindTableBySql(strSql.ToString());
            
            return dt;
        }
    }
}