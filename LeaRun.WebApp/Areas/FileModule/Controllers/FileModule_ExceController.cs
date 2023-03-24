using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using LeaRun.Repository;
using System.Diagnostics;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using LeaRun.DataAccess;
using System.Linq;
using System.Web;
using System.Text;
using System.Web.Mvc;

using System.IO;
using LeaRun.Entity.FileModule;
using System.Data.Common;

namespace LeaRun.WebApp.Areas.FileModule.Controllers
{
    public class FileModule_ExceController : PublicController<FileModule_Exce>
    {
        FileModule_ExceBll bll = new FileModule_ExceBll();
        public ActionResult GridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetPageList(keywords, ref jqgridparam);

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

        public void EmailSP(string KeyValue, int num)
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
            string tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";
            StringBuilder sb = new StringBuilder();
            sb.Append("<table  style=\"" + gridtableStyle + "\">");
            sb.Append("<tr>");
            sb.Append("<th style='" + thStyle + "'>姓名</th>");
            sb.Append("<th style='" + thStyle + "'>部门</th>");
            sb.Append("<th style='" + thStyle + "'>发证时间</th>");
            sb.Append("<th style='" + thStyle + "'>操作设备</th>");
            sb.Append("<th style='" + thStyle + "'>有效期</th>");

            if (num == 2)
            {
                sb.Append("<th style='" + thStyle + "'>ME状态</th>");
                sb.Append("<th style='" + thStyle + "'>ME备注</th>");
            }
            if (num == 3)
            {
                sb.Append("<th style='" + thStyle + "'>ME状态</th>");
                sb.Append("<th style='" + thStyle + "'>ME备注</th>");
                sb.Append("<th style='" + thStyle + "'>QA状态</th>");
                sb.Append("<th style='" + thStyle + "'>QA备注</th>");
            }
            if (num == 4)
            {
                sb.Append("<th style='" + thStyle + "'>ME状态</th>");
                sb.Append("<th style='" + thStyle + "'>ME备注</th>");
                sb.Append("<th style='" + thStyle + "'>QA状态</th>");
                sb.Append("<th style='" + thStyle + "'>QA备注</th>");
                sb.Append("<th style='" + thStyle + "'>CEO状态</th>");
                sb.Append("<th style='" + thStyle + "'>CEO备注</th>");
            }
            sb.Append("</tr>");
            FileModule_Exce Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);
            string[] ids = KeyValue.Split(',');
            string tds = " and id in(";
            for (int i = 0; i < ids.Length; i++)
            {

                if (i != ids.Length - 1)
                {
                    tds += "'" + ids[i] + "',";
                }
                else
                {
                    tds += "'" + ids[i] + "')";
                }
            }

            string tsql = string.Format(@" select * from FileModule_Exce where 1=1 {0}", tds);
            DataTable srdt = DataFactory.Database().FindTableBySql(tsql);
            for (int i = 0; i < srdt.Rows.Count; i++)
            {
                sb.Append("<tr>");
                sb.Append("<td style='" + tdStyle + "'>" + srdt.Rows[i]["Name"].ToString() + "</td>");
                sb.Append("<td style='" + tdStyle + "'>" + srdt.Rows[i]["DepartName"].ToString() + "</td>");
                sb.Append("<td style='" + tdStyle + "'>" + srdt.Rows[i]["FZTime"].ToString() + "</td>");
                sb.Append("<td style='" + tdStyle + "'>" + srdt.Rows[i]["CZSB"].ToString() + "</td>");
                sb.Append("<td style='" + tdStyle + "'>" + srdt.Rows[i]["YXQ"].ToString() + "</td>");
                if (num == 2)
                {
                    sb.Append("<td style='" + tdStyle + "'>" + srdt.Rows[i]["MEPZ"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + srdt.Rows[i]["MEBZ"].ToString() + "</td>");
                }
                if (num == 3)
                {
                    sb.Append("<td style='" + tdStyle + "'>" + srdt.Rows[i]["MEPZ"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + srdt.Rows[i]["MEBZ"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + srdt.Rows[i]["QAPZ"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + srdt.Rows[i]["QABZ"].ToString() + "</td>");
                }
                if (num == 3)
                {
                    sb.Append("<td style='" + tdStyle + "'>" + srdt.Rows[i]["MEPZ"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + srdt.Rows[i]["MEBZ"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + srdt.Rows[i]["QAPZ"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + srdt.Rows[i]["QABZ"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + srdt.Rows[i]["CEOPZ"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + srdt.Rows[i]["CEOBZ"].ToString() + "</td>");
                }
                //if (num == 4)
                //{
                //    sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                //}
                //else
                //{

                //    sb.Append("<td style='" + tdStyle + "'></td>");
                //    //sb.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/FileModule/FileModule_Exce/PZLZINdex?KeyValue=" + KeyValue + "&type=" + num + "&state=" + "同意" + " '>同意</a>&nbsp;&nbsp;&nbsp;<a href='http://localhost:8083/FileModule/FileModule_Exce/StateSW?KeyValue=" + KeyValue + "&type=1&state=" + "不同意" + " '>不同意</a></td>");
                //}
                sb.Append("</tr>");
            }

            sb.Append("</table>");
            if (num == 1)
            {
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "mike.wang@herm-archer.com" }, null, new List<string> { "kyle.sun@herm-archer.com"}, null,
               "上岗证发证审核通知", "HI ME,,<br/>以上员工已通过培训学习、部门主管已发起了上岗证审批、请点击进行处理！<a href='http://localhost:8083/FileModule/FileModule_Exce/PZLZINdex?KeyValue=" + KeyValue + "&type=" + num + " '>点击处理</a>" + sb.ToString());

              
            }
            if (num == 2)
            {
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "yi.yang@herm-archer.com" }, null, new List<string> { "kyle.sun@herm-archer.com"}, null,
               "上岗证发证审核通知", "HI QA,<br/>ME主管已审核、请点击进行QA审核！<a href='http://localhost:8083/FileModule/FileModule_Exce/PZLZINdex?KeyValue=" + KeyValue + "&type=" + num + " '>点击处理</a>" + sb.ToString());

            }
            if (num == 3)
            {
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Peter.Tang@herm-archer.com" }, null, new List<string> { "kyle.sun@herm-archer.com" }, null,
               "上岗证发证审核通知", "HI CEO,<br/>QA主管已审核、请点击进行审核！<a href='http://localhost:8083/FileModule/FileModule_Exce/PZLZINdex?KeyValue=" + KeyValue + "&type=" + num + " '>点击处理</a>" + sb.ToString());
             
            }
            if (num == 4)
            {
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Juana.Xu@herm-archer.com" }, null, new List<string> { "kyle.sun@herm-archer.com"}, null,
                 "上岗证发证通知", "HI HR,<br/>请查看表格将审批同意的员工、请进行发证！" + sb.ToString());
            }


        }

        public ActionResult PZLZINdex()
        {
            return View();
        }
        public ActionResult SetSgqk(string KeyValue, string type)
        {
            string strJson = "";
            string[] ids = KeyValue.Split(',');
            string tds = " and id in(";
            for (int i = 0; i < ids.Length; i++)
            {

                if (i != ids.Length - 1)
                {
                    tds += "'" + ids[i] + "',";
                }
                else
                {
                    tds += "'" + ids[i] + "')";
                }
            }

            List<FileModule_Exce> lsg = DataFactory.Database().FindList<FileModule_Exce>(tds);


            if (lsg.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            // strJson = lsg.ToJson();
            return Content(strJson);
        }

        public ActionResult StateSW(string KeyValue, int type, string state, string bz)
        {
            if (state == "同意")
            {
                if (type == 1)
                {
                    string tsqls = string.Format(@" select * from FileModule_Exce where MEPZ in ('同意') and id='{0}'", KeyValue);
                    DataTable srdt = DataFactory.Database().FindTableBySql(tsqls);
                    if (srdt.Rows.Count > 0)
                    {
                        return Content("您已确认、请勿重复操作！");
                    }
                    else
                    {
                        string sql = string.Format(@"  update FileModule_Exce set MEPZ='同意',MEBZ='{1}' where id='{0}'", KeyValue, bz);
                        DataTable dt = DataFactory.Database().FindTableBySql(sql);
                        EmailSP(KeyValue, 2);
                    }

                }
                if (type == 2)
                {
                    string tsqls = string.Format(@" select * from FileModule_Exce where QAPZ in ('同意') and id='{0}'", KeyValue);
                    DataTable srdt = DataFactory.Database().FindTableBySql(tsqls);
                    if (srdt.Rows.Count > 0)
                    {
                        return Content("您已确认、请勿重复操作！");
                    }
                    else
                    {
                        string sql = string.Format(@"  update FileModule_Exce set QAPZ='同意',QABZ='{1}' where id='{0}'", KeyValue, bz);
                        DataTable dt = DataFactory.Database().FindTableBySql(sql);
                        EmailSP(KeyValue, 3);
                    }

                }
                if (type == 3)
                {
                    string tsqls = string.Format(@" select * from FileModule_Exce where CEOPZ in ('同意') and id='{0}'", KeyValue);
                    DataTable srdt = DataFactory.Database().FindTableBySql(tsqls);
                    if (srdt.Rows.Count > 0)
                    {
                        return Content("您已确认、请勿重复操作！");
                    }
                    else
                    {
                        string sql = string.Format(@"  update FileModule_Exce set CEOPZ='同意',CEOBZ='{1}' where id='{0}'", KeyValue, bz);
                        DataTable dt = DataFactory.Database().FindTableBySql(sql);
                        EmailSP(KeyValue, 4);

                    }

                }
            }
            else
            {
                if (type == 1)
                {
                    string sql = string.Format(@"  update FileModule_Exce set MEPZ='不同意',MEBZ='{1}' where id='{0}'", KeyValue, bz);
                    DataTable dt = DataFactory.Database().FindTableBySql(sql);
                    string tsqls = string.Format(@" select * from FileModule_Exce where  id='{0}'", KeyValue);
                    DataTable sdt = DataFactory.Database().FindTableBySql(tsqls);
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Liufu.Pan@herm-archer.com", "Juana.Xu@herm-archer.com" }, null, new List<string> { "kyle.sun@herm-archer.com"}, null,
                 "上岗证发证驳回通知", "HI Team,<br/>员工：" + sdt.Rows[0]["name"].ToString() + "的上岗证被ME驳回。<br/>原因:" + bz);

                }
                if (type == 2)
                {
                    string sql = string.Format(@"  update FileModule_Exce set QAPZ='不同意',QABZ='{1}' where id='{0}'", KeyValue, bz);
                    DataTable dt = DataFactory.Database().FindTableBySql(sql);
                    string tsqls = string.Format(@" select * from FileModule_Exce where  id='{0}'", KeyValue);
                    DataTable sdt = DataFactory.Database().FindTableBySql(tsqls);
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Liufu.Pan@herm-archer.com", "Juana.Xu@herm-archer.com" }, null, new List<string> { "kyle.sun@herm-archer.com"}, null,
                 "上岗证发证驳回通知", "HI Team,<br/>员工：" + sdt.Rows[0]["name"].ToString() + "的上岗证被QA驳回。<br/>原因:" + bz);
                }
                if (type == 3)
                {
                    string sql = string.Format(@"  update FileModule_Exce set CEOPZ='不同意',CEOBZ='{1}' where id='{0}'", KeyValue, bz);
                    DataTable dt = DataFactory.Database().FindTableBySql(sql);
                    string tsqls = string.Format(@" select * from FileModule_Exce where  id='{0}'", KeyValue);
                    DataTable sdt = DataFactory.Database().FindTableBySql(tsqls);
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Liufu.Pan@herm-archer.com", "Juana.Xu@herm-archer.com" }, null, new List<string> { "kyle.sun@herm-archer.com" }, null,
                 "上岗证发证驳回通知", "HI Team,<br/>员工：" + sdt.Rows[0]["name"].ToString() + "的上岗证被CEO驳回。<br/>原因:" + bz);
                }


            }

            return Content("操作成功！");
        }


        public virtual ActionResult SubmitFormResult(List<FileModule_Exce> entitySon, string KeyValue, string SonKeyValue)
        {
            try
            {
                if (SonKeyValue == "1")
                {
                    foreach (var item in entitySon)
                    {
                        string sql = string.Format(@"  update FileModule_Exce set MEPZ='{2}',MEBZ='{1}' where name='{0}' and ZSBH='{3}'", item.Name, item.MEBZ, item.MEPZ, item.ZSBH);
                        DataTable dt = DataFactory.Database().FindTableBySql(sql);
                        if (item.MEPZ == "不同意")
                        {
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Liufu.Pan@herm-archer.com", "Juana.Xu@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com"}, null,
          "上岗证发证驳回通知", "HI Team,<br/>员工：" + item.Name + "的上岗证被ME驳回。<br/>原因:" + item.MEBZ);
                        }

                    }
                    EmailSP(KeyValue, 2);
                }
                if (SonKeyValue == "2")
                {
                    foreach (var item in entitySon)
                    {
                        string sql = string.Format(@"  update FileModule_Exce set QAPZ='{2}',QABZ='{1}' where name='{0}' and ZSBH='{3}'", item.Name, item.QABZ, item.QAPZ, item.ZSBH);
                        DataTable dt = DataFactory.Database().FindTableBySql(sql);
                        if (item.QAPZ == "不同意")
                        {
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Liufu.Pan@herm-archer.com", "Juana.Xu@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null,
          "上岗证发证驳回通知", "HI Team,<br/>员工：" + item.Name + "的上岗证被QA驳回。<br/>原因:" + item.MEBZ);
                        }
                    }
                    EmailSP(KeyValue, 3);
                }
                if (SonKeyValue == "3")
                {
                    foreach (var item in entitySon)
                    {
                        string sql = string.Format(@"  update FileModule_Exce set CEOPZ='{2}',CEOBZ='{1}' where name='{0}' and ZSBH='{3}'", item.Name, item.QABZ, item.QAPZ, item.ZSBH);
                        DataTable dt = DataFactory.Database().FindTableBySql(sql);
                          if (item.CEOPZ == "不同意")
                        {
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Liufu.Pan@herm-archer.com", "Juana.Xu@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null,
          "上岗证发证驳回通知", "HI Team,<br/>员工：" + item.Name + "的上岗证被CEO驳回。<br/>原因:" + item.MEBZ);
                        }
                    }
                    EmailSP(KeyValue, 4);
                }



                return Content(new JsonMessage { Success = true, Code = "1", Message = "审批成功！" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }


        public ActionResult SPEmail(string KeyValue)
        {
            EmailSP(KeyValue, 1);
            return Content(new JsonMessage { Success = true, Code = "1", Message = "发送审批成功！" }.ToString());
        }

        public ActionResult SubmitFormTo(FileModule_Exce entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {

                    FileModule_Exce Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Id = KeyValue;
                    IsOk = repositoryfactory.Repository().Update(entity);
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                    if (Oldentity.CZSB == "" || Oldentity.CZSB == null)
                    {
                        if (entity.CZSB != "")
                        {
                            //  EmailSP(KeyValue, 1);
                        }
                    }

                }
                else
                {
                    entity.Create();
                    entity.Id = Guid.NewGuid().ToString();
                    // entity.CZSB= entity
                    IsOk = repositoryfactory.Repository().Insert(entity);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult ExportExcelTo(string keywords)
        {

            Dictionary<int[], string> di = new Dictionary<int[], string>();
            Dictionary<int[], string> diBar = new Dictionary<int[], string>();
            Dictionary<int[], string> de = new Dictionary<int[], string>();
            Dictionary<int[], string> deBar = new Dictionary<int[], string>();


            int excelCount = 0;
            Dictionary<int, Dictionary<int[], string>> diInt = new Dictionary<int, Dictionary<int[], string>>();
            Dictionary<int, Dictionary<int[], string>> diBarInt = new Dictionary<int, Dictionary<int[], string>>();
            diBar = new Dictionary<int[], string>();
            di = new Dictionary<int[], string>();
            string[] kid = keywords.Split(',');
            for (int j = 0; j < kid.Length; j++)
            {
                string sql = string.Format(@"select * from  FileModule_Exce where id='{0}'", kid[j]);
                DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());

                string[] skp = dt.Rows[0]["czsb"].ToString().Split(',');
                string text = "";
                for (int i = 0; i < skp.Length; i++)
                {
                    string csql = string.Format(@"select * from Base_DataDictionaryDetail where DataDictionaryId in('62044f2f-5c28-43f2-acb2-232352a41316','d127cff5-9e63-4ff3-b3cc-beda7c6201ff')  and fullname='{0}'", skp[i]);
                    DataTable sdt = DataFactory.Database().FindTableBySql(csql.ToString());
                    if (sdt.Rows.Count > 0)
                    {
                        text += sdt.Rows[0]["Remark"].ToString() + "、";
                    }

                }

                if (j == 0)
                {
                    di.Add(new int[] { 6, 4 }, dt.Rows[0]["ZSBH"].ToString());
                    di.Add(new int[] { 8, 2 }, dt.Rows[0]["Name"].ToString());
                    diBar.Add(new int[] { 15, 2, 4 }, dt.Rows[0]["ZSBH"].ToString());
                    di.Add(new int[] { 8, 4 }, dt.Rows[0]["DepartName"].ToString());
                    di.Add(new int[] { 8, 6 }, dt.Rows[0]["Code"].ToString());
                    di.Add(new int[] { 9, 2 }, dt.Rows[0]["FZTime"].ToString());
                    di.Add(new int[] { 10, 2 }, dt.Rows[0]["YXQ"].ToString());
                    di.Add(new int[] { 11, 2 }, text);
                    di.Add(new int[] { 14, 2 }, dt.Rows[0]["PDDJ"].ToString());
                }
                if (j == 1)
                {
                    di.Add(new int[] { 6, 11 }, dt.Rows[0]["ZSBH"].ToString());
                    di.Add(new int[] { 8, 9 }, dt.Rows[0]["Name"].ToString());
                    diBar.Add(new int[] { 15, 9, 4 }, dt.Rows[0]["ZSBH"].ToString());
                    di.Add(new int[] { 8, 11 }, dt.Rows[0]["DepartName"].ToString());
                    di.Add(new int[] { 8, 13 }, dt.Rows[0]["Code"].ToString());
                    di.Add(new int[] { 9, 9 }, dt.Rows[0]["FZTime"].ToString());
                    di.Add(new int[] { 10, 9 }, dt.Rows[0]["YXQ"].ToString());
                    di.Add(new int[] { 11, 9 }, text);
                    di.Add(new int[] { 14, 9 }, dt.Rows[0]["PDDJ"].ToString());
                }
                if (j == 2)
                {
                    di.Add(new int[] { 6, 18 }, dt.Rows[0]["ZSBH"].ToString());
                    di.Add(new int[] { 8, 16 }, dt.Rows[0]["Name"].ToString());
                    diBar.Add(new int[] { 15, 16, 4 }, dt.Rows[0]["ZSBH"].ToString());
                    di.Add(new int[] { 8, 18 }, dt.Rows[0]["DepartName"].ToString());
                    di.Add(new int[] { 8, 20 }, dt.Rows[0]["Code"].ToString());
                    di.Add(new int[] { 9, 16 }, dt.Rows[0]["FZTime"].ToString());
                    di.Add(new int[] { 10, 16 }, dt.Rows[0]["YXQ"].ToString());
                    di.Add(new int[] { 11, 16 }, text);
                    di.Add(new int[] { 14, 16 }, dt.Rows[0]["PDDJ"].ToString());
                }
                if (j == 3)
                {
                    di.Add(new int[] { 6, 25 }, dt.Rows[0]["ZSBH"].ToString());
                    di.Add(new int[] { 8, 23 }, dt.Rows[0]["Name"].ToString());
                    diBar.Add(new int[] { 15, 23, 4 }, dt.Rows[0]["ZSBH"].ToString());
                    di.Add(new int[] { 8, 25 }, dt.Rows[0]["DepartName"].ToString());
                    di.Add(new int[] { 8, 27 }, dt.Rows[0]["Code"].ToString());
                    di.Add(new int[] { 9, 23 }, dt.Rows[0]["FZTime"].ToString());
                    di.Add(new int[] { 10, 23 }, dt.Rows[0]["YXQ"].ToString());
                    di.Add(new int[] { 11, 23 }, text);
                    di.Add(new int[] { 14, 23 }, dt.Rows[0]["PDDJ"].ToString());
                }


                if (j == 4)
                {
                    di.Add(new int[] { 26, 4 }, dt.Rows[0]["ZSBH"].ToString());
                    di.Add(new int[] { 28, 2 }, dt.Rows[0]["Name"].ToString());
                    diBar.Add(new int[] { 35, 2, 4 }, dt.Rows[0]["ZSBH"].ToString());
                    di.Add(new int[] { 28, 4 }, dt.Rows[0]["DepartName"].ToString());
                    di.Add(new int[] { 28, 6 }, dt.Rows[0]["Code"].ToString());
                    di.Add(new int[] { 29, 2 }, dt.Rows[0]["FZTime"].ToString());
                    di.Add(new int[] { 30, 2 }, dt.Rows[0]["YXQ"].ToString());
                    di.Add(new int[] { 31, 2 }, text);
                    di.Add(new int[] { 34, 2 }, dt.Rows[0]["PDDJ"].ToString());
                }
                if (j == 5)
                {
                    di.Add(new int[] { 26, 11 }, dt.Rows[0]["ZSBH"].ToString());
                    di.Add(new int[] { 28, 9 }, dt.Rows[0]["Name"].ToString());
                    diBar.Add(new int[] { 35, 9, 4 }, dt.Rows[0]["ZSBH"].ToString());
                    di.Add(new int[] { 28, 11 }, dt.Rows[0]["DepartName"].ToString());
                    di.Add(new int[] { 28, 13 }, dt.Rows[0]["Code"].ToString());
                    di.Add(new int[] { 29, 9 }, dt.Rows[0]["FZTime"].ToString());
                    di.Add(new int[] { 30, 9 }, dt.Rows[0]["YXQ"].ToString());
                    di.Add(new int[] { 31, 9 }, text);
                    di.Add(new int[] { 34, 9 }, dt.Rows[0]["PDDJ"].ToString());
                }
                if (j == 6)
                {
                    di.Add(new int[] { 26, 18 }, dt.Rows[0]["ZSBH"].ToString());
                    di.Add(new int[] { 28, 16 }, dt.Rows[0]["Name"].ToString());
                    diBar.Add(new int[] { 35, 16, 4 }, dt.Rows[0]["ZSBH"].ToString());
                    di.Add(new int[] { 28, 18 }, dt.Rows[0]["DepartName"].ToString());
                    di.Add(new int[] { 28, 20 }, dt.Rows[0]["Code"].ToString());
                    di.Add(new int[] { 29, 16 }, dt.Rows[0]["FZTime"].ToString());
                    di.Add(new int[] { 30, 16 }, dt.Rows[0]["YXQ"].ToString());
                    di.Add(new int[] { 31, 16 }, text);
                    di.Add(new int[] { 34, 16 }, dt.Rows[0]["PDDJ"].ToString());
                }
                if (j == 7)
                {
                    di.Add(new int[] { 26, 25 }, dt.Rows[0]["ZSBH"].ToString());
                    di.Add(new int[] { 28, 23 }, dt.Rows[0]["Name"].ToString());
                    diBar.Add(new int[] { 35, 23, 4 }, dt.Rows[0]["ZSBH"].ToString());
                    di.Add(new int[] { 28, 25 }, dt.Rows[0]["DepartName"].ToString());
                    di.Add(new int[] { 28, 27 }, dt.Rows[0]["Code"].ToString());
                    di.Add(new int[] { 29, 23 }, dt.Rows[0]["FZTime"].ToString());
                    di.Add(new int[] { 30, 23 }, dt.Rows[0]["YXQ"].ToString());
                    di.Add(new int[] { 31, 23 }, text);
                    di.Add(new int[] { 34, 23 }, dt.Rows[0]["PDDJ"].ToString());
                }


                if (diInt.ContainsKey(excelCount))
                {
                    diBarInt[excelCount] = diBar;
                    diInt[excelCount] = di;
                }
                else
                {
                    diBarInt.Add(excelCount, diBar);
                    diInt.Add(excelCount, di);
                }

            }


            string downFileNewPath = "";//最终下载的路径
            string name = "上岗资格证" + DateTime.Now.ToString("yyyyMMddhhmmss");
            Dictionary<string, Stream> test = new Dictionary<string, Stream>();
            string fileNewPath = ""; //文件拷贝的目标路径
            FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\上岗资格证.xls");

            downFileNewPath = @"~\Resource\Document\hr\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\hr\" + name + ".xls";
            fi.CopyTo(fileNewPath, true);
            DeriveExcel.BarDataToExcel(fileNewPath, diBarInt[excelCount], diInt[excelCount], null);
            FileStream fs = new FileStream(fileNewPath, FileMode.Open);
            Stream stream = fs;
            test.Add(name + "-" + excelCount + ".xls", stream);
            return File(GZipHelper.PackageManyZip(test), "application/vnd.ms-zip", Url.Encode(name + ".zip"));//压缩文件下载 

        }

        public ActionResult Eamil(string KeyValue)
        {
            string sql = string.Format(@"select *,(select Email from Base_User where Code=a.Code ) Email from  FileModule_Exce a where id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            if (dt.Rows.Count > 0)
            {
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { dt.Rows[0]["Email"].ToString() }, null, null, null, "【TR】上岗证领取通知", "Hi " + dt.Rows[0]["name"].ToString() + " <br/>您的资格上岗证已通过！<br/>请至IP部门领取！");
                return Content(new JsonMessage { Success = true, Code = "1", Message = "通知成功！" }.ToString());
            }
            return Content(new JsonMessage { Success = true, Code = "-1", Message = "通知失败！" }.ToString());
        }


        public ActionResult A_Index()
        {
            return View();
        }

        public ActionResult B_Index()
        {
            return View();
        }
        public ActionResult C_Index()
        {
            return View();
        }
        public ActionResult GridPageListJsonA(string keywords, string bm, string ry, string zb, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetPageListA(keywords, bm, ry, zb, ref jqgridparam);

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
        public ActionResult GridPageListJsonB(string keywords, string bm, string ry, string xmbh, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetPageListB(keywords, bm, ry, xmbh, ref jqgridparam);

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
        public ActionResult GridPageListJsonC(string keywords, string yg, string kczsb, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetPageListC(keywords, yg, kczsb, ref jqgridparam);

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

        public ActionResult Selec()
        {
            return View();
        }

        [HttpPost]
        public ActionResult CreateMain(string groupId)
        {
            string html = "";
            string sql = @"select FullName from Base_DataDictionaryDetail where  DataDictionaryId='716adbe7-f765-4a30-bd65-655ff49e7fd7' and Remark ='" + groupId + "' order by SortCode";
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            int count = dt.Rows.Count;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string mm设备名称 = dt.Rows[i]["FullName"].ToString();
                if (mm设备名称 == "ALL")
                {
                    html += "<td style='height:45px;line-height:45px;text-align:center; width:150px; display:none;'>" + mm设备名称 + "</td>\n";
                    count--;
                }
                else
                {
                    html += "<td style='height:45px;line-height:45px;text-align:center; width:150px;'>" + mm设备名称 + "</td>\n";
                }
            }

            return Content(new JsonMessage { Success = true, Code = count.ToString(), Message = html }.ToString());
        }

        public ActionResult CreateContent(string groupId)
        {
            string sql_cols = @"select FullName from Base_DataDictionaryDetail where  DataDictionaryId='716adbe7-f765-4a30-bd65-655ff49e7fd7' and Remark ='" + groupId + "' order by SortCode";
            DataTable dt_cols = DataFactory.Database().FindTableBySql(sql_cols);

            string sql_rows = @"select FullName,CreateUserName from Base_DataDictionaryDetail where  DataDictionaryId='1aeac6ab-3995-447e-93f2-aed14a247785' and Remark ='" + groupId + "' order by SortCode ";
            DataTable dt_rows = DataFactory.Database().FindTableBySql(sql_rows);
            string html = "";
            for (int i = 0; i < dt_rows.Rows.Count; i++)
            {
                string createUserName = dt_rows.Rows[i]["CreateUserName"] != DBNull.Value ? dt_rows.Rows[i]["CreateUserName"].ToString() : "";
                string row_name = dt_rows.Rows[i]["FullName"] != DBNull.Value ? dt_rows.Rows[i]["FullName"].ToString() : "";
                html += "<tr class='table_content'>";
                html += "<td style='height:45px;text-align:center;width:150px;'>【<span style='color:red'>" + createUserName + "</span>】" + row_name + "</td>";

                string temp资料编号 = "";
                string mm任务 = "";

                for (int j = 0; j < dt_cols.Rows.Count; j++)
                {
                    string column_name = dt_cols.Rows[j]["FullName"] != DBNull.Value ? dt_cols.Rows[j]["FullName"].ToString() : "";
                    string sql_value = @"select * from FileModule_file where 1=1 and  CEOState='同意' and task1='" + column_name + "' and task2='" + row_name + "' and  groups='" + groupId + "' ";
                    DataTable dt_value = DataFactory.Database().FindTableBySql(sql_value);
                    string mm资料编号 = "{0}";
                    if (dt_value.Rows.Count > 0)
                    {
                        mm资料编号 = dt_value.Rows[0]["abstracts"] != DBNull.Value ? dt_value.Rows[0]["abstracts"].ToString() : "{0}";
                        mm任务 = dt_value.Rows[0]["task1"] != DBNull.Value ? dt_value.Rows[0]["task1"].ToString() : "";
                    }
                    if (mm任务 == "ALL")
                    {
                        temp资料编号 = mm资料编号;
                    }
                    if (column_name == "ALL")
                    {
                        html += "<td style='height:45px;line-height:45px;text-align:center;width:150px; display:none;'></td>";
                    }
                    else
                    {
                        if (row_name == "刀具及工装夹具的使用")
                        {
                            if (column_name == "清洗" || column_name == "包装")
                            {
                                html += "<td style='height:45px;line-height:45px;text-align:center;width:150px;'>不适用</td>";
                            }
                            else
                            {
                                html += "<td style='height:45px;line-height:45px;text-align:center;width:150px;'>" + mm资料编号 + "</td>";
                            }
                        }
                        else
                        {
                            html += "<td style='height:45px;line-height:45px;text-align:center;width:150px;'>" + mm资料编号 + "</td>";
                        }

                    }
                }
                html += "</tr>";

                html = html.Replace("{0}", temp资料编号);
            }
            return Content(new JsonMessage { Success = true, Code = "", Message = html }.ToString());
        }

        public ActionResult SBMC(string groupId)
        {
            string htmls = "";
            string sql = string.Format(@" select FullName from Base_DataDictionaryDetail where  DataDictionaryId='716adbe7-f765-4a30-bd65-655ff49e7fd7' and Remark ='{0}' order by SortCode", groupId);
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
            for (int i = 0; i < list.Rows.Count; i++)
            {
                if (list.Rows[i]["FullName"].ToString() == "ALL")
                {
                    htmls += " <td   height='20' class='xl66'  style = 'display:none;'>" + list.Rows[i]["FullName"].ToString() + "</td>";

                }
                else
                {
                    htmls += " <td   height='20' class='xl66' style='height:30.0pt'>" + list.Rows[i]["FullName"].ToString() + "</td>";
                }

            }
            return Content(new JsonMessage { Success = true, Code = list.Rows.Count.ToString(), Message = htmls }.ToString());
        }

        public ActionResult SBCZKC(string groupId)
        {
            //列
            string sql = string.Format(@" select FullName,CreateUserName from Base_DataDictionaryDetail where  DataDictionaryId='1aeac6ab-3995-447e-93f2-aed14a247785' and Remark ='{0}' order by SortCode ", groupId);
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
            //行
            string sqls = string.Format(@" select FullName from Base_DataDictionaryDetail where  DataDictionaryId='716adbe7-f765-4a30-bd65-655ff49e7fd7' and Remark ='{0}' order by SortCode", groupId);
            DataTable lists = DataFactory.Database().FindTableBySql(sqls.ToString());

            Dictionary<string, string> deBar = new Dictionary<string, string>();

            string SHMl = "";
            for (int i = 0; i < list.Rows.Count; i++)
            {

                SHMl += "<tr><td height='20'  class='qkb' style='height:30.0pt' align='center'>【<span style='color:red'>" + list.Rows[i]["CreateUserName"].ToString() + "</span>】" + list.Rows[i]["FullName"].ToString() + "</td>";

                for (int j = 0; j < lists.Rows.Count; j++)
                {

                    string str = string.Format(@" 	 select * from FileModule_file where 1=1 and  CEOState='同意' and task1='{1}' and task2='{0}' and  groups='{2}' ", list.Rows[i]["FullName"].ToString(), lists.Rows[j]["FullName"].ToString(), groupId);
                    DataTable li = DataFactory.Database().FindTableBySql(str.ToString());
                    if (lists.Rows.Count - 1 == j)
                    {
                        if (li.Rows.Count > 0)
                        {
                            SHMl += "<td height='20' class='qkb'  style='display: none' align='center'><span class='mz" + j + "" + i + "'>" + li.Rows[0]["abstracts"].ToString() + "</span></td>";
                        }
                        else
                        {
                            SHMl += "<td height='20' class='qkb'  style='display: none' align='center'><span class='mz" + j + "" + i + "'>--</span></td>";
                        }
                    }
                    else
                    {
                        if (list.Rows[i]["FullName"].ToString() == "刀具及工装夹具的使用")
                        {
                            if (lists.Rows[j]["FullName"].ToString() == "清洗" || lists.Rows[j]["FullName"].ToString() == "包装")
                            {
                                if (li.Rows.Count > 0)
                                {
                                    SHMl += "<td height='20' class='qkb' style='height:30.0pt' align='center'><span class='mz" + j + "" + i + "'>不适用</span></td>";
                                }
                                else
                                {
                                    SHMl += "<td height='20' class='qkb' style='height:30.0pt' align='center'><span class='mz" + j + "" + i + "'>不适用</span></td>";
                                }
                            }
                            else
                            {
                                if (li.Rows.Count > 0)
                                {
                                    SHMl += "<td height='20' class='qkb' style='height:30.0pt' align='center'><span class='mz" + j + "" + i + "'>" + li.Rows[0]["abstracts"].ToString() + "</span></td>";
                                }
                                else
                                {
                                    SHMl += "<td height='20' class='qkb' style='height:30.0pt' align='center'><span class='mz" + j + "" + i + "'></span></td>";
                                }
                            }
                        }
                        else
                        {
                            if (li.Rows.Count > 0)
                            {
                                SHMl += "<td height='20' class='qkb' style='height:30.0pt' align='center'><span class='mz" + j + "" + i + "'>" + li.Rows[0]["abstracts"].ToString() + "</span></td>";
                            }
                            else
                            {
                                SHMl += "<td height='20' class='qkb' style='height:30.0pt' align='center'><span class='mz" + j + "" + i + "'></span></td>";
                            }

                        }


                    }

                }

                SHMl += "</tr>";

            }
            return Content(new JsonMessage { Success = true, Code = list.Rows.Count.ToString(), Message = SHMl }.ToString());
        }

        public ActionResult D_Index()
        {
            return View();
        }
        public ActionResult SBMCTo(string num)
        {
            string htmls = "";
            for (int i = 1; i <= 12; i++)
            {
                htmls += " <td   height='15' class='xl66' style='height:15.0pt;background-color:cornflowerblue;color: black;'>" + i + "月</td>";
            }
            return Content(new JsonMessage { Success = true, Code = "12", Message = htmls }.ToString());
        }

        public ActionResult SBCZKCTo(string num, int coun, string Name, string JB)
        {
            //列
            string sql = string.Format(@"select distinct   edeptname,costcenter from [10.2.50.27].MYOA.[dbo].S_Department where adduserid is not  null and sortNum>100 and costcenter is not null  ");
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
            //行
            string SHMl = "";
            for (int i = 0; i < list.Rows.Count; i++)
            {

                SHMl += "<tr><td height='15'  class='qkb' style='height:15.0pt;background-color: cornflowerblue;color: black;' align='center'>" + list.Rows[i]["edeptname"].ToString() + "</td>";

                for (int j = 1; j <= 12; j++)
                {
                    string tnu = "";
                    if (j == 10 || j == 11 || j == 12)
                    {
                        tnu = j.ToString();
                    }
                    else
                    {
                        tnu = "0" + j.ToString();
                    }
                    string sqsl = string.Format(@"select isnull( SUM(CONVERT(decimal,su)),0) xs from (
select *,(select CostCenter from Base_User where RealName=B_SXRY) CostCenter from (
select DATENAME(MONTH,B_sqstatime) times,DATENAME(YEAR,B_sqstatime) year,c.B_SXRY,p_pxsc su from FileModule_pxjh a
left join FileModule_pxjhTo b on a.id=b.bid
left join FileModule_pxjhToo c on c.mainid=b.id  
) t 
) g where times='{0}'    and year=YEAR(GETDATE()) and CostCenter='{1}'
", tnu, list.Rows[i]["costcenter"].ToString());
                    DataTable li = DataFactory.Database().FindTableBySql(sqsl.ToString());
                    if (li.Rows[0]["xs"].ToString() != "0")
                    {
                        SHMl += "<td height='15' class='qkb' style='height:15.0pt' align='center'><span class='mz" + j + "" + i + "'>" + li.Rows[0]["xs"].ToString() + "H</span></td>";
                    }
                    else
                    {
                        SHMl += "<td height='15' class='qkb' style='height:15.0pt' align='center'><span class='mz" + j + "" + i + "'>--</span></td>";
                    }

                }

                SHMl += "</tr>";

            }
            SHMl += "<td height='30' style='height:30.0pt;background-color:yellow;color: black;' align='center'>TTL</td>";
            string sqlss = string.Format(@"select distinct   edeptname,costcenter from [10.2.50.27].MYOA.[dbo].S_Department where adduserid is not  null and sortNum>100 and costcenter is not null  ");
            DataTable lisst = DataFactory.Database().FindTableBySql(sqlss.ToString());

            for (int k = 1; k <= 12; k++)
            {
                string tnus = "";
                if (k == 10 || k == 11 || k == 12)
                {
                    tnus = k.ToString();
                }
                else
                {
                    tnus = "0" + k.ToString();
                }
                string sqsl = string.Format(@"select isnull( SUM(CONVERT(decimal,su)),0) xs from (
select *,(select CostCenter from Base_User where RealName=B_SXRY) CostCenter from (
select DATENAME(MONTH,B_sqstatime) times,DATENAME(YEAR,B_sqstatime) year,c.B_SXRY,p_pxsc su from FileModule_pxjh a
left join FileModule_pxjhTo b on a.id=b.bid
left join FileModule_pxjhToo c on c.mainid=b.id  
) t 
) g where times='{0}'    and year=YEAR(GETDATE())  and CostCenter in(select distinct   costcenter from [10.2.50.27].MYOA.[dbo].S_Department where adduserid is not  null and sortNum>100 and costcenter is not null ) ", tnus);
                DataTable liss = DataFactory.Database().FindTableBySql(sqsl.ToString());
                if (liss.Rows[0]["xs"].ToString() != "0")
                {
                    SHMl += "<td height='30' style='height:30.0pt;background-color:yellow;color: black;' align='center'><span class='zj" + k + "'>" + liss.Rows[0]["xs"].ToString() + "H</span></td>";
                }
                else
                {
                    SHMl += "<td height='30' style='height:30.0pt;background-color:yellow;color: black;' align='center'><span class='zj" + k + "'>--</span></td>";
                }

            }



            return Json(new { Code = list.Rows.Count.ToString(), Message = SHMl });
        }
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public ActionResult ShowAitm(string HTMl)
        {
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Kyle.Sun@herm-archer.com" }, null, null, null, "【TR】年度培训计划", "以下是年度培训计划表格,请查阅!<br/>" + HTMl);
            return Content(new JsonMessage { Success = true, Code = "1", Message = "发送成功！" }.ToString());
        }
        public ActionResult DHSFPageJsonNew(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                DataTable ListData = bll.SJSPMCData(keywords, ref jqgridparam);

                var JsonData = new
                {
                    total = jqgridparam.total,
                    page = jqgridparam.page,
                    records = jqgridparam.records,
                    //costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData,
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception)
            {
                return null;

            }

        }
        public ActionResult DJSFIndex()
        {
            return View();
        }
    }
}
