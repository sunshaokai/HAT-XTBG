using LeaRun.Entity.PMC;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;

namespace LeaRun.Business.PMC
{
    public class PMC_LightListBll : RepositoryFactory<PMC_LightList>
    {

        public DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            string nas = "  ";
            if (keywords != "")
            {
                nas = "and nr like '%" + keywords + "%'";
            }
            strSql.AppendFormat(@"select * from PMC_LightList where 1=1 ", nas);
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }


    }
}
