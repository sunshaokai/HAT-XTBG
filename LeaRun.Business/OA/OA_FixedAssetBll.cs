//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using LeaRun.DataAccess;

namespace LeaRun.Business
{
    public class OA_FixedAssetBll : RepositoryFactory<OA_FixedAsset>
    {
        public DataTable GetPageList(string FlowID, string StartTime, string EndTime, string ParameterJson, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
           
            strSql.Append(@"select a.*,b.FullName as faconfirmdepartname,f.wfsta,f.oid,f.flowendnode,f.wfstate
,k.FK_Flow,k.FK_Node,k.FID,k.AtPara,k.FlowName,k.WorkID,ActionType=(select top 1 l.ActionType from ND" + FlowID + @"Track l where f.OID=l.WorkID order by rdt desc),c.realname from [dbo].[OA_FixedAsset] a
left join Base_Department b on a.FAConfirmDepartId = b.DepartmentId 
left join Base_User c on a.CreateUserId = c.userid
LEFT JOIN ND" + FlowID + "Rpt f  ON a.id = f.keyvalue " +
                            " left join WF_GenerWorkFlow k on f.oid = k.workid WHERE 1=1 and a.CreateUserId = '" + ManageProvider.Provider.Current().UserId + "' ");
            if (!string.IsNullOrEmpty(StartTime) && StartTime != "")
            {
                strSql.Append(@" AND FAConfirmDate>= '" + StartTime + "'");
            }
            if (!string.IsNullOrEmpty(EndTime) && EndTime != " 23:59:59")
            {
                strSql.Append(@" AND FAConfirmDate<= '" + EndTime + "'");
            }

            DataTable ListData = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }
        public DataTable GetPageListSelect(string ggxh, string zclb, string FlowID, string StartTime, string EndTime, string userid, string wzmc, string departid, string ParameterJson, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select a.*,b.FullName as faconfirmdepartname,f.wfsta,f.oid,f.flowendnode,f.wfstate
,k.FK_Flow,k.FK_Node,k.FID,k.AtPara,k.FlowName,k.WorkID,c.realname,i.FACName,m.Category,m.MaterialCount, m.SpecificationRequirements,m.UnitPrice,m.Money,m.Purpose  from [dbo].[OA_FixedAsset] a
left join Base_Department b on a.FAConfirmDepartId = b.DepartmentId 
left join OA_FixedAssetConfirm m on a.id=m.mainid
left join OA_FixedAssetCatalog i on m.MaterialName=i.Id
left join Base_User c on a.CreateUserId = c.userid
LEFT JOIN ND" + FlowID + "Rpt f  ON a.id = f.keyvalue " +
                            " left join WF_GenerWorkFlow k on f.oid = k.workid WHERE 1=1 ");
            if (!string.IsNullOrEmpty(StartTime) && StartTime != "")
            {
                strSql.Append(@" AND FAConfirmDate>= '" + StartTime + "'");
            }
            if (!string.IsNullOrEmpty(EndTime) && EndTime != " 23:59:59")
            {
                strSql.Append(@" AND FAConfirmDate<= '" + EndTime + "'");
            }
            if (!string.IsNullOrEmpty(userid))
            {
                strSql.Append(@" AND a.CreateUserId = '" + userid + "'");
            }
            if (!string.IsNullOrEmpty(wzmc))
            {
                strSql.Append(@" AND i.FACName like '%" + wzmc + "%'");
            }
            if (!string.IsNullOrEmpty(departid))
            {
                strSql.Append(@" AND a.FAConfirmDepartId = '" + departid + "'");
            }
            if (!string.IsNullOrEmpty(ggxh))
            {
                strSql.Append(@" AND m.SpecificationRequirements like '%" + ggxh + "%'");
            }
            if (!string.IsNullOrEmpty(zclb))
            {
                strSql.Append(@" AND m.Category = '" + zclb + "'");
            }
            DataTable ListData = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }
    }
}