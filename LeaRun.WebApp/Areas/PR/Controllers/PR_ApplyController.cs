using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System.Data;
using LeaRun.Repository;
using System.Text;

using System.Reflection;
using LeaRun.WebApp._01_Extension;
using System.IO;
using System.Diagnostics;
using HAWebMvc.DaoNAdo;

namespace LeaRun.WebApp.Areas.PR.Controllers
{
    public class CostAccountDto
    {
        public string Code { get; set; }
        public string FullName { get; set; }
    }
    public class PR_ApplyController : Controller
    {

        private PR_ApplyBll prApplyBll = new PR_ApplyBll();
        MFG_刀具登记Bll bll = new MFG_刀具登记Bll();

        #region View

        public ActionResult PurIndex()
        {
            return View();
        }

        public ActionResult FormOA()
        {
            return View();
        }

        public ActionResult LeaderIndex()
        {
            return View();
        }

        public ActionResult TransmitVal()
        {
            return View();
        }
        public ActionResult TaxRateForm()
        {
            return View();
        }

        public ActionResult PRPrint()
        {
            return View();
        }
        public ActionResult SupplierForm()
        {
            return View();
        }

        public ActionResult CEOIndex()
        {

            return View();
        }

        public ActionResult FinIndex()
        {
            return View();
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Form()
        {
            return View();
        }

        public ActionResult FormInquiry()
        {
            return View();
        }

        public ActionResult RFQFormInquiry()
        {
            return View();
        }
        public ActionResult SubjectForm()
        {
            return View();
        }
        public ActionResult LeadernewIndex()
        {
            return View();
        }

        [StorageLogin]
        public ActionResult IndexNew()
        {
            return View();
        }
        public ActionResult MSForm()
        {
            return View();
        }
        public ActionResult MSFormJQ()
        {
            return View();
        }
        public ActionResult BShow(string id, string prnumber, string deptapply, string partdesc, string requirenum, string unit, string date, string submitdate)
        {
            string sql = string.Format(@"select * from Base_przt where bid='{0}'", id);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count == 0)
            {
                Base_PRZT entiy = new Base_PRZT();
                entiy.id = Guid.NewGuid().ToString();
                entiy.bid = id;
                entiy.prh = prnumber;
                entiy.jylr = partdesc;
                entiy.sqbm = deptapply;
                entiy.sl = requirenum;
                entiy.dw = unit;
                entiy.pzrq = date;
                entiy.yqwcrq = submitdate;
                DataFactory.Database().Insert(entiy);
                return Content(new JsonMessage { Success = false, Code = "1", Message = "更新成功!" }.ToString());
            }
            return Content(new JsonMessage { Success = false, Code = "-1", Message = "更新失败! 数据已存在" }.ToString());
        }


        public ActionResult RFQBShow(string id)
        {
            string fdsql = string.Format(@"select * from  PR_ApplyMaster where id='{0}'", id);
            DataTable fddt = DataFactory.Database().FindTableBySql(fdsql);
            if (fddt.Rows.Count > 0)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "同步失败，该报价申请已经同步、请勿重复操作!" }.ToString());
            }
            string sjsql = string.Format(@"select count(*) qsl,(select count(*) from  RFQ_ApplyItemInquiry a where a.ParentID=b.ID  ) hsl
from RFQ_ApplyItem b where  ParentID='{0}' group by ID ", id);
            DataTable sjdt = DataFactory.Database().FindTableBySql(sjsql);
            if (sjdt.Rows.Count > 0)
            {
                if (sjdt.Rows[0]["qsl"].ToString() != sjdt.Rows[0]["hsl"].ToString())
                {
                    return Content(new JsonMessage { Success = false, Code = "-1", Message = "同步失败，请将询价信息都新增完、在生成PR!" }.ToString());
                }
            }

            string sql = string.Format(@"select * from RFQ_ApplyItem where parentid='{0}'", id);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["Progress"].ToString() == "3")
                {
                    RFQ_ApplyMaster master = DataFactory.Database().FindEntity<RFQ_ApplyMaster>(id);

                    string esql = string.Format(@"select * from RFQ_ApplyItem where ParentID='{0}' ", id);
                    DataTable edt = DataFactory.Database().FindTableBySql(esql);
                    if (edt.Rows.Count > 0)
                    {
                        for (int i = 0; i < edt.Rows.Count; i++)
                        {
                            if (edt.Rows[i]["最低单价"].ToString() == "")
                            {
                                return Content(new JsonMessage { Success = false, Code = "-1", Message = "同步失败，请将RFQ编辑全部完善、在进行生成PR操作!" }.ToString());
                            }
                        }

                        for (int i = 0; i < edt.Rows.Count; i++)
                        {

                            string usql = string.Format(@" select (select Email from Base_User where UserId =(	select top 1 Leader from Base_User where RealName=PersonApply)) zgemal,(  select Email from Base_User where RealName=PersonApply)Email,b.id,RFQNumber,PO,Partdesc,PersonApply,Requirenum,unit,boolstate,ceotime,submitdate yqwc,预计完成日期,实际完成日期,最低单价,最短交期,质保期,要求完成日期 from RFQ_ApplyItem a 
inner join RFQ_ApplyMaster b on a.parentid=b.id  where 1=1  and a.ID='{0}'", edt.Rows[i]["id"].ToString());
                            DataTable RFdt = DataFactory.Database().FindTableBySql(usql);
                            StringBuilder sb = new StringBuilder();
                            sb.Append("<table border=\"1\">");
                            sb.Append("<tr><td>报价编号</td><td>描述</td><td>预计完成</td><td>最低单价</td><td>最短交期</td><td>质保期</td></tr>");
                            sb.Append("<tr>");
                            sb.AppendFormat("<td>{0}</td>", RFdt.Rows[0]["RFQNumber"].ToString());
                            sb.AppendFormat("<td>{0}</td>", RFdt.Rows[0]["Partdesc"].ToString());
                            sb.AppendFormat("<td>{0}</td>", RFdt.Rows[0]["预计完成日期"].ToString());
                            //sb.AppendFormat("<td>{0}</td>", RFdt.Rows[0]["实际完成日期"].ToString());
                            sb.AppendFormat("<td>{0}</td>", RFdt.Rows[0]["最低单价"].ToString());
                            sb.AppendFormat("<td>{0}</td>", RFdt.Rows[0]["最短交期"].ToString());
                            sb.AppendFormat("<td>{0}</td>", RFdt.Rows[0]["质保期"].ToString());
                            sb.Append("</tr>");
                            sb.Append("</table>");
                            // if (RFdt.Rows[0]["实际完成日期"].ToString() != "")
                            // {
                            if (RFdt.Rows[0]["boolstate"].ToString() == "M件")
                            {
                                if (RFdt.Rows[0]["zgemal"].ToString() == "Peter.Tang@herm-archer.com")
                                {
                                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { RFdt.Rows[0]["Email"].ToString() }, new List<string> { "Peter.Tang@herm-archer.com","Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, "报价申请单已完成", "您的报价申请单(" + RFdt.Rows[0]["RFQNumber"].ToString() + ")已审核完毕" + sb.ToString());
                                }
                                else
                                {
                                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { RFdt.Rows[0]["Email"].ToString() }, new List<string> { "Peter.Tang@herm-archer.com","Liufu.Pan@herm-archer.com", RFdt.Rows[0]["zgemal"].ToString() }, new List<string> {  "kyle.sun@herm-archer.com" }, null, "报价申请单已完成", "您的报价申请单(" + RFdt.Rows[0]["RFQNumber"].ToString() + ")已审核完毕" + sb.ToString());
                                }

                            }
                            else
                            {
                                if (RFdt.Rows[0]["zgemal"].ToString() == "Peter.Tang@herm-archer.com")
                                {
                                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { RFdt.Rows[0]["Email"].ToString() }, new List<string> { "Peter.Tang@herm-archer.com", "Jeff.Pan@herm-archer.com" }, new List<string> {  "kyle.sun@herm-archer.com" }, null, "报价申请单已完成", "您的报价申请单(" + RFdt.Rows[0]["RFQNumber"].ToString() + ")已审核完毕" + sb.ToString());
                                }
                                else
                                {
                                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { RFdt.Rows[0]["Email"].ToString() }, new List<string> { "Peter.Tang@herm-archer.com", "Jeff.Pan@herm-archer.com", RFdt.Rows[0]["zgemal"].ToString() }, new List<string> {  "kyle.sun@herm-archer.com" }, null, "报价申请单已完成", "您的报价申请单(" + RFdt.Rows[0]["RFQNumber"].ToString() + ")已审核完毕" + sb.ToString());

                                }
                            }

                            //   }
                        }

                    }


                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        PR_ApplyItem it = new PR_ApplyItem();
                        it.ID = dt.Rows[i]["ID"].ToString();
                        it.ParentID = dt.Rows[i]["ParentID"].ToString();
                        it.PartNum = dt.Rows[i]["PartNum"].ToString();
                        it.PartDesc = dt.Rows[i]["PartDesc"].ToString();
                        it.RequireNum = dt.Rows[i]["RequireNum"].ToString();
                        it.Unit = dt.Rows[i]["Unit"].ToString();
                        it.SubmitDate = dt.Rows[i]["SubmitDate"].ToString();
                        it.ForDept = dt.Rows[i]["ForDept"].ToString();
                        it.CostCenter = dt.Rows[i]["CostCenter"].ToString();
                        it.CheckSubject = dt.Rows[i]["CheckSubject"].ToString();
                        it.SubjectNum = dt.Rows[i]["SubjectNum"].ToString();
                        it.ProjectNum = dt.Rows[i]["ProjectNum"].ToString();
                        it.Note = dt.Rows[i]["Note"].ToString();
                        it.IsSelected = Convert.ToInt32(dt.Rows[i]["IsSelected"]);
                        it.Consequence = dt.Rows[i]["Consequence"].ToString();
                        it.ReasonApply = dt.Rows[i]["ReasonApply"].ToString();
                        it.CostCode = dt.Rows[i]["CostCode"].ToString();
                        it.Progress = 3;
                        it.boolstate = dt.Rows[i]["boolstate"].ToString();
                        DataFactory.Database().FindTableBySql(string.Format(@" delete from PR_ApplyItem where id='{0}'", it.ID));
                        DataFactory.Database().Insert(it);
                        string rysql = string.Format(@"select * from RFQ_ApplyItemInquiry where parentid='{0}'", dt.Rows[i]["ID"].ToString());
                        DataTable rydt = DataFactory.Database().FindTableBySql(rysql);
                        if (rydt.Rows.Count > 0)
                        {
                            for (int k = 0; k < rydt.Rows.Count; k++)
                            {
                                PR_ApplyItemInquiry sit = new PR_ApplyItemInquiry();
                                sit.ID = rydt.Rows[k]["ID"].ToString();
                                sit.ParentID = rydt.Rows[k]["ParentID"].ToString();
                                sit.Supp = rydt.Rows[k]["Supp"].ToString();
                                sit.OrdNum = rydt.Rows[k]["OrdNum"].ToString();
                                sit.Unit = rydt.Rows[k]["Unit"].ToString();
                                sit.UnitPrice = rydt.Rows[k]["UnitPrice"].ToString();
                                sit.SumOfPrice = rydt.Rows[k]["SumOfPrice"].ToString();
                                sit.TaxRate = rydt.Rows[k]["TaxRate"].ToString();
                                sit.Taxes = rydt.Rows[k]["Taxes"].ToString();
                                sit.Total = rydt.Rows[k]["Total"].ToString();
                                sit.Payment = rydt.Rows[k]["Payment"].ToString();
                                sit.Attachment = rydt.Rows[k]["Attachment"].ToString();
                                sit.IsBest = Convert.ToInt32(rydt.Rows[k]["IsBest"]);
                                DataFactory.Database().FindTableBySql(string.Format(@" delete from RFQ_ApplyItemInquiry where id='{0}'", sit.ID));
                                DataFactory.Database().Insert(sit);
                            }
                        }
                    }


                    PR_ApplyMaster prma = new PR_ApplyMaster();
                    prma.ID = master.ID;
                    prma.DeptApply = master.DeptApply;
                    prma.PersonApply = master.PersonApply;
                    prma.PersonApplyID = master.PersonApplyID;
                    prma.Buyer = master.Buyer;
                    prma.CategoryApply = master.CategoryApply;
                    prma.Date = master.Date;
                    prma.CostCenter = master.CostCenter;
                    prma.Progress = master.Progress;
                    prma.LastDisagreeNode = master.LastDisagreeNode;
                    prma.Closepr = master.Closepr;
                    prma.PO = master.PO;
                    string prNumMax = string.Format(@"select top(1) PRNumber from PR_ApplyMaster where PRNumber like '%{0}%' order by PRNumber desc", "PR" + DateTime.Now.ToString("yyMM"));
                    DataTable dts = DataFactory.Database().FindTableBySql(prNumMax);
                    string prNum = "PR0000000";
                    if (dts != null && dts.Rows.Count > 0)
                    {
                        prNum = dts.Rows[0][0].ToString().Substring(2, 7);
                        prNum = "PR" + (Convert.ToInt32(prNum) + 1).ToString();
                    }
                    else
                    {
                        prNum = "PR" + DateTime.Now.ToString("yyMM") + "000";
                    }
                    prma.PRNumber = prNum;
                    DataFactory.Database().FindTableBySql(string.Format(@" delete from PR_ApplyMaster where id='{0}'", prma.ID));
                    DataFactory.Database().Insert(prma);



                    RFQPurSubmit(prma.ID);
                    return Content(new JsonMessage { Success = true, Code = "1", Message = "同步成功!" }.ToString());

                }
                else
                {
                    return Content(new JsonMessage { Success = false, Code = "-1", Message = "同步失败，请等待审核完成在同步!" }.ToString());
                }

            }


            //RFQ_ApplyItem item = DataFactory.Database().FindEntity<RFQ_ApplyItem>(id);



            return Content(new JsonMessage { Success = false, Code = "-1", Message = "更新失败! 数据已存在" }.ToString());
        }

        public ActionResult FRQToFrom()
        {
            return View();
        }

        public ActionResult SetFormTo(string KeyValue)
        {
            Base_PRZT entity = DataFactory.Database().FindEntity<Base_PRZT>(KeyValue);
            return Content(entity.ToJson());
        }
        public ActionResult GridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetPageListTo(keywords, ref jqgridparam);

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
        public ActionResult GridPageListJsonTos(string keywords, string PR, string clpr, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetPageListTos(keywords, PR, clpr, ref jqgridparam);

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
        public ActionResult MPRIndex()
        {
            return View();
        }
       
        public ActionResult MPRIndexS()
        {
            return View();
        }
        public virtual ActionResult SubmitFormTo(Base_PRZT entity, string KeyValue)
        {
            try
            {
                int IsOk = 1;
                string Message = "编辑成功!";

                if (entity.sjwcrq != "" && entity.sjwcrq != null && entity.sjwcrq != "&nbsp;")
                {
                    if (entity.zsl != "" && entity.zsl != "&nbsp;")
                    {
                        if (entity.bhgsl != "" && entity.bhgsl != "&nbsp;")
                        {
                            entity.zsl = (Convert.ToInt32(entity.sl) - Convert.ToInt32(entity.bhgsl)).ToString();
                        }

                    }
                    string sqfs = string.Format(@"  select Email,(select Email from Base_User where UserId=a.Leader  and State in('正式','试用期'))zgemail from Base_User a where RealName=(select personapply  from PR_ApplyMaster where PRNumber='{0}')  and State in('正式','试用期')", entity.prh);
                    DataTable dt = DataFactory.Database().FindTableBySql(sqfs);
                    if (dt.Rows.Count > 0)
                    {
                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { dt.Rows[0]["Email"].ToString() == "" ? "kyle.sun@herm-archer.com" : dt.Rows[0]["Email"].ToString(), dt.Rows[0]["zgemail"].ToString() == "" ? "kyle.sun@herm-archer.com" : dt.Rows[0]["zgemail"].ToString() }, new List<string> { "Peter.Tang@herm-archer.com" }, null, null, "PR到货通知(" + entity.prh + ")", "HI Team,<br/>PR号为：" + entity.prh + "已完成。<br/>简要内容：" + entity.jylr + "<br/>实际完成日期：" + entity.sjwcrq);

                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "yi.yang@herm-archer.com", "bing.xie@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com","Jeff.Pan@herm-archer.com","Liufu.Pan@herm-archer.com" }, null, null, "PR到货通知(QA检查)(" + entity.prh + ")", "HI Team,<br/>请QA根据以下信息进行收货检测。检查完后,进去系统进行编辑。<br/>信息：<br/>PR号为：" + entity.prh + "（可在系统内查出。地址：<a href='http://localhost:8083/PR/PR_Apply/MPRIndex'>点击进入</a>）已完成。<br/>简要内容：" + entity.jylr + "<br/>实际完成日期：" + entity.sjwcrq);
                    }
                    string prn = string.Format(@"  select Email from Base_User where Code =(  select  top 1 Remark from Base_DataDictionaryDetail  where DataDictionaryId='e4167fca-58ee-4b7f-b011-891ea8d056a1'
  and FullName=( select ForDept from PR_ApplyItem   where ParentID =(select bid from Base_PRZT where id='{0}') and PartDesc=(  select jylr from Base_PRZT where id='{0}' )))", KeyValue);
                    DataTable fd = DataFactory.Database().FindTableBySql(prn);
                    string ecemail = "kyle.sun@herm-archer.com";
                    if (fd.Rows.Count > 0)
                    {
                        ecemail = fd.Rows[0]["Email"].ToString();
                    }
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { dt.Rows[0]["Email"].ToString() }, null, new List<string> { "kyle.sun@herm-archer.com" }, null, "PR日报确认通知(" + DateTime.Now.ToString("yyMMdd") + ")", "HI Team,<br/>PR号为：" + entity.prh + "已完成。<br/>简要内容：" + entity.jylr + "<br/>实际完成日期：" + entity.sjwcrq + "<br/>是否收到:<a href='http://localhost:8083/PR/PR_Apply/QRPRSH?KeyValue=" + KeyValue + "&state=" + "是" + "'>是</a>&nbsp;&nbsp;&nbsp;&nbsp;<a href='http://localhost:8083/PR/PR_Apply/QRPRSH?KeyValue=" + KeyValue + "&state=" + "否" + "'>否</a>");
                }
                string sqls = string.Format(@"update Base_przt set yjwcrq='{0}',mqzt='{1}',sjwcrq='{2}',zrt='{3}',zsl='{4}',prcon='{6}',workorder='{7}',pos='{8}',yqwcrq='{9}',bhgsl='{10}',sysl='{11}' where id='{5}'", entity.yjwcrq, entity.mqzt, entity.sjwcrq, entity.zrt, entity.zsl, KeyValue, entity.prcon, entity.workorder, entity.pos, entity.yqwcrq, entity.bhgsl, entity.sysl);
                DataFactory.Database().FindTableBySql(sqls);



                string rsql = string.Format(@" select * from Base_PRZT where mqzt='完' and  zrt ='是' and  workorder<>'' and workorder <>'&nbsp;' and prcon<>'是' and ( statea<>'是' or statea is null) and zsl=sl and id='{0}'", KeyValue);
                DataTable sdt = DataFactory.Database().FindTableBySql(rsql);
                if (sdt.Rows.Count > 0)
                {
                    for (int i = 0; i < sdt.Rows.Count; i++)
                    {
                        string sqfs = string.Format(@"  select Email,(select Email from Base_User where UserId=a.Leader  and State in('正式','试用期'))zgemail from Base_User a where RealName=(select personapply  from PR_ApplyMaster where PRNumber='{0}')  and State in('正式','试用期')", sdt.Rows[i]["prh"].ToString());
                        DataTable dt = DataFactory.Database().FindTableBySql(sqfs);

                        string ert = string.Format(@" select * from PR_确认收货表 where id='{0}'", sdt.Rows[i]["id"].ToString());
                        DataTable PRdt = DataFactory.Database().FindTableBySql(ert);
                        if (PRdt.Rows.Count == 0)
                        {
                            string updapr = string.Format(@"insert into PR_确认收货表 values('{0}','{1}','{2}','{3}')", sdt.Rows[i]["id"].ToString(), "1", DateTime.Now.ToString(), DateTime.Now.ToString());
                            DataFactory.Database().FindTableBySql(updapr);
                        }
                        else
                        {
                            int num = Convert.ToInt32(PRdt.Rows[0]["num"]) + 1;
                            string updapr = string.Format(@"update PR_确认收货表 set  num='{0}',updatetime='{1}'  where id='{2}'", num.ToString(), DateTime.Now.ToString(), sdt.Rows[i]["id"].ToString());
                            DataFactory.Database().FindTableBySql(updapr);
                        }
                        string prsql = string.Format(@" select * from PR_确认收货表 where id='{0}'", sdt.Rows[i]["id"].ToString());
                        DataTable stds = DataFactory.Database().FindTableBySql(prsql);
                        List<string> emsl = new List<string>();
                        emsl.Add("Peter.Tang@herm-archer.com");
                        if (dt.Rows[0]["zgemail"].ToString() != "" && dt.Rows[0]["zgemail"].ToString() != "Peter.Tang@herm-archer.com")
                        {
                            emsl.Add(dt.Rows[0]["zgemail"].ToString());
                        }
                        if (stds.Rows[0]["num"].ToString() == "1")
                        {
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { dt.Rows[0]["Email"].ToString() }, emsl, null, null, "PR日报到货确认通知(" + sdt.Rows[i]["prh"].ToString() + ")", "HI Team,<br/>请注意，你有12个工作小时（working hours） 来作答。逾时，必须付罚款50元。<br/>PR号为：" + sdt.Rows[i]["prh"].ToString() + "已完成。<br/>简要内容：" + sdt.Rows[i]["jylr"].ToString() + "<br/>实际完成日期：" + sdt.Rows[i]["sjwcrq"].ToString() + "<br/>是否收到:<a href='http://localhost:8083/PR/PR_Apply/QRPRSH?KeyValue=" + sdt.Rows[i]["id"].ToString() + "&state=" + "是" + "'>是</a>&nbsp;&nbsp;&nbsp;&nbsp;<a href='http://localhost:8083/PR/PR_Apply/QRPRSH?KeyValue=" + sdt.Rows[i]["id"].ToString() + "&state=" + "否" + "'>否</a>&nbsp;&nbsp;&nbsp;&nbsp;<a href='http://localhost:8083/PR/PR_Apply/THYMForm?KeyValue=" + sdt.Rows[i]["id"].ToString() + "&state=" + "退" + "'>点击进入退回页面</a>");

                        }
                        else if (stds.Rows[0]["num"].ToString() == "2")
                        {
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { dt.Rows[0]["Email"].ToString() }, emsl, null, null, "PR日报到货确认通知(" + sdt.Rows[i]["prh"].ToString() + ")", "HI Team,<br/>请注意，你有8个工作小时（working hours） 来作答。逾时，必须付罚款50元。<br/>PR号为：" + sdt.Rows[i]["prh"].ToString() + "已完成。<br/>简要内容：" + sdt.Rows[i]["jylr"].ToString() + "<br/>实际完成日期：" + sdt.Rows[i]["sjwcrq"].ToString() + "<br/>是否收到:<a href='http://localhost:8083/PR/PR_Apply/QRPRSH?KeyValue=" + sdt.Rows[i]["id"].ToString() + "&state=" + "是" + "'>是</a>&nbsp;&nbsp;&nbsp;&nbsp;<a href='http://localhost:8083/PR/PR_Apply/QRPRSH?KeyValue=" + sdt.Rows[i]["id"].ToString() + "&state=" + "否" + "'>否</a>&nbsp;&nbsp;&nbsp;&nbsp;<a href='http://localhost:8083/PR/PR_Apply/THYMForm?KeyValue=" + sdt.Rows[i]["id"].ToString() + "&state=" + "退" + "'>点击进入退回页面</a>");
                        }
                        else if (stds.Rows[0]["num"].ToString() == "3")
                        {
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { dt.Rows[0]["Email"].ToString() }, emsl, null, null, "PR日报到货确认通知(" + sdt.Rows[i]["prh"].ToString() + ")", "HI Team,<br/>请注意，你有4个工作小时（working hours） 来作答。逾时，必须付罚款50元。<br/>PR号为：" + sdt.Rows[i]["prh"].ToString() + "已完成。<br/>简要内容：" + sdt.Rows[i]["jylr"].ToString() + "<br/>实际完成日期：" + sdt.Rows[i]["sjwcrq"].ToString() + "<br/>是否收到:<a href='http://localhost:8083/PR/PR_Apply/QRPRSH?KeyValue=" + sdt.Rows[i]["id"].ToString() + "&state=" + "是" + "'>是</a>&nbsp;&nbsp;&nbsp;&nbsp;<a href='http://localhost:8083/PR/PR_Apply/QRPRSH?KeyValue=" + sdt.Rows[i]["id"].ToString() + "&state=" + "否" + "'>否</a>&nbsp;&nbsp;&nbsp;&nbsp;<a href='http://localhost:8083/PR/PR_Apply/THYMForm?KeyValue=" + sdt.Rows[i]["id"].ToString() + "&state=" + "退" + "'>点击进入退回页面</a>");
                        }
                        else if (stds.Rows[0]["num"].ToString() == "4")
                        {
                            emsl.Add("lingxian.shen@herm-archer.com");
                            emsl.Add("Juana.Xu@herm-archer.com");
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { dt.Rows[0]["Email"].ToString() }, emsl, null, null, "PR日报到货确认通知(" + sdt.Rows[i]["prh"].ToString() + ")", "HI Team,<br/>请注意，你已逾时，必须付罚款50元。<br/>PR号为：" + sdt.Rows[i]["prh"].ToString() + "已完成。<br/>简要内容：" + sdt.Rows[i]["jylr"].ToString() + "<br/>实际完成日期：" + sdt.Rows[i]["sjwcrq"].ToString() + "<br/>是否收到:<a href='http://localhost:8083/PR/PR_Apply/QRPRSH?KeyValue=" + sdt.Rows[i]["id"].ToString() + "&state=" + "是" + "'>是</a>&nbsp;&nbsp;&nbsp;&nbsp;<a href='http://localhost:8083/PR/PR_Apply/QRPRSH?KeyValue=" + sdt.Rows[i]["id"].ToString() + "&state=" + "否" + "'>否</a>&nbsp;&nbsp;&nbsp;&nbsp;<a href='http://localhost:8083/PR/PR_Apply/THYMForm?KeyValue=" + sdt.Rows[i]["id"].ToString() + "&state=" + "退" + "'>点击进入退回页面</a>");
                        }
                        else
                        {
                            emsl.Add("lingxian.shen@herm-archer.com");
                            emsl.Add("Juana.Xu@herm-archer.com");
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { dt.Rows[0]["Email"].ToString() }, emsl, null, null, "PR日报到货确认通知(" + sdt.Rows[i]["prh"].ToString() + ")", "HI Team,<br/>请注意，你已逾时，必须付罚款50元。<br/>PR号为：" + sdt.Rows[i]["prh"].ToString() + "已完成。<br/>简要内容：" + sdt.Rows[i]["jylr"].ToString() + "<br/>实际完成日期：" + sdt.Rows[i]["sjwcrq"].ToString() + "<br/>是否收到:<a href='http://localhost:8083/PR/PR_Apply/QRPRSH?KeyValue=" + sdt.Rows[i]["id"].ToString() + "&state=" + "是" + "'>是</a>&nbsp;&nbsp;&nbsp;&nbsp;<a href='http://localhost:8083/PR/PR_Apply/QRPRSH?KeyValue=" + sdt.Rows[i]["id"].ToString() + "&state=" + "否" + "'>否</a>&nbsp;&nbsp;&nbsp;&nbsp;<a href='http://localhost:8083/PR/PR_Apply/THYMForm?KeyValue=" + sdt.Rows[i]["id"].ToString() + "&state=" + "退" + "'>点击进入退回页面</a>");
                        }
                    }
                }

                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception )
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" }.ToString());
            }
        }

        public ActionResult THYMForm()
        {
            return View();
        }

        public ActionResult NHBind(string KeyValue, string ZGbhyy)
        {
            string sqls = string.Format(@" select * from PR_确认收货表  where id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sqls);
            if (dt.Rows.Count == 0)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "请勿重复提交!" }.ToString());
            }
            string sql = string.Format(@" delete from  PR_确认收货表 where id='{0}'", KeyValue);
            DataFactory.Database().FindTableBySql(sql);

            string zsql = string.Format(@" select *,(select top 1 PersonApply from PR_ApplyMaster where PRNumber=prh) sqr  from Base_PRZT where id='{0}'", KeyValue);
            DataTable zdt = DataFactory.Database().FindTableBySql(zsql);
            string sqfs = string.Format(@"  select Email,(select Email from Base_User where UserId=a.Leader  and State in('正式','试用期'))zgemail from Base_User a where RealName=(select personapply  from PR_ApplyMaster where PRNumber='{0}')  and State in('正式','试用期')", zdt.Rows[0]["prh"].ToString());
            DataTable sdt = DataFactory.Database().FindTableBySql(sqfs);
            //修改状态
            string upsql = string.Format(@" update set Base_PRZT zsl='0' where id='{0}'", KeyValue);
            DataFactory.Database().FindTableBySql(upsql);
            List<string> emsl = new List<string>();
            emsl.Add("Peter.Tang@herm-archer.com");
            if (sdt.Rows[0]["zgemail"].ToString() != "" && sdt.Rows[0]["zgemail"].ToString() != "Peter.Tang@herm-archer.com")
            {
                emsl.Add(sdt.Rows[0]["zgemail"].ToString());
            }
            emsl.Add(sdt.Rows[0]["Email"].ToString());

         
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "yi.yang@herm-archer.com", "bing.xie@herm-archer.com" }, emsl, new List<string> { "kyle.sun@herm-archer.com" }, null, "PR驳回通知(" + zdt.Rows[0]["prh"].ToString() + ")", "HI Team,<br/>当前PR以被申请人退回。<br/>PR号为：" + zdt.Rows[0]["prh"].ToString() + "。<br/>简要内容：" + zdt.Rows[0]["jylr"].ToString() + "。<br/>驳回人:" + zdt.Rows[0]["sqr"].ToString() + "。<br/>退回原因:" + ZGbhyy + "。");
            return Content(new JsonMessage { Success = true, Code = "1", Message = "提交成功!" }.ToString());
        }

        public virtual ActionResult SSubmitFormTo(Base_PRZT entity, string KeyValue)
        {
            try
            {
                int IsOk = 1;
                string Message = "编辑成功!";

                string sqls = string.Format(@"update Base_przt set yjwcrq='{0}',mqzt='{1}',sjwcrq='{2}',zrt='{3}',zsl='{4}',prcon='{6}',workorder='{7}',pos='{8}',yqwcrq='{9}',bhgsl='{10}',sysl='{11}' where id='{5}'", entity.yjwcrq, entity.mqzt, entity.sjwcrq, entity.zrt, entity.zsl, KeyValue, entity.prcon, entity.workorder, entity.pos, entity.yqwcrq, entity.bhgsl, entity.sysl);
                DataFactory.Database().FindTableBySql(sqls);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception )
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" }.ToString());
            }
        }
        public void RFQYQTX(string id, string times)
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
                        background-color:yellow;";
            string tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";

            string sql = string.Format(@"select  b.Date,(select Email from Base_User where RealName=PersonApply) email,(select Email from Base_User where UserId=(select Leader from Base_User where RealName=PersonApply) ) zgemail,b.id,RFQNumber,PO,Partdesc,PersonApply,Requirenum,unit,boolstate,ceotime,submitdate,预计完成日期,实际完成日期,最低单价,最短交期,质保期 from RFQ_ApplyItem a 
inner join RFQ_ApplyMaster b on a.parentid=b.id  where b.ID not in (select id from PR_ApplyMaster)  and a.id='{0}'", id);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {
                List<string> emaladd = new List<string>();
                StringBuilder sb = new StringBuilder();
                sb.Append("<tr>");
                sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
                sb.Append("<tr>");
                sb.Append("<th style='" + thStyle + "'>报价编号</th>");
                sb.Append("<th style='" + thStyle + "'>简要内容</th>");
                sb.Append("<th style='" + thStyle + "'>申请人</th>");
                //sb.Append("<th style='" + thStyle + "'>数量</th>");
                //sb.Append("<th style='" + thStyle + "'>M/P</th>");
                //sb.Append("<th style='" + thStyle + "'>申请日期</th>");
                //sb.Append("<th style='" + thStyle + "'>CEO批准日期</th>");
                //sb.Append("<th style='" + thStyle + "'>要求完成日期</th>");
                sb.Append("<th style='" + thStyle + "'>预计完成日期</th>");
                sb.Append("<th style='" + thStyle + "'>修改后预计完成日期</th>");
                sb.Append("</tr>");
                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["RFQNumber"].ToString() + "</td>");
                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["Partdesc"].ToString() + "</td>");
                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["PersonApply"].ToString() + "</td>");
                //sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["Requirenum"].ToString() + "</td>");
                //sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["boolstate"].ToString() + "</td>");
                //sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[0]["date"]).ToString("yyyy-MM-dd") + "</td>");
                //sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["ceotime"].ToString() + "</td>");
                //sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["submitdate"].ToString() + "</td>");
                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["预计完成日期"].ToString() + "</td>");
                sb.Append("<td style='" + tdStyle + "'>" + times + "</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                emaladd.Add("Peter.Tang@herm-archer.com");
                if (dt.Rows[0]["zgemail"].ToString() != "Peter.Tang@herm-archer.com")
                {
                    emaladd.Add(dt.Rows[0]["zgemail"].ToString());
                }
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { dt.Rows[0]["email"].ToString() }, new List<string> { "Peter.Tang@herm-archer.com" }, null, null, "报价申请预计完成日期修改通知（" + dt.Rows[0]["RFQNumber"].ToString() + "）", "Hi Team,  请查看<br/>" + sb.ToString());
            }


        }

        public virtual ActionResult RFQSubmitFormTo(RFQ_ApplyItem entity, string KeyValue)
        {
            try
            {
                int IsOk = 1;
                string Message = "编辑成功!";
                if (entity.实际完成日期 == "&nbsp;")
                {
                    entity.实际完成日期 = null;
                }
                if (entity.要求完成日期 == "&nbsp;")
                {
                    entity.要求完成日期 = null;
                }
                if (entity.预计完成日期 == "&nbsp;")
                {
                    entity.预计完成日期 = null;
                }
                if (entity.最低单价 == "&nbsp;")
                {
                    entity.最低单价 = null;
                }
                if (entity.最短交期 == "&nbsp;")
                {
                    entity.最短交期 = null;
                }
                if (entity.质保期 == "&nbsp;")
                {
                    entity.质保期 = null;
                }
                RFQ_ApplyItem sentity = DataFactory.Database().FindEntityByWhere<RFQ_ApplyItem>(" and id='" + KeyValue + "'");
                if (entity.预计完成日期 != sentity.预计完成日期)
                {
                    RFQYQTX(KeyValue, entity.预计完成日期);
                }


                string sqls = string.Format(@"update RFQ_ApplyItem set 要求完成日期='{0}',预计完成日期='{1}',实际完成日期='{2}',最低单价='{3}',最短交期='{4}',质保期='{5}',boolstate='{7}' where id='{6}'", entity.要求完成日期, entity.预计完成日期, entity.实际完成日期, entity.最低单价, entity.最短交期, entity.质保期, KeyValue, entity.boolstate);
                DataFactory.Database().FindTableBySql(sqls);


                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception )
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：语法错误" }.ToString());
            }
        }
        public virtual ActionResult SubmitFormToQA(Base_PRZT entity, string KeyValue)
        {
            try
            {
                int IsOk = 1;
                string Message = "编辑成功!";


                string sqls = string.Format(@"update Base_przt set yjwcrq='{0}',mqzt='{1}',sjwcrq='{2}',zrt='{3}',zsl='{4}',prcon='{6}',workorder='{7}',pos='{8}',yqwcrq='{9}' where id='{5}'", entity.yjwcrq, entity.mqzt, entity.sjwcrq, entity.zrt, entity.zsl, KeyValue, entity.prcon, entity.workorder, entity.pos, entity.yqwcrq);
                DataFactory.Database().FindTableBySql(sqls);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception )
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" }.ToString());
            }
        }
        public ActionResult QRPRSH(string KeyValue, string state)
        {
            string ygf = string.Format(@" select * from Base_PRZT where id='{0}'", KeyValue);
            DataTable sssdt = DataFactory.Database().FindTableBySql(ygf);
            if (sssdt.Rows[0]["statea"].ToString() == "是")
            {
                return Content("您已确认成功、请勿重复操作！");
            }
            if (state == "是")
            {
                string sql = string.Format(@"  update Base_PRZT set statea='{1}' where id='{0}'", KeyValue, state);
                DataFactory.Database().FindTableBySql(sql);
                Base_PRZT entity = DataFactory.Database().FindEntity<Base_PRZT>(KeyValue);
                string sqfs = string.Format(@"  select Email,(select Email from Base_User where UserId=a.Leader  and State in('正式','试用期'))zgemail from Base_User a where RealName=(select personapply  from PR_ApplyMaster where PRNumber='{0}')  and State in('正式','试用期')", entity.prh);
                DataTable dt = DataFactory.Database().FindTableBySql(sqfs);
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { dt.Rows[0]["Email"].ToString() == "" ? "kyle.sun@herm-archer.com" : dt.Rows[0]["Email"].ToString(), dt.Rows[0]["zgemail"].ToString() == "" ? "kyle.sun@herm-archer.com" : dt.Rows[0]["zgemail"].ToString() }, new List<string> { "Peter.Tang@herm-archer.com", "lingxian.shen@herm-archer.com", "PMC@herm-archer.com", "Jeff.Pan@herm-archer.com","Juana.Xu@herm-archer.com","Liufu.Pan@herm-archer.com" },null, null, "PR结束通知(" + entity.prh + ")", "HI Team,<br/>PR号为：" + entity.prh + "已完成。<br/>简要内容：" + entity.jylr + "<br/>实际完成日期：" + DateTime.Now.ToString("yyyy-MM-dd") + "<br/>收益部门已收到货。");

            }
            else
            {
                string sql = string.Format(@"  update Base_PRZT set statea='{1}' where id='{0}'", KeyValue, state);
                DataFactory.Database().FindTableBySql(sql);
                Base_PRZT entity = DataFactory.Database().FindEntity<Base_PRZT>(KeyValue);
                string sqfs = string.Format(@"  select Email,(select Email from Base_User where UserId=a.Leader  and State in('正式','试用期'))zgemail from Base_User a where RealName=(select personapply  from PR_ApplyMaster where PRNumber='{0}')  and State in('正式','试用期')", entity.prh);
                DataTable dt = DataFactory.Database().FindTableBySql(sqfs);
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { dt.Rows[0]["Email"].ToString() == "" ? "kyle.sun@herm-archer.com" : dt.Rows[0]["Email"].ToString(), dt.Rows[0]["zgemail"].ToString() == "" ? "kyle.sun@herm-archer.com" : dt.Rows[0]["zgemail"].ToString() }, new List<string> { "Peter.Tang@herm-archer.com", "lingxian.shen@herm-archer.com", "PMC@herm-archer.com", "Jeff.Pan@herm-archer.com", "Juana.Xu@herm-archer.com","Liufu.Pan@herm-archer.com" },null, null, "PR结束通知(" + entity.prh + ")", "HI Team,<br/>PR号为：" + entity.prh + "未完成。<br/>简要内容：" + entity.jylr + "<br/>收益部门未收到货。");

            }
            return Content("操作成功！");
        }
        #endregion

        #region 返回表格数据
        public ActionResult GridPageSubject()
        {
            string sql = @"select * from PR_Subject";
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(new { rows = dt }.ToJson());
        }

        public ActionResult GridPageTaxRate()
        {
            string sql = @"select * from Base_TaxRate order by code";
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(new { rows = dt }.ToJson());

        }

        public ActionResult DSPPSH(string KeyValue, string state, string num, string message)
        {
            string ygf = string.Format(@"  select * from Sys_邮件通用审批 where id='{0}'", KeyValue);
            DataTable sssdt = DataFactory.Database().FindTableBySql(ygf);
            state = Server.UrlDecode(state);
            if (num == "1")
            {
                if (sssdt.Rows[0]["主管审批"].ToString() != "")
                {
                    return Content("您已确认成功、请勿重复操作！");
                }
                else
                {
                    if (state == "同意")
                    {
                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Juana.Xu@herm-archer.com" }, null, null, null, "流转异常处罚确认通知（" + DateTime.Now.ToString("yyyyMMdd") + "）", sssdt.Rows[0]["文件内容"].ToString() + "<br/>主管建议：同意执行。<br/>是否处罚:<a href='http://localhost:8083/PR/PR_Apply/DSPPSH?KeyValue=" + KeyValue + "&state=" + "同意" + "&num=" + "2" + " '>是</a>&nbsp;&nbsp;&nbsp;&nbsp;<a href='http://localhost:8083/PR/PR_Apply/DSPPSH?KeyValue=" + KeyValue + "&state=" + "不同意" + "&num=" + "2" + "'>否</a>");
                    }
                    if (state == "不同意")
                    {
                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Juana.Xu@herm-archer.com" }, new List<string> { "peter.tang@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, "流转异常处罚确认通知（" + DateTime.Now.ToString("yyyyMMdd") + "）", sssdt.Rows[0]["文件内容"].ToString() + "<br/>主管不同意原因：" + message + "<br/>是否处罚:<a href='http://localhost:8083/PR/PR_Apply/DSPPSH?KeyValue=" + KeyValue + "&state=" + "同意" + "&num=" + "2" + " '>是</a>&nbsp;&nbsp;&nbsp;&nbsp;<a href='http://localhost:8083/HR/HR_Assessment/LzycZGsh?KeyValue=" + KeyValue + "&state=" + "不同意" + "&num=" + "2" + "'>否</a>");
                    }
                    DataFactory.Database().FindTableBySql(string.Format(@" update Sys_邮件通用审批 set 主管审批='{0}',主管日期='{1}',主管不同意原因='{3}' where id='{2}'", state, DateTime.Now.ToString("yyyy-MM-dd"), KeyValue, message));
                }
            }

            if (num == "2")
            {
                if (sssdt.Rows[0]["人事审批"].ToString() != "")
                {
                    return Content("您已确认成功、请勿重复操作！");
                }
                else
                {
                    string ygf1 = string.Format(@"  select * from Sys_邮件通用审批 where id='{0}'", KeyValue);
                    DataTable sssdt1 = DataFactory.Database().FindTableBySql(ygf1);
                    string strMessage = "";
                    if (sssdt1.Rows[0]["主管审批"].ToString() == "不同意")
                    {
                        strMessage += "主管审批结果：不同意。原因：" + sssdt1.Rows[0]["主管不同意原因"].ToString() + "<br/>";
                    }
                    else
                    {
                        strMessage += "主管建议：同意执行。";
                    }
                    if (state == "同意")
                    {
                        strMessage += "人事审批结果：同意。<br/>";
                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Peter.Tang@herm-archer.com" }, null, null, null, "流转异常处罚确认通知（" + DateTime.Now.ToString("yyyyMMdd") + "）", sssdt.Rows[0]["文件内容"].ToString() + "<br/>"+ strMessage + " <br/>是否处罚:<a href='http://localhost:8083/PR/PR_Apply/DSPPSH?KeyValue=" + KeyValue + "&state=" + "同意" + "&num=" + "3" + " '>是</a>&nbsp;&nbsp;&nbsp;&nbsp;<a href='http://localhost:8083/PR/PR_Apply/DSPPSH?KeyValue=" + KeyValue + "&state=" + "不同意" + "&num=" + "3" + "'>否</a>");
                    }
                    else if (state == "不同意")
                    {
                        strMessage += "人事审批结果：不同意。原因：" + sssdt1.Rows[0]["人事不同意原因"].ToString() + "<br/>";
                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Peter.Tang@herm-archer.com" }, null, new List<string> { "kyle.sun@herm-archer.com" }, null, "流转异常处罚确认通知（" + DateTime.Now.ToString("yyyyMMdd") + "）", sssdt.Rows[0]["文件内容"].ToString() + "<br/>" + strMessage + " <br/>是否处罚:<a href='http://localhost:8083/PR/PR_Apply/DSPPSH?KeyValue=" + KeyValue + "&state=" + "同意" + "&num=" + "3" + " '>是</a>&nbsp;&nbsp;&nbsp;&nbsp;<a href='http://localhost:8083/HR/HR_Assessment/LzycZGsh?KeyValue=" + KeyValue + "&state=" + "不同意" + "&num=" + "3" + "'>否</a>");
                    }

                    DataFactory.Database().FindTableBySql(string.Format(@" update Sys_邮件通用审批 set 人事审批='{0}',人事日期='{1}',人事不同意原因='{3}' where id='{2}'", state, DateTime.Now.ToString("yyyy-MM-dd"), KeyValue, message));
                }
            }
            if (num == "3")
            {
                string tsql = string.Format(@" select * from Sys_SMS where MyPK='{0}'", KeyValue);
                DataTable std = DataFactory.Database().FindTableBySql(tsql);
                if (sssdt.Rows[0]["CEO审批"].ToString() != "")
                {
                    return Content("您已确认成功、请勿重复操作！");
                }
                else
                {
                    if (state == "同意")
                    {
                        DataFactory.Database().FindTableBySql(string.Format(@" update Sys_邮件通用审批 set CEO审批='{0}',CEO日期='{1}' where id='{2}'", state, DateTime.Now.ToString("yyyy-MM-dd"), KeyValue));
                        string zhsql = string.Format(@"  select * from Sys_邮件通用审批 where id='{0}'", KeyValue);
                        DataTable zhdt = DataFactory.Database().FindTableBySql(zhsql);
                        string filename = "品行奖惩建议书" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称

                        string downFileNewPath = "";//最终下载的路径
                        string fileNewPath = ""; //文件拷贝的目标路径
                        Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
                        Dictionary<int[], string> di1 = new Dictionary<int[], string>();
                        string name = "品行奖惩建议书" + DateTime.Now.ToString("yyyyMMddhhmmss");

                        string hqname = std.Rows[0]["EmailDoc"].ToString().Split('：')[2];
                        string isname = hqname.Substring(3, 2);
                        string dbsql = string.Format(@" select * from Base_User where RealName like '%{0}%'", isname);
                        DataTable dbdt = DataFactory.Database().FindTableBySql(dbsql);
                        if (dbdt.Rows.Count > 0)
                        {
                            di1.Add(new int[] { 1, 3 }, dbdt.Rows[0]["code"].ToString());
                            di1.Add(new int[] { 1, 5 }, dbdt.Rows[0]["realname"].ToString());
                              di1.Add(new int[] { 14, 5 },DateTime.Now.ToString("yyyy-MM-dd"));
                            di1.Add(new int[] { 2, 7 }, dbdt.Rows[0]["EntryTime"].ToString());
                            di1.Add(new int[] { 6, 0 }, "流转异常原因、" + std.Rows[0]["EmailDoc"].ToString() + "。处罚建议：口头警告1次，并处罚：10元/次。");
                            di1.Add(new int[] { 16, 2 }, "同意、潘留富、" + zhdt.Rows[0]["主管日期"].ToString());
                            di1.Add(new int[] { 18, 2 }, "同意、徐伟娟、" + zhdt.Rows[0]["人事日期"].ToString());
                            di1.Add(new int[] { 21, 2 }, "同意、 Peter Tang、" + zhdt.Rows[0]["CEO日期"].ToString());
                        }

                        FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\品行奖惩建议书.xls");
                        downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
                        fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
                        fi1.CopyTo(fileNewPath, true);
                        Dictionary<int[], DataTable> di4 = new Dictionary<int[], DataTable>();
                        DeriveExcel.DataToExcelAutoSheet(fileNewPath, "员工奖惩建议书", di1, null);
                        List<string> attement = new List<string>();
                        attement.Add(fileNewPath);
                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Liufu.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "kyle.sun@herm-archer.com", "Juana.Xu@herm-archer.com"}, null, attement, "OA发送警告同事直接发起品行奖惩书（" + DateTime.Now.ToString("yyyyMMdd") + "）", "附件是员工："+dbdt.Rows[0]["realname"].ToString()+"。的处罚报告、并通过CEO审批请查看附件。");
                    }
                    else if (state == "不同意")
                    {
                        DataFactory.Database().FindTableBySql(string.Format(@" update Sys_邮件通用审批 set CEO审批='{0}',CEO日期='{1}',CEO不同意原因='{3}' where id='{2}'", state, DateTime.Now.ToString("yyyy-MM-dd"), KeyValue, message));
                        string strMessage = "CEO审批结果：不同意。原因：" + message + "<br/>";
                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Liufu.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "kyle.sun@herm-archer.com", "Juana.Xu@herm-archer.com" }, null, null, "流转异常处罚确认通知（" + DateTime.Now.ToString("yyyyMMdd") + "）", strMessage);
                    }
                }
            }
            return Content("操作成功！");
        }


        /// <summary>
        /// 一级 - 
        /// </summary>
        /// <returns></returns>
        public ActionResult GridPageJsonMaster(string keywords, string deptapply)
        {
            List<string> finorCEOList = new List<string>();
            finorCEOList.Add("A1908C4F-19E8-44F7-B1AF-BD8F787B9676");   //沈玲贤
            finorCEOList.Add("E4165F8A-10F3-420C-8BDE-BEA54EBC6451");   //叶清
            finorCEOList.Add("3B2942F2-66B5-4634-95DC-A99056455011");   //CEO
            finorCEOList.Add("admin");   //

            //采购
            List<string> purList = new List<string>();
            purList.Add("A16A6195-50CB-4435-A1B3-00E526DE0465");    //潘留富
            purList.Add("de2d24f4-29eb-4629-88b8-4747dfb9aa64");    //Jeff.Pan

            string sql = "";
            string condition = "";
            string conditionNEW = "";
            if (keywords != null && keywords != "")
            {
                condition = " and PRNumber like '%" + keywords + "%'";
            }
            if (deptapply != null && deptapply != "")
            {
                conditionNEW = " and DeptApply ='" + deptapply + "'";
            }
            if (finorCEOList.Contains(ManageProvider.Provider.Current().UserId))
            {
                //当前为财务或CEO
                sql = string.Format(@"select *,(select top 1 RFQNumber from RFQ_ApplyMaster s where s.id= PR_ApplyMaster.ID) rfq,(case (select COUNT(*) from PR_ApplyItem where parentid = PR_ApplyMaster.ID )
                    when 0 then -1 else 
                    ((select COUNT(*) from PR_ApplyItem where parentid = PR_ApplyMaster.ID)-
                    (select COUNT(*) from PR_ApplyItem where ParentID = PR_ApplyMaster.ID and Progress=4)) end)
                    as NotCompletedCount from PR_ApplyMaster where ((case (select COUNT(*) from PR_ApplyItem where parentid = PR_ApplyMaster.ID )
                    when 0 then -1 else 
                    ((select COUNT(*) from PR_ApplyItem where parentid = PR_ApplyMaster.ID)-
                    (select COUNT(*) from PR_ApplyItem where ParentID = PR_ApplyMaster.ID and Progress=4)) end))!=0  and  PR_ApplyMaster.Closepr=0 and 1=1 {0} {1}ORDER BY PRNumber desc", condition, conditionNEW);
            }
            else if (purList.Contains(ManageProvider.Provider.Current().UserId))
            {
                //当前为采购
                string pre = ManageProvider.Provider.Current().UserName.Substring(0, 1);

                sql = string.Format(@"select *,(select top 1 RFQNumber from RFQ_ApplyMaster s where s.id= PR_ApplyMaster.ID) rfq,(case (select COUNT(*) from PR_ApplyItem where parentid = PR_ApplyMaster.ID )
                    when 0 then -1 else 
                    ((select COUNT(*) from PR_ApplyItem where parentid = PR_ApplyMaster.ID)-
                    (select COUNT(*) from PR_ApplyItem where ParentID = PR_ApplyMaster.ID and Progress=4)) end)
                    as NotCompletedCount from PR_ApplyMaster where 1=1 {2} {3}and (case (select COUNT(*) from PR_ApplyItem where parentid = PR_ApplyMaster.ID )
                    when 0 then -1 else 
                    ((select COUNT(*) from PR_ApplyItem where parentid = PR_ApplyMaster.ID)-
                    (select COUNT(*) from PR_ApplyItem where ParentID = PR_ApplyMaster.ID and Progress=4)) end)!=0 and PR_ApplyMaster.Closepr=0   ORDER BY PRNumber desc", pre,
                    ManageProvider.Provider.Current().UserId, condition, conditionNEW);
            }
            else
            {
                sql = string.Format(@"select *,(select top 1 RFQNumber from RFQ_ApplyMaster s where s.id= PR_ApplyMaster.ID) rfq,(case (select COUNT(*) from PR_ApplyItem where parentid = PR_ApplyMaster.ID )
                    when 0 then -1 else 
                    ((select COUNT(*) from PR_ApplyItem where parentid = PR_ApplyMaster.ID)-
                    (select COUNT(*) from PR_ApplyItem where ParentID = PR_ApplyMaster.ID and Progress=4)) end)
                    as NotCompletedCount from PR_ApplyMaster where 1=1 and PersonApply like '{0}' {1}{2} and (case (select COUNT(*) from PR_ApplyItem where parentid = PR_ApplyMaster.ID )
                    when 0 then -1 else 
                    ((select COUNT(*) from PR_ApplyItem where parentid = PR_ApplyMaster.ID)-
                    (select COUNT(*) from PR_ApplyItem where ParentID = PR_ApplyMaster.ID and Progress=4)) end) !=0  and PR_ApplyMaster.Closepr=0   ORDER BY PRNumber desc",
                    ManageProvider.Provider.Current().UserName, condition, conditionNEW);
            }

            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(new { rows = dt }.ToJson());
        }
        public ActionResult GridPageJsonMasterNew(string keywords)
        {
            string Isid = ManageProvider.Provider.Current().Code;
            string sql = "";
            string condition = "";
            if (keywords != null && keywords != "")
            {
                condition = " and PRNumber like '%" + keywords + "%'";
            }
            sql = string.Format(@"	  	select * from (
					 select ID,PRNumber,DeptApply,PersonApply,Buyer,CategoryApply,Date,CostCenter,Progress,PersonApplyID,LastDisagreeNode,Closepr,PO,(select Remark from Base_DataDictionaryDetail where DataDictionaryId='e4167fca-58ee-4b7f-b011-891ea8d056a1' 
					  and  Code=(	select top 1 CostCenter from PR_ApplyItem b where a.ID=b.ParentID))  costs,(select Progress from PR_ApplyItem f where f.ParentID=a.ID) zg from PR_ApplyMaster a where ((case (select COUNT(*) from PR_ApplyItem where parentid = a.ID )
                    when 0 then -1 else 
                    ((select COUNT(*) from PR_ApplyItem where parentid = a.ID)-
                    (select COUNT(*) from PR_ApplyItem where ParentID = a.ID and Progress=4)) end))!=0  and  a.Closepr=0 and 1=1   ) t where costs='{0}' {1}  and zg=1 ORDER BY PRNumber desc", Isid, condition);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);

            return Content(new { rows = dt }.ToJson());
        }
        public ActionResult GridPageJsonMasterls(string keywords, string deptapply, string Colos)
        {
            string Isid = ManageProvider.Provider.Current().UserId;
            string UserName = ManageProvider.Provider.Current().UserName;
            string sql = "";
            string condition = "";
            string conditionNew = "";
            string clor = "";


            if (keywords != null && keywords != "")
            {
                condition = " and PRNumber like '%" + keywords + "%'";
            }
            if (deptapply != null && deptapply != "")
            {
                conditionNew = " and DeptApply ='" + deptapply + "'";
            }
            clor = @" and Closepr='0' and (case (select COUNT(*) from PR_ApplyItem where parentid = PR_ApplyMaster.ID )
                    when 0 then - 1 else 
                    ((select COUNT(*) from PR_ApplyItem where parentid = PR_ApplyMaster.ID)-
                    (select COUNT(*) from PR_ApplyItem where ParentID = PR_ApplyMaster.ID and Progress = 4)) end) = 0";
            if (Colos != "" && Colos != null)
            {
                if (Colos == "已关闭的PR")
                {
                    clor = " and Closepr='1'";
                }
                if (Colos == "未关闭的PR")
                {
                    clor = @" and Closepr='0' and (case (select COUNT(*) from PR_ApplyItem where parentid = PR_ApplyMaster.ID )
                    when 0 then - 1 else 
                    ((select COUNT(*) from PR_ApplyItem where parentid = PR_ApplyMaster.ID)-
                    (select COUNT(*) from PR_ApplyItem where ParentID = PR_ApplyMaster.ID and Progress = 4)) end) = 0";
                }

            }

            if (UserName != "超级管理员" && UserName != "潘政安" && UserName != "唐尧" && UserName != "潘留富" && UserName != "沈玲贤")
            {
                condition += string.Format("and PersonApplyID = '{0}'", Isid);
            }

            if (UserName == "超级管理员" || UserName == "潘政安"  || UserName == "唐尧" || UserName == "潘留富" || UserName == "沈玲贤")
            {
                sql = string.Format(@"select top 100 *,PRNumber prh,sum=(select SUM(CONVERT(decimal, Total)) from PR_ApplyItemInquiry where ParentID in( select ID from PR_ApplyItem where ParentID=PR_ApplyMaster.ID)),(case (select COUNT(*) from PR_ApplyItem where parentid = PR_ApplyMaster.ID )
                    when 0 then -1 else 
                    ((select COUNT(*) from PR_ApplyItem where parentid = PR_ApplyMaster.ID)-
                    (select COUNT(*) from PR_ApplyItem where ParentID = PR_ApplyMaster.ID and Progress=4)) end)
                    as NotCompletedCount from PR_ApplyMaster where 1=1 {0} {1} {2}
					  ORDER BY PRNumber desc ", condition, clor, conditionNew);
            }
            else
            {
                sql = string.Format(@"select top 100 *,PRNumber prh,sum=(select SUM(CONVERT(decimal, Total)) from PR_ApplyItemInquiry where ParentID in( select ID from PR_ApplyItem where ParentID=PR_ApplyMaster.ID)),(case (select COUNT(*) from PR_ApplyItem where parentid = PR_ApplyMaster.ID )
                    when 0 then -1 else 
                    ((select COUNT(*) from PR_ApplyItem where parentid = PR_ApplyMaster.ID)-
                    (select COUNT(*) from PR_ApplyItem where ParentID = PR_ApplyMaster.ID and Progress=4)) end)
                    as NotCompletedCount from PR_ApplyMaster where 1=1 {0} {1} {2}
					  ORDER BY PRNumber desc ", condition, clor, conditionNew);
            }

            DataTable dt = DataFactory.Database().FindTableBySql(sql);

            return Content(new { rows = dt }.ToJson());
        }



        public ActionResult GridPageJsonSelect(string keywords, string deptapply, string Colos)
        {
            string Isid = ManageProvider.Provider.Current().UserId;
            string UserName = ManageProvider.Provider.Current().UserName;
            string sql = "";
            string condition = "";
            string conditionNew = "";
            string clor = "";


            if (keywords != null && keywords != "")
            {
                condition = " and RFQNumber like '%" + keywords + "%'";
            }
            if (deptapply != null && deptapply != "")
            {
                conditionNew = " and DeptApply ='" + deptapply + "'";
            }
            //clor = @" and Closepr='0' and (case (select COUNT(*) from RFQ_ApplyItem where parentid = RFQ_ApplyMaster.ID )
            //        when 0 then - 1 else 
            //        ((select COUNT(*) from RFQ_ApplyItem where parentid = RFQ_ApplyMaster.ID)-
            //        (select COUNT(*) from RFQ_ApplyItem where ParentID = RFQ_ApplyMaster.ID and Progress = 4)) end) = 0";
            //if (Colos != "" && Colos != null)
            //{
            //    if (Colos == "已关闭的PR")
            //    {
            //        clor = " and Closepr='1'";
            //    }
            //    if (Colos == "未关闭的PR")
            //    {
            //        clor = @" and Closepr='0' and (case (select COUNT(*) from RFQ_ApplyItem where parentid = RFQ_ApplyMaster.ID )
            //        when 0 then - 1 else 
            //        ((select COUNT(*) from RFQ_ApplyItem where parentid = RFQ_ApplyMaster.ID)-
            //        (select COUNT(*) from RFQ_ApplyItem where ParentID = RFQ_ApplyMaster.ID and Progress = 4)) end) = 0";
            //    }

            //}

            if (!string.IsNullOrEmpty(Isid) && Isid != "admin" && Isid != "de2d24f4-29eb-4629-88b8-4747dfb9aa64" && Isid != "c1591b2a-fba8-4e63-aed1-88ec9312450c" && Isid != "3B2942F2-66B5-4634-95DC-A99056455011" && Isid != "A1908C4F-19E8-44F7-B1AF-BD8F787B9676")
            {
                condition += string.Format("and PersonApplyID = '{0}'", Isid);
            }

            if (UserName == "超级管理员" || UserName == "潘政安" ||  UserName == "唐尧" || UserName == "潘留富" || UserName == "沈玲贤")
            {
                sql = string.Format(@"select top 100 *,RFQNumber prh,sum=(select SUM(CONVERT(decimal, Total)) from RFQ_ApplyItemInquiry where ParentID in( select ID from RFQ_ApplyItem where ParentID=RFQ_ApplyMaster.ID)),(case (select COUNT(*) from PR_ApplyItem where parentid = RFQ_ApplyMaster.ID )
                    when 0 then -1 else 
                    ((select COUNT(*) from RFQ_ApplyItem where parentid = RFQ_ApplyMaster.ID)-
                    (select COUNT(*) from RFQ_ApplyItem where ParentID = RFQ_ApplyMaster.ID and Progress=4)) end)
                    as NotCompletedCount from RFQ_ApplyMaster where 1=1  and ID in ( select ID from PR_ApplyMaster ) {0} {1} {2}
					  ORDER BY RFQNumber desc ", condition, clor, conditionNew);
            }
            else
            {
                sql = string.Format(@"select top 100 *,RFQNumber prh,sum=(select SUM(CONVERT(decimal, Total)) from RFQ_ApplyItemInquiry where ParentID in( select ID from RFQ_ApplyItem where ParentID=RFQ_ApplyMaster.ID)),(case (select COUNT(*) from RFQ_ApplyItem where parentid = RFQ_ApplyMaster.ID )
                    when 0 then -1 else 
                    ((select COUNT(*) from RFQ_ApplyItem where parentid = RFQ_ApplyMaster.ID)-
                    (select COUNT(*) from RFQ_ApplyItem where ParentID = RFQ_ApplyMaster.ID and Progress=4)) end)
                    as NotCompletedCount from RFQ_ApplyMaster where 1=1  and ID in ( select ID from PR_ApplyMaster ) {0} {1} {2}
					  ORDER BY RFQNumber desc ", condition, clor, conditionNew);
            }

            DataTable dt = DataFactory.Database().FindTableBySql(sql);

            return Content(new { rows = dt }.ToJson());
        }

        public ActionResult RFQForm()
        {
            return View();
        }
        /// <summary>
        /// RFQ
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="deptapply"></param>
        /// <returns></returns>
        public ActionResult RFQGridPageJsonMaster(string keywords, string deptapply)
        {


            string sql = "";
            string condition = "";
            string conditionNEW = "";
            if (keywords != null && keywords != "")
            {
                condition = " and RFQNumber like '%" + keywords + "%'";
            }
            else
            {
                condition = " and sf <> 1 ";
            }
            if (deptapply != null && deptapply != "")
            {
                conditionNEW = " and DeptApply ='" + deptapply + "'";
            }
            string username = ManageProvider.Provider.Current().UserName;
            string qxkz = "";
            if (username == "潘政安" || username == "超级管理员" || username == "沈玲贤" || username == "叶清" || username == "唐尧"|| username == "潘留富")
            {

            }
            else
            {
                qxkz = " and PersonApply='" + username + "'";
            }
            sql = string.Format(@"select id,RFQNumber,DeptApply,PersonApply,Buyer,CategoryApply,Date,CostCenter,Progress,PersonApplyID,LastDisagreeNode,Closepr,PO,CEOtime,sf,NotCompletedCount,sse from (
select *,(select COUNT(*) from PR_ApplyMaster b where a.ID=b.ID ) sf,(select top 1 Progress from RFQ_ApplyItem b where a.ID=b.ParentID ) sse,(case (select COUNT(*) from PR_ApplyItem where parentid = a.ID )
                    when 0 then -1 else 
                    ((select COUNT(*) from PR_ApplyItem where parentid = a.ID)-
                    (select COUNT(*) from PR_ApplyItem where ParentID = a.ID and Progress=4)) end)
                    as NotCompletedCount  From RFQ_ApplyMaster a   ) t where 1=1    {0} {1} {2}", condition, conditionNEW, qxkz);


            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(new { rows = dt }.ToJson());
        }


        public ActionResult RFQSubmitForm(string KeyValue, RFQ_ApplyMaster applyMaster, List<RFQ_ApplyItem> itemList)
        {
            try
            {
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
               
                if (KeyValue == "")
                {
                    if (itemList[0].ForDept == "请选择")
                    {
                        return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：请选择受益部门" }.ToString());
                    }
                    prApplyBll.RFQInsertIntoPRApply(applyMaster, itemList);
                }
                else
                {
                    applyMaster.ID = KeyValue;
                    prApplyBll.RFQUpdatePRApply(applyMaster, itemList);
                }

                return Content(new { Message = Message, Code = 1 }.ToJson());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult InitDropdownList()
        {
            string userId = ManageProvider.Provider.Current().UserId;
            if (userId == "admin")
            {
                return Content(new JsonMessage { Success = true, Code = "1", Message = "Success" }.ToString());
            }
            else
            {
                return Content(new JsonMessage { Success = true, Code = "0", Message = "Success" }.ToString());
            }
        }

        /// <summary>
        /// 二级 - 项目
        /// </summary>
        /// <returns></returns>
        public ActionResult GridPageJsonMasterItem()
        {
            string parentID = Request.QueryString["parentID"];
            DataTable dt = DataFactory.Database().FindTableBySql(string.Format("select * from PR_ApplyItem where ParentID ='{0}'", parentID));
            return Content(new { rows = dt }.ToJson());
        }

        public ActionResult RFQGridPageJsonMasterItem()
        {
            string parentID = Request.QueryString["parentID"];
            DataTable dt = DataFactory.Database().FindTableBySql(string.Format("select * from RFQ_ApplyItem where ParentID ='{0}'", parentID));
            return Content(new { rows = dt }.ToJson());
        }
        public ActionResult GridPageJsonMasterItemls()
        {
            string parentID = Request.QueryString["parentID"];
            DataTable dt = DataFactory.Database().FindTableBySql(string.Format("select *,(select count(*) from Base_przt where bid=a.ID) sfgx  from PR_ApplyItem a where Progress='4'and ParentID ='{0}'", parentID));
            return Content(new { rows = dt }.ToJson());
        }

        public ActionResult GridPageJsonMasterRFQ()
        {
            string parentID = Request.QueryString["parentID"];
            DataTable dt = DataFactory.Database().FindTableBySql(string.Format("select *,(select count(*) from Base_przt where bid=a.ID) sfgx  from RFQ_ApplyItem a where   1=1 and ParentID ='{0}'", parentID));
            return Content(new { rows = dt }.ToJson());
        }
        /// <summary>
        /// PR主管代办
        /// </summary>
        /// <returns></returns>
        public ActionResult GridPageJsonMasterItemNew()
        {
            string parentID = Request.QueryString["parentID"];
            DataTable dt = DataFactory.Database().FindTableBySql(string.Format("select * from PR_ApplyItem where ParentID ='{0}'and Progress='1'", parentID));
            return Content(new { rows = dt }.ToJson());
        }

        /// <summary>
        /// 三级 - 询价表
        /// </summary>
        /// <returns></returns>
        public ActionResult GridPageJsonMasterItemInquiry()
        {
            string parentID = Request.QueryString["parentID"];
            DataTable dt = DataFactory.Database().FindTableBySql(string.Format(" select (select count(*) from Base_CommonAccessory where CommonId=c.ID) sf,* from PR_ApplyItemInquiry c where ParentID ='{0}'", parentID));
            return Content(new { rows = dt }.ToJson());
        }
        /// <summary>
        /// 三级 - 询价表
        /// </summary>
        /// <returns></returns>
        public ActionResult RFQGridPageJsonMasterItemInquiry()
        {
            string parentID = Request.QueryString["parentID"];
            DataTable dt = DataFactory.Database().FindTableBySql(string.Format(" select (select count(*) from Base_CommonAccessory where CommonId=c.ID) sf,* from RFQ_ApplyItemInquiry c where ParentID ='{0}'", parentID));
            return Content(new { rows = dt }.ToJson());
        }

        public ActionResult PRDel(string id)
        {
            DataTable dt = DataFactory.Database().FindTableBySql(string.Format("delete from PR_ApplyItemInquiry where id ='{0}'", id));
            return Content(new JsonMessage { Success = true, Code = (1).ToString(), Message = "删除成功" }.ToString());
        }
        public ActionResult PRDelRFQ(string id)
        {
            DataTable dt = DataFactory.Database().FindTableBySql(string.Format("delete from RFQ_ApplyItemInquiry where id ='{0}'", id));
            return Content(new JsonMessage { Success = true, Code = (1).ToString(), Message = "删除成功" }.ToString());
        }
        public ActionResult RFQPRDel(string id)
        {

            string sql = string.Format(@"select (select top 1 Email from Base_User where RealName=PersonApply) email,
(  select top 1 Email from Base_User where UserId=( select top 1 Leader from Base_User where RealName=PersonApply)) zgemail,
* from RFQ_ApplyMaster where id='{0}'", id);
            DataTable dst = DataFactory.Database().FindTableBySql(sql);
            List<string> list = new List<string>();
            list.Add(dst.Rows[0]["email"].ToString());
            if (dst.Rows[0]["zgemail"].ToString() != "Peter.Tang@herm-archer.com")
            {
                list.Add(dst.Rows[0]["zgemail"].ToString());
            }
            List<RFQ_ApplyItem> items = prApplyBll.RFQGetItemsByIDAndProgress(id, "'1'");
            RFQ_ApplyMaster master = DataFactory.Database().FindEntity<RFQ_ApplyMaster>(id);
            string content = RFQBuildEmail(master, items);
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(list, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> {"kyle.sun@herm-archer.com" }, null, "删除报价申请通知", "删除人：" + ManageProvider.Provider.Current().UserName + "<br/>请查看具体信息" + content);


            DataTable dt = DataFactory.Database().FindTableBySql(string.Format("delete from RFQ_ApplyMaster where id ='{0}'", id));
            return Content(new JsonMessage { Success = true, Code = (1).ToString(), Message = "删除成功" }.ToString());
        }

        public void DownloadProductionOrderNumberExcel(string id)
        {
            string sql = string.Format(@" select * from Base_CommonAccessory where CommonId='{0}'", id);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            string filename = Server.UrlDecode(dt.Rows[0]["filename"].ToString());//返回客户端文件名称
            string filepath = Server.UrlDecode(dt.Rows[0]["filepath"].ToString());//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }

        public ActionResult RFQLeaderIndex()
        {
            return View();
        }
        #endregion

        #region 提交
        /// <summary>
        /// 提交 - 同意
        /// </summary>
        /// <param name="id">主id</param>
        /// <returns></returns>
        public ActionResult SumbitAgree(string id)
        {
            PR_ApplyMaster master = DataFactory.Database().FindEntity<PR_ApplyMaster>(id);

            //更新状态
            //StringBuilder sb = new StringBuilder();
            //sb.AppendFormat("update PR_ApplyMaster set progress='{1}' where id ='{0}'", id, 2);
            //DataFactory.Database().ExecuteBySql(sb);
            List<PR_ApplyItem> items = prApplyBll.GetItemsByIDAndProgress(id, "'1'");
            if (items.Count == 0)
                return Content(new JsonMessage { Success = false, Code = "1", Message = "失败，该单当前节点没有项目（有疑问请联系IIS部门）。" }.ToString());

            foreach (var item in items)
            {
                item.Progress = 2;
            }
            DataFactory.Database().Update(items);

            //向PR_Comment中插入评论
            PR_Comments comment = new PR_Comments();
            comment.id = Guid.NewGuid().ToString();
            comment.parentid = master.ID;
            comment.type = 1;   //0为驳回  1为同意
            comment.datetime = DateTime.Now;
            comment.node = 2;
            comment.comment = Request.Form["reason"];
            DataFactory.Database().Insert<PR_Comments>(comment);

            //发送邮件给采购
            string content = BuildEmail(master, items);
            //string email = prApplyBll.purDic[master.Buyer.Trim()];
            string email = "";
            //string url = "http://" + Request.Url.Host + ":" + Request.Url.Port + "/PR/PR_Apply/PurIndex?id=" + id;
            //string aLink = "您有一份新的PR申请单需要处理。<br><a href=\"" + url + "\">点击此处处理</a>";
            string aLink = "您有一份新的PR申请单需要处理。<br><a href=\"http://localhost:8083\">登录协同办公</a>";
            string emsql = string.Format(@" select Email from Base_User a where 
 a.Code=(select top 1 left(Remark,5)  from  Base_DataDictionaryDetail b where DataDictionaryId='e4167fca-58ee-4b7f-b011-891ea8d056a1'
 and  b.Code=( select top 1 CostCenter from PR_ApplyItem where ParentID='{0}'))", id);
            DataTable dtTimeTaskUsers = DataFactory.Database().FindTableBySql(emsql);
            if (dtTimeTaskUsers.Rows.Count > 0)
            {
                email = dtTimeTaskUsers.Rows[0]["Email"].ToString();
            }
            if (!TimerTaskManager.isLocal)
            {
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "Jeff.Pan@herm-archer.com" }, null, new List<string>() { "kyle.sun@herm-archer.com" }, null, "您有一份新的PR单需要处理", aLink + content);
             
            }
            else
            {
                //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "kyle.sun@herm-archer.com" }, null, null, null, "您有一份新的PR单需要处理", aLink + content);
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "kyle.sun@herm-archer.com"}, null, null, null, "您有一份新的PR单需要处理", aLink + content);
            }
            string tsql = string.Format(@"select Email from Base_User  where RealName='{0}'  and State <> '已离职'", master.PersonApply);
            DataTable sdt = DataFactory.Database().FindTableBySql(tsql);
            string sqemail = "kyle.sun@herm-archer.com";
            if (sdt.Rows.Count > 0)
            {
                sqemail = sdt.Rows[0]["Email"].ToString();
            }
            string message = "提交成功！单号:" + master.PRNumber + "; " + "申请人:" + master.PersonApply + "; ";
            //发送邮件给主管（已完成）
            Base_User user = DataFactory.Database().FindEntity<Base_User>(master.PersonApplyID);
            Base_User leader = DataFactory.Database().FindEntity<Base_User>(user.Leader);
            if (!TimerTaskManager.isLocal)
            {
                if (email != null && email.Contains("@herm-archer.com"))
                {
                    //leader.email
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { email, sqemail }, null, new List<string>() { "kyle.sun@herm-archer.com" }, null, "PR申请单：" + master.PRNumber + "【完成】", content);
                }
            }
            else
            {
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "kyle.sun@herm-archer.com" }, null, null, null, "PR申请单：" + master.PRNumber + "【完成】", content);
            }

            return Content(new JsonMessage { Success = true, Code = "1", Message = message }.ToString());

        }




        /// <summary>
        /// 提交 - 同意
        /// </summary>
        /// <param name="id">主id</param>
        /// <returns></returns>
        public ActionResult FRQSumbitAgree(string id, string ceo)
        {
            RFQ_ApplyMaster master = DataFactory.Database().FindEntity<RFQ_ApplyMaster>(id);
            string message = "";
            if (ceo == "CEO")
            {
                int nums = 3;
                for (int i = 1; i <= 3; i++)
                {
                    string timesql = string.Format(@"select * from S_SelectionDate where hrtime='{0}'", DateTime.Now.AddDays(i).ToString("yyyy-MM-dd"));
                    DataTable ddt = DataFactory.Database().FindTableBySql(timesql);
                    if (ddt.Rows.Count > 0)
                    {
                        nums++;
                    }
                }


                //更新状态
                string timeceo = string.Format(@"     update  RFQ_ApplyMaster set CEOtime='{0}' where id='{1}'        update  RFQ_ApplyItem set 预计完成日期='{2}' where ParentID='{1}'", DateTime.Now.ToString("yyyy-MM-dd"), id, DateTime.Now.AddDays(nums).ToString("yyyy-MM-dd"));

                DataFactory.Database().FindTableBySql(timeceo);
                List<RFQ_ApplyItem> items = prApplyBll.RFQGetItemsByIDAndProgress(id, "'1'");
                if (items.Count == 0)
                    return Content(new JsonMessage { Success = false, Code = "1", Message = "失败，该单当前节点没有项目（有疑问请联系IIS部门）。" }.ToString());

                foreach (var item in items)
                {
                    item.Progress = 3;
                }
                DataFactory.Database().Update(items);

                //向PR_Comment中插入评论
                PR_Comments comment = new PR_Comments();
                comment.id = Guid.NewGuid().ToString();
                comment.parentid = master.ID;
                comment.type = 1;   //0为驳回  1为同意
                comment.datetime = DateTime.Now;
                comment.node = 2;
                comment.comment = Request.Form["reason"];
                DataFactory.Database().Insert<PR_Comments>(comment);


                message = "提交成功！单号:" + master.RFQNumber + "; " + "申请人:" + master.PersonApply + "; ";
                string content = RFQBuildEmail(master, items);

                string url = "http://localhost:8083/";
                string aLink = "<a href=\"" + url + "\">登录协同办公</a>";
                if (items[0].boolstate == "P件")
                {
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com","juana.xu@herm-archer.com" }, new List<string> {  "Kyle.Sun@herm-archer.com" }, null, "您有一份新的报价申请单需要处理。", "提示：此报价申请工作已通过CEO审核，需要采购部门或需求部门提供询价信息，请在LeadTime之前尽快上传，逾期将会处罚50元。<br/>" + aLink + content);
                }
                else if (items[0].boolstate == "M件")
                {
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Liufu.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "juana.xu@herm-archer.com" }, new List<string> {"Kyle.Sun@herm-archer.com" }, null, "您有一份新的报价申请单需要处理。", "提示：此报价申请工作已通过CEO审核，需要采购部门或需求部门提供询价信息，请在LeadTime之前尽快上传，逾期将会处罚50元。<br/>" + aLink + content);
                }
                else
                {
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com","Liufu.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "juana.xu@herm-archer.com" }, new List<string> { "Kyle.Sun@herm-archer.com" }, null, "您有一份新的报价申请单需要处理。", "提示：此PR工作已通过CEO审核，需要采购部门或需求部门提供询价信息，请在LeadTime之前尽快上传，逾期将会处罚50元。<br/>" + aLink + content);
                }


            }
            else
            {
                //更新状态
                List<RFQ_ApplyItem> items = prApplyBll.RFQGetItemsByIDAndProgress(id, "'1'");
                if (items.Count == 0)
                    return Content(new JsonMessage { Success = false, Code = "1", Message = "失败，该单当前节点没有项目（有疑问请联系IIS部门）。" }.ToString());

                foreach (var item in items)
                {
                    item.Progress = 2;
                }
                DataFactory.Database().Update(items);

                //向PR_Comment中插入评论
                PR_Comments comment = new PR_Comments();
                comment.id = Guid.NewGuid().ToString();
                comment.parentid = master.ID;
                comment.type = 1;   //0为驳回  1为同意
                comment.datetime = DateTime.Now;
                comment.node = 2;
                comment.comment = Request.Form["reason"];
                DataFactory.Database().Insert<PR_Comments>(comment);

                message = "提交成功！单号:" + master.RFQNumber + "; " + "申请人:" + master.PersonApply + "; ";
                //发送邮件给主管
                RFQSendToLeader(id, "CEO");
            }

            

            return Content(new JsonMessage { Success = true, Code = "1", Message = message }.ToString());

        }
        /// <summary>
        /// 提交 - 不同意
        /// </summary>
        /// <param name="id">主id</param>
        /// <param name="comment">评论</param>
        /// <param name="isAgree"></param>
        /// <returns></returns>
        public ActionResult SumbitNotAgree(string id)
        {
            string reason = Request.Form["reason"];
            List<RFQ_ApplyItem> items = prApplyBll.RFQGetItemsByIDAndProgress(id, "'1'");

            foreach (var item in items)
            {
                item.Progress = -1;
            }
            DataFactory.Database().Update(items);

            //发送邮件给申请人
            RFQ_ApplyMaster master = DataFactory.Database().FindEntity<RFQ_ApplyMaster>(id);

            //向PR_Comment中插入评论
            PR_Comments comment = new PR_Comments();
            comment.id = Guid.NewGuid().ToString();
            comment.parentid = master.ID;
            comment.type = 0;   //0为驳回  1为同意
            comment.datetime = DateTime.Now;
            comment.node = 2;   //
            comment.comment = reason;
            DataFactory.Database().Insert<PR_Comments>(comment);

            string content = "您的PR申请单被驳回，单号：" + master.RFQNumber + "。<br>";
            content += "驳回节点：您的上级<br>";
            content += "驳回原因：" + reason + "<br>";
            content += "您可以登录协同办公重新编辑和提交。<br>";
            content += "<a href=\"http://localhost:8083\">登录协同办公</a>";

            string email = GetEmailByUserId(master.PersonApplyID);
            if (!TimerTaskManager.isLocal)
            {
                if (email != null && email.Contains("@herm-archer.com"))
                {
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { email }, null, new List<string>() { "kyle.sun@herm-archer.com" }, null, "您的报价申请单被驳回", content);
                }
            }
            else
            {
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "kyle.sun@herm-archer.com" }, null, null, null, "您的PR申请单被驳回", content);

            }
            string message = "提交成功！单号:" + master.RFQNumber + "; " + "申请人:" + master.PersonApply + "; ";
            return Content(new JsonMessage { Success = true, Code = "1", Message = message }.ToString());
        }


        public ActionResult SumbitNotAKSD(string id)
        {
            string reason = Request.Form["reason"];
            List<RFQ_ApplyItem> items = prApplyBll.RFQGetItemsByIDAndProgress(id, "'1'");

            foreach (var item in items)
            {
                item.Progress = -1;
            }
            DataFactory.Database().Update(items);

            //发送邮件给申请人
            RFQ_ApplyMaster master = DataFactory.Database().FindEntity<RFQ_ApplyMaster>(id);

            //向PR_Comment中插入评论
            PR_Comments comment = new PR_Comments();
            comment.id = Guid.NewGuid().ToString();
            comment.parentid = master.ID;
            comment.type = 0;   //0为驳回  1为同意
            comment.datetime = DateTime.Now;
            comment.node = 2;   //
            comment.comment = reason;
            DataFactory.Database().Insert<PR_Comments>(comment);

            string content = "您的PR申请单被驳回，单号：" + master.RFQNumber + "。<br>";
            content += "驳回节点：您的上级<br>";
            content += "驳回原因：" + reason + "<br>";
            content += "您可以登录协同办公重新编辑和提交。<br>";
            content += "<a href=\"http://localhost:8083\">登录协同办公</a>";

            string email = GetEmailByUserId(master.PersonApplyID);
            if (!TimerTaskManager.isLocal)
            {
                if (email != null && email.Contains("@herm-archer.com"))
                {
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { email }, null, new List<string>() { "kyle.sun@herm-archer.com" }, null, "您的RFQ申请单被驳回", content);
                }
            }
            else
            {
                //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "kyle.sun@herm-archer.com" }, null, null, null, "您的PR申请单被驳回", content);
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { email }, new List<string>() { "kyle.sun@herm-archer.com" }, null, null, "您的RFQ申请单被驳回", content);

            }
            string message = "驳回成功！单号:" + master.RFQNumber + "; " + "申请人:" + master.PersonApply + "; ";
            return Content(new JsonMessage { Success = true, Code = "1", Message = message }.ToString());
        }
        /// <summary>
        /// 采购同意
        /// </summary>
        /// <returns></returns>
        public ActionResult PurAgree()
        {
            try
            {
                string reason = Request.Form["reason"];
                string id = Request.Form["id"];
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat("update PR_ApplyMaster set progress='{1}' where id ='{0}'", id, 3);
                DataFactory.Database().ExecuteBySql(sb);

                //发送邮件给申请人
                PR_ApplyMaster master = DataFactory.Database().FindEntity<PR_ApplyMaster>(id);

                //向PR_Comment中插入评论
                PR_Comments comment = new PR_Comments();
                comment.id = Guid.NewGuid().ToString();
                comment.parentid = master.ID;
                comment.type = 1;   //0为驳回  1为同意
                comment.datetime = DateTime.Now;
                comment.node = 3;   //
                comment.comment = reason;
                DataFactory.Database().Insert<PR_Comments>(comment);
                string message = "提交成功！单号:" + master.PRNumber + "; " + "申请人:" + master.PersonApply + "; ";

                return Content(new JsonMessage { Success = true, Code = "1", Message = message }.ToString());
            }
            catch (Exception)
            {
                return Content(new JsonMessage { Success = true, Code = "0", Message = "失败" }.ToString());
            }

        }

        /// <summary>
        /// 采购拒绝
        /// </summary>
        /// <returns></returns>
        public ActionResult PurDisAgree()
        {
            try
            {
                string reason = Request.Form["reason"];
                string id = Request.Form["id"];

                List<PR_ApplyItem> items = prApplyBll.GetItemsByIDAndProgress(id, "'2'");
                foreach (var item in items)
                {
                    item.Progress = -1;
                }
                DataFactory.Database().Update(items);

                //发送邮件给申请人
                PR_ApplyMaster master = DataFactory.Database().FindEntity<PR_ApplyMaster>(id);

                //向PR_Comment中插入评论
                PR_Comments comment = new PR_Comments();
                comment.id = Guid.NewGuid().ToString();
                comment.parentid = master.ID;
                comment.type = 0;   //0为驳回  1为同意
                comment.datetime = DateTime.Now;
                comment.node = 3;   //
                comment.comment = reason;
                DataFactory.Database().Insert<PR_Comments>(comment);

                string content = "您的PR申请单被驳回，单号：" + master.PRNumber + "。<br>";
                content += "驳回节点：采购<br>";
                content += "驳回原因：" + reason + "<br>";
                content += "您可以登录协同办公重新编辑和提交。<br>";
                content += "<a href=\"http://localhost:8083\">登录协同办公</a>";

                string email = GetEmailByUserId(master.PersonApplyID);
                if (!TimerTaskManager.isLocal)
                {
                    if (email != null && email.Contains("@herm-archer.com"))
                    {
                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { email }, null, new List<string>() { "kyle.sun@herm-archer.com" }, null, "您的PR申请单被驳回", content);
                    }
                }
                else
                {
                    // HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "kyle.sun@herm-archer.com" }, null, null, null, "您的PR申请单被驳回", content);
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "kyle.sun@herm-archer.com" }, null, null, null, "您的PR申请单被驳回", content);
                }
                string message = "提交成功！单号:" + master.PRNumber + "; " + "申请人:" + master.PersonApply + "; ";

                return Content(new JsonMessage { Success = true, Code = "1", Message = message }.ToString());
            }
            catch (Exception)
            {
                return Content(new JsonMessage { Success = true, Code = "0", Message = "失败" }.ToString());
            }

        }

        #endregion


        public ActionResult SubmitInquiry(PR_ApplyItemInquiry inquiry, string id)
        {
            try
            {
                if (Convert.ToDouble(inquiry.Total) >= 2000)
                {
                    string sql = string.Format(@" select * from Base_CommonAccessory where CommonId='{0}'", id);
                    DataTable dt = DataFactory.Database().FindTableBySql(sql);
                    if (dt.Rows.Count == 0)
                    {
                        return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：请上传报价文件！" }.ToString());
                    }

                }

                string message = "新增成功";
                if (id == "" || id == null)
                {
                    inquiry.ID = Guid.NewGuid().ToString();

                    if (inquiry.IsBest == 1)
                    {
                        //将其他同级询价更改为0
                        StringBuilder sb = new StringBuilder();
                        sb.AppendFormat("update PR_ApplyItemInquiry set IsBest=0 where ParentID='{0}'", inquiry.ParentID);
                        DataFactory.Database().ExecuteBySql(sb);
                    }
                    DataFactory.Database().Insert(inquiry);
                    //prApplyBll.InsertIntoPRApply(applyMaster, itemList);
                }
                else
                {
                    message = "修改成功";
                    inquiry.ID = id;
                    PR_ApplyItemInquiry temp = DataFactory.Database().FindEntity<PR_ApplyItemInquiry>(id);
                    if (inquiry.IsBest == 1)
                    {
                        //将其他同级询价更改为0
                        StringBuilder sb = new StringBuilder();
                        sb.AppendFormat("update PR_ApplyItemInquiry set IsBest=0 where ParentID='{0}'", temp.ParentID);
                        DataFactory.Database().ExecuteBySql(sb);
                    }

                    inquiry.ParentID = temp.ParentID;
                    DataFactory.Database().Update(inquiry);
                }

                return Content(new { Message = message, Code = 1 }.ToJson());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }



        public ActionResult RFQSubmitInquiry(RFQ_ApplyItemInquiry inquiry, string id)
        {
            try
            {
                if (Convert.ToDouble(inquiry.Total) >= 2000)
                {
                    string sql = string.Format(@" select * from Base_CommonAccessory where CommonId='{0}'", id);
                    DataTable dt = DataFactory.Database().FindTableBySql(sql);
                    if (dt.Rows.Count == 0)
                    {
                        return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：请上传报价文件！" }.ToString());
                    }

                }

                string message = "新增成功";
                if (id == "" || id == null)
                {
                    inquiry.ID = Guid.NewGuid().ToString();

                    if (inquiry.IsBest == 1)
                    {
                        //将其他同级询价更改为0
                        StringBuilder sb = new StringBuilder();
                        sb.AppendFormat("update RFQ_ApplyItemInquiry set IsBest=0 where ParentID='{0}'", inquiry.ParentID);
                        DataFactory.Database().ExecuteBySql(sb);
                    }
                    DataFactory.Database().Insert(inquiry);
                    //prApplyBll.InsertIntoPRApply(applyMaster, itemList);
                }
                else
                {
                    message = "修改成功";
                    inquiry.ID = id;
                    RFQ_ApplyItemInquiry temp = DataFactory.Database().FindEntity<RFQ_ApplyItemInquiry>(id);
                    if (inquiry.IsBest == 1)
                    {
                        //将其他同级询价更改为0
                        StringBuilder sb = new StringBuilder();
                        sb.AppendFormat("update RFQ_ApplyItemInquiry set IsBest=0 where ParentID='{0}'", temp.ParentID);
                        DataFactory.Database().ExecuteBySql(sb);
                    }

                    inquiry.ParentID = temp.ParentID;
                    DataFactory.Database().Update(inquiry);
                }

                return Content(new { Message = message, Code = 1 }.ToJson());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult Delete(string id, int table)
        {
            try
            {
                prApplyBll.DeletePRApply(id);
                return Content(new JsonMessage { Success = true, Code = (1).ToString(), Message = "删除成功" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        /// <summary>
        /// 关闭PR
        /// </summary>
        /// <param name="id"></param>
        /// <param name="table"></param>
        /// <returns></returns>
        public ActionResult ClosePR(string id)
        {
            try
            {
                string Message = "关闭失败";
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat("update  PR_ApplyMaster set Closepr ='1'  where   id='{0}'", id);
                int rows = DataFactory.Database().ExecuteBySql(sb);
                if (rows > 0)
                {
                    Message = "关闭成功";

                }
                return Content(new JsonMessage { Success = true, Code = (1).ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        /// <summary>
        /// 个人编辑与保存
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <param name="applyMaster"></param>
        /// <param name="itemList"></param>
        /// <returns></returns>
        public ActionResult SubmitForm(string KeyValue, PR_ApplyMaster applyMaster, List<PR_ApplyItem> itemList)
        {
            try
            {
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                string names = "";
                for (int i = 0; i < itemList.Count; i++)
                {
                    if (i == 0)
                    {
                        names = itemList[i].ForDept.ToString();
                    }
                    if (names != itemList[i].ForDept.ToString())
                    {
                        return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：接受部门必须全部一致!" }.ToString());

                    }
                    if (itemList[i].ForDept.ToString() == "请选择")
                    {
                        return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：请选择部门!" }.ToString());
                    }
                }

                if (KeyValue == "")
                {
                    prApplyBll.InsertIntoPRApply(applyMaster, itemList);
                }
                else
                {
                    applyMaster.ID = KeyValue;
                    prApplyBll.UpdatePRApply(applyMaster, itemList);
                }

                return Content(new { Message = Message, Code = 1 }.ToJson());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }

        }

        public ActionResult GetCodeByCostCenter(string costCenter, string id)
        {
            string sql = string.Format("select costcode from PR_CostSubject where costcenter='{0}'", costCenter);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt != null && dt.Rows.Count > 0)
            {
                return Content(new
                {
                    costCode = dt.Rows[0][0],
                    id = id
                }.ToJson());
            }
            return null;
        }

        #region 审核提交
        /// <summary>
        /// 反射得到实体类的字段名称和值
        /// var dict = GetProperties(model);
        /// </summary>
        /// <typeparam name="T">实体类</typeparam>
        /// <param name="t">实例化</param>
        /// <returns></returns>
        public Dictionary<object, object> GetProperties<T>(T t)
        {
            var ret = new Dictionary<object, object>();
            if (t == null) { return null; }
            PropertyInfo[] properties = t.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
            if (properties.Length <= 0) { return null; }
            foreach (PropertyInfo item in properties)
            {
                string name = item.Name;
                object value = item.GetValue(t, null);

                if (item.PropertyType.IsValueType || item.PropertyType.Name.StartsWith("String"))
                {
                    ret.Add(name, value);
                }
            }
            return ret;
        }
        /// <summary>
        /// 个人提交
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ActionResult PersonSubmit(string id)
        {
            try
            {
                PR_ApplyMaster Master = DataFactory.Database().FindEntity<PR_ApplyMaster>(id.Trim());
                List<PR_ApplyItem> dtItem = prApplyBll.GetItemsByIDAndProgress(id, "'0','-1'");
                //DataFactory.Database().FindList<PR_ApplyItem>("parentid", id.Trim());

                //验证信息是否完整 - 空值验证
                Dictionary<string, string> masterValidate = new Dictionary<string, string>();
                Dictionary<string, string> itemsValidate = new Dictionary<string, string>();

                #region 赋值
                masterValidate.Add("DeptApply", "申请部门");
                masterValidate.Add("PersonApply", "申请人");
                masterValidate.Add("Buyer", "采购");
                masterValidate.Add("CategoryApply", "申请类别");
                masterValidate.Add("CostCenter", "成本中心");

                itemsValidate.Add("PartNum", "物料编号");
                itemsValidate.Add("PartDesc", "名称+规格型号");
                itemsValidate.Add("RequireNum", "数量");
                itemsValidate.Add("Unit", "单位");
                itemsValidate.Add("SubmitDate", "交期");
                itemsValidate.Add("ForDept", "接受部门");
                itemsValidate.Add("CostCenter", "成本中心");
                itemsValidate.Add("CostCode", "费用代码");
                itemsValidate.Add("CheckSubject", "检索科目");
                itemsValidate.Add("SubjectNum", "科目号");
                itemsValidate.Add("Note", "用途");
                itemsValidate.Add("ReasonApply", "申请原因");
                itemsValidate.Add("Consequence", "不做的后果");


                #endregion

                #region 验证
                //验证Master
                Dictionary<object, object> masterDic = GetProperties(Master);
                foreach (var item in masterValidate)
                {
                    if (masterDic[item.Key].ToString().Trim() == "" || masterDic[item.Key].ToString().Trim() == "&nbsp;")
                        return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + item.Value + "未填写" }.ToString());
                }

                if (dtItem.Count == 0)
                    return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：没有填写需要购买的项" }.ToString());

                //验证Items
                for (int i = 0; i < dtItem.Count; i++)
                {
                    Dictionary<object, object> itemsDic = GetProperties(dtItem[i]);
                    foreach (var item in itemsValidate)
                    {
                        if (itemsDic[item.Key] == null || itemsDic[item.Key].ToString().Trim() == "&nbsp;"
                            || itemsDic[item.Key].ToString().Trim() == "")
                            return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + item.Value + "未填写" }.ToString());
                    }
                }
                #endregion

                //邮件内容
                string content = BuildEmail(Master, dtItem);

                //更新PR_Comments
                PR_Comments comment = new PR_Comments();
                comment.id = Guid.NewGuid().ToString();
                comment.parentid = Master.ID;
                comment.type = 0;   //0为保存提交时间  1为保存评论
                comment.datetime = DateTime.Now;
                comment.node = 1;   //
                DataFactory.Database().Insert<PR_Comments>(comment);

                //更新状态
                foreach (var item in dtItem)
                {
                    item.Progress = 1;
                }
                DataFactory.Database().Update(dtItem);

                //string aLink = "您有一份新的PR申请单需要处理。<br><a href=\"http://localhost:8083\">登录协同办公</a>";

                string url = "http://" + Request.Url.Host + ":" + Request.Url.Port + "/PR/PR_Apply/LeaderIndex?id=" + id + "&progress=" + Master.Progress;
                string aLink = "您有一份新的PR申请单需要处理。<br><a href=\"" + url + "\">点击此处处理</a>";

                Dictionary<string, string> purDic = new Dictionary<string, string>();
                purDic.Add("潘", "jeff.pan@herm-archer.com");
                string purEmail = purDic[Master.Buyer];
                string sqls = string.Format(@" select Email from Base_User a where  a.Code=(select top 1 left(Remark,5)  from  Base_DataDictionaryDetail b where DataDictionaryId='e4167fca-58ee-4b7f-b011-891ea8d056a1' and  b.Code=( select top 1 CostCenter from PR_ApplyItem where ParentID='{0}'))", id);

                //发送给主管
                DataTable da = DataFactory.Database().FindTableBySql(sqls);
                string eamil = "kyle.sun@herm-archer.com";
                if (da.Rows.Count > 0)
                {
                    eamil = da.Rows[0]["Email"].ToString();
                }
                Base_User user = DataFactory.Database().FindEntity<Base_User>(Master.PersonApplyID);
                Base_User leader = DataFactory.Database().FindEntity<Base_User>(user.Leader);

                if (!TimerTaskManager.isLocal)
                {
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { eamil }, null, new List<string>() { "kyle.sun@herm-archer.com"}, null, "PR申请单：" + Master.PRNumber + "【待办】", aLink + content);
                }
                else
                {
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "PR申请单：" + Master.PRNumber + "【待办】", aLink + content);
                }
                

                string message = "提交成功！单号:" + Master.PRNumber + "; " + "申请人:" + Master.PersonApply + "; ";

                return Content(new JsonMessage { Success = true, Code = "1", Message = message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult SendToLeader(string id)
        {
            try
            {
                PR_ApplyMaster Master = DataFactory.Database().FindEntity<PR_ApplyMaster>(id.Trim());
                //List<PR_ApplyItem> dtItem = DataFactory.Database().FindList<PR_ApplyItem>("parentid", id.Trim());
                List<PR_ApplyItem> dtItem = prApplyBll.GetItemsByIDAndProgress(id, "'1'");
                //邮件内容
                string content = BuildEmail(Master, dtItem);

                string url = "http://" + Request.Url.Host + ":" + Request.Url.Port + "/PR/PR_Apply/LeaderIndex?id=" + id + "&progress=" + Master.Progress;
                string aLink = "您有一份新的PR申请单需要处理。<br><a href=\"" + url + "\">点击此处处理</a>";


                //发送给主管
                Base_User user = DataFactory.Database().FindEntity<Base_User>(Master.PersonApplyID);
                Base_User leader = DataFactory.Database().FindEntity<Base_User>(user.Leader);
                string sqls = string.Format(@"select Email from Base_User a where  a.Code=(select top 1 left(Remark,5)  from  Base_DataDictionaryDetail b where DataDictionaryId='e4167fca-58ee-4b7f-b011-891ea8d056a1' and  b.Code=( select top 1 CostCenter from PR_ApplyItem where ParentID='{0}'))", id);

                //发送给主管
                DataTable da = DataFactory.Database().FindTableBySql(sqls);
                string eamil = "kyle.sun@herm-archer.com";
                if (da.Rows.Count > 0)
                {
                    eamil = da.Rows[0]["Email"].ToString();
                }

                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { eamil }, null, new List<string> { "Kyle.Sun@herm-archer.com" }, null, "PR申请单：" + Master.PRNumber + "【待办】", aLink + content);
                string message = "发送成功！单号:" + Master.PRNumber + "; " + "申请人:" + Master.PersonApply + "; ";

                return Content(new JsonMessage { Success = true, Code = "1", Message = message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }

        }
        public ActionResult RFQLeaderIndexTo()
        {
            return View();
        }

        public ActionResult RFQSendToLeader(string id, string isceo)
        {
            try
            {
                RFQ_ApplyMaster Master = DataFactory.Database().FindEntity<RFQ_ApplyMaster>(id.Trim());
                List<RFQ_ApplyItem> dtItem = prApplyBll.RFQGetItemsByIDAndProgress(id, "'1'");
                if (isceo == "CEO")
                {

                    //邮件内容
                    string content = RFQBuildEmail(Master, dtItem);

                    string url = "http://" + Request.Url.Host + ":" + Request.Url.Port + "/PR/PR_Apply/RFQLeaderIndexTo?id=" + id + "&progress=" + Master.Progress + "&ceo=" + isceo;
                    string aLink = "您有一份新的报价申请单需要处理。<br><a href=\"" + url + "\">点击此处处理</a>";

                    //tring aLink = "您有一份新的RFQ申请单需要处理。<br>";
                    //发送给CEO

                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Peter.Tang@herm-archer.com" }, null, new List<string> {  "Kyle.Sun@herm-archer.com" }, null, "报价申请单：" + Master.RFQNumber + "【待办】", aLink + content);

                }
                else
                {

                    //邮件内容
                    string content = RFQBuildEmail(Master, dtItem);

                    string url = "http://" + Request.Url.Host + ":" + Request.Url.Port + "/PR/PR_Apply/RFQLeaderIndex?id=" + id + "&progress=" + Master.Progress + "&ceo=" + isceo;
                    string aLink = "您有一份新的报价申请单需要处理。<br><a href=\"" + url + "\">点击此处处理</a>";

                    //tring aLink = "您有一份新的RFQ申请单需要处理。<br>";


                    //发送给主管
                    Base_User user = DataFactory.Database().FindEntity<Base_User>(Master.PersonApplyID);
                    Base_User leader = DataFactory.Database().FindEntity<Base_User>(user.Leader);
                    string sqls = string.Format(@"select Email from Base_User a where  a.Code=(select top 1 left(Remark,5)  from  Base_DataDictionaryDetail b where DataDictionaryId='e4167fca-58ee-4b7f-b011-891ea8d056a1' and  b.Code=( select top 1 CostCenter from RFQ_ApplyItem where ParentID='{0}'))", id);

                    //发送给主管
                    DataTable da = DataFactory.Database().FindTableBySql(sqls);
                    string eamil = "Kyle.Sun@herm-archer.com";
                    if (da.Rows.Count > 0)
                    {
                        eamil = da.Rows[0]["Email"].ToString();
                    }
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { eamil }, null, new List<string> { "Kyle.Sun@herm-archer.com" }, null, "报价申请单：" + Master.RFQNumber + "【待办】", aLink + content);

                }

                string message = "发送成功！单号:" + Master.RFQNumber + "; " + "申请人:" + Master.PersonApply + "; ";

                return Content(new JsonMessage { Success = true, Code = "1", Message = message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }

        }
        //文件下载
        public ActionResult Download(string KeyValue)
        {
            string filepath = "";
            string filename = "";
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"select * from Base_CommonAccessory where CommonId = '{0}'", KeyValue);
            DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
            if (DataHelper.IsExistRows(list))
            {
                filepath = list.Rows[0]["filepath"].ToString();
                filename = list.Rows[0]["filename"].ToString();
            }

            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
            return Content("");
        }
        /// <summary>
        /// 主管提交
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ActionResult LeaderSubmitNew(string id, string reason)
        {
            try
            {
                //发送Email
                PR_ApplyMaster Master = DataFactory.Database().FindEntity<PR_ApplyMaster>(id.Trim());
                List<PR_ApplyItem> dtItem = DataFactory.Database().FindList<PR_ApplyItem>("parentid", id.Trim());

                StringBuilder builder = new StringBuilder("<table border=\"2\" style=\"width: 800px;background-color:#0080BD;\">");
                builder.Append(string.Format("<tr><th colspan=\"12\">PR申请单</th></tr>"));
                builder.Append("<tr>");
                builder.Append(string.Format("<th colspan=\"2\">申请单号</td><td colspan=\"4\">{0}</td>", Master.PRNumber));
                builder.Append(string.Format("<th colspan=\"2\">申请部门</td><td colspan=\"4\">{0}</td>", Master.DeptApply));
                builder.Append("</tr>");
                builder.Append("<tr>");
                builder.Append(string.Format("<th colspan=\"2\">申请人</td><td colspan=\"4\">{0}</td>", Master.PersonApply));
                builder.Append(string.Format("<th colspan=\"2\">申请类别</td><td colspan=\"4\">{0}</td>", Master.CategoryApply));
                builder.Append("</tr>");
                builder.Append("<tr>");
                builder.Append(string.Format("<th colspan=\"2\">申请时间</td><td colspan=\"4\">{0}</td>", Convert.ToDateTime(Master.Date).ToString("yyyy-MM-dd")));
                builder.Append("</tr>");

                builder.Append("<tr><td colspan=\"12\"><table border=\"2\"  style=\"width: 800px;border-collapse:collapse;background-color:#2B94DE;\" > ");


                for (int i = 0; i < dtItem.Count; i++)
                {
                    builder.Append("<tr colspan=\"13\">");
                    builder.Append("<th>物料编号</th><th>描述</th><th>数量</th><th>单位</th><th>交期</th><th>受益部门</th><th>成本中心</th>");
                    builder.Append("<th>检索科目</th><th>科目号</th><th>项目号</th><th>备注</th><th>申请原因</th><th>不做的后果</th>");
                    builder.Append("</tr>");

                    builder.Append("<tr>");
                    builder.Append("<td>" + dtItem[i].PartNum + "</td>");
                    builder.Append("<td>" + dtItem[i].PartDesc + "</td>");
                    builder.Append("<td>" + dtItem[i].RequireNum + "</td>");
                    builder.Append("<td>" + dtItem[i].Unit + "</td>");
                    builder.Append("<td>" + dtItem[i].SubmitDate + "</td>");
                    builder.Append("<td>" + dtItem[i].ForDept + "</td>");
                    builder.Append("<td>" + dtItem[i].CostCenter + "</td>");
                    builder.Append("<td>" + dtItem[i].CheckSubject + "</td>");
                    builder.Append("<td>" + dtItem[i].SubjectNum + "</td>");
                    builder.Append("<td>" + dtItem[i].ProjectNum + "</td>");
                    builder.Append("<td>" + dtItem[i].Note + "</td>");
                    builder.Append("<td>" + dtItem[i].ReasonApply + "</td>");
                    builder.Append("<td>" + dtItem[i].Consequence + "</td>");
                    builder.Append("</tr>");
                    builder.Append("<tr>");
                    //添加三级表格Table
                    builder.Append("<td colspan=\"13\">");
                    builder.Append(BuildInquiryTable(DataFactory.Database().FindList<PR_ApplyItemInquiry>("parentid", dtItem[i].ID), ""));
                    builder.Append("</td>");
                    builder.Append("</tr>");
                }

                builder.Append("</table></td></tr>");

                builder.Append("</table>");

                //更新PR_Comments
                PR_Comments comment = new PR_Comments();
                comment.id = Guid.NewGuid().ToString();
                comment.parentid = Master.ID;
                comment.type = 0;   //0为保存提交时间  1为保存评论
                comment.datetime = DateTime.Now;
                comment.node = 3;   //
                comment.comment = reason;
                DataFactory.Database().Insert<PR_Comments>(comment);

                //更新状态
                Master.Progress = 3;
                DataFactory.Database().Update(Master);
                string url = "http://" + Request.Url.Host + ":" + Request.Url.Port + "/PR/PR_Apply/FinIndex?id=" + id + "&progress=" + Master.Progress;

                string aLink = "您有一份新的PR申请单需要处理。<br><a href=\"" + url + "\">点击此处处理</a>";

                //发送给财务
                if (!TimerTaskManager.isLocal)
                {
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "lingxian.shen@herm-archer.com" }, null, new List<string>() { "kyle.sun@herm-archer.com" }, null, "PR申请单：" + Master.PRNumber + "【待办】", aLink + builder.ToString());
                }
                else
                {
                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "PR申请单：" + Master.PRNumber + "【待办】", aLink + builder.ToString());
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "PR申请单：" + Master.PRNumber + "【待办】", aLink + builder.ToString());
                }

                string message = "提交成功！单号:" + Master.PRNumber + "; " + "申请人:" + Master.PersonApply + "; ";

                return Content(new JsonMessage { Success = true, Code = "1", Message = message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }


        public ActionResult ExportExcel(string prNumber)
        {
            prNumber = Request.Form["prNum"];
            System.Web.HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
            System.Web.HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.UTF8;
            System.Web.HttpContext.Current.Response.Charset = "Utf-8";
            System.Web.HttpContext.Current.Response.AppendHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("test" + ".xls", System.Text.Encoding.UTF8));
            StringBuilder sbHtml = new StringBuilder();
            sbHtml.AppendLine("<meta http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\">");

            PR_ApplyMaster Master = DataFactory.Database().FindEntity<PR_ApplyMaster>("PRNumber", prNumber);
            List<PR_ApplyItem> dtItem = DataFactory.Database().FindList<PR_ApplyItem>("parentid", Master.ID.Trim());

            StringBuilder builder = new StringBuilder("<table border=\"2\" style=\"width: 800px;background-color: #0080BD;\">");
            builder.Append(string.Format("<tr><th colspan=\"12\">PR申请单</th></tr>"));
            builder.Append("<tr>");
            builder.Append(string.Format("<th colspan=\"2\">申请单号</td><td colspan=\"4\">{0}</td>", Master.PRNumber));
            builder.Append(string.Format("<th colspan=\"2\">申请部门</td><td colspan=\"4\">{0}</td>", Master.DeptApply));
            builder.Append("</tr>");
            builder.Append("<tr>");
            builder.Append(string.Format("<th colspan=\"2\">申请人</td><td colspan=\"4\">{0}</td>", Master.PersonApply));
            builder.Append(string.Format("<th colspan=\"2\">申请类别</td><td colspan=\"4\">{0}</td>", Master.CategoryApply));
            builder.Append("</tr>");
            builder.Append("<tr>");
            builder.Append(string.Format("<th colspan=\"2\">申请时间</td><td colspan=\"4\">{0}</td>", Convert.ToDateTime(Master.Date).ToString("yyyy-MM-dd")));
            builder.Append("</tr>");

            builder.Append("<tr><td colspan=\"12\"><table border=\"2\"  style=\"width: 800px;border-collapse:collapse;background-color:#2B94DE;\" > ");


            for (int i = 0; i < dtItem.Count; i++)
            {
                builder.Append("<tr colspan=\"13\">");
                builder.Append("<th>物料编号</th><th>描述</th><th>数量</th><th>单位</th><th>交期</th><th>受益部门</th><th>成本中心</th>");
                builder.Append("<th>检索科目</th><th>科目号</th><th>项目号</th><th>备注</th><th>申请原因</th><th>不做的后果</th>");
                builder.Append("</tr>");

                builder.Append("<tr>");
                builder.Append("<td>" + dtItem[i].PartNum + "</td>");
                builder.Append("<td>" + dtItem[i].PartDesc + "</td>");
                builder.Append("<td>" + dtItem[i].RequireNum + "</td>");
                builder.Append("<td>" + dtItem[i].Unit + "</td>");
                builder.Append("<td>" + dtItem[i].SubmitDate + "</td>");
                builder.Append("<td>" + dtItem[i].ForDept + "</td>");
                builder.Append("<td>" + dtItem[i].CostCenter + "</td>");
                builder.Append("<td>" + dtItem[i].CheckSubject + "</td>");
                builder.Append("<td>" + dtItem[i].SubjectNum + "</td>");
                builder.Append("<td>" + dtItem[i].ProjectNum + "</td>");
                builder.Append("<td>" + dtItem[i].Note + "</td>");
                builder.Append("<td>" + dtItem[i].ReasonApply + "</td>");
                builder.Append("<td>" + dtItem[i].Consequence + "</td>");
                builder.Append("</tr>");
                builder.Append("<tr>");
                //添加三级表格Table
                builder.Append("<td colspan=\"13\">");
                List<PR_ApplyItemInquiry> inquiryList = new List<PR_ApplyItemInquiry>();
                inquiryList = DataFactory.Database().FindList<PR_ApplyItemInquiry>("parentid", dtItem[i].ID);
                if (inquiryList.Count == 0)
                {
                    return Content(new JsonMessage { Success = false, Code = "-1", Message = "当前存在未添加询价的项目" }.ToString());
                }
                builder.Append(BuildInquiryTable(inquiryList, ""));
                builder.Append("</td>");
                builder.Append("</tr>");
            }

            builder.Append("</table></td></tr>");

            builder.Append("</table>");
            sbHtml.Append(builder.ToString());
            System.Web.HttpContext.Current.Response.Write(sbHtml.ToString());
            System.Web.HttpContext.Current.Response.End();
            return Content("");
        }

        /// <summary>
        /// 采购提交
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ActionResult PurSubmit(string id)
        {
            try
            {
                //发送Email
                PR_ApplyMaster Master = DataFactory.Database().FindEntity<PR_ApplyMaster>(id.Trim());
                List<PR_ApplyItem> dtItem = prApplyBll.GetItemsByIDAndProgress(id, "2");

                if (dtItem.Count == 0)
                {
                    return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：当前没有可以提交的项。" }.ToString());
                }

                StringBuilder builder = new StringBuilder("<table border=\"2\" style=\"width:800px;background-color:#0060B3;\">");
                builder.Append(string.Format("<tr><th colspan=\"12\">PR申请单</th></tr>"));
                builder.Append("<tr>");
                builder.Append(string.Format("<th colspan=\"2\">申请单号</td><td colspan=\"4\">{0}</td>", Master.PRNumber));
                builder.Append(string.Format("<th colspan=\"2\">申请部门</td><td colspan=\"4\">{0}</td>", Master.DeptApply));
                builder.Append("</tr>");
                builder.Append("<tr>");
                builder.Append(string.Format("<th colspan=\"2\">申请人</td><td colspan=\"4\">{0}</td>", Master.PersonApply));
                builder.Append(string.Format("<th colspan=\"2\">申请类别</td><td colspan=\"4\">{0}</td>", Master.CategoryApply));
                builder.Append("</tr>");
                builder.Append("<tr>");
                if (Master.Buyer == "李")
                {
                    builder.Append(string.Format("<th colspan=\"2\">采购</td><td colspan=\"4\">{0}</td>", "生产性采购"));
                }
                else
                {
                    builder.Append(string.Format("<th colspan=\"2\">采购</td><td colspan=\"4\">{0}</td>", "非生产性采购"));
                }
                builder.Append(string.Format("<th colspan=\"2\">申请时间</td><td colspan=\"4\">{0}</td>", Convert.ToDateTime(Master.Date).ToString("yyyy-MM-dd")));
                builder.Append("</tr>");

                builder.Append("<tr><td colspan=\"12\"><table border=\"2\"  style=\"width: 800px;border-collapse:collapse;background-color:#2B94DE;\" > ");


                for (int i = 0; i < dtItem.Count; i++)
                {
                    builder.Append("<tr colspan=\"13\">");
                    builder.Append("<th>物料编号</th><th>描述</th><th>数量</th><th>单位</th><th>交期</th><th>受益部门</th><th>成本中心</th>");
                    builder.Append("<th>检索科目</th><th>科目号</th><th>项目号</th><th>备注</th><th>申请原因</th><th>不做的后果</th>");
                    builder.Append("</tr>");

                    builder.Append("<tr>");
                    builder.Append("<td>" + dtItem[i].PartNum + "</td>");
                    builder.Append("<td>" + dtItem[i].PartDesc + "</td>");
                    builder.Append("<td>" + dtItem[i].RequireNum + "</td>");
                    builder.Append("<td>" + dtItem[i].Unit + "</td>");
                    builder.Append("<td>" + dtItem[i].SubmitDate + "</td>");
                    builder.Append("<td>" + dtItem[i].ForDept + "</td>");
                    builder.Append("<td>" + dtItem[i].CostCenter + "</td>");
                    builder.Append("<td>" + dtItem[i].CheckSubject + "</td>");
                    builder.Append("<td>" + dtItem[i].SubjectNum + "</td>");
                    builder.Append("<td>" + dtItem[i].ProjectNum + "</td>");
                    builder.Append("<td>" + dtItem[i].Note + "</td>");
                    builder.Append("<td>" + dtItem[i].ReasonApply + "</td>");
                    builder.Append("<td>" + dtItem[i].Consequence + "</td>");
                    builder.Append("</tr>");
                    builder.Append("<tr>");
                    //添加三级表格Table
                    builder.Append("<td colspan=\"13\">");
                    List<PR_ApplyItemInquiry> inquiryList = new List<PR_ApplyItemInquiry>();
                    inquiryList = DataFactory.Database().FindList<PR_ApplyItemInquiry>("parentid", dtItem[i].ID);
                    if (inquiryList.Count == 0)
                    {
                        return Content(new JsonMessage { Success = false, Code = "-1", Message = "当前存在未添加询价的项目" }.ToString());
                    }
                    builder.Append(BuildInquiryTable(inquiryList, ""));
                    builder.Append("</td>");
                    builder.Append("</tr>");
                }

                builder.Append("</table></td></tr>");

                builder.Append("</table>");

                //更新PR_Comments
                PR_Comments comment = new PR_Comments();
                comment.id = Guid.NewGuid().ToString();
                comment.parentid = Master.ID;
                comment.type = 0;   //0为保存提交时间  1为保存评论
                comment.datetime = DateTime.Now;
                comment.node = 4;   //
                DataFactory.Database().Insert<PR_Comments>(comment);

                //更新状态
                foreach (var item in dtItem)
                {
                    item.Progress = 3;
                }
                DataFactory.Database().Update(dtItem);
                string url = "http://" + Request.Url.Host + ":" + Request.Url.Port + "/PR/PR_Apply/FinIndex?id=" + id;

                string aLink = "您有一份新的PR申请单需要处理。<br><a href=\"" + url + "\">点击此处处理</a><br><br>请相关采购组织开会。";

                //发送给财务
                Base_User user = DataFactory.Database().FindEntity<Base_User>(Master.PersonApplyID);
                Base_User leader = DataFactory.Database().FindEntity<Base_User>(user.Leader);
                // string email = prApplyBll.purDic[Master.Buyer.Trim()];  //采购

                if (!TimerTaskManager.isLocal)
                {
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "lingxian.shen@herm-archer.com" },
                        new List<string> { "kyle.sun@herm-archer.com" }, null, "PR申请单：" + Master.PRNumber + "【待办】", aLink + builder.ToString());
                }
                else
                {
                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "PR申请单：" + Master.PRNumber + "【待办】", aLink + builder.ToString());
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "PR申请单：" + Master.PRNumber + "【待办】", aLink + builder.ToString());
                }

                string message = "提交成功！单号:" + Master.PRNumber + "; " + "申请人:" + Master.PersonApply + "; ";

                return Content(new JsonMessage { Success = true, Code = "1", Message = message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }




        public void RFQPurSubmit(string id)
        {
            try
            {
                //发送Email
                PR_ApplyMaster Master = DataFactory.Database().FindEntity<PR_ApplyMaster>(id.Trim());
                List<PR_ApplyItem> dtItem = prApplyBll.RFQGetItemsByIDAndProgress(id);
                StringBuilder builder = new StringBuilder("<table border=\"2\" style=\"width:800px;background-color:#0060B3;\">");
                builder.Append(string.Format("<tr><th colspan=\"12\">PR申请单</th></tr>"));
                builder.Append("<tr>");
                builder.Append(string.Format("<th colspan=\"2\">申请单号</td><td colspan=\"4\">{0}</td>", Master.PRNumber));
                builder.Append(string.Format("<th colspan=\"2\">申请部门</td><td colspan=\"4\">{0}</td>", Master.DeptApply));
                builder.Append("</tr>");
                builder.Append("<tr>");
                builder.Append(string.Format("<th colspan=\"2\">申请人</td><td colspan=\"4\">{0}</td>", Master.PersonApply));
                builder.Append(string.Format("<th colspan=\"2\">申请类别</td><td colspan=\"4\">{0}</td>", Master.CategoryApply));
                builder.Append("</tr>");
                builder.Append("<tr>");
                if (Master.Buyer == "李")
                {
                    builder.Append(string.Format("<th colspan=\"2\">采购</td><td colspan=\"4\">{0}</td>", "生产性采购"));
                }
                else
                {
                    builder.Append(string.Format("<th colspan=\"2\">采购</td><td colspan=\"4\">{0}</td>", "非生产性采购"));
                }
                builder.Append(string.Format("<th colspan=\"2\">申请时间</td><td colspan=\"4\">{0}</td>", Convert.ToDateTime(Master.Date).ToString("yyyy-MM-dd")));
                builder.Append("</tr>");

                builder.Append("<tr><td colspan=\"12\"><table border=\"2\"  style=\"width: 800px;border-collapse:collapse;background-color:#2B94DE;\" > ");


                for (int i = 0; i < dtItem.Count; i++)
                {
                    builder.Append("<tr colspan=\"13\">");
                    builder.Append("<th>物料编号</th><th>描述</th><th>数量</th><th>单位</th><th>交期</th><th>受益部门</th><th>成本中心</th>");
                    builder.Append("<th>检索科目</th><th>科目号</th><th>项目号</th><th>备注</th><th>申请原因</th><th>不做的后果</th>");
                    builder.Append("</tr>");

                    builder.Append("<tr>");
                    builder.Append("<td>" + dtItem[i].PartNum + "</td>");
                    builder.Append("<td>" + dtItem[i].PartDesc + "</td>");
                    builder.Append("<td>" + dtItem[i].RequireNum + "</td>");
                    builder.Append("<td>" + dtItem[i].Unit + "</td>");
                    builder.Append("<td>" + dtItem[i].SubmitDate + "</td>");
                    builder.Append("<td>" + dtItem[i].ForDept + "</td>");
                    builder.Append("<td>" + dtItem[i].CostCenter + "</td>");
                    builder.Append("<td>" + dtItem[i].CheckSubject + "</td>");
                    builder.Append("<td>" + dtItem[i].SubjectNum + "</td>");
                    builder.Append("<td>" + dtItem[i].ProjectNum + "</td>");
                    builder.Append("<td>" + dtItem[i].Note + "</td>");
                    builder.Append("<td>" + dtItem[i].ReasonApply + "</td>");
                    builder.Append("<td>" + dtItem[i].Consequence + "</td>");
                    builder.Append("</tr>");
                    builder.Append("<tr>");
                    //添加三级表格Table
                    builder.Append("<td colspan=\"13\">");
                    List<PR_ApplyItemInquiry> inquiryList = new List<PR_ApplyItemInquiry>();
                    inquiryList = DataFactory.Database().FindList<PR_ApplyItemInquiry>("parentid", dtItem[i].ID);
                    builder.Append(BuildInquiryTable(inquiryList, ""));
                    builder.Append("</td>");
                    builder.Append("</tr>");
                }

                builder.Append("</table></td></tr>");

                builder.Append("</table>");

                //更新PR_Comments
                PR_Comments comment = new PR_Comments();
                comment.id = Guid.NewGuid().ToString();
                comment.parentid = Master.ID;
                comment.type = 0;   //0为保存提交时间  1为保存评论
                comment.datetime = DateTime.Now;
                comment.node = 4;   //
                DataFactory.Database().Insert<PR_Comments>(comment);

                //更新状态
                foreach (var item in dtItem)
                {
                    item.Progress = 3;
                }
                DataFactory.Database().Update(dtItem);
                string url = "http://" + Request.Url.Host + ":" + Request.Url.Port + "/PR/PR_Apply/FinIndex?id=" + id;

                string aLink = "您有一份新的PR申请单需要处理。<br><a href=\"" + url + "\">点击此处处理</a><br><br>请相关采购组织开会。";

                //发送给财务
                Base_User user = DataFactory.Database().FindEntity<Base_User>(Master.PersonApplyID);
                Base_User leader = DataFactory.Database().FindEntity<Base_User>(user.Leader);
                // string email = prApplyBll.purDic[Master.Buyer.Trim()];  //采购

                if (!TimerTaskManager.isLocal)
                {
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "lingxian.shen@herm-archer.com" },
                        new List<string> { "kyle.sun@herm-archer.com"}, null, "PR申请单：" + Master.PRNumber + "【待办】", aLink + builder.ToString());
                }
                else
                {
                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "PR申请单：" + Master.PRNumber + "【待办】", aLink + builder.ToString());
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "PR申请单：" + Master.PRNumber + "【待办】", aLink + builder.ToString());
                }

                string message = "提交成功！单号:" + Master.PRNumber + "; " + "申请人:" + Master.PersonApply + "; ";

            }
            catch (Exception )
            {
            }
        }

        /// <summary>
        /// 发送邮件给财务
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ActionResult SendToFin(string id)
        {
            try
            {
                //发送Email
                PR_ApplyMaster Master = DataFactory.Database().FindEntity<PR_ApplyMaster>(id.Trim());
                //List<PR_ApplyItem> dtItem = DataFactory.Database().FindList<PR_ApplyItem>("parentid", id.Trim());
                List<PR_ApplyItem> dtItem = prApplyBll.GetItemsByIDAndProgress(id, "'3'");

                StringBuilder builder = new StringBuilder("<table border=\"2\" style=\"width: 800px;background-color: #0080BD;\">");
                builder.Append(string.Format("<tr><th colspan=\"12\">PR申请单</th></tr>"));
                builder.Append("<tr>");
                builder.Append(string.Format("<th colspan=\"2\">申请单号</td><td colspan=\"4\">{0}</td>", Master.PRNumber));
                builder.Append(string.Format("<th colspan=\"2\">申请部门</td><td colspan=\"4\">{0}</td>", Master.DeptApply));
                builder.Append("</tr>");
                builder.Append("<tr>");
                builder.Append(string.Format("<th colspan=\"2\">申请人</td><td colspan=\"4\">{0}</td>", Master.PersonApply));
                builder.Append(string.Format("<th colspan=\"2\">申请类别</td><td colspan=\"4\">{0}</td>", Master.CategoryApply));
                builder.Append("</tr>");
                builder.Append("<tr>");
                builder.Append(string.Format("<th colspan=\"2\">申请时间</td><td colspan=\"4\">{0}</td>", Convert.ToDateTime(Master.Date).ToString("yyyy-MM-dd")));
                builder.Append("</tr>");

                builder.Append("<tr><td colspan=\"12\"><table border=\"2\"  style=\"width: 800px;border-collapse:collapse;background-color:#2B94DE;\" > ");


                for (int i = 0; i < dtItem.Count; i++)
                {
                    builder.Append("<tr colspan=\"13\">");
                    builder.Append("<th>物料编号</th><th>描述</th><th>数量</th><th>单位</th><th>交期</th><th>受益部门</th><th>成本中心</th>");
                    builder.Append("<th>检索科目</th><th>科目号</th><th>项目号</th><th>备注</th><th>申请原因</th><th>不做的后果</th>");
                    builder.Append("</tr>");

                    builder.Append("<tr>");
                    builder.Append("<td>" + dtItem[i].PartNum + "</td>");
                    builder.Append("<td>" + dtItem[i].PartDesc + "</td>");
                    builder.Append("<td>" + dtItem[i].RequireNum + "</td>");
                    builder.Append("<td>" + dtItem[i].Unit + "</td>");
                    builder.Append("<td>" + dtItem[i].SubmitDate + "</td>");
                    builder.Append("<td>" + dtItem[i].ForDept + "</td>");
                    builder.Append("<td>" + dtItem[i].CostCenter + "</td>");
                    builder.Append("<td>" + dtItem[i].CheckSubject + "</td>");
                    builder.Append("<td>" + dtItem[i].SubjectNum + "</td>");
                    builder.Append("<td>" + dtItem[i].ProjectNum + "</td>");
                    builder.Append("<td>" + dtItem[i].Note + "</td>");
                    builder.Append("<td>" + dtItem[i].ReasonApply + "</td>");
                    builder.Append("<td>" + dtItem[i].Consequence + "</td>");
                    builder.Append("</tr>");
                    builder.Append("<tr>");
                    //添加三级表格Table
                    builder.Append("<td colspan=\"13\">");
                    List<PR_ApplyItemInquiry> inquiryList = new List<PR_ApplyItemInquiry>();
                    inquiryList = DataFactory.Database().FindList<PR_ApplyItemInquiry>("parentid", dtItem[i].ID);
                    if (inquiryList.Count == 0)
                    {
                        return Content(new JsonMessage { Success = false, Code = "-1", Message = "当前存在未添加询价的项目" }.ToString());
                    }
                    builder.Append(BuildInquiryTable(inquiryList, ""));
                    builder.Append("</td>");
                    builder.Append("</tr>");
                }

                builder.Append("</table></td></tr>");

                builder.Append("</table>");



                string url = "http://" + Request.Url.Host + ":" + Request.Url.Port + "/PR/PR_Apply/FinIndex?id=" + id;

                string aLink = "您有一份新的PR申请单需要处理。<br><a href=\"" + url + "\">点击此处处理</a>";

                //发送给财务
                //string leaderSql = string.Format("select * from base_user where userid='{0}'" , ManageProvider.Provider.Current().UserId);
                Base_User user = DataFactory.Database().FindEntity<Base_User>(Master.PersonApplyID);
                Base_User leader = DataFactory.Database().FindEntity<Base_User>(user.Leader);

                string finEmail = "lingxian.shen@herm-archer.com";
                string email = prApplyBll.purDic[Master.Buyer.Trim()];  //采购
                if (!TimerTaskManager.isLocal)
                {
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { email }, new List<string> { finEmail },
                        new List<string> { "kyle.sun@herm-archer.com"}, null, "PR申请单：" + Master.PRNumber + "【待办】", aLink + builder.ToString());
                }
                else
                {
                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "PR申请单：" + Master.PRNumber + "【待办】", aLink + builder.ToString());
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "PR申请单：" + Master.PRNumber + "【待办】", aLink + builder.ToString());
                }

                string message = "发送成功！单号:" + Master.PRNumber + "; " + "申请人:" + Master.PersonApply + "; ";

                return Content(new JsonMessage { Success = true, Code = "1", Message = message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        /// <summary>
        /// 主管提交
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ActionResult LeaderSubmit(string id, string reason)
        {
            try
            {
                //发送Email
                PR_ApplyMaster Master = DataFactory.Database().FindEntity<PR_ApplyMaster>(id.Trim());
                List<PR_ApplyItem> dtItem = DataFactory.Database().FindList<PR_ApplyItem>("parentid", id.Trim());

                StringBuilder builder = new StringBuilder("<table border=\"2\" style=\"width: 800px;background-color:#0080BD;\">");
                builder.Append(string.Format("<tr><th colspan=\"12\">PR申请单</th></tr>"));
                builder.Append("<tr>");
                builder.Append(string.Format("<th colspan=\"2\">申请单号</td><td colspan=\"4\">{0}</td>", Master.PRNumber));
                builder.Append(string.Format("<th colspan=\"2\">申请部门</td><td colspan=\"4\">{0}</td>", Master.DeptApply));
                builder.Append("</tr>");
                builder.Append("<tr>");
                builder.Append(string.Format("<th colspan=\"2\">申请人</td><td colspan=\"4\">{0}</td>", Master.PersonApply));
                builder.Append(string.Format("<th colspan=\"2\">申请类别</td><td colspan=\"4\">{0}</td>", Master.CategoryApply));
                builder.Append("</tr>");
                builder.Append("<tr>");
                builder.Append(string.Format("<th colspan=\"2\">申请时间</td><td colspan=\"4\">{0}</td>", Convert.ToDateTime(Master.Date).ToString("yyyy-MM-dd")));
                builder.Append("</tr>");

                builder.Append("<tr><td colspan=\"12\"><table border=\"2\"  style=\"width: 800px;border-collapse:collapse;background-color:#2B94DE;\" > ");


                for (int i = 0; i < dtItem.Count; i++)
                {
                    builder.Append("<tr colspan=\"13\">");
                    builder.Append("<th>物料编号</th><th>描述</th><th>数量</th><th>单位</th><th>交期</th><th>受益部门</th><th>成本中心</th>");
                    builder.Append("<th>检索科目</th><th>科目号</th><th>项目号</th><th>备注</th><th>申请原因</th><th>不做的后果</th>");
                    builder.Append("</tr>");

                    builder.Append("<tr>");
                    builder.Append("<td>" + dtItem[i].PartNum + "</td>");
                    builder.Append("<td>" + dtItem[i].PartDesc + "</td>");
                    builder.Append("<td>" + dtItem[i].RequireNum + "</td>");
                    builder.Append("<td>" + dtItem[i].Unit + "</td>");
                    builder.Append("<td>" + dtItem[i].SubmitDate + "</td>");
                    builder.Append("<td>" + dtItem[i].ForDept + "</td>");
                    builder.Append("<td>" + dtItem[i].CostCenter + "</td>");
                    builder.Append("<td>" + dtItem[i].CheckSubject + "</td>");
                    builder.Append("<td>" + dtItem[i].SubjectNum + "</td>");
                    builder.Append("<td>" + dtItem[i].ProjectNum + "</td>");
                    builder.Append("<td>" + dtItem[i].Note + "</td>");
                    builder.Append("<td>" + dtItem[i].ReasonApply + "</td>");
                    builder.Append("<td>" + dtItem[i].Consequence + "</td>");
                    builder.Append("</tr>");
                    builder.Append("<tr>");
                    //添加三级表格Table
                    builder.Append("<td colspan=\"13\">");
                    builder.Append(BuildInquiryTable(DataFactory.Database().FindList<PR_ApplyItemInquiry>("parentid", dtItem[i].ID), ""));
                    builder.Append("</td>");
                    builder.Append("</tr>");
                }

                builder.Append("</table></td></tr>");

                builder.Append("</table>");

                //更新PR_Comments
                PR_Comments comment = new PR_Comments();
                comment.id = Guid.NewGuid().ToString();
                comment.parentid = Master.ID;
                comment.type = 0;   //0为保存提交时间  1为保存评论
                comment.datetime = DateTime.Now;
                comment.node = 3;   //
                comment.comment = reason;
                DataFactory.Database().Insert<PR_Comments>(comment);

                //更新状态
                Master.Progress = 3;
                DataFactory.Database().Update(Master);
                string url = "http://" + Request.Url.Host + ":" + Request.Url.Port + "/PR/PR_Apply/FinIndex?id=" + id + "&progress=" + Master.Progress;

                string aLink = "您有一份新的PR申请单需要处理。<br><a href=\"" + url + "\">点击此处处理</a>";

                //发送给财务
                if (!TimerTaskManager.isLocal)
                {
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "lingxian.shen@herm-archer.com" }, null, null, null, "PR申请单：" + Master.PRNumber + "【待办】", aLink + builder.ToString());
                }
                else
                {
                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "PR申请单：" + Master.PRNumber + "【待办】", aLink + builder.ToString());
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "PR申请单：" + Master.PRNumber + "【待办】", aLink + builder.ToString());
                }

                string message = "提交成功！单号:" + Master.PRNumber + "; " + "申请人:" + Master.PersonApply + "; ";

                return Content(new JsonMessage { Success = true, Code = "1", Message = message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        /// <summary>
        /// 财务批准
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ActionResult FinSubmit(string id, string reason)
        {
            try
            {
                //发送Email
                PR_ApplyMaster Master = DataFactory.Database().FindEntity<PR_ApplyMaster>(id.Trim());
                List<PR_ApplyItem> dtItem = DataFactory.Database().FindList<PR_ApplyItem>("parentid", id.Trim());

                StringBuilder builder = new StringBuilder("<table border=\"2\" style=\"width: 800px;background-color:#0080BD;\">");
                builder.Append(string.Format("<tr><th colspan=\"12\">PR申请单</th></tr>"));
                builder.Append("<tr>");
                builder.Append(string.Format("<th colspan=\"2\">申请单号</td><td colspan=\"4\">{0}</td>", Master.PRNumber));
                builder.Append(string.Format("<th colspan=\"2\">申请部门</td><td colspan=\"4\">{0}</td>", Master.DeptApply));
                builder.Append("</tr>");
                builder.Append("<tr>");
                builder.Append(string.Format("<th colspan=\"2\">申请人</td><td colspan=\"4\">{0}</td>", Master.PersonApply));
                builder.Append(string.Format("<th colspan=\"2\">申请类别</td><td colspan=\"4\">{0}</td>", Master.CategoryApply));
                builder.Append("</tr>");
                builder.Append("<tr>");
                builder.Append(string.Format("<th colspan=\"2\">申请时间</td><td colspan=\"4\">{0}</td>", Convert.ToDateTime(Master.Date).ToString("yyyy-MM-dd")));
                builder.Append("</tr>");

                builder.Append("<tr><td colspan=\"12\"><table border=\"2\"  style=\"width: 800px;border-collapse:collapse;background-color:#2B94DE;\" > ");


                for (int i = 0; i < dtItem.Count; i++)
                {
                    builder.Append("<tr colspan=\"13\">");
                    builder.Append("<th>物料编号</th><th>描述</th><th>数量</th><th>单位</th><th>交期</th><th>受益部门</th><th>成本中心</th>");
                    builder.Append("<th>检索科目</th><th>科目号</th><th>项目号</th><th>备注</th><th>申请原因</th><th>不做的后果</th>");
                    builder.Append("</tr>");

                    builder.Append("<tr>");
                    builder.Append("<td>" + dtItem[i].PartNum + "</td>");
                    builder.Append("<td>" + dtItem[i].PartDesc + "</td>");
                    builder.Append("<td>" + dtItem[i].RequireNum + "</td>");
                    builder.Append("<td>" + dtItem[i].Unit + "</td>");
                    builder.Append("<td>" + dtItem[i].SubmitDate + "</td>");
                    builder.Append("<td>" + dtItem[i].ForDept + "</td>");
                    builder.Append("<td>" + dtItem[i].CostCenter + "</td>");
                    builder.Append("<td>" + dtItem[i].CheckSubject + "</td>");
                    builder.Append("<td>" + dtItem[i].SubjectNum + "</td>");
                    builder.Append("<td>" + dtItem[i].ProjectNum + "</td>");
                    builder.Append("<td>" + dtItem[i].Note + "</td>");
                    builder.Append("<td>" + dtItem[i].ReasonApply + "</td>");
                    builder.Append("<td>" + dtItem[i].Consequence + "</td>");
                    builder.Append("</tr>");
                    builder.Append("<tr>");
                    //添加三级表格Table
                    builder.Append("<td colspan=\"13\">");
                    builder.Append(BuildInquiryTable(DataFactory.Database().FindList<PR_ApplyItemInquiry>("parentid", dtItem[i].ID), ""));
                    builder.Append("</td>");
                    builder.Append("</tr>");
                }

                builder.Append("</table></td></tr>");

                builder.Append("</table>");

                //更新PR_Comments
                PR_Comments comment = new PR_Comments();
                comment.id = Guid.NewGuid().ToString();
                comment.parentid = Master.ID;
                comment.type = 0;   //0为保存提交时间  1为保存评论
                comment.datetime = DateTime.Now;
                comment.node = 4;   //
                comment.comment = reason;
                DataFactory.Database().Insert<PR_Comments>(comment);

                //更新状态
                Master.Progress = 4;
                DataFactory.Database().Update(Master);
                string url = "http://" + Request.Url.Host + ":" + Request.Url.Port + "/PR/PR_Apply/CEOIndex?id=" + id;
                string aLink = "您有一份新的PR申请单需要处理。<br><a href=\"" + url + "\">点击此处处理</a>";
                //发送给CEO
                if (!TimerTaskManager.isLocal)
                {
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Peter.Tang@herm-archer.com" }, null, null, null, "PR申请单：" + Master.PRNumber + "【待办】", aLink + builder.ToString());
                }
                else
                {
                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "PR申请单：" + Master.PRNumber + "【待办】", aLink + builder.ToString());
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "PR申请单：" + Master.PRNumber + "【待办】", aLink + builder.ToString());
                }

                string message = "提交成功！单号:" + Master.PRNumber + "; " + "申请人:" + Master.PersonApply + "; ";

                return Content(new JsonMessage { Success = true, Code = "1", Message = message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }

        }

        /// <summary>
        /// CEO提交
        /// </summary>
        /// <param name="ids">所有被批准的项</param>
        /// <returns></returns>
        public ActionResult SubmitCEOApproval(List<string> ids, string topId, string reason)
        {
            try
            {
                //更改当前进度
                PR_ApplyMaster master = DataFactory.Database().FindEntity<PR_ApplyMaster>(topId);
                master.Date = DateTime.Now;
                master.Progress = 5;    //CEO审核完成
                DataFactory.Database().Update<PR_ApplyMaster>(master);

                //更新PR_Comments
                PR_Comments comment = new PR_Comments();
                comment.id = Guid.NewGuid().ToString();
                comment.parentid = master.ID;
                comment.type = 0;   //0为保存提交时间  1为保存评论
                comment.datetime = DateTime.Now;
                comment.node = 5;   //
                comment.comment = reason;
                DataFactory.Database().Insert<PR_Comments>(comment);

                //给申请人发送邮件
                StringBuilder sb = new StringBuilder();
                sb.Append("<table border=\"1\">");
                sb.Append("<tr><td>物料编号</td><td>描述</td><td>是否通过</td></tr>");

                //更新是否被批准，0为未批准，1为批准
                List<PR_ApplyItem> items = DataFactory.Database().FindList<PR_ApplyItem>("ParentId", topId);
                for (int i = 0; i < items.Count; i++)
                {
                    if (ids != null)
                    {
                        if (ids.Contains(items[i].ID))
                        {
                            //已批准
                            items[i].IsSelected = 1;
                            DataFactory.Database().Update<PR_ApplyItem>(items[i]);
                            sb.Append("<tr>");
                            sb.AppendFormat("<td>{0}</td>", items[i].PartNum);
                            sb.AppendFormat("<td>{0}</td>", items[i].PartDesc);
                            sb.AppendFormat("<td>{0}</td>", "通过");
                            sb.Append("</tr>");
                        }
                        else
                        {
                            //未批准
                            items[i].IsSelected = 0;
                            DataFactory.Database().Update<PR_ApplyItem>(items[i]);
                            sb.Append("<tr>");
                            sb.AppendFormat("<td>{0}</td>", items[i].PartNum);
                            sb.AppendFormat("<td>{0}</td>", items[i].PartDesc);
                            sb.AppendFormat("<td>{0}</td>", "未通过");
                            sb.Append("</tr>");
                        }
                    }
                    else
                    {
                        //未批准
                        items[i].IsSelected = 0;
                        DataFactory.Database().Update<PR_ApplyItem>(items[i]);
                        sb.Append("<tr>");
                        sb.AppendFormat("<td>{0}</td>", items[i].PartNum);
                        sb.AppendFormat("<td>{0}</td>", items[i].PartDesc);
                        sb.AppendFormat("<td>{0}</td>", "未通过");
                        sb.Append("</tr>");
                    }

                }

                sb.Append("</table>");

                string pre = "您的PR申请单已审核完毕<br>";


                string email = GetEmailByUserId(master.PersonApplyID);
                if (!TimerTaskManager.isLocal)
                {
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { email }, null, null, null, "PR申请单已审核完成", pre + sb.ToString());
                }
                else
                {
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "PR申请单已审核完成", pre + sb.ToString());
                }


                //发送邮件给采购
                Dictionary<string, string> purDic = new Dictionary<string, string>();
                purDic.Add("潘", "jeff.pan@herm-archer.com");
                string purEmail = purDic[master.Buyer];

                if (!TimerTaskManager.isLocal)
                {
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { purEmail }, null, null, null, "PR申请单已审核完成", pre + sb.ToString());
                }
                else
                {
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "PR申请单已审核完成", pre + sb.ToString());
                }

                return Content(new { Success = 1, PRNumber = master.PRNumber }.ToJson());
            }
            catch (Exception)
            {
                return Content(new { Success = 0 }.ToJson());
            }

        }
        #endregion

        #region 邮件

        public string BuildInquiryTable(List<PR_ApplyItemInquiry> listInquiry, string style)
        {
            if (listInquiry == null || listInquiry.Count == 0)
            {
                return "";
            }
            style = "width:800px;border-collapse:collapse;background-color: #7AC2FF;";
            StringBuilder builder = new StringBuilder();
            builder.AppendFormat("<table border=\"2\" style=\"{0}\">", style);
            builder.Append("<tr>");
            builder.Append("<th colspan=\"12\">询 价 信 息</th>");
            builder.Append("</tr>");
            builder.Append("<tr>");
            builder.Append("<th>供应商</th><th>采购数量</th><th>采购单位</th><th>单价</th><th>金额</th><th>税率</th><th>税金</th>");
            builder.Append("<th>总额</th><th>付款条件</th><th colspan=\"3\">说明</th>");
            builder.Append("</tr>");

            //listInquiry = DataFactory.Database().FindList<PR_ApplyItemInquiry>("parentid", dtItem[i].ID);
            for (int i = 0; i < listInquiry.Count; i++)
            {
                builder.Append("<tr>");
                builder.Append("<td>" + listInquiry[i].Supp + "</td>");
                builder.Append("<td>" + listInquiry[i].OrdNum + "</td>");
                builder.Append("<td>" + listInquiry[i].Unit + "</td>");
                builder.Append("<td>" + listInquiry[i].UnitPrice + "</td>");
                builder.Append("<td>" + listInquiry[i].SumOfPrice + "</td>");
                builder.Append("<td>" + listInquiry[i].TaxRate + "</td>");
                builder.Append("<td>" + listInquiry[i].Taxes + "</td>");
                builder.Append("<td>" + listInquiry[i].Total + "</td>");
                builder.Append("<td>" + listInquiry[i].Payment + "</td>");
                builder.Append("<td colspan=\"3\">" + listInquiry[i].Attachment + "</td>");
                builder.Append("</tr>");
            }
            builder.Append("</table>");
            return builder.ToString();
        }

        public string BuildEmail(PR_ApplyMaster master, List<PR_ApplyItem> items)
        {
            StringBuilder builder = new StringBuilder("<table border=\"1\" style=\"width: 800px\">");
            builder.Append(string.Format("<tr><th colspan=\"12\">PR申请单</th></tr>"));
            builder.Append("<tr>");
            builder.Append(string.Format("<th colspan=\"2\">申请单号</td><td colspan=\"4\">{0}</td>", master.PRNumber));
            builder.Append(string.Format("<th colspan=\"2\">申请部门</td><td colspan=\"4\">{0}</td>", master.DeptApply));
            builder.Append("</tr>");
            builder.Append("<tr>");
            builder.Append(string.Format("<th colspan=\"2\">申请人</td><td colspan=\"4\">{0}</td>", master.PersonApply));
            builder.Append(string.Format("<th colspan=\"2\">申请类别</td><td colspan=\"4\">{0}</td>", master.CategoryApply));
            builder.Append("</tr>");
            builder.Append("<tr>");
            builder.Append(string.Format("<th colspan=\"2\">申请时间</td><td colspan=\"4\">{0}</td>", Convert.ToDateTime(master.Date).ToString("yyyy-MM-dd")));
            builder.Append("</tr>");

            builder.Append("<tr><td colspan=\"12\"><table border=\"1\" style=\"width: 800px\">");
            builder.Append("<tr>");
            builder.Append("<th>物料编号</th><th>描述</th><th>数量</th><th>单位</th><th>交期</th><th>受益部门</th><th>成本中心</th>");
            builder.Append("<th>检索科目</th><th>科目号</th><th>项目号</th><th>备注</th><th>申请原因</th><th>不做的后果</th>");
            builder.Append("</tr>");

            for (int i = 0; i < items.Count; i++)
            {
                builder.Append("<tr>");
                builder.Append("<td>" + items[i].PartNum + "</td>");
                builder.Append("<td>" + items[i].PartDesc + "</td>");
                builder.Append("<td>" + items[i].RequireNum + "</td>");
                builder.Append("<td>" + items[i].Unit + "</td>");
                builder.Append("<td>" + items[i].SubmitDate + "</td>");
                builder.Append("<td>" + items[i].ForDept + "</td>");
                builder.Append("<td>" + items[i].CostCenter + "</td>");
                builder.Append("<td>" + items[i].CheckSubject + "</td>");
                builder.Append("<td>" + items[i].SubjectNum + "</td>");
                builder.Append("<td>" + items[i].ProjectNum + "</td>");
                builder.Append("<td>" + items[i].Note + "</td>");
                builder.Append("<td>" + items[i].ReasonApply + "</td>");
                builder.Append("<td>" + items[i].Consequence + "</td>");
                builder.Append("</tr>");
            }

            builder.Append("</table></td></tr>");

            builder.Append("</table>");
            return builder.ToString();
        }



        public string RFQBuildEmail(RFQ_ApplyMaster master, List<RFQ_ApplyItem> items)
        {
            StringBuilder builder = new StringBuilder("<table border=\"1\" style=\"width: 800px\">");
            builder.Append(string.Format("<tr><th colspan=\"12\">报价申请单</th></tr>"));
            builder.Append("<tr>");
            builder.Append(string.Format("<th colspan=\"2\">申请单号</td><td colspan=\"4\">{0}</td>", master.RFQNumber));
            builder.Append(string.Format("<th colspan=\"2\">申请部门</td><td colspan=\"4\">{0}</td>", master.DeptApply));
            builder.Append("</tr>");
            builder.Append("<tr>");
            builder.Append(string.Format("<th colspan=\"2\">申请人</td><td colspan=\"4\">{0}</td>", master.PersonApply));
            builder.Append(string.Format("<th colspan=\"2\">申请类别</td><td colspan=\"4\">{0}</td>", master.CategoryApply));
            builder.Append("</tr>");
            builder.Append("<tr>");
            builder.Append(string.Format("<th colspan=\"2\">申请时间</td><td colspan=\"4\">{0}</td>", Convert.ToDateTime(master.Date).ToString("yyyy-MM-dd")));
            builder.Append("</tr>");

            builder.Append("<tr><td colspan=\"12\"><table border=\"1\" style=\"width: 800px\">");
            builder.Append("<tr>");
            builder.Append("<th>物料编号</th><th><span style='color:red'>注意描述不清采购有权拒收</span><br/>描述</th><th>数量</th><th>单位</th><th>交期</th><th>受益部门</th><th>成本中心</th>");
            builder.Append("<th>检索科目</th><th>科目号</th><th>项目号</th><th>备注</th><th>申请原因</th><th>不做的后果</th>");
            builder.Append("</tr>");

            for (int i = 0; i < items.Count; i++)
            {
                builder.Append("<tr>");
                builder.Append("<td>" + items[i].PartNum + "</td>");
                builder.Append("<td>" + items[i].PartDesc + "</td>");
                builder.Append("<td>" + items[i].RequireNum + "</td>");
                builder.Append("<td>" + items[i].Unit + "</td>");
                builder.Append("<td>" + items[i].SubmitDate + "</td>");
                builder.Append("<td>" + items[i].ForDept + "</td>");
                builder.Append("<td>" + items[i].CostCenter + "</td>");
                builder.Append("<td>" + items[i].CheckSubject + "</td>");
                builder.Append("<td>" + items[i].SubjectNum + "</td>");
                builder.Append("<td>" + items[i].ProjectNum + "</td>");
                builder.Append("<td>" + items[i].Note + "</td>");
                builder.Append("<td>" + items[i].ReasonApply + "</td>");
                builder.Append("<td>" + items[i].Consequence + "</td>");
                builder.Append("</tr>");
            }

            builder.Append("</table></td></tr>");

            builder.Append("</table>");
            return builder.ToString();
        }
        #endregion

        /// <summary>
        /// 更新CostCode
        /// </summary>
        /// <param name="id"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public ActionResult UpdateCostCode(string id, string value)
        {
            try
            {
                PR_ApplyItem item = DataFactory.Database().FindEntity<PR_ApplyItem>(id);
                item.CostCode = value;
                DataFactory.Database().Update<PR_ApplyItem>(item);
                return Content("1");
            }
            catch
            {
                return Content("0");
            }


        }

        public ActionResult UpdateSubjectNum(string id, string value)
        {
            try
            {
                PR_ApplyItem item = DataFactory.Database().FindEntity<PR_ApplyItem>(id);
                item.SubjectNum = value;
                DataFactory.Database().Update<PR_ApplyItem>(item);
                return Content("1");
            }
            catch
            {
                return Content("0");
            }

        }

        public ActionResult UpdateProgress(string id, int progress)
        {
            try
            {
                string reason = Request.Form["reason"];
                //发送给财务部
                if (progress == 3)
                {
                    LeaderSubmit(id, reason);
                }
                else if (progress == 4)
                {
                    //发送给老板
                    FinSubmit(id, reason);
                }
                else if (progress == -1)
                {
                    string node = Request.Form["node"];
                    string nodeName = "";
                    if (node.Trim() == "3")
                    {
                        nodeName = "您的上级";
                    }
                    else if (node.Trim() == "4")
                    {
                        nodeName = "财务";
                    }

                    StringBuilder sb = new StringBuilder();
                    sb.AppendFormat("update PR_ApplyMaster set progress='{1}' where id ='{0}'", id, -1);
                    DataFactory.Database().ExecuteBySql(sb);

                    //发送邮件给申请人
                    PR_ApplyMaster master = DataFactory.Database().FindEntity<PR_ApplyMaster>(id);

                    //向PR_Comment中插入评论
                    PR_Comments comment = new PR_Comments();
                    comment.id = Guid.NewGuid().ToString();
                    comment.parentid = master.ID;
                    comment.type = 0;   //0为保存提交时间  1为保存评论
                    comment.datetime = DateTime.Now;
                    comment.node = Convert.ToInt32(node);   //
                    comment.comment = reason;
                    DataFactory.Database().Insert<PR_Comments>(comment);

                    //删除询价信息
                    //List<PR_ApplyItem> items = DataFactory.Database().FindList<PR_ApplyItem>("ParentID", master.ID);
                    //if (items != null && items.Count > 0)
                    //{
                    //    for (int i = 0; i < items.Count; i++)
                    //    {
                    //        DataFactory.Database().Delete("PR_ApplyItemInquiry", "parentid", items[i].ID);
                    //    }
                    //}

                    string content = "您的PR申请单被驳回，单号：" + master.PRNumber + "。<br>";
                    content += "驳回节点：" + nodeName + "<br>";
                    content += "驳回原因：" + reason + "<br>";
                    content += "您可以登录协同办公重新填写和提交。<br>";
                    content += "<a href=\"http://localhost:8083\">登录协同办公</a>";

                    string email = GetEmailByUserId(master.PersonApplyID);
                    if (!TimerTaskManager.isLocal)
                    {
                        if (email != null && email.Contains("@herm-archer.com"))
                        {
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { email }, null, null, null, "您的PR申请单被驳回", content);
                        }
                    }
                    else
                    {
                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "kyle.sun@herm-archer.com" }, null, null, null, "您的PR申请单被驳回", content);
                    }

                }

                return Content(new { success = 1 }.ToJson());
            }
            catch
            {
                return Content(new { success = 0 }.ToJson());
            }

        }

        public ActionResult LeaderConfirm(List<string> ids, string topId)
        {
            string leaderReason = Request.Form["leaderReason"];
            string purReason = Request.Form["purReason"];
            string finReason = Request.Form["finReason"];
            string ceoReason = Request.Form["ceoReason"];

            Dictionary<string, int> dicStrToProgress = new Dictionary<string, int>();
            dicStrToProgress.Add("agree", 4);
            dicStrToProgress.Add("disagree", -2);    //不同意
            dicStrToProgress.Add("backToApply", -1); //退回到申请人
            dicStrToProgress.Add("backToPur", 2);   //退回到采购

            try
            {
                List<PR_ApplyItem> items = prApplyBll.GetItemsByIDAndProgress(topId, "3");
                //给申请人发送邮件
                StringBuilder sb = new StringBuilder();
                sb.Append("<table border=\"1\">");
                sb.Append("<tr><td>物料编号</td><td>描述</td><td>是否通过</td></tr>");
                for (int i = 0; i < ids.Count; i++)
                {
                    string id = ids[i].Split('_')[1];
                    string str = ids[i].Split('_')[0];
                    var item = from a in items
                               where a.ID == id
                               select a;
                    if (item.Count() > 0)
                    {
                        PR_ApplyItem temp = item.First();
                        temp.Progress = dicStrToProgress[str];
                        sb.Append("<tr>");
                        sb.AppendFormat("<td>{0}</td>", items[i].PartNum);
                        sb.AppendFormat("<td>{0}</td>", items[i].PartDesc);

                        switch (temp.Progress)
                        {
                            case 4:

                                sb.AppendFormat("<td>{0}</td>", "通过");
                                break;
                            case 2:
                                sb.AppendFormat("<td>{0}</td>", "退回到采购");
                                break;
                            case -1:
                                sb.AppendFormat("<td>{0}</td>", "退回到申请人（可以在协同办公中重新提交）");
                                break;
                            case -2:
                                sb.AppendFormat("<td>{0}</td>", "拒绝");
                                break;
                            default:
                                sb.AppendFormat("<td>{0}</td>", "错误提示，请联系IIS部门");
                                break;
                        }
                        sb.Append("</tr>");
                    }
                }
                sb.Append("</table>");

                //更改当前进度
                PR_ApplyMaster master = DataFactory.Database().FindEntity<PR_ApplyMaster>(topId);
                //更新Apply Item List
                DataFactory.Database().Update<PR_ApplyItem>(items);
                //master.Date = DateTime.Now;
                //master.Progress = 4;    //审核完成
                //DataFactory.Database().Update<PR_ApplyMaster>(master);

                #region Insert PR_Comments
                List<PR_Comments> commentList = new List<PR_Comments>()
                {
                    //部门经理
                    new PR_Comments
                    {
                        id = Guid.NewGuid().ToString(),
                        parentid = master.ID,
                        type = 1,
                        datetime = DateTime.Now,
                        node = 5,
                        comment = leaderReason,
                    },
                    //采购经理
                    new PR_Comments
                    {
                        id = Guid.NewGuid().ToString(),
                        parentid = master.ID,
                        type = 1,
                        datetime = DateTime.Now,
                        node = 6,
                        comment = purReason,
                    },
                    //财务经理
                    new PR_Comments
                    {
                        id = Guid.NewGuid().ToString(),
                        parentid = master.ID,
                        type = 1,
                        datetime = DateTime.Now,
                        node = 7,
                        comment = purReason,
                    },
                    //CEO
                    new PR_Comments
                    {
                        id = Guid.NewGuid().ToString(),
                        parentid = master.ID,
                        type = 1,
                        datetime = DateTime.Now,
                        node = 8,
                        comment = ceoReason,
                    }

                };


                DataFactory.Database().Insert<PR_Comments>(commentList);
                #endregion

                string pre = "您的PR申请单(" + master.PRNumber + ")已审核完毕<br>";

                string email = GetEmailByUserId(master.PersonApplyID);
                //if (!TimerTaskManager.isLocal)
                //{
                //    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { email }, null, null, null, "PR申请单已审核完成", pre + sb.ToString());
                //}
                //else
                //{
                //    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "PR申请单已审核完成", pre + sb.ToString());
                //}

                //发送邮件给采购
                Dictionary<string, string> purDic = new Dictionary<string, string>();
                purDic.Add("潘", "jeff.pan@herm-archer.com");
                //string purEmail = purDic[master.Buyer];
                string purEmail = "jeff.pan@herm-archer.com";
                string tsql = string.Format(@" 	  select b.ID,b.prnumber,partdesc,deptapply,requirenum,unit,date,submitdate,boolstate  from PR_ApplyItem a 
	 left join  PR_ApplyMaster b on b.ID=a.ParentID
	 where b.ID='{0}' and a.Progress='4'    ", topId);
                DataTable sqsdt = DataFactory.Database().FindTableBySql(tsql);
                if (sqsdt.Rows.Count > 0)
                {
                    for (int g = 0; g < sqsdt.Rows.Count; g++)
                    {
                        Base_PRZT entiy = new Base_PRZT();
                        entiy.id = Guid.NewGuid().ToString();
                        entiy.bid = sqsdt.Rows[g]["id"].ToString();
                        entiy.prh = sqsdt.Rows[g]["prnumber"].ToString();
                        entiy.jylr = sqsdt.Rows[g]["partdesc"].ToString();
                        entiy.sqbm = sqsdt.Rows[g]["deptapply"].ToString();
                        entiy.sl = sqsdt.Rows[g]["requirenum"].ToString();
                        entiy.dw = sqsdt.Rows[g]["unit"].ToString();
                        entiy.pzrq = sqsdt.Rows[g]["date"].ToString();
                        entiy.yqwcrq = sqsdt.Rows[g]["submitdate"].ToString();
                        DataFactory.Database().Insert(entiy);
                        if (sqsdt.Rows[g]["boolstate"].ToString() == "M件" || sqsdt.Rows[g]["boolstate"].ToString() == "P件&M件")
                        {
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Liufu.Pan@herm-archer.com" }, null, new List<string> { "kyle.sun@herm-archer.com" }, null, "PR申请单已审核完成", "当前是：" + sqsdt.Rows[g]["boolstate"].ToString() + "<br/>" + pre + sb.ToString());
                        }

                    }

                }

                if (!TimerTaskManager.isLocal)
                {

                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { purEmail, email }, null, new List<string> { "kyle.sun@herm-archer.com" }, null, "PR申请单已审核完成", pre + sb.ToString());
                }
                else
                {
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "PR申请单已审核完成", pre + sb.ToString());
                }

                return Content(new { Success = 1, PRNumber = master.PRNumber }.ToJson());
            }
            catch (Exception )
            {
                return Content(new { Success = 0 }.ToJson());
            }

        }

        public ActionResult GetCurrentInfo()
        {
            string sql = string.Format("select costcode from PR_CostSubject where costcenter='{0}'", ManageProvider.Provider.Current().DepartmentCode);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            string ssq = string.Format(@" select sum(cast(Amount as decimal)) as ysje from OA_CostAccount where AorB='预算' and CostCenter='{0}' and YearMake=YEAR(GETDATE()) and CodeLevelB not in ('5111','5110')", ManageProvider.Provider.Current().DepartmentCode);
            string ssql = string.Format(@"select sum(cast(Amount as decimal)) as sjje from OA_CostAccount where AorB='实际' and CostCenter='{0}' and YearMake=YEAR(GETDATE()) and CodeLevelB not in ('5111','5110')", ManageProvider.Provider.Current().DepartmentCode);
            string sqls = string.Format(@"select case when t.kyye <0 then 0 else t.kyye end as kyye from 
												 ( select (select sum(cast(Amount as decimal)) as sjje from OA_CostAccount
												 where AorB='预算' and CostCenter='{0}' and YearMake=YEAR(GETDATE())
												 and CodeLevelB not in ('5111','5110'))-(select sum(cast(Amount as decimal)) as sjje
												 from OA_CostAccount where AorB='实际' and CostCenter='{0}' and YearMake=YEAR(GETDATE()) 
												 and CodeLevelB not in ('5111','5110')) as kyye) as t", ManageProvider.Provider.Current().DepartmentCode);
            DataTable YS = DataFactory.Database().FindTableBySql(ssq);
            DataTable SJ = DataFactory.Database().FindTableBySql(ssql);
            DataTable KY = DataFactory.Database().FindTableBySql(sqls);
            string cost = "";
            string YS1 = "";
            string SJ1 = "";
            string KY1 = "";
            if (dt != null && dt.Rows.Count > 0)
            {
                cost = dt.Rows[0][0].ToString();
            }
            if (YS != null && YS.Rows.Count > 0)
            {
                YS1 = YS.Rows[0][0].ToString();
            }
            if (SJ != null && SJ.Rows.Count > 0)
            {
                SJ1 = SJ.Rows[0][0].ToString();
            }
            if (KY != null && KY.Rows.Count > 0)
            {
                KY1 = KY.Rows[0][0].ToString();
            }
            return Content(
                    new
                    {
                        costCode = cost,
                        YS = YS1,
                        SJ = SJ1,
                        KY = KY1,
                        userInfo = ManageProvider.Provider.Current()
                    }.ToJson());
        }


        public ActionResult SetForm(string KeyValue)
        {
            PR_ApplyMaster master = DataFactory.Database().FindEntity<PR_ApplyMaster>(KeyValue);
            List<PR_ApplyItem> items = DataFactory.Database().FindList<PR_ApplyItem>("ParentID", master.ID);
            return Content(new { master = master, items = items }.ToJson());
        }
        public ActionResult RFQSetForm(string KeyValue)
        {
            RFQ_ApplyMaster master = DataFactory.Database().FindEntity<RFQ_ApplyMaster>(KeyValue);
            List<RFQ_ApplyItem> items = DataFactory.Database().FindList<RFQ_ApplyItem>("ParentID", master.ID);
            return Content(new { master = master, items = items }.ToJson());
        }

        //public ActionResult RFQSetFormTo(string KeyValue)
        //{
        //    RFQ_ApplyItem items = DataFactory.Database().FindEntity<RFQ_ApplyItem>(KeyValue);
        //    return Content(new { items = items }.ToJson());
        //}
        /// <summary>
        /// 表单赋值
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public ActionResult RFQSetFormTo(string KeyValue)
        {
            RFQ_ApplyItem entity = DataFactory.Database().FindEntityByWhere<RFQ_ApplyItem>(" and id='" + KeyValue + "'");
            return Content(entity.ToJson());
        }
        /// <summary>
        /// 通过ID和Progress得到所有信息
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="progress">进度</param>
        /// <returns></returns>
        public ActionResult GetAllInfoById(string id, string progress)
        {
            PR_ApplyMaster master = DataFactory.Database().FindEntity<PR_ApplyMaster>(id);

            //得到部门经理
            Base_User user = DataFactory.Database().FindEntity<Base_User>(master.PersonApplyID);
            Base_User leader = DataFactory.Database().FindEntity<Base_User>(user.Leader);

            //List<PR_ApplyItem> items = DataFactory.Database().FindList<PR_ApplyItem>("ParentID", master.ID);
            List<PR_ApplyItem> items = prApplyBll.GetItemsByIDAndProgress(id, "'" + progress + "'");
            List<string> inquiriesStr = new List<string>();
            for (int i = 0; i < items.Count; i++)
            {
                string inquiriesSQL = string.Format("SELECT * FROM PR_ApplyItemInquiry WHERE PARENTID = '{0}' ORDER BY ISBEST DESC", items[i].ID);
                List<PR_ApplyItemInquiry> inquiries = DataFactory.Database().FindListBySql<PR_ApplyItemInquiry>(inquiriesSQL);
                inquiriesStr.Add(inquiries.ToJson());
            }
            string commentsSql = string.Format(@"select * from PR_Comments where parentid='{0}' order by datetime desc", id);
            //string commentsSql = string.Format(@"
            //    select * from( select top(1) * from PR_Comments where parentid='{0}' and node = 1 order by datetime desc) as a
            //    union all
            //    select * from( select top(1) * from PR_Comments where parentid='{0}' and node = 2 order by datetime desc) as a
            //    union all
            //    select * from( select top(1) * from PR_Comments where parentid='{0}' and node = 3 order by datetime desc) as a
            //    union all
            //    select * from( select top(1) * from PR_Comments where parentid='{0}' and node = 4 order by datetime desc) as a
            //    union all
            //    select * from( select top(1) * from PR_Comments where parentid='{0}' and node = 5 order by datetime desc) as a",id);

            List<PR_Comments> comments = DataFactory.Database().FindListBySql<PR_Comments>(commentsSql);

            return Content(
                new
                {
                    master = master,
                    items = items,
                    inquiriesStr = inquiriesStr,
                    comments = comments,
                    leader = leader
                }.ToJson());
        }

        public ActionResult RFQGetAllInfoById(string id, string progress)
        {
            RFQ_ApplyMaster master = DataFactory.Database().FindEntity<RFQ_ApplyMaster>(id);
            if (master.ID == null)
            {
                return Content(
                    new
                    {
                        master = "AQ",
                    }.ToJson());
            }
            //得到部门经理
            Base_User user = DataFactory.Database().FindEntity<Base_User>(master.PersonApplyID);
            Base_User leader = DataFactory.Database().FindEntity<Base_User>(user.Leader);

            //List<PR_ApplyItem> items = DataFactory.Database().FindList<PR_ApplyItem>("ParentID", master.ID);
            List<RFQ_ApplyItem> items = prApplyBll.RFQGetItemsByIDAndProgress(id, "'" + progress + "'");
            List<string> inquiriesStr = new List<string>();
            for (int i = 0; i < items.Count; i++)
            {
                string inquiriesSQL = string.Format("SELECT * FROM PR_ApplyItemInquiry WHERE PARENTID = '{0}' ORDER BY ISBEST DESC", items[i].ID);
                List<PR_ApplyItemInquiry> inquiries = DataFactory.Database().FindListBySql<PR_ApplyItemInquiry>(inquiriesSQL);
                inquiriesStr.Add(inquiries.ToJson());
            }
            string commentsSql = string.Format(@"select * from PR_Comments where parentid='{0}' order by datetime desc", id);
            //string commentsSql = string.Format(@"
            //    select * from( select top(1) * from PR_Comments where parentid='{0}' and node = 1 order by datetime desc) as a
            //    union all
            //    select * from( select top(1) * from PR_Comments where parentid='{0}' and node = 2 order by datetime desc) as a
            //    union all
            //    select * from( select top(1) * from PR_Comments where parentid='{0}' and node = 3 order by datetime desc) as a
            //    union all
            //    select * from( select top(1) * from PR_Comments where parentid='{0}' and node = 4 order by datetime desc) as a
            //    union all
            //    select * from( select top(1) * from PR_Comments where parentid='{0}' and node = 5 order by datetime desc) as a",id);

            List<PR_Comments> comments = DataFactory.Database().FindListBySql<PR_Comments>(commentsSql);

            return Content(
                new
                {
                    master = master,
                    items = items,
                    inquiriesStr = inquiriesStr,
                    comments = comments,
                    leader = leader
                }.ToJson());
        }

        public ActionResult GetAllInfoByPRNum(string prNum)
        {
            PR_ApplyMaster master = DataFactory.Database().FindEntity<PR_ApplyMaster>("PRNumber", prNum);

            //得到部门经理
            Base_User user = DataFactory.Database().FindEntity<Base_User>(master.PersonApplyID);
            Base_User leader = null;
            if (user.Leader != null)
            {
                leader = DataFactory.Database().FindEntity<Base_User>(user.Leader);
            }
            else
            {
                leader = DataFactory.Database().FindEntity<Base_User>("");
            }

            //Base_User leader = DataFactory.Database().FindEntity<Base_User>(user.Leader);
            List<PR_ApplyItem> items = prApplyBll.GetItemsByIDAndProgress(master.ID, "4");
            List<string> inquiriesStr = new List<string>();
            for (int i = 0; i < items.Count; i++)
            {
                string inquiriesSQL = string.Format("SELECT * FROM PR_ApplyItemInquiry WHERE PARENTID = '{0}' ORDER BY ISBEST DESC", items[i].ID);
                List<PR_ApplyItemInquiry> inquiries = DataFactory.Database().FindListBySql<PR_ApplyItemInquiry>(inquiriesSQL);
                inquiriesStr.Add(inquiries.ToJson());
            }

            string commentsSql = string.Format(@"select * from PR_Comments where parentid='{0}' order by datetime desc", master.ID);
            //string commentsSql = string.Format(@"
            //    select * from( select top(1) * from PR_Comments where parentid='{0}' and node = 1 order by datetime desc) as a
            //    union all
            //    select * from( select top(1) * from PR_Comments where parentid='{0}' and node = 2 order by datetime desc) as a
            //    union all
            //    select * from( select top(1) * from PR_Comments where parentid='{0}' and node = 3 order by datetime desc) as a
            //    union all
            //    select * from( select top(1) * from PR_Comments where parentid='{0}' and node = 4 order by datetime desc) as a
            //    union all
            //    select * from( select top(1) * from PR_Comments where parentid='{0}' and node = 5 order by datetime desc) as a", master.ID);

            List<PR_Comments> comments = DataFactory.Database().FindListBySql<PR_Comments>(commentsSql);



            return Content(
                new
                {
                    master = master,
                    items = items,
                    inquiriesStr = inquiriesStr,
                    comments = comments,
                    leader = leader
                }.ToJson());
        }


        public ActionResult SetInquiry(string id)
        {
            PR_ApplyItemInquiry inquiry = DataFactory.Database().FindEntity<PR_ApplyItemInquiry>(id);
            return Content(inquiry.ToJson());
        }

        public ActionResult RFQSetInquiry(string id)
        {
            RFQ_ApplyItemInquiry inquiry = DataFactory.Database().FindEntity<RFQ_ApplyItemInquiry>(id);
            return Content(inquiry.ToJson());
        }

        public ActionResult GetAllDept()
        {
            //List<Base_Department> listDept = DataFactory.Database().FindListBySql<Base_Department>("select * from base_department");
            DataTable dt = DataFactory.Database().FindTableBySql(@"	 select distinct code,costcode,nas from (
						select distinct  (select FullName from Base_DataDictionaryDetail b where DataDictionaryId='e4167fca-58ee-4b7f-b011-891ea8d056a1' and a.Code=b.Code) nas,*,
						(select costcode from PR_CostSubject where costcenter = a.Code) as costcode from Base_Department a
						) t where nas is not null order by nas desc ");

            return Content(new { rows = dt }.ToJson());
        }

        public string GetEmailByUserId(string id)
        {
            Base_User user = DataFactory.Database().FindEntity<Base_User>(id);
            return user.Email;
        }

        /// <summary>
        /// 通过id和level查询当前项的进度
        /// level 为 1时为PR_ApplyMaster表，2为1时为PR_ApplyItem表
        /// </summary>
        /// <param name="id"></param>
        /// <param name="level"></param>
        /// <returns></returns>
        public ActionResult GetProgress(string id, string level)
        {
            try
            {
                int progress = 0;
                if (level == "1")
                {
                    progress = DataFactory.Database().FindEntity<PR_ApplyMaster>(id).Progress;
                }
                if (level == "2")
                {
                    string parentId = DataFactory.Database().FindEntity<PR_ApplyItem>(id).ParentID;
                    progress = DataFactory.Database().FindEntity<PR_ApplyMaster>(parentId).Progress;
                }
                string canEdit = "1";

                List<string> purList = new List<string>();
                //purList.Add("14833b26-adc7-43fe-af8e-62330be4095a");    //Ethan.Zhang
                purList.Add("4A86AC73-E44C-4EB1-9D12-B49ADD6EAE2E");    //Tim.Li
                purList.Add("8BC7FE55-21E2-4AB7-B726-1AA2872DC5D3");    //Xinxin.liu

                IManageUser user = ManageProvider.Provider.Current();

                //当前为采购
                if (purList.Contains(user.UserId))
                {
                    if (progress == 2)
                    {
                        return Content(new { canEdit = "1" }.ToJson());
                    }
                }
                if (progress != 0 && progress != -1)
                {
                    canEdit = "0";
                }
                else
                {
                    canEdit = "1";
                }

                return Content(new { canEdit = canEdit }.ToJson());
            }
            catch (Exception)
            {
                return Content(new { canEdit = "0" }.ToJson());
            }
        }
        /// <summary>
        /// 获取申请部门数据
        /// </summary>
        /// <returns></returns>
        public ActionResult GetUserDeptapply()
        {
            List<CostAccountDto> li = new List<CostAccountDto>();
            string sql = "select DeptApply from PR_ApplyMaster group by DeptApply";
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (DataHelper.IsExistRows(dt))
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    CostAccountDto dto = new CostAccountDto();
                    dto.Code = dt.Rows[i]["DeptApply"].ToString();
                    dto.FullName = dt.Rows[i]["DeptApply"].ToString();
                    li.Add(dto);
                }
            }
            return Content(li.ToJson());
        }

        public ActionResult PrIndex()
        {
            return View();
        }
        public ActionResult DeptapplyTo(string Year, string playear)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat(@" 	select convert(varchar(10),Date,111) Date,PRNumber,(select top 1 PurOrd from  [10.2.50.27].MYOA.dbo.T_PO_PurOrdMaster where contract =PRNumber) po,DeptApply,PersonApply,CategoryApply,b.ForDept,b.CostCenter,SubjectNum,partnum,PartDesc,isnull((select COUNT(*) from PR_ApplyItemInquiry where ParentID =b.ID and IsBest='1'),0) sl,isnull((select top 1 UnitPrice from PR_ApplyItemInquiry where ParentID =b.ID and IsBest='1'),0) dj,
isnull(CONVERT(float,((select top 1 UnitPrice from PR_ApplyItemInquiry where ParentID =b.ID and IsBest='1')*CONVERT(float,((select COUNT(*) from PR_ApplyItemInquiry where ParentID =b.ID and IsBest='1'))))),0) je 
	 from PR_ApplyMaster a
	left join PR_ApplyItem b on a.ID=b.ParentID where date >='{0}' and Date <='{1}' and b.Progress=4 order by Date  desc", Year, playear);


                DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());

                return Content(dt.ToJson());
            }
            catch (Exception e)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + e.Message);
                return null;
            }
        }

        public void ExportExceTo(string Year, string playear)
        {
            string filename = "PR明细" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@" 	select convert(varchar(10),Date,111) Date,PRNumber,(select top 1 PurOrd from  [10.2.50.27].MYOA.dbo.T_PO_PurOrdMaster where contract =PRNumber) po,DeptApply,PersonApply,CategoryApply,b.ForDept,b.CostCenter,SubjectNum,partnum,PartDesc,isnull((select COUNT(*) from PR_ApplyItemInquiry where ParentID =b.ID and IsBest='1'),0) sl,isnull((select top 1 UnitPrice from PR_ApplyItemInquiry where ParentID =b.ID and IsBest='1'),0) dj,
isnull(CONVERT(float,((select top 1 UnitPrice from PR_ApplyItemInquiry where ParentID =b.ID and IsBest='1')*CONVERT(float,((select COUNT(*) from PR_ApplyItemInquiry where ParentID =b.ID and IsBest='1'))))),0) je
	 from PR_ApplyMaster a
	left join PR_ApplyItem b on a.ID=b.ParentID where date >='{0}' and Date <='{1}' and b.Progress=4  order by Date desc", Year, playear);

            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());

            di2.Add(new int[] { 1, 0 }, dt);
            //di1.Add(new int[] { 0, 3 }, Convert.ToDateTime(Year).ToString("yyyy年MM月dd日"));
            //di1.Add(new int[] { 0, 6 }, Convert.ToDateTime(playear).ToString("yyyy年MM月dd日"));
            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\PR明细.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", di1, di2);
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }
        public ActionResult SHowName()
        {

            return View();
        }

        public ActionResult SHowNameNew()
        {

            return View();
        }

        public ActionResult GLBJTo(string taskId)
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
            string thStyles = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: yellow;";
            string tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";
            string tdStyleTo = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;
                        color:red;";
            string thStyl2 = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #BBFFBB;";
            string thStyl3 = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #CC9933;";
            StringBuilder sb = new StringBuilder();
            string sql = string.Format(@"			select *,(select top 1 PersonApply from PR_ApplyMaster l where PRNumber=prh) sqr,(select SaleNum from  PMC_ProductionGreenLight where   PR = prh ) jgd from (
select '1' px,(case when yjwcrq>CONVERT(varchar(10),GETDATE(),120) then '15' else '' end )  sd,*,(	select top 1 boolstate from PR_ApplyMaster a
	    left join PR_ApplyItem b on a.ID=b.ParentID where PRNumber=prh) ja from (
	    select ( select ShortName from Base_Department where FullName=sqbm) bm,( select top 1 Po from PR_ApplyMaster where PRNumber=prh) apos,(select top 1 purord from [10.2.50.27].myoa.[dbo].T_PO_PurOrdMaster where eprnum=prh) tpo ,* from Base_przt where 1=1 and ( prcon = '否' or prcon is null or  prcon ='==请选择=='  or prcon='' ) and yjwcrq is not null  and yjwcrq is not null
	    ) t
	  
) g order by px,yqwcrq asc");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {

                sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
                sb.Append("<tr>");
                sb.Append("<th style='" + thStyle + "'>序号</th>");
                sb.Append("<th style='" + thStyle + "'>PR NO.</th>");
                sb.Append("<th style='" + thStyle + "'>关联(工单)号</th>");
                sb.Append("<th style='" + thStyle + "'>简要内容</th>");
                sb.Append("<th style='" + thStyle + "'>申请人</th>");
                sb.Append("<th style='" + thStyle + "'>数量</th>");
                sb.Append("<th style='" + thStyle + "'>单位</th>");
                sb.Append("<th style='" + thStyle + "'>批准</th>");
                sb.Append("<th style='" + thStyle + "'>要求完成</th>");
                sb.Append("<th style='" + thStyle + "'>PO</th>");
                sb.Append("<th style='" + thStyle + "'>WO</th>");
                sb.Append("<th style='" + thStyles + "'>预计完成</th>");
                sb.Append("<th style='" + thStyles + "'>等/完/停/废</th>");
                sb.Append("<th style='" + thStyles + "'>实际完成</th>");
                sb.Append("<th style='" + thStyl2 + "'>是否合格</th>");
                sb.Append("<th style='" + thStyl2 + "'>合格数量</th>");
                sb.Append("<th style='" + thStyl2 + "'>不合格数量</th>");
                sb.Append("<th style='" + thStyl2 + "'>剩余数量</th>");
                sb.Append("<th style='" + thStyl3 + "'>是否确认</th>");
                sb.Append("</tr>");

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows[i]["sd"].ToString() != "15")
                    {
                        tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        color:red;
                        background-color: #ffffff;";
                    }
                    else
                    {
                        tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";
                    }
                    int sum = i + 1;
                    if (dt.Rows[i]["yjwcrq"].ToString() != "" && dt.Rows[i]["yjwcrq"].ToString() != "&nbsp;")
                    {
                        if (Convert.ToDateTime(dt.Rows[i]["yjwcrq"]).AddDays(3) <= Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd")))
                        {
                            if (dt.Rows[i]["mqzt"].ToString() == "完")
                            {
                                string ssqls = string.Format(@"update  Base_przt set prcon='是' where id='{0}' ", dt.Rows[i]["id"].ToString());
                                DataFactory.Database().FindTableBySql(ssqls);
                            }

                        }
                    }

                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + sum + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["prh"].ToString() + "</td>");
                    if (dt.Rows[i]["pos"].ToString() == "" || dt.Rows[i]["jgd"].ToString() == "&nbsp;")
                    {
                        sb.Append("<td style='" + tdStyle + "'></td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["jgd"].ToString() + "</td>");
                    }

                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["jylr"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["sqr"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["sl"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["dw"].ToString() + "</td>");
                    if (dt.Rows[i]["pzrq"].ToString() != "")
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["pzrq"]).ToString("yy/MM/dd") + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'></td>");
                    }
                    if (dt.Rows[i]["yqwcrq"].ToString() != "")
                    {
                        if (dt.Rows[i]["yqwcrq"].ToString() == "询")
                        {
                            sb.Append("<td style='" + tdStyleTo + "'>询</td>");
                        }
                        else
                        {
                            sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["yqwcrq"]).ToString("yy/MM/dd") + "</td>");
                        }
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'></td>");
                    }
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["tpo"].ToString() + "</td>");
                    if (dt.Rows[i]["ja"].ToString() == "M件")
                    {
                        string tsql = string.Format(@"update Base_przt set workorder='{0}' where id='{1}'", dt.Rows[i]["prh"].ToString().Replace("PR", "WO"), dt.Rows[i]["id"].ToString());
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["prh"].ToString().Replace("PR", "WO") + "</td>");
                    }
                    else
                    {
                        if (dt.Rows[i]["workorder"].ToString() == "" || dt.Rows[i]["workorder"].ToString() == "&nbsp;")
                        {
                            sb.Append("<td style='" + tdStyle + "'></td>");
                        }
                        else
                        {
                            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["workorder"].ToString() + "</td>");
                        }
                    }
                    if (dt.Rows[i]["yjwcrq"].ToString() != "" && dt.Rows[i]["yjwcrq"].ToString() != "&nbsp;")
                    {
                        if (Convert.ToDateTime(dt.Rows[i]["yjwcrq"]) > Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd")))
                        {
                            sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["yjwcrq"]).ToString("MM/dd") + "</td>");
                        }
                        else
                        {
                            sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["yjwcrq"]).ToString("MM/dd") + "</td>");
                        }
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'></td>");
                    }
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["mqzt"].ToString() + "</td>");
                    if (dt.Rows[i]["sjwcrq"].ToString() != null && dt.Rows[i]["sjwcrq"].ToString() != "" && dt.Rows[i]["sjwcrq"].ToString() != "&nbsp;")
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["sjwcrq"]).ToString("MM/dd") + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'></td>");
                    }

                    if (dt.Rows[i]["zrt"].ToString() != "==请选择==")
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["zrt"].ToString() + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'></td>");
                    }
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["zsl"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["bhgsl"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["sysl"].ToString() + "</td>");
                    if (dt.Rows[i]["statea"].ToString() == "是")
                    {
                        sb.Append("<td style='" + tdStyle + "'>是</td>");
                    }
                    else
                    {
                        if (dt.Rows[i]["zrt"].ToString() == "==请选择==" || dt.Rows[i]["zrt"].ToString() == "")
                        {
                            sb.Append("<td style='" + tdStyle + "'></td>");
                        }
                        else
                        {
                            sb.Append("<td style='" + tdStyle + "'>未</td>");
                        }
                    }
                    sb.Append("</tr>");
                }

                sb.Append("</table>");
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = sb.ToString() }.ToString());

        }


        public ActionResult SJGLBJTo(string taskId)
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
            string thStyles = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: yellow;";
            string tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";
            string tdStyleTo = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;
                        color:red;";
            string thStyl2 = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #BBFFBB;";
            string thStyl3 = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #CC9933;";
            StringBuilder sb = new StringBuilder();
            string sql = string.Format(@"			  	select *,(select top 1 PersonApply from PR_ApplyMaster l where PRNumber=prh) sqr,(select top 1 SaleNum from PMC_ProductionGreenLight where  ( PR=prh or clpr=prh) )  poss from (
select '1' px,(case when yjwcrq>CONVERT(varchar(10),GETDATE(),120) then '15' else '' end )  sd,*,(	select top 1 boolstate from PR_ApplyMaster a
	    left join PR_ApplyItem b on a.ID=b.ParentID where PRNumber=prh) ja from (
	    select ( select ShortName from Base_Department where FullName=sqbm) bm,( select top 1 Po from PR_ApplyMaster where PRNumber=prh) apos,(select top 1 purord from [10.2.50.27].myoa.[dbo].T_PO_PurOrdMaster where eprnum=prh) tpo ,* from Base_przt where 1=1 and ( prcon = '否' or prcon is null or  prcon ='==请选择=='  or prcon='' ) and yjwcrq is not null  and yjwcrq is not null
	    ) t
	
) g order by px,yqwcrq desc ");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {

                sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
                sb.Append("<tr>");
                sb.Append("<th style='" + thStyle + "'>序号</th>");
                sb.Append("<th style='" + thStyle + "'>PR NO.</th>");
                sb.Append("<th style='" + thStyle + "'>关联(工单)号</th>");
                sb.Append("<th style='" + thStyle + "'>简要内容</th>");
                sb.Append("<th style='" + thStyle + "'>申请人</th>");
                sb.Append("<th style='" + thStyle + "'>数量</th>");
                sb.Append("<th style='" + thStyle + "'>单位</th>");
                sb.Append("<th style='" + thStyle + "'>M/P</th>");
                sb.Append("<th style='" + thStyle + "'>批准</th>");
                sb.Append("<th style='" + thStyle + "'>要求完成</th>");
                sb.Append("<th style='" + thStyle + "'>PO</th>");
                sb.Append("<th style='" + thStyle + "'>WO</th>");
                sb.Append("<th style='" + thStyles + "'>预计日期</th>");
                sb.Append("<th style='" + thStyles + "'>等/完/停/废</th>");
                sb.Append("<th style='" + thStyles + "'>到货日期</th>");
                //sb.Append("<th style='" + thStyl2 + "'>是否合格</th>");
                sb.Append("<th style='" + thStyl2 + "'>未到货数量</th>");
                sb.Append("<th style='" + thStyl2 + "'>合格数量</th>");
                sb.Append("<th style='" + thStyl2 + "'>不合格数量</th>");

                sb.Append("<th style='" + thStyl3 + "'>是否确认</th>");
                sb.Append("</tr>");

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows[i]["sd"].ToString() != "15")
                    {
                        tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        color:red;
                        background-color: #ffffff;";
                    }
                    else
                    {
                        tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";
                    }
                    int sum = i + 1;
                    if (dt.Rows[i]["yjwcrq"].ToString() != "" && dt.Rows[i]["yjwcrq"].ToString() != "&nbsp;")
                    {
                        if (Convert.ToDateTime(dt.Rows[i]["yjwcrq"]).AddDays(3) <= Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd")))
                        {
                            if (dt.Rows[i]["mqzt"].ToString() == "完")
                            {
                                string ssqls = string.Format(@"update  Base_przt set prcon='是' where id='{0}' ", dt.Rows[i]["id"].ToString());
                                DataFactory.Database().FindTableBySql(ssqls);
                            }

                        }
                    }

                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + sum + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["prh"].ToString() + "</td>");
                    if (dt.Rows[i]["pos"].ToString() == "" || dt.Rows[i]["pos"].ToString() == "&nbsp;")
                    {
                        sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["poss"].ToString() + "</td>");
                    }

                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["jylr"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["sqr"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["sl"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["dw"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["ja"].ToString() + "</td>");
                    if (dt.Rows[i]["pzrq"].ToString() != "")
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["pzrq"]).ToString("yy/MM/dd") + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'></td>");
                    }
                    if (dt.Rows[i]["yqwcrq"].ToString() != "")
                    {
                        if (dt.Rows[i]["yqwcrq"].ToString() == "询")
                        {
                            sb.Append("<td style='" + tdStyleTo + "'>询</td>");
                        }
                        else
                        {
                            sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["yqwcrq"]).ToString("yy/MM/dd") + "</td>");
                        }
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'></td>");
                    }
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["tpo"].ToString() + "</td>");
                    if (dt.Rows[i]["ja"].ToString() == "M件")
                    {
                        string tsql = string.Format(@"update Base_przt set workorder='{0}' where id='{1}'", dt.Rows[i]["prh"].ToString().Replace("PR", "WO"), dt.Rows[i]["id"].ToString());
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["prh"].ToString().Replace("PR", "WO") + "</td>");
                    }
                    else
                    {
                        if (dt.Rows[i]["workorder"].ToString() == "" || dt.Rows[i]["workorder"].ToString() == "&nbsp;")
                        {
                            sb.Append("<td style='" + tdStyle + "'></td>");
                        }
                        else
                        {
                            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["workorder"].ToString() + "</td>");
                        }
                    }
                    if (dt.Rows[i]["yjwcrq"].ToString() != "" && dt.Rows[i]["yjwcrq"].ToString() != "&nbsp;")
                    {
                        if (Convert.ToDateTime(dt.Rows[i]["yjwcrq"]) > Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd")))
                        {
                            sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["yjwcrq"]).ToString("MM/dd") + "</td>");
                        }
                        else
                        {
                            sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["yjwcrq"]).ToString("MM/dd") + "</td>");
                        }
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'></td>");
                    }
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["mqzt"].ToString() + "</td>");
                    if (dt.Rows[i]["sjwcrq"].ToString() != null && dt.Rows[i]["sjwcrq"].ToString() != "" && dt.Rows[i]["sjwcrq"].ToString() != "&nbsp;")
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["sjwcrq"]).ToString("MM/dd") + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'></td>");
                    }

                    //if (dt.Rows[i]["zrt"].ToString() != "==请选择==")
                    //{
                    //    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["zrt"].ToString() + "</td>");
                    //}
                    //else
                    //{
                    //    sb.Append("<td style='" + tdStyle + "'></td>");
                    //}
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["sysl"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["zsl"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["bhgsl"].ToString() + "</td>");

                    if (dt.Rows[i]["statea"].ToString() == "是")
                    {
                        sb.Append("<td style='" + tdStyle + "'>是</td>");
                    }
                    else
                    {
                        if (dt.Rows[i]["statea"].ToString() == "否")
                        {
                            sb.Append("<td style='" + tdStyle + "'>否</td>");
                        }
                        else
                        {
                            if (dt.Rows[i]["zrt"].ToString() == "==请选择==" || dt.Rows[i]["zrt"].ToString() == "")
                            {
                                sb.Append("<td style='" + tdStyle + "'></td>");
                            }
                            else
                            {
                                sb.Append("<td style='" + tdStyle + "'>未</td>");
                            }
                        }

                    }
                    sb.Append("</tr>");
                }

                sb.Append("</table>");
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = sb.ToString() }.ToString());

        }


        public ActionResult RFQGLBJTo(string taskId)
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
            string thStyles = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: yellow;";
            string tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";
            string stdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";

            StringBuilder sb = new StringBuilder();
            string sql = string.Format(@"select b.id,RFQNumber,PO,Partdesc,PersonApply,Requirenum,unit,boolstate,ceotime,submitdate,预计完成日期,实际完成日期,最低单价,最短交期,质保期 from RFQ_ApplyItem a 
inner join RFQ_ApplyMaster b on a.parentid=b.id  where b.ID not in (select id from PR_ApplyMaster) and ceotime <>'' and 预计完成日期 is not null and 预计完成日期<>''  and ( 实际完成日期>'{0}' or  实际完成日期 is null) order by ceotime desc  ", DateTime.Now.AddDays(-3).ToString("yyyy-MM-dd"));
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {

                sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
                sb.Append("<tr>");
                sb.Append("<th style='" + thStyle + "'>序号</th>");
                sb.Append("<th style='" + thStyle + "'>报价编号</th>");
                sb.Append("<th style='" + thStyle + "'>关联(工单)号</th>");
                sb.Append("<th style='" + thStyle + "'>简要内容</th>");
                sb.Append("<th style='" + thStyle + "'>申请人</th>");
                sb.Append("<th style='" + thStyle + "'>数量</th>");
                sb.Append("<th style='" + thStyle + "'>单位</th>");
                sb.Append("<th style='" + thStyle + "'>M/P</th>");
                sb.Append("<th style='" + thStyle + "'>CEO批准</th>");
                sb.Append("<th style='" + thStyle + "'>要求完成</th>");
                sb.Append("<th style='" + thStyles + "'>预计完成</th>");
                sb.Append("<th style='" + thStyles + "'>实际完成</th>");
                sb.Append("<th style='" + thStyles + "'>最低单价</th>");
                sb.Append("<th style='" + thStyles + "'>最短交期</th>");
                sb.Append("<th style='" + thStyles + "'>质保期</th>");
                sb.Append("</tr>");

                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    int sum = i + 1;

                    sb.Append("<tr>");
                    if (Convert.ToDateTime(dt.Rows[i]["预计完成日期"]) < DateTime.Now)
                    {
                        if (dt.Rows[i]["实际完成日期"].ToString() != "")
                        {
                            if (Convert.ToDateTime(dt.Rows[i]["实际完成日期"]) >= DateTime.Now)
                            {
                                tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";
                            }
                        }
                        else
                        {
                            tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        color:red;
                        background-color: #ffffff;";
                        }

                    }
                    else
                    {
                        tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";
                    }
                    sb.Append("<td style='" + tdStyle + "'>" + sum + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["RFQNumber"].ToString() + "</td>");
                    if (dt.Rows[i]["PO"].ToString() == "" || dt.Rows[i]["PO"].ToString() == "&nbsp;")
                    {
                        sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["PO"].ToString() + "</td>");
                    }

                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["Partdesc"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["PersonApply"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["Requirenum"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["unit"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["boolstate"].ToString() + "</td>");
                    if (dt.Rows[i]["ceotime"].ToString() != "")
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["ceotime"]).ToString("yy/MM/dd") + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'></td>");
                    }
                    if (dt.Rows[i]["submitdate"].ToString() != "")
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["submitdate"]).ToString("yy/MM/dd") + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'></td>");
                    }
                    if (dt.Rows[i]["预计完成日期"].ToString() != "")
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["预计完成日期"]).ToString("yy/MM/dd") + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'></td>");
                    }
                    if (dt.Rows[i]["实际完成日期"].ToString() != "")
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["实际完成日期"]).ToString("yy/MM/dd") + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'></td>");
                    }
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["最低单价"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["最短交期"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["质保期"].ToString() + "</td>");

                    sb.Append("</tr>");
                }

                sb.Append("</table>");
            }
            StringBuilder ssb = new StringBuilder();
            string ssql = string.Format(@"select b.id,RFQNumber,PO,Partdesc,PersonApply,Requirenum,unit,boolstate,ceotime,submitdate,预计完成日期,实际完成日期,最低单价,最短交期,质保期 from RFQ_ApplyItem a 
inner join RFQ_ApplyMaster b on a.parentid=b.id  where 1=1 and ( b.ID  in (select id from PR_ApplyMaster) or  实际完成日期<'{0}') order by ceotime desc  ", DateTime.Now.AddDays(-3).ToString("yyyy-MM-dd"));
            DataTable ddt = DataFactory.Database().FindTableBySql(ssql);
            if (ddt.Rows.Count > 0)
            {
                ssb.Append("<h1 style='color:red'>以下是已结束的报价申请</h1>");
                ssb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
                ssb.Append("<tr>");
                ssb.Append("<th style='" + thStyle + "'>序号</th>");
                ssb.Append("<th style='" + thStyle + "'>报价编号</th>");
                ssb.Append("<th style='" + thStyle + "'>关联(工单)号</th>");
                ssb.Append("<th style='" + thStyle + "'>简要内容</th>");
                ssb.Append("<th style='" + thStyle + "'>申请人</th>");
                ssb.Append("<th style='" + thStyle + "'>数量</th>");
                ssb.Append("<th style='" + thStyle + "'>单位</th>");
                ssb.Append("<th style='" + thStyle + "'>M/P</th>");
                ssb.Append("<th style='" + thStyle + "'>CEO批准</th>");
                ssb.Append("<th style='" + thStyle + "'>要求完成</th>");
                ssb.Append("<th style='" + thStyles + "'>预计完成</th>");
                ssb.Append("<th style='" + thStyles + "'>实际完成</th>");
                ssb.Append("<th style='" + thStyles + "'>最低单价</th>");
                ssb.Append("<th style='" + thStyles + "'>最短交期</th>");
                ssb.Append("<th style='" + thStyles + "'>质保期</th>");
                ssb.Append("</tr>");

                for (int i = 0; i < ddt.Rows.Count; i++)
                {

                    int sum = i + 1;

                    ssb.Append("<tr>");

                    ssb.Append("<td style='" + stdStyle + "'>" + sum + "</td>");
                    ssb.Append("<td style='" + stdStyle + "'>" + ddt.Rows[i]["RFQNumber"].ToString() + "</td>");
                    if (ddt.Rows[i]["PO"].ToString() == "" || ddt.Rows[i]["PO"].ToString() == "&nbsp;")
                    {
                        ssb.Append("<td style='" + stdStyle + "'>N/A</td>");
                    }
                    else
                    {
                        ssb.Append("<td style='" + stdStyle + "'>" + ddt.Rows[i]["PO"].ToString() + "</td>");
                    }

                    ssb.Append("<td style='" + stdStyle + "'>" + ddt.Rows[i]["Partdesc"].ToString() + "</td>");
                    ssb.Append("<td style='" + stdStyle + "'>" + ddt.Rows[i]["PersonApply"].ToString() + "</td>");
                    ssb.Append("<td style='" + stdStyle + "'>" + ddt.Rows[i]["Requirenum"].ToString() + "</td>");
                    ssb.Append("<td style='" + stdStyle + "'>" + ddt.Rows[i]["unit"].ToString() + "</td>");
                    ssb.Append("<td style='" + stdStyle + "'>" + ddt.Rows[i]["boolstate"].ToString() + "</td>");
                    if (ddt.Rows[i]["ceotime"].ToString() != "")
                    {
                        ssb.Append("<td style='" + stdStyle + "'>" + Convert.ToDateTime(ddt.Rows[i]["ceotime"]).ToString("yy/MM/dd") + "</td>");
                    }
                    else
                    {
                        ssb.Append("<td style='" + stdStyle + "'></td>");
                    }
                    if (ddt.Rows[i]["submitdate"].ToString() != "")
                    {
                        ssb.Append("<td style='" + stdStyle + "'>" + Convert.ToDateTime(ddt.Rows[i]["submitdate"]).ToString("yy/MM/dd") + "</td>");
                    }
                    else
                    {
                        ssb.Append("<td style='" + stdStyle + "'></td>");
                    }
                    if (ddt.Rows[i]["预计完成日期"].ToString() != "")
                    {
                        ssb.Append("<td style='" + stdStyle + "'>" + Convert.ToDateTime(ddt.Rows[i]["预计完成日期"]).ToString("yy/MM/dd") + "</td>");
                    }
                    else
                    {
                        ssb.Append("<td style='" + stdStyle + "'></td>");
                    }
                    if (ddt.Rows[i]["实际完成日期"].ToString() != "")
                    {
                        ssb.Append("<td style='" + stdStyle + "'>" + Convert.ToDateTime(ddt.Rows[i]["实际完成日期"]).ToString("yy/MM/dd") + "</td>");
                    }
                    else
                    {
                        ssb.Append("<td style='" + stdStyle + "'></td>");
                    }
                    ssb.Append("<td style='" + stdStyle + "'>" + ddt.Rows[i]["最低单价"].ToString() + "</td>");
                    ssb.Append("<td style='" + stdStyle + "'>" + ddt.Rows[i]["最短交期"].ToString() + "</td>");
                    ssb.Append("<td style='" + stdStyle + "'>" + ddt.Rows[i]["质保期"].ToString() + "</td>");

                    ssb.Append("</tr>");
                }

                ssb.Append("</table>");
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = sb.ToString() + ssb.ToString() }.ToString());

        }

        public ActionResult PRZZ()
        {
            return View();
        }
        public ActionResult PRKDZZ(string id)
        {
            string thStyle = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #dedede;
                        width:1%;'";
            string thStyles = @"style=' border-width: 1px;
                             padding: -3px;
 font-size:10px;
                        border-style: solid;
                        border-color: #666666;
                        background-color:yellow;
                        width:2%;'";
            string thStyleTo = @"style=' border-width: 1px;
                        padding: -3px;
                       font-size:10px;
                        border-style: solid;
                        border-color: #666666;
                        background-color:yellow;
                        width:1%;'";
            string gridtableStyle = @"style=' font-family: verdana,arial,sans-serif;
    padding: 4px;
                          font-size:11px;
                          color:#333333;
                          border-width: 1px;
                          border-color: #666666;
                          border-collapse: collapse;'";
            string tdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;'";
            StringBuilder ssb = new StringBuilder();
            string sqls = string.Format(@"   select prr,PartDesc,RequireNum,Unit,Progress,SubmitDate,sjwcrq,statea from (
  select (select top 1 PRNumber from PR_ApplyMaster a where a.ID=ParentID) prr,PartDesc,RequireNum,Unit,Progress,SubmitDate from PR_ApplyItem  ) t
  left join  Base_PRZT c on PartDesc= jylr and t.prr =c.prh
  where prcon<>'是'
  order by SubmitDate desc  ");
            DataTable dt = DataFactory.Database().FindTableBySql(sqls);
            if (dt.Rows.Count > 0)
            {
                ssb.AppendFormat(@"<table {1}>
        <tr align='center'>
  <td {0}>序号</td>
        <td {0}>PR号</td>
        <td {0}>简要内容</td>
        <td {0}>数量</td>
        <td {0}>单位</td>
        <td {0}>申请人提交</td>
        <td {0}>主管审核中</td>       
        <td {0}>采购询价中</td><td {0}>会议审核中</td><td {0}>PR通过</td><td {0}>采购确认收货</td><td {0}>申请人确认收货</td></tr>", thStyle, gridtableStyle, thStyles, thStyleTo);
                string jssdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
                        background-color: green;'";

                string jstdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
                        background-color: red;'";

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ssb.Append("<tr align='center'>");
                    int sum = i + 1;
                    ssb.AppendFormat("<td {1}>{0}</td>", sum, tdStyle);
                    ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["prr"].ToString(), tdStyle);
                    ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["PartDesc"].ToString(), tdStyle);
                    ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["RequireNum"].ToString(), tdStyle);
                    ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["Unit"].ToString(), tdStyle);
                    if (Convert.ToInt32(dt.Rows[i]["Progress"]) >= 0)
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "<lable style='color:white;'>G</lable>", jssdStyle);
                    }
                    else
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "<lable style='color:white;'>R</lable>", jstdStyle);
                    }
                    if (Convert.ToInt32(dt.Rows[i]["Progress"]) >= 1)
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "<lable style='color:white;'>G</lable>", jssdStyle);
                    }
                    else
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "<lable style='color:white;'>R</lable>", jstdStyle);
                    }
                    if (Convert.ToInt32(dt.Rows[i]["Progress"]) >= 2)
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "<lable style='color:white;'>G</lable>", jssdStyle);
                    }
                    else
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "<lable style='color:white;'>R</lable>", jstdStyle);
                    }
                    if (Convert.ToInt32(dt.Rows[i]["Progress"]) >= 3)
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "<lable style='color:white;'>G</lable>", jssdStyle);
                    }
                    else
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "<lable style='color:white;'>R</lable>", jstdStyle);
                    }
                    if (Convert.ToInt32(dt.Rows[i]["Progress"]) >= 4)
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "<lable style='color:white;'>G</lable>", jssdStyle);
                    }
                    else
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "<lable style='color:white;'>R</lable>", jstdStyle);
                    }
                    //pr

                    if (dt.Rows[i]["sjwcrq"].ToString() != "&nbsp;" && dt.Rows[i]["sjwcrq"].ToString() != "")
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "<lable style='color:white;'>G</lable>", jssdStyle);
                    }
                    else
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "<lable style='color:white;'>R</lable>", jstdStyle);
                    }
                    if (dt.Rows[i]["statea"].ToString() != "否" && dt.Rows[i]["statea"].ToString() != "")
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "<lable style='color:white;'>G</lable>", jssdStyle);
                    }
                    else
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "<lable style='color:white;'>R</lable>", jstdStyle);
                    }


                    ssb.Append("</tr>");
                }
                ssb.Append("</table>");
            }

            return Content(new JsonMessage { Success = true, Code = "1", Message = ssb.ToString() }.ToString());
        }


        public ActionResult RFQIndex()
        {
            return View();
        }

        public ActionResult RFQSelect()
        {
            return View();
        }

        public ActionResult CGBHIndex()
        {
            return View();
        }

        public ActionResult CGubmitFormTo(string KeyValue, string bhyy)
        {
            try
            {
                string Message = "驳回成功!";


                string sql = string.Format(@"select (select top 1 Email from Base_User where RealName=PersonApply) email,
(  select top 1 Email from Base_User where UserId=( select top 1 Leader from Base_User where RealName=PersonApply)) zgemail,
* from RFQ_ApplyMaster where id='{0}'", KeyValue);
                DataTable dst = DataFactory.Database().FindTableBySql(sql);
                List<string> list = new List<string>();
                list.Add(dst.Rows[0]["email"].ToString());
                if (dst.Rows[0]["zgemail"].ToString() != "Peter.Tang@herm-archer.com")
                {
                    list.Add(dst.Rows[0]["zgemail"].ToString());
                }
                List<RFQ_ApplyItem> items = prApplyBll.RFQGetItemsByIDAndProgress(KeyValue, "'1'");
                RFQ_ApplyMaster master = DataFactory.Database().FindEntity<RFQ_ApplyMaster>(KeyValue);
                string content = RFQBuildEmail(master, items);
                string upsql = string.Format(@"	update RFQ_ApplyMaster set CEOtime =NULL where ID='{0}'  update RFQ_ApplyItem set Progress='1' where ParentID='{0}'", KeyValue);
                DataFactory.Database().FindTableBySql(upsql);
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(list, new List<string> { "Peter.Tang@herm-archer.com", "Jeff.Pan@herm-archer.com" }, new List<string> {"kyle.sun@herm-archer.com" }, null, "报价申请采购驳回通知", "Hi Team,<br/><br/>驳回原因：" + bhyy + "<br/>请申请人至报价申请页面重新编辑并发起。<br/>以下具体信息" + content);
               



                return Content(new JsonMessage { Success = true, Code = "1", Message = Message }.ToString());
            }
            catch (Exception )
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" }.ToString());
            }
        }


        public ActionResult GYSDHXK()
        {
            return View();
        }
        public ActionResult GYSDHXBind()
        {
            DataFactory.Database().FindTableBySql(string.Format(@"delete from PR_ZXT"));
            for (int i = 0; i < 6; i++)
            {
                string nf = DateTime.Now.AddMonths(-i).ToString("yyyy");
                string yf = DateTime.Now.AddMonths(-i).ToString("MM");
                string ts = DateTime.Now.AddMonths(-i).ToString("yyyy-MM");
                string sql = string.Format(@"
update Base_przt set yjwcrq=NULl where yjwcrq='&nbsp;'
update Base_przt set sjwcrq=NULl where sjwcrq='&nbsp;'
select count(*) sl from (
select RIGHT('00'+CAST(year(yjwcrq) AS VARCHAR(4)),4) nf,RIGHT('00'+CAST(MONTH(yjwcrq) AS VARCHAR(2)),2) yf,'1' px,(case when yjwcrq>CONVERT(varchar(10),GETDATE(),120) then '15' else '' end )  sd,*,(	select top 1 boolstate from PR_ApplyMaster a
	    left join PR_ApplyItem b on a.ID=b.ParentID where PRNumber=prh) ja from (
	    select ( select ShortName from Base_Department where FullName=sqbm) bm,( select top 1 Po from PR_ApplyMaster where PRNumber=prh) apos,(select top 1 purord from [10.2.50.27].myoa.[dbo].T_PO_PurOrdMaster where eprnum=prh) tpo ,* from Base_przt where 1=1 
		and yjwcrq is not null  and yjwcrq is not null
	    ) t
) g where nf='{0}' and yf='{1}' and tpo is not null
 ", nf, yf);
                DataTable dst = DataFactory.Database().FindTableBySql(sql);
                string tsql = string.Format(@" 	select count(*) sl from (
select RIGHT('00'+CAST(year(yjwcrq) AS VARCHAR(4)),4) nf,RIGHT('00'+CAST(MONTH(yjwcrq) AS VARCHAR(2)),2) yf,'1' px,(case when yjwcrq>CONVERT(varchar(10),GETDATE(),120) then '15' else '' end )  sd,*,(	select top 1 boolstate from PR_ApplyMaster a
	    left join PR_ApplyItem b on a.ID=b.ParentID where PRNumber=prh) ja from (
	    select ( select ShortName from Base_Department where FullName=sqbm) bm,( select top 1 Po from PR_ApplyMaster where PRNumber=prh) apos,(select top 1 purord from [10.2.50.27].myoa.[dbo].T_PO_PurOrdMaster where eprnum=prh) tpo ,* from Base_przt where 1=1 
		and yjwcrq is not null  and yjwcrq is not null and sjwcrq<>'&nbsp;' and sjwcrq<=yjwcrq
	    ) t
) g where nf='{0}' and yf='{1}' and tpo is not null  
 ", nf, yf);
                DataTable edt = DataFactory.Database().FindTableBySql(tsql);
                DataFactory.Database().FindTableBySql(string.Format(@"insert into PR_ZXT values('{0}','{1}','{2}')", dst.Rows[0]["sl"].ToString(), edt.Rows[0]["sl"].ToString(), ts));

            }
            string gsql = string.Format(@"select * from PR_ZXT order by bz asc");
            DataTable skd = DataFactory.Database().FindTableBySql(gsql);
            return Content(skd.ToJson());
        }
    }
}
