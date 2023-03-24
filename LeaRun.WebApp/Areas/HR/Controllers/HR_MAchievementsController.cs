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
    /// HR_MAchievements[HR_MAchievements]控制器
    /// </summary>
    public class HR_MAchievementsController : PublicController<HR_MAchievements>
    {
        HR_MAchievementsBll HR_MAchievementsBll = new HR_MAchievementsBll();
        public ActionResult GridPageJsonNew(string keywords, JqGridParam jqgridparam)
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
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }

        public ActionResult SubmitxmslForm(HR_MAchievements entity, List<HR_MAchievementsOne> sub, List<HR_MAchievementsTwo> sub1, List<HR_MAchievementsThree> sub2, string KeyValue, string IsRs)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            StringBuilder strSql = new StringBuilder();
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                HR_MAchievements Oldentity = null;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = database.Update(entity, isOpenTrans);
                    database.Delete("HR_MAchievementsOne", "mainid", KeyValue, isOpenTrans);
                    database.Delete("HR_MAchievementsTwo", "mainid", KeyValue, isOpenTrans);
                    database.Delete("HR_MAchievementsThree", "mainid", KeyValue, isOpenTrans);
                }
                else {
                    entity.Create();
                    KeyValue = entity.id;
                    IsOk = database.Insert(entity, isOpenTrans);
                    //同时新增到2周评价和试用期考核评价
                    StringBuilder dater = new StringBuilder();
                    var khtime = DateTimeHelper.ReTime(entity.Starttime.ToString(), 14);
                    dater.Append(string.Format(@"INSERT INTO HR_Assessment (id,Name,Post,Worknumber,EntryDate,Trialdepartment,Reportsto,AssessmentDate) VALUES ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')", entity.id, entity.Name, entity.Position, entity.Code, entity.Starttime, entity.DepartmentName, entity.LeaderName, khtime));
                    int succesdate = repositoryfactory.Repository().ExecuteBySql(dater);
                    StringBuilder sb = new StringBuilder();
                    var sytime = Convert.ToDateTime(entity.Starttime).ToShortDateString() + "至" + Convert.ToDateTime(entity.Endtime).ToShortDateString();
                    sb.Append(string.Format(@"INSERT INTO HR_Trial_examination (id,Name,EIDNo,Department,Probation,Position,Evaluatordate) VALUES ('{0}','{1}','{2}','{3}','{4}','{5}','{6}')", entity.id, entity.Name, entity.Code, entity.DepartmentName, sytime, entity.Position, entity.Endtime));
                    int success = repositoryfactory.Repository().ExecuteBySql(sb);


                }

                #region 子表操作
                if (sub != null && sub[0].projectOne != null)
                {
                    
                    foreach (HR_MAchievementsOne sg in sub)
                    {
                        sg.Create();
                        sg.mainid = KeyValue;
                        sg.idx = sub.IndexOf(sg);

                    }
                    database.Insert<HR_MAchievementsOne>(sub, isOpenTrans);
                }

                if (sub1 != null && sub1[0].projectTwo != null)
                {
                    
                    foreach (HR_MAchievementsTwo sg in sub1)
                    {
                        sg.Create();
                        sg.mainid = KeyValue;
                        sg.idx = sub1.IndexOf(sg);
                    }
                    database.Insert<HR_MAchievementsTwo>(sub1, isOpenTrans);
                }
                if (sub2 != null && sub2[0].projectThree != null)
                {
                    
                    foreach (HR_MAchievementsThree sg in sub2)
                    {
                        sg.Create();
                        sg.mainid = KeyValue;
                        sg.idx = sub2.IndexOf(sg);
                    }
                    database.Insert<HR_MAchievementsThree>(sub2, isOpenTrans);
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
            #endregion
        }
        public ActionResult SetSubForm(string KeyValue)
        {
            List<HR_MAchievementsOne> entity = DataFactory.Database().FindListBySql<HR_MAchievementsOne>(string.Format("select * from HR_MAchievementsOne where mainid='{0}'", KeyValue));

            return Content(entity.ToJson());
        }
        public ActionResult SetSubForm1(string KeyValue)
        {
            List<HR_MAchievementsTwo> entity = DataFactory.Database().FindListBySql<HR_MAchievementsTwo>(string.Format("select * from HR_MAchievementsTwo where mainid='{0}'", KeyValue));

            return Content(entity.ToJson());
        }
        public ActionResult SetSubForm2(string KeyValue)
        {
            List<HR_MAchievementsThree> entity = DataFactory.Database().FindListBySql<HR_MAchievementsThree>(string.Format("select * from HR_MAchievementsThree where mainid='{0}'", KeyValue));

            return Content(entity.ToJson());
        }
        public ActionResult Namexz()
        {
            string DepartmentName = ManageProvider.Provider.Current().DepartmentName;
            string sql = string.Format(@"select * from  HR_Assessment");
            DataTable ListData = DataFactory.Database().FindTableBySql(sql);
            //string sqlE = string.Format(@"select * from HR_MAchievements where DepartmentName = '{0}'", DepartmentName);
            //DataTable ListDataE = DataFactory.Database().FindTableBySql(sqlE);

           
            var JsonData = new
            {
                rows = ListData,
            };
            return Content(JsonData.ToJson());
        }
        public ActionResult Namexz2()
        {
            string DepartmentName = ManageProvider.Provider.Current().DepartmentName;
            string sql = string.Format(@"select * from Base_User where DepartmentName = '{0}' and (State = '待入职' or State =  '试用期')", DepartmentName);
            DataTable ListData = DataFactory.Database().FindTableBySql(sql);
            var JsonData = new
            {
                rows = ListData,
            };
            return Content(JsonData.ToJson());
        }
        public ActionResult SetUserForm(string KeyValue)
        {
            string sql = string.Format(@"select * from Base_User where realname = '{0}'", KeyValue);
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
                strJson = strJson.Insert(1, "\"PostName\":\"" + strPost.TrimEnd('|') + "\",");
            }
            //员工信息
            strJson = strJson.Insert(1, base_employee.ToJson().Replace("{", "").Replace("}", "") + ",");
            //自定义
            strJson = strJson.Insert(1, Base_FormAttributeBll.Instance.GetBuildForm(KeyValue));
            return Content(strJson);
        }
        public ActionResult BJForm()
        {
            return View();
        }
        public ActionResult ygForm()
        {
            return View();
        }
        public ActionResult RLForm()
        {
            return View();
        }
        public ActionResult CZForm()
        {
            return View();
        }
        public ActionResult CEOForm()
        {
            return View();
        }
        public ActionResult zgname(string KeyValue)
        {
            string strJson = "";
            string UserName = ManageProvider.Provider.Current().UserName;
            strJson = JsonConvert.ToString(UserName);
            return Content(strJson);
        }
        #region 提交
        public ActionResult Submission(string KeyValue)
        {
            StringBuilder sb = new StringBuilder();
            HR_MAchievements datable = DataFactory.Database().FindEntity<HR_MAchievements>(KeyValue);
            Dictionary<int[], string> di = new Dictionary<int[], string>();
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            StringBuilder sBuilder = new StringBuilder();
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            di.Add(new int[] { 2, 1 }, datable.Name);
            di.Add(new int[] { 2, 3 }, datable.Position);
            di.Add(new int[] { 2, 5 }, datable.Code);
            di.Add(new int[] { 2, 7 }, datable.Endtime.ToString());
            di.Add(new int[] { 3, 1 }, datable.DepartmentName);
            di.Add(new int[] { 3, 3 }, datable.LeaderName);
            di.Add(new int[] { 3, 5 }, datable.Starttime.ToString());
            di.Add(new int[] { 3, 7 }, datable.Endtime.ToString());
            di.Add(new int[] { 5, 4 }, datable.Onemonth.ToString());
            string sql = string.Format(@"select * from HR_MAchievementsOne where mainid = '{0}'", KeyValue);
            DataTable HR_MAchievementsOne = DataFactory.Database().FindTableBySql(sql);
            string sqls = string.Format(@"select * from HR_MAchievementsTwo where mainid = '{0}'", KeyValue);
            DataTable HR_MAchievementsTwo = DataFactory.Database().FindTableBySql(sqls);
            string sqlt = string.Format(@"select * from HR_MAchievementsThree where mainid = '{0}'", KeyValue);
            DataTable HR_MAchievementsThree = DataFactory.Database().FindTableBySql(sqlt);
            if (HR_MAchievementsOne != null)
            {
                for (int i = 0; i < HR_MAchievementsOne.Rows.Count; i++)
                {
                    di.Add(new int[] { 6 + i, 0 }, HR_MAchievementsOne.Rows[i]["projectOne"].ToString());
                }
            }
            if (HR_MAchievementsTwo != null)
            {
                for (int i = 0; i < HR_MAchievementsTwo.Rows.Count; i++)
                {
                    di.Add(new int[] { 14 + i, 0 }, HR_MAchievementsTwo.Rows[i]["projectTwo"].ToString());
                }
            }
            if (HR_MAchievementsThree != null)
            {
                for (int i = 0; i < HR_MAchievementsThree.Rows.Count; i++)
                {
                    di.Add(new int[] { 22 + i, 0 }, HR_MAchievementsThree.Rows[i]["projectThree"].ToString());
                }
            }
            if (datable.AssessmentOne != "&nbsp;")
            {
                di.Add(new int[] { 6, 6 }, datable.AssessmentOne);
            }
            di.Add(new int[] { 13, 4 }, datable.Twomonth.ToString());
            if (datable.AssessmentTwo != "&nbsp;")
            {
                di.Add(new int[] { 14, 6 }, datable.AssessmentTwo);
            }
            di.Add(new int[] { 21, 4 }, datable.Threemonth.ToString());
            if (datable.AssessmentThree != "&nbsp;")
            {
                di.Add(new int[] { 22, 6 }, datable.AssessmentThree);
            }
            if (datable.ZGSign != "&nbsp;")
            {
                di.Add(new int[] { 31, 1 }, datable.ZGSign);
            }
            di.Add(new int[] { 31, 3 }, datable.ZGSignTime.ToString());
            if (datable.ygSign != "&nbsp;")
            {
                di.Add(new int[] { 31, 5 }, datable.ygSign);
            }
            di.Add(new int[] { 31, 7 }, datable.ygSignTime.ToString());
            if (datable.Ministryopinion != "&nbsp;")
            {
                di.Add(new int[] { 33, 1 }, datable.Ministryopinion);
            }
            if (datable.RLSign != "&nbsp;")
            {
                di.Add(new int[] { 35, 1 }, datable.RLSign);
            }
            di.Add(new int[] { 35, 3 }, datable.RLSignTime.ToString());
            if (datable.manageropinion != "&nbsp;")
            {
                di.Add(new int[] { 33, 5 }, datable.manageropinion);
            }
            if (datable.CZSign != "&nbsp;")
            {
                di.Add(new int[] { 35, 5 }, datable.CZSign);
            }
            di.Add(new int[] { 35, 7 }, datable.CZSignTime.ToString());
            if (datable.CEOopinion != "&nbsp;")
            {
                di.Add(new int[] { 36, 1 }, datable.CEOopinion);
            }

            FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\新入职人员试用期月绩效考核表.xls");

            downFileNewPath = @"~\Resource\Document\hr\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\hr\" + name + ".xls";
            fi.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcel(fileNewPath, di, null);
            sBuilder.AppendFormat("<tr><td >以下内容是新入职人员试用期月绩效考核表，请注意查看！</td></tr>");
            sBuilder.Append("<table><tr>");
            sBuilder.Append("</tr></table>");
            IList<string> attachment = new List<string>();
            attachment.Add(AppDomain.CurrentDomain.BaseDirectory + downFileNewPath.Replace("~", ""));
            OfficeConverter oc = new OfficeConverter();
            string pdfPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\hr\" + name + ".pdf";
            oc.ExcelConverterToPdf(fileNewPath, pdfPath);
            attachment.Add(pdfPath);
            string html = "";
            Pdf2ImageConverter(out html, pdfPath, name);
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { ConfigHelper.AppSettings("ceemail") }, null, null, null, "【新进人员两周评价表】" + ManageProvider.Provider.Current().UserName + "提交了一个申请，请注意查收！",
                                                              sBuilder.ToString() + "</br>" + html);//userentity.Email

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
    }
}