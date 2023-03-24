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
    /// HR_MSPJ[HR_MSPJ]控制器
    /// </summary>
    public class HR_MSPJController : PublicController<HR_MSPJ>
    {
        HR_MSPJBll hr_mspjbll = new HR_MSPJBll();
        public ActionResult GridPageJsonNew(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = hr_mspjbll.GetMsPjData(keywords, ref jqgridparam);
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
        public virtual ActionResult SubmitFormNew(HR_MSPJ entity, string KeyValue, string IsRs)
        {
            try
            {
                int IsOk = 0;
                string Message = "";
                HR_MSPJ sid = DataFactory.Database().FindEntityByWhere<HR_MSPJ>(" and id='" + KeyValue + "'");

                if (sid.id == KeyValue)
                {
                    if (!string.IsNullOrEmpty(KeyValue))
                    {
                        HR_MSPJ Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                        entity.Modify(KeyValue);
                        IsOk = repositoryfactory.Repository().Update(entity);
                        Message = "编辑成功";
                        this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                    }

                }
                else
                {
                    //第一次人事进行新增面试信息
                    entity.Create();
                    entity.mainid = KeyValue;//将人员登记信息表中的ID值付给Mainid
                    IsOk = repositoryfactory.Repository().Insert(entity);
                    Message = "新增成功";
                    this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }

                if (IsRs == "2")
                {
                    if (entity.RSms != null)
                    {
                        if (sid.id == KeyValue)
                            entity = DataFactory.Database().FindEntityByWhere<HR_MSPJ>(" and id='" + KeyValue + "'");
                        else
                            entity = DataFactory.Database().FindEntityByWhere<HR_MSPJ>(" and mainid='" + KeyValue + "'");
                        HR_AFPIP hr_afpip = DataFactory.Database().FindEntityByWhere<HR_AFPIP>(" and id='" + entity.mainid + "'");
                        Base_User user = DataFactory.Database().FindEntityByWhere<Base_User>(" and userid='" + hr_afpip.ZGxmId + "'");
                        string KeyWord = KeyValue;
                        if (entity.RSms == "是")
                        {
                            StringBuilder sb = new StringBuilder();
                            sb.AppendLine();
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { user.Email }, null, null, null, "【面试评价通知】", "人事部已通过该人员的面试，请您为该人员做好面试评价工作" + "</br><a href='http://localhost:8083/HR/HR_AFPIP/ZGForm?KeyValue="+ entity.id + "'>点击填写主管评价</a></br>" + Exclegg(KeyWord, KeyValue));
                            string strJson = "";
                            sb.Append(string.Format("UPDATE [dbo].[HR_AFPIP] SET  RSms='1' where id='{0}'", entity.mainid));
                            int success = repositoryfactory.Repository().ExecuteBySql(sb);
                            if (success > 0)
                            {
                                strJson = success.ToJson();
                            }
                            return Content(strJson);
                        }
                        else {
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { user.Email }, null, null, null, "【拒绝面试通知】", "人事部认为该人员不符合公司要求，已拒绝录用！" + "</br>" + Exclegg(KeyWord, KeyValue));
                            string strJson = "";
                            StringBuilder sb = new StringBuilder();
                            sb.Append(string.Format("UPDATE [dbo].[HR_AFPIP] SET  RSms='2' where id='{0}'", entity.mainid));
                            int success = repositoryfactory.Repository().ExecuteBySql(sb);
                            if (success > 0)
                            {
                                strJson = success.ToJson();
                            }
                            return Content(strJson);
                        }

                    }
                }
                if (IsRs == "3")
                {
                    HR_MSPJ str = DataFactory.Database().FindEntityByWhere<HR_MSPJ>(" and id='" + KeyValue + "'");
                    string KeyWord = str.mainid;
                    if (entity.ZGms != null)
                    {
                        if (entity.ZGms == "是")
                        {
                            
                            //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "kyle.sun@herm-archer.com" }, null, null, null, "【面试结果通知】", "用人部门已通过该人员的面试申请！是否复试请安排！" + "</br>" + Exclegg(KeyWord, KeyValue));
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "juana.xu@herm-archer.com" }, new List<string>() { ConfigHelper.AppSettings("ceemail") }, new List<string>() { "kyle.sun@herm-archer.com" }, null, "【面试结果通知】", "用人部门已通过该人员的面试申请！是否复试请安排！" + "</br>" + Exclegg(KeyWord, KeyValue));
                            string strJson = "";
                            StringBuilder sb = new StringBuilder();
                            sb.Append(string.Format("UPDATE [dbo].[HR_AFPIP] SET  ZGms='1' where id='{0}'", str.mainid));
                            int success = repositoryfactory.Repository().ExecuteBySql(sb);
                            if (success > 0)
                            {
                                strJson = success.ToJson();
                            }
                            return Content(strJson);
                        }
                        else {
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "juana.xu@herm-archer.com" }, new List<string>() { ConfigHelper.AppSettings("ceemail") }, new List<string>() { "kyle.sun@herm-archer.com" }, null, "【面试结果通知】", "用人部门已拒绝该人员的面试申请" + "</br>" + Exclegg(KeyWord, KeyValue));
                            string strJson = "";
                            StringBuilder sb = new StringBuilder();
                            sb.Append(string.Format("UPDATE [dbo].[HR_AFPIP] SET  ZGms='2' where id='{0}'", str.mainid));
                            int success = repositoryfactory.Repository().ExecuteBySql(sb);
                            if (success > 0)
                            {
                                strJson = success.ToJson();
                            }
                            return Content(strJson);
                        }
                    }
                }
                if (IsRs == "4")
                {
                    if (entity.FSOpinion != null)
                    {
                        StringBuilder sBuilder = new StringBuilder();
                        HR_MSPJ str = DataFactory.Database().FindEntityByWhere<HR_MSPJ>(" and id='" + KeyValue + "'");
                        string KeyWord = str.mainid;
                        if (entity.FSOpinion == "同意录用")
                        {
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "juana.xu@herm-archer.com" }, new List<string>() { ConfigHelper.AppSettings("ceemail") }, new List<string>() { "kyle.sun@herm-archer.com" }, null, "【复试结果通知】", "该人员复试已通过！" + "</br>" + Exclegg(KeyWord, KeyValue));
                            string strJson = "";
                            StringBuilder sb = new StringBuilder();
                            sb.Append(string.Format("UPDATE [dbo].[HR_AFPIP] SET  FSms='1' where id='{0}'", str.mainid));
                            int success = repositoryfactory.Repository().ExecuteBySql(sb);
                            strJson = success.ToJson();
                            return Content(new JsonMessage { Success = true, Code = entity.id.ToString(), Message = Message }.ToString());
                        }
                        else {
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "juana.xu@herm-archer.com" }, new List<string>() { ConfigHelper.AppSettings("ceemail") }, new List<string>() { "kyle.sun@herm-archer.com" }, null, "【复试结果通知】", "该人员复试未过！" + "</br>" + Exclegg(KeyWord, KeyValue));
                            string strJson = "";
                            StringBuilder sb = new StringBuilder();
                            sb.Append(string.Format("UPDATE [dbo].[HR_AFPIP] SET  FSms='2' where id='{0}'", str.mainid));
                            int success = repositoryfactory.Repository().ExecuteBySql(sb);
                            if (success > 0)
                            {
                                strJson = success.ToJson();
                            }
                            return Content(strJson);
                        }
                    }
                }
                return Content(new JsonMessage { Success = true, Code = entity.id.ToString(), Message = Message }.ToString());
            }

            catch (Exception ex)
            {
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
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

        /// <summary>
        /// 根据人员登记信息中的ID去匹配面试表中的mainid数据，将获取到的数据赋值给页面控件
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        public ActionResult SetFormNew(string KeyValue)
        {
            HR_MSPJ entity = repositoryfactory.Repository().FindEntityByWhere(" AND id='" + KeyValue + "'");
            return Content(entity.ToJson());
        }

        #region Excel赋值并返回一个PDF
        public string Exclegg(string KeyWord, string KeyValue)
        {
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            HR_AFPIP hr_afpip = DataFactory.Database().FindEntityByWhere<HR_AFPIP>(" and id='" + KeyWord + "'");
            Dictionary<int[], string> di = new Dictionary<int[], string>();
            di.Add(new int[] { 2, 2 }, hr_afpip.Position);
            di.Add(new int[] { 2, 9 }, hr_afpip.TDate.ToString());
            di.Add(new int[] { 4, 2 }, hr_afpip.Name);
            di.Add(new int[] { 4, 7 }, hr_afpip.sex);
            di.Add(new int[] { 4, 11 }, hr_afpip.Darebirth.ToString());
            di.Add(new int[] { 5, 2 }, hr_afpip.Contactnumber);
            di.Add(new int[] { 5, 7 }, hr_afpip.Nation);
            di.Add(new int[] { 5, 11 }, hr_afpip.NativePlace);
            di.Add(new int[] { 6, 2 }, hr_afpip.Maritalstatus);
            di.Add(new int[] { 6, 7 }, hr_afpip.ChildrenStatus);
            di.Add(new int[] { 6, 11 }, hr_afpip.MarriagePlan);
            di.Add(new int[] { 7, 2 }, hr_afpip.Health);
            di.Add(new int[] { 7, 11 }, hr_afpip.ShoeSize.ToString());
            di.Add(new int[] { 8, 2 }, hr_afpip.Email);
            di.Add(new int[] { 8, 8 }, hr_afpip.cardID);
            di.Add(new int[] { 9, 2 }, hr_afpip.PresentAddress);
            di.Add(new int[] { 10, 2 }, hr_afpip.PermanentAddress);
            di.Add(new int[] { 11, 2 }, hr_afpip.Currentsalary);
            di.Add(new int[] { 12, 2 }, hr_afpip.Expectedsalary);
            di.Add(new int[] { 13, 2 }, hr_afpip.arrivaldate.ToString());
            di.Add(new int[] { 13, 9 }, hr_afpip.family);
            di.Add(new int[] { 13, 13 }, hr_afpip.QSxm);
            di.Add(new int[] { 14, 2 }, hr_afpip.business);
            di.Add(new int[] { 14, 7 }, hr_afpip.workovertime);
            di.Add(new int[] { 14, 13 }, hr_afpip.jobtransfer);
            di.Add(new int[] { 21, 3 }, hr_afpip.Englishclass);
            di.Add(new int[] { 21, 11 }, hr_afpip.Computerlevel);
            di.Add(new int[] { 29, 2 }, hr_afpip.Backmessage);
            di.Add(new int[] { 44, 3 }, hr_afpip.theapplication);
            di.Add(new int[] { 44, 11 }, hr_afpip.TjrName);
            di.Add(new int[] { 46, 8 }, hr_afpip.signature);
            di.Add(new int[] { 46, 12 }, hr_afpip.SDate.ToString());
            di.Add(new int[] { 44, 11 }, hr_afpip.Referee);
            string sql = string.Format(@"select * from HR_AFPIPBTB where mainid = '{0}'", KeyWord);
            DataTable ListDataBT = DataFactory.Database().FindTableBySql(sql);
            string XL = string.Format(@"select * from HR_AFPIPXLB where mainid = '{0}'", KeyWord);
            DataTable ListDataXL = DataFactory.Database().FindTableBySql(XL);
            string GZB = string.Format(@"select * from HR_AFPIPGZB where mainid = '{0}'", KeyWord);
            DataTable ListDataGZB = DataFactory.Database().FindTableBySql(GZB);
            string JRB = string.Format(@"select * from HR_AFPIPJRB where mainid = '{0}'", KeyWord);
            DataTable ListDataJRB = DataFactory.Database().FindTableBySql(JRB);
            string ZSB = string.Format(@"select * from HR_AFPIPZSB where mainid = '{0}'", KeyWord);
            DataTable ListDataZSB = DataFactory.Database().FindTableBySql(ZSB);

            if (ListDataXL != null)
            {
                for (int i = 0; i < ListDataXL.Rows.Count; i++)
                {
                    di.Add(new int[] { 17 + i, 0 }, ListDataXL.Rows[i]["starttime"].ToString());
                    di.Add(new int[] { 17 + i, 2 }, ListDataXL.Rows[i]["endtime"].ToString());
                    di.Add(new int[] { 17 + i, 3 }, ListDataXL.Rows[i]["schoolname"].ToString());
                    di.Add(new int[] { 17 + i, 8 }, ListDataXL.Rows[i]["major"].ToString());
                    di.Add(new int[] { 17 + i, 10 }, ListDataXL.Rows[i]["education"].ToString());
                    di.Add(new int[] { 17 + i, 12 }, ListDataXL.Rows[i]["graduation"].ToString());
                }
            }
            if (ListDataGZB != null)
            {
                for (int i = 0; i < ListDataGZB.Rows.Count; i++)
                {
                    di.Add(new int[] { 24 + i, 0 }, ListDataGZB.Rows[i]["jobstarttime"].ToString());
                    di.Add(new int[] { 24 + i, 2 }, ListDataGZB.Rows[i]["jobendtime"].ToString());
                    di.Add(new int[] { 24 + i, 3 }, ListDataGZB.Rows[i]["unitname"].ToString());
                    di.Add(new int[] { 24 + i, 8 }, ListDataGZB.Rows[i]["department"].ToString());
                    di.Add(new int[] { 24 + i, 10 }, ListDataGZB.Rows[i]["pretax"].ToString());
                    di.Add(new int[] { 24 + i, 12 }, ListDataGZB.Rows[i]["reasonsleaving"].ToString());
                }
            }
            if (ListDataBT != null)
            {
                for (int i = 0; i < ListDataBT.Rows.Count; i++)
                {
                    di.Add(new int[] { 31 + i, 1 }, ListDataBT.Rows[i]["investigation"].ToString());
                    di.Add(new int[] { 31 + i, 8 }, ListDataBT.Rows[i]["witness"].ToString());
                    di.Add(new int[] { 31 + i, 10 }, ListDataBT.Rows[i]["proofposition"].ToString());
                    di.Add(new int[] { 31 + i, 12 }, ListDataBT.Rows[i]["humantelephone"].ToString());
                }
            }
            if (ListDataZSB != null)
            {
                for (int i = 0; i < ListDataZSB.Rows.Count; i++)
                {
                    di.Add(new int[] { 36 + i, 0 }, ListDataZSB.Rows[i]["certificatename"].ToString());
                    di.Add(new int[] { 36 + i, 8 }, ListDataZSB.Rows[i]["isitvalid"].ToString());
                }
            }
            if (ListDataJRB != null)
            {
                for (int i = 0; i < ListDataJRB.Rows.Count; i++)
                {
                    di.Add(new int[] { 41 + i, 0 }, ListDataJRB.Rows[i]["relationship"].ToString());
                    di.Add(new int[] { 41 + i, 3 }, ListDataJRB.Rows[i]["familyname"].ToString());
                    di.Add(new int[] { 41 + i, 6 }, ListDataJRB.Rows[i]["funitname"].ToString());
                    di.Add(new int[] { 41 + i, 8 }, ListDataJRB.Rows[i]["fposition"].ToString());
                    di.Add(new int[] { 41 + i, 10 }, ListDataJRB.Rows[i]["fcontactnumber"].ToString());
                    di.Add(new int[] { 41 + i, 12 }, ListDataJRB.Rows[i]["emergencyliaison"].ToString());
                }
            }
            FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\人员信息与职位申请表.xls");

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
        public ActionResult zgname(string KeyValue)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            Base_User entity = DataFactory.Database().FindEntity<Base_User>(UserId);
            var json = new
            {
                rows = entity
            };
            return Content(json.ToJson());
        }
    }
}