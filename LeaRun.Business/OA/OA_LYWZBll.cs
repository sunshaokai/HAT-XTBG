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
    public class OA_LYWZBll : RepositoryFactory<OA_LYWZ>
    {
        public DataTable GetPageList(string keywords, string starttime, string endtime,string ckname, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"  select a.ApplicationName,a.ApplicationDate,a.needsection,a.CostCenter,a.Cause,a.经手人,b.*,c.ckname,c.kwname,c.wpfl from OA_LYWZSon b  
  left join OA_LYWZ a on a.id=b.mainid 
  left join OA_ZCFL c on b.itemid=c.id where 1=1
 ");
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
                strSql.Append(@" AND (a.applicationname like '%" + keywords + "%' or c.ckname like '%"+keywords+ "%' or c.kwname like '%"+keywords+ "%' or itemname like '%" + keywords + "%' or description like '%" + keywords + "%' )");
            }
            if (!string.IsNullOrEmpty(ckname) && ckname != "")
            {
                strSql.Append(@" AND c.ckname like '%" + ckname + "%'");
            }

            if (ManageProvider.Provider.Current().DepartmentName!= "财务部"&& ManageProvider.Provider.Current().DepartmentName != "智能战略后勤部" && ManageProvider.Provider.Current().DepartmentName != "库存管控")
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

            strSql.Append(@"select * from OA_LYWZ where (lead='0' or lead ='' or lead is null) and leadks <> 4 and leadks <> 3");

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

            strSql.Append(@"select * from OA_LYWZ where lead=3 and (leadks  is null or leadks = '' or leadks=0) ");

            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND  ItemName like '%" + keywords + "%'");
            }

            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable GetPageListKC(string keywords,string ckname, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"  select ItemId,ItemName,BudgetTypes,cs,number,price,CreateDate,ckname,kwname,wpfl,aqkc,(case when number<aqkc then 0 else 1 end) cy from (
  select itemid,itemname,budgettypes,b.cs,
 ((select isnull(sum(number),0) from OA_BGSGConfirm where itemid=b.itemid)-
 (select ISNULL(sum(number),0)  from OA_LYWZSon where itemid=b.itemid)+(select ISNULL(sum( isnull(CONVERT(int, ghsl),0)),0) from OA_LYWZSon where itemid=b.itemid)- isnull((  select h.bfsl from OA_LYWZSon g
  left join Base_Lywz h on g.mainid=h.bid where state='1'and  g.itemid=b.itemid ),0)  ) as number,
 price,max(b.CreateDate) as CreateDate ,c.ckname,c.kwname,c.wpfl,c.aqkc
 from OA_BGSGConfirm b   left join OA_ZCFL c on b.itemid=c.id 
  group by b.ItemId,b.itemname,budgettypes,b.cs,price,c.ckname,c.kwname,c.wpfl,c.aqkc ) t where 1=1
 ");
            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND  itemname like '%" + keywords + "%'");
            }
            if (!string.IsNullOrEmpty(ckname))
            {
                strSql.Append(@" AND  ckname like '%" + ckname + "%'");
            }
          //  strSql.Append(@" group by b.ItemId,b.itemname,b.spell,description,budgettypes,b.cs,unit,price,c.ckname,c.kwname,c.wpfl,c.aqkc");

            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public String GetSon(OA_LYWZSon ls)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

           strSql.Append(@"select ((select isnull(sum(number),0) from OA_KCB where state=1 and ItemId='" + ls.ItemId + "')-(select isnull(sum(number),0) from OA_KCB where state=0 and ItemId='" + ls.ItemId + "'))-"+ls.Number+" as number from oa_kcb where ItemId='" + ls.ItemId+"'");

            List<OA_KCB> son=DataFactory.Database().FindListBySql<OA_KCB>(strSql.ToString());

            foreach (OA_KCB ss in son)
            {
                if (ss.Number<0)
                {
                    return "error";
                }else if (ss.Number > 0)
                {
                    return "success";
                }

            }
            return "success";

        }

        public void SetLeadState(String ls)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"update oa_lywz set Lead=0,leaduserid=NULL where id='"+ls+"'");

            DataFactory.Database().ExecuteBySql(strSql);
        }


        public void InsertSon(OA_LYWZSon ls)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"  insert into oa_kcb(id,itemid,ItemName,spell,Description,BudgetTypes,cs,Number,Unit,price,state,createdate,createuserid,createUsername) 
  select newid(),itemid,itemName,spell,Description,BudgetTypes,cs,Number,Unit,price,0  as state,'" + DateTime.Now + "' as  createdate,'" + ManageProvider.Provider.Current().UserId + "' as createuserid,'" + ManageProvider.Provider.Current().UserName + "' as createUsername from OA_LYWZSon where id='" + ls.id+"'");

            DataFactory.Database().ExecuteBySql(strSql);

        }

    }
}