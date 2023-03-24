using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using LeaRun.Repository;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Common;
using LeaRun.DataAccess;
using System.Text;

using System.IO;

namespace LeaRun.WebApp.Areas.PPAP.Controllers
{
    /// <summary>
    /// PPAP_Main[PPAP_Main]控制器
    /// </summary>
    public class PPAP_MainController : PublicController<PPAP_Main>
    {
        public RepositoryFactory<PPAP_Content> folderfactory = new RepositoryFactory<PPAP_Content>();
        public RepositoryFactory<PPAP_Main> folderfactoryauto = new RepositoryFactory<PPAP_Main>();
        IDatabase database = DataFactory.Database();

        public ActionResult MIndex()
        {
            return View();
        }
        public ActionResult History()
        {
            return View();
        }
        public ActionResult MFrom()
        {
            return View();
        }
        public ActionResult MDelit()
        {
            return View();
        }
        #region 文件夹管理
        /// <summary>
        /// 加载文件夹目录
        /// </summary>
        /// <param name="FolderId">文件夹Id</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult TreeJson(string Fileid)
        {
            List<PPAP_Main> listauto = new List<PPAP_Main>();
            listauto = folderfactoryauto.Repository().FindList();
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            foreach (PPAP_Main item in listauto)
            {
                TreeJsonEntity tree = new TreeJsonEntity();
                bool hasChildren = false;
                tree.id = item.id;
                tree.text = item.EntrName;
                tree.value = item.id;
                if (item.id == "0")
                {
                    tree.isexpand = true;
                }
                else
                {
                    tree.isexpand = false;
                }
                tree.complete = true;
                tree.hasChildren = hasChildren;
                tree.parentId = "0";
                TreeList.Add(tree);
            }
            return Content(TreeList.ToJson());
        }
        /// <summary>
        /// 新建文件夹
        /// </summary>
        /// <param name="FolderId">文件夹主键</param>
        /// <returns></returns>
        [LoginAuthorize]
        public virtual ActionResult FolderForm()
        {
            return View();
        }
        public ActionResult SetFormTo(string KeyValue)
        {
            PPAP_Main entity = DataFactory.Database().FindEntityByWhere<PPAP_Main>(" and id='" + KeyValue + "'");
            return Content(entity.ToJson());
        }
        public ActionResult SetFormShowTo(string KeyValue)
        {
            PPAP_Edition entity = DataFactory.Database().FindEntityByWhere<PPAP_Edition>(" and mianid='" + KeyValue + "'");
            return Content(entity.ToJson());
        }
        /// <summary>
        /// 返回文件夹显示顺序号
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public virtual ActionResult FolderSortCode()
        {
            string strCode = BaseFactory.BaseHelper().GetSortCode<PM_tdgl_folder>("SortCode").ToString();
            return Content(strCode);
        }
        /// <summary>
        /// 文件夹表单赋值
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public virtual ActionResult FolderSetForm(string KeyValue)
        {
            PPAP_Main entity = DataFactory.Database().FindEntityByWhere<PPAP_Main>(" and id='" + KeyValue + "'");
            return Content(entity.ToJson());
        }
        #endregion

        #region 文件管理
        PPAP_MainBll bll = new PPAP_MainBll();
        public ActionResult GridListJson(string keywords, string mainid, JqGridParam jqgridparam)
        {
            try
            {
                string UserId = ManageProvider.Provider.Current().UserId;
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetList(keywords, mainid, ref jqgridparam);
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
            catch (Exception )
            {
                return null;
            }
        }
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

            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }
        public ActionResult SetSubForm(string KeyValue)
        {
            string strJson = "";
            string sql = string.Format(@" 
select * from PPAP_Content where mainid='{0}' ", KeyValue);
            DataTable lsg = DataFactory.Database().FindTableBySql(sql.ToString());
            if (lsg.Rows.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);

        }
        public ActionResult SubmitFormNew(PPAP_Main entity, List<PPAP_Content> sub, string KeyValue)
        {
            DbTransaction isOpenTrans = database.BeginTrans();
            PPAP_Main entity1 = DataFactory.Database().FindEntityByWhere<PPAP_Main>(" and id='" + KeyValue + "'");
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    entity.id = KeyValue;
                    IsOk = database.Update(entity);
                    database.Delete("PPAP_Content", "mainid", KeyValue, isOpenTrans);
                }
                else
                {
                    entity.Create();
                    IsOk = database.Insert(entity);
                }
                string subIdArray = "";
                if (sub != null)
                {
                    foreach (PPAP_Content sg in sub)
                    {
                        PPAP_Edition ed = new PPAP_Edition();
                        ed.ID= Guid.NewGuid().ToString();
                        sg.Create();
                        sg.id = Guid.NewGuid().ToString();
                        sg.mainid = entity.id;
                        ed.mianid = sg.id;
                        ed.VersionNumber = "1";
                        subIdArray += sg.id + ",";
                        database.Insert<PPAP_Edition>(ed, isOpenTrans);
                    }
                    database.Insert<PPAP_Content>(sub, isOpenTrans);
                }
                if (subIdArray != "")
                {
                    subIdArray = subIdArray.TrimEnd(',');
                }
                database.Commit();
                return Content(new JsonMessage { Success = true, Code = "1", Message = subIdArray }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        /// <summary>
        /// 发送邮件
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        public ActionResult EamilTo(string KeyValue)
        {
            string sql = string.Format(@"select EntrName,Number,Name,Reason,first,second,third,a.id from PPAP_Content a
left join PPAP_Main b on b.Id=a.mainid  where mainid='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    RWYQ3(dt.Rows[i]["EntrName"].ToString(), dt.Rows[i]["Number"].ToString(),
                    dt.Rows[i]["Name"].ToString(), dt.Rows[i]["Reason"].ToString(), dt.Rows[i]["first"].ToString(),
                    dt.Rows[i]["second"].ToString(), dt.Rows[i]["third"].ToString(), dt.Rows[i]["id"].ToString());
                }
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = "发送成功！" }.ToString());
        }
        #region 一级审批人员

        /// <summary>
        /// 第一步邮件
        /// </summary>
        /// <param name="EntrName"></param>
        /// <param name="Number"></param>
        /// <param name="Name"></param>
        /// <param name="Reason"></param>
        /// <param name="first"></param>
        /// <param name="second"></param>
        /// <param name="third"></param>
        /// <param name="id"></param>
        public void RWYQ3(string EntrName, string Number, string Name, string Reason, string first, string second, string third, string id)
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

            sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
            sb.Append("<th style='" + thStyle + "'>项目名</th>");
            sb.Append("<th style='" + thStyle + "'>编号</th>");
            sb.Append("<th style='" + thStyle + "'>名称</th>");
            sb.Append("<th style='" + thStyle + "'>原因</th>");
            sb.Append("<th style='" + thStyle + "'>审批</th>");
            sb.Append("</tr>");


            sb.Append("<tr>");
            sb.Append("<td style='" + tdStyle + "'>" + EntrName + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + Number + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + Name + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + Reason + "</td>");
            sb.AppendFormat(@"<td style='" + tdStyle + "'><a href='http://localhost:3552/PPAP/PPAP_Main/BinData?KeyValue=" + id + "&num=" + "1" +
                "&EntrName=" + EntrName + "&Number=" + Number + "&Name=" + Name + "&Reason=" + Reason + "&first=" + first + "&second=" + second + "&third=" + third + "'>同意</a> &nbsp;&nbsp;<a href='http://localhost:3552/PPAP/PPAP_Main/BinData?KeyValue=" + id + "&num=" + "2" +
                 "&EntrName=" + EntrName + "&Number=" + Number + "&Name=" + Name + "&Reason=" + Reason + "&first=" + first + "&second=" + second + "&third=" + third + "'>不同意</a></td>");
            sb.Append("</tr>");
            sb.Append("</table>");

            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Kyle.Sun@herm-archer.com" }, null, null, null, "PPAP【审批】：" + Number + "【待办】", "您有一份任务PPAP请需要确认。<br/>" + sb.ToString() + "<br/>");
            //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Kyle.Sun@herm-archer.com" }, null, null, null, "任务追踪：" + dt.Rows[0]["X_Name"].ToString() + "【待办】", "您有一份任务延时申请需要确认。<br/>" + sb.ToString() + "<br/>");


        }

        public ActionResult BinData(string KeyValue, string num, string EntrName, string Number, string Name, string Reason, string first, string second, string third)
        {
            string Isok = "";
            if (num == "1")
            {
                Isok = "同意";
                RWYQto(EntrName, Number, Name, Reason, first, second, third, KeyValue);
            }
            if (num == "2")
            {
                Isok = "不同意";
            }
            string sql = string.Format(@"update PPAP_Content set Onesp='{0}' where id='{1}'", Isok, KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());

            return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功！" }.ToString());
        } 
        #endregion
        #region 二级审批人员
        /// <summary>
        /// 第二步同意
        /// </summary>
        /// <param name="EntrName"></param>
        /// <param name="Number"></param>
        /// <param name="Name"></param>
        /// <param name="Reason"></param>
        /// <param name="first"></param>
        /// <param name="second"></param>
        /// <param name="third"></param>
        /// <param name="id"></param>
        public void RWYQto(string EntrName, string Number, string Name, string Reason, string first, string second, string third, string id)
        {
            #region 内容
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

            sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
            sb.Append("<th style='" + thStyle + "'>项目名</th>");
            sb.Append("<th style='" + thStyle + "'>编号</th>");
            sb.Append("<th style='" + thStyle + "'>名称</th>");
            sb.Append("<th style='" + thStyle + "'>原因</th>");
            sb.Append("<th style='" + thStyle + "'>审批</th>");
            sb.Append("</tr>");


            sb.Append("<tr>");
            sb.Append("<td style='" + tdStyle + "'>" + EntrName + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + Number + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + Name + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + Reason + "</td>");
            sb.AppendFormat(@"<td style='" + tdStyle + "'><a href='http://localhost:3552/PPAP/PPAP_Main/BinDataTo?KeyValue=" + id + "&num=" + "1" +
                "&EntrName=" + EntrName + "&Number=" + Number + "&Name=" + Name + "&Reason=" + Reason + "&first=" + first + "&second=" + second + "&third=" + third + "'>同意</a> &nbsp;&nbsp;<a href='http://localhost:3552/PPAP/PPAP_Main/BinDataTo?KeyValue=" + id + "&num=" + "2" +
                 "&EntrName=" + EntrName + "&Number=" + Number + "&Name=" + Name + "&Reason=" + Reason + "&first=" + first + "&second=" + second + "&third=" + third + "'>不同意</a></td>");
            sb.Append("</tr>");
            sb.Append("</table>");
            #endregion

            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Kyle.Sun@herm-archer.com" }, null, null, null, "PPAP【审批】：" + Number + "【待办】", "您有一份任务PPAP请需要确认。<br/>" + sb.ToString() + "<br/>");
            //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Kyle.Sun@herm-archer.com" }, null, null, null, "任务追踪：" + dt.Rows[0]["X_Name"].ToString() + "【待办】", "您有一份任务延时申请需要确认。<br/>" + sb.ToString() + "<br/>");


        }
        public ActionResult BinDataTo(string KeyValue, string num, string EntrName, string Number, string Name, string Reason, string first, string second, string third)
        {
            string Isok = "";
            if (num == "1")
            {
                Isok = "同意";
                RWYQtoto(EntrName, Number, Name, Reason, first, second, third, KeyValue);
            }
            if (num == "2")
            {
                Isok = "不同意";
            }
            string sql = string.Format(@"update PPAP_Content set Twosp='{0}' where id='{1}'", Isok, KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());

            return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功！" }.ToString());
        } 
        #endregion
        #region 三级审批人员
        /// <summary>
        /// 第三步
        /// </summary>
        /// <param name="EntrName"></param>
        /// <param name="Number"></param>
        /// <param name="Name"></param>
        /// <param name="Reason"></param>
        /// <param name="first"></param>
        /// <param name="second"></param>
        /// <param name="third"></param>
        /// <param name="id"></param>
        public void RWYQtoto(string EntrName, string Number, string Name, string Reason, string first, string second, string third, string id)
        {
            #region 内容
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

            sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
            sb.Append("<th style='" + thStyle + "'>项目名</th>");
            sb.Append("<th style='" + thStyle + "'>编号</th>");
            sb.Append("<th style='" + thStyle + "'>名称</th>");
            sb.Append("<th style='" + thStyle + "'>原因</th>");
            sb.Append("<th style='" + thStyle + "'>审批</th>");
            sb.Append("</tr>");


            sb.Append("<tr>");
            sb.Append("<td style='" + tdStyle + "'>" + EntrName + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + Number + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + Name + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + Reason + "</td>");
            sb.AppendFormat(@"<td style='" + tdStyle + "'><a href='http://localhost:3552/PPAP/PPAP_Main/BinDataToto?KeyValue=" + id + "&num=" + "1" +
                "&EntrName=" + EntrName + "&Number=" + Number + "&Name=" + Name + "&Reason=" + Reason + "&first=" + first + "&second=" + second + "&third=" + third + "'>同意</a> &nbsp;&nbsp;<a href='http://localhost:3552/PPAP/PPAP_Main/BinDataToto?KeyValue=" + id + "&num=" + "2" +
                 "&EntrName=" + EntrName + "&Number=" + Number + "&Name=" + Name + "&Reason=" + Reason + "&first=" + first + "&second=" + second + "&third=" + third + "'>不同意</a></td>");
            sb.Append("</tr>");
            sb.Append("</table>");
            #endregion

            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Kyle.Sun@herm-archer.com" }, null, null, null, "PPAP【审批】：" + Number + "【待办】", "您有一份任务PPAP请需要确认。<br/>" + sb.ToString() + "<br/>");
            //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Kyle.Sun@herm-archer.com" }, null, null, null, "任务追踪：" + dt.Rows[0]["X_Name"].ToString() + "【待办】", "您有一份任务延时申请需要确认。<br/>" + sb.ToString() + "<br/>");


        }
        public ActionResult BinDataToto(string KeyValue, string num, string EntrName, string Number, string Name, string Reason, string first, string second, string third)
        {
            string Isok = "";
            if (num == "1")
            {
                Isok = "同意";
            }
            if (num == "2")
            {
                Isok = "不同意";
            }
            string sql = string.Format(@"update PPAP_Content set Threesp='{0}' where id='{1}'", Isok, KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());

            return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功！" }.ToString());
        }
        #endregion
        #endregion


        /// <summary>
        /// 版本变更
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public virtual ActionResult Version()
        {
            return View();
        }

        public ActionResult SubmitFormNewTo(PPAP_Edition entity, string KeyValue)
        {
            DbTransaction isOpenTrans = database.BeginTrans();
            PPAP_Edition entity1 = DataFactory.Database().FindEntityByWhere<PPAP_Edition>(" and id='" + KeyValue + "'");
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(entity1.ID))
                {
                    entity.ID = KeyValue;
                    IsOk = database.Update(entity);
                  
                }
                else
                {
                    entity.Create();
                    entity.mianid = KeyValue;
                    entity.ModifyUserName = ManageProvider.Provider.Current().UserName;
                    entity.ModifyDate = Convert.ToDateTime( DateTime.Now.ToString("yyyy-MM-dd"));
                    IsOk = database.Insert(entity);
                }
                string subIdArray = "";
               
                if (subIdArray != "")
                {
                    subIdArray = subIdArray.TrimEnd(',');
                }
                database.Commit();
                return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功！" }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }


        public ActionResult GridListJsonTwo(string KeyValue)
        {
            string sql = string.Format(@"select Number,Name,Reason,first,second,third,VersionNumber,VersionDescription,a.CreateDate,a.CreateUserName from PPAP_Edition  a 
left join PPAP_Content b on a.mianid=b.id where 1=1 and a.mianid='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
                return Content(dt.ToJson());
            
           
        }
    }
}