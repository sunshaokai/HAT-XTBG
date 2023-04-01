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
    /// EM_Equipment[消防巡检-设备表]
    /// </summary>
    public class EM_EquipmentBll : RepositoryFactory<EM_Equipment>
    {
        public DataTable GetPageList(string keyword, string StartTime, string EndTime, string xjdid, string floorid, string xjdsb, string xjdname, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select a.*,equipmentcategoriesname=(select name from Base_SXZD where a.equipmentcategories=id),
equipmentcategoryname=(select name from Base_SXZD where a.equipmentcategory=id),
b.inspectionpointname 
from [dbo].[EM_Equipment] a left join EM_InspectionPoint b on a.inspectionpointid=b.id where 1=1");

            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND ( a.equipmentname like '%" + keyword + "%') ");
            }
            if (!string.IsNullOrEmpty(xjdname))
            {
                //设备点名称
                strSql.Append(@" AND ( b.inspectionpointname  like '%" + xjdname + "%') ");
            }
            if (!string.IsNullOrEmpty(StartTime))
            {
                strSql.Append(@" AND a.createdate>= '" + StartTime + "'");
            }
            if (!string.IsNullOrEmpty(EndTime))
            {
                strSql.Append(@" AND a.createdate<= '" + EndTime + "'");
            }
            if (!string.IsNullOrEmpty(xjdid))
            {
                //设备点id
                strSql.Append(@" AND a.inspectionpointid= '" + xjdid + "'");
            }
            if (!string.IsNullOrEmpty(floorid))
            {
                //楼层
                strSql.Append(@" AND a.floorid= '" + floorid + "'");
            }
            if (!string.IsNullOrEmpty(xjdsb))
            {
                strSql.Append(@" AND a.inspectionpointid = ''");
            }

            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable GetPageList(string keyword, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select id,equipmentname,place,maturitydate,dqdate=( DATEDIFF(dd,getDate(), maturitydate)) from [dbo].[EM_Equipment] a where GETDATE() > dateadd(month,-cast(isnull(earlywarning,0) as int),maturitydate)");

            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND ( a.equipmentname like '%" + keyword + "%') ");
            }

            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable GetEquipmentCataoryReport(string equipmentcategories, string equipmentcategory)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select equipmentcategoriesname=(select name from Base_SXZD where a.equipmentcategories=id), 
equipmentcategory=(select name from Base_SXZD where a.equipmentcategory=id),
equipmentname,
inspectionpointname = (select inspectionpointname from EM_InspectionPoint where a.inspectionpointid=id),
maturitydate,dqdate=( DATEDIFF(dd,getDate(), maturitydate)) from EM_Equipment a where 1=1
");

            if (!string.IsNullOrEmpty(equipmentcategories))
            {
                strSql.Append(@" AND  a.equipmentcategories ='" + equipmentcategories + "' ");
            }
            if (!string.IsNullOrEmpty(equipmentcategory))
            {
                strSql.Append(@" AND  a.equipmentcategory ='" + equipmentcategory + "' ");
            }
            strSql.Append(@"group by equipmentcategories, equipmentcategory,equipmentname,maturitydate,inspectionpointid");

            return Repository().FindTableBySql(strSql.ToString());
        }

        public DataTable GetEquipmentJzReport(string schoolid, string buildingid, string floorid)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select schoolname=(select buildname from Gis_build where a.schoolid=id), buildname=(select buildname from Gis_build where a.buildingid=id), 
floorname=(select buildname from Gis_build where a.floorid=id), 
equipmentname,
inspectionpointname = (select inspectionpointname from EM_InspectionPoint where a.inspectionpointid=id),
maturitydate,dqdate=( DATEDIFF(dd,getDate(), maturitydate)) from EM_Equipment a where 1=1
");

            if (!string.IsNullOrEmpty(schoolid))
            {
                strSql.Append(@" AND  a.schoolid ='" + schoolid + "' ");
            }
            if (!string.IsNullOrEmpty(buildingid))
            {
                strSql.Append(@" AND  a.buildingid ='" + buildingid + "' ");
            }
            if (!string.IsNullOrEmpty(floorid))
            {
                strSql.Append(@" AND  a.floorid ='" + floorid + "' ");
            }
            strSql.Append(@"group by schoolid, buildingid, floorid,equipmentname,maturitydate,inspectionpointid order by buildingid,floorid");

            return Repository().FindTableBySql(strSql.ToString());
        }

        public DataTable GetPageListGlys(string sbbh, string year, string month, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select * from devGlys where 1=1 ");
            if (!string.IsNullOrEmpty(sbbh))
            {
                strSql.Append(@" AND sbbh = '" + sbbh + "'");
            }
            if (!string.IsNullOrEmpty(year))
            {
                strSql.Append(@" AND year(rq)= '" + year + "'");
            }
            if (!string.IsNullOrEmpty(month))
            {
                strSql.Append(@" AND month(rq)= '" + month + "'");
            }
            
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}