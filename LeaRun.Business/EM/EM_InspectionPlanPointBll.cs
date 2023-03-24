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
    /// EM_InspectionPlanPoint[Ïû·ÀÑ²¼ì-Ñ²¼ì¼Æ»®Ñ²¼ìµã]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.06.23 16:44</date>
    /// </author>
    /// </summary>
    public class EM_InspectionPlanPointBll : RepositoryFactory<EM_InspectionPlanPoint>
    {
        public DataTable GetPageList(string keyword, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select a.id,b.inspectionpointname,
buildingname=(select buildname from Gis_build where b.buildingid=id), 
floorname=(select buildname from Gis_build where b.floorid=id) 
from EM_InspectionPlanPoint a
left join [dbo].[EM_InspectionPoint] b
on a.inspectionpointid = b.id where inspectionplanid='" + keyword + "'");

            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public bool DeleteByinspectionplanid(string inspectionplanid)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"delete from EM_InspectionPlanPoint  where inspectionplanid='" + inspectionplanid + "'");
            return Repository().ExecuteBySql(strSql)>0?true:false;
        }
    }


}