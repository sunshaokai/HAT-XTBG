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
   


    public class 设备状态Bll : RepositoryFactory<设备状态>
    {


        public DataTable GetPageList(string keywords, string monitorType, ref JqGridParam jqgridparam)
        {
            StringBuilder sb = new StringBuilder();
            if (monitorType == null)
            {
                sb.Append(@"select * from 设备状态 where 1=1");
            }
            else if (monitorType == "")
            {
                sb.Append(@"select * from 设备状态 where 1=1");
            }
            //else
            //    sb.Append(string.Format(@"select * from OA_Mpointmgt where MonitorType ='{0}'", monitorType));

            //if (!string.IsNullOrEmpty(keywords))
            //{
            //    sb.AppendFormat(@" and (PTname like '%{0}%' or PTIP like '%{0}%' or PTsize like '%{0}%' or XPoint like '%{0}%' or YPoint like '%{0}%' or PTColor like '%{0}%')", keywords);
            //}
            return DataFactory.Database().FindTableBySql(sb.ToString());
        }

    }











}
