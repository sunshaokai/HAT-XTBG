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
    /// EM_InspectionResult[消防巡检-巡检结果]
    /// </summary>
    public class EM_InspectionResultBll : RepositoryFactory<EM_InspectionResult>
    {
        /// <summary>
        /// 返回巡检单设备信息列表
        /// </summary>
        /// <param name="keyword">巡检单id</param>
        /// <returns></returns>
        public DataTable GridPageListJsonForEquipment(string keyword)
        {
            string strWhere = "";
            if (!string.IsNullOrEmpty(keyword))
            {
                strWhere = " AND ( a.inspectionplandistributionid  = '" + keyword + "') ";
            }
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select c.inspectionpointname,d.equipmentname, e.RealName  ,a.* from EM_InspectionResult as a
                            left join EM_InspectionPoint as c on c.id=a.inspectionpointid
                            left join EM_Equipment as d on d.id=a.equipmentid 
                            left join Base_User as e on e.UserId=a.userid   where 1=1 " + strWhere + 
                          "  order by  inspectionpointname ,equipmentname ");

          
           DataTable dt= Repository().FindTableBySql(strSql.ToString());

            return dt;
        }
        public DataTable GetPageList(string keyword, string StartTime, string EndTime, string school, string building, string floor, string userid, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select a.id,b.equipmentname,c.inspectionpointname,a.unqualifieditem unqualifieditemname,a.inspectiontime,e.RealName,'' as multimediaimage,
a.inspectionstate, a.isrectification from EM_InspectionResult a
left join EM_Equipment b on a.equipmentid = b.id
left join EM_InspectionPoint c on a.inspectionpointid = c.id
left join Base_User e on a.userid = e.UserId where 1=1");

            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND ( c.inspectionpointname like '%" + keyword + "%') ");
            }
            if (!string.IsNullOrEmpty(StartTime))
            {
                strSql.Append(@" AND a.inspectiontime>= '" + StartTime + "'");
            }
            if (!string.IsNullOrEmpty(EndTime))
            {
                strSql.Append(@" AND a.inspectiontime<= '" + EndTime + "'");
            }
            if (!string.IsNullOrEmpty(school) && school != "0" && school != "null")
            {
                strSql.Append(@" AND c.schoolid= '" + school + "'");
            }
            if (!string.IsNullOrEmpty(building) && building != "0" && building != "null")
            {
                strSql.Append(@" AND c.buildingid= '" + building + "'");
            }
            if (!string.IsNullOrEmpty(floor) && floor != "0" && floor != "null")
            {
                strSql.Append(@" AND c.floorid= '" + floor + "'");
            }
            //if (!string.IsNullOrEmpty(userid) && userid != "null")
            //{
            //    strSql.Append(@" AND a.userid= '" + userid + "'");
            //}
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable GetPageListtest()
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select c.inspectionpointname,b.equipmentname,a.unqualifieditem unqualifieditemname,a.inspectiontime,e.RealName,
xjzt=(case when a.inspectionstate='1' then '异常' 
	 when a.inspectionstate='0' then '正常' 
	 when a.inspectionstate='2' then '未检' end),iszg=(case when a.isrectification='0' then '无需整改' else '整改' end) from EM_InspectionResult a
left join EM_Equipment b on a.equipmentid = b.id
left join EM_InspectionPoint c on a.inspectionpointid = c.id
left join Base_User e on a.userid = e.UserId where 1=1 

order by  c.inspectionpointname");

            return Repository().FindTableBySql(strSql.ToString());
        }


        public DataTable GetPageListInspectionPoint(string keyword, string StartTime, string EndTime, string school, string building, string floor, string userid, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select a.inspectionpointname,a.inspectionpointaddress,c.RealName,ywtsbs=(select count(*) from EM_InspectionResult where inspectionstate <> '0' 
and inspectionpointid = a.id and userid = c.UserId ),
ywtjcx=(select sum(dbo.GetUnqualifiedItemCount(unqualifieditem,inspectionpointid)) from EM_InspectionResult where inspectionstate <> '0' 
and inspectionpointid = a.id and userid = c.UserId),
xjsj=(select min(inspectiontime) from EM_InspectionResult where inspectionstate <> '0' 
and inspectionpointid = a.id and userid = c.UserId) 
from EM_InspectionPoint a
left join EM_InspectionResult b on a.id = b.inspectionpointid 
left join Base_User c on b.userid = c.UserId where 1=1
");

            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND ( c.inspectionpointname like '%" + keyword + "%') ");
            }
            if (!string.IsNullOrEmpty(StartTime))
            {
                strSql.Append(@" AND b.inspectiontime>= '" + StartTime + "'");
            }
            if (!string.IsNullOrEmpty(EndTime))
            {
                strSql.Append(@" AND b.inspectiontime<= '" + EndTime + "'");
            }
            if (!string.IsNullOrEmpty(school) && school != "0" && school != "null")
            {
                strSql.Append(@" AND a.schoolid= '" + school + "'");
            }
            if (!string.IsNullOrEmpty(building) && building != "0" && building != "null")
            {
                strSql.Append(@" AND a.buildingid= '" + building + "'");
            }
            if (!string.IsNullOrEmpty(floor) && floor != "0" && floor != "null")
            {
                strSql.Append(@" AND a.floorid= '" + floor + "'");
            }
            if (!string.IsNullOrEmpty(userid) && userid != "null")
            {
                strSql.Append(@" AND b.userid= '" + userid + "'");
            }
            strSql.Append(@" group by a.id,inspectionpointname,inspectionpointaddress,c.UserId ,RealName");
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }


        public DataTable GetGisWebIndexAlarm(string keyword, string parentid, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select *,
wj =  (sbsl-zc-yc)
from (
select a.id,a.parentid,a.buildname,a.buildsort,sbsl=(select count(equipmentname) from [dbo].[EM_Equipment] where a.id=floorid),
zc = (select count(E.equipmentname) from EM_Equipment E,EM_InspectionResult B 
where E.id=B.equipmentid AND exists (select 1 from (select equipmentid,MAX(inspectiontime) data from EM_InspectionResult group by equipmentid) C 
where C.data=B.inspectiontime and C.equipmentid=B.equipmentid) and inspectionstate = '0' and E.floorid=a.id ),
yc =  (select count(E.equipmentname) from EM_Equipment E,EM_InspectionResult B 
where E.id=B.equipmentid AND exists (select 1 from (select equipmentid,MAX(inspectiontime) data from EM_InspectionResult group by equipmentid) C 
where C.data=B.inspectiontime and C.equipmentid=B.equipmentid) and inspectionstate = '1' and E.floorid=a.id )
from Gis_build a
WHERE a.buildtype='2' 
group by a.id,a.parentid,a.buildname,a.buildsort
) t
where 1=1
");

            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND ( t.equipmentname like '%" + keyword + "%') ");
            }
            if (!string.IsNullOrEmpty(parentid))
            {
                strSql.Append(@" AND parentid ='" + parentid + "' ");
            }

            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable GetInspectionResultByPlan(string inspectionplanid, string inspectionpointid)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select b.id, b.equipmentname,b.equipmentx,b.equipmenty ,a.inspectionstate,a.inspectiontime,a.unqualifieditem from EM_InspectionResult a
left join [dbo].[EM_Equipment] b on a.equipmentid = b.id
where a.inspectionplanid = '" + inspectionplanid + "' and a.inspectionpointid='" + inspectionpointid + "' order by inspectiontime ");

            return Repository().FindTableBySql(strSql.ToString());
        }

        public DataTable GetFpjhEquiment(string year, string month, string xjdid)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"
select a.id as fpjhid, a.distributionplanname,d.id as xjdid, d.inspectionpointname,d.pointx,d.pointy,e.id as lcid, e.buildname,
f.id as sbid, f.equipmentname,f.equipmentcategory, f.equipmentx as sbpointx,f.equipmenty as sbpointy from [dbo].[EM_InspectionPlanDistribution] a
left join [dbo].[EM_InspectionPlan] b on a.inspectionplanid=b.id
left join [dbo].[EM_InspectionPlanPoint] c on b.id=c.inspectionplanid
left join [dbo].[EM_InspectionPoint] d on c.inspectionpointid = d.id
left join [dbo].[Gis_build] e on d.floorid = e.id
left join [dbo].[EM_Equipment] f on d.id = f.inspectionpointid
where year(plancompletedate) =  '" + year + "' and month(planimplementdate)='" + month + "' AND d.id is not null and d.id='" + xjdid + "'");

            return Repository().FindTableBySql(strSql.ToString());
        }
    }
}