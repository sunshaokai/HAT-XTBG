//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2017
// Software Developers @ kyle.sun 2017
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// OA_ZCFL[资产分类]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.10.31 14:19</date>
    /// </author>
    /// </summary>
    public class OA_ZCFLBll : RepositoryFactory<OA_ZCFL>
    {
        public DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select * from OA_ZCFL where (lead='0' or lead ='' or lead is null)");
            
            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND  wpfl like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public DataTable GetPageListNew(string keywords, string ckname,string kwname,string wpfl, string cs, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select * from OA_ZCFL where 1=1");
            if (!string.IsNullOrEmpty(ckname))
            {
                strSql.Append(@" AND  ckname = '" + ckname + "'");
            }
            if (!string.IsNullOrEmpty(kwname) && kwname != "undefined")
            {
                strSql.Append(@" AND  kwname = '" + kwname + "'");
            }
            if (!string.IsNullOrEmpty(wpfl))
            {
                strSql.Append(@" AND  wpfl = '" + wpfl + "'");
            }
            if (!string.IsNullOrEmpty(cs) && cs != "undefined")
            {
                strSql.Append(@" AND  cs = '" + cs + "'");
            }
            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND  (wpmc like '%"+keywords+ "%' or spell like  '%" + keywords + "%')");
            }
            //if (!ManageProvider.Provider.Current().IsSystem)
            //{
            //    strSql.Append(@" and createuserid='" + ManageProvider.Provider.Current().UserId + "'");
            //}
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable GetPageListNewConfirm(string keywords,string wpfl, string cs, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select * from OA_ZCFL where 1=1 ");
            if (!string.IsNullOrEmpty(wpfl))
            {
                strSql.Append(@" AND  wpfl = '" + wpfl + "'");
            }
           
            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND  (wpmc like '%" + keywords + "%' or ggxh like '%"+keywords+"%')");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable GetPageListNewConfirm1(string keywords, string wpfl, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();


            strSql.Append(@"select ItemId,Itemname,budgettypes,description,spell,cs,unit,price,
(select isnull(sum(number),0) from OA_BGSGConfirm  where ItemId=e.ItemId ) as rk,
(select isnull(sum(number),0) from OA_LYWZSon where ItemId=e.ItemId  ) as ck,
((select isnull(sum(number),0) from OA_BGSGConfirm where ItemId=e.ItemId )-
(select isnull(sum(number),0) from OA_LYWZSon where ItemId=e.ItemId ))as sy 
from OA_BGSGConfirm e where
(select isnull(sum(number), 0) from OA_BGSGConfirm where ItemId=e.ItemId )
- (select isnull(sum(number), 0) from OA_LYWZSon where ItemId=e.ItemId ) > 0
");

            if (!string.IsNullOrEmpty(wpfl))
            {
                strSql.Append(@"  AND  budgettypes = '" + wpfl + "'");
            }
          
            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND  (Itemname like '%" + keywords + "%' or description like '%" + keywords + "%')");
            }

            strSql.Append(@" group by ItemId,itemname,BudgetTypes,Description,spell,cs,Unit,price");

            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable GetPageListPass(string keywords, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select * from OA_ZCFL where 1=1 ");

            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND  wpfl like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable GetPageListPass1(string keywords, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            DataTable kcb=Repository().FindTableBySql(@"select ItemId,Itemname,budgettypes,description,spell,cs,unit,price,
(select isnull(sum(number),0) from OA_BGSGConfirm  where ItemId=e.ItemId ) as rk,
(select isnull(sum(number),0) from OA_LYWZSon where ItemId=e.ItemId  ) as ck,
((select isnull(sum(number),0) from OA_BGSGConfirm where ItemId=e.ItemId )-
(select isnull(sum(number),0) from OA_LYWZSon where ItemId=e.ItemId ))as sy 
from OA_BGSGConfirm e where
(select isnull(sum(number), 0) from OA_BGSGConfirm where ItemId=e.ItemId )
- (select isnull(sum(number), 0) from OA_LYWZSon where ItemId=e.ItemId ) > 0
group by ItemId,itemname,BudgetTypes,Description,spell,cs,Unit,price");

            //        strSql.Append(@"
            //select id,ItemId,Itemname,budgettypes,description,spell,cs,unit,price,(select isnull(sum(number),0) from oa_kcb  where state=1 and id=e.id ) as rk,(select isnull(sum(number),0) from OA_KCB where state=0 and id=e.id  ) as ck,((select isnull(sum(number),0) from oa_kcb where state=1 and id=e.id )-(select isnull(sum(number),0) from OA_KCB where state=0 and id=e.id ))as sy from OA_KCB e
            //where (select isnull(sum(number),0) from oa_kcb where state=1)-(select isnull(sum(number),0) from oa_kcb where state=0)>0
            //group by ItemId,id,itemname,BudgetTypes,Description,spell,cs,Unit,price
            //        ");
            return kcb;
        }

    }
}