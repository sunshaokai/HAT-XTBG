using LeaRun.Entity;
using LeaRun.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;

namespace LeaRun.Business
{
    public class EM_InspectionResultItemBll : RepositoryFactory<EM_InspectionResultItem>
    {
        public DataTable GridPageListJsonForInspectionResult(string keyword)
        {
            string strWhere = "";
            if (!string.IsNullOrEmpty(keyword))
            {
                strWhere = " AND   a.InspectionResultId  = '" + keyword + "'  ";
            }
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select  b.name as inspectionresultitemname,a.* from EM_InspectionResultItem as a
left join Base_SXZD as b on b.id=a.unqualifieditem   where 1=1 " + strWhere +
                          "  order by  b.name ");


            DataTable dt = Repository().FindTableBySql(strSql.ToString());

            return dt;
        }
    }
}
