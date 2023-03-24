using LeaRun.Entity.MFG;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace LeaRun.Business.MFG
{
    public class OA_DeviceUserInfoBll : RepositoryFactory<OA_DeviceUserInfo>
    {
        public DataTable GetPageListxxx(string keywords, string jgd, ref JqGridParam jqgridparam)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(@"
		 select cc.*,bb.DeviceDesc from  OA_DeviceUserInfo  cc
		  LEFT  join  [10.2.50.27].[MYOA].[dbo].[T_Me_Device] bb on bb.sbbh = cc.device where 1=1 ");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(" AND CONVERT(varchar(10), lasttime,120) = '{0}'", keywords);
            }
            if (!string.IsNullOrEmpty(jgd))
            {
                sb.AppendFormat(" AND gdh = '{0}'", jgd);
            }


            sb.AppendFormat(" order by  cc.lasttime desc");

            DataTable List = DataFactory.Database().FindTableBySql(sb.ToString());
            List.Columns.Add("操作人", typeof(string));

            foreach (DataRow dr in List.Rows)
            {
                string sq = string.Format(" select RealName from Base_User where ControlCode ='{0}'   and State<>'已离职'", dr["controlcode"].ToString());

                DataTable xxx = DataFactory.Database().FindTableBySql(sq.ToString());
                if (xxx.Rows.Count > 0)
                {
                    dr["操作人"] = xxx.Rows[0][0].ToString();
                }





            }





            return List;
        }

    }
}
