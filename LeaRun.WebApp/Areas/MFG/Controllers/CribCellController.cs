using LeaRun.Business.MFG;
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
    public class CribCellController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult GridPageJsonNew(string keywords, JqGridParam jqgridparam)
        {
            T_Crib_CellBll bll = new T_Crib_CellBll();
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

        public ActionResult GridPageJsonNewTo(string keywords, JqGridParam jqgridparam)
        {
            T_Crib_ToolBll cbll = new T_Crib_ToolBll();
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = cbll.GetPageList(keywords, ref jqgridparam);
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

        public ActionResult ExportExcel()
        {
            //获取数据源
            string mmSQL = string.Format(@"
select distinct cc.CellFormat,t.ToolCode,t.TheoryTime,pc.szdid,pc.partnumber,pc.processingnumber,pc.saleno,pc.processname,pc.name,pc.worknumber,pc.shift,pc.machineplatform,pc.devicename,cs.转速,cs.进给r,cs.进给main,切深ap,

pc.currentyield
,
(
select isnull(
			 (select sum(CONVERT(DECIMAL(5,2), DATEDIFF(SECOND,c.starttime,isnull(c.endtime,DATEADD(hh,8,c.starttime)))/3600.0)) from OA_PMCSCPGTo c where a.id=c.mainid),0) as ssjhs
                         from OA_PMCSCPG a  left join OA_ABCBaiCitime f on a.Shift = f.Shift  
            			 where a.id = br.pgdhid
						 ) as 总耗时, 设备调试开始,设备调试结束,故障停机开始,故障停机结束,设备维护开始,设备维护结束,新品调试开始,新品调试结束,切换工单计划开始,切换工单计划结束,切换工单人员开始,切换工单人员结束,质量问题开始,质量问题结束,工艺问题开始,工艺问题结束,刀具工装损坏开始,刀具工装损坏结束,请假开始,请假结束
 from [10.2.50.27].[MYOA].[dbo].[T_Crib_Tool] t
inner join [10.2.50.27].[MYOA].[dbo].[T_Crib_Tool_Borrow] br on br.ToolId = t.ID
inner join [10.2.50.27].[MYOA].[dbo].[T_Crib_Cell] cc on cc.ID = t.CellId 
inner join OA_PMCSCPG pc on pc.id = br.pgdhid
left join [10.2.50.27].[MYOA].[dbo].[T_Me_ProcessingData] cs on cs.MeCode = pc.Partnumber
left join (
select mainid,
MAX(case wrong when '设备调试' then ISNULL(CONVERT(varchar(50),DATEPART(HH,starttime))+':'+CONVERT(varchar(50),DATEPART(MI,starttime)),'') else '' end) as 设备调试开始,
MAX(case wrong when '设备调试' then ISNULL(CONVERT(varchar(50),DATEPART(HH,stoptime))+':'+CONVERT(varchar(50),DATEPART(MI,stoptime)),'') else '' end) as 设备调试结束,
MAX(case wrong when '故障停机' then ISNULL(CONVERT(varchar(50),DATEPART(HH,starttime))+':'+CONVERT(varchar(50),DATEPART(MI,starttime)),'') else '' end) as 故障停机开始,
MAX(case wrong when '故障停机' then ISNULL(CONVERT(varchar(50),DATEPART(HH,stoptime))+':'+CONVERT(varchar(50),DATEPART(MI,stoptime)),'') else '' end) as 故障停机结束,
MAX(case wrong when '设备维护' then ISNULL(CONVERT(varchar(50),DATEPART(HH,starttime))+':'+CONVERT(varchar(50),DATEPART(MI,starttime)),'') else '' end) as 设备维护开始,
MAX(case wrong when '设备维护' then ISNULL(CONVERT(varchar(50),DATEPART(HH,stoptime))+':'+CONVERT(varchar(50),DATEPART(MI,stoptime)),'') else '' end) as 设备维护结束,
MAX(case wrong when '新品调试' then ISNULL(CONVERT(varchar(50),DATEPART(HH,starttime))+':'+CONVERT(varchar(50),DATEPART(MI,starttime)),'') else '' end) as 新品调试开始,
MAX(case wrong when '新品调试' then ISNULL(CONVERT(varchar(50),DATEPART(HH,stoptime))+':'+CONVERT(varchar(50),DATEPART(MI,stoptime)),'') else '' end) as 新品调试结束,
MAX(case wrong when '切换工单(计划)' then ISNULL(CONVERT(varchar(50),DATEPART(HH,starttime))+':'+CONVERT(varchar(50),DATEPART(MI,starttime)),'') else '' end) as 切换工单计划开始,
MAX(case wrong when '切换工单(计划)' then ISNULL(CONVERT(varchar(50),DATEPART(HH,stoptime))+':'+CONVERT(varchar(50),DATEPART(MI,stoptime)),'') else '' end) as 切换工单计划结束,
MAX(case wrong when '切换工单(人员)' then ISNULL(CONVERT(varchar(50),DATEPART(HH,starttime))+':'+CONVERT(varchar(50),DATEPART(MI,starttime)),'') else '' end) as 切换工单人员开始,
MAX(case wrong when '切换工单(人员)' then ISNULL(CONVERT(varchar(50),DATEPART(HH,stoptime))+':'+CONVERT(varchar(50),DATEPART(MI,stoptime)),'') else '' end) as 切换工单人员结束,
MAX(case wrong when '质量问题' then ISNULL(CONVERT(varchar(50),DATEPART(HH,starttime))+':'+CONVERT(varchar(50),DATEPART(MI,starttime)),'') else '' end) as 质量问题开始,
MAX(case wrong when '质量问题' then ISNULL(CONVERT(varchar(50),DATEPART(HH,stoptime))+':'+CONVERT(varchar(50),DATEPART(MI,stoptime)),'') else '' end) as 质量问题结束,
MAX(case wrong when '工艺问题' then ISNULL(CONVERT(varchar(50),DATEPART(HH,starttime))+':'+CONVERT(varchar(50),DATEPART(MI,starttime)),'') else '' end) as 工艺问题开始,
MAX(case wrong when '工艺问题' then ISNULL(CONVERT(varchar(50),DATEPART(HH,stoptime))+':'+CONVERT(varchar(50),DATEPART(MI,stoptime)),'') else '' end) as 工艺问题结束,
MAX(case wrong when '刀具工装损坏' then ISNULL(CONVERT(varchar(50),DATEPART(HH,starttime))+':'+CONVERT(varchar(50),DATEPART(MI,starttime)),'') else '' end) as 刀具工装损坏开始,
MAX(case wrong when '刀具工装损坏' then ISNULL(CONVERT(varchar(50),DATEPART(HH,stoptime))+':'+CONVERT(varchar(50),DATEPART(MI,stoptime)),'') else '' end) as 刀具工装损坏结束,
MAX(case wrong when '请假' then ISNULL(CONVERT(varchar(50),DATEPART(HH,starttime))+':'+CONVERT(varchar(50),DATEPART(MI,starttime)),'') else '' end) as 请假开始,
MAX(case wrong when '请假' then ISNULL(CONVERT(varchar(50),DATEPART(HH,stoptime))+':'+CONVERT(varchar(50),DATEPART(MI,stoptime)),'') else '' end) as 请假结束
from OA_PMCSCPGToWrongto 
group by mainid ) ma on ma.mainid = br.pgdhid 
order by Partnumber

");
            DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);

            //生成Excel
            Dictionary<int[], DataTable> dic_table = new Dictionary<int[], DataTable>();
            string downFileNewPath = "";//最终下载的路径
            string name = "刀具库位报表" + DateTime.Now.ToString("yyyyMMddhhmmss");

            string fileNewPath = ""; //文件拷贝的目标路径
            FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\刀具库位报表.xls");
            downFileNewPath = @"~\Resource\Document\MFG\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"\Resource\Document\MFG\" + name + ".xls";
            if (!Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\MFG"))
            {
                Directory.CreateDirectory(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\MFG");
            }
            fi.CopyTo(fileNewPath, true);
            dic_table.Add(new int[] { 1, 0 }, mmDT);
            DeriveExcel.DataToExcel(fileNewPath, null, dic_table);
            FileStream fs = new FileStream(fileNewPath, FileMode.Open);

            return File(fs, "application/vnd.ms-excel", Url.Encode(name + ".xls"));
        }
    }
}
