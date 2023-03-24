//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2015
// Software Developers @ kyle.sun 2015
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Common;
using LeaRun.DataAccess;
using System;
using System.Reflection;
namespace LeaRun.Business
{
    /// <summary>
    /// 成本报表
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.02.14 10:36</date>
    /// </author>
    /// </summary>
    ///<param name="ptid">项目id</param>
    /// <returns>List<PM_CostAnalysisReport></returns>
    public class PM_CostAnalysisReportBll : RepositoryFactory<PM_CostAnalysisReport>
    {
        public List<PM_CostAnalysisReport> GetCostReport(string ptid)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"select a.ptid,a.picode,a.orderid,a.piid,a.piname,a.pibudget,a.level,a.isLeaf,a.parentid,b.ht,c.bg,d.js,e.fk,g.zf,h.sj
                            from PM_CostItem a 
                            left join (select sum(a.actualamount) as ht,a.piid from PM_ContracItem a,PM_ContractInformation b where b.ciid=a.ciid group by a.piid) b on b.piid=a.piid
                            left join (select sum(a.actualamount) as bg,a.piid from PM_ContracItem a,PM_htbg b where b.bgid=a.ciid group by a.piid) c on c.piid=a.piid
                            left join (select sum(a.actualamount) as js,a.piid from PM_ContracItem a,PM_htjs b where b.autoid=a.ciid group by a.piid) d on d.piid=a.piid
                            left join (select sum(a.actualamount) as fk,a.piid from PM_ContracItem a,PM_htfk b where b.fkid=a.ciid group by a.piid) e on e.piid=a.piid
                            left join (select sum(a.actualamount) as zf,a.piid from PM_ContracItem a,PM_htzf b where b.autoid=a.ciid group by a.piid) g on g.piid=a.piid 
                            left join (select sum(a.actualamount) as sj,a.piid from PM_ContracItem a,PM_htsj b where b.sjid=a.ciid group by a.piid) h on h.piid=a.piid 
                            where a.ptid=@ptid order by orderid");
            parameter.Add(DbFactory.CreateDbParameter("@ptid", ptid));
            //return Repository().FindListBySql(strSql.ToString(), parameter.ToArray());
            List<PM_CostAnalysisReport> ListData = Repository().FindListBySql(strSql.ToString(), parameter.ToArray());
            for (int i = 0; i < ListData.Count; i++)
            {
                string code = ListData[i].picode.ToString();
                if (code.Contains("."))
                {
                    ListData[i].isroot = "1";
                }
                else
                {
                    ListData[i].isroot = "0";
                }
            }
            foreach (PM_CostAnalysisReport entity in ListData)
            {

                entity.level = entity.picode.Split('.').Length - 1;
                entity.isLeaf = ListData.Count<PM_CostAnalysisReport>(t => t.picode.StartsWith(entity.picode + ".")) == 0 ? true : false;

                if (entity.level > 0)
                {
                    string parentcode = entity.picode.Substring(0, entity.picode.LastIndexOf("."));
                    entity.parentid = ListData.Find(t => t.picode == parentcode).piid;

                }
                else
                {
                    entity.parentid = "";
                }


            }
            foreach (PM_CostAnalysisReport entity in ListData)
            {
                //int count1 = ListData.Count<PM_CostAnalysisReport>(t => t.parentid == entity.piid);
                //int count2 = ListData.Count<PM_CostAnalysisReport>(t => t.parentid == entity.piid && t.isLeaf == true);
                //if (count1 > 0 && count1 == count2)
                //{
                //    //List<PM_CostAnalysisReport> entitysub = ListData.FindAll(t => t.parentid == entity.piid);
                //    //entity.ht = entitysub.Sum(t => t.ht);
                //    setJe(entity, ListData);
                //}
                if (entity.isLeaf == true)
                {
                    setJe(entity, ListData);
                }

            }
            return ListData;
        }
        /// <summary>
        /// 设置节点金额
        /// </summary>
        private void setJe(PM_CostAnalysisReport entity, List<PM_CostAnalysisReport> ListData)
        {
            List<PM_CostAnalysisReport> entitysub = ListData.FindAll(t => t.parentid == entity.piid);
            if (entitysub.Count > 0)
            {
                entity.ht = entitysub.Sum(t => t.ht);
                entity.sj = entitysub.Sum(t => t.sj);
                entity.js = entitysub.Sum(t => t.js);
                entity.fk = entitysub.Sum(t => t.fk);
                entity.sq = entitysub.Sum(t => t.sq);
                entity.zf = entitysub.Sum(t => t.zf);
                entity.bg = entitysub.Sum(t => t.bg);


            }
            

            entity.ht_bg = entity.ht + entity.bg;
            entity.ht_bg_pibudget = entity.ht_bg - entity.pibudget;
            entity.js_pibudget = entity.js - entity.pibudget;

            if (entity.parentid != "")
            {
                PM_CostAnalysisReport entityp = ListData.Find(t => t.piid == entity.parentid);
                setJe(entityp, ListData);
            }
        }


        /// <summary>
        /// 成本报表合同列表
        /// </summary>
        /// <param name="piid">科目id</param>
        /// <param name="jqgridparam">jqgridparam</param>
        /// <returns>DataTable</returns>
        public DataTable HTGetPageList(string piid, ref JqGridParam jqgridparam)
        {

            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT u.* ,d.pname as projectname,e.cname	as cjfname 
                            FROM PM_ContractInformation u
							LEFT JOIN PM_ProjecInfo d ON d.ptid = u.ptid
                            LEFT JOIN PM_CustomerInfo e ON e.cid = u.cjfid
                            inner join PM_ContracItem f on f.ciid = u.ciid                                                 
                            WHERE f.piid=@piid ");
            parameter.Add(DbFactory.CreateDbParameter("@piid", piid));
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

                /// <summary>
        /// 成本报表合同变更列表
        /// </summary>
        /// <param name="piid">科目id</param>
        /// <param name="jqgridparam">jqgridparam</param>
        /// <returns>DataTable</returns>
        public DataTable HTBGGetPageList(string piid, ref JqGridParam jqgridparam)
        {

            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT u.* ,d.pname as projectname,e.cname	as cjfname ,g.ygbgje,g.qrje,g.addtime,g.bgid
                            FROM PM_ContractInformation u
							LEFT JOIN PM_ProjecInfo d ON d.ptid = u.ptid
                            LEFT JOIN PM_CustomerInfo e ON e.cid = u.cjfid
                            inner join PM_ContracItem f on f.ciid = u.ciid                                               
                            inner join PM_htbg g on g.ciid = u.ciid                                                 
                            WHERE f.piid=@piid ");
            parameter.Add(DbFactory.CreateDbParameter("@piid", piid));
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

    }



}