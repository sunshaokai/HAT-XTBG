using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Web.Mvc;
using LeaRun.DataAccess;
using System.Data.Common;
using System.Text;

using Newtonsoft.Json;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;
using LeaRun.Entity.HR;
using LeaRun.Business.HR;
using System.Web;
using System.Data.OleDb;

namespace LeaRun.WebApp.Areas.HR.Controllers
{
    /// <summary>
    /// HR_AFPIP[HR_AFPIP]控制器
    /// </summary>
    public class HR_XinZhiPlayController : Controller
    {
        HR_XinZhiPlayBll bll = new HR_XinZhiPlayBll();
        HR_JBCXBll hll = new HR_JBCXBll();
        HR_DBCXBll dll = new HR_DBCXBll();
        HR_GWWCBll Gll = new HR_GWWCBll();
        HR_CCCXBll Cll = new HR_CCCXBll();
        HR_DBCZBll Ell = new HR_DBCZBll();
        HR_BonusBll Fll = new HR_BonusBll();
        HR_GWZJXBll Kll = new HR_GWZJXBll();
        Base_ExcelImportBll base_exceliportbll = new Base_ExcelImportBll();
        private static string ConnectionString(string fileName)
        {
            bool isExcel2003 = fileName.EndsWith(".xls");
            string connectionString = string.Format(
                isExcel2003
                    ? "Provider=Microsoft.Jet.OLEDB.4.0;Data Source={0};Extended Properties=Excel 8.0;"
                    : "Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0};Extended Properties=\"Excel 12.0 Xml;HDR=YES\"",
                fileName);
            return connectionString;
        }
        public ActionResult OfIndex()
        {
            return View();
        }
        public ActionResult JBIndex()
        {
            return View();
        }
        public ActionResult DBIndex()
        {
            return View();
        }
        public ActionResult GWIndex()
        {
            return View();
        }
        public ActionResult CCIndex()
        {
            return View();
        }
        public ActionResult XTDCIndex()
        {
            return View();
        }
        public ActionResult DBCZIndex()
        {
            return View();
        }
        public ActionResult KQQRIndex()
        {
            return View();
        }
        public ActionResult BonusIndexNew()
        {
            return View();
        }
        public ActionResult BoFormNew()
        {
            return View();
        }
        public ActionResult BoDetail()
        {
            return View();
        }
        //公积金明细页面
        public ActionResult GzIndex()
        {
            return View();
        }
        //社保明细页面
        public ActionResult sbIndex()
        {
            return View();
        }
        //薪资清册页面
        public ActionResult XZQCIndex()
        {
            return View();
        }
        //个人应交税
        public ActionResult GrsdIndex()
        {
            return View();
        }
        //计划调班查询
        public ActionResult DBIndexNew()
        {
            return View();
        }
        //公务增减项
        public ActionResult GWZJXIndex()
        {
            return View();
        }
        public ActionResult GWZJXForm()
        {
            return View();
        }
        public ActionResult GWZJXDetail()
        {
            return View();
        }
        /// <summary>
        /// 请假数据加载页面
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public ActionResult GridPageJsonNew(string keywords, string Year, string playear,string qjlx, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.OfficeOrdData(keywords, Year, playear, qjlx, ref jqgridparam);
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


        public ActionResult DelF(string KeyValue,string qjs,string type,string name )
        {
            string sql = string.Format(@"delete from [10.2.50.27].FlowProd.[dbo].[ART00091374030279573_Ins]  where insid='{0}'",KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (type=="调休")
            {
                string sqls = string.Format(@"select item4,item3,ITEM12 from [10.2.50.27].FlowProd.[dbo].ART00121374634131153ITEM2 where ITEM12=(	select top 1 WorkNum from  [10.2.50.27].MYOA.dbo.S_User u      where UserName='{0}')", name);
                DataTable dst = DataFactory.Database().FindTableBySql(sqls);
                if (dst.Rows.Count>0)
                {
                    double Num = Convert.ToDouble(dst.Rows[0]["item4"]);
                    Num += Convert.ToDouble(qjs);
                    string ssql = string.Format(@"update [10.2.50.27].FlowProd.[dbo].ART00121374634131153ITEM2  set item4='{0}'  where ITEM12=(	select top 1 WorkNum from  [10.2.50.27].MYOA.dbo.S_User u      where UserName='{1}')",Num, name);
                    DataTable sdt = DataFactory.Database().FindTableBySql(ssql);
                }
            }
            if (type == "年休假")
            {

                string sqls = string.Format(@"select item4,item3,ITEM12 from [10.2.50.27].FlowProd.[dbo].ART00121374634131153ITEM2 where ITEM12=(	select top 1 WorkNum from  [10.2.50.27].MYOA.dbo.S_User u      where UserName='{0}')", name);
                DataTable dst = DataFactory.Database().FindTableBySql(sqls);
                if (dst.Rows.Count > 0)
                {
                     double Num = Convert.ToDouble(dst.Rows[0]["item3"]);
                    Num += Convert.ToDouble(qjs);
                    string ssql = string.Format(@"update [10.2.50.27].FlowProd.[dbo].ART00121374634131153ITEM2  set item3='{0}'  where ITEM12=(	select top 1 WorkNum from  [10.2.50.27].MYOA.dbo.S_User u      where UserName='{1}')", Num, name);
                    DataTable sdt = DataFactory.Database().FindTableBySql(ssql);
                }
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = "删除成功!" }.ToString());
        }
        /// <summary>
        /// 加班查询加载页面
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public ActionResult GridPageJsonNew1(string keywords, string Year, string playear, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = hll.OfficeOrdData(keywords, Year, playear, ref jqgridparam);
                //if (ListData.Rows.Count>0)
                //{
                //    for (int i = 0; i < ListData.Rows.Count; i++)
                //    {
                //        ListData.Rows[i]["ITEM4"].ToString().Replace(':','：');
                //        ListData.Rows[i]["ITEM7"].ToString().Replace(':', '：');
                //    }

                //}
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
        /// <summary>
        /// 调班查询加载页面
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public ActionResult GridPageJsonNew2(string keywords, string Year, string playear, string issf, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = dll.OfficeOrdData(keywords, Year, playear,issf, ref jqgridparam);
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
        /// <summary>
        /// 计划调班查询加载页面
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public ActionResult GridPageJsonNewList(string keywords, string Year, string playear, string issf, JqGridParam jqgridparam)
      {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = dll.OfficeOrdDataNew(keywords, Year, playear, issf, ref jqgridparam);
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
        /// <summary>
        /// 公务外出查询加载页面
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public ActionResult GridPageJsonNew3(string keywords, string Year, string playear, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();

                DataTable ListData = Gll.OfficeOrdData(keywords, Year, playear, ref jqgridparam);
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
        /// <summary>
        /// 出差查询加载页面
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public ActionResult GridPageJsonNew4(string keywords, string Year, string playear, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = Cll.OfficeOrdData(keywords, Year, playear, ref jqgridparam);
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

        /// <summary>
        /// 每月考勤数据
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="Year"></param>
        /// <param name="playear"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public ActionResult GridPageJsonNew5(string keywords, string Year, string playear)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                string sqls = "";
                if (keywords != "")
                {
                    sqls = @"and RealName like '%" + keywords + "%'";
                }
                sb.AppendFormat(@"   select * from Base_Kaoqingqueren where year>='{0}'  and mouth <='{1}'{2} ", Year, playear, sqls);


                DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows[i]["dylz"].ToString() != "")
                    {
                        dt.Rows[i]["dylz"] = Convert.ToDateTime(dt.Rows[i]["dylz"]).ToString("yyyy-MM-dd");
                    }
                    if (dt.Rows[i]["entrytime"].ToString() != "")
                    {
                        dt.Rows[i]["entrytime"] = Convert.ToDateTime(dt.Rows[i]["entrytime"]).ToString("yyyy-MM-dd");
                    }

                }
                return Content(dt.ToJson());
            }
            catch (Exception e)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + e.Message);
                return null;
            }


        }
        /// <summary>
        /// 倒班查询加载页面
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public ActionResult GridPageJsonNew6(string keywords, string Year, string playear, JqGridParamDataAccess jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = Ell.OfficeOrdData(keywords, Year, playear, ref jqgridparam);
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

        /// <summary>
        /// 考勤确认
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="Year"></param>
        /// <param name="playear"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public ActionResult GridPageJsonNew7(string keywords, string Year, string playear, string WorkPlace)
        {

            try
            {
                StringBuilder sb = new StringBuilder();
                string sqls = "";
                if (keywords != "" && keywords != null)
                { 
                    sqls = "and RealName like '%" + keywords + "%' ";
                }
              
                sb.AppendFormat(@"  select id,email,departmentname,realname,xctype,entrytime,jxts,gzts,kcts,sjts,bjts,cbts,positivetime,zzts,dylz,rzq,lzh,sjss,bjss,jbss,zbcs,wbcs,dbbz,ps,zm,fd,jj,ownemail=(case when entrytime >=  '{0}' and entrytime <='{1}' then ownemail else '' end),
 identitycardnumber=(case when entrytime >=  '{0}' and entrytime <='{1}' then identitycardnumber else '' end),
 housingfund=(case when entrytime >=  '{0}' and entrytime <='{1}' then housingfund else '' end),
 bankcard=(case when entrytime >=  '{0}' and entrytime <='{1}' then bankcard else '' end),sortcode= row_number() OVER(ORDER BY DepartmentName,sortcode asc) from Base_Kaoqingqueren where year='{0}'  and mouth ='{1}' {2}  order by departmentname, sortcode asc", Year, playear, sqls);

                StringBuilder sb1 = new StringBuilder();
                DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
                return Content(dt.ToJson());
            }
            catch (Exception e)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + e.Message);
                return null;
            }
        }
        /// <summary>
        /// EXCEl导出
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="Year"></param>
        /// <param name="playear"></param>
        public void ExportExcel(string keywords, string Year, string playear)
        {
            string filename = "考勤汇总单" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            StringBuilder sb = new StringBuilder();
            string sqls = "";
            if (keywords != "")
            {
                sqls = @"and RealName like '%" + keywords + "%'";
            }
            sb.AppendFormat(@" 
declare @startDate date
declare @endDate date
set @startDate ='{0}'
SET @endDate = '{1}'
declare @MonthDays int
		set @MonthDays = DATEDIFF(DAY,@startDate,@endDate)
		set @MonthDays -= (select count(*) from S_SelectionDate where HrTime >=@startDate and HrTime < @endDate)
select xh,Email,DepartmentName, RealName,xctype,EntryTime,
jxts=((gzts-rzq-lzh)-sjts-bjts), gzts,
kcts=(rzq+lzh)
,sjts,bjts,
case when cbts<=0 then 0 else cbts end as cbts
,case when PositiveTime>=@startDate and PositiveTime<=@endDate then PositiveTime else '' end as PositiveTime ,REPLACE( zzts,'0','') as zzts,dylz,rzq,lzh,sjss,bjss,jbss,zbcs,wbcs,
dbbz=(zbcs*10+wbcs*15)   
,ps,zm,fd,jj,IdentityCardNumber,HousingFund,ownEmail,BankCard
  from (
	select  xh= row_number() OVER(ORDER BY RealName DESC), Email , DepartmentName ,RealName,xctype,EntryTime= CONVERT(varchar(100), EntryTime, 23) ,
	gzts= (select (DATEDIFF(dd,@startDate,@endDate)+1)-(select count(*) from S_SelectionDate  where 1=1 and State!='法定休息日' and( HrTime>=@startDate and HrTime <=@endDate))
) , 
sjts=(select TOP 1 value from [dbo].[GetQJTSDatas] (@startDate  ,@endDate ,'事假',ba.Code,8)),
bjts=(select TOP 1 value from [dbo].[GetQJTSDatas] (@startDate  ,@endDate ,'病假',ba.Code,8)),
cbts=(select top 1 value from  [dbo].[GetCBTSDatasNew](@startDate  ,@endDate,ba.Code,EntryTime,TurnoverTime )),
PositiveTime = case when ba.State='正式' then CONVERT(varchar(100), PositiveTime, 23) else '' end ,
zzts=(case when PositiveTime<=@startDate and PositiveTime<=@endDate then '' when PositiveTime>=@startDate and PositiveTime<=@endDate and ba.State='正式' then datediff(dd,PositiveTime,@endDate)+1-(select count(*) from S_SelectionDate where HrTime>=PositiveTime and HrTime<=@endDate and State='休息日') else '' end), 
dylz= isnull((CONVERT(varchar(100), TurnoverTime, 23)),''), 
rzq= case when (select DATEDIFF(DAY,@startDate,EntryTime)-(select count(*) from S_SelectionDate where HrTime>=@startDate and HrTime<=EntryTime and State='休息日'))>=0 then (select DATEDIFF(DAY,@startDate,EntryTime)-(select count(*) from S_SelectionDate where HrTime>=@startDate and HrTime<=EntryTime and State='休息日')) else '0' end,
lzh= case when((select DATEDIFF(DAY,(CONVERT(varchar(100),TurnoverTime , 23)),@endDate)-(select count(*) from S_SelectionDate where HrTime>=(CONVERT(varchar(100), TurnoverTime, 23))  and HrTime<=@endDate and State='休息日' )))>=0 then (select DATEDIFF(DAY,(CONVERT(varchar(100),TurnoverTime , 23)),@endDate)-(select count(*) from S_SelectionDate where HrTime>=(CONVERT(varchar(100), TurnoverTime, 23)) and State='休息日' and HrTime<=@endDate)) else '0' end,
sjss=(select TOP 1 value from [dbo].[GetQJTSDatas] (@startDate  ,@endDate ,'事假',ba.Code,1)),
bjss=(select TOP 1 value from [dbo].[GetQJTSDatas] (@startDate  ,@endDate ,'病假',ba.Code,1)),
jbss=isnull((select sum(ITEM12) from [10.2.50.27].FlowProd.[dbo].[ART00441551347556306ITEM57] ins where ins.ITEM2=ba.Code  and ITEM5>=@startDate and  ITEM5<=@endDate),0),
zbcs=(select TOP 1 value from [dbo].[GetDBCSDatas] (@startDate, @endDate, '中', ba.Code)),
wbcs=(select TOP 1 value from [dbo].[GetDBCSDatas] (@startDate, @endDate, '夜', ba.Code)),
ps=(select TOP 1 value from [dbo].[GetJBDatas] (@startDate, @endDate , '平时加班', ba.Code)),
zm=(select TOP 1 value from [dbo].[GetJBDatas] (@startDate, @endDate , '周末加班', ba.Code)),
fd=(select TOP 1 value from [dbo].[GetJBDatas] (@startDate, @endDate , '法定加班', ba.Code)),
workingtime,
jj=isnull((select  max(Bonus) as jj from HR_Bonus hr where hr.Date>=@startDate and hr.Date<=@endDate and hr.Code=ba.Code ),0)
, IdentityCardNumber,HousingFund,ownEmail,bankcard
from Base_User ba
WHERE 1=1 and UserId<>'admin'and RealName<>'保安' and RealName<>'唐宁   Base USA'  and ( TurnoverTime>=@startDate or TurnoverTime is null and State!='已离职' ) and State!='放弃入职' and EntryTime<=@endDate   {2}
) as t  
", Year, playear, sqls);


            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[i]["dylz"].ToString() != "")
                {
                    dt.Rows[i]["dylz"] = Convert.ToDateTime(dt.Rows[i]["dylz"]).ToString("yyyy-MM-dd");
                }
                if (dt.Rows[i]["entrytime"].ToString() != "")
                {
                    dt.Rows[i]["entrytime"] = Convert.ToDateTime(dt.Rows[i]["entrytime"]).ToString("yyyy-MM-dd");
                }

            }
            

            di2.Add(new int[] { 2, 0 }, dt);
            di1.Add(new int[] { 0, 3 }, Convert.ToDateTime(Year).ToString("yyyy年MM月dd日"));
            di1.Add(new int[] { 0, 6 }, Convert.ToDateTime(playear).ToString("yyyy年MM月dd日"));
            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\考勤汇总单.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", di1, di2);
            //filename = Server.UrlDecode("Proforma Invoice-" + fhEntity.FhDh + ".xls");//返回客户端文件名称
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }
        public void ExportExcel1(string keywords, string Year, string playear, string WorkPlace)
        {
            string filename = "考勤确认" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称
            string isname = "考勤确认";
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            StringBuilder sb = new StringBuilder();
            string sqls = "";
            if (keywords != "")
                sqls = "and RealName like '%" + keywords + "%' ";
            
             sb.AppendFormat(@"  select departmentname,realname,jxts,gzts,kcts,sjts,bjts,cbts,zbcs,wbcs,ps,zm,fd,jj,
 identitycardnumber=(case when entrytime >=  '{0}' and entrytime <='{1}' then ''''+identitycardnumber else '' end),
ownemail=(case when entrytime >=  '{0}' and entrytime <='{1}' then ownemail else '' end),

 bankcard=(case when entrytime >=  '{0}' and entrytime <='{1}' then ''''+bankcard else '' end) from Base_Kaoqingqueren where year='{0}'  and mouth ='{1}' {2}  order by departmentname, sortcode asc", Year, playear, sqls);

            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());

            di2.Add(new int[] { 3, 0 }, dt);
            di1.Add(new int[] { 0, 0 }, "" + isname + "【" + Year + "--" + playear + "】");
            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\考勤确认.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", di1, di2);
            //filename = Server.UrlDecode("Proforma Invoice-" + fhEntity.FhDh + ".xls");//返回客户端文件名称
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }
        /// <summary>
        /// 奖金数据加载页面
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public ActionResult GridPageJsonNew8(string keywords, string Year, string playear, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = Fll.OfficeOrdData(keywords, Year, playear, ref jqgridparam);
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
        /// <summary>
        /// 提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        public virtual ActionResult SubmitBoFormNew(HR_Bonus entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    HR_Bonus Oldentity = DataFactory.Database().FindEntity<HR_Bonus>(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = DataFactory.Database().Update(entity);
                    //this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    IsOk = DataFactory.Database().Insert(entity);
                    //this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                //this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        /// <summary>
        /// 表单赋值
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        public virtual ActionResult SetBoFormNew(string KeyValue)
        {
            HR_Bonus entity = DataFactory.Database().FindEntity<HR_Bonus>(KeyValue);
            return Content(entity.ToJson());
        }

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <param name="ParentId">判断是否有子节点</param>
        /// <returns></returns>
        public virtual ActionResult DeleteBo(string KeyValue, string ParentId, string DeleteMark)
        {
            string[] array = KeyValue.Split(',');
            try
            {
                var Message = "删除失败。";
                int IsOk = 0;
                if (!string.IsNullOrEmpty(ParentId))
                {
                    if (DataFactory.Database().FindCount<HR_Bonus>("ParentId", ParentId) > 0)
                    {
                        throw new Exception("当前所选有子节点数据，不能删除。");
                    }
                }
                //直接删除
                if (string.IsNullOrEmpty(DeleteMark))
                {
                    IsOk = DataFactory.Database().Delete<HR_Bonus>(array);
                    if (IsOk > 0)
                    {
                        Message = "删除成功。";
                    }
                }
                else //物理删除
                {
                    string KeyField = DatabaseCommon.GetKeyField<HR_Bonus>().ToString();
                    HR_Bonus entity = new HR_Bonus();
                    Type type = entity.GetType();
                    Hashtable ht_DeleteMark = new Hashtable();
                    ht_DeleteMark[KeyField] = KeyValue;
                    ht_DeleteMark["DeleteMark"] = 1;
                    IsOk = DataFactory.Database().Update(type.Name, ht_DeleteMark, KeyField);
                    if (IsOk > 0)
                    {
                        Message = "删除成功。";
                    }
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        /// <summary>
        /// 公务增减项数据加载页面
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public ActionResult GridPageJsonNew9(string keywords, string Year, string playear, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = Kll.OfficeOrdData(keywords, Year, playear, ref jqgridparam);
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
        /// <summary>
        /// 提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        public virtual ActionResult SubmitFormGWZJX(HR_GWZJX entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    HR_GWZJX Oldentity = DataFactory.Database().FindEntity<HR_GWZJX>(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = DataFactory.Database().Update(entity);
                    //this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    IsOk = DataFactory.Database().Insert(entity);
                    //this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                //this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        /// <summary>
        /// 表单赋值
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        public virtual ActionResult SetFormGWZJX(string KeyValue)
        {
            HR_GWZJX entity = DataFactory.Database().FindEntity<HR_GWZJX>(KeyValue);
            return Content(entity.ToJson());
        }

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <param name="ParentId">判断是否有子节点</param>
        /// <returns></returns>
        public virtual ActionResult DeleteGWZJX(string KeyValue, string ParentId, string DeleteMark)
        {
            string[] array = KeyValue.Split(',');
            try
            {
                var Message = "删除失败。";
                int IsOk = 0;
                if (!string.IsNullOrEmpty(ParentId))
                {
                    if (DataFactory.Database().FindCount<HR_GWZJX>("ParentId", ParentId) > 0)
                    {
                        throw new Exception("当前所选有子节点数据，不能删除。");
                    }
                }
                //直接删除
                if (string.IsNullOrEmpty(DeleteMark))
                {
                    IsOk = DataFactory.Database().Delete<HR_GWZJX>(array);
                    if (IsOk > 0)
                    {
                        Message = "删除成功。";
                    }
                }
                else //物理删除
                {
                    string KeyField = DatabaseCommon.GetKeyField<HR_GWZJX>().ToString();
                    HR_GWZJX entity = new HR_GWZJX();
                    Type type = entity.GetType();
                    Hashtable ht_DeleteMark = new Hashtable();
                    ht_DeleteMark[KeyField] = KeyValue;
                    ht_DeleteMark["DeleteMark"] = 1;
                    IsOk = DataFactory.Database().Update(type.Name, ht_DeleteMark, KeyField);
                    if (IsOk > 0)
                    {
                        Message = "删除成功。";
                    }
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        /// <summary>
        /// 公积金明细加载页面
        /// </summary>
        /// <returns></returns>

        public ActionResult GridPageJsonNew10(string keywords,string mouth,string playear, JqGridParam jqgridparam)
        {

            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = Kll.OfficeOrdData10(keywords, mouth, playear, jqgridparam);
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
        public ActionResult DRExcel()
        {
            return View();
        }
        public ActionResult DRExcel1()
        {
            return View();
        }
        public ActionResult DRExcel3()
        {
            return View();
        }
        public ActionResult GetExcellTemperature(string ImportId)
        {
            if (!string.IsNullOrEmpty(ImportId))
            {
                DataSet ds = new DataSet();
                DataTable data = new DataTable(); string DataColumn = ""; string fileName;
                base_exceliportbll.GetExcellTemperature(ImportId, out data, out DataColumn, out fileName);
                ds.Tables.Add(data);
                MemoryStream ms = DeriveExcel.ExportToExcel(ds, "xls", DataColumn.Split('|'));
                if (!fileName.EndsWith(".xls"))
                {
                    fileName = fileName + ".xls";
                }
                return File(ms, "application/vnd.ms-excel", Url.Encode(fileName));
            }
            else
            {
                return null;
            }
        }
        public ActionResult ImportExel()
        {
            int IsOk = 1;//导入状态
            DataTable Result = new DataTable();//导入错误记录表
            try
            {
                StringBuilder sb_table = new StringBuilder();
                HttpFileCollectionBase files = Request.Files;
                HttpPostedFileBase file = files["filePath"];//获取上传的文件
                string fullname = file.FileName;
                string IsXls = System.IO.Path.GetExtension(fullname).ToString().ToLower();//System.IO.Path.GetExtension获得文件的扩展名
                if (!IsXls.EndsWith(".xls") && !IsXls.EndsWith(".xlsx"))
                {
                    IsOk = 0;
                }
                else
                {
                    DataTable dt;
                    string filename = Guid.NewGuid().ToString() + ".xls";
                    if (fullname.EndsWith(".xlsx"))
                    {
                        filename = Guid.NewGuid().ToString() + ".xlsx";
                    }
                    if (file != null && file.FileName != "")
                    {
                        string msg = UploadHelper.FileUpload(file, Server.MapPath("~/Resource/UploadFile/ImportExcel/"), filename);
                    }
                    dt = ExcelToDataTable1(Server.MapPath("~/Resource/UploadFile/ImportExcel/") + filename);
                    StringBuilder sqls = new StringBuilder();
                    sqls.AppendFormat("select Id,S_ZGZH,S_ZGXM,S_YJG,S_HJRQ,S_HJNY from FundDetails");
                    DataTable dt1 = DataFactory.Database().FindTableBySql(sqls.ToString());
                    if (dt1.Rows.Count == 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (dt.Rows[i][1].ToString() != null && dt.Rows[i][1].ToString() != "" && dt.Rows[i][2].ToString() != null && dt.Rows[i][2].ToString() != "")
                            {
                                string id = Guid.NewGuid().ToString();
                                StringBuilder sql = new StringBuilder();
                                sql.AppendFormat(@"insert into FundDetails(Id,S_ZGZH,S_ZGXM,S_HJNY,S_YJG) values('{0}','{1}','{2}','{3}','{4}')", id, dt.Rows[i][1].ToString(), dt.Rows[i][2].ToString(), dt.Rows[i][3].ToString(), dt.Rows[i][4].ToString().Replace(",", ""));
                                DataFactory.Database().ExecuteBySql(sql);
                            }
                        }
                    }
                    else
                    {
                        StringBuilder sb = new StringBuilder();
                        string time = file.FileName;
                        string str1 = time.Substring(0, 4);
                        string str2 = time.Substring(4, 2);
                        //if (str2 == "10" || str2 == "11" || str2 == "12")
                        //{
                        //    str1 += "." + str2;
                        //}
                        //else
                        //{
                        //    str1 += ".0" + str2.Substring(0, 1);
                        //}
                        str1 += "." + str2;
                        sb.AppendFormat(" delete from FundDetails where S_HJNY='{0}' ", str1);
                        int rows = DataFactory.Database().ExecuteBySql(sb);
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (dt.Rows[i][1].ToString() != null && dt.Rows[i][1].ToString() != "" && dt.Rows[i][2].ToString() != null && dt.Rows[i][2].ToString() != "")
                            {
                                string id = Guid.NewGuid().ToString();
                                StringBuilder sql = new StringBuilder();
                                sql.AppendFormat(@"insert into FundDetails(Id,S_ZGZH,S_ZGXM,S_HJNY,S_YJG) values('{0}','{1}','{2}','{3}','{4}')", id, dt.Rows[i][1].ToString(), dt.Rows[i][2].ToString(), dt.Rows[i][3].ToString(), dt.Rows[i][4].ToString().Replace(",", ""));
                                DataFactory.Database().ExecuteBySql(sql);
                            }
                        }
                    }

                }

            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Add, "-1", "异常错误：" + ex.Message);
                IsOk = 0;
            }
            if (Result.Rows.Count > 0)
            {
                IsOk = 0;
            }
            var JsonData = new
            {
                Status = IsOk > 0 ? "true" : "false",
                ResultData = Result,
                IsOK = IsOk
            };
            return Content(JsonData.ToJson());
        }
        public ActionResult ImportExel1()
        {
            int IsOk = 1;//导入状态
            DataTable Result = new DataTable();//导入错误记录表
            try
            {
                StringBuilder sb_table = new StringBuilder();
                HttpFileCollectionBase files = Request.Files;
                HttpPostedFileBase file = files["filePath"];//获取上传的文件
                string fullname = file.FileName;
                string IsXls = System.IO.Path.GetExtension(fullname).ToString().ToLower();//System.IO.Path.GetExtension获得文件的扩展名
                if (!IsXls.EndsWith(".xls") && !IsXls.EndsWith(".xlsx"))
                {
                    IsOk = 0;
                }
                else
                {
                    DataTable dt;
                    string filename = Guid.NewGuid().ToString() + ".xls";
                    if (fullname.EndsWith(".xlsx"))
                    {
                        filename = Guid.NewGuid().ToString() + ".xlsx";
                    }
                    if (file != null && file.FileName != "")
                    {
                        string msg = UploadHelper.FileUpload(file, Server.MapPath("~/Resource/UploadFile/ImportExcel/"), filename);
                    }
                    dt = ExcelToDataTable(Server.MapPath("~/Resource/UploadFile/ImportExcel/") + filename);
                    StringBuilder sqls = new StringBuilder();
                    string name = dt.Rows[0][0].ToString();
                    sqls.AppendFormat("select * from Detailsecurity");
                    DataTable dt1 = DataFactory.Database().FindTableBySql(sqls.ToString());
                    if (dt1.Rows.Count == 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (dt.Rows[i][1].ToString() != null && dt.Rows[i][1].ToString() != "" && dt.Rows[i][2].ToString() != null && dt.Rows[i][2].ToString() != "")
                            {
                                string id = Guid.NewGuid().ToString();
                                StringBuilder sql = new StringBuilder();
                                sql.AppendFormat(@"insert into Detailsecurity(Id,S_ZJHM,S_XM,S_JFQSNY,S_JFZZNY,S_YLJFJS,S_YLGRJ,S_YLDWJ,S_SYGRJ,S_SYDWJ,S_YLGRJH,S_YLDWJH,S_GSDWJ,S_SYJ,S_GRJL,S_GSJL)   values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}',
                                  '{9}','{10}','{11}','{12}','{13}','{14}','{15}')",
                                   id, dt.Rows[i][0].ToString(), dt.Rows[i][1].ToString(), dt.Rows[i][2].ToString(), dt.Rows[i][3].ToString(), dt.Rows[i][4].ToString(), dt.Rows[i][5].ToString(), dt.Rows[i][6].ToString(), dt.Rows[i][7].ToString(), dt.Rows[i][8].ToString(), dt.Rows[i][9].ToString(), dt.Rows[i][10].ToString(), dt.Rows[i][11].ToString(), dt.Rows[i][12].ToString(), dt.Rows[i][13].ToString(), dt.Rows[i][14].ToString());
                                DataFactory.Database().ExecuteBySql(sql);
                            }
                        }
                    }
                    else
                    {
                        StringBuilder sb = new StringBuilder();
                        sb.AppendFormat(" delete from Detailsecurity where S_JFQSNY='{0}' ", dt.Rows[0][2].ToString());
                        int rows = DataFactory.Database().ExecuteBySql(sb);
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (dt.Rows[i][1].ToString() != null && dt.Rows[i][1].ToString() != "" && dt.Rows[i][2].ToString() != null && dt.Rows[i][2].ToString() != "")
                            {
                                string id = Guid.NewGuid().ToString();
                                StringBuilder sql = new StringBuilder();
                                sql.AppendFormat(@"insert into Detailsecurity(Id,S_ZJHM,S_XM,S_JFQSNY,S_JFZZNY,S_YLJFJS,S_YLGRJ,S_YLDWJ,S_SYGRJ,S_SYDWJ,S_YLGRJH,S_YLDWJH,S_GSDWJ,S_SYJ,S_GRJL,S_GSJL)   values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}',
                                  '{9}','{10}','{11}','{12}','{13}','{14}','{15}')",
                                   id, dt.Rows[i][0].ToString(), dt.Rows[i][1].ToString(), dt.Rows[i][2].ToString(), dt.Rows[i][3].ToString(), dt.Rows[i][4].ToString(), dt.Rows[i][5].ToString(), dt.Rows[i][6].ToString(), dt.Rows[i][7].ToString(), dt.Rows[i][8].ToString(), dt.Rows[i][9].ToString(), dt.Rows[i][10].ToString(), dt.Rows[i][11].ToString(), dt.Rows[i][12].ToString(), dt.Rows[i][13].ToString(), dt.Rows[i][14].ToString());
                                DataFactory.Database().ExecuteBySql(sql);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Add, "-1", "异常错误：" + ex.Message);
                IsOk = 0;
            }
            if (Result.Rows.Count > 0)
            {
                IsOk = 0;
            }
            var JsonData = new
            {
                Status = IsOk > 0 ? "true" : "false",
                ResultData = Result,
                IsOK = IsOk
            };
            return Content(JsonData.ToJson());
        }
        public ActionResult ImportExel4()
        {
            int IsOk = 1;//导入状态
            DataTable Result = new DataTable();//导入错误记录表
            try
            {
                StringBuilder sb_table = new StringBuilder();
                HttpFileCollectionBase files = Request.Files;
                HttpPostedFileBase file = files["filePath"];//获取上传的文件
                string fullname = file.FileName;
                string IsXls = System.IO.Path.GetExtension(fullname).ToString().ToLower();//System.IO.Path.GetExtension获得文件的扩展名
                if (!IsXls.EndsWith(".xls") && !IsXls.EndsWith(".xlsx"))
                {
                    IsOk = 0;
                }
                else
                {
                    DataTable dt;
                    string filename = Guid.NewGuid().ToString() + ".xls";
                    if (fullname.EndsWith(".xlsx"))
                    {
                        filename = Guid.NewGuid().ToString() + ".xlsx";
                    }
                    if (file != null && file.FileName != "")
                    {
                        string msg = UploadHelper.FileUpload(file, Server.MapPath("~/Resource/UploadFile/ImportExcel/"), filename);
                    }
                    dt = ExcelToDataTable2(Server.MapPath("~/Resource/UploadFile/ImportExcel/") + filename);
                    StringBuilder sqls = new StringBuilder();
                    sqls.AppendFormat("select * from Base_GRSDs");
                    DataTable dt1 = DataFactory.Database().FindTableBySql(sqls.ToString());
                    if (dt1.Rows.Count == 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            string name = dt.Rows[i][1].ToString();
                            if (dt.Rows[i][0].ToString() != null && dt.Rows[i][0].ToString() != "" && dt.Rows[i][1].ToString() != null && dt.Rows[i][1].ToString() != "")
                            {
                                string id = Guid.NewGuid().ToString();
                                StringBuilder sql = new StringBuilder();
                                sql.AppendFormat(@"insert into Base_GRSDS(id,G_Name,G_ZZLX,G_ZJHM,G_SKSSQQ,G_SKSSQZ,G_LJYBSG) values('{0}','{1}','{2}','{3}','{4}','{5}','{6}')", id, dt.Rows[i][0].ToString(), dt.Rows[i][1].ToString(), dt.Rows[i][2].ToString(), dt.Rows[i][3].ToString(), dt.Rows[i][4].ToString(), dt.Rows[i][5].ToString());
                                DataFactory.Database().ExecuteBySql(sql);
                            }
                        }
                    }
                    else
                    {
                        StringBuilder sb = new StringBuilder();
                        sb.AppendFormat(" delete from Base_GRSDS where G_SKSSQQ='{0}' ", dt.Rows[0][3].ToString());
                        int rows = DataFactory.Database().ExecuteBySql(sb);
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (dt.Rows[i][1].ToString() != null && dt.Rows[i][1].ToString() != "" && dt.Rows[i][2].ToString() != null && dt.Rows[i][2].ToString() != "")
                            {
                                string id = Guid.NewGuid().ToString();
                                StringBuilder sql = new StringBuilder();
                                sql.AppendFormat(@"insert into Base_GRSDS(id,G_Name,G_ZZLX,G_ZJHM,G_SKSSQQ,G_SKSSQZ,G_LJYBSG) values('{0}','{1}','{2}','{3}','{4}','{5}','{6}')", id, dt.Rows[i][0].ToString(), dt.Rows[i][1].ToString(), dt.Rows[i][2].ToString(), dt.Rows[i][3].ToString(), dt.Rows[i][4].ToString(), dt.Rows[i][5].ToString());
                                DataFactory.Database().ExecuteBySql(sql);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Add, "-1", "异常错误：" + ex.Message);
                IsOk = 0;
            }
            if (Result.Rows.Count > 0)
            {
                IsOk = 0;
            }
            var JsonData = new
            {
                Status = IsOk > 0 ? "true" : "false",
                ResultData = Result,
                IsOK = IsOk
            };
            return Content(JsonData.ToJson());
        }
        /// <summary>
        /// 社保明细页面
        /// </summary>
        /// <returns></returns>

        public ActionResult GridPageJsonNew11(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = Kll.OfficeOrdData11(keywords, jqgridparam);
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

        /// <summary>
        /// 个人税明细页面
        /// </summary>
        /// <returns></returns>

        public ActionResult GridPageJsonNew12(string keywords,string isnf, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = Kll.OfficeOrdData12(keywords,isnf, jqgridparam);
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


        public static DataTable ExcelToDataTable(string filename)
        {
            OleDbConnection myConn = new OleDbConnection(ConnectionString(filename));
            try
            {
                myConn.Open();
                //返回Excel的架构，包括各个sheet表的名称,类型，创建时间和修改时间等
                DataTable dtSheetName = myConn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "Table" });
                string sheetName = dtSheetName.Rows[0]["TABLE_NAME"].ToString();
                DataSet ds;
                string strCom = string.Format(" SELECT * FROM [{0}]", sheetName + "A2:O");
                OleDbDataAdapter myCommand = new OleDbDataAdapter(strCom, myConn);
                ds = new DataSet();
                myCommand.Fill(ds);
                myConn.Close();
                return ds.Tables[0];
            }
            catch (Exception)
            {
                myConn.Close();
                myConn.Dispose();
                throw;
            }
        }
        public static DataTable ExcelToDataTable1(string filename)
        {
            OleDbConnection myConn = new OleDbConnection(ConnectionString(filename));
            try
            {
                myConn.Open();
                //返回Excel的架构，包括各个sheet表的名称,类型，创建时间和修改时间等
                DataTable dtSheetName = myConn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "Table" });
                string sheetName = dtSheetName.Rows[0]["TABLE_NAME"].ToString();
                DataSet ds;
                string strCom = string.Format(" SELECT * FROM [{0}]", sheetName + "A2:F");
                OleDbDataAdapter myCommand = new OleDbDataAdapter(strCom, myConn);
                ds = new DataSet();
                myCommand.Fill(ds);
                myConn.Close();
                return ds.Tables[0];
            }
            catch (Exception)
            {
                myConn.Close();
                myConn.Dispose();
                throw;
            }
        }
        public static DataTable ExcelToDataTable2(string filename)
        {
            OleDbConnection myConn = new OleDbConnection(ConnectionString(filename));
            try
            {
                myConn.Open();
                //返回Excel的架构，包括各个sheet表的名称,类型，创建时间和修改时间等
                DataTable dtSheetName = myConn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "Table" });
                string sheetName = dtSheetName.Rows[0]["TABLE_NAME"].ToString();
                DataSet ds;
                string strCom = string.Format(" SELECT * FROM [{0}]", sheetName);
                OleDbDataAdapter myCommand = new OleDbDataAdapter(strCom, myConn);
                ds = new DataSet();
                myCommand.Fill(ds);
                myConn.Close();
                return ds.Tables[0];
            }
            catch (Exception)
            {
                myConn.Close();
                myConn.Dispose();
                throw;
            }
        }

        /// <summary>
        /// 同步税前试用期转正差额
        /// </summary>
        /// <param name="StartDate"></param>
        /// <param name="EndDate"></param>
        /// <returns></returns>
        public ActionResult SySHrTaxData(string StartDate, string EndDate)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat(@"
declare @startDate date
declare @endDate date
set @startDate ='{0}'
SET @endDate = '{1}'
declare @MonthDays decimal(9,2)
		set @MonthDays = (select top 1 cast(value as decimal(9,2)) from dbo.获取工作天数(@startDate,@endDate))
		insert into HR_Tax 
		select newid() id,year(@endDate) Year,month(@endDate) Month,RealName,Code,cast(xzce as decimal(9,2)) Date,'税前减项' DataType,'试用期转正差额' Explain,
		'','','','','','' from (
select userid,code,RealName,PositiveTime,TurnoverTime,xzce=
(
( select cast(BasePay as decimal(9,2))+cast(MeritPay as decimal(9,2))+cast(JobAllowance as decimal(9,2))+cast(Subsidies as decimal(9,2))
 +cast(ConcurrentSubsidies as decimal(9,2)) as zsxc from Base_User_Pay where mainid=a.userid)-
 (select cast(Pretaxmonthly as decimal(9,2)) from HR_PayHD where name=a.RealName)
 ) / @MonthDays * ( DATEDIFF(DAY,@startDate,PositiveTime)-(select count(*) from S_SelectionDate  where  HrTime>=@startDate and HrTime <PositiveTime and State='休息日'))
  from Base_User a where PositiveTime >=@startDate and PositiveTime <=@endDate and State = '正式'
  ) t where code not in (select code from HR_Tax where year=year(@endDate) and month=month(@endDate) and DataType='税前减项' and Explain='试用期转正差额')
", StartDate, EndDate);
             
                DataFactory.Database().ExecuteBySql(sb);
                return Content(new JsonMessage{ Success = true, Code="1", Message="同步成功！"}.ToString());
            }
            catch (Exception e)
            {

                throw e;
            }
        }

        public ActionResult BindData(string year, string month, string keywords)
        {
            try
            {
                string sql = "";
                string startDate = DateTimeHelper.GetUpMonthDay(year, month, -1);
                string endDate = DateTimeHelper.GetUpMonthDay(year, month, 0);
                StringBuilder sb = new StringBuilder();
                if (keywords != "" && keywords != null)
                {
                    sql = " and RealName like '%" + keywords + "%'";
                }

                sb.AppendFormat(@"
declare @startDate varchar(10)
declare @endDate varchar(10)
set @startDate ='{0}'
SET @endDate = '{1}'
--更新奖金
insert into HR_Bonus 
select newid(),ITEM278,ITEM305,
CASE WHEN ITEM344='铜奖-500元' THEN 500
 WHEN ITEM344='星星奖-200元' THEN 200
  WHEN ITEM344='银奖-1500元' THEN 1500
  WHEN ITEM344='金奖-4000元' THEN 4000
  WHEN ITEM344='白金奖-10000元' THEN 10000
  WHEN ITEM344='年度MVP-3000元' THEN 3000
  WHEN ITEM344='年度明星员工-1500元' THEN 1500
 ELSE 0 END,replace(ITEM347,'/','-'),'明星员工','',InsID,'','','','' from [10.2.50.27].[FlowProd].dbo.ART00551574654226749_Ins where ITEM347>=@startDate and ITEM347<=@endDate 
and insid not in (
select createuserid from HR_Bonus
)
delete from Base_XZQC where StateDataTime=@startDate and EndDataTime= @endDate
declare @MonthDays decimal(9,2)
		set @MonthDays = (select top 1 value from dbo.获取工作天数(@startDate,@endDate))
Insert	into Base_XZQC( xh,Email,DepartmentName,RealName,xctype,EntryTime,jxts,gzts,kcts,sjts,bjts,cbts,jbgz,jxgz,zwjt,gxbz,jrbt,xchj,cfbt,jj,tbbz,
		ps,zm,fd,jbf,scbt,qtzx,sjkk,bjkk,qtjx,ysgz,syysgz,dksbj,dkgzjj,dkgs,shkk,shzx,sfgz,ysgzcg,CostCenter,rs,sbrs,ysgzbm,sfgzbm,dksbjbm,dkgzjbm,
	dksbm,qtkk,StateDataTime,EndDataTime,gxbt) 
		select xh= row_number() OVER(ORDER BY sortcode asc),Email,DepartmentName,RealName,xctype,EntryTime,jxts,gzts,kcts,sjts,bjts,case when cbts<=0 then 0 else cbts end as cbts,jbgz,jxgz,zwjt,gxbz,jrbt,xchj,cfbt,jj,tbbz,
		ps,zm,fd,jbf,scbt,qtzx,sjkk,bjkk,qtjx,ysgz,syysgz,dksbj,dkgzjj,dkgs,shkk,shzx,sfgz=(ysgz-dksbj-dkgzjj-dkgs-shkk+shzx),ysgzcg,CostCenter,rs,sbrs,ysgzbm,sfgzbm,dksbjbm,dkgzjbm,
		dksbm,qtkk,@startDate as  StateDataTime, @endDate as EndDataTime ,gxbt
		from (
		select Email,DepartmentName,RealName,xctype,EntryTime,jxts=(gzts-rzq-lzh)-sjts-bjts,gzts,kcts=(rzq+lzh),sjts,bjts,cbts,jbgz,jxgz,zwjt,gxbz,jrbt,xchj=(jbgz*1+jxgz*1+zwjt*1+gxbz*1+cast(jrbt as decimal(9,2))*1)
		,cfbt,jj, tbbz=(zbcs*10+wbcs*15) ,ps,zm,fd ,jbf=(2610/21.75/8*ps*1.5+2610/21.75/8*zm*2+2610/21.75/8*fd*3), scbt,qtzx,
		sjkk=((jbgz*1+jxgz*1+zwjt*1+gxbz*1+cast(jrbt as decimal(9,2))*1)/@MonthDays*(sjts+rzq+lzh)),
		bjkk=(jbgz*1/@MonthDays*0.2*bjts+(jxgz*1+zwjt*1+gxbz*1)/@MonthDays*bjts), 
	qtjx,
	
	ysgz=((jbgz*1+jxgz*1+zwjt*1+gxbz*1+cast(jrbt as decimal(9,2))*1)+(case when cbts<=0 then 0 else cfbt end)+jj+(zbcs*10+wbcs*15)+
	(2610/21.75/8*ps*1.5+2610/21.75/8*zm*2+2610/21.75/8*fd*3)+scbt+qtzx
	-((jbgz*1+jxgz*1+zwjt*1+gxbz*1+cast(jrbt as decimal(9,2))*1)/@MonthDays*(sjts+rzq+lzh))-(jbgz/@MonthDays*0.2*bjts+(jxgz*1+zwjt*1+gxbz*1)/@MonthDays*bjts)-qtjx),
	 syysgz,dksbj,dkgzjj,dkgs,shkk,shzx,
	 ysgzcg=(((jbgz*1+jxgz*1+zwjt*1+gxbz*1+cast(jrbt as decimal(9,2))*1)+cfbt+jj+(zbcs*10+wbcs*15)+(jbgz/@MonthDays/8*ps*1.5+jbgz/@MonthDays/8*zm*2+jbgz/@MonthDays/8*fd*3)+scbt+qtzx-((jbgz*1+jxgz*1+zwjt*1+gxbz*1+cast(jrbt as decimal(9,2))*1)/@MonthDays*sjts)-(jbgz/@MonthDays*0.2*bjts+(jxgz*1+zwjt*1+gxbz*1)/@MonthDays*bjts)-qtjx)-syysgz),costcenter, rs,sbrs,sfgzbm,dksbjbm,dkgzjbm,
	dksbm, qtkk ,ysgzbm,gxbt,SortCode
	from(
select workingtime,ownEmail as email,bd.FullName as DepartmentName,realname,xctype,EntryTime= CONVERT(varchar(100), EntryTime, 23),rzq=(select TOP 1 value from [dbo].[获取入职前天数] (@startDate  ,@endDate, EntryTime)),
lzh= (select TOP 1 value from [dbo].[获取离职后天数] (@startDate  ,@endDate, TurnoverTime)),
	lzhqbts=(select count(*)*1.0 from HR_QBJL where startDate>=@startDate and startDate <=TurnoverTime ), 
	lzhhbts=(select count(*)*1.0 from HR_QBJL where endDate>=@startDate and endDate <=TurnoverTime ),
gzts= (select TOP 1 value from [dbo].[获取工作天数] (@startDate  ,@endDate)) ,
sjts=(select TOP 1 value from [dbo].[GetQJTSDatas] (@startDate  ,@endDate ,'事假',ba.Code,8)),
scbt=isnull((SELECT sum( convert(decimal(9,2), isnull(b.item43,0)))  from [10.2.50.27].FlowProd.[dbo].[ART00191428915005800_Ins] a left join [10.2.50.27].FlowProd.[dbo].[ART00361547694259986_Ins] b on a.item6=b.item86 
  left join [10.2.50.27].FlowProd.[dbo].[ART00351547692453069_Ins] c on a.item6=c.item102 WHERE a.ITEM106 <> 'true' AND REPLACE(a.item33,'/','-') >= @startDate AND REPLACE(a.item33,'/','-') <= @endDate AND
   (a.ITEM9 = '人事处理完毕'  or b.item88='私车公用行政处理完成' or b.item88='流程结束' or c.item115='公务车行政审批结束') and a.item36=ba.Code and b.item43 <>'' ),0),
bjts=(select TOP 1 value from [dbo].[GetQJTSDatas] (@startDate  ,@endDate ,'病假',ba.Code,8)),
cbts=(select top 1 value from  [dbo].[GetCBTSDatasNew](@startDate  ,@endDate,ba.Code,EntryTime,TurnoverTime )),
jbgz=isnull( pa.BasePay,0),jxgz= isnull(pa.MeritPay,0),zwjt=isnull(pa.JobAllowance,0),gxbz=isnull(pa.Subsidies,0),jrbt=isnull(pa.ConcurrentSubsidies,0),
cfbt=(select top 1 value from  [dbo].[GetCBTSDatasNew](@startDate  ,@endDate,ba.Code,EntryTime,TurnoverTime ))*8,
jj=isnull((select  sum(Bonus) as jj from HR_Bonus hr where hr.Date>=@startDate and hr.Date<=@endDate and hr.Code=ba.Code ),0),
ps=(select TOP 1 value from [dbo].[GetJBDatas] (@startDate, @endDate , '平时加班', ba.Code)),
gxbt=isnull(pa.Subsidies,0),
zm=(select TOP 1 value from [dbo].[GetJBDatas] (@startDate, @endDate , '周末加班', ba.Code)),
fd=(select TOP 1 value from [dbo].[GetJBDatas] (@startDate, @endDate , '法定加班', ba.Code)),
zbcs=cast((select TOP 1 value from [dbo].[GetDBCSDatas] (@startDate, @endDate, '中', ba.Code)) as int)+cast((select TOP 1 value from [dbo].[GetDBCSDatas] (@startDate, @endDate, '中夜', ba.Code)) as int),
wbcs=(select TOP 1 value from [dbo].[GetDBCSDatas] (@startDate, @endDate, '夜', ba.Code)),
rs = (select count(*) from base_user o left join Base_Department p on o.DepartmentId=p.DepartmentId where bd.Code=p.Code and UserId<>'admin'and RealName<>'保安' and ((TurnoverTime>=@startDate and TurnoverTime<=@endDate) or TurnoverTime is null) and State in ('正式','试用期','已离职')  and EntryTime<=@endDate and RealName!='唐宁   Base USA'  ),
qtzx=isnull((SELECT sum(Date) FROM HR_Tax h where h.Code=ba.code and convert(varchar(20),Year)+'-'+case when convert(varchar(20),Month)>9 then convert(varchar(20),Month)+'-01' else '0'+convert(varchar(20),Month)+'-01' end >=@startDate and convert(varchar(20),Year)+'-'+case when convert(varchar(20),Month)>9 then convert(varchar(20),Month)+'-01' else '0'+convert(varchar(20),Month)+'-01' end <@endDate
 and DataType='税前增项' ),0),
qtjx=isnull((SELECT sum(Date) FROM HR_Tax h where h.Code=ba.code and convert(varchar(20),Year)+'-'+case when convert(varchar(20),Month)>9 then convert(varchar(20),Month)+'-01' else '0'+convert(varchar(20),Month)+'-01' end >=@startDate and convert(varchar(20),Year)+'-'+case when convert(varchar(20),Month)>9 then convert(varchar(20),Month)+'-01' else '0'+convert(varchar(20),Month)+'-01' end <@endDate
 and DataType='税前减项'),0),bd.Code as costcenter,
 dksbj = isnull((select S_GRJL FROM Detailsecurity WHERE S_ZJHM=ba.IdentityCardNumber and  left(S_JFQSNY,4)+'-'+right(S_JFQSNY,2)+'-01'>@startDate and left(S_JFQSNY,4)+'-'+right(S_JFQSNY,2)+'-01' <@endDate),0),
 dkgzjj=isnull( 
 (select cast(s_yjg as decimal) from FundDetails where S_ZGZH=ba.HousingFund  and left(s_hjny,4)=year(@endDate) and  right(S_HJNY,2) =month(@endDate))/2
 ,0), 
 dkgs=isnull((select G_LJYBSG FROM Base_GRSDs WHERE G_ZJHM=ba.IdentityCardNumber AND G_SKSSQQ>@startDate AND G_SKSSQQ<@endDate),0),
shkk= isnull((SELECT sum(Date) FROM HR_Tax h where h.Code=ba.code and convert(varchar(20),Year)+'-'+case when convert(varchar(20),Month)>9 then convert(varchar(20),Month)+'-01' else '0'+convert(varchar(20),Month)+'-01' end >=@startDate and convert(varchar(20),Year)+'-'+case when convert(varchar(20),Month)>9 then convert(varchar(20),Month)+'-01' else '0'+convert(varchar(20),Month)+'-01' end <@endDate
 and DataType='税后减项'),0),
 shzx=(isnull((SELECT sum(Date) FROM HR_Tax h where h.Code=ba.code and convert(varchar(20),Year)+'-'+case when convert(varchar(20),Month)>9 then convert(varchar(20),Month)+'-01' else '0'+convert(varchar(20),Month)+'-01' end >=@startDate and convert(varchar(20),Year)+'-'+case when convert(varchar(20),Month)>9 then convert(varchar(20),Month)+'-01' else '0'+convert(varchar(20),Month)+'-01' end <@endDate
 and DataType='税后增项'),0)),
 qtkk=isnull((SELECT sum(Date) FROM HR_Tax h where h.Code=ba.code and convert(varchar(20),Year)+'-'+case when convert(varchar(20),Month)>9 then convert(varchar(20),Month)+'-01' else '0'+convert(varchar(20),Month)+'-01' end >=@startDate and convert(varchar(20),Year)+'-'+case when convert(varchar(20),Month)>9 then convert(varchar(20),Month)+'-01' else '0'+convert(varchar(20),Month)+'-01' end <@endDate
 and DataType='税后减项'),0),
 sbrs=(select count(ta.S_XM) from Base_User u
  left join Detailsecurity ta on u.RealName=ta.S_XM and  CONVERT( datetime,S_JFQSNY+'01')>@startDate and  CONVERT( datetime,S_JFQSNY+'01')<@endDate
  where u.CostCenter=ba.CostCenter),
  dksbjbm=0,
  dkgzjbm=0,
  dksbm=0,
  syysgz=isnull((select ysgz from Base_XZQC qc where qc.RealName=ba.RealName and StateDataTime=@startDate and EndDataTime=@endDate),0),
  ysgzbm=0,
   sfgzbm=0,
ba.SortCode
from Base_User ba
left join Base_User_Pay pa on pa.mainid=ba.UserId
left join Base_Department bd on ba.DepartmentId = bd.DepartmentId
WHERE 1=1 and UserId<>'admin'and RealName<>'保安' and ((TurnoverTime>=@startDate and TurnoverTime<=@endDate) or TurnoverTime is null) and State in ('正式','试用期','已离职')  and EntryTime<=@endDate and RealName!='唐宁   Base USA' {2} ) b 
) a order by  SortCode
select qtkk,xh,Email,DepartmentName,RealName,xctype,EntryTime,jxts,gzts,kcts,sjts,bjts,case when cbts<=0 then 0 else cbts end as cbts,jbgz,jxgz,zwjt,gxbz,jrbt,xchj,cfbt,jj,tbbz,
		ps,zm,fd,jbf,scbt,qtzx,sjkk,bjkk,qtjx,ysgz,syysgz=(select isnull(ysgz,0) from Base_XZQC where StateDataTime=dateadd(M,-1,@startDate) and EndDataTime=dateadd(M,-1,@endDate) and realname=a.realname),dksbj,dkgzjj,dkgs,shkk,shzx,sfgz,ysgzcg,CostCenter,rs,sbrs,ysgzbm=(isnull((select sum(convert(decimal,ysgz)) from Base_XZQC qc where  qc.CostCenter=a.CostCenter and StateDataTime=@startDate and EndDataTime=@endDate),0)),
		sfgzbm=(isnull((select sum(sfgz) from Base_XZQC qc where qc.CostCenter=a.CostCenter and StateDataTime=@startDate and EndDataTime=@endDate),0)),dksbjbm=(isnull((select sum(dksbj) from Base_XZQC qc where qc.CostCenter=a.CostCenter and StateDataTime=@startDate and EndDataTime=@endDate),0)),dkgzjbm=(isnull((select sum(dkgzjj) from Base_XZQC qc where qc.CostCenter=a.CostCenter and StateDataTime=@startDate and EndDataTime=@endDate),0)),
	dksbm=(isnull((select sum(dkgs) from Base_XZQC qc where qc.CostCenter=a.CostCenter and StateDataTime=@startDate and EndDataTime=@endDate),0)),qtkkbm=(isnull((select sum(qtkk) from Base_XZQC qc where qc.CostCenter=a.CostCenter and StateDataTime=@startDate and EndDataTime=@endDate),0)),StateDataTime,EndDataTime,gxbt from Base_XZQC a where StateDataTime=@startDate and EndDataTime= @endDate
order by xh asc
", startDate, endDate, sql);
                DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
                return Content(dt.ToJson());
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public ActionResult QueryData(string year, string month, string keywords)
        {
            try
            {
                string sql = "";
                string startDate = DateTimeHelper.GetUpMonthDay(year, month, -1);
                string endDate = DateTimeHelper.GetUpMonthDay(year, month, 0);
                StringBuilder sb = new StringBuilder();

                if (keywords != "" && keywords != null)
                {
                    sql = " and RealName like '%" + keywords + "%'";
                }
                sb.AppendFormat(@"
declare @startDate date
declare @endDate date
set @startDate ='{0}'
SET @endDate = '{1}'
select qtkk,xh,Email,DepartmentName,RealName,xctype,EntryTime,jxts,gzts,kcts,sjts,bjts,case when cbts<=0 then 0 else cbts end as cbts,jbgz,jxgz,zwjt,gxbz,jrbt,xchj,cfbt,jj,tbbz,
		ps,zm,fd,jbf,scbt,qtzx,sjkk,bjkk,qtjx,ysgz,syysgz,dksbj,dkgzjj,dkgs,shkk,shzx,sfgz,ysgzcg,CostCenter,rs,sbrs,ysgzbm=(isnull((select sum(convert(decimal,ysgz)) from Base_XZQC qc where  qc.CostCenter=a.CostCenter and StateDataTime=@startDate and EndDataTime=@endDate),0)),
		sfgzbm=(isnull((select sum(sfgz) from Base_XZQC qc where qc.CostCenter=a.CostCenter and StateDataTime=@startDate and EndDataTime=@endDate),0)),dksbjbm=(isnull((select sum(dksbj) from Base_XZQC qc where qc.CostCenter=a.CostCenter and StateDataTime=@startDate and EndDataTime=@endDate),0)),dkgzjbm=(isnull((select sum(dkgzjj) from Base_XZQC qc where qc.CostCenter=a.CostCenter and StateDataTime=@startDate and EndDataTime=@endDate),0)),
	dksbm=(isnull((select sum(dkgs) from Base_XZQC qc where qc.CostCenter=a.CostCenter and StateDataTime=@startDate and EndDataTime=@endDate),0)),qtkkbm=(isnull((select sum(qtkk) from Base_XZQC qc where qc.CostCenter=a.CostCenter and StateDataTime=@startDate and EndDataTime=@endDate),0)),StateDataTime,EndDataTime,gxbt from Base_XZQC a where StateDataTime=@startDate and EndDataTime= @endDate
order by xh asc
", startDate, endDate, sql);
                DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
                return Content(dt.ToJson());
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public void Exportdata(string keywords, string year, string month)
        {
            string startDate = DateTimeHelper.GetUpMonthDay(year, month, -1);
            string endDate = DateTimeHelper.GetUpMonthDay(year, month, 0);
            string filename = "薪资清册" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            StringBuilder sb = new StringBuilder();
            string sqls = "";
            if (keywords != "")
            {
                sqls = @"and RealName like '%" + keywords + "%'";
            }
            sb.AppendFormat(@" 
declare @startDate date
declare @endDate date
set @startDate ='{0}'
SET @endDate = '{1}'
select xh,Email,DepartmentName,RealName,xctype,EntryTime,jxts,gzts,kcts,sjts,bjts,case when cbts<=0 then 0 else cbts end as cbts,jbgz,jxgz,zwjt,gxbz,jrbt,xchj,cfbt,jj,tbbz,
		ps,zm,fd,jbf,scbt,qtzx,sjkk,bjkk,qtjx,ysgz,syysgz,dksbj,dkgzjj,dkgs,shkk,shzx,sfgz=(ysgz-dksbj-dkgzjj-dkgs-shkk+shzx),CostCenter,rs,sbrs,ysgzbm=(isnull((select sum(convert(decimal,ysgz)) from Base_XZQC qc where  qc.CostCenter=a.CostCenter and StateDataTime=@startDate and EndDataTime=@endDate),0)),
		sfgzbm=(isnull((select sum(sfgz) from Base_XZQC qc where qc.CostCenter=a.CostCenter and StateDataTime=@startDate and EndDataTime=@endDate),0)),dksbjbm=(isnull((select sum(dksbj) from Base_XZQC qc where qc.CostCenter=a.CostCenter and StateDataTime=@startDate and EndDataTime=@endDate),0)),dkgzjbm=(isnull((select sum(dkgzjj) from Base_XZQC qc where qc.CostCenter=a.CostCenter and StateDataTime=@startDate and EndDataTime=@endDate),0)),
	dksbm=(isnull((select sum(dkgs) from Base_XZQC qc where qc.CostCenter=a.CostCenter and StateDataTime=@startDate and EndDataTime=@endDate),0)),qtkkbm=(isnull((select sum(qtkk) from Base_XZQC qc where qc.CostCenter=a.CostCenter and StateDataTime=@startDate and EndDataTime=@endDate),0)),@startDate as  StateDataTime, @endDate as EndDataTime  from Base_XZQC a where StateDataTime=@startDate and EndDataTime= @endDate
order by xh asc
", startDate, endDate, sqls);

            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());

            di2.Add(new int[] { 3, 0 }, dt);

            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\薪资清册.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "pass", null, di2);
            //filename = Server.UrlDecode("Proforma Invoice-" + fhEntity.FhDh + ".xls");//返回客户端文件名称
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }
        /// <summary>
        /// 发送工资条至个人邮箱
        /// </summary>
        /// <param name="Year"></param>
        /// <param name="playear"></param>
        /// <returns></returns>
        public ActionResult XZEmail(string Year, string playear, string isname)
        {
            DateTime ye = Convert.ToDateTime(Year);
            DateTime isyear = ye.AddMonths(-1);
            StringBuilder sb = new StringBuilder();
            string[] indeName = isname.Split(',');
            string issql = " and c.RealName='空' ";
            if (indeName.Length > 0)
            {
                for (int i = 0; i < indeName.Length; i++)
                {
                    if (i == 0)
                    {
                        issql = "and ( c.RealName ='" + indeName[i] + "'";
                    }
                    else
                    {
                        issql += " or c.RealName='" + indeName[i] + "' ";
                    }
                }
                issql += ")";
            }
            string sql = string.Format(@"select c.RealName,c.EntryTime,c.DepartmentName,jxts,jbgz,jxgz,zwjt,jrbt,cfbt,scbt,tbbz,jbf,gxbt,jj,bjkk,sjkk,qtzx,qtjx,dksbj,dkgzjj,dkgs,shzx,shkk,sfgz,c.Email as ownEmail from Base_XZQC c where StateDataTime='{0}'and EndDataTime='{1}'  {2}   ", Year, playear, issql);
            DataTable dtUser = DataFactory.Database().FindTableBySql(sql);
            string sbs = playear.Substring(0, 4);
            string sb1 = playear.Substring(5, 2);
            DateTime time1 = Convert.ToDateTime(playear);
            DateTime time2 = time1.AddMonths(+1);
            string sb2 = time2.ToString("yyyy-MM-dd");
            sb2 = sb2.Substring(5, 2);
            for (int i = 0; i < dtUser.Rows.Count; i++)
            {
                sb.Clear();
                sb.Append(@"您好！");
                sb.Append("<br/>");
                sb.Append(@"您" + sbs + "年" + sb1 + "月的薪资明细如下，请注意查收，并严格遵守薪资保密的规定。");
                sb.Append("<br/>");
                sb.Append(@"如果您对" + sb1 + "月薪酬有任何疑问，请在" + sb2 + "月25日前向HR反馈,本月奖金涉及的个人所得税在工资中扣除。");
                sb.Append("<br/>");
                sb.Append("<table class=\"MsoTableGrid\" border=\"1\" cellspacing=\"0\" cellpadding=\"0\" style=\"border-collapse:collapse; border: none\"><tbody><tr style=\"height:22.7pt\" ><td width = \"553\" colspan=\"4\" style=\"width:414.8pt;border:solid windowtext 1.0pt;background:#BDD6EE;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><b><span style=\"font-size:9.0pt;;\"> 员工信息 <span lang=\"EN-US\"><o:p></o:p></span></span></b></p></td></tr>");
                sb.Append("<tr style=\"height:22.7pt\"><td width=\"138\" style=\"width:103.7pt;border:solid windowtext 1.0pt;border-top:none;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span style = \"font-size:9.0pt;;\">姓<span lang=\"EN-US\">&nbsp;</span>名<span lang=\"EN-US\"><o:p></o:p></span></span></p></td><td width =\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span style=\"font-size:9.0pt;;\"> " + dtUser.Rows[i]["RealName"].ToString() + " </span ><span lang=\"EN-US\" style=\"font-size:9.0pt;;\"><o:p></o:p></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span style =\"font-size:9.0pt;;\"> 入职日期 <span lang=\"EN-US\"><o:p></o:p></span></span></p></td><td width =\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span lang =\"EN-US\" style=\"font-size:9.0pt;;\">" + Convert.ToDateTime(dtUser.Rows[i]["EntryTime"]).ToShortDateString() + "</span><span lang =\"EN-US\" style=\"font-size:9.0pt;;\"><o:p></o:p></span></p></td></tr>");
                sb.Append("<tr style =\"height:22.7pt\"><td width =\"138\" style=\"width:103.7pt;border:solid windowtext 1.0pt;border-top:none;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span style=\" font-size:9.0pt;;\"> 部 <span lang=\"EN-US\">&nbsp;</span>门<span lang=\"EN-US\"><o:p></o:p></span></span></p></td><td width =\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span lang=\"EN-US\" style=\"font-size:9.0pt;;\">" + dtUser.Rows[i]["DepartmentName"].ToString() + "</span><span lang=\"EN-US\" style=\"font-size:9.0pt;;\"><o:p></o:p></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span style=\"font-size:9.0pt;;\"> 计薪天数 <span lang=\"EN-US\"><o:p></o:p></span></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span lang=\"EN-US\" style=\"font-size:9.0pt;;\">" + dtUser.Rows[i]["jxts"].ToString() + "</span><span lang=\"EN-US\" style=\"font-size:9.0pt;;\"><o:p></o:p></span></p></td></tr>");
                sb.Append("<tr style=\"height:22.7pt\"><td width =\"553\" colspan =\"4\" style=\"width:414.8pt;border:solid windowtext 1.0pt;border-top:none;background:#BDD6EE;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><b><span style =\"font-size:9.0pt;;\"> 当月收入明细（元）<span lang =\"EN-US\" ><o:p></o:p></span></span></b></p></td></tr><tr style =\"height:22.7pt\"><td width=\"138\" style=\"width:103.7pt;border:solid windowtext 1.0pt;border-top:none;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span style=\"font-size:9.0pt;;\"> 基本工资 <span lang=\"EN-US\"><o:p></o:p></span></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span lang=\"EN-US\" style=\"font-size:9.0pt;;\">" + dtUser.Rows[i]["jbgz"].ToString() + "</span><span lang=\"EN-US\" style=\"font-size:9.0pt;;\"><o:p></o:p></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span style=\"font-size:9.0pt;;\"> 绩效工资 <span lang=\"EN-US\"><o:p></o:p></span></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span lang=\"EN-US\" style=\"font-size:9.0pt;;\">" + dtUser.Rows[i]["jxgz"].ToString() + "</span><span lang=\"EN-US\" style=\"font-size:9.0pt;;\"><o:p></o:p></span></p></td></tr>");
                sb.Append("<tr style=\"height:22.7pt\"><td width=\"138\" style=\"width:103.7pt;border:solid windowtext 1.0pt;border-top:none;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\" ><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span style=\"font-size:9.0pt;;\" > 职务津贴 <span lang=\"EN-US\"><o:p></o:p></span></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span lang=\"EN-US\" style=\"font-size:9.0pt ; ;  \">" + dtUser.Rows[i]["zwjt"].ToString() + "</span><span lang=\"EN-US\" style=\"font-size:9.0pt;;\"><o:p></o:p></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span style=\"font-size:9.0pt;;\" > 兼任补贴 <span lang=\"EN-US\"><o:p></o:p></span></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span lang=\"EN-US\" style=\"font-size:9.0pt;;\">" + dtUser.Rows[i]["jrbt"].ToString() + "</span><span lang=\"EN-US\" style=\"font-size:9.0pt;;\"><o:p></o:p></span></p></td></tr>");
                sb.Append("<tr style=\"height:22.7pt\"><td width=\"138\" style=\"width:103.7pt;border:solid windowtext 1.0pt;border-top:none;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span style=\"font-size:9.0pt;;\" > 餐费补贴 <span lang=\"EN-US\"><o:p></o:p></span></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span lang=\"EN-US\" style=\"font-size:9.0pt;;\">" + dtUser.Rows[i]["cfbt"].ToString() + "</span><span lang=\"EN-US\" style=\"font-size:9.0pt;;\"><o:p></o:p></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span style=\"font-size:9.0pt;;\"> 私车公用补贴 <span lang=\"EN-US\"><o:p></o:p></span></span></p></td><td width= \"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span lang=\"EN-US\" style=\"font-size:9.0pt;;\">" + dtUser.Rows[i]["scbt"].ToString() + "</span><span lang=\"EN-US\" style=\"font-size:9.0pt;;\"><o:p></o:p></span></p></td></tr>");
                sb.Append("<tr style=\"height:22.7pt\"><td width=\"138\" style=\"width:103.7pt;border:solid windowtext 1.0pt;border-top:none;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span style=\"font-size:9.0pt;;\" > 倒班补贴 <span lang=\"EN-US\"><o:p></o:p></span></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span lang=\"EN-US\" style=\"font-size:9.0pt;;;;\">" + dtUser.Rows[i]["tbbz"].ToString() + "</span><span lang=\"EN-US\" style=\"font-size:9.0pt;;\"><o:p></o:p></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span style=\"font-size:9.0pt;;\"> 加班费 <span lang=\"EN-US\"><o:p></o:p></span></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span lang=\"EN-US\" style=\"font-size:9.0pt;;;;\">" + dtUser.Rows[i]["jbf"].ToString() + "</span><span lang=\"EN-US\" style=\"font-size:9.0pt;;\"><o:p></o:p></span></p></td></tr>");
                sb.Append("<tr style=\"height:22.7pt\"><td width=\"138\" style=\"width:103.7pt;border:solid windowtext 1.0pt;border-top:none;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span style=\"font-size:9.0pt;;\"> 其他补贴 <span lang=\"EN-US\"><o:p></o:p></span></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span lang=\"EN-US\" style=\"font-size:9.0pt;;\">" + dtUser.Rows[i]["gxbt"].ToString() + "</span><span lang=\"EN-US\" style=\"font-size:9.0pt;;\"><o:p></o:p></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span style=\"font-size:9.0pt;;\"> 报酬奖金 <span lang=\"EN-US\"><o:p></o:p></span></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span lang=\"EN-US\" style=\"font-size:9.0pt;;\"><o:p>" + dtUser.Rows[i]["jj"].ToString() + "</o:p></span></p></td></tr>");
                sb.Append("<tr style=\"height:22.7pt\"><td width=\"138\" style=\"width:103.7pt;border:solid windowtext 1.0pt;border-top:none;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\" ><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span style=\"font-size:9.0pt;;\"> 病假扣款 <span lang=\"EN-US\"><o:p></o:p></span></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span lang=\"EN-US\" style=\"font-size:9.0pt;;\">" + dtUser.Rows[i]["bjkk"].ToString() + "</span><span lang=\"EN-US\" style=\"font-size:9.0pt;;\"><o:p></o:p></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span style=\"font-size:9.0pt;;\"> 事假扣款 <span lang=\"EN-US\"><o:p></o:p></span></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span lang=\"EN-US\" style=\"font-size:9.0pt;;\">" + dtUser.Rows[i]["sjkk"].ToString() + "</span><span lang=\"EN-US\" style=\"font-size:9.0pt;;\"><o:p></o:p></span></p></td></tr>");
                sb.Append("<tr style=\"height:22.7pt\"><td width=\"138\" style=\"width:103.7pt;border:solid windowtext 1.0pt;border-top:none;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span style=\"font-size:9.0pt;;\"> 其他增项 <span lang=\"EN-US\"><o:p></o:p></span></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span lang=\"EN-US\" style=\"font-size:9.0pt;;\">" + dtUser.Rows[i]["qtzx"].ToString() + "</span><span lang=\"EN-US\" style=\"font-size:9.0pt;;\"><o:p></o:p></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span style=\"font-size:9.0pt;;\"> 其他减项 <span lang=\"EN-US\"><o:p></o:p></span></span></p></td><td width = \"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span lang=\"EN-US\" style=\"font-size:9.0pt;;\">" + dtUser.Rows[i]["qtjx"].ToString() + "</span><span lang=\"EN-US\" style=\"font-size:9.0pt;;\"><o:p></o:p></span></p></td></tr>");
                sb.Append("<tr style=\"height:22.7pt\"><td width=\"553\" colspan=\"4\" style=\"width:414.8pt;border:solid windowtext 1.0pt;border-top:none;background:#BDD6EE;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><b><span style=\"font-size:9.0pt;;\"> 代扣项目明细（元）<span lang=\"EN-US\"><o:p></o:p></span></span></b></p></td></tr>");
                sb.Append("<tr style=\"height:22.7pt\"><td width=\"138\" style=\"width:103.7pt;border:solid windowtext 1.0pt;border-top:none;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span style=\"font-size:9.0pt;;\"> 代扣社保费 <span lang=\"EN-US\"><o:p></o:p></span></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span lang=\"EN-US\" style=\"font-size:9.0pt;;\">" + dtUser.Rows[i]["dksbj"].ToString() + "</span><span lang=\"EN-US\" style=\"font-size:9.0pt;;\"><o:p></o:p></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span style=\"font-size:9.0pt;;\"> 代扣公积金 <span lang=\"EN-US\"><o:p></o:p></span></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span lang=\"EN-US\" style=\"font-size:9.0pt;;\">" + dtUser.Rows[i]["dkgzjj"].ToString() + "</span><span lang=\"EN-US\" style=\"font-size:9.0pt;;\"><o:p></o:p></span></p></td></tr>");
                sb.Append("<tr style=\"height:22.7pt\"><td width=\"138\" style=\"width:103.7pt;border:solid windowtext 1.0pt;border-top:none;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span style=\"font-size:9.0pt;;\"> 代扣个税 <span lang=\"EN-US\"><o:p></o:p></span></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span lang=\"EN-US\" style=\"font-size:9.0pt;;\">" + dtUser.Rows[i]["dkgs"].ToString() + "</span><span lang=\"EN-US\" style=\"font-size:9.0pt;;\"><o:p></o:p></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span lang=\"EN-US\" style=\"font-size:9.0pt;;\"><o:p>&nbsp;</o:p></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span lang=\"EN-US\" style=\"font-size:9.0pt;;\"><o:p>&nbsp;</o:p></span></p></td></tr>");
                sb.Append("<tr style=\"height:22.7pt\"><td width=\"553\" colspan=\"4\" style=\"width:414.8pt;border:solid windowtext 1.0pt;border-top:none;background:#BDD6EE;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><b><span style=\"font-size:9.0pt;;\"> 税后增减明细（元）<span lang=\"EN-US\"><o:p></o:p></span></span></b></p></td></tr>");
                sb.Append("<tr style=\"height:22.7pt\"><td width=\"138\" style=\"width:103.7pt;border:solid windowtext 1.0pt;border-top:none;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span style=\"font-size:9.0pt;;\" > 税后增项 <span lang=\"EN-US\"><o:p></o:p></span></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span lang=\"EN-US\" style=\"font-size:9.0pt;;\">" + dtUser.Rows[i]["shzx"].ToString() + "</span><span lang=\"EN-US\" style=\"font-size:9.0pt;;\"><o:p></o:p></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span style=\"font-size:9.0pt;;\"> 税后扣款 <span lang=\"EN-US\"><o:p></o:p></span></span></p></td><td width=\"138\" style=\"width:103.7pt;border-top:none;border-left:none;border-bottom:solid windowtext 1.0pt;border-right:solid windowtext 1.0pt;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span lang=\"EN-US\" style=\"font-size:9.0pt;;\">" + dtUser.Rows[i]["shkk"].ToString() + "</span><span lang=\"EN-US\" style=\"font-size:9.0pt;;\"><o:p></o:p></span></p></td></tr>");
                sb.Append("<tr style=\"height:22.7pt\"><td width=\"553\" colspan=\"4\" style=\"width:414.8pt;border:solid windowtext 1.0pt;border-top:none;background:#BDD6EE;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><b><span style=\"font-size:9.0pt;;\"> 实发工资（元）<span lang=\"EN-US\"><o:p></o:p></span></span></b></p></td></tr><tr style=\"height:22.7pt\"><td width=\"553\" colspan=\"4\" style=\"width:414.8pt;border:solid windowtext 1.0pt;border-top:none;padding:0cm 5.4pt 0cm 5.4pt;height:22.7pt\"><p class=\"MsoNormal\" align=\"center\" style=\"text-align:center\"><span lang=\"EN-US\" style=\"font-size:9.0pt;;\">" + dtUser.Rows[i]["sfgz"].ToString() + "</span><span lang=\"EN-US\" style=\"font-size:9.0pt;;\"><o:p></o:p></span></p></td></tr></tbody></table>");
                string sqlHistory = string.Format(@"select YEAR(EndDataTime) AS 年份,MONTH(EndDataTime) AS 月份,sfgz from Base_XZQC where RealName='{0}' 
order by StateDataTime desc", dtUser.Rows[i]["RealName"].ToString());
                DataTable dtHistory = DataFactory.Database().FindTableBySql(sqlHistory);
                string gridtableStyle = @"font-family: verdana,arial,sans-serif;
                          font-size:15px;
                          color:#333333;
                          border-width: 1px;
                          border-color: #666666;
                          border-collapse: collapse;";
                string thStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #97CBFF;";
                string tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";
                sb.Append("</br>");
                sb.Append("<table style=\"" + gridtableStyle + "\">");
                sb.Append("<tr>");
                sb.Append("<th style='" + thStyle + "'>年份</th>");
                sb.Append("<th style='" + thStyle + "'>月份</th>");
                sb.Append("<th style='" + thStyle + "'>实发工资（元）</th>");
                sb.Append("</tr>");
                if (DataHelper.IsExistRows(dtHistory))
                {
                    for (int k = 0; k < dtHistory.Rows.Count; k++)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtHistory.Rows[k]["年份"].ToString()+"</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtHistory.Rows[k]["月份"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtHistory.Rows[k]["sfgz"].ToString() + "</td>");
                        sb.Append("</tr>");
                    }
                }
                sb.Append("</table>");
                if (dtUser.Rows[i]["ownEmail"].ToString() != "N/A" && dtUser.Rows[i]["ownEmail"].ToString() != "")
                {
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { dtUser.Rows[i]["ownEmail"].ToString() }, null, null, null, "" + sbs + "年" + sb1 + "月工资单", sb.ToString());
                }
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = "发送成功！" }.ToString());
        }

        /// <summary>
        /// 发送薪资清册审批通知至老板邮箱
        /// </summary>
        /// <param name="Year"></param>
        /// <param name="playear"></param>
        /// <returns></returns>
        public ActionResult XZEmailCEO()
        {
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "peter.tang@herm-archer.com" }, null, new List<string> { "kyle.sun@herm-archer.com" }, null, DateTime.Now.Year + "年" + DateTime.Now.Month + "月薪资清册审批通知", @"老板您好，</br>
      "+ DateTime.Now.Year + "年" + DateTime.Now.Month + "月薪资HR已经核算完成，请您进入薪资软件中审核。</br>此为系统自动通知，请勿回复。</br>OA");
            return Content(new JsonMessage { Success = true, Code = "1", Message = "发送成功！" }.ToString());
        }

        public ActionResult Yjindex()
        {
            return View();
        }
        public ActionResult GridPageJsonNew20()
        {
            try
            {
               
                StringBuilder sb = new StringBuilder();

                sb.AppendFormat(@"
select 类型 as a1,[客户/供应商]as a2,HAT订单 as a3,行号 as a4,HAT料号 as a5,'' as a6,尚未完结量 as a7,单价 as a8,金额 as a9,币别 as a10,[预计收/发货日期] as a11
,[收/支] as a12,是否逾期 as a13,逾期订单总额 as a14,账期 as a15 from (
select '销售订单' as 类型,b.soldto as '客户/供应商',b.SalesOrd 'HAT订单',a.Line '行号',
a.ItemNum 'HAT料号',--(select refno from [10.2.50.32].[YZDB_LJQXTBGZS].[dbo].[OA_SalesFXFormDetail] where salesid=a.SalesOrd and line=a.Line) '客户件码',
a.QtyOrded-a.QtyShipped '尚未完结量',a.ListPrice '单价',(a.QtyOrded-a.QtyShipped) * a.ListPrice '金额',
b.curr '币别',a.DueDate '预计收/发货日期','收' '收/支',case when getdate()>a.DueDate then '是' else '否' end '是否逾期',
(case when b.curr='CNY' then a.ListPrice else a.ListPrice * (select ExchRate2 from QADProd.[dbo].[ExchRateMaster] 
				where Start<b.DueDate and EndDate > b.DueDate and b.Curr=Cur1) end) * Convert(decimal(18,2),(a.QtyOrded-a.QtyShipped)) '逾期订单总额',

case f.FkWay 
when '发货30天' then CONVERT(varchar(100), dateadd(day,30,a.DueDate) , 23)
when '发货60天' then CONVERT(varchar(100), dateadd(day,60,a.DueDate) , 23)
when '发货后90天' then CONVERT(varchar(100), dateadd(day,90,a.DueDate) , 23)
when '发货后120天' then CONVERT(varchar(100), dateadd(day,120,a.DueDate) , 23) 
when '发货45天' then CONVERT(varchar(100), dateadd(day,45,a.DueDate) , 23)
else CONVERT(varchar(100), getdate(), 23) end as '账期'
from QADProd.dbo.SalesOrdDetail a 
left join QADProd.dbo.SalesOrdMaster b on a.SalesOrd=b.SalesOrd
left join C_CRM_Customer f on b.SoldTo=f.QADCusID
where a.QtyOrded>a.QtyShipped

union all
select '采购订单' as 类型,b.Supp '客户/供应商',b.PurOrd  'HAT订单',a.Line '行号',a.ItemNum 'HAT料号',a.QtyOrded-a.QtyReceived '尚未完结量',a.PurCost '单价', a.PurCost * (a.QtyOrded-a.QtyReceived) '金额',b.Curr '币别',
b.DueDate '预计收/发货日期', '支' '收/支',case when getdate()>a.DueDate then '是' else '否' end '是否逾期', a.PurCost * (a.QtyOrded-a.QtyReceived) '逾期订单总额',
CONVERT(varchar(100), dateadd(day,60,a.DueDate) , 23)  as '账期'
from QADProd.dbo.PurOrdDetail a 
left join  QADProd.dbo.PurOrdMaster b on a.PurOrd=b.PurOrd
where a.Status <> 'C' and a.Status <> 'c' and b.Status <> 'C' and b.Status<>'c' and b.OrdDate >= '2018-01-01' 
) t
 ");


                DataTable dt = DataFactory.Database("MYOA_SqlServer").FindTableBySql(sb.ToString());

                return Content(dt.ToJson());
            }
            catch (Exception e)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + e.Message);
                return null;
            }
        }
        public void Exportdata5(string keywords, string Year, string playear)
        {
            DataTable isdt = Excelfile();
            DataTable isdt1 = Excelfile1();
            string filename = "预计订单" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@" 
select 类型 as a1,[客户/供应商]as a2,HAT订单 as a3,行号 as a4,HAT料号 as a5,'' as a6,尚未完结量 as a7,单价 as a8,金额 as a9,币别 as a10,[预计收/发货日期] as a11
,[收/支] as a12,是否逾期 as a13,逾期订单总额 as a14,账期 as a15 from (
select '销售订单' as 类型,b.soldto as '客户/供应商',b.SalesOrd 'HAT订单',a.Line '行号',
a.ItemNum 'HAT料号',--(select refno from [10.2.50.32].[YZDB_LJQXTBGZS].[dbo].[OA_SalesFXFormDetail] where salesid=a.SalesOrd and line=a.Line) '客户件码',
a.QtyOrded-a.QtyShipped '尚未完结量',a.ListPrice '单价',(a.QtyOrded-a.QtyShipped) * a.ListPrice '金额',
b.curr '币别',a.DueDate '预计收/发货日期','收' '收/支',case when getdate()>a.DueDate then '是' else '否' end '是否逾期',
(case when b.curr='CNY' then a.ListPrice else a.ListPrice * (select ExchRate2 from QADProd.[dbo].[ExchRateMaster] 
				where Start<b.DueDate and EndDate > b.DueDate and b.Curr=Cur1) end) * Convert(decimal(18,2),(a.QtyOrded-a.QtyShipped)) '逾期订单总额',

case f.FkWay 
when '发货30天' then CONVERT(varchar(100), dateadd(day,30,a.DueDate) , 23)
when '发货60天' then CONVERT(varchar(100), dateadd(day,60,a.DueDate) , 23)
when '发货后90天' then CONVERT(varchar(100), dateadd(day,90,a.DueDate) , 23)
when '发货后120天' then CONVERT(varchar(100), dateadd(day,120,a.DueDate) , 23) 
when '发货45天' then CONVERT(varchar(100), dateadd(day,45,a.DueDate) , 23)
else CONVERT(varchar(100), getdate(), 23) end as '账期'
from QADProd.dbo.SalesOrdDetail a 
left join QADProd.dbo.SalesOrdMaster b on a.SalesOrd=b.SalesOrd
left join C_CRM_Customer f on b.SoldTo=f.QADCusID
where a.QtyOrded>a.QtyShipped

union all
select '采购订单' as 类型,b.Supp '客户/供应商',b.PurOrd  'HAT订单',a.Line '行号',a.ItemNum 'HAT料号',a.QtyOrded-a.QtyReceived '尚未完结量',a.PurCost '单价', a.PurCost * (a.QtyOrded-a.QtyReceived) '金额',b.Curr '币别',
b.DueDate '预计收/发货日期', '支' '收/支',case when getdate()>a.DueDate then '是' else '否' end '是否逾期', a.PurCost * (a.QtyOrded-a.QtyReceived) '逾期订单总额',
CONVERT(varchar(100), dateadd(day,60,a.DueDate) , 23)  as '账期'
from QADProd.dbo.PurOrdDetail a 
left join  QADProd.dbo.PurOrdMaster b on a.PurOrd=b.PurOrd
where a.Status <> 'C' and a.Status <> 'c' and b.Status <> 'C' and b.Status<>'c' and b.OrdDate >= '2018-01-01' 
) t
");
            DataTable dt = DataFactory.Database("MYOA_SqlServer").FindTableBySql(sb.ToString());

            string sqls = string.Format(@"select top 1 ExchRate2 from QADProd.[dbo].[ExchRateMaster] 
				where  Cur1='USD'
				order by Start desc ");
            DataTable dou = DataFactory.Database("MYOA_SqlServer").FindTableBySql(sqls.ToString());
            string nams = DateTime.Now.ToString("yyyy-MM");
           
            for (int i = 0; i < 12; i++)
            {
                string nam = DateTime.Now.AddMonths(i).ToString("yyyy-MM");
                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    
                  string nam1=  Convert.ToDateTime(dt.Rows[j]["a15"]).ToString("yyyy-MM");
                    dt.Rows[j]["a7"] = System.Decimal.Round(Convert.ToDecimal(dt.Rows[j]["a7"]), 2);
                    dt.Rows[j]["a8"] = System.Decimal.Round(Convert.ToDecimal(dt.Rows[j]["a8"]), 2);
                    dt.Rows[j]["a9"] = System.Decimal.Round(Convert.ToDecimal(dt.Rows[j]["a9"]), 2);
                    if (Convert.ToDateTime(nam1) >= Convert.ToDateTime(nams))
                    {
                        if (dt.Rows[j]["a14"].ToString()!="")
                        {
                            dt.Rows[j]["a14"] = System.Decimal.Round(Convert.ToDecimal(dt.Rows[j]["a14"]), 2);
                        }
                    }
                    else
                    {

                        di1.Add(new int[] { 2, 14}, dt.Rows[j]["a14"].ToString());
                    }
                    if (nam== nam1)
                    {
                     
                        di1.Add(new int[] { 2+j, 14 + i }, dt.Rows[j]["a14"].ToString());

                    }
                   
                }
                List<string> liss = new List<string>();
               
                for (int g = 0; g < isdt.Rows.Count; g++)
                {
                    string dtnms = "20" + isdt.Rows[g]["账款到期日"].ToString().Substring(0, 2)+"-";
                    string det = isdt.Rows[g]["账款到期日"].ToString().Substring(2, 2);
                    string namet = dtnms+ det;
                    if (nam== namet)
                    {
                        di1.Add(new int[] { 4 + dt.Rows.Count + g, 12 }, "否");
                        di1.Add(new int[] { 4 + dt.Rows.Count+ g, 14 + i }, isdt.Rows[g]["合计金额"].ToString());
                    }
                    int num = 0;
                    for (int y = 0; y < 12; y++)
                    {
                        string tis = DateTime.Now.AddMonths(y).ToString("yyyy-MM");
                        liss.Add(tis);
                        if (namet==tis)
                        {
                            
                           // di1.Add(new int[] { 4 + dt.Rows.Count + g, 13 }, isdt.Rows[g]["合计金额"].ToString());
                            di1.Add(new int[] { 4 + dt.Rows.Count + g, 12 }, "否");
                        }
                        else
                        {
                            num += 1;
                        }
                    }
                    if (num==12)
                    {
                        di1.Add(new int[] { 4 + dt.Rows.Count + g, 13 }, isdt.Rows[g]["合计金额"].ToString());
                        di1.Add(new int[] { 4 + dt.Rows.Count + g, 12 }, "是");
                    }
                     

                }
               
                for (int p = 0; p < isdt1.Rows.Count; p++)
                {
                    string dtnms = "20" + isdt1.Rows[p]["账款到期日"].ToString().Substring(0, 2)+"-";
                    string det = isdt1.Rows[p]["账款到期日"].ToString().Substring(2, 2);
                    string namet = dtnms+ det;
                    if (nam == namet)
                    {
                        di1.Add(new int[] { 4 + dt.Rows.Count + isdt.Rows.Count + p, 12 }, "否");
                        double coun = Convert.ToDouble(isdt1.Rows[p]["合计金额"]) * Convert.ToDouble(dou.Rows[0]["ExchRate2"]);
                        di1.Add(new int[] { 4 + dt.Rows.Count+ isdt.Rows.Count + p, 14 + i },coun.ToString());
                    }
                    int sum = 0;
                    for (int y = 0; y < 12; y++)
                    {
                        string tis = DateTime.Now.AddMonths(y).ToString("yyyy-MM");
                        if (namet==tis)
                        {
                           // di1.Add(new int[] { 4 + dt.Rows.Count + isdt.Rows.Count + p, 13 }, isdt1.Rows[p]["合计金额"].ToString());
                            di1.Add(new int[] { 4 + dt.Rows.Count + isdt.Rows.Count + p, 12 }, "否");
                        }
                        else
                        {
                            sum += 1;
                        }
                    }
                    if (sum == 12)
                    {
                        double coun = Convert.ToDouble(isdt1.Rows[p]["合计金额"]) * Convert.ToDouble(dou.Rows[0]["ExchRate2"]);
                        di1.Add(new int[] { 4 + dt.Rows.Count + isdt.Rows.Count + p, 13 }, coun.ToString());
                        di1.Add(new int[] { 4 + dt.Rows.Count + isdt.Rows.Count + p, 12 }, "是");
                    }

                }
                di1.Add(new int[] { 1, 14+i },nam);
            }
            //di1.Add(new int[] { 1, 14 + i }, isdt);
            dt.Columns.Remove("a15");
            dt.Columns.Remove("a14");
            di2.Add(new int[] { 2, 0 },dt);
            int count = dt.Rows.Count + 4;
            int count1 = dt.Rows.Count + 4+ isdt.Rows.Count;
            for (int i = 0; i < isdt.Rows.Count; i++)
            {
                di1.Add(new int[] { count + i, 1 }, isdt.Rows[i]["客户简称"].ToString());
                di1.Add(new int[] { count + i, 2 }, isdt.Rows[i]["发货单号"].ToString());
                di1.Add(new int[] { count + i, 8 }, isdt.Rows[i]["合计金额"].ToString());
                di1.Add(new int[] { count + i, 9 }, isdt.Rows[i]["币别"].ToString());
                di1.Add(new int[] { count + i, 0 }, "销售订单");
                di1.Add(new int[] { count + i, 11 }, "收");
            }
            for (int i = 0; i < isdt1.Rows.Count; i++)
            {
                di1.Add(new int[] { count1 + i, 1 }, isdt1.Rows[i]["客户简称"].ToString());
                di1.Add(new int[] { count1 + i, 2 }, isdt1.Rows[i]["发货单号"].ToString());
                di1.Add(new int[] { count1 + i, 8 }, isdt1.Rows[i]["合计金额"].ToString());
                di1.Add(new int[] { count1 + i, 9 }, isdt1.Rows[i]["币别"].ToString());
                di1.Add(new int[] { count1 + i, 0 }, "销售订单");
                di1.Add(new int[] { count1 + i, 11 }, "收");
            }
            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\预计订单收支情况表.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "1905", di1, di2);
            //filename = Server.UrlDecode("Proforma Invoice-" + fhEntity.FhDh + ".xls");//返回客户端文件名称
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }
        public DataTable Excelfile()
        {
            string sql = string.Format(@"select a.id, KName,Arrears,Arrearsq,invoicenumberone,fhdate,currency,zkdate,invoicenumber,amount,CustomerName,OrdType
                        from OA_Arrearstime as a 
                        left join 
						(select CustomerShortName,CustomerName,OrdType from [10.2.50.27].MYOA.dbo.C_CRM_Customer) as d
						on d.CustomerShortName = a.KName where a.fstate <> '2' and OrdType ='内销'   order by currency,KName");
            DataTable dtTable = DataFactory.Database().FindTableBySql(sql);
            string dis = "内销,出口";
            string[] disTable = dis.Split(',');
            string time = DateTime.Now.ToString("yyyy-MM-dd");
            string name = DateTime.Now.ToString("yyyyMMddhhmmss") + HAWebMvc.Util.GuidUtil.NewGuid(5);
            DataTable dtNew = new DataTable();
            dtNew.Columns.Add("客户简称", typeof(string));
            dtNew.Columns.Add("发货单号", typeof(string));
            dtNew.Columns.Add("发货日期", typeof(string));
            dtNew.Columns.Add("销售单号", typeof(string));
            dtNew.Columns.Add("客户PO", typeof(string));
            dtNew.Columns.Add("客户件码", typeof(string));
            dtNew.Columns.Add("HAT件码", typeof(string));
            dtNew.Columns.Add("数量", typeof(string));
            dtNew.Columns.Add("单价", typeof(string));
            dtNew.Columns.Add("金额", typeof(string));
            dtNew.Columns.Add("合计金额", typeof(string));
            dtNew.Columns.Add("已收款", typeof(string));
            dtNew.Columns.Add("总欠款金额", typeof(string));
            dtNew.Columns.Add("未逾期金额", typeof(string));
            dtNew.Columns.Add("逾期金额", typeof(string));
            dtNew.Columns.Add("币别", typeof(string));
            dtNew.Columns.Add("账款到期日", typeof(string));
            dtNew.Columns.Add("逾期天数", typeof(string));
            dtNew.Columns.Add("发票号", typeof(string));

            if (DataHelper.IsExistRows(dtTable))
            {
                DataView dv = new DataView(dtTable);
                DataTable distinctTable = dv.ToTable(true, "kname");//根据客户名称去重
                double SumJe = 0,//总欠款美元
                    SumJeCNY = 0,//总欠款人民币
                    Zsk = 0,//总收款美元
                    ZskCNY = 0,//总收款人名币
                    HkzeCNY = 0,
                    HkZe = 0;

                int rows = 0,
                    t = 0;
                for (int w = 0; w < distinctTable.Rows.Count; w++)
                {
                    double khwyqCNY = 0,
                        KHkzeCNY = 0,
                        KHkzeUSD = 0,
                    KhYqCNY = 0,
                    KhWyqUSD = 0,
                    KhyqUSD = 0,
                    khZqkUSD = 0,
                    khzsk = 0,
                    khzskCNY = 0,
                    khZqkCNY = 0;
                    DataRow[] drs1 = dtTable.Select("kname = '" + distinctTable.Rows[w]["kname"].ToString() + "' ");//根据客户名称筛选数据
                    DataTable newdtTable = new DataTable();
                    newdtTable = dtTable.Clone();
                    for (int i = 0; i < drs1.Length; i++)
                    {
                        newdtTable.ImportRow((DataRow)drs1[i]);//进行赋值
                    }
                    #region  计算金额并赋值
                    for (int i = 0; i < newdtTable.Rows.Count; i++)
                    {
                        #region 单个客户计算总欠款金额，未逾期金额，逾期金额
                        StringBuilder sbt = new StringBuilder();
                        sbt.AppendFormat(@"select KName,zqk,currency,yq,wyq,CustomerName,OrdType from (select KName,(sum(cast(amount as decimal(18,2))) - SUM(cast(Arrearsq as decimal(18,2))) )as zqk,currency
                        from OA_Arrearstime where fstate <> '2'and currency ='{1}' group by KName,currency) as a
                        left join
                        (select KName as n,(sum(cast(amount as decimal(18,2))) - SUM(cast(Arrearsq as decimal(18,2))) )as yq
                        from OA_Arrearstime where fstate <> '2' and ZKdate < '{0}'and currency ='{1}'
                        group by KName) as b
                        on a.KName = b.n
                        left join 
                        (select KName as t,(sum(cast(Arrears as decimal(18,2))) - SUM(cast(Arrearsq as decimal(18,2))) )as wyq
                        from OA_Arrearstime where fstate <> '2' and ZKdate > '{0}'and currency ='{1}'
                        group by KName) as c
                        on a.KName =c.t
                        left join 
						(select CustomerShortName,CustomerName,OrdType from [10.2.50.27].MYOA.dbo.C_CRM_Customer) as d
						on d.CustomerShortName = a.KName where currency ='{1}' and KName='{2}'", Convert.ToDateTime(time).ToString("yyyy-MM-dd"), newdtTable.Rows[i]["currency"].ToString(), distinctTable.Rows[w]["kname"]);
                        DataTable liste = DataFactory.Database().FindTableBySql(sbt.ToString());
                        #endregion
                        #region 查询发票明细
                        StringBuilder sb = new StringBuilder();
                        sb.AppendFormat(@"select customercode,hat,customerpo,saleno,price,shipment,totalamount from OA_RebleThree WHERE mainid ='{0}'", newdtTable.Rows[i]["id"].ToString());
                        DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());

                        int day = 0;//逾期天数

                        DataRow dr = dtNew.NewRow();
                        dr["客户简称"] = newdtTable.Rows[i]["kname"].ToString();
                        dr["发货单号"] = newdtTable.Rows[i]["invoicenumberone"].ToString();
                        dr["发货日期"] = (Convert.ToDateTime(newdtTable.Rows[i]["fhdate"].ToString())).ToString("yyMMdd");
                        dr["合计金额"] = newdtTable.Rows[i]["amount"].ToString();
                        dr["已收款"] = (Convert.ToDouble(newdtTable.Rows[i]["Arrearsq"])).ToString("f2").Replace("-", "");
                        dr["总欠款金额"] = (Convert.ToDouble(newdtTable.Rows[i]["amount"].ToString()) - Convert.ToDouble(newdtTable.Rows[i]["Arrearsq"].ToString())).ToString("f2");
                        //根据币种判断，进行单个客户的总额计算。
                        if (newdtTable.Rows[i]["currency"].ToString() == "人民币（CNY）")
                        {
                            khwyqCNY = Convert.ToDouble(!string.IsNullOrEmpty(liste.Rows[0]["wyq"].ToString()) ? Convert.ToDouble(liste.Rows[0]["wyq"].ToString()) : 0);
                            KhYqCNY = Convert.ToDouble(!string.IsNullOrEmpty(liste.Rows[0]["yq"].ToString()) ? Convert.ToDouble(liste.Rows[0]["yq"].ToString()) : 0);
                            khZqkCNY = Convert.ToDouble(!string.IsNullOrEmpty(liste.Rows[0]["zqk"].ToString()) ? Convert.ToDouble(liste.Rows[0]["zqk"].ToString()) : 0);
                            dr["币别"] = "CNY";
                        }
                        else if (newdtTable.Rows[i]["currency"].ToString() == "美元（USD）")
                        {
                            KhWyqUSD = Convert.ToDouble(!string.IsNullOrEmpty(liste.Rows[0]["wyq"].ToString()) ? Convert.ToDouble(liste.Rows[0]["wyq"].ToString()) : 0);
                            KhyqUSD = Convert.ToDouble(!string.IsNullOrEmpty(liste.Rows[0]["yq"].ToString()) ? Convert.ToDouble(liste.Rows[0]["yq"].ToString()) : 0);
                            khZqkUSD = Convert.ToDouble(!string.IsNullOrEmpty(liste.Rows[0]["zqk"].ToString()) ? Convert.ToDouble(liste.Rows[0]["zqk"].ToString()) : 0);
                            dr["币别"] = "USD";
                        }
                        dr["账款到期日"] = (Convert.ToDateTime(newdtTable.Rows[i]["zkdate"].ToString())).ToString("yyMMdd");
                        //计算逾期天数
                        if (!string.IsNullOrEmpty(newdtTable.Rows[i]["zkdate"].ToString()))
                        {
                            string SKtime = newdtTable.Rows[i]["zkdate"].ToString();
                            if (Convert.ToDateTime(time) > Convert.ToDateTime(SKtime))
                            {
                                TimeSpan ts = Convert.ToDateTime(time) - Convert.ToDateTime(SKtime);
                                day = ts.Days;
                            }
                        }
                        dr["逾期天数"] = day.ToString();
                        dr["发票号"] = newdtTable.Rows[i]["invoicenumber"].ToString();
                        dtNew.Rows.Add(dr);
                        if (DataHelper.IsExistRows(list))
                        {
                            for (int k = 0; k < list.Rows.Count; k++)
                            {
                                DataRow drSon = dtNew.NewRow();
                                drSon["销售单号"] = list.Rows[k]["customercode"].ToString();
                                drSon["客户PO"] = list.Rows[k]["hat"].ToString();
                                drSon["客户件码"] = list.Rows[k]["customerpo"].ToString();
                                drSon["HAT件码"] = list.Rows[k]["saleno"].ToString();
                                drSon["数量"] = list.Rows[k]["price"].ToString();
                                drSon["单价"] = !string.IsNullOrEmpty(list.Rows[k]["shipment"].ToString()) ? list.Rows[k]["shipment"].ToString() : "-";
                                double hjje = 0;
                                if (!string.IsNullOrEmpty(list.Rows[k]["totalamount"].ToString()))
                                {
                                    hjje = Convert.ToDouble(list.Rows[k]["totalamount"].ToString());
                                }
                                else
                                {
                                    hjje = Convert.ToDouble(newdtTable.Rows[i]["amount"].ToString()) - Convert.ToDouble(newdtTable.Rows[i]["arrearsq"].ToString());
                                }
                                drSon["金额"] = hjje.ToString();
                                dtNew.Rows.Add(drSon);
                                t = t + 2;
                            }
                        }
                        #endregion
                        double qkUSD = 0,
                               skUSD = 0,
                               qkCNY = 0,
                               skCNY = 0;
                        //根据币种判断，进行计算。
                        if (newdtTable.Rows[i]["currency"].ToString() == "美元（USD）")
                        {
                            qkUSD = Convert.ToDouble(newdtTable.Rows[i]["amount"].ToString()) - Convert.ToDouble(newdtTable.Rows[i]["arrearsq"].ToString());
                            skUSD = !string.IsNullOrEmpty(newdtTable.Rows[i]["arrearsq"].ToString()) ? Convert.ToDouble(newdtTable.Rows[i]["arrearsq"].ToString()) : 0;
                            HkZe += !string.IsNullOrEmpty(newdtTable.Rows[i]["amount"].ToString()) ? Convert.ToDouble(newdtTable.Rows[i]["amount"].ToString()) : 0;
                            KHkzeUSD += !string.IsNullOrEmpty(newdtTable.Rows[i]["amount"].ToString()) ? Convert.ToDouble(newdtTable.Rows[i]["amount"].ToString()) : 0;
                        }
                        else if (newdtTable.Rows[i]["currency"].ToString() == "人民币（CNY）")
                        {
                            qkCNY = Convert.ToDouble(newdtTable.Rows[i]["amount"].ToString()) - Convert.ToDouble(newdtTable.Rows[i]["arrearsq"].ToString());
                            skCNY = !string.IsNullOrEmpty(newdtTable.Rows[i]["arrearsq"].ToString()) ? Convert.ToDouble(newdtTable.Rows[i]["arrearsq"].ToString()) : 0;
                            HkzeCNY += !string.IsNullOrEmpty(newdtTable.Rows[i]["amount"].ToString()) ? Convert.ToDouble(newdtTable.Rows[i]["amount"].ToString()) : 0;
                            KHkzeCNY += !string.IsNullOrEmpty(newdtTable.Rows[i]["amount"].ToString()) ? Convert.ToDouble(newdtTable.Rows[i]["amount"].ToString()) : 0;
                        }
                        #region 计算总额
                        khzsk += skUSD;
                        khzskCNY += skCNY;
                        Zsk += skUSD;
                        ZskCNY += skCNY;
                        SumJe += qkUSD;
                        SumJeCNY += qkCNY;
                        rows = t;
                        #endregion
                    }
                    #region 单个客户总计赋值
                    for (int i = 0; i < disTable.Length; i++)
                    {
                        DataRow drHj = dtNew.NewRow();
                        if (disTable[i] == "内销")
                        {
                            drHj["单价"] = "总计";
                            drHj["合计金额"] = KHkzeCNY.ToString("f2");
                            drHj["已收款"] = khzskCNY.ToString("f2").Replace("-", "");
                            drHj["总欠款金额"] = khZqkCNY.ToString() == "0" ? "-" : khZqkCNY.ToString("f2");
                            drHj["未逾期金额"] = khwyqCNY.ToString() == "0" ? "-" : khwyqCNY.ToString("f2");
                            drHj["逾期金额"] = KhYqCNY.ToString() == "0" ? "-" : KhYqCNY.ToString("f2");
                            drHj["币别"] = "CNY";
                        }
                        else if (disTable[i] == "出口")
                        {
                            drHj["单价"] = "总计";
                            drHj["合计金额"] = KHkzeUSD.ToString("f2");
                            drHj["已收款"] = khzsk.ToString("f2").Replace("-", "");
                            drHj["总欠款金额"] = khZqkUSD.ToString() == "0" ? "-" : khZqkUSD.ToString("f2");
                            drHj["未逾期金额"] = KhWyqUSD.ToString() == "0" ? "-" : KhWyqUSD.ToString("f2");
                            drHj["逾期金额"] = KhyqUSD.ToString() == "0" ? "-" : KhyqUSD.ToString("f2");
                            drHj["币别"] = "USD";
                        }
                        dtNew.Rows.Add(drHj);
                    }
                    #endregion
                }
                #region 所有客户加起来的总计金额赋值
                for (int i = 0; i < disTable.Length; i++)
                {
                    DataRow drHj = dtNew.NewRow();
                    if (disTable[i] == "内销")
                    {
                        drHj["单价"] = "总计";
                        drHj["合计金额"] = HkzeCNY.ToString("f2");
                        drHj["已收款"] = ZskCNY.ToString("f2").Replace("-", "");
                        drHj["总欠款金额"] = SumJeCNY.ToString() == "0" ? "-" : SumJeCNY.ToString("f2");
                        drHj["币别"] = "CNY";
                    }
                    else if (disTable[i] == "出口")
                    {
                        drHj["单价"] = "总计";
                        drHj["合计金额"] = HkZe.ToString("f2");
                        drHj["已收款"] = Zsk.ToString("f2").Replace("-", "");
                        drHj["总欠款金额"] = SumJe.ToString() == "0" ? "-" : SumJe.ToString("f2");
                        drHj["币别"] = "USD";
                    }
                    dtNew.Rows.Add(drHj);
                }
                #endregion
            }
            #endregion
            for (int i =dtNew.Rows.Count-1; i >= 0; i--)
            {
                if (dtNew.Rows[i]["客户简称"].ToString()=="")
                {
                    dtNew.Rows.RemoveAt(i);

                }
            }
            return dtNew;

        }
        public DataTable Excelfile1()
        {
            string sql = string.Format(@"select a.id, KName,Arrears,Arrearsq,invoicenumberone,fhdate,currency,zkdate,invoicenumber,amount,CustomerName,OrdType
                        from OA_Arrearstime as a 
                        left join 
						(select CustomerShortName,CustomerName,OrdType from [10.2.50.27].MYOA.dbo.C_CRM_Customer) as d
						on d.CustomerShortName = a.KName where a.fstate <> '2' and OrdType ='出口'   order by currency,KName");
            DataTable dtTable = DataFactory.Database().FindTableBySql(sql);
            string dis = "内销,出口";
            string[] disTable = dis.Split(',');
            string time = DateTime.Now.ToString("yyyy-MM-dd");
            string name = DateTime.Now.ToString("yyyyMMddhhmmss") + HAWebMvc.Util.GuidUtil.NewGuid(5);
            DataTable dtNew = new DataTable();
            dtNew.Columns.Add("客户简称", typeof(string));
            dtNew.Columns.Add("发货单号", typeof(string));
            dtNew.Columns.Add("发货日期", typeof(string));
            dtNew.Columns.Add("销售单号", typeof(string));
            dtNew.Columns.Add("客户PO", typeof(string));
            dtNew.Columns.Add("客户件码", typeof(string));
            dtNew.Columns.Add("HAT件码", typeof(string));
            dtNew.Columns.Add("数量", typeof(string));
            dtNew.Columns.Add("单价", typeof(string));
            dtNew.Columns.Add("金额", typeof(string));
            dtNew.Columns.Add("合计金额", typeof(string));
            dtNew.Columns.Add("已收款", typeof(string));
            dtNew.Columns.Add("总欠款金额", typeof(string));
            dtNew.Columns.Add("未逾期金额", typeof(string));
            dtNew.Columns.Add("逾期金额", typeof(string));
            dtNew.Columns.Add("币别", typeof(string));
            dtNew.Columns.Add("账款到期日", typeof(string));
            dtNew.Columns.Add("逾期天数", typeof(string));
            dtNew.Columns.Add("发票号", typeof(string));

            if (DataHelper.IsExistRows(dtTable))
            {
                DataView dv = new DataView(dtTable);
                DataTable distinctTable = dv.ToTable(true, "kname");//根据客户名称去重
                double SumJe = 0,//总欠款美元
                    SumJeCNY = 0,//总欠款人民币
                    Zsk = 0,//总收款美元
                    ZskCNY = 0,//总收款人名币
                    HkzeCNY = 0,
                    HkZe = 0;

                int rows = 0,
                    t = 0;
                for (int w = 0; w < distinctTable.Rows.Count; w++)
                {
                    double khwyqCNY = 0,
                        KHkzeCNY = 0,
                        KHkzeUSD = 0,
                    KhYqCNY = 0,
                    KhWyqUSD = 0,
                    KhyqUSD = 0,
                    khZqkUSD = 0,
                    khzsk = 0,
                    khzskCNY = 0,
                    khZqkCNY = 0;
                    DataRow[] drs1 = dtTable.Select("kname = '" + distinctTable.Rows[w]["kname"].ToString() + "' ");//根据客户名称筛选数据
                    DataTable newdtTable = new DataTable();
                    newdtTable = dtTable.Clone();
                    for (int i = 0; i < drs1.Length; i++)
                    {
                        newdtTable.ImportRow((DataRow)drs1[i]);//进行赋值
                    }
                    #region  计算金额并赋值
                    for (int i = 0; i < newdtTable.Rows.Count; i++)
                    {
                        #region 单个客户计算总欠款金额，未逾期金额，逾期金额
                        StringBuilder sbt = new StringBuilder();
                        sbt.AppendFormat(@"select KName,zqk,currency,yq,wyq,CustomerName,OrdType from (select KName,(sum(cast(amount as decimal(18,2))) - SUM(cast(Arrearsq as decimal(18,2))) )as zqk,currency
                        from OA_Arrearstime where fstate <> '2'and currency ='{1}' group by KName,currency) as a
                        left join
                        (select KName as n,(sum(cast(amount as decimal(18,2))) - SUM(cast(Arrearsq as decimal(18,2))) )as yq
                        from OA_Arrearstime where fstate <> '2' and ZKdate < '{0}'and currency ='{1}'
                        group by KName) as b
                        on a.KName = b.n
                        left join 
                        (select KName as t,(sum(cast(Arrears as decimal(18,2))) - SUM(cast(Arrearsq as decimal(18,2))) )as wyq
                        from OA_Arrearstime where fstate <> '2' and ZKdate > '{0}'and currency ='{1}'
                        group by KName) as c
                        on a.KName =c.t
                        left join 
						(select CustomerShortName,CustomerName,OrdType from [10.2.50.27].MYOA.dbo.C_CRM_Customer) as d
						on d.CustomerShortName = a.KName where currency ='{1}' and KName='{2}'", Convert.ToDateTime(time).ToString("yyyy-MM-dd"), newdtTable.Rows[i]["currency"].ToString(), distinctTable.Rows[w]["kname"]);
                        DataTable liste = DataFactory.Database().FindTableBySql(sbt.ToString());
                        #endregion
                        #region 查询发票明细
                        StringBuilder sb = new StringBuilder();
                        sb.AppendFormat(@"select customercode,hat,customerpo,saleno,price,shipment,totalamount from OA_RebleThree WHERE mainid ='{0}'", newdtTable.Rows[i]["id"].ToString());
                        DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());

                        int day = 0;//逾期天数

                        DataRow dr = dtNew.NewRow();
                        dr["客户简称"] = newdtTable.Rows[i]["kname"].ToString();
                        dr["发货单号"] = newdtTable.Rows[i]["invoicenumberone"].ToString();
                        dr["发货日期"] = (Convert.ToDateTime(newdtTable.Rows[i]["fhdate"].ToString())).ToString("yyMMdd");
                        dr["合计金额"] = newdtTable.Rows[i]["amount"].ToString();
                        dr["已收款"] = (Convert.ToDouble(newdtTable.Rows[i]["Arrearsq"])).ToString("f2").Replace("-", "");
                        dr["总欠款金额"] = (Convert.ToDouble(newdtTable.Rows[i]["amount"].ToString()) - Convert.ToDouble(newdtTable.Rows[i]["Arrearsq"].ToString())).ToString("f2");
                        //根据币种判断，进行单个客户的总额计算。
                        if (newdtTable.Rows[i]["currency"].ToString() == "人民币（CNY）")
                        {
                            khwyqCNY = Convert.ToDouble(!string.IsNullOrEmpty(liste.Rows[0]["wyq"].ToString()) ? Convert.ToDouble(liste.Rows[0]["wyq"].ToString()) : 0);
                            KhYqCNY = Convert.ToDouble(!string.IsNullOrEmpty(liste.Rows[0]["yq"].ToString()) ? Convert.ToDouble(liste.Rows[0]["yq"].ToString()) : 0);
                            khZqkCNY = Convert.ToDouble(!string.IsNullOrEmpty(liste.Rows[0]["zqk"].ToString()) ? Convert.ToDouble(liste.Rows[0]["zqk"].ToString()) : 0);
                            dr["币别"] = "CNY";
                        }
                        else if (newdtTable.Rows[i]["currency"].ToString() == "美元（USD）")
                        {
                            KhWyqUSD = Convert.ToDouble(!string.IsNullOrEmpty(liste.Rows[0]["wyq"].ToString()) ? Convert.ToDouble(liste.Rows[0]["wyq"].ToString()) : 0);
                            KhyqUSD = Convert.ToDouble(!string.IsNullOrEmpty(liste.Rows[0]["yq"].ToString()) ? Convert.ToDouble(liste.Rows[0]["yq"].ToString()) : 0);
                            khZqkUSD = Convert.ToDouble(!string.IsNullOrEmpty(liste.Rows[0]["zqk"].ToString()) ? Convert.ToDouble(liste.Rows[0]["zqk"].ToString()) : 0);
                            dr["币别"] = "USD";
                        }
                        dr["账款到期日"] = (Convert.ToDateTime(newdtTable.Rows[i]["zkdate"].ToString())).ToString("yyMMdd");
                        //计算逾期天数
                        if (!string.IsNullOrEmpty(newdtTable.Rows[i]["zkdate"].ToString()))
                        {
                            string SKtime = newdtTable.Rows[i]["zkdate"].ToString();
                            if (Convert.ToDateTime(time) > Convert.ToDateTime(SKtime))
                            {
                                TimeSpan ts = Convert.ToDateTime(time) - Convert.ToDateTime(SKtime);
                                day = ts.Days;
                            }
                        }
                        dr["逾期天数"] = day.ToString();
                        dr["发票号"] = newdtTable.Rows[i]["invoicenumber"].ToString();
                        dtNew.Rows.Add(dr);
                        if (DataHelper.IsExistRows(list))
                        {
                            for (int k = 0; k < list.Rows.Count; k++)
                            {
                                DataRow drSon = dtNew.NewRow();
                                drSon["销售单号"] = list.Rows[k]["customercode"].ToString();
                                drSon["客户PO"] = list.Rows[k]["hat"].ToString();
                                drSon["客户件码"] = list.Rows[k]["customerpo"].ToString();
                                drSon["HAT件码"] = list.Rows[k]["saleno"].ToString();
                                drSon["数量"] = list.Rows[k]["price"].ToString();
                                drSon["单价"] = !string.IsNullOrEmpty(list.Rows[k]["shipment"].ToString()) ? list.Rows[k]["shipment"].ToString() : "-";
                                double hjje = 0;
                                if (!string.IsNullOrEmpty(list.Rows[k]["totalamount"].ToString()))
                                {
                                    hjje = Convert.ToDouble(list.Rows[k]["totalamount"].ToString());
                                }
                                else
                                {
                                    hjje = Convert.ToDouble(newdtTable.Rows[i]["amount"].ToString()) - Convert.ToDouble(newdtTable.Rows[i]["arrearsq"].ToString());
                                }
                                drSon["金额"] = hjje.ToString();
                                dtNew.Rows.Add(drSon);
                                t = t + 2;
                            }
                        }
                        #endregion
                        double qkUSD = 0,
                               skUSD = 0,
                               qkCNY = 0,
                               skCNY = 0;
                        //根据币种判断，进行计算。
                        if (newdtTable.Rows[i]["currency"].ToString() == "美元（USD）")
                        {
                            qkUSD = Convert.ToDouble(newdtTable.Rows[i]["amount"].ToString()) - Convert.ToDouble(newdtTable.Rows[i]["arrearsq"].ToString());
                            skUSD = !string.IsNullOrEmpty(newdtTable.Rows[i]["arrearsq"].ToString()) ? Convert.ToDouble(newdtTable.Rows[i]["arrearsq"].ToString()) : 0;
                            HkZe += !string.IsNullOrEmpty(newdtTable.Rows[i]["amount"].ToString()) ? Convert.ToDouble(newdtTable.Rows[i]["amount"].ToString()) : 0;
                            KHkzeUSD += !string.IsNullOrEmpty(newdtTable.Rows[i]["amount"].ToString()) ? Convert.ToDouble(newdtTable.Rows[i]["amount"].ToString()) : 0;
                        }
                        else if (newdtTable.Rows[i]["currency"].ToString() == "人民币（CNY）")
                        {
                            qkCNY = Convert.ToDouble(newdtTable.Rows[i]["amount"].ToString()) - Convert.ToDouble(newdtTable.Rows[i]["arrearsq"].ToString());
                            skCNY = !string.IsNullOrEmpty(newdtTable.Rows[i]["arrearsq"].ToString()) ? Convert.ToDouble(newdtTable.Rows[i]["arrearsq"].ToString()) : 0;
                            HkzeCNY += !string.IsNullOrEmpty(newdtTable.Rows[i]["amount"].ToString()) ? Convert.ToDouble(newdtTable.Rows[i]["amount"].ToString()) : 0;
                            KHkzeCNY += !string.IsNullOrEmpty(newdtTable.Rows[i]["amount"].ToString()) ? Convert.ToDouble(newdtTable.Rows[i]["amount"].ToString()) : 0;
                        }
                        #region 计算总额
                        khzsk += skUSD;
                        khzskCNY += skCNY;
                        Zsk += skUSD;
                        ZskCNY += skCNY;
                        SumJe += qkUSD;
                        SumJeCNY += qkCNY;
                        rows = t;
                        #endregion
                    }
                    #region 单个客户总计赋值
                    for (int i = 0; i < disTable.Length; i++)
                    {
                        DataRow drHj = dtNew.NewRow();
                        if (disTable[i] == "内销")
                        {
                            drHj["单价"] = "总计";
                            drHj["合计金额"] = KHkzeCNY.ToString("f2");
                            drHj["已收款"] = khzskCNY.ToString("f2").Replace("-", "");
                            drHj["总欠款金额"] = khZqkCNY.ToString() == "0" ? "-" : khZqkCNY.ToString("f2");
                            drHj["未逾期金额"] = khwyqCNY.ToString() == "0" ? "-" : khwyqCNY.ToString("f2");
                            drHj["逾期金额"] = KhYqCNY.ToString() == "0" ? "-" : KhYqCNY.ToString("f2");
                            drHj["币别"] = "CNY";
                        }
                        else if (disTable[i] == "出口")
                        {
                            drHj["单价"] = "总计";
                            drHj["合计金额"] = KHkzeUSD.ToString("f2");
                            drHj["已收款"] = khzsk.ToString("f2").Replace("-", "");
                            drHj["总欠款金额"] = khZqkUSD.ToString() == "0" ? "-" : khZqkUSD.ToString("f2");
                            drHj["未逾期金额"] = KhWyqUSD.ToString() == "0" ? "-" : KhWyqUSD.ToString("f2");
                            drHj["逾期金额"] = KhyqUSD.ToString() == "0" ? "-" : KhyqUSD.ToString("f2");
                            drHj["币别"] = "USD";
                        }
                        dtNew.Rows.Add(drHj);
                    }
                    #endregion
                }
                #region 所有客户加起来的总计金额赋值
                for (int i = 0; i < disTable.Length; i++)
                {
                    DataRow drHj = dtNew.NewRow();
                    if (disTable[i] == "内销")
                    {
                        drHj["单价"] = "总计";
                        drHj["合计金额"] = HkzeCNY.ToString("f2");
                        drHj["已收款"] = ZskCNY.ToString("f2").Replace("-", "");
                        drHj["总欠款金额"] = SumJeCNY.ToString() == "0" ? "-" : SumJeCNY.ToString("f2");
                        drHj["币别"] = "CNY";
                    }
                    else if (disTable[i] == "出口")
                    {
                        drHj["单价"] = "总计";
                        drHj["合计金额"] = HkZe.ToString("f2");
                        drHj["已收款"] = Zsk.ToString("f2").Replace("-", "");
                        drHj["总欠款金额"] = SumJe.ToString() == "0" ? "-" : SumJe.ToString("f2");
                        drHj["币别"] = "USD";
                    }
                    dtNew.Rows.Add(drHj);
                }
                #endregion
            }
            #endregion
            for (int i = dtNew.Rows.Count - 1; i >= 0; i--)
            {
                if (dtNew.Rows[i]["客户简称"].ToString() == "")
                {
                    dtNew.Rows.RemoveAt(i);

                }
            }
            return dtNew;

        }

        public ActionResult KqHuIndex()
        {
            return View();
        }
        /// <summary>
        /// 新考勤汇总(可修改)
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="Year"></param>
        /// <param name="playear"></param>
        /// <returns></returns>
        public ActionResult GridPageJsonNewToo(string keywords, string Year, string playear)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                string sqls = "";
                if (keywords != "")
                {
                    sqls = @"and RealName like '%" + keywords + "%'";
                }
                sb.AppendFormat(@" select * from Base_Kaoqingqueren where 1=1 and year='{0}' and mouth='{1}' {2} order by  departmentname", Year, playear, sqls);


                DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
            
                return Content(dt.ToJson());
            }
            catch (Exception e)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + e.Message);
                return null;
            }


        }
        /// <summary>
        /// 更新考勤
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="Year"></param>
        /// <param name="playear"></param>
        /// <returns></returns>
        public ActionResult DataBind(string keywords, string Year, string playear)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"
declare @startDate date
declare @endDate date
set @startDate ='{0}'
SET @endDate = '{1}'


insert into MFG_调班倒班记录 
 select NEWID(),item1,bc,replace(item5,'/','-'),null,null,null from (
 select  case when item4='08：30' then '白' when item4='16：30' then '中' when  item4='00：30' then '夜' else '白' end as bc, ITEM1, ITEM2, ITEM3,ITEM9,ITEM5,item5 as itemk5, REPLACE(ITEM4,':','：') as ITEM4,REPLACE(ITEM7,':','：') as  ITEM7,ITEM10,ITEM11,ITEM12,ITEM8,ITEM13,ITEM16,ITEM17,ITEM14 
from [10.2.50.27].FlowProd.[dbo].[ART00441551347556306ITEM57] ins where 1=1
and item5>=@startDate and item5<=@endDate 
) t left join MFG_调班倒班记录 m on t.bc=m.调班班次 and t.item5=m.调班日期 and t.item1=m.调班人员
 where m.调班记录ID is null

 insert into MFG_调班倒班记录 
 select NEWID(),item1,bc,replace(item5,'/','-'),null,null,null from (
select case when item4='08：30' then '白' when item4='16：30' then '中' when  item4='00：30' then '夜' else '白' end as bc,
ITEM1, ITEM2, ITEM3,ITEM9,ITEM5,REPLACE(ITEM4,':','：') as ITEM4,REPLACE(ITEM7,':','：') as  ITEM7,
ITEM10,ITEM11,ITEM12,REPLACE(ITEM19,':','：') as ITEM19,REPLACE(ITEM20,':','：') as ITEM20,ITEM8,
ITEM13,ITEM16,ITEM17,ITEM14 ,issf,case when item19<='12:00' and item20>='12:30' then '0' else  '1' end as  cbfy
 from [10.2.50.27].FlowProd.[dbo].[ART00421513684172713ITEM57] ins where 1=1 
 and item5>=@startDate and item5<=@endDate
 ) t left join MFG_调班倒班记录 m on t.bc=m.调班班次 and t.item5=m.调班日期 and t.item1=m.调班人员
 where m.调班记录ID is null



delete from Base_Kaoqingqueren where year=@startDate and mouth= @endDate
declare @MonthDays int
	set @MonthDays = (select top 1 value from dbo.获取工作天数(@startDate,@endDate))
				Insert	into Base_Kaoqingqueren( id, email, departmentname, realname, xctype, entrytime, jxts, gzts, kcts, sjts, bjts, cbts, 
positivetime, zzts, dylz, rzq, lzh, sjss, bjss, jbss, zbcs, wbcs, dbbz, ps, zm, fd,
 jj, identitycardnumber, housingfund, ownemail, bankcard,year,mouth ,sortcode) 

select newId() as id,Email,DepartmentName, RealName,xctype,EntryTime,
jxts= (gzts-rzq-lzh)-sjts-bjts, 
--jxts= (gzts-rzq-lzh)-sjts-bjts+lzhqbts-lzhhbts, 
gzts,
kcts=(rzq+lzh)
,sjts,bjts,
case when cbts<=0 then 0 else cbts end as cbts
,case when PositiveTime>=@startDate and PositiveTime<=@endDate then PositiveTime else '' end as PositiveTime ,REPLACE( zzts,'0','') as zzts,dylz,rzq,lzh,sjss,bjss,jbss,zbcs,wbcs,
dbbz=(zbcs*10+wbcs*15)   
,ps,zm,fd,jj,IdentityCardNumber,HousingFund,ownEmail,BankCard,@startDate,@endDate,sortcode
  from (
	select  xh= row_number() OVER(ORDER BY RealName DESC), ba.Email , bd.FullName as DepartmentName ,RealName,xctype,EntryTime= CONVERT(varchar(100), EntryTime, 23) ,
	lzhqbts=(select count(*)*1.0 from HR_QBJL where startDate>=@startDate and startDate <=TurnoverTime ), 
	lzhhbts=(select count(*)*1.0 from HR_QBJL where endDate>=@startDate and endDate <=TurnoverTime ),
	gzts= (select TOP 1 value from [dbo].[获取工作天数] (@startDate  ,@endDate)), 
sjts=(select TOP 1 value from [dbo].[GetQJTSDatas] (@startDate  ,@endDate ,'事假',ba.Code,8)),
bjts=(select TOP 1 value from [dbo].[GetQJTSDatas] (@startDate  ,@endDate ,'病假',ba.Code,8)),
cbts=(select top 1 value from  [dbo].[GetCBTSDatasNew](@startDate  ,@endDate,ba.Code,EntryTime,TurnoverTime)),
PositiveTime = case when ba.State='正式' then CONVERT(varchar(100), PositiveTime, 23) else '' end ,
zzts=(case when PositiveTime<=@startDate and PositiveTime<=@endDate then '' when PositiveTime>=@startDate and PositiveTime<=@endDate and ba.State='正式' then datediff(dd,PositiveTime,@endDate)+1-(select count(*) from S_SelectionDate where HrTime>=PositiveTime and HrTime<=@endDate and State='休息日') else '' end), 
dylz= isnull((CONVERT(varchar(100), TurnoverTime, 23)),''), 
rzq= (select TOP 1 value from [dbo].[获取入职前天数] (@startDate  ,@endDate, EntryTime)),
lzh= (select TOP 1 value from [dbo].[获取离职后天数] (@startDate  ,@endDate, TurnoverTime)),
sjss=(select TOP 1 value from [dbo].[GetQJTSDatas] (@startDate  ,@endDate ,'事假',ba.Code,1)),
bjss=(select TOP 1 value from [dbo].[GetQJTSDatas] (@startDate  ,@endDate ,'病假',ba.Code,1)),
jbss=isnull((select sum(ITEM12) from [10.2.50.27].FlowProd.[dbo].[ART00441551347556306ITEM57] ins where ins.ITEM2=ba.Code  and ITEM5>=@startDate and  ITEM5<=@endDate),0),
zbcs=cast((select TOP 1 value from [dbo].[GetDBCSDatas] (@startDate, @endDate, '中', ba.Code)) as int)+cast((select TOP 1 value from [dbo].[GetDBCSDatas] (@startDate, @endDate, '中夜', ba.Code)) as int),
wbcs=(select TOP 1 value from [dbo].[GetDBCSDatas] (@startDate, @endDate, '夜', ba.Code)),
ps=(select TOP 1 value from [dbo].[GetJBDatas] (@startDate, @endDate , '平时加班', ba.Code)),
zm=(select TOP 1 value from [dbo].[GetJBDatas] (@startDate, @endDate , '周末加班', ba.Code)),
fd=(select TOP 1 value from [dbo].[GetJBDatas] (@startDate, @endDate , '法定加班', ba.Code)),
workingtime,
jj=isnull((select  sum(Bonus) as jj from HR_Bonus hr where hr.Date>=@startDate and hr.Date<=@endDate and hr.Code=ba.Code ),0)
, IdentityCardNumber,HousingFund,ownEmail,bankcard,ba.SortCode
from Base_User ba
left join Base_Department bd on ba.DepartmentId = bd.DepartmentId
WHERE 1=1 and UserId<>'admin'and RealName<>'保安' and RealName<>'唐宁   Base USA'  and ((TurnoverTime>=@startDate and TurnoverTime<=@endDate) or TurnoverTime is null) and State in ('正式','试用期','已离职')  and EntryTime<=@endDate  
) as t ", Year, playear);
            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
          
            return Content(new JsonMessage { Success = true, Code = "1", Message = "更新成功！" }.ToString());
        }
        /// <summary>
        /// 新考勤汇总EXCEl导出
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="Year"></param>
        /// <param name="playear"></param>
        public void ExportExceTo(string keywords, string Year, string playear)
        {
            string filename = "考勤汇总单" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            StringBuilder sb = new StringBuilder();
            string sqls = "";
            if (keywords != "")
            {
                sqls = @"and RealName like '%" + keywords + "%'";
            }
            sb.AppendFormat(@" select id, email, departmentname, realname, xctype, entrytime, jxts, gzts, kcts, sjts, bjts, case when cast(cbts as decimal(9,1))<=0 then 0 else cast(cbts as decimal(9,1)) end as cbts, 
positivetime, zzts, dylz, rzq, lzh, sjss, bjss, jbss, zbcs, wbcs, dbbz, ps, zm, fd, jj, identitycardnumber, housingfund, ownemail, bankcard  from Base_Kaoqingqueren where 1=1 and  year='{0}' and mouth='{1}' {2} order by departmentname", Year, playear, sqls);

            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());

            di2.Add(new int[] { 2, 0 }, dt);
            di1.Add(new int[] { 0, 3 }, Convert.ToDateTime(Year).ToString("yyyy年MM月dd日"));
            di1.Add(new int[] { 0, 6 }, Convert.ToDateTime(playear).ToString("yyyy年MM月dd日"));
            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\考勤汇总单.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", di1, di2);
            //filename = Server.UrlDecode("Proforma Invoice-" + fhEntity.FhDh + ".xls");//返回客户端文件名称
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }

        public ActionResult KqHuFrom()
        {
            return View();
        }
        /// <summary>
        /// 得到对象实体
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        public  ActionResult SetFormTo(string KeyValue)
        {
            Base_Kaoqingqueren entity = DataFactory.Database().FindEntityByWhere<Base_Kaoqingqueren>(" and id='" + KeyValue + "'");
            return Content(entity.ToJson());
        }
        /// <summary>
        /// 新增/修改
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        public  ActionResult SubmitFormTo(Base_Kaoqingqueren entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Base_Kaoqingqueren Oldentity = DataFactory.Database().FindEntityByWhere<Base_Kaoqingqueren>(" and id='" + KeyValue + "'");//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = DataFactory.Database().Update(entity);
                }
                else
                {
                    entity.Create();
                    IsOk = DataFactory.Database().Insert(entity);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult SDelete(string KeyValue)
        {
            string sql = string.Format("delete from Base_Kaoqingqueren where id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Success = false, Code = "1", Message = "删除成功！"}.ToString());
        }

        [ManagerPermission(PermissionMode.PassLogin)]
        public ActionResult HtmlXZQCZJX()
        {
            return View();
        }

        public ActionResult GetXZQCZJXData1(string startDay, string endDay)
        {
            string sql = string.Format(@"select row_number()over(ORDER BY StateDataTime ASC) as RowNum,sum(ysgz) as byxcze,(select sum(ysgz) as byxcze from Base_XZQC
where StateDataTime = '{0}') as syxcze from Base_XZQC
  where StateDataTime = '{1}' group by StateDataTime", startDay, endDay);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            string str = DealDTToTr(dt, 0);
            return Content(new JsonMessage { Success = true, Code = "1", Message = str }.ToString());
        }
        public ActionResult GetXZQCZJXData2(string startDay, string endDay)
        {
            string sql = string.Format(@"select row_number()over(ORDER BY RealName ASC) as RowNum,RealName,yxc=(select ysgz from base_xzqc where StateDataTime='{0}' and RealName=a.RealName) from Base_User a where State in ('已离职') and TurnoverTime between '{0}' and '{1}'
", startDay, endDay);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            string str = DealDTToTr(dt, 2);
            return Content(new JsonMessage { Success = true, Code = "1", Message = str }.ToString());
        }
        public ActionResult GetXZQCZJXData3(string startDay, string endDay)
        {
            string sql = string.Format(@"select row_number()over(ORDER BY RealName ASC) as RowNum,RealName,yxc=(select ysgz from base_xzqc where StateDataTime='{0}' and RealName=a.RealName) from Base_User a where State in ('试用期') and EntryTime between '{0}' and '{1}'
", startDay, endDay);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            string str = DealDTToTr(dt, 2);
            return Content(new JsonMessage { Success = true, Code = "1", Message = str }.ToString());
        }

        public ActionResult GetXZQCZJXData4(string startDay,string syStartDay, string year, string month)
        {
            string sql = string.Format(@"select row_number()over(ORDER BY realname ASC) as RowNum,realname,'转正',(select ysgz from base_xzqc where StateDataTime='{0}' and RealName=a.RealName),(select ysgz from base_xzqc where StateDataTime='{1}' and RealName=a.RealName),(select ysgz from base_xzqc where StateDataTime='{1}' and RealName=a.RealName)-(select ysgz from base_xzqc where StateDataTime='{0}' and RealName=a.RealName) from HR_Tax a where year='{2}' and month='{3}' and datatype='税前减项' and Explain='试用期转正差额'
union
select row_number()over(ORDER BY realname ASC) as RowNum,realname,'晋升',(select ysgz from base_xzqc where StateDataTime='{0}' and RealName=a.RealName),(select ysgz from base_xzqc where StateDataTime='{1}' and RealName=a.RealName),(select ysgz from base_xzqc where StateDataTime='{1}' and RealName=a.RealName)-(select ysgz from base_xzqc where StateDataTime='{0}' and RealName=a.RealName) from HR_Tax a where year='{2}' and month='{3}' and datatype='晋升(不纳入薪资计算)'
union
select row_number()over(ORDER BY realname ASC) as RowNum,realname,'增薪',(select ysgz from base_xzqc where StateDataTime='{0}' and RealName=a.RealName),(select ysgz from base_xzqc where StateDataTime='{1}' and RealName=a.RealName),(select ysgz from base_xzqc where StateDataTime='{1}' and RealName=a.RealName)-(select ysgz from base_xzqc where StateDataTime='{0}' and RealName=a.RealName) from HR_Tax a where year='{2}' and month='{3}' and datatype='增薪(不纳入薪资计算)'

", syStartDay, startDay, year, month);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            string str = DealDTToTr(dt,5);
            return Content(new JsonMessage { Success = true, Code = "1", Message = str }.ToString());
        }

        public ActionResult GetXZQCZJXData5(string year, string month)
        {
            string sql = string.Format(@"select row_number()over(ORDER BY realname ASC) as RowNum,(select DepartmentName from Base_User where code=a.Code) as bm,realname,datatype,Explain,Date from HR_Tax a where year='{0}' and month='{1}' and ( datatype='税后减项' or datatype='税前减项')
", year, month);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            string str = DealDTToTr(dt,5);
            return Content(new JsonMessage { Success = true, Code = "1", Message = str }.ToString());
        }

        public ActionResult GetXZQCZJXData6(string year, string month, string startDay, string endDay)
        {
            string sql = string.Format(@"select row_number()over(ORDER BY realname ASC) as RowNum,(select DepartmentName from Base_User where code=a.Code) as bm,realname,datatype,Explain,Date from HR_Tax a where year='{0}' and month='{1}' and datatype='税前增项' union
select row_number()over(ORDER BY realname ASC) as RowNum,(select DepartmentName from Base_User where code=a.Code) as bm,realname,'报酬奖金',BonusProject,Bonus from HR_Bonus a where Date between '{2}' and '{3}'
", year, month, startDay, endDay);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            string str = DealDTToTr(dt,5);
            return Content(new JsonMessage { Success = true, Code = "1", Message = str }.ToString());
        }
        public string DealDTToTr(DataTable dt, int indexTotal)
        {
            StringBuilder str = new StringBuilder();
            if (DataHelper.IsExistRows(dt))
            {
                decimal de = 0;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    str.Append("<tr>");
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        if (indexTotal != 0)
                        {
                            if (j == indexTotal)
                            {
                                de += Convert.ToDecimal(dt.Rows[i][j].ToString() == ""?"0": dt.Rows[i][j].ToString());
                            }
                        }
                        str.Append("<td>"+dt.Rows[i][j].ToString()+"</td>");
                    }
                    str.Append("</tr>");
                }
                if (indexTotal != 0)
                {
                    str.Append("<tr style='background-color:#0ede9b3d'>");
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        if (j == indexTotal)
                        {
                            str.Append("<td>" + de.ToString() + "</td>");
                        }
                        else if (j == 0)
                        {
                            str.Append("<td>总计</td>");
                        }
                        else
                        {
                            str.Append("<td></td>");
                        }
                    }
                    str.Append("</tr>");
                }
            }
            return str.ToString();
        }
    }
}