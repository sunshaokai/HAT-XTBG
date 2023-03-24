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

namespace LeaRun.WebApp.Areas.HR.Controllers
{
    /// <summary>
    /// HR_ProbationReport[HR_ProbationReport]控制器
    /// </summary>
    public class HR_ProbationReportController : PublicController<HR_ProbationReport>
    {
        HR_ProbationReportBll HR_ProbationReportBll = new HR_ProbationReportBll();
        public ActionResult GridPageJsonNew(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = HR_ProbationReportBll.GableProbationReport(keywords, ref jqgridparam);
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
        public ActionResult SubmitForm1(HR_ProbationReport entity, string KeyValue)
        {
            try
            {
                HR_Trial_examination examin = new HR_Trial_examination();
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    HR_ProbationReport Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    examin.id = entity.id;
                    examin.Name = entity.Name;//姓名
                    examin.EIDNo = entity.Code;//工号
                    examin.Department = entity.Department;//部门
                    examin.Position = entity.Position;//职位
                    examin.Probation = entity.Dateavailable.ToString();//入职日期
                    //examin.RatingOne = entity.StandardOne;
                    //examin.RatingTwo = entity.StandardTwo;
                    //examin.RatingThree = entity.StandardThree;
                    //examin.RatingFour = entity.StandardFour;
                    //examin.RatingFive = entity.StandardFive;
                    //examin.RatingSix = entity.StandardSix;
                    //examin.CommentOne = entity.EvaluateOne;
                    //examin.CommentTwo = entity.EvaluateTwo;
                    //examin.CommentThree = entity.EvaluateThree;
                    //examin.CommentFour = entity.EvaluateFour;
                    //examin.CommentFive = entity.EvaluateFive;
                    //examin.CommentSix = entity.EvaluateSix;
                    DataFactory.Database().Insert(examin);
                    IsOk = repositoryfactory.Repository().Insert(entity);
                    StringBuilder sb = new StringBuilder();
                    sb.AppendFormat(@"
select * from Base_User  where  userid =(select Leader from Base_User where RealName ='{0}')
",examin.Name);
                    DataTable dt=  DataFactory.Database().FindTableBySql(sb.ToString());
                    StringBuilder sbUser = new StringBuilder();
                    sbUser.AppendFormat(@"select email from Base_User where RealName ='{0}'", examin.Name);
                    DataTable dtUser = DataFactory.Database().FindTableBySql(sb.ToString());
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { dt.Rows[0]["Email"].ToString() }, new List<string> { dtUser.Rows[0]["Email"].ToString(),"kyle.sun@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, "【转正提醒】员工转正申请提交、请查看", "Hi "+dt.Rows[0]["RealName"].ToString() + @",<br>  请直属领导及时完成【试用期考核评价表】主管评价，对【试用期工作报告】表格的内容进行确认，确保其内容的质量，有可行的计划和目标。直属领导必须与被评价员工面谈，澄清或确认报告里所填的自我评价（但不准更改），如果填写有错误（譬如工号、日期），请与IS&S更正。<br>请于"+ entity.Correction + "前完成所有人员的审批工作，对员工的建议和成长计划，要与公司的业务成长战略保持高度一致。未在规定日期前完成的，该员工的试用期将自动延长一个月。<br>电子流程路径：http://localhost:8083/Home/OAAccordionIndex?id=MgYY");
                    this.WriteLog(IsOk, entity, null, KeyValue, Message);
                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Kyle.Sun@herm-archer.com" }, null, null, null, "【转正提醒】员工转正申请提交、请查看", examin.Name + " 已提交转正申请、请至协同办公试用期考核评价中进行操作！");
                    //this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult information()
        {

            string UserId = ManageProvider.Provider.Current().UserId;
            string sql = string.Format(@"select * from Base_User where UserId = '{0}'", UserId);
            DataTable ListData = DataFactory.Database().FindTableBySql(sql);
            Base_User base_user = DataFactory.Database().FindEntity<Base_User>(ListData.Rows[0]["UserId"]);
            if (base_user == null)
            {
                return Content("");
            }
            Base_Employee base_employee = DataFactory.Database().FindEntity<Base_Employee>(ListData.Rows[0]["UserId"]);
            Base_Company base_company = DataFactory.Database().FindEntity<Base_Company>(ListData.Rows[0]["CompanyId"]);
            string strJson = base_user.ToJson();
            //直属领导
            if (!string.IsNullOrEmpty(base_user.Leader))
            {
                Base_User base_leader = DataFactory.Database().FindEntity<Base_User>(base_user.Leader);
                strJson = strJson.Insert(1, "\"LeaderName\":\"" + base_leader.RealName + "\",");
            }
            //职位信息
            if (base_user.PositionClass != null && base_user.PositionClass != "")
            {
                OA_ZWDJ zwdj = DataFactory.Database().FindEntity<OA_ZWDJ>(base_user.PositionClass);

                if (zwdj.id != "" && zwdj.id != null)
                {
                    strJson = strJson.Insert(1, "\"PositionClassName\":\"" + zwdj.zj + zwdj.zw + "\",");
                }
            }
            //岗位信息
            List<Base_ObjectUserRelation> postLi = DataFactory.Database().FindList<Base_ObjectUserRelation>(" and userid='" + base_user.UserId + "' and Category=3");
            string strPost = "";
            foreach (var item in postLi)
            {
                Base_Post bp = DataFactory.Database().FindEntity<Base_Post>(item.ObjectId);
                strPost += bp.FullName + "|";
            }
            if (strPost != "")
            {
                strJson = strJson.Insert(1, "\"PostNameNew\":\"" + strPost.TrimEnd('|') + "\",");
            }
            //员工信息
            strJson = strJson.Insert(1, base_employee.ToJson().Replace("{", "").Replace("}", "") + ",");
            //自定义
            strJson = strJson.Insert(1, Base_FormAttributeBll.Instance.GetBuildForm(ListData.Rows[0]["RealName"].ToString()));
            return Content(strJson);

        }

        public ActionResult ZGForm()
        {
            return View();
        }
        public ActionResult JLForm()
        {
            return View();
        }
        public ActionResult JLName()
        {
            string strJson = "";
            string UserName = ManageProvider.Provider.Current().UserName;
            strJson = JsonConvert.ToString(UserName);
            return Content(strJson);
        }
    }
}