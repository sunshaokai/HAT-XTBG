//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// EM_InspectionPoint[Ïû·ÀÑ²¼ì-Ñ²¼ìµã]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.06.23 16:44</date>
    /// </author>
    /// </summary>
    public class EM_InspectionPointBll : RepositoryFactory<EM_InspectionPoint>
    {
        public DataTable GetPageList(string keyword, string StartTime, string EndTime, string school, string building, string floor, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select a.id, a.inspectionpointname, a.inspectionpointaddress,inspectionpointdlname=(select name from Base_SXZD where a.inspectionpointdl = id),
inspectionpointxlname = (select name from Base_SXZD where a.inspectionpointxl = id),
schoolname = (select buildname from Gis_build where a.schoolid=id),
buildingname = (select buildname from Gis_build where a.buildingid=id), 
floorname = (select buildname from Gis_build where a.floorid=id)  from [dbo].[EM_InspectionPoint] a where 1=1   ");

            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND ( a.inspectionpointname like '%" + keyword + "%') ");
            }
            if (!string.IsNullOrEmpty(StartTime))
            {
                strSql.Append(@" AND a.createdate>= '" + StartTime + "'");
            }
            if (!string.IsNullOrEmpty(EndTime))
            {
                strSql.Append(@" AND a.createdate<= '" + EndTime + "'");
            }
            if (!string.IsNullOrEmpty(school))
            {
                strSql.Append(@" AND a.schoolid= '" + school + "'");
            }
            if (!string.IsNullOrEmpty(building))
            {
                strSql.Append(@" AND a.buildingid= '" + building + "'");
            }
            if (!string.IsNullOrEmpty(floor))
            {
                strSql.Append(@" AND a.floorid= '" + floor + "'");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable GetPageListPlan(string keyword, string StartTime, string EndTime, string school, string building, string floor, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select a.id, a.inspectionpointname, a.inspectionpointaddress,inspectionpointdlname=(select name from Base_SXZD where a.inspectionpointdl = id),
inspectionpointxlname = (select name from Base_SXZD where a.inspectionpointxl = id),
schoolname = (select buildname from Gis_build where a.schoolid=id),
buildingname = (select buildname from Gis_build where a.buildingid=id), 
floorname = (select buildname from Gis_build where a.floorid=id)  from [dbo].[EM_InspectionPoint] a where 1=1 ");

            //if (!string.IsNullOrEmpty(keyword))
            //{
            //    strSql.Append(@" AND id not in (select inspectionpointid from [dbo].[EM_InspectionPlanPoint] where inspectionplanid='" + keyword + "') ");
            //}
            //else
            //{
                strSql.Append(@" AND id not in (select inspectionpointid from [dbo].[EM_InspectionPlanPoint]  ) ");
            //}
            if (!string.IsNullOrEmpty(StartTime))
            {
                strSql.Append(@" AND a.createdate>= '" + StartTime + "'");
            }
            if (!string.IsNullOrEmpty(EndTime))
            {
                strSql.Append(@" AND a.createdate<= '" + EndTime + "'");
            }
            if (!string.IsNullOrEmpty(school))
            {
                strSql.Append(@" AND a.schoolid= '" + school + "'");
            }
            if (!string.IsNullOrEmpty(building))
            {
                strSql.Append(@" AND a.buildingid= '" + building + "'");
            }
            if (!string.IsNullOrEmpty(floor))
            {
                strSql.Append(@" AND a.floorid= '" + floor + "'");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

    }
}