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

using LeaRun.Utilities.Base.Model;
using System.IO;
using Newtonsoft.Json;
using HAWebMvc.DaoNAdo;
using LeaRun.WebApp.Areas.CommonModule.Controllers;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using LeaRun.Entity.OA;
using System.Collections;
using System.Web;
using System.Data.OleDb;
using System.Globalization;
using System.Configuration;
using System.Net;
using System.Web.Services;
using System.Web.Security;
using Common.Wechat.Service;
using LeaRun.Entiy;
using LeaRun.Business.OA;
using NPOI.XWPF.UserModel;
using System.Text.RegularExpressions;
using LeaRun.Entity.PMC;
using LeaRun.WebApp.Areas.PMC.Controllers;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_PMCSCPG[OA_PMCSCPG]控制器
    /// </summary>
    public class OA_PMCSCPGController : PublicController<OA_PMCSCPG>
    {
        private static string ConnectionString(string fileName)
        {
            bool isExcel2003 = fileName.EndsWith(".xls");
            string connectionString = string.Format(
                isExcel2003
                    ? "Provider=Microsoft.Jet.OLEDB.4.0;Data Source={0};Extended Properties=\"Excel 8.0;HDR=YES;IMEX=1;\""
                    : "Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0};Extended Properties=\"Excel 12.0 Xml;HDR=YES;IMEX=1;\"",
                fileName);
            return connectionString;
        }
        OA_PMCSCPGBll OA_PMCSCPGbll = new OA_PMCSCPGBll();
        [ManagerPermission(PermissionMode.PassLogin)]
        public ActionResult ZKDataReportFormsView()
        {
            return View();
        }
        [ManagerPermission(PermissionMode.Ignore)]
        public ActionResult ZKDataBDReportFormsView()
        {
            return View();
        }
        [ManagerPermission(PermissionMode.Ignore)]
        public ActionResult ZKDataDisplay()
        {
            return View();
        }
        public ActionResult L_Form()
        {
            return View();
        }
        public ActionResult FormCopyTo()
        {
            return View();
        }
        /// <summary>
        /// 表单赋值
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Ignore)]
        public ActionResult GetZKData(string sbbh, string startTime)
        {
            string sql = "select * from OA_PMCSCPG where Machineplatform='" + sbbh + "' and Datework='" + startTime + "'  and Processname='10'";
            OA_PMCSCPG entity = repositoryfactory.Repository().FindEntityBySql(sql);
            string strJson = entity.ToJson();
            Stopwatch watch = CommonHelper.TimerStart();
            DataTable ListData = OA_PMCSCPGbll.GetSetformata(entity.id);
            strJson = strJson.Insert(1, "\"sssl\":\"" + ListData.Rows[0]["sssl"] + "\",");
            strJson = strJson.Insert(1, "\"aglls\":\"" + ListData.Rows[0]["aglls"] + "\",");
            return Content(strJson);
        }
        [ManagerPermission(PermissionMode.Ignore)]
        public ActionResult GetZKDataCount(string sbbh, string number, string startTime, string startCount, string endCount, string jgdh)
        {
            string sql = "";
            string sqlWhere = "";
            if (number != "0")
            {
                sql = @"
            select top 1 * from pmc_zkdata where mainid in (select id from MFG_SCLHSub where 
            wo='" + jgdh + "'-- and Machineplatform='" + sbbh + @"' 
            ) order by number,createDate desc
            ";
            }
            else
            {
                sqlWhere = " and (number >= " + startCount + " and number <= " + endCount + ")";
                sql = @"
            select * from pmc_zkdata where mainid in (select id from MFG_SCLHSub where 
            wo='" + jgdh + "'-- and Machineplatform='" + sbbh + @"' 
            ) " + sqlWhere + @"
             order by number,createDate desc
            ";
            }

            //            string sql = @"select * from pmc_zkdata 
            //where mainid='07389a6a-84f8-46df-b47b-9a5e0589f193'

            //order by number
            //";
            //string sql = "select * from pmc_zkdata where mainid in (select id from OA_PMCSCPG where Machineplatform='" + sbbh + "' and Datework='" + startTime + "' and Processname='10' ) and number = '" + (Convert.ToInt32(number)+1)+"'";
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            var JsonData = new
            {
                rows = dt,
            };
            return Content(JsonData.ToJson());
        }

        [ManagerPermission(PermissionMode.Ignore)]
        public ActionResult GetZKDataSearch(string sbbh, string number, string startTime)
        {
            string sql = "select * from pmc_zkdata where mainid in (select id from OA_PMCSCPG where Machineplatform='" + sbbh + "' and Datework='" + startTime + "' and Processname='10' ) and number = '" + (Convert.ToInt32(number) + 1) + "'";
            PMC_ZKData entity = DataFactory.Database().FindEntityBySql<PMC_ZKData>(sql);

            return Content(entity.ToJson());
        }
        [ManagerPermission(PermissionMode.Ignore)]
        public ActionResult GetZKDataBDSearch(string sbbh, string number, string startTime)
        {
            string sql = "select * from pmc_zkdatabd where mainid in (select id from OA_PMCSCPG where Machineplatform='" + sbbh + "' and Datework='" + startTime + "' and Processname='10' ) and number = '" + (Convert.ToInt32(number) + 1) + "'";
            PMC_ZKDataBD entity = DataFactory.Database().FindEntityBySql<PMC_ZKDataBD>(sql);
            return Content(entity.ToJson());
        }
        /// <summary>
        /// 提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Ignore)]
        public virtual ActionResult SubmitFormZKData(PMC_ZKData entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                entity.state = IsPass(entity);
                if (entity.state == 0)
                {
                    OA_PMCSCPG op = repositoryfactory.Repository().FindEntity(entity.mainid);
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "bing.xie@herm-archer.com", "yi.yang@herm-archer.com", "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, null, new string[] { "kyle.sun@herm-archer.com" }, null, "不合格品通知", op.Name + "所做的产品" + op.Partnumber + "在工序OP" + op.Processname + "第" + entity.number + "出现不合格品，请速去处理！");
                }
                if (!string.IsNullOrEmpty(KeyValue) && KeyValue != "null")
                {
                    PMC_ZKData Oldentity = DataFactory.Database().FindEntity<PMC_ZKData>(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = DataFactory.Database().Update(entity);
                }
                else
                {
                    entity.Create();
                    IsOk = DataFactory.Database().Insert(entity);
                }
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Base_SysLogBll.Instance.WriteLog(null, entity, OperationType.Update, IsOk.ToString(), Message);
                }
                else
                {
                    Base_SysLogBll.Instance.WriteLog(entity, OperationType.Add, IsOk.ToString(), Message);
                }
                return Content(new JsonMessage { Success = true, Code = entity.state.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public void SpeakInfo()
        {
            System.Speech.Synthesis.SpeechSynthesizer synth = new System.Speech.Synthesis.SpeechSynthesizer();
            synth.Speak("出现不合格品，请放置不合格品区域！");
        }

        [ManagerPermission(PermissionMode.Ignore)]
        public int IsPass(PMC_ZKData entity)
        {
            int result = 1;
            if (entity.ykzksza < entity.minVal || entity.ykzksza > entity.maxVal)
            {
                result = 0;
                return result;
            }

            if (entity.ekzksza < entity.minVal || entity.ekzksza > entity.maxVal)
            {
                result = 0;
                return result;
            }

            if (entity.skzksza < entity.minVal || entity.skzksza > entity.maxVal)
            {
                result = 0;
                return result;
            }

            return result;
        }


        /// <summary>
        /// 提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Ignore)]
        public virtual ActionResult SubmitFormZKDataBD(PMC_ZKDataBD entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                entity.state = IsPass(entity);
                if (entity.state == 0)
                {
                    OA_PMCSCPG op = repositoryfactory.Repository().FindEntity(entity.mainid);
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "bing.xie@herm-archer.com", "yi.yang@herm-archer.com" }, null, new string[] { "kyle.sun@herm-archer.com" }, null, "不合格品通知", op.Name + "所做的产品" + op.Partnumber + "在工序OP" + op.Processname + "第" + entity.number + "出现不合格品，请速去处理！");
                }
                if (!string.IsNullOrEmpty(KeyValue) && KeyValue != "null")
                {
                    PMC_ZKDataBD Oldentity = DataFactory.Database().FindEntity<PMC_ZKDataBD>(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = DataFactory.Database().Update(entity);
                }
                else
                {
                    entity.Create();
                    IsOk = DataFactory.Database().Insert(entity);
                }
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Base_SysLogBll.Instance.WriteLog(null, entity, OperationType.Update, IsOk.ToString(), Message);
                }
                else
                {
                    Base_SysLogBll.Instance.WriteLog(entity, OperationType.Add, IsOk.ToString(), Message);
                }
                return Content(new JsonMessage { Success = true, Code = entity.state.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        [ManagerPermission(PermissionMode.Ignore)]
        public int IsPass(PMC_ZKDataBD entity)
        {
            int result = 1;
            if (entity.ykzksza < entity.minVal || entity.ykzksza > entity.maxVal)
            {
                result = 0;
                return result;
            }

            if (entity.ekzksza < entity.minVal || entity.ekzksza > entity.maxVal)
            {
                result = 0;
                return result;
            }

            if (entity.skzksza < entity.minVal || entity.skzksza > entity.maxVal)
            {
                result = 0;
                return result;
            }

            return result;
        }

        public ActionResult S_FromTo()
        {
            return View();
        }

        public ActionResult HSGridJsopNew(string cpxh, string gdh, JqGridParam jqgridparam)
        {
            try
            {
                DataTable ListData = OA_PMCSCPGbll.HSGetPMCData(cpxh, gdh, ref jqgridparam);
                var JsonData = new
                {
                    total = jqgridparam.total,
                    page = jqgridparam.page,
                    records = jqgridparam.records,
                    //costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData,
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception )
            {

                throw;
            }

        }
        public ActionResult HSGridJsopNewTo(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                DataTable ListData = OA_PMCSCPGbll.HSGetPMCDataTo(keywords, ref jqgridparam);
                var JsonData = new
                {
                    total = jqgridparam.total,
                    page = jqgridparam.page,
                    records = jqgridparam.records,
                    //costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData,
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception )
            {

                throw;
            }

        }
        public ActionResult PMCKFDeleteTo(string KeyValue)
        {
            string sql = string.Format(@" delete from PMC_核数库存 where id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Success = false, Code = "1", Message = "删除成功！" }.ToString());
        }
        public ActionResult HSFFormTo()
        {
            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="date">日期</param>
        /// <param name="workNum">工号</param>
        /// <param name="Machineplatform">机台</param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public ActionResult GridPageJsonNew(string dateWork, string jgdh, string opData, string workNum, string isbf, string itere, string EndWork, string pc, JqGridParam jqgridparam)
        {
            try
            {
                //string sql = string.Format(@"update OA_PMCSCPG set Classproduction='0' where Classproduction like  '%sp%'");
                //DataFactory.Database().FindTableBySql(sql);
                if (string.IsNullOrEmpty(dateWork))
                {
                    dateWork = DateTime.Now.ToString("yyyy-MM-dd");
                }
                string year = DateTime.Now.ToString("yyyy-MM-dd").ToString();
                DataTable ListData = OA_PMCSCPGbll.GetPMCData(workNum, jgdh, opData, dateWork, isbf, year, EndWork, pc, ref jqgridparam);
                try
                {
                    if (ListData.Rows.Count > 0)
                    {
                        for (int i = 0; i < ListData.Rows.Count; i++)
                        {
                            string ban = "";
                            string time = "";
                            string endtime = "";
                            if (ListData.Rows[i]["shift"].ToString() == "A")
                            {
                                ban = "白";
                                time = Convert.ToDateTime(ListData.Rows[i]["datework"]).ToString("yyyy-MM-dd") + " 08:30:00.000";
                                endtime = Convert.ToDateTime(ListData.Rows[i]["datework"]).ToString("yyyy-MM-dd") + " 17:30:00.000";
                            }
                            else if (ListData.Rows[i]["shift"].ToString() == "B")
                            {
                                ban = "中";
                                time = Convert.ToDateTime(ListData.Rows[i]["datework"]).ToString("yyyy-MM-dd") + " 16:30:00.000";
                                endtime = Convert.ToDateTime(ListData.Rows[i]["datework"]).AddDays(1).ToString("yyyy-MM-dd") + " 01:30:00.000";
                            }
                            else if (ListData.Rows[i]["shift"].ToString() == "C")
                            {
                                ban = "夜";
                                time = Convert.ToDateTime(ListData.Rows[i]["datework"]).ToString("yyyy-MM-dd") + " 00:30:00.000";
                                endtime = Convert.ToDateTime(ListData.Rows[i]["datework"]).AddDays(1).ToString("yyyy-MM-dd") + " 09:30:00.000";
                            }
                            string tsql = "";
                            if (ListData.Rows[i]["Processname"].ToString() == "5" || ListData.Rows[i]["Processname"].ToString() == "50")
                            {
                                tsql = string.Format(@"select isnull( SUM(进出数量),0)  as num from PMC_WIP进出登记记录 where 生产计划ID=(select top 1 生产计划ID from PMC_WIP生产计划 where   产品型号='{0}'
and 工单号= '{1}' and  工序= '{2}') and 班次='{3}'  and  登记类型='入' and 登记时间   between '{4}' and '{5}' and  经手人 ='{6}'",
      ListData.Rows[i]["partnumber"].ToString(), ListData.Rows[i]["processingnumber"].ToString(), ListData.Rows[i]["Processname"].ToString(), ban, time, endtime, ListData.Rows[i]["Name"].ToString());
                            }
                            else
                            {
                                tsql = string.Format(@"
update OA_PMCSCPG set processingnumber='',Processname='' where processingnumber='&nbsp;'
select isnull( SUM(进出数量),0)  as num from PMC_WIP进出登记记录 where 生产计划ID=(select top 1 生产计划ID from PMC_WIP生产计划 where   产品型号='{0}'
and 工单号= '{1}' and  工序= '{2}') and 班次='{3}' and 设备编号='{4}' and  登记类型='入' and 登记时间   between '{5}' and '{6}' and  经手人 ='{7}'",
           ListData.Rows[i]["partnumber"].ToString(), ListData.Rows[i]["processingnumber"].ToString(), ListData.Rows[i]["Processname"].ToString(), ban, ListData.Rows[i]["Machineplatform"].ToString(), time, endtime, ListData.Rows[i]["Name"].ToString());

                            }
                            DataTable dst = DataFactory.Database().FindTableBySql(tsql);
                            string num = "0";
                            if (dst.Rows.Count > 0)
                            {
                                num = dst.Rows[0]["num"].ToString();
                            }

                            ListData.Rows[i]["brgy"] = num;
                        }
                    }
                }
                catch (Exception)
                {

                    throw;
                }

                var JsonData = new
                {
                    total = jqgridparam.total,
                    page = jqgridparam.page,
                    records = jqgridparam.records,
                    //costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData,
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception )
            {
                return null;

            }

        }


        public ActionResult WIPIndex()
        {
            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="date">日期</param>
        /// <param name="workNum">工号</param>
        /// <param name="Machineplatform">机台</param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public ActionResult GridPageJsonNewTo(string dateWork, string isbf, JqGridParam jqgridparam)
        {
            try
            {
                string sql = string.Format(@"update OA_PMCSCPG set Classproduction='0' where Classproduction like  '%sp%'");
                DataFactory.Database().FindTableBySql(sql);
                if (string.IsNullOrEmpty(dateWork))
                {
                    dateWork = DateTime.Now.ToString("yyyy-MM-dd");
                }
                DataTable ListData = OA_PMCSCPGbll.GetPMCDataTo(dateWork, isbf, ref jqgridparam);

                var JsonData = new
                {
                    total = jqgridparam.total,
                    page = jqgridparam.page,
                    records = jqgridparam.records,
                    //costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData,
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception)
            {
                return null;

            }

        }

        /// <summary>
        /// 出入库数据
        /// </summary>
        /// <param name="date">日期</param>
        /// <param name="workNum">工号</param>
        /// <param name="Machineplatform">机台</param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public ActionResult ISGridPageJsonNewTo(string dateWork, string isbf, JqGridParam jqgridparam)
        {
            try
            {


                DataTable ListData = OA_PMCSCPGbll.ISGetPMCDataTo(dateWork, isbf, ref jqgridparam);

                var JsonData = new
                {
                    total = jqgridparam.total,
                    page = jqgridparam.page,
                    records = jqgridparam.records,
                    //costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData,
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception )
            {
                return null;

            }

        }




        /// <summary>
        /// 导出 Excel
        /// </summary>
        /// <param name="date">日期</param>
        /// <param name="workNumber">工号</param>
        /// <param name="machinePlatform">机台</param>
        /// <returns></returns>
        public void ExportExcel(string dateWork, string workNumber, string machinePlatform)
        {
            string filename = "生产派工单" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");



            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@" select Datework,Partnumber,producttype,Processingnumber,SzdId,Processname,Name,Shift,Worknumber,Machineplatform,Devicename,Workcenter,ClassPaiCha,Classproduction,Quantitysheet,Scrapnumber,controlcode,redcontrol,sssl,bhgsl from (
	select a.*,redcontrol=( select DeviceRedNumber from [10.2.50.27].MYOA.[dbo].T_Me_Device where DeviceNumber= a.ControlCode),
sb=( select Device from [10.2.50.27].MYOA.[dbo].T_Me_Device where DeviceNumber= a.ControlCode),
	(
            select count(*) from MFG_ProductInfo 
			 left join OA_PMCSCPGTo b on a.id=b.mainid
            where 1=1 and( jobNum = a.ControlCode or jobNum=( select DeviceRedNumber from [10.2.50.27].MYOA.[dbo].T_Me_Device where DeviceNumber= a.ControlCode)) and dateTime >= b.starttime
             and dateTime <=isnull(b.endtime,CONVERT(varchar(100), b.starttime, 23)+' '+ f.endtime  )) as sssl,
			 (select '{0} '+Starttime from OA_ABCBaiCitime where Shift=a.Shift) as StartTimes,
			 (select '{0} '+Endtime from OA_ABCBaiCitime where Shift=a.Shift) as Endtimes,
             (
            		select count(*) from MFG_ProductInfo
						 left join OA_PMCSCPGTo b on a.id=b.mainid
						where jobNum =( select DeviceRedNumber from [10.2.50.27].MYOA.[dbo].T_Me_Device where DeviceNumber= a.ControlCode)  and dateTime >= b.starttime
             and dateTime <= isnull(b.endtime,CONVERT(varchar(100), b.starttime, 23)+' '+ f.endtime  )
             ) as bhgsl,
			 isnull((select sum(CONVERT(DECIMAL(5,2), DATEDIFF(SECOND,c.starttime,c.endtime)/3600.0)) from OA_PMCSCPGTo c where a.id=c.mainid),0) as hs,
			 (select count(*) from MFG_ProductInfo 
			 left join OA_PMCSCPGTo b on a.id=b.mainid
            where 1=1 and( jobNum = a.ControlCode or jobNum=( select DeviceRedNumber from [10.2.50.27].MYOA.[dbo].T_Me_Device where DeviceNumber= a.ControlCode)) and dateTime >= b.starttime
             and dateTime <=isnull(b.endtime,CONVERT(varchar(100), b.starttime, 23)+' '+ f.endtime  )) -(
            		select count(*) from MFG_ProductInfo
						 left join OA_PMCSCPGTo b on a.id=b.mainid
						where jobNum =( select DeviceRedNumber from [10.2.50.27].MYOA.[dbo].T_Me_Device where DeviceNumber= a.ControlCode)  and dateTime >= b.starttime
             and dateTime <= isnull(b.endtime,CONVERT(varchar(100), b.starttime, 23)+' '+ f.endtime  )
             ) 
            				as aglls ,
            				totalNumber = 0
                         from OA_PMCSCPG a  left join OA_ABCBaiCitime f on a.Shift = f.Shift  
            			 where 1=1     and Datework = '{0}' ) ts  ", dateWork);

            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
            di2.Add(new int[] { 1, 0 }, dt);

            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\生产派工单.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", null, di2);
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }

        public void ExportExcelTo(string dateWork, string workNumber)
        {
            string filename = "生产派工单" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");

            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"
select Datework,Partnumber,producttype,Processingnumber,saleno,Processname,Name,Shift,Worknumber,Machineplatform,Devicename,Workcenter,ClassPaiCha,(case when ClassPaiCha!='' and ClassPaiCha is not null then ClassPaiCha else classproduction end ) as pcsl,Quantitysheet,Scrapnumber,sssl,bhgsl,hs as 平均耗时,null as 标准效率,ssjhs as 总耗时,currentyield as 实际产量,Feedback from (
select a.*,( select count(*) from MFG_ProductInfo where dateTime >=(
  select top 1 b.starttime from OA_PMCSCPGTo b 
  where b.mainid=a.id
  ) and dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,'{0}')+' '+f.Endtime else  '{0} '+f.Endtime end)
  and ( jobNum = a.ControlCode or jobNum=a.HCodek)) sssl,(case when ClassPaiCha!='' and ClassPaiCha is not null then ClassPaiCha else classproduction end ) as pcsl,
			 (select '{0} '+Starttime from OA_ABCBaiCitime where Shift=a.Shift) as StartTimes,
			 (select '{0} '+Endtime from OA_ABCBaiCitime where Shift=a.Shift) as Endtimes,
         ( select count(*) from MFG_ProductInfo where dateTime >=(
 select top 1 b.starttime from OA_PMCSCPGTo b 
  where b.mainid=a.id
  ) and dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,'{0}')+' '+f.Endtime else  '{0} '+f.Endtime end)
  and jobNum=a.HCodek) bhgsl,( (
						  select COUNT(*)
 from[dbo].[MFG_ProductInfo] where ( jobNum = a.ControlCode or jobNum=a.HCodek) and  dateTime >='{0} '+f.Starttime
 and dateTime <='{0} '+f.Endtime
 ) /3600.0) hs,isnull(
			 (select sum(CONVERT(DECIMAL(9,2), DATEDIFF(SECOND,c.starttime,isnull(c.endtime,DATEADD(hh,8,c.starttime)))/3600.0)) from OA_PMCSCPGTo c where a.id=c.mainid),0) as ssjhs,
( select count(*) from MFG_ProductInfo where dateTime >=(
 select top 1 b.starttime from OA_PMCSCPGTo b 
  where b.mainid=a.id
  ) and dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,'{0}')+' '+f.Endtime else  '{0} '+f.Endtime end)
  and  jobNum = a.ControlCode ) aglls ,
            				totalNumber = 0
                         from OA_PMCSCPG a  left join OA_ABCBaiCitime f on a.Shift = f.Shift  
            			 where 1=1     and Datework >= '{0}' and Datework<='{1}')tt order by Datework desc,[shift]", dateWork, workNumber);




            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
            di2.Add(new int[] { 1, 0 }, dt);

            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\生产派工单.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", null, di2);
            //filename = Server.UrlDecode("Proforma Invoice-" + fhEntity.FhDh + ".xls");//返回客户端文件名称
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }

        /// <summary>
        /// 新导出
        /// </summary>
        /// <param name="dateWork"></param>
        /// <param name="workNumber"></param>
        public void ExportExcelToo(string dateWork, string workNumber)
        {
            string filename = "生产报告" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");

            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"update OA_PMCSCPG set Processname='0' where  Processname='&nbsp;'
select Processname,Devicename,Workcenter,(select top 1 device  from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where sbbh= Machineplatform) sbdm,Machineplatform,datework,processingnumber,partnumber,quantitysheet as xsddl,
(case when ClassPaiCha!='' and ClassPaiCha is not null then ClassPaiCha else classproduction end )  pcsl,shift,
'' brgy,

isnull( CONVERT(varchar,(select top 1 isnull(ProdTime,0) FROM [10.2.50.27].MYOA.dbo.T_Me_Tool m where  m.mecode=Partnumber  and m.menum=Processname and m.marks='1'	order by m.ID DESC)
+(select top 1 isnull( MeZJTime,0) FROM [10.2.50.27].MYOA.dbo.T_Me_Tool m where  m.mecode=Partnumber  and m.menum=Processname and m.marks='1'	order by m.ID DESC)
),0) gs,SzdId,CONVERT(int, isnull((select top 1 QtyOrded from [10.2.50.27].qadprod.dbo.SalesOrdDetail
where SalesOrd=(select top 1 SalesJob from [10.2.50.27].qadprod.dbo.WorkOrdMaster where WorkOrd=Processingnumber)),0)) as 订单量,CustomerShortName from OA_PMCSCPG t
 left join (select c.CustomerShortName,a.SalesJob,a.WorkOrd from [10.2.50.27].QADProd.dbo.WorkOrdMaster a 
left join  [10.2.50.27].QADProd.dbo.SalesOrdMaster b on a.salesjob=b.SalesOrd
left join [10.2.50.27].myoa.dbo.C_CRM_Customer c on b.ShipTo=c.QADCusID) m on t.processingnumber=m.WorkOrd
  where Processname not in('返工','包装','OP10','锯料' ) and Datework>='{0}' and Datework<='{1}' order by Datework  desc", dateWork, workNumber);
            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string ban = "";
                    string time = "";
                    string endtime = "";
                    if (dt.Rows[i]["shift"].ToString() == "A")
                    {
                        ban = "白";
                        time = Convert.ToDateTime(dt.Rows[i]["datework"]).ToString("yyyy-MM-dd") + " 08:30:00.000";
                        endtime = Convert.ToDateTime(dt.Rows[i]["datework"]).ToString("yyyy-MM-dd") + " 17:30:00.000";
                    }
                    else if (dt.Rows[i]["shift"].ToString() == "B")
                    {
                        ban = "中";
                        time = Convert.ToDateTime(dt.Rows[i]["datework"]).ToString("yyyy-MM-dd") + " 16:30:00.000";
                        endtime = Convert.ToDateTime(dt.Rows[i]["datework"]).AddDays(1).ToString("yyyy-MM-dd") + " 01:30:00.000";
                    }
                    else if (dt.Rows[i]["shift"].ToString() == "C")
                    {
                        ban = "夜";
                        time = Convert.ToDateTime(dt.Rows[i]["datework"]).ToString("yyyy-MM-dd") + " 00:30:00.000";
                        endtime = Convert.ToDateTime(dt.Rows[i]["datework"]).AddDays(1).ToString("yyyy-MM-dd") + " 09:30:00.000";
                    }
                    if (dt.Rows[i]["partnumber"].ToString() == "1M2646-00101" && dt.Rows[i]["processingnumber"].ToString() == "03100002" && dt.Rows[i]["shift"].ToString() == "A" && dt.Rows[i]["Processname"].ToString() == "20" && dt.Rows[i]["Machineplatform"].ToString() == "CC-01-008")
                    {

                    }
                    string tsql = string.Format(@"select isnull( SUM(进出数量),0)  as num from PMC_WIP进出登记记录 where 生产计划ID=(select top 1 生产计划ID from PMC_WIP生产计划 where   产品型号='{0}'
and 工单号= '{1}' and  工序= '{2}') and 班次='{3}' and 设备编号='{4}' and ( 登记类型='入' or 登记类型='交班' ) and 登记时间 between '{5}' and '{6}'  ",
dt.Rows[i]["partnumber"].ToString(), dt.Rows[i]["processingnumber"].ToString(), dt.Rows[i]["Processname"].ToString(), ban, dt.Rows[i]["Machineplatform"].ToString(), time, endtime);
                    DataTable dst = DataFactory.Database().FindTableBySql(tsql);
                    string num = "0";
                    if (dst.Rows.Count > 0)
                    {
                        num = dst.Rows[0]["num"].ToString();
                    }
                    //if (num=="0")
                    //{
                    //    dt.Rows[i]["gs"] = "0.0000";
                    //}
                    dt.Rows[i]["brgy"] = num;
                }
            }
            di2.Add(new int[] { 1, 0 }, dt);

            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\生产报告.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", null, di2);
            //filename = Server.UrlDecode("Proforma Invoice-" + fhEntity.FhDh + ".xls");//返回客户端文件名称
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }

        /// <summary>
        /// 导出日报表
        /// </summary>
        /// <returns></returns>



        public void ExportExcelToDAY(string dateWork, string workNumber)
        {
            string filename = "生产派工单日报表" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");

            StringBuilder sb = new StringBuilder();
            ///字段待补充,name  5.28   数据库表OA_PMCSCPG   sssl改为Currentyield
            sb.AppendFormat(@"
select id,Datework,Partnumber,Processingnumber,Processname,Machineplatform,'' as 机台名称,
  Name,Shift,''	理论班产,classpaicha,quantitysheet,Currentyield,(Currentyield-bhgsl) 合格数量,bhgsl, '', 
  '' as 设备可用率,'' as 设备有效率,'' as 良品率,'' as 设备使用率,'' as 排成时间,'' as 宽放时间,
  '' as 程序min,'' as 装夹时间min,'' as 循环时间,
   '' as 非计划停机,'' as 计划达成率,'' as 设备调整,
    '' as 故障停机,'' as 设备维护,'' as 新品调试,
	 '' as 切换工单计划,'' as 切换工单人员,'' as 质量问题,
	    '' as 工艺问题,'' as 刀具工装损坏,'' as 请假,
		   '' as 机器节拍1,'' as 机器节拍2,


feedback as 停机原因 from (
select a.*,( select count(*) from MFG_ProductInfo where dateTime >=(
  select top 1 b.starttime from OA_PMCSCPGTo b 
  where b.mainid=a.id
  ) and dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,'{0}')+' '+f.Endtime else  '{0} '+f.Endtime end)
  and ( jobNum = a.ControlCode or jobNum=a.HCodek)) sssl,(case when ClassPaiCha!='' and ClassPaiCha is not null then ClassPaiCha else classproduction end ) as pcsl,
			 (select '{0} '+Starttime from OA_ABCBaiCitime where Shift=a.Shift) as StartTimes,
			 (select '{0} '+Endtime from OA_ABCBaiCitime where Shift=a.Shift) as Endtimes,
         ( select count(*) from MFG_ProductInfo where dateTime >=(
 select top 1 b.starttime from OA_PMCSCPGTo b 
  where b.mainid=a.id
  ) and dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,'{0}')+' '+f.Endtime else  '{0} '+f.Endtime end)
  and jobNum=a.HCodek) bhgsl,( (
						  select COUNT(*)
 from[dbo].[MFG_ProductInfo] where ( jobNum = a.ControlCode or jobNum=a.HCodek) and  dateTime >='{0} '+f.Starttime
 and dateTime <='{0} '+f.Endtime
 ) /3600.0) hs,isnull(
			 (select sum(CONVERT(DECIMAL(9,2), DATEDIFF(SECOND,c.starttime,isnull(c.endtime,DATEADD(hh,8,c.starttime)))/3600.0)) from OA_PMCSCPGTo c where a.id=c.mainid),0) as ssjhs,
( select count(*) from MFG_ProductInfo where dateTime >=(
 select top 1 b.starttime from OA_PMCSCPGTo b 
  where b.mainid=a.id
  ) and dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,'{0}')+' '+f.Endtime else  '{0} '+f.Endtime end)
  and  jobNum = a.ControlCode ) aglls ,
            				totalNumber = 0
                         from OA_PMCSCPG a  left join OA_ABCBaiCitime f on a.Shift = f.Shift  
            			 where 1=1     and Datework >= '{0}' and Datework<='{1}')tt order by Datework desc,[shift]", dateWork, workNumber);




            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
            // di2.Add(new int[] { 2, 0 }, dt);

            sb = new StringBuilder();
            ///字段待补充,name
            sb.AppendFormat(@"  SELECT 
      mainid,
           MAX(CASE wrong WHEN '故障停机' THEN starttime   ELSE '  ' END) AS '故障停机开始',
      MAX(CASE wrong WHEN '故障停机' THEN stoptime  ELSE '' END) AS '故障停机停止',      	
	  MAX(CASE wrong WHEN '设备维护' THEN starttime   ELSE 0 END) AS '设备维护开始',
      MAX(CASE wrong WHEN '设备维护' THEN stoptime   ELSE 0 END) AS '设备维护停止',
      MAX(CASE wrong WHEN '新品调试' THEN starttime   ELSE '  ' END) AS '新品调试开始',
      MAX(CASE wrong WHEN '新品调试' THEN stoptime   ELSE '   ' END) AS '新品调试停止',
      

   MAX(CASE wrong WHEN '设备调整' THEN starttime   ELSE '  ' END) AS '设备调整开始',
      MAX(CASE wrong WHEN '设备调整' THEN stoptime   ELSE '   ' END) AS '设备调整停止',

	  MAX(CASE wrong WHEN '切换工单(人员)' THEN starttime   ELSE '  ' END) AS '切换工单开始(人员)',
      MAX(CASE wrong WHEN '切换工单(人员)' THEN stoptime   ELSE '   ' END) AS '切换工单停止(人员)',
	   	    MAX(CASE wrong WHEN '切换工单(计划)' THEN starttime   ELSE '  ' END) AS '切换工单开始(计划)',
      MAX(CASE wrong WHEN '切换工单(计划)' THEN stoptime   ELSE '   ' END) AS '切换工单停止(计划)',
	  	  
        MAX(CASE wrong WHEN '质量问题' THEN starttime   ELSE '  ' END) AS '质量问题开始',
      MAX(CASE wrong WHEN '质量问题' THEN stoptime   ELSE '   ' END) AS '质量问题停止',

        MAX(CASE wrong WHEN '工艺问题' THEN starttime   ELSE '  ' END) AS '工艺问题开始',
      MAX(CASE wrong WHEN '工艺问题' THEN stoptime   ELSE '   ' END) AS '工艺问题停止',
        MAX(CASE wrong WHEN '刀具工装损坏' THEN starttime   ELSE '  ' END) AS '刀具工装开始',
      MAX(CASE wrong WHEN '刀具工装损坏' THEN stoptime   ELSE '   ' END) AS '刀具工装损坏停止',
        MAX(CASE wrong WHEN '请假' THEN starttime   ELSE '  ' END) AS '请假开始',
      MAX(CASE wrong WHEN '请假' THEN stoptime   ELSE '   ' END) AS '请假停止'
FROM dbo.OA_PMCSCPGToWrongto   where notedowntime >='{0}' and notedowntime<='{1}'   and stoptime is not null
GROUP BY mainid   ", dateWork, workNumber);
            DataTable dt2 = DataFactory.Database().FindTableBySql(sb.ToString());
            string ss = "1900/1/1 0:00:00";
            for (int i = 0; i < dt2.Rows.Count; i++)
            {
                DataRow dr = dt2.Rows[i];
                for (int j = 0; j < dt2.Columns.Count; j++)
                {
                    ss = "1900/1/1 0:00:00";
                    if (dr[j].ToString() == ss)
                    {
                        dr[j] = DBNull.Value;
                    }

                }
            }
            DataTable dt_last = dt2.Copy();
            dt_last.Columns.Add("设备使用率", typeof(double));
            dt_last.Columns.Add("非计划停机", typeof(string));
            dt_last.Columns.Add("故障停机", typeof(string));
            dt_last.Columns.Add("设备维护", typeof(string));
            dt_last.Columns.Add("设备调整", typeof(string));
            dt_last.Columns.Add("新品调试", typeof(string));
            dt_last.Columns.Add("设备可用率", typeof(double));
            dt_last.Columns.Add("计划达成率", typeof(string));
            dt_last.Columns.Add("质量问题", typeof(string));
            dt_last.Columns.Add("工艺问题", typeof(string));
            dt_last.Columns.Add("刀具工装损坏", typeof(string));
            dt_last.Columns.Add("请假", typeof(string));
            dt_last.Columns.Add("切换工单(人员)", typeof(string));
            dt_last.Columns.Add("切换工单(计划)", typeof(string));
            foreach (DataRow dr in dt_last.Rows)
            {
                double i_非计划停机 = 0;
                if (dr["故障停机开始"].ToString() != "")
                {

                    DateTime t1 = DateTime.Parse(dr["故障停机开始"].ToString());
                    DateTime t2 = DateTime.Parse(dr["故障停机停止"].ToString());
                    System.TimeSpan t3 = t1 - t2;  //两个时间相减 。默认得到的是 两个时间之间的天数   得到：365.00:00:00                  
                    double getHours = t3.TotalMinutes; //将这个天数转换成小时, 返回值是double类型的 
                    getHours = System.Math.Abs(getHours);
                    dr["故障停机"] = getHours;
                    i_非计划停机 = i_非计划停机 + getHours;
                }
                if (dr["设备维护开始"].ToString() != "")
                {
                    DateTime t1 = DateTime.Parse(dr["设备维护开始"].ToString());
                    DateTime t2 = DateTime.Parse(dr["设备维护停止"].ToString());
                    System.TimeSpan t3 = t1 - t2;
                    double getHours = t3.TotalMinutes;
                    getHours = System.Math.Abs(getHours);
                    dr["设备维护"] = getHours;
                    i_非计划停机 = i_非计划停机 + getHours;

                }
                if (dr["新品调试开始"].ToString() != "")
                {
                    DateTime t1 = DateTime.Parse(dr["新品调试开始"].ToString());
                    DateTime t2 = DateTime.Parse(dr["新品调试停止"].ToString());
                    System.TimeSpan t3 = t1 - t2;
                    double getHours = t3.TotalMinutes;
                    getHours = System.Math.Abs(getHours);
                    getHours = System.Math.Abs(getHours);
                    dr["新品调试"] = getHours;
                    i_非计划停机 = i_非计划停机 + getHours;

                }
                if (dr["设备调整"].ToString() != "")
                {
                    DateTime t1 = DateTime.Parse(dr["设备调整开始"].ToString());
                    DateTime t2 = DateTime.Parse(dr["设备调整停止"].ToString());
                    System.TimeSpan t3 = t1 - t2;
                    double getHours = t3.TotalMinutes;
                    getHours = System.Math.Abs(getHours);
                    getHours = System.Math.Abs(getHours);
                    dr["设备调整"] = getHours;
                    i_非计划停机 = i_非计划停机 + getHours;

                }
                if (dr["切换工单开始(人员)"].ToString() != "")
                {
                    DateTime t1 = DateTime.Parse(dr["切换工单开始(人员)"].ToString());
                    DateTime t2 = DateTime.Parse(dr["切换工单停止(人员)"].ToString());
                    System.TimeSpan t3 = t1 - t2;
                    double getHours = t3.TotalMinutes;
                    getHours = System.Math.Abs(getHours);
                    dr["切换工单(人员)"] = getHours;
                    i_非计划停机 = i_非计划停机 + getHours;

                }
                if (dr["切换工单开始(计划)"].ToString() != "")
                {
                    DateTime t1 = DateTime.Parse(dr["切换工单开始(计划)"].ToString());
                    DateTime t2 = DateTime.Parse(dr["切换工单停止(计划)"].ToString());
                    System.TimeSpan t3 = t1 - t2;
                    double getHours = t3.TotalMinutes;
                    getHours = System.Math.Abs(getHours);
                    dr["切换工单(计划)"] = getHours;
                    i_非计划停机 = i_非计划停机 + getHours;

                }

                if (dr["质量问题开始"].ToString() != "")
                {
                    DateTime t1 = DateTime.Parse(dr["质量问题开始"].ToString());
                    DateTime t2 = DateTime.Parse(dr["质量问题停止"].ToString());
                    System.TimeSpan t3 = t1 - t2;
                    double getHours = t3.TotalMinutes;
                    getHours = System.Math.Abs(getHours);
                    dr["质量问题"] = getHours;
                    i_非计划停机 = i_非计划停机 + getHours;

                }
                if (dr["工艺问题开始"].ToString() != "")
                {
                    DateTime t1 = DateTime.Parse(dr["工艺问题开始"].ToString());
                    DateTime t2 = DateTime.Parse(dr["工艺问题停止"].ToString());
                    System.TimeSpan t3 = t1 - t2;
                    double getHours = t3.TotalMinutes;
                    getHours = System.Math.Abs(getHours);
                    dr["工艺问题"] = getHours;
                    i_非计划停机 = i_非计划停机 + getHours;

                }
                if (dr["刀具工装开始"].ToString() != "")
                {
                    DateTime t1 = DateTime.Parse(dr["刀具工装开始"].ToString());
                    DateTime t2 = DateTime.Parse(dr["刀具工装损坏停止"].ToString());
                    System.TimeSpan t3 = t1 - t2;
                    double getHours = t3.TotalMinutes;
                    getHours = System.Math.Abs(getHours);
                    dr["刀具工装损坏"] = getHours;
                    i_非计划停机 = i_非计划停机 + getHours;

                }
                if (dr["请假开始"].ToString() != "")
                {
                    DateTime t1 = DateTime.Parse(dr["请假开始"].ToString());
                    DateTime t2 = DateTime.Parse(dr["请假停止"].ToString());
                    System.TimeSpan t3 = t1 - t2;
                    double getHours = t3.TotalMinutes;
                    getHours = System.Math.Abs(getHours);
                    dr["请假"] = getHours;
                    i_非计划停机 = i_非计划停机 + getHours;

                }
                ///字段

                dr["非计划停机"] = i_非计划停机;
            }
            ////// dt_总处理  设备可用率    设备调整

            string sql = @"select pr.*,pm.devicedesc  from  字典_机台与装夹时间对应表 pr  inner join [10.2.50.27].[MYOA].[dbo].[T_Me_Device] pm on pm.sbbh = pr.机台编号";
            DataTable dt_装夹机台 = DataFactory.Database().FindTableBySql(sql.ToString());

            foreach (DataRow dr in dt.Rows)
            {

                dr["排成时间"] = 480;
                dr["宽放时间"] = 60;
                //节拍待定
                dr["机器节拍1"] = 1;
                dr["机器节拍2"] = 40;
                if (dr["Currentyield"].ToString() != "0")
                {
                    dr["良品率"] = (double.Parse(dr["合格数量"].ToString()) / double.Parse(dr["Currentyield"].ToString())).ToString("0.##%");

                }
                else
                {
                    dr["良品率"] = 0;
                }

                DataRow[] drm_装夹 = dt_装夹机台.Select(string.Format("机台编号='{0}'", dr["Machineplatform"]));
                if (drm_装夹.Length > 0)
                {
                    dr["机台名称"] = drm_装夹[0]["devicedesc"].ToString();
                    dr["装夹时间min"] = drm_装夹[0]["装夹时间"].ToString();

                }
                else
                {
                    dr["机台名称"] = "为找到此机台 联系iss添加";
                    dr["装夹时间min"] = 0;
                }

                dr["程序min"] = (1 + double.Parse(dr["机器节拍2"].ToString()) / 60).ToString("0.00");
                dr["循环时间"] = double.Parse(dr["程序min"].ToString()) + double.Parse(dr["装夹时间min"].ToString());
                DataRow[] drm = dt_last.Select(string.Format("mainid='{0}'", dr["id"]));

                if (drm.Length > 0)
                {
                    dr["非计划停机"] = drm[0]["非计划停机"].ToString();
                    dr["故障停机"] = drm[0]["故障停机"].ToString();
                    dr["设备维护"] = drm[0]["设备维护"].ToString();
                    dr["新品调试"] = drm[0]["新品调试"].ToString();
                    dr["切换工单人员"] = drm[0]["切换工单(人员)"].ToString();
                    dr["切换工单计划"] = drm[0]["切换工单(计划)"].ToString();
                    dr["质量问题"] = drm[0]["质量问题"].ToString();
                    dr["工艺问题"] = drm[0]["工艺问题"].ToString();
                    dr["刀具工装损坏"] = drm[0]["刀具工装损坏"].ToString();
                    dr["请假"] = drm[0]["请假"].ToString();
                    dr["计划达成率"] = drm[0]["计划达成率"].ToString();


                }
                else
                {

                    dr["非计划停机"] = 0;
                }


                double d_非计划停机 = double.Parse(dr["非计划停机"].ToString());
                double s2s = 420 - d_非计划停机;
                dr["设备使用率"] = (s2s / 480).ToString("0.##%");
                dr["设备可用率"] = "88%";
                if (dr["Currentyield"].ToString() != "0")
                {
                    dr["设备有效率"] = (double.Parse(dr["合格数量"].ToString()) / double.Parse(dr["Currentyield"].ToString())).ToString("0.##%");


                }
                else
                {
                    dr["设备有效率"] = 0;
                }


            }
            dt.Columns.Remove("id");

            di2.Add(new int[] { 3, 0 }, dt);
            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\生产日报表.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", null, di2);
            //filename = Server.UrlDecode("Proforma Invoice-" + fhEntity.FhDh + ".xls");//返回客户端文件名称
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }



        public ActionResult XZJT()
        {
            return View();
        }
        public ActionResult XZJTTo()
        {
            return View();
        }
        public ActionResult DSSJ()
        {
            return View();
        }

        public ActionResult DSSJTo()
        {
            return View();
        }



        /// <summary>
        /// 派工单复制功能
        /// </summary>
        /// <returns></returns>
        public ActionResult FormCopy()
        {
            return View();
        }
        public ActionResult Ljhsr(string KeyValue)
        {
            try
            {

                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_PMCSCPGbll.GetPMCXZData(KeyValue);
                //            string sql = string.Format(@"SELECT 
                //            a.WorkOrd
                //            FROM [10.2.50.27].QADProd.dbo.WorkOrdMaster a 
                //            where a.STATUS <>'C' AND a.ItemNum = '{0}'
                //group by a.WorkOrd", KeyValue);

                //            string sql = string.Format(@"SELECT 
                //            a.WorkOrd
                //            FROM [10.2.50.27].QADProd.dbo.WorkOrdMaster a 
                //            where a.STATUS <>'C' AND a.ItemNum = '{0}' and a.workord=(select distinct 工单号 as Code   from PMC_WIP生产计划 where 工单号 <> 'N/A'  and (是否关闭 is null or  是否关闭='否')  and  产品型号='{0}')
                //group by a.WorkOrd",KeyValue);
                //string sql = string.Format(@"select distinct 工单号 as WorkOrd   from PMC_WIP生产计划 where 工单号 <> 'N/A'  and (是否关闭 is null or  是否关闭='否')  and  产品型号='{0}'", KeyValue);
                string sql = string.Format(@"SELECT DISTINCT a.WorkOrd  FROM [10.2.50.27].QADProd.dbo.WorkOrdMaster a INNER JOIN [10.2.50.27].MYOA.dbo.T_Me_ProcessingData b ON a.WorkOrd=b.gdh  and a.STATUS <>'C' AND a.ItemNum='{0}' ", KeyValue);
                DataTable dtWorkOrd = DataFactory.Database().FindTableBySql(sql);
                var JsonData = new
                {
                    costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData,
                    workOrd = dtWorkOrd
                };
                return Content(JsonData.ToJson());

            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }


        public ActionResult LjhsrTo(string KeyValue)
        {
            try
            {

                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_PMCSCPGbll.GetPMCXZData(KeyValue);
                //            string sql = string.Format(@"SELECT 
                //            a.WorkOrd
                //            FROM [10.2.50.27].QADProd.dbo.WorkOrdMaster a 
                //            where a.STATUS <>'C' AND a.ItemNum = '{0}'
                //group by a.WorkOrd", KeyValue);

                //            string sql = string.Format(@"SELECT 
                //            a.WorkOrd
                //            FROM [10.2.50.27].QADProd.dbo.WorkOrdMaster a 
                //            where a.STATUS <>'C' AND a.ItemNum = '{0}' and a.workord=(select distinct 工单号 as Code   from PMC_WIP生产计划 where 工单号 <> 'N/A'  and (是否关闭 is null or  是否关闭='否')  and  产品型号='{0}')
                //group by a.WorkOrd",KeyValue);
                string sql = string.Format(@" select distinct 工单号  as WorkOrd   from PMC_WIP生产计划 where 工单号 <> 'N/A'  and (是否关闭 is null or  是否关闭='否')  and 产品型号 ='{0}'", KeyValue);
                DataTable dtWorkOrd = DataFactory.Database().FindTableBySql(sql);
                var JsonData = new
                {
                    costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData,
                    workOrd = dtWorkOrd
                };
                return Content(JsonData.ToJson());

            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }
        public ActionResult BCL(string KeyValue, string ter)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_PMCSCPGbll.GetPMCBLCata(KeyValue, ter);
                var JsonData = new
                {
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
        /// 同步QAD加工单数据
        /// </summary>
        /// <returns></returns>
        public ActionResult SynchronousQADData()
        {
            try
            {
                SalerController.DataSynWebService("WorkOrder");
                return Content(JsonConvert.SerializeObject("同步QAD加工单数据成功"));
            }
            catch (Exception)
            {
                return Content(JsonConvert.SerializeObject("同步QAD加工单数据失败"));
            }
        }

        public ActionResult ZTBH(string KeyValue, string ter, string stti)
        {
            try
            {
                string strJson = "";
                StringBuilder sb = new StringBuilder();
                if (KeyValue != "")
                {
                    sb.Append(string.Format("UPDATE [dbo].[OA_PMCSCPG] SET  state='工作中' where Quantitysheet > '{0}'and Processingnumber != '{0}'and Processingnumber = '{1}'and Processname = '{2}' ", KeyValue, ter, stti));
                }
                else
                {
                    sb.Append(string.Format("UPDATE [dbo].[OA_PMCSCPG] SET  state='已完成' where Quantitysheet = '{0}'and Processingnumber = '{1}'and Processname = '{2}'", KeyValue, ter, stti));
                }
                int success = repositoryfactory.Repository().ExecuteBySql(sb);
                if (success > 0)
                {
                    strJson = success.ToJson();
                }
                return Content(strJson);

            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }

        }
        public ActionResult Selection(string KeyValue, string ter)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_PMCSCPGbll.GetXZGXCata(KeyValue, ter);
                var JsonData = new
                {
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
        public ActionResult Gethb(string KeyValue)
        {
            string strJson = "";
            string sql = string.Format(@"SELECT * from OA_PMCSCPG where id ='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt != null && dt.Rows.Count > 0)
            {
                string dr = dt.Rows[0]["feedback"].ToString();
                strJson = JsonConvert.ToString(dr);
            }
            return Content(strJson);

        }
        /// <summary>
        /// 产量效率图表
        /// </summary>
        /// <returns></returns>
        public ActionResult MFGChartRet()
        {
            return View();
        }
        public ActionResult YGIndex()
        {
            return View();
        }
        public ActionResult YGForm()
        {
            return View();
        }
        public ActionResult YGDetail()
        {
            return View();
        }
        public ActionResult YGSetForm()
        {
            return View();
        }

        /// <summary>
        /// 执行存储过程
        /// </summary>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="chargeNumber">账号</param>
        /// <param name="workId">工号</param>
        /// <param name="partCode">零件号</param>
        /// <param name="partName">零件名</param>
        /// <param name="workOrder">工单号/param>
        /// <param name="workCenter">工作中心</param>
        /// <param name="dept">部门</param>
        /// <returns></returns>
        public DataTable GetWorkDataTimeDt(string startTime, string endTime, string chargeNumber, string workId, string partCode, string partName, string workOrder, string workCenter, string dept)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            startTime = Convert.ToDateTime(startTime).ToString("yyyy/MM/dd");
            endTime = Convert.ToDateTime(endTime).ToString("yyyy/MM/dd");
            parameter.Add(DbFactory.CreateDbParameter("@IN_sdate", startTime));
            parameter.Add(DbFactory.CreateDbParameter("@IN_edate", endTime));
            parameter.Add(DbFactory.CreateDbParameter("@IN_chargenumber", chargeNumber));
            parameter.Add(DbFactory.CreateDbParameter("@IN_empid", workId));
            parameter.Add(DbFactory.CreateDbParameter("@IN_partcode", partCode));
            parameter.Add(DbFactory.CreateDbParameter("@IN_partname", partName));
            parameter.Add(DbFactory.CreateDbParameter("@IN_workorder", workOrder));
            parameter.Add(DbFactory.CreateDbParameter("@IN_workcenter", workCenter));
            parameter.Add(DbFactory.CreateDbParameter("@IN_Dept", dept));

            return DataFactory.Database("eFlow_SqlServer").FindTableByProc("SP_CALC_WOrkTime_MFG", parameter.ToArray());

        }
        public DataTable GetWorkData(string startTime, string workId, string dept)
        {
            startTime = Convert.ToDateTime(startTime).ToString("yyyy-MM-dd");
            string sql = string.Format(@"select ste ,ent from (
 	select d.starttime as ste,isnull(d.endtime,CONVERT(varchar(100),  (case when f.shift='B' THEN DATEADD(DAY,1,d.starttime) ELSE d.starttime END), 23)+' '+ f.endtime  )  as ent
	
                         from OA_PMCSCPG a  left join OA_ABCBaiCitime f on a.Shift = f.Shift  
						 left join OA_PMCSCPGTo d on a.id=d.mainid
            			 where Datework = '{0}' and Worknumber='{1}' and Machineplatform='{2}' ) p where ste is not null  order by ste", startTime, workId, dept);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return dt;
        }
        public ActionResult MFGInex()
        {
            return View();
        }

        public ActionResult GetMFGViewEChartData(string StartTime, string EndTime, string workId, string controlCode, string jgdh, string ent, string hcodek)
        {
            if (StartTime == "")
            {
                StartTime = DateTime.Now.ToString("yyyy-MM-dd");
            }
            StartTime = Convert.ToDateTime(StartTime).ToString("yyyy-MM-dd");
            try
            {
                string sql = string.Format(@" select ste ,ent from (
 	select d.starttime as ste,isnull(d.endtime,CONVERT(varchar(100),  (case when f.shift<>'A' THEN DATEADD(DAY,1,d.starttime) ELSE d.starttime END), 23)+' '+ f.endtime  )  as ent
	
                         from OA_PMCSCPG a  left join OA_ABCBaiCitime f on a.Shift = f.Shift  
						 left join OA_PMCSCPGTo d on a.id=d.mainid
            			 where Datework = '{0}' and Worknumber='{1}' and Machineplatform='{2}' ) p where ste is not null  order by ste", StartTime, workId, jgdh);
                DataTable dt = DataFactory.Database().FindTableBySql(sql);
                if (!DataHelper.IsExistRows(dt))
                {
                    return Content("该员工无实时数量");
                }
                DateTime dtStart = new DateTime();
                DateTime dtEnd = new DateTime();
                List<EChartModel> li = new List<EChartModel>();


                string avgStr = "", maxStr = "0";
                int t = 0;


                dtStart = Convert.ToDateTime(dt.Rows[0]["ste"]);
                if (dt.Rows[0]["ent"].ToString() == "")
                {
                    dtEnd = DateTime.Now;
                }
                else
                {
                    dtEnd = Convert.ToDateTime(dt.Rows[0]["ent"]);
                }
                DataSet ds = OA_PMCSCPGbll.GetMFGChartData(controlCode, dtStart.ToString(), dtEnd.ToString(), controlCode, hcodek);
                DataTable ListData = ds.Tables[0];

                //得到最大值和平均值
                if (DataHelper.IsExistRows(ds.Tables[1]))
                {
                    avgStr = ds.Tables[1].Rows[0][0].ToString();
                    maxStr = ds.Tables[1].Rows[0][1].ToString();
                }

                if (DataHelper.IsExistRows(ListData))
                {
                    DataRow dr = ListData.NewRow();
                    dr["datetime"] = ListData.Rows[0]["kssj"].ToString();
                    if (dr["worknum"] == null)
                    {
                        dr["worknum"] = 0;
                    }
                    dr["worknum"] = Convert.ToInt32(ListData.Rows[0]["worknum"].ToString()) - 1;//得到第一次的个数

                    for (int i = 0; i < ListData.Rows.Count; i++)
                    {
                        EChartModel ecm = new EChartModel();
                        ecm.group = "生产耗时";
                        t = t + 1;

                        ecm.name = t.ToString();
                        ecm.otherA = ListData.Rows[i]["jssj"].ToString();

                        markLine ml = new markLine();
                        List<data> avg = new List<data>();
                        data avgData = new data();
                        avgData.type = "average";
                        avgData.name = "平均值";
                        avg.Add(avgData);
                        ml.data = avg;
                        ecm.markLine = ml;

                        ecm.type = "bar";
                        ecm.value = Convert.ToDecimal(ListData.Rows[i]["hs"].ToString());//显示每一个零件生产所耗时间
                        li.Add(ecm);
                    }
                }
                var JsonData = new
                {
                    datalist = li,
                    maxStr = maxStr,
                    avgStr = avgStr,

                };
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.StackTrace }.ToString());
            }
        }
        public ActionResult GetMFGViewEChartData1(string StartTime, string EndTime, string workId, string chargeNumber, string partCode, string partName, string workOrder, string workCenter, string jgdh, string controlCode, string hcodek)
        {
            try
            {
                DataTable dt = GetWorkData(StartTime, workId, jgdh);
                if (!DataHelper.IsExistRows(dt))
                {
                    return Content("该员工无实时数量");
                }
                //
                DateTime dtStart = new DateTime();
                DateTime dtEnd = new DateTime();
                List<EChartModel> li = new List<EChartModel>();
                DataTable ListData = null;

                string avgStr = "", maxStr = "0";
                dtStart = Convert.ToDateTime(dt.Rows[0]["ste"]);
                if (dt.Rows[0]["ent"].ToString() == "")
                {
                    dtEnd = DateTime.Now;
                }
                else
                {
                    dtEnd = Convert.ToDateTime(dt.Rows[0]["ent"]);
                }

                ListData = OA_PMCSCPGbll.GetMFGChartData(workId, dtStart.ToString(), dtEnd.ToString(), controlCode, hcodek).Tables[0];


                string avgSql = string.Format(@" select AVG(c.hs) as sss from (
                    select  * from (select LAG(dateTime) OVER(ORDER BY dateTime) as kssj, dateTime as jssj,isnull(datediff(second,
                    LAG(dateTime) OVER(ORDER BY dateTime), dateTime), 0) as hs from[dbo].[MFG_ProductInfo]  ) as t where t.kssj >= '{0}'
                    and t.jssj <= '{1}') as c", dtStart.ToString(), dtEnd.ToString());
                string maxSql = string.Format(@" select Max(c.hs) as sss from (
                    select  * from (select LAG(dateTime) OVER(ORDER BY dateTime) as kssj, dateTime as jssj,isnull(datediff(second,
                    LAG(dateTime) OVER(ORDER BY dateTime), dateTime), 0) as hs from[dbo].[MFG_ProductInfo]  ) as t where t.kssj >= '{0}'
                    and t.jssj <= '{1}') as c", dtStart.ToString(), dtEnd.ToString());

                DataTable avgDt = DataFactory.Database().FindTableBySql(avgSql);
                DataTable maxDt = DataFactory.Database().FindTableBySql(maxSql);

                if (avgDt.Rows.Count > 0)
                {
                    avgStr = avgDt.Rows[0][0].ToString();
                }

                if (maxDt.Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(maxDt.Rows[0][0].ToString().Trim()))
                    {
                        if (Convert.ToInt32(maxDt.Rows[0][0]) > Convert.ToInt32(maxStr))
                        {
                            maxStr = maxDt.Rows[0][0].ToString();
                        }
                    }

                }

                if (DataHelper.IsExistRows(ListData))
                {
                    DataRow dr = ListData.NewRow();
                    dr["datetime"] = ListData.Rows[0]["kssj"].ToString();
                    dr["worknum"] = Convert.ToInt32(ListData.Rows[0]["worknum"].ToString()) - 1;//得到第一次的个数
                }


                return Content(ListData.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.StackTrace }.ToString());
            }
        }
        public ActionResult DeleSdel(string userid)
        {
            string msg = "删除失败！";
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"delete from [dbo].[MFG_ProductInfo] where id='{0}'", userid);
            int rows = DataFactory.Database().ExecuteBySql(sb);
            if (rows > 0)
            {
                msg = "删除成功！";
            }
            return Json(new { msg });
        }
        public ActionResult Insertl(string workId, string controlCode, string useryear, string worknum)
        {
            string Id = Guid.NewGuid().ToString();
            string msg = "新增失败！";
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"insert into MFG_ProductInfo(id,workId,jobNum,dateTime,workNum) values('{0}','{1}','{2}','{3}','{4}')", Id, workId, controlCode, useryear, worknum);
            int rows = DataFactory.Database().ExecuteBySql(sb);
            if (rows > 0)
            {
                msg = "新增成功！";
            }
            return Json(new { msg });
        }
        public ActionResult GetUserById(string userId)
        {
            OA_PMCSCPG oa_pmc = DataFactory.Database().FindEntity<OA_PMCSCPG>(userId);
            DataTable dt = new DataTable();
            if (oa_pmc != null)
            {
                string sql = string.Format("select ControlCode from Base_User where Code='{0}'", oa_pmc.Worknumber);
                dt = DataFactory.Database().FindTableBySql(sql);
            }
            var strJson = new
            {
                controlCode = dt.Rows[0][0]
            };
            return Content(strJson.ToJson());
        }

        public ActionResult GetJtById(string machineplatform)
        {
            DataTable dt = new DataTable();
            string sql = string.Format("select DeviceNumber,WorkCenter,devicerednumber,zz,Device from [10.2.50.27].myoa.dbo.T_Me_Device where sbbh='{0}'", machineplatform);
            dt = DataFactory.Database().FindTableBySql(sql);
            var strJson = new
            {
                controlCode = dt
            };
            return Content(strJson.ToJson());
        }

        public ActionResult SetPMCSCForm(string keywords, string useyear, string isbf, JqGridParam jqgridparam)
        {
            Stopwatch watch = CommonHelper.TimerStart();
            string year = DateTime.Now.ToString("yyyy-MM-dd").ToString();
            DataTable ListData = OA_PMCSCPGbll.GetPMCData(keywords, "", "", useyear, isbf, year, "", "", ref jqgridparam);
            string strJson = OA_PMCSCPGbll.ToJson();
            strJson = strJson.Insert(1, "\"sssl\":\"" + ListData.Rows[0]["sssl"] + "\",");
            strJson = strJson.Insert(1, "\"aglls\":\"" + ListData.Rows[0]["aglls"] + "\",");
            return Content(strJson);
        }

        /// <summary>
        /// 表单赋值
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public ActionResult SetFormNew(string KeyValue)
        {
            OA_PMCSCPG entity = repositoryfactory.Repository().FindEntity(KeyValue);
            string strJson = entity.ToJson();
            Stopwatch watch = CommonHelper.TimerStart();
            DataTable ListData = OA_PMCSCPGbll.GetSetformata(KeyValue);
            strJson = strJson.Insert(1, "\"sssl\":\"" + ListData.Rows[0]["sssl"] + "\",");
            strJson = strJson.Insert(1, "\"aglls\":\"" + ListData.Rows[0]["aglls"] + "\",");
            return Content(strJson);
        }
        public ActionResult PMCTBdataNew(string dtStart)
        {
            try
            {
                string[] flList = new string[] { "CW", "SWA" };
                for (int j = 0; j < flList.Length; j++)
                {
                    //查询是否是符合条件数据
                    string sqlExist = string.Format(@"SELECT * FROM OA_ZYGL where date = '{0}' and classification='{1}'", dtStart, flList[j]);
                    DataTable ListDatast = DataFactory.Database().FindTableBySql(sqlExist);
                    decimal scxlAvg = 0;
                    decimal hglAvg = 0;
                    decimal sbsyllAvg = 0;
                    decimal wclAvg = 0;

                    StringBuilder dater = new StringBuilder();
                    //查询对应日期对应类型数据
                    string SJ = string.Format(@"SELECT * FROM OA_PMCSCPG where Datework='{0}' and producttype='{1}'", dtStart, flList[j]);
                    DataTable ListData = DataFactory.Database().FindTableBySql(SJ);

                    if (ListData != null && ListData.Rows.Count > 0)
                    {
                        decimal schs = 0;
                        int countT = 0;
                        for (int i = 0; i < ListData.Rows.Count; i++)
                        {
                            string worknumber = ListData.Rows[i]["worknumber"].ToString();
                            string ControlCode = ListData.Rows[i]["ControlCode"].ToString();
                            string hcodek = ListData.Rows[i]["hcodek"].ToString();
                            #region 获取TimeCard实际开工开始时间和结束时间

                            string StartTime = Convert.ToDateTime(dtStart).ToString("yyyy-MM-dd");
                            string EndTime = Convert.ToDateTime(dtStart).ToString("yyyy-MM-dd");

                            string sqt = string.Format(@"select Saleno as '账号',Processingnumber as '工单号',Partnumber as '零件号',producttype as '零件名',Quantitysheet as '零件数量',Workcenter as '工作中心'
 ,Machineplatform as '机台',Worknumber as '工号',Name as '姓名',ste ,ent,processingnumber  from (
 	select a.*,d.starttime as ste,d.endtime as ent,redcontrol=( select DeviceRedNumber from [10.2.50.27].MYOA.[dbo].T_Me_Device where DeviceNumber= a.ControlCode),
	(
            select count(*) from MFG_ProductInfo 
			 left join OA_PMCSCPGTo b on a.id=b.mainid
            where 1=1 and( jobNum = a.ControlCode or jobNum=( select DeviceRedNumber from [10.2.50.27].MYOA.[dbo].T_Me_Device where DeviceNumber= a.ControlCode)) and dateTime >= b.starttime
             and dateTime <=isnull(b.endtime,CONVERT(varchar(100), b.starttime, 23)+' '+ f.endtime )) as sssl,
			 (select '{0} '+Starttime from OA_ABCBaiCitime where Shift=a.Shift) as StartTimes,
			 (select '{0} '+Endtime from OA_ABCBaiCitime where Shift=a.Shift) as Endtimes,
             (
            		select count(*) from MFG_ProductInfo
						 left join OA_PMCSCPGTo b on a.id=b.mainid
						where jobNum =( select DeviceRedNumber from [10.2.50.27].MYOA.[dbo].T_Me_Device where DeviceNumber= a.ControlCode)  and dateTime >= b.starttime
             and dateTime <= isnull(b.endtime,CONVERT(varchar(100), b.starttime, 23)+' '+ f.endtime )
             ) as bhgsl,
			 (select count(*) from MFG_ProductInfo 
			 left join OA_PMCSCPGTo b on a.id=b.mainid
            where 1=1 and( jobNum = a.ControlCode or jobNum=( select DeviceRedNumber from [10.2.50.27].MYOA.[dbo].T_Me_Device where DeviceNumber= a.ControlCode)) and dateTime >= b.starttime
             and dateTime <=isnull(b.endtime,CONVERT(varchar(100), b.starttime, 23)+' '+ f.endtime )) -(
            		select count(*) from MFG_ProductInfo
						 left join OA_PMCSCPGTo b on a.id=b.mainid
						where jobNum =( select DeviceRedNumber from [10.2.50.27].MYOA.[dbo].T_Me_Device where DeviceNumber= a.ControlCode)  and dateTime >= b.starttime
             and dateTime <= isnull(b.endtime,CONVERT(varchar(100), b.starttime, 23)+' '+ f.endtime )
             ) 
            				as aglls ,
            				totalNumber = 0
                         from OA_PMCSCPG a  left join OA_ABCBaiCitime f on a.Shift = f.Shift  
						 left join OA_PMCSCPGTo d on a.id=d.mainid
            			 where 1=1 and Saleno='{1}' and Partnumber='{2}' and producttype='{3}' and Worknumber='{4}' and Processingnumber='{5}') p where ste is not null and CONVERT(varchar(100), ste, 23) = '{0}' and CONVERT(varchar(100), ent, 23)='{6}' ", StartTime, ListData.Rows[i]["saleno"], ListData.Rows[i]["partnumber"], ListData.Rows[i]["producttype"], worknumber, ListData.Rows[i]["processingnumber"], EndTime);
                            DateTime dtStartNew = new DateTime();
                            DateTime dtEnd = new DateTime();
                            DataTable dt = DataFactory.Database().FindTableBySql(sqt);
                            if (dt != null && dt.Rows.Count > 0)
                            {
                                dtStartNew = Convert.ToDateTime(dt.Rows[0]["ste"]);
                                if (dt.Rows[0]["ent"].ToString() == "0")
                                {
                                    dtEnd = DateTime.Now;
                                }
                                else
                                {
                                    dtEnd = Convert.ToDateTime(dt.Rows[0]["ent"]);
                                }
                                DataTable ListDatas = OA_PMCSCPGbll.GetMFGChartData(worknumber, dtStartNew.ToString(), dtEnd.ToString(), ControlCode, hcodek).Tables[0];

                                //获取生产总数量
                                string sqlZsl = string.Format("select count(*) from MFG_ProductInfo where workId = '{0}' and dateTime >= '{1}' and dateTime <='{2}'", ListData.Rows[i]["worknumber"], dtStart, dtEnd);
                                countT = Convert.ToInt32(DataFactory.Database().FindTableBySql(sqlZsl).Rows[0][0].ToString());

                                for (int ie = 0; ie < ListDatas.Rows.Count; ie++)
                                {
                                    schs = Convert.ToDecimal(ListDatas.Rows[ie]["hs"]) + schs;
                                }
                            }

                            StringBuilder sbe = new StringBuilder();
                            //获取节拍 Remove 2019/02/28 Kyle Sun and a.STATUS <> 'C'
                            sbe.AppendFormat(@"SELECT
                                a.WorkOrd, a.ID, a.ItemNum, a.QtyOrded, a.QtyCompleted,
                                CASE WHEN a.QtyOrded - a.QtyCompleted < 0 THEN 0 ELSE a.QtyOrded - a.QtyCompleted END AS Shortage,
                                a.RoutingCode, CONVERT(VARCHAR(100), a.WOCloseDate, 111) AS WOCloseDate, a.STATUS, b.Op, b.WorkCtr, b.Machine, b.StdMoveTime,
                                b.QtyRework, b.StdRunTime, b.StdSetupTime, b.Descr
                                FROM[10.2.50.27].QADProd.dbo.WorkOrdMaster a
                                INNER JOIN[10.2.50.27].MYOA.dbo.T_Me_ProcessingData b ON a.WorkOrd = b.gdh  AND a.WorkOrd ='{0}' AND a.ItemNum = '{1}' and b.Op = '{2}'",
                                ListData.Rows[i]["processingnumber"], ListData.Rows[i]["partnumber"], ListData.Rows[i]["processname"]);
                            DataTable dtre = DataFactory.Database().FindTableBySql(sbe.ToString());
                            decimal jp = 0;
                            if (DataHelper.IsExistRows(dtre))
                            {
                                jp = Convert.ToDecimal(dtre.Rows[0]["stdruntime"].ToString());
                            }
                            else
                            {
                                return Content(new JsonMessage { Success = true, Code = "-1", Message = "同步失败，请检查加工单号，零件号，工序是否正确" }.ToString());
                            }
                            decimal scxl = 0;
                            if (schs != 0)
                            {
                                scxl = Math.Round(jp * countT / Math.Round((schs / 3600), 2) * 100, 1);//生产效率
                            }

                            scxlAvg += scxl;
                            //合格率
                            decimal hgl = 0;
                            if (countT != 0)
                            {
                                hgl = Math.Round(((Convert.ToDecimal(countT) - Convert.ToDecimal(ListData.Rows[i]["Scrapnumber"])) / countT), 3) * 100;
                            }
                            hglAvg += hgl;
                            //完成率
                            decimal wcl = 0;
                            if (schs != 0)
                            {
                                wcl = Math.Round(Convert.ToDecimal(countT) / (schs / 3600 / jp), 3) * 100; //当班完成率
                            }
                            wclAvg += wcl;

                        }
                        scxlAvg = scxlAvg / ListData.Rows.Count;
                        hglAvg = hglAvg / ListData.Rows.Count;
                        wclAvg = wclAvg / ListData.Rows.Count;
                        //设备使用率
                        string sqe = string.Format("SELECT count(*) from (SELECT  DISTINCT  Machineplatform from OA_PMCSCPG where Datework = '{0}' and producttype = '{1}') as a", dtStart, flList[j]);
                        int countR = Convert.ToInt32(DataFactory.Database().FindTableBySql(sqe).Rows[0][0].ToString());
                        decimal sbsyl = Math.Round(Convert.ToDecimal(countR) / 10, 2) * 100;
                        sbsyllAvg += sbsyl;
                        if (ListDatast == null || ListDatast.Rows.Count == 0)//无数据，添加
                        {
                            dater.Append(string.Format(@"INSERT INTO OA_ZYGL (id,date,classification,tqrate,aqrate,tgpe,atpe,tgpcr,atpcr,tgeu,ateue) VALUES ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}')",
                                HAWebMvc.Util.GuidUtil.NewGuid36(), dtStart, flList[j], 100, hglAvg, 100, scxlAvg, 100, wclAvg, 100, sbsyllAvg));
                            int succesdate = repositoryfactory.Repository().ExecuteBySql(dater);
                        }
                        else
                        {//有数据，跟新
                            dater.Append(string.Format(@"UPDATE OA_ZYGL set  aqrate= '{2}',atpe = '{3}',atpcr = '{4}',ateue= '{5}' where date = '{0}' and classification='{1}'", dtStart, flList[j], hglAvg, scxlAvg, wclAvg, sbsyllAvg));
                            int succesdate = repositoryfactory.Repository().ExecuteBySql(dater);
                        }

                    }
                    #endregion
                }
                return Content(new JsonMessage { Success = true, Code = "1", Message = "同步成功" }.ToString());
            }
            catch (Exception)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "同步失败" }.ToString());
            }
        }


        /// <summary>
        /// 生成Excel文件并压缩下载
        /// </summary>
        /// <param name="dateWork">派工单日期</param>
        /// <returns></returns>
        public ActionResult PMCDC(string dateWork)
        {
            Dictionary<int[], string> di = new Dictionary<int[], string>();
            Dictionary<int[], string> diBar = new Dictionary<int[], string>();
            Dictionary<int[], string> de = new Dictionary<int[], string>();
            Dictionary<int[], string> deBar = new Dictionary<int[], string>();

            string[] strs = dateWork.Split(',');
            int excelCount = 0;
            Dictionary<int, Dictionary<int[], string>> diInt = new Dictionary<int, Dictionary<int[], string>>();
            Dictionary<int, Dictionary<int[], string>> diBarInt = new Dictionary<int, Dictionary<int[], string>>();
            for (int i = 0; i < strs.Length; i++)
            {
                string strss = strs[i].ToString();

                OA_PMCSCPG hr_payhd = DataFactory.Database().FindEntity<OA_PMCSCPG>(strss);
                if (i == 0 || i % 2 != 1)  //第一张表格赋值
                {
                    diBar = new Dictionary<int[], string>();
                    di = new Dictionary<int[], string>();
                    excelCount++;
                    diBar.Add(new int[] { 3, 1, 3 }, hr_payhd.Saleno + "*" + hr_payhd.Processingnumber);
                    diBar.Add(new int[] { 2, 2, 2 }, hr_payhd.Worknumber);
                    diBar.Add(new int[] { 4, 1, 3 }, hr_payhd.Partnumber + "*" + hr_payhd.producttype + "*" + hr_payhd.Quantitysheet);
                    diBar.Add(new int[] { 5, 1, 2 }, hr_payhd.Machineplatform);
                    di.Add(new int[] { 2, 0 }, hr_payhd.SzdId);
                    diBar.Add(new int[] { 13, 0, 2 }, hr_payhd.SzdId + "-" + hr_payhd.ControlCode + "-" + "Y");
                    diBar.Add(new int[] { 15, 0, 2 }, hr_payhd.SzdId + "-" + hr_payhd.ControlCode + "-" + "N");
                    di.Add(new int[] { 6, 1 }, hr_payhd.Partnumber);
                    di.Add(new int[] { 6, 3 }, hr_payhd.Processingnumber);
                    di.Add(new int[] { 7, 1 }, hr_payhd.Processname);
                    di.Add(new int[] { 7, 3 }, hr_payhd.Saleno);
                    di.Add(new int[] { 8, 1 }, hr_payhd.Name);
                    di.Add(new int[] { 8, 3 }, hr_payhd.ControlCode);
                    di.Add(new int[] { 9, 1 }, hr_payhd.Machineplatform);
                    di.Add(new int[] { 9, 3 }, hr_payhd.Devicename);
                    diBar.Add(new int[] { 10, 1, 1 }, hr_payhd.Workcenter);
                    di.Add(new int[] { 10, 3 }, hr_payhd.Quantitysheet);
                    di.Add(new int[] { 11, 1 }, hr_payhd.producttype);
                    di.Add(new int[] { 11, 3 }, hr_payhd.Classproduction);
                }

                else
                {  // 第二张表格赋值
                    diBar.Add(new int[] { 19, 1, 3 }, hr_payhd.Saleno + "*" + hr_payhd.Processingnumber);
                    diBar.Add(new int[] { 18, 2, 2 }, hr_payhd.Worknumber);
                    diBar.Add(new int[] { 20, 1, 3 }, hr_payhd.Partnumber + "*" + hr_payhd.producttype + "*" + hr_payhd.Quantitysheet);
                    diBar.Add(new int[] { 21, 1, 2 }, hr_payhd.Machineplatform);
                    di.Add(new int[] { 18, 0 }, hr_payhd.SzdId);
                    diBar.Add(new int[] { 29, 0, 2 }, hr_payhd.SzdId + "-" + hr_payhd.ControlCode + "-" + "Y");
                    diBar.Add(new int[] { 31, 0, 2 }, hr_payhd.SzdId + "-" + hr_payhd.ControlCode + "-" + "N");
                    di.Add(new int[] { 22, 1 }, hr_payhd.Partnumber);
                    di.Add(new int[] { 22, 3 }, hr_payhd.Processingnumber);
                    di.Add(new int[] { 23, 1 }, hr_payhd.Processname);
                    di.Add(new int[] { 23, 3 }, hr_payhd.Saleno);
                    di.Add(new int[] { 24, 1 }, hr_payhd.Name);
                    di.Add(new int[] { 24, 3 }, hr_payhd.ControlCode);
                    di.Add(new int[] { 25, 1 }, hr_payhd.Machineplatform);
                    di.Add(new int[] { 25, 3 }, hr_payhd.Devicename);
                    diBar.Add(new int[] { 26, 1, 1 }, hr_payhd.Workcenter);
                    di.Add(new int[] { 26, 3 }, hr_payhd.Quantitysheet);
                    di.Add(new int[] { 27, 1 }, hr_payhd.producttype);
                    di.Add(new int[] { 27, 3 }, hr_payhd.Classproduction);
                }

                if (diInt.ContainsKey(excelCount))
                {
                    diBarInt[excelCount] = diBar;
                    diInt[excelCount] = di;
                }
                else
                {
                    diBarInt.Add(excelCount, diBar);
                    diInt.Add(excelCount, di);
                }
            }
            string downFileNewPath = "";//最终下载的路径
            string name = "生产派工单" + DateTime.Now.ToString("yyyyMMddhhmmss");
            Dictionary<string, Stream> test = new Dictionary<string, Stream>();

            for (int i = 1; i <= excelCount; i++)
            {
                string fileNewPath = ""; //文件拷贝的目标路径
                FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\PMCSCPGDTemplete.xls");
                downFileNewPath = @"~\Resource\Document\hr\" + name + "-" + i + ".xls";
                fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\hr\" + name + "-" + i + ".xls";
                fi.CopyTo(fileNewPath, true);
                DeriveExcel.BarDataToExcel(fileNewPath, diBarInt[i], diInt[i], null);
                FileStream fs = new FileStream(fileNewPath, FileMode.Open);
                Stream stream = fs;
                test.Add(name + "-" + i + ".xls", stream);
            }
            return File(GZipHelper.PackageManyZip(test), "application/vnd.ms-zip", Url.Encode(name + ".zip"));//压缩文件下载 
        }



        /// <summary>
        /// 生成Excel文件并压缩下载
        /// </summary>
        /// <param name="dateWork">派工单日期</param>
        /// <returns></returns>
        public ActionResult GDPMCDC(string id)
        {
            Dictionary<string, Stream> test = new Dictionary<string, Stream>();
            string sql = string.Format(@" select * from PMC_GDHJBG where id='{0}'", id);
            DataTable Sdt = DataFactory.Database().FindTableBySql(sql);
            // FileStream fs = new FileStream(Server.MapPath(Sdt.Rows[0]["hgdexcel"].ToString().Replace("D:\\wwwroot\\WebApp\\", " ~/").Replace("\\","/")) , FileMode.Open);
            FileStream fs = new FileStream(Server.MapPath(Sdt.Rows[0]["qgdexcel"].ToString().Replace("D:\\wwwroot\\WebApp\\", "~/").Replace("\\", "/")), FileMode.Open);
            Stream stream = fs;
            test.Add("发起工单报告" + "-1.xls", stream);

            FileStream sfs = new FileStream(Server.MapPath(Sdt.Rows[0]["hgdexcel"].ToString().Replace("D:\\wwwroot\\WebApp\\", " ~/").Replace("\\", "/")), FileMode.Open);
            Stream sstream = sfs;
            test.Add("工单结束报告" + "-3.xls", sstream);

            FileStream fss = new FileStream(Server.MapPath(Sdt.Rows[0]["ddxx"].ToString().Replace("D:\\wwwroot\\WebApp\\", " ~/").Replace("\\", "/")), FileMode.Open);
            Stream streams = fss;
            test.Add("订单信息" + "-2.xls", streams);

            return File(GZipHelper.PackageManyZip(test), "application/vnd.ms-zip", Url.Encode("工单结束报告" + ".zip"));//压缩文件下载 
        }

        public ActionResult grfkxx(string useyear, string isbf, JqGridParam jqgridparam)
        {
            Stopwatch watch = CommonHelper.TimerStart();
            DataTable ListData = OA_PMCSCPGbll.GetPMCDatagrfk(useyear, isbf, ref jqgridparam);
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
        /// <summary>
        /// 提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public virtual ActionResult SubmitFormCopy(OA_PMCSCPG entity)
        {
            try
            {
                int IsOk = 0;
                string Message = "新增成功。";
                entity.Create();
                string sql = string.Format(@" select * from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where devicedesc='{0}'", entity.Devicename);
                DataTable dt = DataFactory.Database().FindTableBySql(sql);
                if (dt.Rows.Count > 0)
                {
                    entity.Machineplatform = dt.Rows[0]["sbbh"].ToString();
                }
                IsOk = repositoryfactory.Repository().Insert(entity);
                this.WriteLog(IsOk, entity, null, "", Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult BindShow()
        {
            string Ye = DateTime.Now.ToString("yyyy-MM-dd");


            string prNumMax = string.Format(@"select top(1) SzdId from OA_PMCSCPG where szdid like '%{0}%' order by szdid desc", DateTime.Now.ToString("yyMMdd"));
            DataTable dt = DataFactory.Database().FindTableBySql(prNumMax);
            string prNum = "0000000";
            if (dt != null && dt.Rows.Count > 0)
            {
                prNum = dt.Rows[0][0].ToString().Substring(0, 8);
                prNum = (Convert.ToInt32(prNum) + 1).ToString();
            }
            else
            {
                prNum = DateTime.Now.ToString("yyMMdd") + "01";
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = prNum }.ToString());

        }

        public ActionResult processingnumber(string date)
        {
            List<CostAccountDto> li = new List<CostAccountDto>();
            string sql = " select a.Processingnumber from OA_PMCSCPG a  left join[10.2.50.27].[QADProd].[dbo].WorkOrdDetail b  on a.Processingnumber=b.WorkOrd left join[10.2.50.27].[QADProd].[dbo]. WorkOrdMaster c  ON a.Partnumber= c.ItemNum WHERE b.status !='C' and  a.Datework='" + date + "' group by  Processingnumber";
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (DataHelper.IsExistRows(dt))
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    CostAccountDto dto = new CostAccountDto();
                    dto.Code = dt.Rows[i]["Processingnumber"].ToString();
                    dto.FullName = dt.Rows[i]["Processingnumber"].ToString();
                    li.Add(dto);
                }
            }
            return Content(li.ToJson());
        }
        #region 生产计划
        public ActionResult Code_Form()
        {
            return View();
        }
        public ActionResult PCBind(string KeyValue)
        {
            string sql = string.Format(@"   
	select a.*,redcontrol=( select DeviceRedNumber from [10.2.50.27].MYOA.[dbo].T_Me_Device where DeviceNumber= a.ControlCode),
( select case when staff=1 and environment =1 and safety=1 and equipment=1 then '1' else '0' end as ld from PMC_ProductionGreenLight 
									 where salesord=a.Saleno and  itemnum=a.Partnumber
			) as pc,
(
            select count(*) from MFG_ProductInfo 
            where jobNum = a.ControlCode and dateTime >= a.Datework + ' ' + b.Starttime
             and dateTime <= a.Datework + ' ' + b.EndTime) as sssl,
			 (select '2019-11-18 '+Starttime from OA_ABCBaiCitime where Shift=a.Shift) as StartTimes,
			 (select '2019-11-18 '+Endtime from OA_ABCBaiCitime where Shift=a.Shift) as Endtimes,
             (
            		select count(*) from MFG_ProductInfo	where jobNum =( select DeviceRedNumber from [10.2.50.27].MYOA.[dbo].T_Me_Device where DeviceNumber= a.ControlCode)  and dateTime >= a.Datework + ' ' + b.Starttime
             and dateTime <= a.Datework + ' ' + b.EndTime
             ) as bhgsl,
                            (select count(*) from MFG_ProductInfo where jobNum = a.ControlCode  
            				and dateTime >= a.Datework + ' ' + b.Starttime and dateTime <= a.Datework + ' ' + b.EndTime)-Scrapnumber 
            				as aglls ,
            				totalNumber = 0
                         from OA_PMCSCPG a  left join OA_ABCBaiCitime b on a.Shift = b.Shift  
            			 where 1=1     and a.id = '{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {
                string sqls = string.Format(@"	 SELECT 
                a.WorkOrd,a.ID,a.ItemNum,a.QtyOrded,a.QtyCompleted,a.SalesJob,
                CASE WHEN a.QtyOrded-a.QtyCompleted<0 THEN 0 ELSE a.QtyOrded-a.QtyCompleted END AS Shortage,
                a.RoutingCode,CONVERT(VARCHAR(100),a.WOCloseDate,111) AS WOCloseDate,a.STATUS,b.Op,b.WorkCtr,b.Machine,b.StdMoveTime,
                b.QtyRework,b.StdRunTime,b.StdSetupTime,b.Descr
                FROM [10.2.50.27].QADProd.dbo.WorkOrdMaster a 
                INNER JOIN [10.2.50.27].MYOA.dbo.T_Me_ProcessingData b ON a.WorkOrd=b.gdh and a.STATUS <>'C' and a.WorkOrd = '{0}'", dt.Rows[0]["Processingnumber"].ToString());
                DataTable dtt = DataFactory.Database().FindTableBySql(sqls);
                if (dtt.Rows.Count > 0)
                {
                    for (int i = 0; i < dtt.Rows.Count; i++)
                    {
                        string sqss = string.Format(@" insert  into  Base_SCJGD values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}')", Guid.NewGuid().ToString(),
                          dt.Rows[0]["id"].ToString(),
                          dt.Rows[0]["Saleno"].ToString(),
                          dt.Rows[0]["Partnumber"].ToString(),
                          dt.Rows[0]["quantitysheet"].ToString(),
                          dt.Rows[0]["pc"].ToString(),
                          dt.Rows[0]["processingnumber"].ToString(),
                          dtt.Rows[i]["Descr"].ToString(), dtt.Rows[i]["op"].ToString(),
                           dt.Rows[0]["devicename"].ToString(),
                           dt.Rows[0]["Quantitysheet"].ToString(), "", "", "", "", "", dt.Rows[0]["Classproduction"].ToString(), "", ""
                          );
                        DataFactory.Database().FindTableBySql(sqss);
                    }
                }
            }
            return Content(new JsonMessage { Success = false, Code = "1", Message = "同步成功" }.ToString());
        }
        public ActionResult S_Index()
        {
            return View();
        }
        /// <summary>
        /// 返回关键节点进度列表JSON。 按模板个数划分表格
        /// </summary>
        /// <returns></returns>

        public ActionResult S_From()
        {
            return View();
        }
        public ActionResult SubmitFormSCJH(Base_SCJGD entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Base_SCJGD Oldentity = DataFactory.Database().FindEntity<Base_SCJGD>(KeyValue);//获取没更新之前实体对象
                    entity.id = KeyValue;
                    IsOk = DataFactory.Database().Update<Base_SCJGD>(entity);
                    //更新所有时间
                    string sqls = string.Format(@" update Base_SCJGD set S_JHSCRQ='{0}' where S_CPJM='{1}' and S_JGD='{2}'", entity.S_JHSCRQ, entity.S_CPJM, entity.S_JGD);
                    DataFactory.Database().FindTableBySql(sqls);
                    //Code表
                    Base_SCJGDTo Oldentityto = DataFactory.Database().FindEntity<Base_SCJGDTo>(KeyValue);//获取没更新之前实体对象
                    if (Oldentityto.id != "" && Oldentityto.id != null)
                    {
                    }
                    else
                    {
                        Oldentityto.id = entity.id;
                        Oldentityto.S_SO = entity.S_SO;
                        Oldentityto.S_CPJM = entity.S_CPJM;
                        Oldentityto.S_JHSL = entity.S_JHSL;
                        Oldentityto.S_LD = entity.S_LD;
                        Oldentityto.S_JGD = entity.S_JGD;
                        Oldentityto.S_GXMS = entity.S_GXMS;
                        Oldentityto.S_GX = entity.S_GX;
                        Oldentityto.S_SB = entity.S_SB;
                        Oldentityto.S_JISL = entity.S_JISL;
                        Oldentityto.S_YWCSL = entity.S_YWCSL;
                        Oldentityto.S_SYJGSL = entity.S_SYJGSL;
                        Oldentityto.S_JHSCRQ = entity.S_JHSCRQ;
                        Oldentityto.S_MRPCL = entity.S_MRPCL;
                        Oldentityto.S_MRBC = entity.S_MRBC;
                        Oldentityto.S_JT = entity.S_JT;
                        Oldentityto.S_StateTime = entity.S_StateTime;
                        Oldentityto.S_SSSL = entity.S_SSSL;
                        IsOk = DataFactory.Database().Insert<Base_SCJGDTo>(Oldentityto);
                    }
                    if (entity.S_dscz == 0)
                    {
                        SuUpdateTo(entity.id, entity.S_JHSCRQ);
                    }

                }
                else
                {
                    string sqls = string.Format(@"	 SELECT 
                a.WorkOrd,a.ID,a.ItemNum,a.QtyOrded,a.QtyCompleted,a.SalesJob,
                CASE WHEN a.QtyOrded-a.QtyCompleted<0 THEN 0 ELSE a.QtyOrded-a.QtyCompleted END AS Shortage,
                a.RoutingCode,CONVERT(VARCHAR(100),a.WOCloseDate,111) AS WOCloseDate,a.STATUS,b.MeNum Op,b.MeNumDesc Descr
                FROM [10.2.50.27].QADProd.dbo.WorkOrdMaster a 
                INNER JOIN [10.2.50.27].MYOA.dbo.T_Me_ProcessingData b ON a.WorkOrd=b.gdh and a.STATUS <>'C' and a.WorkOrd = '{0}'", entity.S_JGD);

                    DataTable dtt = DataFactory.Database().FindTableBySql(sqls);
                    if (dtt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dtt.Rows.Count; i++)
                        {
                            entity.Create();
                            entity.id = Guid.NewGuid().ToString();
                            entity.S_GX = Convert.ToInt32(dtt.Rows[i]["op"].ToString());
                            entity.S_GXMS = dtt.Rows[i]["Descr"].ToString();
                            IsOk = DataFactory.Database().Insert<Base_SCJGD>(entity);
                            SuUpdateTo(entity.id, entity.S_JHSCRQ);
                        }
                    }

                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult TOSubmitFormSCJH(Base_SCJGD entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Base_SCJGD Oldentity = DataFactory.Database().FindEntity<Base_SCJGD>(KeyValue);//获取没更新之前实体对象
                    entity.id = KeyValue;
                    IsOk = DataFactory.Database().Update<Base_SCJGD>(entity);
                    //Code表
                    Base_SCJGDTo Oldentityto = DataFactory.Database().FindEntity<Base_SCJGDTo>(KeyValue);//获取没更新之前实体对象
                    if (Oldentityto.id != "" && Oldentityto.id != null)
                    {
                    }
                    else
                    {
                        Oldentityto.id = entity.id;
                        Oldentityto.S_SO = entity.S_SO;
                        Oldentityto.S_CPJM = entity.S_CPJM;
                        Oldentityto.S_JHSL = entity.S_JHSL;
                        Oldentityto.S_LD = entity.S_LD;
                        Oldentityto.S_JGD = entity.S_JGD;
                        Oldentityto.S_GXMS = entity.S_GXMS;
                        Oldentityto.S_GX = entity.S_GX;
                        Oldentityto.S_SB = entity.S_SB;
                        Oldentityto.S_JISL = entity.S_JISL;
                        Oldentityto.S_YWCSL = entity.S_YWCSL;
                        Oldentityto.S_SYJGSL = entity.S_SYJGSL;
                        Oldentityto.S_JHSCRQ = entity.S_JHSCRQ;
                        Oldentityto.S_MRPCL = entity.S_MRPCL;
                        Oldentityto.S_MRBC = entity.S_MRBC;
                        Oldentityto.S_JT = entity.S_JT;
                        Oldentityto.S_StateTime = entity.S_StateTime;
                        Oldentityto.S_SSSL = entity.S_SSSL;
                        IsOk = DataFactory.Database().Insert<Base_SCJGDTo>(Oldentityto);
                    }
                    if (entity.S_dscz == 0)
                    {
                        SuUpdateTo(entity.id, entity.S_JHSCRQ);
                    }

                }
                else
                {
                    List<string> list = new List<string>();
                    list.Add("5");
                    list.Add("10");
                    list.Add("20");
                    list.Add("30");
                    list.Add("40");
                    for (int i = 0; i < list.Count; i++)
                    {
                        entity.Create();
                        entity.id = Guid.NewGuid().ToString();
                        entity.S_GX = Convert.ToInt32(list[i]);
                        entity.S_LD = "R";
                        IsOk = DataFactory.Database().Insert<Base_SCJGD>(entity);
                    }




                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult SubmitFormSCJHCode(Base_SCJGD entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = "复制成功！";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Base_SCJGD Oldentity = DataFactory.Database().FindEntity<Base_SCJGD>(KeyValue);//获取没更新之前实体对象
                    entity.id = Guid.NewGuid().ToString();
                    IsOk = DataFactory.Database().Insert<Base_SCJGD>(entity);
                    //  SuUpdateTo(entity.id, entity.S_JHSCRQ);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult ADDSubmitForm(Base_HSXTOP035To entity, string 产品型号, string 工单号)
        {
            entity.id = Guid.NewGuid().ToString();
            entity.addtime = DateTime.Now.ToString();
            DataFactory.Database().Insert<Base_HSXTOP035To>(entity);
            return Content(new JsonMessage { Success = true, Code = "1", Message = "保存成功!" }.ToString());
        }
        public ActionResult ADDSubmitFormTo(Base_HSXTOP035 entity, string 产品型号, string 工单号)
        {
            try
            {
                entity.hzgs = entity.hz;
                int nhs = Convert.ToInt32(entity.hz);
            }
            catch (Exception)
            {
                return Content(new JsonMessage { Success = true, Code = "-1", Message = "保存失败! 请输入数值！" }.ToString());
            }
            // string sql = string.Format(@" select * from Base_HSXTOP035 where lph='{0}'",entity.lph);
            //DataTable dt= DataFactory.Database().FindTableBySql(sql);


            // if (dt.Rows.Count>0)
            // {
            //     return Content(new JsonMessage { Success = true, Code = "-1", Message = "保存失败! 该料盘号已存在" }.ToString());
            // }
            string tsql = string.Format(@" select * from PMC_WIP进出登记记录 where 生产计划ID=(select 生产计划ID from PMC_WIP生产计划  where 1=1  and (  是否关闭='否' or 是否关闭 is null  ) and 工序='30' and 产品型号='{0}' and 工单号='{1}')
        and 料盘号='{2}' and 登记类型='入'", entity.jm, entity.jgd, entity.lph);
            DataTable sdt = DataFactory.Database().FindTableBySql(tsql);
            if (sdt.Rows.Count > 0)
            {
                return Content(new JsonMessage { Success = true, Code = "-1", Message = "保存失败! 料盘号不存在" }.ToString());
            }
            else
            {
                for (int i = 0; i < Convert.ToInt32(sdt.Rows[0]["进出数量"]); i++)
                {
                    entity.id = Guid.NewGuid().ToString();
                    string glg = string.Format(@"select * from Base_HSXTOP035 where jm='{0}'  AND  jgd='{1}' AND qz='{2}' order by  hz desc", entity.jm, entity.jgd, entity.qz);
                    DataTable ssd = DataFactory.Database().FindTableBySql(glg);
                    string hzgss = "";

                    if (ssd.Rows.Count > 0)
                    {
                        hzgss = ssd.Rows[0]["hzgs"].ToString();
                        if (hzgss != "")
                        {
                            if (entity.hz.Length != ssd.Rows[0]["hzgs"].ToString().Length)
                            {
                                return Content(new JsonMessage { Success = true, Code = "-1", Message = "保存失败! 后缀格式不不相同" }.ToString());
                            }
                        }

                        ///kkk是指后缀
                        int kkk = Convert.ToInt32(entity.hz);
                        int length = entity.hz.ToString().Length;
                        int num = Convert.ToInt32(ssd.Rows[0]["hz"]);
                        int nums = Convert.ToInt32(ssd.Rows[0]["hz"]) + 1;


                        if (entity.hz.Length == nums.ToString().Length)
                        {
                            entity.xuha = entity.qz + nums;
                            entity.hz = nums.ToString();
                        }
                        else
                        {
                            int lengt = entity.hz.Length - nums.ToString().Length;
                            if (lengt == 1)
                            {
                                entity.xuha = entity.qz + "0" + nums;
                                entity.hz = "0" + nums;
                            }
                            if (lengt == 2)
                            {
                                entity.xuha = entity.qz + "00" + nums;
                                entity.hz = "00" + nums;
                            }
                            if (lengt == 3)
                            {
                                entity.xuha = entity.qz + "000" + nums;
                                entity.hz = "000" + nums;
                            }
                            if (lengt == 4)
                            {
                                entity.xuha = entity.qz + "0000" + nums;
                                entity.hz = "0000" + nums;
                            }
                            if (lengt == 5)
                            {
                                entity.xuha = entity.qz + "00000" + nums;
                                entity.hz = "00000" + nums;
                            }
                            if (lengt == 6)
                            {
                                entity.xuha = entity.qz + "000000" + nums;
                                entity.hz = "000000" + nums;
                            }
                            if (lengt == 7)
                            {
                                entity.xuha = entity.qz + "0000000" + nums;
                                entity.hz = "0000000" + nums;
                            }
                            if (lengt == 8)
                            {
                                entity.xuha = entity.qz + "00000000" + nums;
                                entity.hz = "00000000" + nums;
                            }
                        }

                    }
                    else
                    {
                        entity.xuha = entity.qz + entity.hz;
                    }
                    entity.addtime = DateTime.Now.ToString();
                    DataFactory.Database().Insert<Base_HSXTOP035>(entity);
                }

            }

            return Content(new JsonMessage { Success = true, Code = "1", Message = "保存成功!" }.ToString());
        }

        public ActionResult SetFormSCJH(string KeyValue)
        {
            Base_SCJGD entity = DataFactory.Database().FindEntity<Base_SCJGD>(KeyValue);
            return Content(entity.ToJson());
        }
        //public ActionResult DeleteSCJH(string KeyValue, string ParentId, string DeleteMark)
        //{

        //    try
        //    {
        //        string[] array = KeyValue.Split(',');
        //        string sql = string.Format(@"delete from Base_SCJGD where id='{0}'", KeyValue);
        //        DataFactory.Database().FindTableBySql(sql);
        //        string ssql = string.Format(@"delete from Base_SCJGDTo where id='{0}'", KeyValue);
        //        DataFactory.Database().FindTableBySql(ssql);

        //        return Content(new JsonMessage { Success = true, Code = "1", Message = "删除成功！" }.ToString());
        //    }
        //    catch (Exception ex)
        //    {
        //        return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
        //    }
        //}

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <param name="ParentId">判断是否有子节点</param>
        /// <returns></returns>
        [HttpPost]
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult DeleteSCJH(string KeyValue, string ParentId, string DeleteMark)
        {
            string[] array = KeyValue.Split(',');
            try
            {
                var Message = "删除失败。";
                int IsOk = 0;
                if (!string.IsNullOrEmpty(ParentId))
                {
                    if (DataFactory.Database().FindCount<Base_SCJGDTo>("mianid", KeyValue) > 0)
                    {
                        throw new Exception("当前所选有子节点数据，不能删除。");
                    }
                }
                //直接删除
                if (string.IsNullOrEmpty(DeleteMark))
                {
                    IsOk = DataFactory.Database().Delete<Base_SCJGD>(array);
                    if (IsOk > 0)
                    {
                        Message = "删除成功。";
                    }
                }
                else //物理删除
                {
                    string KeyField = DatabaseCommon.GetKeyField<Base_SCJGD>().ToString();
                    Base_SCJGD entity = new Base_SCJGD();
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
                WriteLog(IsOk, array, Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                WriteLog(-1, array, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }


        public ActionResult BiShow(string KeyValue)
        {
            string msg = "";
            string sql = string.Format(@"select *  from Base_MRPCL where X_id='{0}' order by ltrim(X_RQ) ", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (i == 0)
                    {
                        msg = dt.Rows[i]["X_RQ"].ToString();
                    }
                    else
                    {
                        msg += "," + dt.Rows[i]["X_RQ"].ToString();
                    }
                }
            }
            return Content(new JsonMessage { Success = false, Code = "1", Message = msg }.ToString());
        }



        public ActionResult BiShowDS(string KeyValue)
        {
            string msg = "";
            string sql = string.Format(@"select *  from Base_SCJGD where id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {
                msg = dt.Rows[0]["S_dscz"].ToString();
            }
            return Content(new JsonMessage { Success = false, Code = "1", Message = msg }.ToString());
        }
        public ActionResult BiShowTo(string KeyValue)
        {
            string sql = string.Format(@"select *  from Base_MRPCL where X_id='{0}'and X_RQ>=CONVERT(varchar(10),GETDATE()-1,120) order by ltrim(X_RQ) ", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {
                return Content(dt.ToJson());
            }
            return Content("暂无数据！");
        }

        public ActionResult S_Detail()
        {
            return View();
        }
        //日期页面
        public ActionResult S_SCJH()
        {
            return View();
        }
        /// <summary>
        /// 操作是否自动更新
        /// </summary>
        /// <returns></returns>
        public ActionResult S_ZDGX()
        {
            return View();
        }
        //更改计划数量页面
        public ActionResult S_SCJHTo()
        {
            return View();
        }
        //计划数量更改
        public ActionResult JSuUpdateTo(string KeyValue, string time, string pcl, string Statepcl)
        {
            time = Convert.ToDateTime(time).ToString("yyyy-MM-dd");
            string sql = string.Format("delete from Base_MRPCL where X_id='{0}' and X_PCL='{1}' and X_RQ like'%{2}%'", KeyValue, pcl, time);
            DataFactory.Database().FindTableBySql(sql);
            string sqls = string.Format("insert into Base_MRPCL  values('{0}','{1}','','{2}','{3}')", Guid.NewGuid().ToString(), KeyValue, Statepcl, time);
            DataFactory.Database().FindTableBySql(sqls);
            return Content(new JsonMessage { Success = true, Code = "1", Message = "保存成功！" }.ToString());

        }
        //定时操作
        public ActionResult AdminStart(string KeyValue, string ds)
        {
            string sql = string.Format(@" update Base_SCJGD set S_dscz ='{1}' where id='{0}'", KeyValue, ds);
            DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Success = true, Code = "1", Message = "保存成功！" }.ToString());
        }


        /// <summary>
        /// 手动计划日期排产
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public ActionResult SuUpdate(string KeyValue, string time)
        {
            string sqlt = string.Format(@"select * from Base_SCJGD where id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sqlt);
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["S_MRBC"].ToString() != "" && dt.Rows[0]["S_MRBC"].ToString() != null)
                {

                    //每日班次
                    int S_MRBC = Convert.ToInt32(dt.Rows[0]["S_MRBC"]);
                    //每日班排产量
                    int S_MRPCL = Convert.ToInt32(dt.Rows[0]["S_MRPCL"]);
                    int zhs = Convert.ToInt32(S_MRPCL * S_MRBC);
                    //剩余加工数量
                    int S_SYJGSL = 0;
                    try
                    {
                        S_SYJGSL = Convert.ToInt32(dt.Rows[0]["S_SYJGSL"]);
                    }
                    catch (Exception)
                    {
                        return Content(new JsonMessage { Success = true, Code = "-1", Message = "剩余加工数量不能为空！" }.ToString());
                    }

                    //每日排产乘班次

                    int avg = 0;
                    int min = 0;
                    string sql = "";
                    string sqlTo = "";
                    string[] chs = time.Split(',');
                    string sqls = string.Format(@"delete from Base_MRPCL where X_id='{0}'", KeyValue);
                    DataFactory.Database().FindTableBySql(sqls);
                    string sqlsTo = string.Format(@"select * from Base_MRPCLTo where X_id='{0}'", KeyValue);
                    DataTable std = DataFactory.Database().FindTableBySql(sqlsTo);
                    int sk = 0;
                    if (S_SYJGSL < S_MRPCL)
                    {
                        for (int i = 0; i < chs.Length; i++)
                        {
                            sql = string.Format(@"insert into Base_MRPCL values('{0}','{1}','{2}','{3}','{4}')", Guid.NewGuid().ToString(), KeyValue, "", S_SYJGSL, chs[i]);
                            DataFactory.Database().FindTableBySql(sql);
                            if (std.Rows.Count == 0)
                            {
                                sqlTo = string.Format(@"insert into Base_MRPCLTo values('{0}','{1}','{2}','{3}','{4}')", Guid.NewGuid().ToString(), KeyValue, "", S_SYJGSL, chs[i]);
                                DataFactory.Database().FindTableBySql(sqlTo);
                            }

                        }
                        return Content(new JsonMessage { Success = true, Code = "1", Message = "保存成功！" }.ToString());
                    }
                    for (int i = 0; i < chs.Length; i++)
                    {
                        avg += zhs;
                        if (avg < S_SYJGSL)
                        {

                            sql = string.Format(@"insert into Base_MRPCL values('{0}','{1}','{2}','{3}','{4}')", Guid.NewGuid().ToString(), KeyValue, "", zhs, chs[i]);
                            if (std.Rows.Count == 0)
                            {
                                sqlTo = string.Format(@"insert into Base_MRPCLTo values('{0}','{1}','{2}','{3}','{4}')", Guid.NewGuid().ToString(), KeyValue, "", zhs, chs[i]);
                            }
                        }
                        else
                        {
                            if (sk == 0)
                            {
                                avg = avg - zhs;
                                min = S_SYJGSL - avg;
                                sql = string.Format(@"insert into Base_MRPCL values('{0}','{1}','{2}','{3}','{4}')", Guid.NewGuid().ToString(), KeyValue, "", min, chs[i]);
                                if (std.Rows.Count == 0)
                                {
                                    sqlTo = string.Format(@"insert into Base_MRPCLTo values('{0}','{1}','{2}','{3}','{4}')", Guid.NewGuid().ToString(), KeyValue, "", min, chs[i]);
                                }
                                sk++;
                            }
                            else
                            {
                                return Content(new JsonMessage { Success = true, Code = "-1", Message = "保存失败！,天数大于每日排产" }.ToString());
                            }

                        }

                        DataFactory.Database().FindTableBySql(sql);
                    }

                    return Content(new JsonMessage { Success = true, Code = "1", Message = "保存成功！" }.ToString());
                }
                else
                {
                    return Content(new JsonMessage { Success = true, Code = "-1", Message = "班次不能为空,请输入！" }.ToString());
                }
            }

            return Content(new JsonMessage { Success = true, Code = "-1", Message = "操作失败！" }.ToString());
        }
        /// <summary>
        /// 自动计划日期排产
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public ActionResult SuUpdateTo(string KeyValue, string time)
        {
            string sqlt = string.Format(@"select * from Base_SCJGD where id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sqlt);
            if (dt.Rows.Count > 0)
            {

                if (dt.Rows[0]["S_MRBC"].ToString() != "" && dt.Rows[0]["S_MRBC"].ToString() != null)
                {
                    ////人员效率
                    //double S_RYXL = 0;
                    //if (dt.Rows[0]["S_RYXL"].ToString().Replace("%", "") == "100")
                    //{
                    //    S_RYXL = 1;
                    //}
                    //else
                    //{
                    //    S_RYXL = Convert.ToDouble("0." + dt.Rows[0]["S_RYXL"].ToString().Replace("%", ""));
                    //}

                    ////机器使用率
                    //double S_JQSYL = 0;
                    //if (dt.Rows[0]["S_JQSYL"].ToString().Replace("%", "") == "100")
                    //{
                    //    S_JQSYL = 1;
                    //}
                    //else
                    //{
                    //    S_JQSYL = Convert.ToDouble("0." + dt.Rows[0]["S_JQSYL"].ToString().Replace("%", ""));
                    //}
                    //每日班次
                    int S_MRBC = Convert.ToInt32(dt.Rows[0]["S_MRBC"]);
                    //每日班排产量
                    int S_MRPCL = Convert.ToInt32(dt.Rows[0]["S_MRPCL"]);
                    int zhs = Convert.ToInt32(S_MRPCL * S_MRBC);
                    //剩余加工数量
                    int S_SYJGSL = 0;
                    try
                    {
                        S_SYJGSL = Convert.ToInt32(dt.Rows[0]["S_SYJGSL"]);
                    }
                    catch (Exception)
                    {
                        return Content(new JsonMessage { Success = true, Code = "-1", Message = "剩余加工数量不能为空！" }.ToString());
                    }

                    //每日排产乘班次
                    string sqls = string.Format(@"delete from Base_MRPCL where X_id='{0}'", KeyValue);
                    DataFactory.Database().FindTableBySql(sqls);
                    string sqlsTo = string.Format(@"select * from Base_MRPCLTo where X_id='{0}'", KeyValue);
                    DataTable std = DataFactory.Database().FindTableBySql(sqlsTo);
                    int avg = 0;
                    int min = 0;
                    string sql = "";
                    string sqlto = "";
                    int count = S_SYJGSL % zhs == 0 ? S_SYJGSL / zhs : S_SYJGSL / zhs + 1;
                    string[] chs = time.Split(',');
                    if (S_SYJGSL <= S_MRPCL)
                    {
                        if (time == "&nbsp;")
                        {
                            time = null;

                        }
                        if (DateTimeHelper.GetDayOfWeekCnStr(Convert.ToDateTime(time)) == "星期六")
                        {
                            time = Convert.ToDateTime(time).AddDays(2).ToString("yyyy-MM-dd");
                        }
                        if (DateTimeHelper.GetDayOfWeekCnStr(Convert.ToDateTime(time)) == "星期日")
                        {
                            time = Convert.ToDateTime(time).AddDays(1).ToString("yyyy-MM-dd");
                        }
                        sql = string.Format(@"insert into Base_MRPCL values('{0}','{1}','{2}','{3}','{4}')", Guid.NewGuid().ToString(), KeyValue, "", S_SYJGSL, time);
                        DataFactory.Database().FindTableBySql(sql);
                        if (std.Rows.Count == 0)
                        {
                            sqlto = string.Format(@"insert into Base_MRPCLTo values('{0}','{1}','{2}','{3}','{4}')", Guid.NewGuid().ToString(), KeyValue, "", S_SYJGSL, time);
                            DataFactory.Database().FindTableBySql(sqlto);
                        }


                        return Content(new JsonMessage { Success = true, Code = "1", Message = "保存成功！" }.ToString());
                    }
                    for (int i = 0; i < count; i++)
                    {
                        avg += zhs;
                        if (i > 0)
                        {
                            time = Convert.ToDateTime(time).AddDays(1).ToString("yyyy-MM-dd");
                        }
                        if (DateTimeHelper.GetDayOfWeekCnStr(Convert.ToDateTime(time)) == "星期六")
                        {
                            time = Convert.ToDateTime(time).AddDays(2).ToString("yyyy-MM-dd");
                        }
                        if (DateTimeHelper.GetDayOfWeekCnStr(Convert.ToDateTime(time)) == "星期日")
                        {
                            time = Convert.ToDateTime(time).AddDays(1).ToString("yyyy-MM-dd");
                        }

                        if (avg < S_SYJGSL)
                        {
                            sql = string.Format(@"insert into Base_MRPCL values('{0}','{1}','{2}','{3}','{4}')", Guid.NewGuid().ToString(), KeyValue, "", zhs, time);
                            if (std.Rows.Count == 0)
                            {
                                sqlto = string.Format(@"insert into Base_MRPCLTo values('{0}','{1}','{2}','{3}','{4}')", Guid.NewGuid().ToString(), KeyValue, "", zhs, time);
                            }
                        }
                        else
                        {
                            avg = avg - zhs;
                            min = S_SYJGSL - avg;
                            sql = string.Format(@"insert into Base_MRPCL values('{0}','{1}','{2}','{3}','{4}')", Guid.NewGuid().ToString(), KeyValue, "", min, time);
                            if (std.Rows.Count == 0)
                            {
                                sqlto = string.Format(@"insert into Base_MRPCLTo values('{0}','{1}','{2}','{3}','{4}')", Guid.NewGuid().ToString(), KeyValue, "", min, time);
                                DataFactory.Database().FindTableBySql(sqlto);
                            }
                        }

                        DataFactory.Database().FindTableBySql(sql);
                    }

                    return Content(new JsonMessage { Success = true, Code = "1", Message = "保存成功！" }.ToString());
                }
                else
                {
                    return Content(new JsonMessage { Success = true, Code = "-1", Message = "班次不能为空,请输入！" }.ToString());
                }
            }

            return Content(new JsonMessage { Success = true, Code = "-1", Message = "操作失败！" }.ToString());
        }
        #endregion


        #region 测试专用

        /// <summary>
        /// 返回关键节点列。 按模板个数划分表格
        /// </summary>
        /// <returns></returns>
        public ActionResult GetGridColModelTo(string saleOrd)
        {
            IList<object> colModel = new List<object>();
            colModel.Add(new { label = "id", name = "id", index = "id", width = 0, align = "center", sortable = false, hidden = true, frozen = true });
            colModel.Add(new { label = "SO", name = "s_so", index = "s_so", width = 120, align = "center", sortable = false, frozen = true });
            colModel.Add(new { label = "P/C", name = "s_cpjm", index = "s_cpjm", width = 180, align = "center", sortable = false, frozen = true });
            colModel.Add(new { label = "交货数量", name = "s_jhsl", index = "s_jhsl", width = 50, align = "center", sortable = false, frozen = true });
            colModel.Add(new { label = "绿灯", name = "s_ld", index = "s_ld", width = 50, align = "center", sortable = false, frozen = true });
            colModel.Add(new { label = "加工单", name = "s_jgd", index = "s_jgd", width = 90, align = "center", sortable = false, frozen = true });
            colModel.Add(new { label = "工序描述", name = "s_gxms", index = "s_gxms", width = 100, align = "center", hidden = true, sortable = false, frozen = true });
            colModel.Add(new { label = "工序", name = "s_gx", index = "s_gx", width = 80, align = "center", sortable = false, frozen = true });
            colModel.Add(new { label = "设备", name = "s_sb", index = "s_sb", width = 100, align = "center", sortable = false, frozen = true });
            colModel.Add(new { label = "计划量", name = "s_jisl", index = "s_jisl", width = 80, align = "center", sortable = false, frozen = true });
            //colModel.Add(new { label = "实时量", name = "s_sssl", index = "s_sssl", width = 50, align = "center", sortable = false, frozen = true });
            colModel.Add(new { label = "已完成", name = "s_ywcsl", index = "s_ywcsl", width = 80, align = "center", sortable = false, frozen = true });
            colModel.Add(new { label = "待完成", name = "coun", index = "coun", width = 80, align = "center", sortable = false, frozen = true });
            colModel.Add(new { label = "待安排", name = "counto", index = "counto", width = 80, align = "center", sortable = false, frozen = true });
            colModel.Add(new { label = "自动更新", name = "ds", index = "ds", width = 120, align = "center", sortable = false, frozen = true });
            colModel.Add(new { label = "计划日期", name = "s_jhscrq", index = "s_jhscrq", width = 150, align = "center", sortable = false, frozen = true });
            colModel.Add(new { label = "班产", name = "s_mrpcl", index = "s_mrpcl", width = 60, align = "center", sortable = false, frozen = true });
            colModel.Add(new { label = "几班？", name = "s_mrbc", index = "s_mrbc", width = 60, align = "center", sortable = false, frozen = true });
            colModel.Add(new { label = "机台", name = "s_jt", index = "s_jt", width = 50, align = "center", sortable = false, frozen = true, hidden = true });
            #region MyRegion
            try
            {
                //获取每月天数生成动态列
                for (int i = 0; i < 15; i++)
                {
                    string times = DateTime.Now.AddDays(i - 1).ToString("MM-dd");
                    string timess = DateTime.Now.AddDays(i - 1).ToString("MMdd");
                    //colModel.Add(new { label = times.ToString(), name = times.ToString(), index = times.ToString(), width = 50, align = "center", sortable = false });
                    colModel.Add(new
                    {
                        label = times.ToString(),
                        name = i.ToString(),
                        index = i.ToString(),
                        width = 60,
                        align = "center",
                        sortable = false,
                        formatter = "fontFormatter"
                    });
                }


                var JsonData = new
                {
                    colModel = colModel
                };
                return Content(JsonData.ToJson());

            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
            #endregion
        }

        public ActionResult S_FromXN()
        {
            return View();
        }

        /// <summary>
        /// 返回关键节点进度列表JSON。 按模板个数划分表格
        /// </summary>
        /// <returns></returns>
        public ActionResult GridPageListJsonNew(string saleOrd, string so, string wo, string pc)
        {

            IDatabase database = DataFactory.Database();
            dynamic jsonObject = new JObject();
            jsonObject.rows = new JArray() as dynamic;
            dynamic row = new JObject();
            DataFactory.Database().ExecuteBySql(new StringBuilder("UPDATE Base_MRPCL SET X_RQ=REPLACE(X_RQ,' ','')   delete from Base_MRPCL where X_RQ =''"));
            try
            {
                #region MyRegion
                string sal = "";
                if (saleOrd != "" && saleOrd != null)
                {
                    sal += " and S_SB like '%" + saleOrd + "%' ";
                }
                if (so != "" && so != null)
                {
                    sal += " and S_SO='" + so + "' ";
                }
                if (wo != "" && wo != null)
                {
                    sal += " and S_JGD='" + wo + "' ";
                }
                if (pc != "" && pc != null)
                {
                    sal += " and S_CPJM='" + pc + "' ";
                }
                string pxa = "";
                if (sal == "")
                {
                    pxa = " and S_SO not like '%99%'";
                }
                StringBuilder strSql = new StringBuilder();
                #endregion
                //查询主数据
                strSql.AppendFormat(@"  select top 100  *,isnull(csoun,0) coun,case when  isnull((REPLACE(s_jisl,'&nbsp;','0')-csoun)-REPLACE(S_YWCSL,'&nbsp;','0'),0)<0 then 0 else isnull((REPLACE(s_jisl,'&nbsp;','0')-csoun)-REPLACE(S_YWCSL,'&nbsp;','0'),0) end  counto from (
 select *,(select sum( convert(int,X_PCL))  from Base_MRPCL where X_id=a.id and CONVERT(datetime,X_RQ)>= CONVERT(varchar(10),GETDATE(),120)) csoun,case when S_dscz=0 then '是' else  '否' end ds from Base_SCJGD a where 1=1 {0} {1}  and S_JGD not in(	 select gdh from Base_HSXTGDB where FINState='1')) t
     order by S_SO desc ,S_GX asc ", sal, pxa);
                DataTable dt = database.FindTableBySql(strSql.ToString());
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        row = new JObject();
                        row.Add("id", dt.Rows[i]["id"].ToString());
                        row.Add("s_so", dt.Rows[i]["s_so"].ToString());
                        row.Add("s_cpjm", dt.Rows[i]["s_cpjm"].ToString());
                        row.Add("s_jhsl", dt.Rows[i]["s_jhsl"].ToString());
                        row.Add("s_ld", dt.Rows[i]["s_ld"].ToString());
                        row.Add("s_jgd", dt.Rows[i]["s_jgd"].ToString());
                        row.Add("s_gxms", dt.Rows[i]["s_gxms"].ToString());
                        row.Add("s_gx", dt.Rows[i]["s_gx"].ToString());
                        row.Add("s_sb", dt.Rows[i]["s_sb"].ToString());
                        row.Add("s_jisl", dt.Rows[i]["s_jisl"].ToString());
                        row.Add("s_sssl", dt.Rows[i]["s_sssl"].ToString());
                        row.Add("s_ywcsl", dt.Rows[i]["s_ywcsl"].ToString());
                        row.Add("counto", dt.Rows[i]["counto"].ToString());
                        row.Add("ds", dt.Rows[i]["ds"].ToString());
                        row.Add("s_mrpcl", dt.Rows[i]["s_mrpcl"].ToString());
                        row.Add("s_mrbc", dt.Rows[i]["s_mrbc"].ToString());
                        row.Add("coun", dt.Rows[i]["coun"].ToString());
                        row.Add("s_jhscrq", dt.Rows[i]["s_jhscrq"].ToString());
                        row.Add("s_jt", dt.Rows[i]["s_jt"].ToString());

                        for (int j = 0; j < 15; j++)
                        {
                            string times = DateTime.Now.AddDays(j - 1).ToString("yyyy-MM-dd");
                            string timess = DateTime.Now.AddDays(j - 1).ToString("MMdd");
                            //加载从表相应的值
                            DataTable dt1 = database.FindTableBySql(" select *  from Base_MRPCL where X_id='" + dt.Rows[i]["id"].ToString() + "'");
                            //colModel.Add(new { label = times.ToString(), name = times.ToString(), index = times.ToString(), width = 50, align = "center", sortable = false });
                            if (dt1.Rows.Count > 0)
                            {
                                for (int k = 0; k < dt1.Rows.Count; k++)
                                {
                                    if (timess == Convert.ToDateTime(dt1.Rows[k]["X_RQ"]).ToString("MMdd"))
                                    {
                                        row.Add(j.ToString(), dt1.Rows[k]["X_PCL"].ToString());
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                row.Add(j.ToString(), "0");
                            }
                        }
                        jsonObject.rows.Add(row);
                    }
                }

                return Content(jsonObject.ToString());

            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }


        public ActionResult UpdateSO()
        {
            string sql = string.Format(@"select distinct S_KDID from Base_SCJGD where S_KDID is not  null");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    sql = string.Format(@" select * from PMC_ProductionGreenLight where id='{0}'", dt.Rows[i]["S_KDID"].ToString());
                    DataTable dt1 = DataFactory.Database().FindTableBySql(sql);
                    if (dt1.Rows.Count > 0)
                    {
                        string ld = "Y";
                        if (dt1.Rows[0]["kjrpc"].ToString() == "1")
                        {
                            ld = "G";
                        }
                        sql = string.Format(@" update Base_SCJGD set S_SO='{0}',S_LD='{1}',S_JGD='{2}'where S_KDID='{3}'", dt1.Rows[0]["salesord"].ToString(), ld, dt1.Rows[0]["SaleNum"].ToString(), dt1.Rows[0]["id"].ToString());
                        DataFactory.Database().FindTableBySql(sql);
                    }
                }
            }

            return Content(new JsonMessage { Success = false, Code = "1", Message = "更新成功!" }.ToString());
        }
        public void ExcelNew(string dateWork)
        {
            IDatabase database = DataFactory.Database();
            dynamic jsonObject = new JObject();
            jsonObject.rows = new JArray() as dynamic;
            dynamic row = new JObject();
            string filename = "生产计划" + DateTime.Now.ToString("yyyy年MM月dd日") + ".xls";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
            string name = "生产计划" + DateTime.Now.ToString("yyyy年MM月dd日");
            string sal = "";
            DataSet set = new DataSet();
            //if (saleOrd != "" && saleOrd != null)
            //{
            //    sal = " and S_SB like '%" + saleOrd + "%' ";
            //}
            StringBuilder strSql = new StringBuilder();
            strSql.AppendFormat(@"  select *,isnull(csoun,0) coun,case when  isnull((s_jisl-csoun)-REPLACE(S_YWCSL,'&nbsp;','0'),0)<0 then 0 else isnull((s_jisl-csoun)-REPLACE(S_YWCSL,'&nbsp;','0'),0) end  counto from (
 select *,(select sum( convert(int,X_PCL))  from Base_MRPCL where X_id=a.id and CONVERT(datetime,X_RQ)>= CONVERT(varchar(10),GETDATE(),120)) csoun,case when S_dscz=0 then '是' else  '否' end ds from Base_SCJGD a where 1=1 {0} ) t
     order by S_CPJM,S_GX desc ", sal);
            DataTable dt = database.FindTableBySql(strSql.ToString());
            if (dt.Rows.Count > 0)
            {
                for (int l = 0; l < 15; l++)
                {
                    di1.Add(new int[] { 0, 12 + l }, DateTime.Now.AddDays(l).ToString("MMdd"));
                }
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    di1.Add(new int[] { 1 + i, 0 }, dt.Rows[i]["s_so"].ToString());
                    di1.Add(new int[] { 1 + i, 1 }, dt.Rows[i]["s_cpjm"].ToString());
                    di1.Add(new int[] { 1 + i, 2 }, dt.Rows[i]["s_jhsl"].ToString());
                    di1.Add(new int[] { 1 + i, 3 }, dt.Rows[i]["s_ld"].ToString());
                    di1.Add(new int[] { 1 + i, 4 }, dt.Rows[i]["s_jgd"].ToString());
                    di1.Add(new int[] { 1 + i, 5 }, dt.Rows[i]["s_gxms"].ToString());
                    di1.Add(new int[] { 1 + i, 6 }, dt.Rows[i]["s_gx"].ToString());
                    di1.Add(new int[] { 1 + i, 7 }, dt.Rows[i]["s_sb"].ToString());
                    di1.Add(new int[] { 1 + i, 8 }, dt.Rows[i]["s_jisl"].ToString());
                    di1.Add(new int[] { 1 + i, 9 }, dt.Rows[i]["s_ywcsl"].ToString());
                    di1.Add(new int[] { 1 + i, 10 }, dt.Rows[i]["coun"].ToString());
                    di1.Add(new int[] { 1 + i, 11 }, dt.Rows[i]["counto"].ToString());
                    for (int j = 0; j < 10; j++)
                    {
                        string times = DateTime.Now.AddDays(j).ToString("yyyy-MM-dd");
                        string timess = DateTime.Now.AddDays(j).ToString("MMdd");
                        DataTable dt1 = database.FindTableBySql(" select *  from Base_MRPCL where X_id='" + dt.Rows[i]["id"].ToString() + "'");

                        if (dt1.Rows.Count > 0)
                        {
                            for (int k = 0; k < dt1.Rows.Count; k++)
                            {
                                if (timess == Convert.ToDateTime(dt1.Rows[k]["X_RQ"]).ToString("MMdd"))
                                {
                                    di1.Add(new int[] { 1 + i, 12 + j }, dt1.Rows[k]["X_PCL"].ToString());
                                }
                                else
                                {
                                    //row.Add("c" + timess, "0");
                                }

                            }
                        }
                        else
                        {
                            //di1.Add(new int[] { 1 + i, 16+i }, "0");
                        }
                    }
                }
            }

            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\生产计划.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", di1, null);
            //filename = Server.UrlDecode("Proforma Invoice-" + fhEntity.FhDh + ".xls");//返回客户端文件名称
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }
        public ActionResult LDX(string KeyValue, string sale)
        {
            try
            {
                string sql = string.Format(@"select case when staff=1 and environment =1 and safety=1 and equipment=1 then 'G' else 'R' end as ld from PMC_ProductionGreenLight where 1=1 and salesord='{0}' and itemnum='{1}'", sale, KeyValue);
                DataTable dt = DataFactory.Database().FindTableBySql(sql);
                return Content(dt.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }

        }
        public ActionResult BinDingItemsJsonToo()
        {
            string sql = string.Format(" select DeviceDesc from [10.2.50.27].MYOA.dbo.T_Me_Device where Marks=1 and isstate='正常' ");
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(list.ToJson());
        }

        public ActionResult SBLIndex()
        {
            return View();
        }


        public ActionResult HtmlShowSD()
        {
            string thStyle = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: Yellow;
                        width:1%;'";
            string thStyleLK = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: Yellow;
                        width:60px;'";
            string thStyleLKTo = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        width:60px;'";

            string gridtableStyle = @"style=' font-family: verdana,arial,sans-serif;
    padding: 4px;
                          font-size:11px;
                          color:#333333;
                          border-width: 1px;
                          border-color: #666666;
                          border-collapse: collapse;'";
            DataFactory.Database().ExecuteBySql(new StringBuilder("UPDATE Base_MRPCL SET X_RQ=REPLACE(X_RQ,' ','')"));
            IDatabase database = DataFactory.Database();
            string sql = string.Format(@"	update Base_MRPCL set X_PCL=replace(X_PCL,'&nbsp;','0')	 
	 update Base_SCJGD set S_YWCSL=replace(S_YWCSL,'&nbsp;','0')
select *,isnull(csoun,0) coun,isnull((s_jisl-csoun)-S_YWCSL,0) counto from (
 select *,(select sum( convert(int,X_PCL))  from Base_MRPCL where X_id=a.id and X_RQ>= CONVERT(varchar(10),GETDATE(),120)) csoun,case when (select top 1 X_id from Base_MRPCL where X_id=a.id)<>'' then '1' else '0'end as ps,dueDate=(select top 1 duedate from [10.2.50.27].qadprod.dbo.SalesOrdMaster where SalesOrd=a.S_SO)
  from Base_SCJGD a   ) t where ps=1  and S_JGD not in(	 select gdh from Base_HSXTGDB where FINState='1')
     order by S_CPJM,S_GX desc ");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            StringBuilder sb = new StringBuilder();
            StringBuilder shf = new StringBuilder();
            sb.AppendFormat("公式：设备使用率=Sum（（当日预定生产目标/当前最大班产量）/3*100）/今日正常机器总数；<br/>");
            sb.AppendFormat("<table {0}>", gridtableStyle);
            sb.Append("<tr>");
            sb.AppendFormat("<th {0}>工序</th>", thStyle);
            sb.AppendFormat("<th {0}>日期</th>", thStyle);
            //sb.AppendFormat("<th {0}>状态</th>", thStyle);
            sb.AppendFormat("<th {0}>今日状态</th>", thStyle);
            try
            {

                string yes = DateTime.Now.ToString("MM");
                for (int i = 0; i < 22; i++)
                {
                    string ti = DateTime.Now.AddDays(i).ToString("MM");
                    string times = DateTime.Now.AddDays(i).ToString("MMdd");
                    string timess = DateTime.Now.AddDays(i).ToString("MMdd");
                    if (yes == ti)
                    {
                        sb.AppendFormat("<th {0}><span style='color:blue'>" + times.Substring(0, 2) + "</span><br/><span style='color:red'>" + times.Substring(2, 2) + "</span></th>", thStyleLK);
                    }
                    else
                    {
                        sb.AppendFormat("<th {0}><span style='color:green'>" + times.Substring(0, 2) + "</span><br/><span style='color:red'>" + times.Substring(2, 2) + "</span></th>", thStyleLK);
                    }
                }
                sb.AppendFormat("<th {0}>操作</th>", thStyleLK);
                sb.Append("</tr>");
                sb.Append("替换");

                string sslq = string.Format(@"  select ID,Sbbh,DeviceDesc,WorkCenter,DeviceNumber,devicebadnumber,Marks, isnull(( select sum( CONVERT(int, S_MRBC)) from Base_SCJGD where deviceDesc in (S_SB) ),0)  syl,isstate from [10.2.50.27].MYOA.dbo.T_Me_Device where Marks=1  and devicenumber !=''
 and devicedesc not in('锯床','五轴（DMG）','PKG','数控车（宝鸡）','数控车（沈阳）')
  order by CONVERT(int, devicebadnumber )asc");
                DataTable de = DataFactory.Database().FindTableBySql(sslq);
                decimal a1 = 0;
                decimal a2 = 0;
                decimal a3 = 0;
                decimal a4 = 0;
                decimal a5 = 0;
                decimal a6 = 0;
                decimal a7 = 0;
                decimal a8 = 0;
                decimal a9 = 0;
                decimal a10 = 0;
                decimal a11 = 0;
                decimal a12 = 0;
                decimal a13 = 0;
                decimal a14 = 0;
                decimal a15 = 0;
                decimal a16 = 0;
                decimal a17 = 0;
                decimal a18 = 0;
                decimal a19 = 0;
                decimal a20 = 0;
                decimal a21 = 0;
                decimal a22 = 0;

                if (de.Rows.Count > 0)
                {

                    shf.Append("<tr>");
                    shf.AppendFormat("<th {0}></th>", thStyleLKTo);
                    shf.AppendFormat("<th {0}>设备使用率</th>", thStyleLKTo);
                    shf.AppendFormat("<th {0}></th>", thStyleLKTo);
                    for (int i = 0; i < de.Rows.Count; i++)
                    {
                        if (de.Rows[i]["devicedesc"].ToString() == "数控车（DMC）")
                        {

                        }
                        sb.Append("<tr>");
                        sb.AppendFormat("<th {0}>" + de.Rows[i]["devicebadnumber"].ToString() + "</th>", thStyleLKTo);
                        sb.AppendFormat("<th {0}>" + de.Rows[i]["devicedesc"].ToString() + "</th>", thStyleLKTo);

                        sb.AppendFormat("<th {0}>" + de.Rows[i]["isstate"].ToString() + "</th>", thStyleLKTo);
                        string ls = string.Format(@" select * from Base_SCJGD where S_Sb='{0}'  and S_JGD not in(	 select gdh from Base_HSXTGDB where FINState='1')", de.Rows[i]["devicedesc"].ToString());
                        DataTable tsd = DataFactory.Database().FindTableBySql(ls);
                        if (tsd.Rows.Count > 0)
                        {

                            for (int j = 0; j < 22; j++)
                            {
                                decimal isnum = 0;
                                string times = DateTime.Now.AddDays(j).ToString("yyyy-MM-dd");
                                string timess = DateTime.Now.AddDays(j).ToString("MMdd");
                                string sqtl = " X_id in (";
                                for (int h = 0; h < tsd.Rows.Count; h++)
                                {
                                    sqtl += " '" + tsd.Rows[h]["Id"].ToString() + "', ";
                                }
                                sqtl += " '')";
                                string qss = string.Format(@" select   ( select top 1 S_CPJM from Base_SCJGD s where s.id=X_id) S_CPJM,( select top 1 S_GX from Base_SCJGD s where s.id=X_id) S_GX, X_PCL from Base_MRPCL where  {0}  and X_RQ='{1}'", sqtl, times);
                                DataTable sd = DataFactory.Database().FindTableBySql(qss);
                                int na = 0;
                                for (int f = 0; f < sd.Rows.Count; f++)
                                {
                                    //最大班产表
                                    string fsf = string.Format(@"select top 1 * from PMC_最大产量表 where sb='{0}' and pc='{1}' and gx='{2}'  order by cl desc", de.Rows[i]["devicedesc"].ToString(), sd.Rows[f]["S_CPJM"].ToString(), sd.Rows[f]["s_gx"].ToString());

                                    DataTable dhe = DataFactory.Database().FindTableBySql(fsf);
                                    int zdbc = 0;
                                    if (dhe.Rows.Count > 0)
                                    {
                                        //最大班产
                                        zdbc = Convert.ToInt32(dhe.Rows[0]["cl"]);
                                    }
                                    else
                                    {
                                        //额定班产
                                        string edbc = string.Format(@"  select cast(isnull(
((select top 1 isnull(ProdTime,0) FROM [10.2.50.27].MYOA.dbo.T_Me_ProcessingData m where  m.mecode='{0}'  and m.menum='{1}' and m.marks='1'	order by prodtime DESC)
+(select top 1 isnull( MeZJTime,0) FROM [10.2.50.27].MYOA.dbo.T_Me_ProcessingData m where  m.mecode='{0}'  and m.menum='{1}' and m.marks='1'	order by MeZJTime DESC))
,0) as float) as edcl", sd.Rows[f]["S_CPJM"].ToString(), sd.Rows[f]["S_GX"].ToString());
                                        DataTable tdedbc = DataFactory.Database().FindTableBySql(edbc);

                                        if (tdedbc.Rows[0]["edcl"].ToString() == "0")
                                        {
                                            zdbc = 0;
                                        }
                                        else
                                        {
                                            zdbc = Convert.ToInt32(8 / Convert.ToDouble(tdedbc.Rows[0]["edcl"]));
                                        }

                                    }




                                    if (sd.Rows.Count > 0)
                                    {
                                        string sfr = string.Format(@" select ID,Sbbh,DeviceDesc,WorkCenter,DeviceNumber,devicebadnumber,Marks, isnull(( select sum( CONVERT(int, S_MRBC)) from Base_SCJGD where deviceDesc in (S_SB) ),0)  syl,isstate from [10.2.50.27].MYOA.dbo.T_Me_Device where Marks=1  and devicenumber !='' and isstate='正常'
  order by CONVERT(int, devicebadnumber )asc");
                                        DataTable count = DataFactory.Database().FindTableBySql(sfr);
                                        if (zdbc != 0)
                                        {
                                            na = Convert.ToInt32((Convert.ToDecimal(sd.Rows[f]["X_PCL"]) / zdbc / 3 * 100));
                                            isnum = na + isnum;
                                        }

                                    }
                                    else
                                    {
                                        na = 0;
                                    }

                                }
                                if (isnum <= 0)
                                {
                                    sb.AppendFormat("<th {0}>0%</th>", thStyleLKTo);
                                }
                                else
                                {
                                    sb.AppendFormat("<th {0}>" + Convert.ToInt32(isnum) + "%</th>", thStyleLKTo);
                                }
                                #region 重复
                                if (j == 0)
                                {
                                    a1 += na;
                                }
                                if (j == 1)
                                {
                                    a2 += na;
                                }
                                if (j == 2)
                                {
                                    a3 += na;
                                }
                                if (j == 3)
                                {
                                    a4 += na;
                                }
                                if (j == 4)
                                {
                                    a5 += na;
                                }
                                if (j == 5)
                                {
                                    a6 += na;
                                }
                                if (j == 6)
                                {
                                    a7 += na;
                                }
                                if (j == 7)
                                {
                                    a8 += na;
                                }
                                if (j == 8)
                                {
                                    a9 += na;
                                }
                                if (j == 9)
                                {
                                    a10 += na;
                                }
                                if (j == 10)
                                {
                                    a11 += na;
                                }

                                if (j == 11)
                                {
                                    a12 += na;
                                }
                                if (j == 12)
                                {
                                    a13 += na;
                                }
                                if (j == 13)
                                {
                                    a14 += na;
                                }
                                if (j == 14)
                                {
                                    a15 += na;
                                }
                                if (j == 15)
                                {
                                    a16 += na;
                                }
                                if (j == 16)
                                {
                                    a17 += na;
                                }
                                if (j == 17)
                                {
                                    a18 += na;
                                }
                                if (j == 18)
                                {
                                    a19 += na;
                                }
                                if (j == 19)
                                {
                                    a20 += na;
                                }
                                if (j == 20)
                                {
                                    a21 += na;
                                }
                                if (j == 21)
                                {
                                    a22 += na;
                                }
                                #endregion

                            }

                        }
                        else
                        {
                            for (int j = 0; j < 22; j++)
                            {
                                sb.AppendFormat("<th {0}>0%</th>", thStyleLKTo);
                            }
                        }
                        sb.AppendFormat("<th {0}><a href='http://localhost:8083/OA/OA_PMCSCPG/SBLYWZS?sb=" + de.Rows[i]["ID"].ToString() + "'>查看</a></th>", thStyleLKTo);
                        sb.Append("</tr>");
                    }

                }
                #region 重复
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a1) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a2) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a3) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a4) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a5) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a6) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a7) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a8) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a9) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a10) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a11) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a12) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a13) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a14) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a15) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a16) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a17) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a18) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a19) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a20) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a21) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a22) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}></th>", thStyleLKTo);
                shf.Append("</tr>");
                #endregion



            }
            catch (Exception )
            {

                throw;
            }

            sb.Append("</table></br>");
            sb = sb.Replace("替换", shf.ToString());
            return Content(new JsonMessage { Message = sb.ToString() }.ToString());
        }


        public ActionResult PCJHSSYM()
        {
            string thStyle = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: Yellow;
                        width:1%;'";
            string thStyleLK = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: Yellow;
                        width:60px;'";
            string thStyleTo = @"style=' border-width: 1px;
                        padding: -3px;
                       font-size:10px;
                        border-style: solid;
                        border-color: 666666;
                        width:1%;'";
            string thStyleToo = @"style=' border-width: 1px;
                        padding: -3px;
                       font-size:10px;
                        border-style: solid;
                        border-color: 666666;
                        color:green;
                        width:1%;'";
            string thStyleToos = @"style=' border-width: 1px;
                        padding: -3px;
                       font-size:10px;
                        border-style: solid;
                        border-color: 666666;
                        color:green;
 background-color:#F5DEB3;
                        width:1%;'";
            string thStyleT40 = @"style=' border-width: 1px;
                        padding: -3px;
                       font-size:10px;
                        border-style: solid;
                        border-color: 666666;
                        background-color:#99FFFF;
                        width:1%;'";

            string gridtableStyle = @"style=' font-family: verdana,arial,sans-serif;
    padding: 4px;
                          font-size:11px;
                          color:#333333;
                          border-width: 1px;
                          border-color: #666666;
                          border-collapse: collapse;'";
            DataFactory.Database().ExecuteBySql(new StringBuilder("UPDATE Base_MRPCL SET X_RQ=REPLACE(X_RQ,' ','')"));
            IDatabase database = DataFactory.Database();
            string sql = string.Format(@"	update Base_MRPCL set X_PCL=replace(X_PCL,'&nbsp;','0')	 
	 update Base_SCJGD set S_YWCSL=replace(S_YWCSL,'&nbsp;','0')
select *,isnull(csoun,0) coun,isnull((s_jisl-csoun)-S_YWCSL,0) counto from (
 select *,(select sum( convert(int,X_PCL))  from Base_MRPCL where X_id=a.id and X_RQ>= CONVERT(varchar(10),GETDATE(),120)) csoun,case when (select top 1 X_id from Base_MRPCL where X_id=a.id)<>'' then '1' else '0'end as ps,dueDate=(select top 1 duedate from [10.2.50.27].qadprod.dbo.SalesOrdMaster where SalesOrd=a.S_SO)
  from Base_SCJGD a   ) t where ps=1   and  S_JGD not in(	 select gdh from Base_HSXTGDB where FINState='1')
     order by S_CPJM,S_GX desc ");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            StringBuilder sb = new StringBuilder();
            sb.Append("以下是排产利润表，红色表示亏，请各位查看！</br>");
            sb.AppendFormat("<table {0}>", gridtableStyle);
            sb.Append("<tr>");
            sb.AppendFormat("<th {0}>日期</th>", thStyle);
            string yes = DateTime.Now.ToString("MM");
            for (int i = 0; i < 45; i++)
            {
                string ti = DateTime.Now.AddDays(i).ToString("MM");
                string times = DateTime.Now.AddDays(i).ToString("MMdd");
                string timess = DateTime.Now.AddDays(i).ToString("MMdd");
                if (yes == ti)
                {
                    sb.AppendFormat("<th {0}><span style='color:blue'>" + times.Substring(0, 2) + "</span><br/><span style='color:red'>" + times.Substring(2, 2) + "</span></th>", thStyleLK);
                }
                else
                {
                    sb.AppendFormat("<th {0}><span style='color:green'>" + times.Substring(0, 2) + "</span><br/><span style='color:red'>" + times.Substring(2, 2) + "</span></th>", thStyleLK);
                }
            }
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.AppendFormat("<th {0}>盈/亏</th>", thStyle);
            DataTable dt2 = database.FindTableBySql(string.Format(@" select X_RQ,ZSR=isnull(sum(zsr) * 0.83-(cast(
cast((select Code from Base_DataDictionaryDetail where fullname = '利润值') as decimal(9, 2))/26
 as decimal(9,2))),0),JLR=isnull(sum(zsr) * 0.83-(cast(
cast((select Code from Base_DataDictionaryDetail where fullname = '利润值') as decimal(9, 2))/26
 as decimal(9,2))) - 467443.63/26,0) from(
select S_CPJM, b.X_RQ, JRPC = sum(cast(b.X_PCL as int)), dj = (select top 1 totalprices from Base_Saler where  itemnum = a.S_CPJM
order by orddate desc),zsr = (select top 1 totalprices from Base_Saler where  itemnum = a.S_CPJM
order by orddate desc) *sum(cast(b.X_PCL as int)) from Base_SCJGD a
left
                                                  join Base_MRPCL b on a.id = b.X_id
where a.S_GX = '40'  and X_RQ is not null
GROUP BY b.X_RQ,S_CPJM
) as t
group by X_RQ", yes));
            for (int j = 0; j < 45; j++)
            {
                string times = DateTime.Now.AddDays(j).ToString("yyyy-MM-dd");
                string timess = DateTime.Now.AddDays(j).ToString("MMdd");
                if (DataHelper.IsExistRows(dt2))
                {
                    int sum = 0;
                    for (int k = 0; k < dt2.Rows.Count; k++)
                    {
                        if (timess == Convert.ToDateTime(dt2.Rows[k]["X_RQ"]).ToString("MMdd"))
                        {
                            if (Convert.ToDecimal(dt2.Rows[k]["ZSR"].ToString()) > 0)
                            {
                                sb.AppendFormat("<th {0}><span style='color:blue'>" + Convert.ToDecimal(dt2.Rows[k]["ZSR"]).ToString("N").Split('.')[0] + "</span></th>", thStyleToo);
                            }
                            else
                            {
                                sb.AppendFormat("<th {0}><span style='color:red'>" + Convert.ToDecimal(dt2.Rows[k]["ZSR"]).ToString("N").Split('.')[0] + "</span></th>", thStyleToo);
                            }
                            sum = 1;
                            break;
                        }
                    }
                    if (sum != 1)
                    {
                        sb.AppendFormat("<th {0}>0</th>", thStyleToo);
                    }
                }
                else
                {
                    sb.AppendFormat("<th {0}>0</th>", thStyleToo);
                }
            }

            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.AppendFormat("<th {0}>净利润</th>", thStyle);

            for (int j = 0; j < 45; j++)
            {
                string times = DateTime.Now.AddDays(j).ToString("yyyy-MM-dd");
                string timess = DateTime.Now.AddDays(j).ToString("MMdd");
                if (DataHelper.IsExistRows(dt2))
                {
                    int sum = 0;
                    for (int k = 0; k < dt2.Rows.Count; k++)
                    {
                        if (timess == Convert.ToDateTime(dt2.Rows[k]["X_RQ"]).ToString("MMdd"))
                        {
                            if (Convert.ToDecimal(dt2.Rows[k]["JLR"].ToString()) > 0)
                            {
                                sb.AppendFormat("<th {0}><span style='color:blue'>" + Convert.ToDecimal(dt2.Rows[k]["JLR"]).ToString("N").Split('.')[0] + "</span></th>", thStyleToo);
                            }
                            else
                            {
                                sb.AppendFormat("<th {0}><span style='color:red'>" + Convert.ToDecimal(dt2.Rows[k]["JLR"]).ToString("N").Split('.')[0] + "</span></th>", thStyleToo);
                            }
                            sum = 1;
                            break;
                        }
                    }
                    if (sum != 1)
                    {
                        sb.AppendFormat("<th {0}>0</th>", thStyleToo);
                    }
                }
                else
                {
                    sb.AppendFormat("<th {0}>0</th>", thStyleToo);
                }
            }

            sb.Append("</tr>");
            sb.Append("</table></br>");

            sb.Append("以下是PMC最新的排产计划，请各位查看！</br>注：</br>1、未安排出现负数，表示排产超过了订单计划数量！</br>2、每天产量下面的百分数是设备的排产率，蓝色正常，出现红色表示设备未达到最大排产率或超过最大排产率，此时请合理安排！</br>3、下面浅橘色表示有新数据和历史数据。</br>");
            sb.AppendFormat("<table {0}>", gridtableStyle);
            sb.Append("<tr>");
            sb.AppendFormat("<th {0}>SO</th>", thStyle);
            sb.AppendFormat("<th {0}>产品件码</th>", thStyle);
            sb.AppendFormat("<th {0}>交货数量</th>", thStyle);
            sb.AppendFormat("<th {0}>交期</th>", thStyle);
            sb.AppendFormat("<th {0}>加工单</th>", thStyle);
            sb.AppendFormat("<th {0}>工序描述</th>", thStyle);
            sb.AppendFormat("<th {0}>工序</th>", thStyle);
            sb.AppendFormat("<th {0}>设备</th>", thStyle);
            sb.AppendFormat("<th {0}>计划数量</th>", thStyle);
            sb.AppendFormat("<th {0}>已完成</th>", thStyle);
            sb.AppendFormat("<th {0}>待完成</th>", thStyle);
            sb.AppendFormat("<th {0}><span style='color:red'>未安排</th>", thStyle);

            //获取每月天数生成动态列
            for (int i = 0; i < 45; i++)
            {
                string ti = DateTime.Now.AddDays(i).ToString("MM");
                string times = DateTime.Now.AddDays(i).ToString("MMdd");
                string timess = DateTime.Now.AddDays(i).ToString("MMdd");
                if (yes == ti)
                {
                    sb.AppendFormat("<th {0}><span style='color:blue'>" + times.Substring(0, 2) + "</span><br/><span style='color:red'>" + times.Substring(2, 2) + "</span></th>", thStyle);
                }
                else
                {
                    sb.AppendFormat("<th {0}><span style='color:green'>" + times.Substring(0, 2) + "</span><br/><span style='color:red'>" + times.Substring(2, 2) + "</span></th>", thStyle);
                }
                //colModel.Add(new { label = times.ToString(), name = times.ToString(), index = times.ToString(), width = 50, align = "center", sortable = false });

            }
            sb.Append("</tr>");
            sb.Append("<tr>");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string strSyle = "";
                    if (dt.Rows[i]["s_gx"].ToString() == "40")
                    {
                        strSyle = thStyleT40;
                    }
                    else
                    {
                        strSyle = thStyleTo;
                    }
                    sb.AppendFormat("<th {0}>" + dt.Rows[i]["s_so"].ToString() + "</th>", thStyleTo);
                    sb.AppendFormat("<th {0}>" + dt.Rows[i]["s_cpjm"].ToString() + "</th>", thStyleTo);
                    sb.AppendFormat("<th {0}>" + dt.Rows[i]["s_jhsl"].ToString() + "</th>", thStyleTo);
                    if (dt.Rows[i]["duedate"].ToString() != "" && dt.Rows[i]["duedate"] != null)
                    {
                        sb.AppendFormat("<th {0}>" + Convert.ToDateTime(dt.Rows[i]["duedate"].ToString()).ToString("yyyyMMdd") + "</th>", thStyleTo);
                    }
                    else
                    {
                        sb.AppendFormat("<th {0}>N/A</th>", thStyleTo);
                    }
                    //if (dt.Rows[i]["s_ld"].ToString() == "G")
                    //{
                    //    sb.AppendFormat("<th {0}>" + dt.Rows[i]["s_ld"].ToString() + "</th>", thLv);
                    //}
                    //else
                    //{
                    //    sb.AppendFormat("<th {0}>" + dt.Rows[i]["s_ld"].ToString() + "</th>", thred);
                    //}

                    sb.AppendFormat("<th {0}>" + dt.Rows[i]["s_jgd"].ToString() + "</th>", thStyleTo);
                    if (dt.Rows[i]["s_gx"].ToString() == "4")
                    {
                        sb.AppendFormat("<th {0}></th>", thStyleTo);
                    }
                    if (dt.Rows[i]["s_gx"].ToString() == "5")
                    {
                        sb.AppendFormat("<th {0}></th>", thStyleTo);
                    }
                    if (dt.Rows[i]["s_gx"].ToString() == "10")
                    {
                        sb.AppendFormat("<th {0}>精车背板及中孔</th>", thStyleTo);
                    }
                    if (dt.Rows[i]["s_gx"].ToString() == "20")
                    {
                        sb.AppendFormat("<th {0}>精车型线</th>", thStyleTo);
                    }
                    if (dt.Rows[i]["s_gx"].ToString() == "30")
                    {
                        sb.AppendFormat("<th {0}>五轴加工</th>", thStyleTo);
                    }
                    if (dt.Rows[i]["s_gx"].ToString() == "40")
                    {
                        sb.AppendFormat("<th {0}>动平衡去重</th>", thStyleTo);
                    }
                    if (dt.Rows[i]["s_gx"].ToString() == "50")
                    {
                        sb.AppendFormat("<th {0}>" + dt.Rows[i]["s_gxms"].ToString() + "</th>", thStyleTo);
                    }
                    sb.AppendFormat("<th {0}>" + dt.Rows[i]["s_gx"].ToString() + "</th>", thStyleTo);
                    sb.AppendFormat("<th {0}>" + dt.Rows[i]["s_sb"].ToString() + "</th>", thStyleTo);
                    sb.AppendFormat("<th {0}>" + dt.Rows[i]["s_jisl"].ToString() + "</th>", thStyleTo);
                    sb.AppendFormat("<th {0}>" + dt.Rows[i]["s_ywcsl"].ToString() + "</th>", thStyleTo);
                    sb.AppendFormat("<th {0}>" + dt.Rows[i]["coun"].ToString() + "</th>", thStyleTo);
                    sb.AppendFormat("<th {0}><span style='color:red'>" + dt.Rows[i]["counto"].ToString() + "</span></th>", thStyleTo);
                    int bc = 0;
                    if (dt.Rows[i]["S_MRPCL"].ToString() != "")
                    {
                        bc = Convert.ToInt32(dt.Rows[i]["S_MRPCL"].ToString());
                    }
                    int jb = 0;
                    if (dt.Rows[i]["S_MRPCL"].ToString() != "")
                    {
                        jb = Convert.ToInt32(dt.Rows[i]["S_MRBC"].ToString());
                    }
                    int ljz = bc * jb;//理论总数
                    for (int j = 0; j < 45; j++)
                    {
                        string times = DateTime.Now.AddDays(j).ToString("yyyy-MM-dd");
                        string timess = DateTime.Now.AddDays(j).ToString("MMdd");
                        DataTable dt1 = database.FindTableBySql(" select *  from Base_MRPCL where X_id='" + dt.Rows[i]["id"].ToString() + "'");
                        if (dt1.Rows.Count > 0)
                        {
                            int sum = 0;
                            for (int k = 0; k < dt1.Rows.Count; k++)
                            {
                                double drpc = Convert.ToDouble(dt1.Rows[k]["X_PCL"].ToString());//当日排产
                                string xl = "";//设备排产效率
                                if (ljz == 0)
                                {
                                    xl = "0%";
                                }
                                else
                                {
                                    xl = Convert.ToInt32(drpc / ljz * 100) + "%";//设备排产效率
                                }

                                if (timess == Convert.ToDateTime(dt1.Rows[k]["X_RQ"]).ToString("MMdd"))
                                {
                                    if (xl != "100%")
                                    {
                                        sb.AppendFormat("<th {0}>" + dt1.Rows[k]["X_PCL"].ToString() + "</br><span style='color:red'>" + xl + "</span></th>", thStyleToos);
                                    }
                                    else
                                    {
                                        sb.AppendFormat("<th {0}>" + dt1.Rows[k]["X_PCL"].ToString() + "</br><span style='color:blue'>" + xl + "</span></th>", thStyleToos);
                                    }

                                    sum = 1;
                                }
                            }
                            if (sum != 1)
                            {
                                sb.AppendFormat("<th {0}></th>", thStyleToo);
                            }
                        }
                        else
                        {
                            sb.AppendFormat("<th {0}></th>", thStyleToo);
                        }
                    }
                    sb.AppendFormat("</tr>");
                }
            }
            sb.AppendFormat("</table>");
            return Content(new JsonMessage { Message = sb.ToString() }.ToString());
        }

        public ActionResult PCJHIndex()
        {
            return View();
        }
        public ActionResult BinDingItemsJsonToQuery(string queryName)
        {
            string sql = string.Format("select " + queryName + " as value from [dbo].[Base_SCJGD] where   S_JGD not in(	 select gdh from Base_HSXTGDB where FINState='1') group by " + queryName + " order by  " + queryName + " asc");
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(list.ToJson());
        }
        #endregion
        public ActionResult bccs(string jm, string gx, string sb)
        {
            string zdbc = "0";
            string edbc = "0";
            string sql = string.Format("	  select * from PMC_最大产量表 where pc='{0}' and gx='{1}' and sb=(  select top 1 DeviceDesc from [10.2.50.27].MYOA.dbo.T_Me_Device  where sbbh='{2}') order by cl desc", jm, gx, sb);
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
            if (list.Rows.Count > 0)
            {
                zdbc = list.Rows[0]["cl"].ToString(); ;
            }
            string sqlsds = string.Format(@"  select cast(isnull(
((select top 1 isnull(ProdTime,0) FROM [10.2.50.27].MYOA.dbo.T_Me_ProcessingData m where  m.mecode='{0}'  and m.menum='{1}' and m.marks='1'	order by prodtime DESC)
+(select top 1 isnull( MeZJTime,0) FROM [10.2.50.27].MYOA.dbo.T_Me_ProcessingData m where  m.mecode='{0}'  and m.menum='{1}' and m.marks='1'	order by MeZJTime DESC))
,0) as float) as edcl", jm, gx);
            DataTable tdedbc = DataFactory.Database().FindTableBySql(sqlsds);
            if (tdedbc.Rows.Count > 0)
            {
                if (tdedbc.Rows[0]["edcl"].ToString() == "0")
                {
                    edbc = "0";
                }
                else
                {
                    edbc = Convert.ToInt32((8 / Convert.ToDouble(tdedbc.Rows[0]["edcl"]))).ToString();
                }

            }
            return Content(new JsonMessage { Success = false, Code = zdbc, Message = edbc }.ToString());
        }

        public ActionResult G_Index()
        {
            return View();
        }
        public ActionResult G_From()
        {
            return View();
        }
        public ActionResult XZJTGX()
        {
            return View();
        }
        public ActionResult CPLX()
        {
            return View();
        }
        public ActionResult GridPageListTo(string playear, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                //DataTable ListData = bll.GetPageList(keywords, AWtlx, ISST, useyear, playear, ref jqgridparam);

                string sql = string.Format(@" select * from OA_PMCGXTJ");
                DataTable ListData = DataFactory.Database().FindTableBySql(sql.ToString());
                var JsonData = new
                {
                    total = jqgridparam.total,
                    page = jqgridparam.page,
                    records = jqgridparam.records,
                    costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData
                };
                return Content(JsonData.ToJson());

            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }
        public ActionResult SetFormGX(string KeyValue)
        {
            OA_PMCGXTJ entity = DataFactory.Database().FindEntity<OA_PMCGXTJ>(KeyValue);
            return Content(entity.ToJson());
        }
        public ActionResult SetFormGXTo(string KeyValue)
        {
            OA_PMCGXTJ entity = DataFactory.Database().FindEntity<OA_PMCGXTJ>(KeyValue);
            return Content(entity.ToJson());
        }
        public ActionResult SubmitFormGX(OA_PMCGXTJ entity, string KeyValue)
        {
            try
            {
                if (entity.S_CPL != null)
                {
                    entity.S_CPL = entity.S_CPL.TrimEnd(',');
                }
                else
                {
                    entity.S_CPL = "";
                }

                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    OA_PMCGXTJ Oldentity = DataFactory.Database().FindEntity<OA_PMCGXTJ>(KeyValue);//获取没更新之前实体对象
                    entity.id = KeyValue;
                    IsOk = DataFactory.Database().Update<OA_PMCGXTJ>(entity);
                }
                else
                {
                    entity.Create();
                    entity.id = Guid.NewGuid().ToString();
                    IsOk = DataFactory.Database().Insert<OA_PMCGXTJ>(entity);

                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult LCSubmitFormGX(string KeyValue, string text)
        {
            string sql = string.Format(@"update 流程优先级表 set item144='{0}' where insid='{1}'", text, KeyValue);
            DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Success = false, Code = "1", Message = "操作成功!" }.ToString());
        }

        public ActionResult HSSetFormGX(string KeyValue)
        {
            Base_HSXTGDB entity = DataFactory.Database().FindEntity<Base_HSXTGDB>(KeyValue);
            return Content(entity.ToJson());
        }
        public ActionResult HSLCSubmitFormGX(Base_HSXTGDB entity, string KeyValue)
        {
            string sql = string.Format(@"update Base_HSXTGDB set op04='{0}',op05='{1}',op20='{2}',op30='{3}',op40='{4}',op50='{5}' where id='{6}'", entity.op04, entity.op05, entity.op20, entity.op30, entity.op40, entity.op50, KeyValue);
            DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Success = false, Code = "1", Message = "操作成功!" }.ToString());
        }
        public ActionResult HSLCSubmitFormGXTo(string KeyValue, string gx, string xhl, string jgd, string sbbh)
        {
            if (KeyValue != "" && KeyValue != "&nbsp;" && gx == "50")
            {
                string sql = string.Format(@"insert into  PMC_核数库存 values('{0}','{1}','{2}','{3}','{4}','{5}','{6}')", Guid.NewGuid().ToString(), KeyValue, gx, jgd, xhl, DateTime.Now.ToString(), sbbh);
                DataFactory.Database().FindTableBySql(sql);

            }
            if (KeyValue != "" && KeyValue != "&nbsp;" && gx != "50")
            {
                string sql = string.Format(@"insert into  PMC_核数库存 values('{0}','{1}','{2}','{3}','{4}','{5}','{6}')", Guid.NewGuid().ToString(), KeyValue, gx, jgd, xhl, DateTime.Now.ToString(), sbbh);
                DataFactory.Database().FindTableBySql(sql);
                string tsql = string.Format(@"select * from PMC_WIP生产计划 where 工单号='{0}'  and 工序 <={1}", jgd, gx);
                DataTable dt = DataFactory.Database().FindTableBySql(tsql);
                //if (dt.Rows.Count > 0)
                //{
                //    for (int i = 0; i < dt.Rows.Count; i++)
                //    {
                //        if (1 == 1)
                //        {
                //            string sbbh = "";
                //            if (dt.Rows[i]["工序"].ToString() == "4")
                //            {
                //                sbbh = "CC-02-043";
                //            }
                //            if (dt.Rows[i]["工序"].ToString() == "5")
                //            {
                //                sbbh = "CC-08-054";
                //            }
                //            if (dt.Rows[i]["工序"].ToString() == "20")
                //            {
                //                sbbh = "WZ-07-056";
                //            }
                //            if (dt.Rows[i]["工序"].ToString() == "30")
                //            {
                //                sbbh = "DPH-03-034";
                //            }
                //            if (dt.Rows[i]["工序"].ToString() == "40")
                //            {
                //                sbbh = "DPH-03-034";
                //            }
                //            PMC_WIP进出登记记录 entit = new PMC_WIP进出登记记录();
                //            entit.登记记录ID = Guid.NewGuid().ToString();
                //            entit.生产计划ID = dt.Rows[i]["生产计划ID"].ToString();
                //            entit.登记时间 = DateTime.Now;
                //            entit.登记类型 = "出";
                //            entit.进出数量 = -Convert.ToInt32(xhl);
                //            entit.经手人 = "孙少凯";
                //            entit.备注 = "系统录入";
                //            entit.库位类型 = "WIP库位A";
                //            entit.班次 = "白";
                //            entit.设备编号 = sbbh;
                //            DataFactory.Database().Insert(entit);
                //        }
                //        if (2 == 2)
                //        {
                //            string sbbh = "";
                //            if (dt.Rows[i]["工序"].ToString() == "4")
                //            {
                //                sbbh = "JC-01-047";
                //            }
                //            if (dt.Rows[i]["工序"].ToString() == "5")
                //            {
                //                sbbh = "CC-02-043";
                //            }
                //            if (dt.Rows[i]["工序"].ToString() == "20")
                //            {
                //                sbbh = "CC-08-054";
                //            }
                //            if (dt.Rows[i]["工序"].ToString() == "30")
                //            {
                //                sbbh = "WZ-06-055";
                //            }
                //            if (dt.Rows[i]["工序"].ToString() == "40")
                //            {
                //                sbbh = "DPH-03-034";
                //            }
                //            PMC_WIP进出登记记录 entit = new PMC_WIP进出登记记录();
                //            entit.登记记录ID = Guid.NewGuid().ToString();
                //            entit.生产计划ID = dt.Rows[i]["生产计划ID"].ToString();
                //            entit.登记时间 = DateTime.Now;
                //            entit.登记类型 = "入";
                //            entit.进出数量 = Convert.ToInt32(xhl);
                //            entit.经手人 = "孙少凯";
                //            entit.备注 = "系统录入";
                //            entit.库位类型 = "WIP库位A";
                //            entit.班次 = "白";
                //            entit.设备编号 = sbbh;
                //            DataFactory.Database().Insert(entit);
                //        }
                //    }
                //}
            }


            return Content(new JsonMessage { Success = false, Code = "1", Message = "操作成功!" }.ToString());
        }

        public ActionResult SCJH_Form()
        {
            return View();
        }
        public ActionResult DeleteGX(string KeyValue, string ParentId, string DeleteMark)
        {

            try
            {
                string[] array = KeyValue.Split(',');
                string sql = string.Format(@"delete from OA_PMCGXTJ where id='{0}'", KeyValue);
                DataFactory.Database().FindTableBySql(sql);

                return Content(new JsonMessage { Success = true, Code = "1", Message = "删除成功！" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult SHowGX(string KeyValue)
        {
            string sql = string.Format(@"select * from OA_PMCGXTJ where S_GX='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            if (dt.Rows.Count > 0)
            {
                return Content(dt.ToJson());
            }
            else
            {
                return Content(new JsonMessage { Success = true, Code = "-1", Message = "操作失败！,请到操作机台增加此工序" }.ToString());
            }

        }
        public ActionResult SHowGXTo(string KeyValue)
        {
            string sql = string.Format(@"  select *  from  [10.2.50.27].MYOA.dbo.T_Me_Device where devicebadnumber='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            if (dt.Rows.Count > 0)
            {
                return Content(dt.ToJson());
            }
            else
            {
                return Content(new JsonMessage { Success = true, Code = "-1", Message = "操作失败！,请到操作机台增加此工序" }.ToString());
            }

        }
        public ActionResult GTIndex()
        {
            return View();
        }
        public ActionResult GetJtByIdGX(string sbb)
        {
            string sql = string.Format(@" select ID,Sbbh,DeviceDesc,WorkCenter,DeviceNumber from [10.2.50.27].MYOA.dbo.T_Me_Device where DeviceDesc='{0}'", sbb);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(dt.ToJson());
        }
        public ActionResult GTTDataSHowOne()
        {

            string sql = string.Format(@" select S_SO,S_CPJM from Base_SCJGD group by S_SO,S_CPJM");
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(dt.ToJson());
        }
        public ActionResult GTTDataSHowTwo(string SO)
        {

            string sql = string.Format(@"  select S_JGD from Base_SCJGD where S_SO='{0}' group by S_JGD ", SO);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(dt.ToJson());
        }
        public ActionResult GTTDataSHowThress(string SO, string JGD)
        {

            string sql = string.Format(@"	 select *,(select top 1 X_RQ from Base_MRPCL where X_id=a.id order by X_RQ desc ) js,(select top 1 X_RQ from Base_MRPCL where X_id=a.id order by X_RQ ) ks,
						 ( 
						  select sum(sssl) from (

  	select case when  (  select count(*) from MFG_ProductInfo
             left join OA_PMCSCPGTo b on a.id = b.mainid
            where jobNum = a.ControlCode and dateTime >= b.starttime
             and dateTime <= isnull(b.endtime, CONVERT(varchar(100), b.starttime, 23) + ' ' + f.endtime)
			 ) >Currentyield then (  select count(*) from MFG_ProductInfo
             left join OA_PMCSCPGTo b on a.id = b.mainid
            where jobNum = a.ControlCode and dateTime >= b.starttime
             and dateTime <= isnull(b.endtime, CONVERT(varchar(100), b.starttime, 23) + ' ' + f.endtime)
			 ) else Currentyield  end as sssl
               from OA_PMCSCPG a  left
                         join OA_ABCBaiCitime f on a.Shift = f.Shift
                         where  saleno=S_SO and processingnumber=S_JGD and processname=S_GX and partnumber=S_CPJM ) g
						 
						 ) sssl

						  from Base_SCJGD a  where S_SO='{0}' and  S_JGD='{1}'  order by cast (S_GX as int)", SO, JGD);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            if (DataHelper.IsExistRows(dt))
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    dt.Rows[i]["js"] = DateTimeHelper.GetTimeStamp2(Convert.ToDateTime(dt.Rows[i]["js"].ToString()));
                    dt.Rows[i]["ks"] = DateTimeHelper.GetTimeStamp2(Convert.ToDateTime(dt.Rows[i]["ks"].ToString()));
                    if (dt.Rows[i]["sssl"].ToString() == "" || dt.Rows[i]["sssl"].ToString() == null || dt.Rows[i]["sssl"].ToString() == "0")
                    {
                        dt.Rows[i]["sssl"] = "2";
                    }
                }
            }
            return Content(dt.ToJson());
        }
        public ActionResult GTTDataSHowThressTo(string SO, string JGD)
        {

            string sql = string.Format(@"	 select *,(select top 1 X_RQ from Base_MRPCLTo where X_id=a.id order by X_RQ desc ) js,(select top 1 X_RQ from Base_MRPCLTo where X_id=a.id order by X_RQ ) ks,
						 ( 
						  select sum(sssl) from (

  	select case when  (  select count(*) from MFG_ProductInfo
             left join OA_PMCSCPGTo b on a.id = b.mainid
            where jobNum = a.ControlCode and dateTime >= b.starttime
             and dateTime <= isnull(b.endtime, CONVERT(varchar(100), b.starttime, 23) + ' ' + f.endtime)
			 ) >Currentyield then (  select count(*) from MFG_ProductInfo
             left join OA_PMCSCPGTo b on a.id = b.mainid
            where jobNum = a.ControlCode and dateTime >= b.starttime
             and dateTime <= isnull(b.endtime, CONVERT(varchar(100), b.starttime, 23) + ' ' + f.endtime)
			 ) else Currentyield  end as sssl
               from OA_PMCSCPG a  left
                         join OA_ABCBaiCitime f on a.Shift = f.Shift
                         where  saleno=S_SO and processingnumber=S_JGD and processname=S_GX and partnumber=S_CPJM ) g
						 
						 ) sssl

						  from Base_SCJGDTo a  where S_SO='{0}' and  S_JGD='{1}'  order by cast (S_GX as int)", SO, JGD);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            if (DataHelper.IsExistRows(dt))
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    dt.Rows[i]["js"] = DateTimeHelper.GetTimeStamp2(Convert.ToDateTime(dt.Rows[i]["js"].ToString()));
                    dt.Rows[i]["ks"] = DateTimeHelper.GetTimeStamp2(Convert.ToDateTime(dt.Rows[i]["ks"].ToString()));
                    if (dt.Rows[i]["sssl"].ToString() == "" || dt.Rows[i]["sssl"].ToString() == null || dt.Rows[i]["sssl"].ToString() == "0")
                    {
                        dt.Rows[i]["sssl"] = "2";
                    }
                }
            }
            return Content(dt.ToJson());
        }
        public ActionResult S_Pr()
        {
            return View();
        }

        public ActionResult PRShowOne(int num, string PRName, string KeyValue)
        {
            string[] UserName = PRName.Split(',');
            string XBhtml = "";
            string[] key = KeyValue.Split(',');
            string zrhtml = "";
            for (int i = 0; i < UserName.Length; i++)
            {
                if (i == 0)
                {
                    string html = "";
                    string Hhtml = "";
                    for (int l = 0; l < 14; l++)
                    {
                        html += "<td class='xl68' style='border-left:none'><label id='t" + l + "'>" + DateTime.Now.AddDays(l).ToString("MM月dd日") + "</label></td>";
                        Hhtml += "<td class='xl68' style='border-top:none; border-left:none'>" + GetPlay(DateTime.Today.AddDays(l).DayOfWeek.ToString()) + "</td>";
                    }
                    XBhtml = "<table align='center' border='1' cellpadding='0' cellspacing='0' width='100% ' style='border-collapse:" +
"collapse; table-layout:fixed; margin-left:5px; margin-top:10px'>" +
"<tbody > <tr height = '21' width = '400' class='tbs' > <td colspan = '16' height = '21' class='xl72' width='820' style='height:45px;" +
" width:389pt;background-color:yellow' align='center'>" +
             " <strong style='color:red' > MFG两周人员排班计划 </strong ></td></tr> " +
    "    <tr height='24' style='text-align:center' id='yue0'>" +
          "  <td colspan='2' rowspan='2' height='48' class='xl66' style='height:30.0pt'>人员与班次</td>" + html + "" +
      "  </tr>" +
     "   <tr style = 'height:25px;text-align:center' id='zhow0'>" + Hhtml + "</tr>";
                }
                string Bhtml = "";
                string Zhtml = "";
                string Yhtml = "";
                string Phtml = "";
                string BTShtml = "";


                for (int f = 0; f < 14; f++)
                {
                    Bhtml += "  <td class='xl66' style='border-top:none; border-left:none;'><input id='[" + i + "].B_name" + f + "' name='B_name" + f + "" + i + "' maxlength=50 type='text' class='txt' style='width:100%; height: 25px;text-align: center;' onclick='selectName(" + f + "," + i + ")' /><label id='b" + f + "" + i + "' style='display:none'></label></td>";
                    Zhtml += "  <td class='xl66' style='border-top:none; border - left:none'><input id='[" + i + "].Z_name" + f + "' name='Z_name" + f + "" + i + "' maxlength=50 type='text' class='txt' style='width:100%; height: 25px;text-align: center; ' onclick='selectNametwo(" + f + "," + i + ")' /><label id='z" + f + "" + i + "' style='display:none'></label></td>";
                    Yhtml += "  <td class='xl66' style='border-top:none; border - left:none'><input id='[" + i + "].Y_name" + f + "' name='Y_name" + f + "" + i + "' maxlength=50 type='text' class='txt' style='width:100%; height: 25px;text-align: center; ' onclick='selectNamethree(" + f + "," + i + ")' /><label id='y" + f + "" + i + "' style='display:none'></label></td>";
                    string sqls = string.Format(@"	 select * from Base_SCJGD where id='{0}'", key[i]);
                    DataTable dt = DataFactory.Database().FindTableBySql(sqls);
                    string sql = string.Format(@"select *  from Base_MRPCL where X_id='{0}'", key[i]);
                    DataTable dt1 = DataFactory.Database().FindTableBySql(sql);

                    if (dt1.Rows.Count > 0)
                    {
                        int nums = 0;
                        for (int k = 0; k < dt1.Rows.Count; k++)
                        {
                            if (DateTime.Now.AddDays(f).ToString("MMdd") == Convert.ToDateTime(dt1.Rows[k]["X_RQ"]).ToString("MMdd"))
                            {
                                double coun = (Convert.ToInt32(dt1.Rows[k]["X_PCL"]) / Convert.ToInt32(dt.Rows[0]["S_MRPCL"]));
                                if (Convert.ToInt32(dt1.Rows[k]["X_PCL"]) > Convert.ToInt32(dt.Rows[0]["S_MRPCL"]) && Convert.ToInt32(dt1.Rows[k]["X_PCL"]) > Convert.ToInt32(dt.Rows[0]["S_MRPCL"]) * 2 && Convert.ToInt32(dt1.Rows[k]["X_PCL"]) < Convert.ToInt32(dt.Rows[0]["S_MRPCL"]) * 3)
                                {
                                    coun = 3;
                                }
                                else if (Convert.ToInt32(dt1.Rows[k]["X_PCL"]) > Convert.ToInt32(dt.Rows[0]["S_MRPCL"]) && Convert.ToInt32(dt1.Rows[k]["X_PCL"]) < Convert.ToInt32(dt.Rows[0]["S_MRPCL"]) * 2)
                                {
                                    coun = 2;
                                }

                                if (coun == 0)
                                {
                                    coun = 1;
                                }
                                Phtml += "  <td class='xl66' style='text-align:center;border-top:none; border-left:none'>" + coun + "</td>";
                                nums = 1;
                            }
                            else
                            {

                            }

                        }
                        if (nums == 0)
                        {
                            Phtml += "  <td class='xl66' style='text-align:center;border-top:none; border-left:none'></td>";
                        }
                    }
                    else
                    {
                        //Phtml += "  <td class='xl66' style='text-align:center;border-top:none; border-left:none'></td>";
                    }


                    BTShtml += "  <td class='xl66' style='text-align:center;border-top:none; border-left:none'></td>";
                    if (i == UserName.Length - 1)
                    {
                        zrhtml += "  <td class='xl66' style='text-align:center;border-top:none; border-left:none;background-color:yellow'><lable id='zs" + f + "'></lable></td>";
                    }

                }

                XBhtml += " <tr height = '28' style = 'text-align:center' id = 'pc" + i + "' > " +
                    " <td rowspan = '4' height='84' class='xl73' width='80px' style='border-top:none;width:80pt;'>" +
         "     <label id='mc" + i + "'> " + UserName[i] + "</label > " +
       "   </td>" +
     "   <td height = '28' class='xl66' style='height:21.0pt;text-align:center;border-top:none;border-left:none'>排班次数</td>" + Phtml + "" +
     " </tr>" +
         "<tr height = 28' style='text-align:center;width:100px;' id='bban" + i + "'>" +

       "  <td class='xl66' style='text-align:center;border-top:none;border-left:none'>白</td>" + Bhtml + " " +
    "  </tr>" +
    "  <tr height = '28' style='text-align:center' id='zban" + i + "'>" +
     "   <td height = '28' class='xl66' style='height:21.0pt;border-top:none;border-left:none'>中</td>" + Zhtml + "" +
     " </tr>" +
     " <tr height = '28' style='text-align:center' id='yban" + i + "'>" +
       "  <td height = '28' class='xl66' style='height:21.0pt;border-top:none;border-left: none'>夜</td>" + Yhtml + " " +
         "<tr colspan='4' height = 28' style='text-align:center;width:100px;' >" +

       "  <td class='xl66' style='text-align:center;border-top:none;border-left:none'>调试</td><td class='xl66' style='text-align:center;border-top:none;border-left:none'></td>" + BTShtml + " " +
    "  </tr>" +
    "  <tr colspan='4' height = '28' style='text-align:center' >" +
     "   <td height = '28' class='xl66' style='height:21.0pt;border-top:none;border-left:none'>保养</td><td class='xl66' style='text-align:center;border-top:none;border-left:none'></td>" + BTShtml + "" +
     " </tr> <tr colspan = '4' height = '28' style = 'text-align:center' > " +
     "   <td height = '28' class='xl66' style='height:21.0pt;border-top:none;border-left:none'>其他</td><td class='xl66' style='text-align:center;border-top:none;border-left:none'></td>" + BTShtml + "" +
     " </tr>";


            }
            XBhtml += "<tr colspan = '4' height = '28' style = 'text-align:center' > " +
"   <td height = '28' class='xl66' style='height:21.0pt;border-top:none;border-left:none;background-color:yellow'></td><td class='xl66' style='text-align:center;background-color:yellow;border-top:none;border-left:none ;background-color:yellow'><span style='color:red'>总人数</span></td>" + zrhtml + "" +
" </tr> </tbody> </table>";

            return Json(new { Bhtml = XBhtml });
        }
        public string GetPlay(string dt)
        {
            string week = "";
            //dt = DateTime.Today.DayOfWeek.ToString();
            switch (dt)
            {
                case "Monday":
                    week = "一";
                    break;
                case "Tuesday":
                    week = "二";
                    break;
                case "Wednesday":
                    week = "三";
                    break;
                case "Thursday":
                    week = "四";
                    break;
                case "Friday":
                    week = "五";
                    break;
                case "Saturday":
                    week = "六";
                    break;
                case "Sunday":
                    week = "日";
                    break;
            }
            return week;
        }
        public string[] classStr = new string[3] { "白", "中", "夜" };
        /// <summary>
        /// 保存排班数据
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="KeyValue"></param>
        /// <param name="mc"></param>
        /// <returns></returns>
        public ActionResult SubmitFormPRTo(List<SCJH_PR> entity, string KeyValue, string mc)
        {
            try
            {
                string[] keys = KeyValue.Split(',');
                string[] mcs = mc.Split(',');
                for (int i = 0; i < entity.Count; i++)
                {
                    System.Reflection.PropertyInfo[] properties = entity[i].GetType().GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
                    for (int k = 0; k < 14; k++)
                    {
                        DateTime dtDay = DateTime.Now.AddDays(k);
                        for (int n = 0; n < classStr.Length; n++)
                        {
                            PMC_SCJHPB entityOld = DataFactory.Database().FindEntityByWhere<PMC_SCJHPB>(" AND mainid='" + keys[i] + "' and workday='" + dtDay + "' and classday='" + classStr[n] + "' ");
                            if (entityOld.CreateDate == null)
                            {

                                switch (classStr[n])
                                {
                                    case "白":
                                        foreach (System.Reflection.PropertyInfo itemSon in properties)
                                        {
                                            if (itemSon.Name == "B_name" + k)
                                            {
                                                PMC_SCJHPB entityNew = new PMC_SCJHPB();
                                                entityNew.mainid = keys[i];
                                                entityNew.classday = classStr[n];
                                                entityNew.workday = dtDay;
                                                entityNew.userid = Convert.ToString(itemSon.GetValue(entity[i], null));
                                                entityNew.Create();
                                                DataFactory.Database().Insert(entityNew);
                                            }
                                        }
                                        break;
                                    case "中":
                                        foreach (System.Reflection.PropertyInfo itemSon in properties)
                                        {
                                            if (itemSon.Name == "Z_name" + k)
                                            {
                                                PMC_SCJHPB entityNew = new PMC_SCJHPB();
                                                entityNew.mainid = keys[i];
                                                entityNew.classday = classStr[n];
                                                entityNew.workday = dtDay;
                                                entityNew.userid = Convert.ToString(itemSon.GetValue(entity[i], null));
                                                entityNew.Create();
                                                DataFactory.Database().Insert(entityNew);
                                            }
                                        }
                                        break;
                                    case "夜":
                                        foreach (System.Reflection.PropertyInfo itemSon in properties)
                                        {
                                            if (itemSon.Name == "Y_name" + k)
                                            {
                                                PMC_SCJHPB entityNew = new PMC_SCJHPB();
                                                entityNew.mainid = keys[i];
                                                entityNew.classday = classStr[n];
                                                entityNew.workday = dtDay;
                                                entityNew.userid = Convert.ToString(itemSon.GetValue(entity[i], null));
                                                entityNew.Create();
                                                DataFactory.Database().Insert(entityNew);
                                            }
                                        }
                                        break;
                                    default:
                                        break;
                                }


                            }
                            else
                            {
                                //更新
                                switch (classStr[n])
                                {
                                    case "白":
                                        foreach (System.Reflection.PropertyInfo itemSon in properties)
                                        {
                                            if (itemSon.Name == "B_name" + k)
                                            {
                                                entityOld.userid = Convert.ToString(itemSon.GetValue(entity[i], null));
                                            }
                                        }
                                        break;
                                    case "中":
                                        foreach (System.Reflection.PropertyInfo itemSon in properties)
                                        {
                                            if (itemSon.Name == "Z_name" + k)
                                            {
                                                entityOld.userid = Convert.ToString(itemSon.GetValue(entity[i], null));
                                            }
                                        }
                                        break;
                                    case "夜":
                                        foreach (System.Reflection.PropertyInfo itemSon in properties)
                                        {
                                            if (itemSon.Name == "Y_name" + k)
                                            {
                                                entityOld.userid = Convert.ToString(itemSon.GetValue(entity[i], null));
                                            }
                                        }
                                        break;
                                    default:
                                        break;
                                }
                                entityOld.Modify(entityOld.id);
                                DataFactory.Database().Update(entityOld);
                            }
                        }
                    }
                }
                //string sql = string.Format("delete from SCJH_PR where Name='{0}'", mc);
                //DataFactory.Database().FindTableBySql(sql.ToString());
                //entity[i].id = Guid.NewGuid().ToString();
                //entity[i].bid = keys[i];
                //entity[i].Name = mcs[i];
                //DataFactory.Database().Insert<SCJH_PR>(entity[i]);
                return Content(new JsonMessage { Success = true, Code = "1", Message = "新增成功" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult GetJtByName(string Shift, string Devicename, string time)
        {
            string UserName = "";
            string Code = "";
            string State = "";
            if (Shift == "A")
            {
                State = "白";
            }
            if (Shift == "B")
            {
                State = "中";
            }
            if (Shift == "C")
            {
                State = "夜";
            }
            string sql = string.Format(@"select userid from PMC_SCJHPB where classday='{0}' and workday='{1}' and mainid=(select top 1 bid from SCJH_PR where Name='{2}')", State, time, Devicename);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            if (dt.Rows.Count > 0)
            {
                UserName = dt.Rows[0]["userid"].ToString();
                string sqls = string.Format("select Code from Base_User where RealName='{0}'", UserName);
                DataTable dto = DataFactory.Database().FindTableBySql(sqls.ToString());
                if (dto.Rows.Count > 0)
                {
                    Code = dto.Rows[0]["Code"].ToString();
                }
            }

            return Json(new { UserName = UserName, Code = Code });

        }


        /// <summary>
        /// 获取排班的每个设备数据
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        public ActionResult GetPMC_SCJHPBData(string KeyValue, string classday)
        {
            List<PMC_SCJHPB> list = DataFactory.Database().FindListBySql<PMC_SCJHPB>("select * from PMC_SCJHPB where mainid='" + KeyValue + "' and classday='" + classday + "' and workday >= '" + DateTime.Now.ToShortDateString() + "' ORDER BY WORKDAY ASC");
            var json = new
            {
                rows = list
            };
            return Content(json.ToJson());
        }
        /// <summary>
        /// 获取总人数
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <param name="classday"></param>
        /// <returns></returns>
        public ActionResult GetTotal(int num, string KeyValue)
        {
            string[] id = KeyValue.Split(',');
            string str = "";
            for (int i = 0; i < id.Length; i++)
            {
                if (i == 0)
                {
                    str = " and ( mainid='" + id[i] + "'";
                }
                else
                {
                    str += " or mainid='" + id[i] + "'";
                }


            }
            str += ")";
            string sql = string.Format(@" select COUNT(*) tal from PMC_SCJHPB where workday='{0}' and userid<>'&nbsp;' {1}", DateTime.Now.AddDays(num).ToString("yyyy-MM-dd"), str);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            return Json(new { total = dt.Rows[0]["tal"].ToString() });
        }
        public ActionResult SelectPRShow(string mc)
        {
            string sql = string.Format(@"select * from SCJH_PR where Name='{0}'", mc);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(dt.ToJson());
        }
        /// <summary>
        /// 发送邮件
        /// </summary>
        /// <param name="mc"></param>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public ActionResult PRExportExcel(string mc)
        {
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "Kyle.Sun@herm-archer.com" }, null, null, null, "【生产计划排人邮件】", mc.Replace("input", "lable"));
            return Content(new JsonMessage { Success = true, Code = "1", Message = "发送成功！" }.ToString());
        }

        public ActionResult ExcelImportDialog()
        {
            return View();
        }
        public ActionResult ExcelImportDialogTo()
        {
            return View();
        }

        public ActionResult ImportExelTo()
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
                    dt = ExcelToDataTableTo(Server.MapPath("~/Resource/UploadFile/ImportExcel/") + filename);
                    if (dt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (dt.Rows[i][0].ToString() != "")
                            {
                                string sql = string.Format(@" select * from Base_SCJGD where S_SO='{0}' and S_GX='{1}' and S_GXMS='{2}'", dt.Rows[i][0].ToString(), dt.Rows[i][6].ToString(), dt.Rows[i][5].ToString());
                                DataTable dt2 = DataFactory.Database().FindTableBySql(sql);
                                if (!DataHelper.IsExistRows(dt2))
                                {
                                    string deviceSql = string.Format(@"select sbbh from [10.2.50.27].myoa.dbo.T_Me_Device where DeviceDesc='{0}'", dt.Rows[i][7].ToString());
                                    DataTable deviceDt = DataFactory.Database().FindTableBySql(deviceSql);
                                    if (DataHelper.IsExistRows(deviceDt))
                                    {
                                        string insertSql = string.Format(@"insert into Base_SCJGD(id,s_so,S_cpjm,s_jhsl,s_ld,s_jgd,s_gxms,s_gx,s_sb,s_jisl,s_ywcsl,s_syjgsl,s_jt) values(NEWID(),'{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}')", dt.Rows[i][0].ToString(), dt.Rows[i][1].ToString(), dt.Rows[i][2].ToString(), dt.Rows[i][3].ToString(), dt.Rows[i][4].ToString(), dt.Rows[i][5].ToString(), dt.Rows[i][6].ToString(), dt.Rows[i][7].ToString(), dt.Rows[i][8].ToString(), dt.Rows[i][9].ToString(), dt.Rows[i][10].ToString(), deviceDt.Rows[0][0].ToString());
                                        DataFactory.Database().ExecuteBySql(new StringBuilder(insertSql));
                                    }
                                    dt2 = DataFactory.Database().FindTableBySql(sql);
                                }
                                if (dt2.Rows.Count > 0)
                                {
                                    string sqlf = string.Format(@"delete from Base_MRPCL where X_id='{0}'", dt2.Rows[0]["id"].ToString());
                                    DataFactory.Database().FindTableBySql(sqlf);
                                    int num = 50;
                                    int sun = 0;
                                    for (int k = 12; k < num; k++)
                                    {

                                        if (dt.Rows[i][k].ToString() != "")
                                        {
                                            string str = string.Format(@"insert into Base_MRPCL values('{0}','{1}','{2}','{3}','{4}')", Guid.NewGuid().ToString(), dt2.Rows[0]["id"].ToString(), "", dt.Rows[i][k].ToString(), DateTime.Now.AddDays(sun).ToString("yyyy-MM-dd"));
                                            DataFactory.Database().FindTableBySql(str);
                                        }

                                        sun++;
                                    }
                                }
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

        public static double ExecDateMinuteDiff(DateTime dateBegin, DateTime dateEnd)
        {
            TimeSpan ts1 = new TimeSpan(dateBegin.Ticks);
            TimeSpan ts2 = new TimeSpan(dateEnd.Ticks);
            TimeSpan ts3 = ts1.Subtract(ts2).Duration();
            return ts3.TotalMinutes;
        }
        public ActionResult ImportExelToA()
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
                    dt = ExcelToDataTableTo(Server.MapPath("~/Resource/UploadFile/ImportExcel/") + filename);
                    if (dt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (dt.Rows[i][0].ToString() != "")
                            {
                                string sql = string.Format(@" select *,(CONVERT(int, S_JISL)-CONVERT(int, REPLACE(S_YWCSL,'&nbsp;','0'))) sy  from Base_SCJGD where S_SO='{0}' and S_GX='{1}' and S_GXMS='{2}'", dt.Rows[i][0].ToString(), dt.Rows[i][6].ToString(), dt.Rows[i][5].ToString());

                                DataTable dt2 = DataFactory.Database().FindTableBySql(sql);
                                if (dt2.Rows.Count > 0)
                                {
                                    string sqlf = string.Format(@"delete from Base_MRPCL where X_id='{0}'", dt2.Rows[0]["id"].ToString());
                                    int SY = Convert.ToInt32(dt2.Rows[0]["sy"]);
                                    DataFactory.Database().FindTableBySql(sqlf);
                                    int num = 50;
                                    int sun = 0;
                                    int total = 0;
                                    for (int k = 12; k < num; k++)
                                    {

                                        if (dt.Rows[i][k].ToString() != "")
                                        {
                                            int coun = (int)(Convert.ToDouble(dt.Rows[i][k]) * Convert.ToDouble(dt2.Rows[0]["S_MRPCL"]));
                                            total += coun;
                                            if (SY >= total)
                                            {

                                                string str = string.Format(@"insert into Base_MRPCL values('{0}','{1}','{2}','{3}','{4}')", Guid.NewGuid().ToString(), dt2.Rows[0]["id"].ToString(), "", coun, DateTime.Now.AddDays(sun).ToString("yyyy-MM-dd"));
                                                DataFactory.Database().FindTableBySql(str);


                                            }
                                            else
                                            {
                                                int one = coun - (total - SY);
                                                string str = string.Format(@"insert into Base_MRPCL values('{0}','{1}','{2}','{3}','{4}')", Guid.NewGuid().ToString(), dt2.Rows[0]["id"].ToString(), "", one, DateTime.Now.AddDays(sun).ToString("yyyy-MM-dd"));
                                                DataFactory.Database().FindTableBySql(str);
                                            }

                                        }

                                        sun++;
                                    }
                                }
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

        public static DataTable ExcelToDataTableTo(string filename)
        {
            OleDbConnection myConn = new OleDbConnection(ConnectionString(filename));
            try
            {
                myConn.Open();
                //返回Excel的架构，包括各个sheet表的名称,类型，创建时间和修改时间等
                DataTable dtSheetName = myConn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "Table" });
                string sheetName = dtSheetName.Rows[0]["TABLE_NAME"].ToString();
                DataSet ds;
                string strCom = string.Format(" SELECT * FROM [{0}]", sheetName + "A:CA");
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

        public ActionResult OA_wl()
        {
            return View();
        }
        private const string MyOaConnStr = "server=10.2.50.27;database=MYOA;uid=sa;pwd=H@tDat3;";
        public ActionResult OA_show()
        {
            string sqlHeaders = @"SELECT a.ID,a.UserName,a.Email,a.DeptId,b.DeptName 
                FROM dbo.S_User a INNER JOIN dbo.S_Department b
                ON a.DeptId=b.ID
                WHERE a.Marks='1' AND a.State IN('1','2') AND a.IsHeader='1'";
            DateTime dat = DateTime.Now;
            int max = 0;
            while (max < 30)
            {
                dat = dat.AddDays(1);
                max++;
            }


            string word = dat.ToString("yyyy-MM-dd");
            string time = DateTime.Now.ToString("yyyy-MM-dd");
            string sqlData = @"select * from (
SELECT  dp.EDeptName , u.EUserName + ' ('+ u.UserName + ')' Name ,  dp.ID DeptId,   u.Header ,
                fp.item52 WorkNum , fp.item35 StartDay,  fp.item18 EndDay ,case when fp.item97<=8 then fp.item97 when  item97/(DATEDIFF(DAY,ITEM35,ITEM18)+1)=8 then  item97/(DATEDIFF(DAY,ITEM35,ITEM18)+1)
				else item97   end as item97 ,
				DATEDIFF(DAY, CAST(item35 AS DATE), CAST(item18 AS DATE)) + 1 AllRest , 
                CASE WHEN DATEDIFF(DAY, CAST(item35 AS DATE), GETDATE()) + 1 < 0 
                THEN 0
                ELSE DATEDIFF(DAY, CAST(item35 AS DATE), GETDATE()) + 1 
                END YetDays ,
                fp.item39 RestType , fp.ITEM82 ApprovalType
                FROM    FlowProd.dbo.ART00091374030279573_Ins fp
                INNER JOIN MYOA.dbo.S_User u ON u.WorkNum = fp.item52  AND ( u.[State] = '1'  OR u.[State] = '2' ) AND u.Marks = 1
                INNER JOIN MYOA.dbo.S_Department dp ON dp.ID = u.DeptId AND dp.Marks = 1 
                WHERE   ( ITEM82 in ('主管审批通过','人事确认通过','人事确定餐补完成')) 
                AND DATEDIFF(DAY, GETDATE(), CAST(item18 AS DATE)) >= 0 AND DATEDIFF(DAY, GETDATE(), CAST(item35 AS DATE)) <= 21 
union all
select EDeptName=(select EDeptName from MYOA.dbo.S_Department where ID=(	select DeptId from MYOA.dbo.S_User where WorkNum=ITEM113 )),item54 Name,InsID DeptId,'' Header,ITEM113 WorkNum,ITEM33 StartDay,ITEM33 EndDay,item97,'' item99,'' allrest,'外公务外出' RestType,'人事餐补确认' ApprovalType  from(
SELECT a.item54,a.InsID,a.item55,a.item33,ITEM113,item97=(CONVERT(decimal, case when a.item63='' then CONVERT(decimal, datediff(hour,'2019-12-11 '+a.item46+':'+ a.item48  ,'2019-12-11 '+a.item50+':'+ a.item52 )) else a.item63  end)) from  FlowProd.dbo.ART00191428915005800_Ins a 
  left join  FlowProd.dbo.ART00361547694259986_Ins b on a.item6=b.item86 left join  FlowProd.dbo.ART00351547692453069_Ins c on a.item6=c.item102 
   where DATEDIFF(DAY, GETDATE(), CAST(a.ITEM33 AS DATE)) >= 0 AND DATEDIFF(DAY, GETDATE(), CAST(a.item33 AS DATE)) <= 21 
   ) t
union all
select EDeptName=(select EDeptName from MYOA.dbo.S_Department where ID=(	select DeptId from MYOA.dbo.S_User where WorkNum=(select WorkNum from MYOA.dbo.S_User where FlowProd.DBO.GET_ZNSTR(Name)like UserName) )),Name,DeptId,Header,WorkNum=(select WorkNum from MYOA.dbo.S_User where FlowProd.DBO.GET_ZNSTR(Name)like UserName),StartDay,EndDay,item97,item99,allrest,RestType,ApprovalType from(

 select '' EDeptName,value1 Name,InsID DeptId,'' Header,ITEM113 WorkNum,ITEM33 StartDay,ITEM33 EndDay,item97,'' item99,'' allrest,'外公务外出' RestType,'人事餐补确认' ApprovalType  from  (
SELECT *
FROM(
    SELECT a.InsID,a.ITEM55,a.item33,a.item113,item97=(CONVERT(decimal, case when a.item63='' then CONVERT(decimal, datediff(hour,'2019-12-11 '+a.item46+':'+ a.item48  ,'2019-12-11 '+a.item50+':'+ a.item52 )) else a.item63  end)),[value] = CONVERT(xml,'<root><v>' + REPLACE(item122, ';', '</v><v>') + '</v></root>') FROM  FlowProd.dbo.ART00191428915005800_Ins a
	 left join  FlowProd.dbo.ART00361547694259986_Ins b on a.item6=b.item86 left join  FlowProd.dbo.ART00351547692453069_Ins c on a.item6=c.item102 
	 where item122!=''

)A
OUTER APPLY(
    SELECT value1 = N.v.value('.', 'varchar(100)') FROM A.[value].nodes('/root/v') N(v)
)B ) s  where DATEDIFF(DAY, GETDATE(), CAST(ITEM33 AS DATE)) >= 0 AND DATEDIFF(DAY, GETDATE(), CAST(item33 AS DATE)) <= 21  ) t
union all
   select 
   dp.EDeptName , u.EUserName + ' ('+ u.UserName + ')' Name ,  dp.ID DeptId,   u.Header ,
    ITEM2 as WorkNum, ITEM11 as  StartDay,ITEM11 as EndDay,ITEM12 as item97,
	1 as AllRest, 1 as YetDays,
	'调休' as RestType,'人事确认通过' as ApprovalType
                                            from FlowProd.dbo.ART00421513684172713ITEM57 ins
											INNER JOIN MYOA.dbo.S_User u ON u.WorkNum = ins.item2  AND ( u.[State] = '1'  OR u.[State] = '2' ) AND u.Marks = 1
                INNER JOIN MYOA.dbo.S_Department dp ON dp.ID = u.DeptId AND dp.Marks = 1 
											 where (
          SELECT State FROM FlowProd.dbo.task c
  
          where tskid = (
          select TskID from FlowProd.dbo.task b where TskID = (
  
          select top 1 TskID from FlowProd.dbo.Task_ArtIns a where ins.InsID = a.InsID order by TskID desc
          )
        ))= 'complete'  and (issf is null or  issf ='') and ITEM11!='2000-01-01' and ITEM11>='" + time.Replace('-', '/') + @"' and ITEM11<='" + word.Replace('-', '/') + @"' and item12<>0   ) t ORDER BY EDeptName,Name,StartDay";

            DataAccessManager dam = DataAccessFactory.Create(DBType.DBSqlServer, MyOaConnStr);
            DataTable restDt = dam.ExecuteQueryTable(sqlData);
            DataTable dtHeaders = dam.ExecuteQueryTable(sqlHeaders);
            DataTable excelDt = new DataTable();
            excelDt.Columns.Add("DeptName", typeof(string));
            excelDt.Columns.Add("Name", typeof(string));
            excelDt.Columns.Add("WorkNum", typeof(string));


            for (int i = 0; i < 30; i++)
            {
                excelDt.Columns.Add(i.ToString(), typeof(string));
            }

            DateTime today = DateTime.Now.Date;
            DataRow dr = excelDt.NewRow();
            dr["DeptName"] = "部门";
            dr["Name"] = "姓名";
            dr["WorkNum"] = "工号";
            for (int i = 0; i < 30; i++)
            {
                string times = today.AddDays(i).ToString("MM/dd") + "(" + CultureInfo.CurrentCulture.DateTimeFormat.GetDayName(today.AddDays(i).DayOfWeek).Substring(2, 1) + ")";

                dr[i.ToString()] = times;

            }
            excelDt.Rows.Add(dr);
            DataTable dpExDt = new DataTable();

            GetExcelTable(restDt, excelDt);
            for (int i = 0; i < excelDt.Rows.Count; i++)
            {
                for (int k = 0; k < 28; k++)
                {
                    if (excelDt.Rows[0][k].ToString().Contains("六") || excelDt.Rows[0][k].ToString().Contains("日"))
                    {
                        if (i != 0)
                        {
                            string shs = excelDt.Rows[i][k].ToString();
                            excelDt.Rows[i][k] = "--";
                        }

                    }
                }
            }
            string str = GetStrTable(excelDt);
            return Json(new { html = str });

        }
        private void GetExcelTable(DataTable restDt, DataTable excelDt)
        {
            DateTime today = DateTime.Now.Date;
            string tmpName = string.Empty;
            DataRow dr = null;
            int num = 0;
            foreach (DataRow restDr in restDt.Rows)
            {
                if (string.IsNullOrEmpty(tmpName) || !tmpName.Equals(restDr["Name"].ToString()))
                {
                    if (dr != null)
                    {
                        excelDt.Rows.Add(dr);
                    }
                    dr = excelDt.NewRow();
                    dr["DeptName"] = restDr["EDeptName"].ToString();
                    dr["Name"] = restDr["Name"].ToString();
                    dr["WorkNum"] = restDr["WorkNum"].ToString();

                    double istime = Convert.ToDouble(restDr["item97"].ToString());
                    double sum = Convert.ToDouble(restDr["item97"].ToString());

                    for (int i = 0; i < 30; i++)
                    {
                        string isname = restDr["RestType"].ToString().Substring(0, 1);


                        string text = IsRestDay(today.AddDays(i), restDr["StartDay"].ToString(), restDr["EndDay"].ToString()) ? sum.ToString() + "（" + isname + "）" : "--";
                        if (text != "--")
                        {
                            if (Convert.ToDouble(istime) > 8)
                            {
                                if ((istime - (8 * num)) >= 8)
                                {
                                    sum = 8;
                                    num++;
                                }
                                else
                                {
                                    sum = istime - (8 * num);
                                    num = 0;
                                }
                            }
                        }
                        dr[i.ToString()] = IsRestDay(today.AddDays(i), restDr["StartDay"].ToString(), restDr["EndDay"].ToString()) ? sum.ToString() + "（" + isname + "）" : "--";
                        dr[i.ToString()] = dr[i.ToString()].ToString().Replace("去", "清仓").Replace("按", "调");

                    }
                    tmpName = restDr["Name"].ToString();
                }
                else
                {
                    DateTime nsd = Convert.ToDateTime(restDr["StartDay"]);
                    int diffDays = new TimeSpan(nsd.Ticks - today.Ticks).Days;

                    for (int i = diffDays; i < 30; i++)
                    {
                        double istime = Convert.ToDouble(restDr["item97"].ToString());
                        string isname = restDr["RestType"].ToString().Substring(0, 1);
                        string oldType = dr[i.ToString()].ToString();
                        if (!oldType.Equals("--") && !string.IsNullOrEmpty(oldType))
                        {
                            dr[i.ToString()] = oldType + "," + (IsRestDay(today.AddDays(i), restDr["StartDay"].ToString(), restDr["EndDay"].ToString()) ? restDr["item97"].ToString() + "（" + isname + "）" : "--");
                        }
                        else
                        {
                            dr[i.ToString()] = IsRestDay(today.AddDays(i), restDr["StartDay"].ToString(), restDr["EndDay"].ToString()) ? restDr["item97"].ToString() + "（" + isname + "）" : "--";
                        }
                        dr[i.ToString()] = dr[i.ToString()].ToString().Replace("去", "清仓");
                    }
                }
            }
            if (dr != null)
            {
                excelDt.Rows.Add(dr);
            }
        }

        private bool IsRestDay(DateTime today, string start, string end)
        {
            bool flg = false;
            DateTime startDay = Convert.ToDateTime(start);
            DateTime endDay = Convert.ToDateTime(end);
            if (today.CompareTo(startDay) >= 0 && today.CompareTo(endDay) <= 0)
            {
                flg = true;
            }
            return flg;
        }

        private string GetStrTable(DataTable excelDt)
        {
            string tableStyle = @"style='border:1px solid black;border-collapse:collapse;'";
            string headStyle = @"style='border:1px solid black;text-align:center; background-color:#77DDFF;padding: 0 5px;font-weight: bold;'";
            string tdStyle = @"style='border:1px solid black;text-align:center;padding: 0 5px;'";
            StringBuilder strTable = new StringBuilder();
            strTable.AppendFormat("<table {0}>", tableStyle);
            DataAccessManager dam = DataAccessFactory.Create(DBType.DBSqlServer, MyOaConnStr);
            string strSql = "select ConfigurationValue from S_System_Configuration where ID='201810101105010032' or ID='201810101105010033'";
            DataTable restDt = dam.ExecuteQueryTable(strSql.ToString());
            //DateTime dtDecide = Convert.ToDateTime(strDate);
            //string strChange = dtDecide.ToString("MM/dd");
            Hashtable ht = new Hashtable();
            for (int i = 0; i < excelDt.Rows.Count; i++)
            {
                var dr = excelDt.Rows[i];
                //if (excelDt.Rows[i])
                //{
                //    continue;
                //}
                var style = tdStyle;
                if (i == 0)
                {
                    style = headStyle;
                }
                strTable.Append("<tr>");
                strTable.AppendFormat("<td {0}>{1}</td>", style, dr["DeptName"]);
                strTable.AppendFormat("<td {0}>{1}</td>", style, dr["Name"]);
                strTable.AppendFormat("<td {0}>{1}</td>", style, dr["WorkNum"]);
                int m = 1;

                for (int k = 0; k < 30; k++)
                {
                    if (m == 23)
                    {
                        break;
                    }
                    if (ht.Contains(k.ToString()))
                    {
                        continue;
                    }
                    string dsds = dr[k.ToString()].ToString();
                    string Hr = "";
                    int num = 0;
                    if (dsds.Contains("一") || dsds.Contains("二") || dsds.Contains("三") || dsds.Contains("四") || dsds.Contains("五") || dsds.Contains("六") || dsds.Contains("日"))
                    {
                        string Rat = DateTime.Now.ToString("yyyy/") + dr[k.ToString()].ToString().Substring(0, 5);
                        string time = Convert.ToDateTime(Rat).ToString("yyyy-MM-dd");
                        string sqls = string.Format(@"select * from [10.2.50.32].YZDB_LJQXTBGZS.[dbo].S_SelectionDate where HrTime = '{0}'", time);
                        DataTable rows = dam.ExecuteQueryTable(sqls);

                        if (rows.Rows.Count > 0)
                        {
                            Hr = rows.Rows[0]["State"].ToString();
                        }
                        num = rows.Rows.Count;
                    }


                    //if (!dr[k.ToString()].ToString().Contains("六") && !dr[k.ToString()].ToString().Contains("日"))
                    //{
                    if (!Hr.Contains("法定"))
                    {
                        if (!restDt.Rows[0][0].ToString().Contains(dr[k.ToString()].ToString().Split('(')[0]))
                        {
                            DateTime tvy = DateTime.Now;
                            string vyt = "2019-10-07";
                            string gyname = dr[k.ToString()].ToString();
                            if (tvy < Convert.ToDateTime(vyt))
                            {
                                if (k == 1 || k == 2 || k == 3 || k == 4 || k == 7)
                                {
                                    m++;
                                }
                                else
                                {
                                    strTable.AppendFormat("<td {0}>{1}</td>", style, dr[k.ToString()]);
                                    m++;
                                }
                            }
                            else
                            {
                                string abc = dr[k.ToString()].ToString();
                                strTable.AppendFormat("<td {0}>{1}</td>", style, dr[k.ToString()]);
                                m++;
                            }
                        }



                    }
                    else
                    {
                        if (restDt.Rows[1][0].ToString().Contains(dr[k.ToString()].ToString().Split('(')[0]))
                        {
                            string abc = dr[k.ToString()].ToString();
                            strTable.AppendFormat("<td {0}>{1}</td>", style, dr[k.ToString()]);
                            m++;
                        }
                        else
                        {
                            if (!ht.Contains(k.ToString()))
                            {
                                excelDt.Columns.Remove(k.ToString());
                                ht.Add(k.ToString(), k.ToString());
                            }
                        }
                    }
                }
                strTable.Append("</tr>");
            }
            strTable.Append(@"</table>");

            return strTable.ToString();
        }


        public ActionResult OA_showto(string taskId)
        {
            List<MFG_WCY> liQxy = DataFactory.Database().FindListBySql<MFG_WCY>("select * from MFG_WCY where datediff(day,DATEADD(MONTH,S_GHZQ,S_SCGHSJ),getdate()) =0");
            StringBuilder sb = new StringBuilder();
            if (liQxy.Count > 0)
            {

                sb.Append("<table style=\"border:purple 4;border-style:dashed double;width:100%\">");
                sb.Append("<tr><td colspan='6' style='color:red'>您好，以下设备保养记录，请更换后进入系统进行更换记录登记！</td></tr>");
                sb.Append("<tr style='background-color:#94E61A'>");
                sb.Append("<td style='border:1 solid;'>设备名称</td>");
                sb.Append("<td style='border:1 solid;'>设备编号</td>");
                sb.Append("<td style='border:1 solid;'>设备型号</td>");
                sb.Append("<td style='border:1 solid;'>上次更换时间</td>");
                sb.Append("<td style='border:1 solid;'>更换周期</td>");
                sb.Append("<td style='border:1 solid;'>保养级别</td>");
                sb.Append("</tr>");
                for (int i = 0; i < liQxy.Count; i++)
                {
                    DateTime bcghsj = Convert.ToDateTime(liQxy[i].S_SCGHSJ).AddMonths((Int32)liQxy[i].S_GHZQ);
                    sb.Append("<tr>");
                    sb.Append("<td>" + liQxy[i].S_SBMC + "</td>");
                    sb.Append("<td>" + liQxy[i].S_SBBH + "</td>");
                    sb.Append("<td>" + liQxy[i].S_SBXH + "</td>");
                    sb.Append("<td>" + liQxy[i].S_SCGHSJ + "</td>");
                    sb.Append("<td>" + liQxy[i].S_GHZQ + "</td>");
                    if (liQxy[i].S_GHL == "2")
                    {
                        sb.Append("<td>二级保养</td>");
                    }
                    else if (liQxy[i].S_GHL == "3")
                    {
                        sb.Append("<td>三级保养</td>");
                    }
                    else
                    {
                        sb.Append("<td></td>");
                    }

                    sb.Append("</tr>");
                }
                sb.Append("</table>");

            }
            return Json(new { html = sb.ToString() });
        }

        public ActionResult qx_index()
        {
            return View();
        }
        /// <summary>
        /// 导出班次
        /// </summary>
        /// <param name="dateWork"></param>
        public void ExcelNewTo(string dateWork)
        {
            IDatabase database = DataFactory.Database();
            dynamic jsonObject = new JObject();
            jsonObject.rows = new JArray() as dynamic;
            dynamic row = new JObject();
            string filename = "生产班次" + DateTime.Now.ToString("yyyy年MM月dd日") + ".xls";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
            string name = "生产班次" + DateTime.Now.ToString("yyyy年MM月dd日");
            string sal = "";
            DataSet set = new DataSet();
            //if (saleOrd != "" && saleOrd != null)
            //{
            //    sal = " and S_SB like '%" + saleOrd + "%' ";
            //}
            StringBuilder strSql = new StringBuilder();
            strSql.AppendFormat(@"  select *,isnull(csoun,0) coun,case when  isnull((s_jisl-csoun)-REPLACE(S_YWCSL,'&nbsp;','0'),0)<0 then 0 else isnull((s_jisl-csoun)-REPLACE(S_YWCSL,'&nbsp;','0'),0) end  counto from (
 select *,(select sum( convert(int,X_PCL))  from Base_MRPCL where X_id=a.id and CONVERT(datetime,X_RQ)>= CONVERT(varchar(10),GETDATE(),120)) csoun,case when S_dscz=0 then '是' else  '否' end ds from Base_SCJGD a where 1=1 {0}  ) t
     order by S_CPJM,S_GX desc ", sal);
            DataTable dt = database.FindTableBySql(strSql.ToString());
            if (dt.Rows.Count > 0)
            {
                for (int l = 0; l < 60; l++)
                {
                    di1.Add(new int[] { 0, 12 + l }, DateTime.Now.AddDays(l).ToString("MMdd"));
                }
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    di1.Add(new int[] { 1 + i, 0 }, dt.Rows[i]["s_so"].ToString());
                    di1.Add(new int[] { 1 + i, 1 }, dt.Rows[i]["s_cpjm"].ToString());
                    di1.Add(new int[] { 1 + i, 2 }, dt.Rows[i]["s_jhsl"].ToString());
                    di1.Add(new int[] { 1 + i, 3 }, dt.Rows[i]["s_ld"].ToString());
                    di1.Add(new int[] { 1 + i, 4 }, dt.Rows[i]["s_jgd"].ToString());
                    di1.Add(new int[] { 1 + i, 5 }, dt.Rows[i]["s_gxms"].ToString());
                    di1.Add(new int[] { 1 + i, 6 }, dt.Rows[i]["s_gx"].ToString());
                    di1.Add(new int[] { 1 + i, 7 }, dt.Rows[i]["s_sb"].ToString());
                    di1.Add(new int[] { 1 + i, 8 }, dt.Rows[i]["s_jisl"].ToString());
                    di1.Add(new int[] { 1 + i, 9 }, dt.Rows[i]["s_ywcsl"].ToString());
                    di1.Add(new int[] { 1 + i, 10 }, dt.Rows[i]["coun"].ToString());
                    di1.Add(new int[] { 1 + i, 11 }, dt.Rows[i]["counto"].ToString());
                    for (int j = 0; j < 60; j++)
                    {
                        string times = DateTime.Now.AddDays(j).ToString("yyyy-MM-dd");
                        string timess = DateTime.Now.AddDays(j).ToString("MMdd");
                        DataTable dt1 = database.FindTableBySql(" select *  from Base_MRPCL where X_id='" + dt.Rows[i]["id"].ToString() + "'");

                        if (dt1.Rows.Count > 0)
                        {
                            for (int k = 0; k < dt1.Rows.Count; k++)
                            {
                                if (timess == Convert.ToDateTime(dt1.Rows[k]["X_RQ"]).ToString("MMdd"))
                                {
                                    double coun = (Convert.ToInt32(dt1.Rows[k]["X_PCL"]) / Convert.ToInt32(dt.Rows[i]["S_MRPCL"]));
                                    if (Convert.ToInt32(dt1.Rows[k]["X_PCL"]) > Convert.ToInt32(dt.Rows[i]["S_MRPCL"]) && Convert.ToInt32(dt1.Rows[k]["X_PCL"]) > Convert.ToInt32(dt.Rows[i]["S_MRPCL"]) * 2 && Convert.ToInt32(dt1.Rows[k]["X_PCL"]) < Convert.ToInt32(dt.Rows[i]["S_MRPCL"]) * 3)
                                    {
                                        coun = 3;
                                    }
                                    else if (Convert.ToInt32(dt1.Rows[k]["X_PCL"]) > Convert.ToInt32(dt.Rows[i]["S_MRPCL"]) && Convert.ToInt32(dt1.Rows[k]["X_PCL"]) < Convert.ToInt32(dt.Rows[i]["S_MRPCL"]) * 2)
                                    {
                                        coun = 2;
                                    }

                                    if (coun == 0)
                                    {
                                        coun = 1;
                                    }
                                    di1.Add(new int[] { 1 + i, 12 + j }, coun.ToString());

                                }
                                else
                                {
                                }

                            }
                        }
                        else
                        {
                        }
                    }
                }
            }

            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\生产班次.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", di1, null);
            //filename = Server.UrlDecode("Proforma Invoice-" + fhEntity.FhDh + ".xls");//返回客户端文件名称
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }

        public void DCExcel(string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            dynamic jsonObject = new JObject();
            jsonObject.rows = new JArray() as dynamic;
            dynamic row = new JObject();
            string filename = "量产订单" + DateTime.Now.ToString("yyyy年MM月dd日") + ".xls";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
            string name = "量产订单" + DateTime.Now.ToString("yyyy年MM月dd日");
            string sql = string.Format(@" select * from Base_SCJGD where id='{0}'", KeyValue);
            DataTable dt = database.FindTableBySql(sql.ToString());
            if (dt.Rows.Count > 0)
            {
                di1.Add(new int[] { 2, 0 }, dt.Rows[0]["S_JGD"].ToString());
                di1.Add(new int[] { 2, 1 }, dt.Rows[0]["S_CPJM"].ToString());
                di1.Add(new int[] { 2, 2 }, dt.Rows[0]["S_JHSL"].ToString());
                //di1.Add(new int[] { 2, 3 }, dt.Rows[0]["S_JGD"].ToString());
                //di1.Add(new int[] { 2, 4 }, dt.Rows[0]["S_JGD"].ToString());
                di1.Add(new int[] { 2, 5 }, dt.Rows[0]["S_JHSL"].ToString());
                di1.Add(new int[] { 2, 6 }, dt.Rows[0]["S_YWCSL"].ToString());
            }


            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\量产订单.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", di1, null);
            //filename = Server.UrlDecode("Proforma Invoice-" + fhEntity.FhDh + ".xls");//返回客户端文件名称
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }

        #region WIP相关方法


        public ActionResult WIPInOrOut()
        {

            return View();
        }


        public ActionResult WIPInOrOutGet(string cpxh, string jgdh, string keywords, JqGridParam jqgridparam)
        {
            try
            {
                PMC_WIP生产计划Bll bll = new PMC_WIP生产计划Bll();
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetJsonList(cpxh, jgdh, keywords, ref jqgridparam);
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
        public ActionResult WIPInOrOutGetWIP(string cpxh, string jgdh, string keywords, JqGridParam jqgridparam)
        {
            try
            {
                PMC_WIP生产计划Bll bll = new PMC_WIP生产计划Bll();
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetJsonListWIP(cpxh, jgdh, keywords, ref jqgridparam);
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

        public ActionResult GBWIPInOrOutGetWIP(string cpxh, string jgdh, string keywords, JqGridParam jqgridparam)
        {
            try
            {
                PMC_WIP生产计划Bll bll = new PMC_WIP生产计划Bll();
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GBGetJsonListWIP(cpxh, jgdh, keywords, ref jqgridparam);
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


        public ActionResult KDGBWIPInOrOutGetWIP(string cpxh, string jgdh, string keywords, JqGridParam jqgridparam)
        {
            try
            {
                PMC_WIP生产计划Bll bll = new PMC_WIP生产计划Bll();
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.KDGBGetJsonListWIP(cpxh, jgdh, keywords, ref jqgridparam);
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

        public ActionResult CrkMxIndex()
        {
            return View();
        }

        public ActionResult WIPInOrOutChildrenGet(string keywords)
        {
            string sql = string.Format(@"		select *,颜色 as ys from (
		select a.*,(select top 1 devicedesc from [10.2.50.27].myoa.dbo.T_Me_Device b where a.设备编号=b.sbbh and a.设备编号 <>''  ) devicedesc  from PMC_WIP进出登记记录 a
		union all 
    select 登记记录ID,生产计划ID,登记时间,登记类型,-登记数量 as 进出数量, 经手人,备注,'','生产库位','生产中物料','','','','','','','','','','','','','','','' from [dbo].[物料_问题物料登记记录]
	)  t  where 生产计划ID = '{0}'
order by  登记时间 desc", keywords);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);

            dynamic jsonObject = new JObject();
            jsonObject.rows = new JArray() as dynamic;
            dynamic row = new JObject();

            if (dt != null)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    row = new JObject();
                    row.Add("登记记录ID", dt.Rows[i]["登记记录ID"].ToString());
                    row.Add("生产计划ID", dt.Rows[i]["生产计划ID"].ToString());
                    row.Add("班次", dt.Rows[i]["班次"].ToString());
                    row.Add("登记时间", Convert.ToDateTime(dt.Rows[i]["登记时间"]).ToString("yyyy-MM-dd HH:mm"));
                    row.Add("WIP流水号", dt.Rows[i]["WIP流水号"].ToString());
                    row.Add("料盘号", dt.Rows[i]["料盘号"].ToString());
                    row.Add("登记类型", dt.Rows[i]["登记类型"].ToString());
                    row.Add("进出数量", Convert.ToInt32(dt.Rows[i]["进出数量"]));
                    row.Add("经手人", dt.Rows[i]["经手人"].ToString());
                    row.Add("备注", dt.Rows[i]["备注"] != DBNull.Value ? dt.Rows[i]["备注"].ToString() : "");
                    row.Add("是否已生成工序流转卡", dt.Rows[i]["是否已生成工序流转卡"] != DBNull.Value ? dt.Rows[i]["是否已生成工序流转卡"].ToString() : "");
                    row.Add("开始", dt.Rows[i]["开始"].ToString());
                    row.Add("暂停", dt.Rows[i]["暂停"].ToString());
                    row.Add("物料类型", dt.Rows[i]["物料类型"] != DBNull.Value ? dt.Rows[i]["物料类型"].ToString() : "");
                    row.Add("库位类型", dt.Rows[i]["库位类型"] != DBNull.Value ? dt.Rows[i]["库位类型"].ToString() : "");
                    row.Add("devicedesc", dt.Rows[i]["devicedesc"] != DBNull.Value ? dt.Rows[i]["devicedesc"].ToString() : "");
                    row.Add("尾盘", dt.Rows[i]["尾盘"].ToString());
                    row.Add("modifydate", dt.Rows[i]["modifydate"].ToString());
                    row.Add("modifyusername", dt.Rows[i]["modifyusername"].ToString());
                    row.Add("批次号", dt.Rows[i]["批次号"].ToString());
                    row.Add("颜色", dt.Rows[i]["颜色"].ToString());
                    row.Add("ys", dt.Rows[i]["ys"].ToString());
                    jsonObject.rows.Add(row);
                }
                return Content(jsonObject.ToString());
            }
            return null;

        }

        public ActionResult ShowWIPAffairIn()
        {
            return View();
        }

        public ActionResult WIPAsync()
        {


            try
            {


                int IsOk = 0;
                string Message = "无最新的数据，无需同步！";
                string sql = @"select id as 生产计划ID,(select distinct producttype from OA_PMCSCPG t where tt.S_CPJM = t.Partnumber  ) as 产品类型, S_CPJM as 产品型号, S_JGD as 工单号, S_GX as 工序, S_JISL as 工单总量,S_JHSCRQ as 计划日期 from Base_SCJGD tt
where S_GX = 4 and id not in (select 生产计划ID from PMC_WIP生产计划)
order by S_JHSCRQ desc";
                DataTable dt = DataFactory.Database().FindTableBySql(sql);
                if (DataHelper.IsExistRows(dt))
                {
                    PMC_WIP生产计划 model = null;
                    foreach (DataRow dr in dt.Rows)
                    {
                        model = new PMC_WIP生产计划();
                        model.生产计划ID = dr["生产计划ID"].ToString();
                        model.产品类型 = dr["产品类型ID"].ToString();
                        model.产品型号 = dr["产品型号"].ToString();
                        model.工单号 = dr["工单号"].ToString();
                        model.工序 = Convert.ToInt32(dr["工序"]);
                        model.工单总量 = Convert.ToInt32(dr["工单总量"]);
                        model.计划日期 = Convert.ToDateTime(dr["计划日期"]);
                        IsOk += DataFactory.Database().Insert<PMC_WIP生产计划>(model);
                    }
                    Message = "同步成功，数量：" + IsOk + "条！";
                }

                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {

                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }



        }

        public ActionResult SubmitFormWIP(PMC_WIP进出登记记录 entity, string KeyValue, string gx)
        {

            if (KeyValue == "")
            {
                string mmCardWords = Request["CardWords"].ToString();
                int mmLength = mmCardWords.Length / 8;
                for (int i = 0; i < mmLength; i++)
                {
                    string mmCardWord = mmCardWords.Substring(i * 8, 8);
                    string mmSQL = "select RealName from Base_User where ControlCode = '" + mmCardWord + "'";
                    DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
                    if (DataHelper.IsExistRows(mmDT))
                    {
                        string mmUserName = mmDT.Rows[0]["RealName"].ToString();
                        entity.经手人 += mmUserName;
                        if (i < mmLength - 1)
                        {
                            entity.经手人 += ",";
                        }
                    }
                }
            }
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    PMC_WIP进出登记记录 Oldentity = DataFactory.Database().FindEntity<PMC_WIP进出登记记录>(KeyValue);//获取没更新之前实体对象
                    entity.登记记录ID = KeyValue;
                    entity.ModifyDate = DateTime.Now.ToString();
                    entity.ModifyUserName = LeaRun.Utilities.ManageProvider.Provider.Current().UserName;
                    entity.开始 = Oldentity.开始;
                    entity.暂停 = Oldentity.暂停;
                    IsOk = DataFactory.Database().Update<PMC_WIP进出登记记录>(entity);
                }
                else
                {
                    entity.Create();
                    if (gx == "4")
                    {
                        if (entity.批次号 == "&nbsp;" || entity.批次号 == "" || entity.批次号 == null)
                        {
                            return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：OP04批次号不能为空！" }.ToString());
                        }
                    }

                    IsOk = DataFactory.Database().Insert<PMC_WIP进出登记记录>(entity);

                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult MSCCZJTZD()
        {
            return View();
        }

        public ActionResult SetFormMainWip(string KeyValue)
        {

            PMC_WIP生产计划 entity = DataFactory.Database().FindEntity<PMC_WIP生产计划>(KeyValue);

            string strJson = entity.ToJson();
            return Content(strJson);
        }
        public ActionResult MSCCZJTTo()
        {
            return View();
        }
        /// <summary>
        /// 表单赋值
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public ActionResult SetFormWIP(string KeyValue)
        {
            PMC_WIP进出登记记录 entity = DataFactory.Database().FindEntity<PMC_WIP进出登记记录>(KeyValue);

            string strJson = entity.ToJson();
            return Content(strJson);
        }



        public ActionResult SetFormWIPF(string KeyValue)
        {
            PMC_WIP生产计划 entity = DataFactory.Database().FindEntity<PMC_WIP生产计划>(KeyValue);

            string strJson = entity.ToJson();
            return Content(strJson);
        }
        public ActionResult SetFormWIPFTo(string KeyValue)
        {

            string sql = string.Format(@" select 产品型号,工单号,工序,isnull( (select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID),0) as 结存
from PMC_WIP生产计划 t where 1=1  and 工单号='{0}' order by 工序 ", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            SelGDJSBG(dt.Rows[0]["工单号"].ToString());
            string strJson = dt.ToJson();
            return Content(strJson);
        }


        public ActionResult DeleteMainWIP(string KeyValue)
        {
            try
            {
                if (ManageProvider.Provider.Current().UserName == "季枫" || ManageProvider.Provider.Current().UserName == "王怀东" || ManageProvider.Provider.Current().UserName == "超级管理员")
                {
                    string sql = string.Format(@"delete from PMC_WIP生产计划 where 生产计划ID='{0}'", KeyValue);
                    string mmSQL_删除子表 = string.Format(@"delete from PMC_WIP进出登记记录 where 生产计划ID='{0}'", KeyValue);
                    DataFactory.Database().FindTableBySql(mmSQL_删除子表);
                    DataFactory.Database().FindTableBySql(sql);

                    return Content(new JsonMessage { Success = true, Code = "1", Message = "删除成功！" }.ToString());
                }
                else
                {

                    return Content(new JsonMessage { Success = false, Code = "-1", Message = "删除失败、您没有权限删除！" }.ToString());
                }

            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult DeleteWIP(string KeyValue)
        {
            try
            {
                string[] id = KeyValue.Split(',');
                for (int i = 0; i < id.Length; i++)
                {
                    string sql = string.Format(@"delete from PMC_WIP进出登记记录 where 登记记录ID = '{0}'", id[i]);
                    DataFactory.Database().FindTableBySql(sql);
                }


                return Content(new JsonMessage { Success = true, Code = "1", Message = "删除成功！" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }


        public ActionResult WIPAdd()
        {
            return View();
        }
        public ActionResult UpdateWIPCloseData(PMC_WIP生产计划 entity, string KeyValue)
        {
            try
            {
                string Message = KeyValue == "" ? "无数据可操作。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    TimerTasks ss = new TimerTasks();
                    PMC_WIP生产计划 Oldentity = DataFactory.Database().FindEntity<PMC_WIP生产计划>(KeyValue);//获取没更新之前实体对象
                    string updateSql = string.Format("update PMC_WIP生产计划 set 是否关闭='{0}',关闭备注='{1}',关闭时间='{2}' where 工单号='{3}'", entity.是否关闭, entity.关闭备注, DateTime.Now, Oldentity.工单号);
                    DataFactory.Database().ExecuteBySql(new StringBuilder(updateSql));
                    if (entity.是否关闭 == "是")
                    {
                        string sqls = string.Format(@"insert into MFG_SCLHJD values ('" + Oldentity.工单号 + "',0,'" + DateTime.Now.ToString("yyyy-MM-dd") + "')");
                        DataFactory.Database().FindTableBySql(sqls);
                    }
                }
                return Content(new JsonMessage { Success = true, Code = "1", Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }





        public void SelGDJSBG(string gdh)
        {
            string html = "";
            string 路径1 = "";
            bool b_是否有值 = true;

            #region SQL
            TimerTasks mmtk = new TimerTasks();
            string mmSQL = mmtk.SqlmmDt(gdh);
            #endregion
            DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
            if (mmDT.Rows.Count <= 0)
            {
                b_是否有值 = false;
            }
            int sum = 500;

            #region  代制待发数据处理

            Dictionary<string, List<string>> s_代制总数据 = new Dictionary<string, List<string>>();
            Dictionary<string, List<string>> s_代发总数据 = new Dictionary<string, List<string>>();
            Dictionary<string, List<string>> s_在制总数据 = new Dictionary<string, List<string>>();

            Dictionary<string, List<string>> s_设备总数居 = new Dictionary<string, List<string>>();

            DataTable dt_当前班次工单号 = fun_today();
            Dictionary<string, string> s_库位A = new Dictionary<string, string>();
            Dictionary<string, string> s_上架 = new Dictionary<string, string>();
            string s_51 = "";
            if (b_是否有值 == true)
            {
                // Thread.Sleep(1000);
                DataTable dt_在制 = getMake(mmDT.Rows[0]["工单号"].ToString());
                foreach (DataRow dr in dt_在制.Rows)
                {
                    if (dr["WIP库位A结存"].ToString() == "")
                    {
                        dr["WIP库位A结存"] = 0;
                    }
                    if (dr["WIP库位B结存"].ToString() == "")
                    {
                        dr["WIP库位B结存"] = 0;
                    }
                    double sxss = double.Parse(dr["WIP库位A结存"].ToString()) + double.Parse(dr["WIP库位B结存"].ToString());
                    if (!s_库位A.ContainsKey(dr["工序"].ToString()))
                    {
                        s_库位A.Add(dr["工序"].ToString(), sxss.ToString());
                        s_上架.Add(dr["工序"].ToString(), dr["生产库位结存"].ToString());
                    }


                    if (dr["工序"].ToString() == "50")
                    {
                        if (dr["入库汇总"].ToString() != "")
                        {
                            if (dr["出库汇总"].ToString() == "")
                            {
                                dr["出库汇总"] = "0";
                            }

                            int xx = System.Math.Abs(int.Parse(dr["出库汇总"].ToString()));
                            s_51 = xx.ToString();
                        }
                        else
                        {
                            s_51 = "0";
                        }
                    }
                }


                string[] nums = { "4", "5", "10", "20", "30", "40", "50" };
                //string[] nums = { "10", "20", "30"};
                double s_所有数量 = 0;

                for (int i = 1; i < nums.Length; i++)
                {
                    string sqlWhere = "";

                    sqlWhere += string.Format("工序='{0}'", nums[i].ToString());
                    DataRow[] dr_在制 = dt_在制.Select(sqlWhere);
                    if (dr_在制.Length > 0)
                    {
                        s_所有数量 = double.Parse(dr_在制[0]["在制数量"].ToString());
                    }

                    double do_代制 = 0;
                    double do_代发 = 0;

                    DataTable d_代发 = new DataTable();
                    double t_差 = 0;
                    List<string> s_代制数据 = new List<string>();
                    List<string> s_代发数据 = new List<string>();
                    List<string> s_在制数量 = new List<string>();
                    List<string> s_设备名称 = new List<string>();
                    DataRow[] dr_工单号 = dt_当前班次工单号.Select(string.Format("Processingnumber='{0}' and Processname='{1}' ", gdh, nums[i]));
                    double 盘数 = fun_整(s_所有数量 / Convert.ToInt32(mmDT.Rows[0]["每盘数量"]));

                    string qsl = string.Format(@"select 每盘数量 from PMC_WIP生产计划 where 工单号='{0}' and 产品型号='{1}'  and 工序='4'", gdh, mmDT.Rows[0]["产品型号"].ToString());
                    DataTable tdt = DataFactory.Database().FindTableBySql(qsl);
                    if (tdt.Rows.Count > 0)
                    {
                        sum = Convert.ToInt32(tdt.Rows[0]["每盘数量"]);
                    }
                    if (dr_工单号.Length > 0)
                    {
                        for (int k = 0; k < dr_工单号.Length; k++)
                        {
                            DataRow dr = dr_工单号[k];
                            s_设备名称.Add(dr["Devicename"].ToString());
                            string s_代发 = string.Format(@" 
                            select count(*) from MFG_ProductInfo
                            where jobNum in (select ControlCode from OA_PMCSCPG  where id='{5}') and 
                            dateTime>=
                            (select top 1 a.登记时间 from PMC_WIP进出登记记录 a left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID where 产品型号='{1}' and 工序='{4}' and a.登记类型='出' order by a.登记时间 desc)  
                            ", DateTime.Now.ToShortDateString(), mmDT.Rows[0]["产品型号"].ToString(), gdh, nums[i].ToString(), nums[i - 1].ToString(), dr["id"].ToString());
                            d_代发 = DataFactory.Database().FindTableBySql(s_代发);
                            do_代发 = double.Parse(d_代发.Rows[0][0].ToString());

                            #region 在制数量判断

                            string sql = string.Format("select  top 1 * from MFG_ProductInfo  where   jobNum='{0}'    order by  dateTime desc", dr["Controlcode"].ToString());
                            DataTable dt_new = DataFactory.Database().FindTableBySql(sql);
                            int zZhi = 0;
                            if (dt_new.Rows.Count > 0)
                            {
                                t_差 = timespan(DateTime.Parse(dt_new.Rows[0]["dateTime"].ToString()));
                                if (t_差 <= 20 && t_差 > 0)
                                {
                                    if (dr["Devicename"].ToString() == "五轴（巨浪）")
                                    {
                                        s_在制数量.Add("2");
                                        zZhi = 2;
                                    }
                                    else
                                    {
                                        s_在制数量.Add("1");
                                        zZhi = 1;
                                    }
                                }
                                else if (t_差 < 0)
                                {
                                    s_在制数量.Add("0");
                                }
                            }
                            else
                            {
                                s_在制数量.Add("0");
                            }
                            #endregion
                            #region


                            if (dr_在制.Length > 0)
                            {
                                //if (true)
                                //{

                                //}
                                int i_工单数量 = dr_工单号.Length;

                                if (dr_在制[0]["在制数量"].ToString() == "0")
                                {
                                    do_代制 = 0;
                                    do_代发 = 0;
                                    s_代制数据.Add(do_代制.ToString());

                                }
                                else if (i_工单数量 == 1)
                                {
                                    do_代制 = double.Parse(dr_在制[0]["在制数量"].ToString()) - do_代发 - zZhi;
                                    s_代制数据.Add(do_代制.ToString());
                                }
                                else if (i_工单数量 > 1)//工单数=整数 且不唯一
                                {
                                    //if (代发_一次==true)
                                    //{



                                    if (盘数 > i_工单数量)
                                    {
                                        if (k < 盘数)
                                        {
                                            if (nums[i].ToString() == "5")
                                            {
                                                do_代制 = sum - do_代发 - zZhi;
                                                s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                            }
                                            else
                                            {
                                                do_代制 = Convert.ToInt32(mmDT.Rows[0]["每盘数量"]) - do_代发 - zZhi;
                                                s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                            }

                                        }
                                        else if (k == 盘数)
                                        {
                                            do_代制 = s_所有数量 - do_代发 - zZhi;
                                        }
                                    }
                                    else if (盘数 == i_工单数量)
                                    {
                                        if (k + 1 < 盘数)
                                        {
                                            if (nums[i].ToString() == "5")
                                            {
                                                do_代制 = sum - do_代发 - zZhi;
                                                s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                            }
                                            else
                                            {
                                                do_代制 = Convert.ToInt32(mmDT.Rows[0]["每盘数量"]) - do_代发 - zZhi;
                                                s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                            }

                                        }
                                        else if (k + 1 == 盘数)
                                        {
                                            do_代制 = s_所有数量 - do_代发 - zZhi;
                                        }
                                    }
                                    else if (盘数 < i_工单数量)
                                    {
                                        if (k + 1 <= 盘数)
                                        {
                                            if (nums[i].ToString() == "5")
                                            {

                                                do_代制 = sum - do_代发 - zZhi;
                                                s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                            }
                                            else
                                            {
                                                do_代制 = Convert.ToInt32(mmDT.Rows[0]["每盘数量"]) - do_代发 - zZhi;
                                                s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                            }

                                        }
                                        else if (k + 1 > 盘数)
                                        {
                                            do_代制 = 0 - do_代发 - zZhi;
                                        }
                                    }
                                    s_代制数据.Add(do_代制.ToString());
                                }
                                else
                                {
                                    do_代制 = double.Parse(dr_在制[0]["在制数量"].ToString()) - do_代发;
                                    s_代制数据.Add(do_代制.ToString());
                                }
                                s_代发数据.Add(do_代发.ToString());
                            }
                            #endregion

                        }

                    }
                    #region
                    else
                    {
                        string s_代发 = string.Format(@" 
select count(*) from MFG_ProductInfo
where jobNum in (select ControlCode from OA_PMCSCPG where Datework='{0}' and Shift='A' and Partnumber='{1}' and Processingnumber='{2}'
and Processname='{3}' and Machineplatform <> 'CC-07-051') and 
dateTime>=
(select top 1 a.登记时间 from PMC_WIP进出登记记录 a left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID where 产品型号='{1}' and 工序='{4}' and a.登记类型='出' order by a.登记时间 desc)  
", DateTime.Now.ToShortDateString(), mmDT.Rows[0]["产品型号"].ToString(), gdh, nums[i].ToString(), nums[i - 1].ToString());
                        d_代发 = DataFactory.Database().FindTableBySql(s_代发);

                        if (dr_在制.Length > 0)
                        {
                            do_代发 = double.Parse(d_代发.Rows[0][0].ToString());
                            if (dr_在制[0]["在制数量"].ToString() == "0")
                            {
                                do_代制 = 0;
                                do_代发 = 0;
                            }
                            else
                            {
                                do_代制 = double.Parse(dr_在制[0]["在制数量"].ToString()) - do_代发;
                            }
                            do_代制 = double.Parse(do_代制.ToString());
                            do_代发 = double.Parse(do_代发.ToString());


                            s_代制数据.Add(do_代制.ToString());
                            s_代发数据.Add(do_代发.ToString());
                        }
                    }

                    #endregion

                    s_设备总数居.Add(nums[i].ToString(), s_设备名称);
                    s_代制总数据.Add(nums[i].ToString(), s_代制数据);
                    s_代发总数据.Add(nums[i].ToString(), s_代发数据);
                    s_在制总数据.Add(nums[i].ToString(), s_在制数量);
                }
            }
            #endregion
            Dictionary<int[], string> stringDic = new Dictionary<int[], string>();
            Dictionary<int[], string> intDic = new Dictionary<int[], string>();
            string CWsql = string.Format(@"select * from PMC_WIP生产计划 where 工单号='{0}'", mmDT.Rows[0]["工单号"].ToString());
            DataTable CWdt = DataFactory.Database().FindTableBySql(CWsql);

            if (mmDT.Rows[0]["产品类型"].ToString() == "CW" || mmDT.Rows[0]["产品类型"].ToString() == "ZJCW")
            {
                #region CW代码
                if (b_是否有值 == true)
                {
                    #region  代制待发数据处理
                    Dictionary<int[], Dictionary<string, string>> diAll = new Dictionary<int[], Dictionary<string, string>>();
                    SBBHSZ(mmDT.Rows[0]["产品型号"].ToString(), gdh);
                    string sqls1 = string.Format(" select * from Base_量产订单设备GY");

                    DataTable dtg = DataFactory.Database().FindTableBySql(sqls1);
                    string sqlZz = "";

                    for (int l = 0; l < dtg.Rows.Count; l++)
                    {
                        List<string> s_代制数据 = new List<string>();
                        List<string> s_代发数据 = new List<string>();
                        List<string> s_在制数量 = new List<string>();
                        List<string> s_设备名称 = new List<string>();
                        bool types = true;
                        if (CWdt.Rows[0]["产品类型"].ToString() == "SWA")
                        {
                            if (dtg.Rows[l]["gx"].ToString() == "50")
                            {
                                types = false;
                            }

                        }
                        if (types && (dtg.Rows[l]["gx"].ToString() == "4" || dtg.Rows[l]["gx"].ToString() == "5" || dtg.Rows[l]["gx"].ToString() == "50" || dtg.Rows[l]["gx"].ToString() == "10"))
                        {
                            string gxs = dtg.Rows[l]["gx"].ToString();
                            if (dtg.Rows[l]["gx"].ToString() == "50")
                            {
                                gxs = "40";
                            }
                            if (CWdt.Rows[0]["产品类型"].ToString() == "SWA")
                            {


                                if (dtg.Rows[l]["gx"].ToString() == "10")
                                {
                                    gxs = "5";
                                }
                            }
                            else
                            {
                                if (dtg.Rows[l]["gx"].ToString() == "5")
                                {
                                    gxs = "4";
                                }
                            }

                            sqlZz = string.Format(@"select -mpsl-(  select  isnull( sum(进出数量),0) from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}'   and 工序='{3}' and 工单号='{1}'  and 登记类型='出' 
  ) - isnull( (select SUM(登记数量) from 物料_问题物料登记记录 a
 left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID  where 产品型号='{0}'   and 工序='{2}' and 工单号='{1}' and a.生产计划ID=b.生产计划ID  and a.登记类型 in( '调试','可疑','不合格')   ),0)   sl from (
 select isnull( sum(进出数量),0) as mpsl from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}' and 登记类型 in ('入','交班') and 工序='{2}' and 工单号='{1}'
 ) t ", mmDT.Rows[0]["产品型号"].ToString(), gdh, dtg.Rows[l]["gx"].ToString(), gxs);
                        }
                        else
                        {
                            TimerTasks tim = new TimerTasks();
                            string dqgx = dtg.Rows[l]["gx"].ToString();
                            string qzgx = "";
                            qzgx = tim.LxBind(dqgx, qzgx, mmDT.Rows[0]["工单号"].ToString());

                            sqlZz = string.Format(@"  select isnull( -mpsl- (  select  isnull( sum(进出数量),0) from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}'   and 工序='{1}' and 工单号='{2}'  and 登记类型='出' and 设备编号='{3}'
  )-(select  top 1 (isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '调试' and 设备名称='{3}'),0)+isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '可疑'  and 设备名称='{3}'),0)+isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '不合格' and 设备名称='{3}'),0)) as zzz
from PMC_WIP生产计划 t where 1=1  and 工单号 ='{2}' and 工序='{4}' ),0)+( select isnull( sum(CONVERT(int, xhl)),0) from PMC_核数库存 where jgd='{2}' and gx='{4}' and sbbh='{3}')  sl  from (
 select isnull(sum(进出数量),0) as mpsl from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}' and 登记类型 in ('入','交班') and 工序='{4}' and 工单号='{2}' and 设备编号='{3}'
 ) t ", mmDT.Rows[0]["产品型号"].ToString(), qzgx, gdh, dtg.Rows[l]["sbbh"].ToString(), dqgx);

                        }

                        DataTable dtZzz = DataFactory.Database().FindTableBySql(sqlZz);//总在制
                        int dzsl = 0;
                        if (DataHelper.IsExistRows(dtZzz))
                        {
                            dzsl = Convert.ToInt32(dtZzz.Rows[0]["sl"]);//待制数量
                        }

                        string sqlzzs = string.Format(@"	select isnull(zz,0) zz from OA_PMCSCPG  WHERE  Partnumber='{0}' and Processingnumber='{1}' and Processname='{2}' and Machineplatform='{3}' and   Datework='{4}'", mmDT.Rows[0]["产品型号"].ToString(), gdh, dtg.Rows[l]["gx"].ToString(), dtg.Rows[l]["sbbh"].ToString(), DateTime.Now.ToString("yyyy-MM-dd"));  //找当前设备当前班次当前工序加工单件码是否存在派工单然后取主轴数据即在制数据
                        DataTable dtzzs = DataFactory.Database().FindTableBySql(sqlzzs);
                        int zzsl = 0;//在制数量---主轴数
                        if (DataHelper.IsExistRows(dtzzs))
                        {
                            zzsl = Convert.ToInt32(dtzzs.Rows[0]["zz"]);
                        }

                        //寻找当前有开门关门多少次，依据最后一盘出来的时间领料时间
                        string sqlDF = string.Format(@"select count(*) num from MFG_ProductInfo
  where jobNum =(
  select devicenumber from [10.2.50.27].myoa.dbo.t_me_device where sbbh='1WZ-03-046') and  dateTime>=
  (select top 1 a.登记时间 from PMC_WIP进出登记记录 a left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID where b.工单号='{0}'
  and 产品型号='{1}' and 设备编号='{2}' and 工序='{3}' and a.登记类型='出' order by a.登记时间 desc )
                            ", gdh, mmDT.Rows[0]["产品型号"].ToString(), dtg.Rows[l]["sbbh"].ToString(), dtg.Rows[l]["gx"].ToString());
                        int dfsl = 0;
                        DataTable dtdf = DataFactory.Database().FindTableBySql(sqlDF);
                        dfsl = Convert.ToInt32(dtdf.Rows[0]["num"]);//待发数量
                        if (CWdt.Rows[0]["产品类型"].ToString() == "SWA")
                        {
                            if (true)
                            {

                                dzsl = dzsl - zzsl - dfsl;//得到待制数量
                                if ((dzsl + zzsl + dfsl) != 0)
                                {
                                    stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, "OP" + dtg.Rows[l]["gx"].ToString());//工序
                                    stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[l]["Yzb"]), Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, dtg.Rows[l]["sbmc"].ToString());//设备名称
                                    stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[l]["Yzb"]) + 1, Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, dzsl.ToString());//待制
                                    stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[l]["Yzb"]) + 2, +Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, zzsl.ToString());//在制
                                    stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[l]["Yzb"]) + 3, Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, dfsl.ToString());//待发
                                }
                                else
                                {
                                    stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, "OP" + dtg.Rows[l]["gx"].ToString());//工序
                                    stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[l]["Yzb"]), Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, dtg.Rows[l]["sbmc"].ToString());//设备名称
                                    stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[l]["Yzb"]) + 1, Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, "0");//待制
                                    stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[l]["Yzb"]) + 2, +Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, "0");//在制
                                    stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[l]["Yzb"]) + 3, Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, "0");//待发
                                }
                            }
                            else
                            {
                                //stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, "OP" + dtg.Rows[l]["gx"].ToString());//工序
                                //stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[l]["Yzb"]), Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, dtg.Rows[l]["sbmc"].ToString());//设备名称
                            }
                        }
                        else
                        {
                            if (dtg.Rows[l]["gx"].ToString() != "50")
                            {
                                dzsl = dzsl - zzsl - dfsl;//得到待制数量
                            }
                            if (dtg.Rows[l]["gx"].ToString() != "4" && dtg.Rows[l]["gx"].ToString() != "50")
                            {
                                if ((dzsl + zzsl + dfsl) != 0)
                                {
                                    stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, "OP" + dtg.Rows[l]["gx"].ToString());//工序
                                    stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[l]["Yzb"]), Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, dtg.Rows[l]["sbmc"].ToString());//设备名称
                                    stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[l]["Yzb"]) + 1, Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, dzsl.ToString());//待制
                                    stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[l]["Yzb"]) + 2, +Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, zzsl.ToString());//在制
                                    stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[l]["Yzb"]) + 3, Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, dfsl.ToString());//待发
                                }
                                else
                                {
                                    stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, "OP" + dtg.Rows[l]["gx"].ToString());//工序
                                    stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[l]["Yzb"]), Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, dtg.Rows[l]["sbmc"].ToString());//设备名称
                                    stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[l]["Yzb"]) + 1, Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, "0");//待制
                                    stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[l]["Yzb"]) + 2, +Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, "0");//在制
                                    stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[l]["Yzb"]) + 3, Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, "0");//待发
                                }
                            }
                            else
                            {
                                stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, "OP" + dtg.Rows[l]["gx"].ToString());//工序
                                stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[l]["Yzb"]), Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, dtg.Rows[l]["sbmc"].ToString());//设备名称
                            }
                        }

                    }

                    #endregion
                }


                int dz5 = 0;
                int dz20 = 0;
                int dz30 = 0;
                int dz40 = 0;
                int dz50 = 0;
                if (b_是否有值 == true)
                {
                    #region 左侧部分
                    stringDic.Add(new int[] { 2, 1 }, gdh);//工单号	
                                                           //stringDic.Add(new int[] { 0, 4 }, DateTime.Now.ToString("HH:mm"));//时间	
                    stringDic.Add(new int[] { 3, 1 }, mmDT.Rows[0]["产品型号"].ToString());//产品 P/C	
                    string oasql = string.Format(@"select  *  from PMC_旧库存 where itemnum='{0}'", mmDT.Rows[0]["产品型号"].ToString());
                    DataTable oadt = DataFactory.Database().FindTableBySql(oasql);
                  
                    TimerTasks ks = new TimerTasks();
                    string jkcsql = string.Format(@"  select jlsl from PMC_ProductionGreenLight where SaleNum='{0}'", gdh);
                    DataTable jkcdt = DataFactory.Database().FindTableBySql(jkcsql);

                    stringDic.Add(new int[] { 7, 8 }, ks.WIP旧库存(mmDT.Rows[0]["产品型号"].ToString(), gdh).ToString());
                    int xqlTemp = Convert.ToInt32(jkcdt.Rows[0]["jlsl"]) - ks.WIP旧库存(mmDT.Rows[0]["产品型号"].ToString(), gdh);
                    if (xqlTemp < 0)
                    {
                        stringDic.Add(new int[] { 4, 2 }, "0");//订单量（个）	
                    }
                    else
                    {
                        stringDic.Add(new int[] { 4, 2 }, xqlTemp.ToString());//订单量（个）	
                    }
                   
                    stringDic.Add(new int[] { 2, 14 }, mmDT.Rows[0]["待出货"] != DBNull.Value ? mmDT.Rows[0]["待出货"].ToString() : "0");//OP04 待发（个）	

                    stringDic.Add(new int[] { 86, 0 }, mmDT.Rows[0]["累积出货台账"] != DBNull.Value ? mmDT.Rows[0]["累积出货台账"].ToString() : "0");//OP04 累积出货台账（个）	

                    string gxsql = string.Format(@"select (select sum(进出数量) from PMC_WIP进出登记记录 a where (经手人 not like '%孙少凯%' or 经手人 is null) and a.生产计划id=b.生产计划id  and 登记类型='入') sl,* from PMC_WIP生产计划 b where 工单号='{0}' and (工序='4'or 工序='5')  order by 工序 asc", gdh);
                    DataTable gxdt = DataFactory.Database().FindTableBySql(gxsql);

                    stringDic.Add(new int[] { 3, 14 }, gxdt.Rows[0]["sl"] != DBNull.Value ? gxdt.Rows[0]["sl"].ToString() : "0");//OP04 累积出货台账（个）	
                    stringDic.Add(new int[] { 4, 5 }, mmDT.Rows[0]["切割棒料"].ToString());
                    stringDic.Add(new int[] { 2, 5 }, mmDT.Rows[0]["耗损率"].ToString());
                    string sqlsss = string.Format(@"select * from PMC_WIP生产计划 where 产品型号='{0}' and 工单号='{1}' ", mmDT.Rows[0]["产品型号"].ToString(), gdh);
                    DataTable sts = DataFactory.Database().FindTableBySql(sqlsss);
                    stringDic.Add(new int[] { 3, 8 }, sts.Rows[0]["每盘数量"].ToString());
                    #endregion

                    #region WIP旧库存
                    string hssql = string.Format(@"select isnull(( select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='4')
,0) p4,isnull(( select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='5')
,0) p5,isnull( (select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='20')
,0) p20,isnull(( select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='30')
,0) p30,isnull( (select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='40')
,0) p40,isnull( (select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='50')
,0) p50 
	  ", gdh);
                    DataTable hsdts = DataFactory.Database().FindTableBySql(hssql);

                    stringDic.Add(new int[] { 7, 1 }, hsdts.Rows[0]["p4"].ToString());
                    stringDic.Add(new int[] { 7, 2 }, hsdts.Rows[0]["p5"].ToString());
                    stringDic.Add(new int[] { 7, 4 }, hsdts.Rows[0]["p20"].ToString());
                    stringDic.Add(new int[] { 7, 5 }, hsdts.Rows[0]["p30"].ToString());
                    stringDic.Add(new int[] { 7, 6 }, hsdts.Rows[0]["p40"].ToString());
                    stringDic.Add(new int[] { 7, 7 }, hsdts.Rows[0]["p50"].ToString());
                    #endregion

                    #region 库位WIP仓储量 - OP04~51（个）
                    if (s_库位A.ContainsKey("4"))
                    {
                        string row = "";
                        s_库位A.TryGetValue("4", out row);
                        if (row == "")
                        {
                            row = "0";
                        }

                        stringDic.Add(new int[] { 88, 0 }, row);
                    }
                    else
                    {
                        string row = "0";
                        stringDic.Add(new int[] { 88, 0 }, row);
                    }
                    if (s_库位A.ContainsKey("5"))
                    {
                        string row = "";
                        s_库位A.TryGetValue("5", out row);
                        if (row == "")
                        {
                            row = "0";
                        }
                        stringDic.Add(new int[] { 89, 0 }, row);
                    }
                    else
                    {
                        string row = "0";
                        stringDic.Add(new int[] { 89, 0 }, row);
                    }

                    if (s_库位A.ContainsKey("10"))
                    {
                        string row = "";
                        s_库位A.TryGetValue("10", out row);
                        if (row == "")
                        {
                            row = "0";
                        }
                        stringDic.Add(new int[] { 90, 0 }, row);
                    }
                    else
                    {
                        string row = "0";
                        stringDic.Add(new int[] { 90, 0 }, row);
                    }
                    if (s_库位A.ContainsKey("20"))
                    {
                        string row = "";
                        s_库位A.TryGetValue("20", out row);
                        if (row == "")
                        {
                            row = "0";
                        }
                        stringDic.Add(new int[] { 91, 0 }, row);
                    }
                    else
                    {
                        string row = "0";
                        stringDic.Add(new int[] { 91, 0 }, row);
                    }


                    if (s_库位A.ContainsKey("30"))
                    {
                        string row = "";
                        s_库位A.TryGetValue("30", out row);
                        if (row == "")
                        {
                            row = "0";
                        }
                        stringDic.Add(new int[] { 92, 0 }, row);
                    }
                    else
                    {
                        string row = "0";
                        stringDic.Add(new int[] { 92, 0 }, row);
                    }

                    if (s_库位A.ContainsKey("40"))
                    {
                        string row = "";
                        s_库位A.TryGetValue("40", out row);
                        if (row == "")
                        {
                            row = "0";
                        }
                        stringDic.Add(new int[] { 93, 0 }, row);
                    }
                    else
                    {
                        string row = "0";
                        stringDic.Add(new int[] { 93, 0 }, row);
                    }
                    if (s_51 == "")
                    {
                        s_51 = "0";//已出货（个）	
                    }
                    // stringDic.Add(new int[] { 29, 1 }, s_51);
                    #endregion
                    if (CWdt.Rows[0]["产品类型"].ToString() == "SWA")
                    {
                        stringDic.Add(new int[] { 88, 0 }, mmDT.Rows[0]["WIP仓储量OP05"].ToString());
                        stringDic.Add(new int[] { 89, 0 }, mmDT.Rows[0]["WIP仓储量OP10"].ToString());
                        stringDic.Add(new int[] { 90, 0 }, mmDT.Rows[0]["WIP仓储量OP20"].ToString());
                        //stringDic.Add(new int[] { 91, 0 }, mmDT.Rows[0]["WIP仓储量OP50"].ToString());
                        stringDic.Add(new int[] { 92, 0 }, mmDT.Rows[0]["WIP仓储量OP60"].ToString());
                        stringDic.Add(new int[] { 29, 1 }, mmDT.Rows[0]["WIP仓储量OP70"].ToString());
                    }
                    else
                    {
                        stringDic.Add(new int[] { 87, 0 }, mmDT.Rows[0]["WIP仓储量OP04"].ToString());
                        stringDic.Add(new int[] { 88, 0 }, mmDT.Rows[0]["WIP仓储量OP05"].ToString());
                        stringDic.Add(new int[] { 89, 0 }, mmDT.Rows[0]["WIP仓储量OP10"].ToString());
                        stringDic.Add(new int[] { 90, 0 }, mmDT.Rows[0]["WIP仓储量OP20"].ToString());
                        stringDic.Add(new int[] { 91, 0 }, mmDT.Rows[0]["WIP仓储量OP30"].ToString());
                        stringDic.Add(new int[] { 92, 0 }, mmDT.Rows[0]["WIP仓储量OP40"].ToString());
                        stringDic.Add(new int[] { 29, 1 }, mmDT.Rows[0]["WIP仓储量OP50"].ToString());
                    }
                    #region  上架

                    stringDic.Add(new int[] { 14, 1 }, mmDT.Rows[0]["新上架OP05"] != DBNull.Value ? mmDT.Rows[0]["新上架OP05"].ToString() : "0");
                    stringDic.Add(new int[] { 14, 2 }, mmDT.Rows[0]["新上架OP10"] != DBNull.Value ? mmDT.Rows[0]["新上架OP10"].ToString() : "0");
                    stringDic.Add(new int[] { 14, 3 }, mmDT.Rows[0]["新上架OP20"] != DBNull.Value ? mmDT.Rows[0]["新上架OP20"].ToString() : "0");
                    stringDic.Add(new int[] { 14, 4 }, mmDT.Rows[0]["新上架OP30"] != DBNull.Value ? mmDT.Rows[0]["新上架OP30"].ToString() : "0");
                    stringDic.Add(new int[] { 14, 5 }, mmDT.Rows[0]["新上架OP40"] != DBNull.Value ? mmDT.Rows[0]["新上架OP40"].ToString() : "0");
                    stringDic.Add(new int[] { 14, 6 }, mmDT.Rows[0]["新上架OP50"] != DBNull.Value ? mmDT.Rows[0]["新上架OP50"].ToString() : "0");
                    #endregion

                    #region 调试
                    SBBHSZ(mmDT.Rows[0]["产品型号"].ToString(), gdh);
                    string ssql = string.Format(@"	select isnull( zb,99) zb,isnull( sum(zs),0)   zs from(
	select (select top 1 xzb from Base_量产订单设备GY where sbbh=设备名称) zb,登记数量 zs  from 物料_问题物料登记记录 a
	left join PMC_WIP生产计划 b on a.生产计划ID= b.生产计划ID  where b.工单号='{0}'and 登记类型='调试' ) t group by zb", gdh);
                    DataTable sls = DataFactory.Database().FindTableBySql(ssql);
                    if (sls.Rows.Count > 0)
                    {
                        for (int i = 0; i < sls.Rows.Count; i++)
                        {
                            stringDic.Add(new int[] { 15, Convert.ToInt32(sls.Rows[i]["zb"]) }, sls.Rows[i]["zs"].ToString());
                        }
                    }
                    dz5 += Convert.ToInt32(mmDT.Rows[0]["调试OP05"] != DBNull.Value ? mmDT.Rows[0]["调试OP05"].ToString() : "0");
                    dz20 += Convert.ToInt32(mmDT.Rows[0]["调试OP20"] != DBNull.Value ? mmDT.Rows[0]["调试OP20"].ToString() : "0");
                    dz30 += Convert.ToInt32(mmDT.Rows[0]["调试OP30"] != DBNull.Value ? mmDT.Rows[0]["调试OP30"].ToString() : "0");
                    dz40 += Convert.ToInt32(mmDT.Rows[0]["调试OP40"] != DBNull.Value ? mmDT.Rows[0]["调试OP40"].ToString() : "0");

                    #endregion

                    #region 可疑
                    SBBHSZ(mmDT.Rows[0]["产品型号"].ToString(), gdh);
                    ssql = string.Format(@"	select isnull( zb,99) zb,isnull( sum(zs),0)   zs from(
	select (select top 1 xzb from Base_量产订单设备GY where sbbh=设备名称) zb,登记数量 zs  from 物料_问题物料登记记录 a
	left join PMC_WIP生产计划 b on a.生产计划ID= b.生产计划ID  where b.工单号='{0}'and 登记类型='可疑' ) t group by zb", gdh);
                    sls = DataFactory.Database().FindTableBySql(ssql);
                    if (sls.Rows.Count > 0)
                    {
                        for (int i = 0; i < sls.Rows.Count; i++)
                        {
                            stringDic.Add(new int[] { 16, Convert.ToInt32(sls.Rows[i]["zb"]) }, sls.Rows[i]["zs"].ToString());
                        }
                    }
                    dz5 += Convert.ToInt32(mmDT.Rows[0]["可疑OP05"] != DBNull.Value ? mmDT.Rows[0]["可疑OP05"].ToString() : "0");
                    dz20 += Convert.ToInt32(mmDT.Rows[0]["可疑OP20"] != DBNull.Value ? mmDT.Rows[0]["可疑OP20"].ToString() : "0");
                    dz30 += Convert.ToInt32(mmDT.Rows[0]["可疑OP30"] != DBNull.Value ? mmDT.Rows[0]["可疑OP30"].ToString() : "0");
                    dz40 += Convert.ToInt32(mmDT.Rows[0]["可疑OP40"] != DBNull.Value ? mmDT.Rows[0]["可疑OP40"].ToString() : "0");
                    #endregion

                    #region 不合格
                    SBBHSZ(mmDT.Rows[0]["产品型号"].ToString(), gdh);
                    ssql = string.Format(@"	select isnull( zb,99) zb,isnull( sum(zs),0)   zs from(
	select (select top 1 xzb from Base_量产订单设备GY where sbbh=设备名称) zb,登记数量 zs  from 物料_问题物料登记记录 a
	left join PMC_WIP生产计划 b on a.生产计划ID= b.生产计划ID  where b.工单号='{0}'and 登记类型='不合格' ) t group by zb", gdh);
                    sls = DataFactory.Database().FindTableBySql(ssql);
                    if (sls.Rows.Count > 0)
                    {
                        for (int i = 0; i < sls.Rows.Count; i++)
                        {
                            stringDic.Add(new int[] { 17, Convert.ToInt32(sls.Rows[i]["zb"]) }, sls.Rows[i]["zs"].ToString());
                        }
                    }
                    dz5 += Convert.ToInt32(mmDT.Rows[0]["不合格OP05"] != DBNull.Value ? mmDT.Rows[0]["不合格OP05"].ToString() : "0");
                    dz20 += Convert.ToInt32(mmDT.Rows[0]["不合格OP20"] != DBNull.Value ? mmDT.Rows[0]["不合格OP20"].ToString() : "0");
                    dz30 += Convert.ToInt32(mmDT.Rows[0]["不合格OP30"] != DBNull.Value ? mmDT.Rows[0]["不合格OP30"].ToString() : "0");
                    dz40 += Convert.ToInt32(mmDT.Rows[0]["不合格OP40"] != DBNull.Value ? mmDT.Rows[0]["不合格OP40"].ToString() : "0");
                    dz50 += Convert.ToInt32(mmDT.Rows[0]["不合格OP50"] != DBNull.Value ? mmDT.Rows[0]["不合格OP50"].ToString() : "0");
                }
                #endregion
                #endregion
            }
            else
            {
                //SWA
                if (b_是否有值 == true)
                {
                    #region SWA代码
                    #region  代制待发数据处理
                    Dictionary<int[], Dictionary<string, string>> diAll = new Dictionary<int[], Dictionary<string, string>>();
                    SBBHSZ(mmDT.Rows[0]["产品型号"].ToString(), gdh);
                    string sqls1 = string.Format(" select * from Base_量产订单设备GY");

                    DataTable dtg = DataFactory.Database().FindTableBySql(sqls1);
                    string sqlZz = "";

                    for (int l = 0; l < dtg.Rows.Count; l++)
                    {
                        List<string> s_代制数据 = new List<string>();
                        List<string> s_代发数据 = new List<string>();
                        List<string> s_在制数量 = new List<string>();
                        List<string> s_设备名称 = new List<string>();
                      
                        if (CWdt.Rows[0]["产品类型"].ToString() == "SWA")
                        {
                            if (dtg.Rows[l]["gx"].ToString() == "50")
                            {
                                
                            }

                        }
                        if (dtg.Rows[l]["gx"].ToString() == "4" || dtg.Rows[l]["gx"].ToString() == "5" || dtg.Rows[l]["gx"].ToString() == "70" || dtg.Rows[l]["gx"].ToString() == "10")
                        {
                            string gxs = dtg.Rows[l]["gx"].ToString();
                            if (dtg.Rows[l]["gx"].ToString() == "70")
                            {
                                gxs = "60";
                            }
                            //if (dtg.Rows[l]["gx"].ToString() == "10")
                            //{
                            //    gxs = "4";
                            //}
                            if (dtg.Rows[l]["gx"].ToString() == "10")
                            {
                                gxs = "5";
                            }

                            sqlZz = string.Format(@"select -mpsl-(  select  isnull( sum(进出数量),0) from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}'   and 工序='{3}' and 工单号='{1}'  and 登记类型='出' 
  ) - isnull( (select SUM(登记数量) from 物料_问题物料登记记录 a
 left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID  where 产品型号='{0}'   and 工序='{2}' and 工单号='{1}' and a.生产计划ID=b.生产计划ID  and a.登记类型 in( '调试','可疑','不合格')   ),0)   sl from (
 select isnull( sum(进出数量),0) as mpsl from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}' and 登记类型 in ('入','交班') and 工序='{2}' and 工单号='{1}'
 ) t ", mmDT.Rows[0]["产品型号"].ToString(), gdh, dtg.Rows[l]["gx"].ToString(), gxs);
                        }
                        else
                        {
                            TimerTasks tim = new TimerTasks();
                            string dqgx = dtg.Rows[l]["gx"].ToString();
                            string qzgx = "";
                            qzgx = tim.LxBind(dqgx, qzgx, mmDT.Rows[0]["工单号"].ToString());

                            sqlZz = string.Format(@"  select isnull( -mpsl- (  select  isnull( sum(进出数量),0) from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}'   and 工序='{1}' and 工单号='{2}'  and 登记类型='出' and 设备编号='{3}'
  )-(select  top 1 (isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '调试' and 设备名称='{3}'),0)+isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '可疑'  and 设备名称='{3}'),0)+isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '不合格' and 设备名称='{3}'),0)) as zzz
from PMC_WIP生产计划 t where 1=1  and 工单号 ='{2}' and 工序='{4}' ),0)+( select isnull( sum(CONVERT(int, xhl)),0) from PMC_核数库存 where jgd='{2}' and gx='{4}' and sbbh='{3}')  sl  from (
 select isnull(sum(进出数量),0) as mpsl from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}' and 登记类型 in ('入','交班') and 工序='{4}' and 工单号='{2}' and 设备编号='{3}'
 ) t ", mmDT.Rows[0]["产品型号"].ToString(), qzgx, gdh, dtg.Rows[l]["sbbh"].ToString(), dqgx);

                        }

                        DataTable dtZzz = DataFactory.Database().FindTableBySql(sqlZz);//总在制
                        int dzsl = 0;
                        if (DataHelper.IsExistRows(dtZzz))
                        {
                            dzsl = Convert.ToInt32(dtZzz.Rows[0]["sl"]);//待制数量
                        }

                        string sqlzzs = string.Format(@"	select isnull(zz,0) zz from OA_PMCSCPG  WHERE  Partnumber='{0}' and Processingnumber='{1}' and Processname='{2}' and Machineplatform='{3}' and   Datework='{4}'", mmDT.Rows[0]["产品型号"].ToString(), gdh, dtg.Rows[l]["gx"].ToString(), dtg.Rows[l]["sbbh"].ToString(), DateTime.Now.ToString("yyyy-MM-dd"));  //找当前设备当前班次当前工序加工单件码是否存在派工单然后取主轴数据即在制数据
                        DataTable dtzzs = DataFactory.Database().FindTableBySql(sqlzzs);
                        int zzsl = 0;//在制数量---主轴数
                        if (DataHelper.IsExistRows(dtzzs))
                        {
                            zzsl = Convert.ToInt32(dtzzs.Rows[0]["zz"]);
                        }

                        //寻找当前有开门关门多少次，依据最后一盘出来的时间领料时间
                        string sqlDF = string.Format(@"select count(*) num from MFG_ProductInfo
  where jobNum =(
  select devicenumber from [10.2.50.27].myoa.dbo.t_me_device where sbbh='1WZ-03-046') and  dateTime>=
  (select top 1 a.登记时间 from PMC_WIP进出登记记录 a left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID where b.工单号='{0}'
  and 产品型号='{1}' and 设备编号='{2}' and 工序='{3}' and a.登记类型='出' order by a.登记时间 desc )
                            ", gdh, mmDT.Rows[0]["产品型号"].ToString(), dtg.Rows[l]["sbbh"].ToString(), dtg.Rows[l]["gx"].ToString());
                        int dfsl = 0;
                        DataTable dtdf = DataFactory.Database().FindTableBySql(sqlDF);
                        dfsl = Convert.ToInt32(dtdf.Rows[0]["num"]);//待发数量

                        dzsl = dzsl - zzsl - dfsl;//得到待制数量

                        //if (dtg.Rows[l]["gx"].ToString() != "5")
                        //{
                            //if ((dzsl + zzsl + dfsl) != 0)
                            //{
                            //    stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, "OP" + dtg.Rows[l]["gx"].ToString());//工序
                            //    stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[l]["Yzb"]), Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, dtg.Rows[l]["sbmc"].ToString());//设备名称
                            //    stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[l]["Yzb"]) + 1, Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, dzsl.ToString());//待制
                            //    stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[l]["Yzb"]) + 2, +Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, zzsl.ToString());//在制
                            //    stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[l]["Yzb"]) + 3, Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, dfsl.ToString());//待发
                            //}
                            //else
                            //{
                                stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, "OP" + dtg.Rows[l]["gx"].ToString());//工序
                                stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[l]["Yzb"]), Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, dtg.Rows[l]["sbmc"].ToString());//设备名称
                                stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[l]["Yzb"]) + 1, Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, "0");//待制
                                stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[l]["Yzb"]) + 2, +Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, "0");//在制
                                stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[l]["Yzb"]) + 3, Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, "0");//待发
                            //}
                        //}
                        //else
                        //{
                        //    stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, "OP" + dtg.Rows[l]["gx"].ToString());//工序
                        //    stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[l]["Yzb"]), Convert.ToInt32(dtg.Rows[l]["Xzb"]) }, dtg.Rows[l]["sbmc"].ToString());//设备名称
                        //}

                        #endregion
                    }


                    int dz5 = 0;
                    int dz10 = 0;
                    int dz20 = 0;
                    int dz30 = 0;
                    int dz40 = 0;
                    int dz50 = 0;
                    int dz60 = 0;
                    int dz70 = 0;
                    if (b_是否有值 == true)
                    {
                        #region 左侧部分
                        stringDic.Add(new int[] { 2, 1 }, gdh);//工单号	
                                                               //stringDic.Add(new int[] { 0, 4 }, DateTime.Now.ToString("HH:mm"));//时间	
                        stringDic.Add(new int[] { 3, 1 }, mmDT.Rows[0]["产品型号"].ToString());//产品 P/C	
                        string oasql = string.Format(@"select  *  from PMC_旧库存 where itemnum='{0}'", mmDT.Rows[0]["产品型号"].ToString());
                        DataTable oadt = DataFactory.Database().FindTableBySql(oasql);
                        //if (oadt.Rows.Count > 0)
                        //{
                        //    int oasum = Convert.ToInt32(oadt.Rows[0]["待交货"].ToString().Split('.')[0]);
                        //    stringDic.Add(new int[] { 4, 2 }, oasum.ToString());
                        //}
                        //else
                        //{
                        //    stringDic.Add(new int[] { 4, 2 }, mmDT.Rows[0]["订单量"].ToString());//订单量（个）	
                        //}
                        //stringDic.Add(new int[] { 4, 2 }, mmDT.Rows[0]["订单量"].ToString());//订单量（个）	
                        TimerTasks ks = new TimerTasks();
                        string jkcsql = string.Format(@"  select jlsl from PMC_ProductionGreenLight where SaleNum='{0}'", gdh);
                        DataTable jkcdt = DataFactory.Database().FindTableBySql(jkcsql);
                        stringDic.Add(new int[] { 7, 8 }, ks.WIP旧库存(mmDT.Rows[0]["产品型号"].ToString(), gdh).ToString());
                        int xqlTemp = Convert.ToInt32(jkcdt.Rows[0]["jlsl"]) - ks.WIP旧库存(mmDT.Rows[0]["产品型号"].ToString(), gdh);
                        if (xqlTemp < 0)
                        {
                            stringDic.Add(new int[] { 4, 2 }, "0");//订单量（个）	
                        }
                        else
                        {
                            stringDic.Add(new int[] { 4, 2 }, xqlTemp.ToString());//订单量（个）	
                        }
                       
                        stringDic.Add(new int[] { 2, 14 }, mmDT.Rows[0]["待出货"] != DBNull.Value ? mmDT.Rows[0]["待出货"].ToString() : "0");//OP04 待发（个）	

                        stringDic.Add(new int[] { 86, 0 }, mmDT.Rows[0]["累积出货台账"] != DBNull.Value ? mmDT.Rows[0]["累积出货台账"].ToString() : "0");//OP04 累积出货台账（个）	

                        string gxsql = string.Format(@"select (select sum(进出数量) from PMC_WIP进出登记记录 a where (经手人 not like '%孙少凯%' or 经手人 is null) and a.生产计划id=b.生产计划id  and 登记类型='入') sl,* from PMC_WIP生产计划 b where 工单号='{0}' and (工序='4'or 工序='5')  order by 工序 asc", gdh);
                        DataTable gxdt = DataFactory.Database().FindTableBySql(gxsql);

                        stringDic.Add(new int[] { 3, 15 }, gxdt.Rows[0]["sl"] != DBNull.Value ? gxdt.Rows[0]["sl"].ToString() : "0");//OP04 累积出货台账（个）	
                        stringDic.Add(new int[] { 4, 5 }, mmDT.Rows[0]["切割棒料"].ToString());
                        stringDic.Add(new int[] { 2, 5 }, mmDT.Rows[0]["耗损率"].ToString());
                        string sqlsss = string.Format(@"select * from PMC_WIP生产计划 where 产品型号='{0}' and 工单号='{1}' ", mmDT.Rows[0]["产品型号"].ToString(), gdh);
                        DataTable sts = DataFactory.Database().FindTableBySql(sqlsss);
                        stringDic.Add(new int[] { 3, 8 }, sts.Rows[0]["每盘数量"].ToString());
                        #endregion

                        #region WIP旧库存
                        string hssql = string.Format(@"select isnull(( select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='4')
,0) p4,isnull(( select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='5')
,0) p5,isnull( (select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='10')
,0) p10,isnull( (select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='20')
,0) p20,isnull(( select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='30')
,0) p30,isnull( (select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='40')
,0) p40,isnull( (select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='50')
,0) p50,isnull( (select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='60')
,0) p60 
	  ", gdh);
                        DataTable hsdts = DataFactory.Database().FindTableBySql(hssql);

                        stringDic.Add(new int[] { 7, 1 }, hsdts.Rows[0]["p4"].ToString());
                        stringDic.Add(new int[] { 7, 2 }, hsdts.Rows[0]["p5"].ToString());
                        stringDic.Add(new int[] { 7, 3 }, hsdts.Rows[0]["p10"].ToString());
                        stringDic.Add(new int[] { 7, 4 }, hsdts.Rows[0]["p20"].ToString());
                        stringDic.Add(new int[] { 7, 5 }, hsdts.Rows[0]["p30"].ToString());
                        stringDic.Add(new int[] { 7, 6 }, hsdts.Rows[0]["p40"].ToString());
                        stringDic.Add(new int[] { 7, 7 }, hsdts.Rows[0]["p50"].ToString());
                        stringDic.Add(new int[] { 7, 8 }, hsdts.Rows[0]["p60"].ToString());
                        #endregion

                        #region 库位WIP仓储量 - OP04~51（个）
                        if (s_库位A.ContainsKey("4"))
                        {
                            string row = "";
                            s_库位A.TryGetValue("4", out row);
                            if (row == "")
                            {
                                row = "0";
                            }

                            stringDic.Add(new int[] { 88, 0 }, row);
                        }
                        else
                        {
                            string row = "0";
                            stringDic.Add(new int[] { 88, 0 }, row);
                        }
                        if (s_库位A.ContainsKey("5"))
                        {
                            string row = "";
                            s_库位A.TryGetValue("5", out row);
                            if (row == "")
                            {
                                row = "0";
                            }
                            stringDic.Add(new int[] { 89, 0 }, row);
                        }
                        else
                        {
                            string row = "0";
                            stringDic.Add(new int[] { 89, 0 }, row);
                        }

                        if (s_库位A.ContainsKey("10"))
                        {
                            string row = "";
                            s_库位A.TryGetValue("10", out row);
                            if (row == "")
                            {
                                row = "0";
                            }
                            stringDic.Add(new int[] { 90, 0 }, row);
                        }
                        else
                        {
                            string row = "0";
                            stringDic.Add(new int[] { 90, 0 }, row);
                        }
                        if (s_库位A.ContainsKey("20"))
                        {
                            string row = "";
                            s_库位A.TryGetValue("20", out row);
                            if (row == "")
                            {
                                row = "0";
                            }
                            stringDic.Add(new int[] { 91, 0 }, row);
                        }
                        else
                        {
                            string row = "0";
                            stringDic.Add(new int[] { 91, 0 }, row);
                        }


                        if (s_库位A.ContainsKey("30"))
                        {
                            string row = "";
                            s_库位A.TryGetValue("30", out row);
                            if (row == "")
                            {
                                row = "0";
                            }
                            stringDic.Add(new int[] { 92, 0 }, row);
                        }
                        else
                        {
                            string row = "0";
                            stringDic.Add(new int[] { 92, 0 }, row);
                        }

                        if (s_库位A.ContainsKey("40"))
                        {
                            string row = "";
                            s_库位A.TryGetValue("40", out row);
                            if (row == "")
                            {
                                row = "0";
                            }
                            stringDic.Add(new int[] { 93, 0 }, row);
                        }
                        else
                        {
                            string row = "0";
                            stringDic.Add(new int[] { 93, 0 }, row);
                        }
                        if (s_51 == "")
                        {
                            s_51 = "0";//已出货（个）	
                        }
                        // stringDic.Add(new int[] { 29, 1 }, s_51);
                        #endregion
                        stringDic.Add(new int[] { 23, 0 }, "OP10");
                        stringDic.Add(new int[] { 24, 0 }, "OP20");
                        stringDic.Add(new int[] { 25, 0 }, "OP30");
                        stringDic.Add(new int[] { 26, 0 }, "OP40");
                        stringDic.Add(new int[] { 27, 0 }, "OP50");
                        stringDic.Add(new int[] { 28, 0 }, "OP60");
                        stringDic.Add(new int[] { 89, 0 }, mmDT.Rows[0]["WIP仓储量OP10"].ToString());
                        stringDic.Add(new int[] { 90, 0 }, mmDT.Rows[0]["WIP仓储量OP20"].ToString());
                        stringDic.Add(new int[] { 91, 0 }, mmDT.Rows[0]["WIP仓储量OP30"].ToString());
                        stringDic.Add(new int[] { 92, 0 }, mmDT.Rows[0]["WIP仓储量OP40"].ToString());
                        stringDic.Add(new int[] { 93, 0 }, mmDT.Rows[0]["WIP仓储量OP50"].ToString());
                        stringDic.Add(new int[] { 95, 0 }, mmDT.Rows[0]["WIP仓储量OP60"].ToString());
                        stringDic.Add(new int[] { 30, 1 }, mmDT.Rows[0]["WIP仓储量OP70"].ToString());
                        #region  上架

                        stringDic.Add(new int[] { 14, 1 }, mmDT.Rows[0]["新上架OP05"] != DBNull.Value ? mmDT.Rows[0]["新上架OP05"].ToString() : "0");
                        stringDic.Add(new int[] { 14, 2 }, mmDT.Rows[0]["新上架OP10"] != DBNull.Value ? mmDT.Rows[0]["新上架OP10"].ToString() : "0");
                        stringDic.Add(new int[] { 14, 3 }, mmDT.Rows[0]["新上架OP20"] != DBNull.Value ? mmDT.Rows[0]["新上架OP20"].ToString() : "0");
                        stringDic.Add(new int[] { 14, 4 }, mmDT.Rows[0]["新上架OP30"] != DBNull.Value ? mmDT.Rows[0]["新上架OP30"].ToString() : "0");
                        stringDic.Add(new int[] { 14, 5 }, mmDT.Rows[0]["新上架OP40"] != DBNull.Value ? mmDT.Rows[0]["新上架OP40"].ToString() : "0");
                        stringDic.Add(new int[] { 14, 6 }, mmDT.Rows[0]["新上架OP50"] != DBNull.Value ? mmDT.Rows[0]["新上架OP50"].ToString() : "0");
                        stringDic.Add(new int[] { 14, 7 }, mmDT.Rows[0]["新上架OP60"] != DBNull.Value ? mmDT.Rows[0]["新上架OP60"].ToString() : "0");
                        stringDic.Add(new int[] { 14, 8 }, mmDT.Rows[0]["新上架OP70"] != DBNull.Value ? mmDT.Rows[0]["新上架OP70"].ToString() : "0");
                        #endregion

                        #region 调试
                        SBBHSZ(mmDT.Rows[0]["产品型号"].ToString(), gdh);
                        string ssql = string.Format(@"	select isnull( zb,99) zb,isnull( sum(zs),0)   zs from(
	select (select top 1 xzb from Base_量产订单设备GY where sbbh=设备名称) zb,登记数量 zs  from 物料_问题物料登记记录 a
	left join PMC_WIP生产计划 b on a.生产计划ID= b.生产计划ID  where b.工单号='{0}'and 登记类型='调试' ) t group by zb", gdh);
                        DataTable sls = DataFactory.Database().FindTableBySql(ssql);
                        if (sls.Rows.Count > 0)
                        {
                            for (int i = 0; i < sls.Rows.Count; i++)
                            {
                                stringDic.Add(new int[] { 15, Convert.ToInt32(sls.Rows[i]["zb"]) }, sls.Rows[i]["zs"].ToString());
                            }
                        }
                        dz5 += Convert.ToInt32(mmDT.Rows[0]["调试OP05"] != DBNull.Value ? mmDT.Rows[0]["调试OP05"].ToString() : "0");
                        dz10 += Convert.ToInt32(mmDT.Rows[0]["调试OP10"] != DBNull.Value ? mmDT.Rows[0]["调试OP10"].ToString() : "0");
                        dz20 += Convert.ToInt32(mmDT.Rows[0]["调试OP20"] != DBNull.Value ? mmDT.Rows[0]["调试OP20"].ToString() : "0");
                        dz30 += Convert.ToInt32(mmDT.Rows[0]["调试OP30"] != DBNull.Value ? mmDT.Rows[0]["调试OP30"].ToString() : "0");
                        dz40 += Convert.ToInt32(mmDT.Rows[0]["调试OP40"] != DBNull.Value ? mmDT.Rows[0]["调试OP40"].ToString() : "0");
                        dz50 += Convert.ToInt32(mmDT.Rows[0]["调试OP50"] != DBNull.Value ? mmDT.Rows[0]["调试OP50"].ToString() : "0");
                        dz60 += Convert.ToInt32(mmDT.Rows[0]["调试OP60"] != DBNull.Value ? mmDT.Rows[0]["调试OP60"].ToString() : "0");
                        dz70 += Convert.ToInt32(mmDT.Rows[0]["调试OP70"] != DBNull.Value ? mmDT.Rows[0]["调试OP70"].ToString() : "0");

                        #endregion

                        #region 可疑
                        SBBHSZ(mmDT.Rows[0]["产品型号"].ToString(), gdh);
                        ssql = string.Format(@"	select isnull( zb,99) zb,isnull( sum(zs),0)   zs from(
	select (select top 1 xzb from Base_量产订单设备GY where sbbh=设备名称) zb,登记数量 zs  from 物料_问题物料登记记录 a
	left join PMC_WIP生产计划 b on a.生产计划ID= b.生产计划ID  where b.工单号='{0}'and 登记类型='可疑' ) t group by zb", gdh);
                        sls = DataFactory.Database().FindTableBySql(ssql);
                        if (sls.Rows.Count > 0)
                        {
                            for (int i = 0; i < sls.Rows.Count; i++)
                            {
                                stringDic.Add(new int[] { 16, Convert.ToInt32(sls.Rows[i]["zb"]) }, sls.Rows[i]["zs"].ToString());
                            }
                        }
                        dz5 += Convert.ToInt32(mmDT.Rows[0]["可疑OP05"] != DBNull.Value ? mmDT.Rows[0]["可疑OP05"].ToString() : "0");
                        dz10 += Convert.ToInt32(mmDT.Rows[0]["可疑OP10"] != DBNull.Value ? mmDT.Rows[0]["可疑OP10"].ToString() : "0");
                        dz20 += Convert.ToInt32(mmDT.Rows[0]["可疑OP20"] != DBNull.Value ? mmDT.Rows[0]["可疑OP20"].ToString() : "0");
                        dz30 += Convert.ToInt32(mmDT.Rows[0]["可疑OP30"] != DBNull.Value ? mmDT.Rows[0]["可疑OP30"].ToString() : "0");
                        dz40 += Convert.ToInt32(mmDT.Rows[0]["可疑OP40"] != DBNull.Value ? mmDT.Rows[0]["可疑OP40"].ToString() : "0");
                        dz50 += Convert.ToInt32(mmDT.Rows[0]["可疑OP50"] != DBNull.Value ? mmDT.Rows[0]["可疑OP50"].ToString() : "0");
                        dz60 += Convert.ToInt32(mmDT.Rows[0]["可疑OP60"] != DBNull.Value ? mmDT.Rows[0]["可疑OP60"].ToString() : "0");
                        dz70 += Convert.ToInt32(mmDT.Rows[0]["可疑OP70"] != DBNull.Value ? mmDT.Rows[0]["可疑OP70"].ToString() : "0");
                        #endregion

                        #region 不合格
                        SBBHSZ(mmDT.Rows[0]["产品型号"].ToString(), gdh);
                        ssql = string.Format(@"	select isnull( zb,99) zb,isnull( sum(zs),0)   zs from(
	select (select top 1 xzb from Base_量产订单设备GY where sbbh=设备名称) zb,登记数量 zs  from 物料_问题物料登记记录 a
	left join PMC_WIP生产计划 b on a.生产计划ID= b.生产计划ID  where b.工单号='{0}'and 登记类型='不合格' ) t group by zb", gdh);
                        sls = DataFactory.Database().FindTableBySql(ssql);
                        if (sls.Rows.Count > 0)
                        {
                            for (int i = 0; i < sls.Rows.Count; i++)
                            {
                                stringDic.Add(new int[] { 17, Convert.ToInt32(sls.Rows[i]["zb"]) }, sls.Rows[i]["zs"].ToString());
                            }
                        }
                        dz5 += Convert.ToInt32(mmDT.Rows[0]["不合格OP05"] != DBNull.Value ? mmDT.Rows[0]["不合格OP05"].ToString() : "0");
                        dz10 += Convert.ToInt32(mmDT.Rows[0]["不合格OP10"] != DBNull.Value ? mmDT.Rows[0]["不合格OP10"].ToString() : "0");
                        dz20 += Convert.ToInt32(mmDT.Rows[0]["不合格OP20"] != DBNull.Value ? mmDT.Rows[0]["不合格OP20"].ToString() : "0");
                        dz30 += Convert.ToInt32(mmDT.Rows[0]["不合格OP30"] != DBNull.Value ? mmDT.Rows[0]["不合格OP30"].ToString() : "0");
                        dz40 += Convert.ToInt32(mmDT.Rows[0]["不合格OP40"] != DBNull.Value ? mmDT.Rows[0]["不合格OP40"].ToString() : "0");
                        dz50 += Convert.ToInt32(mmDT.Rows[0]["不合格OP50"] != DBNull.Value ? mmDT.Rows[0]["不合格OP50"].ToString() : "0");
                        dz50 += Convert.ToInt32(mmDT.Rows[0]["不合格OP50"] != DBNull.Value ? mmDT.Rows[0]["不合格OP50"].ToString() : "0");
                        dz60 += Convert.ToInt32(mmDT.Rows[0]["不合格OP60"] != DBNull.Value ? mmDT.Rows[0]["不合格OP60"].ToString() : "0");
                        dz70 += Convert.ToInt32(mmDT.Rows[0]["不合格OP70"] != DBNull.Value ? mmDT.Rows[0]["不合格OP70"].ToString() : "0");
                        #endregion
                    }
                    #endregion
                }
            }

            if (b_是否有值 == true)
            {
                #region 下载
                try
                {
                    string bdbg = string.Format(@" select item187,item72,item124,item185 from [10.2.50.27].FlowProd.dbo.ART00451385707330521_Ins where item187='{0}' ", gdh);
                    DataTable bddt = DataFactory.Database().FindTableBySql(bdbg);
                    if (bddt.Rows.Count > 0)
                    {
                        for (int i = 0; i < bddt.Rows.Count; i++)
                        {
                            if (i < 4)
                            {
                                stringDic.Add(new int[] { 28 + i, 3 }, bddt.Rows[i]["item72"].ToString());
                                stringDic.Add(new int[] { 28 + i, 5 }, bddt.Rows[i]["item124"].ToString());
                                stringDic.Add(new int[] { 28 + i, 6 }, bddt.Rows[i]["item185"].ToString());
                            }
                        }
                    }
                    string fileNewPath = ""; //文件拷贝的目标路径
                    string name = "工单结束报告" + mmDT.Rows[0]["产品型号"].ToString() + "工单号（" + gdh + ")";
                    fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
                    string pdfPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".pdf";
                    if (mmDT.Rows[0]["产品类型"].ToString() == "CW" || mmDT.Rows[0]["产品类型"].ToString() == "ZJCW")
                    {
                        FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\工单结束报告.xls");
                        fi.CopyTo(fileNewPath, true);
                    }
                    else
                    {
                        FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\SWA产线核数报告.xls");
                        fi.CopyTo(fileNewPath, true);
                    }

                    string dcsql = string.Format(@"--因上下岗刚刚绑定工单，缺少很多数据，数据稳定后，后期要更改开始时间和结束时间为上下岗的第一次开始时间和最后一次的结束时间
select 工单号,产品型号 ,设备编号,devicedesc as 设备名称,DevicebadNumber as 工序,sl as 总产量,bhgsl as 不合格数量,良品率=Round((1.00-cast(bhgsl as decimal(15,2))/cast(sl as decimal(15,2)))*100.00,2) ,开始时间,结束时间
结束时间,负荷时间,理论节拍,停机时间,稼动时间=负荷时间-停机时间-负荷时间/480*10-负荷时间/1440*10,净稼动率=case when 负荷时间<>0  and (负荷时间-停机时间-负荷时间/480*10-负荷时间/1440*10) <> 0 then 理论节拍*sl/(负荷时间-停机时间-负荷时间/480*10-负荷时间/1440*10)*100 else 0 end,
时间稼动率=(1-case when 负荷时间<>0 and (负荷时间-停机时间-负荷时间/480*10-负荷时间/1440*10) <> 0  then 停机时间/(负荷时间-停机时间-负荷时间/480*10-负荷时间/1440*10) else 0 end)*100
from (

select 设备编号,devicedesc,DevicebadNumber,sl=sl+sum(isnull(d.登记数量,0)),bhgsl=sum(isnull(d.登记数量,0)),工单号,产品型号,开始时间,结束时间,负荷时间=datediff(minute, 开始时间,结束时间),理论节拍=(Select top 1 scsj from 获取理论加工时间(产品型号,设备编号)),停机时间=(Select top 1 A from dbo.获取规定时间内的停机时间(开始时间,结束时间,设备编号)) from (

select distinct 设备编号,c.devicedesc,a.生产计划ID,cast(c.DevicebadNumber as int) DevicebadNumber,(sum(isnull(进出数量,0))) as sl,b.工单号,b.产品型号,
开始时间=(select top 1 登记时间 from PMC_WIP进出登记记录 q left join PMC_WIP生产计划 w  on q.生产计划ID = w.生产计划ID  where q.设备编号=a.设备编号 and w.工单号=b.工单号 order by 登记时间)
,结束时间=(select top 1 登记时间 from PMC_WIP进出登记记录 q left join PMC_WIP生产计划 w  on q.生产计划ID = w.生产计划ID  where q.设备编号=a.设备编号 and w.工单号=b.工单号 order by 登记时间 desc) 
from PMC_WIP进出登记记录 a 
left join PMC_WIP生产计划 b on a.生产计划ID = b.生产计划ID 
left join [10.2.50.27].myoa.dbo.T_Me_Device c on a.设备编号=c.sbbh
left join 物料_问题物料登记记录 d on d.设备名称=a.设备编号 and d.生产计划ID=b.生产计划ID
where b.工单号='{0}' and a.登记类型 in ('入','交班') and 工序 not in (4,5,50)
group by 设备编号,c.devicedesc,c.DevicebadNumber,a.生产计划ID,b.工单号,b.产品型号

) m 
left join 物料_问题物料登记记录 d on d.设备名称=设备编号 and d.生产计划ID=m.生产计划ID
group by 设备编号,devicedesc,DevicebadNumber,sl,工单号,产品型号,开始时间,结束时间


) k
order by DevicebadNumber
", gdh);

                    DataTable stds = DataFactory.Database().FindTableBySql(dcsql);
                    Dictionary<int[], string> sk = new Dictionary<int[], string>();
                    if (stds.Rows.Count > 0)
                    {
                        //速度稼动率
                        string tsqld = string.Format(@"select * from PMC_WIP生产计划 where  工单号='{0}' and 工序 in (40,50)", gdh);
                        DataTable gdft = DataFactory.Database().FindTableBySql(tsqld);

                        for (int i = 0; i < stds.Rows.Count; i++)
                        {

                            double a1 = 0;
                            double a2 = 0;
                            double a3 = 0;
                            if (stds.Rows[i]["净稼动率"].ToString() != "")
                            {
                                a1 = Math.Round(Convert.ToDouble(stds.Rows[i]["净稼动率"]));

                            }
                            if (stds.Rows[i]["时间稼动率"].ToString() != "")
                            {
                                a2 = Math.Round(Convert.ToDouble(stds.Rows[i]["时间稼动率"]));

                            }
                            if (stds.Rows[i]["良品率"].ToString() != "")
                            {
                                a3 = Math.Round(Convert.ToDouble(stds.Rows[i]["良品率"]));

                            }
                            stringDic.Add(new int[] { 24 + i, 12 }, stds.Rows[i]["设备名称"].ToString());


                            //统计料盘出入库时间-设备异常时间=最终时间
                            string sdsql = string.Format(@"select  isnull( sum( datediff(SECOND,cksj,登记时间)),0)/ 60.00 -isnull(sum( datediff(SECOND,暂停,开始)),0)/60.00
 -(   select 
  (select  isnull( sum( datediff(n,case when  starttime<'{0} ' then '{0} ' else starttime end,
  isnull( stoptime,case when  CONVERT(varchar(100), GETDATE(), 20) >'{1} 16:40:33' then '{1} 16:40:33' else CONVERT(varchar(100), GETDATE(), 20) end ))),0)  from  OA_PMCSCPGToWrongto
where isnull( stoptime,CONVERT(varchar(100), GETDATE(), 20))>'{1} 8:21:02'
and isnull( stoptime,case when  CONVERT(varchar(100), GETDATE(), 20) >'{1} 16:40:33' then '{1} 16:40:33' else CONVERT(varchar(100), GETDATE(), 20) end ) <= '{1} 16:40:33'
and starttime < '{1} 16:40:33' and (wrong ='工具更换' or wrong ='故障停机' or wrong ='发现可疑件' or wrong ='人员更换' or wrong ='设备调整' or wrong ='人员请假' or wrong ='设备维护'  )
and worker=(select top 1 sbbh from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where devicedesc= '{2}') ) A) A from (
 select 料盘号,工序,暂停,(case when 暂停='' then '' else 开始 end)  开始,进出数量,'入' lk,(case when 登记类型='交班' then NUll else 登记时间  end )  登记时间,'出' ck,(
 select q.登记时间 from PMC_WIP进出登记记录 q
 left join PMC_WIP生产计划 w on q.生产计划ID=w.生产计划ID where w.工单号=b.工单号 and w.产品型号=b.产品型号 and q.登记类型='出' and q.料盘号=a.料盘号
 and w.工序=(select top 1 工序 from PMC_WIP生产计划 ls where ls.工单号=b.工单号 and ls.产品型号=b.产品型号 and ls.工序<b.工序 order by 工序 desc)
) cksj from PMC_WIP进出登记记录 a
 left join PMC_WIP生产计划 b on a.生产计划ID = b.生产计划ID
 where b.工单号 = '{3}'  and b.产品型号 = '{4}' 
 and 登记类型 in( '入','交班')   
 and (登记时间 between '{0}' and  '{1} 16:30:00') 
 and 设备编号 =(select top 1 sbbh from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where devicedesc= '{2}')  ) fg  
", Convert.ToDateTime(gdft.Rows[0]["计划日期"]).ToString("yyyy-MM-dd HH:mm:ss"), DateTime.Now.ToString("yyyy-MM-dd"), stds.Rows[i]["设备名称"].ToString(), gdh, stds.Rows[i]["产品型号"].ToString(), stds.Rows[i]["工序"].ToString());


                            DataTable jdlst = DataFactory.Database().FindTableBySql(sdsql);
                            double XMd = Convert.ToDouble(jdlst.Rows[0]["A"]) / Convert.ToDouble(gdft.Rows[0]["工单总量"]);
                            double XFR = 0;
                            int bccn = 0;
                            //根据产品型号、工序、设备、查询最大班产
                            string sqlMax = string.Format(@"select top 1 cl from pmc_最大产量表 where pc='{0}' and gx='{1}' and sb ='{2}' order by cl desc", stds.Rows[i]["产品型号"].ToString(), stds.Rows[i]["工序"].ToString() == "10" ? "20" : stds.Rows[i]["工序"].ToString(), stds.Rows[i]["设备名称"].ToString());
                            DataTable dtMax = DataFactory.Database().FindTableBySql(sqlMax);
                            if (dtMax.Rows.Count > 0)
                            {
                                bccn = Convert.ToInt32(dtMax.Rows[0][0].ToString() == "" ? "0" : dtMax.Rows[0][0].ToString());
                            }
                            else
                            {
                                //根据产品型号、工序、设备、查询额度班产
                                string sqlEDBC = string.Format(@"select cast(isnull(
((select top 1 isnull(ProdTime,1)+isnull( MeZJTime,0)  FROM [10.2.50.27].MYOA.dbo.T_Me_ProcessingData m
left join [10.2.50.27].MYOA.dbo.T_Me_Device b on m.device=b.device
 where  m.mecode='{0}'  and m.menum='{1}' and b.devicedesc='{2}' and m.marks='1'	order by m.ID DESC))
,0) as float) as edcl", stds.Rows[i]["产品型号"].ToString(), stds.Rows[i]["工序"].ToString(), stds.Rows[i]["设备名称"].ToString());
                                DataTable dtEDBC = DataFactory.Database().FindTableBySql(sqlEDBC);

                                if (dtEDBC.Rows[0]["edcl"].ToString() == "0")
                                {
                                    bccn = 0;
                                }
                                else
                                {
                                    bccn = Convert.ToInt32(8 / Convert.ToDouble(dtEDBC.Rows[0]["edcl"]));
                                }
                            }
                            if (bccn > 0)
                            {
                                XFR = 480.00 / bccn;
                            }

                            if (XFR == 0 || XMd == 0)
                            {
                                stringDic.Add(new int[] { 24 + i, 14 }, "N/A");
                            }
                            else
                            {
                                stringDic.Add(new int[] { 24 + i, 14 }, Math.Round(XFR / XMd * 100, 2).ToString());
                            }
                            stringDic.Add(new int[] { 24 + i, 15 }, a1.ToString() == "0" ? "N/A" : (a1 * 100).ToString());
                            stringDic.Add(new int[] { 24 + i, 16 }, a2.ToString() == "0" ? "N/A" : a2.ToString());
                            stringDic.Add(new int[] { 24 + i, 17 }, a3.ToString() == "0" ? "N/A" : a3.ToString());
                            double sumdf = 0;
                            if (a1 == 0)
                            {
                                sumdf = a2 * a3;
                            }
                            else
                            {
                                sumdf = a1 * a2 * a3;
                            }
                            stringDic.Add(new int[] { 24 + i, 18 }, Convert.ToInt32(sumdf / 100).ToString());


                            #region 第二页
                            DataTable a1dt = new DataTable();
                            a1dt.Columns.Add("ID", Type.GetType("System.Int32"));
                            a1dt.Columns[0].AutoIncrement = true;
                            a1dt.Columns[0].AutoIncrementSeed = 1;
                            a1dt.Columns[0].AutoIncrementStep = 1;
                            a1dt.Columns.Add("设备名称", typeof(string));
                            a1dt.Columns.Add("xm", typeof(string));
                            a1dt.Columns.Add("进出数量", typeof(string));
                            a1dt.Columns.Add("lasttime", typeof(string));
                            a1dt.Columns.Add("stoptime", typeof(string));
                            a1dt.Columns.Add("A", typeof(string));
                            a1dt.Columns.Add("经手人", typeof(string));
                            string gshd = string.Format(@" select * from PMC_WIP进出登记记录 where 料盘号 like '%{0}%' and 设备编号=(select top 1 sbbh from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where devicedesc= '{1}') and 登记类型='入'  order by 登记类型 asc", gdh, stds.Rows[i]["设备名称"].ToString());
                            DataTable all = DataFactory.Database().FindTableBySql(gshd);
                            for (int o = 0; o < all.Rows.Count; o++)
                            {
                                string cssql = string.Format(@"  select 料盘号 ,登记类型,进出数量,开始,暂停,登记时间,(select top 1 devicedesc from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where sbbh= 设备编号) 设备名称,经手人  from PMC_WIP进出登记记录 where 料盘号 like '%{0}%' and 设备编号='{1}'
  and 料盘号='{2}'  order by 登记类型,登记时间 asc", gdh, all.Rows[o]["设备编号"].ToString(), all.Rows[o]["料盘号"].ToString());
                                DataTable dtr = DataFactory.Database().FindTableBySql(cssql);

                                string 登记时间 = "";
                                string 结束时间 = "";

                                if (dtr.Rows.Count > 1)
                                {
                                    for (int s = 0; s < dtr.Rows.Count; s++)
                                    {
                                        if (dtr.Rows[s]["登记类型"].ToString() != "出")
                                        {
                                            if (dtr.Rows[s]["登记类型"].ToString() == "交班" && s != 0)
                                            {
                                                if (dtr.Rows[s - 1]["登记类型"].ToString() == "出")
                                                {
                                                    登记时间 = dtr.Rows[s - 1]["登记时间"].ToString();

                                                    结束时间 = dtr.Rows[s]["登记时间"].ToString();

                                                    double tnums = ExecDateMinuteDiff(Convert.ToDateTime(登记时间), Convert.ToDateTime(结束时间));
                                                    a1dt.Rows.Add(new object[] { null, dtr.Rows[s]["设备名称"].ToString(), dtr.Rows[s]["料盘号"].ToString(), dtr.Rows[s]["进出数量"].ToString(), Convert.ToDateTime(登记时间).ToString("yyyy-MM-dd HH:mm:ss"), Convert.ToDateTime(结束时间).ToString("yyyy-MM-dd HH:mm:ss"), tnums.ToString(), dtr.Rows[s]["经手人"].ToString() });
                                                }
                                                else
                                                {
                                                    登记时间 = dtr.Rows[s - 1]["开始"].ToString();
                                                    if (登记时间 == "")
                                                    {
                                                        登记时间 = dtr.Rows[s - 1]["登记时间"].ToString();
                                                    }
                                                    结束时间 = dtr.Rows[s]["登记时间"].ToString();
                                                    double tnums = ExecDateMinuteDiff(Convert.ToDateTime(登记时间), Convert.ToDateTime(结束时间));
                                                    a1dt.Rows.Add(new object[] { null, dtr.Rows[s]["设备名称"].ToString(), dtr.Rows[s]["料盘号"].ToString(), dtr.Rows[s]["进出数量"].ToString(), Convert.ToDateTime(登记时间).ToString("yyyy-MM-dd HH:mm:ss"), Convert.ToDateTime(结束时间).ToString("yyyy-MM-dd HH:mm:ss"), tnums.ToString(), dtr.Rows[s]["经手人"].ToString() });
                                                }
                                            }
                                            if (dtr.Rows[s]["登记类型"].ToString() == "入")
                                            {

                                                if (dtr.Rows[s - 1]["登记类型"].ToString() == "出")
                                                {
                                                    登记时间 = dtr.Rows[s - 1]["登记时间"].ToString();
                                                }
                                                else
                                                {

                                                    登记时间 = dtr.Rows[s - 1]["开始"].ToString();
                                                    if (dtr.Rows[s - 1]["开始"].ToString() == "")
                                                    {
                                                        登记时间 = dtr.Rows[s - 1]["登记时间"].ToString();
                                                    }
                                                }

                                                结束时间 = dtr.Rows[s]["登记时间"].ToString();
                                                if (登记时间 == "")
                                                {
                                                    登记时间 = dtr.Rows[s]["登记时间"].ToString();
                                                }
                                                double tnums = ExecDateMinuteDiff(Convert.ToDateTime(登记时间), Convert.ToDateTime(结束时间));
                                                a1dt.Rows.Add(new object[] { null, dtr.Rows[s]["设备名称"].ToString(), dtr.Rows[s]["料盘号"].ToString(), dtr.Rows[s]["进出数量"].ToString(), Convert.ToDateTime(登记时间).ToString("yyyy-MM-dd HH:mm:ss"), Convert.ToDateTime(结束时间).ToString("yyyy-MM-dd HH:mm:ss"), tnums.ToString(), dtr.Rows[s]["经手人"].ToString() });
                                            }

                                        }
                                    }
                                }
                            }
                            //查询此工单设备异常报警信息
                            string a2sql = string.Format(@"  select  wrong,starttime,stoptime,isnull(  datediff(n,case when  starttime<'{0} ' then '{0} ' else starttime end,
  isnull( stoptime,case when  CONVERT(varchar(100), GETDATE(), 20) >'{1} 16:40:33' then '{1} 16:40:33' else CONVERT(varchar(100), GETDATE(), 20) end )),0) A  from  OA_PMCSCPGToWrongto
where isnull( stoptime,CONVERT(varchar(100), GETDATE(), 20))>'{1} 8:21:02'
and isnull( stoptime,case when  CONVERT(varchar(100), GETDATE(), 20) >'{1} 16:40:33' then '{1} 16:40:33' else CONVERT(varchar(100), GETDATE(), 20) end ) <= '{1} 16:40:33'
and starttime < '{1} 16:40:33' and (wrong ='工具更换' or wrong ='故障停机' or wrong ='发现可疑件' or wrong ='人员更换' or wrong ='设备调整' or wrong ='人员请假' or wrong ='设备维护'  )
and worker=(select top 1 sbbh from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where devicedesc= '{2}') 
", gdft.Rows[0]["计划日期"].ToString(), DateTime.Now.ToString("yyyy-MM-dd"), stds.Rows[i]["设备名称"].ToString(), gdh);
                            DataTable a2dt = DataFactory.Database().FindTableBySql(a2sql);
                            DataView dv = a1dt.DefaultView;
                            dv.Sort = "lasttime";
                            if (i == 0)
                            {

                                for (int k = 0; k < a1dt.Rows.Count; k++)
                                {
                                    sk.Add(new int[] { 0, 0 }, stds.Rows[i]["设备名称"].ToString());
                                    sk.Add(new int[] { 2 + k, 0 }, "(" + dv[k]["xm"].ToString().Split('*')[2] + ")" + dv[k]["经手人"].ToString());

                                    string jcsql = string.Format(@"select isnull(sum(进出数量),0) sl  from PMC_WIP进出登记记录 where 登记类型 in('入','交班') and 登记时间>='{0}' and 登记时间<='{1}' and 经手人='{2}' and 设备编号=(select top 1 sbbh from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where devicedesc= '{3}') and 料盘号 like'%{4}%' ", dv[k]["lasttime"].ToString(), dv[k]["stoptime"].ToString(), dv[k]["xm"].ToString(), stds.Rows[i]["设备名称"].ToString(), gdh);
                                    DataTable sdt = DataFactory.Database().FindTableBySql(jcsql);
                                    sk.Add(new int[] { 2 + k, 1 }, dv[k]["进出数量"].ToString());
                                    sk.Add(new int[] { 2 + k, 2 }, dv[k]["lasttime"].ToString());
                                    sk.Add(new int[] { 2 + k, 3 }, dv[k]["stoptime"].ToString());
                                    sk.Add(new int[] { 2 + k, 4 }, dv[k]["A"].ToString());
                                }
                                for (int k = 0; k < a2dt.Rows.Count; k++)
                                {
                                    sk.Add(new int[] { 116 + k, 0 }, a2dt.Rows[k]["wrong"].ToString());
                                    sk.Add(new int[] { 116 + k, 2 }, a2dt.Rows[k]["starttime"].ToString());
                                    sk.Add(new int[] { 116 + k, 3 }, a2dt.Rows[k]["stoptime"].ToString());
                                    sk.Add(new int[] { 116 + k, 4 }, a2dt.Rows[k]["A"].ToString());
                                }
                                sk.Add(new int[] { 127, 0 }, gdh);
                                sk.Add(new int[] { 127, 2 }, bccn.ToString());
                                sk.Add(new int[] { 127, 3 }, gdft.Rows[0]["工单总量"].ToString());

                            }
                            if (i == 1)
                            {
                                for (int k = 0; k < dv.Count; k++)
                                {
                                    sk.Add(new int[] { 0, 6 }, stds.Rows[i]["设备名称"].ToString());
                                    sk.Add(new int[] { 2 + k, 6 }, "(" + dv[k]["xm"].ToString().Split('*')[2] + ")" + dv[k]["经手人"].ToString());
                                    string jcsql = string.Format(@"select isnull(sum(进出数量),0) sl  from PMC_WIP进出登记记录 where 登记类型 in('入','交班') and 登记时间>='{0}' and 登记时间<='{1}' and 经手人='{2}' and 设备编号=(select top 1 sbbh from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where devicedesc= '{3}') and 料盘号 like'%{4}%' ", dv[k]["lasttime"].ToString(), dv[k]["stoptime"].ToString(), dv[k]["xm"].ToString(), stds.Rows[i]["设备名称"].ToString(), gdh);
                                    DataTable sdt = DataFactory.Database().FindTableBySql(jcsql);
                                    sk.Add(new int[] { 2 + k, 7 }, dv[k]["进出数量"].ToString());
                                    sk.Add(new int[] { 2 + k, 8 }, dv[k]["lasttime"].ToString());
                                    sk.Add(new int[] { 2 + k, 9 }, dv[k]["stoptime"].ToString());
                                    sk.Add(new int[] { 2 + k, 10 }, dv[k]["A"].ToString());
                                }
                                for (int k = 0; k < a2dt.Rows.Count; k++)
                                {
                                    sk.Add(new int[] { 116 + k, 6 }, a2dt.Rows[k]["wrong"].ToString()); ;
                                    sk.Add(new int[] { 116 + k, 8 }, a2dt.Rows[k]["starttime"].ToString()); ;
                                    sk.Add(new int[] { 116 + k, 9 }, a2dt.Rows[k]["stoptime"].ToString()); ;
                                    sk.Add(new int[] { 116 + k, 10 }, a2dt.Rows[k]["A"].ToString());
                                }
                                sk.Add(new int[] { 127, 6 }, gdh);
                                sk.Add(new int[] { 127, 8 }, bccn.ToString());
                                sk.Add(new int[] { 127, 9 }, gdft.Rows[0]["工单总量"].ToString());

                            }
                            if (i == 2)
                            {
                                for (int k = 0; k < dv.Count; k++)
                                {
                                    sk.Add(new int[] { 0, 12 }, stds.Rows[i]["设备名称"].ToString());
                                    sk.Add(new int[] { 2 + k, 12 }, "(" + dv[k]["xm"].ToString().Split('*')[2] + ")" + dv[k]["经手人"].ToString());
                                    string jcsql = string.Format(@"select isnull(sum(进出数量),0) sl  from PMC_WIP进出登记记录 where 登记类型 in('入','交班') and 登记时间>='{0}' and 登记时间<='{1}' and 经手人='{2}' and 设备编号=(select top 1 sbbh from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where devicedesc= '{3}') and 料盘号 like'%{4}%' ", dv[k]["lasttime"].ToString(), dv[k]["stoptime"].ToString(), dv[k]["xm"].ToString(), stds.Rows[i]["设备名称"].ToString(), gdh);
                                    DataTable sdt = DataFactory.Database().FindTableBySql(jcsql);
                                    sk.Add(new int[] { 2 + k, 13 }, dv[k]["进出数量"].ToString());
                                    sk.Add(new int[] { 2 + k, 14 }, dv[k]["lasttime"].ToString());
                                    sk.Add(new int[] { 2 + k, 15 }, dv[k]["stoptime"].ToString());
                                    sk.Add(new int[] { 2 + k, 16 }, dv[k]["A"].ToString());
                                }
                                for (int k = 0; k < a2dt.Rows.Count; k++)
                                {
                                    sk.Add(new int[] { 116 + k, 12 }, a2dt.Rows[k]["wrong"].ToString());
                                    sk.Add(new int[] { 116 + k, 14 }, a2dt.Rows[k]["starttime"].ToString());
                                    sk.Add(new int[] { 116 + k, 15 }, a2dt.Rows[k]["stoptime"].ToString());
                                    sk.Add(new int[] { 116 + k, 16 }, a2dt.Rows[k]["A"].ToString());
                                }
                                sk.Add(new int[] { 127, 12 }, gdh);
                                sk.Add(new int[] { 127, 14 }, bccn.ToString());
                                sk.Add(new int[] { 127, 15 }, gdft.Rows[0]["工单总量"].ToString());

                            }
                            if (i == 3)
                            {
                                for (int k = 0; k < dv.Count; k++)
                                {
                                    sk.Add(new int[] { 0, 18 }, stds.Rows[i]["设备名称"].ToString());
                                    sk.Add(new int[] { 2 + k, 18 }, "(" + dv[k]["xm"].ToString().Split('*')[2] + ")" + dv[k]["经手人"].ToString());
                                    string jcsql = string.Format(@"select isnull(sum(进出数量),0) sl  from PMC_WIP进出登记记录 where 登记类型 in('入','交班') and 登记时间>='{0}' and 登记时间<='{1}' and 经手人='{2}' and 设备编号=(select top 1 sbbh from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where devicedesc= '{3}') and 料盘号 like'%{4}%' ", dv[k]["lasttime"].ToString(), dv[k]["stoptime"].ToString(), dv[k]["xm"].ToString(), stds.Rows[i]["设备名称"].ToString(), gdh);
                                    DataTable sdt = DataFactory.Database().FindTableBySql(jcsql);
                                    sk.Add(new int[] { 2 + k, 19 }, dv[k]["进出数量"].ToString());
                                    sk.Add(new int[] { 2 + k, 20 }, dv[k]["lasttime"].ToString());
                                    sk.Add(new int[] { 2 + k, 21 }, dv[k]["stoptime"].ToString());
                                    sk.Add(new int[] { 2 + k, 22 }, dv[k]["A"].ToString());
                                }
                                for (int k = 0; k < a2dt.Rows.Count; k++)
                                {
                                    sk.Add(new int[] { 116 + k, 18 }, a2dt.Rows[k]["wrong"].ToString());
                                    sk.Add(new int[] { 116 + k, 20 }, a2dt.Rows[k]["starttime"].ToString());
                                    sk.Add(new int[] { 116 + k, 21 }, a2dt.Rows[k]["stoptime"].ToString());
                                    sk.Add(new int[] { 116 + k, 22 }, a2dt.Rows[k]["A"].ToString());
                                }
                                sk.Add(new int[] { 127, 18 }, gdh);
                                sk.Add(new int[] { 127, 20 }, bccn.ToString());
                                sk.Add(new int[] { 127, 21 }, gdft.Rows[0]["工单总量"].ToString());

                            }
                            if (i == 4)
                            {
                                for (int k = 0; k < dv.Count; k++)
                                {
                                    sk.Add(new int[] { 0, 24 }, stds.Rows[i]["设备名称"].ToString());
                                    sk.Add(new int[] { 2 + k, 24 }, "(" + dv[k]["xm"].ToString().Split('*')[2] + ")" + dv[k]["经手人"].ToString());
                                    string jcsql = string.Format(@"select isnull(sum(进出数量),0) sl  from PMC_WIP进出登记记录 where 登记类型 in('入','交班') and 登记时间>='{0}' and 登记时间<='{1}' and 经手人='{2}' and 设备编号=(select top 1 sbbh from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where devicedesc= '{3}') and 料盘号 like'%{4}%' ", dv[k]["lasttime"].ToString(), dv[k]["stoptime"].ToString(), dv[k]["xm"].ToString(), stds.Rows[i]["设备名称"].ToString(), gdh);
                                    DataTable sdt = DataFactory.Database().FindTableBySql(jcsql);
                                    sk.Add(new int[] { 2 + k, 25 }, dv[k]["进出数量"].ToString());
                                    sk.Add(new int[] { 2 + k, 26 }, dv[k]["lasttime"].ToString());
                                    sk.Add(new int[] { 2 + k, 27 }, dv[k]["stoptime"].ToString());
                                    sk.Add(new int[] { 2 + k, 28 }, dv[k]["A"].ToString());
                                }
                                for (int k = 0; k < a2dt.Rows.Count; k++)
                                {
                                    sk.Add(new int[] { 116 + k, 24 }, a2dt.Rows[k]["wrong"].ToString());
                                    sk.Add(new int[] { 116 + k, 26 }, a2dt.Rows[k]["starttime"].ToString());
                                    sk.Add(new int[] { 116 + k, 27 }, a2dt.Rows[k]["stoptime"].ToString());
                                    sk.Add(new int[] { 116 + k, 28 }, a2dt.Rows[k]["A"].ToString());
                                }
                                sk.Add(new int[] { 127, 24 }, gdh);
                                sk.Add(new int[] { 127, 26 }, bccn.ToString());
                                sk.Add(new int[] { 127, 27 }, gdft.Rows[0]["工单总量"].ToString());

                            }
                            if (i == 5)
                            {
                                for (int k = 0; k < dv.Count; k++)
                                {
                                    sk.Add(new int[] { 0, 30 }, stds.Rows[i]["设备名称"].ToString());
                                    sk.Add(new int[] { 2 + k, 30 }, "(" + dv[k]["xm"].ToString().Split('*')[2] + ")" + dv[k]["经手人"].ToString());
                                    string jcsql = string.Format(@"select isnull(sum(进出数量),0) sl  from PMC_WIP进出登记记录 where 登记类型 in('入','交班') and 登记时间>='{0}' and 登记时间<='{1}' and 经手人='{2}' and 设备编号=(select top 1 sbbh from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where devicedesc= '{3}') and 料盘号 like'%{4}%' ", dv[k]["lasttime"].ToString(), dv[k]["stoptime"].ToString(), dv[k]["xm"].ToString(), stds.Rows[i]["设备名称"].ToString(), gdh);
                                    DataTable sdt = DataFactory.Database().FindTableBySql(jcsql);
                                    sk.Add(new int[] { 2 + k, 31 }, dv[k]["进出数量"].ToString());
                                    sk.Add(new int[] { 2 + k, 32 }, dv[k]["lasttime"].ToString());
                                    sk.Add(new int[] { 2 + k, 33 }, dv[k]["stoptime"].ToString());
                                    sk.Add(new int[] { 2 + k, 34 }, dv[k]["A"].ToString());
                                }
                                for (int k = 0; k < a2dt.Rows.Count; k++)
                                {
                                    sk.Add(new int[] { 116 + k, 30 }, a2dt.Rows[k]["wrong"].ToString());
                                    sk.Add(new int[] { 116 + k, 32 }, a2dt.Rows[k]["starttime"].ToString());
                                    sk.Add(new int[] { 116 + k, 33 }, a2dt.Rows[k]["stoptime"].ToString());
                                    sk.Add(new int[] { 116 + k, 34 }, a2dt.Rows[k]["A"].ToString());
                                }
                                sk.Add(new int[] { 127, 30 }, gdh);
                                sk.Add(new int[] { 127, 32 }, bccn.ToString());
                                sk.Add(new int[] { 127, 33 }, gdft.Rows[0]["工单总量"].ToString());

                            }

                            #endregion
                        }
                    }
                    //加工单清单浏览查询sql
                    string jgdll = string.Format(@"SELECT * FROM (SELECT row_number()over(order by a.WorkOrd ASC)as RowNum,
                a.WorkOrd,a.ID,a.ItemNum,b.Site,CONVERT(varchar(100), a.IssueDate, 111) AS IssueDate,a.Op,
                Convert(decimal(18,2),a.QtyRequired) AS QtyRequired,
                Convert(decimal(18,2),a.QtyIssued) AS QtyIssued,b.Status,a.SalesOrd,
                CONVERT(varchar(100), b.WOCloseDate, 111) AS WOCloseDate  
                FROM [10.2.50.27].[QADProd].dbo.WorkOrdDetail a
                INNER JOIN [10.2.50.27].[QADProd].dbo.WorkOrdMaster b ON a.Domain=b.Domain AND a.ID=b.ID WHERE 1=1  AND a.WorkOrd = '{0}') AS t
                WHERE t.RowNum BETWEEN 1 AND 10", gdh);
                    DataTable jgddt = DataFactory.Database().FindTableBySql(jgdll);
                    if (jgddt.Rows.Count > 0)
                    {
                        for (int i = 0; i < jgddt.Rows.Count; i++)
                        {
                            if (i < 15)
                            {
                                stringDic.Add(new int[] { 45 + i, 0 }, jgddt.Rows[i]["ItemNum"].ToString());
                                stringDic.Add(new int[] { 45 + i, 2 }, jgddt.Rows[i]["QtyRequired"].ToString());
                                stringDic.Add(new int[] { 45 + i, 3 }, jgddt.Rows[i]["QtyIssued"].ToString());
                            }

                        }
                    }

                    string gdjsql = string.Format(@" delete from PMC_HJGDJSBG where cpjm='{0}'   insert into PMC_HJGDJSBG values('{0}','{1}','{2}')", mmDT.Rows[0]["产品型号"].ToString(), fileNewPath, DateTime.Now.ToString());
                    DataFactory.Database().FindTableBySql(gdjsql);
                    //string fileNewPath = ""; //文件拷贝的目标路径
                    //string name = "工单结束报告" + DateTime.Now.ToString("yyyyMMddmmss");
                    //fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\lrb\" + name + ".xls";
                    stringDic.Add(new int[] { 4, 8 }, sum.ToString());
                    DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", stringDic, null);
                    DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet2", sk, null);
                    TimerTasks ti = new TimerTasks();
                    Dictionary<int[], string> qds = ti.OA_GDJSBGBind(mmDT.Rows[0]["产品型号"].ToString(), gdh);
                    DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet3", qds, null);





                    OfficeConverter oc = new OfficeConverter();
                    oc.ExcelConverterToPdf(fileNewPath, pdfPath);
                    string fgs = string.Format(@" delete from PMC_GDHJBG where jgd='{2}'      insert into PMC_GDHJBG(id,jm,jgd,qgdexcel) values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), mmDT.Rows[0]["产品型号"].ToString(), gdh, fileNewPath);
                    DataFactory.Database().FindTableBySql(fgs);
                    TimerTasks.GDPdf2ImageConverter(out html, pdfPath, name);
                    string sqlsd = string.Format(@" delete from PMCPDF where gdh='{0}' insert into PMCPDF values('{0}','{1}','{2}')", gdh,
                        html.Replace("'", "*"), DateTime.Now.ToString());
                    DataFactory.Database().FindTableBySql(sqlsd);

                    路径1 = fileNewPath;



                    //return File(fs, "application/vnd.ms-excel", Url.Encode(name + ".xls"));
                }
                catch (Exception )
                {
                    throw;
                }
                #endregion
            }

            List<string> attement = new List<string>();
            if (路径1 != "")
            {
                attement.Add(路径1);
            }
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Liufu.Pan@herm-archer.com"}, null, null, attement, "发起结单报告（" + gdh + "）", "查看附件");
        }

        public bool DownloadCSZY(string number)
        {
            Dictionary<int[], string> intDic = new Dictionary<int[], string>();
            Dictionary<int[], string> stringDic = new Dictionary<int[], string>();
            bool b_是否有值 = true;
            #region SQL
            TimerTasks mmtk = new TimerTasks();
            string mmSQL = mmtk.SqlmmDt(number);
            #endregion

            DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
            if (mmDT.Rows.Count <= 0)
            {
                b_是否有值 = false;
            }
            int sum = 500;
            #region  代制待发数据处理旧

            Dictionary<string, List<string>> s_代制总数据 = new Dictionary<string, List<string>>();
            Dictionary<string, List<string>> s_代发总数据 = new Dictionary<string, List<string>>();
            Dictionary<string, List<string>> s_在制总数据 = new Dictionary<string, List<string>>();

            Dictionary<string, List<string>> s_设备总数居 = new Dictionary<string, List<string>>();

            DataTable dt_当前班次工单号 = fun_today();
            Dictionary<string, string> s_库位A = new Dictionary<string, string>();
            Dictionary<string, string> s_上架 = new Dictionary<string, string>();
            string s_51 = "";
            if (b_是否有值 == true)
            {
                // Thread.Sleep(1000);
                DataTable dt_在制 = getMake(mmDT.Rows[0]["工单号"].ToString());
                foreach (DataRow dr in dt_在制.Rows)
                {
                    if (dr["WIP库位A结存"].ToString() == "")
                    {
                        dr["WIP库位A结存"] = 0;
                    }
                    if (dr["WIP库位B结存"].ToString() == "")
                    {
                        dr["WIP库位B结存"] = 0;
                    }
                    double sxss = double.Parse(dr["WIP库位A结存"].ToString()) + double.Parse(dr["WIP库位B结存"].ToString());
                    if (!s_库位A.ContainsKey(dr["工序"].ToString()))
                    {
                        s_库位A.Add(dr["工序"].ToString(), sxss.ToString());
                        s_上架.Add(dr["工序"].ToString(), dr["生产库位结存"].ToString());
                    }


                    if (dr["工序"].ToString() == "50")
                    {
                        if (dr["入库汇总"].ToString() != "")
                        {
                            if (dr["出库汇总"].ToString() == "")
                            {
                                dr["出库汇总"] = "0";
                            }

                            int xx = System.Math.Abs(int.Parse(dr["出库汇总"].ToString()));
                            s_51 = xx.ToString();
                        }
                        else
                        {
                            s_51 = "0";
                        }
                    }
                }


                string[] nums = { "4", "5", "10", "20", "30", "40", "50" };
                //string[] nums = { "10", "20", "30"};
                double s_所有数量 = 0;

                for (int i = 1; i < nums.Length; i++)
                {
                    string sqlWhere = "";

                    sqlWhere += string.Format("工序='{0}'", nums[i].ToString());
                    DataRow[] dr_在制 = dt_在制.Select(sqlWhere);
                    if (dr_在制.Length > 0)
                    {
                        s_所有数量 = double.Parse(dr_在制[0]["在制数量"].ToString());
                    }

                    double do_代制 = 0;
                    double do_代发 = 0;

                    DataTable d_代发 = new DataTable();
                    double t_差 = 0;
                    List<string> s_代制数据 = new List<string>();
                    List<string> s_代发数据 = new List<string>();
                    List<string> s_在制数量 = new List<string>();
                    List<string> s_设备名称 = new List<string>();
                    DataRow[] dr_工单号 = dt_当前班次工单号.Select(string.Format("Processingnumber='{0}' and Processname='{1}' ", number, nums[i]));
                    double 盘数 = fun_整(s_所有数量 / Convert.ToInt32(mmDT.Rows[0]["每盘数量"]));

                    string qsl = string.Format(@"select 每盘数量 from PMC_WIP生产计划 where 工单号='{0}' and 产品型号='{1}'  and 工序='4'", number, mmDT.Rows[0]["产品型号"].ToString());
                    DataTable tdt = DataFactory.Database().FindTableBySql(qsl);
                    if (tdt.Rows.Count > 0)
                    {
                        sum = Convert.ToInt32(tdt.Rows[0]["每盘数量"]);
                    }
                    if (dr_工单号.Length > 0)
                    {
                        for (int k = 0; k < dr_工单号.Length; k++)
                        {
                            DataRow dr = dr_工单号[k];
                            s_设备名称.Add(dr["Devicename"].ToString());
                            string s_代发 = string.Format(@" 
                            select count(*) from MFG_ProductInfo
                            where jobNum in (select ControlCode from OA_PMCSCPG  where id='{5}') and 
                            dateTime>=
                            (select top 1 a.登记时间 from PMC_WIP进出登记记录 a left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID where 产品型号='{1}' and 工序='{4}' and a.登记类型='出' order by a.登记时间 desc)  
                            ", DateTime.Now.ToShortDateString(), mmDT.Rows[0]["产品型号"].ToString(), number, nums[i].ToString(), nums[i - 1].ToString(), dr["id"].ToString());
                            d_代发 = DataFactory.Database().FindTableBySql(s_代发);
                            do_代发 = double.Parse(d_代发.Rows[0][0].ToString());

                            #region 在制数量判断

                            string sql = string.Format("select  top 1 * from MFG_ProductInfo  where   jobNum='{0}'    order by  dateTime desc", dr["Controlcode"].ToString());
                            DataTable dt_new = DataFactory.Database().FindTableBySql(sql);
                            int zZhi = 0;
                            if (dt_new.Rows.Count > 0)
                            {
                                t_差 = timespan(DateTime.Parse(dt_new.Rows[0]["dateTime"].ToString()));
                                if (t_差 <= 20 && t_差 > 0)
                                {
                                    if (dr["Devicename"].ToString() == "五轴（巨浪）")
                                    {
                                        s_在制数量.Add("2");
                                        zZhi = 2;
                                    }
                                    else
                                    {
                                        s_在制数量.Add("1");
                                        zZhi = 1;
                                    }
                                }
                                else if (t_差 < 0)
                                {
                                    s_在制数量.Add("0");
                                }
                            }
                            else
                            {
                                s_在制数量.Add("0");
                            }
                            #endregion
                            #region


                            if (dr_在制.Length > 0)
                            {
                                //if (true)
                                //{

                                //}
                                int i_工单数量 = dr_工单号.Length;

                                if (dr_在制[0]["在制数量"].ToString() == "0")
                                {
                                    do_代制 = 0;
                                    do_代发 = 0;
                                    s_代制数据.Add(do_代制.ToString());

                                }
                                else if (i_工单数量 == 1)
                                {
                                    do_代制 = double.Parse(dr_在制[0]["在制数量"].ToString()) - do_代发 - zZhi;
                                    s_代制数据.Add(do_代制.ToString());
                                }
                                else if (i_工单数量 > 1)//工单数=整数 且不唯一
                                {
                                    //if (代发_一次==true)
                                    //{



                                    if (盘数 > i_工单数量)
                                    {
                                        if (k < 盘数)
                                        {
                                            if (nums[i].ToString() == "5")
                                            {
                                                do_代制 = sum - do_代发 - zZhi;
                                                s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                            }
                                            else
                                            {
                                                do_代制 = Convert.ToInt32(mmDT.Rows[0]["每盘数量"]) - do_代发 - zZhi;
                                                s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                            }

                                        }
                                        else if (k == 盘数)
                                        {
                                            do_代制 = s_所有数量 - do_代发 - zZhi;
                                        }
                                    }
                                    else if (盘数 == i_工单数量)
                                    {
                                        if (k + 1 < 盘数)
                                        {
                                            if (nums[i].ToString() == "5")
                                            {
                                                do_代制 = sum - do_代发 - zZhi;
                                                s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                            }
                                            else
                                            {
                                                do_代制 = Convert.ToInt32(mmDT.Rows[0]["每盘数量"]) - do_代发 - zZhi;
                                                s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                            }

                                        }
                                        else if (k + 1 == 盘数)
                                        {
                                            do_代制 = s_所有数量 - do_代发 - zZhi;
                                        }
                                    }
                                    else if (盘数 < i_工单数量)
                                    {
                                        if (k + 1 <= 盘数)
                                        {
                                            if (nums[i].ToString() == "5")
                                            {

                                                do_代制 = sum - do_代发 - zZhi;
                                                s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                            }
                                            else
                                            {
                                                do_代制 = Convert.ToInt32(mmDT.Rows[0]["每盘数量"]) - do_代发 - zZhi;
                                                s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                            }

                                        }
                                        else if (k + 1 > 盘数)
                                        {
                                            do_代制 = 0 - do_代发 - zZhi;
                                        }
                                    }
                                    s_代制数据.Add(do_代制.ToString());
                                }
                                else
                                {
                                    do_代制 = double.Parse(dr_在制[0]["在制数量"].ToString()) - do_代发;
                                    s_代制数据.Add(do_代制.ToString());
                                }
                                s_代发数据.Add(do_代发.ToString());
                            }
                            #endregion

                        }

                    }
                    #region
                    else
                    {
                        string s_代发 = string.Format(@" 
select count(*) from MFG_ProductInfo
where jobNum in (select ControlCode from OA_PMCSCPG where Datework='{0}' and Shift='A' and Partnumber='{1}' and Processingnumber='{2}'
and Processname='{3}' and Machineplatform <> 'CC-07-051') and 
dateTime>=
(select top 1 a.登记时间 from PMC_WIP进出登记记录 a left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID where 产品型号='{1}' and 工序='{4}' and a.登记类型='出' order by a.登记时间 desc)  
", DateTime.Now.ToShortDateString(), mmDT.Rows[0]["产品型号"].ToString(), number, nums[i].ToString(), nums[i - 1].ToString());
                        d_代发 = DataFactory.Database().FindTableBySql(s_代发);

                        if (dr_在制.Length > 0)
                        {
                            do_代发 = double.Parse(d_代发.Rows[0][0].ToString());
                            if (dr_在制[0]["在制数量"].ToString() == "0")
                            {
                                do_代制 = 0;
                                do_代发 = 0;
                            }
                            else
                            {
                                do_代制 = double.Parse(dr_在制[0]["在制数量"].ToString()) - do_代发;
                            }
                            do_代制 = double.Parse(do_代制.ToString());
                            do_代发 = double.Parse(do_代发.ToString());


                            s_代制数据.Add(do_代制.ToString());
                            s_代发数据.Add(do_代发.ToString());
                        }
                    }

                    #endregion

                    s_设备总数居.Add(nums[i].ToString(), s_设备名称);
                    s_代制总数据.Add(nums[i].ToString(), s_代制数据);
                    s_代发总数据.Add(nums[i].ToString(), s_代发数据);
                    s_在制总数据.Add(nums[i].ToString(), s_在制数量);
                }
            }
            #endregion
            #region  代制待发数据处理
            Dictionary<int[], Dictionary<string, string>> diAll = new Dictionary<int[], Dictionary<string, string>>();
            SBBHSZ(mmDT.Rows[0]["产品型号"].ToString(), number);
            string sqls1 = string.Format(" select * from Base_量产订单设备GY", number);

            DataTable dtg = DataFactory.Database().FindTableBySql(sqls1);
            string sqlZz = "";
            string CWsql = string.Format(@"select * from PMC_WIP生产计划 where 工单号='{0}'", mmDT.Rows[0]["工单号"].ToString());
            DataTable CWdt = DataFactory.Database().FindTableBySql(CWsql);
            for (int u = 0; u < dtg.Rows.Count; u++)
            {
                List<string> s_代制数据 = new List<string>();
                List<string> s_代发数据 = new List<string>();
                List<string> s_在制数量 = new List<string>();
                List<string> s_设备名称 = new List<string>();
                bool types = true;
                if (CWdt.Rows[0]["产品类型"].ToString() == "SWA")
                {
                    if (dtg.Rows[u]["gx"].ToString() == "50")
                    {
                        types = false;
                    }

                }
                if (types && (dtg.Rows[u]["gx"].ToString() == "4" || dtg.Rows[u]["gx"].ToString() == "5" || dtg.Rows[u]["gx"].ToString() == "50" || dtg.Rows[u]["gx"].ToString() == "10"))
                {
                    string gxs = dtg.Rows[u]["gx"].ToString();
                    if (dtg.Rows[u]["gx"].ToString() == "50")
                    {
                        gxs = "40";
                    }
                    if (CWdt.Rows[0]["产品类型"].ToString() == "SWA")
                    {


                        if (dtg.Rows[u]["gx"].ToString() == "10")
                        {
                            gxs = "5";
                        }
                    }
                    else
                    {
                        if (dtg.Rows[u]["gx"].ToString() == "5")
                        {
                            gxs = "4";
                        }
                    }
                    sqlZz = string.Format(@"select -mpsl-(  select  isnull( sum(进出数量),0) from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}'   and 工序='{3}' and 工单号='{1}'  and 登记类型='出' 
  ) - isnull( (select SUM(登记数量) from 物料_问题物料登记记录 a
 left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID  where 产品型号='{0}'   and 工序='{2}' and 工单号='{1}' and a.生产计划ID=b.生产计划ID  and a.登记类型 in( '调试','可疑','不合格')   ),0)  sl from (
 select isnull( sum(进出数量),0) as mpsl from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}' and 登记类型 in ('入','交班') and 工序='{2}' and 工单号='{1}'
 ) t ", mmDT.Rows[0]["产品型号"].ToString(), number, dtg.Rows[u]["gx"].ToString(), gxs);
                }
                else
                {
                    TimerTasks tim = new TimerTasks();
                    string dqgx = dtg.Rows[u]["gx"].ToString();
                    string qzgx = "";
                    qzgx = tim.LxBind(dqgx, qzgx, mmDT.Rows[0]["工单号"].ToString());
                    sqlZz = string.Format(@"  select isnull( -mpsl- (  select  isnull( sum(进出数量),0) from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}'   and 工序='{1}' and 工单号='{2}'  and 登记类型='出' and 设备编号='{3}'
  )-(select top 1  (isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '调试' and 设备名称='{3}'),0)+isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '可疑'  and 设备名称='{3}'),0)+isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '不合格' and 设备名称='{3}'),0)) as zzz
from PMC_WIP生产计划 t where 1=1  and 工单号 ='{2}' and 工序='{4}' ),0)+( select isnull( sum(CONVERT(int, xhl)),0) from PMC_核数库存 where jgd='{2}' and gx='{4}' and sbbh='{3}')  sl  from (
 select isnull(sum(进出数量),0) as mpsl from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}' and 登记类型 in ('入','交班') and 工序='{4}' and 工单号='{2}' and 设备编号='{3}'
 ) t ", mmDT.Rows[0]["产品型号"].ToString(), qzgx, number, dtg.Rows[u]["sbbh"].ToString(), dqgx);
                    //                   sqlZz = string.Format(@"select sbb,-isnull( mpsl+(  select  sum(进出数量) from PMC_WIP生产计划 a
                    //left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
                    //where 产品型号='{1}'   and 工序='{3}' and 工单号='{2}'  and 登记类型='出' and 设备编号=sbb
                    //  group by 设备编号),0) sl from (
                    //select 设备编号 sbb,sum(进出数量) as mpsl from PMC_WIP生产计划 a 
                    //left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
                    //where 产品型号='{1}' and 登记类型 in ('入','交班') and 工序='{4}' and 工单号='{2}'
                    // group by 设备编号 ) t where sbb='{0}'", dtg.Rows[u]["sbbh"].ToString(), mmDT.Rows[0]["产品型号"].ToString(), number, qzgx, dqgx);
                }

                DataTable dtZzz = DataFactory.Database().FindTableBySql(sqlZz);//总在制
                int dzsl = 0;
                if (DataHelper.IsExistRows(dtZzz))
                {
                    dzsl = Convert.ToInt32(dtZzz.Rows[0]["sl"]);//待制数量
                }

                string sqlzzs = string.Format(@"	select isnull(zz,0) zz from OA_PMCSCPG  WHERE  Partnumber='{0}' and Processingnumber='{1}' and Processname='{2}' and Machineplatform='{3}' and   Datework='{4}'", mmDT.Rows[0]["产品型号"].ToString(), number, dtg.Rows[u]["gx"].ToString(), dtg.Rows[u]["sbbh"].ToString(), DateTime.Now.ToString("yyyy-MM-dd"));  //找当前设备当前班次当前工序加工单件码是否存在派工单然后取主轴数据即在制数据
                DataTable dtzzs = DataFactory.Database().FindTableBySql(sqlzzs);
                int zzsl = 0;//在制数量---主轴数
                if (DataHelper.IsExistRows(dtzzs))
                {
                    zzsl = Convert.ToInt32(dtzzs.Rows[0]["zz"]);
                }

                //寻找当前有开门关门多少次，依据最后一盘出来的时间领料时间
                string sqlDF = string.Format(@"select count(*) num from MFG_ProductInfo
  where jobNum =(
  select devicenumber from [10.2.50.27].myoa.dbo.t_me_device where sbbh='1WZ-03-046') and  dateTime>=
  (select top 1 a.登记时间 from PMC_WIP进出登记记录 a left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID where b.工单号='{0}'
  and 产品型号='{1}' and 设备编号='{2}' and 工序='{3}' and a.登记类型='出' order by a.登记时间 desc )
                            ", number, mmDT.Rows[0]["产品型号"].ToString(), dtg.Rows[u]["sbbh"].ToString(), dtg.Rows[u]["gx"].ToString());
                int dfsl = 0;
                DataTable dtdf = DataFactory.Database().FindTableBySql(sqlDF);
                dfsl = Convert.ToInt32(dtdf.Rows[0]["num"]);//待发数量
                if (CWdt.Rows[0]["产品类型"].ToString() == "SWA")
                {
                    if (true)
                    {

                        dzsl = dzsl - zzsl - dfsl;//得到待制数量
                        if ((dzsl + zzsl + dfsl) != 0)
                        {
                            stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "OP" + dtg.Rows[u]["gx"].ToString());//工序
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]), Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dtg.Rows[u]["sbmc"].ToString());//设备名称
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 1, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dzsl.ToString());//待制
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 2, +Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, zzsl.ToString());//在制
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 3, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dfsl.ToString());//待发
                        }
                        else
                        {
                            stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "OP" + dtg.Rows[u]["gx"].ToString());//工序
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]), Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dtg.Rows[u]["sbmc"].ToString());//设备名称
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 1, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "0");//待制
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 2, +Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "0");//在制
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 3, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "0");//待发
                        }
                    }
                    else
                    {
                        //stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "OP" + dtg.Rows[u]["gx"].ToString());//工序
                        //stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]), Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dtg.Rows[u]["sbmc"].ToString());//设备名称
                    }
                }
                else
                {
                    if (dtg.Rows[u]["gx"].ToString() != "50")
                    {
                        dzsl = dzsl - zzsl - dfsl;//得到待制数量
                    }
                    if (dtg.Rows[u]["gx"].ToString() != "4" && dtg.Rows[u]["gx"].ToString() != "50")
                    {
                        if ((dzsl + zzsl + dfsl) != 0)
                        {
                            stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "OP" + dtg.Rows[u]["gx"].ToString());//工序
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]), Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dtg.Rows[u]["sbmc"].ToString());//设备名称
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 1, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dzsl.ToString());//待制
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 2, +Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, zzsl.ToString());//在制
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 3, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dfsl.ToString());//待发
                        }
                        else
                        {
                            stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "OP" + dtg.Rows[u]["gx"].ToString());//工序
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]), Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dtg.Rows[u]["sbmc"].ToString());//设备名称
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 1, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "0");//待制
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 2, +Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "0");//在制
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 3, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "0");//待发
                        }
                    }
                    else
                    {
                        stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "OP" + dtg.Rows[u]["gx"].ToString());//工序
                        stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]), Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dtg.Rows[u]["sbmc"].ToString());//设备名称
                    }
                }

            }

            #endregion

            int dz5 = 0;
          
            int dz20 = 0;
            int dz30 = 0;
            int dz40 = 0;
            int dz50 = 0;
         
            if (b_是否有值 == true)
            {
                #region 左侧部分
                stringDic.Add(new int[] { 2, 1 }, number);//工单号	
                stringDic.Add(new int[] { 3, 1 }, mmDT.Rows[0]["产品型号"].ToString());//产品 P/C	
                                                                              
                TimerTasks ks = new TimerTasks();
                string jkcsql = string.Format(@"   select jlsl from PMC_ProductionGreenLight where SaleNum='{0}'", number);
                DataTable jkcdt = DataFactory.Database().FindTableBySql(jkcsql);

                stringDic.Add(new int[] { 7, 8 }, ks.WIP旧库存(mmDT.Rows[0]["产品型号"].ToString(), number).ToString());
                int xqlTemp = Convert.ToInt32(jkcdt.Rows[0]["jlsl"]) - ks.WIP旧库存(mmDT.Rows[0]["产品型号"].ToString(), number);
                if (xqlTemp < 0)
                {
                    stringDic.Add(new int[] { 4, 2 },"0");//订单量（个）	
                }
                else
                {
                    stringDic.Add(new int[] { 4, 2 }, xqlTemp.ToString());//订单量（个）	
                }
                
                stringDic.Add(new int[] { 2, 13 }, mmDT.Rows[0]["待出货"] != DBNull.Value ? mmDT.Rows[0]["待出货"].ToString() : "0");//OP04 待发（个）	
                stringDic.Add(new int[] { 86, 0 }, mmDT.Rows[0]["累积出货台账"] != DBNull.Value ? mmDT.Rows[0]["累积出货台账"].ToString() : "0");//OP04 累积出货台账（个）	

                string gxsql = string.Format(@"select (select sum(进出数量) from PMC_WIP进出登记记录 a where (经手人 not like '%孙少凯%' or 经手人 is null) and a.生产计划id=b.生产计划id  and 登记类型='入') sl,* from PMC_WIP生产计划 b where 工单号='{0}' and (工序='4'or 工序='5')  order by 工序 asc", number);
                DataTable gxdt = DataFactory.Database().FindTableBySql(gxsql);

                stringDic.Add(new int[] { 3, 14 }, gxdt.Rows[0]["sl"] != DBNull.Value ? gxdt.Rows[0]["sl"].ToString() : "0");//OP04 累积出货台账（个）	

                stringDic.Add(new int[] { 2, 5 }, mmDT.Rows[0]["耗损率"].ToString());
                stringDic.Add(new int[] { 4, 5 }, mmDT.Rows[0]["切割棒料"].ToString());
                string sqlsss = string.Format(@"select * from PMC_WIP生产计划 where 产品型号='{0}' and 工单号='{1}' ", mmDT.Rows[0]["产品型号"].ToString(), number);
                DataTable sts = DataFactory.Database().FindTableBySql(sqlsss);
                stringDic.Add(new int[] { 3, 8 }, sts.Rows[0]["每盘数量"].ToString());
                #endregion

                // WIP旧库存
                string hssql = string.Format(@"select isnull(( select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='4')
,0) p4,isnull(( select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='5')
,0) p5,isnull( (select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='20')
,0) p20,isnull(( select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='30')
,0) p30,isnull( (select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='40')
,0) p40,isnull( (select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='50')
,0) p50 
	  ", number);
                DataTable hsdts = DataFactory.Database().FindTableBySql(hssql);
                stringDic.Add(new int[] { 7, 1 }, hsdts.Rows[0]["p4"].ToString());
                stringDic.Add(new int[] { 7, 2 }, hsdts.Rows[0]["p5"].ToString());
                stringDic.Add(new int[] { 7, 4 }, hsdts.Rows[0]["p20"].ToString());
                stringDic.Add(new int[] { 7, 5 }, hsdts.Rows[0]["p30"].ToString());
                stringDic.Add(new int[] { 7, 6 }, hsdts.Rows[0]["p40"].ToString());
                stringDic.Add(new int[] { 7, 7 }, hsdts.Rows[0]["p50"].ToString());

                #region 库位WIP仓储量 - OP04~51（个）
                if (CWdt.Rows[0]["产品类型"].ToString() == "SWA")
                {
                    stringDic.Add(new int[] { 88, 0 }, mmDT.Rows[0]["WIP仓储量OP05"].ToString());
                    stringDic.Add(new int[] { 89, 0 }, mmDT.Rows[0]["WIP仓储量OP10"].ToString());
                    stringDic.Add(new int[] { 90, 0 }, mmDT.Rows[0]["WIP仓储量OP20"].ToString());
                    //stringDic.Add(new int[] { 91, 0 }, mmDT.Rows[0]["WIP仓储量OP50"].ToString());
                    stringDic.Add(new int[] { 92, 0 }, mmDT.Rows[0]["WIP仓储量OP60"].ToString());
                    stringDic.Add(new int[] { 29, 1 }, mmDT.Rows[0]["WIP仓储量OP70"].ToString());
                }
                else
                {
                    stringDic.Add(new int[] { 87, 0 }, mmDT.Rows[0]["WIP仓储量OP04"].ToString());
                    stringDic.Add(new int[] { 88, 0 }, mmDT.Rows[0]["WIP仓储量OP05"].ToString());
                    stringDic.Add(new int[] { 89, 0 }, mmDT.Rows[0]["WIP仓储量OP10"].ToString());
                    stringDic.Add(new int[] { 90, 0 }, mmDT.Rows[0]["WIP仓储量OP20"].ToString());
                    stringDic.Add(new int[] { 91, 0 }, mmDT.Rows[0]["WIP仓储量OP30"].ToString());
                    stringDic.Add(new int[] { 92, 0 }, mmDT.Rows[0]["WIP仓储量OP40"].ToString());
                    stringDic.Add(new int[] { 29, 1 }, mmDT.Rows[0]["WIP仓储量OP50"].ToString());
                }
                if (s_51 == "")
                {
                    s_51 = "0";//已出货（个）	
                }
                //    stringDic.Add(new int[] { 29, 1 }, s_51);
                #endregion


                #region  上架
                int sjnum = 0;
                sjnum += Convert.ToInt32(mmDT.Rows[0]["新上架OP05"] != DBNull.Value ? mmDT.Rows[0]["新上架OP05"].ToString() : "0");
                sjnum += Convert.ToInt32(mmDT.Rows[0]["新上架OP10"] != DBNull.Value ? mmDT.Rows[0]["新上架OP10"].ToString() : "0");
                sjnum += Convert.ToInt32(mmDT.Rows[0]["新上架OP20"] != DBNull.Value ? mmDT.Rows[0]["新上架OP20"].ToString() : "0");
                sjnum += Convert.ToInt32(mmDT.Rows[0]["新上架OP30"] != DBNull.Value ? mmDT.Rows[0]["新上架OP30"].ToString() : "0");
                sjnum += Convert.ToInt32(mmDT.Rows[0]["新上架OP40"] != DBNull.Value ? mmDT.Rows[0]["新上架OP40"].ToString() : "0");
                sjnum += Convert.ToInt32(mmDT.Rows[0]["新上架OP50"] != DBNull.Value ? mmDT.Rows[0]["新上架OP50"].ToString() : "0");
                if (sjnum > 0)
                {
                    return false;
                }
                stringDic.Add(new int[] { 14, 1 }, mmDT.Rows[0]["新上架OP05"] != DBNull.Value ? mmDT.Rows[0]["新上架OP05"].ToString() : "0");
                stringDic.Add(new int[] { 14, 2 }, mmDT.Rows[0]["新上架OP10"] != DBNull.Value ? mmDT.Rows[0]["新上架OP10"].ToString() : "0");
                stringDic.Add(new int[] { 14, 3 }, mmDT.Rows[0]["新上架OP20"] != DBNull.Value ? mmDT.Rows[0]["新上架OP20"].ToString() : "0");
                stringDic.Add(new int[] { 14, 4 }, mmDT.Rows[0]["新上架OP30"] != DBNull.Value ? mmDT.Rows[0]["新上架OP30"].ToString() : "0");
                stringDic.Add(new int[] { 14, 5 }, mmDT.Rows[0]["新上架OP40"] != DBNull.Value ? mmDT.Rows[0]["新上架OP40"].ToString() : "0");
                stringDic.Add(new int[] { 14, 6 }, mmDT.Rows[0]["新上架OP50"] != DBNull.Value ? mmDT.Rows[0]["新上架OP50"].ToString() : "0");
                #endregion

                #region 调试
                SBBHSZ(mmDT.Rows[0]["产品型号"].ToString(), number);
                string ssql = string.Format(@"	select isnull( zb,99) zb,isnull( sum(zs),0)   zs from(
	select (select top 1 xzb from Base_量产订单设备GY where sbbh=设备名称) zb,登记数量 zs  from 物料_问题物料登记记录 a
	left join PMC_WIP生产计划 b on a.生产计划ID= b.生产计划ID  where b.工单号='{0}'and 登记类型='调试' ) t group by zb", number);
                DataTable sls = DataFactory.Database().FindTableBySql(ssql);

                if (sls.Rows.Count > 0)
                {
                    for (int i = 0; i < sls.Rows.Count; i++)
                    {
                        stringDic.Add(new int[] { 15, Convert.ToInt32(sls.Rows[i]["zb"]) }, sls.Rows[i]["zs"].ToString());
                    }
                }
                dz5 += Convert.ToInt32(mmDT.Rows[0]["调试OP05"] != DBNull.Value ? mmDT.Rows[0]["调试OP05"].ToString() : "0");
                dz20 += Convert.ToInt32(mmDT.Rows[0]["调试OP20"] != DBNull.Value ? mmDT.Rows[0]["调试OP20"].ToString() : "0");
                dz30 += Convert.ToInt32(mmDT.Rows[0]["调试OP30"] != DBNull.Value ? mmDT.Rows[0]["调试OP30"].ToString() : "0");
                dz40 += Convert.ToInt32(mmDT.Rows[0]["调试OP40"] != DBNull.Value ? mmDT.Rows[0]["调试OP40"].ToString() : "0");

                #endregion

                #region 可疑
                SBBHSZ(mmDT.Rows[0]["产品型号"].ToString(), number);
                ssql = string.Format(@"	select isnull( zb,99) zb,isnull( sum(zs),0)   zs from(
	select (select top 1 xzb from Base_量产订单设备GY where sbbh=设备名称) zb,登记数量 zs  from 物料_问题物料登记记录 a
	left join PMC_WIP生产计划 b on a.生产计划ID= b.生产计划ID  where b.工单号='{0}'and 登记类型='可疑' ) t group by zb", number);
                sls = DataFactory.Database().FindTableBySql(ssql);
                if (sls.Rows.Count > 0)
                {
                    for (int i = 0; i < sls.Rows.Count; i++)
                    {
                        if (Convert.ToInt32(sls.Rows[i]["zs"]) > 0)
                        {
                            return false;
                        }
                        stringDic.Add(new int[] { 16, Convert.ToInt32(sls.Rows[i]["zb"]) }, sls.Rows[i]["zs"].ToString());
                    }
                }
                dz5 += Convert.ToInt32(mmDT.Rows[0]["可疑OP05"] != DBNull.Value ? mmDT.Rows[0]["可疑OP05"].ToString() : "0");
                dz20 += Convert.ToInt32(mmDT.Rows[0]["可疑OP20"] != DBNull.Value ? mmDT.Rows[0]["可疑OP20"].ToString() : "0");
                dz30 += Convert.ToInt32(mmDT.Rows[0]["可疑OP30"] != DBNull.Value ? mmDT.Rows[0]["可疑OP30"].ToString() : "0");
                dz40 += Convert.ToInt32(mmDT.Rows[0]["可疑OP40"] != DBNull.Value ? mmDT.Rows[0]["可疑OP40"].ToString() : "0");
                dz50 += Convert.ToInt32(mmDT.Rows[0]["可疑OP50"] != DBNull.Value ? mmDT.Rows[0]["可疑OP50"].ToString() : "0");
                #endregion

                #region 不合格
                SBBHSZ(mmDT.Rows[0]["产品型号"].ToString(), number);
                ssql = string.Format(@"	select isnull( zb,99) zb,isnull( sum(zs),0)   zs from(
	select (select top 1 xzb from Base_量产订单设备GY where sbbh=设备名称) zb,登记数量 zs  from 物料_问题物料登记记录 a
	left join PMC_WIP生产计划 b on a.生产计划ID= b.生产计划ID  where b.工单号='{0}'and 登记类型='不合格' ) t group by zb", number);
                sls = DataFactory.Database().FindTableBySql(ssql);
                if (sls.Rows.Count > 0)
                {
                    for (int i = 0; i < sls.Rows.Count; i++)
                    {
                        stringDic.Add(new int[] { 17, Convert.ToInt32(sls.Rows[i]["zb"]) }, sls.Rows[i]["zs"].ToString());
                    }
                }
                dz5 += Convert.ToInt32(mmDT.Rows[0]["不合格OP05"] != DBNull.Value ? mmDT.Rows[0]["不合格OP05"].ToString() : "0");
                dz20 += Convert.ToInt32(mmDT.Rows[0]["不合格OP20"] != DBNull.Value ? mmDT.Rows[0]["不合格OP20"].ToString() : "0");
                dz30 += Convert.ToInt32(mmDT.Rows[0]["不合格OP30"] != DBNull.Value ? mmDT.Rows[0]["不合格OP30"].ToString() : "0");
                dz40 += Convert.ToInt32(mmDT.Rows[0]["不合格OP40"] != DBNull.Value ? mmDT.Rows[0]["不合格OP40"].ToString() : "0");
                //  dz50 += Convert.ToInt32(mmDT.Rows[0]["不合格OP50"] != DBNull.Value ? mmDT.Rows[0]["不合格OP50"].ToString() : "0");
                //stringDic.Add(new int[] { 17, 2 }, mmDT.Rows[0]["不合格OP05"] != DBNull.Value ? mmDT.Rows[0]["不合格OP05"].ToString() : "0");
                //stringDic.Add(new int[] { 17, 4 }, mmDT.Rows[0]["不合格OP10"] != DBNull.Value ? mmDT.Rows[0]["不合格OP10"].ToString() : "0");
                //stringDic.Add(new int[] { 17, 7 }, mmDT.Rows[0]["不合格OP20"] != DBNull.Value ? mmDT.Rows[0]["不合格OP20"].ToString() : "0");
                //stringDic.Add(new int[] { 17, 13 }, mmDT.Rows[0]["不合格OP30"] != DBNull.Value ? mmDT.Rows[0]["不合格OP30"].ToString() : "0");
                //stringDic.Add(new int[] { 17, 15 }, mmDT.Rows[0]["不合格OP40"] != DBNull.Value ? mmDT.Rows[0]["不合格OP40"].ToString() : "0");
                //   stringDic.Add(new int[] { 17, 16 }, mmDT.Rows[0]["不合格OP50"] != DBNull.Value ? mmDT.Rows[0]["不合格OP50"].ToString() : "0");
                #endregion

            }
            else
            {

            }
            return true;
        }

        public void JCDJBind(string JGD)
        {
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
            StringBuilder sb = new StringBuilder();
            sb.Append("<table  style=\"" + gridtableStyle + "\">");
            sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
            sb.Append("<th style='" + thStyle + "'>(刀具、夹具、工装)编号</th>");
            sb.Append("<th style='" + thStyle + "'>借出日期</th>");
            sb.Append("<th style='" + thStyle + "'>归还日期</th>");
            sb.Append("<th style='" + thStyle + "'>工单号</th>");
            sb.Append("<th style='" + thStyle + "'>姓名</th>");
            sb.Append("</tr>");
            string sql = string.Format(@"  select * from (
select ToolCode 刀具编号,planBacktime 预计归还日期,BackTime 实际归还日期,b.BorrowTime 借出日期 ,b.partCode 加工单,
(select top 1 username from [10.2.50.27].MYOA.dbo.S_User where ID=b.BorrowUser and UserName is not null ) 姓名 from  [10.2.50.27].MYOA.dbo.T_Crib_Tool a
left join [10.2.50.27].MYOA.dbo.T_Crib_Tool_Borrow b on a.ID=b.ToolId
  ) s where  加工单='{0}'    order by 借出日期 desc", JGD);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["刀具编号"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["借出日期"].ToString() + "</td>");
                    if (dt.Rows[i]["实际归还日期"].ToString() == "")
                    {
                       
                            sb.Append("<td style='" + tdStyle + "'>未</td>");
                        


                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["实际归还日期"].ToString() + "</td>");
                    }

                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["加工单"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["姓名"].ToString() + "</td>");
                    sb.Append("</tr>");
                }


            }
            else
            {
                sb.Append("<tr>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("</tr>");
            }

            sb.Append("</table>");
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "PMC@herm-archer.com", "lan.ji@herm-archer.com", "Liufu.Pan@herm-archer.com", "Yousong.Chen@herm-archer.com", "dongfei.cai@herm-archer.com", "lingxian.shen@herm-archer.com", "Kelly.Ye@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> {  "kyle.sun@herm-archer.com" }, null, "工单结束所借的刀具、夹具、工装(" + DateTime.Now.ToString("yy-MM-dd") + ")", "Hi  Team,<br/>以下是工单(" + JGD + ")借出的刀具、夹具、工装的最新状态。<br/>" + sb);
        }

        public ActionResult WHDJ(string KeyValue)
        {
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
            StringBuilder sb = new StringBuilder();
            sb.Append("<table  style=\"" + gridtableStyle + "\">");
            sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
            sb.Append("<th style='" + thStyle + "'>(刀具、夹具、工装)编号</th>");
            sb.Append("<th style='" + thStyle + "'>借出日期</th>");
            sb.Append("<th style='" + thStyle + "'>归还日期</th>");
            sb.Append("<th style='" + thStyle + "'>工单号</th>");
            sb.Append("<th style='" + thStyle + "'>姓名</th>");
            sb.Append("</tr>");
            YJDJ(KeyValue);
            string sql = string.Format(@"
select * from (
select ToolCode 刀具编号,planBacktime 预计归还日期,BackTime 实际归还日期,b.BorrowTime 借出日期 ,b.partCode 加工单,a.instate,
(select top 1 username from [10.2.50.27].MYOA.dbo.S_User where ID=b.BorrowUser and UserName is not null ) 姓名 from  [10.2.50.27].MYOA.dbo.T_Crib_Tool a
left join [10.2.50.27].MYOA.dbo.T_Crib_Tool_Borrow b on a.ID=b.ToolId and a.instate = 2 
  ) s where  加工单='{0}'  and 实际归还日期 is null order by 借出日期 desc", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {


                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["刀具编号"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["借出日期"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>未</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["加工单"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["姓名"].ToString() + "</td>");
                    sb.Append("</tr>");
                }
                sb.Append("</table>");

            }
            else
            {
                sb.Append("<tr>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
            }
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "PMC@herm-archer.com", "lan.ji@herm-archer.com", "liufu.pan@herm-archer.com" }, null, new List<string> { "kyle.sun@herm-archer.com" }, null, "工单结束未归还的刀具、夹具、工装(" + DateTime.Now.ToString("yy-MM-dd") + ")", "Hi  Team,<br/>以下是该工单(" + KeyValue + ")未归还的刀具、夹具、工装。<br/>" + sb);


            return Content(new JsonMessage { Success = true, Code = "1", Message = "发送成功！" }.ToString());
        }
        public void YJDJ(string JGD)
        {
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
            StringBuilder sb = new StringBuilder();
            sb.Append("<table  style=\"" + gridtableStyle + "\">");
            sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
            sb.Append("<th style='" + thStyle + "'>(刀具、夹具、工装)编号</th>");
            sb.Append("<th style='" + thStyle + "'>借出日期</th>");
            sb.Append("<th style='" + thStyle + "'>归还日期</th>");
            sb.Append("<th style='" + thStyle + "'>工单号</th>");
            sb.Append("<th style='" + thStyle + "'>姓名</th>");
            sb.Append("</tr>");
            string sql = string.Format(@"select * from (
select ToolCode 刀具编号,planBacktime 预计归还日期,BackTime 实际归还日期,b.BorrowTime 借出日期 ,b.partCode 加工单,
(select top 1 username from [10.2.50.27].MYOA.dbo.S_User where ID=b.BorrowUser and UserName is not null ) 姓名 from  [10.2.50.27].MYOA.dbo.T_Crib_Tool a
left join [10.2.50.27].MYOA.dbo.T_Crib_Tool_Borrow b on a.ID=b.ToolId
  ) s where  加工单='{0}'  order by 借出日期 desc", JGD);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["刀具编号"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["借出日期"].ToString() + "</td>");
                    if (dt.Rows[i]["实际归还日期"].ToString() == "")
                    {
                        sb.Append("<td style='" + tdStyle + "'>未</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["实际归还日期"].ToString() + "</td>");
                    }
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["加工单"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["姓名"].ToString() + "</td>");
                    sb.Append("</tr>");
                }
            }
            else
            {
                sb.Append("<tr>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("</tr>");
            }

            sb.Append("</table>");
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "PMC@herm-archer.com", "lan.ji@herm-archer.com","liufu.pan@herm-archer.com" }, null, new List<string> { "kyle.sun@herm-archer.com" }, null, "工单结束未归还的刀具、夹具、工装(" + DateTime.Now.ToString("yy-MM-dd") + ")", "Hi  Team,<br/>以下是工单(" + JGD + ")已借出的刀具、夹具、工装。<br/>" + sb);
        }
        public int JCDJBindTo(string JGD)
        {
            int num = 0;
            string sql = string.Format(@"
select * from (
select ToolCode 刀具编号,planBacktime 预计归还日期,BackTime 实际归还日期,b.BorrowTime 借出日期 ,b.partCode 加工单,a.instate,
(select top 1 username from [10.2.50.27].MYOA.dbo.S_User where ID=b.BorrowUser and UserName is not null ) 姓名 from  [10.2.50.27].MYOA.dbo.T_Crib_Tool a
left join [10.2.50.27].MYOA.dbo.T_Crib_Tool_Borrow b on a.ID=b.ToolId and a.instate = 2 
  ) s where  加工单='{0}' and 实际归还日期 is null order by 借出日期 desc", JGD);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {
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
                StringBuilder sb = new StringBuilder();
                sb.Append("<table  style=\"" + gridtableStyle + "\">");
                sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
                sb.Append("<th style='" + thStyle + "'>(刀具、夹具、工装)编号</th>");
                sb.Append("<th style='" + thStyle + "'>借出日期</th>");
                sb.Append("<th style='" + thStyle + "'>归还日期</th>");
                sb.Append("<th style='" + thStyle + "'>工单号</th>");
                sb.Append("<th style='" + thStyle + "'>姓名</th>");
                sb.Append("</tr>");

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["刀具编号"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["借出日期"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>未</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["加工单"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["姓名"].ToString() + "</td>");
                    sb.Append("</tr>");
                }
                sb.Append("</table>");
                num = 1;
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Liufu.Pan@herm-archer.com", "PMC@herm-archer.com", "lan.ji@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com",  "lingxian.shen@herm-archer.com","juana.xu@herm-archer.com" }, new List<string> {  "kyle.sun@herm-archer.com" }, null, "工单结束未归还的刀具、夹具、工装(" + DateTime.Now.ToString("yy-MM-dd") + ")", "Hi  Team,<br/>以下是工单(" + JGD + ")未归还的刀具、夹具、工装的最新状态。<br/>" + sb);
            }

            return num;
        }
        public ActionResult DataHSXT(string name, string type)
        {

            string typename = "";
            if (type == "1")
            {
                typename = "PMCState";
            }
            if (type == "2")
            {
                typename = "QAState";
            }
            if (type == "3")
            {
                typename = "MLTState";

            }
            string sesql = string.Format(@"select * from Base_HSXTGDB where {1}='1'and gdh='{0}' ", name, typename);
            DataTable dt = DataFactory.Database().FindTableBySql(sesql);
            if (dt.Rows.Count > 0)
            {
                return Content(new JsonMessage { Success = true, Code = "1", Message = "已确认、请勿重复操作！" }.ToString());
            }
            if (typename == "MLTState")
            {
                if (JCDJBindTo(name) == 1)
                {
                    return Content(new JsonMessage { Success = true, Code = "1", Message = "操作失败、该工单还有未归还的刀具、夹具、工装！" }.ToString());
                }
            }

            string tfsql = string.Format(@"select * from Base_HSXTGDB where gdh='{0}'", name);
            DataTable pmcdt = DataFactory.Database().FindTableBySql(tfsql);
            Base_HSXTGDB entity = DataFactory.Database().FindEntity<Base_HSXTGDB>(pmcdt.Rows[0]["id"].ToString());
            //更改逻辑

            if (typename == "PMCState")
            {
                string tsql = string.Format(@"   select * from PMC_ProductionGreenLight where SaleNum='{0}'  order by CreateDate desc", entity.gdh);
                DataTable sdts = DataFactory.Database().FindTableBySql(tsql);
                if (sdts.Rows.Count > 0)
                {
                    PMC_ProductionGreenLightController psmc = new PMC_ProductionGreenLightController();
                    bool isok = psmc.PMCZDGDSubmitForm(sdts.Rows[0]["id"].ToString());

                    if (isok == true)
                    {
                        DataFactory.Database().FindTableBySql(string.Format(@" update Base_HSXTGDB set PMCState='1'where gdh='{0}' ", entity.gdh));
                    }

                }
            }
            if (typename == "QAState")
            {
                int ys = 0;
                // tt.DownloadProductionOrderNumberExcel(entity.gdh, out ys, out bl);
                if (ys == 0)
                {
                    string kyj = string.Format(@"select * from (
select *, (select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '调试') as 调试件汇总,
 (select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '可疑') as 可疑件汇总,
  (select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '不合格') as 不合格件汇总
 from PMC_WIP生产计划 t where 1=1  ) s where 工单号='{0}' and 可疑件汇总>0", entity.gdh);
                    DataTable kydt = DataFactory.Database().FindTableBySql(kyj);
                    if (kydt.Rows.Count == 0)
                    {
                        string update = string.Format(@"  update Base_HSXTGDB set QAState='1' where gdh='{0}'", entity.gdh);
                        DataFactory.Database().FindTableBySql(update);
                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "yi.yang@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> {  "kyle.sun@herm-archer.com" }, null, "核数系统工单结束自动过灯通知(" + DateTime.Now.ToString("yy-MM-dd") + ")", "Hi  Team,<br/>产品件码：" + entity.cpxh + "<br/>工单号：" + entity.gdh + "<br/>QA、系统已检测您的条件满足、已自动过灯<br/>");
                        Thread.Sleep(1000);
                    }
                    else
                    {
                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "yi.yang@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, "核数系统工单结束自动过灯通知(" + DateTime.Now.ToString("yy-MM-dd") + ")", "Hi  Team,<br/>产品件码：" + entity.cpxh + "<br/>工单号：" + entity.gdh + "<br/>QA、系统已检测您的不条件满足、原因有可疑件。<br/>");
                        Thread.Sleep(1000);
                    }
                }
                else
                {
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "yi.yang@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, "核数系统工单结束自动过灯通知(" + DateTime.Now.ToString("yy-MM-dd") + ")", "Hi  Team,<br/>产品件码：" + entity.cpxh + "<br/>工单号：" + entity.gdh + "<br/>QA、系统已检测您的不条件满足、原因有遗失件。<br/>");
                    Thread.Sleep(1000);
                }
            }

            if (typename == "MLTState")
            {
                // if (entity.op04 == "0" && entity.op05 == "0" && entity.op20 == "0" && entity.op30 == "0" && entity.op40 == "0" && entity.op50 == "0")
                //  {
                string ssql = string.Format(@"
select * from (
select ToolCode 刀具编号,planBacktime 预计归还日期,BackTime 实际归还日期,b.BorrowTime 借出日期 ,b.partCode 加工单,a.instate,
(select top 1 username from [10.2.50.27].MYOA.dbo.S_User where ID=b.BorrowUser and UserName is not null ) 姓名 from  [10.2.50.27].MYOA.dbo.T_Crib_Tool a
left join [10.2.50.27].MYOA.dbo.T_Crib_Tool_Borrow b on a.ID=b.ToolId and a.instate = 2 
  ) s where  加工单='{0}' and 实际归还日期 is null order by 借出日期 desc", entity.gdh);
                DataTable tdt = DataFactory.Database().FindTableBySql(ssql);
                if (tdt.Rows.Count == 0)
                {
                    string update = string.Format(@"  update Base_HSXTGDB set MLTState='1' where gdh='{0}'", entity.gdh);
                    DataFactory.Database().FindTableBySql(update);

                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "PMC@herm-archer.com", "lan.ji@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> {  "kyle.sun@herm-archer.com" }, null, "核数系统工单结束自动过灯通知(" + DateTime.Now.ToString("yy-MM-dd") + ")", "Hi  Team,<br/>产品件码：" + entity.cpxh + "<br/>工单号：" + entity.gdh + "<br/>MTL、系统已检测您的条件满足、已自动过灯<br/>");
                    Thread.Sleep(1000);
                }
                else
                {
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "PMC@herm-archer.com", "lan.ji@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, "核数系统工单结束自动过灯通知(" + DateTime.Now.ToString("yy-MM-dd") + ")", "Hi  Team,<br/>产品件码：" + entity.cpxh + "<br/>工单号：" + entity.gdh + "<br/>MTL、系统已检测您的条件不满足、原因刀具未全部归还、请归还后手动确认。<br/>");
                    Thread.Sleep(1000);
                }

                // }
            }



            // string sql = string.Format(@"update Base_HSXTGDB set {1}='1' where gdh='{0}'", name, typename);
            //DataFactory.Database().FindTableBySql(sql);
            string mysql = string.Format(@"select * from Base_HSXTGDB where PMCState='1' and QAState='1' and MLTState='1' and gdh='{0}'", name);
            DataTable mydt = DataFactory.Database().FindTableBySql(mysql);
            if (mydt.Rows.Count > 0)
            {

                string del = string.Format(@"delete from MFG_SCLHJD where jdgdh='{0}'", mydt.Rows[0]["gdh"].ToString());
                DataFactory.Database().FindTableBySql(del);

                string sqls = string.Format(@"insert into MFG_SCLHJD values ('" + mydt.Rows[0]["gdh"].ToString() + "',0,'" + DateTime.Now.ToString("yyyy-MM-dd") + "')");
                DataFactory.Database().FindTableBySql(sqls);
                TimerTasks ss = new TimerTasks();
                //发送给财务
                ss.SelGDJSBG("", mydt.Rows[0]["id"].ToString(), mydt.Rows[0]["gdh"].ToString());
       

            }

            return Content(new JsonMessage { Success = true, Code = "1", Message = "确认成功！" }.ToString());
        }

        public ActionResult DataHSXTSY(string name, string type)
        {
            string sql = string.Format(@"select * from Base_HSXTGDB where id='{0}'", name);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (type == "1")
            {
                string upday = string.Format(@"update Base_HSXTGDB set FINState='1' where id='{0}'", name);
                DataFactory.Database().FindTableBySql(upday);
                TimerTasks ss = new TimerTasks();
                ss.SelGDJSBG("1", "", dt.Rows[0]["gdh"].ToString());

                string updateSql = string.Format("update PMC_WIP生产计划 set 是否关闭='{0}',关闭备注='{1}',关闭时间='{2}' where 工单号='{3}'", "是", "", DateTime.Now, dt.Rows[0]["gdh"].ToString());
                DataFactory.Database().ExecuteBySql(new StringBuilder(updateSql));
            }
            else
            {
                //发送给PMC
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Peter.Tang@herm-archer.com" }, null, new List<string> { "kyle.sun@herm-archer.com" }, null, "核数系统工单结束通知(" + DateTime.Now.ToString("yy-MM-dd") + ")", "Hi  PMC,<br/>您的提交的产品件码为：" + dt.Rows[0]["cpxh"].ToString() + "、工单号为：" + dt.Rows[0]["gdh"].ToString() + "以被财务驳回! 请联系财务。<br/><a href='http://localhost:8083/PMC/PMC_ProductionGreenLight/JSIndex'>点击进入处理</a>");
                return Content(new JsonMessage { Success = true, Code = "1", Message = "驳回成功！" }.ToString());
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = "确认成功！" }.ToString());
        }
        public ActionResult WIPBCSet(string KeyValue, string bc)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "无数据可操作。" : "编辑成功。";
                if (bc == "1")
                {
                    string updateSql = @"update PMC_WIP进出登记记录 set 班次='白'
 where (班次 is null or 班次='') and 登记时间>=CONVERT(varchar(100), 登记时间, 23)+' 08:30:00' and 登记时间<CONVERT(varchar(100), 登记时间, 23)+' 16:30:00' 

update PMC_WIP进出登记记录 set 班次='中'
 where (班次 is null or 班次='') and ((登记时间>=CONVERT(varchar(100), 登记时间, 23)+' 16:30:00' and 登记时间<CONVERT(varchar(100), 登记时间, 23)+' 23:59:59' ) or 
 (登记时间>=CONVERT(varchar(100), 登记时间, 23)+' 00:00:00' and 登记时间<CONVERT(varchar(100), 登记时间, 23)+' 00:30:00' ))

update PMC_WIP进出登记记录 set 班次='夜'
 where (班次 is null or 班次='') and 登记时间>=CONVERT(varchar(100), 登记时间, 23)+' 00:30:00' and 登记时间<CONVERT(varchar(100), 登记时间, 23)+' 08:30:00' 
";
                    IsOk = DataFactory.Database().ExecuteBySql(new StringBuilder(updateSql));
                }
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    string[] strKeyValue = KeyValue.Split(',');
                    for (int i = 0; i < strKeyValue.Length; i++)
                    {
                        string updateSql = string.Format("update PMC_WIP进出登记记录 set 班次='{0}' where 登记记录ID='{1}'", bc, strKeyValue[i]);
                        IsOk = DataFactory.Database().ExecuteBySql(new StringBuilder(updateSql));
                    }

                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult SubmitFormWIPF(PMC_WIP生产计划 entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                string sql = @"select * from PMC_ProductionGreenLight where salenum = '" + entity.工单号 + "'";
                DataTable dt = DataFactory.Database().FindTableBySql(sql);


                if (DataHelper.IsExistRows(dt))
                {
                    if (!string.IsNullOrEmpty(KeyValue))
                    {
                        PMC_WIP生产计划 Oldentity = DataFactory.Database().FindEntity<PMC_WIP生产计划>(KeyValue);//获取没更新之前实体对象
                        entity.生产计划ID = KeyValue;
                        IsOk = DataFactory.Database().Update<PMC_WIP生产计划>(entity);
                    }
                    else
                    {
                        string kdsql = string.Format(@"select (select kjrpc from PMC_ProState where Sid=a.id) zt from PMC_ProductionGreenLight a where SaleNum='{0}'", entity.工单号);
                        DataTable kddt = DataFactory.Database().FindTableBySql(kdsql);
                        if (kddt.Rows.Count>0)
                        {
                            if (kddt.Rows[0]["zt"].ToString()!="已同意")
                            {
                                   return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：此工单在生产开灯还未通过、请通过后在启动核数！" }.ToString());
                            }
                        }
                        else
                        {
                               return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：未能在生产开灯中找到此工单。" }.ToString());
                        }


                        string HSsql = string.Format(@"select * from HS_系统子表 where bid =(select top 1 id from HS_系统主表 where jm='{0}' and gdh='{1}') and type <>'8' and ( xhbm=''or xhbm is null) and lhmc<>'' and lhmc<>'N/A'", entity.产品型号, entity.工单号);
                        DataTable HSdt = DataFactory.Database().FindTableBySql(HSsql);
                        if (HSdt.Rows.Count > 0)
                        {
                            return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：核数系统启动检查页面未全部选择。" }.ToString());
                        }
                        string SHSsql = string.Format(@"  	select  isnull(SUM(sl),0) sl from (
select id,日期,供应商,件号,(来料数量- (select isnull(sum(CONVERT(float, 数量)),0)  from PMC_WLEJBM where bid=a.id )) sl,REPLACE(REPLACE( 规格,'φ',''),' ','') 规格
							from PMC_WLSHTZ a where 1=1   and 件号=(select top 1 lhmc from HS_系统子表 where bid =(select top 1 id from HS_系统主表 where jm='{0}' and gdh='{1}') and type ='8') ) t", entity.产品型号, entity.工单号);
                        DataTable SHSdt = DataFactory.Database().FindTableBySql(SHSsql);
                        if (SHSdt.Rows.Count > 0)
                        {
                            //if (Convert.ToInt32(SHSdt.Rows[0]["sl"]) >= entity.工单总量)
                            //{

                            //}
                            //else
                            //{
                            //    return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：原料数量:" + SHSdt.Rows[0]["sl"].ToString() + "小于工单总量:" + entity.工单总量 }.ToString());
                            //}
                        }



                        #region 发送报告
                        List<string> attement = new List<string>();
                        string pmcsql = string.Format(@" select * from PMC_ProductionGreenLight where itemnum='{0}' and salenum='{1}'", entity.产品型号, entity.工单号);
                        DataTable PMCDT = DataFactory.Database().FindTableBySql(pmcsql);
                        PMC_ProductionGreenLight SRentity = DataFactory.Database().FindEntity<PMC_ProductionGreenLight>(PMCDT.Rows[0]["id"].ToString());
                        if (SRentity == null)
                        {
                            return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：未能查询到生产开灯数据！" }.ToString());
                        }
                        string downFileNewPath = "";//最终下载的路径
                        string fileNewPath = ""; //文件拷贝的目标路径
                        Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
                        Dictionary<int[], string> di1 = new Dictionary<int[], string>();
                        string name = "物流清单信息（报告）" + DateTime.Now.ToString("yyyyMMddhhmmss");
                        string 外径 = "";
                        string wjsql = string.Format(@"	  select * from FLow_报价明细  where 汉捷PC='{0}'", SRentity.itemnum);
                        DataTable wjdt = DataFactory.Database().FindTableBySql(wjsql);
                        if (wjdt.Rows.Count > 0)
                        {
                            外径 = wjdt.Rows[0]["大径"].ToString();
                        }

                        di1.Add(new int[] { 0, 1 }, SRentity.salenum);//加工单
                        di1.Add(new int[] { 1, 1 }, SRentity.itemnum);//件码
                        di1.Add(new int[] { 2, 1 }, 外径);//外径


                        di1.Add(new int[] { 24, 3 }, SRentity.OneText);//件码
                        di1.Add(new int[] { 24, 4 }, SRentity.Isok);//件码
                        di1.Add(new int[] { 24, 5 }, SRentity.pcremark);//件码
                        di1.Add(new int[] { 24, 6 }, SRentity.pctime);//件码
                        di1.Add(new int[] { 24, 7 }, SRentity.pcendtime);//件码
                        di1.Add(new int[] { 24, 8 }, SRentity.processdesc);//件码
                        di1.Add(new int[] { 24, 8 }, SRentity.OneName);//件码
                        string ylname = "";
                        string ylsql = string.Format(@"select * from Base_FolwGL where 1=1  and 汉捷PC='{0}'   and 材料<>''  and 材料<>'&nbsp;'", SRentity.itemnum);
                        DataTable yldt = DataFactory.Database().FindTableBySql(ylsql);
                        if (yldt.Rows.Count > 0)
                        {
                            ylname = yldt.Rows[0]["材料"].ToString();
                        }
                        // di1.Add(new int[] { 3, 1 }, ylname);//原料
                        int mbl = Convert.ToInt32(SRentity.jlsl) + 3;
                        di1.Add(new int[] { 4, 1 }, mbl.ToString());//目标量

                        string wlsql = string.Format(@"select *,(select top 1 lhmc from HS_系统子表 c  where c.bid=a.bid and type='8') ycl from HS_系统子表 a where bid=(select top 1 id from HS_系统主表 where gdh='{0}')  and type<>'8'", entity.工单号);
                        DataTable wldt = DataFactory.Database().FindTableBySql(wlsql);
                        if (wldt.Rows.Count > 0)
                        {
                            di1.Add(new int[] { 3, 1 }, wldt.Rows[0]["ycl"].ToString());
                        }

                        // StringBuilder sb = new StringBuilder();
                        string zbsqsl = string.Format(@" select (select top 1 devicedesc from [10.2.50.27].myoa.[dbo].T_Me_Device where device=a.device and devicedesc<>'N/A') sb,* from   [10.2.50.27].myoa.[dbo].T_Me_ProcessingData a where MeCode='{0}' and gdh='{1}' and marks='1'", SRentity.itemnum, SRentity.salenum);
                        DataTable tdt = DataFactory.Database().FindTableBySql(zbsqsl);



                        if (true)
                        {

                            string gxsql = string.Format(@" select distinct gx,sb from HS_系统子表 a where bid=(select top 1 id from HS_系统主表 where gdh='{0}')  and type<>'8' and type<>'4'", entity.工单号);
                            DataTable gxdt = DataFactory.Database().FindTableBySql(gxsql);
                            for (int i = 0; i < gxdt.Rows.Count; i++)
                            {
                                di1.Add(new int[] { 7 + i, 0 }, gxdt.Rows[i]["gx"].ToString());
                                di1.Add(new int[] { 7 + i, 1 }, gxdt.Rows[i]["sb"].ToString());
                                string 夹具 = "";
                                string 刀具 = "";
                                string djsql = string.Format(@" select *,(select top 1 lhmc from HS_系统子表 c  where c.bid=a.bid and type='8') ycl,( select top 1 ToolCode from (
 select ( select  case when PATINDEX('%（%' , ToolCode) > 0 then replace(SUBSTRING(ToolCode ,PATINDEX('%（%' , ToolCode)+1,30),'）','') else ToolCode end )as ToolCodes,*
 from [10.2.50.27].myoa.[dbo].T_Me_ProcessingDataDetail )  t where ToolCodes=lhmc) ToolCodes from HS_系统子表 a where bid=(select top 1 id from HS_系统主表 where gdh='{0}' and gx='{1}')  and type<>'8' and type<>'4'
", entity.工单号, gxdt.Rows[i]["gx"].ToString());
                                DataTable djdt = DataFactory.Database().FindTableBySql(djsql);
                                for (int t = 0; t < djdt.Rows.Count; t++)
                                {
                                    if (djdt.Rows[t]["type"].ToString() == "2")
                                    {

                                        夹具 += djdt.Rows[t]["toolcodes"].ToString().Replace(djdt.Rows[t]["lhmc"].ToString(), djdt.Rows[t]["xhbm"].ToString()) + "、";
                                    }
                                    if (djdt.Rows[t]["type"].ToString() == "3")
                                    {


                                        刀具 += djdt.Rows[t]["toolcodes"].ToString().Replace(djdt.Rows[t]["lhmc"].ToString(), djdt.Rows[t]["xhbm"].ToString()) + "、";
                                    }
                                    else
                                    {
                                        夹具 += djdt.Rows[t]["toolcodes"].ToString().Replace(djdt.Rows[t]["lhmc"].ToString(), djdt.Rows[t]["xhbm"].ToString()) + "、";
                                    }
                                }
                                di1.Add(new int[] { 7 + i, 2 }, 夹具);
                                di1.Add(new int[] { 7 + i, 3 }, 刀具);
                            }


                        }

                        if (tdt.Rows.Count > 0)
                        {


                            string QAsql = string.Format(@"  SELECT distinct jcgjmc FROM [10.2.50.27].MYOA.dbo.GCYW_TZCS where 1=1  and  partcode='{0}'", SRentity.itemnum);
                            DataTable 检具dt = DataFactory.Database().FindTableBySql(QAsql);
                            string 检具 = "";
                            if (检具dt.Rows.Count > 0)
                            {
                                for (int i = 0; i < 检具dt.Rows.Count; i++)
                                {
                                    if (检具dt.Rows[i]["jcgjmc"].ToString() != "" && 检具dt.Rows[i]["jcgjmc"].ToString() != "N/A")
                                    {
                                        DataRow[] drs = wldt.Select("lhmc='" + 检具dt.Rows[i]["jcgjmc"].ToString() + "'");
                                        string djxh = "";
                                        if (drs.Length > 0)
                                        {
                                            djxh = drs[0].ItemArray[3].ToString();
                                        }
                                        检具 += 检具dt.Rows[i]["jcgjmc"].ToString() + "(" + djxh + ")" + "、";
                                    }

                                }
                            }
                            di1.Add(new int[] { 7, 10 }, 检具);

                            //查询是否有PR 

                            string prsql = string.Format(@"select * from PR_ApplyItem where ParentID=(select ID from PR_ApplyMaster where PRNumber='{0}')", SRentity.PR);
                            DataTable prdt = DataFactory.Database().FindTableBySql(prsql);
                            if (prdt.Rows.Count > 0)
                            {
                                for (int i = 0; i < prdt.Rows.Count; i++)
                                {
                                    di1.Add(new int[] { 17 + i, 1 }, SRentity.PR);
                                    di1.Add(new int[] { 17 + i, 2 }, prdt.Rows[i]["PartNum"].ToString());
                                    di1.Add(new int[] { 17 + i, 3 }, prdt.Rows[i]["PartDesc"].ToString());

                                }
                            }
                            else
                            {
                                di1.Add(new int[] { 17, 1 }, "暂无PR");
                                di1.Add(new int[] { 17, 2 }, "暂无PR");
                                di1.Add(new int[] { 17, 3 }, "暂无PR");
                            }

                            string filename = "上料准备清单" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称
                                                                                                   //string 外径 =PURCLPURBIndTo(entity.itemnum);//正式


                            //di2.Add(new int[] { 1, 0 }, dt);
                            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\上料准备清单.xls");
                            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
                            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
                            fi1.CopyTo(fileNewPath, true);
                            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", di1, di2);
                            attement.Add(fileNewPath);

                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> {
                                 "kyle.sun@herm-archer.com",
                                "Liufu.Pan@herm-archer.com","mike.wang@herm-archer.com","PMC@herm-archer.com", "lan.ji@herm-archer.com","yi.yang@herm-archer.com"
                           }, new List<string> { "Peter.Tang@herm-archer.com", "allan.zhu@herm-archer.com", "lingxian.shen@herm-archer.com", "Judy.Sheng@herm-archer.com", "Juana.Xu@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, attement, " 核数启动物流清单（" + DateTime.Now.ToString("yyyyMMddHHmm") + "）", "HI Team, </br>工单号:" + entity.工单号 + "、HAT件码" + entity.产品型号 + "，已经启动核数。</br>附件是物流的清单信息（报告）、请查看");
                        }
                        #endregion

                        string tfgs = string.Format(@"
 select CustomerShortName,ItemNum,(select sum(QtyOrded) as sl from [10.2.50.27].QADProd.[dbo].[SalesOrdDetailNew] where ItemNum=m.ItemNum and
 left(replace(replace(replace(replace(SalesOrd,'S',''),'p',''),'B',''),'O',''),2)>=19 )  累计订单总数,(  select ISNULL( sum(qty),0) sl from OA_HatAutomation where HATPC=ItemNum) 累计发货数量,QtyOrded,已交量,待交量,库存量,还需生产数量,OP04,OP05,OP20,OP30,OP40,OP50 from (
select max(CustomerShortName) as CustomerShortName,max(ItemNum) as ItemNum,sum(QtyOrded) as QtyOrded,sum(已交量) as 已交量,sum(待交量) as 待交量,max(库存量) as 库存量,0 as 还需生产数量,0 as OP04,0 as OP05,0 as OP20,0 as OP30,0 as OP40,0 as OP50 from (
                SELECT d.CustomerShortName,b.ItemNum,b.QtyOrded as QtyOrded,b.QtyShipped as 已交量,QtyOrded-QtyShipped AS 待交量,
				库存量=isnull(( SELECT TOP 1 m.QtyOnHand
                FROM [10.2.50.27].QADProd.dbo.ItemMaster k
                INNER JOIN [10.2.50.27].QADProd.dbo.InvMaster m ON k.ItemNum=m.ItemNum AND k.Site=m.Site
                WHERE k.ItemNum = c.ItemNum),0)
                FROM [10.2.50.27].MYOA.dbo.T_QAD_SalesOrdMaster a 
                INNER JOIN [10.2.50.27].QADProd.dbo.SalesOrdDetail b ON a.SalesOrd=b.SalesOrd
                INNER JOIN [10.2.50.27].QADProd.dbo.ItemMaster c ON b.ItemNum=c.ItemNum
				inner join [10.2.50.27].MYOA.dbo.C_CRM_Customer d on a.ShipTo = d.QADCusID and d.Marks=1
                WHERE a.Marks=1  and a.SalesOrd!='19082201' and c.Descr !='CW Packing Assembly' and
				 c.Descr !='SWA Packing Assembly C' and c.Descr!='SWA Packing Assembly A' and c.Descr!='Actuator Packing Materia' 
				 and c.Descr!='V-Band Packing Assembly'
				 ) as t where 已交量<=QtyOrded  and 库存量>=0
				 GROUP BY ItemNum 
				 )m where ItemNum='{0}'
				  order by m.CustomerShortName desc, m.待交量 desc 
", entity.产品型号);
                        DataTable jkc = DataFactory.Database().FindTableBySql(tfgs);
                        int zlnum = 0;
                        if (jkc.Rows.Count > 0)
                        {
                            zlnum = Convert.ToInt32(jkc.Rows[0]["待交量"].ToString().Replace(".00000", ""));
                        }
                        entity.旧库存 = zlnum.ToString();
                        entity.Create();
                        IsOk = DataFactory.Database().Insert<PMC_WIP生产计划>(entity);

                    }
                }
                else
                {
                    Message = "此加工单：" + entity.工单号 + "并未在开灯数据中存在，请先进行开灯流程！切记，不开灯的工单不允许生产！";
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }


        public ActionResult SubmitFormMover(string Remark, string KeyValue, string CardWords, int Number, string MoveToStorage, string StartStorage)
        {

            try
            {
                int IsOk = 0;
                if (!string.IsNullOrEmpty(KeyValue))
                {

                    PMC_WIP生产计划 entity计划 = DataFactory.Database().FindEntity<PMC_WIP生产计划>(KeyValue);

                    string Users = "";
                    if (!string.IsNullOrEmpty(CardWords))
                    {
                        int mmLength = CardWords.Length / 8;
                        for (int i = 0; i < mmLength; i++)
                        {
                            string mmCardWord = CardWords.Substring(i * 8, 8);
                            string mmSQL = "select RealName from Base_User where ControlCode = '" + mmCardWord + "'";
                            DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
                            if (DataHelper.IsExistRows(mmDT))
                            {
                                string mmUserName = mmDT.Rows[0]["RealName"].ToString();
                                Users += mmUserName;
                                if (i < mmLength - 1)
                                {
                                    Users += ",";
                                }
                            }
                        }
                    }

                    PMC_WIP进出登记记录 entity出 = new PMC_WIP进出登记记录();
                    entity出.登记记录ID = Guid.NewGuid().ToString();
                    entity出.生产计划ID = KeyValue;
                    entity出.登记时间 = DateTime.Now;
                    entity出.登记类型 = "移";
                    entity出.进出数量 = -Number;
                    entity出.经手人 = Users;
                    entity出.备注 = Remark;
                    entity出.库位类型 = StartStorage;
                    if (entity计划.工序 != 5)
                    {
                        entity出.物料类型 = "生产中物料";
                    }
                    else
                    {
                        entity出.物料类型 = "成品物料";
                    }


                    PMC_WIP进出登记记录 entity入 = new PMC_WIP进出登记记录();
                    entity入.登记记录ID = Guid.NewGuid().ToString();
                    entity入.生产计划ID = KeyValue;
                    entity入.登记时间 = DateTime.Now;
                    entity入.登记类型 = "移";
                    entity入.进出数量 = Number;
                    entity入.经手人 = Users;
                    entity入.备注 = Remark;
                    entity入.库位类型 = MoveToStorage;
                    if (entity计划.工序 != 5)
                    {
                        entity入.物料类型 = "生产中物料";
                    }
                    else
                    {
                        entity入.物料类型 = "成品物料";
                    }

                    List<PMC_WIP进出登记记录> entitys = new List<PMC_WIP进出登记记录>();
                    entitys.Add(entity出);
                    entitys.Add(entity入);

                    IsOk = DataFactory.Database().Insert<PMC_WIP进出登记记录>(entitys);

                }

                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = "移库成功" }.ToString());
            }
            catch (Exception ex)
            {

                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult WIPReportForm()
        {
            return View();
        }


        public ActionResult CreateWorkCard(string KeyValue)
        {
            string sql = @"select t.*,产品类型,产品型号,工单号,工单总量,工序 from PMC_WIP进出登记记录 t
inner join PMC_WIP生产计划 p on p.生产计划ID = t.生产计划ID
where t.登记记录ID = '" + KeyValue + "'";
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (DataHelper.IsExistRows(dt))
            {
                foreach (DataRow dr in dt.Rows)
                {

                    bool? mm是否已生成工序流转卡 = dr["是否已生成工序流转卡"] != DBNull.Value ? (bool?)dr["是否已生成工序流转卡"] : null;
                    string mm登记类型 = dr["登记类型"].ToString();
                    if (mm登记类型 == "出" && mm是否已生成工序流转卡 != true)
                    {
                        int mm进出数量 = System.Math.Abs(Convert.ToInt32(dr["进出数量"]));
                        int mm流转卡个数 = 1;

                        int mm盘数量 = System.Math.Abs(int.Parse(dr["每盘数量"].ToString()));
                        if (mm进出数量 > mm盘数量)
                        {
                            mm流转卡个数 = (mm进出数量 % mm盘数量 == 0 ? mm进出数量 / mm盘数量 : mm进出数量 / mm盘数量 + 1) + 5;
                        }

                        //if (mm进出数量 >= 42)
                        //{
                        //    mm流转卡个数 = mm进出数量 % 42 == 0 ? mm进出数量 / 42 : mm进出数量 / 42 + 1;//一张流转卡 填一盘（42个）流转信息
                        //}



                        //填写到流转卡上的信息
                        string mm产品类型 = dr["产品类型"].ToString();
                        string mm产品型号 = dr["产品型号"].ToString();

                        if (mm产品型号.Contains("塑料盘（白色）"))
                        {
                            mm产品型号 = "SLPBS";//生产图片时 中文报错
                        }

                        string mm工单号 = dr["工单号"].ToString();
                        string mm工序 = dr["工序"].ToString();
                        string mm工单数量 = dr["工单总量"].ToString();
                        string mm流转数量 = "";


                        Dictionary<int[], string> dic_int = null;

                        Dictionary<int[], string> dic_image = null;

                        Dictionary<int, Dictionary<int[], string>> dic_ints = new Dictionary<int, Dictionary<int[], string>>();
                        Dictionary<int, Dictionary<int[], string>> dic_images = new Dictionary<int, Dictionary<int[], string>>();
                        int index = -1;//由于一个Excel两张流转卡
                        for (int i = 1; i <= mm流转卡个数; i++)
                        {
                            mm流转数量 = (mm进出数量 >= i * 42 ? 42 : mm进出数量 - (i - 1) * 42).ToString();

                            //一个Excel上含两张流转卡
                            if (i % 2 != 0)
                            {
                                dic_int = new Dictionary<int[], string>();//每一次新的空Excel时候，new 一个字典
                                dic_image = new Dictionary<int[], string>();

                                dic_image.Add(new int[] { 5, 1, 6 }, mm产品型号 + "*" + mm工单号 + "*" + mm工序);
                                dic_int.Add(new int[] { 2, 2 }, mm产品类型);
                                dic_int.Add(new int[] { 2, 4 }, mm产品型号);
                                dic_int.Add(new int[] { 2, 7 }, mm工单号);
                                dic_int.Add(new int[] { 3, 4 }, mm工单数量);
                                dic_int.Add(new int[] { 4, 7 }, mm流转数量);

                                index++;
                            }
                            else
                            {
                                dic_image.Add(new int[] { 5, 10, 6 }, mm产品型号 + "*" + mm工单号 + "*" + mm工序);
                                dic_int.Add(new int[] { 2, 11 }, mm产品类型);
                                dic_int.Add(new int[] { 2, 13 }, mm产品型号);
                                dic_int.Add(new int[] { 2, 16 }, mm工单号);
                                dic_int.Add(new int[] { 3, 13 }, mm工单数量);
                                dic_int.Add(new int[] { 4, 16 }, mm流转数量);


                            }
                            dic_ints[index] = dic_int;
                            dic_images[index] = dic_image;
                        }


                        string downFileNewPath = "";//最终下载的路径
                        string name = "工序流转卡" + DateTime.Now.ToString("yyyyMMddhhmmss");
                        Dictionary<string, Stream> test = new Dictionary<string, Stream>();
                        for (int i = 0; i < dic_ints.Count; i++)
                        {
                            string fileNewPath = ""; //文件拷贝的目标路径
                            FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\工序流转卡.xls");
                            downFileNewPath = @"~\Resource\Document\PMC\" + KeyValue + @"\" + name + "-" + i + ".xls";
                            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\PMC\" + KeyValue + @"\" + name + "-" + i + ".xls";
                            if (!Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\PMC\" + KeyValue))
                            {
                                Directory.CreateDirectory(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\PMC\" + KeyValue);
                            }
                            fi.CopyTo(fileNewPath, true);
                            DeriveExcel.BarDataToExcel(fileNewPath, dic_images[i], dic_ints[i], null);
                            FileStream fs = new FileStream(fileNewPath, FileMode.Open);
                            Stream stream = fs;
                            test.Add(name + " - " + i + ".xls", stream);
                        }

                        string mmSQL_修改 = "update PMC_WIP进出登记记录 set 是否已生成工序流转卡 = '1' where 登记记录ID = '" + KeyValue + "'";
                        DataFactory.Database().ExecuteBySql(new StringBuilder(mmSQL_修改));
                        return File(GZipHelper.PackageManyZip(test), "application/vnd.ms-zip", Url.Encode(name + ".zip"));//压缩文件下载 
                    }

                }

            }
            return null;
        }


        public ActionResult CreateWordCard(string KeyValue)
        {
            string mmSQL = @"select s.*,t.进出数量 from PMC_WIP进出登记记录 t
inner join PMC_WIP生产计划 s on s.生产计划ID = t.生产计划ID
where t.登记记录ID = '" + KeyValue + "'";
            DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
            if (DataHelper.IsExistRows(mmDT))
            {
                foreach (DataRow mmDR in mmDT.Rows)
                {
                    string mm产品型号 = mmDR["产品型号"].ToString();
                    string mm工单号 = mmDR["工单号"].ToString();
                    int mm进出数量 = System.Math.Abs(int.Parse(mmDR["进出数量"].ToString()));
                    int mm标签个数 = 6;//留五个备用流转标签
                    int mm盘数量 = System.Math.Abs(int.Parse(mmDR["每盘数量"].ToString()));
                    if (mm进出数量 > mm盘数量)
                    {
                        mm标签个数 = (mm进出数量 % mm盘数量 == 0 ? mm进出数量 / mm盘数量 : mm进出数量 / mm盘数量 + 1) + 5;
                    }

                    string mm标签字符 = "";
                    Dictionary<int[], string> dic_int = new Dictionary<int[], string>();//每一次新的空Excel时候，new 一个字典
                    string mmNumberVarchar = "";
                    for (int i = 1; i <= mm标签个数; i++)
                    {
                        if (i.ToString().Length == 1)
                        {
                            mmNumberVarchar = "00" + i.ToString();
                        }
                        else if (i.ToString().Length == 2)
                        {
                            mmNumberVarchar = "0" + i.ToString();
                        }
                        else
                        {
                            mmNumberVarchar = i.ToString();
                        }
                        mm标签字符 = mm产品型号 + "*" + mm工单号 + "*" + mmNumberVarchar;
                        dic_int.Add(new int[] { (i - 1), 0 }, mm标签字符);
                    }

                    string downFileNewPath = "";//最终下载的路径
                    string name = "流转卡标签" + DateTime.Now.ToString("yyyyMMddhhmmss");

                    string fileNewPath = ""; //文件拷贝的目标路径
                    FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\流转卡标签.xls");
                    downFileNewPath = @"~\Resource\Document\PMC\" + name + ".xls";
                    fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"\Resource\Document\PMC\" + name + ".xls";
                    if (!Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\PMC"))
                    {
                        Directory.CreateDirectory(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\PMC");
                    }
                    fi.CopyTo(fileNewPath, true);
                    DeriveExcel.BarDataToExcel(fileNewPath, null, dic_int, null);
                    FileStream fs = new FileStream(fileNewPath, FileMode.Open);

                    return File(fs, "application/vnd.ms-excel", Url.Encode(name + ".xls"));
                }
            }
            return null;
        }



        public ActionResult CheckWorkCardIsCreate(string KeyValue)
        {
            string mmSQL = @"select * from PMC_WIP进出登记记录 where 登记记录ID = '" + KeyValue + "'";
            DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
            if (DataHelper.IsExistRows(mmDT))
            {
                int mm是否已生成工序流转卡 = mmDT.Rows[0]["是否已生成工序流转卡"] != DBNull.Value ? Convert.ToInt32(mmDT.Rows[0]["是否已生成工序流转卡"]) : 0;
                if (mm是否已生成工序流转卡 == 1)
                {
                    DirectoryInfo mmFolder = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\PMC\" + KeyValue);
                    //遍历文件
                    Dictionary<string, Stream> test = new Dictionary<string, Stream>();
                    foreach (FileInfo mmNextFile in mmFolder.GetFiles())
                    {
                        FileStream fs = new FileStream(mmNextFile.FullName, FileMode.Open);
                        Stream stream = fs;
                        test.Add(mmNextFile.Name, stream);

                    }

                    return File(GZipHelper.PackageManyZip(test), "application/vnd.ms-zip", Url.Encode(mmFolder.Name + ".zip"));//压缩文件下载 
                }
                else
                {
                    return CreateWorkCard(KeyValue);
                }
            }
            return null;
        }

        #endregion


        public ActionResult MobileWIPIndex()
        {
            return View();
        }

        public ActionResult MobileWIPForm(string IsInOrOut)
        {
            return View();
        }

        /// <summary>
        /// 保存移动端
        /// </summary>
        /// <returns></returns>
        public ActionResult SaveMobileWIPForm(string ppCardInfo, string ppIsInOrOut, int ppNumber, string ppCardCode, string ppGoodType, string ppRemark)
        {
            try
            {
                ppGoodType = System.Web.HttpUtility.UrlDecode(ppGoodType);
                ppRemark = System.Web.HttpUtility.UrlDecode(ppRemark);
                PMC_WIP进出登记记录 entity = new PMC_WIP进出登记记录();
                entity.Create();
                int mmLength = ppCardCode.Length / 8;
                for (int i = 0; i < mmLength; i++)
                {
                    string mmCardWord = ppCardCode.Substring(i * 8, 8);
                    string mmSQL = "select RealName from Base_User where ControlCode = '" + mmCardWord + "'";
                    DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
                    if (DataHelper.IsExistRows(mmDT))
                    {
                        string mmUserName = mmDT.Rows[0]["RealName"].ToString();
                        entity.经手人 += mmUserName;
                        if (i < mmLength - 1)
                        {
                            entity.经手人 += ",";
                        }
                    }
                }


                entity.物料类型 = ppGoodType;
                entity.备注 = ppRemark;

                entity.生产计划ID = GetCreateCode(ppCardInfo);
                if (ppIsInOrOut.ToLower() == "in")
                {
                    entity.登记类型 = "入";
                    entity.进出数量 = ppNumber;
                }
                else
                {
                    entity.登记类型 = "出";
                    entity.进出数量 = -ppNumber;
                }


                int rows = DataFactory.Database().Insert<PMC_WIP进出登记记录>(entity);
                return Content(rows.ToString());
            }
            catch (Exception ex)
            {

                return Content(ex.ToString());
            }
        }


        #region 企业微信调用扫一扫功能

        #region 获取Jsapi_Ticket
        private static string GetWeiXinJsapi_Ticket(string accessToken)
        {
            string tokenUrl = string.Format("https://api.weixin.qq.com/cgi-bin/ticket/getticket?access_token={0}&type={1}", accessToken, "jsapi");
            var wc = new WebClient();
            var strReturn = wc.DownloadString(tokenUrl); //取得微信返回的json数据  
            return strReturn;
        }
        #endregion
        #region 基础字符
        private static string[] strs = new string[]
                               {
                                  "a","b","c","d","e","f","g","h","i","j","k","l","m","n","o","p","q","r","s","t","u","v","w","x","y","z",
                                  "A","B","C","D","E","F","G","H","I","J","K","L","M","N","O","P","Q","R","S","T","U","V","W","X","Y","Z"
                               };
        #endregion
        #region 创建随机字符串
        private static string CreatenNonce_str()
        {
            Random r = new Random();
            var sb = new StringBuilder();
            var length = strs.Length;
            for (int i = 0; i < 15; i++)
            {
                sb.Append(strs[r.Next(length - 1)]);
            }
            return sb.ToString();
        }
        #endregion
        #region  创建时间戳
        private static long CreatenTimestamp()
        {
            return (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000) / 10000000;
        }
        #endregion
        #region 签名算法
        /// <summary>
        /// 签名算法
        ///本代码来自开源微信SDK项目：https://github.com/night-king/weixinSDK
        /// </summary>
        /// <param name="jsapi_ticket">jsapi_ticket</param>
        /// <param name="noncestr">随机字符串(必须与wx.config中的nonceStr相同)</param>
        /// <param name="timestamp">时间戳(必须与wx.config中的timestamp相同)</param>
        /// <param name="url">当前网页的URL，不包含#及其后面部分(必须是调用JS接口页面的完整URL)</param>
        /// <returns></returns>
        public static string GetSignature(string jsapi_ticket, string noncestr, long timestamp, string url, out string string1)
        {
            var string1Builder = new StringBuilder();
            string1Builder.Append("jsapi_ticket=").Append(jsapi_ticket).Append("&")
                          .Append("noncestr=").Append(noncestr).Append("&")
                          .Append("timestamp=").Append(timestamp).Append("&")
                          .Append("url=").Append(url.IndexOf("#") >= 0 ? url.Substring(0, url.IndexOf("#")) : url);
            string1 = string1Builder.ToString();
            return FormsAuthentication.HashPasswordForStoringInConfigFile(string1, "SHA1");
        }
        #endregion

        //GET api/GetInfoMation
        /// <summary>
        ///初始化的数据调用微信接口返回参数
        /// </summary>
        /// <returns></returns>
        [WebMethod]
        public ActionResult GetInfoMation(string url)
        {
            try
            {
                //string tocken = CropToken.AccessTokenSYS;
                #region
                string rtn = "";
                Ticket ticket = WeiXinHelper.GetGDZCSYSTicket();
                string jsapi_ticket = ticket.ticket;
                string noncestr = CreatenNonce_str();
                long timestamp = CreatenTimestamp();
                string outstring = "";
                string JS_SDK_Result = GetSignature(jsapi_ticket, noncestr, timestamp, url, out outstring);
                //拼接json串返回前台
                //rtn = "{\"appid\":\"wwa3834040cbb42f23\",\"jsapi_ticket\":\"" + jsapi_ticket + "\",\"noncestr\":\"" + noncestr + "\",\"timestamp\":\"" + timestamp + "\",\"outstring\":\"" + outstring + "\",\"signature\":\"" + JS_SDK_Result.ToLower() + "\"}";
                rtn = "{\"appid\":\"ww30187eb9dcaca962\",\"jsapi_ticket\":\"" + jsapi_ticket + "\",\"noncestr\":\"" + noncestr + "\",\"timestamp\":\"" + timestamp + "\",\"outstring\":\"" + outstring + "\",\"signature\":\"" + JS_SDK_Result.ToLower() + "\"}";
                #endregion
                var json = new
                {
                    rtn = rtn
                };
                return Content(json.ToJson());
            }
            catch (Exception ex)
            {
                return Content(ex.StackTrace);
            }
        }
        #endregion


        public string GetCreateCode(string MainCode)
        {
            string[] mmArray = MainCode.Split('*');
            string mm产品型号 = mmArray[0];
            string mm工单号 = mmArray[1];
            string mm工序 = mmArray[2];
            if (mm产品型号.Contains("SLPBS"))
            {
                mm产品型号 = "塑料盘（白色）";
            }
            if (mm工单号 == "NA")
            {
                mm工单号 = "N/A";
            }

            string mmSQL = @"select * from PMC_WIP生产计划 where 产品型号 = '" + mm产品型号 + "'and 工单号='" + mm工单号 + "'and 工序= '" + mm工序 + "'";
            DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
            if (DataHelper.IsExistRows(mmDT))
            {
                return mmDT.Rows[0]["生产计划id"].ToString();

            }
            return "";
        }



        public ActionResult XunJianQuestion_Index()
        {
            return View();
        }

        public ActionResult XunJain_Form(string QuestionID)
        {
            string mmSQL = "select * from 问卷_问卷 where 问卷ID = '" + QuestionID + "'";
            DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
            string mm问卷名称 = mmDT.Rows[0]["问卷名称"].ToString();
            ViewData["QuestionName"] = mm问卷名称;


            DateTime mmCurrentTime = DateTime.Now;
            DateTime mmStartTime = mmCurrentTime.AddHours(-1.5);//一个半小时内不能巡检下一个时间点
            mmSQL = "select * from 问卷_答卷 where 问卷ID = '" + QuestionID + "' and 答卷时间 >= '" + mmStartTime + "'";
            mmDT = DataFactory.Database().FindTableBySql(mmSQL);
            ViewData["PaperID"] = "";
            if (mmDT.Rows.Count > 0)
            {
                ViewData["PaperID"] = mmDT.Rows[0]["答卷ID"].ToString();
            }
            return View();
        }

        public ActionResult BindQuestionList(string QuestionID)
        {
            string mmSQL = "select * from 问卷_题目 t where t.问卷ID = '" + QuestionID + "'";
            DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
            string mmJson = JsonHelper.DtToJson(mmDT);
            return Content(mmJson);
        }

        public ActionResult BindItem(string ItemID)
        {
            string mmSQL = "select * from 问卷_选项 where 题目ID= '" + ItemID + "'";
            DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
            return Content(JsonHelper.DtToJson(mmDT));
        }

        public List<string> dc_巡检时间点 = new List<string>()
        {
            "9:00","11:00","13:00","15:00","17:00","19:00","21:00","23:00","1:00","3:00","5:00","7:00"
        };

        public ActionResult SavePaper(string QuestionID)
        {
            string mm巡检时间点 = "";
            DateTime mmCurrent = DateTime.Now;
            for (int i = 0; i < dc_巡检时间点.Count; i++)
            {
                DateTime mm上限界点 = Convert.ToDateTime(mmCurrent.ToString("yyyy-MM-dd") + " " + dc_巡检时间点[i]).AddHours(-0.5);
                DateTime mm下限界点 = Convert.ToDateTime(mmCurrent.ToString("yyyy-MM-dd") + " " + dc_巡检时间点[i]).AddHours(0.5);
                if (mmCurrent > mm上限界点 && mmCurrent < mm下限界点)
                {
                    mm巡检时间点 = dc_巡检时间点[i];
                    break;
                }
            }

            //非合理巡检时间点
            if (mm巡检时间点 == "")
            {
                return Content("-1");
            }

            string mmPagerID = Guid.NewGuid().ToString();
            string mmSQL = "insert into 问卷_答卷 values('" + mmPagerID + "','" + QuestionID + "','','" + DateTime.Now + "','" + mm巡检时间点 + "','','','','')";
            int rows = DataFactory.Database().ExecuteBySql(new StringBuilder(mmSQL));

            if (rows == 1)
            {
                return Content("1:" + mmPagerID);
            }
            else
            {
                return Content("-2");
            }
        }


        public ActionResult SaveItem(string PaperID, string ItemID, string Anser, string Remark)
        {
            if (!string.IsNullOrEmpty(Remark))
            {
                Remark = HttpUtility.UrlDecode(Remark);
            }


            string mmSQL = "select * from 问卷_答案 where 答卷ID = '" + PaperID + "' and 题目ID = '" + ItemID + "'";
            DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
            if (DataHelper.IsExistRows(mmDT))
            {
                mmSQL = "update 问卷_答案 set 答案 = '" + Anser + "', 备注 = '" + Remark + "' where 答卷ID = '" + PaperID + "' and 题目ID = '" + ItemID + "'";
            }
            else
            {
                mmSQL += " insert into 问卷_答案 values('" + Guid.NewGuid().ToString() + "','" + ItemID + "','" + Anser + "','" + Remark + "','" + PaperID + "')";
            }

            int rows = DataFactory.Database().ExecuteBySql(new StringBuilder(mmSQL));
            if (rows > 0)
            {
                return null;
            }
            return Content("Error：请联系ISS部门");
        }

        public ActionResult BindAnserList(string PaperID)
        {
            string mmSQL = @"select t.*,tm.题目类型ID from 问卷_答案 t
inner join 问卷_题目 tm on tm.题目ID = t.题目ID
where t.答卷ID = '" + PaperID + "'";
            DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
            return Content(JsonHelper.DtToJson(mmDT));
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


        [ManagerPermission(PermissionMode.PassLogin)]
        public ActionResult XunJianShowCEO_Index()
        {
            //SetModuleId("d60a12ae-2caf-46c1-96ab-aab782a83cf7", "");
            return View();
        }
        public ActionResult XunJianShowCEO_indexTo()
        {
            return View();
        }
        public ActionResult Delefrom(string KeyValue)
        {
            string sql = string.Format(@"delete from 问卷_答卷 where 答卷ID='{0}'", KeyValue);
            DataTable mmDT = DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Success = true, Code = "1", Message = "删除成功！" }.ToString());
        }

        public ActionResult ExportAll()
        {
            string mmSQL = "select * from 问卷_题目";
            DataTable mmDT_题目 = DataFactory.Database().FindTableBySql(mmSQL);
            mmSQL = @"
select t.*,dj.巡检时间点, xx.选项内容 from 问卷_答案 t
inner join 问卷_答卷 dj on dj.答卷ID = t.答卷ID
inner join 问卷_选项 xx on xx.选项ID = t.答案
where CONVERT(date,dj.答卷时间) = CONVERT(date,GETDATE()) and dj.巡检时间点 in ('9:00','11:00','13:00','15:00','17:00','19:00','21:00','23:00')
union all
select t.*,dj.巡检时间点, xx.选项内容 from 问卷_答案 t
inner join 问卷_答卷 dj on dj.答卷ID = t.答卷ID
inner join 问卷_选项 xx on xx.选项ID = t.答案
where CONVERT(date,dj.答卷时间) = CONVERT(date,DATEADD(DAY,1,GETDATE())) and dj.巡检时间点 in ('1:00','3:00','5:00','7:00')
";
            DataTable mmDT_答案 = DataFactory.Database().FindTableBySql(mmSQL);


            Dictionary<int[], string> dic_int = new Dictionary<int[], string>();
            dic_int.Add(new int[] { 2, 14 }, "巡检员：          日期：" + DateTime.Now.ToString("yyyy-MM-dd"));
            string mm答案 = "";
            DataRow[] mmDRs;

            for (int i = 0; i < mmDT_题目.Rows.Count; i++)
            {
                string mm备注 = "";
                for (int j = 0; j < dc_巡检时间点.Count; j++)
                {
                    mmDRs = mmDT_答案.Select(" 巡检时间点 = '" + dc_巡检时间点[j] + "' AND 题目ID = '" + mmDT_题目.Rows[i]["题目ID"].ToString() + "'");
                    if (mmDRs.Length > 0)
                    {
                        mm答案 = mmDRs[0]["选项内容"].ToString();
                        if (mm答案 == "是")
                        {
                            dic_int.Add(new int[] { 4 + i, 2 + j }, "√");
                        }
                        else
                        {
                            dic_int.Add(new int[] { 4 + i, 2 + j }, "×");
                            mm备注 += mmDRs[0]["备注"] != DBNull.Value ? mmDRs[0]["备注"].ToString() : "";
                            if (!string.IsNullOrEmpty(mm备注))
                            {
                                mm备注 += ",";
                            }
                        }
                    }
                }
                if (mm备注.IndexOf(",") > 0)
                {
                    mm备注 = mm备注.Substring(0, mm备注.Length - 1);
                    dic_int.Add(new int[] { 4 + i, 14 }, mm备注);
                }
            }


            string downFileNewPath = "";//最终下载的路径
            string name = "QA巡检" + DateTime.Now.ToString("yyyyMMddhhmmss");

            string fileNewPath = ""; //文件拷贝的目标路径
            FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\QA巡检.xls");
            downFileNewPath = @"~\Resource\Document\QA\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\QA\" + name + ".xls";
            if (!Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\QA"))
            {
                Directory.CreateDirectory(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\QA");
            }
            fi.CopyTo(fileNewPath, true);
            DeriveExcel.BarDataToExcel(fileNewPath, null, dic_int, null);
            FileStream fs = new FileStream(fileNewPath, FileMode.Open);
            return File(fs, "application/vnd.ms-excel", name + ".xls");
        }
        public ActionResult GetAboutAnswer(JqGridParam jqgridparam)
        {
            try
            {
                问卷_答卷Bll bll = new 问卷_答卷Bll();
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetJsonList(ref jqgridparam);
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
        public ActionResult SubmitXJSH(string KeyValue)
        {
            try
            {
                string Message = KeyValue == "" ? "审核成功。" : "审核成功。";
                string sql = string.Format("update 问卷_答卷 set 是否审核='是', 审核人ID='{0}',审核人姓名='{1}',审核时间=GETDATE() where 答卷ID='{2}'", ManageProvider.Provider.Current().UserId, ManageProvider.Provider.Current().UserName, KeyValue);
                DataFactory.Database().ExecuteBySql(new StringBuilder(sql));

                return Content(new JsonMessage { Success = true, Code = "1", Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult GetAnswerList(string keywords)
        {
            string mmSQL = @"
select t.*,xj.选项内容,tm.题目内容, dj.答卷时间 from 问卷_答案 t
inner join 问卷_选项 xj on xj.选项ID = t.答案
inner join 问卷_题目 tm on tm.题目ID = t.题目ID
inner join 问卷_答卷 dj on dj.答卷ID = t.答卷ID
where t.答卷ID = '" + keywords + "'";
            DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
            return Content(JsonHelper.DtToJsonNonEscape(mmDT));
        }

        public ActionResult WIPForm()
        {
            return View();
        }

        public ActionResult SubmithWIPForm_All(PMC_WIP生产计划 entity, string KeyValue, string mpxs)
        {


            string HSsql = string.Format(@"select * from HS_系统子表 where bid =(select top 1 id from HS_系统主表 where jm='{0}' and gdh='{1}') and type <>'8' and ( xhbm=''or xhbm is null) and lhmc<>'' and lhmc<>'N/A'", entity.产品型号, entity.工单号);
            DataTable HSdt = DataFactory.Database().FindTableBySql(HSsql);
            if (HSdt.Rows.Count > 0)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：核数系统启动检查页面未全部选择。" }.ToString());
            }
            string SHSsql = string.Format(@"  	select  isnull(SUM(sl),0) sl from (
select id,日期,供应商,件号,(来料数量- (select isnull(sum(CONVERT(float, 数量)),0)  from PMC_WLEJBM where bid=a.id )) sl,REPLACE(REPLACE( 规格,'φ',''),' ','') 规格
							from PMC_WLSHTZ a where 1=1   and 件号=(select top 1 lhmc from HS_系统子表 where bid =(select top 1 id from HS_系统主表 where jm='{0}' and gdh='{1}') and type ='8') ) t", entity.产品型号, entity.工单号);
            DataTable SHSdt = DataFactory.Database().FindTableBySql(SHSsql);
            if (SHSdt.Rows.Count > 0)
            {
                //if (Convert.ToInt32(SHSdt.Rows[0]["sl"]) >= entity.工单总量)
                //{

                //}
                //else
                //{
                //    return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：原料数量:" + SHSdt.Rows[0]["sl"].ToString() + "小于工单总量:" + entity.工单总量 }.ToString());
                //}
            }


            int mps = Convert.ToInt32(entity.每盘数量);
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";

                List<int> list_type = new List<int>()
                {
                    4,5,20,30,40,50
                };
                List<int> list_types = new List<int>()
                {
                    4,5,10,20,30,40,50,60,70
                };
                int op04 = 0;
                int op05 = 0;
                int op20 = 0;
                int op30 = 0;
                int op40 = 0;
                int op50 = 0;
                string sql = @"select * from PMC_ProductionGreenLight where salenum = '" + entity.工单号 + "'";
                DataTable dt = DataFactory.Database().FindTableBySql(sql);
                string dsl = string.Format(@"select isnull( sum(CONVERT(int, op04)),0) op04 ,isnull( sum(CONVERT(int, op05)),0) op05 ,isnull( sum(CONVERT(int, op20)),0) op20,isnull( sum(CONVERT(int, op30)),0) op30,isnull( sum(CONVERT(int, op40)),0) op40,isnull( sum(CONVERT(int, op50)),0) op50 
  from Base_HSXTGDB where cpxh='{0}' and  state='1'", entity.产品型号);
                DataTable rtr = DataFactory.Database().FindTableBySql(dsl);
                string tfgs = string.Format(@" 
 select CustomerShortName,ItemNum,(select sum(QtyOrded) as sl from [10.2.50.27].QADProd.[dbo].[SalesOrdDetailNew] where ItemNum=m.ItemNum and
 left(replace(replace(replace(replace(SalesOrd,'S',''),'p',''),'B',''),'O',''),2)>=19 )  累计订单总数,(  select ISNULL( sum(qty),0) sl from OA_HatAutomation where HATPC=ItemNum) 累计发货数量,QtyOrded,已交量,待交量,库存量,还需生产数量,OP04,OP05,OP20,OP30,OP40,OP50 from (
select max(CustomerShortName) as CustomerShortName,max(ItemNum) as ItemNum,sum(QtyOrded) as QtyOrded,sum(已交量) as 已交量,sum(待交量) as 待交量,max(库存量) as 库存量,0 as 还需生产数量,0 as OP04,0 as OP05,0 as OP20,0 as OP30,0 as OP40,0 as OP50 from (
                SELECT d.CustomerShortName,b.ItemNum,b.QtyOrded as QtyOrded,b.QtyShipped as 已交量,QtyOrded-QtyShipped AS 待交量,
				库存量=isnull(( SELECT TOP 1 m.QtyOnHand
                FROM [10.2.50.27].QADProd.dbo.ItemMaster k
                INNER JOIN [10.2.50.27].QADProd.dbo.InvMaster m ON k.ItemNum=m.ItemNum AND k.Site=m.Site
                WHERE k.ItemNum = c.ItemNum),0)
                FROM [10.2.50.27].MYOA.dbo.T_QAD_SalesOrdMaster a 
                INNER JOIN [10.2.50.27].QADProd.dbo.SalesOrdDetail b ON a.SalesOrd=b.SalesOrd
                INNER JOIN [10.2.50.27].QADProd.dbo.ItemMaster c ON b.ItemNum=c.ItemNum
				inner join [10.2.50.27].MYOA.dbo.C_CRM_Customer d on a.ShipTo = d.QADCusID and d.Marks=1
                WHERE a.Marks=1  and a.SalesOrd!='19082201' and c.Descr !='CW Packing Assembly' and
				 c.Descr !='SWA Packing Assembly C' and c.Descr!='SWA Packing Assembly A' and c.Descr!='Actuator Packing Materia' 
				 and c.Descr!='V-Band Packing Assembly'
				 ) as t where 已交量<=QtyOrded  and 库存量>=0
				 GROUP BY ItemNum 
				 )m where ItemNum='{0}'
				  order by m.CustomerShortName desc, m.待交量 desc 
", entity.产品型号);
                DataTable jkc = DataFactory.Database().FindTableBySql(tfgs);
                int zlnum = 0;
                if (jkc.Rows.Count > 0)
                {
                    zlnum = Convert.ToInt32(jkc.Rows[0]["待交量"].ToString().Replace(".00000", ""));
                }


                if (DataHelper.IsExistRows(dt))
                {
                    if (entity.产品类型 == "SWA")
                    {
                        foreach (int item in list_types)
                        {
                            entity.Create();
                            entity.工序 = item;
                            if (entity.工序 == 4)
                            {
                                if (mpxs != "")
                                {
                                    entity.每盘数量 = Convert.ToInt32(mpxs);
                                }


                            }
                            else
                            {
                                entity.每盘数量 = mps;
                            }
                            if (rtr.Rows.Count > 0)
                            {
                                if (entity.工序 == 4)
                                {
                                    //  entity.旧库存 = rtr.Rows[0]["op04"].ToString();
                                    op04 = Convert.ToInt32(rtr.Rows[0]["op04"]);
                                }
                                if (entity.工序 == 5)
                                {
                                    // entity.旧库存 = rtr.Rows[0]["op05"].ToString();
                                    op05 = Convert.ToInt32(rtr.Rows[0]["op05"]);
                                }
                                if (entity.工序 == 20)
                                {
                                    //entity.旧库存 = rtr.Rows[0]["op20"].ToString();
                                    op20 = Convert.ToInt32(rtr.Rows[0]["op20"]);
                                }
                                if (entity.工序 == 30)
                                {
                                    //entity.旧库存 = rtr.Rows[0]["op30"].ToString();
                                    op30 = Convert.ToInt32(rtr.Rows[0]["op30"]);
                                }
                                if (entity.工序 == 40)
                                {
                                    //   entity.旧库存 = rtr.Rows[0]["op40"].ToString();
                                    op40 = Convert.ToInt32(rtr.Rows[0]["op40"]);
                                }
                                if (entity.工序 == 50)
                                {
                                    //   entity.旧库存 = rtr.Rows[0]["op50"].ToString();
                                    op50 = Convert.ToInt32(rtr.Rows[0]["op50"]);
                                }
                            }
                            entity.旧库存 = zlnum.ToString();
                            IsOk = DataFactory.Database().Insert(entity);

                        }
                    }
                    else
                    {
                        foreach (int item in list_type)
                        {
                            entity.Create();
                            entity.工序 = item;
                            if (entity.工序 == 4)
                            {
                                if (mpxs != "")
                                {
                                    entity.每盘数量 = Convert.ToInt32(mpxs);
                                }


                            }
                            else
                            {
                                entity.每盘数量 = mps;
                            }
                            if (rtr.Rows.Count > 0)
                            {
                                if (entity.工序 == 4)
                                {
                                    //  entity.旧库存 = rtr.Rows[0]["op04"].ToString();
                                    op04 = Convert.ToInt32(rtr.Rows[0]["op04"]);
                                }
                                if (entity.工序 == 5)
                                {
                                    // entity.旧库存 = rtr.Rows[0]["op05"].ToString();
                                    op05 = Convert.ToInt32(rtr.Rows[0]["op05"]);
                                }
                                if (entity.工序 == 20)
                                {
                                    //entity.旧库存 = rtr.Rows[0]["op20"].ToString();
                                    op20 = Convert.ToInt32(rtr.Rows[0]["op20"]);
                                }
                                if (entity.工序 == 30)
                                {
                                    //entity.旧库存 = rtr.Rows[0]["op30"].ToString();
                                    op30 = Convert.ToInt32(rtr.Rows[0]["op30"]);
                                }
                                if (entity.工序 == 40)
                                {
                                    //   entity.旧库存 = rtr.Rows[0]["op40"].ToString();
                                    op40 = Convert.ToInt32(rtr.Rows[0]["op40"]);
                                }
                                if (entity.工序 == 50)
                                {
                                    //   entity.旧库存 = rtr.Rows[0]["op50"].ToString();
                                    op50 = Convert.ToInt32(rtr.Rows[0]["op50"]);
                                }
                            }
                            entity.旧库存 = zlnum.ToString();
                            IsOk = DataFactory.Database().Insert(entity);

                        }
                    }

                    string updasql = string.Format(@"insert into Base_HSXTGDB(id,cpxh,gdh,op04,op05,op20,op30,op40,op50,state,createdate) values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}')", Guid.NewGuid().ToString(), entity.产品型号, entity.工单号, -op04, -op05, -op20, -op30, -op40, -op50, "1", DateTime.Now);
                    DataFactory.Database().FindTableBySql(updasql);
                }
                else
                {
                    Message = "此加工单：" + entity.工单号 + "并未在开灯数据中存在，请先进行开灯流程！切记，不开灯的工单不允许生产！";
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }


        public ActionResult PCBJ(string KeyValue, string gx)
        {
            string sql = string.Format(@"select * from 锻件排除报警表 where PARTCODE='{0}' and GX='{1}'", KeyValue, gx);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            if (dt.Rows.Count > 0)
            {
                return Content(new JsonMessage { Success = true, Code = "-1", Message = "当前件码和工序以排除报警!" }.ToString());
            }
            else
            {
                string sqls = string.Format(@"insert into 锻件排除报警表 values('{0}','{1}')", KeyValue, gx);
                DataFactory.Database().FindTableBySql(sqls.ToString());
                return Content(new JsonMessage { Success = true, Code = "1", Message = "排除报警成功!" }.ToString());
            }
        }
        public ActionResult BinDingItemsJsonTo()
        {
            string sql = string.Format(@"select distinct 产品型号 as Code, 产品型号 as FullName from PMC_WIP生产计划 where  (是否关闭 is null or  是否关闭='否' or 是否关闭='') and 工单号 in(
                    SELECT DISTINCT a.WorkOrd FROM[10.2.50.27].QADProd.dbo.WorkOrdMaster a INNER JOIN [10.2.50.27].MYOA.dbo.T_Me_ProcessingData b ON a.WorkOrd = b.gdh and a.STATUS <> 'C' AND a.ItemNum = 产品型号)");
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(list.ToJson());
        }
        public ActionResult BinDingItemsJsonTo2()
        {
            string sql = "select distinct 工单号 as Code,工单号 as FullName  from PMC_WIP生产计划 where 工单号 <> 'N/A'  and (是否关闭 is null or  是否关闭='否' or 是否关闭='') ";
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(list.ToJson());
        }

        public ActionResult BinDingItemsJsonToss(string jm)
        {
            string sql = "select distinct 工单号 as Code,工单号 as FullName,工单总量 as gdzl  from PMC_WIP生产计划 where 工单号 <> 'N/A'  and (是否关闭 is null or  是否关闭='否' or 是否关闭='') and 产品型号='" + jm + "' ";
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
            if (list.Rows.Count == 0)
            {
                string sqls = string.Format(@" select top 1 salenum as FullName,salenum Code,'' gdzl  from  PMC_ProductionGreenLight  where itemnum='{0}' order by CreateDate desc ", jm);
                list = DataFactory.Database().FindTableBySql(sqls.ToString());
            }
            else
            {

            }
            return Content(list.ToJson());
        }
        public ActionResult ShowS(string jm, string jgd)
        {
            return Content("");
        }
        public ActionResult BinDingItemsJsonTo3(string jma)
        {
            string sql = "select distinct 工单号 as Code,工单号 as FullName  from PMC_WIP生产计划 where 工单号 <> 'N/A'  and (是否关闭 is null or  是否关闭='否' or 是否关闭='') and 产品型号='" + jma + "'";
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(list.ToJson());
        }

        public ActionResult ProductionHighchart()
        {

            return View();
        }


        public ActionResult GetCategoriesArray()
        {
            string mmSQL = "select distinct 工单号,产品型号 from PMC_WIP生产计划 where 工单号 <> 'N/A' and (是否关闭 is null or  是否关闭='否' or 是否关闭='') order by 工单号";
            DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
            StringBuilder sb = new StringBuilder();
            sb.Append("[");
            string mm产品型号 = "";
            string mm工单号 = "";
            for (int i = 0; i < mmDT.Rows.Count; i++)
            {
                mm产品型号 = mmDT.Rows[i]["产品型号"].ToString();
                mm工单号 = mmDT.Rows[i]["工单号"].ToString();
                sb.Append("\"" + mm产品型号 + "<br/>" + mm工单号 + "\"");
                if (i < mmDT.Rows.Count - 1)
                {
                    sb.Append(",");
                }
            }
            sb.Append("]");
            return Content(sb.ToString());
        }

        public ActionResult GetSeriesArray()
        {
            string mmSQL = "select distinct 工单号,工单总量 from PMC_WIP生产计划 where 工单号 <> 'N/A' and (是否关闭 is null or  是否关闭='否' or 是否关闭='') order by 工单号";
            DataTable mmDT_工单号 = DataFactory.Database().FindTableBySql(mmSQL);
            mmSQL = "select * from 字典_工序 order by 排序号";
            DataTable mmDT_工序 = DataFactory.Database().FindTableBySql(mmSQL);

            mmSQL = @"select tt.工序,tt.工单号,(select sum(t.进出数量) from PMC_WIP进出登记记录 t where t.生产计划ID = tt.生产计划ID) as 加工量 from PMC_WIP生产计划 tt where 工单号 <> 'N/A'
order by 工单号, 工序";
            DataTable mmDT_数量 = DataFactory.Database().FindTableBySql(mmSQL);
            DataRow[] mmDRs = null;
            StringBuilder sb = new StringBuilder();
            sb.Append("[");
            for (int i = 0; i < mmDT_工序.Rows.Count; i++)
            {
                sb.Append("{");
                sb.Append("\"name\":\"" + mmDT_工序.Rows[i]["工序名称"].ToString() + "\"");
                sb.Append(",");
                sb.Append("\"data\":[");
                for (int j = 0; j < mmDT_工单号.Rows.Count; j++)
                {
                    mmDRs = mmDT_数量.Select(" 工单号 = '" + mmDT_工单号.Rows[j]["工单号"].ToString() + "' and 工序 = '" + mmDT_工序.Rows[i]["工序ID"].ToString() + "'");
                    if (mmDRs.Length > 0)
                    {
                        sb.Append(Convert.ToInt32(mmDRs[0]["加工量"] != DBNull.Value ? mmDRs[0]["加工量"] : 0));
                    }
                    else
                    {
                        sb.Append(0);
                    }
                    if (j < mmDT_工单号.Rows.Count - 1)
                    {
                        sb.Append(",");
                    }
                }
                sb.Append("],\"stack\": \"male\"");
                sb.Append("}");

                if (i < mmDT_工序.Rows.Count - 1)
                {
                    sb.Append(",");

                }
            }
            sb.Append(",");
            sb.Append("{");
            sb.Append("\"name\":\"加工单总计划量\"");
            sb.Append(",\"color\": \"#FF0000\",");
            sb.Append("\"data\":[");
            for (int i = 0; i < mmDT_工单号.Rows.Count; i++)
            {
                sb.Append(Convert.ToInt32(mmDT_工单号.Rows[i]["工单总量"].ToString()));
                if (i < mmDT_工单号.Rows.Count - 1)
                {
                    sb.Append(",");
                }
            }
            sb.Append("],\"stack\": \"man\"}");
            sb.Append("]");
            return Content(sb.ToString());
        }


        public ActionResult ProductionDetails()
        {
            return View();
        }

        public ActionResult categoriesArrayDates(string KeyValue)
        {
            string mmSQL = "select distinct 结存日期 from 物料_流转记录 where 工单号 = '" + KeyValue + "' order by 结存日期";
            DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
            StringBuilder sb = new StringBuilder();
            sb.Append("[");
            for (int i = 0; i < mmDT.Rows.Count; i++)
            {
                sb.Append("\"" + Convert.ToDateTime(mmDT.Rows[i]["结存日期"]).ToString("yyyy-MM-dd") + "\"");
                if (i < mmDT.Rows.Count - 1)
                {
                    sb.Append(",");
                }
            }
            sb.Append("]");
            return Content(sb.ToString());
        }

        public ActionResult seriesArrayNumbers(string KeyValue)
        {
            string mmSQL = "select distinct 结存日期 from 物料_流转记录 where 工单号 = '" + KeyValue + "' order by 结存日期";
            DataTable mmDT_日期 = DataFactory.Database().FindTableBySql(mmSQL);

            mmSQL = "select * from 字典_工序 t order by 排序号";
            DataTable mmDT_工序 = DataFactory.Database().FindTableBySql(mmSQL);

            mmSQL = "select * from 物料_流转记录 where 工单号 = '" + KeyValue + "' order by 结存日期,工序";
            DataTable mmDT_结存 = DataFactory.Database().FindTableBySql(mmSQL);
            DataRow[] mmDRs = null;
            StringBuilder sb = new StringBuilder();
            sb.Append("[");
            for (int i = 0; i < mmDT_工序.Rows.Count; i++)
            {
                sb.Append("{");
                sb.Append("\"name\":\"" + mmDT_工序.Rows[i]["工序名称"].ToString() + "\"");
                sb.Append(",");
                sb.Append("\"data\":[");
                for (int j = 0; j < mmDT_日期.Rows.Count; j++)
                {
                    mmDRs = mmDT_结存.Select(" 工序 = '" + mmDT_工序.Rows[i]["工序ID"].ToString() + "' and 结存日期 = '" + mmDT_日期.Rows[j]["结存日期"].ToString() + "'");
                    if (mmDRs.Length > 0)
                    {
                        sb.Append(mmDRs[0]["结存"] != DBNull.Value ? Convert.ToInt32(mmDRs[0]["结存"]) : 0);
                    }
                    else
                    {
                        sb.Append(0);
                    }

                    if (j < mmDT_日期.Rows.Count - 1)
                    {
                        sb.Append(",");
                    }
                }
                sb.Append("]");
                sb.Append("}");
                if (i < mmDT_工序.Rows.Count - 1)
                {
                    sb.Append(",");
                }
            }
            sb.Append("]");
            return Content(sb.ToString());
        }

        public ActionResult MoveStorage()
        {
            return View();
        }


        public ActionResult QuestionGoodsIndex()
        {
            return View();
        }

        public ActionResult QuestionGoodsJson(string cpxh, string jgdh, JqGridParam jqgridparam)
        {
            string[] parameters = new string[2];
            try
            {
                PMC_WIP生产计划Bll bll = new PMC_WIP生产计划Bll();
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetJsonListYC(cpxh, jgdh, ref jqgridparam);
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

        public ActionResult QuestionGoodsDetialsJson(string keywords, JqGridParam jqgridparam)
        {
            物料_问题物料登记记录Bll bll = new 物料_问题物料登记记录Bll();
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetJsonList(keywords, ref jqgridparam);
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

        public ActionResult QuestionGoodsForm()
        {
            return View();
        }

        public ActionResult SubmitQuestionGoodsForm(物料_问题物料登记记录 entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功" : "编辑成功";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    entity.Modify(KeyValue);
                    IsOk = DataFactory.Database().Update<物料_问题物料登记记录>(entity);
                }
                else
                {
                    entity.Create();
                    IsOk = DataFactory.Database().Insert<物料_问题物料登记记录>(entity);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult SetQuestionGoodsForm(string KeyValue)
        {
            物料_问题物料登记记录 entity = DataFactory.Database().FindEntity<物料_问题物料登记记录>(KeyValue);
            return Content(entity.ToJson());
        }

        public ActionResult QuestionGoodsDelete(string KeyValue)
        {
            try
            {
                int rows = DataFactory.Database().Delete<物料_问题物料登记记录>(KeyValue);
                return Content(new JsonMessage { Success = true, Code = rows.ToString(), Message = "删除成功" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult DownloadApproveCountOrderIndex()
        {
            return View();
        }

        public ActionResult GetProductionOrderNumberList()
        {
            string mmSQL = "select distinct 工单号 as Code, 工单号 as FullName from PMC_WIP生产计划 where 工单号 <> 'N/A' order by 工单号";
            DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
            return Content(JsonHelper.DtToJsonNonEscape(mmDT));
        }


        #region 工单数据
        public static DataTable fun_工单号(string s_班次)
        {
            string year = DateTime.Now.ToShortDateString();
            string sql = string.Format(@"  
select      ROW_NUMBER() OVER(ORDER BY a.id DESC) as 编号,     a.*,( select count(*) from MFG_ProductInfo where dateTime >=(
  select top 1 b.starttime from OA_PMCSCPGTo b 
  where b.mainid=a.id
  ) and dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,'{0}')+' '+f.Endtime else  '{0} '+f.Endtime end)
  and ( jobNum = a.ControlCode or jobNum=a.HCodek))*isnull(REPLACE(a.zz,'&nbsp;','1'),1) sssl,(case when ClassPaiCha!='' and ClassPaiCha is not null then ClassPaiCha else classproduction end ) as pcsl,
			 (select '{0} '+Starttime from OA_ABCBaiCitime where Shift=a.Shift) as StartTimes,
			 (select '{0} '+Endtime from OA_ABCBaiCitime where Shift=a.Shift) as Endtimes,
         ( select count(*) from MFG_ProductInfo where dateTime >=(
 select top 1 b.starttime from OA_PMCSCPGTo b 
  where b.mainid=a.id
  ) and dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,'{0}')+' '+f.Endtime else  '{0} '+f.Endtime end)
  and jobNum=a.HCodek) bhgsl,( (
						  select COUNT(*)
 from[dbo].[MFG_ProductInfo] where ( jobNum = a.ControlCode or jobNum=a.HCodek) and  dateTime >='{0} '+f.Starttime
 and dateTime <='{0} '+f.Endtime
 ) /3600.0) hs,isnull(
			 (select sum(CONVERT(DECIMAL(5,2), DATEDIFF(SECOND,c.starttime,isnull(c.endtime,DATEADD(hh,8,c.starttime)))/3600.0)) from OA_PMCSCPGTo c where a.id=c.mainid),0) as ssjhs,
( select count(*) from MFG_ProductInfo where dateTime >=(
 select top 1 b.starttime from OA_PMCSCPGTo b 
  where b.mainid=a.id
  ) and dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,'{0}')+' '+f.Endtime else  '{0} '+f.Endtime end)
  and  jobNum = a.ControlCode ) aglls ,
            				totalNumber = 0
                         from OA_PMCSCPG a  left join OA_ABCBaiCitime f on a.Shift = f.Shift  
            			 where 1=1   and Machineplatform<>'CC-07-051'  and Datework >= '{0}' and Datework<='{1}'  and a.Shift='{2}'    ", year, year, s_班次);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);

            DataView dv = new DataView(dt);
            dv.Sort = "id desc";
            return dt;
        }



        public DataTable fun_today()
        {

            string ss = "";
            string st_早 = "08:30";
            string st_中 = "16:30";
            string st_晚 = DateTime.Now.AddDays(1).ToShortDateString();
            st_晚 = st_晚 + " " + "01:00";
            DateTime t1 = Convert.ToDateTime(st_早);
            DateTime t2 = Convert.ToDateTime(st_中);
            DateTime t3 = DateTime.Now;
            DateTime t4 = Convert.ToDateTime(st_晚);

            if (DateTime.Compare(t3, t1) > 0 && DateTime.Compare(t3, t2) < 0)
            {

                ss = "A";
            }
            else if (DateTime.Compare(t3, t2) > 0 && DateTime.Compare(t3, t4) < 0)
            {
                ss = "B";

            }
            else
            {
                ss = "C";
            }
            DataTable dt_tody = fun_工单号(ss);


            return dt_tody;
        }

        public double timespan(DateTime dt2)
        {
            TimeSpan ts = DateTime.Now - dt2;
            return ts.TotalMinutes;
        }

        #endregion




        public double fun_整(double dtemp)
        {
            var curValue = dtemp;
            double count = 0;
            if ((int)curValue < curValue)
            {
                //这是小数bai
                count = Convert.ToInt32(dtemp) + 1;
            }
            else if ((int)curValue == curValue)
            {
                //这是整数
                count = Convert.ToInt32(dtemp);
            }
            return count;
        }


        public ActionResult DownloadProductionOrderNumberExcel(string number)
        {
            Dictionary<int[], string> intDic = new Dictionary<int[], string>();
            Dictionary<int[], string> stringDic = new Dictionary<int[], string>();
            bool b_是否有值 = true;
            #region SQL
            TimerTasks mmtk = new TimerTasks();
            string mmSQL = mmtk.SqlmmDt(number);
            #endregion

            DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);

            if (mmDT.Rows[0]["产品类型"].ToString() == "CW")
            {
                if (mmDT.Rows.Count <= 0)
                {
                    b_是否有值 = false;
                }
                int sum = 500;
                #region  代制待发数据处理旧

                Dictionary<string, List<string>> s_代制总数据 = new Dictionary<string, List<string>>();
                Dictionary<string, List<string>> s_代发总数据 = new Dictionary<string, List<string>>();
                Dictionary<string, List<string>> s_在制总数据 = new Dictionary<string, List<string>>();

                Dictionary<string, List<string>> s_设备总数居 = new Dictionary<string, List<string>>();

                DataTable dt_当前班次工单号 = fun_today();
                Dictionary<string, string> s_库位A = new Dictionary<string, string>();
                Dictionary<string, string> s_上架 = new Dictionary<string, string>();
                string s_51 = "";
                if (b_是否有值 == true)
                {
                    // Thread.Sleep(1000);
                    DataTable dt_在制 = getMake(mmDT.Rows[0]["工单号"].ToString());
                    foreach (DataRow dr in dt_在制.Rows)
                    {
                        if (dr["WIP库位A结存"].ToString() == "")
                        {
                            dr["WIP库位A结存"] = 0;
                        }
                        if (dr["WIP库位B结存"].ToString() == "")
                        {
                            dr["WIP库位B结存"] = 0;
                        }
                        double sxss = double.Parse(dr["WIP库位A结存"].ToString()) + double.Parse(dr["WIP库位B结存"].ToString());
                        if (!s_库位A.ContainsKey(dr["工序"].ToString()))
                        {
                            s_库位A.Add(dr["工序"].ToString(), sxss.ToString());
                            s_上架.Add(dr["工序"].ToString(), dr["生产库位结存"].ToString());
                        }


                        if (dr["工序"].ToString() == "50")
                        {
                            if (dr["入库汇总"].ToString() != "")
                            {
                                if (dr["出库汇总"].ToString() == "")
                                {
                                    dr["出库汇总"] = "0";
                                }

                                int xx = System.Math.Abs(int.Parse(dr["出库汇总"].ToString()));
                                s_51 = xx.ToString();
                            }
                            else
                            {
                                s_51 = "0";
                            }
                        }
                    }


                    string[] nums = { "4", "5", "10", "20", "30", "40", "50" };
                    //string[] nums = { "10", "20", "30"};
                    double s_所有数量 = 0;

                    for (int i = 1; i < nums.Length; i++)
                    {
                        string sqlWhere = "";

                        sqlWhere += string.Format("工序='{0}'", nums[i].ToString());
                        DataRow[] dr_在制 = dt_在制.Select(sqlWhere);
                        if (dr_在制.Length > 0)
                        {
                            s_所有数量 = double.Parse(dr_在制[0]["在制数量"].ToString() == "" ? "0" : dr_在制[0]["在制数量"].ToString());
                        }

                        double do_代制 = 0;
                        double do_代发 = 0;

                        DataTable d_代发 = new DataTable();
                        double t_差 = 0;
                        List<string> s_代制数据 = new List<string>();
                        List<string> s_代发数据 = new List<string>();
                        List<string> s_在制数量 = new List<string>();
                        List<string> s_设备名称 = new List<string>();
                        DataRow[] dr_工单号 = dt_当前班次工单号.Select(string.Format("Processingnumber='{0}' and Processname='{1}' ", number, nums[i]));
                        double 盘数 = fun_整(s_所有数量 / Convert.ToInt32(mmDT.Rows[0]["每盘数量"]));

                        string qsl = string.Format(@"select 每盘数量 from PMC_WIP生产计划 where 工单号='{0}' and 产品型号='{1}'  and 工序='4'", number, mmDT.Rows[0]["产品型号"].ToString());
                        DataTable tdt = DataFactory.Database().FindTableBySql(qsl);
                        if (tdt.Rows.Count > 0)
                        {
                            sum = Convert.ToInt32(tdt.Rows[0]["每盘数量"]);
                        }
                        if (dr_工单号.Length > 0)
                        {
                            for (int k = 0; k < dr_工单号.Length; k++)
                            {
                                DataRow dr = dr_工单号[k];
                                s_设备名称.Add(dr["Devicename"].ToString());
                                string s_代发 = string.Format(@" 
                            select count(*) from MFG_ProductInfo
                            where jobNum in (select ControlCode from OA_PMCSCPG  where id='{5}') and 
                            dateTime>=
                            (select top 1 a.登记时间 from PMC_WIP进出登记记录 a left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID where 产品型号='{1}' and 工序='{4}' and a.登记类型='出' order by a.登记时间 desc)  
                            ", DateTime.Now.ToShortDateString(), mmDT.Rows[0]["产品型号"].ToString(), number, nums[i].ToString(), nums[i - 1].ToString(), dr["id"].ToString());
                                d_代发 = DataFactory.Database().FindTableBySql(s_代发);
                                do_代发 = double.Parse(d_代发.Rows[0][0].ToString());

                                #region 在制数量判断

                                string sql = string.Format("select  top 1 * from MFG_ProductInfo  where   jobNum='{0}'    order by  dateTime desc", dr["Controlcode"].ToString());
                                DataTable dt_new = DataFactory.Database().FindTableBySql(sql);
                                int zZhi = 0;
                                if (dt_new.Rows.Count > 0)
                                {
                                    t_差 = timespan(DateTime.Parse(dt_new.Rows[0]["dateTime"].ToString()));
                                    if (t_差 <= 20 && t_差 > 0)
                                    {
                                        if (dr["Devicename"].ToString() == "五轴（巨浪）")
                                        {
                                            s_在制数量.Add("2");
                                            zZhi = 2;
                                        }
                                        else
                                        {
                                            s_在制数量.Add("1");
                                            zZhi = 1;
                                        }
                                    }
                                    else if (t_差 < 0)
                                    {
                                        s_在制数量.Add("0");
                                    }
                                }
                                else
                                {
                                    s_在制数量.Add("0");
                                }
                                #endregion
                                #region


                                if (dr_在制.Length > 0)
                                {
                                    //if (true)
                                    //{

                                    //}
                                    int i_工单数量 = dr_工单号.Length;

                                    if (dr_在制[0]["在制数量"].ToString() == "0")
                                    {
                                        do_代制 = 0;
                                        do_代发 = 0;
                                        s_代制数据.Add(do_代制.ToString());

                                    }
                                    else if (i_工单数量 == 1)
                                    {
                                        do_代制 = double.Parse(dr_在制[0]["在制数量"].ToString()) - do_代发 - zZhi;
                                        s_代制数据.Add(do_代制.ToString());
                                    }
                                    else if (i_工单数量 > 1)//工单数=整数 且不唯一
                                    {
                                        //if (代发_一次==true)
                                        //{



                                        if (盘数 > i_工单数量)
                                        {
                                            if (k < 盘数)
                                            {
                                                if (nums[i].ToString() == "5")
                                                {
                                                    do_代制 = sum - do_代发 - zZhi;
                                                    s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                                }
                                                else
                                                {
                                                    do_代制 = Convert.ToInt32(mmDT.Rows[0]["每盘数量"]) - do_代发 - zZhi;
                                                    s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                                }

                                            }
                                            else if (k == 盘数)
                                            {
                                                do_代制 = s_所有数量 - do_代发 - zZhi;
                                            }
                                        }
                                        else if (盘数 == i_工单数量)
                                        {
                                            if (k + 1 < 盘数)
                                            {
                                                if (nums[i].ToString() == "5")
                                                {
                                                    do_代制 = sum - do_代发 - zZhi;
                                                    s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                                }
                                                else
                                                {
                                                    do_代制 = Convert.ToInt32(mmDT.Rows[0]["每盘数量"]) - do_代发 - zZhi;
                                                    s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                                }

                                            }
                                            else if (k + 1 == 盘数)
                                            {
                                                do_代制 = s_所有数量 - do_代发 - zZhi;
                                            }
                                        }
                                        else if (盘数 < i_工单数量)
                                        {
                                            if (k + 1 <= 盘数)
                                            {
                                                if (nums[i].ToString() == "5")
                                                {

                                                    do_代制 = sum - do_代发 - zZhi;
                                                    s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                                }
                                                else
                                                {
                                                    do_代制 = Convert.ToInt32(mmDT.Rows[0]["每盘数量"]) - do_代发 - zZhi;
                                                    s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                                }

                                            }
                                            else if (k + 1 > 盘数)
                                            {
                                                do_代制 = 0 - do_代发 - zZhi;
                                            }
                                        }
                                        s_代制数据.Add(do_代制.ToString());
                                    }
                                    else
                                    {
                                        do_代制 = double.Parse(dr_在制[0]["在制数量"].ToString()) - do_代发;
                                        s_代制数据.Add(do_代制.ToString());
                                    }
                                    s_代发数据.Add(do_代发.ToString());
                                }
                                #endregion

                            }

                        }
                        #region
                        else
                        {
                            string s_代发 = string.Format(@" 
select count(*) from MFG_ProductInfo
where jobNum in (select ControlCode from OA_PMCSCPG where Datework='{0}' and Shift='A' and Partnumber='{1}' and Processingnumber='{2}'
and Processname='{3}' and Machineplatform <> 'CC-07-051') and 
dateTime>=
(select top 1 a.登记时间 from PMC_WIP进出登记记录 a left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID where 产品型号='{1}' and 工序='{4}' and a.登记类型='出' order by a.登记时间 desc)  
", DateTime.Now.ToShortDateString(), mmDT.Rows[0]["产品型号"].ToString(), number, nums[i].ToString(), nums[i - 1].ToString());
                            d_代发 = DataFactory.Database().FindTableBySql(s_代发);

                            if (dr_在制.Length > 0)
                            {
                                do_代发 = double.Parse(d_代发.Rows[0][0].ToString());
                                if (dr_在制[0]["在制数量"].ToString() == "0")
                                {
                                    do_代制 = 0;
                                    do_代发 = 0;
                                }
                                else
                                {
                                    do_代制 = double.Parse(dr_在制[0]["在制数量"].ToString() == "" ? "0" : dr_在制[0]["在制数量"].ToString()) - do_代发;
                                }
                                do_代制 = double.Parse(do_代制.ToString());
                                do_代发 = double.Parse(do_代发.ToString());


                                s_代制数据.Add(do_代制.ToString());
                                s_代发数据.Add(do_代发.ToString());
                            }
                        }

                        #endregion

                        s_设备总数居.Add(nums[i].ToString(), s_设备名称);
                        s_代制总数据.Add(nums[i].ToString(), s_代制数据);
                        s_代发总数据.Add(nums[i].ToString(), s_代发数据);
                        s_在制总数据.Add(nums[i].ToString(), s_在制数量);
                    }
                }
                #endregion
                #region  代制待发数据处理
                Dictionary<int[], Dictionary<string, string>> diAll = new Dictionary<int[], Dictionary<string, string>>();
                SBBHSZ(mmDT.Rows[0]["产品型号"].ToString(), number);
                string sqls1 = string.Format(" select * from Base_量产订单设备GY");
                DataTable dtg = DataFactory.Database().FindTableBySql(sqls1);
                string sqlZz = "";
                string CWsql = string.Format(@"select * from PMC_WIP生产计划 where 工单号='{0}'", mmDT.Rows[0]["工单号"].ToString());
                DataTable CWdt = DataFactory.Database().FindTableBySql(CWsql);
                for (int u = 0; u < dtg.Rows.Count; u++)
                {
                    List<string> s_代制数据 = new List<string>();
                    List<string> s_代发数据 = new List<string>();
                    List<string> s_在制数量 = new List<string>();
                    List<string> s_设备名称 = new List<string>();
                    bool types = true;
                    if (CWdt.Rows[0]["产品类型"].ToString() == "SWA")
                    {
                        if (dtg.Rows[u]["gx"].ToString() == "50")
                        {
                            types = false;
                        }

                    }
                    if (types && (dtg.Rows[u]["gx"].ToString() == "4" || dtg.Rows[u]["gx"].ToString() == "5" || dtg.Rows[u]["gx"].ToString() == "50" || dtg.Rows[u]["gx"].ToString() == "10"))
                    {
                        string gxs = dtg.Rows[u]["gx"].ToString();
                        if (dtg.Rows[u]["gx"].ToString() == "50")
                        {
                            gxs = "40";
                        }

                        if (CWdt.Rows[0]["产品类型"].ToString() == "SWA")
                        {


                            if (dtg.Rows[u]["gx"].ToString() == "10")
                            {
                                gxs = "5";
                            }
                        }
                        else
                        {
                            if (dtg.Rows[u]["gx"].ToString() == "5")
                            {
                                gxs = "4";
                            }
                        }

                        sqlZz = string.Format(@"select -mpsl-(  select  isnull( sum(进出数量),0) from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}'   and 工序='{3}' and 工单号='{1}'  and 登记类型='出' 
  ) - isnull( (select SUM(登记数量) from 物料_问题物料登记记录 a
 left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID  where 产品型号='{0}'   and 工序='{2}' and 工单号='{1}' and a.生产计划ID=b.生产计划ID  and a.登记类型 in( '调试','可疑','不合格')   ),0)  sl from (
 select isnull( sum(进出数量),0) as mpsl from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}' and 登记类型 in ('入','交班') and 工序='{2}' and 工单号='{1}'
 ) t ", mmDT.Rows[0]["产品型号"].ToString(), number, dtg.Rows[u]["gx"].ToString(), gxs);
                    }
                    else
                    {
                        TimerTasks tim = new TimerTasks();
                        string dqgx = dtg.Rows[u]["gx"].ToString();
                        string qzgx = "";
                        qzgx = tim.LxBind(dqgx, qzgx, mmDT.Rows[0]["工单号"].ToString());

                        sqlZz = string.Format(@"  select isnull( -mpsl- (  select  isnull( sum(进出数量),0) from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}'   and 工序='{1}' and 工单号='{2}'  and 登记类型='出' and 设备编号='{3}'
  )-(select top 1  (isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '调试' and 设备名称='{3}'),0)+isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '可疑'  and 设备名称='{3}'),0)+isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '不合格' and 设备名称='{3}'),0)) as zzz
from PMC_WIP生产计划 t where 1=1  and 工单号 ='{2}' and 工序='{4}' ),0)+( select isnull( sum(CONVERT(int, xhl)),0) from PMC_核数库存 where jgd='{2}' and gx='{4}' and sbbh='{3}')  sl  from (
 select isnull(sum(进出数量),0) as mpsl from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}' and 登记类型 in ('入','交班') and 工序='{4}' and 工单号='{2}' and 设备编号='{3}'
 ) t ", mmDT.Rows[0]["产品型号"].ToString(), qzgx, number, dtg.Rows[u]["sbbh"].ToString(), dqgx);

                    }

                    DataTable dtZzz = DataFactory.Database().FindTableBySql(sqlZz);//总在制
                    int dzsl = 0;
                    if (DataHelper.IsExistRows(dtZzz))
                    {
                        dzsl = Convert.ToInt32(dtZzz.Rows[0]["sl"]);//待制数量
                    }

                    string sqlzzs = string.Format(@"	select isnull(zz,0) zz from OA_PMCSCPG  WHERE  Partnumber='{0}' and Processingnumber='{1}' and Processname='{2}' and Machineplatform='{3}' and   Datework='{4}'", mmDT.Rows[0]["产品型号"].ToString(), number, dtg.Rows[u]["gx"].ToString(), dtg.Rows[u]["sbbh"].ToString(), DateTime.Now.ToString("yyyy-MM-dd"));  //找当前设备当前班次当前工序加工单件码是否存在派工单然后取主轴数据即在制数据
                    DataTable dtzzs = DataFactory.Database().FindTableBySql(sqlzzs);
                    int zzsl = 0;//在制数量---主轴数
                    if (DataHelper.IsExistRows(dtzzs))
                    {
                        zzsl = Convert.ToInt32(dtzzs.Rows[0]["zz"]);
                    }

                    //寻找当前有开门关门多少次，依据最后一盘出来的时间领料时间
                    string sqlDF = string.Format(@"select count(*) num from MFG_ProductInfo
  where jobNum =(
  select devicenumber from [10.2.50.27].myoa.dbo.t_me_device where sbbh='1WZ-03-046') and  dateTime>=
  (select top 1 a.登记时间 from PMC_WIP进出登记记录 a left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID where b.工单号='{0}'
  and 产品型号='{1}' and 设备编号='{2}' and 工序='{3}' and a.登记类型='出' order by a.登记时间 desc )
                            ", number, mmDT.Rows[0]["产品型号"].ToString(), dtg.Rows[u]["sbbh"].ToString(), dtg.Rows[u]["gx"].ToString());
                    int dfsl = 0;
                    DataTable dtdf = DataFactory.Database().FindTableBySql(sqlDF);
                    dfsl = Convert.ToInt32(dtdf.Rows[0]["num"]);//待发数量
                    if (CWdt.Rows[0]["产品类型"].ToString() == "SWA")
                    {
                        if (true)
                        {

                            dzsl = dzsl - zzsl - dfsl;//得到待制数量
                            if ((dzsl + zzsl + dfsl) != 0)
                            {
                                stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "OP" + dtg.Rows[u]["gx"].ToString());//工序
                                stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]), Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dtg.Rows[u]["sbmc"].ToString());//设备名称
                                stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 1, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dzsl.ToString());//待制
                                stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 2, +Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, zzsl.ToString());//在制
                                stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 3, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dfsl.ToString());//待发
                            }
                            else
                            {
                                stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "OP" + dtg.Rows[u]["gx"].ToString());//工序
                                stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]), Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dtg.Rows[u]["sbmc"].ToString());//设备名称
                                stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 1, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "0");//待制
                                stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 2, +Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "0");//在制
                                stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 3, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "0");//待发
                            }
                        }
                        else
                        {
                            //stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "OP" + dtg.Rows[u]["gx"].ToString());//工序
                            //stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]), Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dtg.Rows[u]["sbmc"].ToString());//设备名称
                        }
                    }
                    else
                    {
                        if (dtg.Rows[u]["gx"].ToString() != "50")
                        {
                            dzsl = dzsl - zzsl - dfsl;//得到待制数量
                        }
                        if (dtg.Rows[u]["gx"].ToString() != "4" && dtg.Rows[u]["gx"].ToString() != "50")
                        {
                            if ((dzsl + zzsl + dfsl) != 0)
                            {
                                stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "OP" + dtg.Rows[u]["gx"].ToString());//工序
                                stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]), Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dtg.Rows[u]["sbmc"].ToString());//设备名称
                                stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 1, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dzsl.ToString());//待制
                                stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 2, +Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, zzsl.ToString());//在制
                                stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 3, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dfsl.ToString());//待发
                            }
                            else
                            {
                                stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "OP" + dtg.Rows[u]["gx"].ToString());//工序
                                stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]), Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dtg.Rows[u]["sbmc"].ToString());//设备名称
                                stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 1, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "0");//待制
                                stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 2, +Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "0");//在制
                                stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 3, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "0");//待发
                            }
                        }
                        else
                        {
                            stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "OP" + dtg.Rows[u]["gx"].ToString());//工序
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]), Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dtg.Rows[u]["sbmc"].ToString());//设备名称
                        }
                    }



                }

                #endregion

                int dz5 = 0;
                int dz20 = 0;
                int dz30 = 0;
                int dz40 = 0;
                int dz50 = 0;
                if (b_是否有值 == true)
                {
                    #region 左侧部分
                    stringDic.Add(new int[] { 2, 1 }, number);//工单号	
                                                              //stringDic.Add(new int[] { 0, 4 }, DateTime.Now.ToString("HH:mm"));//时间	
                    stringDic.Add(new int[] { 3, 1 }, mmDT.Rows[0]["产品型号"].ToString());//产品 P/C	

                    TimerTasks ks = new TimerTasks();
                    string jkcsql = string.Format(@"   select jlsl from PMC_ProductionGreenLight where SaleNum='{0}'", number);
                    DataTable jkcdt = DataFactory.Database().FindTableBySql(jkcsql);
                    stringDic.Add(new int[] { 7, 8 }, ks.WIP旧库存(mmDT.Rows[0]["产品型号"].ToString(), number).ToString());
                    int xqlTemp = Convert.ToInt32(jkcdt.Rows[0]["jlsl"]) - ks.WIP旧库存(mmDT.Rows[0]["产品型号"].ToString(), number);
                    if (xqlTemp < 0)
                    {
                        stringDic.Add(new int[] { 4, 2 }, "0");//订单量（个）	
                    }
                    else
                    {
                        stringDic.Add(new int[] { 4, 2 }, xqlTemp.ToString());//订单量（个）	
                    }

                    stringDic.Add(new int[] { 2, 13 }, mmDT.Rows[0]["待出货"] != DBNull.Value ? mmDT.Rows[0]["待出货"].ToString() : "0");//OP04 待发（个）	
                    stringDic.Add(new int[] { 86, 0 }, mmDT.Rows[0]["累积出货台账"] != DBNull.Value ? mmDT.Rows[0]["累积出货台账"].ToString() : "0");//OP04 累积出货台账（个）	

                    string gxsql = string.Format(@"select (select sum(进出数量) from PMC_WIP进出登记记录 a where (经手人 not like '%孙少凯%' or 经手人 is null) and a.生产计划id=b.生产计划id  and 登记类型='入') sl,* from PMC_WIP生产计划 b where 工单号='{0}' and (工序='4'or 工序='5')  order by 工序 asc", number);
                    DataTable gxdt = DataFactory.Database().FindTableBySql(gxsql);

                    stringDic.Add(new int[] { 3, 14 }, gxdt.Rows[0]["sl"] != DBNull.Value ? gxdt.Rows[0]["sl"].ToString() : "0");//OP04 累积出货台账（个）	

                    stringDic.Add(new int[] { 2, 5 }, mmDT.Rows[0]["耗损率"].ToString());
                    stringDic.Add(new int[] { 4, 5 }, mmDT.Rows[0]["切割棒料"].ToString());
                    string sqlsss = string.Format(@"select * from PMC_WIP生产计划 where 产品型号='{0}' and 工单号='{1}' ", mmDT.Rows[0]["产品型号"].ToString(), number);
                    DataTable sts = DataFactory.Database().FindTableBySql(sqlsss);
                    stringDic.Add(new int[] { 3, 8 }, sts.Rows[0]["每盘数量"].ToString());
                    #endregion

                    // WIP旧库存

                    string hssql = string.Format(@"select isnull(( select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='4')
,0) p4,isnull(( select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='5')
,0) p5,isnull( (select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='20')
,0) p20,isnull(( select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='30')
,0) p30,isnull( (select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='40')
,0) p40,isnull( (select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='50')
,0) p50 
	  ", number);
                    DataTable hsdts = DataFactory.Database().FindTableBySql(hssql);

                    stringDic.Add(new int[] { 7, 1 }, hsdts.Rows[0]["p4"].ToString());
                    stringDic.Add(new int[] { 7, 2 }, hsdts.Rows[0]["p5"].ToString());
                    stringDic.Add(new int[] { 7, 4 }, hsdts.Rows[0]["p20"].ToString());
                    stringDic.Add(new int[] { 7, 5 }, hsdts.Rows[0]["p30"].ToString());
                    stringDic.Add(new int[] { 7, 6 }, hsdts.Rows[0]["p40"].ToString());
                    stringDic.Add(new int[] { 7, 7 }, hsdts.Rows[0]["p50"].ToString());

                    #region 库位WIP仓储量 - OP04~51（个）
                    if (CWdt.Rows[0]["产品类型"].ToString() == "SWA")
                    {
                        stringDic.Add(new int[] { 88, 0 }, mmDT.Rows[0]["WIP仓储量OP05"].ToString());
                        stringDic.Add(new int[] { 89, 0 }, mmDT.Rows[0]["WIP仓储量OP10"].ToString());
                        stringDic.Add(new int[] { 90, 0 }, mmDT.Rows[0]["WIP仓储量OP20"].ToString());
                        // stringDic.Add(new int[] { 91, 0 }, mmDT.Rows[0]["WIP仓储量OP50"].ToString());
                        stringDic.Add(new int[] { 92, 0 }, mmDT.Rows[0]["WIP仓储量OP60"].ToString());
                        stringDic.Add(new int[] { 29, 1 }, mmDT.Rows[0]["WIP仓储量OP70"].ToString());
                    }
                    else
                    {
                        stringDic.Add(new int[] { 87, 0 }, mmDT.Rows[0]["WIP仓储量OP04"].ToString());
                        stringDic.Add(new int[] { 88, 0 }, mmDT.Rows[0]["WIP仓储量OP05"].ToString());
                        stringDic.Add(new int[] { 89, 0 }, mmDT.Rows[0]["WIP仓储量OP10"].ToString());
                        stringDic.Add(new int[] { 90, 0 }, mmDT.Rows[0]["WIP仓储量OP20"].ToString());
                        stringDic.Add(new int[] { 91, 0 }, mmDT.Rows[0]["WIP仓储量OP30"].ToString());
                        stringDic.Add(new int[] { 92, 0 }, mmDT.Rows[0]["WIP仓储量OP40"].ToString());
                        stringDic.Add(new int[] { 29, 1 }, mmDT.Rows[0]["WIP仓储量OP50"].ToString());
                    }

                    if (s_51 == "")
                    {
                        s_51 = "0";//已出货（个）	
                    }
                    //    stringDic.Add(new int[] { 29, 1 }, s_51);
                    #endregion


                    #region  上架


                    stringDic.Add(new int[] { 14, 1 }, mmDT.Rows[0]["新上架OP05"] != DBNull.Value ? mmDT.Rows[0]["新上架OP05"].ToString() : "0");
                    stringDic.Add(new int[] { 14, 2 }, mmDT.Rows[0]["新上架OP10"] != DBNull.Value ? mmDT.Rows[0]["新上架OP10"].ToString() : "0");
                    stringDic.Add(new int[] { 14, 3 }, mmDT.Rows[0]["新上架OP20"] != DBNull.Value ? mmDT.Rows[0]["新上架OP20"].ToString() : "0");
                    stringDic.Add(new int[] { 14, 4 }, mmDT.Rows[0]["新上架OP30"] != DBNull.Value ? mmDT.Rows[0]["新上架OP30"].ToString() : "0");
                    stringDic.Add(new int[] { 14, 5 }, mmDT.Rows[0]["新上架OP40"] != DBNull.Value ? mmDT.Rows[0]["新上架OP40"].ToString() : "0");
                    stringDic.Add(new int[] { 14, 6 }, mmDT.Rows[0]["新上架OP50"] != DBNull.Value ? mmDT.Rows[0]["新上架OP50"].ToString() : "0");
                    #endregion

                    #region 调试
                    SBBHSZ(mmDT.Rows[0]["产品型号"].ToString(), number);
                    string ssql = string.Format(@"	select isnull( zb,99) zb,isnull( sum(zs),0)   zs from(
	select (select top 1  xzb from Base_量产订单设备GY where sbbh=设备名称) zb,登记数量 zs  from 物料_问题物料登记记录 a
	left join PMC_WIP生产计划 b on a.生产计划ID= b.生产计划ID  where b.工单号='{0}'and 登记类型='调试' ) t group by zb", number);
                    DataTable sls = DataFactory.Database().FindTableBySql(ssql);

                    if (sls.Rows.Count > 0)
                    {
                        for (int i = 0; i < sls.Rows.Count; i++)
                        {
                            stringDic.Add(new int[] { 15, Convert.ToInt32(sls.Rows[i]["zb"]) }, sls.Rows[i]["zs"].ToString());
                        }
                    }
                    dz5 += Convert.ToInt32(mmDT.Rows[0]["调试OP05"] != DBNull.Value ? mmDT.Rows[0]["调试OP05"].ToString() : "0");
                    dz20 += Convert.ToInt32(mmDT.Rows[0]["调试OP20"] != DBNull.Value ? mmDT.Rows[0]["调试OP20"].ToString() : "0");
                    dz30 += Convert.ToInt32(mmDT.Rows[0]["调试OP30"] != DBNull.Value ? mmDT.Rows[0]["调试OP30"].ToString() : "0");
                    dz40 += Convert.ToInt32(mmDT.Rows[0]["调试OP40"] != DBNull.Value ? mmDT.Rows[0]["调试OP40"].ToString() : "0");

                    #endregion

                    #region 可疑
                    SBBHSZ(mmDT.Rows[0]["产品型号"].ToString(), number);
                    ssql = string.Format(@"	select isnull( zb,99) zb,isnull( sum(zs),0)   zs from(
	select (select top 1 xzb from Base_量产订单设备GY where sbbh=设备名称) zb,登记数量 zs  from 物料_问题物料登记记录 a
	left join PMC_WIP生产计划 b on a.生产计划ID= b.生产计划ID  where b.工单号='{0}'and 登记类型='可疑' ) t group by zb", number);
                    sls = DataFactory.Database().FindTableBySql(ssql);
                    if (sls.Rows.Count > 0)
                    {
                        for (int i = 0; i < sls.Rows.Count; i++)
                        {
                            stringDic.Add(new int[] { 16, Convert.ToInt32(sls.Rows[i]["zb"]) }, sls.Rows[i]["zs"].ToString());
                        }
                    }
                    dz5 += Convert.ToInt32(mmDT.Rows[0]["可疑OP05"] != DBNull.Value ? mmDT.Rows[0]["可疑OP05"].ToString() : "0");
                    dz20 += Convert.ToInt32(mmDT.Rows[0]["可疑OP20"] != DBNull.Value ? mmDT.Rows[0]["可疑OP20"].ToString() : "0");
                    dz30 += Convert.ToInt32(mmDT.Rows[0]["可疑OP30"] != DBNull.Value ? mmDT.Rows[0]["可疑OP30"].ToString() : "0");
                    dz40 += Convert.ToInt32(mmDT.Rows[0]["可疑OP40"] != DBNull.Value ? mmDT.Rows[0]["可疑OP40"].ToString() : "0");
                    dz50 += Convert.ToInt32(mmDT.Rows[0]["可疑OP50"] != DBNull.Value ? mmDT.Rows[0]["可疑OP50"].ToString() : "0");
                    #endregion

                    #region 不合格
                    SBBHSZ(mmDT.Rows[0]["产品型号"].ToString(), number);
                    ssql = string.Format(@"	select isnull( zb,99) zb,isnull( sum(zs),0)   zs from(
	select (select top 1 xzb from Base_量产订单设备GY where sbbh=设备名称) zb,登记数量 zs  from 物料_问题物料登记记录 a
	left join PMC_WIP生产计划 b on a.生产计划ID= b.生产计划ID  where b.工单号='{0}'and 登记类型='不合格' ) t group by zb", number);
                    sls = DataFactory.Database().FindTableBySql(ssql);
                    if (sls.Rows.Count > 0)
                    {
                        for (int i = 0; i < sls.Rows.Count; i++)
                        {
                            stringDic.Add(new int[] { 17, Convert.ToInt32(sls.Rows[i]["zb"]) }, sls.Rows[i]["zs"].ToString());
                        }
                    }
                    dz5 += Convert.ToInt32(mmDT.Rows[0]["不合格OP05"] != DBNull.Value ? mmDT.Rows[0]["不合格OP05"].ToString() : "0");
                    dz20 += Convert.ToInt32(mmDT.Rows[0]["不合格OP20"] != DBNull.Value ? mmDT.Rows[0]["不合格OP20"].ToString() : "0");
                    dz30 += Convert.ToInt32(mmDT.Rows[0]["不合格OP30"] != DBNull.Value ? mmDT.Rows[0]["不合格OP30"].ToString() : "0");
                    dz40 += Convert.ToInt32(mmDT.Rows[0]["不合格OP40"] != DBNull.Value ? mmDT.Rows[0]["不合格OP40"].ToString() : "0");
                    #endregion

                }




                #region 下载
                try
                {
                    string name = "量产订单个数核实" + DateTime.Now.ToString("yyyyMMddmmss");
                    stringDic.Add(new int[] { 4, 8 }, sum.ToString());
                    //读取本地模板并复制一份到客户端下载路径
                    FileInfo newFileInfo = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\量产订单个数核实.xls");
                    string downFileNewPath = @"~\Resource\Document\PMC\" + name + @".xls";
                    string absoluteFileName = AppDomain.CurrentDomain.BaseDirectory + @"\Resource\Document\PMC\" + name + @".xls";
                    newFileInfo.CopyTo(absoluteFileName, true);
                    //DeriveExcel.DataToExcel(absoluteFileName, stringDic, null);
                    DeriveExcel.DataToExcelAutoSheet(absoluteFileName, "Sheet1", stringDic, null);
                    //使用流向前端响应
                    FileStream fs = new FileStream(absoluteFileName, FileMode.Open);
                    return File(fs, "application/vnd.ms-excel", Url.Encode(name + ".xls"));
                }
                catch (Exception )
                {
                    throw;
                }
                #endregion
            }
            else
            {
                //SWA
                if (mmDT.Rows.Count <= 0)
                {
                    b_是否有值 = false;
                }
                int sum = 500;
                #region  代制待发数据处理旧

                Dictionary<string, List<string>> s_代制总数据 = new Dictionary<string, List<string>>();
                Dictionary<string, List<string>> s_代发总数据 = new Dictionary<string, List<string>>();
                Dictionary<string, List<string>> s_在制总数据 = new Dictionary<string, List<string>>();

                Dictionary<string, List<string>> s_设备总数居 = new Dictionary<string, List<string>>();

                DataTable dt_当前班次工单号 = fun_today();
                Dictionary<string, string> s_库位A = new Dictionary<string, string>();
                Dictionary<string, string> s_上架 = new Dictionary<string, string>();
                string s_51 = "";
                if (b_是否有值 == true)
                {
                    // Thread.Sleep(1000);
                    DataTable dt_在制 = getMake(mmDT.Rows[0]["工单号"].ToString());
                    foreach (DataRow dr in dt_在制.Rows)
                    {
                        if (dr["WIP库位A结存"].ToString() == "")
                        {
                            dr["WIP库位A结存"] = 0;
                        }
                        if (dr["WIP库位B结存"].ToString() == "")
                        {
                            dr["WIP库位B结存"] = 0;
                        }
                        double sxss = double.Parse(dr["WIP库位A结存"].ToString()) + double.Parse(dr["WIP库位B结存"].ToString());
                        if (!s_库位A.ContainsKey(dr["工序"].ToString()))
                        {
                            s_库位A.Add(dr["工序"].ToString(), sxss.ToString());
                            s_上架.Add(dr["工序"].ToString(), dr["生产库位结存"].ToString());
                        }


                        if (dr["工序"].ToString() == "70")
                        {
                            if (dr["入库汇总"].ToString() != "")
                            {
                                if (dr["出库汇总"].ToString() == "")
                                {
                                    dr["出库汇总"] = "0";
                                }

                                int xx = System.Math.Abs(int.Parse(dr["出库汇总"].ToString()));
                                s_51 = xx.ToString();
                            }
                            else
                            {
                                s_51 = "0";
                            }
                        }
                    }


                    string[] nums = { "5", "10", "20", "30", "40", "50", "60", "70" };
                    //string[] nums = { "10", "20", "30"};
                    double s_所有数量 = 0;

                    for (int i = 1; i < nums.Length; i++)
                    {
                        string sqlWhere = "";

                        sqlWhere += string.Format("工序='{0}'", nums[i].ToString());
                        DataRow[] dr_在制 = dt_在制.Select(sqlWhere);
                        if (dr_在制.Length > 0)
                        {
                            s_所有数量 = double.Parse(dr_在制[0]["在制数量"].ToString() == "" ? "0" : dr_在制[0]["在制数量"].ToString());
                        }

                        double do_代制 = 0;
                        double do_代发 = 0;

                        DataTable d_代发 = new DataTable();
                        double t_差 = 0;
                        List<string> s_代制数据 = new List<string>();
                        List<string> s_代发数据 = new List<string>();
                        List<string> s_在制数量 = new List<string>();
                        List<string> s_设备名称 = new List<string>();
                        DataRow[] dr_工单号 = dt_当前班次工单号.Select(string.Format("Processingnumber='{0}' and Processname='{1}' ", number, nums[i]));
                        double 盘数 = fun_整(s_所有数量 / Convert.ToInt32(mmDT.Rows[0]["每盘数量"]));

                        string qsl = string.Format(@"select 每盘数量 from PMC_WIP生产计划 where 工单号='{0}' and 产品型号='{1}'  and 工序='4'", number, mmDT.Rows[0]["产品型号"].ToString());
                        DataTable tdt = DataFactory.Database().FindTableBySql(qsl);
                        if (tdt.Rows.Count > 0)
                        {
                            sum = Convert.ToInt32(tdt.Rows[0]["每盘数量"]);
                        }
                        if (dr_工单号.Length > 0)
                        {
                            for (int k = 0; k < dr_工单号.Length; k++)
                            {
                                DataRow dr = dr_工单号[k];
                                s_设备名称.Add(dr["Devicename"].ToString());
                                string s_代发 = string.Format(@" 
                            select count(*) from MFG_ProductInfo
                            where jobNum in (select ControlCode from OA_PMCSCPG  where id='{5}') and 
                            dateTime>=
                            (select top 1 a.登记时间 from PMC_WIP进出登记记录 a left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID where 产品型号='{1}' and 工序='{4}' and a.登记类型='出' order by a.登记时间 desc)  
                            ", DateTime.Now.ToShortDateString(), mmDT.Rows[0]["产品型号"].ToString(), number, nums[i].ToString(), nums[i - 1].ToString(), dr["id"].ToString());
                                d_代发 = DataFactory.Database().FindTableBySql(s_代发);
                                do_代发 = double.Parse(d_代发.Rows[0][0].ToString());

                                #region 在制数量判断

                                string sql = string.Format("select  top 1 * from MFG_ProductInfo  where   jobNum='{0}'    order by  dateTime desc", dr["Controlcode"].ToString());
                                DataTable dt_new = DataFactory.Database().FindTableBySql(sql);
                                int zZhi = 0;
                                if (dt_new.Rows.Count > 0)
                                {
                                    t_差 = timespan(DateTime.Parse(dt_new.Rows[0]["dateTime"].ToString()));
                                    if (t_差 <= 20 && t_差 > 0)
                                    {
                                        if (dr["Devicename"].ToString() == "五轴（巨浪）")
                                        {
                                            s_在制数量.Add("2");
                                            zZhi = 2;
                                        }
                                        else
                                        {
                                            s_在制数量.Add("1");
                                            zZhi = 1;
                                        }
                                    }
                                    else if (t_差 < 0)
                                    {
                                        s_在制数量.Add("0");
                                    }
                                }
                                else
                                {
                                    s_在制数量.Add("0");
                                }
                                #endregion
                                #region


                                if (dr_在制.Length > 0)
                                {
                                    //if (true)
                                    //{

                                    //}
                                    int i_工单数量 = dr_工单号.Length;

                                    if (dr_在制[0]["在制数量"].ToString() == "0")
                                    {
                                        do_代制 = 0;
                                        do_代发 = 0;
                                        s_代制数据.Add(do_代制.ToString());

                                    }
                                    else if (i_工单数量 == 1)
                                    {
                                        do_代制 = double.Parse(dr_在制[0]["在制数量"].ToString()) - do_代发 - zZhi;
                                        s_代制数据.Add(do_代制.ToString());
                                    }
                                    else if (i_工单数量 > 1)//工单数=整数 且不唯一
                                    {
                                        //if (代发_一次==true)
                                        //{



                                        if (盘数 > i_工单数量)
                                        {
                                            if (k < 盘数)
                                            {
                                                if (nums[i].ToString() == "5")
                                                {
                                                    do_代制 = sum - do_代发 - zZhi;
                                                    s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                                }
                                                else
                                                {
                                                    do_代制 = Convert.ToInt32(mmDT.Rows[0]["每盘数量"]) - do_代发 - zZhi;
                                                    s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                                }

                                            }
                                            else if (k == 盘数)
                                            {
                                                do_代制 = s_所有数量 - do_代发 - zZhi;
                                            }
                                        }
                                        else if (盘数 == i_工单数量)
                                        {
                                            if (k + 1 < 盘数)
                                            {
                                                if (nums[i].ToString() == "5")
                                                {
                                                    do_代制 = sum - do_代发 - zZhi;
                                                    s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                                }
                                                else
                                                {
                                                    do_代制 = Convert.ToInt32(mmDT.Rows[0]["每盘数量"]) - do_代发 - zZhi;
                                                    s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                                }

                                            }
                                            else if (k + 1 == 盘数)
                                            {
                                                do_代制 = s_所有数量 - do_代发 - zZhi;
                                            }
                                        }
                                        else if (盘数 < i_工单数量)
                                        {
                                            if (k + 1 <= 盘数)
                                            {
                                                if (nums[i].ToString() == "5")
                                                {

                                                    do_代制 = sum - do_代发 - zZhi;
                                                    s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                                }
                                                else
                                                {
                                                    do_代制 = Convert.ToInt32(mmDT.Rows[0]["每盘数量"]) - do_代发 - zZhi;
                                                    s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                                }

                                            }
                                            else if (k + 1 > 盘数)
                                            {
                                                do_代制 = 0 - do_代发 - zZhi;
                                            }
                                        }
                                        s_代制数据.Add(do_代制.ToString());
                                    }
                                    else
                                    {
                                        do_代制 = double.Parse(dr_在制[0]["在制数量"].ToString()) - do_代发;
                                        s_代制数据.Add(do_代制.ToString());
                                    }
                                    s_代发数据.Add(do_代发.ToString());
                                }
                                #endregion

                            }

                        }
                        #region
                        else
                        {
                            string s_代发 = string.Format(@" 
select count(*) from MFG_ProductInfo
where jobNum in (select ControlCode from OA_PMCSCPG where Datework='{0}' and Shift='A' and Partnumber='{1}' and Processingnumber='{2}'
and Processname='{3}' and Machineplatform <> 'CC-07-051') and 
dateTime>=
(select top 1 a.登记时间 from PMC_WIP进出登记记录 a left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID where 产品型号='{1}' and 工序='{4}' and a.登记类型='出' order by a.登记时间 desc)  
", DateTime.Now.ToShortDateString(), mmDT.Rows[0]["产品型号"].ToString(), number, nums[i].ToString(), nums[i - 1].ToString());
                            d_代发 = DataFactory.Database().FindTableBySql(s_代发);

                            if (dr_在制.Length > 0)
                            {
                                do_代发 = double.Parse(d_代发.Rows[0][0].ToString());
                                if (dr_在制[0]["在制数量"].ToString() == "0")
                                {
                                    do_代制 = 0;
                                    do_代发 = 0;
                                }
                                else
                                {
                                    do_代制 = double.Parse(dr_在制[0]["在制数量"].ToString() == "" ? "0" : dr_在制[0]["在制数量"].ToString()) - do_代发;
                                }
                                do_代制 = double.Parse(do_代制.ToString());
                                do_代发 = double.Parse(do_代发.ToString());


                                s_代制数据.Add(do_代制.ToString());
                                s_代发数据.Add(do_代发.ToString());
                            }
                        }

                        #endregion

                        s_设备总数居.Add(nums[i].ToString(), s_设备名称);
                        s_代制总数据.Add(nums[i].ToString(), s_代制数据);
                        s_代发总数据.Add(nums[i].ToString(), s_代发数据);
                        s_在制总数据.Add(nums[i].ToString(), s_在制数量);
                    }
                }
                #endregion
                #region  代制待发数据处理
                Dictionary<int[], Dictionary<string, string>> diAll = new Dictionary<int[], Dictionary<string, string>>();
                SBBHSZ(mmDT.Rows[0]["产品型号"].ToString(), number);
                string sqls1 = string.Format(" select * from Base_量产订单设备GY");
                DataTable dtg = DataFactory.Database().FindTableBySql(sqls1);
                string sqlZz = "";
                string CWsql = string.Format(@"select * from PMC_WIP生产计划 where 工单号='{0}'", mmDT.Rows[0]["工单号"].ToString());
                DataTable CWdt = DataFactory.Database().FindTableBySql(CWsql);
                for (int u = 0; u < dtg.Rows.Count; u++)
                {
                    List<string> s_代制数据 = new List<string>();
                    List<string> s_代发数据 = new List<string>();
                    List<string> s_在制数量 = new List<string>();
                    List<string> s_设备名称 = new List<string>();
                   
                    if (dtg.Rows[u]["gx"].ToString() == "4" || dtg.Rows[u]["gx"].ToString() == "5" || dtg.Rows[u]["gx"].ToString() == "70" || dtg.Rows[u]["gx"].ToString() == "10")
                    {
                        string gxs = dtg.Rows[u]["gx"].ToString();
                        if (dtg.Rows[u]["gx"].ToString() == "70")
                        {
                            gxs = "60";
                        }
                        if (dtg.Rows[u]["gx"].ToString() == "10")
                        {
                            gxs = "4";
                        }
                        if (dtg.Rows[u]["gx"].ToString() == "10")
                        {
                            gxs = "5";
                        }

                        sqlZz = string.Format(@"select -mpsl-(  select  isnull( sum(进出数量),0) from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}'   and 工序='{3}' and 工单号='{1}'  and 登记类型='出' 
  ) - isnull( (select SUM(登记数量) from 物料_问题物料登记记录 a
 left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID  where 产品型号='{0}'   and 工序='{2}' and 工单号='{1}' and a.生产计划ID=b.生产计划ID  and a.登记类型 in( '调试','可疑','不合格')   ),0)  sl from (
 select isnull( sum(进出数量),0) as mpsl from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}' and 登记类型 in ('入','交班') and 工序='{2}' and 工单号='{1}'
 ) t ", mmDT.Rows[0]["产品型号"].ToString(), number, dtg.Rows[u]["gx"].ToString(), gxs);
                    }
                    else
                    {
                        TimerTasks tim = new TimerTasks();
                        string dqgx = dtg.Rows[u]["gx"].ToString();
                        string qzgx = "";
                        qzgx = tim.LxBind(dqgx, qzgx, mmDT.Rows[0]["工单号"].ToString());

                        sqlZz = string.Format(@"  select isnull( -mpsl- (  select  isnull( sum(进出数量),0) from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}'   and 工序='{1}' and 工单号='{2}'  and 登记类型='出' and 设备编号='{3}'
  )-(select top 1  (isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '调试' and 设备名称='{3}'),0)+isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '可疑'  and 设备名称='{3}'),0)+isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '不合格' and 设备名称='{3}'),0)) as zzz
from PMC_WIP生产计划 t where 1=1  and 工单号 ='{2}' and 工序='{4}' ),0)+( select isnull( sum(CONVERT(int, xhl)),0) from PMC_核数库存 where jgd='{2}' and gx='{4}' and sbbh='{3}')  sl  from (
 select isnull(sum(进出数量),0) as mpsl from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}' and 登记类型 in ('入','交班') and 工序='{4}' and 工单号='{2}' and 设备编号='{3}'
 ) t ", mmDT.Rows[0]["产品型号"].ToString(), qzgx, number, dtg.Rows[u]["sbbh"].ToString(), dqgx);

                    }

                    DataTable dtZzz = DataFactory.Database().FindTableBySql(sqlZz);//总在制
                    int dzsl = 0;
                    if (DataHelper.IsExistRows(dtZzz))
                    {
                        dzsl = Convert.ToInt32(dtZzz.Rows[0]["sl"]);//待制数量
                    }

                    string sqlzzs = string.Format(@"	select isnull(zz,0) zz from OA_PMCSCPG  WHERE  Partnumber='{0}' and Processingnumber='{1}' and Processname='{2}' and Machineplatform='{3}' and   Datework='{4}'", mmDT.Rows[0]["产品型号"].ToString(), number, dtg.Rows[u]["gx"].ToString(), dtg.Rows[u]["sbbh"].ToString(), DateTime.Now.ToString("yyyy-MM-dd"));  //找当前设备当前班次当前工序加工单件码是否存在派工单然后取主轴数据即在制数据
                    DataTable dtzzs = DataFactory.Database().FindTableBySql(sqlzzs);
                    int zzsl = 0;//在制数量---主轴数
                    if (DataHelper.IsExistRows(dtzzs))
                    {
                        zzsl = Convert.ToInt32(dtzzs.Rows[0]["zz"]);
                    }

                    //寻找当前有开门关门多少次，依据最后一盘出来的时间领料时间
                    string sqlDF = string.Format(@"select count(*) num from MFG_ProductInfo
  where jobNum =(
  select devicenumber from [10.2.50.27].myoa.dbo.t_me_device where sbbh='1WZ-03-046') and  dateTime>=
  (select top 1 a.登记时间 from PMC_WIP进出登记记录 a left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID where b.工单号='{0}'
  and 产品型号='{1}' and 设备编号='{2}' and 工序='{3}' and a.登记类型='出' order by a.登记时间 desc )
                            ", number, mmDT.Rows[0]["产品型号"].ToString(), dtg.Rows[u]["sbbh"].ToString(), dtg.Rows[u]["gx"].ToString());
                    int dfsl = 0;
                    DataTable dtdf = DataFactory.Database().FindTableBySql(sqlDF);
                    dfsl = Convert.ToInt32(dtdf.Rows[0]["num"]);//待发数量


                    if (true)
                    {
                        dzsl = dzsl - zzsl - dfsl;//得到待制数量
                    }
                    if (dtg.Rows[u]["gx"].ToString() != "5")
                    {
                        if ((dzsl + zzsl + dfsl) != 0)
                        {
                            stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "OP" + dtg.Rows[u]["gx"].ToString());//工序
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]), Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dtg.Rows[u]["sbmc"].ToString());//设备名称
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 1, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dzsl.ToString());//待制
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 2, +Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, zzsl.ToString());//在制
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 3, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dfsl.ToString());//待发
                        }
                        else
                        {
                            stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "OP" + dtg.Rows[u]["gx"].ToString());//工序
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]), Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dtg.Rows[u]["sbmc"].ToString());//设备名称
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 1, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "0");//待制
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 2, +Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "0");//在制
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 3, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "0");//待发
                        }
                    }
                    else
                    {
                        stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "OP" + dtg.Rows[u]["gx"].ToString());//工序
                        stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]), Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dtg.Rows[u]["sbmc"].ToString());//设备名称
                    }




                }

                #endregion

                if (b_是否有值 == true)
                {
                    #region 左侧部分
                    stringDic.Add(new int[] { 2, 1 }, number);//工单号	
                                                              //stringDic.Add(new int[] { 0, 4 }, DateTime.Now.ToString("HH:mm"));//时间	
                    stringDic.Add(new int[] { 3, 1 }, mmDT.Rows[0]["产品型号"].ToString());//产品 P/C	

                    TimerTasks ks = new TimerTasks();
                    string jkcsql = string.Format(@"   select jlsl from PMC_ProductionGreenLight where SaleNum='{0}'", number);
                    DataTable jkcdt = DataFactory.Database().FindTableBySql(jkcsql);

                    stringDic.Add(new int[] { 7, 8 }, ks.WIP旧库存(mmDT.Rows[0]["产品型号"].ToString(), number).ToString());
                    int xqlTemp = Convert.ToInt32(jkcdt.Rows[0]["jlsl"]) - ks.WIP旧库存(mmDT.Rows[0]["产品型号"].ToString(), number);
                    if (xqlTemp < 0)
                    {
                        stringDic.Add(new int[] { 4, 2 }, "0");//订单量（个）	
                    }
                    else
                    {
                        stringDic.Add(new int[] { 4, 2 }, xqlTemp.ToString());//订单量（个）	
                    }
                    stringDic.Add(new int[] { 2, 13 }, mmDT.Rows[0]["待出货"] != DBNull.Value ? mmDT.Rows[0]["待出货"].ToString() : "0");//OP04 待发（个）	
                    stringDic.Add(new int[] { 86, 0 }, mmDT.Rows[0]["累积出货台账"] != DBNull.Value ? mmDT.Rows[0]["累积出货台账"].ToString() : "0");//OP04 累积出货台账（个）	

                    string gxsql = string.Format(@"select (select sum(进出数量) from PMC_WIP进出登记记录 a where (经手人 not like '%孙少凯%' or 经手人 is null) and a.生产计划id=b.生产计划id  and 登记类型='入') sl,* from PMC_WIP生产计划 b where 工单号='{0}' and (工序='4'or 工序='5')  order by 工序 asc", number);
                    DataTable gxdt = DataFactory.Database().FindTableBySql(gxsql);

                    stringDic.Add(new int[] { 3, 14 }, gxdt.Rows[0]["sl"] != DBNull.Value ? gxdt.Rows[0]["sl"].ToString() : "0");//OP05 累积出货台账（个）	

                    stringDic.Add(new int[] { 2, 5 }, mmDT.Rows[0]["耗损率"].ToString());
                    stringDic.Add(new int[] { 4, 5 }, mmDT.Rows[0]["切割棒料"].ToString());
                    string sqlsss = string.Format(@"select * from PMC_WIP生产计划 where 产品型号='{0}' and 工单号='{1}' ", mmDT.Rows[0]["产品型号"].ToString(), number);
                    DataTable sts = DataFactory.Database().FindTableBySql(sqlsss);
                    stringDic.Add(new int[] { 3, 8 }, sts.Rows[0]["每盘数量"].ToString());
                    #endregion

                    // WIP旧库存

                    string hssql = string.Format(@"select isnull(( select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='4')
,0) p4,isnull(( select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='5')
,0) p5,isnull( (select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='20')
,0) p20,isnull(( select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='30')
,0) p30,isnull( (select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='40')
,0) p40,isnull( (select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='50')
,0) p50 
	  ", number);
                    DataTable hsdts = DataFactory.Database().FindTableBySql(hssql);

                    stringDic.Add(new int[] { 7, 1 }, hsdts.Rows[0]["p4"].ToString());
                    stringDic.Add(new int[] { 7, 2 }, hsdts.Rows[0]["p5"].ToString());
                    stringDic.Add(new int[] { 7, 4 }, hsdts.Rows[0]["p20"].ToString());
                    stringDic.Add(new int[] { 7, 5 }, hsdts.Rows[0]["p30"].ToString());
                    stringDic.Add(new int[] { 7, 6 }, hsdts.Rows[0]["p40"].ToString());
                    stringDic.Add(new int[] { 7, 7 }, hsdts.Rows[0]["p50"].ToString());

                    #region 库位WIP仓储量 - OP04~51（个）

                    stringDic.Add(new int[] { 23, 0 }, "OP10");
                    stringDic.Add(new int[] { 24, 0 }, "OP20");
                    stringDic.Add(new int[] { 25, 0 }, "OP30");
                    stringDic.Add(new int[] { 26, 0 }, "OP40");
                    stringDic.Add(new int[] { 27, 0 }, "OP50");
                    stringDic.Add(new int[] { 28, 0 }, "OP60");
                    stringDic.Add(new int[] { 89, 0 }, mmDT.Rows[0]["WIP仓储量OP10"].ToString());
                    stringDic.Add(new int[] { 90, 0 }, mmDT.Rows[0]["WIP仓储量OP20"].ToString());
                    stringDic.Add(new int[] { 91, 0 }, mmDT.Rows[0]["WIP仓储量OP30"].ToString());
                    stringDic.Add(new int[] { 92, 0 }, mmDT.Rows[0]["WIP仓储量OP40"].ToString());
                    stringDic.Add(new int[] { 93, 0 }, mmDT.Rows[0]["WIP仓储量OP50"].ToString());
                    stringDic.Add(new int[] { 95, 0 }, mmDT.Rows[0]["WIP仓储量OP60"].ToString());
                    stringDic.Add(new int[] { 29, 1 }, mmDT.Rows[0]["WIP仓储量OP70"].ToString());


                    if (s_51 == "")
                    {
                        s_51 = "0";//已出货（个）	
                    }
                    //    stringDic.Add(new int[] { 29, 1 }, s_51);
                    #endregion


                    #region  上架


                    stringDic.Add(new int[] { 14, 1 }, mmDT.Rows[0]["新上架OP10"] != DBNull.Value ? mmDT.Rows[0]["新上架OP10"].ToString() : "0");
                    stringDic.Add(new int[] { 14, 2 }, mmDT.Rows[0]["新上架OP20"] != DBNull.Value ? mmDT.Rows[0]["新上架OP20"].ToString() : "0");
                    stringDic.Add(new int[] { 14, 3 }, mmDT.Rows[0]["新上架OP30"] != DBNull.Value ? mmDT.Rows[0]["新上架OP30"].ToString() : "0");
                    stringDic.Add(new int[] { 14, 4 }, mmDT.Rows[0]["新上架OP40"] != DBNull.Value ? mmDT.Rows[0]["新上架OP40"].ToString() : "0");
                    stringDic.Add(new int[] { 14, 5 }, mmDT.Rows[0]["新上架OP50"] != DBNull.Value ? mmDT.Rows[0]["新上架OP50"].ToString() : "0");
                    stringDic.Add(new int[] { 14, 6 }, mmDT.Rows[0]["新上架OP60"] != DBNull.Value ? mmDT.Rows[0]["新上架OP60"].ToString() : "0");
                    stringDic.Add(new int[] { 14, 7 }, mmDT.Rows[0]["新上架OP70"] != DBNull.Value ? mmDT.Rows[0]["新上架OP60"].ToString() : "0");
                    #endregion

                    #region 调试
                    SBBHSZ(mmDT.Rows[0]["产品型号"].ToString(), number);
                    string ssql = string.Format(@"	select isnull( zb,99) zb,isnull( sum(zs),0)   zs from(
	select (select top 1  xzb from Base_量产订单设备GY where sbbh=设备名称) zb,登记数量 zs  from 物料_问题物料登记记录 a
	left join PMC_WIP生产计划 b on a.生产计划ID= b.生产计划ID  where b.工单号='{0}'and 登记类型='调试' ) t group by zb", number);
                    DataTable sls = DataFactory.Database().FindTableBySql(ssql);

                    if (sls.Rows.Count > 0)
                    {
                        for (int i = 0; i < sls.Rows.Count; i++)
                        {
                            stringDic.Add(new int[] { 15, Convert.ToInt32(sls.Rows[i]["zb"]) }, sls.Rows[i]["zs"].ToString());
                        }
                    }

                    #endregion

                    #region 可疑
                    SBBHSZ(mmDT.Rows[0]["产品型号"].ToString(), number);
                    ssql = string.Format(@"	select isnull( zb,99) zb,isnull( sum(zs),0)   zs from(
	select (select top 1 xzb from Base_量产订单设备GY where sbbh=设备名称) zb,登记数量 zs  from 物料_问题物料登记记录 a
	left join PMC_WIP生产计划 b on a.生产计划ID= b.生产计划ID  where b.工单号='{0}'and 登记类型='可疑' ) t group by zb", number);
                    sls = DataFactory.Database().FindTableBySql(ssql);
                    if (sls.Rows.Count > 0)
                    {
                        for (int i = 0; i < sls.Rows.Count; i++)
                        {
                            stringDic.Add(new int[] { 16, Convert.ToInt32(sls.Rows[i]["zb"]) }, sls.Rows[i]["zs"].ToString());
                        }
                    }
                    #endregion

                    #region 不合格
                    SBBHSZ(mmDT.Rows[0]["产品型号"].ToString(), number);
                    ssql = string.Format(@"	select isnull( zb,99) zb,isnull( sum(zs),0)   zs from(
	select (select top 1 xzb from Base_量产订单设备GY where sbbh=设备名称) zb,登记数量 zs  from 物料_问题物料登记记录 a
	left join PMC_WIP生产计划 b on a.生产计划ID= b.生产计划ID  where b.工单号='{0}'and 登记类型='不合格' ) t group by zb", number);
                    sls = DataFactory.Database().FindTableBySql(ssql);
                    if (sls.Rows.Count > 0)
                    {
                        for (int i = 0; i < sls.Rows.Count; i++)
                        {
                            stringDic.Add(new int[] { 17, Convert.ToInt32(sls.Rows[i]["zb"]) }, sls.Rows[i]["zs"].ToString());
                        }
                    }
                    #endregion

                }




                #region 下载
                try
                {
                    string name = "量产订单个数核实" + DateTime.Now.ToString("yyyyMMddmmss");
                    stringDic.Add(new int[] { 4, 8 }, sum.ToString());
                    //读取本地模板并复制一份到客户端下载路径
                    FileInfo newFileInfo = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\量产订单个数核实.xls");
                    string downFileNewPath = @"~\Resource\Document\PMC\" + name + @".xls";
                    string absoluteFileName = AppDomain.CurrentDomain.BaseDirectory + @"\Resource\Document\PMC\" + name + @".xls";
                    newFileInfo.CopyTo(absoluteFileName, true);
                    //DeriveExcel.DataToExcel(absoluteFileName, stringDic, null);
                    DeriveExcel.DataToExcelAutoSheet(absoluteFileName, "Sheet1", stringDic, null);
                    //使用流向前端响应
                    FileStream fs = new FileStream(absoluteFileName, FileMode.Open);
                    return File(fs, "application/vnd.ms-excel", Url.Encode(name + ".xls"));
                }
                catch (Exception )
                {
                    throw;
                }
                #endregion
            }
        }



        public ActionResult TSFile(string number)
        {
            Dictionary<int[], string> intDic = new Dictionary<int[], string>();
            Dictionary<int[], string> stringDic = new Dictionary<int[], string>();
            //调机调试
            string ssql = string.Format(@"select *,(select top 1 devicedesc from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where sbbh= worker) sb,datediff(n,starttime,stoptime)/60.00 hs from OA_PMCSCPGToWrongto where wrong='调机调试' and id='{0}'  order by starttime desc", number);
            DataTable dtt = DataFactory.Database().FindTableBySql(ssql);
            if (dtt.Rows.Count > 0)
            {
                for (int i = 0; i < dtt.Rows.Count; i++)
                {

                    string tsql = string.Format(@"select top 1 工单号,产品型号,料盘号,经手人,登记时间 from PMC_WIP进出登记记录 a 
			left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID  where 设备编号='{1}'
			and 登记时间<='{0}' order by 登记时间 desc", dtt.Rows[i]["starttime"].ToString(), dtt.Rows[i]["worker"].ToString());
                    DataTable dts = DataFactory.Database().FindTableBySql(tsql);
                    stringDic.Add(new int[] { 1, 0 }, dts.Rows[0]["工单号"].ToString());
                    stringDic.Add(new int[] { 1, 1 }, dts.Rows[0]["产品型号"].ToString());
                    stringDic.Add(new int[] { 1, 2 }, dtt.Rows[i]["sb"].ToString());
                    stringDic.Add(new int[] { 1, 3 }, dtt.Rows[i]["starttime"].ToString());
                    stringDic.Add(new int[] { 1, 4 }, dtt.Rows[i]["stoptime"].ToString());
                    stringDic.Add(new int[] { 1, 5 }, Math.Round(Convert.ToDouble(dtt.Rows[i]["hs"].ToString()), 2).ToString());

                }
            }




            #region 下载
            try
            {
                string name = "调试调机明细" + DateTime.Now.ToString("yyyyMMddmmss");
                //读取本地模板并复制一份到客户端下载路径
                FileInfo newFileInfo = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\调试调机明细.xls");
                string downFileNewPath = @"~\Resource\Document\PMC\" + name + @".xls";
                string absoluteFileName = AppDomain.CurrentDomain.BaseDirectory + @"\Resource\Document\PMC\" + name + @".xls";
                newFileInfo.CopyTo(absoluteFileName, true);
                //DeriveExcel.DataToExcel(absoluteFileName, stringDic, null);
                DeriveExcel.DataToExcelAutoSheet(absoluteFileName, "Sheet1", stringDic, null);
                //使用流向前端响应
                FileStream fs = new FileStream(absoluteFileName, FileMode.Open);
                return File(fs, "application/vnd.ms-excel", Url.Encode(name + ".xls"));
            }
            catch (Exception )
            {
                throw;
            }
            #endregion


        }

        public void ExportExcel_inout(string keywords)
        {
            string filename = "登记记录" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称

            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            string sqls = string.Format(@"select *,(select top 1 devicedesc from  [10.2.50.27].MYOA.dbo.T_Me_Device where sbbh=设备编号) sb from (
		select * from PMC_WIP进出登记记录  union all 
      select 登记记录ID,生产计划ID,登记时间,登记类型,登记数量 as 进出数量, 经手人,备注,'','生产库位','生产中物料','','','','','','','','','','','','','','' from [dbo].[物料_问题物料登记记录]
	)  t where 生产计划ID = '{0}'
order by  登记时间 desc", keywords);

            DataTable dt1 = DataFactory.Database().FindTableBySql(sqls.ToString());

            DataTable dt = new DataTable();
            //dt.Columns.Add("登记记录ID");
            //dt.Columns.Add("生产计划ID");
            dt.Columns.Add("登记时间");
            dt.Columns.Add("登记类型");
            dt.Columns.Add("进出数量");
            dt.Columns.Add("经手人");
            dt.Columns.Add("物料类型");
            dt.Columns.Add("库位类型");
            dt.Columns.Add("WIP流水号");
            dt.Columns.Add("控制单号");
            dt.Columns.Add("料盘号");



            dt.Columns.Add("备注");
            dt.Columns.Add("是否已生成工序流转卡");
            dt.Columns.Add("设备名称");





            if (dt1 != null)
            {
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    DataRow row = dt.NewRow();
                    dt.Rows.Add(row);
                    //row["登记记录ID"] = dt1.Rows[i]["登记记录ID"].ToString();

                    row["登记时间"] = DateTime.Parse(dt1.Rows[i]["登记时间"].ToString()).ToString("yyyy-MM-dd HH:mm");
                    row["WIP流水号"] = dt1.Rows[i]["WIP流水号"].ToString();
                    row["料盘号"] = dt1.Rows[i]["料盘号"].ToString();
                    row["登记类型"] = dt1.Rows[i]["登记类型"].ToString();
                    row["进出数量"] = Convert.ToInt32(dt1.Rows[i]["进出数量"]);
                    row["经手人"] = dt1.Rows[i]["经手人"].ToString();
                    row["备注"] = dt1.Rows[i]["备注"].ToString();
                    row["是否已生成工序流转卡"] = dt1.Rows[i]["是否已生成工序流转卡"] != DBNull.Value ? dt1.Rows[i]["是否已生成工序流转卡"].ToString() : "";
                    row["物料类型"] = dt1.Rows[i]["物料类型"] != DBNull.Value ? dt1.Rows[i]["物料类型"].ToString() : "";
                    row["库位类型"] = dt1.Rows[i]["库位类型"] != DBNull.Value ? dt1.Rows[i]["库位类型"].ToString() : "";
                    row["控制单号"] = dt1.Rows[i]["控制单号"] != DBNull.Value ? dt1.Rows[i]["控制单号"].ToString() : "";
                    row["设备名称"] = dt1.Rows[i]["sb"] != DBNull.Value ? dt1.Rows[i]["sb"].ToString() : "";

                }
            }


            di2.Add(new int[] { 2, 0 }, dt);

            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\登记记录1.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", null, di2);
            //filename = Server.UrlDecode("Proforma Invoice-" + fhEntity.FhDh + ".xls");//返回客户端文件名称
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }



        public void ExportExcel_cpzs(string keywords, string cpxh, string gdh)
        {
            string filename = "产品追溯表" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称

            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
            Dictionary<int[], DataTable> OP05 = new Dictionary<int[], DataTable>();
            Dictionary<int[], DataTable> OP10 = new Dictionary<int[], DataTable>();
            Dictionary<int[], DataTable> OP20 = new Dictionary<int[], DataTable>();
            Dictionary<int[], DataTable> OP30 = new Dictionary<int[], DataTable>();
            Dictionary<int[], DataTable> OP40 = new Dictionary<int[], DataTable>();
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            string sql = string.Format(@"select * from PMC_WIP进出登记记录 where 生产计划ID='{0}'  and (批次号<> '' and 批次号 is not  null and 批次号<>'&nbsp;' )", keywords);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            int y = 0;
            if (dt.Rows.Count > 0)
            {

                filename = cpxh + "-" + gdh + "-产品追溯表" + DateTime.Now.ToShortDateString() + ".xls";
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    di1.Add(new int[] { 0, 1 + y }, cpxh);
                    di1.Add(new int[] { 1, 1 + y }, gdh);
                    string sqls = string.Format(@"select Quantitysheet from OA_PMCSCPG  where Partnumber='{0}' and Processingnumber='{1}' order by Datework desc", cpxh, gdh);
                    DataTable dtt = DataFactory.Database().FindTableBySql(sqls);
                    if (dtt.Rows.Count > 0)
                    {
                        di1.Add(new int[] { 2, 1 + y }, dtt.Rows[0]["Quantitysheet"].ToString());
                    }
                    di1.Add(new int[] { 4, 1 + y }, dt.Rows[i]["批次号"].ToString());
                    di1.Add(new int[] { 5, 1 + y }, dt.Rows[i]["颜色"].ToString());
                    string tsql = string.Format(@"select count(*) sl from PMC_WIP进出IC卡 where 登记记录id='{0}' and ickh <>''", dt.Rows[i]["登记记录ID"].ToString());
                    DataTable gst = DataFactory.Database().FindTableBySql(tsql);

                    di1.Add(new int[] { 6, 1 + y }, gst.Rows[0]["sl"].ToString() + "盘");
                    string qls = string.Format(@"select *,(select top 1 devicedesc from  [10.2.50.27].MYOA.dbo.T_Me_Device where device=a.Device) sb from [10.2.50.27].myoa.dbo.T_Me_ProcessingData a where mecode='{0}'  and marks=1", cpxh);
                    DataTable st = DataFactory.Database().FindTableBySql(qls);
                    if (st.Rows.Count > 0)
                    {
                        string op4 = "";
                        string op045 = "";
                        string op10 = "";
                        string op30 = "";
                        string op40 = "";
                        string op50 = "";
                        for (int k = 0; k < st.Rows.Count; k++)
                        {
                            if (st.Rows[k]["menum"].ToString() == "4")
                            {
                                op4 += st.Rows[k]["sb"].ToString() + "/";
                            }
                            if (st.Rows[k]["menum"].ToString() == "5" || st.Rows[k]["menum"].ToString() == "45")
                            {
                                op045 += st.Rows[k]["sb"].ToString() + "/";
                            }
                            if (st.Rows[k]["menum"].ToString() == "10" || st.Rows[k]["menum"].ToString() == "20")
                            {
                                op10 += st.Rows[k]["sb"].ToString() + "/";
                            }
                            if (st.Rows[k]["menum"].ToString() == "30")
                            {
                                op30 += st.Rows[k]["sb"].ToString() + "/";
                            }
                            if (st.Rows[k]["menum"].ToString() == "40")
                            {
                                op40 += st.Rows[k]["sb"].ToString() + "/";
                            }
                            if (st.Rows[k]["menum"].ToString() == "50")
                            {
                                op50 += st.Rows[k]["sb"].ToString() + "/";
                            }
                        }

                        if (op4.Length > 0)
                        {
                            di1.Add(new int[] { 7, 1 + y }, op4.Substring(0, op4.Length - 1));
                        }
                        if (op045.Length > 0)
                        {
                            di1.Add(new int[] { 8, 1 + y }, op045.Substring(0, op045.Length - 1));
                        }
                        if (op10.Length > 0)
                        {
                            di1.Add(new int[] { 9, 1 + y }, op10.Substring(0, op10.Length - 1));
                        }
                        if (op30.Length > 0)
                        {
                            di1.Add(new int[] { 10, 1 + y }, op30.Substring(0, op30.Length - 1));
                        }
                        if (op40.Length > 0)
                        {
                            di1.Add(new int[] { 11, 1 + y }, op40.Substring(0, op40.Length - 1));
                        }
                        if (op50.Length > 0)
                        {
                            di1.Add(new int[] { 12, 1 + y }, op50.Substring(0, op50.Length - 1));
                        }
                    }
                    y++;
                }

            }



            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\产品追溯表.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);

            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", di1, null);
            string sql05 = string.Format(@"   select * from PMC_WIP生产计划 where  (是否关闭<>'是' or 是否关闭 is null) and 产品型号='{0}' and 工单号='{1}' and 工序='5'", cpxh, gdh);
            DataTable dt05 = DataFactory.Database().FindTableBySql(sql05);
            if (dt05.Rows.Count > 0)
            {
                string sqls = string.Format(@"   select '" + cpxh + "'jm,'" + gdh + "' gd,'5' gx,料盘号,批次号,'合格' hg,经手人,登记时间,(select top 1  devicedesc from[10.2.50.27].myoa.dbo.T_Me_Device where sbbh=设备编号  and isstate='正常' and marks='1')sbmc from PMC_WIP进出登记记录 where 生产计划ID ='{0}' and 登记类型='入'", dt05.Rows[0]["生产计划ID"].ToString());
                DataTable sdt5 = DataFactory.Database().FindTableBySql(sqls);
                for (int i = 0; i < sdt5.Rows.Count; i++)
                {

                    string sqlr = string.Format(@"select b.批次号 from  PMC_WIP进出IC卡 a
		left join PMC_WIP进出登记记录 b on a.登记记录id=b.登记记录ID where (b.批次号<>'' and b.批次号<>'&nbsp;' and 批次号 is not null) and a.dbdlph='{0}'", sdt5.Rows[i]["料盘号"].ToString());
                    DataTable pc = DataFactory.Database().FindTableBySql(sqlr);
                    if (pc.Rows.Count > 0)
                    {
                        sdt5.Rows[i]["批次号"] = pc.Rows[0]["批次号"].ToString();
                    }
                    sdt5.Rows[i]["料盘号"] = sdt5.Rows[i]["料盘号"].ToString().Split('*')[2];
                }
                OP05.Add(new int[] { 1, 0 }, sdt5);
                DeriveExcel.DataToExcelAutoSheet(fileNewPath, "OP05", null, OP05);
            }
            string sql10 = string.Format(@"   select * from PMC_WIP生产计划 where  (是否关闭<>'是' or 是否关闭 is null) and 产品型号='{0}' and 工单号='{1}' and 工序='10'", cpxh, gdh);
            DataTable dt10 = DataFactory.Database().FindTableBySql(sql10);
            if (dt10.Rows.Count > 0)
            {
                string sqls = string.Format(@"   select '" + cpxh + "'jm,'" + gdh + "' gd,'10' gx,料盘号,批次号,'合格' hg,经手人,登记时间,(select top 1  devicedesc from[10.2.50.27].myoa.dbo.T_Me_Device where sbbh=设备编号  and isstate='正常' and marks='1' )sbmc from PMC_WIP进出登记记录 where 生产计划ID ='{0}' and 登记类型='入'", dt10.Rows[0]["生产计划ID"].ToString());
                DataTable sdt10 = DataFactory.Database().FindTableBySql(sqls);
                for (int i = 0; i < sdt10.Rows.Count; i++)
                {

                    string sqlr = string.Format(@"select b.批次号 from  PMC_WIP进出IC卡 a
		left join PMC_WIP进出登记记录 b on a.登记记录id=b.登记记录ID where (b.批次号<>'' and b.批次号<>'&nbsp;' and 批次号 is not null) and a.dbdlph='{0}'", sdt10.Rows[i]["料盘号"].ToString());
                    DataTable pc = DataFactory.Database().FindTableBySql(sqlr);
                    if (pc.Rows.Count > 0)
                    {
                        sdt10.Rows[i]["批次号"] = pc.Rows[0]["批次号"].ToString();
                    }
                    sdt10.Rows[i]["料盘号"] = sdt10.Rows[i]["料盘号"].ToString().Split('*')[2];
                }
                OP10.Add(new int[] { 1, 0 }, sdt10);
                DeriveExcel.DataToExcelAutoSheet(fileNewPath, "OP10", null, OP10);
            }
            string sql20 = string.Format(@"   select * from PMC_WIP生产计划 where  (是否关闭<>'是' or 是否关闭 is null) and 产品型号='{0}' and 工单号='{1}' and 工序='20'", cpxh, gdh);
            DataTable dt20 = DataFactory.Database().FindTableBySql(sql20);
            if (dt20.Rows.Count > 0)
            {
                string sqls = string.Format(@"   select '" + cpxh + "'jm,'" + gdh + "' gd,'20' gx,料盘号,批次号,'合格' hg,经手人,登记时间,(select top 1  devicedesc from[10.2.50.27].myoa.dbo.T_Me_Device where sbbh=设备编号  and isstate='正常' and marks='1' )sbmc from PMC_WIP进出登记记录 where 生产计划ID ='{0}' and 登记类型='入'", dt20.Rows[0]["生产计划ID"].ToString());
                DataTable sdt20 = DataFactory.Database().FindTableBySql(sqls);
                for (int i = 0; i < sdt20.Rows.Count; i++)
                {

                    string sqlr = string.Format(@"select b.批次号 from  PMC_WIP进出IC卡 a
		left join PMC_WIP进出登记记录 b on a.登记记录id=b.登记记录ID where (b.批次号<>'' and b.批次号<>'&nbsp;' and 批次号 is not null) and a.dbdlph='{0}'", sdt20.Rows[i]["料盘号"].ToString());
                    DataTable pc = DataFactory.Database().FindTableBySql(sqlr);
                    if (pc.Rows.Count > 0)
                    {
                        sdt20.Rows[i]["批次号"] = pc.Rows[0]["批次号"].ToString();
                    }
                    sdt20.Rows[i]["料盘号"] = sdt20.Rows[i]["料盘号"].ToString().Split('*')[2];
                }
                OP20.Add(new int[] { 1, 0 }, sdt20);
                DeriveExcel.DataToExcelAutoSheet(fileNewPath, "OP20", null, OP20);
            }

            string sql30 = string.Format(@"   select * from PMC_WIP生产计划 where  (是否关闭<>'是' or 是否关闭 is null) and 产品型号='{0}' and 工单号='{1}' and 工序='30'", cpxh, gdh);
            DataTable dt30 = DataFactory.Database().FindTableBySql(sql30);
            if (dt30.Rows.Count > 0)
            {
                string sqls = string.Format(@"   select '" + cpxh + "'jm,'" + gdh + "' gd,'30' gx,料盘号,批次号,'合格' hg,经手人,登记时间,(select top 1  devicedesc from[10.2.50.27].myoa.dbo.T_Me_Device where sbbh=设备编号  and isstate='正常' and marks='1' )sbmc from PMC_WIP进出登记记录 where 生产计划ID ='{0}' and 登记类型='入'", dt30.Rows[0]["生产计划ID"].ToString());
                DataTable sdt30 = DataFactory.Database().FindTableBySql(sqls);
                for (int i = 0; i < sdt30.Rows.Count; i++)
                {

                    string sqlr = string.Format(@"select b.批次号 from  PMC_WIP进出IC卡 a
		left join PMC_WIP进出登记记录 b on a.登记记录id=b.登记记录ID where (b.批次号<>'' and b.批次号<>'&nbsp;' and 批次号 is not null) and a.dbdlph='{0}'", sdt30.Rows[i]["料盘号"].ToString());
                    DataTable pc = DataFactory.Database().FindTableBySql(sqlr);
                    if (pc.Rows.Count > 0)
                    {
                        sdt30.Rows[i]["批次号"] = pc.Rows[0]["批次号"].ToString();
                    }
                    sdt30.Rows[i]["料盘号"] = sdt30.Rows[i]["料盘号"].ToString().Split('*')[2];
                }
                OP30.Add(new int[] { 1, 0 }, sdt30);
                DeriveExcel.DataToExcelAutoSheet(fileNewPath, "OP30", null, OP30);
            }

            string sql40 = string.Format(@"   select * from PMC_WIP生产计划 where  (是否关闭<>'是' or 是否关闭 is null) and 产品型号='{0}' and 工单号='{1}' and 工序='40'", cpxh, gdh);
            DataTable dt40 = DataFactory.Database().FindTableBySql(sql40);
            if (dt40.Rows.Count > 0)
            {
                string sqls = string.Format(@"   select '" + cpxh + "'jm,'" + gdh + "' gd,'40' gx,料盘号,批次号,'合格' hg,经手人,登记时间,(select top 1 devicedesc from[10.2.50.27].myoa.dbo.T_Me_Device where sbbh=设备编号  and isstate='正常' and marks='1')sbmc from PMC_WIP进出登记记录 where 生产计划ID ='{0}' and 登记类型='入'", dt40.Rows[0]["生产计划ID"].ToString());
                DataTable sdt40 = DataFactory.Database().FindTableBySql(sqls);
                for (int i = 0; i < sdt40.Rows.Count; i++)
                {

                    string sqlr = string.Format(@"select b.批次号 from  PMC_WIP进出IC卡 a
		left join PMC_WIP进出登记记录 b on a.登记记录id=b.登记记录ID where (b.批次号<>'' and b.批次号<>'&nbsp;' and 批次号 is not null) and a.dbdlph='{0}'", sdt40.Rows[i]["料盘号"].ToString());
                    DataTable pc = DataFactory.Database().FindTableBySql(sqlr);
                    if (pc.Rows.Count > 0)
                    {
                        sdt40.Rows[i]["批次号"] = pc.Rows[0]["批次号"].ToString();
                    }
                    sdt40.Rows[i]["料盘号"] = sdt40.Rows[i]["料盘号"].ToString().Split('*')[2];
                }
                OP40.Add(new int[] { 1, 0 }, sdt40);
                DeriveExcel.DataToExcelAutoSheet(fileNewPath, "OP40", null, OP40);
            }
            filepath = downFileNewPath;//文件虚拟路径

            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }




        public DataTable getMake(string jgdh)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(@"
select *, (select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '出') as 出库汇总,(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and  (登记类型 = '入'  or 登记类型 = '交班' )) as 入库汇总,(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID) as 结存,
(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and 库位类型='WIP库位A') as WIP库位A结存,
(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and 库位类型='WIP库位B') as WIP库位B结存,
(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and 库位类型='生产库位') as 生产库位结存 from PMC_WIP生产计划 t where 1=1 and 工序<>4");

            if (!string.IsNullOrEmpty(jgdh))
            {
                sb.Append(" and 工单号 = '" + jgdh + "'");
            }
            DataTable dt_main = DataFactory.Database().FindTableBySql(sb.ToString());
            return dt_main;
        }






        public ActionResult Form1()
        {
            return View();
        }


        /// <summary>
        /// 提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public virtual ActionResult InsertPMCJHJH(PMC_JHJH entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    PMC_JHJH Oldentity = DataFactory.Database().FindEntity<PMC_JHJH>(KeyValue);//获取没更新之前实体对象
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

        /// <summary>
        /// 表单赋值
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public ActionResult SetFormPMCJHJH(string KeyValue)
        {
            PMC_JHJH entity = DataFactory.Database().FindEntity<PMC_JHJH>(KeyValue);
            string strJson = entity.ToJson();
            return Content(strJson);
        }
        public ActionResult PMCJHJHForm()
        {
            return View();
        }

        public ActionResult PMCJHJH()
        {
            return View();
        }

        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">排序条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public virtual JsonResult GetPMCJHJHData(string ParameterJson, JqGridParam jqgridparam)
        {
            try
            {
                List<PMC_JHJH> ListData = new List<PMC_JHJH>();
                if (!string.IsNullOrEmpty(ParameterJson))
                {
                    List<DbParameter> parameter = new List<DbParameter>();
                    IList conditions = ParameterJson.JonsToList<Condition>();
                    string WhereSql = ConditionBuilder.GetWhereSql(conditions, out parameter, jqgridparam.sidx, jqgridparam.sord);
                    ListData = DataFactory.Database().FindList<PMC_JHJH>(WhereSql, parameter.ToArray());
                }
                else
                {
                    ListData = DataFactory.Database().FindList<PMC_JHJH>();
                }
                return Json(ListData, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message + "\r\n条件：" + ParameterJson);
                return null;
            }
        }

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <param name="ParentId">判断是否有子节点</param>
        /// <returns></returns>
        [HttpPost]
        public virtual ActionResult DeletePMCJHJH(string KeyValue)
        {
            string[] array = KeyValue.Split(',');
            try
            {
                var Message = "删除失败。";
                int IsOk = 0;

                IsOk = DataFactory.Database().Delete<PMC_JHJH>(array);
                if (IsOk > 0)
                {
                    Message = "删除成功。";
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                WriteLog(-1, array, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        [ManagerPermission(PermissionMode.PassLogin)]
        public ActionResult WIPSSJCIndex()
        {
            return View();
        }
        public ActionResult WIPSSJCIndexTo()
        {
            return View();
        }
        public ActionResult WIPSSJCIndexToS()
        {
            return View();
        }
        public string SQLBind(string cpxh)
        {
            string sql = string.Format(@" select CustomerShortName,ItemNum,(select sum(QtyOrded) as sl from [10.2.50.27].QADProd.[dbo].[SalesOrdDetailNew] where ItemNum=m.ItemNum and
 left(replace(replace(replace(replace(SalesOrd,'S',''),'p',''),'B',''),'O',''),2)>=19 )  累计订单总数,(  select ISNULL( sum(qty),0) sl from OA_HatAutomation where HATPC=ItemNum) 累计发货数量,QtyOrded,已交量,待交量,库存量,还需生产数量,OP04,OP05,OP20,OP30,OP40,OP50 from (
select max(CustomerShortName) as CustomerShortName,max(ItemNum) as ItemNum,sum(QtyOrded) as QtyOrded,sum(已交量) as 已交量,sum(待交量) as 待交量,max(库存量) as 库存量,0 as 还需生产数量,0 as OP04,0 as OP05,0 as OP20,0 as OP30,0 as OP40,0 as OP50 from (
                SELECT d.CustomerShortName,b.ItemNum,b.QtyOrded as QtyOrded,b.QtyShipped as 已交量,QtyOrded-QtyShipped AS 待交量,
				库存量=isnull(( SELECT TOP 1 m.QtyOnHand
                FROM [10.2.50.27].QADProd.dbo.ItemMaster k
                INNER JOIN [10.2.50.27].QADProd.dbo.InvMaster m ON k.ItemNum=m.ItemNum AND k.Site=m.Site
                WHERE k.ItemNum = c.ItemNum),0)
                FROM [10.2.50.27].MYOA.dbo.T_QAD_SalesOrdMaster a 
                INNER JOIN [10.2.50.27].QADProd.dbo.SalesOrdDetail b ON a.SalesOrd=b.SalesOrd
                INNER JOIN [10.2.50.27].QADProd.dbo.ItemMaster c ON b.ItemNum=c.ItemNum
				inner join [10.2.50.27].MYOA.dbo.C_CRM_Customer d on a.ShipTo = d.QADCusID and d.Marks=1
                WHERE a.Marks=1  and a.SalesOrd!='19082201' and c.Descr !='CW Packing Assembly' and
				 c.Descr !='SWA Packing Assembly C' and c.Descr!='SWA Packing Assembly A' and c.Descr!='Actuator Packing Materia' 
				 and c.Descr!='V-Band Packing Assembly'
				 ) as t where 已交量<=QtyOrded  and 库存量>=0
				 GROUP BY ItemNum 
				 )m where ItemNum='{0}'
				  order by m.CustomerShortName desc, m.待交量 desc ", cpxh);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0]["待交量"].ToString().Replace(".00000", "");
            }
            return "0";
        }
        public ActionResult HtmlShow()
        {
            TimerTasks tt = new TimerTasks();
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
          
            string thStylele = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: green;";
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"

SELECT 
      完工日期,CustomerShortName,SalesJob,产品型号,产品类型,工单号,isnull( xsddl,0) 工单总量 ,t.工单总量 as 总量,
      MAX(CASE 工序 WHEN '4' THEN 入库 ELSE 0 END) AS '4',
      MAX(CASE 工序 WHEN '5' THEN 入库 ELSE 0 END) AS '5',
      MAX(CASE 工序 WHEN '20' THEN 入库 ELSE 0 END) AS '20',
      MAX(CASE 工序 WHEN '30' THEN 入库 ELSE 0 END) AS '30',
      MAX(CASE 工序 WHEN '40' THEN 入库 ELSE 0 END) AS '40',
      MAX(CASE 工序 WHEN '50' THEN 入库 ELSE 0 END) AS '50',
	    MAX(CASE 工序 WHEN '4' THEN 可疑 ELSE 0 END)+ 
		MAX(CASE 工序 WHEN '5' THEN 可疑 ELSE 0 END)+
		MAX(CASE 工序 WHEN '20' THEN 可疑 ELSE 0 END)+ 
		MAX(CASE 工序 WHEN '30' THEN 可疑 ELSE 0 END)+
		MAX(CASE 工序 WHEN '40' THEN 可疑 ELSE 0 END)+
		MAX(CASE 工序 WHEN '50' THEN 可疑 ELSE 0 END) AS '可疑',
		 MAX(CASE 工序 WHEN '4' THEN 不合格 ELSE 0 END)+ 
		MAX(CASE 工序 WHEN '5' THEN 不合格 ELSE 0 END)+
		MAX(CASE 工序 WHEN '20' THEN 不合格 ELSE 0 END)+ 
		MAX(CASE 工序 WHEN '30' THEN 不合格 ELSE 0 END)+
		MAX(CASE 工序 WHEN '40' THEN 不合格 ELSE 0 END)+
		MAX(CASE 工序 WHEN '50' THEN 不合格 ELSE 0 END) AS '不合格'
FROM (select t.*,完工日期=(select 预计交期 from Base_FolwGL where 销售订单=SalesJob and 汉捷PC=产品型号 ),(select SUM(进出数量) from PMC_WIP进出登记记录 jl where jl.生产计划ID = t.生产计划ID and jl.登记时间 <= getdate() and (登记类型 = '入' or 登记类型 = '交班')) AS 入库,(select isnull(SUM(登记数量),0) from 物料_问题物料登记记录 jl where jl.生产计划ID = t.生产计划ID and jl.登记时间 <= getdate() and 登记类型='可疑') AS 可疑,
(select isnull(SUM(登记数量),0) from 物料_问题物料登记记录 jl where jl.生产计划ID = t.生产计划ID and jl.登记时间 <= getdate() and 登记类型='不合格') AS 不合格,m.CustomerShortName,m.SalesJob,xsddl=(select top 1 QtyOrded from [10.2.50.27].QADProd.dbo.SalesOrdDetail
where SalesOrd=SalesJob)  from PMC_WIP生产计划 t
left join (select c.CustomerShortName,a.SalesJob,a.WorkOrd from [10.2.50.27].QADProd.dbo.WorkOrdMaster a 
left join  [10.2.50.27].QADProd.dbo.SalesOrdMaster b on a.salesjob=b.SalesOrd
left join [10.2.50.27].myoa.dbo.C_CRM_Customer c on b.ShipTo=c.QADCusID) m on t.工单号=m.WorkOrd
where 计划日期 is not null and (是否关闭<>'是' or 是否关闭 is null) and 产品型号 <>'塑料盘（白色）'
) t   where 工单号 NOT IN (
select WORKORD from [10.2.50.27].QADProd.dbo.WorkOrdMaster WHERE STATUS='C') and 工单号 in (select 工单号  from (
 select ROW_NUMBER() OVER(ORDER BY  实际交期 asc,客户交期 asc)  as  '序号' ,*,(case when 技审='2'and 报价='2' and 开灯='2' and 排产='2' and 下单='2' and 排班='2' and 生产='2' and 入库='2' then '1' else '2' end) pc from 
 销售项目进度表 where ( id  in(select id from Base_FolwGL where 1=1 and (是否关闭<>'是' or 是否关闭 is null  )) or 
id in(select id from FLow_报价明细 where 汉捷PC not in (select 汉捷PC from Base_FolwGL)   ))  ) s where pc<>'1'  and 排班<>1 and (入库 is null or 入库<>1)) and (产品类型='CW' or 产品类型='ZJCW') 
GROUP BY 产品型号,产品类型,工单号,xsddl,CustomerShortName,SalesJob,工单总量,完工日期
order by 完工日期
");
            TimerTasks tas = new TimerTasks();
            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
            sb.Clear();
            sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
            if (dt.Rows.Count > 0)
            {
                sb.Append("<tr>");
                sb.Append("<th style='" + thStyle + "'>客户姓名</th>");
                sb.Append("<th style='" + thStyle + "'>产品件码</th>");
                sb.Append("<th style='" + thStyle + "'>尚欠量</th>");
                //sb.Append("<th style='" + thStylesf + "'>预计下次交货量</th>");
                sb.Append("<th style='" + thStyle + "'>完工日期</th>");
                sb.Append("<th style='" + thStyle + "'>加工单号</th>");
                sb.Append("<th style='" + thStyle + "'>工单量</th>");
                sb.Append("<th style='" + thStylele + "'>OP04</th>");
                sb.Append("<th style='" + thStylele + "'>OP05</th>");
                sb.Append("<th style='" + thStylele + "'>OP20</th>");
                sb.Append("<th style='" + thStylele + "'>OP30</th>");
                sb.Append("<th style='" + thStylele + "'>OP40</th>");
                sb.Append("<th style='" + thStylele + "'>OP50</th>");
                sb.Append("<th style='" + thStylele + "'>可疑</th>");
                sb.Append("<th style='" + thStylele + "'>不合格</th>");
                sb.Append("<th style='" + thStylele + "'>QAD库存</th>");
                sb.Append("<th style='" + thStylele + "'>遗失</th>");
                sb.Append("<th style='" + thStylele + "'>补料</th>");
                sb.Append("<th style='" + thStyle + "'>操作</th>");
                sb.Append("<th style='" + thStyle + "'>销售单号(参考)</th>");
                sb.Append("</tr>");
                TimerTasks sk = new TimerTasks();
                for (var i = 0; i < dt.Rows.Count; i++)
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["CustomerShortName"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["产品型号"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + SQLBind(dt.Rows[i]["产品型号"].ToString()) + "</td>");

                    //string yjxcgdl = string.Format(@" select * from Base_FolwGL where 销售订单='{0}'  ", dt.Rows[i]["SalesJob"].ToString());
                    //DataTable yjxdt = DataFactory.Database().FindTableBySql(yjxcgdl);
                    //if (yjxdt.Rows.Count > 0)
                    //{
                    //    sb.Append("<td style='" + tdStyle + "'>" + yjxdt.Rows[0]["数量"].ToString() + "</td>");
                    //}
                    //else
                    //{
                    //    sb.Append("<td style='" + tdStyle + "'>0</td>");
                    //}
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["完工日期"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["工单号"].ToString() + "</td>");
                    // sb.Append("<td style='" + tdStyle + "'>" + sk.GDHZLHSXT(dt.Rows[i]["工单号"].ToString()) + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["总量"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["4"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["5"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["20"].ToString() + "</td>");
                    if (dt.Rows[i]["CustomerShortName"].ToString() == "SRC")
                    {
                        sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["30"].ToString() + "</td>");
                    }
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["40"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["50"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["可疑"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["不合格"].ToString() + "</td>");
                    int ys = 0;
                    int bl = 0;
                    tt.DownloadProductionOrderNumberExcel(dt.Rows[i]["工单号"].ToString(), out ys, out bl);
                    sb.Append("<td style='" + tdStyle + "'>" + tas.WIP旧库存(dt.Rows[i]["产品型号"].ToString(), dt.Rows[i]["工单号"].ToString()) + "</td>");//遗失
                    sb.Append("<td style='" + tdStyle + "'>" + ys + "</td>");//遗失
                    sb.Append("<td style='" + tdStyle + "'>" + (bl + tas.WIP旧库存(dt.Rows[i]["产品型号"].ToString(), dt.Rows[i]["工单号"].ToString())) + "</td>");//补料
                    sb.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/OA/OA_PMCSCPG/DownloadProductionOrderNumberExcel?number=" + dt.Rows[i]["工单号"].ToString() + "'>点此下载量产核数表</a></td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["SalesJob"].ToString() + "</td>");
                    sb.Append("</tr>");
                }
            }
            sb.Append("</table>");

            return Content(new JsonMessage { Message = sb.ToString() }.ToString());
        }

        public ActionResult SWAHtmlShow()
        {
            TimerTasks tt = new TimerTasks();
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
            string thStylesf = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: Yellow;";
            string thStylele = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: green;";
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"			   
SELECT 
      CustomerShortName,SalesJob,产品型号,产品类型,工单号,isnull( xsddl,0) 工单总量 ,t.工单总量 as 总量,
      MAX(CASE 工序 WHEN '4' THEN 入库 ELSE 0 END) AS '4',
      MAX(CASE 工序 WHEN '5' THEN 入库 ELSE 0 END) AS '5',
	    MAX(CASE 工序 WHEN '10' THEN 入库 ELSE 0 END) AS '10',
      MAX(CASE 工序 WHEN '20' THEN 入库 ELSE 0 END) AS '20',
      MAX(CASE 工序 WHEN '30' THEN 入库 ELSE 0 END) AS '30',
      MAX(CASE 工序 WHEN '40' THEN 入库 ELSE 0 END) AS '40',
      MAX(CASE 工序 WHEN '50' THEN 入库 ELSE 0 END) AS '50',
	    MAX(CASE 工序 WHEN '60' THEN 入库 ELSE 0 END) AS '60',
		  MAX(CASE 工序 WHEN '70' THEN 入库 ELSE 0 END) AS '70',
	    MAX(CASE 工序 WHEN '4' THEN 可疑 ELSE 0 END)+ 
		MAX(CASE 工序 WHEN '5' THEN 可疑 ELSE 0 END)+
				MAX(CASE 工序 WHEN '100' THEN 可疑 ELSE 0 END)+ 
		MAX(CASE 工序 WHEN '20' THEN 可疑 ELSE 0 END)+ 
		MAX(CASE 工序 WHEN '30' THEN 可疑 ELSE 0 END)+
		MAX(CASE 工序 WHEN '40' THEN 可疑 ELSE 0 END)+
		MAX(CASE 工序 WHEN '50' THEN 可疑 ELSE 0 END)+
		MAX(CASE 工序 WHEN '60' THEN 可疑 ELSE 0 END)+
		MAX(CASE 工序 WHEN '70' THEN 可疑 ELSE 0 END) AS '可疑',
		 MAX(CASE 工序 WHEN '4' THEN 不合格 ELSE 0 END)+ 
		MAX(CASE 工序 WHEN '5' THEN 不合格 ELSE 0 END)+
		MAX(CASE 工序 WHEN '10' THEN 不合格 ELSE 0 END)+
		MAX(CASE 工序 WHEN '20' THEN 不合格 ELSE 0 END)+ 
		MAX(CASE 工序 WHEN '30' THEN 不合格 ELSE 0 END)+
		MAX(CASE 工序 WHEN '40' THEN 不合格 ELSE 0 END)+
		MAX(CASE 工序 WHEN '50' THEN 不合格 ELSE 0 END)+
		MAX(CASE 工序 WHEN '60' THEN 不合格 ELSE 0 END)+
		MAX(CASE 工序 WHEN '70' THEN 不合格 ELSE 0 END) AS '不合格'
FROM (select t.*,(select SUM(进出数量) from PMC_WIP进出登记记录 jl where jl.生产计划ID = t.生产计划ID and jl.登记时间 <= getdate() and (登记类型 = '入' or 登记类型 = '交班')) AS 入库,(select isnull(SUM(登记数量),0) from 物料_问题物料登记记录 jl where jl.生产计划ID = t.生产计划ID and jl.登记时间 <= getdate() and 登记类型='可疑') AS 可疑,
(select isnull(SUM(登记数量),0) from 物料_问题物料登记记录 jl where jl.生产计划ID = t.生产计划ID and jl.登记时间 <= getdate() and 登记类型='不合格') AS 不合格,m.CustomerShortName,m.SalesJob,xsddl=(select top 1 QtyOrded from [10.2.50.27].QADProd.dbo.SalesOrdDetail
where SalesOrd=SalesJob)  from PMC_WIP生产计划 t
left join (select c.CustomerShortName,a.SalesJob,a.WorkOrd from [10.2.50.27].QADProd.dbo.WorkOrdMaster a 
left join  [10.2.50.27].QADProd.dbo.SalesOrdMaster b on a.salesjob=b.SalesOrd
left join [10.2.50.27].myoa.dbo.C_CRM_Customer c on b.ShipTo=c.QADCusID) m on t.工单号=m.WorkOrd
where 计划日期 is not null and (是否关闭<>'是' or 是否关闭 is null) and 产品型号 <>'塑料盘（白色）'
) t   where 工单号 NOT IN (
select WORKORD from [10.2.50.27].QADProd.dbo.WorkOrdMaster WHERE STATUS='C') and 工单号 in (select wo from MFG_SCLHSub where mainid in (
select top 2 id from MFG_SCLH  order by CreateDate desc)) and 产品类型='SWA'
GROUP BY 产品型号,产品类型,工单号,xsddl,CustomerShortName,SalesJob,工单总量 
");
            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
            TimerTasks tas = new TimerTasks();
            sb.Clear();
            sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
            if (dt.Rows.Count > 0)
            {
                sb.Append("<tr>");
                sb.Append("<th style='" + thStyle + "'>客户姓名</th>");
                sb.Append("<th style='" + thStyle + "'>产品件码</th>");
                sb.Append("<th style='" + thStyle + "'>尚欠量</th>");
                sb.Append("<th style='" + thStylesf + "'>预计下次交货量</th>");
                sb.Append("<th style='" + thStyle + "'>加工单号</th>");
                sb.Append("<th style='" + thStyle + "'>工单量</th>");
                sb.Append("<th style='" + thStylele + "'>OP05</th>");
                sb.Append("<th style='" + thStylele + "'>OP10</th>");
                sb.Append("<th style='" + thStylele + "'>OP20</th>");
                sb.Append("<th style='" + thStylele + "'>OP30</th>");
                sb.Append("<th style='" + thStylele + "'>OP40</th>");
                sb.Append("<th style='" + thStylele + "'>OP50</th>");
                sb.Append("<th style='" + thStylele + "'>OP60</th>");
                sb.Append("<th style='" + thStylele + "'>OP70</th>");
                sb.Append("<th style='" + thStylele + "'>可疑</th>");
                sb.Append("<th style='" + thStylele + "'>不合格</th>");
                sb.Append("<th style='" + thStylele + "'>QAD库存</th>");
                sb.Append("<th style='" + thStylele + "'>遗失</th>");
                sb.Append("<th style='" + thStylele + "'>补料</th>");
                sb.Append("<th style='" + thStyle + "'>操作</th>");
                sb.Append("<th style='" + thStyle + "'>销售单号(参考)</th>");
                sb.Append("</tr>");
                TimerTasks sk = new TimerTasks();
                for (var i = 0; i < dt.Rows.Count; i++)
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["CustomerShortName"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["产品型号"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + SQLBind(dt.Rows[i]["产品型号"].ToString()) + "</td>");

                    string yjxcgdl = string.Format(@" select * from Base_FolwGL where 销售订单='{0}'  ", dt.Rows[i]["SalesJob"].ToString());
                    DataTable yjxdt = DataFactory.Database().FindTableBySql(yjxcgdl);
                    if (yjxdt.Rows.Count > 0)
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + yjxdt.Rows[0]["数量"].ToString() + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>0</td>");
                    }
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["工单号"].ToString() + "</td>");
                    // sb.Append("<td style='" + tdStyle + "'>" + sk.GDHZLHSXT(dt.Rows[i]["工单号"].ToString()) + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["总量"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["5"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["10"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["20"].ToString() + "</td>");
                    if (dt.Rows[i]["CustomerShortName"].ToString() == "SRC")
                    {
                        sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["30"].ToString() + "</td>");
                    }
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["40"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["50"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["60"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["70"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["可疑"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["不合格"].ToString() + "</td>");
                    int ys = 0;
                    int bl = 0;
                    tt.DownloadProductionOrderNumberExcel(dt.Rows[i]["工单号"].ToString(), out ys, out bl);
                    sb.Append("<td style='" + tdStyle + "'>" + tas.WIP旧库存(dt.Rows[i]["产品型号"].ToString(), dt.Rows[i]["工单号"].ToString()) + "</td>");//遗失
                    sb.Append("<td style='" + tdStyle + "'>" + ys + "</td>");//遗失
                    sb.Append("<td style='" + tdStyle + "'>" + (bl - tas.WIP旧库存(dt.Rows[i]["产品型号"].ToString(), dt.Rows[i]["工单号"].ToString())) + "</td>");//补料
                    sb.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/OA/OA_PMCSCPG/DownloadProductionOrderNumberExcel?number=" + dt.Rows[i]["工单号"].ToString() + "'>点此下载量产核数表</a></td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["SalesJob"].ToString() + "</td>");
                    sb.Append("</tr>");
                }
            }
            sb.Append("</table>");

            return Content(new JsonMessage { Message = sb.ToString() }.ToString());
        }

        public ActionResult HtmlShowTo(string num)
        {
            TimerTasks tt = new TimerTasks();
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
            string thStylesf = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: Yellow;";
            string thStylele = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: green;";
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"SELECT 
      完工日期,CustomerShortName,SalesJob,产品型号,工单号,isnull( xsddl,0) 工单总量,t.工单总量 as 总量,
      MAX(CASE 工序 WHEN '4' THEN 入库 ELSE 0 END) AS '4',
      MAX(CASE 工序 WHEN '5' THEN 入库 ELSE 0 END) AS '5',
      MAX(CASE 工序 WHEN '20' THEN 入库 ELSE 0 END) AS '20',
      MAX(CASE 工序 WHEN '30' THEN 入库 ELSE 0 END) AS '30',
      MAX(CASE 工序 WHEN '40' THEN 入库 ELSE 0 END) AS '40',
      MAX(CASE 工序 WHEN '50' THEN 入库 ELSE 0 END) AS '50',
	    MAX(CASE 工序 WHEN '4' THEN 可疑 ELSE 0 END)+ 
		MAX(CASE 工序 WHEN '5' THEN 可疑 ELSE 0 END)+
		MAX(CASE 工序 WHEN '20' THEN 可疑 ELSE 0 END)+ 
		MAX(CASE 工序 WHEN '30' THEN 可疑 ELSE 0 END)+
		MAX(CASE 工序 WHEN '40' THEN 可疑 ELSE 0 END)+
		MAX(CASE 工序 WHEN '50' THEN 可疑 ELSE 0 END) AS '可疑',
		 MAX(CASE 工序 WHEN '4' THEN 不合格 ELSE 0 END)+ 
		MAX(CASE 工序 WHEN '5' THEN 不合格 ELSE 0 END)+
		MAX(CASE 工序 WHEN '20' THEN 不合格 ELSE 0 END)+ 
		MAX(CASE 工序 WHEN '30' THEN 不合格 ELSE 0 END)+
		MAX(CASE 工序 WHEN '40' THEN 不合格 ELSE 0 END)+
		MAX(CASE 工序 WHEN '50' THEN 不合格 ELSE 0 END) AS '不合格'
FROM (select t.*,完工日期=(select 预计交期 from Base_FolwGL where 销售订单=SalesJob and 汉捷PC=产品型号 ),(select SUM(进出数量) from PMC_WIP进出登记记录 jl where jl.生产计划ID = t.生产计划ID and jl.登记时间 <= getdate() and (登记类型 = '入' or 登记类型 = '交班')) AS 入库,
(select isnull(SUM(登记数量),0) from 物料_问题物料登记记录 jl where jl.生产计划ID = t.生产计划ID and jl.登记时间 <= getdate() and 登记类型='可疑') AS 可疑,
(select isnull(SUM(登记数量),0) from 物料_问题物料登记记录 jl where jl.生产计划ID = t.生产计划ID and jl.登记时间 <= getdate() and 登记类型='不合格') AS 不合格,m.CustomerShortName,m.SalesJob,xsddl=(select top 1 QtyOrded from [10.2.50.27].QADProd.dbo.SalesOrdDetail
where SalesOrd=SalesJob)  from PMC_WIP生产计划 t
left join (select c.CustomerShortName,a.SalesJob,a.WorkOrd from [10.2.50.27].QADProd.dbo.WorkOrdMaster a 
left join  [10.2.50.27].QADProd.dbo.SalesOrdMaster b on a.salesjob=b.SalesOrd
left join [10.2.50.27].myoa.dbo.C_CRM_Customer c on b.ShipTo=c.QADCusID) m on t.工单号=m.WorkOrd
where 计划日期 is not null  and 产品型号 <>'塑料盘（白色）'
) t  where  工单号='{0}'
GROUP BY 产品型号,工单号,xsddl,CustomerShortName,SalesJob,工单总量,完工日期
order by 完工日期", num);
            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
            TimerTasks tas = new TimerTasks();
            sb.Clear();
            sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
            if (dt.Rows.Count > 0)
            {
                sb.Append("<tr>");
                sb.Append("<th style='" + thStyle + "'>客户姓名</th>");
                sb.Append("<th style='" + thStyle + "'>产品件码</th>");
                sb.Append("<th style='" + thStyle + "'>尚欠量</th>");
                sb.Append("<th style='" + thStylesf + "'>预计下次交货量</th>");
                sb.Append("<th style='" + thStyle + "'>加工单号</th>");
                sb.Append("<th style='" + thStyle + "'>工单量</th>");
                sb.Append("<th style='" + thStylele + "'>OP04</th>");
                sb.Append("<th style='" + thStylele + "'>OP05</th>");
                sb.Append("<th style='" + thStylele + "'>OP20</th>");
                sb.Append("<th style='" + thStylele + "'>OP30</th>");
                sb.Append("<th style='" + thStylele + "'>OP40</th>");
                sb.Append("<th style='" + thStylele + "'>OP50</th>");
                sb.Append("<th style='" + thStylele + "'>可疑</th>");
                sb.Append("<th style='" + thStylele + "'>不合格</th>");
                sb.Append("<th style='" + thStylele + "'>QAD库存</th>");
                sb.Append("<th style='" + thStylele + "'>遗失</th>");
                sb.Append("<th style='" + thStylele + "'>补料</th>");
                sb.Append("<th style='" + thStyle + "'>操作</th>");
                sb.Append("<th style='" + thStyle + "'>销售单号(参考)</th>");
                sb.Append("</tr>");
                TimerTasks sk = new TimerTasks();
                for (var i = 0; i < dt.Rows.Count; i++)
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["CustomerShortName"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["产品型号"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + SQLBind(dt.Rows[i]["产品型号"].ToString()) + "</td>");

                    string yjxcgdl = string.Format(@" select * from Base_FolwGL where 销售订单='{0}'  ", dt.Rows[i]["SalesJob"].ToString());
                    DataTable yjxdt = DataFactory.Database().FindTableBySql(yjxcgdl);
                    if (yjxdt.Rows.Count > 0)
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + yjxdt.Rows[0]["数量"].ToString() + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>0</td>");
                    }
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["工单号"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["总量"].ToString() + "</td>");
                    //sb.Append("<td style='" + tdStyle + "'>" + sk.GDHZLHSXT(dt.Rows[i]["工单号"].ToString()) + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["4"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["5"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["20"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["30"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["40"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["50"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["可疑"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["不合格"].ToString() + "</td>");
                    int ys = 0;
                    int bl = 0;
                    tt.DownloadProductionOrderNumberExcel(dt.Rows[i]["工单号"].ToString(), out ys, out bl);
                    sb.Append("<td style='" + tdStyle + "'>" + tas.WIP旧库存(dt.Rows[i]["产品型号"].ToString(), dt.Rows[i]["工单号"].ToString()) + "</td>");//遗失
                    sb.Append("<td style='" + tdStyle + "'>" + ys + "</td>");//遗失
                    sb.Append("<td style='" + tdStyle + "'>" + (bl + tas.WIP旧库存(dt.Rows[i]["产品型号"].ToString(), dt.Rows[i]["工单号"].ToString())) + "</td>");//补料
                    sb.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/OA/OA_PMCSCPG/DownloadProductionOrderNumberExcel?number=" + dt.Rows[i]["工单号"].ToString() + "'>点此下载量产核数表</a></td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["SalesJob"].ToString() + "</td>");
                    sb.Append("</tr>");
                }
            }
            sb.Append("</table>");
            return Content(new JsonMessage { Message = sb.ToString() }.ToString());
        }

        public ActionResult SWAHtmlShowTo(string num)
        {
            TimerTasks tt = new TimerTasks();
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
            string thStylesf = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: Yellow;";
            string thStylele = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: green;";
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"SELECT 
      CustomerShortName,SalesJob,产品型号,产品类型,工单号,isnull( xsddl,0) 工单总量,t.工单总量 as 总量,
      MAX(CASE 工序 WHEN '5' THEN 入库 ELSE 0 END) AS '5',
      MAX(CASE 工序 WHEN '10' THEN 入库 ELSE 0 END) AS '10',
      MAX(CASE 工序 WHEN '20' THEN 入库 ELSE 0 END) AS '20',
      MAX(CASE 工序 WHEN '30' THEN 入库 ELSE 0 END) AS '30',
      MAX(CASE 工序 WHEN '40' THEN 入库 ELSE 0 END) AS '40',
      MAX(CASE 工序 WHEN '50' THEN 入库 ELSE 0 END) AS '50',
      MAX(CASE 工序 WHEN '60' THEN 入库 ELSE 0 END) AS '60',
	  MAX(CASE 工序 WHEN '70' THEN 入库 ELSE 0 END) AS '70',
	    MAX(CASE 工序 WHEN '5' THEN 可疑 ELSE 0 END)+ 
		MAX(CASE 工序 WHEN '10' THEN 可疑 ELSE 0 END)+
		MAX(CASE 工序 WHEN '20' THEN 可疑 ELSE 0 END)+ 
		MAX(CASE 工序 WHEN '30' THEN 可疑 ELSE 0 END)+
		MAX(CASE 工序 WHEN '40' THEN 可疑 ELSE 0 END)+
		MAX(CASE 工序 WHEN '50' THEN 可疑 ELSE 0 END)+
		MAX(CASE 工序 WHEN '60' THEN 可疑 ELSE 0 END)+
		MAX(CASE 工序 WHEN '70' THEN 可疑 ELSE 0 END) AS '可疑',
		 MAX(CASE 工序 WHEN '5' THEN 不合格 ELSE 0 END)+ 
		MAX(CASE 工序 WHEN '10' THEN 不合格 ELSE 0 END)+
		MAX(CASE 工序 WHEN '20' THEN 不合格 ELSE 0 END)+ 
		MAX(CASE 工序 WHEN '30' THEN 不合格 ELSE 0 END)+
		MAX(CASE 工序 WHEN '40' THEN 不合格 ELSE 0 END)+
		MAX(CASE 工序 WHEN '50' THEN 不合格 ELSE 0 END)+
		MAX(CASE 工序 WHEN '60' THEN 不合格 ELSE 0 END)+
		MAX(CASE 工序 WHEN '70' THEN 不合格 ELSE 0 END)  AS '不合格'
FROM (select t.*,(select SUM(进出数量) from PMC_WIP进出登记记录 jl where jl.生产计划ID = t.生产计划ID and jl.登记时间 <= getdate() and (登记类型 = '入' or 登记类型 = '交班')) AS 入库,
(select isnull(SUM(登记数量),0) from 物料_问题物料登记记录 jl where jl.生产计划ID = t.生产计划ID and jl.登记时间 <= getdate() and 登记类型='可疑') AS 可疑,
(select isnull(SUM(登记数量),0) from 物料_问题物料登记记录 jl where jl.生产计划ID = t.生产计划ID and jl.登记时间 <= getdate() and 登记类型='不合格') AS 不合格,m.CustomerShortName,m.SalesJob,xsddl=(select top 1 QtyOrded from [10.2.50.27].QADProd.dbo.SalesOrdDetail
where SalesOrd=SalesJob)  from PMC_WIP生产计划 t
left join (select c.CustomerShortName,a.SalesJob,a.WorkOrd from [10.2.50.27].QADProd.dbo.WorkOrdMaster a 
left join  [10.2.50.27].QADProd.dbo.SalesOrdMaster b on a.salesjob=b.SalesOrd
left join [10.2.50.27].myoa.dbo.C_CRM_Customer c on b.ShipTo=c.QADCusID) m on t.工单号=m.WorkOrd
where 计划日期 is not null  and 产品型号 <>'塑料盘（白色）'
) t  where  工单号='{0}'
GROUP BY 产品型号,产品类型,工单号,xsddl,CustomerShortName,SalesJob,工单总量 ", num);
            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
            sb.Clear();
            sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
            if (dt.Rows.Count > 0)
            {
                sb.Append("<tr>");
                sb.Append("<th style='" + thStyle + "'>产品类型</th>");
                sb.Append("<th style='" + thStyle + "'>客户姓名</th>");
                sb.Append("<th style='" + thStyle + "'>产品件码</th>");
                sb.Append("<th style='" + thStyle + "'>尚欠量</th>");
                sb.Append("<th style='" + thStylesf + "'>预计下次交货量</th>");
                sb.Append("<th style='" + thStyle + "'>加工单号</th>");
                sb.Append("<th style='" + thStyle + "'>工单量</th>");
                sb.Append("<th style='" + thStylele + "'>OP05</th>");
                sb.Append("<th style='" + thStylele + "'>OP10</th>");
                sb.Append("<th style='" + thStylele + "'>OP20</th>");
                sb.Append("<th style='" + thStylele + "'>OP30</th>");
                sb.Append("<th style='" + thStylele + "'>OP40</th>");
                sb.Append("<th style='" + thStylele + "'>OP50</th>");
                sb.Append("<th style='" + thStylele + "'>OP60</th>");
                sb.Append("<th style='" + thStylele + "'>OP70</th>");
                sb.Append("<th style='" + thStylele + "'>可疑</th>");
                sb.Append("<th style='" + thStylele + "'>不合格</th>");
                sb.Append("<th style='" + thStylele + "'>QAD库存</th>");
                sb.Append("<th style='" + thStylele + "'>遗失</th>");
                sb.Append("<th style='" + thStylele + "'>补料</th>");
                sb.Append("<th style='" + thStyle + "'>操作</th>");
                sb.Append("<th style='" + thStyle + "'>销售单号(参考)</th>");
                sb.Append("</tr>");
                TimerTasks sk = new TimerTasks();
                for (var i = 0; i < dt.Rows.Count; i++)
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["产品类型"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["CustomerShortName"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["产品型号"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + SQLBind(dt.Rows[i]["产品型号"].ToString()) + "</td>");

                    string yjxcgdl = string.Format(@" select * from Base_FolwGL where 销售订单='{0}'  ", dt.Rows[i]["SalesJob"].ToString());
                    DataTable yjxdt = DataFactory.Database().FindTableBySql(yjxcgdl);
                    if (yjxdt.Rows.Count > 0)
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + yjxdt.Rows[0]["数量"].ToString() + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>0</td>");
                    }
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["工单号"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["总量"].ToString() + "</td>");
                    //sb.Append("<td style='" + tdStyle + "'>" + sk.GDHZLHSXT(dt.Rows[i]["工单号"].ToString()) + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["5"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["10"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["20"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["30"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["40"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["50"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["60"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["70"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["可疑"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["不合格"].ToString() + "</td>");
                    int ys = 0;
                    int bl = 0;
                    tt.DownloadProductionOrderNumberExcel(dt.Rows[i]["工单号"].ToString(), out ys, out bl);
                    sb.Append("<td style='" + tdStyle + "'>" + sk.WIP旧库存(dt.Rows[i]["产品型号"].ToString(), dt.Rows[i]["工单号"].ToString()) + "</td>");//遗失
                    sb.Append("<td style='" + tdStyle + "'>" + ys + "</td>");//遗失
                    sb.Append("<td style='" + tdStyle + "'>" + (bl - sk.WIP旧库存(dt.Rows[i]["产品型号"].ToString(), dt.Rows[i]["工单号"].ToString())) + "</td>");//补料
                    sb.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/OA/OA_PMCSCPG/DownloadProductionOrderNumberExcel?number=" + dt.Rows[i]["工单号"].ToString() + "'>点此下载量产核数表</a></td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["SalesJob"].ToString() + "</td>");
                    sb.Append("</tr>");
                }
            }
            sb.Append("</table>");
            return Content(new JsonMessage { Message = sb.ToString() }.ToString());
        }

        public ActionResult HtmlShowToS(string num)
        {
            TimerTasks tt = new TimerTasks();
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
            string thStylele = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: green;";
            StringBuilder sb = new StringBuilder();
            //            sb.AppendFormat(@"SELECT 
            //      CustomerShortName,SalesJob,产品型号,工单号,工单总量=xsddl,
            //      MAX(CASE 工序 WHEN '4' THEN 入库 ELSE 0 END) AS '4',
            //      MAX(CASE 工序 WHEN '5' THEN 入库 ELSE 0 END) AS '5',
            //      MAX(CASE 工序 WHEN '20' THEN 入库 ELSE 0 END) AS '20',
            //      MAX(CASE 工序 WHEN '30' THEN 入库 ELSE 0 END) AS '30',
            //      MAX(CASE 工序 WHEN '40' THEN 入库 ELSE 0 END) AS '40',
            //      MAX(CASE 工序 WHEN '50' THEN 入库 ELSE 0 END) AS '50',
            //	    MAX(CASE 工序 WHEN '4' THEN 可疑 ELSE 0 END)+ 
            //		MAX(CASE 工序 WHEN '5' THEN 可疑 ELSE 0 END)+
            //		MAX(CASE 工序 WHEN '20' THEN 可疑 ELSE 0 END)+ 
            //		MAX(CASE 工序 WHEN '30' THEN 可疑 ELSE 0 END)+
            //		MAX(CASE 工序 WHEN '40' THEN 可疑 ELSE 0 END)+
            //		MAX(CASE 工序 WHEN '50' THEN 可疑 ELSE 0 END) AS '可疑',
            //		 MAX(CASE 工序 WHEN '4' THEN 不合格 ELSE 0 END)+ 
            //		MAX(CASE 工序 WHEN '5' THEN 不合格 ELSE 0 END)+
            //		MAX(CASE 工序 WHEN '20' THEN 不合格 ELSE 0 END)+ 
            //		MAX(CASE 工序 WHEN '30' THEN 不合格 ELSE 0 END)+
            //		MAX(CASE 工序 WHEN '40' THEN 不合格 ELSE 0 END)+
            //		MAX(CASE 工序 WHEN '50' THEN 不合格 ELSE 0 END) AS '不合格'
            //FROM (select t.*,(select SUM(进出数量) from PMC_WIP进出登记记录 jl where jl.生产计划ID = t.生产计划ID and jl.登记时间 <= getdate() and (登记类型 = '入' or 登记类型 = '交班')) AS 入库,
            //(select isnull(SUM(登记数量),0) from 物料_问题物料登记记录 jl where jl.生产计划ID = t.生产计划ID and jl.登记时间 <= getdate() and 登记类型='可疑') AS 可疑,
            //(select isnull(SUM(登记数量),0) from 物料_问题物料登记记录 jl where jl.生产计划ID = t.生产计划ID and jl.登记时间 <= getdate() and 登记类型='不合格') AS 不合格,m.CustomerShortName,m.SalesJob,xsddl=(select top 1 QtyOrded from [10.2.50.27].QADProd.dbo.SalesOrdDetail
            //where SalesOrd=SalesJob)  from PMC_WIP生产计划 t
            //left join (select c.CustomerShortName,a.SalesJob,a.WorkOrd from [10.2.50.27].QADProd.dbo.WorkOrdMaster a 
            //left join  [10.2.50.27].QADProd.dbo.SalesOrdMaster b on a.salesjob=b.SalesOrd
            //left join [10.2.50.27].myoa.dbo.C_CRM_Customer c on b.ShipTo=c.QADCusID) m on t.工单号=m.WorkOrd
            //where 计划日期 is not null and (是否关闭<>'是' or 是否关闭 is null) and 产品型号 <>'塑料盘（白色）'
            //) t  where 工单号 NOT IN (
            //select WORKORD from [10.2.50.27].QADProd.dbo.WorkOrdMaster WHERE STATUS='C') and 工单号 in (select wo from MFG_SCLHSub where mainid in (
            //select top 2 id from MFG_SCLH  order by CreateDate desc)) and 工单号='{0}'
            //GROUP BY 产品型号,工单号,xsddl,CustomerShortName,SalesJob
            //", num);
            sb.AppendFormat(@"SELECT 
      CustomerShortName,SalesJob,产品型号,工单号,isnull( xsddl,0) 工单总量 ,t.工单总量 as 总量,
      MAX(CASE 工序 WHEN '4' THEN 入库 ELSE 0 END) AS '4',
      MAX(CASE 工序 WHEN '5' THEN 入库 ELSE 0 END) AS '5',
      MAX(CASE 工序 WHEN '20' THEN 入库 ELSE 0 END) AS '20',
      MAX(CASE 工序 WHEN '30' THEN 入库 ELSE 0 END) AS '30',
      MAX(CASE 工序 WHEN '40' THEN 入库 ELSE 0 END) AS '40',
      MAX(CASE 工序 WHEN '50' THEN 入库 ELSE 0 END) AS '50',
	    MAX(CASE 工序 WHEN '4' THEN 可疑 ELSE 0 END)+ 
		MAX(CASE 工序 WHEN '5' THEN 可疑 ELSE 0 END)+
		MAX(CASE 工序 WHEN '20' THEN 可疑 ELSE 0 END)+ 
		MAX(CASE 工序 WHEN '30' THEN 可疑 ELSE 0 END)+
		MAX(CASE 工序 WHEN '40' THEN 可疑 ELSE 0 END)+
		MAX(CASE 工序 WHEN '50' THEN 可疑 ELSE 0 END) AS '可疑',
		 MAX(CASE 工序 WHEN '4' THEN 不合格 ELSE 0 END)+ 
		MAX(CASE 工序 WHEN '5' THEN 不合格 ELSE 0 END)+
		MAX(CASE 工序 WHEN '20' THEN 不合格 ELSE 0 END)+ 
		MAX(CASE 工序 WHEN '30' THEN 不合格 ELSE 0 END)+
		MAX(CASE 工序 WHEN '40' THEN 不合格 ELSE 0 END)+
		MAX(CASE 工序 WHEN '50' THEN 不合格 ELSE 0 END) AS '不合格'
FROM (select t.*,(select SUM(进出数量) from PMC_WIP进出登记记录 jl where jl.生产计划ID = t.生产计划ID and   jl.登记时间 >= '{0} 16:30:00' and   jl.登记时间 <= '{1} 08:30:00' and (登记类型 = '入' or 登记类型 = '交班')) AS 入库,
(select isnull(SUM(登记数量),0) from 物料_问题物料登记记录 jl where jl.生产计划ID = t.生产计划ID  and   jl.登记时间 >= '{0} 16:30:00' and   jl.登记时间 <= '{1} 08:30:00' 
'可疑') AS 可疑,
(select isnull(SUM(登记数量),0) from 物料_问题物料登记记录 jl where jl.生产计划ID = t.生产计划ID     and   jl.登记时间 >= '{0} 16:30:00' and   jl.登记时间 <= '{1} 08:30:00' and 登记类型='不合格') AS 不合格,m.CustomerShortName,m.SalesJob,xsddl=(select top 1 QtyOrded from [10.2.50.27].QADProd.dbo.SalesOrdDetail
where SalesOrd=SalesJob)  from PMC_WIP生产计划 t
left join (select c.CustomerShortName,a.SalesJob,a.WorkOrd from [10.2.50.27].QADProd.dbo.WorkOrdMaster a 
left join  [10.2.50.27].QADProd.dbo.SalesOrdMaster b on a.salesjob=b.SalesOrd
left join [10.2.50.27].myoa.dbo.C_CRM_Customer c on b.ShipTo=c.QADCusID where marks='1') m on t.工单号=m.WorkOrd
where 计划日期 is not null and (是否关闭<>'是' or 是否关闭 is null) and 产品型号 <>'塑料盘（白色）'
) t  where 工单号='{2}'
GROUP BY 产品型号,工单号,xsddl,CustomerShortName,SalesJob,工单总量 ", DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd"), num);
            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
            sb.Clear();
            sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
            if (dt.Rows.Count > 0)
            {
                sb.Append("<tr>");
                sb.Append("<th style='" + thStyle + "'>客户姓名</th>");
                sb.Append("<th style='" + thStyle + "'>销售单号</th>");
                sb.Append("<th style='" + thStyle + "'>产品件码</th>");
                sb.Append("<th style='" + thStyle + "'>加工单号</th>");
                sb.Append("<th style='" + thStyle + "'>订单量</th>");
                sb.Append("<th style='" + thStyle + "'>尚缺量</th>");
                sb.Append("<th style='" + thStylele + "'>OP04</th>");
                sb.Append("<th style='" + thStylele + "'>OP05</th>");
                sb.Append("<th style='" + thStylele + "'>OP20</th>");
                sb.Append("<th style='" + thStylele + "'>OP30</th>");
                sb.Append("<th style='" + thStylele + "'>OP40</th>");
                sb.Append("<th style='" + thStylele + "'>OP50</th>");
                sb.Append("<th style='" + thStylele + "'>可疑</th>");
                sb.Append("<th style='" + thStylele + "'>不合格</th>");
                sb.Append("<th style='" + thStylele + "'>遗失</th>");
                sb.Append("<th style='" + thStylele + "'>补料</th>");
                sb.Append("<th style='" + thStyle + "'>操作</th>");
                sb.Append("</tr>");
                for (var i = 0; i < dt.Rows.Count; i++)
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i][0] + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i][1] + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i][2] + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i][3] + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i][4].ToString().Replace(".00000", "") + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + Convert.ToInt32(tt.GDLSum(dt.Rows[i][3].ToString())) + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i][6] + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i][7] + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i][8] + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i][9] + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i][10] + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i][11] + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i][12] + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i][13] + "</td>");
                    int ys = 0;
                    int bl = 0;
                    tt.DownloadProductionOrderNumberExcel(dt.Rows[i][3].ToString(), out ys, out bl);
                    sb.Append("<td style='" + tdStyle + "'>" + ys + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + bl + "</td>");
                    sb.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/OA/OA_PMCSCPG/DownloadProductionOrderNumberExcel?number=" + dt.Rows[i][3].ToString() + "'>点此下载量产核数表</a></td>");
                    sb.Append("</tr>");
                }
            }
            sb.Append("</table>");

            return Content(new JsonMessage { Message = sb.ToString() }.ToString());
        }
        [ManagerPermission(PermissionMode.PassLogin)]
        public ActionResult WIPYCIndex()
        {
            return View();
        }

        public ActionResult YCHtmlShow()
        {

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
            string sql1 = string.Format(@"	 select top 1 EmailDoc,RDT from sys_sms where emaildoc = ( select TOP 1 EmailDoc from sys_sms where  EmailTitle like '【流转异常】%'  and RDT> GETDATE()-2
group by EmailDoc ) 
order by CONVERT(date,rdt) desc");
            DataTable dt = DataFactory.Database().FindTableBySql(sql1.ToString());
            StringBuilder sb = new StringBuilder();
            sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
            sb.Append("<tr>");
            sb.Append("<th style='" + thStyle + "'>序号</th>");
            sb.Append("<th style='" + thStyle + "'>班次</th>");
            sb.Append("<th style='" + thStyle + "'>日期</th>");
            sb.Append("<th style='" + thStyle + "'>时间</th>");
            sb.Append("<th style='" + thStyle + "'>货架</th>");
            sb.Append("<th style='" + thStyle + "'>料盘号</th>");
            sb.Append("<th style='" + thStyle + "'>异常原因</th>");
            sb.Append("<th style='" + thStyle + "'>操作员</th>");
            sb.Append("<th style='" + thStyle + "'>带班</th>");
            sb.Append("<th style='" + thStyle + "'>纠正要求</th>");
            sb.Append("<th style='" + thStyle + "'>处理</th>");
            //sb.Append("<th style='" + thStyle + "'>核数系统异常信息</th>");
            //sb.Append("<th style='" + thStyle + "'>发生时间</th>");
            //sb.Append("<th style='" + thStyle + "'>逾期时间（分）</th>");
            //sb.Append("<th style='" + thStyle + "'>是否处理</th>");
            sb.Append("</tr>");
            if (DataHelper.IsExistRows(dt))
            {
                int count = 1;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    //货架20中不存在此料盘1M2646-00101*08170004*247的出库数据，原因：货架20未做此料盘的出库操作！

                    string msg = dt.Rows[i]["EmailDoc"].ToString();

                    string rdt = dt.Rows[i]["RDT"].ToString();
                    if (msg.Contains("货架"))
                    {


                        string gx = msg.Substring(5, 2).Replace("中", "");
                        string lp = msg.Substring(12, 26).Replace("盘", "").Replace("的", "");
                        string wo = lp.Split('*')[1];
                        string djlx = "";
                        if (msg.Contains("出"))
                        {
                            djlx = "出";
                        }
                        if (msg.Contains("入"))
                        {
                            djlx = "入";
                        }
                        string sql = string.Format(@"select * from (
select *,gx=(select 工序 from PMC_WIP生产计划 where a.生产计划ID=生产计划ID) from PMC_WIP进出登记记录 a where 料盘号='{0}'
) t where gx='{1}' and 登记类型='{2}'", lp, gx, djlx);
                        DataTable dtnr = DataFactory.Database().FindTableBySql(sql.ToString());
                        string sqlIsClose = "select top 1 是否关闭 from PMC_WIP生产计划  where 工单号='" + wo + "'";
                        DataTable dtIsClose = DataFactory.Database().FindTableBySql(sqlIsClose.ToString());

                        if (!DataHelper.IsExistRows(dtnr))
                        {
                            if (dtIsClose.Rows[0][0].ToString() != "是")
                            {
                                int yqsj = Convert.ToInt32((DateTime.Now - Convert.ToDateTime(dt.Rows[i]["RDT"].ToString())).TotalMinutes);
                                sb.Append("<tr>");
                                string times = Convert.ToDateTime(dt.Rows[i]["RDT"].ToString()).ToString("yyyy-MM-dd");
                                string bc = "";
                                if (Convert.ToDateTime(dt.Rows[i]["RDT"]) > Convert.ToDateTime(times + " 08:30:00") && Convert.ToDateTime(dt.Rows[i]["RDT"]) < Convert.ToDateTime(times + " 17:00:00"))
                                {
                                    bc = "白";
                                }
                                if (Convert.ToDateTime(dt.Rows[i]["RDT"]) > Convert.ToDateTime(times + " 16:30:00") && Convert.ToDateTime(dt.Rows[i]["RDT"]) < Convert.ToDateTime(times + " 01:30:00").AddDays(1))
                                {
                                    bc = "中";
                                }
                                if (Convert.ToDateTime(dt.Rows[i]["RDT"]) > Convert.ToDateTime(times + " 00:30:00") && Convert.ToDateTime(dt.Rows[i]["RDT"]) < Convert.ToDateTime(times + " 09:30:00"))
                                {
                                    bc = "夜";
                                }
                                sb.Append("<td style='" + tdStyle + "'>" + count + "</td>");
                                sb.Append("<td style='" + tdStyle + "'>" + bc + "</td>");
                                sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["RDT"]).ToString("MM/dd") + "</td>");
                                sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["RDT"]).ToString().Substring(9, 7).Split(':')[0] + ":" + Convert.ToDateTime(dt.Rows[i]["RDT"]).ToString().Substring(9, 7).Split(':')[1] + "</td>");
                                sb.Append("<td style='" + tdStyle + "'>" + msg.Substring(4, 5).Replace("架", "").Replace("中", "").Replace("不", "") + "</td>");
                                sb.Append("<td style='" + tdStyle + "'>" + msg.Substring(12, 29).Replace("料", "").Replace("盘", "").Replace("的", "").Replace("入", "").Replace("出", "") + "</td>");
                                if (msg.Contains("出库"))
                                {
                                    sb.Append("<td style='" + tdStyle + "'>出库数据不存在</td>");
                                }
                                if (msg.Contains("入库"))
                                {
                                    sb.Append("<td style='" + tdStyle + "'>入库数据不存在</td>");

                                }
                                sb.Append("<td style='" + tdStyle + "'>" + msg.Split('：')[2].Substring(3, 3).Replace("未", "") + "</td>");

                                string lds = string.Format(@"select * from MFG_调班倒班记录 where Catagory='MFG' and Manager='是' and 调班日期='{0}'  and 调班班次='{1}'", times, bc);
                                DataTable sdt = DataFactory.Database().FindTableBySql(lds);
                                if (sdt.Rows.Count > 0)
                                {
                                    sb.Append("<td style='" + tdStyle + "'>" + sdt.Rows[0]["调班人员"].ToString() + "</td>");
                                }
                                else
                                {
                                    sb.Append("<td style='" + tdStyle + "'>未排</td>");
                                }
                                if (msg.Contains("出库"))
                                {
                                    sb.Append("<td style='" + tdStyle + "'>补做出架操作</td>");
                                }
                                if (msg.Contains("入库"))
                                {
                                    sb.Append("<td style='" + tdStyle + "'>补做入架操作</td>");

                                }
                                string slsq = string.Format(@"select * from (
select *,gx=(select 工序 from PMC_WIP生产计划 where a.生产计划ID=生产计划ID) from PMC_WIP进出登记记录 a where 料盘号='{0}'
) t where gx='{1}' and 登记类型='{2}'", msg.Substring(12, 29).Replace("料", "").Replace("盘", "").Replace("的", "").Replace("入", "").Replace("出", ""), msg.Substring(4, 5).Replace("架", "").Replace("中", "").Replace("不", ""), djlx);
                                DataTable sf = DataFactory.Database().FindTableBySql(slsq);
                                if (sf.Rows.Count > 0)
                                {
                                    sb.Append("<td style='" + tdStyle + "'><span style='color:blue'>已处理</span></td>");
                                }
                                else
                                {
                                    sb.Append("<td style='" + tdStyle + "'><span style='color:red'>未处理</span></td>");
                                }

                                sb.Append("</tr>");
                                count++;
                            }
                        }
                    }
                }
            }
            sb.Append("</table>");

            return Content(new JsonMessage { Message = sb.ToString() }.ToString());
        }
        [ManagerPermission(PermissionMode.PassLogin)]
        public ActionResult MRLRB()
        {
            return View();
        }
        public ActionResult MRLRHtmlShow()
        {
            string thStyle = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: Yellow;
                        width:1%;'";
            string thStyleLK = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: Yellow;
                        width:60px;'";
            string thStyleToo = @"style=' border-width: 1px;
                        padding: -3px;
                       font-size:10px;
                        border-style: solid;
                        border-color: 666666;
                        color:green;
                        width:1%;'";
            string gridtableStyle = @"style=' font-family: verdana,arial,sans-serif;
    padding: 4px;
                          font-size:11px;
                          color:#333333;
                          border-width: 1px;
                          border-color: #666666;
                          border-collapse: collapse;'";
            IDatabase database = DataFactory.Database();
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("<table {0}>", gridtableStyle);
            sb.Append("<tr>");
            sb.AppendFormat("<th {0}>日期</th>", thStyle);
            string yes = DateTime.Now.ToString("MM");
            for (int i = 0; i < 45; i++)
            {
                string ti = DateTime.Now.AddDays(i).ToString("MM");
                string times = DateTime.Now.AddDays(i).ToString("MMdd");
                string timess = DateTime.Now.AddDays(i).ToString("MMdd");
                if (yes == ti)
                {
                    sb.AppendFormat("<th {0}><span style='color:blue'>" + times.Substring(0, 2) + "</span><br/><span style='color:red'>" + times.Substring(2, 2) + "</span></th>", thStyleLK);
                }
                else
                {
                    sb.AppendFormat("<th {0}><span style='color:green'>" + times.Substring(0, 2) + "</span><br/><span style='color:red'>" + times.Substring(2, 2) + "</span></th>", thStyleLK);
                }
            }
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.AppendFormat("<th {0}>盈/亏</th>", thStyle);
            DataTable dt2 = database.FindTableBySql(string.Format(@" select X_RQ,ZSR=sum(zsr) * 0.83-(cast(
cast((select Code from Base_DataDictionaryDetail where fullname = '利润值') as decimal(9, 2))/26
 as decimal(9,2))),JLR=sum(zsr) * 0.83-(cast(
cast((select Code from Base_DataDictionaryDetail where fullname = '利润值') as decimal(9, 2))/26
 as decimal(9,2))) - 467443.63/26 from(
select S_CPJM, b.X_RQ, JRPC = sum(cast(b.X_PCL as int)), dj = (select top 1 totalprices from Base_Saler where year(OrdDate) = YEAR(GETDATE())
and itemnum = a.S_CPJM
order by orddate desc),zsr = (select top 1 totalprices from Base_Saler where year(OrdDate) = YEAR(GETDATE())
and itemnum = a.S_CPJM
order by orddate desc) *sum(cast(b.X_PCL as int)) from Base_SCJGD a
left
                                                  join Base_MRPCL b on a.id = b.X_id
where a.S_GX = '40' and X_RQ is not null 
GROUP BY b.X_RQ,S_CPJM
) as t
group by X_RQ", yes));
            for (int j = 0; j < 45; j++)
            {
                string times = DateTime.Now.AddDays(j).ToString("yyyy-MM-dd");
                string timess = DateTime.Now.AddDays(j).ToString("MMdd");
                if (DataHelper.IsExistRows(dt2))
                {
                    int sum = 0;
                    for (int k = 0; k < dt2.Rows.Count; k++)
                    {
                        if (timess == Convert.ToDateTime(dt2.Rows[k]["X_RQ"]).ToString("MMdd"))
                        {
                            if (Convert.ToDecimal(dt2.Rows[k]["ZSR"].ToString()) > 0)
                            {
                                sb.AppendFormat("<th {0}><span style='color:blue'>" + Convert.ToDecimal(dt2.Rows[k]["ZSR"]).ToString("N") + "</span></th>", thStyleToo);
                            }
                            else
                            {
                                sb.AppendFormat("<th {0}><span style='color:red'>" + Convert.ToDecimal(dt2.Rows[k]["ZSR"]).ToString("N") + "</span></th>", thStyleToo);
                            }
                            sum = 1;
                            break;
                        }

                    }
                    if (sum != 1)
                    {
                        sb.AppendFormat("<th {0}>0</th>", thStyleToo);
                    }
                }
                else
                {
                    sb.AppendFormat("<th {0}>0</th>", thStyleToo);
                }
            }

            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.AppendFormat("<th {0}>净利润</th>", thStyle);

            for (int j = 0; j < 45; j++)
            {
                string times = DateTime.Now.AddDays(j).ToString("yyyy-MM-dd");
                string timess = DateTime.Now.AddDays(j).ToString("MMdd");
                if (DataHelper.IsExistRows(dt2))
                {
                    int sum = 0;
                    for (int k = 0; k < dt2.Rows.Count; k++)
                    {
                        if (timess == Convert.ToDateTime(dt2.Rows[k]["X_RQ"]).ToString("MMdd"))
                        {
                            if (Convert.ToDecimal(dt2.Rows[k]["JLR"].ToString()) > 0)
                            {
                                sb.AppendFormat("<th {0}><span style='color:blue'>" + Convert.ToDecimal(dt2.Rows[k]["JLR"]).ToString("N") + "</span></th>", thStyleToo);
                            }
                            else
                            {
                                sb.AppendFormat("<th {0}><span style='color:red'>" + Convert.ToDecimal(dt2.Rows[k]["JLR"]).ToString("N") + "</span></th>", thStyleToo);
                            }
                            sum = 1;
                            break;
                        }
                    }
                    if (sum != 1)
                    {
                        sb.AppendFormat("<th {0}>0</th>", thStyleToo);
                    }
                }
                else
                {
                    sb.AppendFormat("<th {0}>0</th>", thStyleToo);
                }
            }
            sb.Append("</table></br>");

            return Content(new JsonMessage { Message = sb.ToString() }.ToString());
        }

        public ActionResult Email()
        {
            try
            {
                TimerTasks tt = new TimerTasks();
                tt.SSSLTime("");
                return Content(new JsonMessage { Success = false, Code = "1", Message = "刷新成功" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "刷新失败：" + ex.StackTrace }.ToString());
            }

        }

        #region IC卡绑定
        OA_PMCSCPGBll sb = new OA_PMCSCPGBll();
        public ActionResult SetRowData(PMC_WIP进出IC卡 Data)
        {
            try
            {
                return Content(JsonConvert.SerializeObject(sb.SetSalerData(Data)));
            }
            catch (Exception) { }
            return null;
        }

        public void SaveRowData(PMC_WIP进出IC卡 Data)//保存
        {
            if (string.IsNullOrEmpty(Data.id))
            {
                return;
            }
            sb.SaveRowData(Data.id, Data.ickh.ToString());
        }
        public ActionResult WIPInOrOutWriteIC()
        {
            return View();
        }
        public ActionResult WIPInOrOutWriteICTo()
        {
            return View();
        }
        public ActionResult WIPInOrOutWriteIC04()
        {
            return View();
        }
        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult WIPInOrOutWriteICLoadData(string KeyValue, string ys, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = sb.GetPageList(KeyValue, ys, ref jqgridparam);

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
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult WIPInOrOutWriteICLoadDataTo(string KeyValue, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = sb.GetPageListTo(KeyValue, ref jqgridparam);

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
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult WIPInOrOutWriteICLoadData04(string KeyValue, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = sb.GetPageList04(KeyValue, ref jqgridparam);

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


        public ActionResult ShowFrom()
        {
            return View();
        }
        public ActionResult Uatdel(string KeyValue)
        {
            string sql = string.Format(@"update PMC_WIP进出IC卡 set ickh='' where ickh='{0}'", KeyValue);
            DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Success = false, Code = "1", Message = "刷新成功" }.ToString());
        }

        public ActionResult showxsd(string KeyValue)
        {
            string so = "";
            string sql = string.Format(@"	select top 1 salesord from PMC_ProductionGreenLight where itemnum='{0}' order by CreateDate desc", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {
                so = dt.Rows[0]["salesord"].ToString();
            }
            return Content(new JsonMessage { Success = false, Code = "1", Message = so }.ToString());
        }

        [LoginAuthorize]
        public ActionResult WIPInOrOutWriteICLoadData04To(string KeyValue, string val, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = sb.GetPageList04To(KeyValue, val, ref jqgridparam);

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
        #endregion
        public ActionResult MSCCZJT()
        {
            return View();
        }

        public ActionResult LCIndex()
        {
            return View();
        }
        public ActionResult LCForm()
        {
            return View();
        }
        public ActionResult HJKHIndex()
        {
            return View();
        }
        public ActionResult HJGridPageJsonNew(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = sb.HJGetPageList(keywords, ref jqgridparam);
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
        public ActionResult GridPageJsonNewSub(string keywords, string sale, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = sb.HJGetPageListTo(keywords, sale, ref jqgridparam);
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
        public ActionResult GridPageJsonMaster(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = sb.HJGetPageListToo(keywords, ref jqgridparam);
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


        public ActionResult PCHForm()
        {
            return View();
        }

        public ActionResult SubmitFormTo(Base_KFHJPlay entity, string KeyValue, string gdh)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Base_KFHJPlay Oldentity = DataFactory.Database().FindEntity<Base_KFHJPlay>(KeyValue);//获取没更新之前实体对象
                    entity.id = Oldentity.id;
                    IsOk = DataFactory.Database().Update(entity);
                }
                else
                {
                    entity.Create();
                    entity.jgd = gdh;
                    entity.id = Guid.NewGuid().ToString();
                    IsOk = DataFactory.Database().Insert(entity);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult SubmitFormToo(string time, string gdh)
        {
            string sql = string.Format(@" update [10.2.50.27].myoa.dbo.T_SaleOrderForm set ODate='{0}' where id=( select top 1 FormId  from [10.2.50.27].myoa.dbo.T_SaleOrderDetail where id='{1}')", time, gdh);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Success = true, Code = "1", Message = "修改成功！" }.ToString());
        }
        public ActionResult SetFormTo(string KeyValue)
        {

            Base_KFHJPlay entity = DataFactory.Database().FindEntity<Base_KFHJPlay>(KeyValue);
            return Content(entity.ToJson());
        }
        public ActionResult KFDelete(string KeyValue)
        {
            string sql = string.Format(@" delete from Base_KFHJPlay where id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Success = false, Code = "1", Message = "删除成功！" }.ToString());
        }
        public ActionResult PCHFormTo()
        {
            return View();
        }
        public ActionResult HJZSIndex()
        {
            return View();
        }
        public ActionResult HJGridPageListJsonTos(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = sb.HJGetPMCData(keywords, ref jqgridparam);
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


        public ActionResult HJDownloadProduction(string number)
        {
            Dictionary<int[], string> intDic = new Dictionary<int[], string>();
            Dictionary<int[], string> stringDic = new Dictionary<int[], string>();
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            try
            {

                string sql = string.Format(@"	select distinct a.产品型号,a.工单号,(	SELECT  top 1 OrderNo  FROM [10.2.50.27].myoa.dbo.T_SaleOrderDetail a left join  [10.2.50.27].myoa.dbo.T_SaleOrderForm  b on a.FormId=b.id  
 where  b.Marks = '1' and  HAT_code=产品型号 order by odate desc) xsdh,(	SELECT  top 1 ref_po  FROM [10.2.50.27].myoa.dbo.T_SaleOrderDetail a left join  [10.2.50.27].myoa.dbo.T_SaleOrderForm  b on a.FormId=b.id  
 where  b.Marks = '1' and  HAT_code=产品型号 order by odate desc) khpo,(	SELECT  top 1 ref_no  FROM [10.2.50.27].myoa.dbo.T_SaleOrderDetail a left join  [10.2.50.27].myoa.dbo.T_SaleOrderForm  b on a.FormId=b.id  
 where  b.Marks = '1' and  HAT_code=产品型号 order by odate desc) kfjm,c.料盘号 from PMC_WIP生产计划 a
	left join PMC_WIP进出登记记录 b on a.生产计划ID= b.生产计划ID
	left join Base_SN号 c on b.料盘号 =c.料盘号	 where sn号='{0}'", number);
                stringDic.Add(new int[] { 2, 0 }, number);
                DataTable dt = DataFactory.Database().FindTableBySql(sql);
                if (dt.Rows.Count > 0)
                {
                    #region 基本信息
                    stringDic.Add(new int[] { 2, 1 }, dt.Rows[0]["料盘号"].ToString());
                    stringDic.Add(new int[] { 2, 2 }, dt.Rows[0]["产品型号"].ToString());
                    stringDic.Add(new int[] { 2, 3 }, dt.Rows[0]["工单号"].ToString());
                    stringDic.Add(new int[] { 2, 4 }, dt.Rows[0]["xsdh"].ToString());
                    stringDic.Add(new int[] { 2, 5 }, dt.Rows[0]["khpo"].ToString());
                    stringDic.Add(new int[] { 2, 6 }, dt.Rows[0]["kfjm"].ToString());
                    #endregion


                    #region 客户要求  
                    string ksql = string.Format(@"	select * from SalesOrderMonitoring where 1=1 and (  ModifyUserName<>'2' or ModifyUserName is null)  and partcode='{0}'", dt.Rows[0]["产品型号"].ToString());
                    DataTable kdt = DataFactory.Database().FindTableBySql(ksql);
                    if (kdt.Rows.Count > 0)
                    {

                        stringDic.Add(new int[] { 3, 1 }, kdt.Rows[0]["ckhwnt"].ToString());

                        Base_CommonAccessory bc = DataFactory.Database().FindEntityByWhere<Base_CommonAccessory>(" and commonid='" + kdt.Rows[0]["ID"].ToString() + "-CCX'");
                        if (bc.FileName != null)
                        {
                            stringDic.Add(new int[] { 8, 1 }, basePath + bc.FilePath.Replace("~/", "").Replace("/", "\\").Replace("D:\\wwwroot\\WebApp", "localhost:8083"));
                        }
                    }
                    #endregion


                    #region 尺寸报告表
                    string qksql = string.Format(@"	  select * from OA_HatAutomation where HATPC='{0}'", dt.Rows[0]["产品型号"].ToString());
                    DataTable qkdt = DataFactory.Database().FindTableBySql(qksql);
                    if (qkdt.Rows.Count > 0)
                    {
                        Base_CommonAccessory bc = DataFactory.Database().FindEntityByWhere<Base_CommonAccessory>(" and commonid='" + qkdt.Rows[0]["id"].ToString() + "-CCX'");
                        if (bc.FileName != null)
                        {
                            stringDic.Add(new int[] { 8, 1 }, basePath + bc.FilePath.Replace("~/", "").Replace("/", "\\").Replace("D:\\wwwroot\\WebApp", "localhost:8083"));
                        }
                    }
                    #endregion


                    #region 列表要求数量与交期
                    string lsql = string.Format(@"	SELECT a.ID,( select top 1 CustomerShortName from [10.2.50.27].myoa.dbo.C_CRM_Customer where QADCusID=b.Buyer) khbh,REF_Po,OrderNo,REF_No,HAT_Code,Quantity,ODate  FROM [10.2.50.27].myoa.dbo.T_SaleOrderDetail a left join  [10.2.50.27].myoa.dbo.T_SaleOrderForm  b on a.FormId=b.id  
 where  b.Marks = '1' and hat_code='{0}' order by odate desc", dt.Rows[0]["产品型号"].ToString());
                    DataTable ldt = DataFactory.Database().FindTableBySql(lsql);
                    if (ldt.Rows.Count > 0)
                    {
                        stringDic.Add(new int[] { 5, 1 }, ldt.Rows[0]["Quantity"].ToString());
                        stringDic.Add(new int[] { 5, 3 }, ldt.Rows[0]["ODate"].ToString());
                    }
                    #endregion


                    #region 发货信息
                    string fhsql = string.Format(@" select HATPC,Qty,Tracking,Shipper,zp from OA_HatAutomation where HATPC='{0}'", dt.Rows[0]["产品型号"].ToString());
                    DataTable fhdt = DataFactory.Database().FindTableBySql(fhsql);
                    if (fhdt.Rows.Count > 0)
                    {
                        stringDic.Add(new int[] { 7, 1 }, fhdt.Rows[0]["HATPC"].ToString());
                        stringDic.Add(new int[] { 7, 2 }, fhdt.Rows[0]["Qty"].ToString());
                        stringDic.Add(new int[] { 7, 3 }, fhdt.Rows[0]["Tracking"].ToString());
                        stringDic.Add(new int[] { 7, 4 }, fhdt.Rows[0]["Shipper"].ToString());
                        stringDic.Add(new int[] { 7, 5 }, fhdt.Rows[0]["zp"].ToString());
                    }
                    #endregion


                    #region 工艺信息（开灯所有附件）
                    string kdsql = string.Format(@"  select distinct itemnum,context,sxsx from PMC_路径表 where itemnum='{0}'", dt.Rows[0]["产品型号"].ToString());
                    DataTable kddt = DataFactory.Database().FindTableBySql(kdsql);
                    if (kddt.Rows.Count > 0)
                    {
                        for (int i = 0; i < kddt.Rows.Count; i++)
                        {
                            stringDic.Add(new int[] { 9 + i, 1 }, kddt.Rows[i]["context"].ToString().Replace("D:\\wwwroot\\WebApp", "localhost:8083"));
                            stringDic.Add(new int[] { 9 + i, 6 }, "事项号为：" + kddt.Rows[i]["sxsx"].ToString());
                        }
                    }
                    #endregion


                    #region 工单结束报告
                    string gdjssql = string.Format(@" select * from PMC_HJGDJSBG where cpjm='{0}' order by times desc", dt.Rows[0]["产品型号"].ToString());
                    DataTable gdjssqldt = DataFactory.Database().FindTableBySql(gdjssql);
                    if (gdjssqldt.Rows.Count > 0)
                    {
                        stringDic.Add(new int[] { 22, 1 }, gdjssqldt.Rows[0]["textlj"].ToString().Replace("D:\\wwwroot\\WebApp", "localhost:8083"));
                    }
                    #endregion


                    string yclsql = string.Format(@" 	select 规格,供应商,汉捷批号,炉批号 from PMC_WLSHTZ where id=(select top 1 bid from PMC_WLEJBM where 工单号='{0}')", dt.Rows[0]["工单号"].ToString());

                    DataTable clbag = DataFactory.Database().FindTableBySql(yclsql);
                    if (clbag.Rows.Count > 0)
                    {
                        stringDic.Add(new int[] { 24, 1 }, clbag.Rows[0]["规格"].ToString());
                        stringDic.Add(new int[] { 24, 2 }, clbag.Rows[0]["供应商"].ToString());
                        stringDic.Add(new int[] { 24, 3 }, clbag.Rows[0]["汉捷批号"].ToString());
                        stringDic.Add(new int[] { 24, 4 }, clbag.Rows[0]["炉批号"].ToString());
                    }
                }


                string name = "汉捷产品追溯表" + DateTime.Now.ToString("yyyyMMddmmss");

                //读取本地模板并复制一份到客户端下载路径
                FileInfo newFileInfo = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\汉捷产品追溯表.xls");
                string downFileNewPath = @"~\Resource\Document\PMC\" + name + @".xls";
                string absoluteFileName = AppDomain.CurrentDomain.BaseDirectory + @"\Resource\Document\PMC\" + name + @".xls";
                newFileInfo.CopyTo(absoluteFileName, true);
                DeriveExcel.DataToExcelAutoSheet(absoluteFileName, "Sheet1", stringDic, null);
                //使用流向前端响应
                FileStream fs = new FileStream(absoluteFileName, FileMode.Open);
                return File(fs, "application/vnd.ms-excel", Url.Encode(name + ".xls"));
            }
            catch (Exception )
            {
                throw;
            }
        }

        public ActionResult LYWZS()
        {
            return View();
        }
        public ActionResult SYWZGTT(string KeyValue)
        {
            DataFactory.Database().FindTableBySql(string.Format(@" delete from  Base_KCZQB  where id='{0}'", KeyValue));
            for (int i = 0; i < 12; i++)
            {
                int num = i * 7;
                string sql = string.Format(@" select ItemId,ItemName,spell,Description,BudgetTypes,cs,number,Unit,price,CreateDate,ckname,kwname,wpfl,aqkc,(case when number<aqkc then 0 else 1 end) cy from (
  select itemid,itemname,b.spell,description,budgettypes,b.cs,

 ((select isnull(sum(number),0) from OA_BGSGConfirm where itemid=b.itemid and CreateDate<'{1}')-
 (select ISNULL(sum(number),0)  from OA_LYWZSon where itemid=b.itemid and CreateDate<'{1}')+(select ISNULL(sum( isnull(CONVERT(int, ghsl),0)),0) from OA_LYWZSon where itemid=b.itemid and CreateDate<'{1}')- isnull((  select h.bfsl from OA_LYWZSon g
  left join Base_Lywz h on g.mainid=h.bid where state='1'and  g.itemid=b.itemid and h.bfrq='{1}'  ),0)  ) as number,


 unit,price,max(b.CreateDate) as CreateDate ,c.ckname,c.kwname,c.wpfl,c.aqkc
 from OA_BGSGConfirm b   left join OA_ZCFL c on b.itemid=c.id 
  group by b.ItemId,b.itemname,b.spell,description,budgettypes,b.cs,unit,price,c.ckname,c.kwname,c.wpfl,c.aqkc ) t where 1=1 and ItemId='{0}'", KeyValue, DateTime.Now.AddDays(-num).ToString("yyyy-MM-dd"));
                DataTable dt = DataFactory.Database().FindTableBySql(sql);
                if (dt.Rows.Count > 0)
                {
                    DataFactory.Database().FindTableBySql(string.Format(@" insert into Base_KCZQB values('{0}','{1}','{2}','{3}')", KeyValue, dt.Rows[0]["number"].ToString(), (i + 1).ToString(), dt.Rows[0]["itemname"].ToString()));
                }
            }
            string tsql = string.Format(@"  select * from Base_KCZQB where id='{0}' order by   CONVERT(int, zq) desc ", KeyValue);
            DataTable sdt = DataFactory.Database().FindTableBySql(tsql);

            return Content(sdt.ToJson());
        }


        public ActionResult LYWZSSR()
        {
            return View();
        }
        public ActionResult WZGTT(string KeyValue)
        {
            string sql = string.Format(@" select itemid,itemname,b.spell,description,budgettypes,b.cs,
 ((select isnull(sum(number),0) from OA_BGSGConfirm where itemid=b.itemid)+(select ISNULL(sum( isnull(CONVERT(int, ghsl),0)),0) from OA_LYWZSon where itemid=b.itemid) ) as number,
 unit,price,max(b.CreateDate) as CreateDate ,c.ckname,c.kwname,c.wpfl,c.aqkc
 from OA_BGSGConfirm b   left join OA_ZCFL c on b.itemid=c.id where 1=1  and ItemId='{0}' group by b.ItemId,b.itemname,b.spell,description,budgettypes,b.cs,unit,price,c.ckname,c.kwname,c.wpfl,c.aqkc", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(dt.ToJson());
        }
        public ActionResult WZGTTo(string ItemName, string Description, string id)
        {
            //          string sql = string.Format(@" select a.ApplicationName,CONVERT(varchar(10),a.ApplicationDate,120) ApplicationDate,a.needsection,a.CostCenter,a.Cause,a.经手人,b.*,c.ckname,c.kwname,c.wpfl  from OA_LYWZSon b  
            //left join OA_LYWZ a on a.id=b.mainid 
            //left join OA_ZCFL c on b.itemid=c.id where 1=1 and ItemName='{0}'and Description='{1}' order by ApplicationDate ", ItemName,Description);
            string sql = string.Format(@"
drop table ktemp
 drop table ktemp1
 select *,0 as 当前库存 into ktemp from (
 select id,Description, CreateDate,Number from OA_BGSGConfirm where 1=1  and ItemId='{0}'
union
 select b.id, Description, ApplicationDate as createdate,-Number as Number  from OA_LYWZSon b  
  left join OA_LYWZ a on a.id=b.mainid 
  left join OA_ZCFL c on b.itemid=c.id where 1=1 and ItemName='{1}'and Description='{2}' 
  ) t
  order by CreateDate 

  SELECT id,createdate ,Number
INTO dbo.ktemp1
FROM  dbo.ktemp 

DECLARE
  @Id Int   
  DECLARE
  @CreateDate datetime
  DECLARE
  @bid varchar(36)  
  DECLARE
  @ValueTemp Int 
  set @ValueTemp = 0;
WHILE EXISTS(SELECT id,CreateDate,Number FROM dbo.ktemp1)
BEGIN
    -- 也可以使用top 1
    SET ROWCOUNT 1
    --逻辑处理
	  SELECT @bid=id FROM dbo.ktemp1;
    SELECT @Id=Number FROM dbo.ktemp1;

		set @ValueTemp = @ValueTemp + @Id;
		--print @ValueTemp;
    update ktemp set 当前库存=@ValueTemp where id=@bid
    SET ROWCOUNT 0
    -- 删除临时表
    DELETE FROM dbo.ktemp1 WHERE id=@bid;
END
SELECT *, CONVERT(varchar(10),CreateDate,120) addtime FROM dbo.ktemp
", id, ItemName, Description);

            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            //for (int i = 0; i < dt.Rows.Count; i++)
            //{
            //    dt.Rows[i]["CreateDate"] = Convert.ToDateTime(dt.Rows[i]["CreateDate"]).ToString("yyyy-MM-dd");
            //}
            return Content(dt.ToJson());
        }

        public ActionResult JQPlay()
        {
            List<int> list = new List<int>();
            for (int i = 1; i <= 12; i++)
            {
                string sql = string.Format(@" select COUNT(*) sl from (
	   select   datepart(mm,交期) jq ,* from Base_FolwGL where 1=1 and 是否关闭='是'  and 交期>'2021/1/1' and (状态<>'暂停' and 状态<>'技术交流' or 状态 is null)) t where jq='{0}' ", i);
                DataTable dt = DataFactory.Database().FindTableBySql(sql);
                string sql2 = string.Format(@"		  select COUNT(*) sl  from (
	   select   datepart(mm,实际交期) jq ,* from Base_FolwGL where 1=1 and 是否关闭='是'  and 交期>'2021/1/1' and 实际交期>'2021/1/1'  and  RIGHT('0'+CAST( Year(实际交期) AS nvarchar(50)),4)+'-'+RIGHT('0'+CAST( MONTH(实际交期) AS nvarchar(50)),2)+'-'+RIGHT('0'+CAST( day(实际交期) AS nvarchar(50)),2)<= RIGHT('0'+CAST( Year(交期) AS nvarchar(50)),4)+'-'+RIGHT('0'+CAST( MONTH(交期) AS nvarchar(50)),2)+'-'+RIGHT('0'+CAST( day(交期) AS nvarchar(50)),2)  and (状态<>'暂停' and 状态<>'技术交流' or 状态 is null)
	   ) t where jq='{0}' ", i);
                DataTable dt2 = DataFactory.Database().FindTableBySql(sql2);
                int BFB = 0;
                if (Convert.ToInt32(dt2.Rows[0]["sl"]) == 0 && Convert.ToInt32(dt.Rows[0]["sl"]) == 0)
                {

                }
                else
                {
                    if (Convert.ToDouble(dt.Rows[0]["sl"]) == 0)
                    {
                        BFB = 0;
                    }
                    else
                    {
                        BFB = Convert.ToInt32(Convert.ToDouble(dt2.Rows[0]["sl"]) / Convert.ToDouble(dt.Rows[0]["sl"]) * 100);
                    }

                }

                list.Add(BFB);
            }


            return Content(list.ToJson());
        }
        public ActionResult JQPlaysj()
        {
            List<int> list = new List<int>();
            for (int i = 1; i <= 12; i++)
            {
                string sql2 = string.Format(@"	 select COUNT(*) sl from (
	 select  isnull( datepart(mm,实际交期),0) jq ,* from Base_FolwGL where 1=1  and 交期 <>'&nbsp;' and 交期 <>'' and 交期>'2021/1/3' and 类别 <>'&nbsp;' and 类别 <>''  ) t where jq='{0}' ", i);
                DataTable dt2 = DataFactory.Database().FindTableBySql(sql2);

                list.Add(Convert.ToInt32(dt2.Rows[0]["sl"]));
            }


            return Content(list.ToJson());
        }
        public ActionResult JQPlayjq()
        {
            List<int> list = new List<int>();
            for (int i = 1; i <= 12; i++)
            {
                string sql2 = string.Format(@"	 select COUNT(*) sl from (
	 select  isnull( datepart(mm,交期),0) jq ,* from Base_FolwGL where 1=1  and 交期 <>'&nbsp;' and 交期 <>'' and 交期>'2021/1/3' and 类别 <>'&nbsp;' and 类别 <>''  ) t where jq='{0}' ", i);
                DataTable dt2 = DataFactory.Database().FindTableBySql(sql2);

                list.Add(Convert.ToInt32(dt2.Rows[0]["sl"]));
            }

            return Content(list.ToJson());
        }
        public ActionResult YLCP()
        {
            return View();
        }

        public ActionResult OA_WLSZSBSYLIndex()
        {
            return View();
        }
        public ActionResult GetWLSZSBSYLData()
        {
            string thStyle = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: Yellow;
                        width:1%;'";
            string thStyleLK = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: Yellow;
                        width:60px;'";
            string thStyleLKTo = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        width:60px;'";

            string gridtableStyle = @"style=' font-family: verdana,arial,sans-serif;
    padding: 4px;
                          font-size:11px;
                          color:#333333;
                          border-width: 1px;
                          border-color: #666666;
                          border-collapse: collapse;'";
            DataFactory.Database().ExecuteBySql(new StringBuilder("UPDATE Base_MRPCL SET X_RQ=REPLACE(X_RQ,' ','')"));
            IDatabase database = DataFactory.Database();
            string sql = string.Format(@"	update Base_MRPCL set X_PCL=replace(X_PCL,'&nbsp;','0')	 
	 update Base_SCJGD set S_YWCSL=replace(S_YWCSL,'&nbsp;','0')
select *,isnull(csoun,0) coun,isnull((s_jisl-csoun)-S_YWCSL,0) counto from (
 select *,(select sum( convert(int,X_PCL))  from Base_MRPCL where X_id=a.id and X_RQ>= CONVERT(varchar(10),GETDATE(),120)) csoun,case when (select top 1 X_id from Base_MRPCL where X_id=a.id)<>'' then '1' else '0'end as ps,dueDate=(select top 1 duedate from [10.2.50.27].qadprod.dbo.SalesOrdMaster where SalesOrd=a.S_SO)
  from Base_SCJGD a   ) t where ps=1 
     order by S_CPJM,S_GX desc ");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            StringBuilder sb = new StringBuilder();
            StringBuilder shf = new StringBuilder();
            sb.AppendFormat("公式：设备使用率=Sum（（当日预定生产目标/当前最大班产量）/3*100）/今日正常机器总数；<br/>");
            sb.AppendFormat("<table {0}>", gridtableStyle);
            sb.Append("<tr>");
            sb.AppendFormat("<th {0}>工序</th>", thStyle);
            sb.AppendFormat("<th {0}>日期</th>", thStyle);
            try
            {
                string yes = DateTime.Now.ToString("MM");
                for (int i = 0; i < 8; i++)
                {
                    string ti = DateTime.Now.AddDays(i).ToString("MM");
                    string times = DateTime.Now.AddDays(i).ToString("MMdd");
                    string timess = DateTime.Now.AddDays(i).ToString("MMdd");
                    if (yes == ti)
                    {
                        sb.AppendFormat("<th {0}><span style='color:blue'>" + times.Substring(0, 2) + "</span><br/><span style='color:red'>" + times.Substring(2, 2) + "</span></th>", thStyleLK);
                    }
                    else
                    {
                        sb.AppendFormat("<th {0}><span style='color:green'>" + times.Substring(0, 2) + "</span><br/><span style='color:red'>" + times.Substring(2, 2) + "</span></th>", thStyleLK);
                    }
                }
                sb.Append("</tr>");
                sb.Append("替换");

                string sslq = string.Format(@" select ID,Sbbh,DeviceDesc,WorkCenter,DeviceNumber,devicebadnumber,Marks, isnull(( select sum( CONVERT(int, S_MRBC)) from Base_SCJGD where deviceDesc in (S_SB) ),0)  syl,isstate from [10.2.50.27].MYOA.dbo.T_Me_Device where Marks=1  and devicenumber !=''
  order by CONVERT(int, devicebadnumber )asc");
                DataTable de = DataFactory.Database().FindTableBySql(sslq);
                decimal a1 = 0;
                decimal a2 = 0;
                decimal a3 = 0;
                decimal a4 = 0;
                decimal a5 = 0;
                decimal a6 = 0;
                decimal a7 = 0;
                decimal a8 = 0;
                //decimal a9 = 0;
                //decimal a10 = 0;
                //decimal a11 = 0;
                //decimal a12 = 0;
                //decimal a13 = 0;
                //decimal a14 = 0;
                //decimal a15 = 0;
                //decimal a16 = 0;
                //decimal a17 = 0;
                //decimal a18 = 0;
                //decimal a19 = 0;
                //decimal a20 = 0;
                //decimal a21 = 0;
                //decimal a22 = 0;

                if (de.Rows.Count > 0)
                {

                    shf.Append("<tr>");
                    shf.AppendFormat("<th {0}></th>", thStyleLKTo);
                    shf.AppendFormat("<th {0}>设备使用率</th>", thStyleLKTo);
                    for (int i = 0; i < de.Rows.Count; i++)
                    {
                        sb.Append("<tr>");
                        sb.AppendFormat("<th {0}>" + de.Rows[i]["devicebadnumber"].ToString() + "</th>", thStyleLKTo);
                        sb.AppendFormat("<th {0}>" + de.Rows[i]["devicedesc"].ToString() + "</th>", thStyleLKTo);

                        string ls = string.Format(@" select * from Base_SCJGD where S_Sb='{0}'", de.Rows[i]["devicedesc"].ToString());
                        DataTable tsd = DataFactory.Database().FindTableBySql(ls);
                        if (tsd.Rows.Count > 0)
                        {
                            decimal isnum = 0;
                            for (int j = 0; j < 8; j++)
                            {
                                string times = DateTime.Now.AddDays(j).ToString("yyyy-MM-dd");
                                string timess = DateTime.Now.AddDays(j).ToString("MMdd");
                                string sqtl = " X_id in (";
                                for (int h = 0; h < tsd.Rows.Count; h++)
                                {
                                    sqtl += " '" + tsd.Rows[h]["Id"].ToString() + "', ";
                                }
                                sqtl += " '')";
                                string qss = string.Format(@" select isnull( sum(CONVERT(int, X_PCL)),0)   X_PCL from Base_MRPCL where {0}  and X_RQ='{1}'", sqtl, times);
                                DataTable sd = DataFactory.Database().FindTableBySql(qss);

                                //最大班产表
                                string fsf = string.Format(@"select top 1 * from PMC_最大产量表 where sb='{0}' and pc='{1}' order by cl desc", de.Rows[i]["devicedesc"].ToString(), tsd.Rows[0]["S_CPJM"].ToString());

                                DataTable dhe = DataFactory.Database().FindTableBySql(fsf);
                                int zdbc = 0;
                                if (dhe.Rows.Count > 0)
                                {
                                    //最大班产
                                    zdbc = Convert.ToInt32(dhe.Rows[0]["cl"]);
                                }

                                //额定班产
                                string edbc = string.Format(@"  select cast(isnull(
((select top 1 isnull(ProdTime,0) FROM [10.2.50.27].MYOA.dbo.T_Me_Tool m where  m.mecode='{0}'  and m.menum='{1}' and m.marks='1'	order by prodtime DESC)
+(select top 1 isnull( MeZJTime,0) FROM [10.2.50.27].MYOA.dbo.T_Me_Tool m where  m.mecode='{0}'  and m.menum='{1}' and m.marks='1'	order by MeZJTime DESC))
,0) as float) as edcl", tsd.Rows[0]["S_CPJM"].ToString(), tsd.Rows[0]["S_GX"].ToString());
                                DataTable tdedbc = DataFactory.Database().FindTableBySql(edbc);

                                if (Convert.ToInt32(tdedbc.Rows[0]["edcl"]) > zdbc)
                                {
                                    if (tdedbc.Rows[0]["edcl"].ToString() == "0")
                                    {
                                        zdbc = 0;
                                    }
                                    else
                                    {
                                        zdbc = Convert.ToInt32(8 / Convert.ToDouble(tdedbc.Rows[0]["edcl"]));
                                    }
                                }
                                decimal na = 0;
                                if (sd.Rows.Count > 0)
                                {
                                    string sfr = string.Format(@" select ID,Sbbh,DeviceDesc,WorkCenter,DeviceNumber,devicebadnumber,Marks, isnull(( select sum( CONVERT(int, S_MRBC)) from Base_SCJGD where deviceDesc in (S_SB) ),0)  syl,isstate from [10.2.50.27].MYOA.dbo.T_Me_Device where Marks=1  and devicenumber !='' and isstate='正常'
  order by CONVERT(int, devicebadnumber )asc");
                                    DataTable count = DataFactory.Database().FindTableBySql(sfr);
                                    if (zdbc != 0)
                                    {
                                        na = Convert.ToDecimal(sd.Rows[0]["X_PCL"]) / zdbc / 3 * 100;
                                        isnum = +na;
                                    }
                                }
                                else
                                {
                                    na = 0;
                                }
                                if (na == 0)
                                {
                                    sb.AppendFormat("<th {0}>0%</th>", thStyleLKTo);
                                }
                                else
                                {
                                    sb.AppendFormat("<th {0}>" + Convert.ToInt32(na) + "%</th>", thStyleLKTo);
                                }
                                #region 重复
                                if (j == 0)
                                {
                                    a1 += na;
                                }
                                if (j == 1)
                                {
                                    a2 += na;
                                }
                                if (j == 2)
                                {
                                    a3 += na;
                                }
                                if (j == 3)
                                {
                                    a4 += na;
                                }
                                if (j == 4)
                                {
                                    a5 += na;
                                }
                                if (j == 5)
                                {
                                    a6 += na;
                                }
                                if (j == 6)
                                {
                                    a7 += na;
                                }
                                if (j == 7)
                                {
                                    a8 += na;
                                }
                                //if (j == 8)
                                //{
                                //    a9 += na;
                                //}
                                //if (j == 9)
                                //{
                                //    a10 += na;
                                //}
                                //if (j == 10)
                                //{
                                //    a11 += na;
                                //}

                                //if (j == 11)
                                //{
                                //    a12 += na;
                                //}
                                //if (j == 12)
                                //{
                                //    a13 += na;
                                //}
                                //if (j == 13)
                                //{
                                //    a14 += na;
                                //}
                                //if (j == 14)
                                //{
                                //    a15 += na;
                                //}
                                //if (j == 15)
                                //{
                                //    a16 += na;
                                //}
                                //if (j == 16)
                                //{
                                //    a17 += na;
                                //}
                                //if (j == 17)
                                //{
                                //    a18 += na;
                                //}
                                //if (j == 18)
                                //{
                                //    a19 += na;
                                //}
                                //if (j == 19)
                                //{
                                //    a20 += na;
                                //}
                                //if (j == 20)
                                //{
                                //    a21 += na;
                                //}
                                //if (j == 21)
                                //{
                                //    a22 += na;
                                //}
                                #endregion
                            }
                        }
                        else
                        {
                            for (int j = 0; j < 8; j++)
                            {
                                sb.AppendFormat("<th {0}>0%</th>", thStyleLKTo);
                            }
                        }
                        sb.Append("</tr>");
                    }
                }
                #region 重复
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a1) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a2) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a3) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a4) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a5) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a6) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a7) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.AppendFormat("<th {0}>" + Convert.ToInt32(a8) / +de.Rows.Count + "%</th>", thStyleLKTo);
                //shf.AppendFormat("<th {0}>" + Convert.ToInt32(a9) / +de.Rows.Count + "%</th>", thStyleLKTo);
                //shf.AppendFormat("<th {0}>" + Convert.ToInt32(a10) / +de.Rows.Count + "%</th>", thStyleLKTo);
                //shf.AppendFormat("<th {0}>" + Convert.ToInt32(a11) / +de.Rows.Count + "%</th>", thStyleLKTo);
                //shf.AppendFormat("<th {0}>" + Convert.ToInt32(a12) / +de.Rows.Count + "%</th>", thStyleLKTo);
                //shf.AppendFormat("<th {0}>" + Convert.ToInt32(a13) / +de.Rows.Count + "%</th>", thStyleLKTo);
                //shf.AppendFormat("<th {0}>" + Convert.ToInt32(a14) / +de.Rows.Count + "%</th>", thStyleLKTo);
                //shf.AppendFormat("<th {0}>" + Convert.ToInt32(a15) / +de.Rows.Count + "%</th>", thStyleLKTo);
                //shf.AppendFormat("<th {0}>" + Convert.ToInt32(a16) / +de.Rows.Count + "%</th>", thStyleLKTo);
                //shf.AppendFormat("<th {0}>" + Convert.ToInt32(a17) / +de.Rows.Count + "%</th>", thStyleLKTo);
                //shf.AppendFormat("<th {0}>" + Convert.ToInt32(a18) / +de.Rows.Count + "%</th>", thStyleLKTo);
                //shf.AppendFormat("<th {0}>" + Convert.ToInt32(a19) / +de.Rows.Count + "%</th>", thStyleLKTo);
                //shf.AppendFormat("<th {0}>" + Convert.ToInt32(a20) / +de.Rows.Count + "%</th>", thStyleLKTo);
                //shf.AppendFormat("<th {0}>" + Convert.ToInt32(a21) / +de.Rows.Count + "%</th>", thStyleLKTo);
                //shf.AppendFormat("<th {0}>" + Convert.ToInt32(a22) / +de.Rows.Count + "%</th>", thStyleLKTo);
                shf.Append("</tr>");
                #endregion
            }
            catch (Exception )
            {
                throw;
            }

            sb.Append("</table></br>");
            sb = sb.Replace("替换", shf.ToString());
            return Json(new { html = sb.ToString() });

        }
        public ActionResult WDIndex()
        {
            return View();
        }

        public ActionResult DJShowToS(string num)
        {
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
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@" select id,REPLACE( 锻件简称,'D','') 锻件简称,材料,汉捷件号,万昊通寄售量,汉捷消耗量,万昊通库存量,汉捷库存,CreateDate,ModifyDate,( isnull(万昊通寄售量,0)-ISNULL( 汉捷消耗量,0)) 寄售库剩余量,
(( isnull(万昊通寄售量,0)-ISNULL( 汉捷消耗量,0))+ISNULL(万昊通库存量,0)+ISNULL(汉捷库存,0)) 总库存 from HJBack.dbo.HJ_GYSGL where 1=1
 ");
            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
            sb.Clear();
            sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
            if (dt.Rows.Count > 0)
            {
                sb.Append("<tr>");
                sb.Append("<th style='" + thStyle + "'>锻件简称</th>");
                sb.Append("<th style='" + thStyle + "'>材料</th>");
                sb.Append("<th style='" + thStyle + "'>汉捷件号</th>");
                sb.Append("<th style='" + thStyle + "'>万昊通寄售量</th>");
                sb.Append("<th style='" + thStyle + "'>汉捷消耗量</th>");
                sb.Append("<th style='" + thStyle + "'>万昊通库存量</th>");
                sb.Append("<th style='" + thStyle + "'>汉捷库存</th>");
                sb.Append("<th style='" + thStyle + "'>寄售库剩余量</th>");
                sb.Append("<th style='" + thStyle + "'>总库存</th>");
                sb.Append("</tr>");
                for (var i = 0; i < dt.Rows.Count; i++)
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["锻件简称"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["材料"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["汉捷件号"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["万昊通寄售量"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["汉捷消耗量"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["万昊通库存量"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["汉捷库存"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["寄售库剩余量"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["总库存"].ToString() + "</td>");
                }
            }
            sb.Append("</table>");

            return Content(new JsonMessage { Message = sb.ToString() }.ToString());
        }

        public ActionResult ZDBCIndex()
        {
            return View();
        }

        public ActionResult ZDBSelect()
        {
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
          
            StringBuilder sb = new StringBuilder();
            sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
            sb.Append("<tr>");
            sb.Append("<th style='" + thStyle + "'>序号</th>");
            sb.Append("<th style='" + thStyle + "'>工序</th>");
            sb.Append("<th style='" + thStyle + "'>件码</th>");
            sb.Append("<th style='" + thStyle + "'>设备</th>");
            sb.Append("<th style='" + thStyle + "'>换算额定班产(H)(OA)</th>");
            sb.Append("<th style='" + thStyle + "'>已达最大班产</th>");
            sb.Append("<th style='" + thStyle + "'>已达最大班产</br>产生日期</th>");
            sb.Append("<th style='" + thStyle + "'>班次</th>");
            sb.Append("</tr>");
            string sql = string.Format(@"	 select '' xh,gx,pc,sb,edcl,cl,rq,bc from (
    select *,row_number() over(partition by pc,gx,sb  order by cl desc ) rw from (
    select  a.*, 
    cast(isnull(8/
    ((select top 1 isnull(ProdTime,0)+isnull(MeZJTime,0) FROM [10.2.50.27].MYOA.dbo.T_Me_Tool m where  m.mecode=a.pc  and m.menum=gx  and m.marks='1' order by m.ID desc))
    ,0) as decimal) as edcl from (
    select pc,gx,sb,bc,rq,max(cl) as cl from pmc_最大产量表
    group by pc,gx,sb,bc,rq
    ) a   
    ) t  
    ) f  where rw=1  and pc in(select itemnum from PMC_ProductionGreenLight where Ordertype='量')
    order by pc,gx,bc,f.cl,rq  ");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            int count = 1;
            if (DataHelper.IsExistRows(dt))
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    dt.Rows[i]["xh"] = count;
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + count + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["gx"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["pc"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["sb"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["edcl"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["cl"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["rq"]).ToString("yyyy-MM-dd") + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["bc"].ToString() + "</td>");
                    //sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["人员设备"].ToString() + "</td>");
                    sb.Append("</tr>");
                    count++;
                }
            }
            sb.Append("</table>");
            return Content(new JsonMessage { Success = true, Code = "1", Message = sb.ToString() }.ToString());
        }

        public ActionResult HSIndex()
        {
            return View();
        }
        public ActionResult HSForm()
        {
            return View();
        }

        public ActionResult SBLYWZS()
        {
            return View();
        }



        public ActionResult SCJHEamilTo(string taskId)
        {
            List<int> list = new List<int>();
            DataTable lisdt = new DataTable();
            lisdt.Columns.Add("times", typeof(string));
            lisdt.Columns.Add("num", typeof(int));
            lisdt.Columns.Add("names", typeof(string));
            DataFactory.Database().ExecuteBySql(new StringBuilder("UPDATE Base_MRPCL SET X_RQ=REPLACE(X_RQ,' ','')"));
            IDatabase database = DataFactory.Database();
            string sql = string.Format(@"	update Base_MRPCL set X_PCL=replace(X_PCL,'&nbsp;','0')	 
	 update Base_SCJGD set S_YWCSL=replace(S_YWCSL,'&nbsp;','0')
select *,isnull(csoun,0) coun,isnull((s_jisl-csoun)-S_YWCSL,0) counto from (
 select *,(select sum( convert(int,X_PCL))  from Base_MRPCL where X_id=a.id and X_RQ>= CONVERT(varchar(10),GETDATE(),120)) csoun,case when (select top 1 X_id from Base_MRPCL where X_id=a.id)<>'' then '1' else '0'end as ps,dueDate=(select top 1 duedate from [10.2.50.27].qadprod.dbo.SalesOrdMaster where SalesOrd=a.S_SO)
  from Base_SCJGD a   ) t where ps=1  and S_JGD not in(	 select gdh from Base_HSXTGDB where FINState='1')
     order by S_CPJM,S_GX desc ");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            StringBuilder sb = new StringBuilder();
            StringBuilder shf = new StringBuilder();

            try
            {

                string yes = DateTime.Now.ToString("MM");
                for (int i = 0; i < 22; i++)
                {
                    string ti = DateTime.Now.AddDays(i - 7).ToString("MM");
                    string times = DateTime.Now.AddDays(i - 7).ToString("MMdd");
                    string timess = DateTime.Now.AddDays(i - 7).ToString("MMdd");
                    if (yes == ti)
                    {

                    }
                    else
                    {

                    }
                }


                string sslq = string.Format(@" select ID,Sbbh,DeviceDesc,WorkCenter,DeviceNumber,devicebadnumber,Marks, 
isnull(( select sum( CONVERT(int, S_MRBC)) from Base_SCJGD where deviceDesc in (S_SB) ),0)  syl,isstate from [10.2.50.27].MYOA.dbo.T_Me_Device 
where Marks=1  and devicenumber !='' and id='{0}'
  order by CONVERT(int, devicebadnumber )asc", taskId);
                DataTable de = DataFactory.Database().FindTableBySql(sslq);
                decimal a1 = 0;
                decimal a2 = 0;
                decimal a3 = 0;
                decimal a4 = 0;
                decimal a5 = 0;
                decimal a6 = 0;
                decimal a7 = 0;
                decimal a8 = 0;
                decimal a9 = 0;
                decimal a10 = 0;
                decimal a11 = 0;
                decimal a12 = 0;
                decimal a13 = 0;
                decimal a14 = 0;
                decimal a15 = 0;
                decimal a16 = 0;
                decimal a17 = 0;
                decimal a18 = 0;
                decimal a19 = 0;
                decimal a20 = 0;
                decimal a21 = 0;
                decimal a22 = 0;

                if (de.Rows.Count > 0)
                {


                    for (int i = 0; i < de.Rows.Count; i++)
                    {

                        string ls = string.Format(@" select * from Base_SCJGD where S_Sb='{0}'  and S_JGD not in(	 select gdh from Base_HSXTGDB where FINState='1')", de.Rows[i]["devicedesc"].ToString());
                        DataTable tsd = DataFactory.Database().FindTableBySql(ls);
                        if (tsd.Rows.Count > 0)
                        {

                            for (int j = 0; j < 22; j++)
                            {
                                decimal isnum = 0;
                                string times = DateTime.Now.AddDays(j - 7).ToString("yyyy-MM-dd");
                                string timess = DateTime.Now.AddDays(j - 7).ToString("MMdd");
                                string sqtl = " X_id in (";
                                for (int h = 0; h < tsd.Rows.Count; h++)
                                {
                                    sqtl += " '" + tsd.Rows[h]["Id"].ToString() + "', ";
                                }
                                sqtl += " '')";
                                string qss = string.Format(@" select   ( select top 1 S_CPJM from Base_SCJGD s where s.id=X_id) S_CPJM,( select top 1 S_GX from Base_SCJGD s where s.id=X_id) S_GX, X_PCL from Base_MRPCL where  {0}  and X_RQ='{1}'", sqtl, times);
                                DataTable sd = DataFactory.Database().FindTableBySql(qss);
                                int na = 0;
                                for (int f = 0; f < sd.Rows.Count; f++)
                                {
                                    //最大班产表
                                    string fsf = string.Format(@"select top 1 * from PMC_最大产量表 where sb='{0}' and pc='{1}' order by cl desc", de.Rows[i]["devicedesc"].ToString(), sd.Rows[f]["S_CPJM"].ToString());

                                    DataTable dhe = DataFactory.Database().FindTableBySql(fsf);
                                    int zdbc = 0;
                                    if (dhe.Rows.Count > 0)
                                    {
                                        //最大班产
                                        zdbc = Convert.ToInt32(dhe.Rows[0]["cl"]);
                                    }

                                    //额定班产
                                    string edbc = string.Format(@"  select cast(isnull(
((select top 1 isnull(ProdTime,0) FROM [10.2.50.27].MYOA.dbo.T_Me_Tool m where  m.mecode='{0}'  and m.menum='{1}' and m.marks='1'	order by prodtime DESC)
+(select top 1 isnull( MeZJTime,0) FROM [10.2.50.27].MYOA.dbo.T_Me_Tool m where  m.mecode='{0}'  and m.menum='{1}' and m.marks='1'	order by MeZJTime DESC))
,0) as float) as edcl", sd.Rows[f]["S_CPJM"].ToString(), sd.Rows[f]["S_GX"].ToString());
                                    DataTable tdedbc = DataFactory.Database().FindTableBySql(edbc);
                                    if (tdedbc.Rows[0]["edcl"].ToString() == "0")
                                    {
                                        zdbc = 0;
                                    }
                                    else
                                    {
                                        zdbc = Convert.ToInt32(8 / Convert.ToDouble(tdedbc.Rows[0]["edcl"]));
                                    }

                                    if (Convert.ToInt32(tdedbc.Rows[0]["edcl"]) > zdbc)
                                    {
                                        zdbc = Convert.ToInt32(tdedbc.Rows[0]["edcl"]);
                                    }


                                    if (sd.Rows.Count > 0)
                                    {
                                        string sfr = string.Format(@" select ID,Sbbh,DeviceDesc,WorkCenter,DeviceNumber,devicebadnumber,Marks, isnull(( select sum( CONVERT(int, S_MRBC)) from Base_SCJGD where deviceDesc in (S_SB) ),0)  syl,isstate from [10.2.50.27].MYOA.dbo.T_Me_Device where Marks=1  and devicenumber !='' and isstate='正常'
  order by CONVERT(int, devicebadnumber )asc");
                                        DataTable count = DataFactory.Database().FindTableBySql(sfr);
                                        if (zdbc != 0)
                                        {
                                            na = Convert.ToInt32((Convert.ToDecimal(sd.Rows[f]["X_PCL"]) / zdbc / 3 * 100));
                                            isnum = na + isnum;
                                        }

                                    }
                                    else
                                    {

                                        na = 0;
                                    }

                                }
                                if (isnum <= 0)
                                {
                                    lisdt.Rows.Add(j - 7, 0, de.Rows[i]["DeviceDesc"].ToString());
                                    // list.Add(0);
                                }
                                else
                                {
                                    lisdt.Rows.Add(j - 7, Convert.ToInt32(isnum), de.Rows[i]["DeviceDesc"].ToString());
                                    // lisdt.Rows[i]["num"] = Convert.ToInt32(isnum);
                                }
                                #region 重复
                                if (j == 0)
                                {
                                    a1 += na;
                                }
                                if (j == 1)
                                {
                                    a2 += na;
                                }
                                if (j == 2)
                                {
                                    a3 += na;
                                }
                                if (j == 3)
                                {
                                    a4 += na;
                                }
                                if (j == 4)
                                {
                                    a5 += na;
                                }
                                if (j == 5)
                                {
                                    a6 += na;
                                }
                                if (j == 6)
                                {
                                    a7 += na;
                                }
                                if (j == 7)
                                {
                                    a8 += na;
                                }
                                if (j == 8)
                                {
                                    a9 += na;
                                }
                                if (j == 9)
                                {
                                    a10 += na;
                                }
                                if (j == 10)
                                {
                                    a11 += na;
                                }

                                if (j == 11)
                                {
                                    a12 += na;
                                }
                                if (j == 12)
                                {
                                    a13 += na;
                                }
                                if (j == 13)
                                {
                                    a14 += na;
                                }
                                if (j == 14)
                                {
                                    a15 += na;
                                }
                                if (j == 15)
                                {
                                    a16 += na;
                                }
                                if (j == 16)
                                {
                                    a17 += na;
                                }
                                if (j == 17)
                                {
                                    a18 += na;
                                }
                                if (j == 18)
                                {
                                    a19 += na;
                                }
                                if (j == 19)
                                {
                                    a20 += na;
                                }
                                if (j == 20)
                                {
                                    a21 += na;
                                }
                                if (j == 21)
                                {
                                    a22 += na;
                                }
                                #endregion

                            }

                        }
                        else
                        {
                            for (int j = 0; j < 22; j++)
                            {

                                lisdt.Rows.Add(j - 7, 0, de.Rows[i]["DeviceDesc"].ToString());
                            }
                        }
                    }

                }



            }
            catch (Exception )
            {

                throw;
            }

            return Content(lisdt.ToJson());

        }



        public ActionResult JYBGHTM()
        {
            return View();
        }

        public ActionResult JDLIndex()
        {
            return View();
        }
        public ActionResult TSLIndex()
        {
            return View();
        }
        public ActionResult JDLBind()
        {
            string createdate = DateTime.Now.ToString("yyyy-MM-dd");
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
            string stthStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: yellow;";
            string thREDStyle = @"border-width: 1px;
                        padding: 8px;
                        color:white;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #FA8072;";
            string tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;
                        text-align:right;";
            StringBuilder sb = new StringBuilder();
            StringBuilder sbSon = new StringBuilder();

            string sql = "select top 1 * from MFG_SCLH where endtime = '" + createdate + "' order by createdate desc";
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (DataHelper.IsExistRows(dt))
            {
                string sqlSubZR = string.Format(@"	select (select top 1 Ordertype from PMC_ProductionGreenLight where SaleNum=wo) Ordertype,*,(select top 1 custemname from PMC_ProductionGreenLight where SaleNum=wo ) khmc from MFG_SCLHSub where mainid = '" + dt.Rows[0]["id"].ToString() + "'  order by wo asc,CONVERT(int, gx) asc");
                DataTable dtSubZR = DataFactory.Database().FindTableBySql(sqlSubZR);
                string zrr = "";
                string zrdate = "";
                if (dtSubZR.Rows[0]["zrr"].ToString() != "" && dtSubZR.Rows[0]["zrr"].ToString() != "&nbsp;")
                {
                    zrr = dtSubZR.Rows[0]["zrr"].ToString();
                }
                if (dtSubZR.Rows[0]["zrdate"].ToString() != "" && dtSubZR.Rows[0]["zrdate"].ToString() != "&nbsp;")
                {
                    zrdate = dtSubZR.Rows[0]["zrdate"].ToString();
                }
                string sqlYl = string.Format(@"select 预计盈利=isnull(sum(isnull(预计盈利,0))* 0.83-(cast(
cast((select Code from Base_DataDictionaryDetail where fullname = '利润值') as decimal(9, 2))/26
 as decimal(9,2)))

,0),实际盈利=isnull(sum(isnull(实际盈利,0))* 0.83-(cast(
cast((select Code from Base_DataDictionaryDetail where fullname = '利润值') as decimal(9, 2))/26
 as decimal(9,2)))

,0) from (
select *,预计盈利=(计划数量*dj),实际盈利=(实际数量*dj) from (


select pc,sum(wipyjkc) as 计划数量,(select sum(进出数量) as 结存 from PMC_WIP进出登记记录 a
 left join PMC_WIP生产计划 b on a.生产计划ID = b.生产计划ID
 where b.工单号 =wo and b.工序 =gx and b.产品型号 =pc and  (登记类型 = '入'  or 登记类型 = '交班' )  and 设备编号 =(select top 1 sbbh from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where devicedesc= scxap) and (登记时间 between '{0} 08:30:00' and  '{1} 08:30:00')
) as 实际数量,dj=(select top 1 totalprices from Base_Saler where year(OrdDate) = YEAR(GETDATE())
and itemnum = a.pc
order by orddate desc) from MFG_SCLHSub a where mainid = '" + dt.Rows[0]["id"].ToString() + @"' and gx='40'
group by pc,scxap,wo,gx
) as t
) as m", dt.Rows[0]["sarttime"].ToString(), dt.Rows[0]["endtime"].ToString());
                DataTable dtYL = DataFactory.Database().FindTableBySql(sqlYl);

                sb.Append("<span style='color:red;font-weight:bold;text-align:left;font-size:20px;'>" + Convert.ToDateTime(dt.Rows[0]["sarttime"].ToString()).ToString("yyyy年MM月dd日") + "排产计划执行结果</span></br>");
                if (dtYL.Rows.Count > 0)
                {
                    sb.Append("<table align=\"left\" style=\"" + gridtableStyle + "\">");
                    sb.Append("<tr>");
                    sb.Append("<th style='" + thStyle + "'>预计盈利</th>");
                    sb.Append("<th style='" + thStyle + "'>实际盈利</th>");
                    sb.Append("</tr>");
                    sb.Append("<tr>");
                    sb.Append("<th style='" + thREDStyle + "'>¥" + Convert.ToInt32(dtYL.Rows[0][0]).ToString("###,###") + "</th>");
                    sb.Append("<th style='" + thREDStyle + "'>¥" + Convert.ToInt32(dtYL.Rows[0][1]).ToString("###,###") + "</th>");
                    sb.Append("</tr></table> ");
                }

                sb.Append("<table align=\"left\" style=\"" + gridtableStyle + "\">");
                sb.Append("<tr>");

                sb.Append("<th style='" + thStyle + "'>工单</th>");
                sb.Append("<th style='" + thStyle + "'>客户简称</th>");
                sb.Append("<th style='" + thStyle + "'>类型</th>");
                sb.Append("<th style='" + thStyle + "'>件码</th>");
                sb.Append("<th style='" + thStyle + "'>工序</th>");
                sb.Append("<th style='" + thStyle + "'>色标</th>");
                sb.Append("<th style='" + thStyle + "'>设备安排</th>");
                sb.Append("<th style='" + thStyle + "'>排产内容</th>");
                sb.Append("<th style='" + thStyle + "'>最大班产产能</th>");
                sb.Append("<th style='" + thStyle + "'>客户要求数量</th>");
                sb.Append("<th style='" + thStyle + "'>排产率</th>");
                sb.Append("<th style='" + thStyle + "'>预计完成量(A)</th>");
                sb.Append("<th style='" + stthStyle + "'>实际生产数量(含不合格件、调试件)</th>");
                sb.Append("<th style='" + stthStyle + "'>合格数量(B)</th>");
                sb.Append("<th style='" + stthStyle + "'>差异(=B-A)</th>");
                sb.Append("<th style='" + stthStyle + "'>解释</th>");
                sb.Append("<th style='" + stthStyle + "'>速度稼动率=理论节拍/实际节拍</th>");

                sb.Append("</tr>");

                if (DataHelper.IsExistRows(dtSubZR))
                {


                    for (int i = 0; i < dtSubZR.Rows.Count; i++)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["wo"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["khmc"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["Ordertype"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["pc"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["gx"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'><span style='vertical-align:middle;height:60%;background-color:" + dtSubZR.Rows[i]["color"].ToString() + "'>色标</span></td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["scxap"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["sccpybc"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["bccn"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["yqsl"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["pbl"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["wipyjkc"].ToString() + "</td>");
                        if (dtSubZR.Rows[i]["gx"].ToString() != "" && dtSubZR.Rows[i]["gx"].ToString() != "&nbsp;")
                        {
                            if (dtSubZR.Rows[i]["gx"].ToString() == "30" && dtSubZR.Rows[i]["pc"].ToString() == "1M2646-00101")
                            {

                            }
                            string sqls = "";
                            if (dtSubZR.Rows[i]["gx"].ToString() == "4" || dtSubZR.Rows[i]["gx"].ToString() == "45" || dtSubZR.Rows[i]["gx"].ToString() == "5" || dtSubZR.Rows[i]["gx"].ToString() == "50")
                            {
                                sqls = string.Format(@"select sum(进出数量) as 结存 from PMC_WIP进出登记记录 a
 left join PMC_WIP生产计划 b on a.生产计划ID = b.生产计划ID
 where b.工单号 = '{0}' and b.工序 = '{1}' and b.产品型号 = '{2}' and  (登记类型 = '入'  or 登记类型 = '交班' )   and (登记时间 between '{3} 08:30:00' and  '{4} 08:30:00')", dtSubZR.Rows[i]["wo"], dtSubZR.Rows[i]["gx"], dtSubZR.Rows[i]["pc"], dt.Rows[0]["sarttime"].ToString(), dt.Rows[0]["endtime"].ToString());
                            }
                            else
                            {
                                sqls = string.Format(@"select sum(进出数量) as 结存 from PMC_WIP进出登记记录 a
 left join PMC_WIP生产计划 b on a.生产计划ID = b.生产计划ID
 where b.工单号 = '{0}' and b.工序 = '{1}' and b.产品型号 = '{2}' and  (登记类型 = '入'  or 登记类型 = '交班' )  and 设备编号 =(select top 1 sbbh from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where devicedesc= '{5}') and (登记时间 between '{3} 08:30:00' and  '{4} 08:30:00')", dtSubZR.Rows[i]["wo"], dtSubZR.Rows[i]["gx"], dtSubZR.Rows[i]["pc"], dt.Rows[0]["sarttime"].ToString(), dt.Rows[0]["endtime"].ToString(), dtSubZR.Rows[i]["scxap"].ToString());
                            }

                            DataTable dtt = DataFactory.Database().FindTableBySql(sqls);
                            if (DataHelper.IsExistRows(dtt))
                            {
                                dtSubZR.Rows[i]["sjsl"] = Convert.ToInt32(dtt.Rows[0][0].ToString() == "" ? "0" : dtt.Rows[0][0].ToString());
                            }

                            //                           string sql1 = string.Format(@"select sum(进出数量) as 结存 from PMC_WIP进出登记记录 a
                            //left join PMC_WIP生产计划 b on a.生产计划ID = b.生产计划ID
                            //where b.工单号 = '{0}' and b.工序 = '{1}' and b.产品型号 = '{2}'", dtSubZR.Rows[i]["wo"].ToString(), dtSubZR.Rows[i]["gx"].ToString(), dtSubZR.Rows[i]["pc"].ToString());
                            //                           DataTable dt1 = DataFactory.Database().FindTableBySql(sql1);
                            //                           if (DataHelper.IsExistRows(dt1))
                            //                           {
                            //                               dtSubZR.Rows[i]["sjwipkc"] = Convert.ToInt32(dt1.Rows[0][0].ToString() == "" ? "0" : dt1.Rows[0][0].ToString());
                            //                           }
                            dtSubZR.Rows[i]["cy"] = Convert.ToInt32(dtSubZR.Rows[i]["sjsl"]) - Convert.ToInt32(dtSubZR.Rows[i]["yqsl"]);
                        }


                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["sjsl"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["sjwipkc"].ToString() + "</td>");
                        int sjcy = 0;
                        int yjcy = 0;
                        if (dtSubZR.Rows[i]["sjwipkc"].ToString() != "" && dtSubZR.Rows[i]["sjwipkc"].ToString() != "&nbsp;")
                        {
                            sjcy = Convert.ToInt32(dtSubZR.Rows[i]["sjwipkc"]);
                        }
                        if (dtSubZR.Rows[i]["wipyjkc"].ToString() != "" && dtSubZR.Rows[i]["wipyjkc"].ToString() != "&nbsp;")
                        {
                            yjcy = Convert.ToInt32(dtSubZR.Rows[i]["wipyjkc"]);
                        }
                        int numtf = sjcy - yjcy;
                        sb.Append("<td style='" + tdStyle + "'>" + numtf.ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["js"].ToString() + "</td>");
                        //                      string zjsq = string.Format(@"  select sb,(ProdTime+mezjtime)*60 jpsj from (
                        //select (  select top 1 devicedesc from  [10.2.50.27].[MYOA].[dbo].[T_Me_Device] c where c.device=b.device) sb,* from [10.2.50.27].[MYOA].[dbo].T_Me_ProcessingData b where ProdTime is not  null and  marks=1 
                        //) t where sb='{2}' and mecode='{1}' and menum='{0}'", dtSubZR.Rows[i]["gx"].ToString(), dtSubZR.Rows[i]["pc"].ToString(), dtSubZR.Rows[i]["scxap"].ToString());
                        //                      DataTable ytr = DataFactory.Database().FindTableBySql(zjsq);
                        //                      double llsl = 0;
                        //                      if (ytr.Rows.Count > 0)
                        //                      {
                        //                          llsl = Convert.ToDouble(ytr.Rows[0]["jpsj"]);
                        //       
                        double llsl = 0;
                        if (dtSubZR.Rows[i]["bccn"].ToString() != "")
                        {
                            if (Convert.ToDouble(dtSubZR.Rows[i]["bccn"]) == 0)
                            {
                                llsl = 0;
                            }
                            else
                            {

                                llsl = Math.Round(480 / Convert.ToDouble(dtSubZR.Rows[i]["bccn"]), 2);
                            }
                        }


                        string timesd = "";
                        int num = 1;
                        string isdid = "";
                        while (timesd == "")
                        {
                            string scsql = string.Format(@"select * from MFG_SCLH where sarttime='{0}' order by sarttime desc", DateTime.Now.AddDays(-num).ToString("yyyy-MM-dd"));
                            DataTable std = DataFactory.Database().FindTableBySql(scsql);
                            if (std.Rows.Count > 0)
                            {
                                timesd = std.Rows[0]["sarttime"].ToString();
                                isdid = std.Rows[0]["id"].ToString();
                            }
                            num++;
                        }

                        //                        string sqlsr = string.Format(@"select  '白' bc, isnull(sum( datediff(n,case when  lasttime<'{0} 16:30:00' then '{0} 16:30:00' else lasttime end,
                        //  isnull( (case when  stoptime>'{1} 16:30:00' then '{1} 16:30:00' else stoptime end),case when  CONVERT(varchar(100), GETDATE(), 20) >'{1} 16:30:00' then '{1} 16:30:00' else CONVERT(varchar(100), GETDATE(), 20) end )))/60.00 ,0) A   from  OA_DeviceUserInfo
                        //where isnull( stoptime,CONVERT(varchar(100), GETDATE(), 20))>'{0} 16:30:00'

                        //and lasttime < '{1} 16:30:00' and device=(select top 1 sbbh from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where devicedesc= '{3}') 
                        //and  isnull(stoptime,CONVERT(varchar(100), GETDATE(), 20))>'{2} 16:30:00'
                        //and gdh='{4}'
                        //", timesd, DateTime.Now.ToString("yyyy-MM-dd"), timesd, dtSubZR.Rows[i]["scxap"].ToString(), dtSubZR.Rows[i]["wo"].ToString());


                        string sqlsr = string.Format(@" select  (isnull(sum( datediff(n,lasttime,stoptime)),0)-isnull(sum( datediff(n,暂停,开始)),0))/60.00 A from (
 select 料盘号,工序,进出数量,暂停,开始,'入' lk,(case when 登记类型='交班' then NUll else 登记时间  end )  stoptime,'出' ck,(
 select q.登记时间 from PMC_WIP进出登记记录 q
 left join PMC_WIP生产计划 w on q.生产计划ID=w.生产计划ID where w.工单号=b.工单号 and w.产品型号=b.产品型号 and q.登记类型='出' and q.料盘号=a.料盘号
 and w.工序=(select top 1 工序 from PMC_WIP生产计划 ls where ls.工单号=b.工单号 and ls.产品型号=b.产品型号 and ls.工序<b.工序 order by 工序 desc)
) lasttime from PMC_WIP进出登记记录 a
 left join PMC_WIP生产计划 b on a.生产计划ID = b.生产计划ID
 where b.工单号 = '{3}' and b.工序 = '{5}' and b.产品型号 = '{4}' 
 and 登记类型 in ( '入','交班') 
 and (登记时间 between '{0}  08:30:00' and  '{1} 08:30:00') 
 and 设备编号 =(select top 1 sbbh from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where devicedesc= '{2}')  ) fg
", timesd, DateTime.Now.ToString("yyyy-MM-dd"), dtSubZR.Rows[i]["scxap"].ToString(), dtSubZR.Rows[i]["wo"].ToString(), dtSubZR.Rows[i]["pc"].ToString(), dtSubZR.Rows[i]["gx"].ToString());
                        DataTable fgs = DataFactory.Database().FindTableBySql(sqlsr);

                        if (Convert.ToDouble(fgs.Rows[0]["A"]) <= 0 || dtSubZR.Rows[i]["yqsl"].ToString() == "0")
                        {
                            if (Convert.ToDouble(fgs.Rows[0]["A"]) <= 0)
                            {
                                sb.Append("<td style='" + tdStyle + "'>0%原因(1.此工单该设备未有记录)</td>");
                            }
                            else if (dtSubZR.Rows[i]["yqsl"].ToString() == "0")
                            {
                                sb.Append("<td style='" + tdStyle + "'>0%原因(1.要求数量为零)</td>");
                            }

                        }
                        else
                        {
                            if (llsl == 0 || Convert.ToDouble(fgs.Rows[0]["A"]) <= 0)
                            {
                                sb.Append("<td style='" + tdStyle + "'>0%原因(1.理论节拍为零)</td>");
                            }
                            else
                            {
                                string dgsj = string.Format(@"   select 料盘号 xm,*, isnull(datediff(n,lasttime,stoptime),0)/60.00 A from (
 select 料盘号,工序,进出数量,'入' lk,(case when 登记类型='交班' then NUll else 登记时间  end )   stoptime,'出' ck,(
 select q.登记时间 from PMC_WIP进出登记记录 q
 left join PMC_WIP生产计划 w on q.生产计划ID=w.生产计划ID where w.工单号=b.工单号 and w.产品型号=b.产品型号 and q.登记类型='出' and q.料盘号=a.料盘号
 and w.工序=(select top 1 工序 from PMC_WIP生产计划 ls where ls.工单号=b.工单号 and ls.产品型号=b.产品型号 and ls.工序<b.工序 order by 工序 desc)
) lasttime from PMC_WIP进出登记记录 a
 left join PMC_WIP生产计划 b on a.生产计划ID = b.生产计划ID
 where b.工单号 = '{3}' and b.产品型号 = '{4}' 
 and 登记类型 in('交班', '入') 
 and (登记时间 between '{0}  08:30:00' and  '{1} 08:30:00') 
 and 设备编号 =(select top 1 sbbh from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where devicedesc= '{2}')  ) fg
", timesd, DateTime.Now.ToString("yyyy-MM-dd"), dtSubZR.Rows[i]["scxap"].ToString(), dtSubZR.Rows[i]["wo"].ToString(), dtSubZR.Rows[i]["pc"].ToString(), dtSubZR.Rows[i]["gx"].ToString());
                                DataTable 上机时间 = DataFactory.Database().FindTableBySql(dgsj);
                                int zgsl = 0;
                                if (上机时间.Rows.Count > 0)
                                {
                                    for (int s = 0; s < 上机时间.Rows.Count; s++)
                                    {
                                        string mysql = string.Format(@"    select 
  (select  isnull( sum( datediff(n,case when  starttime<'{0}' then '{0}' else starttime end,
  isnull( stoptime,case when  CONVERT(varchar(100), GETDATE(), 20) >'{11}' then '{11}' else CONVERT(varchar(100), GETDATE(), 20) end ))),0)  from  OA_PMCSCPGToWrongto
where isnull( stoptime,CONVERT(varchar(100), GETDATE(), 20))>'{0}'
and isnull( stoptime,case when  CONVERT(varchar(100), GETDATE(), 20) >'{11}' then '{11}' else CONVERT(varchar(100), GETDATE(), 20) end ) <= '{11}'
and starttime < '{11}' and (wrong ='{2}' or wrong ='{4}' or wrong ='{5}' or wrong ='{6}' or wrong ='{7}' or wrong ='{8}' or wrong ='{9}' or wrong ='{10}' ) and worker=(select top 1 sbbh from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where devicedesc= '{3}') ) A",
        上机时间.Rows[s]["lasttime"].ToString(), timesd, "工具更换", dtSubZR.Rows[i]["scxap"].ToString(), "故障停机", "发现可疑件", "人员更换", "设备调整", "人员请假", "设备维护", "得瑟得瑟", 上机时间.Rows[s]["stoptime"].ToString() == "" ? DateTime.Now.ToString() : 上机时间.Rows[s]["stoptime"].ToString());
                                        DataTable RTE = DataFactory.Database().FindTableBySql(mysql);
                                        zgsl += Convert.ToInt32(RTE.Rows[0]["A"]) > 480 ? 480 : Convert.ToInt32(RTE.Rows[0]["A"]);
                                    }
                                }



                                double sjsl = (Convert.ToDouble(fgs.Rows[0]["A"]) * 60 - zgsl) / Convert.ToInt32(dtSubZR.Rows[i]["sjsl"]);
                                if (dtSubZR.Rows[i]["sjsl"].ToString() == "0" || sjsl <= 0)
                                {
                                    sb.Append("<td style='" + tdStyle + "'>0%原因(1.实际数量为零)</td>");
                                }
                                else
                                {
                                    sb.Append("<td style='" + tdStyle + "'>" + Convert.ToInt32(llsl / sjsl * 100) + "%=" + Math.Round(llsl, 2) + "/" + Math.Round(Convert.ToDouble(sjsl), 2) + "<br/>实际总工时" + Math.Round((Convert.ToDouble(fgs.Rows[0]["A"]) - Convert.ToDouble(zgsl / 60)), 2).ToString() + "<br/>停机H:" + Math.Round(Convert.ToDouble(zgsl / 60), 2) + "</td>");

                                }
                            }

                        }

                        sb.Append("</tr>");
                    }
                }



                sb.Append("</table>");
            }
            return Content(new JsonMessage { Message = sb.ToString() }.ToString());
        }

        public ActionResult TSDaTaBind()
        {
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
            StringBuilder ssb = new StringBuilder();
            ssb.Append("<table  style=\"" + gridtableStyle + "\">");
            ssb.Append("<tr>");
            ssb.Append("<th style='" + thStyle + "'>工单号</th>");
            ssb.Append("<th style='" + thStyle + "'>产品型号</th>");
            ssb.Append("<th style='" + thStyle + "'>生产时间</th>");
            ssb.Append("<th style='" + thStyle + "'>设备</th>");
            ssb.Append("<th style='" + thStyle + "'>预计调试时间</th>");
            ssb.Append("<th style='" + thStyle + "'>开始时间</th>");
            ssb.Append("<th style='" + thStyle + "'>结束时间</th>");

            ssb.Append("<th style='" + thStyle + "'>上报操作人</th>");
            ssb.Append("<th style='" + thStyle + "'>消除操作人</th>");
            ssb.Append("<th style='" + thStyle + "'>耗时</th>");
            ssb.Append("<th style='" + thStyle + "'>操作</th>");
            ssb.Append("</tr>");
            //调机调试
            string ssql = string.Format(@"select (select RealName from Base_User where ControlCode=xcr) xcrs,(select RealName from Base_User where ControlCode=sbr) sbrs,
*,(select top 1 devicedesc from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where sbbh= worker) sb,datediff(n,starttime,stoptime)/60.00 hs from OA_PMCSCPGToWrongto
where wrong='调机调试'  order by starttime desc
");
            DataTable dtt = DataFactory.Database().FindTableBySql(ssql);
            if (dtt.Rows.Count > 0)
            {
                for (int i = 0; i < dtt.Rows.Count; i++)
                {
                    ssb.Append("<tr>");
                    string tsql = string.Format(@"select top 1 工单号,产品型号,料盘号,经手人,登记时间 from PMC_WIP进出登记记录 a 
			left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID  where 设备编号='{1}'
			and 登记时间<='{0}' order by 登记时间 desc", dtt.Rows[i]["starttime"].ToString(), dtt.Rows[i]["worker"].ToString());
                    DataTable dts = DataFactory.Database().FindTableBySql(tsql);
                    ssb.Append("<td style='" + tdStyle + "'>" + dts.Rows[0]["工单号"].ToString() + "</td>");
                    ssb.Append("<td style='" + tdStyle + "'>" + dts.Rows[0]["产品型号"].ToString() + "</td>");
                    string djsj = string.Format(@"   select 登记时间 from PMC_WIP进出登记记录 a 
			left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID  where 工单号='{0}'  order by 登记时间 asc", dts.Rows[0]["工单号"].ToString());
                    DataTable TGYSJ = DataFactory.Database().FindTableBySql(djsj);


                    ssb.Append("<td style='" + tdStyle + "'>" + TGYSJ.Rows[0]["登记时间"].ToString() + "</td>");
                    ssb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["sb"].ToString() + "</td>");

                    string zbsql = string.Format(@"	select * from (
	select PrepTime,mecode from [10.2.50.27].MYOA.dbo.T_Me_Tool
	union
	select PrepTime,mecode from [10.2.50.27].MYOA.dbo.T_Me_ProcessingData
   ) t where mecode='{0}' order by PrepTime desc", dts.Rows[0]["产品型号"].ToString());
                    DataTable zbdt = DataFactory.Database().FindTableBySql(zbsql);
                    if (zbdt.Rows.Count > 0)
                    {
                        ssb.Append("<td style='" + tdStyle + "'>" + zbdt.Rows[0]["preptime"].ToString() + "</td>");
                    }
                    else
                    {
                        ssb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }
                    ssb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["starttime"].ToString() + "</td>");
                    ssb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["stoptime"].ToString() + "</td>");
                    ssb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["sbrs"].ToString() + "</td>");

                    ssb.Append("<td style='" + tdStyle + "'>" + dtt.Rows[i]["xcrs"].ToString() + "</td>");
                    string TFtdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        color:red;
                        background-color: #ffffff;";
                    if (zbdt.Rows.Count > 0)
                    {
                        if (zbdt.Rows[0]["preptime"].ToString() != "")
                        {
                            if (Convert.ToDouble(zbdt.Rows[0]["preptime"]) > Convert.ToDouble(dtt.Rows[i]["hs"].ToString()))
                            {
                                TFtdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";
                            }
                            else
                            {

                            }
                        }
                    }
                    ssb.Append("<td style='" + TFtdStyle + "'>" + Math.Round(Convert.ToDouble(dtt.Rows[i]["hs"].ToString()), 2) + "</td>");
                    ssb.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/OA/OA_PMCSCPG/TSFile?number=" + dtt.Rows[i]["id"].ToString() + "'>下载</a></td>");
                    ssb.Append("</tr>");
                }
            }
            else
            {
                ssb.Append("<tr>");

                ssb.Append("<td style='" + tdStyle + "'>暂无</td>");
                ssb.Append("<td style='" + tdStyle + "'>暂无</td>");
                ssb.Append("<td style='" + tdStyle + "'>暂无</td>");
                ssb.Append("<td style='" + tdStyle + "'>暂无</td>");
                ssb.Append("<td style='" + tdStyle + "'>暂无</td>");
                ssb.Append("<td style='" + tdStyle + "'>暂无</td>");
                ssb.Append("<td style='" + tdStyle + "'>暂无</td>");
                ssb.Append("<td style='" + tdStyle + "'>暂无</td>");
                ssb.Append("</tr>");
            }
            ssb.Append("</table>");
            return Content(new JsonMessage { Message = ssb.ToString() }.ToString());
        }


        public ActionResult SalesALL(string taskId)
        {

            string date = DateTime.Now.ToString("MM/dd/yyyy");
            string time = DateTime.Now.ToString("HH:mm");

            DataAccessManager dam = DataAccessFactory.Create();
            string sql = string.Format(@"
 select CustomerShortName,ItemNum,(select sum(QtyOrded) as sl from [10.2.50.27].QADProd.[dbo].[SalesOrdDetailNew] where ItemNum=m.ItemNum and
 left(replace(replace(replace(replace(SalesOrd,'S',''),'p',''),'B',''),'O',''),2)>=19 )  累计订单总数,(  select ISNULL( sum(qty),0) sl from OA_HatAutomation where HATPC=ItemNum) 累计发货数量,QtyOrded,已交量,待交量,库存量,还需生产数量,OP04,OP05,OP20,OP30,OP40,OP50 from (
select max(CustomerShortName) as CustomerShortName,max(ItemNum) as ItemNum,sum(QtyOrded) as QtyOrded,sum(已交量) as 已交量,sum(待交量) as 待交量,max(库存量) as 库存量,0 as 还需生产数量,0 as OP04,0 as OP05,0 as OP20,0 as OP30,0 as OP40,0 as OP50 from (
                SELECT d.CustomerShortName,b.ItemNum,b.QtyOrded as QtyOrded,b.QtyShipped as 已交量,QtyOrded-QtyShipped AS 待交量,
				库存量=isnull(( SELECT TOP 1 m.QtyOnHand
                FROM [10.2.50.27].QADProd.dbo.ItemMaster k
                INNER JOIN [10.2.50.27].QADProd.dbo.InvMaster m ON k.ItemNum=m.ItemNum AND k.Site=m.Site
                WHERE k.ItemNum = c.ItemNum),0)
                FROM [10.2.50.27].MYOA.dbo.T_QAD_SalesOrdMaster a 
                INNER JOIN [10.2.50.27].QADProd.dbo.SalesOrdDetail b ON a.SalesOrd=b.SalesOrd
                INNER JOIN [10.2.50.27].QADProd.dbo.ItemMaster c ON b.ItemNum=c.ItemNum
				inner join [10.2.50.27].MYOA.dbo.C_CRM_Customer d on a.ShipTo = d.QADCusID and d.Marks=1
                WHERE a.Marks=1  and a.SalesOrd!='19082201' and c.Descr !='CW Packing Assembly' and
				 c.Descr !='SWA Packing Assembly C' and c.Descr!='SWA Packing Assembly A' and c.Descr!='Actuator Packing Materia' 
				 and c.Descr!='V-Band Packing Assembly'
				 ) as t where 已交量<=QtyOrded  and 库存量>=0
				 GROUP BY ItemNum 
				 )m 
				  	  order by 库存量 desc, m.CustomerShortName desc, m.待交量 desc  ");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);

            Hashtable ht = new Hashtable();
            Hashtable htSJKCL = new Hashtable();//实际库存量
            DataView dv = dt.DefaultView;

            string[] strGX = new string[6];
            strGX[0] = "4";
            strGX[1] = "5";
            strGX[2] = "20";
            strGX[3] = "30";
            strGX[4] = "40";
            strGX[5] = "50";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string partCode = dt.Rows[i]["ItemNum"].ToString();

                int kcl = Convert.ToInt32(dt.Rows[i]["库存量"].ToString().Split('.')[0]);
                string sqlXT = string.Format(@"select isnull(sum(结存),0) as 结存 from (
select 
(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID) as 结存
 from PMC_WIP生产计划 t where  (是否关闭 is not  null or 是否关闭 ='是' )
and 产品型号='{0}' and 工序 in (40,50,51)
) t", partCode);
                DataTable dtkcl = DataFactory.Database().FindTableBySql(sqlXT);

                if (DataHelper.IsExistRows(dtkcl))
                {
                    int kclxt = Convert.ToInt32(dtkcl.Rows[0][0].ToString());
                    kcl = kcl + kclxt;
                }
                // dt.Rows[i]["库存量"] = kcl;
                int wjhsl = Convert.ToInt32(dt.Rows[i]["待交量"].ToString().Split('.')[0]);
                int hxmzl = (wjhsl - kcl) < 0 ? 0 : (wjhsl - kcl);
                dt.Rows[i]["还需生产数量"] = hxmzl;

                for (int k = 0; k < strGX.Length; k++)
                {
                    string sqlsdf = string.Format(@"select * from Base_HSXTGDB where 1=1 and PMCState='1' and FINState='1' and cpxh='{0}' ", partCode);
                    DataTable dslsql = DataFactory.Database().FindTableBySql(sqlsdf);
                    if (dslsql.Rows.Count > 0)
                    {
                        //总库存
                        string hssql = string.Format(@" select isnull(sum(CONVERT(int, op04)),0) p4,isnull(sum(CONVERT(int, op05)),0) p5,isnull(sum(CONVERT(int, op20)),0) p20,isnull(sum(CONVERT(int, op30)),0) p30,isnull(sum(CONVERT(int, op40)),0) p40,isnull(sum(CONVERT(int, op50)),0) p50 
	 from Base_HSXTGDB where 1=1 and PMCState='1' and FINState='1' and cpxh='{0}'", partCode);

                        DataTable hssdt = DataFactory.Database().FindTableBySql(hssql);
                        //消耗库存
                        string xfsql = string.Format(@"select	(select isnull(sum(CONVERT(int, xhl)),0)  from PMC_核数库存 where bid in ( select id from Base_HSXTGDB where 1=1 and PMCState='1' and FINState='1'and cpxh='{0}') and gx='04') p4,
(select isnull(sum(CONVERT(int, xhl)),0)  from PMC_核数库存 where bid in ( select id from Base_HSXTGDB where 1=1 and PMCState='1' and FINState='1'and cpxh='{0}') and gx='05') p5,
(select isnull(sum(CONVERT(int, xhl)),0)  from PMC_核数库存 where bid in ( select id from Base_HSXTGDB where 1=1 and PMCState='1' and FINState='1'and cpxh='{0}') and gx='20') p20,
(select isnull(sum(CONVERT(int, xhl)),0)  from PMC_核数库存 where bid in ( select id from Base_HSXTGDB where 1=1 and PMCState='1' and FINState='1'and cpxh='{0}') and gx='30') p30,
(select isnull(sum(CONVERT(int, xhl)),0)  from PMC_核数库存 where bid in ( select id from Base_HSXTGDB where 1=1 and PMCState='1' and FINState='1'and cpxh='{0}') and gx='40') p40,
(select isnull(sum(CONVERT(int, xhl)),0)  from PMC_核数库存 where bid in ( select id from Base_HSXTGDB where 1=1 and PMCState='1' and FINState='1'and cpxh='{0}') and gx='50') p50", partCode);
                        DataTable dsldt = DataFactory.Database().FindTableBySql(xfsql);
                        try
                        {
                            if (hssdt.Rows.Count == 0 || dsldt.Rows.Count == 0)
                            {
                            }
                            int op04 = Convert.ToInt32(hssdt.Rows[0]["p4"]) - Convert.ToInt32(dsldt.Rows[0]["p4"]);
                            int op05 = Convert.ToInt32(hssdt.Rows[0]["p5"]) - Convert.ToInt32(dsldt.Rows[0]["p5"]);
                            int op20 = Convert.ToInt32(hssdt.Rows[0]["p20"]) - Convert.ToInt32(dsldt.Rows[0]["p20"]);
                            int op30 = Convert.ToInt32(hssdt.Rows[0]["p30"]) - Convert.ToInt32(dsldt.Rows[0]["p30"]);
                            int op40 = Convert.ToInt32(hssdt.Rows[0]["p40"]) - Convert.ToInt32(dsldt.Rows[0]["p40"]);
                            int op50 = Convert.ToInt32(hssdt.Rows[0]["p50"]) - Convert.ToInt32(dsldt.Rows[0]["p50"]);
                            dt.Rows[i]["OP04"] = op04;
                            dt.Rows[i]["OP05"] = op05;
                            dt.Rows[i]["OP20"] = op20;
                            dt.Rows[i]["OP30"] = op30;
                            dt.Rows[i]["OP40"] = op40;
                            dt.Rows[i]["OP50"] = op50;
                        }
                        catch (Exception )
                        {
                            throw;
                        }
                    }
                }
            }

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
                        background-color:#FFD306;";
            string stthStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color:#73BF00;";
            string thREDStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color:#66B3FF";

            string sdsdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: yellow;";
            string tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;
                        text-align:right;";
            StringBuilder sb = new StringBuilder();
            sb.Append("<table align=\"left\" style=\"" + gridtableStyle + "\">");
            sb.Append("<tr>");
            sb.Append("<th style='" + thStyle + "'>序号</th>");
            sb.Append("<th style='" + thStyle + "'>客户</th>");
            sb.Append("<th style='" + thStyle + "'>汉捷件码</th>");
            sb.Append("<th style='" + thStyle + "'>累计订单数量</th>");
            sb.Append("<th style='" + thStyle + "'>累计发货数量</th>");
            sb.Append("<th style='" + stthStyle + "'>最近订单数量</th>");
            sb.Append("<th style='" + stthStyle + "'>最近已发货数量</th>");
            sb.Append("<th style='" + sdsdStyle + "'>未交货数量</th>");
            sb.Append("<th style='" + thREDStyle + "'>OP04库存</th>");
            sb.Append("<th style='" + thREDStyle + "'>OP05库存</th>");
            sb.Append("<th style='" + thREDStyle + "'>OP20库存</th>");
            sb.Append("<th style='" + thREDStyle + "'>OP30库存</th>");
            sb.Append("<th style='" + thREDStyle + "'>OP40库存</th>");
            sb.Append("<th style='" + thREDStyle + "'>OP50(QAD)库存</th>");
            sb.Append("</tr>");
            int nums = 1;

            DataFactory.Database().FindTableBySql(string.Format(@"delete from PMC_旧库存"));
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                dt.Rows[i]["op50"] = dt.Rows[i]["库存量"].ToString().Split('.')[0];
                DataFactory.Database().FindTableBySql(string.Format(@"  insert into PMC_旧库存 values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}')", Guid.NewGuid().ToString(), dt.Rows[i]["ItemNum"].ToString(), dt.Rows[i]["op04"].ToString(), dt.Rows[i]["op05"].ToString(), dt.Rows[i]["op20"].ToString(), dt.Rows[i]["op30"].ToString(), dt.Rows[i]["op40"].ToString(), dt.Rows[i]["库存量"].ToString(), dt.Rows[i]["待交量"].ToString()));
            }
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + (nums + i).ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["CustomerShortName"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["ItemNum"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["累计订单总数"].ToString().Replace(".00000", "") + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["累计发货数量"].ToString().Replace(".00000", "") + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["QtyOrded"].ToString().Replace(".00000", "") + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["已交量"].ToString().Replace(".00000", "") + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["待交量"].ToString().Replace(".00000", "") + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["OP04"].ToString().Replace(".00000", "") + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["OP05"].ToString().Replace(".00000", "") + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["OP20"].ToString().Replace(".00000", "") + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["OP30"].ToString().Replace(".00000", "") + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["OP40"].ToString().Replace(".00000", "") + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["库存量"].ToString().Replace(".00000", "") + "</td>");
                    sb.Append("</tr>");
                }
            }

            sb.Append("</table>");
            return Content(new JsonMessage { Message = sb.ToString() }.ToString());
        }
        public ActionResult OA_KCIndex()
        {
            return View();
        }

        public ActionResult XZGDIndex()
        {
            return View();
        }

        public ActionResult XZGDSIndex()
        {
            return View();
        }

        public ActionResult ECKDFrom()
        {
            return View();
        }


        public ActionResult SubmithWIPFormSFG(string gd, string kd)
        {

            try
            {
                if (gd == kd)
                {
                    string sql = string.Format(@" select * from PMC_WIP生产计划  where 工单号='{0}'", gd);
                    DataTable dt = DataFactory.Database().FindTableBySql(sql);
                    if (dt.Rows.Count > 0)
                    {

                    }
                }


                return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功！" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }


        public ActionResult XZLINdex()
        {
            return View();
        }

        public ActionResult SBSCSYLvoid(string sb)
        {
            #region 第一次更新代码
            //            string MFG计划 = "";
            //            string MFG计划1 = "";
            //            string MFG实际 = "";
            //            string PMC计划 = "";
            //            DataTable TJL = new DataTable();
            //            TJL.Columns.Add("ID", Type.GetType("System.Int32"));
            //            TJL.Columns[0].AutoIncrement = true;
            //            TJL.Columns[0].AutoIncrementSeed = 1;
            //            TJL.Columns[0].AutoIncrementStep = 1;
            //            TJL.Columns.Add("MFG计划", typeof(string));
            //            TJL.Columns.Add("MFG实际", typeof(string));
            //            TJL.Columns.Add("PMC计划", typeof(string));
            //            TJL.Columns.Add("MFG计划1", typeof(string));
            //            TJL.Columns.Add("日期", typeof(string));
            //            TJL.Columns.Add("设备", typeof(string));
            //            TimerTasks sk = new TimerTasks();

            //            for (int p = 0; p < 28; p++)
            //            {
            //                int drs = 28;
            //                DataRow dr2 = TJL.NewRow();
            //                drs = drs - p;
            //                string timesd = "";
            //                int num = 1;
            //                string isdid = "";
            //                while (timesd == "")
            //                {
            //                    int sud = num + drs;
            //                    string scsql = string.Format(@"select * from MFG_SCLH where sarttime='{0}' order by sarttime desc", DateTime.Now.AddDays(-sud).ToString("yyyy-MM-dd"));
            //                    DataTable std = DataFactory.Database().FindTableBySql(scsql);
            //                    if (std.Rows.Count > 0)
            //                    {
            //                        timesd = std.Rows[0]["sarttime"].ToString();
            //                        isdid = std.Rows[0]["id"].ToString();
            //                    }
            //                    num++;
            //                }
            //                string sscsql = string.Format(@"select * from MFG_SCLH where sarttime='{0}' order by sarttime desc", DateTime.Now.AddDays(-drs).ToString("yyyy-MM-dd"));
            //                DataTable sstd = DataFactory.Database().FindTableBySql(sscsql);

            //                if (sstd.Rows.Count > 0)
            //                {
            //                    string sql = string.Format(@"select DeviceDesc,sbbh,devicebadnumber,px,(select  isnull( sum( CONVERT(decimal, REPLACE( pbl,'%',''))),0)  pcs
            //from MFG_SCLHSub where mainid='{0}'  and scxap= DeviceDesc) pcs,(select  isnull( sum( CONVERT(float, sccpybc)),0)
            //from MFG_SCLHSub where mainid='{0}'  and scxap= DeviceDesc)  sjpcs,
            //'' scpcl,'' scjpcl  
            //from [10.2.50.27].MYOA.dbo.T_Me_Device where Marks=1  and devicenumber !='' and devicebadnumber <>'10'  and sbbh <>'PKG-01-001'  order by CONVERT(int, px) asc
            //", isdid);
            //                    DataTable dt = DataFactory.Database().FindTableBySql(sql);


            //                    for (int i = 0; i < dt.Rows.Count; i++)
            //                    {
            //                        dt.Rows[i]["scjpcl"] = sk.SCJHEamilSCLH(dt.Rows[i]["sbbh"].ToString(), DateTime.Now.AddDays(-drs).ToString("yyyy-MM-dd"));
            //                        dt.Rows[i]["scpcl"] = sk.JRSCLH(sstd.Rows[0]["id"].ToString(), dt.Rows[i]["DeviceDesc"].ToString());

            //                        string mysql = string.Format(@"    select 
            //  (select  sum( datediff(n,case when  starttime<'{0} 08:30:00' then '{0} 08:30:00' else starttime end,
            //  isnull( stoptime,case when  CONVERT(varchar(100), GETDATE(), 20) >'{0} 16:30:00' then '{0} 16:30:00' else CONVERT(varchar(100), GETDATE(), 20) end )))  from  OA_PMCSCPGToWrongto
            //where isnull( stoptime,CONVERT(varchar(100), GETDATE(), 20))>'{0} 08:30:00'
            //and isnull( stoptime,case when  CONVERT(varchar(100), GETDATE(), 20) >'{0} 16:30:00' then '{0} 16:30:00' else CONVERT(varchar(100), GETDATE(), 20) end ) <='{0} 16:30:00'
            //and starttime < '{0} 16:30:00' and (wrong ='{2}' or wrong ='{4}' or wrong ='{5}' or wrong ='{6}' or wrong ='{7}' or wrong ='{8}' or wrong ='{9}' or wrong ='{10}' ) and worker='{3}') A,
            //(  select sum( datediff(n,case when  starttime<'{1} 16:30:00' then '{1} 16:30:00' else starttime end,isnull( stoptime,case when  CONVERT(varchar(100), GETDATE(), 20) >'{0} 00:30:00' then '{0} 00:30:00' else CONVERT(varchar(100), GETDATE(), 20) end ))) fz from  OA_PMCSCPGToWrongto
            //where isnull( stoptime,CONVERT(varchar(100), GETDATE(), 20))>'{1} 16:30:00' and isnull( stoptime,case when  CONVERT(varchar(100), GETDATE(), 20) >'{0} 00:30:00' then '{0} 00:30:00' else CONVERT(varchar(100), GETDATE(), 20) end) <='{0} 00:30:00'   and starttime < '{0} 00:30:00' 
            //and (wrong ='{2}'  or wrong ='{4}' or wrong ='{5}' or wrong ='{6}' or wrong ='{7}' or wrong ='{8}' or wrong ='{9}' or wrong ='{10}' ) and worker='{3}') B,
            //(select sum( datediff(n,case when  starttime<'{0} 00:30:00' then '{0} 00:30:00' else starttime end,isnull( stoptime, '{0} 08:30:00' ))) fz from  OA_PMCSCPGToWrongto
            //where isnull( stoptime,CONVERT(varchar(100), GETDATE(), 20))>'{0} 00:30:00' and isnull( stoptime,  case when  CONVERT(varchar(100), GETDATE(), 20)<='{0} 08:30:00' then   CONVERT(varchar(100), GETDATE(), 20) else '{0} 08:30:00' end ) <='{0} 08:30:00' 
            //and starttime < '{0} 08:30:00' 
            //and (wrong ='{2}' or wrong ='{4}' or wrong ='{5}' or wrong ='{6}' or wrong ='{7}' or wrong ='{8}' or wrong ='{9}' or wrong ='{10}' ) and worker='{3}') C", DateTime.Now.AddDays(-drs).ToString("yyyy-MM-dd"), DateTime.Now.AddDays(-(1 + drs)).ToString("yyyy-MM-dd"), "工具更换", dt.Rows[i]["sbbh"].ToString(), "故障停机", "发现可疑件", "人员更换", "设备调整", "人员请假", "设备维护", "大苏打");
            //                        DataTable gdt = DataFactory.Database().FindTableBySql(mysql);
            //                        int zslna = 0;
            //                        if (gdt.Rows[0]["A"].ToString() != "" && gdt.Rows[0]["A"].ToString() != null)
            //                        {
            //                            zslna += Convert.ToInt32(gdt.Rows[0]["A"]);
            //                        }
            //                        if (gdt.Rows[0]["B"].ToString() != "" && gdt.Rows[0]["B"].ToString() != null)
            //                        {
            //                            zslna += Convert.ToInt32(gdt.Rows[0]["B"]);
            //                        }
            //                        if (gdt.Rows[0]["C"].ToString() != "" && gdt.Rows[0]["C"].ToString() != null)
            //                        {
            //                            zslna += Convert.ToInt32(gdt.Rows[0]["C"]);
            //                        }
            //                        int dsg = drs + 1;
            //                        string kstsql = string.Format(@"
            //select  '白' bc,sum( datediff(n,case when  starttime<'{0} 08:30:00' then '{0} 08:30:00' else starttime end,
            // case when  isnull( stoptime,case when  CONVERT(varchar(100), GETDATE(), 20) >'{0} 16:30:00' then '{0} 16:30:00' else CONVERT(varchar(100), GETDATE(), 20) end )>'{0} 16:30:00' then '{0} 16:30:00' else  isnull( stoptime,case when  CONVERT(varchar(100), GETDATE(), 20) >'{0} 16:30:00' then '{0} 16:30:00' else CONVERT(varchar(100), GETDATE(), 20) end ) end ))/60 A,wrong  from  OA_PMCSCPGToWrongto
            //where isnull( stoptime,CONVERT(varchar(100), GETDATE(), 20))>'{0} 08:30:00'
            //and starttime < '{0} 16:30:00'
            //and (wrong ='{2}' or wrong ='{4}' or wrong ='{5}' or wrong ='{6}' or wrong ='{7}' or wrong ='{8}' or wrong ='{9}' or wrong ='{10}' ) and worker='{3}' group by wrong
            //union
            // select '中',sum( datediff(n,case when  starttime<'{1} 16:30:00' then '{1} 16:30:00' else starttime end,
            // case when  isnull( stoptime,case when  CONVERT(varchar(100), GETDATE(), 20) >'{0} 00:30:00' then '{0} 00:30:00' else CONVERT(varchar(100), GETDATE(), 20) end )>'{0} 00:30:00' then '{0} 00:30:00' else  isnull( stoptime,case when  CONVERT(varchar(100), GETDATE(), 20) >'{0} 00:30:00' then '{0} 00:30:00' else CONVERT(varchar(100), GETDATE(), 20) end ) end )) /60 B,wrong from  OA_PMCSCPGToWrongto
            //where isnull( stoptime,CONVERT(varchar(100), GETDATE(), 20))>'{1} 16:30:00' 
            //and starttime < '{0} 00:30:00' 
            //and (wrong ='{2}'  or wrong ='{4}' or wrong ='{5}' or wrong ='{6}' or wrong ='{7}' or wrong ='{8}' or wrong ='{9}' or wrong ='{10}' ) and worker='{3}' group by wrong
            //union
            //select '夜',sum( datediff(n,case when  starttime<'{0} 00:30:00' then '{0} 00:30:00' else starttime end,
            //case when  isnull( stoptime,case when  CONVERT(varchar(100), GETDATE(), 20) >'{0} 08:30:00' then '{0} 08:30:00' else CONVERT(varchar(100), GETDATE(), 20) end )>'{0} 08:30:00' then '{0} 08:30:00' else  isnull( stoptime,case when  CONVERT(varchar(100), GETDATE(), 20) >'{0} 08:30:00' then '{0} 08:30:00' else CONVERT(varchar(100), GETDATE(), 20) end ) end )) /60 B,wrong from  OA_PMCSCPGToWrongto
            //where isnull( stoptime,CONVERT(varchar(100), GETDATE(), 20))>'{0} 00:30:00' 
            //and starttime < '{0} 08:30:00' 
            //and (wrong ='{2}' or wrong ='{4}' or wrong ='{5}' or wrong ='{6}' or wrong ='{7}' or wrong ='{8}' or wrong ='{9}' or wrong ='{10}' ) and worker='{3}' group by wrong
            //", DateTime.Now.AddDays(-drs).ToString("yyyy-MM-dd"), DateTime.Now.AddDays(-dsg).ToString("yyyy-MM-dd"), "工具更换", dt.Rows[i]["sbbh"].ToString(), "故障停机", "发现可疑件", "人员更换", "设备调整", "人员请假", "设备维护", "的似的是的");
            //                        DataTable tusd = DataFactory.Database().FindTableBySql(kstsql);
            //                        string htmls = "";
            //                        if (tusd.Rows.Count > 0)
            //                        {
            //                            for (int l = 0; l < tusd.Rows.Count; l++)
            //                            {
            //                                htmls += "<br/>班次:" + tusd.Rows[l]["bc"].ToString() + ",停机H " + tusd.Rows[l]["A"].ToString() + ",原因:" + tusd.Rows[l]["wrong"].ToString();
            //                            }

            //                        }

            //                        zslna = zslna / 60;
            //                        dt.Rows[i]["sjpcs"] = Convert.ToInt32((Convert.ToDouble(dt.Rows[i]["sjpcs"]) * 8 - zslna) / 24 * 100) < 0 ? 0 : Convert.ToInt32((Convert.ToDouble(dt.Rows[i]["sjpcs"]) * 8 - zslna) / 24 * 100);

            //                        int sds = (100 - Convert.ToInt32(dt.Rows[i]["pcs"].ToString().Replace("%", ""))) - (100 - Convert.ToInt32(dt.Rows[i]["sjpcs"].ToString().Replace("%", "")));
            //                        if (sds > 20 || sds < -20)
            //                        {
            //                            MFG计划 = (100 - Convert.ToInt32(dt.Rows[i]["pcs"])).ToString();
            //                            dr2[0] = MFG计划;
            //                            if (zslna > 0)
            //                            {
            //                                MFG实际 = (100 - Convert.ToInt32(dt.Rows[i]["sjpcs"])).ToString();//htmls
            //                                dr2[1] = MFG实际;
            //                            }
            //                            else
            //                            {
            //                                MFG实际 = (100 - Convert.ToInt32(dt.Rows[i]["sjpcs"])).ToString();
            //                                dr2[1] = MFG实际;
            //                            }


            //                        }
            //                        else
            //                        {
            //                            MFG计划 = (100 - Convert.ToInt32(dt.Rows[i]["pcs"])).ToString();
            //                            dr2[0] = MFG计划;
            //                            if (zslna > 0)
            //                            {
            //                                MFG实际 = (100 - Convert.ToInt32(dt.Rows[i]["sjpcs"])).ToString();//tmls
            //                                dr2[1] = MFG实际;
            //                            }
            //                            else
            //                            {
            //                                MFG实际 = (100 - Convert.ToInt32(dt.Rows[i]["sjpcs"])).ToString();
            //                                dr2[1] = MFG实际;
            //                            }


            //                        }


            //                        int numsd = (100 - Convert.ToInt32(dt.Rows[i]["scpcl"].ToString().Replace("%", ""))) - (100 - Convert.ToInt32(dt.Rows[i]["scjpcl"].ToString().Replace("%", "")));

            //                        PMC计划 = (100 - Convert.ToInt32(dt.Rows[i]["scjpcl"].ToString().Replace("%", ""))).ToString();
            //                        MFG计划1 = (100 - Convert.ToInt32(dt.Rows[i]["scpcl"].ToString().Replace("%", ""))).ToString();
            //                        TJL.Rows.Add(new object[] { null, MFG计划, MFG实际, PMC计划, MFG计划1, DateTime.Now.AddDays(-drs).ToString("yyyy-MM-dd"), dt.Rows[i]["DeviceDesc"].ToString() });
            //                        DataFactory.Database().FindTableBySql(string.Format(@" insert into OA_每日设备闲置率 values('{0}','{1}','{2}','{3}','{4}','{5}','{6}')", Guid.NewGuid().ToString(), MFG计划, MFG实际, PMC计划, MFG计划1, DateTime.Now.AddDays(-drs).ToString("yyyy-MM-dd"), dt.Rows[i]["DeviceDesc"].ToString()));
            //                    }

            //                }

            //            } 
            #endregion

            string sql = string.Format(@"	select *,isnull( (select top 1   MFG实际 sl from OA_每日设备闲置率 b  where b.设备=a.设备 and b.日期>a.日期  order by  日期 asc),0) sj
			from OA_每日设备闲置率  a where 设备='{0}'  and 日期>='{1}' order by 日期 asc", sb, DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd"));
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(dt.ToJson());



        }
        public void SBBHSZ(string jm, string gdh)
        {
            string gcs = "";
            string cplx = string.Format(@"select * from PMC_WIP生产计划 where 工单号='{0}' order by 计划日期 desc", gdh);
            DataTable cpdt = DataFactory.Database().FindTableBySql(cplx);
            string gysql = string.Format(@"   select (select top 1 sbbh from [10.2.50.27].[MYOA].[dbo].[T_Me_Device] s  where s.device=a.device) sbbh,(select top 1 devicedesc from [10.2.50.27].[MYOA].[dbo].[T_Me_Device] s  where s.device=a.device) sbmc  ,
 * from [10.2.50.27].[MYOA].[dbo].T_Me_ProcessingData a where marks=1  and mecode='{0}' and gdh='{1}'  order by menum asc ", jm, gdh);
            DataTable gydt = DataFactory.Database().FindTableBySql(gysql);
            if (gydt.Rows.Count > 0)
            {
                for (int i = 0; i < gydt.Rows.Count; i++)
                {
                    if (cpdt.Rows[0]["产品类型"].ToString() == "SWA")
                    {
                        if (i == 0)
                        {
                            DataFactory.Database().FindTableBySql(string.Format(@"
insert into Base_量产订单设备GY values('5','','','10','1')
insert into Base_量产订单设备GY values('10','','','10','2')
insert into Base_量产订单设备GY values('20','','','10','3')
insert into Base_量产订单设备GY values('30','','','10','4')
insert into Base_量产订单设备GY values('40','','','10','5')
insert into Base_量产订单设备GY values('50','','','10','6')
insert into Base_量产订单设备GY values('60','','','10','7')
insert into Base_量产订单设备GY values('70','','','10','8')"));
                        }

                        switch (gydt.Rows[i]["MeNum"].ToString())
                        {
                            case "5":
                                gcs = "1";
                                break;
                            case "10":
                                gcs = "2";
                                break;
                            case "20":
                                gcs = "3";
                                break;
                            case "30":
                                gcs = "4";
                                break;
                            case "40":
                                gcs = "5";
                                break;
                            case "50":
                                gcs = "6";
                                break;
                            case "60":
                                gcs = "7";
                                break;
                            case "70":
                                gcs = "8";
                                break;
                            default:
                                gcs = "0";
                                break;
                        }
                    }
                    else
                    {
                        switch (gydt.Rows[i]["MeNum"].ToString())
                        {
                            case "5":
                                gcs = "1";
                                break;
                            case "10":
                                gcs = "2";
                                break;
                            case "20":
                                gcs = "3";
                                break;
                            case "30":
                                gcs = "4";
                                break;
                            case "40":
                                gcs = "5";
                                break;
                            case "50":
                                gcs = "6";
                                break;
                            case "60":
                                gcs = "7";
                                break;
                            default:

                                break;
                        }
                        if (i == 0)
                        {
                            DataFactory.Database().FindTableBySql(string.Format(@"
delete from Base_量产订单设备GY
insert into Base_量产订单设备GY values('5','','','10','1')
insert into Base_量产订单设备GY values('10','','','10','2')
insert into Base_量产订单设备GY values('20','','','10','3')
insert into Base_量产订单设备GY values('30','','','10','4')
insert into Base_量产订单设备GY values('40','','','10','5')
insert into Base_量产订单设备GY values('50','','','10','6')
insert into Base_量产订单设备GY values('60','','','10','7')
insert into Base_量产订单设备GY values('70','','','10','8')"));
                        }
                    }
                    if (gcs != "0")
                    {
                        DataFactory.Database().FindTableBySql(string.Format(@" update Base_量产订单设备GY set sbmc='{0}',sbbh='{1}',xzb='{3}' where gx ='{2}'", gydt.Rows[i]["sbmc"].ToString(), gydt.Rows[i]["sbbh"].ToString(), gydt.Rows[i]["MeNum"].ToString(), gcs));
                    }

                }
            }
        }

        public ActionResult HSXTGIndex()
        {
            return View();
        }
        public ActionResult SWAWIPSSJCIndexTo()
        {
            return View();
        }
        public ActionResult SWAWIPSSJCIndex()
        {
            return View();
        }

        public ActionResult HSGridPageJsonNew(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                DataTable ListData = OA_PMCSCPGbll.HSGetPMCData(keywords, ref jqgridparam);

                var JsonData = new
                {
                    total = jqgridparam.total,
                    page = jqgridparam.page,
                    records = jqgridparam.records,
                    //costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData,
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception)
            {
                return null;

            }

        }

        public ActionResult HSCSForm()
        {
            return View();
        }

        [LoginAuthorize]
        public ActionResult SetSgqk(string KeyValue)
        {
            string strJson = "";
            string tsql = string.Format(@"  delete from HS_系统子表  where lhmc in('','N/A')   select top 1 * from HS_系统主表 where id='{0}'", KeyValue);
            DataTable vdt = DataFactory.Database().FindTableBySql(tsql);
            List<HS_系统子表> lsg = DataFactory.Database().FindList<HS_系统子表>(" and bid='" + KeyValue + "' order by CONVERT(int, type) desc ");
            for (int i = 0; i < lsg.Count; i++)
            {
                if (lsg[i].type == "2")
                {
                    lsg[i].type = "夹具";
                }
                if (lsg[i].type == "3")
                {
                    lsg[i].type = "刀具";
                }
                if (lsg[i].type == "4")
                {
                    lsg[i].type = "检具";
                }
                if (lsg[i].type == "8")
                {
                    lsg[i].type = "原料";
                }
            }
            if (lsg.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);
        }
        public ActionResult SetFormDX(string KeyValue)
        {
            HS_系统子表 entity = DataFactory.Database().FindEntity<HS_系统子表>(KeyValue);
            return Content(entity.ToJson());
        }


        /// <summary>
        /// 提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public virtual ActionResult SubmitFormNew(List<HS_系统子表> entitySon, string KeyValue)
        {
            try
            {
                foreach (var item in entitySon)
                {
                    string sql = string.Format(@" update HS_系统子表 set xhbm='{0}' where bid='{1}' and lhmc='{2}' ", item.xhbm, KeyValue, item.lhmc);
                    DataFactory.Database().FindTableBySql(sql);
                }

                return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult DJSFIndex()
        {
            return View();
        }
        public ActionResult MFGMSCCZJT()
        {
            return View();
        }
        public ActionResult DHSFPageJsonNew(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                DataTable ListData = OA_PMCSCPGbll.SJSPMCData(keywords, ref jqgridparam);

                var JsonData = new
                {
                    total = jqgridparam.total,
                    page = jqgridparam.page,
                    records = jqgridparam.records,
                    //costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData,
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception)
            {
                return null;

            }

        }




    }
}