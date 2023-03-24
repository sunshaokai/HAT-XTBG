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

using Newtonsoft.Json;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;
using HAWebMvc.DaoNAdo;
using System.Threading;

namespace LeaRun.WebApp.Areas.HR.Controllers
{
    /// <summary>
    /// HR_Trial_examination[HR_Trial_examination]控制器
    /// </summary>
    public class HR_Trial_examinationController : PublicController<HR_Trial_examination>
    {
        HR_Trial_examinationBll HR_Trial_examinationBll = new HR_Trial_examinationBll();
        public ActionResult GridPageJsonNew(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = HR_Trial_examinationBll.GableTrial(keywords, ref jqgridparam);
                var JsonData = new
                {
                    total = jqgridparam.total,
                    page = jqgridparam.page,
                    records = jqgridparam.records,
                    costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData,

                };
                //if (ListData.Rows[0]["DepartmentSign"] != null && ListData.Rows[0]["DepartmentSign"].ToString() != "" && ListData.Rows[0]["DepartmentSign"].ToString() != "&nbsp;")
                //{
                //    string KeyValue = ListData.Rows[0]["id"].ToString();
                //    StringBuilder sBuilder = new StringBuilder();
                //    string styleTd = " style='border:1px dashed green;'";
                //    sBuilder.AppendFormat("<tr><td >以下内容是新进人员试用期考核评价表，CEO已审批，请注意查看！</td></tr>");
                //    sBuilder.Append("<table><tr>");
                //    sBuilder.AppendFormat("<td {1}>{0}</td>", "<a href='http://localhost:8083/HR/HR_Assessment/HRsignature?KeyValue=" + ListData.Rows[0]["id"] + "&isJa=2'>同意</a>", styleTd);
                //    sBuilder.Append("</tr></table>");

                //    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "Kyle.Sun@herm-archer.com" }, null, null, null, "【试用期评价表】" + ManageProvider.Provider.Current().UserName + "提交了一个申请，请注意查收！",
                //                                                      sBuilder.ToString() + "</br>" + Excelgg(KeyValue));//userentity.Email
                //}
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }
        public ActionResult zgname(string KeyValue)
        {
            string strJson = "";
            string UserName = ManageProvider.Provider.Current().UserName;
            strJson = JsonConvert.ToString(UserName);
            return Content(strJson);
        }
        public ActionResult rsname(string KeyValue)
        {
            string strJson = "";
            string UserName = ManageProvider.Provider.Current().UserName;
            strJson = JsonConvert.ToString(UserName);
            return Content(strJson);
        }
        public ActionResult zgForm()
        {
            return View();
        }
        public ActionResult rsForm()
        {
            return View();
        }
        public ActionResult period(string KeyValue)
        {
            string strJson = "";
            HR_Trial_examination hr_sqglmk = DataFactory.Database().FindEntity<HR_Trial_examination>(KeyValue);
            strJson = hr_sqglmk.ToJson();
            return Content(strJson);
        }
        //HR签字
        public ActionResult HRsignature(string KeyValue)
        {
            string strJson = "";
            string UserName = ManageProvider.Provider.Current().UserName;
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format("UPDATE [dbo].[HR_Trial_examination] SET  HRsign = '{0}'  where id='{1}'", UserName, KeyValue));
            int successl = repositoryfactory.Repository().ExecuteBySql(sb);
            string time = System.DateTime.Now.ToString();
            StringBuilder sbs = new StringBuilder();
            sbs.Append(string.Format("UPDATE [dbo].[HR_Trial_examination] SET  HRsigntime = '{0}'  where id='{1}'", time, KeyValue));
            int success = repositoryfactory.Repository().ExecuteBySql(sbs);
            if (success > 0)
            {

                strJson = success.ToJson();

            }
            return Content(strJson);
        }

        public ActionResult CEOCZ(string KeyValue)
        {
            string tp1Path = Excelgg(KeyValue);
            Thread.Sleep(1000);
            string tp2Path = Excelgg1(KeyValue);
            string luj1 = tp1Path.Split('/')[7].Split('.')[0];
            string luj2 = tp2Path.Split('/')[7].Split('.')[0];
            ViewBag.luj1 = luj1;
            ViewBag.luj2 = luj2;

            return View("CEOCZ");
        }

        public ActionResult CEOSh(string KeyValue, string tion, string isok, string ysj)
        {
            string strJson = "";
            StringBuilder sb = new StringBuilder();
            string name = "";
            string strname = ",finalconclusion='通过试用期'";
            if (isok == "1")
            {
                name = "Peter Tang";
            }
            else if (isok == "2")
            {
                name = "Peter Tang";
            }
            else
            {
                name = "唐尧  不同意";
                strname = ",finalconclusion='试用期淘汰'";
            }
            string CEOsy = "";
            if (ysj != "" && ysj != null)
            {
                CEOsy = ",CEOsyyc='" + ysj + "'";
                strname = ",finalconclusion='试用期延长" + ysj + "个月' ";
            }
            sb.Append(string.Format("UPDATE [dbo].[HR_Trial_examination] SET  GMSign = '{1}',CEOPJ='{2}' {3} {4} where id='{0}'", KeyValue, name, tion, CEOsy, strname));
            int successl = repositoryfactory.Repository().ExecuteBySql(sb);
            string time = System.DateTime.Now.ToString();
            StringBuilder sbs = new StringBuilder();
            sbs.Append(string.Format("UPDATE [dbo].[HR_Trial_examination] SET  GMSigntime = '{0}',CEOPJ='{2}' where id='{1}'", time, KeyValue, tion));
            int success = repositoryfactory.Repository().ExecuteBySql(sbs);
            if (success > 0)
            {
                StringBuilder sBuilder = new StringBuilder();
                HR_Trial_examination Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);
                string sql = string.Format("select Email,realname from Base_User  where  userid =(select Leader from Base_User where RealName ='{0}')", Oldentity.Name);
                DataTable dt = DataFactory.Database().FindTableBySql(sql);
                string sqls = string.Format("select Email,ownEmail from Base_User  where  RealName ='{0}'", Oldentity.Name);
                DataTable dt1 = DataFactory.Database().FindTableBySql(sqls);
                string email = dt1.Rows[0]["Email"].ToString();
                if (email == "N/A")
                {
                    email = dt1.Rows[0]["ownEmail"].ToString(); ;
                }
                string One = Excelgg1(KeyValue);
                Thread.Sleep(1000);
                string two = Excelgge(KeyValue, ysj);
                sBuilder.AppendFormat("<tr><td >以下内容是新进人员试用期考核评价表，CEO已审批，请注意查看！</td></tr>");
                sBuilder.Append("<table><tr>");
                sBuilder.Append("</tr></table>");
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "Peter.Tang@herm-archer.com", "juana.xu@herm-archer.com" }, null, new List<string>() { "Kyle.Sun@herm-archer.com" }, null, "【试用期评价表】通知！", sBuilder.ToString() + "</br>" + One + two);
                if (name == "Peter Tang")
                {
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { email }, new List<string>() { dt.Rows[0]["Email"].ToString(), "juana.xu@herm-archer.com" }, new List<string>() { "Kyle.Sun@herm-archer.com" }, null, "【试用期评价表】通知！", @"Hi " + Oldentity.Name + @" & " + dt.Rows[0]["RealName"].ToString() + @",<br>您好" + Oldentity.Name + "您的试用期评价已审核，审核日期：" + Oldentity.sxtime + " 。</br>以下是审核结果" + One + two);
                    string ret = string.Format("select Email,ownEmail,EName,PositiveTime from Base_User  where  RealName ='{0}'", Oldentity.Name);
                    DataTable sdt1 = DataFactory.Database().FindTableBySql(ret);
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "juana.xu@herm-archer.com" }, null, new List<string>() { "Kyle.Sun@herm-archer.com" }, null, "【试用期评价表】通知！", @"Hi juana,</br>员工" + Oldentity.Name + "已通过试用期考核，成为正式员工，转正日期：" + sdt1.Rows[0]["PositiveTime"].ToString() + "。</br>新员工" + Oldentity.Name + "的试用期转正考核评价工作已结束；【试用期工作报告】【试用期考核评价表】已自动保存在协同办公系统中，请HR注意查阅。");

                 
                }
                else
                {
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { email }, new List<string>() { dt.Rows[0]["Email"].ToString(), "juana.xu@herm-archer.com" }, new List<string>() { "Kyle.Sun@herm-archer.com"}, null, "【试用期评价表】通知！", sBuilder.ToString() + "</br>" + One + two);
                }

                strJson = success.ToJson();
            }
            return Content("");
        }


        public ActionResult CEOsignature(string KeyValue)
        {
            string strJson = "";
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format("UPDATE [dbo].[HR_Trial_examination] SET  GMSign = 'Peter Tang'  where id='{0}'", KeyValue));
            int successl = repositoryfactory.Repository().ExecuteBySql(sb);
            string time = System.DateTime.Now.ToString();
            StringBuilder sbs = new StringBuilder();
            sbs.Append(string.Format("UPDATE [dbo].[HR_Trial_examination] SET  GMSigntime = '{0}'  where id='{1}'", time, KeyValue));
            int success = repositoryfactory.Repository().ExecuteBySql(sbs);
            if (success > 0)
            {
                StringBuilder sBuilder = new StringBuilder();
                HR_Trial_examination Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);
                string sql = string.Format("select Email from Base_User  where  userid =(select Leader from Base_User where RealName ='{0}')", Oldentity.Name);
                DataTable dt = DataFactory.Database().FindTableBySql(sql);
                string sqls = string.Format("select Email,ownEmail,EName,PositiveTime from Base_User  where  RealName ='{0}'", Oldentity.Name);
                DataTable dt1 = DataFactory.Database().FindTableBySql(sqls);
                string email = dt1.Rows[0]["Email"].ToString();
                string EName = dt1.Rows[0]["EName"].ToString();
                string PositiveTime = Convert.ToDateTime(dt1.Rows[0]["PositiveTime"]).ToString("yyyy年MM月dd日");
                if (email == "N/A")
                {
                    email = dt1.Rows[0]["ownEmail"].ToString(); ;
                }

                string sqlt = string.Format("select * from HR_Trial_examination where  id ='{0}'", KeyValue);
                DataTable dt2 = DataFactory.Database().FindTableBySql(sqlt);
                string result = dt2.Rows[0]["FinalConclusion"].ToString();
                string CEOsyyc = dt2.Rows[0]["CEOsyyc"].ToString();
                if (result == "通过试用期")
                {
                    sBuilder.AppendFormat("Hi " + EName + ",</br>");
                    sBuilder.AppendFormat("恭喜你通过试用期，成为正式员工，转正日期：" + PositiveTime + "；</br>");
                    sBuilder.AppendFormat("以下是你的试用期考核评价，请注意查收！</br>");
                }
                if (result == "试用期延长")
                {
                    int m = int.Parse(CEOsyyc);
                    string day = DateTime.Parse(dt1.Rows[0]["PositiveTime"].ToString()).AddMonths(m).ToString("yyyy年MM月dd日");
                    sBuilder.AppendFormat("Hi " + EName + ",</br>");
                    sBuilder.AppendFormat("根据您在试用期间的工作表现及考核评价，公司决定将您的试用期延长" + CEOsyyc + "个月，以给予您充分的准备时间，来达到岗位要求，真正成为Herm-Archer团队的一员！延长试用期至" + day + "。</br>");
                    sBuilder.AppendFormat("以下是你的试用期考核评价，请注意查收！</br>");
                }
                // sBuilder.AppendFormat("<tr><td >以下内容是新进人员试用期考核评价表，CEO已审批，请注意查看！</td></tr>");
                sBuilder.Append("<table><tr>");
                sBuilder.Append("</tr></table>");
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { email }, new List<string>() { dt.Rows[0]["Email"].ToString(), "kyle.sun@herm-archer.com" }, null, null, "【试用期评价表】通知！",
                sBuilder.ToString() + "</br>" + Excelgg(KeyValue));
                //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "kyle.sun@herm-archer.com" },null, null, null, "【试用期评价表】通知！",
                //sBuilder.ToString() + "</br>" + Excelgg(KeyValue));
                strJson = success.ToJson();
            }
            return Content(strJson);
        }
        public ActionResult CEOnotsignature(string KeyValue)
        {
            string strJson = "";
            string UserName = ManageProvider.Provider.Current().UserName;
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format("UPDATE [dbo].[HR_Trial_examination] SET  GMSign = '{0}'  where id='{1}'", UserName, KeyValue));
            int successl = repositoryfactory.Repository().ExecuteBySql(sb);
            string time = System.DateTime.Now.ToString();
            StringBuilder sbs = new StringBuilder();
            sbs.Append(string.Format("UPDATE [dbo].[HR_Trial_examination] SET  GMSigntime = '{0}'  where id='{1}'", time, KeyValue));
            int success = repositoryfactory.Repository().ExecuteBySql(sbs);
            if (success > 0)
            {
                StringBuilder sBuilder = new StringBuilder();
                sBuilder.AppendFormat("<tr><td >以下内容是新进人员试用期考核评价表，CEO已审批，请注意查看！</td></tr>");
                sBuilder.Append("<table><tr>");
                sBuilder.Append("</tr></table>");
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "juana.xu@herm-archer.com" }, null, new List<string>() { "kyle.sun@herm-archer.com" }, null, "【试用期评价表】" + ManageProvider.Provider.Current().UserName + "提交了一个申请，请注意查收！", sBuilder.ToString() + "</br>" + Excelgg(KeyValue));
                strJson = success.ToJson();
            }
            return Content(strJson);
        }

        public virtual ActionResult SubmitFormt(HR_Trial_examination entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    HR_Trial_examination Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);
                    StringBuilder sb = new StringBuilder();
                    sb.AppendFormat(@"
select Email from Base_User  where  userid =(select Leader from Base_User where code ='{0}')
", entity.EIDNo);
                    DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
                    StringBuilder sbUser = new StringBuilder();
                    sbUser.AppendFormat(@"select Email from Base_User where code ='{0}'", entity.EIDNo);
                    DataTable dtUser = DataFactory.Database().FindTableBySql(sbUser.ToString());
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "juana.xu@herm-archer.com" }, new List<string> { dt.Rows[0]["Email"].ToString(), dtUser.Rows[0]["Email"].ToString() }, new List<string> {"kyle.sun@herm-archer.com" }, null, "【转正提醒】员工转正申请通知", @"Hi juana,<br>请HR及时完成【试用期考核评价表】人事评价，并提交CEO批准。HR要对【试用期工作报告】【试用期考核评价表】这两份表格的内容进行确认，确保其内容的质量，对于培养员工，有可行的计划和明确的目标。不合格的话，经过当面沟通后，退回给部门直属领导。<br>请于" + entity.sxtime + "前完成所有人员的审批工作。未在规定日期前完成的，该员工的试用期将自动延长一个月。<br>电子流程路径：http://localhost:8083/Home/OAAccordionIndex?id=MgYY");
                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Kyle.Sun@herm-archer.com" }, null, null, null, "【转正提醒】员工转正申请确认、请查看", Oldentity.Name + ": 已提交申请并且部门主管已评价、请至协同办公试用期考核评价中进行人事操作！");
                    //this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    IsOk = repositoryfactory.Repository().Insert(entity);
                    this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public virtual ActionResult SubmitFormtRS(HR_Trial_examination entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    HR_Trial_examination Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);
                }
                else
                {
                    entity.Create();
                    IsOk = repositoryfactory.Repository().Insert(entity);
                    this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        #region 提交
        public ActionResult Submit(string KeyValue)
        {//试用期评价
            string tp1Path = Excelgg(KeyValue);
            Thread.Sleep(1000);
            string tp2Path = Excelgg1(KeyValue);
            string luj1 = tp1Path.Split('/')[7].Split('.')[0];
            string luj2 = tp2Path.Split('/')[7].Split('.')[0];
            StringBuilder sBuilder = new StringBuilder();
            string styleTd = " style='border:1px dashed green;'";
            HR_Trial_examination entity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
            sBuilder.AppendFormat("Hi Peter,<br>请CEO及时完成【试用期考核评价表】CEO审核。CEO要对【试用期工作报告】【试用期考核评价表】这两份表格的内容进行确认，确保其内容的质量，有可行培养员工的计划和目标，与公司业务成长战略保持高度一致，作出最终的审核意见。不合格的话，退回给HR。<br>请于" + entity.sxtime + "前完成所有人员的审批工作。未在规定日期前完成的，该员工的试用期将自动延长一个月。");
            sBuilder.Append("<table><tr>");
            sBuilder.AppendFormat("<td {1}>{0}</td>", "<a href='http://localhost:8083/HR/HR_Trial_examination/CEOCZ?KeyValue=" + KeyValue + "&isJa=2&luj1=" + luj1 + "&luj2=" + luj2 + "'>点击处理</a>", styleTd);
            sBuilder.Append("</tr></table>");

            StringBuilder sbUser = new StringBuilder();
            sbUser.AppendFormat(@"select Email from Base_User where code ='{0}'", entity.EIDNo);
            DataTable dtUser = DataFactory.Database().FindTableBySql(sbUser.ToString());
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"
select Email from Base_User  where  userid =(select Leader from Base_User where code ='{0}')
", entity.EIDNo);
            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
            string one = Excelgg(KeyValue);
            string two = Excelgg1(KeyValue);
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "Peter.Tang@herm-archer.com" }, new List<string> { dt.Rows[0]["Email"].ToString(), dtUser.Rows[0]["Email"].ToString(), "kyle.sun@herm-archer.com" }, new List<string>() { "Kyle.Sun@herm-archer.com" }, null, "【新进人员试用期考核评价表】" + ManageProvider.Provider.Current().UserName + "提交了一个申请，请注意查收！", sBuilder.ToString() + "</br>" + tp1Path + tp2Path);//userentity.Email

            



            return Content(new JsonMessage { Success = true, Code = "1", Message = "提交成功！" }.ToString());
        }
        #endregion

        #region Excel 赋值
        public string Excelgge(string KeyValue, string isok)
        {

            HR_Trial_examination hr_sqglmk = DataFactory.Database().FindEntity<HR_Trial_examination>(KeyValue);
            Dictionary<int[], string> di = new Dictionary<int[], string>();
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            di.Add(new int[] { 3, 3 }, hr_sqglmk.Name);
            di.Add(new int[] { 3, 10 }, hr_sqglmk.EIDNo);
            di.Add(new int[] { 4, 3 }, hr_sqglmk.Department);
            di.Add(new int[] { 4, 10 }, hr_sqglmk.Probation);
            if (hr_sqglmk.Position != "&nbsp;")
            {
                di.Add(new int[] { 5, 3 }, hr_sqglmk.Position);
            }
            di.Add(new int[] { 5, 10 }, hr_sqglmk.Evaluatordate.ToString());
            di.Add(new int[] { 9, 8 }, hr_sqglmk.RatingOne);
            if (hr_sqglmk.CommentOne != "&nbsp;")
            {
                di.Add(new int[] { 9, 11 }, hr_sqglmk.CommentOne);
            }
            di.Add(new int[] { 10, 8 }, hr_sqglmk.RatingTwo);
            if (hr_sqglmk.CommentTwo != "&nbsp;")
            {
                di.Add(new int[] { 10, 11 }, hr_sqglmk.CommentTwo);
            }
            di.Add(new int[] { 11, 8 }, hr_sqglmk.RatingThree);
            if (hr_sqglmk.CommentThree != "&nbsp;")
            {
                di.Add(new int[] { 11, 11 }, hr_sqglmk.CommentThree);
            }
            di.Add(new int[] { 12, 8 }, hr_sqglmk.RatingFour);
            if (hr_sqglmk.CommentFour != "&nbsp;")
            {
                di.Add(new int[] { 12, 11 }, hr_sqglmk.CommentFour);
            }
            di.Add(new int[] { 13, 8 }, hr_sqglmk.RatingFive);
            if (hr_sqglmk.CommentFive != "&nbsp;")
            {
                di.Add(new int[] { 13, 11 }, hr_sqglmk.CommentFive);
            }
            di.Add(new int[] { 14, 8 }, hr_sqglmk.RatingSix);
            if (hr_sqglmk.CommentSix != "&nbsp;")
            {
                di.Add(new int[] { 14, 11 }, hr_sqglmk.CommentSix);
            }
            if (hr_sqglmk.Managercmt != "&nbsp;")
            {
                di.Add(new int[] { 16, 3 }, hr_sqglmk.Managercmt);
            }
            if (hr_sqglmk.ManagerName != "&nbsp;")
            {
                di.Add(new int[] { 17, 6 }, hr_sqglmk.ManagerName);
            }
            di.Add(new int[] { 17, 10 }, hr_sqglmk.Nametime.ToString());
            if (hr_sqglmk.Areasmpt != "&nbsp;")
            {
                di.Add(new int[] { 18, 3 }, hr_sqglmk.Areasmpt);
            }
            if (isok != "" && isok != null)
            {
                if (hr_sqglmk.FinalConclusion != "&nbsp;")
                {
                    di.Add(new int[] { 20, 3 }, "试用期延长");
                }
            }
            else
            {
                if (hr_sqglmk.FinalConclusion != "&nbsp;")
                {
                    di.Add(new int[] { 20, 3 }, hr_sqglmk.FinalConclusion);
                }
            }
            //di.Add(new int[] { 20, 10 }, Convert.ToDateTime(hr_sqglmk.sxtime).ToString("yyyy/MM/dd"));
            if (hr_sqglmk.FinalConclusion == "通过试用期")
            {
                di.Add(new int[] { 23, 8 }, "");
                di.Add(new int[] { 23, 8 }, "");
                di.Add(new int[] { 23, 11 }, "");
            }
            else
            {
                if (hr_sqglmk.CEOsyyc != "&nbsp;")
                {
                    di.Add(new int[] { 23, 10 }, hr_sqglmk.CEOsyyc);
                }
            }
            if (hr_sqglmk.Managercmtes != "&nbsp;")
            {
                di.Add(new int[] { 21, 3 }, hr_sqglmk.Managercmtes);
            }
            if (hr_sqglmk.FinalConclusion != "&nbsp;")
            {
                di.Add(new int[] { 22, 3 }, hr_sqglmk.FinalConclusion);
                di.Add(new int[] { 22, 10 }, Convert.ToDateTime(hr_sqglmk.sxtime).ToString("yyyy/MM/dd"));
            }
            if (hr_sqglmk.DepartmentSign != "&nbsp;")
            {
                di.Add(new int[] { 25, 8 }, hr_sqglmk.DepartmentSign);
            }
            di.Add(new int[] { 25, 13 }, DateTime.Now.ToString("yyyy/MM/dd"));
            if (hr_sqglmk.HRsign != "&nbsp;")
            {
                di.Add(new int[] { 26, 8 }, hr_sqglmk.HRsign);
            }
            di.Add(new int[] { 26, 13 }, Convert.ToDateTime(hr_sqglmk.HRsigntime).ToString("yyyy/MM/dd"));
            if (hr_sqglmk.GMSign != "&nbsp;")
            {
                di.Add(new int[] { 27, 8 }, hr_sqglmk.GMSign);
            }
            di.Add(new int[] { 27, 13 }, Convert.ToDateTime(hr_sqglmk.GMSigntime).ToString("yyyy/MM/dd"));
            FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\试用期考核评价.xls");

            downFileNewPath = @"~\Resource\Document\hr\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\hr\" + name + ".xls";
            fi.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcel(fileNewPath, di, null);
            IList<string> attachment = new List<string>();
            attachment.Add(AppDomain.CurrentDomain.BaseDirectory + downFileNewPath.Replace("~", ""));
            OfficeConverter oc = new OfficeConverter();
            string pdfPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\hr\" + name + ".pdf";
            oc.ExcelConverterToPdf(fileNewPath, pdfPath);
            attachment.Add(pdfPath);
            string html = "";
            Pdf2ImageConverter(out html, pdfPath, name);

            return html;
        }
        public string Excelgg(string KeyValue)
        {

            HR_Trial_examination hr_sqglmk = DataFactory.Database().FindEntity<HR_Trial_examination>(KeyValue);
            Dictionary<int[], string> di = new Dictionary<int[], string>();
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            di.Add(new int[] { 3, 3 }, hr_sqglmk.Name);
            di.Add(new int[] { 3, 10 }, hr_sqglmk.EIDNo);
            di.Add(new int[] { 4, 3 }, hr_sqglmk.Department);
            di.Add(new int[] { 4, 10 }, hr_sqglmk.Probation);
            if (hr_sqglmk.Position != "&nbsp;")
            {
                di.Add(new int[] { 5, 3 }, hr_sqglmk.Position);
            }
            di.Add(new int[] { 5, 10 }, hr_sqglmk.Evaluatordate.ToString());
            di.Add(new int[] { 9, 8 }, hr_sqglmk.RatingOne);
            if (hr_sqglmk.CommentOne != "&nbsp;")
            {
                di.Add(new int[] { 9, 11 }, hr_sqglmk.CommentOne);
            }
            di.Add(new int[] { 10, 8 }, hr_sqglmk.RatingTwo);
            if (hr_sqglmk.CommentTwo != "&nbsp;")
            {
                di.Add(new int[] { 10, 11 }, hr_sqglmk.CommentTwo);
            }
            di.Add(new int[] { 11, 8 }, hr_sqglmk.RatingThree);
            if (hr_sqglmk.CommentThree != "&nbsp;")
            {
                di.Add(new int[] { 11, 11 }, hr_sqglmk.CommentThree);
            }
            di.Add(new int[] { 12, 8 }, hr_sqglmk.RatingFour);
            if (hr_sqglmk.CommentFour != "&nbsp;")
            {
                di.Add(new int[] { 12, 11 }, hr_sqglmk.CommentFour);
            }
            di.Add(new int[] { 13, 8 }, hr_sqglmk.RatingFive);
            if (hr_sqglmk.CommentFive != "&nbsp;")
            {
                di.Add(new int[] { 13, 11 }, hr_sqglmk.CommentFive);
            }
            di.Add(new int[] { 14, 8 }, hr_sqglmk.RatingSix);
            if (hr_sqglmk.CommentSix != "&nbsp;")
            {
                di.Add(new int[] { 14, 11 }, hr_sqglmk.CommentSix);
            }
            if (hr_sqglmk.Managercmt != "&nbsp;")
            {
                di.Add(new int[] { 16, 3 }, hr_sqglmk.Managercmt);
            }
            if (hr_sqglmk.ManagerName != "&nbsp;")
            {
                di.Add(new int[] { 17, 6 }, hr_sqglmk.ManagerName);
            }
            di.Add(new int[] { 17, 10 }, hr_sqglmk.Nametime.ToString());
            if (hr_sqglmk.Areasmpt != "&nbsp;")
            {
                di.Add(new int[] { 18, 3 }, hr_sqglmk.Areasmpt);
            }
            if (hr_sqglmk.FinalConclusion != "&nbsp;")
            {
                di.Add(new int[] { 20, 3 }, hr_sqglmk.FinalConclusion);
            }
            if (hr_sqglmk.FinalConclusion.Contains("延长"))
            {
                di.Add(new int[] { 20, 10 }, hr_sqglmk.xzyc);
            }

            if (hr_sqglmk.FinalConclusion == "通过试用期")
            {
                di.Add(new int[] { 23, 8 }, "");
                di.Add(new int[] { 23, 8 }, "");
                di.Add(new int[] { 23, 11 }, "");
            }
            else
            {
                if (hr_sqglmk.CEOsyyc != "&nbsp;")
                {
                    di.Add(new int[] { 23, 10 }, hr_sqglmk.CEOsyyc);
                }
            }
            if (hr_sqglmk.Managercmtes != "&nbsp;")
            {
                di.Add(new int[] { 21, 3 }, hr_sqglmk.Managercmtes);
            }
            if (hr_sqglmk.FinalConclusion != "&nbsp;")
            {
                di.Add(new int[] { 22, 3 }, hr_sqglmk.FinalConclusion);
            }
            if (hr_sqglmk.DepartmentSign != "&nbsp;")
            {
                di.Add(new int[] { 25, 8 }, hr_sqglmk.DepartmentSign);
            }
            di.Add(new int[] { 25, 13 }, Convert.ToDateTime(hr_sqglmk.Signtime).ToString("yyyy/MM/dd"));
            if (hr_sqglmk.HRsign != "&nbsp;")
            {
                di.Add(new int[] { 26, 8 }, hr_sqglmk.HRsign);
            }
            di.Add(new int[] { 26, 13 }, Convert.ToDateTime(hr_sqglmk.HRsigntime).ToString("yyyy/MM/dd"));
            if (hr_sqglmk.GMSign != "&nbsp;")
            {
                di.Add(new int[] { 27, 8 }, hr_sqglmk.GMSign);
            }
            di.Add(new int[] { 27, 13 }, Convert.ToDateTime(hr_sqglmk.GMSigntime).ToString("yyyy/MM/dd"));
            FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\试用期考核评价.xls");

            downFileNewPath = @"~\Resource\Document\hr\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\hr\" + name + ".xls";
            fi.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcel(fileNewPath, di, null);
            IList<string> attachment = new List<string>();
            attachment.Add(AppDomain.CurrentDomain.BaseDirectory + downFileNewPath.Replace("~", ""));
            OfficeConverter oc = new OfficeConverter();
            string pdfPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\hr\" + name + ".pdf";
            oc.ExcelConverterToPdf(fileNewPath, pdfPath);
            attachment.Add(pdfPath);
            string html = "";
            Pdf2ImageConverter(out html, pdfPath, name);

            return html;
        }


        public string Excelgg1(string KeyValue)
        {

            HR_ProbationReport hr_sqglmk = DataFactory.Database().FindEntity<HR_ProbationReport>(KeyValue);
            Dictionary<int[], string> di = new Dictionary<int[], string>();
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            di.Add(new int[] { 2, 3 }, hr_sqglmk.Name);
            di.Add(new int[] { 2, 7 }, hr_sqglmk.Code);
            di.Add(new int[] { 2, 12 }, hr_sqglmk.Department);
            if (hr_sqglmk.Position != "&nbsp;")
            {
                di.Add(new int[] { 3, 3 }, hr_sqglmk.Position);
            }
            di.Add(new int[] { 3, 7 }, hr_sqglmk.Dateavailable.ToString());
            di.Add(new int[] { 3, 12 }, hr_sqglmk.Correction.ToString());
            di.Add(new int[] { 3, 12 }, hr_sqglmk.Correction.ToString());
            di.Add(new int[] { 5, 0 }, hr_sqglmk.Operatingduty);
            if (hr_sqglmk.StandardOne != "&nbsp;")
            {
                di.Add(new int[] { 10, 8 }, hr_sqglmk.StandardOne);
            }
            di.Add(new int[] { 10, 10 }, hr_sqglmk.EvaluateOne);
            if (hr_sqglmk.StandardTwo != "&nbsp;")
            {
                di.Add(new int[] { 11, 8 }, hr_sqglmk.StandardTwo);
            }
            di.Add(new int[] { 11, 10 }, hr_sqglmk.EvaluateTwo);
            if (hr_sqglmk.StandardThree != "&nbsp;")
            {
                di.Add(new int[] { 12, 8 }, hr_sqglmk.StandardThree);
            }
            di.Add(new int[] { 12, 10 }, hr_sqglmk.EvaluateThree);
            if (hr_sqglmk.StandardFour != "&nbsp;")
            {
                di.Add(new int[] { 13, 8 }, hr_sqglmk.StandardFour);
            }
            di.Add(new int[] { 13, 10 }, hr_sqglmk.EvaluateFour);
            if (hr_sqglmk.StandardFive != "&nbsp;")
            {
                di.Add(new int[] { 14, 8 }, hr_sqglmk.StandardFive);
            }
            di.Add(new int[] { 14, 10 }, hr_sqglmk.EvaluateFive);
            if (hr_sqglmk.StandardSix != "&nbsp;")
            {
                di.Add(new int[] { 15, 8 }, hr_sqglmk.StandardSix);
            }
            di.Add(new int[] { 15, 10 }, hr_sqglmk.EvaluateSix);
            if (hr_sqglmk.Improvement != "&nbsp;")
            {
                di.Add(new int[] { 17, 0 }, hr_sqglmk.Improvement);
            }
            if (hr_sqglmk.Improvement1 != "&nbsp;")
            {
                di.Add(new int[] { 20, 0 }, hr_sqglmk.Improvement1);
            }
            if (hr_sqglmk.Recommendations != "&nbsp;")
            {
                di.Add(new int[] { 23, 0 }, hr_sqglmk.Recommendations);
            }
            if (hr_sqglmk.Training != "&nbsp;")
            {
                di.Add(new int[] { 26, 0 }, hr_sqglmk.Training);
            }
            if (hr_sqglmk.Score != "&nbsp;")
            {
                di.Add(new int[] { 29, 12 }, hr_sqglmk.Score);
            }
            di.Add(new int[] { 31, 4 }, hr_sqglmk.Name);
            FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\试用期工作报告(员工).xls");

            downFileNewPath = @"~\Resource\Document\hr\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\hr\" + name + ".xls";
            fi.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcel(fileNewPath, di, null);
            IList<string> attachment = new List<string>();
            attachment.Add(AppDomain.CurrentDomain.BaseDirectory + downFileNewPath.Replace("~", ""));
            OfficeConverter oc = new OfficeConverter();
            string pdfPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\hr\" + name + ".pdf";
            oc.ExcelConverterToPdf(fileNewPath, pdfPath);
            attachment.Add(pdfPath);
            string html = "";
            Pdf2ImageConverter(out html, pdfPath, name);

            return html;
        }
        #endregion

        #region 文件转换后存放的路径
        public static bool Pdf2ImageConverter(out string html, string convertFile, string name, string dirPath = null, bool ignoreExist = true)
        {
            html = "";
            try
            {
                //open document
                Document pdfDocument = new Document(convertFile);
                string dirName = string.Format("{0}.image", convertFile.Substring(convertFile.LastIndexOf('\\') + 1)); //转换后的图片存放目录

                dirPath = dirPath ?? System.Web.HttpContext.Current.Server.MapPath(string.Format("/Resource/ConvertFiles/pdf/{0}/", dirName));

                if (!Directory.Exists(dirPath))
                {
                    Directory.CreateDirectory(dirPath);
                }
                else
                {
                    if (ignoreExist)
                    {
                        Directory.Delete(dirPath, true);
                        Directory.CreateDirectory(dirPath);
                    }
                    else
                    {
                        return true;
                    }
                }

                for (var i = 0; i < pdfDocument.Pages.Count; i++)
                {
                    using (FileStream imageStream = new FileStream(string.Format("{0}\\{1}.png", dirPath, (i + 1)), FileMode.Create))
                    {
                        Resolution resolution = new Resolution(100);
                        JpegDevice jpegDevice = new JpegDevice(resolution, 70);
                        jpegDevice.Process(pdfDocument.Pages[i + 1], imageStream);

                        imageStream.Close();

                        html += "<img src='http://localhost:8083/" + string.Format("/Resource/ConvertFiles/pdf/{0}/", dirName) + (i + 1) + ".png' /><br/>";
                    }
                }
                //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "PDFTEST  " + DateTime.Now.ToString("yyyy-MM-dd").Replace("/", "-"), html.ToString());
                return true;
            }
            catch (Exception ex)
            {
                string s = ex.StackTrace;
                return false;
            }
        }
        #endregion

    }
}