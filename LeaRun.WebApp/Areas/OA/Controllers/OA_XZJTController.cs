using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Web.Mvc;
using LeaRun.DataAccess;
using System.Data.Common;
using System.Text;



namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_PMCSCPG[OA_PMCSCPG]控制器
    /// </summary>
    public class OA_XZJTController : PublicController<OA_XZJT>
    {
        OA_XZJTBll OA_XZJTBll = new OA_XZJTBll();
        public ActionResult GridPageJsonNew(string keywords, string ids, string gxs, string time, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_XZJTBll.GetPMCData(keywords, ids, gxs, ref jqgridparam);
                TimerTasks sk = new TimerTasks();
                for (int i = 0; i < ListData.Rows.Count; i++)
                {
                    ListData.Rows[i]["sbsy"] = sk.SCJHEamilSCLH(ListData.Rows[i]["sbbh"].ToString(), time);
                }
                var JsonData = new
                {
                    total = jqgridparam.total,
                    page = jqgridparam.page,
                    records = jqgridparam.records,
                    costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData,
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }

        public ActionResult GridPageJsonNewST(string keywords, string ids, string gxs, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_XZJTBll.GetPMCData(keywords, ids, gxs, ref jqgridparam);
                TimerTasks sk = new TimerTasks();

                var JsonData = new
                {
                    total = jqgridparam.total,
                    page = jqgridparam.page,
                    records = jqgridparam.records,
                    costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData,
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }

        public ActionResult GridPageJsonNewAD(string keywords, string gx, string cpxh,string gdh, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_XZJTBll.GetPMCDataAD(keywords, gx, cpxh,gdh, ref jqgridparam);
                TimerTasks sk = new TimerTasks();

                var JsonData = new
                {
                    total = jqgridparam.total,
                    page = jqgridparam.page,
                    records = jqgridparam.records,
                    costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData,
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }

        public ActionResult GridPageJsonNewTo(string keywords, string ids, string gxs, JqGridParam jqgridparam)
        {
            try
            {
                string sql = string.Format(@"insert into 流程优先级表
select * from (		SELECT DISTINCT          ins.ITEM8 value,ins.Item10 khdh,ins.Item13 bjm, ins.ITEM43 sl,ins.item7 as sqr,ins.ITEM9 as sqrq,   
			           ins.ITEM8 + '-' + CONVERT(VARCHAR(12), CAST(ins.item9 AS DATE), 101) [text],          ins.ITEM9,ins.ITEM14,isnull(ins.ITEM144,0) ITEM144 ,ins.InsID     FROM    [10.2.50.27].Flowprod.dbo.Task task   
					           INNER JOIN [10.2.50.27].Flowprod.dbo.Task tRoot ON tRoot.TskID = task.RootID                                   AND (tRoot.[State] = 'running')        
							    INNER JOIN [10.2.50.27].Flowprod.dbo.Task_ArtIns art ON art.TskID = task.TskID          INNER JOIN [10.2.50.27].Flowprod.dbo.ART00291456108776998_Ins ins ON ins.InsID = art.InsID  AND ins.ITEM8 <> '' 
		 WHERE 1=1  AND DATEDIFF(day,CAST('2017-09-01 00:00:00' AS DATE),DATEADD(S, CAST(tRoot.StartTime AS BIGINT) / 1000 + 8 * 3600, '1970-01-01 00:00:00')) >= 0  AND DATEDIFF(day,DATEADD(S, CAST(tRoot.StartTime AS BIGINT) / 1000 + 8 * 3600,
		  '1970-01-01 00:00:00'),CAST('2023/5/10 15:49:23' AS DATE)) >= 0 
		  ) t  where insid not in(select insid from 流程优先级表)");
                DataFactory.Database().FindTableBySql(sql);
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_XZJTBll.GetPMCDataTo(keywords, ids, gxs, ref jqgridparam);
                var JsonData = new
                {
                    total = jqgridparam.total,
                    page = jqgridparam.page,
                    records = jqgridparam.records,
                    costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData,
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }
    }
}