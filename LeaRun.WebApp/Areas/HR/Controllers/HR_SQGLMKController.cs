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


namespace LeaRun.WebApp.Areas.HR.Controllers
{
    /// <summary>
    /// HR_SQGLMK[HR_SQGLMK]控制器
    /// </summary>
    public class HR_SQGLMKController : PublicController<HR_SQGLMK>
    {
        HR_SQGLMKBll ob = new HR_SQGLMKBll();
        public ActionResult fbForm()
        {
            return View();
        }

        public ActionResult GridPageJsonNew(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = ob.GetRyzbData(keywords, ref jqgridparam);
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
        /// CEO审批
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        public ActionResult SalesPass(string KeyValue)
        {
            string uname = "";
            HR_SQGLMK entity = DataFactory.Database().FindEntity<HR_SQGLMK>(KeyValue);
            uname = entity.Apt;
            Base_User tity = DataFactory.Database().FindEntity<Base_User>(uname);
            string strJson = "";
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format("UPDATE [dbo].[HR_SQGLMK] SET  cwsh='2' where id='{0}'", KeyValue));
            sb.Append(string.Format("UPDATE [dbo].[HR_SQGLMK] SET  Approver = 'Peter Tang' where id='{0}'", KeyValue));
            int success = repositoryfactory.Repository().ExecuteBySql(sb);
            if (success > 0)
            {
                StringBuilder sBuilder = new StringBuilder();
                sBuilder.AppendFormat("<tr><td >以下附件是人员增补申请单，请注意查看！</td></tr>");
                sBuilder.Append("<table><tr>");
                sBuilder.Append("</tr></table>");
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "juana.xu@herm-archer.com" }, new List<string>() { "kyle.sun@herm-archer.com","peter.tang@herm-archer.com" }, null, null, "【人员增补申请】" + uname + "的申请CEO已同意，请发送招聘信息！",
                                                           sBuilder.ToString() + "</br>" + Excelgg(KeyValue));//userentity.Email
                //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "kyle.sun@herm-archer.com"},null, null, null, "【人员增补申请】" + uname + "的申请CEO已同意，请发送招聘信息！",
                  //                                         sBuilder.ToString() + "</br>" + Excelgg(KeyValue));//userentity.Email
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new string[] { tity.Email }, null, null, null, "【人员增补申请】" + "您的申请CEO已同意",
                                                          sBuilder.ToString() + "</br>" + Excelgg(KeyValue));//userentity.Email
                strJson = success.ToJson();
            }
            return Content(strJson);
        }


        public ActionResult SalesPassEmill(string KeyValue)
        {
            string uname = "";
            HR_SQGLMK entity = DataFactory.Database().FindEntity<HR_SQGLMK>(KeyValue);
            uname = entity.Apt;
            Base_User tity = DataFactory.Database().FindEntity<Base_User>(uname);
            string strJson = "";
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format("UPDATE [dbo].[HR_SQGLMK] SET  cwsh='2' where id='{0}'", KeyValue));
            sb.Append(string.Format("UPDATE [dbo].[HR_SQGLMK] SET  Approver = 'Peter Tang' where id='{0}'", KeyValue));
            int success = repositoryfactory.Repository().ExecuteBySql(sb);
            if (success > 0)
            {
                StringBuilder sBuilder = new StringBuilder();
                sBuilder.AppendFormat("<tr><td >以下附件是人员增补申请单，请注意查看！</td></tr>");
                sBuilder.Append("<table><tr>");
                sBuilder.Append("</tr></table>");
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "juana.xu@herm-archer.com" }, new List<string>() { "kyle.sun@herm-archer.com" }, null, null, "【人员增补申请】" + uname + "的申请CEO已同意，请发送招聘信息！",
                                                            sBuilder.ToString() + "</br>" + Excelgg(KeyValue));//userentity.Email
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new string[] { tity.Email }, null, null, null, "【人员增补申请】" + "您的申请CEO已同意",
                                                          sBuilder.ToString() + "</br>" + Excelgg(KeyValue));//userentity.Email
                //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "kyle.sun@herm-archer.com"}, null, null, null, "【人员增补申请】" + uname + "的申请CEO已同意，请发送招聘信息！",
                //                                            sBuilder.ToString() + "</br>" + Excelgg(KeyValue));
                strJson = success.ToJson();
            }
            return Content("已同意");
        }
        public ActionResult SQOver(string KeyValue)
        {
            string uname = "";
            HR_SQGLMK entity = DataFactory.Database().FindEntity<HR_SQGLMK>(KeyValue);
            uname = entity.Apt;
            Base_User tity = DataFactory.Database().FindEntity<Base_User>(uname);
            string strJson = "";
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format("UPDATE [dbo].[HR_SQGLMK] SET  cwsh = '3' where id='{0}'", KeyValue));
            sb.Append(string.Format("UPDATE [dbo].[HR_SQGLMK] SET  Approver = 'Peter Tang' where id='{0}'", KeyValue));
            int success = repositoryfactory.Repository().ExecuteBySql(sb);
            if (success > 0)
            {
                StringBuilder sBuilder = new StringBuilder();
                sBuilder.AppendFormat("<tr><td >以下附件是人员增补申请单，请注意查看！</td></tr>");
                sBuilder.Append("<table><tr>");
                sBuilder.Append("</tr></table>");
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new string[] { tity.Email }, null, null, null, "【人员增补申请】" + uname + "的申请CEO已拒绝！",
                                                           sBuilder.ToString() + "</br>" + Excelgg(KeyValue));//userentity.Email
                //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "lingxian.shen@herm-archer.com" }, null, new List<string>() { "kyle.Sun@herm-archer.com" }, null, "【人员增补申请】" + ManageProvider.Provider.Current().UserName + "的申请CEO已拒绝！",
                //                                              sBuilder.ToString() + "</br>" + html);//userentity.Email

                strJson = success.ToJson();
            }
            return Content(strJson);
        }
        public ActionResult SQOverEmill(string KeyValue, string Reason)
        {
            string strJson = "";
            StringBuilder sb = new StringBuilder();
            string uname = "";
            HR_SQGLMK entity = DataFactory.Database().FindEntity<HR_SQGLMK>(KeyValue);
            uname = entity.Apt;
            Base_User tity = DataFactory.Database().FindEntity<Base_User>(uname);
            sb.Append(string.Format("UPDATE [dbo].[HR_SQGLMK] SET  cwsh = '3' where id='{0}'", KeyValue));
            sb.Append(string.Format("UPDATE [dbo].[HR_SQGLMK] SET  Approver = 'Peter Tang' where id='{0}'", KeyValue));
            sb.Append(string.Format("UPDATE [dbo].[HR_SQGLMK] SET  yj ='{0}' where id ='{1}'", Reason, KeyValue));
            int success = repositoryfactory.Repository().ExecuteBySql(sb);
            if (success > 0)
            {
                string styleTd = " style='border:1px dashed green;'";
                StringBuilder sBuilder = new StringBuilder("<tr><td >以下附件是人员增补申请单，请注意查看！<br>拒绝原因：" + Reason + "</td></tr><table><tr></tr></table>");
                sBuilder.Append("<table><tr>");
                sBuilder.AppendFormat("<td {1}>{0}</td>", "<a href='http://localhost:8083/HR/HR_SQGLMK/fbForm?KeyValue=" + KeyValue +"'>修改</a>", styleTd);
                sBuilder.Append("</tr></table>");
                //sBuilder.AppendFormat();
                //sBuilder.Append("");
                //sBuilder.Append("");
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new string[] { tity.Email }, null, null, null, "【人员增补申请】" + uname + "的申请CEO已拒绝！",
                                                           sBuilder.ToString() + "</br>" + Excelgg(KeyValue));//userentity.Email
                //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "lingxian.shen@herm-archer.com" }, null, new List<string>() { "kyle.Sun@herm-archer.com" }, null, "【人员增补申请】" + ManageProvider.Provider.Current().UserName + "的申请CEO已拒绝！",
                 //                                             sBuilder.ToString() + "</br>" + html);//userentity.Email
                strJson = success.ToJson();
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = "已拒绝" }.ToString());
        }

        public ActionResult Reasons(string KeyValue)
        {
            var feedback = "";
            feedback = @" <meta charset='utf-8' /><script src='..\..\4Dmodel\Scripts\jquery-1.9.0.min.js'></script>";
            feedback += @"<script src='..\..\Content\Scripts\learunui-framework.js'></script>";
            feedback += @"<script src='..\..\Content\Metronic\layouts\layout2\css\layout.css'></script>";
            feedback += @"<script src='..\..\Content\Metronic\Custom\layer\layer.js'></script>";
            feedback += "<script type = \"text/javascript\">";
            feedback += "function Rejection(der){";
            feedback += "var der = $(der).val();";
            feedback += "var KeyValue = GetQuery(\"KeyValue\");";
            feedback += "AjaxJson(\"/HR/HR_SQGLMK/SQOverEmill\",{ KeyValue: KeyValue, Reason: der}, function (data) {";
            feedback += "tipDialog(data.Message, 3, data.Code);setTimeout(function(){window.close()},2000) ;";
            feedback += "})";
            feedback += "}";
            feedback += "</script>";
            feedback += "<div style=\"text-align:center; margin: 0px;  margin-top:20%\">";
            feedback += "<div>";
            feedback += "<div style=\"text-align:center; margin: 0px; \">";
            feedback += "<label style=\"color:red;size:16px;\">拒绝理由</label>";
            feedback += "</div>";
            feedback += "<br>";
            feedback += "<div class=\"input-icon right\" style=\"text-align:center; width: 100 %; height: 100 %; margin: 0px; \">";
            feedback += "<textarea id = \"Jobdescription\" name = \"Jobdescription\" maxlength = 2000 type = \"text\" class=\"form-control\" style=\"width:50%;height:100px;\"></textarea>";
            feedback += "</div>";
            feedback += "</div>";
            feedback += "<br>";
            feedback += "<div style=\"text-align:center; margin: 0px; \">";
            feedback += "<button type=\"button\"style=\"width: 100px; height: 30px; background-color: green\" onclick=\"Rejection('#Jobdescription')\">确定</button>";
            feedback += "</div>";
            feedback += "</div>";
            return Content(feedback);
        }
        /// <summary>
        ///提交部分
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        public ActionResult SQGLMKSubmit(string KeyValue,string Name)
        {
            if (string.IsNullOrEmpty(Name))
            {
                Name = ManageProvider.Provider.Current().UserName;
            }
            string strJson = "";
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format("UPDATE [dbo].[HR_SQGLMK] SET  HRexamine='2' where id='{0}'", KeyValue));
            sb.Append(string.Format("UPDATE [dbo].[HR_SQGLMK] SET  cwsh='1' where id='{0}'", KeyValue));
            int success = repositoryfactory.Repository().ExecuteBySql(sb);
            if (success > 0)
            {
                StringBuilder sBuilder = new StringBuilder();
                string styleTd = " style='border:1px dashed green;'";
                sBuilder.AppendFormat("<tr><td >以下附件是人员增补申请单，请注意查看！是否同意！请点击下面按钮</td></tr>");
                sBuilder.Append("<table><tr>");
                sBuilder.AppendFormat("<td {1}>{0}</td>", "<a href='http://localhost:8083/HR/HR_SQGLMK/SalesPassEmill?KeyValue=" + KeyValue + "&isJa=2'>同意申请</a>&nbsp;<a href='http://localhost:8083/HR/HR_SQGLMK/Reasons?KeyValue=" + KeyValue + "&isJa=3'>不同意申请</a>", styleTd);
                sBuilder.Append("</tr></table>");
                string tsql= string.Format(@"select * from Base_防重复邮件 where id='{0}'",KeyValue);
                DataTable tdt= DataFactory.Database().FindTableBySql(tsql);
                if (tdt.Rows.Count>0)
                {
                    return Content("您已同意、请勿重复点击！");
                }
                else
                {
                    DataFactory.Database().FindTableBySql(string.Format(@"insert into Base_防重复邮件 values('{0}','{1}','{2}','{3}')", KeyValue, DateTime.Now.ToString(), "人员信息提交", ""));
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new string[] { "Peter.Tang@herm-archer.com" }, null, new string[] {"kyle.sun@herm-archer.com" }, null, "【人员增补申请】" + Name + "提交了一个申请！",
                                                      sBuilder.ToString() + "</br>" + Excelgg(KeyValue));//userentity.Email
                }
            
                //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new string[] { "kyle.sun@herm-archer.com" }, null, null, null, "【人员增补申请】" + Name + "提交了一个申请！",
                 //                                         sBuilder.ToString() + "</br>" + Excelgg(KeyValue));//userentity.Email
                //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "lingxian.shen@herm-archer.com" }, null, new List<string>() { "kyle.Sun@herm-archer.com" }, null, "【人员增补申请】" + ManageProvider.Provider.Current().UserName + "提交了一个申请，请注意查收！",
                //                                                  sBuilder.ToString() + "</br>" + html);//userentity.Email
                strJson = success.ToJson();

            }
            return Content("同意申请成功！");
        }
        public ActionResult SQGLMKSubmitNew(string KeyValue, string Name)
        {
            if (string.IsNullOrEmpty(Name))
            {
                Name = ManageProvider.Provider.Current().UserName;
            }
            string strJson = "";
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format("UPDATE [dbo].[HR_SQGLMK] SET  HRexamine='1' where id='{0}'", KeyValue));
            int success = repositoryfactory.Repository().ExecuteBySql(sb);
            if (success > 0)
            {
                StringBuilder sBuilder = new StringBuilder();
                string styleTd = " style='border:1px dashed green;'";
                sBuilder.AppendFormat("<tr><td >以下附件是人员增补申请单，请注意查看！是否同意！请点击下面按钮</td></tr>");
                sBuilder.Append("<table><tr>");
                sBuilder.AppendFormat("<td {1}>{0}</td>", "<a href='http://localhost:8083/HR/HR_SQGLMK/SQGLMKSubmit?KeyValue=" + KeyValue + "&isJa=2'>同意申请</a>&nbsp;<a href='http://localhost:8083/HR/HR_SQGLMK/Reasons?KeyValue=" + KeyValue + "&isJa=3'>不同意申请</a>", styleTd);
                sBuilder.Append("</tr></table>");
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new string[] { "juana.xu@herm-archer.com" }, new string[] { "lingxian.shen@herm-archer.com" }, new string[] {"kyle.sun@herm-archer.com" }, null, "【人员增补申请】" + Name + "提交了一个申请！",
                                                          sBuilder.ToString() + "</br>" + Excelgg(KeyValue));//userentity.Email
                //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new string[] { "kyle.sun@herm-archer.com" }, null, null, null, "【人员增补申请】" + Name + "提交了一个申请！",
                  //                                        sBuilder.ToString() + "</br>" + Excelgg(KeyValue));//userentity.Email
                //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "lingxian.shen@herm-archer.com" }, null, new List<string>() { "kyle.Sun@herm-archer.com" }, null, "【人员增补申请】" + ManageProvider.Provider.Current().UserName + "提交了一个申请，请注意查收！",
                //                                                  sBuilder.ToString() + "</br>" + html);//userentity.Email
                strJson = success.ToJson();

            }
            return Content(strJson);
        }
        #region
        public string Excelgg(string KeyValue)
        {
           
            HR_SQGLMK hr_sqglmk = DataFactory.Database().FindEntity<HR_SQGLMK>(KeyValue);
            Dictionary<int[], string> di = new Dictionary<int[], string>();

            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            string namestr = @"1、年薪（税前）：________" + hr_sqglmk.Salary + "_________人民币;\r\n 2、两年内培训投资: __________" + hr_sqglmk.Train + "__________人民币;\r\n 3、期望带来增长金额：第一年：_____" + hr_sqglmk.IncreasedAmount + "_________人民币;第二年：_________" + hr_sqglmk.IncreasedAmountNew + "_________人民币";
            string Company = @"■汉捷机械部件          □汉美综合科技          □翰华炜志";
            string Companylist = @"□汉捷机械部件          ■汉美综合科技          □翰华炜志";
            string Companynew = @"□汉捷机械部件          □汉美综合科技          ■翰华炜志";
            string Context = "";
            if (hr_sqglmk.Affiliatedcompany == "汉捷机械部件")
            {
                Context= Company.ToString();
            }
             else if (hr_sqglmk.Affiliatedcompany == "汉美综合科技")
            {
                Context=Companylist.ToString();
            }
            else if (hr_sqglmk.Affiliatedcompany == "翰华炜志")
            {
                Context=Companynew.ToString();
            }
            string Reasona = @"■离职补充（成本不增加）         □离职补充（成本增加）         □扩编新增         □其他";
            string Reasonb = @"□离职补充（成本不增加）         ■离职补充（成本增加）         □扩编新增         □其他";
            string Reasonc = @"□离职补充（成本不增加）         □离职补充（成本增加）         ■扩编新增         □其他";
            string Reasond = @"□离职补充（成本不增加）         □离职补充（成本增加）         □扩编新增         ■其他";
            string ReasonNew = "";
            if (hr_sqglmk.Altmade == "离职补充(成本不增加)")
            {
                ReasonNew = Reasona.ToString();
            }
            else if (hr_sqglmk.Altmade == "离职补充(成本增加)")
            {
                ReasonNew = Reasonb.ToString();
            }
            else if (hr_sqglmk.Altmade == "扩编新增")
            {
                ReasonNew = Reasonc.ToString();
            }
            else if (hr_sqglmk.Altmade == "其他")
            {
                ReasonNew = Reasond.ToString();
            }

            di.Add(new int[] { 1, 2 }, Context);
            di.Add(new int[] { 1, 10 }, hr_sqglmk.Apd);
            di.Add(new int[] { 2, 2 }, hr_sqglmk.Staffpost);
            di.Add(new int[] { 2, 6 }, hr_sqglmk.Position);
            di.Add(new int[] { 2, 10 }, hr_sqglmk.Costcenter);
            di.Add(new int[] { 3, 2 }, hr_sqglmk.Budget);
            di.Add(new int[] { 3, 6 }, hr_sqglmk.Pay);
            di.Add(new int[] { 3, 10 }, hr_sqglmk.Altpeople.ToString());
            di.Add(new int[] { 4, 2 }, ReasonNew);
            di.Add(new int[] { 5, 2 }, namestr);
            di.Add(new int[] { 7, 0 }, hr_sqglmk.Jobdescription);
            di.Add(new int[] { 17, 2 }, hr_sqglmk.education);
            di.Add(new int[] { 18, 2 }, hr_sqglmk.experience);
            di.Add(new int[] { 19, 2 }, hr_sqglmk.SkillRqt);
            di.Add(new int[] { 24, 2 }, hr_sqglmk.characterRqt);
            di.Add(new int[] { 25, 2 }, hr_sqglmk.Applydate.ToString());
            di.Add(new int[] { 25, 8 }, hr_sqglmk.demanddate.ToString());
            if (hr_sqglmk.Apt != "&nbsp;")
            {
                di.Add(new int[] { 27, 0 }, hr_sqglmk.Apt);
            }
            string HRexamine = "";
            if (hr_sqglmk.HRexamine=="2")
            {
                HRexamine = "徐伟娟";
                di.Add(new int[] { 27, 4 }, HRexamine);
                di.Add(new int[] { 28, 4 }, DateTime.Now.ToString("yyyy年MM月dd日"));
            }
            if (hr_sqglmk.Approver != "&nbsp;" && hr_sqglmk.cwsh == "2" )
            {
                di.Add(new int[] { 27, 8 }, hr_sqglmk.Approver);
                di.Add(new int[] { 28, 8 }, DateTime.Now.ToString("yyyy年MM月dd日"));
            }
            di.Add(new int[] { 28, 0 },Convert.ToDateTime( hr_sqglmk.Applydate).ToString("yyyy年MM月dd日"));
            FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\hrryzbTemplete.xls");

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
        public ActionResult Name(string KeyValue)
        {
            string usname = "";
            if (!string.IsNullOrEmpty(KeyValue))
            {
                StringBuilder dt = new StringBuilder();
                dt.AppendFormat(@"select * from HR_SQGLMK where id = '{0}'", KeyValue);
                DataTable dtable = DataFactory.Database().FindTableBySql(dt.ToString());
                usname = dtable.Rows[0]["apt"].ToString();
            }
            StringBuilder sb = new StringBuilder();
            if (ManageProvider.Provider.Current().DepartmentName == "智能战略后勤部" || ManageProvider.Provider.Current().DepartmentName == "人事部" || ManageProvider.Provider.Current().UserName == "朱佳庆"|| ManageProvider.Provider.Current().UserName == "张星")
            {
                sb.AppendFormat(@"  
WITH CTE AS 
(
--父项
select DepartmentId,CompanyId from Base_Department
where  Enabled=1
UNION ALL 
--递归结果集中的下级 
SELECT a.DepartmentId,a.CompanyId 
FROM Base_Department a
INNER JOIN CTE b ON b.DepartmentId=a.CompanyId and Enabled=1 and Manager <> '34AB9ECC-BC8E-49DB-A812-AFB93E3D6B70'
)

SELECT a.* 
FROM Base_Department a
INNER JOIN CTE t ON a.DepartmentId=t.DepartmentId 
 
");
            }
            else
            {
              
                sb.AppendFormat(@"  
WITH CTE AS 
(
--父项
select DepartmentId,CompanyId from Base_Department
where Manager='{0}' and Enabled=1
UNION ALL 
--递归结果集中的下级 
SELECT a.DepartmentId,a.CompanyId 
FROM Base_Department a
INNER JOIN CTE b ON b.DepartmentId=a.CompanyId and Enabled=1 and Manager <> '34AB9ECC-BC8E-49DB-A812-AFB93E3D6B70'
)

SELECT a.* 
FROM Base_Department a
INNER JOIN CTE t ON a.DepartmentId=t.DepartmentId 
 
", ManageProvider.Provider.Current().UserId);
            }
            

            DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
            var JsonData = new
            {
                rows = list,
            };
            return Content(JsonData.ToJson());
        }

        public ActionResult Selection(string KeyValue)
        {
            string strJson = "";
            Base_User user = DataFactory.Database().FindEntityByWhere<Base_User>(" and DepartmentName='" + KeyValue + "'");
            if (user.CostCenter != null && user.ToString() != "&nbsp;")
            {
                strJson = user.ToJson();
            }
            else
            {
                KeyValue = ManageProvider.Provider.Current().DepartmentName;
                Base_User userE = DataFactory.Database().FindEntityByWhere<Base_User>(" and DepartmentName='" + KeyValue + "'");
                strJson = userE.ToJson();
            }
            return Content(strJson);
        }

        public ActionResult Gangweixz(string KeyValue)
        {
            DataTable list;
            if (ManageProvider.Provider.Current().DepartmentName== "智能战略后勤部"|| ManageProvider.Provider.Current().DepartmentName == "人事部"|| ManageProvider.Provider.Current().UserName == "朱佳庆"|| ManageProvider.Provider.Current().UserName == "张星")
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat(@"select * from   Base_Post ");
                list = DataFactory.Database().FindTableBySql(sb.ToString());
                var JsonData = new
                {
                    rows = list,
                };
                return Content(JsonData.ToJson());
            }
            if (KeyValue == "" || KeyValue == null)
            {
                KeyValue = ManageProvider.Provider.Current().DepartmentId;
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat(@"select * from   Base_Post	where DepartmentId='{0}'", KeyValue);
                list = DataFactory.Database().FindTableBySql(sb.ToString());
            }
            else
            {
                StringBuilder sbt = new StringBuilder();
                sbt.AppendFormat(@"select * from   Base_User	where DepartmentName='{0}'", KeyValue);
                DataTable listsbt = DataFactory.Database().FindTableBySql(sbt.ToString());
                if (DataHelper.IsExistRows(listsbt))
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendFormat(@"select * from   Base_Post	where DepartmentId='{0}'", listsbt.Rows[0]["departmentid"]);
                    list = DataFactory.Database().FindTableBySql(sb.ToString());
                }
                else
                {
                    StringBuilder sbe = new StringBuilder();
                    sbe.AppendFormat(@"SELECT  *
                            FROM    ( SELECT    d.DepartmentId ,
                                                c.FullName AS CompanyName ,
                                                d.CompanyId ,
                                                d.Code ,
                                                d.FullName ,
                                                d.ShortName ,
                                                d.Nature ,
                                                u.RealName AS Manager ,
                                                d.Phone ,
                                                d.Fax ,
                                                d.Enabled ,
                                                d.SortCode ,
                                                d.Remark
                                      FROM      Base_Department d
                                                LEFT JOIN Base_Company c ON c.CompanyId = d.CompanyId
                                                LEFT JOIN dbo.Base_User u ON u.UserId = d.Manager
                                    ) T
                            WHERE   FullName='{0}'", KeyValue);
                    DataTable listetr = DataFactory.Database().FindTableBySql(sbe.ToString());
                    StringBuilder sbere = new StringBuilder();
                    sbere.AppendFormat(@"select * from   Base_Post	where DepartmentId='{0}'", listetr.Rows[0]["departmentid"]);
                    DataTable liste = DataFactory.Database().FindTableBySql(sbere.ToString());
                    var JsonData = new
                    {
                        rows = liste,
                    };
                    return Content(JsonData.ToJson());
                }
            }
            if (DataHelper.IsExistRows(list))
            {
                var JsonData = new
                {
                    rows = list,
                };
                return Content(JsonData.ToJson());
            }
            else {
                StringBuilder sbe = new StringBuilder();
                sbe.AppendFormat(@"select * from   Base_Post	where CompanyId='{0}'", KeyValue);
                DataTable liste = DataFactory.Database().FindTableBySql(sbe.ToString());
                var JsonData = new
                {
                    rows = liste,
                };
                return Content(JsonData.ToJson());
            }
        }

        public ActionResult SetNewForm(string KeyValue)
        {
            try
            {
                HR_SQGLMK entity = DataFactory.Database().FindEntity<HR_SQGLMK>(KeyValue);
                return Content(entity.ToJson());
            }
            catch (Exception)
            {

                throw;
            }
        }
        public ActionResult SubmitNewForm(HR_SQGLMK entity, string KeyValue)
        {
            entity.id = KeyValue;
            string Name = entity.Apt;
            DataFactory.Database().Update<HR_SQGLMK>(entity);

            return SQGLMKSubmit(KeyValue,Name);
        }
        public ActionResult Costcenter(string KeyValue)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"select * from Base_Department where FullName ='{0}'", KeyValue);
            DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
            var JsonData = new
            {
                rows = list
            };
            return Content(JsonData.ToJson());
        }

        public ActionResult F_Index()
        {
            return View();
        }


        public ActionResult SHowT()
        {
            return View();
        }


        public ActionResult ZPXMRBG(string taskId)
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
           

            StringBuilder sb = new StringBuilder();
            string sql = string.Format(@" 	 select Apd,Staffpost,Altmade,Altpeople,demanddate,ModifyDate,yjtime,sjdg,numrs,bztext,ztstate,applydate from HR_SQGLMK where  cwsh=2 and  CONVERT(datetime, demanddate)>='2021-01-29' and ztstate='未入职'
	  order by demanddate desc  ");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {

                sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
                sb.Append("<tr>");
                sb.Append("<th style='" + thStyle + "'>序号</th>");
                sb.Append("<th style='" + thStyle + "'>申请部门</th>");
                sb.Append("<th style='" + thStyle + "'>需求职位</th>");
                sb.Append("<th style='" + thStyle + "'>增/补</th>");
                sb.Append("<th style='" + thStyle + "'>人数</th>");
                sb.Append("<th style='" + thStyle + "'>批准日期</th>");
                sb.Append("<th style='" + thStyle + "'>要求到岗日期</th>");
                sb.Append("<th style='" + thStyles + "'>预计到岗日期</th>");
                sb.Append("<th style='" + thStyles + "'>实际到岗日期</th>");
                sb.Append("<th style='" + thStyles + "'>人数</th>");
                sb.Append("<th style='" + thStyles + "'>状态</th>");
                sb.Append("<th style='" + thStyles + "'>备注</th>");
                sb.Append("</tr>");

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    int sum = i + 1;
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + sum + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["Apd"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["Staffpost"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["Altmade"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["Altpeople"].ToString() + "</td>");
                    if (dt.Rows[i]["applydate"].ToString() != "")
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["applydate"]).ToString("yy/MM/dd") + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }
                    if (dt.Rows[i]["demanddate"].ToString() != "" && dt.Rows[i]["demanddate"].ToString() != "&nbsp;")
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["demanddate"]).ToString("yy/MM/dd") + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }
                    if (dt.Rows[i]["yjtime"].ToString() != "" && dt.Rows[i]["yjtime"].ToString() != "&nbsp;")
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["yjtime"]).ToString("yy/MM/dd") + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }
                    if (dt.Rows[i]["sjdg"].ToString() != "" && dt.Rows[i]["sjdg"].ToString() != "&nbsp;")
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["sjdg"]).ToString("yy/MM/dd") + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }

                    if (dt.Rows[i]["numrs"].ToString() != "" && dt.Rows[i]["numrs"].ToString() != "&nbsp;")
                    {

                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["numrs"].ToString() + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }
                    if (dt.Rows[i]["ztstate"].ToString() == "" || dt.Rows[i]["ztstate"].ToString() == "&nbsp;" || dt.Rows[i]["ztstate"].ToString() == "==请选择==")
                    {
                        sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["ztstate"].ToString() + "</td>");
                    }
                    if (dt.Rows[i]["bztext"].ToString() != "" && dt.Rows[i]["bztext"].ToString() != "&nbsp;")
                    {

                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["bztext"].ToString() + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }



                    sb.Append("</tr>");


                
                }
                sb.Append("</table>");
            }

            return Content(new JsonMessage { Success = true, Code = "1", Message = sb.ToString() }.ToString());
        }
        


        public ActionResult SubmitFormTo(HR_SQGLMK entity, string KeyValue, string gdh)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    HR_SQGLMK Oldentity = DataFactory.Database().FindEntity<HR_SQGLMK>(KeyValue);//获取没更新之前实体对象
                    Oldentity.yjtime = entity.yjtime;
                    Oldentity.sjdg = entity.sjdg;
                    Oldentity.numrs = entity.numrs;
                    Oldentity.bztext = entity.bztext;
                    Oldentity.ztstate = entity.ztstate;
                    IsOk = DataFactory.Database().Update(Oldentity);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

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