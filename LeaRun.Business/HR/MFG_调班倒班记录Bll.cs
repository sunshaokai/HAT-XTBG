using LeaRun.Entity.HR;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;

namespace LeaRun.Business.HR
{
    public class MFG_调班倒班记录Bll: RepositoryFactory<MFG_调班倒班记录>
    {
        public DataTable GetJsonList(string ppStartDate, string ppEndDate, string ppUserName, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select t.*,u.Gender as 性别,u.Mobile as 手机号码,u.UserType as 职位类型,u.Position as 职位名称,d.FullName as 部门名称 from MFG_调班倒班记录 t
inner join Base_User u on u.RealName = t.调班人员
inner join Base_Department d on d.DepartmentId = u.DepartmentId where 1=1");
            if (!string.IsNullOrEmpty(ppStartDate))
            {
                sb.Append(@" and 调班日期 >='" + ppStartDate + "'");
            }
            if (!string.IsNullOrEmpty(ppEndDate))
            {
                sb.Append(@" and 调班日期 <='" + ppEndDate + "'");
            }
            if (!string.IsNullOrEmpty(ppUserName))
            {
                sb.Append(@" and 调班人员 like '%" + ppUserName + "%'");
            }

            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}
