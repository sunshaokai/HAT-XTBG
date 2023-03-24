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
    /// HR_PayHD[HR_PayHD]控制器
    /// </summary>
    public class HR_PayHDController : PublicController<HR_PayHD>
    {
        HR_PayHDBll hr_paybll = new HR_PayHDBll();
        public ActionResult GridPageJsonNew(string keywords, string offer, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = hr_paybll.GetgzhdData(keywords, offer, ref jqgridparam);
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
        public ActionResult SubmitxmslForm(string KeyValue, HR_PayHD entity)
        {

            try
            {
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                int IsOk = 0;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    HR_PayHD PayHD = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);
                    this.WriteLog(IsOk, entity, PayHD, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    IsOk = repositoryfactory.Repository().Insert(entity);
                    this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }
                return Content(new JsonMessage { Success = true, Code = entity.id.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                //database.Rollback();
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }


        #region  提交申请
        public int count1 = 0;
        public int count2 = 0;

        public ActionResult PayZgSubmit(string KeyValue)
        {
            StringBuilder sb1 = new StringBuilder();
            sb1.Append(string.Format("select HRSP from [dbo].[HR_PayHD] where id='{0}'", KeyValue));
            DataTable dtIsExists = repositoryfactory.Repository().FindTableBySql(sb1.ToString());
            if (DataHelper.IsExistRows(dtIsExists))
            {
                if (dtIsExists.Rows[0][0].ToString() == "同意")
                {
                    return Content(new JsonMessage { Success = true, Code = "1", Message = "已提交，请勿重复提交！" }.ToString());
                }
            }

            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format("UPDATE [dbo].[HR_PayHD] SET  HRSP='同意'where id='{0}'", KeyValue));
            int success = repositoryfactory.Repository().ExecuteBySql(sb);
            HR_PayHD entity = DataFactory.Database().FindEntity<HR_PayHD>(KeyValue);
            StringBuilder sBuilder = new StringBuilder();
            string styleTd = " style='border:1px dashed green;'";
            sBuilder.AppendFormat("<tr><td >以下附件是入职人员薪酬单，请注意查看！</td></tr>");
            sBuilder.Append("<table><tr>");
            sBuilder.AppendFormat("<td {1}>{0}</td>", "<a href='http://localhost:8083/HR/HR_PayHD/ZGPass?KeyValue=" + KeyValue + "&isJa=2'>同意</a>&nbsp;<a href='http://localhost:8083/HR/HR_PayHD/ZGOver?KeyValue=" + KeyValue + "&isJa=3'>不同意</a>", styleTd);
            sBuilder.Append("</tr></table>");
            HR_PayHD hr_afpip = DataFactory.Database().FindEntityByWhere<HR_PayHD>(" and id='" + KeyValue + "'");
            Base_User user = DataFactory.Database().FindEntityByWhere<Base_User>(" and RealName='" + hr_afpip.Reportsto + "'");
            if (count1 == 0)
            {
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { user.Email }, null, new List<string>() { "kyle.sun@herm-archer.com" }, null, "【新人薪酬申请】HR已同意，需要您进行后续审核！", sBuilder.ToString() + "</br> " + Excelgg(KeyValue));
                count1++;
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = "提交成功" }.ToString());
        }

        public ActionResult PayHDSubmit(string KeyValue)
        {
            try
            {
                string strJson = "";

                StringBuilder sb1 = new StringBuilder();
                sb1.Append(string.Format("select CEOApprover from [dbo].[HR_PayHD] where id='{0}'", KeyValue));
                DataTable dtIsExists = repositoryfactory.Repository().FindTableBySql(sb1.ToString());
                if (DataHelper.IsExistRows(dtIsExists))
                {
                    if (dtIsExists.Rows[0][0].ToString() == "待审核")
                    {
                        return Content(new JsonMessage { Success = true, Code = "1", Message = "已提交，请勿重复提交！" }.ToString());
                    }
                }

                StringBuilder sb = new StringBuilder();
                sb.Append(string.Format("UPDATE [dbo].[HR_PayHD] SET  CEOApprover='待审核' where id='{0}'", KeyValue));
                int success = repositoryfactory.Repository().ExecuteBySql(sb);
                if (success > 0)
                {
                    StringBuilder sBuilder = new StringBuilder();
                    string styleTd = " style='border:1px dashed green;'";
                    sBuilder.AppendFormat("<tr><td >以下附件是入职人员薪酬单，请注意查看！</td></tr>");
                    sBuilder.Append("<table><tr>");
                    sBuilder.AppendFormat("<td {1}>{0}</td>", "<a href='http://localhost:8083/HR/HR_PayHD/SalesPass?KeyValue=" + KeyValue + "&isJa=2'>同意</a>&nbsp;<a href='http://localhost:8083/HR/HR_PayHD/SQOver?KeyValue=" + KeyValue + "&isJa=3'>不同意</a>", styleTd);
                    sBuilder.Append("</tr></table>");
                    HR_PayHD hr_afpip = DataFactory.Database().FindEntityByWhere<HR_PayHD>(" and id='" + KeyValue + "'");
                    Base_User user = DataFactory.Database().FindEntityByWhere<Base_User>(" and userid='" + hr_afpip.ZGID + "'");
                    if (count2 == 0)
                    {
                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "Peter.Tang@herm-archer.com" }, null, null, null, "【新人薪酬申请】申请已提交，请注意查看！",
                                                                  sBuilder.ToString() + "</br> " + Excelgg(KeyValue));//userentity.Email
                        count2++;
                    }
                    strJson = success.ToJson();
                }
                return Content(new JsonMessage { Success = true, Code = "1", Message = "提交成功" }.ToString());
            }
            catch (Exception)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "提交失败" }.ToString());
            }
        }
        #endregion

        #region 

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

        #region 主管审核
        public ActionResult ZGPass(string KeyValue)
        {

            try
            {
                string strJson = "";
                StringBuilder sb1 = new StringBuilder();
                sb1.Append(string.Format("select ZGApprover from [dbo].[HR_PayHD] where id='{0}'", KeyValue));
                DataTable dtIsExists = repositoryfactory.Repository().FindTableBySql(sb1.ToString());
                if (DataHelper.IsExistRows(dtIsExists))
                {
                    if (dtIsExists.Rows[0][0].ToString() == "同意")
                    {
                        return Content(new JsonMessage { Success = true, Code = "1", Message = "已提交，请勿重复提交！" }.ToString());
                    }
                }

                HR_PayHD hr_afpip = DataFactory.Database().FindEntityByWhere<HR_PayHD>(" and id='" + KeyValue + "'");

                StringBuilder sb = new StringBuilder();

                sb.Append(string.Format("UPDATE [dbo].[HR_PayHD] SET  ZGApprover = '同意', ZG = '{1}' where id='{0}'", KeyValue, hr_afpip.Reportsto));

                int success = repositoryfactory.Repository().ExecuteBySql(sb);
                if (success > 0)
                {
                    StringBuilder sBuilder = new StringBuilder();
                    string styleTd = " style='border:1px dashed green;'";
                    sBuilder.AppendFormat("<tr><td >以下附件是入职人员薪酬单，请注意查看！</td></tr>");
                    sBuilder.Append("<table><tr>");
                    sBuilder.AppendFormat("<td {1}>{0}</td>", "<a href='http://localhost:8083/HR/HR_PayHD/SalesPass?KeyValue=" + KeyValue + "&isJa=2'>同意</a>&nbsp;<a href='http://localhost:8083/HR/HR_PayHD/SQOver?KeyValue=" + KeyValue + "&isJa=3'>不同意</a>", styleTd);
                    sBuilder.Append("</tr></table>");
                    Base_User user = DataFactory.Database().FindEntityByWhere<Base_User>(" and RealName='" + hr_afpip.CreateUserName + "'");
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "Peter.Tang@herm-archer.com" }, null, null, null, "【新人薪酬申请】申请部门主管已同意！",
                                                                  sBuilder.ToString() + "</br> " + Excelgg(KeyValue));//userentity.Email
                    strJson = success.ToJson();
                }
                return Content("已同意");
            }
            catch
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败" }.ToString());
            }
        }
        public ActionResult ZGOver(string KeyValue)
        {
            try
            {
                string strJson = "";
                StringBuilder sb = new StringBuilder();
                StringBuilder sb1 = new StringBuilder();
                sb1.Append(string.Format("select ZGApprover from [dbo].[HR_PayHD] where id='{0}'", KeyValue));
                DataTable dtIsExists = repositoryfactory.Repository().FindTableBySql(sb1.ToString());
                if (DataHelper.IsExistRows(dtIsExists))
                {
                    if (dtIsExists.Rows[0][0].ToString() == "已拒绝")
                    {
                        return Content(new JsonMessage { Success = true, Code = "1", Message = "已提交，请勿重复提交！" }.ToString());
                    }
                }
                sb.Append(string.Format("UPDATE [dbo].[HR_PayHD] SET  ZGApprover = '已拒绝' where id='{0}'", KeyValue));
                int success = repositoryfactory.Repository().ExecuteBySql(sb);
                if (success > 0)
                {
                    StringBuilder st = new StringBuilder();
                    HR_PayHD hr_payhd = DataFactory.Database().FindEntity<HR_PayHD>(KeyValue);
                    st.Append(string.Format("UPDATE [dbo].[HR_PayHD] SET  ZG = '{1}' where id='{0}'", KeyValue, hr_payhd.Reportsto));
                    int successl = repositoryfactory.Repository().ExecuteBySql(st);
                    StringBuilder sBuilder = new StringBuilder();
                    string styleTd = " style='border:1px dashed green;'";
                    sBuilder.AppendFormat("<tr><td >以下附件是入职人员薪酬单，请注意查看！</td></tr>");
                    sBuilder.Append("<table><tr>");
                    sBuilder.AppendFormat("<td {1}>{0}</td>", "<a href='http://localhost:8083/HR/HR_PayHD/PayHDSubmit?KeyValue=" + KeyValue + "&isJa=2'>重新提交</a>&nbsp;<a href='http://localhost:8083/HR/HR_PayHD/Form?KeyValue=" + KeyValue + "&isJa=3'>编辑</a>", styleTd);
                    sBuilder.Append("</tr></table>");
                    HR_PayHD hr_afpip = DataFactory.Database().FindEntityByWhere<HR_PayHD>(" and id='" + KeyValue + "'");
                    Base_User user = DataFactory.Database().FindEntityByWhere<Base_User>(" and RealName='" + hr_afpip.CreateUserName + "'");
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { user.Email }, null, null, null, "【新人薪酬申请】申请部门主管已拒绝！",
                                                                  sBuilder.ToString() + "</br> " + Excelgg(KeyValue));//userentity.Email
                    strJson = success.ToJson();
                }
                return Content("已拒绝");
            }
            catch
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败" }.ToString());
            }
        }
        #endregion

        #region  CEO审核
        /// <summary>
        /// 同意申请
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Ignore)]
        public ActionResult SalesPass(string KeyValue)
        {
            try
            {
                string strJson = "";
                StringBuilder sb1 = new StringBuilder();
                sb1.Append(string.Format("select CEOApprover from [dbo].[HR_PayHD] where id='{0}'", KeyValue));
                DataTable dtIsExists = repositoryfactory.Repository().FindTableBySql(sb1.ToString());
                if (DataHelper.IsExistRows(dtIsExists))
                {
                    if (dtIsExists.Rows[0][0].ToString() == "同意")
                    {
                        return Content(new JsonMessage { Success = true, Code = "1", Message = "已提交，请勿重复提交！" }.ToString());
                    }
                }
                StringBuilder sb = new StringBuilder();

                sb.Append(string.Format("UPDATE [dbo].[HR_PayHD] SET  CEOApprover = '同意',CEOName = 'Peter Tang',foffer = '未发布' where id='{0}'", KeyValue));
                int success = repositoryfactory.Repository().ExecuteBySql(sb);
                if (success > 0)
                {
                    StringBuilder sBuilder = new StringBuilder();
                    sBuilder.AppendFormat("<tr><td >以下附件是入职人员薪酬单，请注意查看！</td></tr>");
                    sBuilder.Append("<table><tr>");
                    sBuilder.Append("</tr></table>");
                    HR_PayHD hr_afpip = DataFactory.Database().FindEntityByWhere<HR_PayHD>(" and id='" + KeyValue + "'");
                    Base_User user = DataFactory.Database().FindEntityByWhere<Base_User>(" and userid='" + hr_afpip.ZGID + "'");
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { user.Email }, null, null, null, "【新人薪酬申请】CEO已同意！",
                                                                sBuilder.ToString() + "</br> " + Excelgg(KeyValue));//userentity.Email
                    strJson = success.ToJson();
                }
                return Content(new JsonMessage { Success = true, Code = "1", Message = "已同意" }.ToString());
            }
            catch
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败" }.ToString());
            }
        }

        /// <summary>
        /// 拒绝申请
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        public ActionResult SQOver(string KeyValue)
        {
            try
            {
                string strJson = "";
                StringBuilder sb1 = new StringBuilder();
                sb1.Append(string.Format("select CEOApprover from [dbo].[HR_PayHD] where id='{0}'", KeyValue));
                DataTable dtIsExists = repositoryfactory.Repository().FindTableBySql(sb1.ToString());
                if (DataHelper.IsExistRows(dtIsExists))
                {
                    if (dtIsExists.Rows[0][0].ToString() == "已拒绝")
                    {
                        return Content(new JsonMessage { Success = true, Code = "1", Message = "已提交，请勿重复提交！" }.ToString());
                    }
                }
                StringBuilder sb = new StringBuilder();
                sb.Append(string.Format("UPDATE [dbo].[HR_PayHD] SET  CEOApprover = '已拒绝',CEOName = 'Peter Tang' where id='{0}'", KeyValue));
                int success = repositoryfactory.Repository().ExecuteBySql(sb);
                if (success > 0)
                {
                    StringBuilder sBuilder = new StringBuilder();
                    sBuilder.AppendFormat("<tr><td >以下附件是入职人员薪酬单，请注意查看！</td></tr>");
                    sBuilder.Append("<table><tr>");
                    sBuilder.Append("</tr></table>");
                    HR_PayHD hr_afpip = DataFactory.Database().FindEntityByWhere<HR_PayHD>(" and id='" + KeyValue + "'");
                    Base_User user = DataFactory.Database().FindEntityByWhere<Base_User>(" and userid='" + hr_afpip.ZGID + "'");
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { user.Email }, null, null, null, "【新人薪酬申请】CEO已拒绝！",
                                                                  sBuilder.ToString() + "</br> " + Excelgg(KeyValue));//userentity.Email
                    strJson = success.ToJson();
                }
                return Content(new JsonMessage { Success = true, Code = "1", Message = "已拒绝" }.ToString());
            }
            catch
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败" }.ToString());
            }
        }
        #endregion

        #region 
        public string Excelgg(string KeyValue)
        {
            HR_PayHD hr_payhd = DataFactory.Database().FindEntity<HR_PayHD>(KeyValue);
            Dictionary<int[], string> di = new Dictionary<int[], string>();
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            di.Add(new int[] { 2, 2 }, hr_payhd.Acompany);
            di.Add(new int[] { 2, 12 }, hr_payhd.Dateofentry.ToString());
            di.Add(new int[] { 3, 2 }, hr_payhd.Name);
            di.Add(new int[] { 3, 5 }, hr_payhd.Department);
            di.Add(new int[] { 3, 8 }, hr_payhd.Costcenter);
            di.Add(new int[] { 3, 12 }, hr_payhd.Reportsto);
            di.Add(new int[] { 5, 2 }, hr_payhd.Typeofsalary);
            di.Add(new int[] { 5, 3 }, hr_payhd.Position);
            di.Add(new int[] { 5, 5 }, hr_payhd.Positionname);
            di.Add(new int[] { 5, 7 }, hr_payhd.Positiontype);
            di.Add(new int[] { 6, 9 }, hr_payhd.MIN);
            di.Add(new int[] { 6, 11 }, hr_payhd.MID);
            di.Add(new int[] { 6, 13 }, hr_payhd.MAX);
            di.Add(new int[] { 10, 9 }, hr_payhd.Basepay);
            di.Add(new int[] { 13, 9 }, hr_payhd.Meritpay);
            di.Add(new int[] { 16, 9 }, hr_payhd.Dutyallowance);
            di.Add(new int[] { 19, 9 }, hr_payhd.Varioussubsidies);
            di.Add(new int[] { 22, 9 }, hr_payhd.Pretaxmonthly);
            di.Add(new int[] { 10, 12 }, hr_payhd.Basepayz);
            di.Add(new int[] { 13, 12 }, hr_payhd.Meritpayz);
            di.Add(new int[] { 16, 12 }, hr_payhd.Dutyallowancez);
            di.Add(new int[] { 19, 12 }, hr_payhd.Varioussubsidiesz);
            di.Add(new int[] { 22, 12 }, hr_payhd.Pretaxmonthlyz);
            di.Add(new int[] { 7, 6 }, hr_payhd.Background);
            di.Add(new int[] { 9, 6 }, hr_payhd.experience);
            di.Add(new int[] { 14, 6 }, hr_payhd.levelp);
            di.Add(new int[] { 19, 3 }, hr_payhd.demand);
            di.Add(new int[] { 19, 6 }, hr_payhd.urgent);
            di.Add(new int[] { 22, 6 }, hr_payhd.Evaluationscore);
            di.Add(new int[] { 23, 9 }, hr_payhd.annualsalary);
            if (hr_payhd.Accumulationfund != "&nbsp;")
            {
                di.Add(new int[] { 25, 2 }, hr_payhd.Accumulationfund);
            }
            if (hr_payhd.Basenumber != "&nbsp;")
            {
                di.Add(new int[] { 25, 4 }, hr_payhd.Basenumber);
            }
            di.Add(new int[] { 25, 9 }, hr_payhd.Contractperiod);
            if (hr_payhd.Approver != "&nbsp;")
            {
                di.Add(new int[] { 27, 2 }, "徐伟娟");
                di.Add(new int[] { 28, 2 }, hr_payhd.HRSP);
            }
            if (hr_payhd.ZG != "&nbsp;")
            {
                di.Add(new int[] { 27, 5 }, hr_payhd.ZG);
                di.Add(new int[] { 28, 5 }, hr_payhd.ZGApprover);
            }
            if (hr_payhd.CEOName != "&nbsp;")
            {
                di.Add(new int[] { 27, 9 }, hr_payhd.CEOName);
                di.Add(new int[] { 28, 9 }, hr_payhd.CEOApprover);
            }
            FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\XCSHTemplete.xls");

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


        //强制关闭最近打开的某个进程

        private void KillRecentProcess(string processName)
        {
            System.Diagnostics.Process[] Proc = System.Diagnostics.Process.GetProcessesByName(processName);
            System.DateTime startTime = new DateTime();
            int m, killId = 0;
            for (m = 0; m < Proc.Length; m++)
            {
                if (startTime < Proc[m].StartTime)
                {
                    startTime = Proc[m].StartTime;
                    killId = m;
                }
            }
            if (Proc[killId].HasExited == false)
            {
                Proc[killId].Kill();
            }
        }

        #region  发布offer
        public ActionResult OfferJson(string KeyValue)
        {
            try
            {
                string basePath = AppDomain.CurrentDomain.BaseDirectory;
                string newPath = basePath + "Resource\\Document\\HR\\";
                if (System.IO.File.Exists(newPath + "任用报到通知书.doc") == true)
                {
                    System.IO.File.Delete(newPath + "任用报到通知书.doc");
                }
                if (System.IO.File.Exists(newPath + "任用报到通知书.pdf") == true)
                {
                    System.IO.File.Delete(newPath + "任用报到通知书.pdf");
                }
                HR_PayHD hr_afpip = DataFactory.Database().FindEntityByWhere<HR_PayHD>(" and id='" + KeyValue + "'");
                HR_AFPIP user = DataFactory.Database().FindEntityByWhere<HR_AFPIP>(" and Name='" + hr_afpip.Name + "'");
                HR_SQTY temp = new HR_SQTY();
                temp.Name = user.Name;
                temp.Position = user.Position;
                temp.Positionname = hr_afpip.Positionname;
                temp.Positiontype = hr_afpip.Positiontype;
                temp.Department = hr_afpip.Department;
                temp.Name1 = user.Name;
                temp.GZ1 = hr_afpip.Basepay;
                temp.GZ2 = hr_afpip.Meritpay;
                temp.GZ3 = hr_afpip.Varioussubsidies;
                temp.GZ4 = hr_afpip.Pretaxmonthly;
                temp.GZ5 = hr_afpip.Basepayz;
                temp.GZ6 = hr_afpip.Meritpayz;
                temp.GZ7 = hr_afpip.Varioussubsidiesz;
                temp.GZ8 = hr_afpip.Pretaxmonthlyz;
                temp.zwjtss = hr_afpip.Dutyallowance;
                temp.zwjtzz = hr_afpip.Dutyallowancez;
                temp.GZ8 = hr_afpip.Pretaxmonthlyz;
                temp.time1 = Convert.ToDateTime(hr_afpip.Dateofentry).ToShortDateString();
                temp.time2 = Convert.ToDateTime(hr_afpip.CreateDate).ToShortDateString();
                temp.time3 = Convert.ToDateTime(hr_afpip.CreateDate).ToShortDateString();
                temp.time4 = Convert.ToDateTime(hr_afpip.Dateofentry).ToShortDateString();
                string aaa = System.Text.RegularExpressions.Regex.Replace(hr_afpip.ProbationPeriod, @"[^0-9]+", "");
                temp.SyName = aaa;
                List<HR_SQTY> li = new List<HR_SQTY>();
                li.Add(temp);
                string result = LeaRun.Utilities.DeriveWord.HandleWord(basePath + "Resource\\Template\\任用报到通知书.doc", newPath + "任用报到通知书" + ".doc", li);
                //word转pdf
                Spire.Doc.Document document = new Spire.Doc.Document(newPath + "任用报到通知书.doc");
                document.SaveToFile(newPath + "任用报到通知书" + ".pdf", Spire.Doc.FileFormat.PDF);
                IList<string> attachments = new List<string>();
                attachments.Add(newPath + "任用报到通知书.pdf");
                attachments.Add(basePath + "Resource\\Template\\任用通知书回执（接受）.doc");
                attachments.Add(basePath + "Resource\\Template\\任用通知书回执（婉拒）.doc");
                bool isSendSuccess = HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { user.Email, "juana.xu@herm-archer.com" }, null, new List<string> { "kyle.sun@herm-archer.com" }, attachments, "【汉捷机械】任用报到通知", user.Name + "先生/女士, </br> 您好。</br> 非常高兴的通知您，您已通过本公司" + user.Position + "岗位的面试，现正式发出【报到任用通知书】给您。</br> 请您仔细阅读，按照要求完成入职体检（空腹体检）并准备个人资料，同时请填写并回传回执单及其附件，谢谢。</br>祝您工作生活愉快～ </br>任何问题，请及时与我们联系。 </br>注：英文名为日常工作需要，请尽量选择简单顺口的英文名。</br>Best regards,</br>HR Dept.</br>_____________________</br>Herm-Archer Mechanical Parts(Changzhou)Co.,Ltd</br>汉捷机械部件（常州）有限公司</br>http://www.hermarchar.com/</br>手机（M.P.）: 139-1502-6019  </br>电话（TEL）: 0519-81085902</br>电邮（Email）: juana.xu@herm-archer.com</br>地址：江苏省常州市武进经济开发区&nbsp菊香路16号（213149）");
                //bool isSendSuccess = HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Kyle.Sun@herm-archer.com" }, null, null, attachments, "【汉捷机械】任用报到通知", user.Name + "先生, </br> 您好。</br> 非常高兴的通知您，您已通过本公司" + user.Position + "岗位的面试，现正式发出【报到任用通知书】给您。</br> 请您仔细阅读，按照要求完成入职体检（空腹体检）并准备个人资料，同时请填写并回传回执单及其附件，谢谢。</br>祝您工作生活愉快～ </br>任何问题，请及时与我们联系。 </br>注：英文名为日常工作需要，请尽量选择简单顺口的英文名。</br>Best regards,</br>Gina Huang（HR Dept.）</br>_____________________</br>Herm-Archer Mechanical Parts(Changzhou)Co.,Ltd</br>汉捷机械部件（常州）有限公司</br>http://www.hermarchar.com/</br>手机（M.P.）: 189-3239-0078 </br>电话（TEL）: 0519-81085902</br>电邮（Email）: lingxian.shen@herm-archer.com</br>地址：江苏省常州市武进经济开发区&nbsp菊香路16号（213149）");

                StringBuilder sb = new StringBuilder();
                sb.Append(string.Format("UPDATE [dbo].[HR_PayHD] SET  foffer = '已发布' where id='{0}'", KeyValue));
                int success = repositoryfactory.Repository().ExecuteBySql(sb);
                return Content(new JsonMessage { Success = true, Code = "1", Message = "发布成功" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        #endregion

        #region 是否接受offer

        public ActionResult Temp()
        {
            DataTable afpipDT = repositoryfactory.Repository().FindTableBySql("select * from HR_AFPIP where id='26899a4a-b50b-4dc4-9d77-eef76457cce2'");
            if (afpipDT.Rows.Count > 0)
            {
                System.Collections.Hashtable hashtable = new System.Collections.Hashtable();
                //HR_AFPIP - Base_User
                hashtable.Add("id", "UserId");
                hashtable.Add("Name", "RealName");
                hashtable.Add("sex", "Gender");
                hashtable.Add("Darebirth", "Birthday");
                hashtable.Add("Darebirth", "Mobile");
                hashtable.Add("Email", "Email");
                hashtable.Add("Position", "Position");
                hashtable.Add("NativePlace", "Nation");
                hashtable.Add("MaritalStatus", "Maritalstatus");
                hashtable.Add("cardID", "IdentityCardNumber");
                hashtable.Add("NativePlace", "NativePlace");
                hashtable.Add("PresentAddress", "Address");
                hashtable.Add("PermanentAddress", "RegisteredResidence");
                hashtable.Add("Health", "Health");

                DataTable dtTemp = repositoryfactory.Repository().FindTableBySql("select * from Base_User where UserId='26899a4a-b50b-4dc4-9d77-eef76457cce2'");
                if (dtTemp.Rows.Count == 0)
                {
                    if (hashtable.Count > 0)
                    {
                        //insert
                        StringBuilder userSql = new StringBuilder();
                        userSql.Append("insert into Base_User( ");
                        for (int i = 0; i < hashtable.Count; i++)
                        {
                            userSql.Append(hashtable.Keys);

                        }
                    }
                }
                else
                {
                    //update

                }
            }
            return null;

        }

        public ActionResult OfferJson2(string KeyValue)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format("UPDATE [dbo].[HR_PayHD] SET  offer = '已接受' where id='{0}'", KeyValue));
            int success = repositoryfactory.Repository().ExecuteBySql(sb);
            DataTable temp = repositoryfactory.Repository().FindTableBySql(string.Format("select Name from HR_PayHD where id='{0}'", KeyValue));
            if (temp.Rows.Count > 0)
            {
                DataTable afpipDT = repositoryfactory.Repository().FindTableBySql(string.Format("select * from HR_AFPIP where name='{0}'", temp.Rows[0][0].ToString()));
                DataTable afpipDT1 = repositoryfactory.Repository().FindTableBySql(string.Format("select * from HR_Assessment where name='{0}'", temp.Rows[0][0].ToString()));
                if (afpipDT.Rows.Count > 0)
                {
                    System.Collections.Hashtable hashtable = new System.Collections.Hashtable();
                    //HR_AFPIP - Base_User
                    hashtable.Add("id", "UserId");
                    hashtable.Add("Name", "RealName");
                    hashtable.Add("sex", "Gender");
                    hashtable.Add("Darebirth", "Birthday");
                    hashtable.Add("Contactnumber", "Mobile");
                    hashtable.Add("Email", "Email");
                    hashtable.Add("Position", "Position");
                    hashtable.Add("Nation", "Nation");
                    hashtable.Add("MaritalStatus", "Maritalstatus");
                    hashtable.Add("cardID", "IdentityCardNumber");
                    hashtable.Add("NativePlace", "NativePlace");
                    hashtable.Add("PresentAddress", "Address");
                    hashtable.Add("PermanentAddress", "RegisteredResidence");
                    hashtable.Add("Health", "Health");
                    HR_AFPIP payTF = DataFactory.Database().FindEntityByWhere<HR_AFPIP>(" and name='" + temp.Rows[0][0].ToString() + "'");
                    Base_User user = new Base_User();
                    user.UserId = payTF.id;
                    user.RealName = payTF.Name;
                    user.Gender = payTF.sex;
                    user.Birthday = payTF.Darebirth;
                    user.Mobile = payTF.Contactnumber;
                    user.ownEmail = payTF.Email;
                    user.Position = payTF.Position;
                    user.Nation = payTF.Nation;
                    user.MaritalStatus = payTF.Maritalstatus;
                    user.IdentityCardNumber = payTF.cardID;
                    user.NativePlace = payTF.NativePlace;
                    user.Address = payTF.PresentAddress;
                    user.RegisteredResidence = payTF.PermanentAddress;
                    user.Health = payTF.Health;
                    user.State = "待入职";
                    user.CompanyId = "08df9223-2bcb-4780-8347-c8e04969f4c5";
                    DataFactory.Database().Insert<Base_User>(user);

                    DataTable dtTemp = repositoryfactory.Repository().FindTableBySql(string.Format("select * from Base_User where RealName='{0}'", temp.Rows[0][0].ToString()));
                    if (dtTemp.Rows.Count == 0)
                    {
                        if (hashtable.Count > 0)
                        {
                            ////insert
                            //StringBuilder userSql = new StringBuilder();
                            //userSql.Append("insert into Base_User( ");
                            //foreach (System.Collections.DictionaryEntry item in hashtable)
                            //{
                            //    userSql.Append(" " + item.Value + ",");
                            //}
                            //userSql.Remove(userSql.Length - 1, 1);
                            //userSql.Append(") values(");
                            //foreach (System.Collections.DictionaryEntry item in hashtable)
                            //{
                            //    userSql.Append(" '" + afpipDT.Rows[0][item.Key.ToString().ToLower()] + "',");
                            //}
                            //userSql.Remove(userSql.Length - 1, 1);
                            //userSql.Append(")");
                            //repositoryfactory.Repository().ExecuteBySql(userSql);
                        }
                    }
                    else
                    {
                        ////update
                        //if (hashtable.Count > 0)
                        //{
                        //    //insert
                        //    StringBuilder userSql = new StringBuilder();
                        //    userSql.Append("update Base_User set ");
                        //    foreach (System.Collections.DictionaryEntry item in hashtable)
                        //    {
                        //        userSql.Append(" " + item.Value + "='" + afpipDT.Rows[0][item.Key.ToString().ToLower()] + "',");
                        //    }
                        //    userSql.Remove(userSql.Length - 1, 1);
                        //    userSql.AppendFormat(" where UserID='{0}'", afpipDT.Rows[0]["id"]);
                        //    repositoryfactory.Repository().ExecuteBySql(userSql);
                        //}
                    }
                }
                if (afpipDT1.Rows.Count == 0)
                {
                    DataTable dtTemp = repositoryfactory.Repository().FindTableBySql(string.Format("select * from HR_Assessment where id='{0}'", KeyValue));
                    if (dtTemp.Rows.Count == 0)
                    {
                        HR_PayHD payHD = repositoryfactory.Repository().FindEntity(KeyValue);
                        //StringBuilder sb1 = new StringBuilder();
                        StringBuilder userSql = new StringBuilder();
                        //string sql=string.Format(@" select code from Base_user where RealName='{0}'",payHD.Name);
                        //     DataTable dt1 = DataFactory.Database().FindTableBySql(sql.ToString());
                        userSql.AppendFormat(@"Insert into HR_Assessment(id,Name,Post,EntryDate,Trialdepartment,Reportsto) Values('{0}','{1}','{2}','{3}','{4}','{5}')", payHD.id, payHD.Name, payHD.Position, payHD.Dateofentry, payHD.Department, payHD.Reportsto);
                        repositoryfactory.Repository().ExecuteBySql(userSql);
                    }
                }


            }
            //根据几个表的信息整合出一个Base_User

            //查询Base_User中是否存在
            DataTable dt = new DataTable();
            return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功" }.ToString());

        }
        public ActionResult OfferJson3(string KeyValue)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format("UPDATE [dbo].[HR_PayHD] SET  offer = '已拒绝' where id='{0}'", KeyValue));
            int success = repositoryfactory.Repository().ExecuteBySql(sb);
            return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功" }.ToString());
        }
        #endregion
        public ActionResult xzName()
        {
            string sqle = string.Format(@"SELECT
                a.Name, a.Position, a.Source, a.ZGms,a.Costcenter ,a.ZGsign,a.ZGsignid,
                 b.arrivaldate,b.FSms,c.DepartmentName,c.jrDepartmentName,c.jrCostCenter
                FROM (HR_MSPJ a
                INNER JOIN HR_AFPIP b ON  a.Name = b.Name) INNER JOIN Base_User c ON a.ZGsignid = c.UserId
				WHERE  b.FSms is not null and a.ZGms='是' order by  b.arrivaldate desc");
            DataTable ListDatat = DataFactory.Database().FindTableBySql(sqle);
            if (DataHelper.IsExistRows(ListDatat))
            {
                var JsonData = new
                {
                    rows = ListDatat,
                };
                return Content(JsonData.ToJson());
            }

            else
            {
                string sql = string.Format(@"SELECT
                a.Name, a.Position, a.Source, a.ZGms,a.Costcenter ,a.ZGsign,a.ZGsignid,
                 b.arrivaldate, b.FSms,c.DepartmentName
                FROM (HR_MSPJ a
                INNER JOIN HR_AFPIP b ON  a.Name = b.Name) INNER JOIN Base_User c ON a.ZGsignid = c.UserId
				WHERE  b.FSms ='4' and a.ZGms='是' order by  b.arrivaldate desc");
                DataTable ListData = DataFactory.Database().FindTableBySql(sql);
                var JsonData = new
                {
                    rows = ListData,
                };
                return Content(JsonData.ToJson());
            }
        }



        public ActionResult xzNames(string name)
        {
            string sqle = string.Format(@"SELECT
                a.Name, a.Position, a.Source, a.ZGms,a.Costcenter ,a.ZGsign,a.ZGsignid,
                 b.arrivaldate,b.FSms,c.DepartmentName,c.jrDepartmentName,c.jrCostCenter
                FROM (HR_MSPJ a
                INNER JOIN HR_AFPIP b ON  a.Name = b.Name) INNER JOIN Base_User c ON a.ZGsignid = c.UserId
				WHERE  b.FSms is not null and a.ZGms='是' and a.Name='{0}' ", name);
            DataTable ListDatat = DataFactory.Database().FindTableBySql(sqle);
            var JsonData = new
            {
                rows = ListDatat,
            };
            return Content(JsonData.ToJson());

        }
        public ActionResult BM(string KeyValue)
        {

            string sql = string.Format(@"select * from Base_User where  RealName = '{0}'", KeyValue);
            DataTable ListData = DataFactory.Database().FindTableBySql(sql);
            var JsonData = new
            {
                rows = ListData,
            };
            return Content(JsonData.ToJson());
        }
        public ActionResult GridPageJsonNewXZname(string keywords)
        {
            string sql = string.Format(@"select * from HR_PayHD where id='{0}' ", keywords);
            DataTable ListData = DataFactory.Database().FindTableBySql(sql);
            var JsonData = new
            {
                rows = ListData,
            };
            return Content(JsonData.ToJson());
        }
    }
}