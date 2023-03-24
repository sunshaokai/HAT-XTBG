
using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Redis;
using LeaRun.RedisCache;
using LeaRun.Repository;
using LeaRun.Utilities;
using LeaRun.Utilities.Base.Model;
using LeaRun.WebApp._01_Extension;
using Newtonsoft.Json;
using ServiceStack.Redis.Support;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;


namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_weeklyGL[OA_weeklyGL]控制器
    /// </summary>
    public class OA_weeklyGLController : PublicController<OA_weeklyGL>
    {



        public ActionResult GridPageJsonNew(string KeyValue, string DepartmentName)
        {
            try
            {
                string UserName = ManageProvider.Provider.Current().UserName;
                StringBuilder sb = new StringBuilder();
                StringBuilder dt = new StringBuilder();
                if (UserName != "唐尧" && (string.IsNullOrEmpty(DepartmentName) || DepartmentName == "==部门选择=="))
                {
                    sb.AppendFormat(@"select a.*,b.FileName,b.FilePath from OA_WeeklyGL a
                                  left join Base_CommonAccessory b on a.id=b.CommonId
                                  where a.CreateUserId = '{0}'", ManageProvider.Provider.Current().UserId);
                }
                else
                {
                    sb.AppendFormat(@"select a.*,b.FileName,b.FilePath from OA_WeeklyGL a
                                  left join Base_CommonAccessory b on a.id=b.CommonId
                                  where 1=1");
                }
                sb.Append(@" order by createdate desc");
                //if (!string.IsNullOrEmpty(DepartmentName)&& DepartmentName!= "==部门选择==")
                //{
                //    sb.AppendFormat(@"and a.DepartmentName = '{0}'", DepartmentName);
                //}
           
           
                DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
                var Jonse = new
                {
                    rows = list
                };

                return Content(Jonse.ToJson());

            }
            catch (Exception)
            {

                throw;
            }
        }

        private int WeekOfYear(string date)
        {
            DateTime curDay = Convert.ToDateTime(date);

            int firstdayofweek = Convert.ToInt32(Convert.ToDateTime(curDay.Year.ToString() + "- " + "1-1 ").DayOfWeek);

            int days = curDay.DayOfYear;
            int daysOutOneWeek = days - (7 - firstdayofweek);

            if (daysOutOneWeek <= 0)
            {
                return 1;
            }
            else
            {
                int weeks = daysOutOneWeek / 7;
                if (daysOutOneWeek % 7 != 0)
                    weeks++;

                return weeks + 1;
            }
        }
        public ActionResult NewSubSubmitForm(OA_weeklyGL entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string path = @"E:\Management_Meeting\" + entity.Week;
                if (!Directory.Exists(path))//如果不存在
                {
                    Directory.CreateDirectory(path);
                }
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    entity.id = KeyValue;
                    IsOk = DataFactory.Database().Update<OA_weeklyGL>(entity);
                    DataFactory.Database().Commit();
                }
                else
                {
                    entity.Create();
                    string sql = string.Format(@" update OA_weeklyGL set state='0' where DepartmentName='{0}'",entity.DepartmentName);
                    DataFactory.Database().FindTableBySql(sql);
                    entity.state = "1";
                    IsOk = DataFactory.Database().Insert<OA_weeklyGL>(entity);
                    DataFactory.Database().Commit();
                 
                }
                this.WriteLog(IsOk, entity, null, KeyValue, Message);

                return Content(new JsonMessage { Success = true, Code = entity.id.ToString(), Message = Message }.ToString());
            }
            catch (Exception)
            {
                throw;
            }
        }


        public static bool connectState(string path, string userName, string passWord)
        {
            bool Flag = false;
            Process proc = new Process();
            try
            {
                proc.StartInfo.FileName = "cmd.exe";
                proc.StartInfo.UseShellExecute = false;
                proc.StartInfo.RedirectStandardInput = true;
                proc.StartInfo.RedirectStandardOutput = true;
                proc.StartInfo.RedirectStandardError = true;
                proc.StartInfo.CreateNoWindow = true;
                proc.Start();
                proc.StandardInput.WriteLine("net use * /del /y");
                proc.WaitForExit(1000);
                string dosLine = "net use " + path + " " + passWord + " /user:" + userName + " /PERSISTENT:YES";
                proc.StandardInput.WriteLine(dosLine);
                proc.StandardInput.WriteLine("exit");
                while (!proc.HasExited)
                {
                    proc.WaitForExit(1000);
                }
                string errormsg = proc.StandardError.ReadToEnd();
                proc.StandardError.Close();
                if (string.IsNullOrEmpty(errormsg))
                {
                    Flag = true;
                }
                else
                {
                    throw new Exception(errormsg);
                }
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "111异常错误：" + ex.Message + "\r\n条件："+ex.StackTrace);
                throw ex;
            }
            finally
            {
                proc.Close();
                proc.Dispose();
            }
            return Flag;
        }

        [StorageLogin]
        //文件下载
        public void Download(string KeyValue)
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
            string username = Environment.UserName;
            StringBuilder sql = new StringBuilder(@"update OA_weeklyGL set departmentid=isnull(departmentid,'')+'" + ManageProvider.Provider.Current().Account+",' where id='"+KeyValue+"'");
            DataFactory.Database().ExecuteBySql(sql);
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }

        public ActionResult UserPost(string k)
        {
          
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"select * from Base_DataDictionaryDetail where DataDictionaryId ='1a18c3f9-3a52-4167-8d36-a241eeb08aee'");
            if (ManageProvider.Provider.Current().UserName=="超级管理员")
            {

            }
            else
            {
                 if (k == "0")
            {
                string UserName = ManageProvider.Provider.Current().UserName;
                sb.AppendFormat(@"and FullName ='{0}'", UserName);
            }
            }
           
            DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
            var Json = new
            {
                rows = list
            };
            return Content(Json.ToJson());
        }


        //上传文件发送邮件
        public void Email(string KeyValue)
        {
            string path = "";
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"select * from OA_WeeklyGL where id = '{0}'", KeyValue);
            DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
            Base_CommonAccessory entity = DataFactory.Database().FindEntity<Base_CommonAccessory>("CommonId",KeyValue);
            StringBuilder dt = new StringBuilder();
            dt.AppendFormat(@"select * from Base_DataDictionaryDetail where DataDictionaryId ='1a18c3f9-3a52-4167-8d36-a241eeb08aee'and Code='{0}'", list.Rows[0]["departmentname"]);
            DataTable dttable = DataFactory.Database().FindTableBySql(dt.ToString());
            string fielpath = "";
            if (DataHelper.IsExistRows(dttable))
            {
                string numer = "";
                if (Convert.ToInt32(dttable.Rows[0]["sortcode"]) < 10)
                {
                    numer = "0" + dttable.Rows[0]["sortcode"];
                }
                path = @"E:\Management_Meeting\" + list.Rows[0]["week"].ToString();
                //path = @"\\10.2.50.67\filesdata$\CEO_20G\Management_Meeting\" + numer + "_" + list.Rows[0]["departmentname"]; 
                //bool status = false;
                string Weektime = "";
                ////连接共享文件夹
                //status = connectState(path, "administrator@herm-archer.com", "1qaz@WSX");
                //if (status)
                //{
                //共享文件夹的目录
                if (!Directory.Exists(path))//如果不存
                {
                    Directory.CreateDirectory(path);
                }
                //相对共享文件夹的路径
                fielpath = AppDomain.CurrentDomain.BaseDirectory + entity.FilePath.Replace("~", "");
                DateTime time = DateTime.Now;
                int s = WeekOfYear(time.ToString("yyyy-MM-dd"));
                if (s < 10)
                {
                    Weektime = time.ToString("yyyy") + "年0" + s + "周";
                }
                else
                {
                    Weektime = time.ToString("yyyy") + "年" + s + "周";
                }
                path = path + @"\" + list.Rows[0]["departmentname"]+" "+Weektime + "工作报告" + entity.FileType;
                bool isrewrite = true; // true=覆盖已存在的同名文件,false则反之
                System.IO.File.Copy(fielpath, path, isrewrite);
                //}
            }
            if (entity.FileName != null && entity.FileName != "")
            {
                IList<string> attachment = new List<string>();
                attachment.Add(path);
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "Peter.tang@herm-archer.com" },null, new List<string>() { "kyle.sun@herm-archer.com" }, attachment, "【" + list.Rows[0]["departmentname"] + "部门周报】", "Hi Team,<br>这是我部门上周工作内容以及本周工作计划，请查看！<br>谢谢！<br><br>此邮件为系统自动发送邮件，请勿回复！");//userentity.Email
            }
        }

        //部门初始化
        public ActionResult SelectName()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"select FullName from Base_Department where 1=1");
            DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
            var Jsons = new
            {
                rows = list
            };
            return Content(Jsons.ToJson());        }

    }
}