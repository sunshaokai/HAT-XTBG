//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2017
// Software Developers @ kyle.sun 2017
//=====================================================================================
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
namespace LeaRun.Business
{
    /// <summary>
    /// OA_XZSG[行政申购]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.11.02 08:35</date>
    /// </author>
    /// </summary>
    public class OA_XZSGBll : RepositoryFactory<OA_BGSG>
    {
        public DataTable GetPageList(string keywords, string starttime, string endtime, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"if NOT exists (select id from OA_XZSG where id in (select id from OA_BGSG))
INSERT INTO OA_XZSG
select * from OA_BGSG 
WHERE Lead=1  ");
            if (!string.IsNullOrEmpty(starttime) && starttime != "")
            {
                strSql.Append(@" AND applicationdate >= '" + starttime + "'");
            }
            if (!string.IsNullOrEmpty(endtime) && endtime != " 23:59:59")
            {
                strSql.Append(@" AND applicationdate <= '" + endtime + "'");
            }
            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND (applicationname like '%" + keywords + "%' )");
            }

            Repository().ExecuteBySql(strSql);
            strSql.Clear();
            strSql.Append(@"select * from OA_XZSG WHERE 1=1");
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable GetPageListNew(string keywords, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select * from OA_XZSG where (lead<>3 and lead <> 4) or lead is null");

            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND  wpfl like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public DataTable GetPageListNew1(string keywords, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select * from OA_XZSG where lead=3");

            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND  wpfl like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable GetPageList1(string keywords, string starttime, string endtime, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select * from OA_BGSG WHERE Lead=3 and urgency=0 and (scxzsgd<>3  or scxzsgd is null )");
            if (!string.IsNullOrEmpty(starttime) && starttime != "")
            {
                strSql.Append(@" AND applicationdate >= '" + starttime + "'");
            }
            if (!string.IsNullOrEmpty(endtime) && endtime != " 23:59:59")
            {
                strSql.Append(@" AND applicationdate <= '" + endtime + "'");
            }
            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND (applicationname like '%" + keywords + "%' )");
            }

            Repository().ExecuteBySql(strSql);
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public void SetCollect(string[] keyvalues, string odd, int allsum)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            //生成主表
            OA_XZSG oa_xzsg = new OA_XZSG();
            oa_xzsg.odd = odd;
            oa_xzsg.sum = allsum;
            oa_xzsg.lead = "0";
            oa_xzsg.Create();
            DataFactory.Database().Insert<OA_XZSG>(oa_xzsg);

            strSql.Append(@"
            insert into OA_XZSGCollect(id,mainid,cs,BudgetTypes,ItemName,spell,Description,Number,price,sum,unit,itemid)
            select  newid(),'" + oa_xzsg.id + @"',b.cs,b.BudgetTypes,b.ItemName,b.spell,b.Description,sum(b.Number) as sl, max(b.price) as dj,sum(b.sum) as zj,max(b.Unit) as unit,max(b.ItemId) as itemid from OA_bgsg a
            left join oa_bgsgconfirm b on a.id = b.mainid
            where  a.lead=3 and a.Urgency=0 and a.id in (" + stringArray2Strin(keyvalues) + @")
            group by b.cs,b.BudgetTypes,b.ItemName,b.spell,b.Description
            ");
            int successCount = DataFactory.Database().ExecuteBySql(strSql);

            for (int i = 0; i < keyvalues.Length; i++)
            {
                strSql.Clear();
                strSql.Append(@" update oa_bgsg set scxzsgd = 3 where id='" + keyvalues[i] + "'");
                DataFactory.Database().ExecuteBySql(strSql);
            }
        }

        public static string stringArray2Strin(string[] str)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < str.Length; i++)
            {
                sb.Append("'").Append(str[i]).Append("'").Append(",");
            }
            return sb.ToString().Substring(0, sb.Length - 1);
        }

        public void setKCB(OA_XZSGCollect oa_bgsgconfirm)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

   //         strSql.Append(@"
   //             insert into OA_KCB(id,ItemId,ItemName,spell,Description,BudgetTypes,cs,Number,Unit,price,CreateDate,CreateUserId,CreateUserName)
   //             values  ('" + CommonHelper.GetGuid + "','" + oa_bgsgconfirm.ItemId + "', '" + oa_bgsgconfirm.ItemName + "','" + oa_bgsgconfirm.spell + "','" + oa_bgsgconfirm.Description + "','" + oa_bgsgconfirm.BudgetTypes + "','" + oa_bgsgconfirm.cs + "','" + oa_bgsgconfirm.Number + "','" + oa_bgsgconfirm.Unit + "','" + oa_bgsgconfirm.price + "','" + DateTime.Now + "','" + ManageProvider.Provider.Current().UserId + "','" + ManageProvider.Provider.Current().UserName + "' )");
            strSql.Append(@"
                insert into OA_KCB(id,ItemId,ItemName,spell,Description,BudgetTypes,cs,Number,Unit,price,state,createDate,CreateUserId,CreateUserName)
                values  ('" + CommonHelper.GetGuid + "',");



            if (oa_bgsgconfirm.ItemId == null)
            {
                strSql.Append(@"null , ");
            }
            else
            {
                strSql.Append(@"'" + oa_bgsgconfirm.ItemId + "', ");
            }

            if (oa_bgsgconfirm.ItemName == null)
            {
                strSql.Append(@"null , ");
            }
            else
            {
                strSql.Append(@"'" + oa_bgsgconfirm.ItemName + "', ");
            }

            if (oa_bgsgconfirm.spell == null)
            {
                strSql.Append(@"null , ");
            }
            else
            {
                strSql.Append(@"'" + oa_bgsgconfirm.spell + "', ");
            }

            if (oa_bgsgconfirm.Description == null)
            {
                strSql.Append(@"null , ");
            }
            else
            {
                strSql.Append(@"'" + oa_bgsgconfirm.Description + "', ");
            }

            if (oa_bgsgconfirm.BudgetTypes == null)
            {
                strSql.Append(@"null , ");
            }
            else
            {
                strSql.Append(@"'" + oa_bgsgconfirm.BudgetTypes + "', ");
            }

            if (oa_bgsgconfirm.cs == null)
            {
                strSql.Append(@"null , ");
            }
            else
            {
                strSql.Append(@"'" + oa_bgsgconfirm.cs + "', ");
            }

            if (oa_bgsgconfirm.Number == null)
            {
                strSql.Append(@"null , ");
            }
            else
            {
                strSql.Append(@"'" + oa_bgsgconfirm.Number + "', ");
            }

            if (oa_bgsgconfirm.Unit == null)
            {
                strSql.Append(@"null , ");
            }
            else
            {
                strSql.Append(@"'" + oa_bgsgconfirm.Unit + "', ");
            }

            if (oa_bgsgconfirm.price == null)
            {
                strSql.Append(@"null , ");
            }
            else
            {
                strSql.Append(@"'" + oa_bgsgconfirm.price + "', ");
            }

            strSql.Append(@"'1','" + DateTime.Now + "','" + ManageProvider.Provider.Current().UserId + "','" + ManageProvider.Provider.Current().UserName + "' )");


            DataFactory.Database().ExecuteBySql(strSql);


        }

    }
}