

using LeaRun.Business;
using LeaRun.Business.HSE;
using LeaRun.DataAccess;
using LeaRun.Entity.HSE;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Diagnostics;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.HSE.Controllers
{
    public class TaskController : PublicController<TaskTracking>
    {
        //
        // GET: /HSE/HACT/
        TaskTrackingBll offbll = new TaskTrackingBll();
        IDatabase database = DataFactory.Database();
        public ActionResult T_Index()
        {
            return View();
        }

        public ActionResult GridPageJsonNew(string keywords, string Year, string playear, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = offbll.OfficeOrdData(keywords, Year, playear, ref jqgridparam);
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
        public ActionResult T_From()
        {
            return View();
        }
        public ActionResult T_Deist()
        {
            return View();
        }
        public ActionResult SetSubForm(string KeyValue)
        {
            string strJson = "";
            string sql = string.Format(@" select  a.id as bid,row_number() over(order by X_Name)  AS id,S_KH,S_RWFL,S_RWNR, REPLACE( S_FZR,',','') as S_FZR,S_WCRQ,S_Time,S_GQ,S_XZR,S_BHH,S_CBZX,
		(select top 1 SK_State from Task_Time where mianid=b.Id order by J_Time desc) as SK_State from TaskTracking a 
left join Task_to b on a.Id =b.mianid where b.mianid='{0}' ", KeyValue);
            DataTable lsg = DataFactory.Database().FindTableBySql(sql.ToString());
            if (lsg.Rows.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);

        }
        public ActionResult SetSubForm1(string KeyValue)
        {
            string strJson = "";
            string sql = string.Format(@"select top 1 S_RWFL,S_RWNR,S_FZR,S_WCRQ,X_Time,S_State from Task_to b
left join task_time c on b.Id=c.mianid where b.id='{0}'
order by J_Time desc", KeyValue);
            DataTable lsg = DataFactory.Database().FindTableBySql(sql.ToString());
            if (lsg.Rows.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);

        }
        [LoginAuthorize]
        [ValidateInput(false)]
        public ActionResult SubmitFormNew(TaskTracking entity, List<Task_to> sub, string KeyValue)
        {
            DbTransaction isOpenTrans = database.BeginTrans();
            string username = ManageProvider.Provider.Current().UserName;
            string[] name = entity.X_XMFZR.Split(',');
            TaskTracking entity1 = DataFactory.Database().FindEntityByWhere<TaskTracking>(" and id='" + KeyValue + "'");

            for (int i = 0; i < name.Length - 1; i++)
            {
                if (name[i] == username)
                {
                    entity.X_FZRSH = "同意";
                }
            }
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                TaskTracking Oldentity = null;
                if (!string.IsNullOrEmpty(KeyValue))
                {

                    if (entity1.X_CEOSH=="同意")
                    {
                        return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + "该项目已审核通过、禁止修改" }.ToString());
                    }
                    
                    if (entity1.X_XMFZR==entity.X_XMFZR)
                    {
                        
                    }
                    else
                    {
                        string xrw =entity.X_RWBB;
                        double rwbb =Convert.ToDouble( xrw) + 1;
                        entity.X_RWBB = rwbb.ToString();
                    }
                    entity.Id = KeyValue;
                    IsOk = database.Update(entity);
                    database.Delete("Task_to", "mianid", KeyValue, isOpenTrans);
                }
                else
                {
                    entity.Create();
                    entity.X_FZRSH = "待审核";
                    entity.X_CEOSH = "待审核";
                    entity.X_Time = DateTime.Now.ToString("yyyy-MM-dd");
                    IsOk = database.Insert(entity);
                }

                if (sub != null)
                {
                    foreach (Task_to sg in sub)
                    {
                        sg.Create();
                        sg.mianid = entity.Id;
                        sg.Id = Guid.NewGuid().ToString();
                        sg.did = sg.Id;
                        if (sg.S_State != ""||sg.S_State!=null)
                        {

                        }
                        else
                        {
                            sg.S_State = "未完成";
                        }
                    }

                    database.Insert<Task_to>(sub, isOpenTrans);
                }

                database.Commit();
                this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                if (string.IsNullOrEmpty(KeyValue))
                {
                    if (entity.X_FZRSH == "待审核")
                    {
                        RWYQ1(entity.Id); 
                    }
                    if (entity.X_FZRSH == "同意")
                    {
                        RWYQ(entity.Id, "同意");
                    }
                }
                return Content(new JsonMessage { Success = true, Code = "1", Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult OffDelete(string KeyValue)
        {
            string Message = "删除失败!";
            try
            {
                string Codenum = "0";
                StringBuilder sb = new StringBuilder();
                StringBuilder ssb = new StringBuilder();
                sb.AppendFormat(@"delete from TaskTracking where id = '{0}'", KeyValue);
                ssb.AppendFormat(@"delete from Task_to where mianid = '{0}'", KeyValue);
                int succesdate = DataFactory.Database().ExecuteBySql(sb);
                DataFactory.Database().ExecuteBySql(ssb);
                if (succesdate > 0)
                {
                    Codenum = "1";
                    Message = "删除成功!";
                }
                return Content(new JsonMessage { Success = true, Code = Codenum, Message = Message }.ToString());
            }
            catch (Exception ex)
            {

                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }
        public ActionResult T_Splay()
        {
            return View();
        }
        public ActionResult T_ZGcl()
        {
            return View();
        }
        public ActionResult T_CEOcl()
        {
            return View();
        }
        public ActionResult upFZR(string KeyValue, string context, string num,string arrt,string arro)
        {
            string[] str = arrt.Split(',');
            string[] str1 = arro.Split(',');
            string YCD = "同意";
            for (int i = 0; i < str1.Length-1; i++)
            {
                string sqsl = string.Format("update Task_to set S_Isok='{0}' where id='{1}'", str[i], str1[i]);
                DataFactory.Database().FindTableBySql(sqsl.ToString());
                if (str[i]=="0")
                {
                    YCD = "不同意";
                }
            }
            
          
           
            if (YCD == "同意")
            {
                RWYQ(KeyValue,YCD);
            }
            if (YCD=="不同意")
            {
                RWYQ(KeyValue,YCD);
            }
            string sql = string.Format("update TaskTracking set X_FZRtext='{1}',X_FZRSH='{2}' where Id='{0}'", KeyValue, context, YCD);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功！" }.ToJson());
        }
        public ActionResult upCEO(string KeyValue, string context, string num, string arrt, string arro)
        {
            string[] str = arrt.Split(',');
            string[] str1 = arro.Split(',');
            string YCD = "同意";
            for (int i = 0; i < str1.Length - 1; i++)
            {
                string sqsl = string.Format("update Task_to set S_CEok='{0}' where id='{1}'", str[i], str1[i]);
                DataFactory.Database().FindTableBySql(sqsl.ToString());
                if (str[i]=="0")
                {
                    YCD = "不同意";
                }
            }
            
            string sql = string.Format("update TaskTracking set X_CEOtext='{1}',X_CEOSH='{2}' where Id='{0}'", KeyValue, context, YCD);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            RWYQ4(KeyValue);
            return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功！" }.ToString());
        }
        #region 测试代码

        //        public ActionResult updateSHNew(string KeyValue, string time, string state, string context)
        //        {
        //            string gridtableStyle = @"font-family: verdana,arial,sans-serif;
        //                          font-size:15px;
        //                          color:#333333;
        //                          border-width: 1px;
        //                          border-color: #666666;
        //                          border-collapse: collapse;";
        //            string thStyle = @"border-width: 1px;
        //                        padding: 8px;
        //                        border-style: solid;
        //                        border-color: #666666;
        //                        background-color: #97CBFF;";
        //            string tdStyle = @"border-width: 1px;
        //                        padding: 8px;
        //                        border-style: solid;
        //                        border-color: #666666;
        //                        background-color: #ffffff;";
        //            string sql = string.Format(@"  			  select * from (
        //select distinct b.id as bid,row_number() over(order by X_Name)  AS id,did,mianid,S_GQ,S_Context,X_Name,S_KH,S_Time,S_RWFL,S_State,S_RWNR,REPLACE( S_FZR,',','') as S_FZR,S_WCRQ,S_XZR,S_YCWCR,isnull( S_Count,0)as S_Count,X_FZRSH,X_CEOSH,X_XMFZR from TaskTracking a 
        //left join Task_to b on a.Id =b.mianid ) a where  X_FZRSH='同意' and X_CEOSH='同意'  and bid='{0}' order by S_WCRQ  ", KeyValue);
        //            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
        //            if (dt.Rows.Count > 0)
        //            {
        //                for (var i = 0; i < dt.Rows.Count; i++)
        //                {
        //                    StringBuilder sb = new StringBuilder();
        //                    sb.Append("<table  style=\"" + gridtableStyle + "\">");
        //                    sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
        //                    sb.Append("<th style='" + thStyle + "'>序号</th>");
        //                    sb.Append("<th style='" + thStyle + "'>状态</th>");
        //                    sb.Append("<th style='" + thStyle + "'>任务分类</th>");
        //                    sb.Append("<th style='" + thStyle + "'>完成内容</th>");
        //                    sb.Append("<th style='" + thStyle + "'>负责人</th>");
        //                    sb.Append("<th style='" + thStyle + "'>原完成日期</th>");
        //                    sb.Append("<th style='" + thStyle + "'>修改后完成日期</th>");
        //                    sb.Append("<th style='" + thStyle + "'>是否同意修改</th>");
        //                    sb.Append("</tr>");
        //                    sb.Append("</tr>");
        //                    int count = Convert.ToInt32(dt.Rows[i]["S_Count"]) + 1;
        //                    int wtr = Convert.ToInt32(i) + 1;
        //                    sb.Append("<tr>");
        //                    sb.Append("<td style='" + tdStyle + "'>1</td>");
        //                    sb.Append("<td style='" + tdStyle + "Color:red;'>已开始</td>");
        //                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_RWFL"].ToString() + "</td>");
        //                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_RWNR"].ToString() + "</td>");
        //                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_FZR"].ToString() + "</td>");
        //                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_WCRQ"].ToString() + "</td>");
        //                    sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(time).ToShortDateString() + "</td>");
        //                    sb.Append("<td style='" + tdStyle + "'><a href='http://localhost:3552/HSE/Task/updateSH?KeyValue=" + dt.Rows[i]["bid"].ToString() + "&Time= " + time + " &state=" + state + "&context= " + context + "'>同意</a></br><a href='http://localhost:3552/HSE/Task/updateSHNO?KeyValue=" + dt.Rows[i]["bid"].ToString() + " &Time= "+ time+ " &state="+ state+ "&context= "+context+"'>不同意</a></td>");
        //                    sb.Append("</tr>");
        //                    sb.Append("</table>");
        //                    string[] fzr = dt.Rows[i]["X_XMFZR"].ToString().TrimEnd(',').Split(',');
        //                    List<string> list = new List<string>();
        //                    if (fzr.Length > 1)
        //                    {
        //                        for (int j = 0; j < fzr.Length; j++)
        //                        {
        //                            string tsql = string.Format(@"select Email from Base_User where RealName like '%{0}%' or Account like '%{0}%' and state in (1,2)", fzr[j]);
        //                            DataTable ist = DataFactory.Database().FindTableBySql(tsql.ToString());
        //                            if (ist.Rows[0]["Email"].ToString() == "N/A")
        //                            {
        //                                list.Add("Kyle.Sun@herm-archer.com");
        //                            }
        //                            else
        //                            {
        //                                list.Add(ist.Rows[0]["Email"].ToString());
        //                            }
        //                        }
        //                    }
        //                    else
        //                    {
        //                        string tsql = string.Format(@"select Email from Base_User where RealName like '%{0}%' or Account like '%{0}%' and state in (1,2)", fzr[0]);
        //                        DataTable ist = DataFactory.Database().FindTableBySql(tsql.ToString());
        //                        if (ist.Rows[0]["Email"].ToString() == "N/A")
        //                        {
        //                            list.Add("Kyle.Sun@herm-archer.com");
        //                        }
        //                        else
        //                        {
        //                            list.Add(ist.Rows[0]["Email"].ToString());
        //                        }

        //                    }
        //                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(list, null, new List<string> { "kyle.sun@herm-archer.com"}, null, "【天眼】任务追踪到期提醒【紧急】", sb.ToString());
        //                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "【天眼】任务追踪到期提醒【紧急】", sb.ToString());
        //                }
        //            }
        //            return Content(new JsonMessage { Success = true, Code = "1", Message = "已提交审核！" }.ToString());
        //        } 
        #endregion
        public ActionResult updateSHNO(string KeyValue, string time, string state, string context)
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
            string sql = string.Format(@"  			  select * from (
select distinct b.id as bid,row_number() over(order by X_Name)  AS id,did,mianid,S_GQ,S_Context,X_Name,S_KH,S_Time,S_RWFL,S_State,S_RWNR,REPLACE( S_FZR,',','') as S_FZR,S_WCRQ,S_XZR,S_YCWCR,isnull( S_Count,0)as S_Count,X_FZRSH,X_CEOSH,X_XMFZR from TaskTracking a 
left join Task_to b on a.Id =b.mianid ) a where  X_FZRSH='同意' and X_CEOSH='同意'  and bid='{0}' order by S_WCRQ  ", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            if (dt.Rows.Count > 0)
            {
                for (var i = 0; i < dt.Rows.Count; i++)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.Append("<table  style=\"" + gridtableStyle + "\">");
                    sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
                    sb.Append("<th style='" + thStyle + "'>序号</th>");
                    sb.Append("<th style='" + thStyle + "'>状态</th>");
                    sb.Append("<th style='" + thStyle + "'>任务分类</th>");
                    sb.Append("<th style='" + thStyle + "'>完成内容</th>");
                    sb.Append("<th style='" + thStyle + "'>负责人</th>");
                    sb.Append("<th style='" + thStyle + "'>完成日期</th>");
                    sb.Append("<th style='" + thStyle + "'>修改</th>");
                    sb.Append("</tr>");
                    sb.Append("</tr>");
                    int count = Convert.ToInt32(dt.Rows[i]["S_Count"]) + 1;
                    int wtr = Convert.ToInt32(i) + 1;
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>1</td>");
                    sb.Append("<td style='" + tdStyle + "Color:red;'>已开始</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_RWFL"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_RWNR"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_FZR"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_WCRQ"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'><lable>不同意修改</lable></td>");
                    sb.Append("</tr>");
                    sb.Append("</table>");
                    List<string> list = new List<string>();
                    string[] fzrList = dt.Rows[i]["S_FZR"].ToString().Split(',');
                    if (fzrList.Length > 1)
                    {
                        for (int j = 0; j < fzrList.Length; j++)
                        {
                            string tsql = string.Format(@"select Email from Base_User where RealName like '%{0}%' or Account like '%{0}%'", fzrList[j]);
                            DataTable ist = DataFactory.Database().FindTableBySql(tsql.ToString());
                            list.Add(ist.Rows[0]["Email"].ToString());
                        }
                    }
                    else
                    {
                        string tsql = string.Format(@"select Email from Base_User where RealName like '%{0}%' or Account like '%{0}%'", fzrList[0]);
                        DataTable ist = DataFactory.Database().FindTableBySql(tsql.ToString());
                        list.Add(ist.Rows[0]["Email"].ToString());
                    }
                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "【天眼】任务追踪到期提醒【紧急】", sb.ToString());
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(list, null, null, null, "【天眼】任务追踪到期提醒【紧急】", sb.ToString());
                }
            }
                    return Content(new JsonMessage { Success = true, Code = "1", Message = "修改成功！" }.ToString());
        }
        public ActionResult updateSH(string KeyValue, string time, string state, string context)
        {
            string id = Guid.NewGuid().ToString();
            string sql = string.Format(@" update Task_to set S_WCRQ='{0}',S_State='{2}' where id='{1}'", time, KeyValue,state);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            RWYQ3(KeyValue, time,context, "1");
            return Content(new JsonMessage { Success = true, Code = "1", Message = "修改成功！" }.ToString());
        }
        public ActionResult updateSHE(string KeyValue, string time, string state, string context,string play)
        {
            RWYQ3(KeyValue,time,context, "1");
            return Content(new JsonMessage { Success = true, Code = "1", Message = "修改成功！" }.ToString());
        }
        public void RWYQ1(string id)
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
            string sql = string.Format(@"  select  a.X_Name, a.id as bid,row_number() over(order by X_Name)  AS id,S_RWFL,S_RWNR, REPLACE( S_FZR,',','') as S_FZR,S_WCRQ,S_Time,S_Isok,REPLACE( a.X_XMFZR,',','')as X_XMFZR from TaskTracking a 
               left join Task_to b on a.Id =b.mianid  where 1=1 and a.Id='{0}'", id);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            StringBuilder sb = new StringBuilder();
            sb.Append("<table  style=\"" + gridtableStyle + "\">");
            if (dt.Rows.Count > 0)
            {
                sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
                sb.Append("<th style='" + thStyle + "'>序号</th>");
                sb.Append("<th style='" + thStyle + "'>任务分类</th>");
                sb.Append("<th style='" + thStyle + "'>完成内容</th>");
                sb.Append("<th style='" + thStyle + "'>负责人</th>");
                sb.Append("<th style='" + thStyle + "'>计划完成日期</th>");
                sb.Append("<th style='" + thStyle + "'>状态</th>");
                sb.Append("</tr>");


                sb.Append("</tr>");
                List<string> list = new List<string>();
                for (var i = 0; i < dt.Rows.Count; i++)
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["id"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_RWFL"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_RWNR"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_FZR"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_WCRQ"].ToString() + "</td>");
                     sb.Append("<td style='" + tdStyle + "'>待审批</td>");

                    sb.Append("</tr>");
                }
                sb.Append("</table>");
                string[] dEamil = dt.Rows[0]["X_XMFZR"].ToString().Split(',');
                //string[] FEamil = dt.Rows[0]["S_FZR"].ToString().Split(',');
                if (dEamil.Length>1)
                {
                    for (int i = 0; i < dEamil.Length-1; i++)
                    {
                        string dtna = string.Format(@"select Email from Base_User where RealName like '%{0}%' or Account like '%{0}%'", dEamil[i]);
                        DataTable dts = DataFactory.Database().FindTableBySql(dtna);
                        list.Add(dts.Rows[i]["Email"].ToString());
                    }
                }
                else
                {
                    string dtna = string.Format(@"select Email from Base_User where RealName like '%{0}%' or Account like '%{0}%'", dEamil[0]);
                    DataTable dts = DataFactory.Database().FindTableBySql(dtna);
                    list.Add(dts.Rows[0]["Email"].ToString());
                }
                  
                    
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(list, null, new List<string> { "kyle.sun@herm-archer.com", "Kyle.Sun@herm-archer.com" }, null, "任务追踪：" + dt.Rows[0]["X_Name"].ToString() + "【待办】", "您有一份任务申请需要确认。<br/><a href='http://localhost:8083/HSE/Task/T_ZGcl?KeyValue=" + id + "'>点击此处处理</a><br/>" + sb.ToString() + "");
                //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Kyle.Sun@herm-archer.com" }, null, null, null, "任务追踪：" + dt.Rows[0]["X_Name"].ToString() + "【待办】", "您有一份任务申请需要确认。<br/><a href='http://localhost:8083/HSE/Task/T_ZGcl?KeyValue=" + id + "'>点击此处处理</a><br/>" + sb.ToString() + "");
            }

        }

        public void RWYQtrNew(string Id)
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
            string sql = string.Format(@"  			  select * from (
select distinct b.id as bid,row_number() over(order by X_Name)  AS id,did,mianid,S_GQ,S_Context,X_Name,S_KH,S_Time,S_RWFL,S_State,S_RWNR,REPLACE( S_FZR,',','') as S_FZR,S_WCRQ,S_XZR,S_YCWCR,isnull( S_Count,0)as S_Count,X_FZRSH,X_CEOSH from TaskTracking a 
left join Task_to b on a.Id =b.mianid ) a where  X_FZRSH='同意' and X_CEOSH='同意'  and S_State!='完成'and bid='{0}' order by S_WCRQ  ", Id);

            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());


            if (dt.Rows.Count > 0)
            {

                for (var i = 0; i < dt.Rows.Count; i++)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.Append("<table  style=\"" + gridtableStyle + "\">");
                    sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
                    sb.Append("<th style='" + thStyle + "'>序号</th>");
                    sb.Append("<th style='" + thStyle + "'>状态</th>");
                    sb.Append("<th style='" + thStyle + "'>任务分类</th>");
                    sb.Append("<th style='" + thStyle + "'>完成内容</th>");
                    sb.Append("<th style='" + thStyle + "'>负责人</th>");
                    sb.Append("<th style='" + thStyle + "'>完成日期</th>");
                    sb.Append("<th style='" + thStyle + "'>操作</th>");
                    sb.Append("</tr>");
                    sb.Append("</tr>");
                    int count = Convert.ToInt32(dt.Rows[i]["S_Count"]) + 1;
                    int wtr = Convert.ToInt32(i) + 1;
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>1</td>");
                    sb.Append("<td style='" + tdStyle + "Color:red;'>已开始</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_RWFL"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_RWNR"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_FZR"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_WCRQ"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/HSE/Task/UpdateWCNew?KeyValue=" + dt.Rows[i]["bid"].ToString() + "'>完成</a></br><a href='http://localhost:8083/HSE/Task/T_Splay?KeyValue=" + dt.Rows[i]["bid"].ToString() + "'>修改</a></td>");
                    sb.Append("</tr>");
                    sb.Append("</table>");
                    List<string> list = new List<string>();
                    string[] fzrNew = dt.Rows[i]["S_FZR"].ToString().Split(',');
                    if (fzrNew.Length > 1)
                    {
                        for (int j = 0; j < fzrNew.Length; j++)
                        {
                            string tsql = string.Format(@"select Email from Base_User where RealName like '%{0}%' or Account like '%{0}%'", fzrNew[j]);
                            DataTable ist = DataFactory.Database().FindTableBySql(tsql.ToString());
                            list.Add(ist.Rows[0]["Email"].ToString());
                        }
                    }
                    else
                    {
                        string tsql = string.Format(@"select Email from Base_User where RealName like '%{0}%' or Account like '%{0}%'", fzrNew[0]);
                        DataTable ist = DataFactory.Database().FindTableBySql(tsql.ToString());
                        list.Add(ist.Rows[0]["Email"].ToString());
                    }

                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(list, null, new List<string> { "Kyle.Sun@herm-archer.com", "kyle.sun@herm-archer.com" }, null, "【天眼】任务追踪到期提醒【紧急】", sb.ToString());
                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "【天眼】任务追踪到期提醒【紧急】", sb.ToString());

                }
            }

        }
        public ActionResult ZGPass(string KeyValue)
        {
            string strJson = "";
            string sql = string.Format(@"select row_number() over(order by id)  AS id,Id as bid,S_RWFL,S_RWNR,S_FZR,S_WCRQ from Task_to  where 1=1 and mianid='{0}'", KeyValue);
            DataTable lsg = DataFactory.Database().FindTableBySql(sql.ToString());
            if (lsg.Rows.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);

        }
        public void RWYQ(string id,string CTZ)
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
            string sql = string.Format(@"select  a.X_Name, a.id as bid,row_number() over(order by X_Name)  AS id,S_RWFL,S_RWNR, REPLACE( S_FZR,',','') as S_FZR,S_WCRQ,S_Time,S_Isok,REPLACE( a.X_XMFZR,',','') as X_XMFZR from TaskTracking a 
               left join Task_to b on a.Id =b.mianid  where 1=1 and a.Id='{0}'", id);
            IList<string> attachments = new List<string>();
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string prit = string.Format(@"select REPLACE( FilePath,'~/','') as FilePath from Base_CommonAccessory  where CommonId='{0}'", id);
            DataTable ttc = DataFactory.Database().FindTableBySql(prit.ToString());
            if (CTZ == "不同意")
            {
                if (dt.Rows.Count>0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        string dtna = string.Format(@"select Email from Base_User where RealName like '%{0}%' or Account like '%{0}%'", dt.Rows[0]["S_FZR"].ToString());
                        DataTable dts = DataFactory.Database().FindTableBySql(dtna);
                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { dts.Rows[0]["Email"].ToString() }, null, new List<string> { "kyle.sun@herm-archer.com", "Kyle.Sun@herm-archer.com" }, attachments, "任务追踪：" + dt.Rows[0]["X_Name"].ToString() + "【待办】", "您有一份任务申请被项目负责人驳回。<br/>请至协同查看:    http://localhost:8083//Home/OAAccordionIndex?id=MgYY");
                    }
                }   
            }
            else
            {
                if (ttc.Rows.Count > 0)
                {
                    attachments.Add(basePath + ttc.Rows[0]["FilePath"].ToString());
                }
                
                StringBuilder sb = new StringBuilder();
                sb.Append("<table  style=\"" + gridtableStyle + "\">");
                if (dt.Rows.Count > 0)
                {
                    sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
                    sb.Append("<th style='" + thStyle + "'>序号</th>");
                    sb.Append("<th style='" + thStyle + "'>任务分类</th>");
                    sb.Append("<th style='" + thStyle + "'>完成内容</th>");
                    sb.Append("<th style='" + thStyle + "'>负责人</th>");
                    sb.Append("<th style='" + thStyle + "'>计划完成日期</th>");
                    sb.Append("<th style='" + thStyle + "'>状态</th>");
                    sb.Append("</tr>");


                    sb.Append("</tr>");
                    for (var i = 0; i < dt.Rows.Count; i++)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["id"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_RWFL"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_RWNR"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_FZR"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_WCRQ"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>待审批</td>");
                        sb.Append("</tr>");
                    }
                    sb.Append("</table>");
                    string dtna = string.Format(@"select Email from Base_User where RealName like '%{0}%'  or Account like '%{0}%' ", dt.Rows[0]["X_XMFZR"].ToString());
                    DataTable dts = DataFactory.Database().FindTableBySql(dtna);
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Peter.Tang@herm-archer.com" }, null, new List<string> { "kyle.sun@herm-archer.com", "Kyle.Sun@herm-archer.com" }, attachments, "任务追踪：" + dt.Rows[0]["X_Name"].ToString() + "【待办】", "您有一份任务申请需要确认。<br/><a href='http://localhost:8083/HSE/Task/T_CEOcl?KeyValue=" + id + "'>点击此处处理</a><br/>" + sb.ToString() + "");
                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Kyle.Sun@herm-archer.com"}, null, null, attachments, "任务追踪：" + dt.Rows[0]["X_Name"].ToString() + "【待办】", "您有一份任务申请需要确认。<br/><a href='http://localhost:8083/HSE/Task/T_CEOcl?KeyValue=" + id + "'>点击此处处理</a><br/>" + sb.ToString() + "");
                }

            }

        }
        
        public void RWYQ4(string id)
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
            string sql = string.Format(@" select X_Name,X_Date,REPLACE( X_XMFZR,',','') as X_XMFZR ,X_FZRSH,X_CEOSH from TaskTracking where  id='{0}'", id);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            StringBuilder sb = new StringBuilder();
            sb.Append("<table  style=\"" + gridtableStyle + "\">");
            if (dt.Rows.Count > 0)
            {
                sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
                sb.Append("<th style='" + thStyle + "'>项目名称</th>");
                sb.Append("<th style='" + thStyle + "'>截止时间</th>");
                sb.Append("<th style='" + thStyle + "'>项目负责人</th>");
                sb.Append("<th style='" + thStyle + "'>项目负责人状态</th>");
                sb.Append("<th style='" + thStyle + "'>CEO状态</th>");
                sb.Append("</tr>");


                sb.Append("</tr>");
                for (var i = 0; i < dt.Rows.Count; i++)
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["X_Name"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["X_Date"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["X_XMFZR"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["X_FZRSH"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["X_CEOSH"].ToString() + "</td>");
                    sb.Append("</tr>");
                }
                sb.Append("</table>");
                string ora = string.Format(@" select Email from Base_User where RealName like '%{0}%' or Account like '%{0}%' ", dt.Rows[0]["X_XMFZR"]);
                
                DataTable ddt = DataFactory.Database().FindTableBySql(ora.ToString());
                string Email = ddt.Rows[0]["Email"].ToString();
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Peter.Tang@herm-archer.com" }, null, new List<string> { "kyle.sun@herm-archer.com" }, null, "任务追踪：【完成】", "审批成功！请查看。<br/><br/>" + sb.ToString() + "");
                //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Kyle.Sun@herm-archer.com" }, null,null, null, "任务追踪：【完成】", "审批成功！请查看。<br/><br/>" + sb.ToString() + "");
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { Email }, null, null, null, "任务追踪："+dt.Rows[0]["X_Name"].ToString() +"【完成】", "CEO已审批请查看。<br/><br/>" + sb.ToString() + "");
                //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Kyle.Sun@herm-archer.com" }, null, null, null, "任务追踪：【完成】", "CEO已审批请查看。<br/><br/>" + sb.ToString() + "");
            }

        }
        //延时完成日期提交邮件
        public void RWYQ3(string KeyValue, string time,string context,string play) 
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
            string sql = string.Format(@"select a.X_Name,S_RWFL,S_RWNR,S_XZR,REPLACE( S_FZR,',','') as S_FZR,S_WCRQ,a.X_Time,S_Context,a.X_XMFZR from Task_to b left join TaskTracking a on a.Id=b.mianid where b.id='{0}'
              order by X_Time desc ", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            StringBuilder sb = new StringBuilder();
            sb.Append("<table  style=\"" + gridtableStyle + "\">");
            string name = "";
            if (dt.Rows.Count > 0)
            {
                sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
                sb.Append("<th style='" + thStyle + "'>任务分类</th>");
                sb.Append("<th style='" + thStyle + "'>完成内容</th>");
                sb.Append("<th style='" + thStyle + "'>负责人</th>");
                sb.Append("<th style='" + thStyle + "'>协助人</th>");
                sb.Append("<th style='" + thStyle + "'>修改完成日期</th>");
                sb.Append("<th style='" + thStyle + "'>原因</th>");
                sb.Append("<th style='" + thStyle + "'>操作</th>");
                sb.Append("</tr>");


                sb.Append("</tr>");
                for (var i = 0; i < dt.Rows.Count; i++)
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_RWFL"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_RWNR"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_FZR"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_XZR"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + time + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + context + "</td>");
                    sb.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/HSE/Task/ZFZRSP?KeyValue=" + KeyValue + "&isJa=1&time=" + time + "&context=" + context + "&play="+ play + "'>同意</a>&nbsp;&nbsp;<a href='http://localhost:8083/HSE/Task/ZFZRSP?KeyValue=" + KeyValue + "&isJa=2&time="+time+"&context="+context+ "&play="+ play + "'>不同意</a></td>");
                    sb.Append("</tr>");
                    name = dt.Rows[i]["S_RWFL"].ToString();
                }
                sb.Append("</table>");
                string sal = string.Format(@"select Email from Base_User where RealName like '%{0}%' or Account like '%{0}%'", dt.Rows[0]["X_XMFZR"].ToString().TrimEnd(','));
                DataTable sdt = DataFactory.Database().FindTableBySql(sal.ToString());
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { sdt.Rows[0]["Email"] .ToString()}, null, new List<string> { "kyle.sun@herm-archer.com" }, null, "任务追踪：" + dt.Rows[0]["X_Name"].ToString() + "【待办】", "您有一份任务延时申请需要确认。<br/>" + sb.ToString() + "<br/>");
                //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Kyle.Sun@herm-archer.com" }, null, null, null, "任务追踪：" + dt.Rows[0]["X_Name"].ToString() + "【待办】", "您有一份任务延时申请需要确认。<br/>" + sb.ToString() + "<br/>");
            }

        }
        public ActionResult T_YSplay()
        {
            return View();
        }
        public ActionResult UpdateWCN0(string KeyValue)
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
            string sql = string.Format(@"  			  select * from (
select distinct b.id as bid,row_number() over(order by X_Name)  AS id,did,mianid,S_GQ,S_Context,X_Name,S_KH,S_Time,S_RWFL,S_State,S_RWNR,REPLACE( S_FZR,',','') as S_FZR,S_WCRQ,S_XZR,S_YCWCR,isnull( S_Count,0)as S_Count,X_FZRSH,X_CEOSH,X_XMFZR from TaskTracking a 
left join Task_to b on a.Id =b.mianid ) a where  X_FZRSH='同意' and X_CEOSH='同意'  and S_State!='完成'and bid='{0}' order by S_WCRQ  ", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            if (dt.Rows.Count > 0)
            {
                for (var i = 0; i < dt.Rows.Count; i++)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.Append("<table  style=\"" + gridtableStyle + "\">");
                    sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
                    sb.Append("<th style='" + thStyle + "'>序号</th>");
                    sb.Append("<th style='" + thStyle + "'>状态</th>");
                    sb.Append("<th style='" + thStyle + "'>任务分类</th>");
                    sb.Append("<th style='" + thStyle + "'>完成内容</th>");
                    sb.Append("<th style='" + thStyle + "'>负责人</th>");
                    sb.Append("<th style='" + thStyle + "'>完成日期</th>");
                    sb.Append("<th style='" + thStyle + "'>审批</th>");
                    sb.Append("</tr>");
                    sb.Append("</tr>");
                    int count = Convert.ToInt32(dt.Rows[i]["S_Count"]) + 1;
                    int wtr = Convert.ToInt32(i) + 1;
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>1</td>");
                    sb.Append("<td style='" + tdStyle + "Color:red;'>已开始</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_RWFL"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_RWNR"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_FZR"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_WCRQ"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'><lable>负责人不同意完成</lable></td>");
                    sb.Append("</tr>");
                    sb.Append("</table>");
                    List<string> list = new List<string>();
                    string[] fzrList = dt.Rows[i]["S_FZR"].ToString().Split(',');
                    if (fzrList.Length > 1)
                    {
                        for (int j = 0; j < fzrList.Length; j++)
                        {
                            string tsql = string.Format(@"select Email from Base_User where RealName like '%{0}%' or Account like '%{0}%'", fzrList[j]);
                            DataTable ist = DataFactory.Database().FindTableBySql(tsql.ToString());
                            list.Add(ist.Rows[0]["Email"].ToString());
                        }
                    }
                    else
                    {
                        string tsql = string.Format(@"select Email from Base_User where RealName like '%{0}%' or Account like '%{0}%'", fzrList[0]);
                        DataTable ist = DataFactory.Database().FindTableBySql(tsql.ToString());
                        list.Add(ist.Rows[0]["Email"].ToString());
                    }
                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "【天眼】任务追踪到期提醒【紧急】", sb.ToString());
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(list, null, null, null, "【天眼】任务追踪到期提醒【紧急】", sb.ToString());
                }
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功！" }.ToString());
        }
        public ActionResult UpdateWCNew(string KeyValue)
        {
            string sqlss = string.Format("update Task_to set S_State='审核中' where id='{0}'", KeyValue);
            DataTable dts = DataFactory.Database().FindTableBySql(sqlss.ToString());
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
            string sql = string.Format(@"  			  select * from (
select distinct b.id as bid,row_number() over(order by X_Name)  AS id,did,mianid,S_GQ,S_Context,X_Name,S_KH,S_Time,S_RWFL,S_State,S_RWNR,REPLACE( S_FZR,',','') as S_FZR,S_WCRQ,S_XZR,S_YCWCR,isnull( S_Count,0)as S_Count,X_FZRSH,X_CEOSH,X_XMFZR from TaskTracking a 
left join Task_to b on a.Id =b.mianid ) a where  X_FZRSH='同意' and X_CEOSH='同意'  and S_State!='完成'and bid='{0}' order by S_WCRQ  ", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            if (dt.Rows.Count > 0)
            {
                for (var i = 0; i < dt.Rows.Count; i++)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.Append("<table  style=\"" + gridtableStyle + "\">");
                    sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
                    sb.Append("<th style='" + thStyle + "'>序号</th>");
                    sb.Append("<th style='" + thStyle + "'>状态</th>");
                    sb.Append("<th style='" + thStyle + "'>任务分类</th>");
                    sb.Append("<th style='" + thStyle + "'>完成内容</th>");
                    sb.Append("<th style='" + thStyle + "'>负责人</th>");
                    sb.Append("<th style='" + thStyle + "'>完成日期</th>");
                    sb.Append("<th style='" + thStyle + "'>操作</th>");
                    sb.Append("<th style='" + thStyle + "'>审批</th>");
                    sb.Append("</tr>");
                    sb.Append("</tr>");
                    int count = Convert.ToInt32(dt.Rows[i]["S_Count"]) + 1;
                    int wtr = Convert.ToInt32(i) + 1;
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>1</td>");
                    sb.Append("<td style='" + tdStyle + "Color:red;'>已开始</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_RWFL"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_RWNR"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_FZR"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_WCRQ"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>任务已完成，申请关闭，请审核！</td>");
                    sb.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/HSE/Task/UpdateWC?KeyValue=" + dt.Rows[i]["bid"].ToString() + "'>同意</a></br><a href='http://localhost:8083/HSE/Task/UpdateWCN0?KeyValue=" + dt.Rows[i]["bid"].ToString() + "'>不同意</a></td>");
                    sb.Append("</tr>");
                    sb.Append("</table>");
                    List<string> list = new List<string>();
                    string[] fzrList = dt.Rows[i]["X_XMFZR"].ToString().TrimEnd(',').Split(',');
                    if (fzrList.Length > 1)
                    {
                        for (int j = 0; j < fzrList.Length; j++)
                        {
                            string tsql = string.Format(@"select Email from Base_User where RealName like '%{0}%' or Account like '%{0}%' and state in (1,2)", fzrList[j]);
                            DataTable ist = DataFactory.Database().FindTableBySql(tsql.ToString());
                            list.Add(ist.Rows[0]["Email"].ToString());
                        }
                    }
                    else
                    {
                        string tsql = string.Format(@"select Email from Base_User where RealName like '%{0}%' or Account like '%{0}%' and state in (1,2)", fzrList[0]);
                        DataTable ist = DataFactory.Database().FindTableBySql(tsql.ToString());
                        list.Add(ist.Rows[0]["Email"].ToString());
                    }
                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "【天眼】任务追踪到期提醒【紧急】", sb.ToString());
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(list, null, new List<string> { "kyle.sun@herm-archer.com" }, null, "【天眼】任务追踪到期提醒【紧急】", sb.ToString());
                }
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功！" }.ToString());
        }
        public ActionResult UpdateWC(string KeyValue)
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
            string sql = string.Format(@"  			  select * from (
select distinct b.id as bid,row_number() over(order by X_Name)  AS id,did,mianid,S_GQ,S_Context,X_Name,S_KH,S_Time,S_RWFL,S_State,S_RWNR,REPLACE( S_FZR,',','') as S_FZR,S_WCRQ,S_XZR,S_YCWCR,isnull( S_Count,0)as S_Count,X_FZRSH,X_CEOSH,X_XMFZR from TaskTracking a 
left join Task_to b on a.Id =b.mianid ) a where  X_FZRSH='同意' and X_CEOSH='同意'  and S_State!='完成'and bid='{0}' order by S_WCRQ  ", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            if (dt.Rows.Count > 0)
            {
                for (var i = 0; i < dt.Rows.Count; i++)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.Append("<table  style=\"" + gridtableStyle + "\">");
                    sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
                    sb.Append("<th style='" + thStyle + "'>序号</th>");
                    sb.Append("<th style='" + thStyle + "'>状态</th>");
                    sb.Append("<th style='" + thStyle + "'>任务分类</th>");
                    sb.Append("<th style='" + thStyle + "'>完成内容</th>");
                    sb.Append("<th style='" + thStyle + "'>负责人</th>");
                    sb.Append("<th style='" + thStyle + "'>完成日期</th>");
                    sb.Append("<th style='" + thStyle + "'>任务状态</th>");
                    sb.Append("</tr>");
                    sb.Append("</tr>");
                    int count = Convert.ToInt32(dt.Rows[i]["S_Count"]) + 1;
                    int wtr = Convert.ToInt32(i) + 1;
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>1</td>");
                    sb.Append("<td style='" + tdStyle + "Color:red;'>已开始</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_RWFL"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_RWNR"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_FZR"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["S_WCRQ"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'><lable>已完成</lable></td>");
                    sb.Append("</tr>");
                    sb.Append("</table>");
                    List<string> list = new List<string>();
                    string[] fzrList = dt.Rows[i]["S_FZR"].ToString().Split(',');
                    if (fzrList.Length > 1)
                    {
                        for (int j = 0; j < fzrList.Length; j++)
                        {
                            string tsql = string.Format(@"select Email from Base_User where RealName like '%{0}%' or Account like '%{0}%'", fzrList[j]);
                            DataTable ist = DataFactory.Database().FindTableBySql(tsql.ToString());
                            list.Add(ist.Rows[0]["Email"].ToString());
                        }
                    }
                    else
                    {
                        string tsql = string.Format(@"select Email from Base_User where RealName like '%{0}%' or Account like '%{0}%'", fzrList[0]);
                        DataTable ist = DataFactory.Database().FindTableBySql(tsql.ToString());
                        list.Add(ist.Rows[0]["Email"].ToString());
                    }
                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "【天眼】任务追踪到期提醒【紧急】", sb.ToString());
                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(list, null, new List<string> { "Peter.Tang@herm-archer.com" }, null, "【天眼】任务追踪到期提醒【紧急】", sb.ToString());
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(list, null,null, null, "【天眼】任务追踪到期提醒【紧急】", sb.ToString());
                }
            }
            string sqlss = string.Format("update Task_to set S_State='完成' where id='{0}'", KeyValue);
            DataTable dts = DataFactory.Database().FindTableBySql(sqlss.ToString());
            return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功！" }.ToString());
        }
        public ActionResult ZFZRSP(string KeyValue, string isJa,string time,string context,string play)
        {
            string sqlss = string.Format("select id,mianId,S_RWFL,S_RWNR,S_FZR,S_GQ,S_Time,S_WCRQ,S_State,S_Context,S_KH,S_XZR from Task_to where id='{0}'", KeyValue);
            DataTable dts = DataFactory.Database().FindTableBySql(sqlss.ToString());
            if (play!="1")
            {
                //逾期修改、保留之前数据、新增
                string sql1 = string.Format(@"insert into Task_Two(id,mianId,S_RWFL,S_RWNR,S_FZR,S_GQ,S_Time,S_WCRQ,S_State,S_YQCON,S_Context,S_KH,S_XZR) values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}')", Guid.NewGuid().ToString(), dts.Rows[0]["id"].ToString(), dts.Rows[0]["S_RWFL"].ToString(), dts.Rows[0]["S_RWNR"].ToString(), dts.Rows[0]["S_FZR"].ToString(), dts.Rows[0]["S_GQ"].ToString(), dts.Rows[0]["S_Time"].ToString(), dts.Rows[0]["S_WCRQ"].ToString(), dts.Rows[0]["S_State"].ToString(),"3", dts.Rows[0]["S_Context"].ToString(), dts.Rows[0]["S_KH"].ToString(),dts.Rows[0]["S_XZR"].ToString());
                DataFactory.Database().FindTableBySql(sql1.ToString());
                string sql3 = string.Format(@" update Task_to set S_WCRQ='{0}',S_Context='{1}' where id='{2}'",time,context, KeyValue);
                DataFactory.Database().FindTableBySql(sql3.ToString());
            }
          
            if (isJa == "1")
            {
                if (play!="1")
                {
                    string sqs = string.Format("delete from Task_to where id='{0}'", KeyValue);
                    DataFactory.Database().FindTableBySql(sqs.ToString());
                }
                else
                {
                    string sql2 = string.Format(@"update Task_to set S_WCRQ='{0}',S_Context='{1}' where id='{2}'",time,context,KeyValue);
                    DataFactory.Database().FindTableBySql(sql2.ToString());
                }
               
            }
            string ssql = string.Format(@"select Email from Base_User where RealName like '%{0}%' or Account like '%{0}%'", dts.Rows[0]["S_FZR"].ToString().TrimEnd(','));
            DataTable dt = DataFactory.Database().FindTableBySql(ssql.ToString());
            //修改完成日期同意的就给老板也发一封邮件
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
            string sql = string.Format(@"select a.X_Name,S_RWFL,S_RWNR,S_XZR,REPLACE( S_FZR,',','') as S_FZR,S_WCRQ,a.X_Time,S_Context,a.X_XMFZR from Task_to b left join TaskTracking a on a.Id=b.mianid where b.id='{0}'
              order by X_Time desc ", KeyValue);
            DataTable dtss = DataFactory.Database().FindTableBySql(sql.ToString());
            StringBuilder sb = new StringBuilder();
            sb.Append("<table  style=\"" + gridtableStyle + "\">");
            if (dt.Rows.Count > 0)
            {
                sb.Append("<tr>");
                sb.Append("<th style='" + thStyle + "'>任务分类</th>");
                sb.Append("<th style='" + thStyle + "'>完成内容</th>");
                sb.Append("<th style='" + thStyle + "'>负责人</th>");
                sb.Append("<th style='" + thStyle + "'>协助人</th>");
                sb.Append("<th style='" + thStyle + "'>修改完成日期</th>");
                sb.Append("<th style='" + thStyle + "'>原因</th>");
                sb.Append("<th style='" + thStyle + "'>状态</th>");
                sb.Append("</tr>");
                for (var i = 0; i < dt.Rows.Count; i++)
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + dtss.Rows[i]["S_RWFL"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dtss.Rows[i]["S_RWNR"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dtss.Rows[i]["S_FZR"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dtss.Rows[i]["S_XZR"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + time + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + context + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>审核通过！</td>");
                    sb.Append("</tr>");
                }
                sb.Append("</table>");
            }
            if (isJa=="1")
            {
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { dt.Rows[0]["Email"].ToString() }, null, new List<string> { "peter.tang@herm-archer.com"}, null, "任务追踪:【完成】", "您有一份任务延时申请已完成。<br/>" + sb.ToString() + "<br/>");
            }
            else
            {
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { dt.Rows[0]["Email"].ToString() }, null, null, null, "任务追踪:【完成】", "您的修改申请暂未通过。<br/><br/>");
            }

            return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功！" }.ToString());
        }
        public ActionResult DRExcel()
        {
            return View();
        }
        //两个日期之间的天数方法
        private string DateDiff(DateTime DateTime1, DateTime DateTime2)
        {
            string dateDiff = null;
            TimeSpan ts1 = new TimeSpan(DateTime1.Ticks);
            TimeSpan ts2 = new TimeSpan(DateTime2.Ticks);
            TimeSpan ts = ts1.Subtract(ts2).Duration();
            //dateDiff = ts.Days.ToString() + "天" + ts.Hours.ToString() + "小时" + ts.Minutes.ToString() + "分钟" + ts.Seconds.ToString() + "秒";
            dateDiff = ts.Days.ToString();
            return dateDiff;
        }
        public ActionResult ImportExel()
        {
            int IsOk = 1;//导入状态
            DataTable Result = new DataTable();//导入错误记录表
            try
            {
                StringBuilder sb_table = new StringBuilder();
                HttpFileCollectionBase files = Request.Files;
                HttpPostedFileBase file = files["filePath"];//获取上传的文件
                string fullname = file.FileName;
                string IsXls = System.IO.Path.GetExtension(fullname).ToString().ToLower();//System.IO.Path.GetExtension获得文件的扩展名
                if (!IsXls.EndsWith(".xls") && !IsXls.EndsWith(".xlsx"))
                {
                    IsOk = 0;
                }
                else
                {
                    DataTable dt;
                    string filename = Guid.NewGuid().ToString() + ".xls";
                    if (fullname.EndsWith(".xlsx"))
                    {
                        filename = Guid.NewGuid().ToString() + ".xlsx";
                    }
                    if (file != null && file.FileName != "")
                    {
                        string msg = UploadHelper.FileUpload(file, Server.MapPath("~/Resource/UploadFile/ImportExcel/"), filename);
                    }
                    dt = ExcelToDataTable1(Server.MapPath("~/Resource/UploadFile/ImportExcel/") + filename);
                    DbTransaction isOpenTrans = database.BeginTrans();
                    StringBuilder sqls = new StringBuilder();
                    if (dt.Rows.Count > 0)
                    {
                        TaskTracking task = new TaskTracking();
                        task.X_Name = dt.Rows[0][1].ToString();
                        task.X_XMFZR = dt.Rows[0][3].ToString();
                        task.X_Time = dt.Rows[1][1].ToString();
                        task.X_Date = dt.Rows[1][3].ToString();
                        task.X_RWGQ = dt.Rows[1][5].ToString() == "" ? DateDiff(Convert.ToDateTime(task.X_Time), Convert.ToDateTime(task.X_Date)) : task.X_RWGQ = dt.Rows[1][5].ToString();
                        task.X_RWBB = dt.Rows[0][5].ToString()==""?"1.0": dt.Rows[0][5].ToString();
                        task.X_FZRSH = "待审核";
                        task.X_CEOSH = "待审核";
                        task.Id = Guid.NewGuid().ToString();
                        Task_to sk = new Task_to();
                        for (int i = 4; i < dt.Rows.Count; i++)
                        {
                            if (dt.Rows[i][1].ToString()==""&& dt.Rows[i][2].ToString()==""&& dt.Rows[i][3].ToString()==""&& dt.Rows[i][4].ToString()=="")
                            {
                                
                            }
                            else
                            {
                                sk.S_RWFL = dt.Rows[i][0].ToString();
                                sk.S_RWNR = dt.Rows[i][1].ToString();
                                sk.S_GQ = dt.Rows[i][2].ToString();
                                sk.S_Time = dt.Rows[i][3].ToString();
                                sk.S_WCRQ = dt.Rows[i][4].ToString();
                                sk.S_FZR = dt.Rows[i][5].ToString();
                                sk.S_XZR = dt.Rows[i][6].ToString();
                                sk.S_KH = dt.Rows[i][7].ToString();
                                sk.mianid = task.Id;
                                sk.Id = Guid.NewGuid().ToString();
                                sk.S_State = "未完成";
                                sk.did = sk.Id;
                                database.Insert(sk);
                            }
                            
                        }
                        database.Insert(task);
                    }
                }
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Add, "-1", "异常错误：" + ex.Message);
                IsOk = 0;
            }
            if (Result.Rows.Count > 0)
            {
                IsOk = 0;
            }
            var JsonData = new
            {
                Status = IsOk > 0 ? "true" : "false",
                ResultData = Result,
                IsOK = IsOk
            };
            return Content(JsonData.ToJson());
        }

        public static DataTable ExcelToDataTable1(string filename)
        {
            OleDbConnection myConn = new OleDbConnection(ConnectionString(filename));
            try
            {
                myConn.Open();
                //返回Excel的架构，包括各个sheet表的名称,类型，创建时间和修改时间等
                DataTable dtSheetName = myConn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "Table" });
                string sheetName = dtSheetName.Rows[0]["TABLE_NAME"].ToString();
                DataSet ds;
                string strCom = string.Format(" SELECT * FROM [{0}]", sheetName + "A1:H");
                OleDbDataAdapter myCommand = new OleDbDataAdapter(strCom, myConn);
                ds = new DataSet();
                myCommand.Fill(ds);
                myConn.Close();
                return ds.Tables[0];
            }
            catch (Exception)
            {
                myConn.Close();
                myConn.Dispose();
                throw;
            }
        }
        private static string ConnectionString(string fileName)
        {
            bool isExcel2003 = fileName.EndsWith(".xls");
            string connectionString = string.Format(
                isExcel2003
                    ? "Provider=Microsoft.Jet.OLEDB.4.0;Data Source={0};Extended Properties=Excel 8.0;"
                    : "Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0};Extended Properties=\"Excel 12.0 Xml;HDR=YES\"",
                fileName);
            return connectionString;
        }
        public ActionResult FZREmail(string KeyValue)
        {
            RWYQ1(KeyValue);
            return Content(new JsonMessage { Success = true, Code = "1", Message = "发送成功！" }.ToString());
        }
        public ActionResult CEOEmail(string KeyValue)
        {
            RWYQ1(KeyValue);
            return Content(new JsonMessage { Success = true, Code = "1", Message = "发送成功！" }.ToString());
        }
        public ActionResult NewEmail(string KeyValue)
        {
            RWYQtrNew(KeyValue);
            return Content(new JsonMessage { Success = true, Code = "1", Message = "发送成功！" }.ToString());
        }
        public ActionResult GridPageJsonMasterItem(string parentID)
        {
            string strJson = "";
            string sql = string.Format(@"
			  			   			  			   select * from (
select   row_number() over ( partition by did order by Id) sa,Id,mianid,S_RWFL,S_RWNR,S_XZR,S_FZR,S_GQ,S_Time,S_WCRQ,S_KH,S_YCWCR,
case when CONVERT(varchar,GETDATE(),23)<S_Time then '等待中' when S_State='完成' then '已完成' when CONVERT(varchar,GETDATE(),23)>=S_Time and CONVERT(varchar,GETDATE(),23)<=S_WCRQ then '已开始'
 when CONVERT(varchar,GETDATE(),23)>=S_WCRQ and 
 S_State!='已完成' then '已逾期'  else '逾期完成' end as S_State 
from Task_to where mianid='{0}'
			  ) t where sa='1' order by S_WCRQ ", parentID);
            DataTable lsg = DataFactory.Database().FindTableBySql(sql.ToString());
            if (lsg.Rows.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);
        }
        public ActionResult GridPageJsonMaster(string Salesid)
        {
            string strJson = "";
            string sql = string.Format(@"select Id,mianid,S_RWFL,S_KH,S_RWNR,S_XZR,S_FZR,S_GQ,S_Time,S_WCRQ,S_Isok,S_State from Task_Two where mianid='{0}'", Salesid);
            DataTable lsg = DataFactory.Database().FindTableBySql(sql.ToString());
            if (lsg.Rows.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);
        }
    }
}
