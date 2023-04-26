using System;
using System.Collections.Generic;
using System.Collections;
using System.Data;
using System.IO;
using System.Text;
using LeaRun.Utilities;
using System.Data.Common;
using LeaRun.Repository;

namespace LeaRun.Business.OA
{
    public class OA_WFTaskBll
    {
        
        #region 获取当前操作员的共享工作包括状态和标题
      

        /// <summary>
        /// 办公用品领用
        /// </summary>
        /// <param name="userNo"></param>
        /// <param name="fk_flow"></param>
        /// <returns></returns>
        public DataTable CCFlowCCListData()
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select * from wf_cclist where ccto= '" + ManageProvider.Provider.Current().Account + "'  order by rdt desc");
           
            DataTable ListData = DataFactory.Database().FindTableBySql(strSql.ToString());
            return ListData;
        }
        #endregion
    }
}
