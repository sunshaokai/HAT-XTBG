using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using LeaRun.DataAccess;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LeaRun.Entity.HR;
using LeaRun.Business.HR;
using System.Text;
using LeaRun.Repository;
using System.Data.Common;
using LeaRun.WebApp.Areas.OA.Controllers;


namespace LeaRun.WebApp.Areas.HR.Controllers
{
    /// <summary>
    /// HR_Resume_58[HR_Resume_58]控制器
    /// </summary>
    public class HR_ResumeController : Controller
    {
        HR_Resume_58 bll = new HR_Resume_58();
        HR_Resume_zhilian cll = new HR_Resume_zhilian();
        HR_ResumeScreeningBll dll = new HR_ResumeScreeningBll();
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ActionResult OFIndex()
        {
            return View();
        }
        public ActionResult OEIndex()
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
        public ActionResult Detail()
        {
            return View();
        }
        public ActionResult GridPageJsonNew(JqGridParam jqgridparam)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(@"SELECT ID,'' as leaderemail,
      RealName,Gender,Age,ResumeType,JobApplication,WorkingPlace,SalaryExpectation,PresentPosition
      ,WorkExperience ,Mobile,Email,CurrentResidence,ExistingUnit,Education ,GraduateSchool ,Professional,DownloadDate
      ,FeedbackState FROM  HR_Resume_58 ");
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = DataFactory.Database().FindTableBySql(sb.ToString());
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
            catch (Exception e)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + e.Message);
                return null;
            }
        }

        public ActionResult SHowSx(JqGridParam jqgridparam)
        {
            try
            {
                StringBuilder ssb = new StringBuilder();
                ssb.AppendFormat(@"
	  select n.email as leaderemail,m.*,JobApplication as 'PostName' from HR_Resume_58 m
	 left join (  select a.PostName,a.DepartmentName, b.Gender,b.Age,b.WorkExperience,a.email from HR_ResumeScreening a
	 inner join HR_ScreeningConditions b on a.id=b.mainid) as n on m.JobApplication =n.PostName 
	 where m.Gender=n.Gender and m.Age between 
	 (select top 1 value from (
SELECT * FROM [dbo].[SplitString] (
   n.Age
  ,'-'
  ,1)) as t)
	  and 
	  (
	  select top 1 value from (
SELECT * FROM [dbo].[SplitString] (
   n.Age
  ,'-'
  ,1)) as t
  order by id desc 
	  )  and m.WorkExperience between(select top 1 value from (
SELECT * FROM [dbo].[SplitString] (
   n.WorkExperience
  ,'-'
  ,1)) as t)and  (select top 1 value from (SELECT * FROM [dbo].[SplitString] (n.WorkExperience,'-',1)) as t
  order by id desc ) 
");
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = DataFactory.Database().FindTableBySql(ssb.ToString());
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
        public ActionResult SHowSxNew(JqGridParam jqgridparam)
        {
            try
            {
                StringBuilder ssb = new StringBuilder();
                ssb.AppendFormat(@"
	  select n.email as leaderemail,datediff(year, Birthday,getdate()) as age,m.*,JobApplication as 'PostName' from HR_Resume_zhilian m
	 left join (  select a.PostName,a.DepartmentName, b.Gender,b.Age,b.WorkExperience,a.email from HR_ResumeScreening a
	 inner join HR_ScreeningConditions b on a.id=b.mainid) as n on m.JobApplication=n.PostName 
	 where m.Gender=n.Gender   and m.WorkingLife between(select top 1 value from (
SELECT * FROM [dbo].[SplitString] (
   n.WorkExperience
  ,'-'
  ,1)) as t) and  (select top 1 value from (SELECT * FROM [dbo].[SplitString] (n.WorkExperience,'-',1)) as t
  order by id desc ) 
  and 
  datediff(year, Birthday,getdate()) between (select top 1 value from (
SELECT * FROM [dbo].[SplitString] (
   datediff(year, Birthday,getdate()) 
  ,'-'
  ,1)) as t)
	  and 
	  (
	  select top 1 value from (
SELECT * FROM [dbo].[SplitString] (
   datediff(year, Birthday,getdate()) 
  ,'-'
  ,1)) as t
  order by id desc)
");
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = DataFactory.Database().FindTableBySql(ssb.ToString());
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
        /// 
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="Year"></param>
        /// <param name="playear"></param>
        /// <returns></returns>
        public ActionResult GridPageJsonNew1(JqGridParam jqgridparam)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat(@"SELECT ID ,'' as leaderemail,RealName,LabelName,JobApplication,Gender,Birthday,WorkingLife,Mobile,Email,CurrentResidence,PostalAddress,RegisteredResidence,ExistingUnit,PresentPosition,GraduateSchool,Professional,Education,ExpectedSalary,DeliveryTime FROM HR_Resume_zhilian ");
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = DataFactory.Database().FindTableBySql(sb.ToString());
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
            catch (Exception e)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + e.Message);
                return null;
            }


        }
        public ActionResult GridPageJsonNew2( JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = dll.OfficeOrdData(ref jqgridparam);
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
        public ActionResult SubmitForm(HR_ResumeScreening entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    HR_ResumeScreening Oldentity = DataFactory.Database().FindEntity<HR_ResumeScreening>(KeyValue);//获取没更新之前实体对象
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

        public ActionResult SubmitFormNew(HR_ResumeScreening entity, string sonEntity, string KeyValue)
        {
            try
            {
                IDatabase database = DataFactory.Database();
                DbTransaction isOpenTrans = database.BeginTrans();
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    HR_ResumeScreening Oldentity = DataFactory.Database().FindEntity<HR_ResumeScreening>(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = DataFactory.Database().Update(entity);
                    database.Delete("HR_ScreeningConditions", "mainid", KeyValue, isOpenTrans);
                }
                else
                {
                    entity.Create();
                    IsOk = DataFactory.Database().Insert(entity);
                }
                if (sonEntity != "" && sonEntity != null)
                {
                   
                    List<HR_ScreeningConditions> AccessoryList = sonEntity.JonsToList<HR_ScreeningConditions>();
                    for (int i = 0; i < AccessoryList.Count; i++)
                    {
                        HR_ScreeningConditions sg = AccessoryList[i];
                        sg.Create();
                        sg.mainid = KeyValue;
                        database.Insert<HR_ScreeningConditions>(sg, isOpenTrans);
                    }
                }
                database.Commit();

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
        public ActionResult SetForm(string KeyValue)
        {
            HR_ResumeScreening entity = DataFactory.Database().FindEntity<HR_ResumeScreening>(KeyValue);
            return Content(entity.ToJson());
        }

        /// <summary>
        /// 表单赋值
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        public ActionResult SetFormNew(string KeyValue)
        {
            HR_ScreeningConditions entity = DataFactory.Database().FindEntityByWhere<HR_ScreeningConditions>(" and mainid='"+KeyValue+"'");
            return Content(entity.ToJson());
        }

        /// <summary>
        /// 给部门负责人发送简历邮件 58同城
        /// </summary>
        /// <param name="emailStr">邮箱数据</param>
        /// <returns></returns>
        public ActionResult SendToLeader(string id, string leaderemail, string KeyValue)
        {
            string[] idSplit = id.Split(',');
            string[] leaderemailSplit = leaderemail.Split(',');
            for (int i = 0; i < idSplit.Length; i++)
            {
                HR_Resume_58 hr_58 = DataFactory.Database().FindEntity<HR_Resume_58>(idSplit[i]);
                StringBuilder sb = new StringBuilder();
                string style = " style='width:160px;height:30px;font-size:20px;border:1px solid gray; '";
                sb.AppendFormat(@"<table style='border:1px; cellpadding:12px; cellspacing:0px; align:center'>
        <tr align='center'>
			<td colspan='5'style='border:1px solid gray'>基本信息</td>
        </tr>
        <tr align='center'>
            <td {0}> 姓名:</td><td {0}>{1}</td>
            <td {0}> 性别:</td><td {0}>{2}</td>
            <td rowspan='5'></td>
        </tr>
        <tr align='center'>
            <td {0}> 毕业院校:</td><td {0}>{3}</td>
            <td {0}> 最高学历:</td><td {0}>{4}</td>
        </tr>
        <tr align='center'>
            <td {0}> 专业:</td><td {0}>{5}</td>
            <td {0}> 年龄:</td><td {0}>{6}</td>
        </tr>
        <tr align='center'>
            <td {0}> 居住地:</td><td {0}>{7}</td>
            <td {0}> 手机号码:</td><td {0}>{8}</td>
        </tr>
        <tr align ='center'>
            <td {0}> 邮箱:</td ><td {0}>{9}</td>
            <td {0}> 现工作单位:</td ><td {0}>{10}</td>
        </tr>
        <tr align ='center'>
            <td {0}> 应聘职位:</td ><td {0}>{11}</td>
            <td {0}> 现职位:</td ><td {0}>{12}</td>
        </tr>
        <tr align ='center'>
            <td {0}> 期望工作地址:</td ><td {0}>{13}</td>
            <td {0}> 期望薪资:</td ><td {0}>{14}</td>
        </tr>
        <tr align ='center'>
            <td {0}> 简历类型:</td ><td {0}>{15}</td>
            <td {0}> 工作经验:</td ><td {0}>{16}</td>
        </tr>
    </table> ", style, hr_58.RealName, hr_58.Gender, hr_58.GraduateSchool, hr_58.Education, hr_58.Professional, hr_58.Age, hr_58.CurrentResidence,
    hr_58.Mobile, hr_58.Email, hr_58.ExistingUnit, hr_58.JobApplication, hr_58.PresentPosition, hr_58.WorkingPlace, hr_58.SalaryExpectation, hr_58.ResumeType, hr_58.WorkExperience);
                sb.AppendFormat("<td >{0}</td>", "<a href='http://localhost:8083/HR/HR_Resume/AgreeFunction?KeyValue=" + id + "&ly=58'>同意约面试</a>&nbsp;<a href='http://localhost:8083/HR/HR_Resume/RejectFunction?KeyValue=" + id + "&ly=58'>拒绝约面试</a>");
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new string[] { leaderemailSplit[i] }, null, null, null, "58同城" + hr_58.RealName + "投递了一份简历", sb.ToString());
                hr_58.isEmail = "1";
                DataFactory.Database().Update(hr_58);
                
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = "发送成功！" }.ToString());
        }
        #region 是否约面试
        /// <summary>
        /// 同意约面试
        /// </summary>
        /// <param name="KeyValue">数据ID</param>
        /// <param name="ly">数据来源（58、智联）</param>
        /// <returns></returns>
        public ActionResult AgreeFunction( string KeyValue, string ly)
        {
            try
            {
                //更新简历表里面的新增的那个是否约面试状态为1
                StringBuilder sb = new StringBuilder();
                StringBuilder sbCard = new StringBuilder();
                StringBuilder sbFiche = new StringBuilder();
                string tm = System.DateTime.Now.ToString();
                string[] idSplit = KeyValue.Split(',');
                switch (ly)
                {
                    case "58":
                        sb.Append(string.Format("UPDATE HR_Resume_58 SET isInterview='1' where id='{0}'", KeyValue));
                        DataFactory.Database().ExecuteBySql(sb);
                        sb.Clear();
                        //给HR发一份邮件（包含卡片式简历信息），内容写上请尽快约此人过来面试
                        for (int i = 0; i < idSplit.Length; i++)
                        {
                            HR_Resume_58 hr_58 = DataFactory.Database().FindEntity<HR_Resume_58>(idSplit[i]);
                            string style = " style='width:160px;height:30px;font-size:20px;border:1px solid gray; '";
                            sbCard.AppendFormat(@"<table style='border:1px; cellpadding:12px; cellspacing:0px; align:center'>
        <tr align='center'>
			<td colspan='5'style='border:1px solid gray'>基本信息</td>
        </tr>
        <tr align='center'>
            <td {0}> 姓名:</td><td {0}>{1}</td>
            <td {0}> 性别:</td><td {0}>{2}</td>
            <td rowspan='5'></td>
        </tr>
        <tr align='center'>
            <td {0}> 毕业院校:</td><td {0}>{3}</td>
            <td {0}> 最高学历:</td><td {0}>{4}</td>
        </tr>
        <tr align='center'>
            <td {0}> 专业:</td><td {0}>{5}</td>
            <td {0}> 年龄:</td><td {0}>{6}</td>
        </tr>
        <tr align='center'>
            <td {0}> 居住地:</td><td {0}>{7}</td>
            <td {0}> 手机号码:</td><td {0}>{8}</td>
        </tr>
        <tr align ='center'>
            <td {0}> 邮箱:</td ><td {0}>{9}</td>
            <td {0}> 现工作单位:</td ><td {0}>{10}</td>
        </tr>
        <tr align ='center'>
            <td {0}> 应聘职位:</td ><td {0}>{11}</td>
            <td {0}> 现职位:</td ><td {0}>{12}</td>
        </tr>
        <tr align ='center'>
            <td {0}> 期望工作地址:</td ><td {0}>{13}</td>
            <td {0}> 期望薪资:</td ><td {0}>{14}</td>
        </tr>
        <tr align ='center'>
            <td {0}> 简历类型:</td ><td {0}>{15}</td>
            <td {0}> 工作经验:</td ><td {0}>{16}</td>
        </tr>
    </table> ", style, hr_58.RealName, hr_58.Gender, hr_58.GraduateSchool, hr_58.Education, hr_58.Professional, hr_58.Age, hr_58.CurrentResidence,
                hr_58.Mobile, hr_58.Email, hr_58.ExistingUnit, hr_58.JobApplication, hr_58.PresentPosition, hr_58.WorkingPlace, hr_58.SalaryExpectation, hr_58.ResumeType, hr_58.WorkExperience);
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread( new string[] { "juana.xu@herm-archer.com" }, null, new string[] { "kyle.sun@herm-archer.com" },null, "请尽快约此人面试", sbCard.ToString());
                        }
                        break;
                    case "zhilian":
                        sb.Append(string.Format("UPDATE HR_Resume_zhilian SET isInterview='1' where id='{0}'", KeyValue));
                        DataFactory.Database().ExecuteBySql(sb);
                        sb.Clear();
                        //给HR发一份邮件（包含卡片式简历信息），内容写上请尽快约此人过来面试
                        for (int i = 0; i < idSplit.Length; i++)
                        {
                            HR_Resume_zhilian hr_zhilian = DataFactory.Database().FindEntity<HR_Resume_zhilian>(idSplit[i]);
                            string style = " style='width:160px;height:30px;font-size:20px;border:1px solid gray; '";
                            sbFiche.AppendFormat(@"<table style='border:1px; cellpadding:12px; cellspacing:0px; align:center'>
        <tr align='center'>
			<td colspan='5'style='border:1px solid gray'>基本信息</td>
        </tr>
        <tr align='center'>
            <td {0}> 姓名:</td><td {0}>{1}</td>
            <td {0}> 性别:</td><td {0}>{2}</td>
            <td rowspan='5'></td>
        </tr>
        <tr align='center'>
            <td {0}> 毕业院校:</td><td {0}>{3}</td>
            <td {0}> 最高学历:</td><td {0}>{4}</td>
        </tr>
        <tr align='center'>
            <td {0}> 专业:</td><td {0}>{5}</td>
            <td {0}> 出生日期:</td><td {0}>{6}</td>
        </tr>
        <tr align='center'>
            <td {0}> 居住地:</td><td {0}>{7}</td>
            <td {0}> 手机号码:</td><td {0}>{8}</td>
        </tr>
        <tr align ='center'>
            <td {0}> 邮箱:</td ><td {0}>{9}</td>
            <td {0}> 现工作单位:</td ><td {0}>{10}</td>
        </tr>
        <tr align ='center'>
            <td {0}> 应聘职位:</td ><td {0}>{11}</td>
            <td {0}> 现职位:</td ><td {0}>{12}</td>
        </tr>
        <tr align ='center'>
            <td {0}> 户口:</td ><td {0}>{13}</td>
            <td {0}> 期望月薪(税前):</td ><td {0}>{14}</td>
        </tr>
        <tr align ='center'>
            <td {0}> 通讯地址:</td ><td {0}>{15}</td>
            <td {0}> 工作经验:</td ><td {0}>{16}</td>
        </tr>
    </table> ", style, hr_zhilian.RealName, hr_zhilian.Gender, hr_zhilian.GraduateSchool, hr_zhilian.Education, hr_zhilian.Professional, hr_zhilian.Birthday, hr_zhilian.CurrentResidence,
                hr_zhilian.Mobile, hr_zhilian.Email, hr_zhilian.ExistingUnit, hr_zhilian.JobApplication, hr_zhilian.PresentPosition, hr_zhilian.RegisteredResidence, hr_zhilian.ExpectedSalary, hr_zhilian.PostalAddress, hr_zhilian.WorkingLife);
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new string[] { "juana.xu@herm-archer.com" }, null, new string[] { "kyle.sun@herm-archer.com" },null, "请尽快约此人面试", sbFiche.ToString());
                        }
                        break;
                    default:
                        break;
                }
              
                return Content(new JsonMessage { Success = true, Code = "1", Message = "已同意约面试" }.ToString());
            }
            catch
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败" }.ToString());
            }
        }
        /// <summary>
        /// 拒绝约面试
        /// </summary>
        /// <param name="KeyValue">数据ID</param>
        /// <param name="ly">数据来源（58、智联）</param>
        /// <returns></returns>
        public ActionResult RejectFunction(string KeyValue, string ly)
        {
            try
            {
                //更新简历表里面的新增的那个是否约面试状态为0
                StringBuilder sb = new StringBuilder();
                switch (ly)
                {
                    case "58":
                        sb.Append(string.Format("UPDATE HR_Resume_58 SET isInterview='0' where id='{0}'", KeyValue));
                        break;
                    case "智联":
                        sb.Append(string.Format("UPDATE HR_Resume_zhilian SET isInterview='0' where id='{0}'", KeyValue));
                        break;
                    default:
                        break;
                }
                int success = DataFactory.Database().ExecuteBySql(sb);
                return Content(new JsonMessage { Success = true, Code = "1", Message = "已拒绝约面试" }.ToString());
            }
            catch
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败" }.ToString());
            }
        }
        #endregion
        /// <summary>
        /// 给部门负责人发送简历邮件 智联招聘
        /// </summary>
        /// <param name="emailStr">邮箱数据</param>
        /// <returns></returns>
        public ActionResult SendToLeaderNew(string id, string leaderemail, string KeyValue)
        {
            string[] idSplit = id.Split(',');
            string[] leaderemailSplit = leaderemail.Split(',');
            for (int i = 0; i < idSplit.Length; i++)
            {
                HR_Resume_zhilian hr_zhilian = DataFactory.Database().FindEntity<HR_Resume_zhilian>(idSplit[i]);
                StringBuilder sb = new StringBuilder();
                string style = " style='width:160px;height:30px;font-size:20px;border:1px solid gray; '";
                sb.AppendFormat(@"<table style='border:1px; cellpadding:12px; cellspacing:0px; align:center'>
        <tr align='center'>
			<td colspan='5'style='border:1px solid gray'>基本信息</td>
        </tr>
        <tr align='center'>
            <td {0}> 姓名:</td><td {0}>{1}</td>
            <td {0}> 性别:</td><td {0}>{2}</td>
            <td rowspan='5'></td>
        </tr>
        <tr align='center'>
            <td {0}> 毕业院校:</td><td {0}>{3}</td>
            <td {0}> 最高学历:</td><td {0}>{4}</td>
        </tr>
        <tr align='center'>
            <td {0}> 专业:</td><td {0}>{5}</td>
            <td {0}> 出生日期:</td><td {0}>{6}</td>
        </tr>
        <tr align='center'>
            <td {0}> 居住地:</td><td {0}>{7}</td>
            <td {0}> 手机号码:</td><td {0}>{8}</td>
        </tr>
        <tr align ='center'>
            <td {0}> 邮箱:</td ><td {0}>{9}</td>
            <td {0}> 现工作单位:</td ><td {0}>{10}</td>
        </tr>
        <tr align ='center'>
            <td {0}> 应聘职位:</td ><td {0}>{11}</td>
            <td {0}> 现职位:</td ><td {0}>{12}</td>
        </tr>
        <tr align ='center'>
            <td {0}> 户口:</td ><td {0}>{13}</td>
            <td {0}> 期望月薪(税前):</td ><td {0}>{14}</td>
        </tr>
        <tr align ='center'>
            <td {0}> 通讯地址:</td ><td {0}>{15}</td>
            <td {0}> 工作经验:</td ><td {0}>{16}</td>
        </tr>
    </table> ", style, hr_zhilian.RealName, hr_zhilian.Gender, hr_zhilian.GraduateSchool, hr_zhilian.Education, hr_zhilian.Professional, hr_zhilian.Birthday, hr_zhilian.CurrentResidence,
    hr_zhilian.Mobile, hr_zhilian.Email, hr_zhilian.ExistingUnit, hr_zhilian.JobApplication, hr_zhilian.PresentPosition, hr_zhilian.RegisteredResidence, hr_zhilian.ExpectedSalary, hr_zhilian.PostalAddress, hr_zhilian.WorkingLife);
                sb.AppendFormat("<td >{0}</td>", "<a href='http://localhost:8083/HR/HR_Resume/AgreeFunction?KeyValue=" + id + "&ly=zhilian'>同意约面试</a>&nbsp;<a href='http://localhost:8083/HR/HR_Resume/RejectFunction?KeyValue=" + id + "&ly=zhilian'>拒绝约面试</a>");
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new string[] { leaderemailSplit[i] }, null, null, null, "智联招聘" + hr_zhilian.RealName + "投递了一份简历", sb.ToString());
                hr_zhilian.isEmail = "1";
                DataFactory.Database().Update(hr_zhilian);
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = "发送成功！" }.ToString());
        }
        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <param name="ParentId">判断是否有子节点</param>
        /// <returns></returns>
        public virtual ActionResult Delete(string KeyValue, string ParentId, string DeleteMark)
        {
            string[] array = KeyValue.Split(',');
            try
            {
                var Message = "删除失败。";
                int IsOk = 0;
                if (!string.IsNullOrEmpty(ParentId))
                {
                    if (DataFactory.Database().FindCount<HR_ResumeScreening>("ParentId", ParentId) > 0)
                    {
                        throw new Exception("当前所选有子节点数据，不能删除。");
                    }
                }
                //直接删除
                if (string.IsNullOrEmpty(DeleteMark))
                {
                    IsOk = DataFactory.Database().Delete<HR_ResumeScreening>(array);
                    if (IsOk > 0)
                    {
                        Message = "删除成功。";
                    }
                }
                else //物理删除
                {
                    string KeyField = DatabaseCommon.GetKeyField<HR_ResumeScreening>().ToString();
                    HR_ResumeScreening entity = new HR_ResumeScreening();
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

        public ActionResult GetPostNameCategory()
        {
            List<CostAccountDto> li = new List<CostAccountDto>();
            string sql = " select JobApplication from HR_Resume_58 GROUP BY JobApplication";
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (DataHelper.IsExistRows(dt))
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    CostAccountDto dto = new CostAccountDto();
                    dto.Code = dt.Rows[i]["JobApplication"].ToString();
                    dto.FullName = dt.Rows[i]["JobApplication"].ToString();
                    li.Add(dto);
                }
            }
            return Content(li.ToJson());
        }

    }
}