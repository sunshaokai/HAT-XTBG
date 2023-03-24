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

namespace LeaRun.WebApp.Areas.HR.Controllers
{
    /// <summary>
    /// HR_Assessment[HR_Assessment]控制器
    /// </summary>
    public class HR_AssessmentController : PublicController<HR_Assessment>
    {
        HR_AssessmentBll HR_MAchievementsBll = new HR_AssessmentBll();
        public ActionResult GridPageJsonNew(string keywords, string IsRs, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = HR_MAchievementsBll.GableMAchievements(keywords, ref jqgridparam);
                var JsonData = new
                {
                    total = jqgridparam.total,
                    page = jqgridparam.page,
                    records = jqgridparam.records,
                    costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData,

                };

                if (ListData != null)
                {
                    for (int i = 0; i < ListData.Rows.Count; i++)
                    {
                        StringBuilder sb = new StringBuilder();
                        if (ListData.Rows[i]["zgsign"] != null && ListData.Rows[i]["rsign"] != null && ListData.Rows[i]["ceosign"] != null && ListData.Rows[i]["zgsign"].ToString() != "" && ListData.Rows[i]["rsign"].ToString() != "" && ListData.Rows[i]["ceosign"].ToString() != "" && ListData.Rows[i]["zgsign"].ToString() != "&nbsp;" && ListData.Rows[i]["rsign"].ToString() != "&nbsp;" && ListData.Rows[i]["ceosign"].ToString() != "&nbsp;")
                        {
                            sb.Append(string.Format("UPDATE [dbo].[HR_Assessment] SET  State = 'CEO已审核' where id='{0}'", ListData.Rows[i]["id"]));
                            int success = repositoryfactory.Repository().ExecuteBySql(sb);
                        }
                        else if (ListData.Rows[i]["zgsign"] != null && ListData.Rows[i]["rsign"] != null && ListData.Rows[i]["zgsign"].ToString() != "" && ListData.Rows[i]["rsign"].ToString() != "" && ListData.Rows[i]["zgsign"].ToString() != "&nbsp;" && ListData.Rows[i]["rsign"].ToString() != "&nbsp;")
                        {
                            sb.Append(string.Format("UPDATE [dbo].[HR_Assessment] SET  State = '主管与人事均已评分' where id='{0}'", ListData.Rows[i]["id"]));
                            int success = repositoryfactory.Repository().ExecuteBySql(sb);
                        }
                        else if (ListData.Rows[i]["zgsign"] != null && ListData.Rows[i]["zgsign"].ToString() != "" && ListData.Rows[i]["zgsign"].ToString() != "&nbsp;")
                        {
                            if (ListData.Rows[i]["ZGroups"] != null && ListData.Rows[i]["ZGroups"].ToString() != "" && ListData.Rows[i]["ZGroups"].ToString() != "&nbsp;" && (ListData.Rows[i]["state"].ToString() == "未评分"))
                            {
                                Dictionary<int[], string> di = new Dictionary<int[], string>();
                                StringBuilder sBuilder = new StringBuilder();
                                string fileNewPath = ""; //文件拷贝的目标路径
                                DateTime date = Convert.ToDateTime(ListData.Rows[i]["entrydate"]);
                                string dateStr = date.ToString("yyyy-MM-dd");
                                string dateSte = date.AddDays(14).ToString("yyyy-MM-dd");
                                string name = DateTime.Now.ToString("yyyyMMddhhmmss");
                                di.Add(new int[] { 2, 1 }, ListData.Rows[i]["name"].ToString());
                                di.Add(new int[] { 3, 5 }, dateSte);
                                di.Add(new int[] { 2, 3 }, ListData.Rows[i]["post"].ToString());
                                di.Add(new int[] { 2, 5 }, ListData.Rows[i]["worknumber"].ToString());
                                di.Add(new int[] { 2, 7 }, ListData.Rows[i]["entrydate"].ToString());
                                di.Add(new int[] { 3, 1 }, ListData.Rows[i]["trialdepartment"].ToString());
                                di.Add(new int[] { 3, 3 }, ListData.Rows[i]["reportsto"].ToString());
                                di.Add(new int[] { 3, 5 }, ListData.Rows[i]["assessmentdate"].ToString());
                                di.Add(new int[] { 6, 2 }, ListData.Rows[i]["qgroups"].ToString());
                                di.Add(new int[] { 7, 2 }, ListData.Rows[i]["qirregularities"].ToString());
                                di.Add(new int[] { 8, 2 }, ListData.Rows[i]["qenthusiasm"].ToString());
                                di.Add(new int[] { 9, 2 }, ListData.Rows[i]["qability"].ToString());
                                di.Add(new int[] { 10, 2 }, ListData.Rows[i]["qreflection"].ToString());
                                di.Add(new int[] { 11, 2 }, ListData.Rows[i]["qtotalscore"].ToString());
                                di.Add(new int[] { 13, 0 }, ListData.Rows[i]["zgsign"].ToString());
                                di.Add(new int[] { 13, 1 }, ListData.Rows[i]["zgsignDate"].ToString());
                                di.Add(new int[] { 6, 3 }, ListData.Rows[i]["ZGroups"].ToString());
                                di.Add(new int[] { 7, 3 }, ListData.Rows[i]["ZIrregularities"].ToString());
                                di.Add(new int[] { 8, 3 }, ListData.Rows[i]["ZEnthusiasm"].ToString());
                                di.Add(new int[] { 9, 3 }, ListData.Rows[i]["ZAbility"].ToString());
                                di.Add(new int[] { 10, 3 }, ListData.Rows[i]["ZReflection"].ToString());

                                string sql = string.Format(@"select t1.ID, t1.CheckDate,t1.StartTime,
            t1.EndTime,t2.WorkNum,t2.UserName from [10.2.50.27].MYOA.dbo.S_HR_CheckRecord t1 left join [10.2.50.27].MYOA.dbo.S_User  t2 
            on t1.UserId = t2.ID where t2.WorkNum='{0}' 
            and t1.CheckDate >= '{1}'and t1.CheckDate <= '{2}'", ListData.Rows[i]["worknumber"].ToString(), dateStr, dateSte);
                                DataTable dt = DataFactory.Database().FindTableBySql(sql);
                                if (dt != null)
                                {
                                    for (int k = 0; k < dt.Rows.Count; k++)
                                    {
                                        di.Add(new int[] { 20 + k, 0 }, ListData.Rows[i]["trialdepartment"].ToString());
                                        di.Add(new int[] { 20 + k, 1 }, dt.Rows[k]["username"].ToString());
                                        di.Add(new int[] { 20 + k, 2 }, dt.Rows[k]["worknum"].ToString());
                                        di.Add(new int[] { 20 + k, 3 }, dt.Rows[k]["checkdate"].ToString());
                                        DateTime datime = Convert.ToDateTime(dt.Rows[k]["checkdate"]);
                                        string dtwek = DateTimeHelper.GetDayOfWeekCnStr(datime);
                                        di.Add(new int[] { 20 + k, 4 }, dtwek);
                                        di.Add(new int[] { 20 + k, 5 }, dt.Rows[k]["starttime"].ToString());
                                        di.Add(new int[] { 20 + k, 6 }, dt.Rows[k]["endtime"].ToString());
                                    }
                                }
                                //FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\上岗2周员工初次考核计划表.xls");

                                //downFileNewPath = @"~\Resource\Document\hr\" + name + ".xls";
                                //fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\hr\" + name + ".xls";
                                //fi.CopyTo(fileNewPath, true);
                                if (fileNewPath != "")
                                {
                                    DeriveExcel.DataToExcel(fileNewPath, di, null);
                                }
                                sBuilder.AppendFormat("<tr><td >以下内容是新进人员两周评价表，主管已评分，请注意查看！</td></tr>");
                                sBuilder.Append("<table><tr>");
                                sBuilder.Append("</tr></table>");
                                IList<string> attachment = new List<string>();
                                //attachment.Add(AppDomain.CurrentDomain.BaseDirectory + downFileNewPath.Replace("~", ""));
                                //OfficeConverter oc = new OfficeConverter();
                                ////string pdfPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\hr\" + name + ".pdf";
                                //oc.ExcelConverterToPdf(fileNewPath, pdfPath);
                                //attachment.Add(pdfPath);
                                string html = "";
                                //Pdf2ImageConverter(out html, pdfPath, name);
                                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "juana.xu@herm-archer.com" }, null, new List<string>() { "kyle.sun@herm-archer.com" }, attachment, "【两周评价】被评人：" + ListData.Rows[i]["name"].ToString() + "，部门：" + ListData.Rows[i]["trialdepartment"].ToString() + "。请审核。", sBuilder.ToString() + "</br>" + html);//userentity.Email

                            }
                            sb.Append(string.Format("UPDATE [dbo].[HR_Assessment] SET  State = '主管已评分' where id='{0}'", ListData.Rows[i]["id"]));
                            int success = repositoryfactory.Repository().ExecuteBySql(sb);
                        }
                        else
                        {
                            sb.Append(string.Format("UPDATE [dbo].[HR_Assessment] SET  State = '未评分' where id='{0}'", ListData.Rows[i]["id"]));
                            int success = repositoryfactory.Repository().ExecuteBySql(sb);
                        }
                    }
                }
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }

        public ActionResult GridPageJsonNewLZ(string keywords, string IsRs, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = HR_MAchievementsBll.CSZYST(keywords, ref jqgridparam);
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

        public ActionResult LZIndex()
        {
            return View();
        }
        public ActionResult LzycZGsh()
        {
            return View();
        }
        public ActionResult SubmitFormTo(HR_Assessment entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    HR_Assessment Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    entity.AssessmentDate = DateTime.Now;
                    IsOk = repositoryfactory.Repository().Update(entity);
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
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
        {
            string sql = string.Format(@"select  * from	HR_Assessment where id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            StringBuilder sBuilder = new StringBuilder();
            string styleTd = " style='border:1px dashed green;'";
            sBuilder.AppendFormat("<tr><td >以下内容是新进人员两周评价表，请注意查看！签字请点击下面按钮</td></tr>");
            sBuilder.Append("<table><tr>");
            sBuilder.AppendFormat("<td {1}>{0}</td>", "<a href='http://localhost:8083/HR/HR_Assessment/Sign?KeyValue=" + KeyValue + "&isJa=2'>同意</a>&nbsp;<a href='http://localhost:8083/HR/HR_Assessment/NotSign?KeyValue=" + KeyValue + "&isJa=3'>拒绝</a>", styleTd);
            sBuilder.Append("</tr></table>");
            //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "kyle.sun@herm-archer.com" }, null, null, null, "【两周评价】被评人：" + dt.Rows[0]["name"].ToString() + "，部门：" + dt.Rows[0]["trialdepartment"].ToString() + "。请审核。", sBuilder.ToString() + "</br>" + Excelgg(KeyValue, "0"));
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "Peter.Tang@herm-archer.com" }, null, new List<string>() { "kyle.sun@herm-archer.com" }, null, "【两周评价】被评人：" + dt.Rows[0]["name"].ToString() + "，部门：" + dt.Rows[0]["trialdepartment"].ToString() + "。请审核。", sBuilder.ToString() + "</br>" + Excelgg(KeyValue, "0"));//userentity.Email
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format("UPDATE [dbo].[HR_Assessment] SET state='已提交CEO审核' where id='{0}'", KeyValue));
            string strJson = "1";
            return Content(strJson);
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
        #region ceo签字
        [ManagerPermission(PermissionMode.Ignore)]
        public ActionResult Sign(string KeyValue)
        {
            try
            {
                string sqlCheck = "select ZIrregularities,RIrregularities from hr_assessment where id='" + KeyValue + "'";
                DataTable dtCheck = DataFactory.Database().FindTableBySql(sqlCheck);
                if (DataHelper.IsExistRows(dtCheck))
                {
                    string ZIrregularities = dtCheck.Rows[0]["ZIrregularities"].ToString();
                    string RIrregularities = dtCheck.Rows[0]["RIrregularities"].ToString();
                    if (ZIrregularities == "" || RIrregularities == "")
                    {
                        return Content(new JsonMessage { Success = false, Code = "-1", Message = "主管尚未评分！" }.ToString());
                    }
                }
                StringBuilder sb = new StringBuilder();
                string tm = System.DateTime.Now.ToString();
                sb.Append(string.Format("UPDATE [dbo].[HR_Assessment] SET  CEOResult='同意', CEOSign='Peter Tang',CEOSignDate = '{1}' where id='{0}'", KeyValue, tm));
                int success = repositoryfactory.Repository().ExecuteBySql(sb);
                StringBuilder ssb = new StringBuilder();
                ssb.AppendFormat(@"select Email from Base_User  where  RealName=(select Reportsto from  HR_Assessment  where 1=1 and  id='{0}')", KeyValue);
                DataTable dtt = DataFactory.Database().FindTableBySql(ssb.ToString());
                string sqls = string.Format(@"select Email,ownEmail from Base_User  where  RealName=(select Name from  HR_Assessment  where 1=1 and id='{0}' )", KeyValue);
                DataTable dts = DataFactory.Database().FindTableBySql(sqls);
                string owmEmail = "";
                if (dts.Rows.Count > 0)
                {
                    if (dts.Rows[0]["Email"].ToString() != "N/A")
                    {
                        owmEmail = dts.Rows[0]["Email"].ToString();
                    }
                    else
                    {
                        owmEmail = dts.Rows[0]["ownEmail"].ToString();
                    }
                }
                string Emaila = "";
                if (dtt.Rows.Count > 0)
                {
                    Emaila = dtt.Rows[0]["Email"].ToString();
                }
                if (success > 0)
                {
                    StringBuilder sBuilder = new StringBuilder();
                    sBuilder.AppendFormat("<tr><td >以下内容是新进人员两周评价表，CEO已审批，请及时查看</td></tr>");
                    sBuilder.AppendFormat("<tr><td style='color:red'>祝贺你通过了2周考核，你的努力与学习态度已得到肯定。请继续。公司将继续衡量你在试用期的表现，但重点会更多关注在你工作的业绩，就是你努力学习的成果。</td></tr>");
                    sBuilder.Append("<table><tr>");
                    sBuilder.Append("</tr></table>");
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { owmEmail }, new List<string>() { Emaila, "Juana.Xu@herm-archer.com" }, new List<string>() { "Kyle.Sun@herm-archer.com" }, null, "【新进人员两周评价表】" + ManageProvider.Provider.Current().UserName + "提交的申请CEO已审批，请注意查收！", sBuilder.ToString() + "</br>" + Excelgg(KeyValue, "1"));
                }
                return Content(new JsonMessage { Success = true, Code = "1", Message = "已同意" }.ToString());
            }
            catch
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败" }.ToString());
            }
        }
        [ManagerPermission(PermissionMode.Ignore)]
        public ActionResult NotSign(string KeyValue)
        {
            try
            {
                string sqlCheck = "select ZIrregularities,RIrregularities from hr_assessment where id='" + KeyValue + "'";
                DataTable dtCheck = DataFactory.Database().FindTableBySql(sqlCheck);
                if (DataHelper.IsExistRows(dtCheck))
                {
                    string ZIrregularities = dtCheck.Rows[0]["ZIrregularities"].ToString();
                    string RIrregularities = dtCheck.Rows[0]["RIrregularities"].ToString();
                    if (ZIrregularities == "" || RIrregularities == "")
                    {
                        return Content(new JsonMessage { Success = false, Code = "-1", Message = "主管尚未评分！" }.ToString());
                    }
                }
                StringBuilder sb1 = new StringBuilder();
                string tm = System.DateTime.Now.ToString();
                sb1.Append(string.Format("UPDATE [dbo].[HR_Assessment] SET  CEOResult='不同意',  CEOSign = 'Pater Tang',CEOSignDate = '{1}',state='CEO已审批' where id='{0}'", KeyValue, tm));
                int success = repositoryfactory.Repository().ExecuteBySql(sb1);
                StringBuilder ssb = new StringBuilder();
                ssb.AppendFormat(@"select Email from Base_User  where  RealName=(select Reportsto from  HR_Assessment  where 1=1 and  id='{0}')", KeyValue);
                DataTable dtt = DataFactory.Database().FindTableBySql(ssb.ToString());
                string Emaila = "juana.xu@herm-archer.com";
                if (dtt.Rows.Count > 0)
                {
                    Emaila = dtt.Rows[0]["Email"].ToString();
                }
                if (success > 0)
                {
                    StringBuilder sBuilder = new StringBuilder();
                    sBuilder.AppendFormat("<tr><td >以下内容是新进人员两周评价表，CEO已审批，该人员两周评价未合格</td></tr>");
                    sBuilder.Append("<table><tr>");
                    sBuilder.Append("</tr></table>");
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { Emaila }, new List<string>() { "kyle.sun@herm-archer.com" }, null, null, "【新进人员两周评价表】CEO已审批，请注意查收！", sBuilder.ToString() + "</br>" + Excelgg(KeyValue, "1"));//userentity.Email
                                          
                }
                return Content(new JsonMessage { Success = true, Code = "1", Message = "已拒绝" }.ToString());
            }
            catch
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败" }.ToString());
            }
        }
        #endregion
        /// <summary>
        /// 获取当前用户姓名
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        public ActionResult zgname(string KeyValue)
        {
            string strJson = "";
            string UserName = ManageProvider.Provider.Current().UserName;
            strJson = JsonConvert.ToString(UserName);
            return Content(strJson);
        }
        public ActionResult RSPFForm()
        {
            return View();
        }
        public ActionResult zgpfForm()
        {
            return View();
        }







        public ActionResult Delete(string KeyValue)
        {
            try
            {

                string sql = string.Format(@"delete  from	HR_Assessment where id='{0}'", KeyValue);
                DataTable dt = DataFactory.Database().FindTableBySql(sql);








            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }


            return View();
        }



        #region Excel赋值并返回PDF
        /// <summary>
        /// 
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <param name="isCeoSp">是否CEO已审批</param>
        /// <returns></returns>
        public string Excelgg(string KeyValue, string isCeoSp)
        {
            HR_Assessment hr_sqglmk = DataFactory.Database().FindEntity<HR_Assessment>(KeyValue);
            Dictionary<int[], string> di = new Dictionary<int[], string>();
            DateTime date = Convert.ToDateTime(hr_sqglmk.EntryDate);
            string sqlsd = string.Format(@"	select Code from Base_User where RealName='{0}'  and State<>'已离职'", hr_sqglmk.Name);
            DataTable sks = DataFactory.Database().FindTableBySql(sqlsd);
            if (sks.Rows.Count > 0)
            {
                hr_sqglmk.Worknumber = sks.Rows[0]["Code"].ToString();
            }
            string dateStr = date.ToString("yyyy-MM-dd");
            string dateSte = date.AddDays(14).ToString("yyyy-MM-dd");
            di.Add(new int[] { 2, 1 }, hr_sqglmk.Name);
            di.Add(new int[] { 3, 5 }, dateSte);
            di.Add(new int[] { 2, 3 }, hr_sqglmk.Post);
            di.Add(new int[] { 2, 5 }, hr_sqglmk.Worknumber);
            di.Add(new int[] { 2, 7 }, hr_sqglmk.EntryDate.ToString());
            di.Add(new int[] { 3, 1 }, hr_sqglmk.Trialdepartment);
            di.Add(new int[] { 3, 3 }, hr_sqglmk.Reportsto);
            di.Add(new int[] { 3, 5 }, hr_sqglmk.AssessmentDate.ToString());
            di.Add(new int[] { 6, 2 }, hr_sqglmk.QGroups);
            di.Add(new int[] { 6, 3 }, hr_sqglmk.ZGroups);
            di.Add(new int[] { 6, 4 }, hr_sqglmk.RGroups);
            di.Add(new int[] { 6, 5 }, hr_sqglmk.Groupsva);
            di.Add(new int[] { 6, 6 }, hr_sqglmk.GroupsvaB);
            di.Add(new int[] { 7, 2 }, hr_sqglmk.QIrregularities);
            di.Add(new int[] { 7, 3 }, hr_sqglmk.ZIrregularities);
            di.Add(new int[] { 7, 4 }, hr_sqglmk.RIrregularities);
            di.Add(new int[] { 7, 5 }, hr_sqglmk.Irregularities);
            di.Add(new int[] { 7, 6 }, hr_sqglmk.IrregularitiesB);
            di.Add(new int[] { 8, 2 }, hr_sqglmk.QEnthusiasm);
            di.Add(new int[] { 8, 3 }, hr_sqglmk.ZEnthusiasm);
            di.Add(new int[] { 8, 4 }, hr_sqglmk.REnthusiasm);
            di.Add(new int[] { 8, 5 }, hr_sqglmk.Enthusiasm);
            di.Add(new int[] { 8, 6 }, hr_sqglmk.EnthusiasmB);
            di.Add(new int[] { 9, 2 }, hr_sqglmk.QAbility);
            di.Add(new int[] { 9, 3 }, hr_sqglmk.ZAbility);
            di.Add(new int[] { 9, 4 }, hr_sqglmk.RAbility);
            di.Add(new int[] { 9, 5 }, hr_sqglmk.Ability);
            di.Add(new int[] { 9, 6 }, hr_sqglmk.AbilityB);
            di.Add(new int[] { 10, 2 }, hr_sqglmk.QReflection);
            di.Add(new int[] { 10, 3 }, hr_sqglmk.ZReflection);
            di.Add(new int[] { 10, 4 }, hr_sqglmk.Rreflection);
            di.Add(new int[] { 10, 5 }, hr_sqglmk.Reflection);
            di.Add(new int[] { 10, 6 }, hr_sqglmk.ReflectionB);
            di.Add(new int[] { 11, 2 }, hr_sqglmk.QTotalscore);
            di.Add(new int[] { 11, 5 }, hr_sqglmk.Totalscore);
            di.Add(new int[] { 11, 6 }, hr_sqglmk.TotalscoreB);
            di.Add(new int[] { 13, 0 }, hr_sqglmk.ZGSign);
            di.Add(new int[] { 13, 1 }, hr_sqglmk.ZGSignDate.ToString());
            di.Add(new int[] { 13, 2 }, hr_sqglmk.RSign);
            di.Add(new int[] { 13, 3 }, hr_sqglmk.RSignDate.ToString());
            if (isCeoSp == "1")
            {
                di.Add(new int[] { 13, 4 }, hr_sqglmk.CEOSign + " " + hr_sqglmk.CEOResult);
                // di.Add(new int[] { 13, 6 }, hr_sqglmk.RSignDate.ToString());
                di.Add(new int[] { 13, 6 }, DateTime.Now.ToString("yyyy/MM/dd"));
            }

            string sql = string.Format(@"select t1.ID, t1.CheckDate,t1.StartTime,
            t1.EndTime,t2.WorkNum,t2.UserName from [10.2.50.27].MYOA.dbo.S_HR_CheckRecord t1 left join [10.2.50.27].MYOA.dbo.S_User  t2 
            on t1.UserId = t2.ID where t2.WorkNum='{0}' 
            and t1.CheckDate >= '{1}'and t1.CheckDate <= '{2}'", hr_sqglmk.Worknumber, dateStr, dateSte);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt != null)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    di.Add(new int[] { 20 + i, 0 }, hr_sqglmk.Trialdepartment);
                    di.Add(new int[] { 20 + i, 1 }, dt.Rows[i]["username"].ToString());
                    di.Add(new int[] { 20 + i, 2 }, dt.Rows[i]["worknum"].ToString());
                    di.Add(new int[] { 20 + i, 3 }, dt.Rows[i]["checkdate"].ToString());
                    DateTime datime = Convert.ToDateTime(dt.Rows[i]["checkdate"]);
                    string dtwek = DateTimeHelper.GetDayOfWeekCnStr(datime);
                    di.Add(new int[] { 20 + i, 4 }, dtwek);
                    di.Add(new int[] { 20 + i, 5 }, dt.Rows[i]["starttime"].ToString());
                    di.Add(new int[] { 20 + i, 6 }, dt.Rows[i]["endtime"].ToString());
                }
            }
            FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\上岗2周员工初次考核计划表.xls");
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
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
    }
}