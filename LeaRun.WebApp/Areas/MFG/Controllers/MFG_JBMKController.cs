using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using LeaRun.WebApp._01_Extension;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.MFG.Controllers
{
    public class MFG_JBMKController : PublicController<MFG_JBMK>
    {
        MFG_JBMKBll bll = new MFG_JBMKBll();
        MFG_JBMKSubBll bllSub = new MFG_JBMKSubBll();

        public ActionResult GridPageJsonNew(string keywords, JqGridParam jqgridparam)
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
                return Content(new JsonMessage { Success = false, Code = "-1", Message = ex.ToString() }.ToString());
            }
        }
        public ActionResult GridPageJsonNewSub(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bllSub.GetPageList(keywords, ref jqgridparam);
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
                return Content(new JsonMessage { Success = false, Code = "-1", Message = ex.ToString() }.ToString());
            }
        }
        [StorageLogin]
        public ActionResult FKForm(string KeyValue)
        {
            MFG_JBMK entity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
            ViewBag.loadMessage = entity.fk;
            return View();
        }
        [StorageLogin]
        public ActionResult FormResult()
        {
            return View();
        }
        [HttpPost]
        [ValidateInput(false)]
        public virtual ActionResult UpdateFK(string KeyValue, string fk, string SonKeyValue, string sfwc)
        {
            string[] array = KeyValue.Split(',');
            try
            {
                var Message = "异常汇报成功。";
                int IsOk = 0;
                DataFactory.Database().ExecuteBySql(new StringBuilder(string.Format(@"UPDATE MFG_JBMK SET fk='{1}' WHERE id = '{0}'", KeyValue, fk)));
                DataFactory.Database().ExecuteBySql(new StringBuilder(string.Format(@"UPDATE MFG_JBMKSub SET sfwc='{1}' WHERE id = '{0}'", SonKeyValue, sfwc)));
                WriteLog(IsOk, array, Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                WriteLog(-1, array, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        /// <summary>
        /// 提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [StorageLogin]
        [LoginAuthorize]
        public virtual ActionResult SubmitFormResult(List<MFG_JBMKSubSon> entitySon, string KeyValue, string SonKeyValue)
        {
            try
            {
                string weekGreen = "border-width:1px; border-style:solid;background-color:#9EE2AA;word-wrap:break-word;word-break:break-all;";
                string weekYellow = "border-width:1px; border-style:solid;background-color:yellow;word-wrap:break-word;word-break:break-all;";
                string bodyStyleLine = "border-width: 1px;border-style: solid;padding: 5px;vertical-align: top;word-wrap:break-word;word-break:break-all;";
                IDatabase database = DataFactory.Database();
                DbTransaction isOpenTrans = database.BeginTrans();
                int IsOk = 0;
                string Message = SonKeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(SonKeyValue))
                {
                    database.Delete("MFG_JBMKSubSon", "mainid", SonKeyValue, isOpenTrans);
                    foreach (MFG_JBMKSubSon sg in entitySon)
                    {
                        if (sg.rynr != "" && sg.rynr != "&nbsp;" && sg.rynr != null)
                        {
                            sg.Create();
                            sg.mainid = SonKeyValue;
                            sg.idx = entitySon.IndexOf(sg);
                            database.Insert<MFG_JBMKSubSon>(sg, isOpenTrans);
                        }
                    }
                }
                database.Commit();
                MFG_JBMKSub entity = DataFactory.Database().FindEntity<MFG_JBMKSub>(SonKeyValue);
                List<MFG_JBMKSubSon> entityCn = DataFactory.Database().FindListBySql<MFG_JBMKSubSon>("select * from MFG_JBMKSubSon where mainid='" + entity.id + "' order by idx");
                StringBuilder sbSon = new StringBuilder();
                MFG_JBMK oneEntity = DataFactory.Database().FindEntityByWhere<MFG_JBMK>(" and id='" + entity.mainid + "'");
                string bc = "";
                switch (oneEntity.jbbc)
                {
                    case "白":
                        bc = "中";
                        break;
                    case "中":
                        bc = "夜";
                        break;
                    case "夜":
                        bc = "白";
                        break;
                    default:
                        break;
                }
                sbSon.Append("<table style='border: 1px solid black; border-collapse: collapse;'>");
                sbSon.Append("<th style=\"" + weekGreen + "\">人员</th><th style=\"" + weekGreen + "\">工序</th><th style=\"" + weekGreen + "\">设备</th><th style=\"" + weekGreen + "\">件码</th><th style=\"" + weekGreen + "\">工装序号</th><th style=\"" + weekGreen + "\">刀具序号</th><th style=\"" + weekGreen + "\">检具序号</th><th style=\"" + weekGreen + "\">样板数</th><th style=\"" + weekGreen + "\">加工单</th><th style=\"" + weekGreen + "\">目标量</th><th style=\"" + weekYellow + "\">是否完成（是/否）</th><th style=\"" + weekYellow + "\">原因详述</th><th style=\"" + weekYellow + "\">完成量</th><th style=\"" + weekYellow + "\">未完成量</th><th style=\"" + weekYellow + "\">系统自动判定量</th>");
                string yimes = "";
                string tsdk = string.Format("	  select * from  MFG_JBMK a where a.id=( select mainid from MFG_JBMKSub b where b.id='{0}')", SonKeyValue);
                DataTable timdr = DataFactory.Database().FindTableBySql(tsdk);
                if (timdr.Rows.Count > 0)
                {
                    yimes = Convert.ToDateTime( timdr.Rows[0]["jbrq"]).ToString("yyyy-MM-dd");
                }
                foreach (MFG_JBMKSubSon sg in entitySon)
                {
                    string sbd = sg.shebei;
                    string sql = "";
//370-1/DMC     370-2/津上     370-3/270
                    if (sg.shebei== "数控车（370-1）")
                    {
                        sbd= "数控车（DMC）";
                    }
                    if (sg.shebei == "数控车（370-2）")
                    {
                        sbd = "数控车（津上）";
                    }
                    if (sg.shebei == "数控车（370-3）")
                    {
                        sbd = "数控车（270）";
                    }
                    if (oneEntity.jbbc=="中")
                    {
                        string addtime = Convert.ToDateTime(yimes).AddDays(1).ToString("yyyy-MM-dd");
                         sql = string.Format(@"
update MFG_JBMKSubSon set gongxu=null where gongxu='&nbsp;'
select SUM(进出数量) as num from (
	select 进出数量,case when 设备编号!='' then  (select top 1 devicedesc from [10.2.50.27].myoa.dbo.T_Me_Device where 设备编号 like sbbh) else '' end sb  from PMC_WIP生产计划 a
	left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
	where 班次='{3}' and  工单号='{0}' and 工序='{1}' and 登记类型='入'  and 登记时间 >'{2} 16:30:00' and 登记时间 <'{5} 1:00:00' and 设备编号 is not null
	 )  t   where  sb like '%{4}%'", sg.jgd, sg.gongxu,Convert.ToDateTime( yimes).ToString("yyyy-MM-dd"), oneEntity.jbbc, sbd, addtime);
                    }
                    else
                    {
                        sql = string.Format(@"
update MFG_JBMKSubSon set gongxu=null where gongxu='&nbsp;'
select SUM(进出数量) as num from (
	select 进出数量,case when 设备编号!='' then  (select top 1 devicedesc from [10.2.50.27].myoa.dbo.T_Me_Device where 设备编号 like sbbh) else '' end sb  from PMC_WIP生产计划 a
	left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
	where 班次='{3}' and  工单号='{0}' and 工序='{1}' and 登记类型='入' and convert(char(10),登记时间,21) ='{2}' and 设备编号 is not null
	 )  t   where  sb like '%{4}%'", sg.jgd, sg.gongxu== "&nbsp;"?null:sg.gongxu, yimes, oneEntity.jbbc, sbd);
                    }
                    
                    DataTable dt = DataFactory.Database().FindTableBySql(sql);
                  
                    if (dt.Rows.Count > 0)
                    {
                        if (dt.Rows[0]["num"].ToString() != "")
                        {
                            sg.xtwcl = dt.Rows[0]["num"].ToString();
                        }
                        else
                        {
                            sg.xtwcl = "0";
                        }
                    }
                    string sqls = string.Format(@"select 刀具编号 from MFG_刀具管理 where bid =(select id from  MFG_刀具登记 where sbm='{0}'  and 类别='刀具' )", sg.shebei);
                    DataTable dtt = DataFactory.Database().FindTableBySql(sqls);
                    sg.djxh = "";
                  
                    if (dtt.Rows.Count > 0)
                    {
                        int num = dtt.Rows.Count - 1;
                        for (int f = 0; f < dtt.Rows.Count; f++)
                        {
                            if (num == f)
                            {
                                sg.djxh += dtt.Rows[f]["刀具编号"].ToString();
                            }
                            else
                            {
                                sg.djxh += dtt.Rows[f]["刀具编号"].ToString() + ",";
                            }

                        }
                    }
                    if (sg.djxh == "" || sg.djxh == "&nbsp;" || sg.djxh == null)
                    {
                        sg.djxh = "N/A";
                    }
                    sqls = string.Format(@"select 刀具编号 from MFG_刀具管理 where bid =(select id from  MFG_刀具登记 where sbm='{0}'  and 类别='检具' )", sg.shebei);
                    dtt = DataFactory.Database().FindTableBySql(sqls);
                    sg.jjxh = "";
                    if (dtt.Rows.Count > 0)
                    {
                        int num = dtt.Rows.Count - 1;
                        for (int f = 0; f < dtt.Rows.Count; f++)
                        {
                            if (num == f)
                            {
                                sg.jjxh += dtt.Rows[f]["刀具编号"].ToString();
                            }
                            else
                            {
                                sg.jjxh += dtt.Rows[f]["刀具编号"].ToString() + ",";
                            }

                        }
                    }
                    if (sg.jjxh == "" || sg.jjxh == "&nbsp;" || sg.jjxh == null)
                    {
                        sg.jjxh = "N/A";
                    }
                    sqls = string.Format(@"select 刀具编号 from MFG_刀具管理 where bid =(select id from  MFG_刀具登记 where sbm='{0}'  and 类别='工装' )", sg.shebei);
                    dtt = DataFactory.Database().FindTableBySql(sqls);
                    sg.gzxh = "";
                    if (dtt.Rows.Count > 0)
                    {
                        int num = dtt.Rows.Count - 1;
                        for (int f = 0; f < dtt.Rows.Count; f++)
                        {
                            if (num == f)
                            {
                                sg.gzxh += dtt.Rows[f]["刀具编号"].ToString();
                            }
                            else
                            {
                                sg.gzxh += dtt.Rows[f]["刀具编号"].ToString() + ",";
                            }
                           
                        }
                      
                    }
                    if (sg.gzxh == "" || sg.gzxh == "&nbsp;" || sg.gzxh == null)
                    {
                        sg.gzxh = "N/A";
                    }
                    sbSon.Append("<tr><td style='border: 1px solid black;'>" + (sg.idx + 1) + "、" + sg.rynr + "</td><td style='border: 1px solid black;'>" + sg.gongxu + "</td><td style='border: 1px solid black;'>" + sg.shebei + "</td><td style='border: 1px solid black;'>" + sg.partcode + "</td><td style='border: 1px solid black;'>" + sg.gzxh + "</td><td style='border: 1px solid black;'>" + sg.djxh + "</td><td style='border: 1px solid black;'>" + sg.jjxh + "</td><td style='border: 1px solid black;'>" + sg.yjs + "</td><td style='border: 1px solid black;'>" + sg.jgd + "</td><td style='border: 1px solid black;'>" + sg.mbl + "</td><td style='border: 1px solid black;'>" + sg.sfwcs + "</td><td style='border: 1px solid black;'>" + sg.sfwcf + "</td><td style='border: 1px solid black;'>" + sg.wcl + "</td><td style='border: 1px solid black;'>" + sg.wwcl + "</td><td style='border: 1px solid black;'>" + sg.xtwcl + "</td></tr>");
                }
               
                sbSon.Append("</table>");

                List<MFG_JBMKSubSonAq> entityAq = DataFactory.Database().FindListBySql<MFG_JBMKSubSonAq>("select * from MFG_JBMKSubSonAq where mainid='" + entity.id + "' order by idx");
                StringBuilder sbSonAq = new StringBuilder();
                foreach (MFG_JBMKSubSonAq sg in entityAq)
                {
                    sbSonAq.Append((sg.idx + 1) + "、" + sg.aqnr + "</br>");
                }

                List<MFG_JBMKSubSonTsyq> entityTsyq = DataFactory.Database().FindListBySql<MFG_JBMKSubSonTsyq>("select * from MFG_JBMKSubSonTsyq where mainid='" + entity.id + "' order by idx");
                StringBuilder sbSonTsyq = new StringBuilder();
                foreach (MFG_JBMKSubSonTsyq sg in entityTsyq)
                {
                    sbSonTsyq.Append((sg.idx + 1) + "、" + sg.tsyqnr + "</br>");
                }
                StringBuilder sb = new StringBuilder();
                sb.Append("<table style=\"border-width: 1px;border-collapse: collapse;\">");
                sb.Append("<tr>");
                sb.Append("<td style=\"" + bodyStyleLine + "\">负责人</td><td style=\"" + bodyStyleLine + "\">" + entity.qrr + "</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</br>");
                sb.Append("<table style=\"border-width: 1px;border-collapse: collapse;\">");
                sb.Append("<tr style=\"text-align:left;vertical-align: top;\">");
                sb.Append("<th style=\"" + weekGreen + "\">项目</th><th style=\"" + weekGreen + "\">交待内容</th>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style=\"" + bodyStyleLine + "\">安全事项</td><td style=\"" + bodyStyleLine + "\">" + sbSonAq + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style=\"" + bodyStyleLine + "\">产能事项</td><td style=\"" + bodyStyleLine + "\">" + sbSon + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style=\"" + bodyStyleLine + "\">特殊要求</td><td style=\"" + bodyStyleLine + "\">" + sbSonTsyq + "</td>");
                sb.Append("</tr>");
               
                sb.Append("</table>");
                Base_User user = DataFactory.Database().FindEntityByWhere<Base_User>(" and userid='" + entity.CreateUserId + "'");
              
              HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "liufu.pan@herm-archer.com","MFG@herm-archer.com" }, new List<string> { "peter.tang@herm-archer.com",  "lingxian.shen@herm-archer.com",   "dongfei.cai@herm-archer.com" , "Yousong.Chen@herm-archer.com","mike.wang@herm-archer.com","Juana.Xu@herm-archer.com", "bing.xie@herm-archer.com" }, new List<string> {  "kyle.sun@herm-archer.com" }, null, "班产总结（" + DateTime.Now.ToString("yyyyMMdd") + bc + "）", "以下是班产总结内容，请仔细查看！</br>" + sb);
          
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult Email(string KeyValue)
        {
            string weekGreen = "border-width:1px; border-style:solid;background-color:#9EE2AA;word-wrap:break-word;word-break:break-all;";
            string bodyStyleLine = "border-width: 1px;border-style: solid;padding: 5px;vertical-align: top;word-wrap:break-word;word-break:break-all;";
            MFG_JBMKSub entity = DataFactory.Database().FindEntity<MFG_JBMKSub>(KeyValue);
            MFG_JBMK oneEntity = DataFactory.Database().FindEntityByWhere<MFG_JBMK>(" and id='" + entity.mainid + "'");
            string bc = "";
            DateTime dtBD = new DateTime();
            switch (oneEntity.jbbc)
            {
                case "白":
                    bc = "白-中";
                    dtBD = Convert.ToDateTime("16:30");
                    break;
                case "中":
                    bc = "中-夜";
                    dtBD = Convert.ToDateTime("00:30");
                    break;
                case "夜":
                    bc = "夜-白";
                    dtBD = Convert.ToDateTime("08:30");
                    //dtBD = Convert.ToDateTime("09:00");
                    break;
                default:
                    break;
            }
            if (((TimeSpan)(dtBD - DateTime.Now)).Minutes <= 30 && ((TimeSpan)(dtBD - DateTime.Now)).Minutes >= 0)
            {
                IDatabase database = DataFactory.Database();
                DbTransaction isOpenTrans = database.BeginTrans();
                List<MFG_JBMKSubSon> entitySon = DataFactory.Database().FindListBySql<MFG_JBMKSubSon>("select * from MFG_JBMKSubSon where mainid='" + KeyValue + "' order by idx");
                StringBuilder sbSon = new StringBuilder();
                sbSon.Append("<table style='border: 1px solid black; border-collapse: collapse;'>");
                //sbSon.Append("<th style=\"" + weekGreen + "\">人员</th><th style=\"" + weekGreen + "\">工序</th><th style=\"" + weekGreen + "\">设备</th><th style=\"" + weekGreen + "\">件码</th><th style=\"" + weekYellow + "\">加工单</th><th style=\"" + weekYellow + "\">目标量</th><th style=\"" + weekYellow + "\">是否完成（是）</th><th style=\"" + weekYellow + "\">备注</th><th style=\"" + weekYellow + "\">完成量</th><th style=\"" + weekYellow + "\">未完成量</th>");
                sbSon.Append("<th style=\"" + weekGreen + "\">人员</th><th style=\"" + weekGreen + "\">工序</th><th style=\"" + weekGreen + "\">设备</th><th style=\"" + weekGreen + "\">件码</th><th style=\"" + weekGreen + "\">工装序号</th><th style=\"" + weekGreen + "\">刀具序号</th><th style=\"" + weekGreen + "\">检具序号</th><th style=\"" + weekGreen + "\">样板数</th><th style=\"" + weekGreen + "\">加工单</th><th style=\"" + weekGreen + "\">目标量</th>");
                foreach (MFG_JBMKSubSon sg in entitySon)
                {
                    string sqls = string.Format(@"select 刀具编号 from MFG_刀具管理 where bid =(select id from  MFG_刀具登记 where sbm='{0}'  and 类别='刀具' )", sg.shebei);
                    DataTable dtt = DataFactory.Database().FindTableBySql(sqls);
                    sg.djxh = "";
                    if (dtt.Rows.Count > 0)
                    {
                        int num = dtt.Rows.Count - 1;
                        for (int f = 0; f < dtt.Rows.Count; f++)
                        {
                            if (num == f)
                            {
                                sg.djxh += dtt.Rows[f]["刀具编号"].ToString();
                            }
                            else
                            {
                                sg.djxh += dtt.Rows[f]["刀具编号"].ToString() + ",";
                            }

                        }
                    }
                    else
                    {
                        sg.djxh = "N/A";
                    }

                     sqls = string.Format(@"select 刀具编号 from MFG_刀具管理 where bid =(select id from  MFG_刀具登记 where sbm='{0}'  and 类别='检具' )", sg.shebei);
                     dtt = DataFactory.Database().FindTableBySql(sqls);
                    sg.jjxh = "";
                    if (dtt.Rows.Count > 0)
                    {
                        int num = dtt.Rows.Count - 1;
                        for (int f = 0; f < dtt.Rows.Count; f++)
                        {
                            if (num == f)
                            {
                                sg.jjxh += dtt.Rows[f]["刀具编号"].ToString();
                            }
                            else
                            {
                                sg.jjxh += dtt.Rows[f]["刀具编号"].ToString() + ",";
                            }

                        }
                    }
                    else
                    {
                        sg.jjxh = "N/A";

                    }
                    sqls = string.Format(@"select 刀具编号 from MFG_刀具管理 where bid =(select id from  MFG_刀具登记 where sbm='{0}'  and 类别='工装' )", sg.shebei);
                    dtt = DataFactory.Database().FindTableBySql(sqls);
                    sg.gzxh = "";
                    if (dtt.Rows.Count > 0)
                    {
                        int num = dtt.Rows.Count - 1;
                        for (int f = 0; f < dtt.Rows.Count; f++)
                        {
                            if (num == f)
                            {
                                sg.gzxh += dtt.Rows[f]["刀具编号"].ToString();
                            }
                            else
                            {
                                sg.gzxh += dtt.Rows[f]["刀具编号"].ToString() + ",";
                            }

                        }
                    }
                    else
                    {
                        sg.gzxh = "N/A";
                    }
                    //sbSon.Append("<tr><td style='border: 1px solid black;'>" + (sg.idx + 1) + "、" + sg.rynr + "</td><td style='border: 1px solid black;'>" + sg.gongxu + "</td><td style='border: 1px solid black;'>" + sg.shebei + "</td><td style='border: 1px solid black;'>" + sg.partcode + "</td><td style='border: 1px solid black;'>" + sg.jgd + "</td><td style='border: 1px solid black;'>" + sg.mbl + "</td><td style='border: 1px solid black;'>" + sg.sfwcs + "</td><td style='border: 1px solid black;'>" + sg.sfwcf + "</td><td style='border: 1px solid black;'>" + sg.wcl + "</td><td style='border: 1px solid black;'>" + sg.wwcl + "</td></tr>");
                    sbSon.Append("<tr><td style='border: 1px solid black;'>" + (sg.idx + 1) + "、" + sg.rynr + "</td><td style='border: 1px solid black;'>" + sg.gongxu + "</td><td style='border: 1px solid black;'>" + sg.shebei + "</td><td style='border: 1px solid black;'>" + sg.partcode + "</td><td style='border: 1px solid black;'>" + sg.gzxh + "</td><td style='border: 1px solid black;'>" + sg.djxh + "</td><td style='border: 1px solid black;'>" + sg.jjxh + "</td><td style='border: 1px solid black;'>" + sg.yjs + "</td><td style='border: 1px solid black;'>" + sg.jgd + "</td><td style='border: 1px solid black;text-align:right;'>" + sg.mbl + "</td></tr>");
                }
                sbSon.Append("</table>");
                List<MFG_JBMKSubSonAq> entitySonAq = DataFactory.Database().FindListBySql<MFG_JBMKSubSonAq>("select * from MFG_JBMKSubSonAq where mainid='" + KeyValue + "' order by idx");
                StringBuilder sbSonAq = new StringBuilder();
                foreach (MFG_JBMKSubSonAq sg in entitySonAq)    
                {
                    if (sg.aqnr != "" && sg.aqnr != "&nbsp;" && sg.aqnr != null)
                    {
                        sbSonAq.Append((sg.idx + 1) + "、" + sg.aqnr + "</br>");
                    }
                }
                List<MFG_JBMKSubSonTsyq> entitySonTsyq = DataFactory.Database().FindListBySql<MFG_JBMKSubSonTsyq>("select * from MFG_JBMKSubSonTsyq where mainid='" + KeyValue + "' order by idx");
                StringBuilder sbSonTsyq = new StringBuilder();
                foreach (MFG_JBMKSubSonTsyq sg in entitySonTsyq)
                {
                    if (sg.tsyqnr != "" && sg.tsyqnr != "&nbsp;" && sg.tsyqnr != null)
                    {
                        sbSonTsyq.Append((sg.idx + 1) + "、" + sg.tsyqnr + "</br>");
                    }
                }
               

                StringBuilder sb = new StringBuilder();
                sb.Append("<table style=\"border-width: 1px;border-collapse: collapse;\">");
                sb.Append("<tr>");
                sb.Append("<td style=\"" + bodyStyleLine + "\">交班人员</td><td style=\"" + bodyStyleLine + "\">" + entity.CreateUserName + "</td>");
                sb.Append("<td style=\"" + bodyStyleLine + "\">接班人员</td><td style=\"" + bodyStyleLine + "\">" + entity.qrr + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style=\"" + bodyStyleLine + "\" rowspan='3'>操作</td><td style=\"" + bodyStyleLine + "\"><a href='http://localhost:8083/MFG/MFG_JBMKSub/UpdateSubData?KeyValue=" + entity.id + "'>请接班人员点击确认接班</a></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style=\"" + bodyStyleLine + "\"><a href='http://localhost:8083/MFG/MFG_JBMK/FKForm?KeyValue=" + entity.mainid + "&SonKeyValue=" + entity.id + "'>接班人员异常汇报</a></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style=\"" + bodyStyleLine + "\"><a href='http://localhost:8083/MFG/MFG_JBMK/FormResult?KeyValue=" + entity.mainid + "&SonKeyValue=" + entity.id +"&year=" + DateTime.Now.ToString("yyyy-MM-dd")+"&ofer="+bc+ "'>接班人员当班产量汇报</a></td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</br>");
                sb.Append("<table style=\"border-width: 1px;border-collapse: collapse;\">");
                sb.Append("<tr style=\"text-align:left;vertical-align: top;\">");
                sb.Append("<th style=\"" + weekGreen + "\">项目</th><th style=\"" + weekGreen + "\">交待内容</th>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style=\"" + bodyStyleLine + "\">安全事项</td><td style=\"" + bodyStyleLine + "\">" + sbSonAq + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style=\"" + bodyStyleLine + "\">产能事项</td><td style=\"" + bodyStyleLine + "\">" + sbSon + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style=\"" + bodyStyleLine + "\">特殊要求</td><td style=\"" + bodyStyleLine + "\">" + sbSonTsyq + "</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                Base_User user = DataFactory.Database().FindEntityByWhere<Base_User>(" and userid='" + entity.qrrid + "'");

              
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { user.Email }, new List<string> { "liufu.pan@herm-archer.com",  "peter.tang@herm-archer.com", "lingxian.shen@herm-archer.com",  "lingxian.shen@herm-archer.com", "allan.zhu@herm-archer.com",  "kyle.sun@herm-archer.com",   "dongfei.cai@herm-archer.com", "Yousong.Chen@herm-archer.com", "PMC@herm-archer.com", "lan.ji@herm-archer.com"  },null, null, "交班通知（" + DateTime.Now.ToString("yyyyMMdd") + bc + "）", "以下是交班内容，请仔细查看后点击确认接班按钮！</br>" + sb);
                this.WriteLog(1, oneEntity, null, KeyValue, "发送邮件成功！");
                return Content(new JsonMessage { Success = true, Code = "1", Message = "发送邮件成功！" }.ToString());
            }
            else
            {
                this.WriteLog(-1, oneEntity, null, KeyValue, "请在上班前30分钟内发送此邮件，其余时间均为非法时间。");
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "请在上班前30分钟内发送此邮件，其余时间均为非法时间。" }.ToString());
            }
        }
    }
}
