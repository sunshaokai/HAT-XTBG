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
using System;


namespace LeaRun.Business
{
    /// <summary>
    /// OA_BGSG[行政申购]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.11.02 08:35</date>
    /// </author>
    /// </summary>
    public class OA_BGSGBll : RepositoryFactory<OA_BGSG>
    {
        public DataTable GetPageList(string keywords, string starttime, string endtime,string ckname ,ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"
  select a.id aid,b.id as bid,a.applicationdate,a.applicationname,a.needsection,a.costcenter,b.*,c.ckname,c.kwname,c.wpfl from OA_BGSGConfirm b   
  left join OA_BGSG a on a.id=b.mainid 
  left join OA_ZCFL c on b.itemid=c.id where 1=1  ");
            if (!string.IsNullOrEmpty(starttime) && starttime != "")
            {
                strSql.Append(@" AND a.applicationdate >= '" + starttime + "'");
            }
            if (!string.IsNullOrEmpty(endtime) && endtime != " 23:59:59")
            {
                strSql.Append(@" AND a.applicationdate <= '" + endtime + "'");
            }
            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND (a.applicationname like '%" + keywords + "%' or c.ckname like '%" + keywords + "%' or c.kwname like '%" + keywords + "%' or description like '%" + keywords + "%' or itemname like '%" + keywords + "%' )");
            }
            if (!string.IsNullOrEmpty(ckname) && ckname != "")
            {
                strSql.Append(@" AND c.ckname = '" + ckname + "'");
            }

            if (ManageProvider.Provider.Current().DepartmentName != "财务部" && ManageProvider.Provider.Current().DepartmentName != "智能战略后勤部" && ManageProvider.Provider.Current().DepartmentName != "库存管控")
            {
                strSql.Append(@" and a.createuserid='" + ManageProvider.Provider.Current().UserId + "'");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }


        public DataTable GetPageListNew(string keywords, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select * from OA_BGSG where (lead='0' or lead ='' or lead is null) and leadks <> 4 and leadks <> 3");

            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND  wpfl like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }


        public DataTable GetPageListKS(string keywords, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select * from OA_BGSG where lead=3 and (leadks  is null or leadks = '' or leadks=0) and Urgency=1");

            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND  wpfl like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable GetPageListFince(string keywords, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select * from OA_BGSG where lead=3 and leadks=3 and (leadfince is null or leadfince = '0') and Urgency=1");

            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND  wpfl like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable GetPageListConfirm(string keywords, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"select * from OA_BGSG where lead=3 and leadks=3 and leadfince=3 and Urgency=1");

            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND  wpfl like '%" + keywords + "%'");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public void setKCB(OA_BGSGConfirm oa_bgsgconfirm)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            //      strSql.Append(@"
            //          insert into OA_KCB(id,ItemId,ItemName,spell,Description,BudgetTypes,cs,Number,Unit,price,CreateDate,CreateUserId,CreateUserName)
            //          values  ('" + CommonHelper.GetGuid +"','" + oa_bgsgconfirm .ItemId+ "', '" + oa_bgsgconfirm.ItemName + "','" + oa_bgsgconfirm.spell + "','" + oa_bgsgconfirm.Description + "','" + oa_bgsgconfirm.BudgetTypes + "','" + oa_bgsgconfirm.cs + "','" + oa_bgsgconfirm.Number + "','" + oa_bgsgconfirm.Unit + "','" + oa_bgsgconfirm.price + "','" + DateTime.Now + "','"+ ManageProvider.Provider.Current().UserId + "','" + ManageProvider.Provider.Current().UserName + "' )");

            strSql.Append(@"
                insert into OA_KCB(id,ItemId,ItemName,spell,Description,BudgetTypes,cs,Number,Unit,price,state,CreateDate,CreateUserId,CreateUserName)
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
            strSql.Append(@"'" + oa_bgsgconfirm.Number + "', ");

            if (oa_bgsgconfirm.Unit == null)
            {
                strSql.Append(@"null , ");
            }
            else
            {
                strSql.Append(@"'" + oa_bgsgconfirm.Unit + "', ");
            }
            strSql.Append(@"'" + oa_bgsgconfirm.price + "', ");
            strSql.Append(@"'1','" + DateTime.Now + "','" + ManageProvider.Provider.Current().UserId + "','" + ManageProvider.Provider.Current().UserName + "' )");

            DataFactory.Database().ExecuteBySql(strSql);
        }
    }
}