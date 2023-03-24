using LeaRun.Business;
using LeaRun.Business.MFG;
using LeaRun.Entity.MFG;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.MFG.Controllers
{
    public class SBwrongController : PublicController<OA_PMCSCPGToWrongto>
    {
        //
        // GET: /MFG/SBwrong/
        OA_PMCSCPGToWrongtoBll bll = new OA_PMCSCPGToWrongtoBll();


        public ActionResult SbIndex()
        {
            return View();
        }
        public ActionResult Form1()
        {
            return View();
        }
        public ActionResult FormAdd()
        {
            return View();
        }
        public ActionResult SetModuleId(string ModuleId, string ModuleName)
        {
            string _ModuleId = DESEncrypt.Encrypt(ModuleId);
            CookieHelper.WriteCookie("ModuleId", _ModuleId);
            if (!string.IsNullOrEmpty(ModuleName))
            {
                Base_SysLogBll.Instance.WriteLog(ModuleId, OperationType.Visit, "1", ModuleName);
            }
            return Content(_ModuleId);
        }
        public ActionResult FinIndex()
        {
            SetModuleId("ebf38078-b624-44e1-9856-a88845e40914", "");
            return View();
        }
        public ActionResult GridPageJsonNew(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetPageList(keywords, ref jqgridparam);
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
                return Content(new JsonMessage { Success = false, Code = "-1", Message = ex.ToString() }.ToString());
            }
        }

        public ActionResult GridPageJsonNewST(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetPageListSt(keywords, ref jqgridparam);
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
                return Content(new JsonMessage { Success = false, Code = "-1", Message = ex.ToString() }.ToString());
            }
        }

        /// <summary>
        /// 取消处理
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <param name="ParentId"></param>
        /// <param name="DeleteMark"></param>
        /// <returns></returns>
        public virtual ActionResult inhandle(string KeyValue)
        {
            string[] array = KeyValue.Split(',');
            try
            {
                var Message = "处理失败。";
                int IsOk = 0;

                //string sq = string.Format("UPDATE OA_PMCSCPGToWrongto SET state = 0, clbz = null WHERE id = '{0}'",KeyValue);


                DataFactory.Database().ExecuteBySql(new StringBuilder(string.Format(@"UPDATE OA_PMCSCPGToWrongto SET state = 0,  clbz = null WHERE id = '{0}'   ", KeyValue)));


                WriteLog(IsOk, array, Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                WriteLog(-1, array, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }



        public ActionResult DownloadProductionOrderNumberExcel(string keywords)
        {
            Dictionary<int[], string> intDic = new Dictionary<int[], string>();
            Dictionary<int[], DataTable> stringDic = new Dictionary<int[], DataTable>();

            StringBuilder sb = new StringBuilder();
            sb.Append(@"  select pr.wrong as 错误类型 ,pr.starttime as 开始时间,pr.stoptime  as 结束时间,  '' as 耗时,pr. worker as 机台号,
pm.devicedesc as 机台名称,'' gdh,'' jm,'' lph,'' sbr , ''xcr from  OA_PMCSCPGToWrongto  pr
inner join [10.2.50.27].[MYOA].[dbo].[T_Me_Device] pm on pm.sbbh = pr.worker
  where pr. worker<>''  and pr.wrong='调机调试' ORDER BY  开始时间 desc");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(" AND savetime = '{0}'", keywords);
            }
            DataTable List = DataFactory.Database().FindTableBySql(sb.ToString());

            foreach (DataRow dr in List.Rows)
            {
                if (dr["开始时间"].ToString() != "" && dr["结束时间"].ToString() != "")
                {
                    DateTime t1 = DateTime.Parse(dr["开始时间"].ToString());
                    DateTime t2 = DateTime.Parse(dr["结束时间"].ToString());
                    TimeSpan t3 = t2.Subtract(t1);
                    string time = t3.TotalMinutes.ToString("0.00");
                    dr["耗时"] = time;
                    string ert = string.Format(@"select top 1 工单号,产品型号,料盘号,经手人,登记时间 from PMC_WIP进出登记记录 a 
			left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID  where 设备编号='{1}'
			and 登记时间<='{0}' order by 登记时间 desc", dr["结束时间"].ToString(), dr["机台号"].ToString());
                    DataTable sdts = DataFactory.Database().FindTableBySql(ert);
                    dr["xcr"] = sdts.Rows[0]["经手人"].ToString();
                }
                string tsql = string.Format(@"select top 1 工单号,产品型号,料盘号,经手人,登记时间 from PMC_WIP进出登记记录 a 
			left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID  where 设备编号='{1}'
			and 登记时间<='{0}' order by 登记时间 desc", dr["开始时间"].ToString(), dr["机台号"].ToString());
                DataTable dts = DataFactory.Database().FindTableBySql(tsql);
                dr["gdh"] = dts.Rows[0]["工单号"].ToString();
                dr["jm"] = dts.Rows[0]["产品型号"].ToString();
                dr["lph"] = dts.Rows[0]["料盘号"].ToString();
                dr["sbr"] = dts.Rows[0]["经手人"].ToString();
            }


            try
            {
                string name = "调机调试表格" + DateTime.Now.ToString("yyyyMMddmmss");
                stringDic.Add(new int[] { 1, 0 }, List);


                //读取本地模板并复制一份到客户端下载路径
                FileInfo newFileInfo = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\调机调试模板.xls");
                string downFileNewPath = @"~\Resource\Document\PMC\" + name + @".xls";
                string absoluteFileName = AppDomain.CurrentDomain.BaseDirectory + @"\Resource\Document\PMC\" + name + @".xls";
                newFileInfo.CopyTo(absoluteFileName, true);
                //DeriveExcel.DataToExcel(absoluteFileName, stringDic, null);
                DeriveExcel.DataToExcelAutoSheet(absoluteFileName, "Sheet1", null, stringDic);
                //使用流向前端响应
                FileStream fs = new FileStream(absoluteFileName, FileMode.Open);
                return File(fs, "application/vnd.ms-excel", Url.Encode(name + ".xls"));
            }
            catch (Exception )
            {
                throw;
            }

        }




    }





}
