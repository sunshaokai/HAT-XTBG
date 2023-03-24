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
    public class HR_SeleDateBll : RepositoryFactory<HR_SeleDate>
    {
        public DataTable GetPageList()
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            string departId = ManageProvider.Provider.Current().DepartmentId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
           
                strSql.Append(@"select * from S_SelectionDate");
            return Repository().FindDataSetBySql(strSql.ToString()).Tables[0];
            //return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(),ref null);
        }

        
    }
}
