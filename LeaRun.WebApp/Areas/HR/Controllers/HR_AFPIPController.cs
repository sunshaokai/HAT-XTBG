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
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;
namespace LeaRun.WebApp.Areas.HR.Controllers
{
    /// <summary>
    /// HR_AFPIP[HR_AFPIP]控制器
    /// </summary>
    public class HR_AFPIPController : PublicController<HR_AFPIP>
    {
        HR_AFPIPBll HR_AFPIPBll = new HR_AFPIPBll();
        public ActionResult GridPageJsonNew(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = HR_AFPIPBll.GetRyzbData(keywords, ref jqgridparam);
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

        public ActionResult GridPageJsonNewXZname(string keywords)
        {
            string sql = string.Format(@"select *,mspjid=(select top 1 id from hr_mspj where mainid=a.id) from HR_AFPIP a where id='{0}' ", keywords);
            DataTable ListData = DataFactory.Database().FindTableBySql(sql);
            var JsonData = new
            {
                rows = ListData,

            };
            return Content(JsonData.ToJson());

        }

        public ActionResult SubmitxmslForm(HR_AFPIP entity, List<HR_AFPIPZSB> sub, List<HR_AFPIPXLB> sub1, List<HR_AFPIPBTB> sub2, List<HR_AFPIPGZB> sub3, List<HR_AFPIPJRB> sub4, string KeyValue, string IsRs)
         {
            //string userId =  ManageProvider.Provider.Current().UserId;
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            StringBuilder strSql = new StringBuilder();
         
            try
            {
                int IsOk = 0;
                string Message = "";
                HR_AFPIP Oldentity = null;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = database.Update(entity, isOpenTrans);
                    database.Delete("HR_AFPIPZSB", "mainid", KeyValue, isOpenTrans);
                    database.Delete("HR_AFPIPXLB", "mainid", KeyValue, isOpenTrans);
                    database.Delete("HR_AFPIPBTB", "mainid", KeyValue, isOpenTrans);
                    database.Delete("HR_AFPIPGZB", "mainid", KeyValue, isOpenTrans);
                    database.Delete("HR_AFPIPJRB", "mainid", KeyValue, isOpenTrans);
                }
                else {
                    entity.id = CommonHelper.GetGuid;
                    entity.CreateDate = DateTime.Now;
                    KeyValue = entity.id;
                    IsOk = database.Insert(entity, isOpenTrans);
                }

                #region 子表操作
                if (sub != null && sub[0].Isitvalid != null)
                {
                    foreach (HR_AFPIPZSB sg in sub)
                    {
                        sg.id = CommonHelper.GetGuid;
                        sg.CreateDate = DateTime.Now;
                        sg.mainid = KeyValue;
                        sg.idx = sub.IndexOf(sg);
                    }
                    database.Insert<HR_AFPIPZSB>(sub, isOpenTrans);
                }

                if (sub1 != null && sub1[0].Schoolname != null)
                {
                    foreach (HR_AFPIPXLB sg in sub1)
                    {
                        sg.id = CommonHelper.GetGuid;
                        sg.CreateDate = DateTime.Now;
                        sg.mainid = KeyValue;
                        sg.idx = sub1.IndexOf(sg);
                    }
                    database.Insert<HR_AFPIPXLB>(sub1, isOpenTrans);
                }
                if (sub2 != null && sub2[0].Witness != null)
                {
                    foreach (HR_AFPIPBTB sg in sub2)
                    {
                        sg.id = CommonHelper.GetGuid;
                        sg.CreateDate = DateTime.Now;
                        sg.mainid = KeyValue;
                        sg.idx = sub2.IndexOf(sg);
                    }
                    database.Insert<HR_AFPIPBTB>(sub2, isOpenTrans);
                }
                if (sub3 != null && sub3[0].Unitname != null)
                {
                    foreach (HR_AFPIPGZB sg in sub3)
                    {
                        sg.id = CommonHelper.GetGuid;
                        sg.CreateDate = DateTime.Now;
                        sg.mainid = KeyValue;
                        sg.idx = sub3.IndexOf(sg);
                    }
                    database.Insert<HR_AFPIPGZB>(sub3, isOpenTrans);
                }
                if (sub4 != null && sub4[0].Familyname != null)
                {
                    foreach (HR_AFPIPJRB sg in sub4)
                    {
                        sg.id = CommonHelper.GetGuid;
                        sg.CreateDate = DateTime.Now;
                        sg.mainid = KeyValue;
                        sg.idx = sub4.IndexOf(sg);
                    }
                    database.Insert<HR_AFPIPJRB>(sub4, isOpenTrans);
                }
                #endregion

                database.Commit();

                #region 发送邮件
                string downFileNewPath = "";//最终下载的路径
                string fileNewPath = ""; //文件拷贝的目标路径
                string name = DateTime.Now.ToString("yyyyMMddhhmmss");
                FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\人员信息与职位申请表.xls");
                downFileNewPath = @"~\Resource\Document\hr\" + name + ".xls";
                fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\hr\" + name + ".xls";
                fi.CopyTo(fileNewPath, true);
                DeriveExcel.DataToExcel(fileNewPath, Excelggg(KeyValue), null);
                IList<string> attachment = new List<string>();
                attachment.Add(AppDomain.CurrentDomain.BaseDirectory + downFileNewPath.Replace("~", ""));
                OfficeConverter oc = new OfficeConverter();
                string pdfPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\hr\" + name + ".pdf";
                oc.ExcelConverterToPdf(fileNewPath, pdfPath);
                attachment.Add(pdfPath);
                string html = "";
                Pdf2ImageConverter(out html, pdfPath, name);
                if (IsRs == "7")//新增
                {
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "juana.xu@herm-archer.com" }, null, new List<string>() { "kyle.sun@herm-archer.com" }, null, "【面试申请通知】", "新人面试申请已提交：" + "请至协同办公中HR人员信息中查看，谢谢！" + "http://localhost:8083/Home/OAAccordionIndex?id=MgYY" + "</br>" + html);
                   // HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "Kyle.Sun@herm-archer.com" }, null, null, null, "【面试申请通知】", "新人面试申请已提交：" + "请至协同办公中HR人员信息中查看，谢谢！" + "http://localhost:8083/Home/OAAccordionIndex?id=MgYY" + "</br>" + html);
                    Message = "信息已提交，祝您面试成功！";
                }
                if (IsRs == "0")//编辑主管信息，给主管发送邮件
                {
                    Base_User user = DataFactory.Database().FindEntityByWhere<Base_User>(" and userid='" + entity.ZGxmId + "'");
                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { user.Email }, null, null, null, "【面试申请通知】", "面试准备通知：" + "有人员面试您部门岗位，请做好面试准备！" + "</br>" + html);
                    Message = "编辑成功。";
                }
                if (IsRs == "4")//编辑复试人员信息，给复试人员发送邮件
                {
                    Base_User user = DataFactory.Database().FindEntityByWhere<Base_User>(" and realname='" + entity.FSg + "'");
                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "Kyle.Sun@herm-archer.com" }, null, null, null, "【面试申请通知】", "复试通知：" + "人事已安排您担任复试官！" + "</br>" + html);
                    Message = "编辑成功！";
                }
                #endregion
                this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                return Content(new JsonMessage { Success = true, Code = "1", Message = Message }.ToString());

            }
            catch (Exception ex)
            {
                database.Rollback();
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        #region 下载
        public void export(string KeyValue)
        {
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            string filename = "";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\人员信息与职位申请表.xls");
            downFileNewPath = @"~\Resource\Document\hr\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\hr\" + name + ".xls";
            fi.CopyTo(fileNewPath, true);
            KeyValue = KeyValue + ",1";
            DeriveExcel.DataToExcel(fileNewPath, Excelggg(KeyValue), null);
            filename = Server.UrlDecode(name + ".xls");//返回客户端文件名称
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }
        #endregion

        #region  子表部分
        public ActionResult SetSubForm(string KeyValue)
        {
            string sql = string.Format(@"select * from HR_AFPIPXLB where mainid = '{0}'", KeyValue);
            DataTable HR_AFPIPXLB = DataFactory.Database().FindTableBySql(sql);
            if (DataHelper.IsExistRows(HR_AFPIPXLB))
            {
                for (int i = 0; i < HR_AFPIPXLB.Rows.Count; i++)
                {
                    if (HR_AFPIPXLB.Rows[i]["starttime"] == null || HR_AFPIPXLB.Rows[i]["starttime"].ToString() == "")
                    {
                        string sqlZS = string.Format(@"DELETE HR_AFPIPXLB where id = '{0}'", HR_AFPIPXLB.Rows[i]["id"]);
                        DataFactory.Database().ExecuteBySql(new StringBuilder(sqlZS));
                    }
                }
            }
            List<HR_AFPIPXLB> entity = DataFactory.Database().FindListBySql<HR_AFPIPXLB>(string.Format("select * from HR_AFPIPXLB where mainid='{0}'", KeyValue));

            return Content(entity.ToJson());
        }
        public ActionResult SetSubForm2(string KeyValue)
        {
            string sql = string.Format(@"select * from HR_AFPIPGZB where mainid = '{0}'", KeyValue);
            DataTable HR_AFPIPGZB = DataFactory.Database().FindTableBySql(sql);
            if (DataHelper.IsExistRows(HR_AFPIPGZB))
            {
                for (int i = 0; i < HR_AFPIPGZB.Rows.Count; i++)
                {
                    if (HR_AFPIPGZB.Rows[i]["jobstarttime"] == null || HR_AFPIPGZB.Rows[i]["jobstarttime"].ToString() == "")
                    {
                        string sqlZS = string.Format(@"DELETE HR_AFPIPGZB where id = '{0}'", HR_AFPIPGZB.Rows[i]["id"]);
                        DataFactory.Database().ExecuteBySql(new StringBuilder(sqlZS));
                    }
                }
            }
            List<HR_AFPIPGZB> entity = DataFactory.Database().FindListBySql<HR_AFPIPGZB>(string.Format("select * from HR_AFPIPGZB where mainid='{0}'", KeyValue));

            return Content(entity.ToJson());
        }
        public ActionResult SetSubForm3(string KeyValue)
        {
            string sql = string.Format(@"select * from HR_AFPIPBTB where mainid = '{0}'", KeyValue);
            DataTable HR_AFPIPBTB = DataFactory.Database().FindTableBySql(sql);
            if (DataHelper.IsExistRows(HR_AFPIPBTB))
            {
                for (int i = 0; i < HR_AFPIPBTB.Rows.Count; i++)
                {
                    if (HR_AFPIPBTB.Rows[i]["investigation"] == null || HR_AFPIPBTB.Rows[i]["investigation"].ToString() == "")
                    {
                        string sqlZS = string.Format(@"DELETE HR_AFPIPBTB where id = '{0}'", HR_AFPIPBTB.Rows[i]["id"]);
                        DataFactory.Database().ExecuteBySql(new StringBuilder(sqlZS));
                    }
                }
            }
            List<HR_AFPIPBTB> entity = DataFactory.Database().FindListBySql<HR_AFPIPBTB>(string.Format("select * from HR_AFPIPBTB where mainid='{0}'", KeyValue));

            return Content(entity.ToJson());
        }
        public ActionResult SetSubForm4(string KeyValue)
        {
            string sql = string.Format(@"select * from HR_AFPIPZSB where mainid = '{0}'", KeyValue);
            DataTable HR_AFPIPZSB = DataFactory.Database().FindTableBySql(sql);
            if (DataHelper.IsExistRows(HR_AFPIPZSB))
            {
                for (int i = 0; i < HR_AFPIPZSB.Rows.Count; i++)
                {
                    if (HR_AFPIPZSB.Rows[i]["certificatename"] == null || HR_AFPIPZSB.Rows[i]["certificatename"].ToString() == "")
                    {
                        string sqlZS = string.Format(@"DELETE HR_AFPIPZSB where id = '{0}'", HR_AFPIPZSB.Rows[i]["id"]);
                        DataFactory.Database().ExecuteBySql(new StringBuilder(sqlZS));
                    }
                }
            }
            List<HR_AFPIPZSB> entity = DataFactory.Database().FindListBySql<HR_AFPIPZSB>(string.Format("select * from HR_AFPIPZSB where mainid='{0}'", KeyValue));

            return Content(entity.ToJson());
        }
        public ActionResult SetSubForm5(string KeyValue)
        {
            string sql = string.Format(@"select * from HR_AFPIPJRB where mainid = '{0}'", KeyValue);
            DataTable HR_AFPIPJRB = DataFactory.Database().FindTableBySql(sql);
            if (DataHelper.IsExistRows(HR_AFPIPJRB))
            {
                for (int i = 0; i < HR_AFPIPJRB.Rows.Count; i++)
                {
                    if (HR_AFPIPJRB.Rows[i]["relationship"] == null || HR_AFPIPJRB.Rows[i]["relationship"].ToString() == "")
                    {
                        string sqlZS = string.Format(@"DELETE HR_AFPIPJRB where id = '{0}'", HR_AFPIPJRB.Rows[i]["id"]);
                        DataFactory.Database().ExecuteBySql(new StringBuilder(sqlZS));
                    }
                }
            }
            List<HR_AFPIPJRB> entity = DataFactory.Database().FindListBySql<HR_AFPIPJRB>(string.Format("select * from HR_AFPIPJRB where mainid='{0}'", KeyValue));

            return Content(entity.ToJson());
        }
        #endregion

        /// <summary>
        /// 无复试操作
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        public ActionResult Noexamination(string KeyValue)
        {
            //无需复试，直接通过
            string strJson = "";
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format("UPDATE [dbo].[HR_AFPIP] SET  FSms='4' where id='{0}'", KeyValue));

            int success = repositoryfactory.Repository().ExecuteBySql(sb);
            if (success > 0)
            {
                strJson = success.ToJson();
            }
            return Content(strJson);
        }
        public ActionResult SetFormNew(string KeyValue)
        {
            HR_AFPIP entity = repositoryfactory.Repository().FindEntityByWhere(" AND id='" + KeyValue + "'");
            return Content(entity.ToJson());
        }


        #region Excel赋值
        public Dictionary<int[], string> Excelggg(string KeyValue)
        {
            string[] str = KeyValue.Split(',');
            KeyValue = str[0];
            HR_AFPIP hr_afpip = DataFactory.Database().FindEntityByWhere<HR_AFPIP>(" and id='" + KeyValue + "'");
            Dictionary<int[], string> di = new Dictionary<int[], string>();
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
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
            if (hr_afpip.QSxm != "&nbsp;")
            {
                di.Add(new int[] { 13, 13 }, hr_afpip.QSxm);
            }
            di.Add(new int[] { 14, 2 }, hr_afpip.business);
            di.Add(new int[] { 14, 7 }, hr_afpip.workovertime);
            di.Add(new int[] { 14, 13 }, hr_afpip.jobtransfer);
            di.Add(new int[] { 21, 3 }, hr_afpip.Englishclass);
            di.Add(new int[] { 21, 11 }, hr_afpip.Computerlevel);
            di.Add(new int[] { 29, 2 }, hr_afpip.Backmessage);
            di.Add(new int[] { 44, 3 }, hr_afpip.theapplication);
            di.Add(new int[] { 44, 11 }, hr_afpip.TjrName);
            if (str.Length < 2)
            {
                di.Add(new int[] { 46, 8 }, hr_afpip.signature);
                di.Add(new int[] { 46, 12 }, hr_afpip.SDate.ToString());
            }
            di.Add(new int[] { 44, 11 }, hr_afpip.Referee);
            string sql = string.Format(@"select * from HR_AFPIPBTB where mainid = '{0}'", KeyValue);
            DataTable ListDataBT = DataFactory.Database().FindTableBySql(sql);
            string XL = string.Format(@"select * from HR_AFPIPXLB where mainid = '{0}'", KeyValue);
            DataTable ListDataXL = DataFactory.Database().FindTableBySql(XL);
            string GZB = string.Format(@"select * from HR_AFPIPGZB where mainid = '{0}'", KeyValue);
            DataTable ListDataGZB = DataFactory.Database().FindTableBySql(GZB);
            string JRB = string.Format(@"select * from HR_AFPIPJRB where mainid = '{0}'", KeyValue);
            DataTable ListDataJRB = DataFactory.Database().FindTableBySql(JRB);
            string ZSB = string.Format(@"select * from HR_AFPIPZSB where mainid = '{0}'", KeyValue);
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
            return di;
        }
        #endregion

        #region Excel文件转PDF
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

        #region 新版界面
        public ActionResult FormNew()
        {
            return View();
        }
        public ActionResult RSForm()
        {
            return View();
        }

        public ActionResult ZGForm()
        {
            string KeyValue = Request.Params["KeyValue"].ToString();
            HR_MSPJ hr_mspj = DataFactory.Database().FindEntityByWhere<HR_MSPJ>(" and id='" + KeyValue + "'");
            HR_AFPIP hr_afpip = DataFactory.Database().FindEntityByWhere<HR_AFPIP>(" and id='" + hr_mspj.mainid + "'");
            Base_User user = DataFactory.Database().FindEntityByWhere<Base_User>(" and userid='" + hr_afpip.ZGxmId + "'");
            ViewBag.UserManagerId = user.UserId;
            ViewBag.UserManagerName = user.RealName;
            ViewBag.dateTimeUserManager = DateTime.Now.ToShortDateString();
            return View();
        }
        public ActionResult XZRYForm()
        {
            return View();
        }
        public ActionResult FSForm()
        {
            return View();
        }
        public ActionResult BJForm()
        {
            return View();
        }
        public ActionResult XZZGForm()
        {
            return View();
        }

        public ActionResult InterviewIndex()
        {
            return View();
        }
        #endregion
    }
}
