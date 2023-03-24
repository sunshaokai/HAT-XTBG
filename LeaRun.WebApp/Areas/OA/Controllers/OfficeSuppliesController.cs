


using LeaRun.Business;
using LeaRun.Business.OA;
using LeaRun.DataAccess;
using LeaRun.Entity.OA;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    public class OfficeSuppliesController : PublicController<OfficeSupplies>
    {
        OfficeSuppliesBll offbll = new OfficeSuppliesBll();
        public ActionResult OfIndex()
        {
            return View();
        }
        public ActionResult OfForm()
        {
            return View();
        }
        public ActionResult OfZGForm()
        {
            return View();
        }
        public ActionResult Isfrom()
        {
            return View();
        }
        public ActionResult ismxFrom()
        {
            return View();
        }
        public ActionResult FsGFrom()
        {
            return View();
        }
        /// <summary>
        /// 加载页面
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public ActionResult GridPageJsonNew(string keywords, string Year, string playear, JqGridParam jqgridparam)
         {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = offbll.OfficeOrdData(keywords, Year, playear, ref jqgridparam);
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
        /// 保存（暂存）
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="sub"></param>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        [LoginAuthorize]
        [ValidateInput(false)]
        public ActionResult SubmitFormNew(OfficeSupplies entity, List<OfficeContext> sub, string KeyValue)
        {
            
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            StringBuilder strSql = new StringBuilder();
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                OfficeSupplies Oldentity = null;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    string ssql = @"select ZGState from OfficeSupplies where id='" + KeyValue + "' ";
                    DataTable dtt = DataFactory.Database().FindTableBySql(ssql);
                    if (dtt.Rows[0]["ZGState"].ToString() == "1")
                    {
                        Message = "主管审批通过、禁止编辑！";
                        return Content(new JsonMessage { Success = true, Code = "1", Message = Message }.ToString());
                    }
                    if (dtt.Rows[0]["ZGState"].ToString() == "-1")
                    {
                        Message = "申请已提交、禁止编辑！";
                        return Content(new JsonMessage { Success = true, Code = "1", Message = Message }.ToString());
                    }
                    Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    entity.ZGState = "-2";
                    IsOk = database.Update(entity, isOpenTrans);
                    database.Delete("OfficeContext", "mainid", KeyValue, isOpenTrans);
                }
                else
                {
                    entity.Create();
                    entity.ZGState = "-2";
                    KeyValue = entity.id;
                    IsOk = database.Insert(entity, isOpenTrans);
                }
                if (strSql.Length != 0)
                {
                    database.ExecuteBySql(strSql, isOpenTrans);
                }
                if (sub != null)
                {
                    foreach (OfficeContext sg in sub)
                    {
                        sg.Create();
                        sg.mainid = KeyValue;
                        sg.idx = sub.IndexOf(sg);
                    }
                    database.Insert<OfficeContext>(sub, isOpenTrans);
                }
                database.Commit();
                this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                return Content(new JsonMessage { Success = true, Code = entity.id.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        /// <summary>
        /// 保存并提交
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="sub"></param>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        [LoginAuthorize]
        [ValidateInput(false)]
        public ActionResult SubmitFormSave(OfficeSupplies entity, List<OfficeContext> sub, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            StringBuilder strSql = new StringBuilder();
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                OfficeSupplies Oldentity = null;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    string ssql = @"select ZGState from OfficeSupplies where id='" + KeyValue + "' ";
                    DataTable dtt = DataFactory.Database().FindTableBySql(ssql);
                    if (dtt.Rows[0]["ZGState"].ToString() == "1")
                    {
                        Message = "主管审批通过、禁止编辑！";
                        return Content(new JsonMessage { Success = true, Code = "1", Message = Message }.ToString());
                    }
                    if (dtt.Rows[0]["ZGState"].ToString() == "-1")
                    {
                        Message = "申请已提交、禁止编辑！";
                        return Content(new JsonMessage { Success = true, Code = "1", Message = Message }.ToString());
                    }
                    Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    entity.ZGState = "-1";
                    IsOk = database.Update(entity, isOpenTrans);
                    database.Delete("OfficeContext", "mainid", KeyValue, isOpenTrans);
                }
                else
                {
                    entity.Create();
                    entity.ZGState = "-1";
                    KeyValue = entity.id;
                    IsOk = database.Insert(entity, isOpenTrans);
                }
                if (strSql.Length != 0)
                {
                    database.ExecuteBySql(strSql, isOpenTrans);
                }
                if (sub != null)
                {
                    foreach (OfficeContext sg in sub)
                    {
                        sg.Create();
                        sg.mainid = KeyValue;
                        sg.idx = sub.IndexOf(sg);
                    }
                    database.Insert<OfficeContext>(sub, isOpenTrans);
                }
                database.Commit();
                this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                string str = "select Email from Base_User  where  userid =(select Leader from Base_User where RealName ='" + entity.BGName + "')";
                DataTable dt = DataFactory.Database().FindTableBySql(str);
                string Email = "";
                if (dt.Rows[0].ToString()!="")
                {
                    Email = dt.Rows[0]["Email"].ToString();
                }
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { Email }, null, null, null,
              "【办公用品申请通知】", "Hi Team:<br/>&nbsp;&nbsp;&nbsp;您有一份办公用品申请信息已经送到您手上，请尽快处理<br/>&nbsp;&nbsp;&nbsp;流程名称：办公用品申请<br/>&nbsp;&nbsp;&nbsp;申请人：" + entity.BGName + "<br/>  " + "&nbsp;&nbsp;&nbsp;您可按此<a href='http://localhost:8083/OA/OfficeSupplies/OfZGForm?KeyValue=" + entity.id + "'>点击查看</a>");

                return Content(new JsonMessage { Success = true, Code = entity.id.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }


        public ActionResult SetSubForm(string KeyValue)
        {
            string strJson = "";
            List<OfficeContext> lsg = DataFactory.Database().FindList<OfficeContext>(" and mainid='" + KeyValue + "' order by idx asc");
            if (lsg.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);

        }

        public ActionResult OffDelete(OfficeSupplies entity, string KeyValue)
        {
            string Message = "删除失败!";
            try
            {
                string Codenum = "";
                StringBuilder sbe = new StringBuilder();
                sbe.Append(string.Format(@"select es.Id,es.BGrequestNo,es.BGTime,es.BGName,es.BGdemand,es.BGCostcenter,es.BGMonthlybudget,xt.ItemName,xt.Number,xt.Company,xt.Application 
                  from OfficeSupplies es  inner join OfficeContext xt on es.Id=xt.mainId
                  where es.Id='" + KeyValue + "'"));
                DataTable List = DataFactory.Database().FindTableBySql(sbe.ToString());
                if (DataHelper.IsExistRows(List))
                {
                    string ssql = @"select ZGState from OfficeSupplies where id='" + KeyValue + "' ";
                    DataTable dt = DataFactory.Database().FindTableBySql(ssql);
                    if (dt.Rows[0]["ZGState"].ToString() == "1")
                    {
                        Message = "主管审批通过、禁止删除！";
                        return Content(new JsonMessage { Success = true, Code = Codenum, Message = Message }.ToString());
                    }
                    StringBuilder sb = new StringBuilder();
                    sb.Append(string.Format(@" delete from OfficeSupplies where Id='{0}'", KeyValue));
                    string sql = "delete from OfficeContext where mainId='" + KeyValue + "'";
                    DataFactory.Database().FindCountBySql(sql);
                    int succesdate = DataFactory.Database().ExecuteBySql(sb);
                    if (succesdate > 0)
                    {
                        Codenum = "1";
                    }
                    Message = "删除成功!";
                }
                return Content(new JsonMessage { Success = true, Code = Codenum, Message = Message }.ToString());
            }
            catch (Exception ex)
            {

                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }

        public ActionResult GetCurrentInfo()
        {
            string bgNumMax = string.Format(@"select top(1) BGrequestNo from OfficeSupplies where BGrequestNo like '%{0}%' order by BGrequestNo desc", "BG" + DateTime.Now.ToString("yyMM"));
            DataTable dt = DataFactory.Database().FindTableBySql(bgNumMax);
            string bgNum = "BG0000000";
            if (dt != null && dt.Rows.Count > 0)
            {
                bgNum = dt.Rows[0][0].ToString().Substring(2, 7);
                bgNum = "BG" + (Convert.ToInt32(bgNum) + 1).ToString();
            }
            else
            {
                bgNum = "BG" + DateTime.Now.ToString("yyMM") + "000";
            }
            string sql = @"select amount from OA_CostAccount
where AorB = '预算' and YearMake =Year(GETDATE()) and MouthMake = Month(GETDATE()) and CodeLevelB = '5340' AND CostCenter = '" + ManageProvider.Provider.Current().DepartmentCode + "'";
            DataTable dtBgys = DataFactory.Database().FindTableBySql(sql);
            int ysje = 0;
            if (DataHelper.IsExistRows(dtBgys))
            {
                for (int i = 0; i < dtBgys.Rows.Count; i++)
                {
                    ysje += Convert.ToInt32(dtBgys.Rows[i][0].ToString());
                }
            }
            string isName = ManageProvider.Provider.Current().DepartmentCode;
            //成本中心总共花费
            int Num = 0;
            string strsql = @"select  Rsys from OfficeContext co 
                        inner join OfficeSupplies es on es.id = co.mainid
                           where  Rsys is not null and Rsys!=' ' and BGCostcenter = '" + isName + "'";
            DataTable dtt = DataFactory.Database().FindTableBySql(strsql);
            if (DataHelper.IsExistRows(dtt))
            {
                for (int i = 0; i < dtt.Rows.Count; i++)
                {
                    Num += Convert.ToInt32(dtt.Rows[i][0].ToString());
                }
            }
            ysje = ysje - Num;
            return Content(
                new
                {
                    SjId = bgNum,
                    bgys = ysje,
                    costCode = ManageProvider.Provider.Current().DepartmentCode,
                    userInfo = ManageProvider.Provider.Current()
                }.ToJson());
        }

        public ActionResult GetCurrentInfoNew(string KeyValue)
        {
            string bgNumMax = string.Format(@"select top(1) BGrequestNo from OfficeSupplies where BGrequestNo like '%{0}%' order by BGrequestNo desc", "BG" + DateTime.Now.ToString("yyMM"));
            DataTable dt = DataFactory.Database().FindTableBySql(bgNumMax);
            string bgNum = "BG0000000";
            if (dt != null && dt.Rows.Count > 0)
            {
                bgNum = dt.Rows[0][0].ToString().Substring(2, 7);
                bgNum = "BG" + (Convert.ToInt32(bgNum) + 1).ToString();
            }
            else
            {
                bgNum = "BG" + DateTime.Now.ToString("yyMM") + "000";
            }
            OfficeSupplies entity = DataFactory.Database().FindEntityByWhere<OfficeSupplies>(" and id='" + KeyValue + "'");

            string sql = @"select amount from OA_CostAccount
where AorB = '预算' and YearMake =Year(GETDATE()) and MouthMake = Month(GETDATE()) and CodeLevelB = '5340' AND CostCenter = '" + entity.BGCostcenter + "'";
            DataTable dtBgys = DataFactory.Database().FindTableBySql(sql);
            int ysje = 0;
            if (DataHelper.IsExistRows(dtBgys))
            {
                for (int i = 0; i < dtBgys.Rows.Count; i++)
                {
                    ysje += Convert.ToInt32(dtBgys.Rows[i][0].ToString());
                }
            }
            //成本中心总共花费
            int Num = 0;
            string strsql = @"select  Rsys from OfficeContext co 
                        inner join OfficeSupplies es on es.id = co.mainid
                           where  Rsys is not null and Rsys!=' ' and BGCostcenter = '" + entity.BGCostcenter + "'";
            DataTable dtt = DataFactory.Database().FindTableBySql(strsql);
            if (DataHelper.IsExistRows(dtt))
            {
                for (int i = 0; i < dtt.Rows.Count; i++)
                {
                    Num += Convert.ToInt32(dtt.Rows[i][0].ToString());
                }
            }
            ysje = ysje - Num;
            return Content(
                new
                {
                    SjId = bgNum,
                    bgys = ysje,
                    costCode = entity.BGCostcenter,
                    userInfo = entity
                }.ToJson());
        }

        public ActionResult GetPlayFrom(string KeyValue)
        {
            List<OfficeContext> List = new List<OfficeContext>();
            OfficeContext off = null;
            string sql = @"select * from OfficeContext where mainId='" + KeyValue + "'";
            DataTable dt = DataFactory.Database().FindTableBySql(sql);

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                off = new OfficeContext
                {
                    ItemName = dt.Rows[i]["ItemName"].ToString(),
                    Number = dt.Rows[i]["Number"].ToString(),
                    Company = dt.Rows[i]["Company"].ToString(),
                    Application = dt.Rows[i]["Application"].ToString(),
                    Rsys = dt.Rows[i]["Rsys"].ToString()

                };
                List.Add(off);

            }

            return Json(List);
        }
        /// <summary>
        /// 人事预算新增
        /// </summary>
        /// <returns></returns>
        public ActionResult GetRsSBind(string KeyValue, string RSyu)
        {
            string msg = "程序异常";
            string[] strArray = RSyu.Split(','); //字符串转数组
            StringBuilder sb = new StringBuilder();
            int rows = 0;
            for (int i = 0; i < strArray.Length; i++)
            {
                sb.Append(string.Format(@"update OfficeContext Set Rsys='" + strArray[i] + "' where mainid='" + KeyValue + "'  and idx='" + i + "'"));
                rows += DataFactory.Database().ExecuteBySql(sb);
            }
            if (rows > 0)
            {
                msg = "提交成功！";
            }
            else
            {
                msg = "提交失败！";
            }
            return Json(new { msg });
        }
        /// <summary>
        /// 主管核准
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <param name="State"></param>
        /// <param name="ZGbhyy"></param>
        /// <returns></returns>
        public ActionResult GetState(string KeyValue, string State, string ZGbhyy)
        {
            string msg = "程序异常！";
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format(@"update OfficeSupplies set ZGState = '" + State + "', ZGbhyy='" + ZGbhyy + "' where id='" + KeyValue + "'"));

            int row = DataFactory.Database().ExecuteBySql(sb);
            if (row > 0)
            {
                msg = "提交成功！";
            }
            else
            {
                msg = "提交失败！";
            }
            if (State=="1")
            {
                string sql = string.Format(@"select BGrequestNo from OfficeSupplies where id='{0}'",KeyValue);
                DataTable dt = DataFactory.Database().FindTableBySql(sql);
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" },null, new List<string> {  "kyle.sun@herm-archer.com" }, null,
              "【办公用品申请通知】", "Hi Team<br/>申请单号为："+ dt.Rows[0]["BGrequestNo"].ToString() + "的申请信息主管已审批通过！" + "<br>");
            }
            StringBuilder dss = new StringBuilder();
            dss.Append(string.Format(@"select * from OfficeSupplies where id='" + KeyValue + "' and ZGState ='1'"));
            DataTable rowss = DataFactory.Database().FindTableBySql(dss.ToString());
            if (rowss.Rows.Count > 0)
            {
                //把表单发送给人事
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "lingxian.shen@herm-archer.com" }, null, null, null,
              "【办公用品申请通知】", "Hi Team<br/>办公用品申请信息" + "<br><a href='http://localhost:8083/OA/OfficeSupplies/FsGFrom?KeyValue=" + KeyValue + "'>点击查看</a>");
            }
            else
            {
                string ssql = @"select ZGbhyy from OfficeSupplies where id='" + KeyValue + "' ";
                DataTable dtt = DataFactory.Database().FindTableBySql(ssql);
                string name = dtt.Rows[0]["ZGbhyy"].ToString();
                string trsql = @"select distinct  er.Email from OfficeSupplies  es
                                 inner join Base_User er on er.RealName=BGName
                                 where id='" + KeyValue + "'";
                DataTable ddtt = DataFactory.Database().FindTableBySql(trsql);
                string thisname = ddtt.Rows[0]["Email"].ToString();
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { thisname }, null, null, null,
            "【办公用品申请通知】", "Hi Team<br/>办公用品申请信息" + "<h2>你的申请信息被主管驳回、原因如下</h2><br/>" + name);
            }
            return Json(new { KeyValue, msg });
        }
        public ActionResult GetRsFr(string id)
        {
            string msg = "发送失败";
            if (!string.IsNullOrEmpty(id))
            {
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "lingxian.shen@herm-archer.com" }, null, null, null,
             "【办公用品申请通知】", "Hi Team<br/>办公用品申请信息" + "<br><a href='http://localhost:8083/OA/OfficeSupplies/FsGFrom?KeyValue=" + id + "'>点击查看</a>");
                msg = "发送成功";
            }
            return Json(new { msg });
        }

        public ActionResult GetOffFrom(string KeyValue)
        {
            List<OfficeSupplies> List = new List<OfficeSupplies>();
            string sql = @"select * from OfficeSupplies where id='" + KeyValue + "'";
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            OfficeSupplies Sup = new OfficeSupplies();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                Sup.BGrequestNo = dt.Rows[i]["BGrequestNo"].ToString();
                Sup.BGTime = dt.Rows[i]["BGTime"].ToString();
                Sup.BGName = dt.Rows[i]["BGName"].ToString();
                Sup.BGdemand = dt.Rows[i]["BGdemand"].ToString();
                Sup.BGCostcenter = dt.Rows[i]["BGCostcenter"].ToString();
                Sup.BGMonthlybudget = dt.Rows[i]["BGMonthlybudget"].ToString();
                Sup.ZGState = dt.Rows[i]["ZGState"].ToString();
                Sup.ZGbhyy = dt.Rows[i]["ZGbhyy"].ToString();
                List.Add(Sup);
            }
            return Json(List);
        }
        /// <summary>
        /// 导出Excel
        /// </summary>
        /// <param name="dateWork"></param>
        /// <param name="workNumber"></param>
        /// <param name="machinePlatform"></param>
        public void ExportExcel(string keywords, string dateWork, string playear)
        {
            string filename = "办公用品申请单"+DateTime.Now.ToShortDateString()+".xls";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            
            if (!string.IsNullOrEmpty(keywords))
                keywords = " and BGName='" + keywords + "'";
            if (!string.IsNullOrEmpty(dateWork))
                dateWork = " and BGTime>='" + dateWork + "'";
            if (!string.IsNullOrEmpty(dateWork))
                dateWork = " and BGTime<='" + playear + "'";
            string sql= string.Format(@"
select BGTime,BGName,BGdemand,BGCostcenter,ItemName, Number,Company,Application,ZGState from
                         OfficeSupplies es inner join OfficeContext xt on es.id = xt.mainid where 1=1 {0} {1} {2} order  by BGTime desc", keywords,dateWork,playear);
            //DataTable dt = DataFactory.Database("YZDB_LJQXTBGZS").FindTableBySql(sql);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[i]["ZGState"].ToString() == "1")
                {
                    string Isname = dt.Rows[i]["BGName"].ToString();
                    string IsCbzx= dt.Rows[i]["BGCostcenter"].ToString();
                    string ssql = "select RealName from Base_User  where  userid =(select Leader from Base_User where RealName ='"+Isname+"')";
                    DataTable dtt = DataFactory.Database().FindTableBySql(ssql);
                    dt.Rows[i]["ZGState"] = dtt.Rows[0]["RealName"].ToString();
                }
                else
                {
                    dt.Rows[i]["ZGState"] = "  ";
                }
            }
            di2.Add(new int[] { 4, 0 }, dt);
            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\GA01_办公用品申请单.xls");
            downFileNewPath = @"~\Resource\Document\douplay\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\douplay\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "办公用品申请单", null, di2);
            //filename = Server.UrlDecode("Proforma Invoice-" + fhEntity.FhDh + ".xls");//返回客户端文件名称
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }
    }

}
