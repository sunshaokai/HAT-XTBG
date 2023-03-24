//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2017
// Software Developers @ kyle.sun 2017
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Data.Common;
using System.Collections.Generic;
using System.Text;
using LeaRun.Entity.FileModule;
using LeaRun.Entity.OA;
using System;

namespace LeaRun.Business
{
    /// <summary>
    /// 代办事项
    /// <author>
    ///		<name>Kyle.Sun</name>
    ///		<date>2020-3-5 13:10:30</date>
    /// </author>
    /// </summary>
    public class Base_FlowDBBll : RepositoryFactory<Base_FlowDB>
    {
        public System.Data.DataTable GetPageListToo(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@" select * from (
 select *,datediff(HOUR,CONVERT(datetime,e_hs),
 CONVERT(datetime,GETDATE(),20)) xss,case when e_clzt is null  and e_czr is null  then '未处理' 
 when e_clzt is null and e_czr is not null then '处理中' else '已处理' end state  from Base_FlowDB ) t where 1=1 ");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" and e_name like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        /// <summary>
        /// 公共方法
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <param name="Userid"></param>
        /// <param name="Name"></param>
        /// <param name="sxnr"></param>
        /// <param name="Hret"></param>
        public void FlowDb(string KeyValue,string Userid,string Name,string sxnr,string Hret)
        {
            Base_FlowDB db = new Base_FlowDB();
            db.id = Guid.NewGuid().ToString();
            db.mainid = KeyValue;
            db.e_clrid = Userid;
            db.e_name = Name;
            db.e_sxlr = sxnr;
            db.e_hs = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            db.e_cllj = Hret;
            db.CreateDate = DateTime.Now;
            db.CreateUserId = ManageProvider.Provider.Current().UserId;
            db.CreateUserName = ManageProvider.Provider.Current().UserName;
            DataFactory.Database().Insert(db);
        }
    }
}