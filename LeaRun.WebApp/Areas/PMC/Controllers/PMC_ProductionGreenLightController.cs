using HAWebMvc.DaoNAdo;
using LeaRun.Business;
using LeaRun.Business.PMC;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Entity.OA;
using LeaRun.Entity.PMC;
using LeaRun.Repository;
using LeaRun.Utilities;
using LeaRun.WebApp._01_Extension;
using LeaRun.WebApp.Areas.MFG.Controllers;
using LeaRun.WebApp.Areas.OA.Controllers;
using LeaRun.WebApp.Areas.PMC.Models;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.PMC.Controllers
{
    /// <summary>   
    /// PMC_ProductionGreenLight[生产绿灯]控制器
    /// </summary>
    public class PMC_ProductionGreenLightController : PublicController<PMC_ProductionGreenLight>
    {
        PMC_ProductionGreenLightBll bll = new PMC_ProductionGreenLightBll();
        DESEncrypt ery = new DESEncrypt();
        #region 获取配置文件
        //OA获取人员邮箱
        string PMC = ConfigurationManager.AppSettings["PMC"].ToString();
        string WXMei = ConfigurationManager.AppSettings["WXMei"].ToString();
        string Mei = ConfigurationManager.AppSettings["Mei"].ToString();
        string WXDZ = ConfigurationManager.AppSettings["WXDZ"].ToString();


        /// <summary> 
	    #endregion
        ///  将配置文件中的邮箱拆开返回LIst<string>
        /// </summary>
        /// <param name="eamil"></param>
        /// <returns></returns>
        public List<string> ShowTime(string eamil)
        {
            List<string> deamil = new List<string>();
            string[] Name = eamil.Split(',');
            for (int i = 0; i < Name.Length; i++)
            {
                deamil.Add(Name[i]);
            }
            return deamil;
        }
        public override ActionResult Index()
        {
            SetModuleId("d60a12ae-2caf-46c1-96ab-aab782a83cf7", "");
            return View();
        }
        public ActionResult GridPageListJson(string keywords, string condition, string wlname, JqGridParam jqgridparam)
        {
            try
            {
                if (wlname != "" && wlname != null && wlname != "&nbsp;")
                {
                    keywords = wlname;
                }
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetPageList(keywords, condition, ref jqgridparam);
                for (int i = 0; i < ListData.Rows.Count; i++)
                {
                    if (ListData.Rows[i]["khjq"].ToString() != "" && ListData.Rows[i]["khjq"].ToString() != "&nbsp;")
                    {
                        ListData.Rows[i]["khjq"] = Convert.ToDateTime(ListData.Rows[i]["khjq"]).ToString("yy/MM/dd");
                    }
                    if (ListData.Rows[i]["yjtime"].ToString() != "" && ListData.Rows[i]["yjtime"].ToString() != "&nbsp;")
                    {
                        ListData.Rows[i]["yjtime"] = Convert.ToDateTime(ListData.Rows[i]["yjtime"]).ToString("yy/MM/dd");
                    }
                }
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
        #region 表单视图
        [ManagerPermission(PermissionMode.Enforce)]
        /// <summary>
        /// 表单视图
        /// </summary>
        /// <returns></returns>
        /// 
        public ActionResult FormMFG()
        {
            return View();
        }

        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult FormISS()
        {
            return View();
        }
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult FormPUR()
        {
            return View();
        }
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult FormSales()
        {
            return View();
        }
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult FormFinance()
        {
            return View();
        }
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult DSSJ()
        {
            return View();
        }

        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult YXJB()
        {
            return View();
        }

        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult T_SPcl()
        {
            return View();
        }
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult FormPMC()
        {
            return View();
        }
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult YHFrom()
        {
            string UserName = ManageProvider.Provider.Current().UserName;
            ViewData["UserName"] = UserName;
            return View();
        }
        [StorageLogin]
        public ActionResult FZFrom()
        {
            string UserName = ManageProvider.Provider.Current().UserName;
            ViewData["UserName"] = UserName;
            return View();
        }
        #endregion
        public ActionResult Bind(string KeyValue)
        {
            string sql = string.Format(@"select staff,materials,equipment,tooling,fixture,sop,pfmea,gng,
             environment,safety,drawing,procedures,gngs,kzjh,ddjqad,gyfb,mbom,jmqad,xdd,pc,qdkd,qadpmc,gngg,kjrpc from PMC_ProState where sid ='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(dt.ToJson());
        }

        public string StateTo(string KeyValue, string eamil, string leix, string text, string wxeamil, string sxh, string fzeamil, List<string> list, string hss)
        {

            string UserName = "";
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
            string sql = string.Format(@" select salesord,itemnum,process from PMC_ProductionGreenLight where id='{0}'", KeyValue);
            string newlist = "";
            for (int i = 0; i < list.Count; i++)
            {
                if (i == 0)
                {
                    newlist = list[i];
                }
                else
                {
                    newlist += "," + list[i];
                }

            }
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            StringBuilder sb = new StringBuilder();
            sb.Append("<table  style=\"" + gridtableStyle + "\">");
            sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
            sb.Append("<th style='" + thStyle + "'>销售单号</th>");
            sb.Append("<th style='" + thStyle + "'>件码</th>");
            sb.Append("<th style='" + thStyle + "'>工序</th>");
            sb.Append("<th style='" + thStyle + "'>事项顺序</th>");
            sb.Append("<th style='" + thStyle + "'>绿灯项</th>");
            sb.Append("<th style='" + thStyle + "'>审批</th>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["salesord"].ToString() + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["itemnum"].ToString() + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["process"].ToString() + "</td>");
            if (sxh == "9.1")
            {
                sb.Append("<td style='" + tdStyle + "'>0-9.4</td>");
            }
            else
            {
                sb.Append("<td style='" + tdStyle + "'>" + sxh + "</td>");
            }
            if (text == "人员能力和人数都足够")
            {
                sb.Append("<td style='" + tdStyle + "'>ALL</td>");
            }
            else
            {
                sb.Append("<td style='" + tdStyle + "'>" + text + "</td>");
            }

            sb.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/PMC/PMC_ProductionGreenLight/YHFrom?KeyValue=" + KeyValue + "&UserName=" + UserName + "&leix=" + leix + "&sxh=" + sxh + "&eamil=" + wxeamil + "&fzeamil=" + fzeamil + "&list=" + newlist + " '>驳回</a></td>");
            sb.Append("</tr>");
            sb.Append("</table>");
            return sb.ToString();
        }

        public ActionResult StateUp(string KeyValue, string UserName, string text, string leix, string sxh, string eamil, string fzeamil, string list, string hss)
        {
            string[] listto = list.Split(',');
            List<string> newlist = ShowTime(fzeamil);
            for (int i = 0; i < listto.Length; i++)
            {
                newlist.Add(listto[i]);
            }
            if (leix == "" || leix == null || leix == "&nbsp;")
            {
                string sqlt = string.Format(@"  select * from PMC_LightList where sxsx='{0}'", sxh);
                DataTable dt = DataFactory.Database().FindTableBySql(sqlt);
                if (dt.Rows.Count > 0)
                {
                    leix = dt.Rows[0]["proName"].ToString();
                }
            }
            string ty = "不同意";
            string sql = string.Format(@"update PMC_ProState set {0}='{1}' where sid='{2}' ", leix, ty, KeyValue);
            string ssql = string.Format(@"update PMC_ProductionGreenLight set {0}endtime='{1}',OneName='{3}',OneText='{4}',{5}='0' where id='{2}' ", leix, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), KeyValue, UserName, text, leix);
            DataFactory.Database().FindTableBySql(sql);
            DataFactory.Database().FindTableBySql(ssql);
            #region 审批获取提交时间和完成时间计算耗时
            string sqlSxsx = "select * from pmc_lightlist where sxsx='" + sxh + "'";
            DataTable dtSxsx = DataFactory.Database().FindTableBySql(sqlSxsx);
            string sqlHs = "select DATEDIFF(Minute," + dtSxsx.Rows[0]["proName"].ToString() + "time,getdate()) as hss from [dbo].[PMC_ProductionGreenLight] where id='" + KeyValue + "' ";
            DataTable dtSxsxHs = DataFactory.Database().FindTableBySql(sqlHs);
            int number = 0;
            if (DataHelper.IsExistRows(dtSxsxHs))
            {
                number = dtSxsxHs.Rows[0]["hss"] != DBNull.Value ? Convert.ToInt32(dtSxsxHs.Rows[0]["hss"]) : 0;
            }
            #endregion

            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(ShowTime(eamil), newlist, ShowTime(Mei), null, "【开灯–完成】已耗时：" + number + "MIN：", "你的事项顺序（" + sxh + "）：已被您上级驳回,灯色：黄 </br>驳回人：" + UserName + "</br>驳回原因：" + text + "</br> <img src = 'http://10.2.50.33/Content/Images/kdxas.png'/> ");
            return Content(new JsonMessage { Message = "审批成功！" }.ToString());
        }

        public void SendEmail(string KeyValue, string num, string con, string Names, string lex, string sxh, string fzeamil, string salesord, string hss)
        {
            string img = "<img src='http://10.2.50.33/Content/Images/kdxas.png'/>";
            string times = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string sql = "select * from pmc_lightlist where qzsx='" + sxh + "'";
            DataTable dt = DataFactory.Database().FindTableBySql(sql);

            #region 驳回获取上一个完成时间距离现在的耗时
            string sqlSxsx = "select * from pmc_lightlist where sxsx='" + sxh + "'";
            DataTable dtSxsx = DataFactory.Database().FindTableBySql(sqlSxsx);
            string sqlHs = "select DATEDIFF(Minute," + dtSxsx.Rows[0]["proName"].ToString() + "endtime,GETDATE()) as hss from [dbo].[PMC_ProductionGreenLight] where id='" + KeyValue + "' ";
            DataTable dtSxsxHs = DataFactory.Database().FindTableBySql(sqlHs);
            int number = 0;
            if (DataHelper.IsExistRows(dtSxsxHs))
            {
                number = dtSxsxHs.Rows[0]["hss"] != DBNull.Value ? Convert.ToInt32(dtSxsxHs.Rows[0]["hss"]) : 0;
            }
            #endregion

            if (DataHelper.IsExistRows(dt))
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string oldNum = sxh;
                    string newNum = dt.Rows[i]["sxsx"].ToString();
                    string code = dt.Rows[i]["zrr"].ToString();
                    string[] codeSplit = code.Split(',');
                    string strReceviceEmail = "";
                    for (int k = 0; k < codeSplit.Length; k++)
                    {
                        Base_User user = DataFactory.Database().FindEntityByWhere<Base_User>(" and code='" + codeSplit[k] + "'");
                        strReceviceEmail += user.Email + ",";
                    }
                    strReceviceEmail = strReceviceEmail.TrimEnd(',');
                    string txt = StateTo(KeyValue, num, con, lex, Names, sxh, fzeamil, ShowTime(strReceviceEmail), hss);


                    string str = string.Format(@" select * from PMC_lightlist where proname='{0}'", con.ToLower());
                    DataTable st = DataFactory.Database().FindTableBySql(str);

                    //发送邮件
                    string sst = string.Format(@" select * from PMC_lightlist where sxsx='{0}'", st.Rows[0]["qzsx"].ToString());
                    DataTable td = DataFactory.Database().FindTableBySql(sst);
                    int continueCount = 0;
                    string qzsxlist = st.Rows[0]["qzsxlist"].ToString();
                    string[] qzsxlistSplit = qzsxlist.Split(',');
                    for (int o = 0; o < qzsxlistSplit.Length; o++)
                    {
                        string s1 = string.Format(@"  select proname from PMC_lightlist where sxsx='{0}'", qzsxlistSplit[o].ToString());
                        DataTable p1 = DataFactory.Database().FindTableBySql(s1);

                        string s = string.Format(@" select a.{1},b.{1} as pc,c.{1}ALL as pcALL,a.salesord,a.itemnum from PMC_ProductionGreenLight a
                                    left join PMC_ProState b on a.id=b.Sid left join PMC_ProStateALL c on a.id=c.Sid where a.id='{0}'", KeyValue, p1.Rows[0]["proname"].ToString());
                        DataTable p = DataFactory.Database().FindTableBySql(s);
                        if (p.Rows[0][0].ToString() != "1" || p.Rows[0][1].ToString() != "已同意")
                        {
                            continueCount++;//如果递归父级里面存着不满足项就不发送邮件
                        }
                    }
                    if (continueCount > 0)
                    {
                        continue;
                    }
                    string kdlk = string.Format(@" select * from PMC_ProductionGreenLight where id='{0}'", KeyValue);
                    DataTable kddt = DataFactory.Database().FindTableBySql(kdlk);
                    string typesd = "紧急";
                    if (kddt.Rows[0]["Ordertype"].ToString() == "试")
                    {
                        typesd = "立刻";
                    }
                    if (oldNum == "9.1")
                    {
                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(ShowTime(strReceviceEmail), ShowTime(PMC), ShowTime(Mei), null, salesord + " : 事项顺序（" + newNum + "）" + "【开灯-" + typesd + "】已耗时：" + number + "MIN", "请进行在开灯顺序#" + newNum + "中负责人的工作。如果你对#0-9.4的工作有疑问，请点击下面表格中的驳回按钮，没有疑问则不需要操作。</br>#" + oldNum + "审批完成时间：" + times + "</br>以下是上级审批结果：" + txt + "</br>" + img);
                    }
                    else
                    {

                        if (oldNum == "3.2")
                        {
                            string s1 = string.Format(@"  select * from PMC_ProState where sid='{0}'", KeyValue);
                            DataTable p1 = DataFactory.Database().FindTableBySql(s1);

                            if (p1.Rows[0]["mbom"].ToString() == "已同意" && p1.Rows[0]["procedures"].ToString() == "已同意")
                            {
                                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(ShowTime(strReceviceEmail), ShowTime(PMC), ShowTime(Mei), null, salesord + " : 事项顺序（" + newNum + "）" + "【开灯-" + typesd + "】已耗时：" + number + "MIN", "请进行在开灯顺序#" + newNum + "中负责人的工作。如果你对#" + oldNum + "的工作有疑问，请点击下面表格中的驳回按钮，没有疑问则不需要操作。</br>#" + oldNum + "审批完成时间：" + times + "</br>以下是上级审批结果：" + txt + "</br>" + img);

                            }
                        }
                        else
                        {
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(ShowTime(strReceviceEmail), ShowTime(PMC), ShowTime(Mei), null, salesord + " : 事项顺序（" + newNum + "）" + "【开灯-" + typesd + "】已耗时：" + number + "MIN", "请进行在开灯顺序#" + newNum + "中负责人的工作。如果你对#" + oldNum + "的工作有疑问，请点击下面表格中的驳回按钮，没有疑问则不需要操作。</br>#" + oldNum + "审批完成时间：" + times + "</br>以下是上级审批结果：" + txt + "</br>" + img);

                        }
                    }



                }
            }
        }

        public ActionResult DSUpdate(string KeyValue, string Time)
        {
            string sql = string.Format(@"update PMC_ProductionGreenLight set TimeDS='{1}' where id='{0}'", KeyValue, Time);
            DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Message = "保存成功！" }.ToString());

        }
        public ActionResult DSUpdateTo(string KeyValue)
        {
            string sql = string.Format(@" select TimeDS from  PMC_ProductionGreenLight  where id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Message = dt.Rows[0]["TimeDS"].ToString() }.ToString());

        }
        public ActionResult YXJBUpdateTo(string KeyValue)
        {
            string sql = string.Format(@" select Prioritylevel from  PMC_ProductionGreenLight  where id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Message = dt.Rows[0]["Prioritylevel"].ToString() }.ToString());

        }
        public ActionResult YXJBUpdate(string KeyValue, string Prioritylevel, string itemnum)
        {
            string sql = string.Format(@"update PMC_ProductionGreenLight set Prioritylevel='{1}' where id='{0}'", KeyValue, Prioritylevel);
            DataFactory.Database().FindTableBySql(sql);
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "mike.wang@herm-archer.com", "gray.wu@herm-archer.com", "Eric.Wang@herm-archer.com" }, null, new List<string> { "kyle.sun@herm-archer.com" }, null, "开灯优先级别变更通知", "件码：" + itemnum + "开灯优先级别调整为：" + Prioritylevel + "</br>请知悉！");
            return Content(new JsonMessage { Message = "保存成功！" }.ToString());

        }
        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <param name="num">同意1不同意0</param>
        /// <param name="con"></param>
        /// <returns></returns>
        public ActionResult CLUpdate(string KeyValue, string num, string con, string Names, string lex, string sxh, string fzeamil, string salesord, string hss, string jm)
        {
            string img = "<img src='http://10.2.50.33/Content/Images/kdxas.png'/>";
            string sqls = string.Format(@"  select {0} from PMC_ProState where Sid='{1}'", con, KeyValue);
            DataTable dts = DataFactory.Database().FindTableBySql(sqls);
            string sls = string.Format(@" select * from PMC_ProductionGreenLight where id='{0}'", KeyValue);
            DataTable ds = DataFactory.Database().FindTableBySql(sls);
            if (dts.Rows.Count > 0)
            {
                if (dts.Rows[0][0].ToString() == "已同意")
                {
                    return Content("此绿灯已同意,无需操作！");
                }
                else
                {
                    string ty = "不同意";
                    if (num == "1")
                    {


                        if (sxh == "10.1")
                        {
                            string tsqp = string.Format(@" select * from PMC_开灯确认表 where id='{0}'", KeyValue);
                            DataTable RGY = DataFactory.Database().FindTableBySql(tsqp);
                            if (RGY.Rows.Count > 0)
                            {
                                if (RGY.Rows[0]["A1"].ToString() == "2")
                                {
                                    if (RGY.Rows[0]["A2"].ToString() == "2")
                                    {

                                    }
                                    else
                                    {
                                        return Content("MFG未确认");
                                    }
                                }
                                else
                                {
                                    return Content("PMC未确认");
                                }
                                string prsql = string.Format(@"select * from PR_ApplyItem where ParentID=(select ID from PR_ApplyMaster where PRNumber='{0}')", ds.Rows[0]["PR"].ToString());
                                DataTable prdt = DataFactory.Database().FindTableBySql(prsql);
                                if (prdt.Rows.Count > 0)
                                {
                                    if (RGY.Rows[0]["A3"].ToString() == "2")
                                    {
                                        if (RGY.Rows[0]["A4"].ToString() == "2")
                                        {

                                        }
                                        else
                                        {
                                            return Content("MFG未确认");
                                        }
                                    }
                                    else
                                    {
                                        return Content("PMC未确认");
                                    }
                                }

                            }
                            else
                            {
                                return Content("PMC未确认");
                            }



                            string kh = "";
                            if (ds.Rows.Count > 0)
                            {
                                kh = ds.Rows[0]["custemname"].ToString();
                            }
                            List<string> attement = new List<string>();
                            if (true)
                            {
                                string downFileNewPath = "";//最终下载的路径
                                string fileNewPath = ""; //文件拷贝的目标路径
                                Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
                                Dictionary<int[], string> di1 = new Dictionary<int[], string>();
                                string name = "上料准备清单" + DateTime.Now.ToString("yyyyMMddhhmmss");
                                string 外径 = "";
                                string wjsql = string.Format(@"	  select * from FLow_报价明细  where 汉捷PC='{0}'", ds.Rows[0]["itemnum"].ToString());
                                DataTable wjdt = DataFactory.Database().FindTableBySql(wjsql);
                                if (wjdt.Rows.Count > 0)
                                {
                                    外径 = wjdt.Rows[0]["大径"].ToString();
                                }
                                //try
                                //{
                                //    外径 = PURCLPURBIndTo(ds.Rows[0]["itemnum"].ToString());//发布放开
                                //}
                                //catch (Exception)
                                //{

                                //}
                                di1.Add(new int[] { 0, 1 }, ds.Rows[0]["salenum"].ToString());//加工单
                                di1.Add(new int[] { 1, 1 }, ds.Rows[0]["itemnum"].ToString());//件码
                                di1.Add(new int[] { 2, 1 }, 外径);//外径


                                di1.Add(new int[] { 24, 3 }, ds.Rows[0]["OneText"].ToString());//件码
                                di1.Add(new int[] { 24, 4 }, ds.Rows[0]["Isok"].ToString());//件码
                                di1.Add(new int[] { 24, 5 }, ds.Rows[0]["pcremark"].ToString());//件码
                                di1.Add(new int[] { 24, 6 }, ds.Rows[0]["pctime"].ToString());//件码
                                di1.Add(new int[] { 24, 7 }, ds.Rows[0]["pcendtime"].ToString());//件码
                                di1.Add(new int[] { 24, 8 }, ds.Rows[0]["processdesc"].ToString());//件码
                                di1.Add(new int[] { 24, 8 }, ds.Rows[0]["OneName"].ToString());//件码
                                string ylname = "";
                                string ylsql = string.Format(@"select * from Base_FolwGL where 1=1  and 汉捷PC='{0}'   and 材料<>''  and 材料<>'&nbsp;'", ds.Rows[0]["itemnum"].ToString());
                                DataTable yldt = DataFactory.Database().FindTableBySql(ylsql);
                                if (yldt.Rows.Count > 0)
                                {
                                    ylname = yldt.Rows[0]["材料"].ToString();
                                }
                                // di1.Add(new int[] { 3, 1 }, ylname);//原料
                                int mbl = Convert.ToInt32(ds.Rows[0]["jlsl"]) + 3;
                                di1.Add(new int[] { 4, 1 }, mbl.ToString());//目标量
                                string jhs = CLPURBInd(ds.Rows[0]["itemnum"].ToString());//件码编号
                                di1.Add(new int[] { 3, 1 }, jhs);
                                StringBuilder sb = new StringBuilder();
                                string zbsql = string.Format(@" select (select top 1 devicedesc from [10.2.50.27].myoa.[dbo].T_Me_Device where device=a.device and devicedesc<>'N/A') sb,* from   [10.2.50.27].myoa.[dbo].T_Me_ProcessingData a where MeCode='{0}' and marks='1' and gdh='{1}'", ds.Rows[0]["itemnum"].ToString(), ds.Rows[0]["salenum"].ToString());
                                DataTable dt = DataFactory.Database().FindTableBySql(zbsql);
                                if (dt.Rows.Count > 0)
                                {


                                    for (int i = 0; i < dt.Rows.Count; i++)
                                    {//循环工序、将刀具、夹具赋到对应位置
                                        string gsql = string.Format(@"select  (select top 1 (select top 1 StoreId from [10.2.50.27].myoa.[dbo].T_Crib_Cell b where  a.CellId=b.ID) lb from  [10.2.50.27].myoa.[dbo].T_Crib_Tool a where toolcode like concat('%',ToolCodes,'%') )lb ,* from ( select  case when PATINDEX('%（%' , ToolCode) > 0 then replace(SUBSTRING(ToolCode ,PATINDEX('%（%' , ToolCode)+1,30),'）','') else ToolCode end as ToolCodes ,* from 
                         [10.2.50.27].myoa.[dbo].T_Me_ProcessingDataDetail where MeToolId ='{0}' ) g
                         where  ToolCodes <>'' and ToolCodes <>'N/A'", dt.Rows[i]["id"].ToString());
                                        DataTable 具 = DataFactory.Database().FindTableBySql(gsql);
                                        di1.Add(new int[] { 7 + i, 0 }, dt.Rows[i]["MeNum"].ToString());
                                        di1.Add(new int[] { 7 + i, 1 }, dt.Rows[i]["sb"].ToString());
                                        if (具.Rows.Count > 0)
                                        {
                                            string 夹具 = "";
                                            string 刀具 = "";
                                            for (int t = 0; t < 具.Rows.Count; t++)
                                            {
                                                if (具.Rows[t]["tooltype"].ToString() == "2" || 具.Rows[t]["lb"].ToString() == "2")
                                                {
                                                    夹具 += 具.Rows[t]["toolcode"].ToString() + "、";
                                                }
                                                else if (具.Rows[t]["tooltype"].ToString() == "3" || 具.Rows[t]["lb"].ToString() == "3")
                                                {
                                                    刀具 += 具.Rows[t]["toolcode"].ToString() + "、";
                                                }
                                                else
                                                {
                                                    夹具 += 具.Rows[t]["toolcode"].ToString() + "、";
                                                }

                                            }
                                            di1.Add(new int[] { 7 + i, 2 }, 夹具);
                                            di1.Add(new int[] { 7 + i, 3 }, 刀具);
                                        }
                                    }
                                    string QAsql = string.Format(@"  SELECT distinct jcgjmc FROM [10.2.50.27].MYOA.dbo.GCYW_TZCS where 1=1  and  partcode='{0}'", ds.Rows[0]["itemnum"].ToString());
                                    DataTable 检具dt = DataFactory.Database().FindTableBySql(QAsql);
                                    string 检具 = "";
                                    if (检具dt.Rows.Count > 0)
                                    {
                                        for (int i = 0; i < 检具dt.Rows.Count; i++)
                                        {
                                            检具 += 检具dt.Rows[i]["jcgjmc"].ToString() + "、";
                                        }
                                    }
                                    di1.Add(new int[] { 7, 10 }, 检具);

                                    //查询是否有PR 

                                    string prsql = string.Format(@"select * from PR_ApplyItem where ParentID=(select ID from PR_ApplyMaster where PRNumber='{0}')", ds.Rows[0]["PR"].ToString());
                                    DataTable prdt = DataFactory.Database().FindTableBySql(prsql);
                                    if (prdt.Rows.Count > 0)
                                    {
                                        for (int i = 0; i < prdt.Rows.Count; i++)
                                        {
                                            di1.Add(new int[] { 17 + i, 1 }, ds.Rows[0]["PR"].ToString());
                                            di1.Add(new int[] { 17 + i, 2 }, prdt.Rows[i]["PartNum"].ToString());
                                            di1.Add(new int[] { 17 + i, 3 }, prdt.Rows[i]["PartDesc"].ToString());

                                            string przt = string.Format(@"select * from Base_PRZT where prh='{0}' and jylr='{1}'", ds.Rows[0]["PR"].ToString(), prdt.Rows[i]["PartDesc"].ToString());
                                            //DataTable ztdt = DataFactory.Database().FindTableBySql(przt);
                                            //if (ztdt.Rows.Count > 0)
                                            //{
                                            //    di1.Add(new int[] { 17 + i, 10 }, "实际交期为：" + ztdt.Rows[0]["sjwcrq"].ToString() + "、申请人是否收货：" + ztdt.Rows[0]["statea"].ToString() == "" ? "未" : ztdt.Rows[0]["statea"].ToString());

                                            //}
                                            //else
                                            //{
                                            //    di1.Add(new int[] { 17 + i, 10 }, "实际交期为：暂未填写、申请人是否收货：" + ztdt.Rows[0]["statea"].ToString() == "" ? "未" : ztdt.Rows[0]["statea"].ToString());


                                            //}

                                        }
                                    }
                                    else
                                    {
                                        di1.Add(new int[] { 17, 1 }, "暂无PR");
                                        di1.Add(new int[] { 17, 2 }, "暂无PR");
                                        di1.Add(new int[] { 17, 3 }, "暂无PR");
                                    }

                                    string filename = "上料准备清单" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称
                                                                                                           //string 外径 =PURCLPURBIndTo(entity.itemnum);//正式


                                    //di2.Add(new int[] { 1, 0 }, dt);
                                    FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\上料准备清单.xls");
                                    downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
                                    fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
                                    fi1.CopyTo(fileNewPath, true);
                                    DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", di1, di2);
                                    attement.Add(fileNewPath);

                                }
                            }
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Peter.Tang@herm-archer.com", "allan.zhu@herm-archer.com",
                                 "kyle.sun@herm-archer.com",  "Judy.Sheng@herm-archer.com",
                                "Liufu.Pan@herm-archer.com","lingxian.shen@herm-archer.com","mike.wang@herm-archer.com","PMC@herm-archer.com", "lan.ji@herm-archer.com"
                           }, null, new List<string> { "kyle.sun@herm-archer.com" }, attement,
                                "完成通知-工单开灯（" + DateTime.Now.ToString("yyyyMMdd") + "）", "销售单号为:" + salesord + "、HAT件码为" + jm + " 、客户:" + kh + "<br/>  已经通过开灯。系统自动流转到生产排产、物流核数系统中。");

                            string sdsql = string.Format(@"update Base_FolwGL set 状态='{0}' where 汉捷PC='{1}' ", "排产中", jm);
                            DataFactory.Database().FindTableBySql(sdsql);
                            TimerTasks tt = new TimerTasks();
                            tt.DSGXXSBJ("");
                        }
                        ty = "已同意";
                        SendEmail(KeyValue, num, con, Names, lex, sxh, fzeamil, salesord, hss);
                    }

                    string sql = string.Format(@"update PMC_ProState set {0}='{1}' where sid='{2}' ", con, ty, KeyValue);
                    string ssql = string.Format(@"update PMC_ProductionGreenLight set {0}endtime='{1}' where id='{2}' ", con, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), KeyValue);
                    DataFactory.Database().FindTableBySql(sql);
                    DataFactory.Database().FindTableBySql(ssql);
                    string ys = "红";
                    if (ty == "已同意")
                    {
                        ys = "绿";
                    }
                    #region 审批获取提交时间和完成时间计算耗时
                    string sqlSxsx = "select * from pmc_lightlist where sxsx='" + sxh + "'";
                    DataTable dtSxsx = DataFactory.Database().FindTableBySql(sqlSxsx);
                    string sqlHs = "select DATEDIFF(Minute," + dtSxsx.Rows[0]["proName"].ToString() + "time," + dtSxsx.Rows[0]["proName"].ToString() + "endtime) as hss from [dbo].[PMC_ProductionGreenLight] where id='" + KeyValue + "' ";
                    DataTable dtSxsxHs = DataFactory.Database().FindTableBySql(sqlHs);
                    int number = 0;
                    if (DataHelper.IsExistRows(dtSxsxHs))
                    {
                        number = dtSxsxHs.Rows[0]["hss"] != DBNull.Value ? Convert.ToInt32(dtSxsxHs.Rows[0]["hss"]) : 0;
                    }
                    #endregion
                    string contexts = "";
                    string text = string.Format(@"select * from PMC_ProductionGreenLight where id='{0}'", KeyValue);
                    DataTable sqsdt = DataFactory.Database().FindTableBySql(text);
                    if (con == "qdkd")
                    {

                        if (sqsdt.Rows.Count > 0)
                        {
                            contexts += "件码为：" + sqsdt.Rows[0]["itemnum"].ToString() + "、客户名称：" + sqsdt.Rows[0]["custemname"].ToString() + "、交期：" + sqsdt.Rows[0]["yjtime"].ToString() + "、数量：" + sqsdt.Rows[0]["jlsl"].ToString() + "、类型：" + sqsdt.Rows[0]["Ordertype"].ToString() + "<br/>";
                        }
                    }
                    string sqlrt = string.Format(@" Insert into PMC_SCKDLS values('{0}','{1}','{2}','{3}','{4}')", DateTime.Now.ToString(), jm, salesord, sxh, ys);
                    DataFactory.Database().FindTableBySql(sqlrt);
                    if (sxh == "7.1")
                    {
                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(ShowTime(Names), ShowTime(fzeamil), ShowTime(Mei), null, salesord + " : 事项顺序（" + sxh + "）" + "【开灯–完成】已耗时：" + number + "MIN", " 开灯件码（P/C）：" + jm + "<br/>你的事项顺序（" + sxh + "）,灯色：" + ys + " <br/>SO:" + salesord + "</br>" + contexts + "</br>" + img + "");
                    }
                    else if (sxh == "8.1")
                    {
                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(ShowTime(Names), ShowTime(fzeamil), ShowTime(Mei), null, salesord + " : 事项顺序（" + sxh + "）" + "【开灯–完成】已耗时：" + number + "MIN", " 开灯件码（P/C）：" + jm + "<br/>你的事项顺序（" + sxh + "）,灯色：" + ys + " <br/>WO:" + sqsdt.Rows[0]["SaleNum"].ToString() + "</br>" + contexts + "</br>" + img + "");
                    }
                    else
                    {
                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(ShowTime(Names), ShowTime(fzeamil), ShowTime(Mei), null, salesord + " : 事项顺序（" + sxh + "）" + "【开灯–完成】已耗时：" + number + "MIN", " 开灯件码（P/C）：" + jm + "<br/>你的事项顺序（" + sxh + "）,灯色：" + ys + " </br>" + contexts + "</br>" + img + "");
                    }

                    return Content(new JsonMessage { Message = "审批成功！" }.ToString());
                }
            }
            return Content(new JsonMessage { Message = "操作失败！" }.ToString());
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <param name="eamil">批准人邮箱可多人用逗号隔开</param>
        /// <param name="leix">内容项</param>
        /// <param name="text"></param>
        /// <param name="wxeamil"></param>
        /// <param name="sxh"></param>
        /// <param name="fzeamil"></param>
        public void EmailTo(string KeyValue, string eamil, string leix, string text, string wxeamil, string sxh, string fzeamil, string msg)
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
            #region 审批获取提交时间距离现在的耗时
            string sqlSxsx = "select * from pmc_lightlist where sxsx='" + sxh + "'";
            DataTable dtSxsx = DataFactory.Database().FindTableBySql(sqlSxsx);
            string sqlHs = "select DATEDIFF(Minute," + dtSxsx.Rows[0]["proName"].ToString() + "time,GETDATE()) as hss from [dbo].[PMC_ProductionGreenLight] where id='" + KeyValue + "' ";
            DataTable dtSxsxHs = DataFactory.Database().FindTableBySql(sqlHs);
            int number = 0;
            if (DataHelper.IsExistRows(dtSxsxHs))
            {
                number = dtSxsxHs.Rows[0]["hss"] != DBNull.Value ? Convert.ToInt32(dtSxsxHs.Rows[0]["hss"]) : 0;
            }
            #endregion
            string sql = string.Format(@" select salesord,itemnum,process,DATEDIFF(Minute,CreateDate,GETDATE())/60 as hss from PMC_ProductionGreenLight where id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            StringBuilder sb = new StringBuilder();
            StringBuilder wxsb = new StringBuilder();
            sb.Append("<table  style=\"" + gridtableStyle + "\">");
            sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
            sb.Append("<th style='" + thStyle + "'>销售单号</th>");
            sb.Append("<th style='" + thStyle + "'>件码</th>");
            sb.Append("<th style='" + thStyle + "'>工序</th>");
            sb.Append("<th style='" + thStyle + "'>事项顺序</th>");
            sb.Append("<th style='" + thStyle + "'>绿灯项</th>");
            sb.Append("<th style='" + thStyle + "'>审批</th>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["salesord"].ToString() + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["itemnum"].ToString() + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["process"].ToString() + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + sxh + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + text + "</td>");

            sb.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/PMC/PMC_ProductionGreenLight/CLUpdate?KeyValue=" + KeyValue + "&num=1&con=" + leix + "&Names=" + eamil + "&lex=" + text + "&sxh=" + sxh + "&fzeamil=" + fzeamil + "&salesord=" + dt.Rows[0]["salesord"].ToString() + "&hss=" + dt.Rows[0]["hss"].ToString() + "&jm=" + dt.Rows[0]["itemnum"].ToString() + "'>同意</a>&nbsp;&nbsp;<a href='http://localhost:8083/PMC/PMC_ProductionGreenLight/FZFrom?KeyValue=" + KeyValue + "&num=2&con=" + leix + "&eamil=" + eamil + "&text=" + text + "&sxh=" + sxh + "&fzeamil=" + fzeamil + "&distype=" + leix + " '>不同意</a></td>");
            sb.Append("</tr>");
            sb.Append("</table>");

            #region 选择性发送附件
            IList<string> att = new List<string>();
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string fjMsg = "";
            if (sxh == "1.1")
            {
                Base_CommonAccessory bc = DataFactory.Database().FindEntityByWhere<Base_CommonAccessory>(" and commonid='" + KeyValue + "-EBOM'");
                if (bc.FileName != null)
                {
                    att.Add(basePath + bc.FilePath.Replace("~", ""));
                    fjMsg = "附件是EBOM副本，正本在WindChill中可以查询。";
                }
            }
            if (sxh == "2.1" || sxh == "3.1" || sxh == "3.2" || sxh == "3.3" || sxh == "3.4" || sxh == "4.3" || sxh == "4.4" || sxh == "4.5" || sxh == "5.2" || sxh == "4.1" || sxh == "4.2")
            {
                Base_CommonAccessory bc = DataFactory.Database().FindEntityByWhere<Base_CommonAccessory>(" and commonid='" + KeyValue + "-MBOM'");
                Base_CommonAccessory bcs = DataFactory.Database().FindEntityByWhere<Base_CommonAccessory>(" and commonid='" + KeyValue + "-QAD'");
                if (bc.FileName != null)
                {
                    att.Add(basePath + bc.FilePath.Replace("~", ""));
                    att.Add(basePath + bcs.FilePath.Replace("~", ""));
                    fjMsg = "附件是MBOM副本，正本在WindChill中可以查询。";
                }
            }
            #endregion

            string kdlk = string.Format(@" select * from PMC_ProductionGreenLight where id='{0}'", KeyValue);
            DataTable kddt = DataFactory.Database().FindTableBySql(kdlk);
            string typesd = "紧急";
            if (kddt.Rows[0]["Ordertype"].ToString() == "试")
            {
                typesd = "立刻";
            }
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(ShowTime(eamil), null, ShowTime(Mei), att, dt.Rows[0]["salesord"].ToString() + " : 事项顺序（" + sxh + "）" + "【开灯-" + typesd + "】已耗时：" + number + "MIN", "事项顺序【" + sxh + "】【" + text + "】灯色：黄,请审批</br>" + msg + "</br>" + fjMsg + "</br>" + sb.ToString() + "</br></br> <img src='http://10.2.50.33/Content/Images/kdxas.png'/>");


            #region 企业微信代码
            wxsb.Append("<table  style=\"" + gridtableStyle + "\">");
            wxsb.Append("<tr><td  style='font-size:11px' ></td></tr>");
            wxsb.Append("<th style='" + thStyle + "'>销售单号</th>");
            wxsb.Append("<th style='" + thStyle + "'>件码</th>");
            wxsb.Append("<th style='" + thStyle + "'>工序</th>");
            wxsb.Append("<th style='" + thStyle + "'>事项顺序</th>");
            wxsb.Append("<th style='" + thStyle + "'>绿灯项</th>");
            wxsb.Append("<th style='" + thStyle + "'>审批</th>");
            wxsb.Append("</tr>");
            wxsb.Append("<tr>");
            wxsb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["salesord"].ToString() + "</td>");
            wxsb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["itemnum"].ToString() + "</td>");
            wxsb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["process"].ToString() + "</td>");
            wxsb.Append("<td style='" + tdStyle + "'>" + sxh + "</td>");
            wxsb.Append("<td style='" + tdStyle + "'>" + text + "</td>");
            wxsb.Append("<td style='" + tdStyle + "'><a href='" + WXDZ + "PMC/PMC_ProductionGreenLight/CLUpdate?KeyValue=" + KeyValue + "&num=1&con=" + leix + "&Names=" + eamil + "&lex=" + text + "&sxh=" + sxh + "&fzeamil=" + fzeamil + "&salesord=" + dt.Rows[0]["salesord"].ToString() + "&hss=" + dt.Rows[0]["hss"].ToString() + "jm=" + dt.Rows[0]["itemnum"].ToString() + "'>同意</a>&nbsp;&nbsp;<a href='" + WXDZ + "/PMC/PMC_ProductionGreenLight/FZFrom?KeyValue=" + KeyValue + "&num=2&con=" + leix + "&eamil=" + eamil + "&text=" + text + "&sxh=" + sxh + "&fzeamil=" + fzeamil + " '>不同意</a></td>");
            wxsb.Append("</tr>");
            wxsb.Append("</table>");
            string[] WXName = wxeamil.Split(',');


            for (int i = 0; i < WXName.Length; i++)
            {
                messageHelp.SendNews(dt.Rows[0]["salesord"].ToString() + " :事项顺序（" + sxh + "）" + "【开灯-" + typesd + "】已耗时：" + number + "MIN", "紧急事件，尽快处理！", ",事项顺序【" + sxh + "】【" + text + "】灯色：黄<br/>" + wxsb.ToString() + "</br></br>", WXName[i]);
            }
            string[] Meis = WXMei.Split(',');
            for (int i = 0; i < Meis.Length; i++)
            {
                messageHelp.SendNews(dt.Rows[0]["salesord"].ToString() + " : 事项顺序（" + sxh + "）" + "【开灯-" + typesd + "】已耗时：" + number + "MIN", "紧急事件，尽快处理！", ",事项顺序【" + sxh + "】【" + text + "】灯色：黄<br/>" + wxsb.ToString() + "</br></br>", Meis[i]);
            }
            #endregion
        }

        public void EmailCW(string KeyValue, string eamil, string leix, string text, string wxeamil, string sxh, string fzeamil, string msg)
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
            #region 审批获取提交时间距离现在的耗时
            string sqlSxsx = "select * from pmc_lightlist where sxsx='" + sxh + "'";
            DataTable dtSxsx = DataFactory.Database().FindTableBySql(sqlSxsx);
            string sqlHs = "select DATEDIFF(Minute," + dtSxsx.Rows[0]["proName"].ToString() + "time,GETDATE()) as hss from [dbo].[PMC_ProductionGreenLight] where id='" + KeyValue + "' ";
            DataTable dtSxsxHs = DataFactory.Database().FindTableBySql(sqlHs);
            int number = 0;
            if (DataHelper.IsExistRows(dtSxsxHs))
            {
                number = dtSxsxHs.Rows[0]["hss"] != DBNull.Value ? Convert.ToInt32(dtSxsxHs.Rows[0]["hss"]) : 0;
            }
            #endregion
            string sql = string.Format(@" select salesord,itemnum,process,DATEDIFF(Minute,CreateDate,GETDATE())/60 as hss from PMC_ProductionGreenLight where id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            StringBuilder sb = new StringBuilder();
            StringBuilder wxsb = new StringBuilder();
            sb.Append("<table  style=\"" + gridtableStyle + "\">");
            sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
            sb.Append("<th style='" + thStyle + "'>销售单号</th>");
            sb.Append("<th style='" + thStyle + "'>件码</th>");
            sb.Append("<th style='" + thStyle + "'>工序</th>");
            sb.Append("<th style='" + thStyle + "'>事项顺序</th>");
            sb.Append("<th style='" + thStyle + "'>绿灯项</th>");
            sb.Append("<th style='" + thStyle + "'>审批</th>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["salesord"].ToString() + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["itemnum"].ToString() + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["process"].ToString() + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + sxh + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + text + "</td>");

            sb.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/PMC/PMC_ProductionGreenLight/CLUpdateCW?KeyValue=" + KeyValue + "&num=1&con=" + leix + "&Names=" + eamil + "&lex=" + text + "&sxh=" + sxh + "&fzeamil=" + fzeamil + "&salesord=" + dt.Rows[0]["salesord"].ToString() + "&hss=" + dt.Rows[0]["hss"].ToString() + "&jm=" + dt.Rows[0]["itemnum"].ToString() + "'>同意</a>&nbsp;&nbsp;<a href='http://localhost:8083/PMC/PMC_ProductionGreenLight/FZFrom?KeyValue=" + KeyValue + "&num=2&con=" + leix + "&eamil=" + eamil + "&text=" + text + "&sxh=" + sxh + "&fzeamil=" + fzeamil + "&distype=" + leix + " '>不同意</a></td>");
            sb.Append("</tr>");
            sb.Append("</table>");


            string kdlk = string.Format(@" select * from PMC_ProductionGreenLight where id='{0}'", KeyValue);
            DataTable kddt = DataFactory.Database().FindTableBySql(kdlk);
            string typesd = "紧急";
            if (kddt.Rows[0]["Ordertype"].ToString() == "试")
            {
                typesd = "立刻";
            }
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(ShowTime(eamil), null, ShowTime(Mei), null, dt.Rows[0]["salesord"].ToString() + " : 事项顺序（" + sxh + "）" + "【开灯-" + typesd + "】已耗时：" + number + "MIN", "事项顺序【" + sxh + "】【" + text + "】灯色：黄,请审批（系统会自动检查QAD状态）</br>" + msg + "</br>" + "</br>" + sb.ToString() + "</br></br> <img src='http://10.2.50.33/Content/Images/kdxas.png'/>");



        }


        public ActionResult CLUpdateCW(string KeyValue, string num, string con, string Names, string lex, string sxh, string fzeamil, string salesord, string hss, string jm)
        {
            string img = "<img src='http://10.2.50.33/Content/Images/kdxas.png'/>";
            string sqls = string.Format(@"  select {0} from PMC_ProState where Sid='{1}'", con, KeyValue);
            DataTable dts = DataFactory.Database().FindTableBySql(sqls);
            string sls = string.Format(@" select * from PMC_ProductionGreenLight where id='{0}'", KeyValue);
            DataTable ds = DataFactory.Database().FindTableBySql(sls);
            if (dts.Rows.Count > 0)
            {
                if (dts.Rows[0][0].ToString() == "已同意")
                {
                    return Content("此绿灯已同意,无需操作！");
                }
                else
                {
                    string ty = "审批中";
                    if (num == "1")
                    {
                        OA.Controllers.SalerController.DataSynWebService("Item Master");
                        Thread.Sleep(10000);
                        string sqlts = string.Format(@"select Status from [10.2.50.27].QADProd.dbo.ItemMaster where ItemNum='{0}'", jm);
                        DataTable dtt = DataFactory.Database().FindTableBySql(sqlts);

                        /*
                        条件： 显示，QAD件码信息状态，是否为AC（如附图1），
                        是AC，显示”可以直接通过“；
                        如QAD无件码信息或状态不是AC，请显示“否，请进入QAD审核件码”     
                        */
                        if (dtt.Rows.Count > 0)
                        {
                            if (dtt.Rows[0][0].ToString() == "AC" || dtt.Rows[0][0].ToString() == "ac")
                            {
                                ty = "已同意";
                                SendEmail(KeyValue, num, con, Names, lex, sxh, fzeamil, salesord, hss);
                            }

                        }


                    }
                    string contexts = "";
                    string sql = string.Format(@"update PMC_ProState set {0}='{1}' where sid='{2}' ", con, ty, KeyValue);
                    string ssql = string.Format(@"update PMC_ProductionGreenLight set {0}endtime='{1}' where id='{2}' ", con, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), KeyValue);
                    DataFactory.Database().FindTableBySql(sql);
                    DataFactory.Database().FindTableBySql(ssql);
                    string ys = "黄";
                    if (ty == "已同意")
                    {
                        ys = "绿";
                    }
                    else
                    {
                        contexts = "未将QAD的状态改为AC、请改正后点击同意、系统将会自动检查。";
                    }
                    #region 审批获取提交时间和完成时间计算耗时
                    string sqlSxsx = "select * from pmc_lightlist where sxsx='" + sxh + "'";
                    DataTable dtSxsx = DataFactory.Database().FindTableBySql(sqlSxsx);
                    string sqlHs = "select DATEDIFF(Minute," + dtSxsx.Rows[0]["proName"].ToString() + "time," + dtSxsx.Rows[0]["proName"].ToString() + "endtime) as hss from [dbo].[PMC_ProductionGreenLight] where id='" + KeyValue + "' ";
                    DataTable dtSxsxHs = DataFactory.Database().FindTableBySql(sqlHs);
                    int number = 0;
                    if (DataHelper.IsExistRows(dtSxsxHs))
                    {
                        number = dtSxsxHs.Rows[0]["hss"] != DBNull.Value ? Convert.ToInt32(dtSxsxHs.Rows[0]["hss"]) : 0;
                    }
                    #endregion

                    string text = string.Format(@"select * from PMC_ProductionGreenLight where id='{0}'", KeyValue);
                    DataTable sqsdt = DataFactory.Database().FindTableBySql(text);

                    string sqlrt = string.Format(@" Insert into PMC_SCKDLS values('{0}','{1}','{2}','{3}','{4}')", DateTime.Now.ToString(), jm, salesord, sxh, ys);
                    DataFactory.Database().FindTableBySql(sqlrt);

                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(ShowTime(Names), ShowTime(fzeamil), ShowTime(Mei), null, salesord + " : 事项顺序（" + sxh + "）" + "【开灯–完成】已耗时：" + number + "MIN", " 开灯件码（P/C）：" + jm + "<br/>你的事项顺序（" + sxh + "）,灯色：" + ys + " </br>" + contexts + "</br>" + img + "");


                    return Content(new JsonMessage { Message = "审批成功！" }.ToString());
                }
            }
            return Content(new JsonMessage { Message = "操作失败！" }.ToString());
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <param name="eamil">批准人邮箱可多人用逗号隔开</param>
        /// <param name="leix">内容项</param>
        /// <param name="text"></param>
        /// <param name="wxeamil"></param>
        /// <param name="sxh"></param>
        /// <param name="fzeamil"></param>
        public void CEOEmailTo(string KeyValue, string eamil, string leix, string text, string wxeamil, string sxh, string fzeamil, string msg, string wjr, List<string> list, string type)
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
            #region 审批获取提交时间距离现在的耗时
            string sqlSxsx = "select * from pmc_lightlist where sxsx='" + sxh + "'";
            DataTable dtSxsx = DataFactory.Database().FindTableBySql(sqlSxsx);
            string sqlHs = "select DATEDIFF(Minute," + dtSxsx.Rows[0]["proName"].ToString() + "time,GETDATE()) as hss from [dbo].[PMC_ProductionGreenLight] where id='" + KeyValue + "' ";
            DataTable dtSxsxHs = DataFactory.Database().FindTableBySql(sqlHs);
            int number = 0;
            if (DataHelper.IsExistRows(dtSxsxHs))
            {
                number = dtSxsxHs.Rows[0]["hss"] != DBNull.Value ? Convert.ToInt32(dtSxsxHs.Rows[0]["hss"]) : 0;
            }
            #endregion
            string sql = string.Format(@" select salesord,itemnum,process,DATEDIFF(Minute,CreateDate,GETDATE())/60 as hss from PMC_ProductionGreenLight where id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            StringBuilder sb = new StringBuilder();
            StringBuilder wxsb = new StringBuilder();
            sb.Append("<table  style=\"" + gridtableStyle + "\">");
            sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
            sb.Append("<th style='" + thStyle + "'>销售单号</th>");
            sb.Append("<th style='" + thStyle + "'>件码</th>");
            sb.Append("<th style='" + thStyle + "'>工序</th>");
            sb.Append("<th style='" + thStyle + "'>事项顺序</th>");
            sb.Append("<th style='" + thStyle + "'>绿灯项</th>");
            sb.Append("<th style='" + thStyle + "'>审批</th>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["salesord"].ToString() + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["itemnum"].ToString() + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["process"].ToString() + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + sxh + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + text + "</td>");

            sb.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/PMC/PMC_ProductionGreenLight/CLUpdate?KeyValue=" + KeyValue + "&num=1&con=" + leix + "&Names=" + eamil + "&lex=" + text + "&sxh=" + sxh + "&fzeamil=" + fzeamil + "&salesord=" + dt.Rows[0]["salesord"].ToString() + "&hss=" + dt.Rows[0]["hss"].ToString() + "&jm=" + dt.Rows[0]["itemnum"].ToString() + "'>同意</a>&nbsp;&nbsp;<a href='http://localhost:8083/PMC/PMC_ProductionGreenLight/FZFrom?KeyValue=" + KeyValue + "&num=2&con=" + leix + "&eamil=" + eamil + "&text=" + text + "&sxh=" + sxh + "&fzeamil=" + fzeamil + "&distype=" + type + " '>不同意</a></td>");
            sb.Append("</tr>");
            sb.Append("</table>");

            #region 选择性发送附件
            IList<string> att = new List<string>();
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string fjMsg = "";
            if (sxh == "1.1")
            {
                Base_CommonAccessory bc = DataFactory.Database().FindEntityByWhere<Base_CommonAccessory>(" and commonid='" + KeyValue + "-EBOM'");
                Base_CommonAccessory bc2 = DataFactory.Database().FindEntityByWhere<Base_CommonAccessory>(" and commonid='" + KeyValue + "-QAD'");
                Base_CommonAccessory bc3 = DataFactory.Database().FindEntityByWhere<Base_CommonAccessory>(" and commonid='" + KeyValue + "-SQS'");
                if (bc.FileName != null)
                {
                    att.Add(basePath + bc.FilePath.Replace("~/", "").Replace("/", "\\"));
                    fjMsg += "附件是EBOM副本，文件路径: " + basePath + bc.FilePath.Replace("~/", "").Replace("/", "\\") + "<br/>";
                }
                if (bc2.FileName != null)
                {
                    att.Add(basePath + bc2.FilePath.Replace("~", "").Replace("/", "\\"));
                    fjMsg += "汉捷文件副本，文件路径: " + basePath + bc2.FilePath.Replace("~/", "").Replace("/", "\\") + "<br/>";
                }
                if (bc3.FileName != null)
                {
                    att.Add(basePath + bc3.FilePath.Replace("~", "").Replace("/", "\\"));
                    fjMsg += "客户文件副本，文件路径: " + basePath + bc3.FilePath.Replace("~/", "").Replace("/", "\\") + "<br/>";
                }
                string sqls = string.Format("insert into PMC_路径表 values('{0}','{1}','{2}','{3}','{4}','{5}')", dt.Rows[0]["itemnum"].ToString(), basePath + bc.FilePath.Replace("~/", "").Replace("/", "\\"), DateTime.Now, leix, KeyValue, sxh);
                DataFactory.Database().FindTableBySql(sqls);
                sqls = string.Format("insert into PMC_路径表 values('{0}','{1}','{2}','{3}','{4}','{5}')", dt.Rows[0]["itemnum"].ToString(), basePath + bc2.FilePath.Replace("~/", "").Replace("/", "\\"), DateTime.Now, leix, KeyValue, sxh);
                DataFactory.Database().FindTableBySql(sqls);
                sqls = string.Format("insert into PMC_路径表 values('{0}','{1}','{2}','{3}','{4}','{5}')", dt.Rows[0]["itemnum"].ToString(), basePath + bc3.FilePath.Replace("~/", "").Replace("/", "\\"), DateTime.Now, leix, KeyValue, sxh);
                DataFactory.Database().FindTableBySql(sqls);
            }
            if (sxh == "2.1")
            {
                att.Add(msg);
                fjMsg += "附件是mbom副本，文件路径:" + msg + "<br/>";
                att.Add(wjr);
                fjMsg += "附件是加工链副本，文件路径:" + wjr + "<br/>";
            }
            if (sxh == "2.2")
            {
                att.Add(msg);
                fjMsg += "附件是加工3D及对比报告副本，文件路径:" + msg + "<br/>";
            }
            if (sxh == "3.1")
            {
                foreach (var item in list)
                {
                    att.Add(item);
                    fjMsg += "附件是PFMEA副本，文件路径:" + item + "<br/>";
                    string sqls = string.Format("insert into PMC_路径表 values('{0}','{1}','{2}','{3}','{4}','{5}')", dt.Rows[0]["itemnum"].ToString(), item, DateTime.Now, leix, KeyValue, sxh);
                    DataFactory.Database().FindTableBySql(sqls);
                }
            }
            if (sxh == "3.2")
            {
                foreach (var item in list)
                {
                    att.Add(item);
                    fjMsg += "附件是设备夹具工装预警清单、控制计划副本，文件路径:" + item + "<br/>";
                    string sqls = string.Format("insert into PMC_路径表 values('{0}','{1}','{2}','{3}','{4}','{5}')", dt.Rows[0]["itemnum"].ToString(), item, DateTime.Now, leix, KeyValue, sxh);
                    DataFactory.Database().FindTableBySql(sqls);
                }
            }
            if (sxh == "4.1")
            {
                foreach (var item in list)
                {
                    if (item.Contains("工艺卡"))
                    {
                        att.Add(item);
                        fjMsg += "附件是工艺卡副本，文件路径:" + item + "<br/>";

                    }
                    string sqls = string.Format("insert into PMC_路径表 values('{0}','{1}','{2}','{3}','{4}','{5}')", dt.Rows[0]["itemnum"].ToString(), item, DateTime.Now, leix, KeyValue, sxh);
                    DataFactory.Database().FindTableBySql(sqls);
                }

            }
            if (sxh == "2.3")
            {

                att.Add(msg);
                fjMsg += "附件是检具副本，文件路径: " + msg + "<br/>";
                string sqls = string.Format("insert into PMC_路径表 values('{0}','{1}','{2}','{3}','{4}','{5}')", dt.Rows[0]["itemnum"].ToString(), msg, DateTime.Now, leix, KeyValue, sxh);
                DataFactory.Database().FindTableBySql(sqls);

            }

            #endregion
            List<string> cs = ShowTime(Mei);
            string kdlk = string.Format(@" select * from PMC_ProductionGreenLight where id='{0}'", KeyValue);
            DataTable kddt = DataFactory.Database().FindTableBySql(kdlk);
            string typesd = "紧急";
            if (kddt.Rows[0]["Ordertype"].ToString() == "试")
            {
                typesd = "立刻";
            }
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Peter.Tang@herm-archer.com" }, null, new List<string> { "kyle.sun@herm-archer.com" }, att, dt.Rows[0]["salesord"].ToString() + " : 事项顺序（" + sxh + "）" + "【开灯-" + typesd + "】已耗时：" + number + "MIN", "事项顺序【" + sxh + "】【" + text + "】灯色：黄,请审批</br></br>" + fjMsg + "</br>" + sb.ToString() + "</br></br> <img src='http://10.2.50.33/Content/Images/kdxas.png'/>");



        }

        public void FileTo(string KeyValue, string leix, string sxh, string msg, string wjr, List<string> list)
        {
            string sql = string.Format(@" select salesord,itemnum,process,DATEDIFF(Minute,CreateDate,GETDATE())/60 as hss from PMC_ProductionGreenLight where id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            #region 选择性发送附件
            IList<string> att = new List<string>();
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string fjMsg = "";
            if (sxh == "1.1")
            {
                Base_CommonAccessory bc = DataFactory.Database().FindEntityByWhere<Base_CommonAccessory>(" and commonid='" + KeyValue + "-EBOM'");
                Base_CommonAccessory bc2 = DataFactory.Database().FindEntityByWhere<Base_CommonAccessory>(" and commonid='" + KeyValue + "-QAD'");
                Base_CommonAccessory bc3 = DataFactory.Database().FindEntityByWhere<Base_CommonAccessory>(" and commonid='" + KeyValue + "-SQS'");
                string sqls = "";
                if (bc.FileName != null)
                {
                    sqls = string.Format("insert into PMC_路径表 values('{0}','{1}','{2}','{3}','{4}','{5}')", dt.Rows[0]["itemnum"].ToString(), basePath + bc.FilePath.Replace("~/", "").Replace("/", "\\"), DateTime.Now, leix, KeyValue, sxh);
                    DataFactory.Database().FindTableBySql(sqls);
                }
                if (bc2.FileName != null)
                {
                    sqls = string.Format("insert into PMC_路径表 values('{0}','{1}','{2}','{3}','{4}','{5}')", dt.Rows[0]["itemnum"].ToString(), basePath + bc2.FilePath.Replace("~/", "").Replace("/", "\\"), DateTime.Now, leix, KeyValue, sxh);
                    DataFactory.Database().FindTableBySql(sqls);
                }
                if (bc3.FileName != null)
                {
                    sqls = string.Format("insert into PMC_路径表 values('{0}','{1}','{2}','{3}','{4}','{5}')", dt.Rows[0]["itemnum"].ToString(), basePath + bc3.FilePath.Replace("~/", "").Replace("/", "\\"), DateTime.Now, leix, KeyValue, sxh);
                    DataFactory.Database().FindTableBySql(sqls);
                }



            }
            if (sxh == "2.1")
            {
                string sqls = string.Format("insert into PMC_路径表 values('{0}','{1}','{2}','{3}','{4}','{5}')", dt.Rows[0]["itemnum"].ToString(), msg, DateTime.Now, leix, KeyValue, sxh);
                DataFactory.Database().FindTableBySql(sqls);
                sqls = string.Format("insert into PMC_路径表 values('{0}','{1}','{2}','{3}','{4}','{5}')", dt.Rows[0]["itemnum"].ToString(), wjr, DateTime.Now, leix, KeyValue, sxh);
                DataFactory.Database().FindTableBySql(sqls);
            }
            if (sxh == "2.2")
            {
                string sqls = string.Format("insert into PMC_路径表 values('{0}','{1}','{2}','{3}','{4}','{5}')", dt.Rows[0]["itemnum"].ToString(), msg, DateTime.Now, leix, KeyValue, sxh);
                DataFactory.Database().FindTableBySql(sqls);
            }
            if (sxh == "3.1")
            {
                foreach (var item in list)
                {
                    fjMsg += "附件是PFMEA副本，文件路径:" + item + "<br/>";
                    string sqls = string.Format("insert into PMC_路径表 values('{0}','{1}','{2}','{3}','{4}','{5}')", dt.Rows[0]["itemnum"].ToString(), item, DateTime.Now, leix, KeyValue, sxh);
                    DataFactory.Database().FindTableBySql(sqls);
                }
            }
            if (sxh == "3.2")
            {
                foreach (var item in list)
                {
                    att.Add(item);
                    fjMsg += "附件是设备夹具工装预警清单、控制计划副本，文件路径:" + item + "<br/>";
                    string sqls = string.Format("insert into PMC_路径表 values('{0}','{1}','{2}','{3}','{4}','{5}')", dt.Rows[0]["itemnum"].ToString(), item, DateTime.Now, leix, KeyValue, sxh);
                    DataFactory.Database().FindTableBySql(sqls);
                }
            }
            if (sxh == "4.1")
            {
                foreach (var item in list)
                {
                    string sqls = string.Format("insert into PMC_路径表 values('{0}','{1}','{2}','{3}','{4}','{5}')", dt.Rows[0]["itemnum"].ToString(), item, DateTime.Now, leix, KeyValue, sxh);
                    DataFactory.Database().FindTableBySql(sqls);
                }

            }
            if (sxh == "2.3")
            {

                string sqls = string.Format("insert into PMC_路径表 values('{0}','{1}','{2}','{3}','{4}','{5}')", dt.Rows[0]["itemnum"].ToString(), msg, DateTime.Now, leix, KeyValue, sxh);
                DataFactory.Database().FindTableBySql(sqls);

            }

            #endregion
        }
        //上级驳回
        public ActionResult BindEamil(string KeyValue, string con, string eamil, string sxh, string fzeamil, string UserName, string text, string sb, string distype)
        {
            string type = "";
            if (distype != "")
            {
                type = distype;
            }
            if (con != "")
            {
                type = con;
            }
            if (type == "")
            {
                type = "pc";
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "CEO生产开灯为空通知紧急", "你的事项顺序（" + sxh + "）,灯色：红 </br>驳回人：" + UserName + "</br>驳回原因：" + text + "</br> ");
                return Content(new JsonMessage { Message = "审批成功！" }.ToString());
            }
            string sql = string.Format(@"update PMC_ProState set {0}='{1}' where sid='{2}' ", type, "不同意", KeyValue);
            string ssql = string.Format(@"update PMC_ProductionGreenLight set {0}=2,{0}endtime='{1}',TwoName='{3}',TwoText='{4}' where id='{2}' ", type, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), KeyValue, UserName, text);
            DataFactory.Database().FindTableBySql(sql);
            DataFactory.Database().FindTableBySql(ssql);
            string ys = "红";
            string[] emails = eamil.Split(',');
            string[] fzeamils = fzeamil.Split(',');
            string[] Meis = Mei.Split(',');
            string sqlLoad = string.Format("select * from PMC_ProductionGreenLight where id='{0}'", KeyValue);
            PMC_ProductionGreenLight entity = DataFactory.Database().FindEntityBySql<PMC_ProductionGreenLight>(sqlLoad);
            //99-0007 : 事项顺序（1.1）
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(emails, fzeamils, Meis, null, entity.salesord + " : 事项顺序（" + sxh + "）【开灯–驳回】：", "你的事项顺序（" + sxh + "）,灯色：" + ys + " </br>驳回人：" + UserName + "</br>驳回原因：" + text + "</br> <img src = 'http://10.2.50.33/Content/Images/kdxas.png'/> " + sb);
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, entity.salesord + " : 事项顺序（" + sxh + "）【开灯–驳回】：", "你的事项顺序（" + sxh + "）,灯色：" + ys + " </br>驳回人：" + UserName + "</br>驳回原因：" + text + "</br> <img src = 'http://10.2.50.33/Content/Images/kdxas.png'/> " + sb);
            return Content(new JsonMessage { Message = "审批成功！" }.ToString());
        }

        public void DSBind(string keyValue, PMC_ProductionGreenLight entity)
        {
            #region 定时代码
            string sqssl = string.Format("delete from PMC_DSFSYJ where mainid='{0}'", keyValue);
            DataFactory.Database().FindTableBySql(sqssl);
            PMC_DSFSYJ sd = new PMC_DSFSYJ();
            sd.id = Guid.NewGuid().ToString();
            sd.mainid = keyValue;
            sd.salesord = entity.salesord;
            sd.itemnum = entity.itemnum;
            sd.process = entity.process;
            sd.salenum = entity.salenum;
            sd.ordertype = entity.Ordertype;
            sd.prioritylevel = entity.Prioritylevel;
            //sd.zhs = entity.;
            sd.qdkd = entity.qdkd.ToString();
            sd.drawing = entity.drawing.ToString();
            sd.mbom = entity.mbom.ToString();
            sd.gng = entity.gng.ToString();
            sd.gngg = entity.gngg.ToString();
            sd.procedures = entity.procedures.ToString();

            sd.gyfb = entity.gyfb.ToString();
            sd.pfmea = entity.pfmea.ToString();
            sd.jmqad = entity.jmqad.ToString();
            sd.xdd = entity.xdd.ToString();
            sd.ddjqad = entity.ddjqad.ToString();
            sd.materials = entity.materials.ToString();
            sd.qadpmc = entity.qadpmc.ToString();
            sd.kjrpc = entity.kjrpc.ToString();
            sd.staff = entity.staff.ToString();
            DataFactory.Database().Insert<PMC_DSFSYJ>(sd);
            #endregion
        }

        #region 提交邮件，第一部分

        public PMC_ProState InitSubmit(PMC_ProState prost, PMC_ProStateALL prostall)
        {
            #region 初始化
            if (prost.qdkd == "" || prost.qdkd == null)
            {
                prost.qdkd = "申请中";
            }
            if (prost.qadpmc == "" || prost.qadpmc == null)
            {
                prost.qadpmc = "申请中";
            }
            if (prost.kjrpc == "" || prost.kjrpc == null)
            {
                prost.kjrpc = "申请中";
            }
            if (prost.gng == "" || prost.gng == null)
            {
                prost.gng = "申请中";
            }
            if (prost.gngs == "" || prost.gngs == null)
            {
                prost.gngs = "申请中";
            }
            if (prost.gyfb == "" || prost.gyfb == null)
            {
                prost.gyfb = "申请中";
            }
            if (prost.jmqad == "" || prost.jmqad == null)
            {
                prost.jmqad = "申请中";
            }
            if (prost.materials == "" || prost.materials == null)
            {
                prost.materials = "申请中";
            }
            if (prost.mbom == "" || prost.mbom == null)
            {
                prost.mbom = "申请中";
            }
            if (prost.pc == "" || prost.pc == null)
            {
                prost.pc = "申请中";
            }
            if (prost.pfmea == "" || prost.pfmea == null)
            {
                prost.pfmea = "申请中";
            }
            if (prost.procedures == "" || prost.procedures == null)
            {
                prost.procedures = "申请中";
            }
            if (prost.safety == "" || prost.safety == null)
            {
                prost.safety = "申请中";
            }
            if (prost.sop == "" || prost.sop == null)
            {
                prost.sop = "申请中";
            }
            if (prost.staff == "" || prost.staff == null)
            {
                prost.staff = "申请中";
            }
            if (prost.tooling == "" || prost.tooling == null)
            {
                prost.tooling = "申请中";
            }
            if (prost.ddjqad == "" || prost.ddjqad == null)
            {
                prost.ddjqad = "申请中";
            }
            if (prost.drawing == "" || prost.drawing == null)
            {
                prost.drawing = "申请中";
            }
            if (prost.environment == "" || prost.environment == null)
            {
                prost.environment = "申请中";
            }
            if (prost.equipment == "" || prost.equipment == null)
            {
                prost.equipment = "申请中";
            }
            if (prost.fixture == "" || prost.fixture == null)
            {
                prost.fixture = "申请中";
            }
            if (prost.kzjh == "" || prost.kzjh == null)
            {
                prost.kzjh = "申请中";
            }
            if (prost.xdd == "" || prost.xdd == null)
            {
                prost.xdd = "申请中";
            }
            if (prost.gngg == "" || prost.gngg == null)
            {
                prost.gngg = "申请中";
            }
            #endregion

            #region 初始化返工同意数据
            if (prostall.qdkdALL == "0")
            {
                prost.qdkd = "已同意";
            }
            if (prostall.qadpmcALL == "0")
            {
                prost.qadpmc = "已同意";
            }
            if (prostall.kjrpcALL == "0")
            {
                prost.kjrpc = "已同意";
            }
            if (prostall.gngALL == "0")
            {
                prost.gng = "已同意";
            }
            if (prostall.gngsALL == "0")
            {
                prost.gngs = "已同意";
            }
            if (prostall.gyfbALL == "0")
            {
                prost.gyfb = "已同意";
            }
            if (prostall.jmqadALL == "0")
            {
                prost.jmqad = "已同意";
            }
            if (prostall.materialsALL == "0")
            {
                prost.materials = "已同意";
            }
            if (prostall.mbomALL == "0")
            {
                prost.mbom = "已同意";
            }

            if (prostall.pfmeaALL == "0")
            {
                prost.pfmea = "已同意";
            }
            if (prostall.proceduresALL == "0")
            {
                prost.procedures = "已同意";
            }
            if (prostall.safetyALL == "0")
            {
                prost.safety = "已同意";
            }
            if (prostall.sopALL == "0")
            {
                prost.sop = "已同意";
            }
            if (prostall.staffALL == "0")
            {
                prost.staff = "已同意";
            }
            if (prostall.toolingALL == "0")
            {
                prost.tooling = "已同意";
            }
            if (prostall.ddjqadALL == "0")
            {
                prost.ddjqad = "已同意";
            }
            if (prostall.drawingALL == "0")
            {
                prost.drawing = "已同意";
            }
            if (prostall.environmentALL == "0")
            {
                prost.environment = "已同意";
            }
            if (prostall.equipmentALL == "0")
            {
                prost.equipment = "已同意";
            }
            if (prostall.fixtureALL == "0")
            {
                prost.fixture = "已同意";
            }
            if (prostall.kzjhALL == "0")
            {
                prost.kzjh = "已同意";
            }
            if (prostall.xddALL == "0")
            {
                prost.xdd = "已同意";
            }
            if (prostall.gnggALL == "0")
            {
                prost.gngg = "已同意";
            }
            #endregion
            return prost;
        }
        public PMC_ProductionGreenLight InitSubmitLight(PMC_ProductionGreenLight prost, PMC_ProStateALL prostall)
        {
            #region 初始化返工同意数据
            if (prostall.qdkdALL == "0")
            {
                prost.qdkd = 1;
            }
            if (prostall.qadpmcALL == "0")
            {
                prost.qadpmc = 1;
            }
            if (prostall.kjrpcALL == "0")
            {
                prost.kjrpc = 1;
            }
            if (prostall.gngALL == "0")
            {
                prost.gng = 1;
            }

            if (prostall.gyfbALL == "0")
            {
                prost.gyfb = 1;
            }
            if (prostall.jmqadALL == "0")
            {
                prost.jmqad = 1;
            }
            if (prostall.materialsALL == "0")
            {
                prost.materials = 1;
            }
            if (prostall.mbomALL == "0")
            {
                prost.mbom = 1;
            }

            if (prostall.pfmeaALL == "0")
            {
                prost.pfmea = 1;
            }
            if (prostall.proceduresALL == "0")
            {
                prost.procedures = 1;
            }
            if (prostall.safetyALL == "0")
            {
                prost.safety = 1;
            }

            if (prostall.staffALL == "0")
            {
                prost.staff = 1;
            }

            if (prostall.ddjqadALL == "0")
            {
                prost.ddjqad = 1;
            }
            if (prostall.drawingALL == "0")
            {
                prost.drawing = 1;
            }
            if (prostall.environmentALL == "0")
            {
                prost.environment = 1;
            }
            if (prostall.equipmentALL == "0")
            {
                prost.equipment = 1;
            }


            if (prostall.xddALL == "0")
            {
                prost.xdd = 1;
            }
            if (prostall.gnggALL == "0")
            {
                prost.gngg = 1;
            }
            #endregion
            return prost;
        }
        /// <summary>
        /// 定时发送邮件
        /// </summary>
        public void DSSetSubmitForm(int Dsyj)
        {
            if (Dsyj < 10)
            {
                Dsyj = Dsyj * 60;
            }
            string sql = string.Format(@"select id from PMC_ProductionGreenLight where state='0' and TimeDS='{0}'  and kjrpc=0 and yjtime >'2022-03-01'", Dsyj);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    PMC_ProductionGreenLight entity = repositoryfactory.Repository().FindEntity(dt.Rows[i]["id"].ToString());//获取没更新之前实体对象
                    PMC_ProductionGreenLight Oldentity = repositoryfactory.Repository().FindEntity(dt.Rows[i]["id"].ToString());//获取没更新之前实体对象
                    PMC_ProState pc = DataFactory.Database().FindEntityByWhere<PMC_ProState>(" and Sid='" + dt.Rows[i]["id"].ToString() + "'");
                    List<string> li = new List<string>();
                    li.Add("materials");
                    li.Add("xdd");
                    li.Add("gngs");
                    li.Add("gng");
                    li.Add("gngg");
                    li.Add("qdkd");
                    li.Add("qadpmc");
                    li.Add("kjrpc");
                    li.Add("staff");
                    li.Add("environment");
                    li.Add("safety");
                    li.Add("equipment");
                    li.Add("gyfb");
                    li.Add("tooling");
                    li.Add("fixture");
                    li.Add("sop");
                    li.Add("pfmea");
                    li.Add("procedures");
                    li.Add("kzjh");
                    li.Add("ddjqad");
                    li.Add("drawing");
                    li.Add("mbom");
                    li.Add("jmqad");
                    string sqlTime = string.Format(@" select salesord,itemnum,process,DATEDIFF(Minute,CreateDate,GETDATE())/60 as hss from PMC_ProductionGreenLight where id='{0}'", dt.Rows[i]["id"].ToString());
                    DataTable dtTime = DataFactory.Database().FindTableBySql(sqlTime.ToString());
                    SetSubmitFormTo(entity, Oldentity, pc, dt.Rows[i]["id"].ToString(), li, dtTime.Rows[0]["hss"].ToString());
                }
            }

        }
        public void SetSubmitFormTo(PMC_ProductionGreenLight entity, PMC_ProductionGreenLight Oldentity, PMC_ProState pc, string KeyValue, List<string> li, string hss)
        {
            PropertyInfo[] pi = entity.GetType().GetProperties();
            System.Reflection.PropertyInfo[] properties = entity.GetType().GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
            System.Reflection.PropertyInfo[] propertiesOld = Oldentity.GetType().GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
            System.Reflection.PropertyInfo[] propertiesPc = pc.GetType().GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
            foreach (System.Reflection.PropertyInfo item in properties)
            {
                string name = item.Name;
                for (int k = 0; k < li.Count; k++)
                {
                    if (name == li[k])
                    {
                        #region 方法
                        if (item.PropertyType.FullName.Contains("Int"))
                        {
                            if (Convert.ToInt32(item.GetValue(entity, null)) == 1)
                            {
                                foreach (System.Reflection.PropertyInfo itemSon in properties)
                                {
                                    if (itemSon.Name == name + "time")
                                    {
                                        foreach (System.Reflection.PropertyInfo itemOld in propertiesOld)
                                        {
                                            if (itemOld.Name == itemSon.Name)
                                            {
                                                if (Convert.ToString(itemOld.GetValue(Oldentity, null)) == "")
                                                {
                                                    itemSon.SetValue(entity, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                                                }
                                                else
                                                {
                                                    itemSon.SetValue(entity, Convert.ToString(itemOld.GetValue(Oldentity, null)));
                                                }
                                                break;
                                            }
                                        }
                                        break;
                                    }
                                }

                                foreach (System.Reflection.PropertyInfo itemPc in propertiesPc)
                                {
                                    if (itemPc.Name == name)
                                    {
                                        if (Convert.ToString(itemPc.GetValue(pc, null)) == "已同意")
                                        {
                                            itemPc.SetValue(pc, "已同意");
                                        }
                                        else
                                        {
                                            itemPc.SetValue(pc, "审批中");
                                            string sql = "select * from pmc_lightlist where proname='" + name.ToLower() + "'";
                                            DataTable dt = DataFactory.Database().FindTableBySql(sql);
                                            //if (dt.Rows[0]["DSYJ"].ToString()== Dsyj)
                                            //{
                                            string code = dt.Rows[0]["pzr"].ToString();
                                            string[] codeSplit = code.Split(',');
                                            string strReceviceEmail = "";

                                            string strWxAccount = "";
                                            for (int i = 0; i < codeSplit.Length; i++)
                                            {
                                                Base_User user = DataFactory.Database().FindEntityByWhere<Base_User>(" and code='" + codeSplit[i] + "'");
                                                strReceviceEmail += user.Email + ",";
                                                strWxAccount += user.Account + ",";
                                            }
                                            strReceviceEmail = strReceviceEmail.TrimEnd(',');
                                            strWxAccount = strWxAccount.TrimEnd(',');
                                            string strSendEmail = "";
                                            string codeSend = dt.Rows[0]["zrr"].ToString();
                                            string[] codeSendSplit = codeSend.Split(',');
                                            for (int i = 0; i < codeSendSplit.Length; i++)
                                            {
                                                Base_User user = DataFactory.Database().FindEntityByWhere<Base_User>(" and code='" + codeSendSplit[i] + "'");
                                                strSendEmail += user.Email + ",";
                                            }
                                            strSendEmail = strSendEmail.TrimEnd(',');
                                            string str = string.Format(@"select * from PMC_ProductionGreenLight where id='{0}'", KeyValue);
                                            DataTable list = DataFactory.Database().FindTableBySql(str);

                                            #region 财务自动过灯
                                            int finCount = 0;
                                            string sqlFIN = string.Format(@" select salesord,itemnum,process,DATEDIFF(Minute,CreateDate,GETDATE())/60 as hss from PMC_ProductionGreenLight where id='{0}'", KeyValue);
                                            DataTable dtFIN = DataFactory.Database().FindTableBySql(sqlFIN.ToString());
                                            //5.1下销售订单
                                            if (name.ToLower() == "ddjqad")
                                            {
                                                finCount++;
                                                string ssql = string.Format(@"select a.* from [10.2.50.27].MYOA.[dbo].T_SaleOrderForm a
                                     left join [10.2.50.27].MYOA.[dbo].T_SaleOrderDetail b on a.ID=b.FormId  where OrderNo='{0}' and HAT_Code='{1}'", list.Rows[0]["salesord"].ToString(), list.Rows[0]["itemnum"].ToString());
                                                DataTable ddt = DataFactory.Database().FindTableBySql(ssql);
                                                if (ddt.Rows.Count > 0)
                                                {
                                                    //KeyValue=" + KeyValue + "&num=1&con=" + leix + "&Names=" + eamil + "&lex=" + text + "&sxh=" + sxh + "&fzeamil=" + fzeamil + "&salesord=" + dt.Rows[0]["salesord"].ToString() + "&hss=" + dt.Rows[0]["hss"].ToString()+"&jm="+ dt.Rows[0]["itemnum"].ToString()+ "'
                                                    //string KeyValue, string eamil, string leix, string text, string wxeamil, string sxh, string fzeamil, string msg

                                                    CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFIN.Rows[0]["salesord"].ToString(), dtFIN.Rows[0]["hss"].ToString(), dtFIN.Rows[0]["itemnum"].ToString());
                                                    itemPc.SetValue(pc, "已同意");
                                                    Thread.Sleep(3000);
                                                    //EmailTo(KeyValue, strReceviceEmail, name.ToLower(), dt.Rows[0]["nr"].ToString(), strWxAccount, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "<span  style='color:red'>系统已替您查询，条件已满足，请点击同意！</span>");
                                                    break;
                                                }
                                                else
                                                {
                                                    BindEamil(KeyValue, name.ToLower(), strReceviceEmail, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "沈玲贤", "QAD暂无数据!", "", name.ToLower());
                                                    itemPc.SetValue(pc, "不同意");
                                                    break;
                                                }
                                            }


                                            if (name.ToLower() == "xdd")
                                            {
                                                finCount++;
                                                string ssql = string.Format(@"select a.* from [10.2.50.27].MYOA.[dbo].T_SaleOrderForm a
                                     left join [10.2.50.27].MYOA.[dbo].T_SaleOrderDetail b on a.ID=b.FormId  where OrderNo='{0}' and HAT_Code='{1}'", list.Rows[0]["salesord"].ToString(), list.Rows[0]["itemnum"].ToString());
                                                DataTable ddt = DataFactory.Database().FindTableBySql(ssql);
                                                if (ddt.Rows.Count > 0)
                                                {
                                                    //KeyValue=" + KeyValue + "&num=1&con=" + leix + "&Names=" + eamil + "&lex=" + text + "&sxh=" + sxh + "&fzeamil=" + fzeamil + "&salesord=" + dt.Rows[0]["salesord"].ToString() + "&hss=" + dt.Rows[0]["hss"].ToString()+"&jm="+ dt.Rows[0]["itemnum"].ToString()+ "'
                                                    //string KeyValue, string eamil, string leix, string text, string wxeamil, string sxh, string fzeamil, string msg

                                                    CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFIN.Rows[0]["salesord"].ToString(), dtFIN.Rows[0]["hss"].ToString(), dtFIN.Rows[0]["itemnum"].ToString());
                                                    itemPc.SetValue(pc, "已同意");
                                                    Thread.Sleep(3000);
                                                    //EmailTo(KeyValue, strReceviceEmail, name.ToLower(), dt.Rows[0]["nr"].ToString(), strWxAccount, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "<span  style='color:red'>系统已替您查询，条件已满足，请点击同意！</span>");
                                                    break;
                                                }
                                                else
                                                {
                                                    BindEamil(KeyValue, name.ToLower(), strReceviceEmail, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "沈玲贤", "QAD暂无数据!", "", name.ToLower());
                                                    itemPc.SetValue(pc, "不同意");
                                                    break;
                                                }
                                            }
                                            //4.1件码进QAD
                                            // || name.ToLower() == "gyfb"
                                            if (name.ToLower() == "jmqad")
                                            {
                                                finCount++;
                                                OA.Controllers.SalerController.DataSynWebService("Item Master");
                                                Thread.Sleep(10000);
                                                string sqlts = string.Format(@"select Status from [10.2.50.27].QADProd.dbo.ItemMaster where ItemNum='{0}'", list.Rows[0]["itemnum"].ToString());
                                                DataTable dtt = DataFactory.Database().FindTableBySql(sqlts);

                                                if (DataHelper.IsExistRows(dtt))
                                                {
                                                    /*
                                                    条件： 显示，QAD件码信息状态，是否为AC（如附图1），
                                                    是AC，显示”可以直接通过“；
                                                    如QAD无件码信息或状态不是AC，请显示“否，请进入QAD审核件码”     
                                                    */
                                                    if (dtt.Rows[0][0].ToString() == "AC")
                                                    {
                                                        CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFIN.Rows[0]["salesord"].ToString(), dtFIN.Rows[0]["hss"].ToString(), dtFIN.Rows[0]["itemnum"].ToString());
                                                        itemPc.SetValue(pc, "已同意");
                                                        Thread.Sleep(3000);

                                                        break;
                                                    }
                                                    else
                                                    {
                                                        EmailCW(KeyValue, strReceviceEmail, name.ToLower(), dt.Rows[0]["nr"].ToString(), strWxAccount, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "<span  style='color:red'>系统已替您查询，条件未满足,请手动处理！</span>");
                                                        itemPc.SetValue(pc, "审批中");
                                                        break;
                                                    }
                                                }
                                                else
                                                {
                                                    EmailCW(KeyValue, strReceviceEmail, name.ToLower(), dt.Rows[0]["nr"].ToString(), strWxAccount, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "<span  style='color:red'>系统已替您查询，条件未满足,请手动处理！</span>");
                                                    itemPc.SetValue(pc, "审批中");
                                                    break;
                                                }

                                            }

                                            //7.2在QAD中下WO
                                            if (name.ToLower() == "qadpmc")
                                            {
                                                finCount++;
                                                OA.Controllers.SalerController.DataSynWebService("WorkOrder");
                                                Thread.Sleep(10000);
                                                string sqlts = string.Format(@"select * from [10.2.50.27].QADProd.dbo.WorkOrdMaster where WorkOrd='{0}'", entity.salenum);
                                                DataTable dtt = DataFactory.Database().FindTableBySql(sqlts);
                                                if (DataHelper.IsExistRows(dtt))
                                                {
                                                    if (dtt.Rows.Count > 0)
                                                    {
                                                        CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFIN.Rows[0]["salesord"].ToString(), dtFIN.Rows[0]["hss"].ToString(), dtFIN.Rows[0]["itemnum"].ToString());
                                                        itemPc.SetValue(pc, "已同意");
                                                        Thread.Sleep(3000);
                                                        //EmailTo(KeyValue, strReceviceEmail, name.ToLower(), dt.Rows[0]["nr"].ToString(), strWxAccount, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "<span  style='color:red'>系统已替您查询，条件已满足,请点击同意！</span>");
                                                        break;
                                                    }
                                                    else
                                                    {
                                                        BindEamil(KeyValue, name.ToLower(), strReceviceEmail, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "沈玲贤", dt.Rows[0]["nr"].ToString(), "", name.ToLower());
                                                        itemPc.SetValue(pc, "不同意");
                                                        break;
                                                    }
                                                }
                                            }

                                            if (name.ToLower() == "qdkd")
                                            {
                                                CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFIN.Rows[0]["salesord"].ToString(), dtFIN.Rows[0]["hss"].ToString(), dtFIN.Rows[0]["itemnum"].ToString());
                                                itemPc.SetValue(pc, "已同意");
                                                Thread.Sleep(3000);
                                                break;
                                            }
                                            #endregion

                                            #region FS自动过灯

                                            if (name.ToLower() == "equipment")
                                            {
                                                finCount++;
                                                CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFIN.Rows[0]["salesord"].ToString(), dtFIN.Rows[0]["hss"].ToString(), dtFIN.Rows[0]["itemnum"].ToString());
                                                itemPc.SetValue(pc, "已同意");
                                                Thread.Sleep(3000);
                                                break;
                                            }
                                            if (name.ToLower() == "safety")
                                            {
                                                finCount++;
                                                CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFIN.Rows[0]["salesord"].ToString(), dtFIN.Rows[0]["hss"].ToString(), dtFIN.Rows[0]["itemnum"].ToString());
                                                itemPc.SetValue(pc, "已同意");
                                                Thread.Sleep(3000);
                                                break;
                                            }
                                            if (name.ToLower() == "environment")
                                            {
                                                finCount++;
                                                CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFIN.Rows[0]["salesord"].ToString(), dtFIN.Rows[0]["hss"].ToString(), dtFIN.Rows[0]["itemnum"].ToString());
                                                itemPc.SetValue(pc, "已同意");
                                                Thread.Sleep(3000);
                                                break;
                                            }

                                            #endregion

                                            #region DE自动过灯


                                            string sqlFINTo = string.Format(@" select salesord,itemnum,process,DATEDIFF(Minute,CreateDate,GETDATE())/60 as hss from PMC_ProductionGreenLight where id='{0}'", KeyValue);
                                            DataTable dtFINTo = DataFactory.Database().FindTableBySql(sqlFINTo.ToString());

                                            if (name.ToLower() == "mbom")
                                            {
                                                if (entity.ECNJL != null && entity.ECNJL != "" && entity.ECNJL != "0")
                                                {
                                                    var filePath = @"E:\ECN记录\" + entity.ECNJL;
                                                    DataAccessManager damExcel = DataAccessFactory.Create(DBType.DBExcel, filePath);
                                                    DirectoryInfo folder = new DirectoryInfo(filePath);
                                                    string isname = "";

                                                    if (Directory.Exists(filePath))
                                                    {
                                                        //有文件的话查找Pdf的文件
                                                        foreach (FileInfo file in folder.GetFiles("*.pdf"))
                                                        {
                                                            //Pdf文件名
                                                            isname = file.Name;
                                                        }

                                                        //有文件的话查找xlsx的文件
                                                        foreach (FileInfo file in folder.GetFiles("*.xlsx"))
                                                        {
                                                            //Pdf文件名
                                                            isname = file.Name;
                                                        }
                                                        if (isname.Contains(entity.ECNJL))
                                                        {

                                                            //CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                            //itemPc.SetValue(pc, "已同意");
                                                            string names = filePath + "\\" + entity.ECNJL + ".xlsx";
                                                            string fjer = "\\\\10.2.50.69\\档案公共盘\\ME\\106-尺寸加工链\\" + entity.itemnum + "加工链-" + entity.ECNJL + ".xlsx";


                                                            //CEOEmailTo(KeyValue, strReceviceEmail, name.ToLower(), dt.Rows[0]["nr"].ToString(), strWxAccount, dt.Rows[0]["sxsx"].ToString(), strSendEmail, names, fjer, null);
                                                            CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                            itemPc.SetValue(pc, "已同意");
                                                            Thread.Sleep(3000);
                                                            FileTo(KeyValue, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), names, fjer, null);
                                                            break;
                                                        }
                                                        else
                                                        {
                                                            BindEamil(KeyValue, name.ToLower(), strReceviceEmail, dt.Rows[0]["sxsx"].ToString(), strSendEmail, ManageProvider.Provider.Current().UserName, "路径:\\10.2.50.69\\档案公共盘\\ME\\106-尺寸加工链、未能找到ECN文件!", "", name.ToLower());
                                                            itemPc.SetValue(pc, "不同意");
                                                            break;
                                                        }
                                                    }
                                                }

                                            }

                                            if (name.ToLower() == "staff")
                                            {
                                                CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                itemPc.SetValue(pc, "已同意");
                                                Thread.Sleep(3000);
                                                break;

                                            }
                                            if (name.ToLower() == "procedures")
                                            {
                                                PMC_ProductionGreenLight sdf = repositoryfactory.Repository().FindEntity(KeyValue);
                                                if (sdf.custemname == "SRC")
                                                {
                                                    CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                    itemPc.SetValue(pc, "已同意");
                                                    break;
                                                }
                                                else
                                                {


                                                    var filePath = @"E:\3D对比报告\" + entity.itemnum;
                                                    DataAccessManager damExcel = DataAccessFactory.Create(DBType.DBExcel, filePath);
                                                    DirectoryInfo folder = new DirectoryInfo(filePath);
                                                    string isname = "";
                                                    if (Directory.Exists(filePath))//如果不存在
                                                    {
                                                        //有文件的话查找Pdf的文件
                                                        foreach (FileInfo file in folder.GetFiles("*.pdf"))
                                                        {
                                                            //Pdf文件名
                                                            isname = file.Name;
                                                        }
                                                        if (isname != "")
                                                        {

                                                            //CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                            //itemPc.SetValue(pc, "已同意");
                                                            //break;
                                                            string fjer = "\\\\10.2.50.66\\部门公共盘\\ME\\105-加工3D及对比报告\\" + entity.itemnum + "\\" + isname;

                                                            //CEOEmailTo(KeyValue, strReceviceEmail, name.ToLower(), dt.Rows[0]["nr"].ToString(), strWxAccount, dt.Rows[0]["sxsx"].ToString(), strSendEmail, fjer, "", null, name.ToLower());
                                                            //break;
                                                            CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                            itemPc.SetValue(pc, "已同意");
                                                            Thread.Sleep(3000);
                                                            FileTo(KeyValue, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), fjer, "", null);
                                                            break;
                                                        }
                                                        else
                                                        {
                                                            BindEamil(KeyValue, name.ToLower(), strReceviceEmail, dt.Rows[0]["sxsx"].ToString(), strSendEmail, ManageProvider.Provider.Current().UserName, "路径：\\10.2.50.66\\部门公共盘\\ME\\105-加工3D及对比报告、未能找到加工3D对比报告文件!", "", name.ToLower());
                                                            itemPc.SetValue(pc, "不同意");
                                                            break;
                                                        }
                                                    }
                                                }
                                            }


                                            #endregion

                                            #region QA自动过灯

                                            if (name.ToLower() == "gng")
                                            {
                                                //string sks = string.Format(@"select * from Base_CommonAccessory where CommonId = '{0}-JGL'", KeyValue);
                                                //DataTable sdt = DataFactory.Database().FindTableBySql(sks);
                                                string txts = "";
                                                string pathlj = ShowExcel(entity.itemnum, out txts);
                                                if (pathlj != "")
                                                {

                                                    //CEOEmailTo(KeyValue, strReceviceEmail, name.ToLower(), dt.Rows[0]["nr"].ToString(), strWxAccount, dt.Rows[0]["sxsx"].ToString(), strSendEmail,pathlj, "", null, name.ToLower());
                                                    //break;
                                                    CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                    itemPc.SetValue(pc, "已同意");
                                                    Thread.Sleep(3000);
                                                    FileTo(KeyValue, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), pathlj, "", null);
                                                    break;
                                                }
                                                else
                                                {
                                                    BindEamil(KeyValue, name.ToLower(), strReceviceEmail, dt.Rows[0]["sxsx"].ToString(), strSendEmail, ManageProvider.Provider.Current().UserName, "原因为:" + txts, "", name.ToLower());
                                                    itemPc.SetValue(pc, "不同意");
                                                    break;
                                                }

                                            }
                                            if (name.ToLower() == "gngg")
                                            {
                                                List<string> msd = new List<string>();
                                                //递归查询、有返回true
                                                bool isok = ADcDGBind(entity.itemnum, "", 0, entity.id, out msd, "");
                                                if (isok)
                                                {
                                                    CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                    itemPc.SetValue(pc, "已同意");
                                                    Thread.Sleep(3000);
                                                    FileTo(KeyValue, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), "", "", msd);
                                                    break;
                                                }
                                                else
                                                {
                                                    BindEamil(KeyValue, name.ToLower(), strReceviceEmail, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "张寅", dt.Rows[0]["nr"].ToString(), "<br/>件码为：" + entity.itemnum + "没找到该文件下有控制计划的PDF、路径：\\10.2.50.69\\档案公共盘\\ME\\102-加工程序\\巨浪程序", name.ToLower());
                                                    itemPc.SetValue(pc, "不同意");
                                                    break;
                                                }
                                            }

                                            #endregion

                                            #region DE自动过灯
                                            if (name.ToLower() == "drawing")
                                            {
                                                string ssql = string.Format(@"   select * from Base_CommonAccessory where CommonId = '{0}-EBOM'", KeyValue);
                                                DataTable dt3 = DataFactory.Database().FindTableBySql(ssql);
                                                string sqsl = string.Format(@"   select * from Base_CommonAccessory where CommonId = '{0}-QAD'", KeyValue);
                                                DataTable dt1 = DataFactory.Database().FindTableBySql(sqsl);

                                                string sqsls = string.Format(@"   select * from Base_CommonAccessory where CommonId = '{0}-SQS'", KeyValue);
                                                DataTable dt4 = DataFactory.Database().FindTableBySql(sqsls);
                                                if (dt3.Rows.Count > 0 && dt1.Rows.Count > 0 && dt4.Rows.Count > 0)
                                                {
                                                    CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                    FileTo(KeyValue, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), "", "", null);
                                                    itemPc.SetValue(pc, "已同意");
                                                    Thread.Sleep(3000);

                                                    List<string> gngg = new List<string>();
                                                    PMC_ProductionGreenLight cesfd = repositoryfactory.Repository().FindEntity(KeyValue);
                                                    if (cesfd.custemname == "SRC")
                                                    {
                                                        string sqlsd = string.Format(@" update PMC_ProductionGreenLight set procedures=1 where id='{0}'", KeyValue);
                                                        DataFactory.Database().FindTableBySql(sqlsd);

                                                        PMC_ProductionGreenLight Oldentitys = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                                                        PMC_ProState pcs = DataFactory.Database().FindEntityByWhere<PMC_ProState>(" and Sid='" + KeyValue + "'");
                                                        entity.procedures = 1;
                                                        li.Add("procedures");
                                                        SetSubmitForm(entity, Oldentitys, pcs, KeyValue, gngg);
                                                    }
                                                    // CEOEmailTo(KeyValue, strReceviceEmail, name.ToLower(), dt.Rows[0]["nr"].ToString(), strWxAccount, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "", "", null);
                                                    break;
                                                }
                                                else
                                                {
                                                    BindEamil(KeyValue, name.ToLower(), strReceviceEmail, dt.Rows[0]["sxsx"].ToString(), strSendEmail, ManageProvider.Provider.Current().UserName, dt.Rows[0]["nr"].ToString(), "", name.ToLower());
                                                    itemPc.SetValue(pc, "不同意");
                                                    break;
                                                }

                                            }
                                            //材料自动过灯
                                            if (name.ToLower() == "materials")
                                            {
                                                if ((entity.clpr != "" && entity.clpr != null && entity.clpr != "&nbsp;") || (entity.PR != "" && entity.PR != null && entity.PR != "&nbsp;"))
                                                {
                                                    CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                    itemPc.SetValue(pc, "已同意");
                                                    break;
                                                }
                                                if (entity.Satess == "是")
                                                {
                                                    CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                    itemPc.SetValue(pc, "已同意");
                                                    break;
                                                }
                                                else
                                                {
                                                    PMC_ProductionGreenLight cesfd = repositoryfactory.Repository().FindEntity(KeyValue);
                                                    if (cesfd.custemname == "SRC")
                                                    {
                                                        string jh = CLPURBInd(entity.itemnum);//件码编号  
                                                        string tzkcsql = string.Format(@"select id,日期,供应商,件号,(来料数量- (select isnull(sum(CONVERT(float, 数量)),0)  from PMC_WLEJBM where bid=a.id )) sl,
		 REPLACE(REPLACE( 规格,'φ',''),' ','') 规格 from PMC_WLSHTZ a where 1=1   and 件号='{0}'", jh);
                                                        DataTable ygt = DataFactory.Database().FindTableBySql(tzkcsql);
                                                        if (ygt.Rows.Count > 0)
                                                        {
                                                            if (Convert.ToInt32(ygt.Rows[0]["sl"]) >= Convert.ToInt32(entity.jlsl))
                                                            {
                                                                //开灯
                                                                itemPc.SetValue(pc, "已同意");
                                                                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–完成】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.1）、灯色绿、系统已自动查询库存为:" + ygt.Rows[0]["sl"].ToString() + "、交量:" + entity.jlsl + "。条件满足已自动开灯！");
                                                                break;
                                                            }
                                                            else
                                                            {
                                                                //数量不足
                                                                itemPc.SetValue(pc, "不同意");
                                                                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–立刻】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.1）、灯色红、系统已自动查询库存为:" + ygt.Rows[0]["sl"].ToString() + "、交量:" + entity.jlsl + "。条件不满足！");
                                                                break;
                                                            }
                                                        }
                                                        else
                                                        {
                                                            //未能查询到该件码已进入系统
                                                            itemPc.SetValue(pc, "不同意");
                                                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–立刻】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.1）、灯色红、系统未能在物料收货台账中查询到该件码" + jh + ",你选择的棒料或者锻件数据对吗？？？");
                                                            break;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        try
                                                        {
                                                            string jh = CLPURBInd(entity.itemnum);//件码编号
                                                            if (entity.custemname == "SRC")
                                                            {
                                                                string tzkcsql = string.Format(@"select id,日期,供应商,件号,(来料数量- (select isnull(sum(CONVERT(float, 数量)),0)  from PMC_WLEJBM where bid=a.id )) sl,
		 REPLACE(REPLACE( 规格,'φ',''),' ','') 规格 from PMC_WLSHTZ a where 1=1   and 件号='{0}'", jh.Replace(" ", ""));
                                                                DataTable ygt = DataFactory.Database().FindTableBySql(tzkcsql);
                                                                if (ygt.Rows.Count > 0)
                                                                {
                                                                    if (Convert.ToInt32(ygt.Rows[0]["sl"]) >= Convert.ToInt32(entity.jlsl))
                                                                    {
                                                                        //开灯
                                                                        itemPc.SetValue(pc, "已同意");
                                                                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–完成】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.1）、灯色绿、系统已自动查询库存为:" + ygt.Rows[0]["sl"].ToString() + "、交量:" + entity.jlsl + "。条件满足已自动开灯！");
                                                                        break;
                                                                    }
                                                                    else
                                                                    {
                                                                        //数量不足
                                                                        itemPc.SetValue(pc, "不同意");
                                                                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com", "Liufu.Pan@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–立刻】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.1）、灯色红、系统已自动查询库存为:" + ygt.Rows[0]["sl"].ToString() + "、交量:" + entity.jlsl + "。条件不满足！");
                                                                        break;
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    //未能查询到该件码已进入系统
                                                                    itemPc.SetValue(pc, "不同意");
                                                                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–立刻】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.1）、灯色红、系统未能在物料收货台账中查询到该件码" + jh + ",你选择的棒料或者锻件数据对吗？？？");
                                                                    break;
                                                                }
                                                            }
                                                            else
                                                            {
                                                                if (jh == "")
                                                                {
                                                                    itemPc.SetValue(pc, "不同意");
                                                                    QbEmail(KeyValue, "Jeff.Pan@herm-archer.com,Peter.Tang@herm-archer.com", "materials", "原材料在库及PO确认", "5.1", "Kyle.sun@herm-archer.com", "<br/>未能在文件中\\10.2.50.69\\档案公共盘\\ME\\2-新品信息\\8.M-BOM找到对应的:" + entity.itemnum + "、请纠正错误，纠正完成后，通知PMC重新直接开灯!<br/>", "立刻");
                                                                    break;
                                                                }
                                                                string Names = jh.Replace(" ", "");

//                                                                if (Names.Contains("1X"))
//                                                                {
//                                                                    //锻件
//                                                                    string tsql = string.Format(@" 
//select id,日期,供应商,件号,(来料数量- (select isnull(sum(CONVERT(float, 数量)),0)  from PMC_WLEJBM where bid=a.id )) sl,
//		 REPLACE(REPLACE( 规格,'φ',''),' ','') 规格 from PMC_WLSHTZ a where 1=1   and 件号='{0}'", Names);
//                                                                    DataTable ddt = DataFactory.Database().FindTableBySql(tsql);
//                                                                    if (ddt.Rows.Count > 0)
//                                                                    {
//                                                                        //有锻件数据
//                                                                        double sun = 0;
//                                                                        for (int i = 0; i < ddt.Rows.Count; i++)
//                                                                        {
//                                                                            sun += Convert.ToDouble(ddt.Rows[i]["sl"]);
//                                                                        }
//                                                                        if (sun - 100 >= Convert.ToDouble(entity.jlsl))
//                                                                        {
//                                                                            itemPc.SetValue(pc, "已同意");
//                                                                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–完成】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.1）、灯色绿、系统已自动查询锻件库存满足！、锻件件号为:" + Names + "、寄售库剩余量=" + ddt.Rows[0]["寄售库剩余量"].ToString() + "，万昊通库存量=" + ddt.Rows[0]["万昊通库存量"].ToString() + "、汉捷库存=" + ddt.Rows[0]["汉捷库存"].ToString() + "、总库存（万昊通库存量+汉捷库量+寄售库量）=" + ddt.Rows[0]["sl"].ToString() + "、交量：" + entity.jlsl + "、已自动开灯<br/>");
//                                                                            break;
//                                                                        }
//                                                                        else
//                                                                        {
//                                                                            int count = Convert.ToInt32(Convert.ToDouble(entity.jlsl) - sun);
//                                                                            itemPc.SetValue(pc, "不同意");
//                                                                            QbEmail(KeyValue, "Jeff.Pan@herm-archer.com,Peter.Tang@herm-archer.com", "materials", "原材料在库及PO确认", "5.1", "Kyle.sun@herm-archer.com", "<br/>  锻件库存数量小于交量、锻件件号为:" + Names + "、寄售库剩余量=" + ddt.Rows[0]["寄售库剩余量"].ToString() + "，万昊通库存量=" + ddt.Rows[0]["万昊通库存量"].ToString() + "、汉捷库存=" + ddt.Rows[0]["汉捷库存"].ToString() + "、总库存（万昊通库存量+汉捷库量+寄售库量）=" + ddt.Rows[0]["sl"].ToString() + "、交量" + entity.jlsl + "个、缺少" + count + "个。 请纠正错误，纠正完成后，通知PMC重新直接开灯!<br/> ", "立刻");
//                                                                            break;
//                                                                        }
//                                                                    }
//                                                                    else
//                                                                    {
//                                                                        //无锻件数据
//                                                                        itemPc.SetValue(pc, "不同意");
//                                                                        QbEmail(KeyValue, "Jeff.Pan@herm-archer.com,Peter.Tang@herm-archer.com", "materials", "原材料在库及PO确认", "5.1", "Kyle.sun@herm-archer.com", "<br/>锻件库存中无该件号、锻件件号为:" + Names + "、请纠正错误，纠正完成后，通知PMC重新直接开灯。<br/>", "立刻");
//                                                                        break;
//                                                                    }
//                                                                }
//                                                                else
                                                                if (Names.Contains("B4"))
                                                                {
                                                                    //棒料
                                                                    string tsql = string.Format(@"select id,日期,供应商,件号,(来料数量- (select isnull(sum(CONVERT(float, 数量)),0)  from PMC_WLEJBM where bid=a.id )) sl,REPLACE(REPLACE( 规格,'φ',''),' ','') 规格 from PMC_WLSHTZ a where 1=1  and 型号 like '%棒料%' and 件号='{0}'", Names);
                                                                    DataTable ddt = DataFactory.Database().FindTableBySql(tsql);
                                                                    if (ddt.Rows.Count > 0)
                                                                    {
                                                                        //有棒料数据
                                                                        double sun = 0;
                                                                        for (int i = 0; i < ddt.Rows.Count; i++)
                                                                        {
                                                                            sun += Convert.ToDouble(ddt.Rows[i]["sl"]);
                                                                        }
                                                                        try
                                                                        {
                                                                            string dounum = PURCLPURBInd(entity.itemnum, ddt.Rows[0]["规格"].ToString());
                                                                            if (dounum != "0")
                                                                            {
                                                                                //转换后的（单个）公斤数   
                                                                                double sum = Convert.ToDouble(dounum);
                                                                                //汉捷目前库存-安全库存100  -   客户数量*（单个）公斤数   
                                                                                int muns = Convert.ToInt32(sun - Convert.ToDouble(entity.jlsl) * sum);
                                                                                if (muns >= 0)
                                                                                {
                                                                                    itemPc.SetValue(pc, "已同意");
                                                                                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–立刻】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.1）、灯色绿、系统已自动查询棒料库存满足！、棒料件号为:" + Names + "、（已乘单个公斤数）库存：" + (sun * sum) * 1 + "交量：" + entity.jlsl + "、已自动开灯<br/>");
                                                                                    break;
                                                                                }
                                                                                else
                                                                                {
                                                                                    itemPc.SetValue(pc, "不同意");
                                                                                    QbEmail(KeyValue, "Jeff.Pan@herm-archer.com,Peter.Tang@herm-archer.com", "materials", "原材料在库及PO确认", "5.1", "Kyle.sun@herm-archer.com", "<br/>棒料件号为:" + Names + "、棒料库存数量小于交量、（已乘单个公斤数）库存：" + (sun * sum) * 1 + "交量：" + entity.jlsl + "、缺少" + muns + "个。 请纠正错误，纠正完成后，通知PMC重新直接开灯!<br/>", "立刻");
                                                                                    break;
                                                                                }
                                                                            }
                                                                            else
                                                                            {
                                                                                itemPc.SetValue(pc, "不同意");
                                                                                QbEmail(KeyValue, "Jeff.Pan@herm-archer.com,Peter.Tang@herm-archer.com", "materials", "原材料在库及PO确认", "5.1", "Kyle.sun@herm-archer.com", "<br/>未在铝棒库存计算中找到对应的件码：" + entity.itemnum + "、请加入、请纠正错误，纠正完成后，通知PMC重新直接开灯!<br/>", "立刻");
                                                                                break;
                                                                            }
                                                                        }
                                                                        catch (Exception )
                                                                        {
                                                                            itemPc.SetValue(pc, "不同意");
                                                                            QbEmail(KeyValue, "Jeff.Pan@herm-archer.com,Peter.Tang@herm-archer.com", "materials", "原材料在库及PO确认", "5.1", "Kyle.sun@herm-archer.com", "<br/>、路径为：\\10.2.50.66\\部门公共盘\\PUR\\铝棒库存计算最新。原因:未能找到该件码<br/>", "立刻");
                                                                            break;
                                                                        }
                                                                    }
                                                                    else
                                                                    {

                                                                        itemPc.SetValue(pc, "不同意");
                                                                        QbEmail(KeyValue, "Jeff.Pan@herm-archer.com,Peter.Tang@herm-archer.com", "materials", "原材料在库及PO确认", "5.1", "Kyle.sun@herm-archer.com", "<br/>、棒料件号为:" + Names + "棒料库存中无该件号、请纠正错误，纠正完成后，通知PMC重新直接开灯。<br/>", "立刻");
                                                                        break;
                                                                    }
                                                                }
                                                                else if (Names.Contains("1C") || Names.Contains("1X"))
                                                                {
                                                                    //铸件
                                                                    string tsql = string.Format(@"select id,日期,供应商,件号,(来料数量- (select isnull(sum(CONVERT(float, 数量)),0)  from PMC_WLEJBM where bid=a.id )) sl,REPLACE(REPLACE( 规格,'φ',''),' ','') 规格 from PMC_WLSHTZ a where 1=1  and (型号 like '%铸件%' OR 型号 like '%锻件%' )  and 件号='{0}'", Names);
                                                                    DataTable ddt = DataFactory.Database().FindTableBySql(tsql);
                                                                    if (ddt.Rows.Count > 0)
                                                                    {
                                                                        //有铸件数据
                                                                        double sun = 0;
                                                                        for (int i = 0; i < ddt.Rows.Count; i++)
                                                                        {
                                                                            sun += Convert.ToDouble(ddt.Rows[i]["sl"]);
                                                                        }
                                                                        int muns = Convert.ToInt32(sun - Convert.ToDouble(entity.jlsl));
                                                                        if (muns >= 0)
                                                                        {
                                                                            finCount--;
                                                                            itemPc.SetValue(pc, "已同意");
                                                                            string usql1 = string.Format(@"update PMC_ProductionGreenLight set materials='1' where id='{0}'   update PMC_ProState set materials='已同意' where Sid='{0}' ", KeyValue);
                                                                            DataFactory.Database().FindTableBySql(usql1);
                                                                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.1）灯色绿、系统已自动查询铸件库存满足！、铸件件号为:" + Names + "、库存：" + (sun * 1) + "交量：" + entity.jlsl + "、已自动开灯<br/>");

                                                                        }
                                                                        else
                                                                        {
                                                                            string usql1 = string.Format(@"update PMC_ProductionGreenLight set materials='1' where id='{0}'   update PMC_ProState set materials='申请中' where Sid='{0}' ", KeyValue);
                                                                            DataFactory.Database().FindTableBySql(usql1);
                                                                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.1）灯色红、系统已查询铸件库存不满足！、铸件件号为:" + Names + "、库存：" + (sun * 1) + "交量：" + entity.jlsl + "、无法开灯<br/>");
                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        string usql = string.Format(@"update PMC_ProductionGreenLight set materials='1' where id='{0}'   update PMC_ProState set materials='申请中' where Sid='{0}' ", KeyValue);
                                                                        DataFactory.Database().FindTableBySql(usql);
                                                                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.1）、灯色红、系统未能在物料收货台账中查询到该件码" + Names + ",你选择的棒料或者锻件数据对吗？？？");
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    itemPc.SetValue(pc, "不同意");
                                                                    QbEmail(KeyValue, "Jeff.Pan@herm-archer.com,Peter.Tang@herm-archer.com", "materials", "原材料在库及PO确认", "5.1", "Kyle.sun@herm-archer.com", "<br/>路径为：\\10.2.50.69\\档案公共盘\\ME\\2-新品信息\\8.M-BOM。 原因附件格式有问题、未能在附件中找到数据、请纠正错误，纠正完成后，通知PMC重新直接开灯。<br/>", "立刻");
                                                                    break;
                                                                }
                                                            }

                                                        }
                                                        catch (Exception )
                                                        {
                                                            itemPc.SetValue(pc, "不同意");
                                                            QbEmailTo(KeyValue, "Jeff.Pan@herm-archer.com,Peter.Tang@herm-archer.com", "materials", "原材料在库及PO确认", "5.1", "Kyle.sun@herm-archer.com", "立刻");
                                                            break;
                                                        }
                                                    }
                                                }

                                                #region 封存


                                                #endregion

                                            }
                                            #endregion

                                            #region ME自动过灯
                                            if (name.ToLower() == "gyfb")
                                            {
                                                List<string> msd = new List<string>();
                                                //递归查询、有返回true
                                                bool isok = ADcDGBind(entity.itemnum, "", 0, entity.id, out msd, "");
                                                if (isok)
                                                {
                                                    string sqsl = string.Format(@"select ( case when PATINDEX('%（%' , ToolCodes) > 0 then replace(SUBSTRING(ToolCodes ,PATINDEX('%（%' , ToolCodes)+1,30),'）','') else ToolCodes end ) as ToolCodet,* from (
select  case when PATINDEX('%（%' , ToolCode) > 0 then replace(SUBSTRING(ToolCode ,PATINDEX('%（%' , ToolCode)+1,30),'）','') else ToolCode end as ToolCodes ,* from 
 [10.2.50.27].myoa.[dbo].T_Me_ProcessingDataDetail where MeToolId in(select ID from   [10.2.50.27].myoa.[dbo].T_Me_ProcessingData where MeCode='{0}'  ) ) g
 where  ToolCodes <>'' and ToolCodes <>'N/A'   and marks='1'", entity.itemnum);
                                                    DataTable dt1 = DataFactory.Database().FindTableBySql(sqsl);

                                                    if (dt1.Rows.Count > 0)
                                                    {
                                                        #region 样式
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
                                                        #endregion
                                                        StringBuilder sb = new StringBuilder();
                                                        sb.Append("件码为：" + entity.itemnum + "<br/>");
                                                        sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
                                                        sb.Append("<tr>");
                                                        sb.Append("<th style='" + thStyle + "'>料号</th>");
                                                        sb.Append("<th style='" + thStyle + "'>全称</th>");
                                                        sb.Append("</tr>");
                                                        int num = 0;
                                                        for (int i = 0; i < dt1.Rows.Count; i++)
                                                        {
                                                            string sqlss = string.Format(@"select * from [10.2.50.27].myoa.[dbo].T_Crib_Cell where CellFormat like '%{0}%'  and TotalCount>0", dt1.Rows[i]["ToolCodet"].ToString().Trim());
                                                            DataTable sfg = DataFactory.Database().FindTableBySql(sqlss);
                                                            if (sfg.Rows.Count == 0)
                                                            {
                                                                string ksl = string.Format(@" delete from PMC_DJB where jgd='{0}'", entity.itemnum);
                                                                DataFactory.Database().FindTableBySql(ksl);
                                                                string ksls = string.Format(@" insert into PMC_DJB values('{0}','{1}','{2}','{3}','{4}')", entity.itemnum, "", dt1.Rows[i]["ToolCodet"].ToString(), dt1.Rows[i]["ToolCode"].ToString(), DateTime.Now);
                                                                DataFactory.Database().FindTableBySql(ksls);
                                                                sb.Append("<tr>");
                                                                sb.Append("<td style='" + tdStyle + "'>" + dt1.Rows[i]["ToolCodet"].ToString() + "</td>");
                                                                sb.Append("<td style='" + tdStyle + "'>" + dt1.Rows[i]["ToolCode"].ToString() + "</td>");
                                                                sb.Append("</tr>");
                                                                num++;
                                                            }
                                                        }
                                                        if (num > 0)
                                                        {
                                                            sb.Append("</table>");
                                                            string gfs = string.Format(@" select * from PR_ApplyMaster where PRNumber='{0}'", entity.PR);
                                                            DataTable sfgs = DataFactory.Database().FindTableBySql(gfs);
                                                            if (sfgs.Rows.Count > 0)
                                                            {
                                                                finCount++;
                                                                CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                                itemPc.SetValue(pc, "已同意");
                                                                Thread.Sleep(3000);

                                                                List<string> gngg = new List<string>();
                                                                if (entity.Ordertype == "试")
                                                                {
                                                                    string sqlsd = string.Format(@" update PMC_ProductionGreenLight set gngg=1 where id='{0}'", KeyValue);
                                                                    DataFactory.Database().FindTableBySql(sqlsd);

                                                                    PMC_ProductionGreenLight Oldentitys = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                                                                    PMC_ProState pcs = DataFactory.Database().FindEntityByWhere<PMC_ProState>(" and Sid='" + KeyValue + "'");
                                                                    entity.gngg = 1;
                                                                    li.Add("gngg");
                                                                    SetSubmitForm(entity, Oldentitys, pcs, KeyValue, gngg);
                                                                }
                                                                break;
                                                            }
                                                            else
                                                            {
                                                                BindEamil(KeyValue, name.ToLower(), strReceviceEmail, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "潘留富", "<br/>入库里缺少的刀具、工装、夹具、请查看<br/>", "<br/>入库里缺少的刀具、工装、夹具、请查看<br/>" + sb, name.ToLower());
                                                                itemPc.SetValue(pc, "不同意");
                                                                break;
                                                            }

                                                        }
                                                        else
                                                        {
                                                            finCount++;
                                                            CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                            itemPc.SetValue(pc, "已同意");
                                                            Thread.Sleep(3000);

                                                            List<string> gngg = new List<string>();
                                                            if (entity.Ordertype == "试")
                                                            {
                                                                string sqlsd = string.Format(@" update PMC_ProductionGreenLight set gngg=1 where id='{0}'", KeyValue);
                                                                DataFactory.Database().FindTableBySql(sqlsd);

                                                                PMC_ProductionGreenLight Oldentitys = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                                                                PMC_ProState pcs = DataFactory.Database().FindEntityByWhere<PMC_ProState>(" and Sid='" + KeyValue + "'");
                                                                entity.gngg = 1;
                                                                li.Add("gngg");
                                                                SetSubmitForm(entity, Oldentitys, pcs, KeyValue, gngg);
                                                            }
                                                            break;
                                                        }

                                                    }
                                                    else
                                                    {
                                                        BindEamil(KeyValue, name.ToLower(), strReceviceEmail, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "潘留富", "系统未能查询到设备工装清单内容、请至OA系统、工艺加工数据页面上传设备工装清单数据，在进行开灯操作!<br/>", "系统未能查询到设备工装清单内容、请至OA系统、工艺加工数据页面上传设备工装清单数据，在进行开灯操作!<br/>", name.ToLower());
                                                        itemPc.SetValue(pc, "不同意");
                                                        break;
                                                    }
                                                }
                                                else
                                                {
                                                    BindEamil(KeyValue, name.ToLower(), strReceviceEmail, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "潘留富", "件码为：" + entity.itemnum + "没找到该文件下有控制计划的PDF！", "<br/>件码为：" + entity.itemnum + "没找到该文件下有控制计划的PDF！", name.ToLower());
                                                    itemPc.SetValue(pc, "不同意");
                                                    break;
                                                }
                                            }

                                            if (name.ToLower() == "pfmea")
                                            {
                                                if (entity.Ordertype == "量")
                                                {
                                                    List<string> msd = new List<string>();
                                                    //递归查询、有返回true
                                                    bool isok = ADcDGBind(entity.itemnum, "", 0, entity.id, out msd, "pfmea");
                                                    if (isok)
                                                    {
                                                        CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                        itemPc.SetValue(pc, "已同意");
                                                        break;
                                                    }
                                                    else
                                                    {
                                                        BindEamil(KeyValue, name.ToLower(), strReceviceEmail, dt.Rows[0]["sxsx"].ToString(), strSendEmail, ManageProvider.Provider.Current().UserName, dt.Rows[0]["nr"].ToString(), "<br/>件码为：" + entity.itemnum + "没找到该文件下有PFMEA的PDF！<br/>", name.ToLower());
                                                        itemPc.SetValue(pc, "不同意");
                                                        break;
                                                    }
                                                }
                                                else
                                                {
                                                    itemPc.SetValue(pc, "已同意");
                                                    break;
                                                }
                                            }
                                            #endregion
                                            if (finCount >= 1)
                                            {
                                                EmailTo(KeyValue, strReceviceEmail, name.ToLower(), dt.Rows[0]["nr"].ToString(), strWxAccount, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "<span  style='color:red'>系统未查询到相关满足开灯的条件，请纠正错误，纠正完成后，通知PMC重新直接开灯！</span>");
                                            }
                                            else
                                            {
                                                EmailTo(KeyValue, strReceviceEmail, name.ToLower(), dt.Rows[0]["nr"].ToString(), strWxAccount, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "");
                                            }
                                        }
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                //首先当前绿灯肯定没有提交。查找当前绿灯上级、如果当前绿灯上级状态是1并且已同意的话 就给当前绿灯负责人发送通知邮件
                                string sql = string.Format(@" select proname from PMC_lightlist where sxsx=(   select qzsx from PMC_lightlist where proname='{0}')", name.ToLower());
                                DataTable dt = DataFactory.Database().FindTableBySql(sql);
                                if (dt.Rows.Count > 0)
                                {
                                    string sqls = string.Format(@" select a.{1},b.{1} as pc,a.salesord,a.itemnum from PMC_ProductionGreenLight a
                                    left join PMC_ProState b on a.id=b.Sid where a.id='{0}'", KeyValue, dt.Rows[0]["proname"].ToString());
                                    DataTable tt = DataFactory.Database().FindTableBySql(sqls);
                                    if (tt.Rows[0][0].ToString() == "1" && tt.Rows[0][1].ToString() == "已同意")
                                    {
                                        string sqlStateALL = string.Format("select '{0}'+'ALL' from PMC_ProStateALL WHERE SID='{1}'", name.ToLower(), KeyValue);
                                        DataTable tdStateALL = DataFactory.Database().FindTableBySql(sqlStateALL);
                                        if (DataHelper.IsExistRows(tdStateALL))
                                        {
                                            if (tdStateALL.Rows[0][0].ToString() == "0")
                                            {
                                                continue;//如果是B类型的就不发邮件
                                            }
                                        }
                                        string str = string.Format(@" select * from PMC_lightlist where proname='{0}'", name.ToLower());
                                        DataTable st = DataFactory.Database().FindTableBySql(str);
                                        //发送邮件
                                        string sst = string.Format(@" select * from PMC_lightlist where sxsx='{0}'", st.Rows[0]["qzsx"].ToString());
                                        DataTable td = DataFactory.Database().FindTableBySql(sst);
                                        int continueCount = 0;
                                        string qzsxlist = st.Rows[0]["qzsxlist"].ToString();
                                        string[] qzsxlistSplit = qzsxlist.Split(',');
                                        for (int o = 0; o < qzsxlistSplit.Length; o++)
                                        {
                                            string s1 = string.Format(@"  select proname from PMC_lightlist where sxsx='{0}'", qzsxlistSplit[o].ToString());
                                            DataTable p1 = DataFactory.Database().FindTableBySql(s1);

                                            string s = string.Format(@" select a.{1},b.{1} as pc,c.{1}ALL as pcALL,a.salesord,a.itemnum from PMC_ProductionGreenLight a
                                    left join PMC_ProState b on a.id=b.Sid left join PMC_ProStateALL c on a.id=c.Sid where a.id='{0}'", KeyValue, p1.Rows[0]["proname"].ToString());
                                            DataTable p = DataFactory.Database().FindTableBySql(s);
                                            if (p.Rows[0][0].ToString() != "1" || p.Rows[0][1].ToString() != "已同意")
                                            {
                                                continueCount++;//如果递归父级里面存着不满足项就不发送邮件
                                            }
                                        }
                                        if (continueCount > 0)
                                        {
                                            continue;
                                        }
                                        //发送邮件
                                        string code = st.Rows[0]["zrr"].ToString();
                                        string[] codeSplit = code.Split(',');
                                        string strReceviceEmail = "";
                                        for (int i = 0; i < codeSplit.Length; i++)
                                        {
                                            Base_User user = DataFactory.Database().FindEntityByWhere<Base_User>(" and code='" + codeSplit[i] + "'");
                                            strReceviceEmail += user.Email + ",";
                                        }

                                        strReceviceEmail = strReceviceEmail.TrimEnd(',');
                                        #region 驳回获取上一个完成时间距离现在的耗时
                                        string sqlSxsx = "select * from pmc_lightlist where sxsx='" + st.Rows[0]["qzsx"].ToString() + "'";
                                        DataTable dtSxsx = DataFactory.Database().FindTableBySql(sqlSxsx);
                                        string sqlHs = "select DATEDIFF(Minute," + dtSxsx.Rows[0]["proName"].ToString() + "endtime,GETDATE()) as hss from [dbo].[PMC_ProductionGreenLight] where id='" + KeyValue + "' ";
                                        DataTable dtSxsxHs = DataFactory.Database().FindTableBySql(sqlHs);
                                        int number = 0;
                                        if (DataHelper.IsExistRows(dtSxsxHs))
                                        {
                                            number = dtSxsxHs.Rows[0]["hss"] != DBNull.Value ? Convert.ToInt32(dtSxsxHs.Rows[0]["hss"]) : 0;
                                        }
                                        #endregion
                                        //事项5.1 财务自动审批提交
                                        FINZDState(KeyValue, name.ToLower(), td.Rows[0]["nr"].ToString(), st.Rows[0]["qzsx"].ToString(), number.ToString());
                                        string txt = StateTo(KeyValue, "", "", td.Rows[0]["nr"].ToString(), "", st.Rows[0]["qzsx"].ToString(), "", ShowTime(strReceviceEmail), "");

                                        #region 选择性发送附件
                                        IList<string> att = new List<string>();
                                        string basePath = AppDomain.CurrentDomain.BaseDirectory;
                                        string sxh = st.Rows[0]["sxsx"].ToString();
                                        string fjMsg = "";
                                        if (sxh == "1.1")
                                        {
                                            Base_CommonAccessory bc = DataFactory.Database().FindEntityByWhere<Base_CommonAccessory>(" and commonid='" + KeyValue + "-EBOM'");
                                            Base_CommonAccessory bcs = DataFactory.Database().FindEntityByWhere<Base_CommonAccessory>(" and commonid='" + KeyValue + "-QAD'");
                                            if (bc.FileName != null)
                                            {
                                                att.Add(basePath + bc.FilePath.Replace("~", ""));
                                                att.Add(basePath + bcs.FilePath.Replace("~", ""));
                                                fjMsg = "附件是EBOM/QAD副本，正本在WindChill中可以查询。";
                                            }
                                        }
                                        if (sxh == "2.1" || sxh == "3.1" || sxh == "3.2" || sxh == "3.3" || sxh == "3.4" || sxh == "4.1" || sxh == "4.4" || sxh == "4.5" || sxh == "5.2")
                                        {
                                            Base_CommonAccessory bc = DataFactory.Database().FindEntityByWhere<Base_CommonAccessory>(" and commonid='" + KeyValue + "-MBOM'");
                                            Base_CommonAccessory bcs = DataFactory.Database().FindEntityByWhere<Base_CommonAccessory>(" and commonid='" + KeyValue + "-QAD'");
                                            if (bc.FileName != null)
                                            {
                                                att.Add(basePath + bc.FilePath.Replace("~", ""));
                                                att.Add(basePath + bcs.FilePath.Replace("~", ""));
                                                fjMsg = "附件是MBOM副本，正本在WindChill中可以查询。";
                                            }
                                        }
                                        #endregion
                                        string kdlk = string.Format(@" select * from PMC_ProductionGreenLight where id='{0}'", KeyValue);
                                        DataTable kddt = DataFactory.Database().FindTableBySql(kdlk);
                                        string typesd = "紧急";
                                        if (kddt.Rows[0]["Ordertype"].ToString() == "试")
                                        {
                                            typesd = "立刻";
                                        }
                                        if (st.Rows[0]["qzsx"].ToString() == "9.1")
                                        {
                                            if (st.Rows[0]["sxsx"].ToString() == "3.2")
                                            {
                                                string s1 = string.Format(@"  select * from PMC_ProState where sid='{0}'", KeyValue);
                                                DataTable p1 = DataFactory.Database().FindTableBySql(s1);
                                                if (p1.Rows[0]["mbom"].ToString() == "已同意" && p1.Rows[0]["procedures"].ToString() == "已同意")
                                                {
                                                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(ShowTime(strReceviceEmail), ShowTime(PMC), ShowTime(Mei), att, tt.Rows[0]["salesord"].ToString() + " : 事项顺序（" + st.Rows[0]["sxsx"].ToString() + "）" + "【开灯-" + typesd + "】已耗时：" + number + "MIN", "请进行在开灯顺序#" + st.Rows[0]["sxsx"].ToString() + "中负责人的工作。如果你对#0-9.4的工作有疑问，请点击下面表格中的驳回按钮，没有疑问则不需要操作。</br><a href='http://localhost:8083/PMC/PMC_ProductionGreenLight/LightErrorForm?KeyValue=" + KeyValue + "&nameRemark=" + name.ToLower() + "Remark&salesord=" + tt.Rows[0]["salesord"].ToString() + "&sxsx=" + st.Rows[0]["sxsx"].ToString() + "&number=" + number + "'>如果无法完成此项绿灯，请点此说明原因！</a>" + fjMsg + "</br>以下是上级审批结果：" + txt + "</br>" + "<img src = 'http://10.2.50.33/Content/Images/kdxas.png'/>");
                                                }
                                            }
                                            else
                                            {

                                                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(ShowTime(strReceviceEmail), ShowTime(PMC), ShowTime(Mei), att, tt.Rows[0]["salesord"].ToString() + " : 事项顺序（" + st.Rows[0]["sxsx"].ToString() + "）" + "【开灯-" + typesd + "】已耗时：" + number + "MIN", "请进行在开灯顺序#" + st.Rows[0]["sxsx"].ToString() + "中负责人的工作。如果你对#0-9.4的工作有疑问，请点击下面表格中的驳回按钮，没有疑问则不需要操作。</br><a href='http://localhost:8083/PMC/PMC_ProductionGreenLight/LightErrorForm?KeyValue=" + KeyValue + "&nameRemark=" + name.ToLower() + "Remark&salesord=" + tt.Rows[0]["salesord"].ToString() + "&sxsx=" + st.Rows[0]["sxsx"].ToString() + "&number=" + number + "'>如果无法完成此项绿灯，请点此说明原因！</a>" + fjMsg + "</br>以下是上级审批结果：" + txt + "</br>" + "<img src = 'http://10.2.50.33/Content/Images/kdxas.png'/>");
                                            }
                                        }
                                        else
                                        {
                                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(ShowTime(strReceviceEmail), ShowTime(PMC), ShowTime(Mei), att, tt.Rows[0]["salesord"].ToString() + " : 事项顺序（" + st.Rows[0]["sxsx"].ToString() + "）" + "【开灯-" + typesd + "】已耗时：" + number + "MIN", "请进行在开灯顺序#" + st.Rows[0]["sxsx"].ToString() + "中负责人的工作。如果你对#" + st.Rows[0]["qzsx"].ToString() + "的工作有疑问，请点击下面表格中的驳回按钮，没有疑问则不需要操作。</br><a href='http://localhost:8083/PMC/PMC_ProductionGreenLight/LightErrorForm?KeyValue=" + KeyValue + "&nameRemark=" + name.ToLower() + "Remark&salesord=" + tt.Rows[0]["salesord"].ToString() + "&sxsx=" + st.Rows[0]["sxsx"].ToString() + "&number=" + number + "'>如果无法完成此项绿灯，请点此说明原因！</a>" + fjMsg + "</br>以下是上级审批结果：" + txt + "</br>" + "<img src = 'http://10.2.50.33/Content/Images/kdxas.png'/>");
                                        }
                                    }
                                }
                            }
                        }
                        #endregion
                        break;
                    }
                }
            }
        }

        [ManagerPermission(PermissionMode.PassLogin)]
        public ActionResult LightErrorForm()
        {
            return View();
        }
        #region 控制计划
        public bool DcDGBind(string name, string text, int num, string id)
        {
            var filePath = "";
            if (num == 0)
            {
                filePath = @"E:\102加工程序\巨浪程序\" + name;
            }
            else
            {
                filePath = text + name;
            }

            DataAccessManager damExcel = DataAccessFactory.Create(DBType.DBExcel, filePath);
            DirectoryInfo folder = new DirectoryInfo(filePath);
            string isname = "";
            int isnum = 0;
            if (!Directory.Exists(filePath))//如果不存在
            {
                bool oks = DcDGBindTo(name, text, num, id);
                return oks;
                //return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + e.Message }.ToString());

            }
            else
            {
                //有文件的话查找Pdf的文件
                foreach (FileInfo file in folder.GetFiles("*.pdf"))
                {
                    isnum++;
                    //Pdf文件名
                    if (file.Name.Contains("控制计划"))
                    {
                        isname = file.Name;
                    }

                }

                if (isnum == 0)
                {
                    bool iso = DcDGBind(name, filePath + "\\", 1, id);
                    return iso;
                }
                else
                {
                    if (isname.Contains("控制计划") && isnum == 6)
                    {
                        return true;
                    }
                }
            }

            return false;

        }
        public bool DcDGBindTo(string name, string text, int num, string id)
        {
            var filePath = "";
            if (num == 0)
            {
                filePath = @"E:\102加工程序\牧野程序\牧野#1\" + name;
            }
            else
            {
                filePath = text + name;
            }

            DataAccessManager damExcel = DataAccessFactory.Create(DBType.DBExcel, filePath);
            DirectoryInfo folder = new DirectoryInfo(filePath);
            string isname = "";
            int isnum = 0;
            if (!Directory.Exists(filePath))//如果不存在
            {
                bool oks = DcDGBindToo(name, text, num, id);
                return oks;
                //return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + e.Message }.ToString());

            }
            else
            {
                //有文件的话查找Pdf的文件
                foreach (FileInfo file in folder.GetFiles("*.pdf"))
                {
                    isnum++;
                    //Pdf文件名
                    if (file.Name.Contains("控制计划"))
                    {
                        isname = file.Name;
                    }

                }

                if (isnum == 0)
                {
                    bool iso = DcDGBindTo(name, filePath + "\\", 1, id);
                    return iso;
                }
                else
                {
                    if (isname.Contains("控制计划") && isnum == 6)
                    {
                        return true;
                    }
                }
            }

            return false;

        }
        public bool DcDGBindToo(string name, string text, int num, string id)
        {
            var filePath = "";
            if (num == 0)
            {
                filePath = @"E:\102加工程序\牧野程序\牧野#2\" + name;
            }
            else
            {
                filePath = text + name;
            }

            DataAccessManager damExcel = DataAccessFactory.Create(DBType.DBExcel, filePath);
            DirectoryInfo folder = new DirectoryInfo(filePath);
            string isname = "";
            int isnum = 0;
            if (!Directory.Exists(filePath))//如果不存在
            {
                return false;
                //return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + e.Message }.ToString());

            }
            else
            {
                //有文件的话查找Pdf的文件
                foreach (FileInfo file in folder.GetFiles("*.pdf"))
                {
                    isnum++;
                    //Pdf文件名
                    if (file.Name.Contains("控制计划"))
                    {
                        isname = file.Name;
                    }

                }

                if (isnum == 0)
                {
                    bool iso = DcDGBindToo(name, filePath + "\\", 1, id);
                    return iso;
                }
                else
                {
                    if (isname.Contains("控制计划") && isnum == 6)
                    {
                        return true;
                    }
                }
            }

            return false;

        }

        #endregion

        #region PFMEA
        public bool ADcDGBind(string name, string text, int num, string id, out List<string> msd, string pfmea)
        {
            msd = new List<string>();
            var filePath = "";
            if (num == 0)
            {
                filePath = @"E:\102加工程序\巨浪程序\" + name;
            }
            else
            {
                filePath = text + name;
            }

            DataAccessManager damExcel = DataAccessFactory.Create(DBType.DBExcel, filePath);
            DirectoryInfo folder = new DirectoryInfo(filePath);
            string isname = "";
            int isnum = 0;

            if (!Directory.Exists(filePath))//如果不存在
            {
                bool oks = ADcDGBindTo(name, text, num, id, out msd, pfmea);
                return oks;
            }
            else
            {
                //有文件的话查找Pdf的文件
                foreach (FileInfo file in folder.GetFiles("*.pdf"))
                {
                    isnum++;
                    //Pdf文件名
                    msd.Add(filePath + "\\" + file.Name);
                    if (file.Name.Contains("PFMEA"))
                    {
                        isname = file.Name;
                    }

                }

                if (isnum == 0)
                {
                    bool iso = ADcDGBind(name, filePath + "\\", 1, id, out msd, pfmea);
                    return iso;
                }
                else
                {
                    if (pfmea == "pfmea")
                    {
                        if (isname.Contains("PFMEA"))
                        {
                            return true;
                        }
                    }
                    else
                    {
                        if (isname.Contains("PFMEA") && isnum >= 6)
                        {
                            return true;
                        }
                    }

                }
            }

            return false;

        }
        public bool ADcDGBindTo(string name, string text, int num, string id, out List<string> msd, string pfmea)
        {
            msd = new List<string>();
            var filePath = "";
            if (num == 0)
            {
                filePath = @"E:\102加工程序\牧野程序\牧野#1\" + name;
            }
            else
            {
                filePath = text + name;
            }

            DataAccessManager damExcel = DataAccessFactory.Create(DBType.DBExcel, filePath);
            DirectoryInfo folder = new DirectoryInfo(filePath);
            string isname = "";
            int isnum = 0;
            if (!Directory.Exists(filePath))//如果不存在
            {
                bool oks = ADcDGBindToo(name, text, num, id, out msd, pfmea);
                return oks;
            }
            else
            {
                //有文件的话查找Pdf的文件
                foreach (FileInfo file in folder.GetFiles("*.pdf"))
                {
                    msd.Add(filePath + "\\" + file.Name);

                    isnum++;
                    //Pdf文件名
                    if (file.Name.Contains("PFMEA"))
                    {
                        isname = file.Name;
                    }

                }

                if (isnum == 0)
                {
                    bool iso = ADcDGBindTo(name, filePath + "\\", 1, id, out msd, pfmea);
                    return iso;
                }
                else
                {
                    if (pfmea == "pfmea")
                    {
                        if (isname.Contains("PFMEA"))
                        {
                            return true;
                        }
                    }
                    else
                    {
                        if (isname.Contains("PFMEA") && isnum >= 6)
                        {
                            return true;
                        }
                    }
                }
            }

            return false;

        }
        public bool ADcDGBindToo(string name, string text, int num, string id, out List<string> msd, string pfmea)
        {
            msd = new List<string>();
            var filePath = "";
            if (num == 0)
            {
                filePath = @"E:\102加工程序\牧野程序\牧野#2\" + name;
            }
            else
            {
                filePath = text + name;
            }

            DataAccessManager damExcel = DataAccessFactory.Create(DBType.DBExcel, filePath);
            DirectoryInfo folder = new DirectoryInfo(filePath);
            string isname = "";
            int isnum = 0;
            if (!Directory.Exists(filePath))//如果不存在
            {
                return false;
            }
            else
            {
                //有文件的话查找Pdf的文件
                foreach (FileInfo file in folder.GetFiles("*.pdf"))
                {
                    msd.Add(filePath + "\\" + file.Name);
                    isnum++;
                    //Pdf文件名
                    if (file.Name.Contains("PFMEA"))
                    {
                        isname = file.Name;
                    }

                }

                if (isnum == 0)
                {
                    bool iso = ADcDGBindToo(name, filePath + "\\", 1, id, out msd, pfmea);
                    return iso;
                }
                else
                {
                    if (pfmea == "pfmea")
                    {
                        if (isname.Contains("PFMEA"))
                        {
                            return true;
                        }
                    }
                    else
                    {
                        if (isname.Contains("PFMEA") && isnum >= 6)
                        {
                            return true;
                        }
                    }
                }
            }

            return false;

        }
        #endregion
        public ActionResult SetLightError(string KeyValue, string nameRemark, string msg, string salesord, string sxsx, string number)
        {
            StringBuilder sqlNew = new StringBuilder();
            sqlNew.Append(string.Format("update PMC_ProductionGreenLight set {0}='{1}' where id='{2}'", nameRemark, msg, KeyValue));
            int count = DataFactory.Database().ExecuteBySql(sqlNew);
            TimerTasks tt = new TimerTasks();
            string sql = string.Format(
                  "SELECT MessageUsers,MessageType,TaskType,MessageSend,MessageBccSend FROM S_TimerTask WHERE ID='{0}'",
                  "1e1981f6-4575-4a21-9ba8-3f08cfac2573");
            string kdlk = string.Format(@" select * from PMC_ProductionGreenLight where id='{0}'", KeyValue);
            DataTable kddt = DataFactory.Database().FindTableBySql(kdlk);
            string typesd = "紧急";
            if (kddt.Rows[0]["Ordertype"].ToString() == "试")
            {
                typesd = "立刻";
            }
            DataTable dtTimeTaskUsers = DataFactory.Database().FindTableBySql(sql);
            if (dtTimeTaskUsers != null && dtTimeTaskUsers.Rows.Count > 0)
            {
                //发送人员
                IList<string> emails = tt.GetEmailsByIds(dtTimeTaskUsers.Rows[0]["MessageUsers"].ToString());
                //抄送人员
                IList<string> ccEmails = new List<string>();
                if (dtTimeTaskUsers.Rows[0]["MessageSend"] != null)
                {
                    ccEmails = tt.GetEmailsByIds(dtTimeTaskUsers.Rows[0]["MessageSend"].ToString());
                }
                //密送人员
                IList<string> bccEmails = new List<string>();
                if (dtTimeTaskUsers.Rows[0]["MessageBccSend"] != null)
                {
                    bccEmails = tt.GetEmailsByIds(dtTimeTaskUsers.Rows[0]["MessageBccSend"].ToString());
                }
                if (!TimerTaskManager.isLocal)
                {
                    if (emails.Count > 0)
                    {
                        if (dtTimeTaskUsers.Rows[0]["MessageType"].ToString() == "邮件" ||
                            dtTimeTaskUsers.Rows[0]["MessageType"].ToString() == "系统消息&邮件")
                        {
                            if (emails.Count > 0)
                            {
                                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(emails, ccEmails, bccEmails, null, salesord + " : 事项顺序（" + sxsx + "）" + "【开灯-" + typesd + "】已耗时：" + number + "MIN", "开灯顺序#" + sxsx + "绿灯无法完成，原因如下：</br><span style='color:red'>" + msg + "</span></br></br></br><img src = 'http://10.2.50.33/Content/Images/kdxas.png'/>");
                            }
                        }
                    }
                }
                else
                {
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, salesord + " : 事项顺序（" + sxsx + "）" + "【开灯-" + typesd + "】已耗时：" + number + "MIN", "开灯顺序#" + sxsx + "绿灯无法完成，原因如下：</br><span style='color:red'>" + msg + "</span></br></br></br><img src = 'http://10.2.50.33/Content/Images/kdxas.png'/>");
                }
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = "发送成功！" }.ToString());

        }

        public void SetSubmitForm(PMC_ProductionGreenLight entity, PMC_ProductionGreenLight Oldentity, PMC_ProState pc, string KeyValue, List<string> li)
        {
            PropertyInfo[] pi = entity.GetType().GetProperties();
            System.Reflection.PropertyInfo[] properties = entity.GetType().GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
            System.Reflection.PropertyInfo[] propertiesOld = Oldentity.GetType().GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
            System.Reflection.PropertyInfo[] propertiesPc = pc.GetType().GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
            foreach (System.Reflection.PropertyInfo item in properties)
            {
                string name = item.Name;
                for (int k = 0; k < li.Count; k++)
                {
                    if (name == li[k])
                    {
                        #region 方法
                        if (item.PropertyType.FullName.Contains("Int"))
                        {
                            if (Convert.ToInt32(item.GetValue(entity, null)) == 1)
                            {
                                foreach (System.Reflection.PropertyInfo itemSon in properties)
                                {
                                    if (itemSon.Name == name + "time")
                                    {
                                        foreach (System.Reflection.PropertyInfo itemOld in propertiesOld)
                                        {
                                            if (itemOld.Name == itemSon.Name)
                                            {
                                                if (Convert.ToString(itemOld.GetValue(Oldentity, null)) == "")
                                                {
                                                    itemSon.SetValue(entity, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                                                }
                                                else
                                                {
                                                    itemSon.SetValue(entity, Convert.ToString(itemOld.GetValue(Oldentity, null)));
                                                }
                                                break;
                                            }
                                        }
                                        break;
                                    }
                                }

                                foreach (System.Reflection.PropertyInfo itemPc in propertiesPc)
                                {
                                    if (itemPc.Name == name)
                                    {
                                        if (Convert.ToString(itemPc.GetValue(pc, null)) == "已同意")
                                        {
                                            itemPc.SetValue(pc, "已同意");
                                        }
                                        else
                                        {
                                            itemPc.SetValue(pc, "审批中");
                                            string sql = "select * from pmc_lightlist where proname='" + name.ToLower() + "'";

                                            DataTable dt = DataFactory.Database().FindTableBySql(sql);
                                            string code = dt.Rows[0]["pzr"].ToString();
                                            string[] codeSplit = code.Split(',');
                                            string strReceviceEmail = "";

                                            string strWxAccount = "";
                                            for (int i = 0; i < codeSplit.Length; i++)
                                            {
                                                Base_User user = DataFactory.Database().FindEntityByWhere<Base_User>(" and code='" + codeSplit[i] + "'");
                                                strReceviceEmail += user.Email + ",";
                                                strWxAccount += user.Account + ",";
                                            }
                                            strReceviceEmail = strReceviceEmail.TrimEnd(',');
                                            strWxAccount = strWxAccount.TrimEnd(',');


                                            string strSendEmail = "";
                                            string codeSend = dt.Rows[0]["zrr"].ToString();
                                            string[] codeSendSplit = codeSend.Split(',');
                                            for (int i = 0; i < codeSendSplit.Length; i++)
                                            {
                                                Base_User user = DataFactory.Database().FindEntityByWhere<Base_User>(" and code='" + codeSendSplit[i] + "'");
                                                strSendEmail += user.Email + ",";
                                            }
                                            strSendEmail = strSendEmail.TrimEnd(',');
                                            #region 财务自动过灯
                                            string str = string.Format(@"select * from PMC_ProductionGreenLight where id='{0}'", KeyValue);
                                            DataTable list = DataFactory.Database().FindTableBySql(str);
                                            int finCount = 0;
                                            string sqlFIN = string.Format(@" select salesord,itemnum,process,DATEDIFF(Minute,CreateDate,GETDATE())/60 as hss from PMC_ProductionGreenLight where id='{0}'", KeyValue);
                                            DataTable dtFIN = DataFactory.Database().FindTableBySql(sqlFIN.ToString());
                                            //5.1下销售订单6.1
                                            if (name.ToLower() == "ddjqad")
                                            {
                                                finCount++;
                                                string ssql = string.Format(@"select a.* from [10.2.50.27].MYOA.[dbo].T_SaleOrderForm a
                                     left join [10.2.50.27].MYOA.[dbo].T_SaleOrderDetail b on a.ID=b.FormId  where OrderNo='{0}' and HAT_Code='{1}'", list.Rows[0]["salesord"].ToString(), list.Rows[0]["itemnum"].ToString());
                                                DataTable ddt = DataFactory.Database().FindTableBySql(ssql);
                                                if (ddt.Rows.Count > 0)
                                                {
                                                    //KeyValue=" + KeyValue + "&num=1&con=" + leix + "&Names=" + eamil + "&lex=" + text + "&sxh=" + sxh + "&fzeamil=" + fzeamil + "&salesord=" + dt.Rows[0]["salesord"].ToString() + "&hss=" + dt.Rows[0]["hss"].ToString()+"&jm="+ dt.Rows[0]["itemnum"].ToString()+ "'
                                                    //string KeyValue, string eamil, string leix, string text, string wxeamil, string sxh, string fzeamil, string msg

                                                    CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFIN.Rows[0]["salesord"].ToString(), dtFIN.Rows[0]["hss"].ToString(), dtFIN.Rows[0]["itemnum"].ToString());
                                                    Thread.Sleep(3000);
                                                    itemPc.SetValue(pc, "已同意");
                                                    //EmailTo(KeyValue, strReceviceEmail, name.ToLower(), dt.Rows[0]["nr"].ToString(), strWxAccount, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "<span  style='color:red'>系统已替您查询，条件已满足，请点击同意！</span>");
                                                    break;
                                                }
                                                else
                                                {
                                                    BindEamil(KeyValue, name.ToLower(), strReceviceEmail, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "沈玲贤", "QAD暂无数据!", "", name.ToLower());
                                                    itemPc.SetValue(pc, "不同意");
                                                    break;
                                                }
                                            }


                                            if (name.ToLower() == "xdd")
                                            {
                                                finCount++;
                                                string ssql = string.Format(@"select a.* from [10.2.50.27].MYOA.[dbo].T_SaleOrderForm a
                                     left join [10.2.50.27].MYOA.[dbo].T_SaleOrderDetail b on a.ID=b.FormId  where OrderNo='{0}' and HAT_Code='{1}'", list.Rows[0]["salesord"].ToString(), list.Rows[0]["itemnum"].ToString());
                                                DataTable ddt = DataFactory.Database().FindTableBySql(ssql);
                                                if (ddt.Rows.Count > 0)
                                                {
                                                    //KeyValue=" + KeyValue + "&num=1&con=" + leix + "&Names=" + eamil + "&lex=" + text + "&sxh=" + sxh + "&fzeamil=" + fzeamil + "&salesord=" + dt.Rows[0]["salesord"].ToString() + "&hss=" + dt.Rows[0]["hss"].ToString()+"&jm="+ dt.Rows[0]["itemnum"].ToString()+ "'
                                                    //string KeyValue, string eamil, string leix, string text, string wxeamil, string sxh, string fzeamil, string msg

                                                    CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFIN.Rows[0]["salesord"].ToString(), dtFIN.Rows[0]["hss"].ToString(), dtFIN.Rows[0]["itemnum"].ToString());
                                                    itemPc.SetValue(pc, "已同意");
                                                    Thread.Sleep(3000);
                                                    //EmailTo(KeyValue, strReceviceEmail, name.ToLower(), dt.Rows[0]["nr"].ToString(), strWxAccount, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "<span  style='color:red'>系统已替您查询，条件已满足，请点击同意！</span>");
                                                    break;
                                                }
                                                else
                                                {
                                                    BindEamil(KeyValue, name.ToLower(), strReceviceEmail, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "沈玲贤", "QAD暂无数据!", "", name.ToLower());
                                                    itemPc.SetValue(pc, "不同意");
                                                    break;
                                                }
                                            }
                                            //4.1件码进QAD
                                            // || name.ToLower() == "gyfb"
                                            if (name.ToLower() == "jmqad")
                                            {
                                                finCount++;
                                                OA.Controllers.SalerController.DataSynWebService("Item Master");
                                                Thread.Sleep(10000);
                                                string sqlts = string.Format(@"select Status from [10.2.50.27].QADProd.dbo.ItemMaster where ItemNum='{0}'", list.Rows[0]["itemnum"].ToString());
                                                DataTable dtt = DataFactory.Database().FindTableBySql(sqlts);

                                                /*
                                                条件： 显示，QAD件码信息状态，是否为AC（如附图1），
                                                是AC，显示”可以直接通过“；
                                                如QAD无件码信息或状态不是AC，请显示“否，请进入QAD审核件码”     
                                                */
                                                if (dtt.Rows.Count > 0)
                                                {
                                                    if (dtt.Rows[0][0].ToString() == "AC")
                                                    {
                                                        CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFIN.Rows[0]["salesord"].ToString(), dtFIN.Rows[0]["hss"].ToString(), dtFIN.Rows[0]["itemnum"].ToString());
                                                        itemPc.SetValue(pc, "已同意");
                                                        Thread.Sleep(3000);
                                                        //EmailTo(KeyValue, strReceviceEmail, name.ToLower(), dt.Rows[0]["nr"].ToString(), strWxAccount, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "<span  style='color:red'>系统已替您查询，条件已满足,请点击同意！</span>");
                                                        break;
                                                    }
                                                    else
                                                    {
                                                        itemPc.SetValue(pc, "审批中");
                                                        EmailCW(KeyValue, strReceviceEmail, name.ToLower(), dt.Rows[0]["nr"].ToString(), strWxAccount, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "<span  style='color:red'>系统已替您查询，条件未满足,请手动处理！</span>");
                                                        break;
                                                    }
                                                }
                                                else
                                                {
                                                    itemPc.SetValue(pc, "审批中");
                                                    EmailCW(KeyValue, strReceviceEmail, name.ToLower(), dt.Rows[0]["nr"].ToString(), strWxAccount, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "<span  style='color:red'>系统已替您查询，条件未满足,请手动处理！</span>");
                                                    break;
                                                }


                                            }

                                            //7.2在QAD中下WO
                                            if (name.ToLower() == "qadpmc")
                                            {
                                                finCount++;
                                                OA.Controllers.SalerController.DataSynWebService("WorkOrder");
                                                Thread.Sleep(10000);
                                                string sqlts = string.Format(@"select * from [10.2.50.27].QADProd.dbo.WorkOrdMaster where WorkOrd='{0}'", entity.salenum);
                                                DataTable dtt = DataFactory.Database().FindTableBySql(sqlts);
                                                if (DataHelper.IsExistRows(dtt))
                                                {
                                                    if (dtt.Rows.Count > 0)
                                                    {
                                                        CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFIN.Rows[0]["salesord"].ToString(), dtFIN.Rows[0]["hss"].ToString(), dtFIN.Rows[0]["itemnum"].ToString());
                                                        itemPc.SetValue(pc, "已同意");
                                                        Thread.Sleep(3000);
                                                        //EmailTo(KeyValue, strReceviceEmail, name.ToLower(), dt.Rows[0]["nr"].ToString(), strWxAccount, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "<span  style='color:red'>系统已替您查询，条件已满足,请点击同意！</span>");
                                                        break;
                                                    }
                                                    else
                                                    {
                                                        BindEamil(KeyValue, name.ToLower(), strReceviceEmail, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "沈玲贤", dt.Rows[0]["nr"].ToString(), "", name.ToLower());
                                                        itemPc.SetValue(pc, "不同意");
                                                        break;
                                                    }
                                                }
                                            }

                                            if (name.ToLower() == "qdkd")
                                            {
                                                CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFIN.Rows[0]["salesord"].ToString(), dtFIN.Rows[0]["hss"].ToString(), dtFIN.Rows[0]["itemnum"].ToString());
                                                itemPc.SetValue(pc, "已同意");
                                                Thread.Sleep(3000);
                                                break;
                                            }
                                            #endregion

                                            #region FS自动过灯

                                            if (name.ToLower() == "equipment")
                                            {
                                                finCount++;
                                                CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFIN.Rows[0]["salesord"].ToString(), dtFIN.Rows[0]["hss"].ToString(), dtFIN.Rows[0]["itemnum"].ToString());
                                                itemPc.SetValue(pc, "已同意");
                                                Thread.Sleep(3000);
                                                break;
                                            }
                                            if (name.ToLower() == "safety")
                                            {
                                                finCount++;
                                                CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFIN.Rows[0]["salesord"].ToString(), dtFIN.Rows[0]["hss"].ToString(), dtFIN.Rows[0]["itemnum"].ToString());
                                                itemPc.SetValue(pc, "已同意");
                                                Thread.Sleep(3000);
                                                break;
                                            }
                                            if (name.ToLower() == "environment")
                                            {
                                                finCount++;
                                                CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFIN.Rows[0]["salesord"].ToString(), dtFIN.Rows[0]["hss"].ToString(), dtFIN.Rows[0]["itemnum"].ToString());
                                                itemPc.SetValue(pc, "已同意");
                                                Thread.Sleep(3000);
                                                break;
                                            }
                                            #endregion

                                            #region DE自动过灯
                                            int finCountTo = 0;


                                            string sqlFINTo = string.Format(@" select salesord,itemnum,process,DATEDIFF(Minute,CreateDate,GETDATE())/60 as hss from PMC_ProductionGreenLight where id='{0}'", KeyValue);
                                            DataTable dtFINTo = DataFactory.Database().FindTableBySql(sqlFINTo.ToString());
                                            //5.1下销售订单
                                            if (name.ToLower() == "mbom")
                                            {
                                                finCountTo++;
                                                CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                itemPc.SetValue(pc, "已同意");
                                                Thread.Sleep(3000);
                                                break;

                                            }
                                            if (name.ToLower() == "staff")
                                            {
                                                finCountTo++;
                                                BindEamil(KeyValue, name.ToLower(), strReceviceEmail, dt.Rows[0]["sxsx"].ToString(), strSendEmail, ManageProvider.Provider.Current().UserName, "路径:\\10.2.50.69\\档案公共盘\\ME\\106-尺寸加工链、未能找到ECN文件!", "", name.ToLower());
                                                itemPc.SetValue(pc, "已同意");
                                                break;

                                            }
                                            if (name.ToLower() == "procedures")
                                            {

                                                finCountTo++;
                                                PMC_ProductionGreenLight cesfd = repositoryfactory.Repository().FindEntity(KeyValue);
                                                if (cesfd.custemname == "SRC")
                                                {

                                                    CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                    itemPc.SetValue(pc, "已同意");
                                                    break;
                                                }
                                                else
                                                {
                                                    var filePath = @"E:\3D对比报告\" + entity.itemnum;
                                                    DataAccessManager damExcel = DataAccessFactory.Create(DBType.DBExcel, filePath);
                                                    DirectoryInfo folder = new DirectoryInfo(filePath);
                                                    string isname = "";

                                                    if (Directory.Exists(filePath))//如果不存在
                                                    {
                                                        //有文件的话查找Pdf的文件
                                                        foreach (FileInfo file in folder.GetFiles("*.pdf"))
                                                        {
                                                            //Pdf文件名
                                                            isname = file.Name;
                                                        }
                                                        if (isname != "")
                                                        {

                                                            //CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                            //itemPc.SetValue(pc, "已同意");
                                                            //break;
                                                            string fjer = "\\\\10.2.50.66\\部门公共盘\\ME\\105-加工3D及对比报告\\" + entity.itemnum + "\\" + isname;
                                                            //CEOEmailTo(KeyValue, strReceviceEmail, name.ToLower(), dt.Rows[0]["nr"].ToString(), strWxAccount, dt.Rows[0]["sxsx"].ToString(), strSendEmail, fjer, "", null, name.ToLower());
                                                            //break;
                                                            CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                            itemPc.SetValue(pc, "已同意");
                                                            Thread.Sleep(3000);
                                                            FileTo(KeyValue, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), fjer, "", null);
                                                            break;
                                                        }
                                                        else
                                                        {
                                                            BindEamil(KeyValue, name.ToLower(), strReceviceEmail, dt.Rows[0]["sxsx"].ToString(), strSendEmail, ManageProvider.Provider.Current().UserName, "未能找到加工3D及对比报告文件、路径:\\10.2.50.66\\部门公共盘\\ME\\105-加工3D及对比报告", "", name.ToLower());
                                                            itemPc.SetValue(pc, "不同意");
                                                            break;
                                                        }
                                                    }
                                                }
                                            }
                                            //材料自动过灯
                                            if (name.ToLower() == "materials")
                                            {
                                                finCount++;
                                                #region 作废
                                                if ((entity.clpr != "" && entity.clpr != null && entity.clpr != "&nbsp;") || (entity.PR != "" && entity.PR != null && entity.PR != "&nbsp;"))
                                                {
                                                    CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                    itemPc.SetValue(pc, "已同意");
                                                    //Thread.Sleep(3000);
                                                    break;
                                                }
                                                //else
                                                //{
                                                //    if (entity.Satess == "是")
                                                //    {
                                                //        CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                //        itemPc.SetValue(pc, "已同意");
                                                //        Thread.Sleep(3000);
                                                //        break;
                                                //    }
                                                //    else
                                                //    {
                                                //        BindEamil(KeyValue, name.ToLower(), strReceviceEmail, dt.Rows[0]["sxsx"].ToString(), strSendEmail, ManageProvider.Provider.Current().UserName, dt.Rows[0]["nr"].ToString(), "", name.ToLower());
                                                //        itemPc.SetValue(pc, "不同意");
                                                //        break;
                                                //    }
                                                //}
                                                #endregion

                                                if (entity.Satess == "是")
                                                {
                                                    CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                    itemPc.SetValue(pc, "已同意");
                                                    //Thread.Sleep(3000);
                                                    break;
                                                }
                                                else
                                                {
                                                    PMC_ProductionGreenLight cesfd = repositoryfactory.Repository().FindEntity(KeyValue);
                                                    //                                                 if (cesfd.custemname == "SRC")
                                                    //                                                 {
                                                    //                                                     string jh = CLPURBInd(entity.itemnum);//件码编号  
                                                    //                                                     string tzkcsql = string.Format(@"select id,日期,供应商,件号,(来料数量- (select isnull(sum(CONVERT(float, 数量)),0)  from PMC_WLEJBM where bid=a.id )) sl,
                                                    //REPLACE(REPLACE( 规格,'φ',''),' ','') 规格 from PMC_WLSHTZ a where 1=1   and 件号='{0}'", jh);
                                                    //                                                     DataTable ygt = DataFactory.Database().FindTableBySql(tzkcsql);
                                                    //                                                     if (ygt.Rows.Count > 0)
                                                    //                                                     {
                                                    //                                                         if (Convert.ToInt32(ygt.Rows[0]["sl"]) >= Convert.ToInt32(entity.jlsl))
                                                    //                                                         {
                                                    //                                                             //开灯
                                                    //                                                             itemPc.SetValue(pc, "已同意");
                                                    //                                                             HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–立刻】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.1）、灯色绿、系统已自动查询库存为:" + ygt.Rows[0]["sl"].ToString() + "、交量:" + entity.jlsl + "。条件满足已自动开灯！");
                                                    //                                                             break;
                                                    //                                                         }
                                                    //                                                         else
                                                    //                                                         {
                                                    //                                                             //数量不足
                                                    //                                                             itemPc.SetValue(pc, "不同意");
                                                    //                                                             HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–立刻】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.1）、灯色红、系统已自动查询库存为:" + ygt.Rows[0]["sl"].ToString() + "、交量:" + entity.jlsl + "。条件不满足！");
                                                    //                                                             break;
                                                    //                                                         }
                                                    //                                                     }
                                                    //                                                     else
                                                    //                                                     {
                                                    //                                                         //未能查询到该件码已进入系统
                                                    //                                                         itemPc.SetValue(pc, "不同意");
                                                    //                                                         HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–立刻】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.1）、灯色红、系统未能在物料收货台账中查询到该件码" + jh + ",你选择的棒料或者锻件数据对吗？？？");
                                                    //                                                         break;
                                                    //                                                     }
                                                    //                                                 }
                                                    //                                                 else
                                                    //                                                 {
                                                    #region 锻件、棒料、铸件自动过灯

                                                    try
                                                    {

                                                        string jh = CLPURBInd(entity.itemnum);//件码编号
                                                        if (jh == "")
                                                        {

                                                            itemPc.SetValue(pc, "不同意");
                                                            QbEmail(KeyValue, "Jeff.Pan@herm-archer.com,Peter.Tang@herm-archer.com", "materials", "原材料在库及PO确认", "5.1", "Kyle.sun@herm-archer.com", "<br/>未能在文件中\\10.2.50.69\\档案公共盘\\ME\\2-新品信息\\8.M-BOM找到对应的:" + entity.itemnum + "、请纠正错误，纠正完成后，通知PMC重新直接开灯!<br/>", "立刻");
                                                            break;
                                                        }
                                                        string Names = jh.Replace(" ", "");
//                                                        if (Names.Contains("1X"))
//                                                        {
//                                                            //锻件
//                                                            string tsql = string.Format(@" select id,REPLACE( 锻件简称,'D','') 锻件简称,材料,汉捷件号,万昊通寄售量,汉捷消耗量,万昊通库存量,汉捷库存,CreateDate,ModifyDate,( isnull(万昊通寄售量,0)-ISNULL( 汉捷消耗量,0)) 寄售库剩余量,
//(( isnull(万昊通寄售量,0)-ISNULL( 汉捷消耗量,0))+ISNULL(万昊通库存量,0)+ISNULL(汉捷库存,0)) sl from HJBack.dbo.HJ_GYSGL where 1=1 and 汉捷件号='{0}'", Names);
//                                                            DataTable ddt = DataFactory.Database().FindTableBySql(tsql);
//                                                            if (ddt.Rows.Count > 0)
//                                                            {
//                                                                //有锻件数据
//                                                                double sun = 0;
//                                                                for (int i = 0; i < ddt.Rows.Count; i++)
//                                                                {
//                                                                    sun += Convert.ToDouble(ddt.Rows[i]["sl"]);
//                                                                }
//                                                                if (sun - 100 >= Convert.ToDouble(entity.jlsl))
//                                                                {
//                                                                    itemPc.SetValue(pc, "已同意");
//                                                                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–立刻】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.1）、系统已自动查询锻件库存满足！、灯色绿、锻件件号为:" + Names + "、寄售库剩余量=" + ddt.Rows[0]["寄售库剩余量"].ToString() + "，万昊通库存量=" + ddt.Rows[0]["万昊通库存量"].ToString() + "、汉捷库存=" + ddt.Rows[0]["汉捷库存"].ToString() + "、总库存（万昊通库存量+汉捷库量+寄售库量）=" + ddt.Rows[0]["sl"].ToString() + "、交量：" + entity.jlsl + "、已自动开灯<br/>");
//                                                                    break;
//                                                                }
//                                                                else
//                                                                {
//                                                                    int count = Convert.ToInt32(Convert.ToDouble(entity.jlsl) - sun);


//                                                                    itemPc.SetValue(pc, "不同意");
//                                                                    QbEmail(KeyValue, "Jeff.Pan@herm-archer.com,Peter.Tang@herm-archer.com", "materials", "原材料在库及PO确认", "5.1", "Kyle.sun@herm-archer.com", "<br/>  锻件库存数量小于交量、锻件件号为:" + Names + "、寄售库剩余量=" + ddt.Rows[0]["寄售库剩余量"].ToString() + "，万昊通库存量=" + ddt.Rows[0]["万昊通库存量"].ToString() + "、汉捷库存=" + ddt.Rows[0]["汉捷库存"].ToString() + "、总库存（万昊通库存量+汉捷库量+寄售库量）=" + ddt.Rows[0]["sl"].ToString() + "、交量" + entity.jlsl + "个、缺少" + count + "个。 请纠正错误，纠正完成后，通知PMC重新直接开灯!<br/> ", "立刻");
//                                                                    break;
//                                                                }
//                                                            }
//                                                            else
//                                                            {
//                                                                //无锻件数据
//                                                                itemPc.SetValue(pc, "不同意");
//                                                                QbEmail(KeyValue, "Jeff.Pan@herm-archer.com,Peter.Tang@herm-archer.com", "materials", "原材料在库及PO确认", "5.1", "Kyle.sun@herm-archer.com", "<br/>锻件库存中无该件号、锻件件号为:" + Names + "、请纠正错误，纠正完成后，通知PMC重新直接开灯。<br/>", "立刻");
//                                                                break;

//                                                            }
//                                                        }
//                                                        else 
                                                        if (Names.Contains("B4"))
                                                        {
                                                            //棒料
                                                            string tsql = string.Format(@"select id,日期,供应商,件号,(来料数量- (select isnull(sum(CONVERT(float, 数量)),0)  from PMC_WLEJBM where bid=a.id )) sl,REPLACE(REPLACE( 规格,'φ',''),' ','') 规格 from PMC_WLSHTZ a where 1=1  and 型号 like '%棒料%' and 件号='{0}'", Names);
                                                            DataTable ddt = DataFactory.Database().FindTableBySql(tsql);
                                                            if (ddt.Rows.Count > 0)
                                                            {
                                                                //有棒料数据
                                                                double sun = 0;
                                                                for (int i = 0; i < ddt.Rows.Count; i++)
                                                                {
                                                                    sun += Convert.ToDouble(ddt.Rows[i]["sl"]);
                                                                }
                                                                string dounum = PURCLPURBInd(entity.itemnum, ddt.Rows[0]["规格"].ToString());
                                                                if (dounum != "0")
                                                                {
                                                                    //转换后的（单个）公斤数   
                                                                    double sum = Convert.ToDouble(dounum);
                                                                    //汉捷目前库存-安全库存100  -   客户数量*（单个）公斤数   
                                                                    int muns = Convert.ToInt32(sun - Convert.ToDouble(entity.jlsl) * sum);
                                                                    if (muns >= 0)
                                                                    {
                                                                        finCount--;
                                                                        itemPc.SetValue(pc, "已同意");
                                                                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–立刻】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.1）、灯色绿、系统已自动查询棒料库存满足！、棒料件号为:" + Names + "、（已乘单个公斤数）库存：" + (sun * sum) * 1 + "交量：" + entity.jlsl + "、已自动开灯<br/>");
                                                                        break;

                                                                    }
                                                                    else
                                                                    {
                                                                        itemPc.SetValue(pc, "不同意");
                                                                        QbEmail(KeyValue, "Jeff.Pan@herm-archer.com,Peter.Tang@herm-archer.com", "materials", "原材料在库及PO确认", "5.1", "Kyle.sun@herm-archer.com", "<br/>棒料件号为:" + Names + "、棒料库存数量小于交量、（已乘单个公斤数）库存：" + (sun * sum) * 1 + "交量：" + entity.jlsl + "、缺少" + muns + "个。 请纠正错误，纠正完成后，通知PMC重新直接开灯!<br/>", "立刻");
                                                                        break;
                                                                    }

                                                                }
                                                                else
                                                                {
                                                                    itemPc.SetValue(pc, "不同意");
                                                                    QbEmail(KeyValue, "Jeff.Pan@herm-archer.com,Peter.Tang@herm-archer.com", "materials", "原材料在库及PO确认", "5.1", "Kyle.sun@herm-archer.com", "<br/>未在铝棒库存计算中找到对应的件码：" + entity.itemnum + "、请加入、请纠正错误，纠正完成后，通知PMC重新直接开灯!<br/>", "立刻");
                                                                    break;
                                                                }
                                                            }
                                                            else
                                                            {

                                                                itemPc.SetValue(pc, "不同意");
                                                                QbEmail(KeyValue, "Jeff.Pan@herm-archer.com,Peter.Tang@herm-archer.com", "materials", "原材料在库及PO确认", "5.1", "Kyle.sun@herm-archer.com", "<br/>、棒料件号为:" + Names + "棒料库存中无该件号、请纠正错误，纠正完成后，通知PMC重新直接开灯。<br/>", "立刻");
                                                                break;
                                                            }
                                                        }
                                                        else if (Names.Contains("1C") || Names.Contains("1X"))
                                                        {
                                                            //铸件
                                                            string tsql = string.Format(@"select id,日期,供应商,件号,(来料数量- (select isnull(sum(CONVERT(float, 数量)),0)  from PMC_WLEJBM where bid=a.id )) sl,REPLACE(REPLACE( 规格,'φ',''),' ','') 规格 from PMC_WLSHTZ a where 1=1  and (型号 like '%铸件%' OR 型号 like '%锻件%' )  and 件号='{0}'", Names);
                                                            DataTable ddt = DataFactory.Database().FindTableBySql(tsql);
                                                            if (ddt.Rows.Count > 0)
                                                            {
                                                                //有铸件数据
                                                                double sun = 0;
                                                                for (int i = 0; i < ddt.Rows.Count; i++)
                                                                {
                                                                    sun += Convert.ToDouble(ddt.Rows[i]["sl"]);
                                                                }

                                                                int muns = Convert.ToInt32(sun - Convert.ToDouble(entity.jlsl));
                                                                if (muns >= 0)
                                                                {
                                                                    finCount--;
                                                                    itemPc.SetValue(pc, "已同意");
                                                                    string usql1 = string.Format(@"update PMC_ProductionGreenLight set materials='1' where id='{0}'   update PMC_ProState set materials='已同意' where Sid='{0}' ", KeyValue);
                                                                    DataFactory.Database().FindTableBySql(usql1);
                                                                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.1）灯色绿、系统已自动查询铸件库存满足！、铸件件号为:" + Names + "、库存：" + (sun * 1) + "交量：" + entity.jlsl + "、已自动开灯<br/>");

                                                                }
                                                                else
                                                                {
                                                                    string usql1 = string.Format(@"update PMC_ProductionGreenLight set materials='1' where id='{0}'   update PMC_ProState set materials='申请中' where Sid='{0}' ", KeyValue);
                                                                    DataFactory.Database().FindTableBySql(usql1);
                                                                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.1）灯色红、系统已查询铸件库存不满足！、铸件件号为:" + Names + "、库存：" + (sun * 1) + "交量：" + entity.jlsl + "、无法开灯<br/>");
                                                                    //return Content(new JsonMessage { Success = true, Code = "1", Message = "件码为：" + entity.itemnum + "事项号（5.1）灯色红、系统已查询铸件库存不满足！、铸件件号为:" + Names + "、库存：" + (sun * 1) + "交量：" + entity.jlsl + "、无法开灯<br/>" }.ToString());
                                                                }
                                                            }
                                                            else
                                                            {
                                                                string usql = string.Format(@"update PMC_ProductionGreenLight set materials='1' where id='{0}'   update PMC_ProState set materials='申请中' where Sid='{0}' ", KeyValue);
                                                                DataFactory.Database().FindTableBySql(usql);
                                                                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.1）、灯色红、系统未能在物料收货台账中查询到该件码" + Names + ",你选择的棒料或者锻件数据对吗？？？");
                                                                //return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前已发送邮件至事项号（5.1）" }.ToString());
                                                            }
                                                        }
                                                        else
                                                        {
                                                            itemPc.SetValue(pc, "不同意");
                                                            QbEmail(KeyValue, "Jeff.Pan@herm-archer.com,Peter.Tang@herm-archer.com", "materials", "原材料在库及PO确认", "5.1", "Kyle.sun@herm-archer.com", "<br/>路径为：\\10.2.50.69\\档案公共盘\\ME\\2-新品信息\\8.M-BOM。 原因附件格式有问题、未能在附件中找到数据、纠正完成后，通知PMC重新直接开灯。<br/>", "立刻");
                                                            break;
                                                        }
                                                    }
                                                    catch (Exception )
                                                    {


                                                        itemPc.SetValue(pc, "不同意");
                                                        QbEmailTo(KeyValue, "Jeff.Pan@herm-archer.com,Peter.Tang@herm-archer.com", "materials", "原材料在库及PO确认", "5.1", "Kyle.sun@herm-archer.com", "立刻");
                                                        break;
                                                    }
                                                    #endregion
                                                    //}
                                                }
                                            }
                                            #endregion
                                            #region QA自动过灯

                                            if (name.ToLower() == "gng")
                                            {

                                                string txts = "";
                                                string pathlj = ShowExcel(entity.itemnum, out txts);
                                                if (pathlj != "")
                                                {
                                                    finCount++;
                                                    CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                    itemPc.SetValue(pc, "已同意");
                                                    Thread.Sleep(3000);
                                                    FileTo(KeyValue, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), pathlj, "", null);
                                                    break;
                                                    //CEOEmailTo(KeyValue, strReceviceEmail, name.ToLower(), dt.Rows[0]["nr"].ToString(), strWxAccount, dt.Rows[0]["sxsx"].ToString(), strSendEmail, pathlj, "", null, name.ToLower());
                                                    //break;
                                                }
                                                else
                                                {
                                                    BindEamil(KeyValue, name.ToLower(), strReceviceEmail, dt.Rows[0]["sxsx"].ToString(), strSendEmail, ManageProvider.Provider.Current().UserName, "检测软件在\\10.2.50.69\\档案公共盘\\DE\\尺寸清单存档。未法找到该文件。请速去处理!!", "", name.ToLower());
                                                    itemPc.SetValue(pc, "不同意");
                                                    break;
                                                }

                                            }

                                            if (name.ToLower() == "gngg")
                                            {
                                                List<string> msd = new List<string>();
                                                //递归查询、有返回true
                                                bool isok = ADcDGBind(entity.itemnum, "", 0, entity.id, out msd, "");
                                                if (isok)
                                                {
                                                    CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                    itemPc.SetValue(pc, "已同意");
                                                    Thread.Sleep(3000);
                                                    FileTo(KeyValue, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), "", "", msd);
                                                    break;
                                                }
                                                else
                                                {
                                                    BindEamil(KeyValue, name.ToLower(), strReceviceEmail, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "张寅", dt.Rows[0]["nr"].ToString(), "<br/>件码为：" + entity.itemnum + "没找到该文件下有控制计划的PDF！", name.ToLower());
                                                    itemPc.SetValue(pc, "不同意");
                                                    break;
                                                }
                                            }
                                            #endregion
                                            #region DE自动过灯
                                            if (name.ToLower() == "drawing")
                                            {
                                                string ssql = string.Format(@"   select * from Base_CommonAccessory where CommonId = '{0}-EBOM'", KeyValue);
                                                DataTable dt3 = DataFactory.Database().FindTableBySql(ssql);
                                                string sqsl = string.Format(@"   select * from Base_CommonAccessory where CommonId = '{0}-QAD'", KeyValue);
                                                DataTable dt1 = DataFactory.Database().FindTableBySql(sqsl);
                                                string sqsls = string.Format(@"   select * from Base_CommonAccessory where CommonId = '{0}-SQS'", KeyValue);
                                                DataTable dt4 = DataFactory.Database().FindTableBySql(sqsls);
                                                if (dt3.Rows.Count > 0 && dt1.Rows.Count > 0 && dt4.Rows.Count > 0)
                                                {
                                                    finCount++;
                                                    CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                    itemPc.SetValue(pc, "已同意");
                                                    Thread.Sleep(3000);
                                                    FileTo(KeyValue, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), "", "", null);

                                                    List<string> gngg = new List<string>();
                                                    PMC_ProductionGreenLight cesfd = repositoryfactory.Repository().FindEntity(KeyValue);
                                                    if (cesfd.custemname == "SRC")
                                                    {
                                                        string sqlsd = string.Format(@" update PMC_ProductionGreenLight set procedures=1 where id='{0}'", KeyValue);
                                                        DataFactory.Database().FindTableBySql(sqlsd);

                                                        PMC_ProductionGreenLight Oldentitys = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                                                        PMC_ProState pcs = DataFactory.Database().FindEntityByWhere<PMC_ProState>(" and Sid='" + KeyValue + "'");
                                                        entity.procedures = 1;
                                                        li.Add("procedures");
                                                        SetSubmitForm(entity, Oldentitys, pcs, KeyValue, gngg);
                                                    }
                                                    break;
                                                    //CEOEmailTo(KeyValue, strReceviceEmail, name.ToLower(), dt.Rows[0]["nr"].ToString(), strWxAccount, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "", "", null);
                                                    //break;
                                                }
                                                else
                                                {
                                                    BindEamil(KeyValue, name.ToLower(), strReceviceEmail, dt.Rows[0]["sxsx"].ToString(), strSendEmail, ManageProvider.Provider.Current().UserName, dt.Rows[0]["nr"].ToString(), "", name.ToLower());
                                                    itemPc.SetValue(pc, "不同意");
                                                    break;
                                                }

                                            }
                                            #endregion


                                            #region ME自动过灯
                                            if (name.ToLower() == "gyfb")
                                            {

                                                //  bool isok = DcDGBind(entity.itemnum, "", 0,entity.id);
                                                List<string> msd = new List<string>();
                                                //递归查询、有返回true
                                                bool isok = ADcDGBind(entity.itemnum, "", 0, entity.id, out msd, "");
                                                List<string> pcite = new List<string>();
                                                if (isok)
                                                {
                                                    string sqsl = string.Format(@"select * ,TotalCount=(select top 1  case when TotalCount>=0 then TotalCount else 0 end TotalCount  from  [10.2.50.27].myoa.[dbo].T_Crib_Cell WHERE CellFormat=ToolCodet and marks=1),
JBKY=(select count(*) as kysl from [10.2.50.27].myoa.[dbo].T_Crib_tool a left join [10.2.50.27].myoa.[dbo].T_Crib_Cell b on a.cellid=b.id where a.marks=1 and b.marks=1 and b.CellFormat=ToolCodet and scrapstate=1 and instate=1) from (
select ( case when PATINDEX('%（%' , ToolCodes) > 0 then replace(SUBSTRING(ToolCodes ,PATINDEX('%（%' , ToolCodes)+1,30),'）','') else ToolCodes end ) as ToolCodet,* from (
select  case when PATINDEX('%（%' , ToolCode) > 0 then replace(SUBSTRING(ToolCode ,PATINDEX('%（%' , ToolCode)+1,30),'）','') else ToolCode end as ToolCodes ,* from 
 [10.2.50.27].myoa.[dbo].T_Me_ProcessingDataDetail where MeToolId in(select ID from   [10.2.50.27].myoa.[dbo].T_Me_ProcessingData where MeCode='{0}' ) ) g
 where  ToolCodes <>'' and ToolCodes <>'N/A'   and marks='1'
 ) t ", entity.itemnum);
                                                    DataTable dt1 = DataFactory.Database().FindTableBySql(sqsl);

                                                    if (dt1.Rows.Count > 0)
                                                    {
                                                        #region 样式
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
                                                        #endregion
                                                        StringBuilder sbNew = new StringBuilder();
                                                        sbNew.Append("以下是件码：" + entity.itemnum + "工单号："+entity.salenum+ "预计完成工件数量："+entity.jlsl + "的工艺加工文件中所使用到的工装刀具检具库存信息<br/>");
                                                        sbNew.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
                                                        sbNew.Append("<tr>");
                                                        sbNew.Append("<th style='" + thStyle + "'>料号</th>");
                                                        sbNew.Append("<th style='" + thStyle + "'>总库存数</th>");
                                                        sbNew.Append("<th style='" + thStyle + "'>几把可用？</th>");
                                                        sbNew.Append("</tr>");
                                                        string sqlNew = string.Format(@"select * ,TotalCount=(select top 1  case when TotalCount>=0 then TotalCount else 0 end TotalCount  from  [10.2.50.27].myoa.[dbo].T_Crib_Cell WHERE CellFormat=ToolCodet and marks=1),
JBKY=(select count(*) as kysl from [10.2.50.27].myoa.[dbo].T_Crib_tool a left join [10.2.50.27].myoa.[dbo].T_Crib_Cell b on a.cellid=b.id where a.marks=1 and b.marks=1 and b.CellFormat=ToolCodet and scrapstate=1 and instate=1) from (
select ( case when PATINDEX('%（%' , ToolCodes) > 0 then replace(SUBSTRING(ToolCodes ,PATINDEX('%（%' , ToolCodes)+1,30),'）','') else ToolCodes end ) as ToolCodet,* from (
select  case when PATINDEX('%（%' , ToolCode) > 0 then replace(SUBSTRING(ToolCode ,PATINDEX('%（%' , ToolCode)+1,30),'）','') else ToolCode end as ToolCodes ,* from 
 [10.2.50.27].myoa.[dbo].T_Me_ProcessingDataDetail where MeToolId in(select ID from   [10.2.50.27].myoa.[dbo].T_Me_ProcessingData where MeCode='{0}' ) ) g
 where  ToolCodes <>'' and ToolCodes <>'N/A'   and marks='1'
 ) t  where ToolCodet in (select cellformat from [10.2.50.27].myoa.[dbo].T_Crib_Cell where CellFormat=ToolCodes and storeid=3)", entity.itemnum);
                                                        DataTable dtNew = DataFactory.Database().FindTableBySql(sqlNew);
                                                        if (DataHelper.IsExistRows(dtNew))
                                                        {
                                                            for (int i = 0; i < dtNew.Rows.Count; i++)
                                                            {
                                                                sbNew.Append("<tr>");
                                                                sbNew.Append("<td style='" + tdStyle + "'>" + dtNew.Rows[i]["ToolCodet"].ToString() + "</td>");
                                                                sbNew.Append("<td style='" + tdStyle + "'>" + dtNew.Rows[i]["TotalCount"].ToString() + "</td>");
                                                                sbNew.Append("<td style='" + tdStyle + "'>" + dtNew.Rows[i]["JBKY"].ToString() + "</td>");
                                                                sbNew.Append("</tr>");
                                                            }
                                                        }
                                                        sbNew.Append("</table>");
                                                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "liufu.pan@herm-archer.com", "PMC@herm-archer.com", "lan.ji@herm-archer.com", "mike.wang@herm-archer.com" }, new List<string>() { "peter.tang@herm-archer.com", "jeff.pan@herm-archer.com" }, new List<string>() { "kyle.sun@herm-archer.com" }, null, "工艺文件涉及到的刀具数据通知", sbNew.ToString() + "<br>请PMC及时回应，根据通知的内容协同ME分析后，点击<a href='http://localhost:8083/pmc/PMC_ProductionGreenLight/DJISGY?PartCode="+ entity.itemnum + "&YJWCL="+ entity.jlsl + "'>够</a>或<a href='http://localhost:8083/pmc/PMC_ProductionGreenLight/CommonEmailYM?PartCode=" + entity.itemnum + "&YJWCL=" + entity.jlsl + "'>不够</a>，完成回应。");

                                                        StringBuilder sb = new StringBuilder();
                                                        sb.Append("件码为：" + entity.itemnum + "<br/>");
                                                        sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
                                                        sb.Append("<tr>");
                                                        sb.Append("<th style='" + thStyle + "'>料号</th>");
                                                        sb.Append("<th style='" + thStyle + "'>全称</th>");
                                                        sb.Append("</tr>");
                                                        int num = 0;
                                                        for (int i = 0; i < dt1.Rows.Count; i++)
                                                        {
                                                            sbNew.Append("<tr>");
                                                            sbNew.Append("<td style='" + tdStyle + "'>" + dt1.Rows[i]["ToolCodet"].ToString() + "</td>");
                                                            sbNew.Append("<td style='" + tdStyle + "'>" + dt1.Rows[i]["TotalCount"].ToString() + "</td>");
                                                            sbNew.Append("<td style='" + tdStyle + "'>" + dt1.Rows[i]["JBKY"].ToString() + "</td>");
                                                            sbNew.Append("</tr>");

                                                            string sqlss = string.Format(@"select * from [10.2.50.27].myoa.[dbo].T_Crib_Cell where CellFormat  like '%{0}%'  and TotalCount>0", dt1.Rows[i]["ToolCodet"].ToString().Trim());
                                                            DataTable sfg = DataFactory.Database().FindTableBySql(sqlss);
                                                            if (sfg.Rows.Count == 0)
                                                            {
                                                                string ksl = string.Format(@" delete from PMC_DJB where jgd='{0}'", entity.itemnum);
                                                                DataFactory.Database().FindTableBySql(ksl);
                                                                string ksls = string.Format(@" insert into PMC_DJB values('{0}','{1}','{2}','{3}','{4}')", entity.itemnum, "", dt1.Rows[i]["ToolCodet"].ToString(), dt1.Rows[i]["ToolCode"].ToString(), DateTime.Now);
                                                                DataFactory.Database().FindTableBySql(ksls);
                                                                sb.Append("<tr>");
                                                                sb.Append("<td style='" + tdStyle + "'>" + dt1.Rows[i]["ToolCodet"].ToString() + "</td>");
                                                                sb.Append("<td style='" + tdStyle + "'>" + dt1.Rows[i]["ToolCode"].ToString() + "</td>");
                                                                sb.Append("</tr>");
                                                                num++;
                                                                pcite.Add(dt1.Rows[i]["ToolCodet"].ToString());
                                                            }
                                                        }
                                                        sb.Append("</table>");
                                                        
                                                        if (num > 0)
                                                        {
                                                            string gfs = string.Format(@" select * from PR_ApplyMaster where PRNumber='{0}'", entity.PR);
                                                            DataTable sfgs = DataFactory.Database().FindTableBySql(gfs);
                                                            if (sfgs.Rows.Count > 0)
                                                            {
                                                                finCount++;
                                                                CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                                itemPc.SetValue(pc, "已同意");
                                                                Thread.Sleep(3000);

                                                                List<string> gngg = new List<string>();
                                                                if (entity.Ordertype == "试")
                                                                {
                                                                    string sqlsd = string.Format(@" update PMC_ProductionGreenLight set gngg=1 where id='{0}'", KeyValue);
                                                                    DataFactory.Database().FindTableBySql(sqlsd);

                                                                    PMC_ProductionGreenLight Oldentitys = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                                                                    PMC_ProState pcs = DataFactory.Database().FindEntityByWhere<PMC_ProState>(" and Sid='" + KeyValue + "'");
                                                                    entity.gngg = 1;
                                                                    li.Add("gngg");
                                                                    SetSubmitForm(entity, Oldentitys, pcs, KeyValue, gngg);
                                                                }
                                                                break;
                                                            }
                                                            else
                                                            {
                                                                BindEamil(KeyValue, name.ToLower(), strReceviceEmail, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "潘留富", "<br/>入库里缺少的刀具、工装、夹具、请查看<br/>", "<br/>入库里缺少的刀具、工装、夹具、请查看<br/>" + sb, name.ToLower());
                                                                itemPc.SetValue(pc, "不同意");
                                                                break;
                                                            }
                                                        }
                                                        else
                                                        {
                                                            finCount++;
                                                            CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                            itemPc.SetValue(pc, "已同意");
                                                            Thread.Sleep(3000);

                                                            List<string> gngg = new List<string>();
                                                            if (entity.Ordertype == "试")
                                                            {
                                                                string sqlsd = string.Format(@" update PMC_ProductionGreenLight set gngg=1 where id='{0}'", KeyValue);
                                                                DataFactory.Database().FindTableBySql(sqlsd);

                                                                PMC_ProductionGreenLight Oldentitys = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                                                                PMC_ProState pcs = DataFactory.Database().FindEntityByWhere<PMC_ProState>(" and Sid='" + KeyValue + "'");
                                                                entity.gngg = 1;
                                                                li.Add("gngg");
                                                                SetSubmitForm(entity, Oldentitys, pcs, KeyValue, gngg);
                                                            }
                                                            break;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        BindEamil(KeyValue, name.ToLower(), strReceviceEmail, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "潘留富", "系统未能查询到设备工装清单内容、请至OA系统、工艺加工数据页面上传设备工装清单数据，在进行开灯操作!", "系统未能查询到设备工装清单内容、请至OA系统、工艺加工数据页面上传设备工装清单数据，在进行开灯操作!", name.ToLower());
                                                        itemPc.SetValue(pc, "不同意");
                                                        break;
                                                        //string gfs = string.Format(@" select * from PR_ApplyMaster where PRNumber='{0}'", entity.PR);
                                                        //DataTable sfgs = DataFactory.Database().FindTableBySql(gfs);
                                                        //if (sfgs.Rows.Count > 0)
                                                        //{
                                                        //    finCount++;
                                                        //    CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                        //    itemPc.SetValue(pc, "已同意");
                                                        //    Thread.Sleep(3000);

                                                        //    List<string> gngg = new List<string>();
                                                        //    if (entity.Ordertype == "试")
                                                        //    {
                                                        //        string sqlsd = string.Format(@" update PMC_ProductionGreenLight set gngg=1 where id='{0}'", KeyValue);
                                                        //        DataFactory.Database().FindTableBySql(sqlsd);

                                                        //        PMC_ProductionGreenLight Oldentitys = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                                                        //        PMC_ProState pcs = DataFactory.Database().FindEntityByWhere<PMC_ProState>(" and Sid='" + KeyValue + "'");
                                                        //        entity.gngg = 1;
                                                        //        li.Add("gngg");
                                                        //        SetSubmitForm(entity, Oldentitys, pcs, KeyValue, gngg);
                                                        //    }
                                                        //    break;
                                                        //}
                                                        //else
                                                        //{
                                                        //    BindEamil(KeyValue, name.ToLower(), strReceviceEmail, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "潘留富", "入库无任何数据！请将刀具、工装、夹具、入库<br/>", "<br/>入库无任何数据！请将刀具、工装、夹具、入库<br/>", name.ToLower());
                                                        //    itemPc.SetValue(pc, "不同意");
                                                        //    break;
                                                        //}

                                                    }

                                                }
                                                else
                                                {
                                                    BindEamil(KeyValue, name.ToLower(), strReceviceEmail, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "潘留富", "件码为：" + entity.itemnum + "没找到该文件下有控制计划的PDF！", "<br/>件码为：" + entity.itemnum + "没找到该文件下有控制计划的PDF！", name.ToLower());
                                                    itemPc.SetValue(pc, "不同意");
                                                    break;
                                                }
                                            }
                                            if (name.ToLower() == "pfmea")
                                            {
                                                if (entity.Ordertype == "量")
                                                {
                                                    List<string> msd = new List<string>();
                                                    //递归查询、有返回true
                                                    bool isok = ADcDGBind(entity.itemnum, "", 0, entity.id, out msd, "pfmea");
                                                    if (isok)
                                                    {
                                                        finCount++;
                                                        CLUpdate(KeyValue, "1", name.ToLower(), strReceviceEmail, dt.Rows[0]["nr"].ToString(), dt.Rows[0]["sxsx"].ToString(), strSendEmail, dtFINTo.Rows[0]["salesord"].ToString(), dtFINTo.Rows[0]["hss"].ToString(), dtFINTo.Rows[0]["itemnum"].ToString());
                                                        itemPc.SetValue(pc, "已同意");
                                                        break;
                                                    }
                                                    else
                                                    {
                                                        BindEamil(KeyValue, name.ToLower(), strReceviceEmail, dt.Rows[0]["sxsx"].ToString(), strSendEmail, ManageProvider.Provider.Current().UserName, "件码为：" + entity.itemnum + "没找到该文件下有PFMEA的PDF！<br/", "<br/>件码为：" + entity.itemnum + "没找到该文件下有PFMEA的PDF！<br/>", name.ToLower());
                                                        itemPc.SetValue(pc, "不同意");
                                                        break;
                                                    }
                                                }
                                                else
                                                {
                                                    itemPc.SetValue(pc, "已同意");
                                                    break;
                                                }
                                            }



                                            #endregion

                                            if (finCount >= 1)
                                            {
                                                EmailTo(KeyValue, strReceviceEmail, name.ToLower(), dt.Rows[0]["nr"].ToString(), strWxAccount, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "<span  style='color:red'>系统未查询到相关满足开灯的条件，请纠正错误，纠正完成后，通知PMC重新直接开灯！</span>");
                                            }
                                            else
                                            {
                                                EmailTo(KeyValue, strReceviceEmail, name.ToLower(), dt.Rows[0]["nr"].ToString(), strWxAccount, dt.Rows[0]["sxsx"].ToString(), strSendEmail, "");
                                            }

                                        }
                                        break;
                                    }
                                }
                            }
                        }
                        #endregion
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// PMC回应当前刀具够用220801 Kyle Add
        /// </summary>
        /// <param name="PartCode"></param>
        /// <param name="YJWCL"></param>
        /// <returns></returns>
        public ActionResult DJISGY(string PartCode, string YJWCL)
        {
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "liufu.pan@herm-archer.com", "PMC@herm-archer.com", "lan.ji@herm-archer.com", "mike.wang@herm-archer.com" }, new List<string>() { "peter.tang@herm-archer.com", "jeff.pan@herm-archer.com" }, new List<string>() { "kyle.sun@herm-archer.com" }, null, "工艺文件涉及到的刀具数据回应完成", "PMC已经确认，件码："+PartCode+"预计完成量："+YJWCL+"。当前刀具够用。");

            return Content("操作成功！");
        }
        [ManagerPermission(PermissionMode.PassLogin)]
        public ActionResult CommonEmailYM()
        {
            return View();
        }
        /// <summary>
        /// PMC回应当前刀具够用220801 Kyle Add
        /// </summary>
        /// <param name="PartCode"></param>
        /// <param name="YJWCL"></param>
        /// <returns></returns>
        public ActionResult DJISBGY(string PartCode, string YJWCL,string txtMessage)
        {
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "liufu.pan@herm-archer.com", "PMC@herm-archer.com", "lan.ji@herm-archer.com", "mike.wang@herm-archer.com" }, new List<string>() { "peter.tang@herm-archer.com", "jeff.pan@herm-archer.com" }, new List<string>() { "kyle.sun@herm-archer.com" }, null, "工艺文件涉及到的刀具数据回应完成", "PMC已经确认，件码：" + PartCode + "预计完成量：" + YJWCL + "。以下刀具信息不够用：<br>" + txtMessage+"");

            return Content("操作成功！");
        }
        /// <summary>
        /// 财务自动审批方法
        /// </summary>
        /// <param name="keyvalue">id</param>
        /// <param name="name">绿灯</param>
        public void FINZDState(string keyvalue, string name, string nr, string sx, string hss)
        {

            string str = string.Format(@"select * from PMC_ProductionGreenLight where id='{0}'", keyvalue);
            DataTable list = DataFactory.Database().FindTableBySql(str);

            #region 发送通知邮件
            string sst = string.Format(@" select * from PMC_lightlist where proName='{0}'", name);
            DataTable td = DataFactory.Database().FindTableBySql(sst);
            //发送邮件
            //负责人
            string code = td.Rows[0]["zrr"].ToString();
            string[] codeSplit = code.Split(',');
            string strReceviceEmail = "";
            for (int i = 0; i < codeSplit.Length; i++)
            {
                Base_User user = DataFactory.Database().FindEntityByWhere<Base_User>(" and code='" + codeSplit[i] + "'");
                strReceviceEmail += user.Email + ",";
            }
            strReceviceEmail = strReceviceEmail.TrimEnd(',');
            //批准人
            string code1 = td.Rows[0]["pzr"].ToString();
            string[] codeSplit1 = code1.Split(',');
            string strReceviceEmail1 = "";
            for (int i = 0; i < codeSplit1.Length; i++)
            {
                Base_User user = DataFactory.Database().FindEntityByWhere<Base_User>(" and code='" + codeSplit1[i] + "'");
                strReceviceEmail1 += user.Email + ",";
            }
            strReceviceEmail1 = strReceviceEmail1.TrimEnd(',');


            #endregion
            if (list.Rows.Count > 0)
            {
                switch (name)
                {

                    case "ddjqad":
                        string sqlts = string.Format(@"SELECT SUBSTRING(REPLACE(REPLACE(REPLACE(SalesOrd,'P',''),'S',''),'B',''),1,2) AS SYear,
                SUBSTRING(REPLACE(REPLACE(REPLACE(SalesOrd,'P',''),'S',''),'B',''),3,2) AS SMonth,SalesOrd,ItemNum,Line 
                FROM(SELECT a.SalesOrd,b.ItemNum,b.Line FROM [10.2.50.27].MYOA.[dbo].T_QAD_SalesOrdMaster a 
                INNER JOIN [10.2.50.27].QADProd.[dbo].SalesOrdDetail b ON a.SalesOrd=b.SalesOrd
                WHERE a.Marks=1 AND b.QtyOrded>b.QtyShipped  and a.SalesOrd='{0}' and ItemNum='{1}') AS t  
                ORDER BY SalesOrd DESC", list.Rows[0]["salesord"].ToString(), list.Rows[0]["itemnum"].ToString());
                        DataTable dtt = DataFactory.Database().FindTableBySql(sqlts);
                        if (dtt.Rows.Count > 0)
                        {
                            string kdlk = string.Format(@" select * from PMC_ProductionGreenLight where id='{0}'", keyvalue);
                            DataTable kddt = DataFactory.Database().FindTableBySql(kdlk);
                            string typesd = "紧急";
                            if (kddt.Rows[0]["Ordertype"].ToString() == "试")
                            {
                                typesd = "立刻";
                            }
                            string txt = StateTo(keyvalue, "", "", nr, "", sx, "", ShowTime(strReceviceEmail), "");
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(ShowTime(strReceviceEmail), ShowTime(PMC), ShowTime(Mei), null, list.Rows[0]["salesord"].ToString() + " : 事项顺序（" + td.Rows[0]["sxsx"].ToString() + "）" + "【开灯-" + typesd + "】已耗时：" + hss + "MIN", "请进行在开灯顺序#" + td.Rows[0]["sxsx"].ToString() + "中负责人的工作。如果你对#" + td.Rows[0]["qzsx"].ToString() + "的工作有疑问，请点击下面表格中的驳回按钮，没有疑问则不需要操作。</br> <span style='color:red'>系统已替您查询,条件已满足！请进行事项号:(" + td.Rows[0]["sxsx"].ToString() + ")的开灯工作！</span></br>以下是上级审批结果：" + txt + "</br>" + "<img src = 'http://10.2.50.33/Content/Images/kdxas.png'/>");
                        }
                        break;
                }
            }
        }

        public ActionResult SubmitFormToA(PMC_ProductionGreenLight entity, PMC_ProStateALL ppsall, string KeyValue)
        {
            SHowtime();
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                switch (entity.Prioritylevel)
                {
                    case "1":
                        entity.TimeDS = "15";
                        break;
                    case "2":
                        entity.TimeDS = "45";
                        break;
                    case "3":
                        entity.TimeDS = "60";
                        break;
                    case "4":
                        entity.TimeDS = "120";
                        break;
                    case "5":
                        entity.TimeDS = "240";
                        break;
                    case "6":
                        entity.TimeDS = "480";
                        break;
                    case "7":
                        entity.TimeDS = "480";
                        break;
                    case "8":
                        entity.TimeDS = "480";
                        break;
                    case "9":
                        entity.TimeDS = "480";
                        break;
                    default:
                        break;
                }

                if (!string.IsNullOrEmpty(KeyValue))
                {
                    PMC_ProductionGreenLight Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    PMC_ProState pc = DataFactory.Database().FindEntityByWhere<PMC_ProState>(" and Sid='" + KeyValue + "'");
                    PMC_ProState prost = new PMC_ProState();
                    if (pc.id == "" || pc.id == null)
                    {
                        prost.id = Guid.NewGuid().ToString();
                        prost.Sid = KeyValue;
                        prost = InitSubmit(prost, ppsall);
                        DataFactory.Database().Insert(prost);
                    }
                    else
                    {
                        DataFactory.Database().FindTableBySql(string.Format(@"insert into 临时销售单 values('{0}')", entity.salesord));
                        List<string> li = new List<string>();
                        li.Add("materials");
                        li.Add("xdd");
                        li.Add("gngs");
                        li.Add("gngg");
                        li.Add("gng");
                        li.Add("qdkd");
                        li.Add("qadpmc");
                        li.Add("staff");
                        li.Add("environment");
                        li.Add("safety");
                        li.Add("equipment");
                        li.Add("gyfb");
                        li.Add("tooling");
                        li.Add("fixture");
                        li.Add("sop");
                        li.Add("pfmea");
                        li.Add("procedures");
                        li.Add("kzjh");
                        li.Add("ddjqad");
                        li.Add("drawing");
                        li.Add("mbom");
                        li.Add("jmqad");
                        li.Add("kjrpc");
                        SetSubmitForm(entity, Oldentity, pc, KeyValue, li);
                        string sqssl = string.Format("delete from PMC_ProState where sid='{0}'", KeyValue);
                        DataFactory.Database().FindTableBySql(sqssl);
                        DataFactory.Database().Insert(pc);




                    }
                    entity.Modify(KeyValue);
                    DSBind(KeyValue, entity);
                    string ghd = string.Format(@"select * from Base_SCJGD where S_CPJM='{0}'", entity.itemnum);
                    DataTable str = DataFactory.Database().FindTableBySql(ghd);
                    if (str.Rows.Count == 0)
                    {
                        Base_SCJGD items = new Base_SCJGD();
                        List<string> list = new List<string>();
                        list.Add("5");
                        list.Add("10");
                        list.Add("20");
                        list.Add("30");
                        list.Add("40");
                        for (int i = 0; i < list.Count; i++)
                        {
                            items.Create();
                            items.id = Guid.NewGuid().ToString();
                            items.S_JGD = entity.salenum;
                            items.S_CPJM = entity.itemnum;
                            items.S_SO = entity.salesord;
                            items.S_GX = Convert.ToInt32(list[i]);
                            items.S_LD = "R";
                            items.S_JHSL = entity.jlsl;
                            items.S_KDID = entity.id;

                            DataFactory.Database().Insert<Base_SCJGD>(items);
                        }

                    }

                    IsOk = repositoryfactory.Repository().Update(entity);
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    entity.id = Guid.NewGuid().ToString();
                    entity.pc = 0;
                    entity.state = "0";

                    entity = InitSubmitLight(entity, ppsall);

                    DSBind(entity.id, entity);

                    IsOk = repositoryfactory.Repository().Insert(entity);
                    PMC_ProState prost = new PMC_ProState();
                    prost.id = Guid.NewGuid().ToString();
                    prost.Sid = entity.id;
                    prost = InitSubmit(prost, ppsall);
                    DataFactory.Database().Insert(prost);

                    ppsall.id = Guid.NewGuid().ToString();
                    ppsall.Sid = entity.id;
                    DataFactory.Database().Insert(ppsall);

                    if (entity.qdkd == 1)
                    {
                        string ddhz = string.Format(@"select * from Base_FolwGL where (是否关闭 is null or 是否关闭 <>'是') and 汉捷PC='{0}'", entity.itemnum);
                        DataTable gddhz = DataFactory.Database().FindTableBySql(ddhz);
                        if (gddhz.Rows.Count == 0)
                        {
                            return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（0）、国内订单汇总暂无!" }.ToString());
                        }
                        if (entity.qdkdtime == null || entity.qdkdtime == "")
                        {
                            entity.qdkdtime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        }
                        string sql = string.Format(@"select * from PMC_lightlist where sxsx='0'");
                        DataTable dt = DataFactory.Database().FindTableBySql(sql);
                        Base_User pc = DataFactory.Database().FindEntityByWhere<Base_User>(" and code='" + dt.Rows[0]["pzr"].ToString() + "'");
                        EmailTo(entity.id, pc.Email, "qdkd", "启动开灯", "Judy.Sheng", "0", PMC, "");
                    }
                    Base_SCJGD items = new Base_SCJGD();
                    List<string> list = new List<string>();
                    list.Add("5");
                    list.Add("10");
                    list.Add("20");
                    list.Add("30");
                    list.Add("40");
                    for (int i = 0; i < list.Count; i++)
                    {
                        items.Create();
                        items.id = Guid.NewGuid().ToString();
                        items.S_JGD = entity.salenum;
                        items.S_CPJM = entity.itemnum;
                        items.S_SO = entity.salesord;
                        items.S_GX = Convert.ToInt32(list[i]);
                        items.S_LD = "R";
                        items.S_JHSL = entity.jlsl;
                        items.S_KDID = entity.id;

                        DataFactory.Database().Insert<Base_SCJGD>(items);
                    }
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

        public ActionResult Desc()
        {
            return View();
        }

        public void QbEmailTo(string KeyValue, string eamil, string leix, string text, string sxh, string fzeamil, string GXT)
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
            #region 审批获取提交时间距离现在的耗时
            string sqlSxsx = "select * from pmc_lightlist where sxsx='" + sxh + "'";
            DataTable dtSxsx = DataFactory.Database().FindTableBySql(sqlSxsx);
            string sqlHs = "select DATEDIFF(Minute," + dtSxsx.Rows[0]["proName"].ToString() + "time,GETDATE()) as hss from [dbo].[PMC_ProductionGreenLight] where id='" + KeyValue + "' ";
            DataTable dtSxsxHs = DataFactory.Database().FindTableBySql(sqlHs);
            int number = 0;
            if (DataHelper.IsExistRows(dtSxsxHs))
            {
                number = dtSxsxHs.Rows[0]["hss"] != DBNull.Value ? Convert.ToInt32(dtSxsxHs.Rows[0]["hss"]) : 0;
            }
            #endregion
            string sql = string.Format(@" select salesord,itemnum,process,DATEDIFF(Minute,CreateDate,GETDATE())/60 as hss from PMC_ProductionGreenLight where id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            StringBuilder sb = new StringBuilder();
            StringBuilder wxsb = new StringBuilder();
            sb.Append("<table  style=\"" + gridtableStyle + "\">");
            sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
            sb.Append("<th style='" + thStyle + "'>销售单号</th>");
            sb.Append("<th style='" + thStyle + "'>件码</th>");
            sb.Append("<th style='" + thStyle + "'>工序</th>");
            sb.Append("<th style='" + thStyle + "'>事项顺序</th>");
            sb.Append("<th style='" + thStyle + "'>绿灯项</th>");
            // sb.Append("<th style='" + thStyle + "'>审批</th>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["salesord"].ToString() + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["itemnum"].ToString() + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["process"].ToString() + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + sxh + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + text + "</td>");

            sb.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/PMC/PMC_ProductionGreenLight/CLUpdate?KeyValue=" + KeyValue + "&num=1&con=" + leix + "&Names=" + eamil + "&lex=" + text + "&sxh=" + sxh + "&fzeamil=" + fzeamil + "&salesord=" + dt.Rows[0]["salesord"].ToString() + "&hss=" + dt.Rows[0]["hss"].ToString() + "&jm=" + dt.Rows[0]["itemnum"].ToString() + "'>同意</a>&nbsp;&nbsp;<a href='http://localhost:8083/PMC/PMC_ProductionGreenLight/FZFrom?KeyValue=" + KeyValue + "&num=2&con=" + leix + "&eamil=" + eamil + "&text=" + text + "&sxh=" + sxh + "&fzeamil=" + fzeamil + "&distype=" + leix + " '>不同意</a></td>");
            sb.Append("</tr>");
            sb.Append("</table>");


            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(ShowTime(eamil), null, ShowTime(Mei), null, dt.Rows[0]["salesord"].ToString() + " : 事项顺序（" + sxh + "）" + "【开灯-" + GXT + "】" + number + "MIN", "路径:\\10.2.50.69\\档案公共盘\\ME\\2-新品信息\\8.M-BOM、提示Excel打开后左下角的表名必须为MBOM和包装数据库，你当前的表示Sheet1名称，请更改。<br/>事项顺序【" + sxh + "】【" + text + "】灯色：红" + "</br></br> <img src='http://10.2.50.33/Content/Images/kdxas.png'/>");



        }

        public void QbEmail(string KeyValue, string eamil, string leix, string text, string sxh, string fzeamil, string htmlname, string FGS)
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
            #region 审批获取提交时间距离现在的耗时
            string sqlSxsx = "select * from pmc_lightlist where sxsx='" + sxh + "'";
            DataTable dtSxsx = DataFactory.Database().FindTableBySql(sqlSxsx);
            string sqlHs = "select DATEDIFF(Minute," + dtSxsx.Rows[0]["proName"].ToString() + "time,GETDATE()) as hss from [dbo].[PMC_ProductionGreenLight] where id='" + KeyValue + "' ";
            DataTable dtSxsxHs = DataFactory.Database().FindTableBySql(sqlHs);
            int number = 0;
            if (DataHelper.IsExistRows(dtSxsxHs))
            {
                number = dtSxsxHs.Rows[0]["hss"] != DBNull.Value ? Convert.ToInt32(dtSxsxHs.Rows[0]["hss"]) : 0;
            }
            #endregion
            string sql = string.Format(@" select salesord,itemnum,process,DATEDIFF(Minute,CreateDate,GETDATE())/60 as hss from PMC_ProductionGreenLight where id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            StringBuilder sb = new StringBuilder();
            StringBuilder wxsb = new StringBuilder();
            sb.Append("<table  style=\"" + gridtableStyle + "\">");
            sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
            sb.Append("<th style='" + thStyle + "'>销售单号</th>");
            sb.Append("<th style='" + thStyle + "'>件码</th>");
            sb.Append("<th style='" + thStyle + "'>工序</th>");
            sb.Append("<th style='" + thStyle + "'>事项顺序</th>");
            sb.Append("<th style='" + thStyle + "'>绿灯项</th>");
            //sb.Append("<th style='" + thStyle + "'>审批</th>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["salesord"].ToString() + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["itemnum"].ToString() + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["process"].ToString() + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + sxh + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + text + "</td>");

            //   sb.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/PMC/PMC_ProductionGreenLight/CLUpdate?KeyValue=" + KeyValue + "&num=1&con=" + leix + "&Names=" + eamil + "&lex=" + text + "&sxh=" + sxh + "&fzeamil=" + fzeamil + "&salesord=" + dt.Rows[0]["salesord"].ToString() + "&hss=" + dt.Rows[0]["hss"].ToString() + "&jm=" + dt.Rows[0]["itemnum"].ToString() + "'>同意</a>&nbsp;&nbsp;<a href='http://localhost:8083/PMC/PMC_ProductionGreenLight/FZFrom?KeyValue=" + KeyValue + "&num=2&con=" + leix + "&eamil=" + eamil + "&text=" + text + "&sxh=" + sxh + "&fzeamil=" + fzeamil + "&distype=" + leix + " '>不同意</a></td>");
            sb.Append("</tr>");
            sb.Append("</table>");

            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(ShowTime(eamil), null, ShowTime(Mei), null, dt.Rows[0]["salesord"].ToString() + " : 事项顺序（" + sxh + "）" + "【开灯-" + FGS + "】" + number + "MIN", htmlname + "事项顺序【" + sxh + "】<br/>【" + text + "】灯色：红</br>" + "</br></br> <img src='http://10.2.50.33/Content/Images/kdxas.png'/>");



        }

        public ActionResult SubmitFormISS(PMC_ProductionGreenLight entity, string KeyValue)
        {

            entity.yjtime = DateTime.Now.ToString("yyyy-MM-dd");
            SalerController.DataSynWebService("WorkOrder");
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    string tsqls = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                    DataTable dts = DataFactory.Database().FindTableBySql(tsqls);
                    if (dts.Rows.Count > 0)
                    {
                        if (entity.jlsl == "" && entity.jlsl == "&nbsp;")
                        {
                            return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：交量不能为空、当前灯停在事项号（0）" }.ToString());
                        }
                        #region 临时注释
                        //0

                        if (dts.Rows[0]["qdkd"].ToString() != "已同意")
                        {
                            if (entity.qdkd == 1)
                            {
                                string ddhz = string.Format(@"select * from Base_FolwGL where (是否关闭 is null or 是否关闭 <>'是') and 汉捷PC='{0}'", entity.itemnum);
                                DataTable gddhz = DataFactory.Database().FindTableBySql(ddhz);
                                if (gddhz.Rows.Count == 0)
                                {
                                    return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（0）、国内订单汇总暂无!" }.ToString());
                                }
                                string sql = string.Format(@"update PMC_ProductionGreenLight set qdkd='1' where id='{0}'   update PMC_ProState set qdkd='已同意' where Sid='{0}'", KeyValue);
                                DataFactory.Database().FindTableBySql(sql);
                            }

                        }
                        string KDsql = string.Format(@"select * from PMC_ProductionGreenLight where id='{0}'", KeyValue);
                        DataTable KDDT = DataFactory.Database().FindTableBySql(KDsql);
                        //1.1---0   未同意 才会进
                        if (dts.Rows[0]["drawing"].ToString() != "已同意")
                        {
                            if (entity.drawing == 1)
                            {
                                string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                                DataTable ndts = DataFactory.Database().FindTableBySql(nsql);
                                if (ndts.Rows[0]["qdkd"].ToString() == "已同意")
                                {
                                    if (KDDT.Rows[0]["Ordertype"].ToString() == "试")
                                    {
                                        string ncsql = string.Format(@"select * from PMC_ProductionGreenLight where itemnum='{0}'", KDDT.Rows[0]["itemnum"].ToString());
                                        DataTable nctd = DataFactory.Database().FindTableBySql(ncsql);
                                        if (nctd.Rows.Count > 0)
                                        {
                                            int count1 = 0;
                                            int count2 = 0;
                                            int count3 = 0;
                                            //判定请上传EBOM文件
                                            for (int i = 0; i < nctd.Rows.Count; i++)
                                            {
                                                string sqls0 = string.Format(@"   select * from Base_CommonAccessory where CommonId = '{0}-EBOM'", nctd.Rows[i]["id"].ToString());
                                                DataTable dt = DataFactory.Database().FindTableBySql(sqls0);
                                                if (dt.Rows.Count > 0)
                                                {
                                                    count1++;
                                                }
                                            }
                                            if (count1 == 0)
                                            {
                                                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "bing.xie@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（1.1）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（1.1）、缺少EBOM文件、未在开灯中上传该文件。<br/>");
                                                return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（1.1）" }.ToString());
                                            }
                                            for (int i = 0; i < nctd.Rows.Count; i++)
                                            {
                                                string sqls0 = string.Format(@"   select * from Base_CommonAccessory where CommonId = '{0}-QAD'", nctd.Rows[i]["id"].ToString());
                                                DataTable dt = DataFactory.Database().FindTableBySql(sqls0);
                                                if (dt.Rows.Count > 0)
                                                {
                                                    count2++;
                                                }
                                            }
                                            if (count2 == 0)
                                            {
                                                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "bing.xie@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（1.1）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（1.1）、缺少汉捷文件、未在开灯中上传该文件。<br/>");
                                                return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（1.1）" }.ToString());
                                            }
                                            for (int i = 0; i < nctd.Rows.Count; i++)
                                            {
                                                string sqls0 = string.Format(@"   select * from Base_CommonAccessory where CommonId = '{0}-SQS'", nctd.Rows[i]["id"].ToString());
                                                DataTable dt = DataFactory.Database().FindTableBySql(sqls0);
                                                if (dt.Rows.Count > 0)
                                                {
                                                    count3++;
                                                }
                                            }
                                            if (count3 == 0)
                                            {
                                                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "bing.xie@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（1.1）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（1.1）、缺少客户文件、未在开灯中上传该文件。<br/>");
                                                return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（1.1）" }.ToString());
                                            }
                                        }


                                    }

                                    string sql = string.Format(@"update PMC_ProductionGreenLight set drawing='1' where id='{0}'   update PMC_ProState set drawing='已同意' where Sid='{0}'", KeyValue);
                                    DataFactory.Database().FindTableBySql(sql);
                                }
                                else
                                {
                                    return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（1.1）" }.ToString());
                                }
                            }
                        }
                        //2.1---1.1
                        if (dts.Rows[0]["mbom"].ToString() != "已同意")
                        {
                            if (entity.mbom == 1)
                            {
                                string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                                DataTable ndts = DataFactory.Database().FindTableBySql(nsql);
                                if (ndts.Rows[0]["drawing"].ToString() == "已同意")
                                {
                                    try
                                    {

                                        var filePath = @"E:\尺寸加工链";
                                        DataAccessManager damExcel = DataAccessFactory.Create(DBType.DBExcel, filePath);
                                        DirectoryInfo folder = new DirectoryInfo(filePath);
                                        string isname = "";

                                        if (Directory.Exists(filePath))//如果不存在
                                        {
                                            //有文件的话查找xls的文件
                                            foreach (FileInfo file in folder.GetFiles("*.xls"))
                                            {
                                                if (file.Name.Contains(entity.itemnum))
                                                {
                                                    isname = file.Name;
                                                }
                                                //xls文件名

                                            }
                                            //有文件的话查找xlsx的文件
                                            foreach (FileInfo file in folder.GetFiles("*.xlsx"))
                                            {
                                                //xlsx文件名
                                                if (file.Name.Contains(entity.itemnum))
                                                {
                                                    isname = file.Name;
                                                }
                                            }
                                            if (isname == "")
                                            {
                                                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "bing.xie@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（2.1）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（2.1）、缺少加工链文件、路径：\\10.2.50.69\\档案公共盘\\ME\\106-尺寸加工链<br/>");
                                                return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（2.1）" }.ToString());
                                            }
                                        }

                                    }
                                    catch (Exception )
                                    {
                                        return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：未能连接公共盘！" }.ToString());

                                    }
                                    string sql = string.Format(@"update PMC_ProductionGreenLight set mbom='1' where id='{0}'   update PMC_ProState set mbom='已同意' where Sid='{0}'", KeyValue);
                                    DataFactory.Database().FindTableBySql(sql);
                                }
                                else
                                {
                                    return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（1.1）" }.ToString());
                                }
                            }
                        }
                        //2.2---1.1
                        if (dts.Rows[0]["procedures"].ToString() != "已同意")
                        {
                            if (entity.procedures == 1)
                            {
                                string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                                DataTable ndts = DataFactory.Database().FindTableBySql(nsql);
                                if (ndts.Rows[0]["drawing"].ToString() == "已同意")
                                {
                                    try
                                    {
                                        var filePath = @"E:\3D对比报告\" + entity.itemnum;
                                        DataAccessManager damExcel = DataAccessFactory.Create(DBType.DBExcel, filePath);
                                        DirectoryInfo folder = new DirectoryInfo(filePath);
                                        string isname = "";

                                        if (Directory.Exists(filePath))//如果不存在
                                        {
                                            //有文件的话查找Pdf的文件
                                            foreach (FileInfo file in folder.GetFiles("*.pdf"))
                                            {
                                                //Pdf文件名
                                                isname = file.Name;
                                            }
                                            if (isname == "")
                                            {
                                                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "bing.xie@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（2.2）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（2.2）、缺少加工3D及对比报告、路径：\\10.2.50.66\\部门公共盘\\ME\\105-加工3D及对比报告<br/>");
                                                return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（2.2）" }.ToString());
                                            }

                                        }
                                    }
                                    catch (Exception)
                                    {
                                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "bing.xie@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（2.2）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（2.2）、缺少加工3D及对比报告、路径：\\10.2.50.66\\部门公共盘\\ME\\105-加工3D及对比报告<br/>");
                                        return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（2.2）" }.ToString());
                                    }

                                    string sql = string.Format(@"update PMC_ProductionGreenLight set procedures='1' where id='{0}'   update PMC_ProState set procedures='已同意' where Sid='{0}'", KeyValue);
                                    DataFactory.Database().FindTableBySql(sql);
                                }
                                else
                                {
                                    return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（2.2）" }.ToString());
                                }
                            }
                        }
                        //2.3---1.1
                        if (dts.Rows[0]["gng"].ToString() != "已同意")
                        {
                            if (entity.gng == 1)
                            {
                                string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                                DataTable ndts = DataFactory.Database().FindTableBySql(nsql);

                                try
                                {
                                    var filePath = @"E:\尺寸清单存档";
                                    DataAccessManager damExcel = DataAccessFactory.Create(DBType.DBExcel, filePath);

                                    DirectoryInfo folder = new DirectoryInfo(filePath);
                                    string isname = "";

                                    if (Directory.Exists(filePath))//如果不存在
                                    {
                                        //有文件的话查找Pdf的文件
                                        foreach (FileInfo file in folder.GetFiles("*.xls"))
                                        {
                                            if (file.Name.Contains(entity.itemnum))
                                            {
                                                isname = file.Name;
                                            }
                                        }
                                        if (isname == "")
                                        {
                                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "bing.xie@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（2.3）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（2.3）<br/>检测软件在\\10.2.50.69\\档案公共盘\\DE\\尺寸清单存档。无法找到该件码的尺寸检测清单。请速去处理!!<br/>");
                                            return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（2.3）" }.ToString());
                                        }
                                        string sql = string.Format(@"update PMC_ProductionGreenLight set gng='1' where id='{0}'   update PMC_ProState set gng='已同意' where Sid='{0}'", KeyValue);
                                        DataFactory.Database().FindTableBySql(sql);

                                    }
                                }
                                catch (Exception)
                                {
                                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "bing.xie@herm-archer.com"}, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（2.3）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（2.3）<br/>检测软件在\\10.2.50.69\\档案公共盘\\DE\\尺寸清单存档。未找到该文件。请速去处理!!<br/>");
                                    return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（2.3）" }.ToString());
                                }

                                if (ndts.Rows[0]["drawing"].ToString() == "已同意")
                                {

                                    string skss = string.Format(@"select *,(case when 实测1<=最大值 and 实测2<=最大值 and 实测3<=最大值 and 实测4<=最大值 and 实测5<=最大值 and 实测1>=最小值  and 实测2>=最小值  and 实测3>=最小值  and 实测4>=最小值  and 实测5>=最小值 then 'P' else 'F' end ) stae from (
 SELECT ccbh , qznr+''+jcnr+''+hznr as jcnr ,max as 最大值, min as 最小值,jcgjmc 检测工具名称,jcgj 检测工具,''ssd, sc1 实测1, sc2 实测2,sc3 实测3,sc4 实测4,sc5 实测5  FROM [10.2.50.27].MYOA.dbo.GCYW_TZCS where 1=1  and  partcode='{0}' and jcgjmc<> '' and jcgjmc<> 'N/A' ) t  order by ccbh", entity.itemnum);
                                    DataTable ssdt = DataFactory.Database().FindTableBySql(skss);
                                    if (ssdt.Rows.Count == 0)
                                    {

                                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "yi.yang@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（2.3）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（2.3）<br/>检测软件在\\10.2.50.69\\档案公共盘\\DE\\尺寸清单存档无法找到该件码选择的检具工具。请速去处理!<br/>");
                                        return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（2.3）" }.ToString());


                                    }

                                    string sql = string.Format(@"update PMC_ProductionGreenLight set gng='1' where id='{0}'   update PMC_ProState set gng='已同意' where Sid='{0}'", KeyValue);
                                    DataFactory.Database().FindTableBySql(sql);
                                }
                                else
                                {
                                    return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（2.3）" }.ToString());
                                }
                            }
                        }
                        //3.1--2.1
                        if (dts.Rows[0]["pfmea"].ToString() != "已同意")
                        {
                            if (entity.pfmea == 1)
                            {
                                string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                                DataTable ndts = DataFactory.Database().FindTableBySql(nsql);
                                if (ndts.Rows[0]["mbom"].ToString() == "已同意")
                                {
                                    List<string> msd = new List<string>();
                                    if (entity.Ordertype == "量")
                                    {
                                        //递归查询、有返回true
                                        bool isok = ADcDGBind(entity.itemnum, "", 0, KeyValue, out msd, "pfmea");
                                        if (!isok)
                                        {
                                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "bing.xie@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（3.1）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（3.1）、未在公共盘找到PFMEA的PDF文件、\\10.2.50.69\\档案公共盘\\ME\\102-加工程序<br/>");
                                            return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（3.1）" }.ToString());
                                        }
                                    }
                                  

                                    string sql = string.Format(@"update PMC_ProductionGreenLight set pfmea='1' where id='{0}'   update PMC_ProState set pfmea='已同意' where Sid='{0}'", KeyValue);
                                    DataFactory.Database().FindTableBySql(sql);
                                }
                                else
                                {
                                    return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（3.1）" }.ToString());
                                }
                            }
                        }
                        //3.2--2.2
                        if (dts.Rows[0]["gyfb"].ToString() != "已同意")
                        {
                            if (entity.gyfb == 1)
                            {
                                string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                                DataTable ndts = DataFactory.Database().FindTableBySql(nsql);
                                if (ndts.Rows[0]["procedures"].ToString() == "已同意")
                                {

                                    List<string> msd = new List<string>();
                                    //递归查询、有返回true
                                    bool isok = ADcDGBind(entity.itemnum, "", 0, entity.id, out msd, "");
                                    if (isok)
                                    {
                                        string sqsl = string.Format(@"select ( case when PATINDEX('%（%' , ToolCodes) > 0 then replace(SUBSTRING(ToolCodes ,PATINDEX('%（%' , ToolCodes)+1,30),'）','') else ToolCodes end ) as ToolCodet,* from (
select  case when PATINDEX('%（%' , ToolCode) > 0 then replace(SUBSTRING(ToolCode ,PATINDEX('%（%' , ToolCode)+1,30),'）','') else ToolCode end as ToolCodes ,* from 
 [10.2.50.27].myoa.[dbo].T_Me_ProcessingDataDetail where MeToolId in(select ID from   [10.2.50.27].myoa.[dbo].T_Me_ProcessingData where MeCode='{0}') ) g
 where  ToolCodes <>'' and ToolCodes <>'N/A'   and marks='1'", entity.itemnum);
                                        DataTable dt1 = DataFactory.Database().FindTableBySql(sqsl);

                                        if (dt1.Rows.Count > 0)
                                        {
                                            #region 样式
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
                                            #endregion
                                            StringBuilder sb = new StringBuilder();
                                            sb.Append("件码为：" + entity.itemnum + "<br/>");
                                            sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
                                            sb.Append("<tr>");
                                            sb.Append("<th style='" + thStyle + "'>料号</th>");
                                            sb.Append("<th style='" + thStyle + "'>全称</th>");
                                            sb.Append("</tr>");
                                            int num = 0;
                                            for (int i = 0; i < dt1.Rows.Count; i++)
                                            {
                                                string sqlss = string.Format(@"select * from [10.2.50.27].myoa.[dbo].T_Crib_Cell where CellFormat like '%{0}%' and TotalCount>0", dt1.Rows[i]["ToolCodet"].ToString().Trim());
                                                DataTable sfg = DataFactory.Database().FindTableBySql(sqlss);
                                                if (sfg.Rows.Count == 0)
                                                {
                                                    string ksl = string.Format(@" delete from PMC_DJB where jgd='{0}'", entity.itemnum);
                                                    DataFactory.Database().FindTableBySql(ksl);
                                                    string ksls = string.Format(@" insert into PMC_DJB values('{0}','{1}','{2}','{3}','{4}')", entity.itemnum, "", dt1.Rows[i]["ToolCodet"].ToString(), dt1.Rows[i]["ToolCode"].ToString(), DateTime.Now);
                                                    DataFactory.Database().FindTableBySql(ksls);
                                                    sb.Append("<tr>");
                                                    sb.Append("<td style='" + tdStyle + "'>" + dt1.Rows[i]["ToolCodet"].ToString() + "</td>");
                                                    sb.Append("<td style='" + tdStyle + "'>" + dt1.Rows[i]["ToolCode"].ToString() + "</td>");
                                                    sb.Append("</tr>");
                                                    num++;
                                                }
                                            }
                                            if (num > 0)
                                            {
                                                sb.Append("</table>");
                                                string gfs = string.Format(@" select * from PR_ApplyMaster where PRNumber='{0}'", entity.PR);
                                                DataTable sfgs = DataFactory.Database().FindTableBySql(gfs);
                                                if (sfgs.Rows.Count > 0)
                                                {
                                                }
                                                else
                                                {
                                                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "bing.xie@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "mike.wang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（3.2）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（3.2）入库里缺少的刀具、工装、夹具、请查看<br/><br/>" + sb);
                                                    return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（3.2）" }.ToString());
                                                }
                                            }
                                        }
                                        else
                                        {
                                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "bing.xie@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com", "gary.wu@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com", "mike.wang@herm-archer.com" }, null, entity.salesord + ":事项顺序（3.2）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（3.2）<br/>系统未能查询到设备工装清单内容、请至OA系统、工艺加工数据页面上传设备工装清单数据，在进行开灯操作!<br/>");
                                            return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（3.2）" }.ToString());
                                        }
                                    }
                                    else
                                    {
                                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "bing.xie@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com", "gary.wu@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com", "mike.wang@herm-archer.com" }, null, entity.salesord + ":事项顺序（3.2）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（3.2）<br/>系统未能查询到设备工装清单内容、请至OA系统、工艺加工数据页面上传设备工装清单数据，在进行开灯操作!<br/>");
                                        return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（3.2）" }.ToString());
                                    }

                                    string sql = string.Format(@"update PMC_ProductionGreenLight set gyfb='1' where id='{0}'   update PMC_ProState set gyfb='已同意' where Sid='{0}'", KeyValue);
                                    DataFactory.Database().FindTableBySql(sql);
                                }
                                else
                                {
                                    return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（3.2）" }.ToString());
                                }
                            }
                        }
                        //4.1--3.2
                        if (dts.Rows[0]["gngg"].ToString() != "已同意")
                        {
                            if (entity.gngg == 1)
                            {
                                string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                                DataTable ndts = DataFactory.Database().FindTableBySql(nsql);
                                if (ndts.Rows[0]["gyfb"].ToString() == "已同意")
                                {
                                    List<string> msd = new List<string>();
                                    //递归查询、有返回true
                                    bool isok = ADcDGBind(entity.itemnum, "", 0, KeyValue, out msd, "");
                                    if (isok == false)
                                    {
                                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "bing.xie@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（4.1）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（4.1）、未在公共盘找到工艺文件!<br/>");
                                        return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（4.1）" }.ToString());
                                    }
                                    string sql = string.Format(@"update PMC_ProductionGreenLight set gngg='1' where id='{0}'   update PMC_ProState set gngg='已同意' where Sid='{0}'", KeyValue);
                                    DataFactory.Database().FindTableBySql(sql);
                                }
                                else
                                {
                                    return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（4.1）" }.ToString());
                                }
                            }
                        }
                        #endregion
                        //5.1--4.1
                        if (dts.Rows[0]["materials"].ToString() != "已同意")
                        {
                            if (entity.materials == 1)
                            {
                                string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                                DataTable ndts = DataFactory.Database().FindTableBySql(nsql);
                                if (ndts.Rows[0]["gngg"].ToString() == "已同意")
                                {
                                    PMC_ProductionGreenLight cesfd = repositoryfactory.Repository().FindEntity(KeyValue);
                   
                                    if ((entity.clpr != "" && entity.clpr != null && entity.clpr != "&nbsp;") || (entity.PR != "" && entity.PR != null && entity.PR != "&nbsp;"))
                                    {
                                        string usql1 = string.Format(@"update PMC_ProductionGreenLight set materials='1' where id='{0}'   update PMC_ProState set materials='已同意' where Sid='{0}' ", KeyValue);
                                        DataFactory.Database().FindTableBySql(usql1);
                                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.1）灯色绿、系统根据"+entity.clpr +"   "+ entity.PR + "自动过灯！");
                                        return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前已发送邮件至事项号（5.1）" }.ToString());
                                    }

                                    #region 检查锻件、棒料、铸件库存信息
                                    try
                                    {

                                        string jh = CLPURBInd(entity.itemnum);//件码编号
                                        if (jh == "")
                                        {
                                            string usql = string.Format(@"update PMC_ProductionGreenLight set materials='1' where id='{0}'   update PMC_ProState set materials='申请中' where Sid='{0}' ", KeyValue);
                                            DataFactory.Database().FindTableBySql(usql);

                                            return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前已发送邮件至事项号（5.1）" }.ToString());
                                        }
                                        string Names = jh.Replace(" ","");

//                                        if (Names.Contains("1X"))
//                                        {
//                                            //锻件
//                                            //string tsql = string.Format(@"select 日期,供应商,件号,(来料数量- (select isnull(sum(CONVERT(float, 数量)),0)  from PMC_WLEJBM where bid=a.id )) sl,规格 from PMC_WLSHTZ a where 1=1  and 型号 like '%锻件%' and 件号='{0}'", Names);
//                                            string tsql = string.Format(@" select id,REPLACE( 锻件简称,'D','') 锻件简称,材料,汉捷件号,万昊通寄售量,汉捷消耗量,万昊通库存量,汉捷库存,CreateDate,ModifyDate,( isnull(万昊通寄售量,0)-ISNULL( 汉捷消耗量,0)) 寄售库剩余量,
//(( isnull(万昊通寄售量,0)-ISNULL( 汉捷消耗量,0))+ISNULL(万昊通库存量,0)+ISNULL(汉捷库存,0)) sl from HJBack.dbo.HJ_GYSGL where 1=1 and 汉捷件号='{0}'", Names);
//                                            DataTable ddt = DataFactory.Database().FindTableBySql(tsql);
//                                            if (ddt.Rows.Count > 0)
//                                            {
//                                                //有锻件数据
//                                                double sun = 0;
//                                                for (int i = 0; i < ddt.Rows.Count; i++)
//                                                {
//                                                    sun += Convert.ToDouble(ddt.Rows[i]["sl"]);
//                                                }
//                                                if (sun - 100 >= Convert.ToDouble(entity.jlsl))
//                                                {
//                                                    string usql = string.Format(@"update PMC_ProductionGreenLight set materials='1' where id='{0}'   update PMC_ProState set materials='已同意' where Sid='{0}' ", KeyValue);
//                                                    DataFactory.Database().FindTableBySql(usql);
//                                                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.1）、系统已自动查询锻件库存满足！、灯色绿、锻件件号为:" + Names + "、寄售库剩余量=" + ddt.Rows[0]["寄售库剩余量"].ToString() + "，万昊通库存量=" + ddt.Rows[0]["万昊通库存量"].ToString() + "、汉捷库存=" + ddt.Rows[0]["汉捷库存"].ToString() + "、总库存（万昊通库存量+汉捷库量+寄售库量）=" + ddt.Rows[0]["sl"].ToString() + "、交量：" + entity.jlsl + "、已自动开灯<br/>");

//                                                }
//                                                else
//                                                {
//                                                    int count = Convert.ToInt32(Convert.ToDouble(entity.jlsl) - sun);


//                                                    string usql = string.Format(@"update PMC_ProductionGreenLight set materials='1' where id='{0}'   update PMC_ProState set materials='申请中' where Sid='{0}' ", KeyValue);
//                                                    DataFactory.Database().FindTableBySql(usql);
//                                                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–紧急】", "<br/>  锻件库存数量小于交量、锻件件号为:" + Names + "、寄售库剩余量=" + ddt.Rows[0]["寄售库剩余量"].ToString() + "，万昊通库存量=" + ddt.Rows[0]["万昊通库存量"].ToString() + "、汉捷库存=" + ddt.Rows[0]["汉捷库存"].ToString() + "、总库存（万昊通库存量+汉捷库量+寄售库量）=" + ddt.Rows[0]["sl"].ToString() + "、交量" + entity.jlsl + "个、缺少" + count + "个。 请纠正错误，纠正完成后，通知PMC重新直接开灯!<br/> ");
                                                 
//                                                    return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前已发送邮件至事项号（5.1）" }.ToString());
//                                                }
//                                            }
//                                            else
//                                            {
//                                                //无锻件数据
//                                                string usql = string.Format(@"update PMC_ProductionGreenLight set materials='1' where id='{0}'   update PMC_ProState set materials='申请中' where Sid='{0}' ", KeyValue);
//                                                DataFactory.Database().FindTableBySql(usql);
//                                                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–紧急】", "<br/>锻件库存中无该件号、锻件件号为:" + Names + "、请纠正错误，纠正完成后，通知PMC重新直接开灯。<br/>");

//                                                return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前已发送邮件至事项号（5.1）" }.ToString());

//                                            }
//                                        }
//                                        else 
                                        if (Names.Contains("B4"))
                                        {
                                            //棒料
                                            string tsql = string.Format(@"select id,日期,供应商,件号,(来料数量- (select isnull(sum(CONVERT(float, 数量)),0)  from PMC_WLEJBM where bid=a.id )) sl,REPLACE(REPLACE( 规格,'φ',''),' ','') 规格 from PMC_WLSHTZ a where 1=1  and 型号 like '%棒料%' and 件号='{0}'", Names);
                                            DataTable ddt = DataFactory.Database().FindTableBySql(tsql);
                                            if (ddt.Rows.Count > 0)
                                            {
                                                //有棒料数据
                                                double sun = 0;
                                                for (int i = 0; i < ddt.Rows.Count; i++)
                                                {
                                                    sun += Convert.ToDouble(ddt.Rows[i]["sl"]);
                                                }
                                                string dounum = PURCLPURBInd(entity.itemnum, ddt.Rows[0]["规格"].ToString());
                                                if (dounum != "0")
                                                {
                                                    //转换后的（单个）公斤数   
                                                    double sum = Convert.ToDouble(dounum);
                                                    //汉捷目前库存-安全库存100  -   客户数量*（单个）公斤数   
                                                    int muns = Convert.ToInt32(sun - Convert.ToDouble(entity.jlsl) * sum);
                                                    if (muns >= 0)
                                                    {
                                                        //PMC_WLEJBM wle = new PMC_WLEJBM();
                                                        //wle.id = Guid.NewGuid().ToString();
                                                        //wle.领用部门 = "MFG";
                                                        //wle.二件码 = entity.itemnum;
                                                        //wle.二备注 = "系统自动录入";
                                                        //wle.bid = ddt.Rows[0]["id"].ToString();
                                                        //wle.数量 = (Convert.ToDouble(entity.jlsl) * sum).ToString();
                                                        //DataFactory.Database().Insert<PMC_WLEJBM>(wle);
                                                        string usql = string.Format(@"update PMC_ProductionGreenLight set materials='1' where id='{0}'   update PMC_ProState set materials='已同意' where Sid='{0}' ", KeyValue);
                                                        DataFactory.Database().FindTableBySql(usql);
                                                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.1）灯色绿、系统已自动查询棒料库存满足！、棒料件号为:" + Names + "、（已乘单个公斤数）库存：" + (sun * sum) * 1 + "交量：" + entity.jlsl + "、已自动开灯<br/>");

                                                    }
                                                    else
                                                    {
                                                        string usql = string.Format(@"update PMC_ProductionGreenLight set materials='1' where id='{0}'   update PMC_ProState set materials='申请中' where Sid='{0}' ", KeyValue);
                                                        DataFactory.Database().FindTableBySql(usql);
                                                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–紧急】", "<br/>棒料件号为:" + Names + "、棒料库存数量小于交量、（已乘单个公斤数）库存：" + (sun * sum) * 1 + "交量：" + entity.jlsl + "、缺少" + muns + "个。 请纠正错误，纠正完成后，通知PMC重新直接开灯!<br/>");
                                                      
                                                        return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前已发送邮件至事项号（5.1）" }.ToString());
                                                    }

                                                }
                                                else
                                                {
                                                    string usql = string.Format(@"update PMC_ProductionGreenLight set materials='1' where id='{0}'   update PMC_ProState set materials='申请中' where Sid='{0}' ", KeyValue);
                                                    DataFactory.Database().FindTableBySql(usql);
                                                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–紧急】", "<br/>未在铝棒库存计算中找到对应的件码：" + entity.itemnum + "、请加入、请纠正错误，纠正完成后，通知PMC重新直接开灯!<br/>");
                                                   
                                                    return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功1：当前已发送邮件至事项号（5.1）" }.ToString());
                                                }
                                            }
                                            else
                                            {

                                                string usql = string.Format(@"update PMC_ProductionGreenLight set materials='1' where id='{0}'   update PMC_ProState set materials='申请中' where Sid='{0}' ", KeyValue);
                                                DataFactory.Database().FindTableBySql(usql);
                                                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.1）、灯色红、系统未能在物料收货台账中查询到该件码" + Names + ",你选择的棒料或者锻件数据对吗？？？");
                                                return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功2：当前已发送邮件至事项号（5.1）" }.ToString());
                                            }
                                        }
                                        else if (Names.Contains("1C") || Names.Contains("1X"))
                                        {
                                            //铸件
                                            string tsql = string.Format(@"select id,日期,供应商,件号,(来料数量- (select isnull(sum(CONVERT(float, 数量)),0)  from PMC_WLEJBM where bid=a.id )) sl,REPLACE(REPLACE( 规格,'φ',''),' ','') 规格 from PMC_WLSHTZ a where 1=1  and (型号 like '%铸件%' OR 型号 like '%锻件%' )  and 件号='{0}'", Names);
                                            DataTable ddt = DataFactory.Database().FindTableBySql(tsql);
                                            if (ddt.Rows.Count > 0)
                                            {
                                                //有铸件数据
                                                double sun = 0;
                                                for (int i = 0; i < ddt.Rows.Count; i++)
                                                {
                                                    sun += Convert.ToDouble(ddt.Rows[i]["sl"]);
                                                }

                                                int muns = Convert.ToInt32(sun - Convert.ToDouble(entity.jlsl));
                                                if (muns >= 0)
                                                {
                                                   
                                                    string usql1 = string.Format(@"update PMC_ProductionGreenLight set materials='1' where id='{0}'   update PMC_ProState set materials='已同意' where Sid='{0}' ", KeyValue);
                                                    DataFactory.Database().FindTableBySql(usql1);
                                                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.1）灯色绿、系统已自动查询铸件库存满足！、铸件件号为:" + Names + "、库存：" + (sun * 1) + "交量：" + entity.jlsl + "、已自动开灯<br/>");

                                                }
                                                else
                                                {
                                                    string usql1 = string.Format(@"update PMC_ProductionGreenLight set materials='1' where id='{0}'   update PMC_ProState set materials='申请中' where Sid='{0}' ", KeyValue);
                                                    DataFactory.Database().FindTableBySql(usql1);
                                                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.1）灯色红、系统已查询铸件库存不满足！、铸件件号为:" + Names + "、库存：" + (sun * 1) + "交量：" + entity.jlsl + "、无法开灯<br/>");
                                                    return Content(new JsonMessage { Success = true, Code = "1", Message = "件码为：" + entity.itemnum + "事项号（5.1）灯色红、系统已查询铸件库存不满足！、铸件件号为:" + Names + "、库存：" + (sun * 1) + "交量：" + entity.jlsl + "、无法开灯<br/>" }.ToString());
                                                }
                                            }
                                            else
                                            {
                                                string usql = string.Format(@"update PMC_ProductionGreenLight set materials='1' where id='{0}'   update PMC_ProState set materials='申请中' where Sid='{0}' ", KeyValue);
                                                DataFactory.Database().FindTableBySql(usql);
                                                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.1）、灯色红、系统未能在物料收货台账中查询到该件码" + Names + ",你选择的棒料或者锻件数据对吗？？？");
                                                return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前已发送邮件至事项号（5.1）" }.ToString());
                                            }
                                        }
                                        else
                                        {
                                            string usql = string.Format(@"update PMC_ProductionGreenLight set materials='1' where id='{0}'   update PMC_ProState set materials='申请中' where Sid='{0}' ", KeyValue);
                                            DataFactory.Database().FindTableBySql(usql);
                                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Jeff.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.1）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.1）、灯色红、系统未能在物料收货台账中查询到该件码" + Names + ",你选择的棒料或者锻件数据对吗？？？你的MBOM文件内容格式对吗（第三列应当是件码）？？？");
                                            return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前已发送邮件至事项号（5.1）" }.ToString());
                                        }
                                    }
                                    catch (Exception )
                                    {
                                        string usql = string.Format(@"update PMC_ProductionGreenLight set materials='1' where id='{0}'   update PMC_ProState set materials='申请中' where Sid='{0}' ", KeyValue);
                                        DataFactory.Database().FindTableBySql(usql);
                                        return Content(new JsonMessage { Success = true, Code = "1", Message = "系统异常，请联系ISS." }.ToString());
                                    }
                                        #endregion
                                }
                                else
                                {
                                    return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（5.1）" }.ToString());
                                }

                            }
                        }
                        //5.2--4.1
                        if (dts.Rows[0]["jmqad"].ToString() != "已同意")
                        {
                            if (entity.jmqad == 1)
                            {
                                string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                                DataTable ndts = DataFactory.Database().FindTableBySql(nsql);
                                if (ndts.Rows[0]["gngg"].ToString() == "已同意")
                                {
                                    if (entity.Ordertype == "试")
                                    {
                                        OA.Controllers.SalerController.DataSynWebService("Item Master");
                                        Thread.Sleep(10000);
                                        string sqlts = string.Format(@"select Status from [10.2.50.27].QADProd.dbo.ItemMaster where ItemNum='{0}'", entity.itemnum);
                                        DataTable dtt = DataFactory.Database().FindTableBySql(sqlts);
                                        //if (dtt.Rows.Count > 0)
                                        //{
                                        if (DataHelper.IsExistRows(dtt))
                                        {
                                            /*
                                            条件： 显示，QAD件码信息状态，是否为AC（如附图1），
                                            是AC，显示”可以直接通过“；
                                            如QAD无件码信息或状态不是AC，请显示“否，请进入QAD审核件码”     
                                            */
                                            if (dtt.Rows[0][0].ToString() == "AC" || dtt.Rows[0][0].ToString() == "ac")
                                            {

                                            }
                                            else
                                            {
                                                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "lingxian.shen@herm-archer.com", "Kelly.Ye@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（5.2）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（5.2）、未将QAD的状态改为AC!<br/>");
                                                return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（5.2）" }.ToString());

                                            }
                                        }
                                    }
                                    string sql = string.Format(@"update PMC_ProductionGreenLight set jmqad='1' where id='{0}'   update PMC_ProState set jmqad='已同意' where Sid='{0}'", KeyValue);
                                    DataFactory.Database().FindTableBySql(sql);
                                }
                                else
                                {
                                    return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（5.2）" }.ToString());
                                }
                            }

                        }
                        //6.1--5.2
                        if (dts.Rows[0]["xdd"].ToString() != "已同意")
                        {
                            if (entity.xdd == 1)
                            {
                                string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                                DataTable ndts = DataFactory.Database().FindTableBySql(nsql);
                                if (ndts.Rows[0]["jmqad"].ToString() == "已同意")
                                {
                                    if (entity.Ordertype == "试")
                                    {
                                        string ssql = string.Format(@"select a.* from [10.2.50.27].MYOA.[dbo].T_SaleOrderForm a
                                     left join [10.2.50.27].MYOA.[dbo].T_SaleOrderDetail b on a.ID=b.FormId  where OrderNo='{0}' and HAT_Code='{1}'", entity.salesord, entity.itemnum);
                                        DataTable ddt = DataFactory.Database().FindTableBySql(ssql);
                                        if (ddt.Rows.Count > 0)
                                        {

                                        }
                                        else
                                        {
                                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "bing.xie@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（6.1）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（6.1）、QAD暂无数据!<br/>");
                                            return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（6.1）" }.ToString());
                                        }
                                    }
                                    string kdsql = string.Format(@"select * from Base_FolwGL  where 1=1 and (是否关闭<>'是' or 是否关闭 is null)  and 汉捷PC='{0}' and 数量={1} and 交期='{2}'", entity.itemnum, entity.jlsl, entity.khjq);
                                    DataTable xsdh = DataFactory.Database().FindTableBySql(kdsql);
                                    //查询销售单号
                                    if (xsdh.Rows.Count > 0)
                                    {
                                        entity.salesord = xsdh.Rows[0]["销售订单"].ToString();
                                    }
                                    string sql = string.Format(@"update PMC_ProductionGreenLight set xdd='1',salesord='{1}' where id='{0}'   update PMC_ProState set xdd='已同意' where Sid='{0}'", KeyValue, entity.salesord);
                                    DataFactory.Database().FindTableBySql(sql);
                                }
                                else
                                {
                                    return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（6.1）" }.ToString());
                                }
                            }
                        }


                        if (dts.Rows[0]["ddjqad"].ToString() != "已同意")
                        {
                            if (entity.ddjqad == 1)
                            {
                                string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                                DataTable ndts = DataFactory.Database().FindTableBySql(nsql);
                                if (ndts.Rows[0]["xdd"].ToString() == "已同意")
                                {
                                    string sql = string.Format(@"update PMC_ProductionGreenLight set ddjqad='1' where id='{0}'   update PMC_ProState set ddjqad='已同意' where Sid='{0}'", KeyValue);
                                    DataFactory.Database().FindTableBySql(sql);
                                }
                                else
                                {
                                    return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（7.1）" }.ToString());
                                }
                            }
                        }
                        //8.1--7.1
                        if (dts.Rows[0]["qadpmc"].ToString() != "已同意")
                        {
                            if (entity.qadpmc == 1)
                            {    //8.1--7.1 and 交期='{2}'
                                string kdsql = string.Format(@"select * from Base_FolwGL  where 1=1 and (是否关闭<>'是' or 是否关闭 is null)  and 汉捷PC='{0}' and 数量={1}", entity.itemnum, entity.jlsl);
                                DataTable xsdh = DataFactory.Database().FindTableBySql(kdsql);
                                //查询销售单号
                                if (xsdh.Rows.Count > 0)
                                {
                                    entity.salesord = xsdh.Rows[0]["销售订单"].ToString();
                                }
                                else
                                {
                                    return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败!：未能找到对应的销售单号、当前灯停在事项号（8.1）!" }.ToString());
                                }
                                //查询加工单
                                string jgdsql = string.Format(@"select top 1 SalesJob,WorkOrd from [10.2.50.27].QADProd.dbo.WorkOrdMaster where SalesJob='{0}' and Status<>'C'", entity.salesord);
                                DataTable dtjgd = DataFactory.Database().FindTableBySql(jgdsql);
                                if (dtjgd.Rows.Count == 0)
                                {
                                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "PMC@herm-archer.com", "lan.ji@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（8.1）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "<br/>事项号（8.1）、系统未能查询到加工单号、请进入QAD中绑定、");
                                    return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败!：系统未能查询到加工单号、请进入QAD中绑定、当前灯停在事项号（8.1）!" }.ToString());

                                }
                                else
                                {
                                    entity.salenum = dtjgd.Rows[0]["WorkOrd"].ToString();
                                }
                                string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                                DataTable ndts = DataFactory.Database().FindTableBySql(nsql);
                                if (ndts.Rows[0]["ddjqad"].ToString() == "已同意")
                                {
                                    string sql = string.Format(@"update PMC_ProductionGreenLight set qadpmc='1' where id='{0}'   update PMC_ProState set qadpmc='已同意' where Sid='{0}'", KeyValue);
                                    DataFactory.Database().FindTableBySql(sql);
                                    string updasql = string.Format(@"update PMC_ProductionGreenLight set salesord='{0}',salenum='{1}' where id='{2}'", entity.salesord, entity.salenum, KeyValue);
                                    DataFactory.Database().FindTableBySql(updasql);
                                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "bing.xie@herm-archer.com", "mike.wang@herm-archer.com"}, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（8.1）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "<br/>事项号（8.1）、系统已经给出加工单号："+entity.salenum+"请尽快进入OA-工艺加工数据中给工艺数据绑定加工单号！");


                                }
                                else
                                {
                                    return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（8.1）" }.ToString());
                                }
                            }
                        }
                        string tempSql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                        DataTable tempDt = DataFactory.Database().FindTableBySql(tempSql);
                        //9.1--8.1
                        if (dts.Rows[0]["staff"].ToString() != "已同意" && tempDt.Rows[0]["qadpmc"].ToString() == "已同意")
                        {
                            if (entity.staff == 1)
                            {
                                string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                                DataTable ndts = DataFactory.Database().FindTableBySql(nsql);
                                if (ndts.Rows[0]["qadpmc"].ToString() == "已同意")
                                {
                                    string sql = string.Format(@"update PMC_ProductionGreenLight set staff='1' where id='{0}'   update PMC_ProState set staff='已同意' where Sid='{0}'", KeyValue);
                                    DataFactory.Database().FindTableBySql(sql);
                                }
                                else
                                {
                                    return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（9.1）" }.ToString());
                                }
                            }
                        }
                        //9.2--8.1
                        if (dts.Rows[0]["environment"].ToString() != "已同意" && dts.Rows[0]["qadpmc"].ToString() == "已同意")
                        {
                            if (entity.environment == 1)
                            {
                                string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                                DataTable ndts = DataFactory.Database().FindTableBySql(nsql);
                                if (ndts.Rows[0]["qadpmc"].ToString() == "已同意")
                                {
                                    string sql = string.Format(@"update PMC_ProductionGreenLight set environment='1' where id='{0}'   update PMC_ProState set environment='已同意' where Sid='{0}'", KeyValue);
                                    DataFactory.Database().FindTableBySql(sql);
                                }
                                else
                                {
                                    return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（9.2）" }.ToString());
                                }
                            }
                        }
                        //9.3--8.1
                        if (dts.Rows[0]["safety"].ToString() != "已同意" && dts.Rows[0]["qadpmc"].ToString() == "已同意")
                        {
                            if (entity.safety == 1)
                            {
                                string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                                DataTable ndts = DataFactory.Database().FindTableBySql(nsql);
                                if (ndts.Rows[0]["qadpmc"].ToString() == "已同意")
                                {
                                    string sql = string.Format(@"update PMC_ProductionGreenLight set safety='1' where id='{0}'   update PMC_ProState set safety='已同意' where Sid='{0}'", KeyValue);
                                    DataFactory.Database().FindTableBySql(sql);
                                }
                                else
                                {
                                    return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（9.3）" }.ToString());
                                }
                            }
                        }
                        //9.4--8.1
                        if (dts.Rows[0]["equipment"].ToString() != "已同意" && dts.Rows[0]["qadpmc"].ToString() == "已同意")
                        {
                            if (entity.equipment == 1)
                            {
                                string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                                DataTable ndts = DataFactory.Database().FindTableBySql(nsql);
                                if (ndts.Rows[0]["qadpmc"].ToString() == "已同意")
                                {
                                    string sql = string.Format(@"update PMC_ProductionGreenLight set equipment='1' where id='{0}'   update PMC_ProState set equipment='已同意' where Sid='{0}'", KeyValue);
                                    DataFactory.Database().FindTableBySql(sql);
                                }
                                else
                                {
                                    return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（9.4）" }.ToString());
                                }
                            }
                        }
                        //10.1--9.1、9.2、9.3、9.4
                        tempDt = DataFactory.Database().FindTableBySql(tempSql);
                        if (dts.Rows[0]["kjrpc"].ToString() != "已同意" && tempDt.Rows[0]["gng"].ToString() == "已同意" && tempDt.Rows[0]["materials"].ToString() == "已同意" && tempDt.Rows[0]["pfmea"].ToString() == "已同意" && tempDt.Rows[0]["staff"].ToString() == "已同意" && tempDt.Rows[0]["environment"].ToString() == "已同意" && tempDt.Rows[0]["safety"].ToString() == "已同意" && tempDt.Rows[0]["equipment"].ToString() == "已同意")
                        {
                            #region 10.1自动过灯
                            string jhs = "";
                            if (entity.kjrpc == 1)
                            {

                                string fdsql = string.Format(@"select * from HS_系统主表 where id='{0}' ", KeyValue);
                                DataTable fddt = DataFactory.Database().FindTableBySql(fdsql);
                                if (fddt.Rows.Count > 0)
                                {
                                    DataFactory.Database().FindTableBySql(string.Format(@" delete from HS_系统主表 where id='{0}' delete from HS_系统子表 where bid='{0}'", KeyValue));
                                    //  return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：邮件已发送、请勿重复操作！" }.ToString());
                                }
                                List<string> attement = new List<string>();
                                if (entity.staff == 1 && entity.environment == 1 && entity.safety == 1 && entity.equipment == 1 && entity.gng == 1)
                                {
                                    #region 附件
                                    if (true)
                                    {
                                        string downFileNewPath = "";//最终下载的路径
                                        string fileNewPath = ""; //文件拷贝的目标路径
                                        Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
                                        Dictionary<int[], string> di1 = new Dictionary<int[], string>();
                                        string name = "上料准备清单" + DateTime.Now.ToString("yyyyMMddhhmmss");
                                        string 外径 = "";
                                        string wjsql = string.Format(@"	  select * from FLow_报价明细  where 汉捷PC='{0}'", entity.itemnum);
                                        DataTable wjdt = DataFactory.Database().FindTableBySql(wjsql);
                                        if (wjdt.Rows.Count > 0)
                                        {
                                            外径 = wjdt.Rows[0]["大径"].ToString();
                                        }

                                        di1.Add(new int[] { 0, 1 }, entity.salenum);//加工单
                                        di1.Add(new int[] { 1, 1 }, entity.itemnum);//件码
                                        di1.Add(new int[] { 2, 1 }, 外径);//外径


                                        di1.Add(new int[] { 24, 3 }, entity.OneText);//件码
                                        di1.Add(new int[] { 24, 4 }, entity.Isok);//件码
                                        di1.Add(new int[] { 24, 5 }, entity.pcremark);//件码
                                        di1.Add(new int[] { 24, 6 }, entity.pctime);//件码
                                        di1.Add(new int[] { 24, 7 }, entity.pcendtime);//件码
                                        di1.Add(new int[] { 24, 8 }, entity.processdesc);//件码
                                        di1.Add(new int[] { 24, 8 }, entity.OneName);//件码
                                        string ylname = "";
                                        string ylsql = string.Format(@"select * from Base_FolwGL where 1=1  and 汉捷PC='{0}'   and 材料<>''  and 材料<>'&nbsp;'", entity.itemnum);
                                        DataTable yldt = DataFactory.Database().FindTableBySql(ylsql);
                                        if (yldt.Rows.Count > 0)
                                        {
                                            ylname = yldt.Rows[0]["材料"].ToString();
                                        }

                                        // di1.Add(new int[] { 3, 1 }, ylname);//原料
                                        int mbl = Convert.ToInt32(entity.jlsl) + 3;
                                        di1.Add(new int[] { 4, 1 }, mbl.ToString());//目标量
                                        jhs = CLPURBInd(entity.itemnum);//件码编号
                                        di1.Add(new int[] { 3, 1 }, jhs);
                                        // StringBuilder sb = new StringBuilder();
                                        string zbsqsl = string.Format(@" select (select top 1 devicedesc from [10.2.50.27].myoa.[dbo].T_Me_Device where device=a.device and devicedesc<>'N/A') sb,* from   [10.2.50.27].myoa.[dbo].T_Me_ProcessingData a where MeCode='{0}' and gdh='{1}' and marks='1'", entity.itemnum, entity.salenum);
                                        DataTable tdt = DataFactory.Database().FindTableBySql(zbsqsl);
                                        if (tdt.Rows.Count > 0)
                                        {
                                            for (int i = 0; i < tdt.Rows.Count; i++)
                                            {//循环工序、将刀具、夹具赋到对应位置
                                                string gsql = string.Format(@"select  (select top 1 (select top 1 StoreId from [10.2.50.27].myoa.[dbo].T_Crib_Cell b where  a.CellId=b.ID) lb from  [10.2.50.27].myoa.[dbo].T_Crib_Tool a where toolcode like concat('%',ToolCodes,'%') )lb ,* from ( select  case when PATINDEX('%（%' , ToolCode) > 0 then replace(SUBSTRING(ToolCode ,PATINDEX('%（%' , ToolCode)+1,30),'）','') else ToolCode end as ToolCodes ,* from 
                           [10.2.50.27].myoa.[dbo].T_Me_ProcessingDataDetail where MeToolId ='{0}' ) g
                           where  ToolCodes <>'' and ToolCodes <>'N/A'", tdt.Rows[i]["id"].ToString());
                                                DataTable 具 = DataFactory.Database().FindTableBySql(gsql);
                                                di1.Add(new int[] { 7 + i, 0 }, tdt.Rows[i]["MeNum"].ToString());
                                                di1.Add(new int[] { 7 + i, 1 }, tdt.Rows[i]["sb"].ToString());
                                                if (具.Rows.Count > 0)
                                                {
                                                    string 夹具 = "";
                                                    string 刀具 = "";
                                                    for (int t = 0; t < 具.Rows.Count; t++)
                                                    {
                                                        if (具.Rows[t]["tooltype"].ToString() == "2" || 具.Rows[t]["lb"].ToString() == "2")
                                                        {
                                                            夹具 += 具.Rows[t]["toolcode"].ToString() + "、";
                                                        }
                                                        else if (具.Rows[t]["tooltype"].ToString() == "3" || 具.Rows[t]["lb"].ToString() == "3")
                                                        {
                                                            刀具 += 具.Rows[t]["toolcode"].ToString() + "、";
                                                        }
                                                        else
                                                        {
                                                            夹具 += 具.Rows[t]["toolcode"].ToString() + "、";
                                                        }

                                                    }
                                                    di1.Add(new int[] { 7 + i, 2 }, 夹具);
                                                    di1.Add(new int[] { 7 + i, 3 }, 刀具);
                                                }
                                            }
                                            string QAsql = string.Format(@"  SELECT distinct jcgjmc FROM [10.2.50.27].MYOA.dbo.GCYW_TZCS where 1=1  and  partcode='{0}'", entity.itemnum);
                                            DataTable 检具dt = DataFactory.Database().FindTableBySql(QAsql);
                                            string 检具 = "";
                                            if (检具dt.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < 检具dt.Rows.Count; i++)
                                                {
                                                    检具 += 检具dt.Rows[i]["jcgjmc"].ToString() + "、";
                                                }
                                            }
                                            di1.Add(new int[] { 7, 10 }, 检具);

                                            //查询是否有PR 

                                            string prsql = string.Format(@"select * from PR_ApplyItem where ParentID=(select ID from PR_ApplyMaster where PRNumber='{0}')", entity.PR);
                                            DataTable prdt = DataFactory.Database().FindTableBySql(prsql);
                                            if (prdt.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < prdt.Rows.Count; i++)
                                                {
                                                    di1.Add(new int[] { 17 + i, 1 }, entity.PR);
                                                    di1.Add(new int[] { 17 + i, 2 }, prdt.Rows[i]["PartNum"].ToString());
                                                    di1.Add(new int[] { 17 + i, 3 }, prdt.Rows[i]["PartDesc"].ToString());
                                                }
                                            }
                                            else
                                            {
                                                di1.Add(new int[] { 17, 1 }, "暂无PR");
                                                di1.Add(new int[] { 17, 2 }, "暂无PR");
                                                di1.Add(new int[] { 17, 3 }, "暂无PR");
                                            }

                                            string filename = "上料准备清单" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称
                                                                                                                   //string 外径 =PURCLPURBIndTo(entity.itemnum);//正式


                                            //di2.Add(new int[] { 1, 0 }, dt);
                                            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\上料准备清单.xls");
                                            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
                                            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
                                            fi1.CopyTo(fileNewPath, true);
                                            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", di1, di2);
                                            attement.Add(fileNewPath);
                                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Liufu.Pan@herm-archer.com", "PMC@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, attement,
                                  "工单开灯（" + DateTime.Now.ToString("yyyyMMdd") + "）", "Hi Team，<br/>请检查。<br/>销售单号为:" + entity.salesord + "、HAT件码为" + entity.itemnum + " 、客户:" + entity.custemname + "<br/>  工单号为：" + entity.salenum + "");
                                        }
                                        else
                                        {
                                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "bing.xie@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com", "bing.xie@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com", "mike.wang@herm-archer.com" }, null, entity.salesord + ":事项顺序（3.2）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（10.1）<br/>系统未能根据工单号（"+entity.salenum+ "）查询到设备工装清单内容、请至OA系统、工艺加工数据页面添加工单号（" + entity.salenum + "），再进行开灯操作!<br/>");
                                            //系统未能根据工单号（22090602）查询到设备工装清单内容、请至OA系统、工艺加工数据页面添加工单号（22090602），再进行开灯操作!
                                            return Content(new JsonMessage { Success = true, Code = "-1", Message = "操作成功!：当前灯停在事项号（10.1）" }.ToString());
                                        }
                                    }
                                    #endregion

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
                        background-color: #FFFF00;";
                                    string tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";
                                    StringBuilder sb = new StringBuilder();
                                    string updatjgd = string.Format(@"	update  [10.2.50.27].myoa.[dbo].T_Me_ProcessingData set gdh='{0}' where mecode='{1}' and (gdh ='' or gdh is null)", entity.salenum, entity.itemnum);
                                    DataFactory.Database().FindTableBySql(updatjgd);
                                    string zbsql = string.Format(@" select (select top 1 devicedesc from [10.2.50.27].myoa.[dbo].T_Me_Device where device=a.device and devicedesc<>'N/A') sb,* from   [10.2.50.27].myoa.[dbo].T_Me_ProcessingData a where MeCode='{0}' and gdh='{1}' and marks='1'", entity.itemnum, entity.salenum);
                                    DataTable dt = DataFactory.Database().FindTableBySql(zbsql);
                                    sb.Append("<table  style=\"" + gridtableStyle + "\">");
                                    sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
                                    sb.Append("<th style='" + thStyle + "'>工序</th>");
                                    sb.Append("<th style='" + thStyle + "'>设备</th>");
                                    sb.Append("<th style='" + thStyle + "'>工装P/C</th>");
                                    sb.Append("<th style='" + thStyle + "'>刀具P/C</th>");
                                    sb.Append("<th style='" + thStyle + "' >检具P/C</th>");
                                    sb.Append("<th style='" + thStyle + "' >PMC操作</th>");
                                    // sb.Append("<th style='" + thStyle + "' >MFG操作</th>");
                                    sb.Append("</tr>");

                                    if (dt.Rows.Count > 0)
                                    {

                                        string hesql = string.Format(@"select * from HS_系统主表 where id='{0}' ", KeyValue);
                                        DataTable hedt = DataFactory.Database().FindTableBySql(hesql);
                                        if (hedt.Rows.Count > 0)
                                        {
                                            DataFactory.Database().FindTableBySql(string.Format(@" delete from HS_系统主表 where id='{0}'  delete from HS_系统子表 where bid='{0}'", KeyValue));
                                        }
                                        else
                                        {
                                            DataFactory.Database().FindTableBySql(string.Format(@" insert into  HS_系统主表 values('{0}','{1}','{2}')", KeyValue, entity.itemnum, entity.salenum));
                                        }
                                        for (int i = 0; i < dt.Rows.Count; i++)
                                        {//循环工序、将刀具、夹具赋到对应位置
                                            string gsql = string.Format(@"select  (select top 1 (select top 1 StoreId from [10.2.50.27].myoa.[dbo].T_Crib_Cell b where  a.CellId=b.ID) lb from  [10.2.50.27].myoa.[dbo].T_Crib_Tool a where toolcode like concat('%',ToolCodes,'%') )lb ,* from ( select  case when PATINDEX('%（%' , ToolCode) > 0 then replace(SUBSTRING(ToolCode ,PATINDEX('%（%' , ToolCode)+1,30),'）','') else ToolCode end as ToolCodes ,* from 
                           [10.2.50.27].myoa.[dbo].T_Me_ProcessingDataDetail where MeToolId ='{0}' ) g
                           where  ToolCodes <>'' and ToolCodes <>'N/A'", dt.Rows[i]["id"].ToString());
                                            DataTable 具 = DataFactory.Database().FindTableBySql(gsql);
                                            sb.Append("</tr>");
                                            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["MeNum"].ToString() + "</td>");
                                            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["sb"].ToString() + "</td>");

                                            string 夹具 = "";
                                            string 刀具 = "";
                                            for (int t = 0; t < 具.Rows.Count; t++)
                                            {
                                                if (具.Rows[t]["tooltype"].ToString() == "2" || 具.Rows[t]["lb"].ToString() == "2")
                                                {

                                                    if (具.Rows[t]["toolcodes"].ToString() != "" && 具.Rows[t]["toolcodes"].ToString() != "N/A")
                                                    {
                                                        夹具 += 具.Rows[t]["toolcode"].ToString() + "、";

                                                        DataFactory.Database().FindTableBySql(string.Format(@" insert into  HS_系统子表 values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')", Guid.NewGuid().ToString(), KeyValue, 具.Rows[t]["toolcodes"].ToString().Replace("OP10(", "").Replace("OP30(", "").Replace("OP20(", "").Replace("OP40(", "").Replace("OP50(", "").Replace("OP05(", "").Trim(), "", "2", DateTime.Now.ToString(), dt.Rows[i]["MeNum"].ToString(), dt.Rows[i]["sb"].ToString()));
                                                    }
                                                }
                                                else if (具.Rows[t]["tooltype"].ToString() == "3" || 具.Rows[t]["lb"].ToString() == "3")
                                                {
                                                    if (具.Rows[t]["toolcodes"].ToString() != "" && 具.Rows[t]["toolcodes"].ToString() != "N/A")
                                                    {
                                                        刀具 += 具.Rows[t]["toolcode"].ToString() + "、";
                                                        DataFactory.Database().FindTableBySql(string.Format(@" insert into  HS_系统子表 values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')", Guid.NewGuid().ToString(), KeyValue, 具.Rows[t]["toolcodes"].ToString().Replace("OP10(", "").Replace("OP30(", "").Replace("OP20(", "").Replace("OP40(", "").Replace("OP50(", "").Replace("OP05(", "").Trim(), "", "3", DateTime.Now.ToString(), dt.Rows[i]["MeNum"].ToString(), dt.Rows[i]["sb"].ToString()));
                                                    }
                                                }
                                                else
                                                {
                                                    if (具.Rows[t]["toolcodes"].ToString() != "" && 具.Rows[t]["toolcodes"].ToString() != "N/A")
                                                    {
                                                        夹具 += 具.Rows[t]["toolcode"].ToString() + "、";
                                                        DataFactory.Database().FindTableBySql(string.Format(@" insert into  HS_系统子表 values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')", Guid.NewGuid().ToString(), KeyValue, 具.Rows[t]["toolcodes"].ToString().Replace("OP10(", "").Replace("OP30(", "").Replace("OP20(", "").Replace("OP40(", "").Replace("OP50(", "").Replace("OP05(", "").Trim(), "", "2", DateTime.Now.ToString(), dt.Rows[i]["MeNum"].ToString(), dt.Rows[i]["sb"].ToString()));
                                                    }
                                                }

                                            }
                                            sb.Append("<td style='" + tdStyle + "'>" + 夹具 + "</td>");
                                            sb.Append("<td style='" + tdStyle + "'>" + 刀具 + "</td>");

                                            if (i == 0)
                                            {
                                                string QAsql = string.Format(@"  SELECT distinct jcgjmc FROM [10.2.50.27].MYOA.dbo.GCYW_TZCS where 1=1  and  partcode='{0}'", entity.itemnum);
                                                DataTable 检具dt = DataFactory.Database().FindTableBySql(QAsql);
                                                string 检具 = "";
                                                if (检具dt.Rows.Count > 0)
                                                {
                                                    for (int s = 0; s < 检具dt.Rows.Count; s++)
                                                    {
                                                        检具 += 检具dt.Rows[s]["jcgjmc"].ToString() + "、";
                                                        DataFactory.Database().FindTableBySql(string.Format(@" insert into  HS_系统子表 values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')", Guid.NewGuid().ToString(), KeyValue, 检具dt.Rows[s]["jcgjmc"].ToString().Trim(), "", "4", DateTime.Now.ToString(), "0", dt.Rows[i]["sb"].ToString()));
                                                    }
                                                }

                                                string tsql = string.Format(@"select * from PMC_开灯确认表 where id='{0}'", KeyValue);
                                                DataTable yftd = DataFactory.Database().FindTableBySql(tsql);
                                                if (yftd.Rows.Count == 0)
                                                {
                                                    DataFactory.Database().FindTableBySql(string.Format(@" insert into PMC_开灯确认表 values('{0}','{1}','{2}','{3}','{4}','{5}')", KeyValue, "2", "2", "2", "2", DateTime.Now.ToString()));
                                                }
                                                sb.Append("<td style='" + tdStyle + "' rowspan='" + dt.Rows.Count + "'>" + 检具 + "</td>");
                                                sb.Append("<td style='" + tdStyle + "' rowspan='" + dt.Rows.Count + "'><a href='http://localhost:8083/PMC/PMC_ProductionGreenLight/SubmISDbind?KeyValue=" + KeyValue + "&type=" + "1" + "'>PMC确认</a></td>");

                                            }

                                            sb.Append("</tr>");
                                        }
                                        DataFactory.Database().FindTableBySql(string.Format(@" insert into  HS_系统子表 values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')", Guid.NewGuid().ToString(), KeyValue, jhs, "", "8", DateTime.Now.ToString(), "", ""));



                                        sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
                                        sb.Append("<th style='" + thStyle + "'>PR#</th>");
                                        sb.Append("<th style='" + thStyle + "'>物料编号</th>");
                                        sb.Append("<th style='" + thStyle + "'>采购内容</th>");
                                        sb.Append("<th style='" + thStyle + "'>PR状态</th>");
                                        sb.Append("<th style='" + thStyle + "'></th>");
                                        sb.Append("<th style='" + thStyle + "' >PMC操作</th>");
                                        sb.Append("</tr>");

                                        //查询是否有PR 
                                        int PRNUM = 0;
                                        string prsql = string.Format(@"select * from PR_ApplyItem where ParentID=(select ID from PR_ApplyMaster where PRNumber='{0}')", entity.PR);
                                        DataTable prdt = DataFactory.Database().FindTableBySql(prsql);
                                        if (prdt.Rows.Count > 0)
                                        {
                                            PRNUM = 1;
                                            for (int i = 0; i < prdt.Rows.Count; i++)
                                            {
                                                sb.Append("<tr>");
                                                sb.Append("<td style='" + tdStyle + "'>" + entity.PR + "</td>");
                                                sb.Append("<td style='" + tdStyle + "'>" + prdt.Rows[i]["PartNum"].ToString() + "</td>");
                                                sb.Append("<td style='" + tdStyle + "'>" + prdt.Rows[i]["PartDesc"].ToString() + "</td>");
                                                sb.Append("<td style='" + tdStyle + "'></td>");
                                                string przt = string.Format(@"select * from Base_PRZT where prh='{0}' and jylr='{1}'", entity.PR, prdt.Rows[i]["PartDesc"].ToString());
                                                DataTable ztdt = DataFactory.Database().FindTableBySql(przt);
                                                sb.Append("<td style='" + tdStyle + "'></td>");
                                                if (i == 0)
                                                {
                                                    sb.Append("<td style='" + tdStyle + "' rowspan='" + prdt.Rows.Count + "'><a href='http://localhost:8083/PMC/PMC_ProductionGreenLight/SubmISDbind?KeyValue=" + KeyValue + "&type=" + "3" + "'>PMC确认</a></td>");

                                                }
                                                sb.Append("</tr>");
                                            }
                                        }
                                        else
                                        {
                                            sb.Append("<tr>");
                                            sb.Append("<td style='" + tdStyle + "'>暂无PR</td>");
                                            sb.Append("<td style='" + tdStyle + "'>暂无PR</td>");
                                            sb.Append("<td style='" + tdStyle + "'>暂无PR</td>");
                                            sb.Append("<td style='" + tdStyle + "'>暂无PR</td>");
                                            sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                                            sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                                        }
                                        //有PR发送给潘留富审批
                                        if (PRNUM == 1)
                                        {
                                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Liufu.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Kyle.sun@herm-archer.com" }, null, attement,
        "生产开灯最终检查（" + DateTime.Now.ToString("yyyyMMdd") + "）", "Hi,Team<br/>当前有PR未完成<br/>产品件码：" + entity.itemnum + "<br/>销售单号：" + entity.salesord + "<br/>工单号：" + entity.salenum + sb.ToString());
                                        }
                                        else
                                        {


                                            string kdsql = string.Format(@"select * from Base_FolwGL  where 1=1 and (是否关闭<>'是' or 是否关闭 is null)  and 汉捷PC='{0}' and 数量={1} and 交期='{2}'", entity.itemnum, entity.jlsl, entity.khjq);
                                            DataTable xsdh = DataFactory.Database().FindTableBySql(kdsql);
                                            //查询销售单号
                                            if (xsdh.Rows.Count > 0)
                                            {
                                                entity.salesord = xsdh.Rows[0]["销售订单"].ToString();
                                            }
                                            //查询加工单
                                            string jgdsql = string.Format(@"select top 1 SalesJob,WorkOrd from [10.2.50.27].QADProd.dbo.WorkOrdMaster where SalesJob='{0}' and Status<>'C'", entity.salesord);
                                            DataTable dtjgd = DataFactory.Database().FindTableBySql(jgdsql);
                                            if (dtjgd.Rows.Count > 0)
                                            {
                                                entity.salenum = dtjgd.Rows[0]["WorkOrd"].ToString();
                                            }
                                            string updasql = string.Format(@"update PMC_ProductionGreenLight set salesord='{0}',salenum='{1}' where id='{2}'", entity.salesord, entity.salenum, KeyValue);
                                            DataFactory.Database().FindTableBySql(updasql);


                                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Peter.Tang@herm-archer.com", "allan.zhu@herm-archer.com",
                                 "kyle.sun@herm-archer.com",  "Judy.Sheng@herm-archer.com",
                                "Liufu.Pan@herm-archer.com","lingxian.shen@herm-archer.com","mike.wang@herm-archer.com","lingxian.shen@herm-archer.com","PMC@herm-archer.com", "lan.ji@herm-archer.com"
                           }, null, new List<string> { "kyle.sun@herm-archer.com" }, attement,
                                 "完成通知-工单开灯（" + DateTime.Now.ToString("yyyyMMdd") + "）", "销售单号为:" + entity.salesord + "、HAT件码为" + entity.itemnum + " 、客户:" + entity.custemname + "<br/>  已经通过开灯。系统自动流转到生产排产、物流核数系统中。");




                                            string tgr = string.Format(@"update PMC_ProductionGreenLight set qdkd='1',drawing='1',mbom='1',procedures='1',gng='1',pfmea='1',gyfb='1',gngg='1',materials='1',jmqad='1',xdd='1',ddjqad='1',qadpmc='1',staff='1',environment='1',safety='1',equipment='1',kjrpc='1' where id='{0}'

                                update PMC_ProState set qdkd='已同意',drawing='已同意',mbom='已同意',procedures='已同意',gng='已同意',pfmea='已同意',gyfb='已同意',gngg='已同意',materials='已同意',jmqad='已同意',xdd='已同意',ddjqad='已同意',qadpmc='已同意',staff='已同意',environment='已同意',safety='已同意',equipment='已同意',kjrpc='已同意' where Sid='{0}'", KeyValue);
                                            DataFactory.Database().FindTableBySql(tgr);
                                            TimerTasks tt = new TimerTasks();
                                            tt.DSGXXSBJ("");

                                        }

                                    }
                                    else
                                    {
                                        return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作成功!：当前灯停在事项号（10.1）" }.ToString());
                                    }
                                }

                            }
                            #endregion
                        }
                        else
                        {
                            return Content(new JsonMessage { Success = true, Code = "1", Message = "10.1过灯通知：必须全部灯通过，10.1才能通过！" }.ToString());
                        }

                    }
                    return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：条件满足、全部通过。" }.ToString());


                }

                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }


        public bool PMCZDGDSubmitForm(string KeyValue)
        {
            PMC_ProductionGreenLight entity = DataFactory.Database().FindEntityByWhere<PMC_ProductionGreenLight>(" and id='" + KeyValue + "'");
            entity.yjtime = DateTime.Now.ToString("yyyy-MM-dd");
            DataFactory.Database().FindTableBySql(string.Format(@"delete from PMC_KGYY where gdh='{0}'", entity.salenum));
            try
            {
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    string tsqls = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                    DataTable dts = DataFactory.Database().FindTableBySql(tsqls);
                    if (dts.Rows.Count > 0)
                    {
                        if (entity.jlsl == "" && entity.jlsl == "&nbsp;")
                        {
                            DataFactory.Database().FindTableBySql(string.Format(@"insert into PMC_KGYY values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), entity.salenum, "交量不能为空", "0"));
                        }
                        #region 临时注释

                        string KDsql = string.Format(@"select * from PMC_ProductionGreenLight where id='{0}'", KeyValue);
                        DataTable KDDT = DataFactory.Database().FindTableBySql(KDsql);
                        //1.1---0   未同意 才会进
                        if (entity.drawing == 1)
                        {
                            string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                            DataTable ndts = DataFactory.Database().FindTableBySql(nsql);

                            if (KDDT.Rows[0]["Ordertype"].ToString() == "试")
                            {
                                string ncsql = string.Format(@"select * from PMC_ProductionGreenLight where itemnum='{0}'", KDDT.Rows[0]["itemnum"].ToString());
                                DataTable nctd = DataFactory.Database().FindTableBySql(ncsql);
                                if (nctd.Rows.Count > 0)
                                {
                                    int count1 = 0;
                                    int count2 = 0;
                                    int count3 = 0;
                                    //判定请上传EBOM文件
                                    for (int i = 0; i < nctd.Rows.Count; i++)
                                    {
                                        string sqls0 = string.Format(@"   select * from Base_CommonAccessory where CommonId = '{0}-EBOM'", nctd.Rows[i]["id"].ToString());
                                        DataTable dt = DataFactory.Database().FindTableBySql(sqls0);
                                        if (dt.Rows.Count > 0)
                                        {
                                            count1++;
                                        }
                                    }
                                    if (count1 == 0)
                                    {
                                        DataFactory.Database().FindTableBySql(string.Format(@"insert into PMC_KGYY values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), entity.salenum, "缺少EBOM文件、未在开灯中上传该文件。", "1.1"));

                                    }
                                    for (int i = 0; i < nctd.Rows.Count; i++)
                                    {
                                        string sqls0 = string.Format(@"   select * from Base_CommonAccessory where CommonId = '{0}-QAD'", nctd.Rows[i]["id"].ToString());
                                        DataTable dt = DataFactory.Database().FindTableBySql(sqls0);
                                        if (dt.Rows.Count > 0)
                                        {
                                            count2++;
                                        }
                                    }
                                    if (count2 == 0)
                                    {
                                        DataFactory.Database().FindTableBySql(string.Format(@"insert into PMC_KGYY values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), entity.salenum, "缺少汉捷文件、未在开灯中上传该文件", "1.1"));

                                    }
                                    for (int i = 0; i < nctd.Rows.Count; i++)
                                    {
                                        string sqls0 = string.Format(@"   select * from Base_CommonAccessory where CommonId = '{0}-SQS'", nctd.Rows[i]["id"].ToString());
                                        DataTable dt = DataFactory.Database().FindTableBySql(sqls0);
                                        if (dt.Rows.Count > 0)
                                        {
                                            count3++;
                                        }
                                    }
                                    if (count3 == 0)
                                    {
                                        DataFactory.Database().FindTableBySql(string.Format(@"insert into PMC_KGYY values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), entity.salenum, "缺少客户文件、未在开灯中上传该文件", "1.1"));

                                    }
                                }


                            }


                        }

                        //2.1---1.1

                        if (entity.mbom == 1)
                        {
                            string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                            DataTable ndts = DataFactory.Database().FindTableBySql(nsql);

                            try
                            {

                                var filePath = @"E:\尺寸加工链";
                                DataAccessManager damExcel = DataAccessFactory.Create(DBType.DBExcel, filePath);
                                DirectoryInfo folder = new DirectoryInfo(filePath);
                                string isname = "";

                                //连接共享文件夹

                                if (Directory.Exists(filePath))//如果不存在
                                {
                                    //有文件的话查找xls的文件
                                    foreach (FileInfo file in folder.GetFiles("*.xls"))
                                    {
                                        if (file.Name.Contains(entity.itemnum))
                                        {
                                            isname = file.Name;
                                        }
                                        //xls文件名

                                    }
                                    //有文件的话查找xlsx的文件
                                    foreach (FileInfo file in folder.GetFiles("*.xlsx"))
                                    {
                                        //xlsx文件名
                                        if (file.Name.Contains(entity.itemnum))
                                        {
                                            isname = file.Name;
                                        }
                                    }
                                    if (isname == "")
                                    {
                                        DataFactory.Database().FindTableBySql(string.Format(@"insert into PMC_KGYY values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), entity.salenum, "缺少加工链文件、路径：\\10.2.50.69\\档案公共盘\\ME\\106-尺寸加工链", "2.1"));

                                    }
                                }

                            }
                            catch (Exception )
                            {
                                DataFactory.Database().FindTableBySql(string.Format(@"insert into PMC_KGYY values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), entity.salenum, "路径：\\10.2.50.69\\档案公共盘\\ME\\106-尺寸加工链。原因：系统未能成功访问公共盘", "2.1"));

                            }

                        }

                        //2.2---1.1

                        if (entity.procedures == 1)
                        {
                            if (true)
                            {
                                try

                                {
                                    var filePath = @"E:\3D对比报告\" + entity.itemnum;
                                    DataAccessManager damExcel = DataAccessFactory.Create(DBType.DBExcel, filePath);
                                    DirectoryInfo folder = new DirectoryInfo(filePath);
                                    string isname = "";

                                    //连接共享文件夹

                                    if (Directory.Exists(filePath))//如果存在
                                    {
                                        //有文件的话查找Pdf的文件
                                        foreach (FileInfo file in folder.GetFiles("*.pdf"))
                                        {
                                            //Pdf文件名
                                            isname = file.Name;
                                        }
                                        if (isname == "")
                                        {
                                            DataFactory.Database().FindTableBySql(string.Format(@"insert into PMC_KGYY values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), entity.salenum, "缺少加工3D及对比报告、路径：\\10.2.50.66\\部门公共盘\\ME\\105-加工3D及对比报告", "2.2"));

                                        }

                                    }
                                }
                                catch (Exception )
                                {
                                    DataFactory.Database().FindTableBySql(string.Format(@"insert into PMC_KGYY values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), entity.salenum, "路径：\\10.2.50.66\\部门公共盘\\ME\\105-加工3D及对比报告。原因：系统未能成功访问公共盘", "2.2"));

                                }


                            }

                        }

                        //2.3---1.1

                        if (entity.gng == 1)
                        {
                            string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                            DataTable ndts = DataFactory.Database().FindTableBySql(nsql);
                            if (ndts.Rows[0]["drawing"].ToString() == "已同意")
                            {

                                string skss = string.Format(@"select *,(case when 实测1<=最大值 and 实测2<=最大值 and 实测3<=最大值 and 实测4<=最大值 and 实测5<=最大值 and 实测1>=最小值  and 实测2>=最小值  and 实测3>=最小值  and 实测4>=最小值  and 实测5>=最小值 then 'P' else 'F' end ) stae from (
 SELECT ccbh , qznr+''+jcnr+''+hznr as jcnr ,max as 最大值, min as 最小值,jcgjmc 检测工具名称,jcgj 检测工具,''ssd, sc1 实测1, sc2 实测2,sc3 实测3,sc4 实测4,sc5 实测5  FROM [10.2.50.27].MYOA.dbo.GCYW_TZCS where 1=1  and  partcode='{0}' and jcgjmc<> '' and jcgjmc<> 'N/A' ) t  order by ccbh", entity.itemnum);
                                DataTable ssdt = DataFactory.Database().FindTableBySql(skss);
                                if (ssdt.Rows.Count == 0)
                                {
                                    DataFactory.Database().FindTableBySql(string.Format(@"insert into PMC_KGYY values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), entity.salenum, "检测软件在\\10.2.50.69\\档案公共盘\\DE\\尺寸清单存档无法找到该件码选择的检具工具。请速去处理!", "2.3"));

                                }
                            }
                            else
                            {
                                DataFactory.Database().FindTableBySql(string.Format(@"insert into PMC_KGYY values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), entity.salenum, "检测软件在\\10.2.50.69\\档案公共盘\\DE\\尺寸清单存档无法找到该件码选择的检具工具。请速去处理!", "2.3"));
                            }
                        }

                        //3.1--2.1

                        if (entity.pfmea == 1)
                        {
                            string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                            DataTable ndts = DataFactory.Database().FindTableBySql(nsql);
                            if (ndts.Rows[0]["mbom"].ToString() == "已同意")
                            {
                                List<string> msd = new List<string>();
                                if (entity.Ordertype == "量")
                                {
                                    //递归查询、有返回true
                                    bool isok = ADcDGBind(entity.itemnum, "", 0, KeyValue, out msd, "pfmea");
                                    if (!isok)
                                    {
                                        DataFactory.Database().FindTableBySql(string.Format(@"insert into PMC_KGYY values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), entity.salenum, "未在公共盘找到PFMEA的PDF文件、\\10.2.50.69\\档案公共盘\\ME\\102-加工程序\\巨浪程序", "3.1"));
                                    }
                                }
                            }
                            else
                            {
                                DataFactory.Database().FindTableBySql(string.Format(@"insert into PMC_KGYY values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), entity.salenum, "未在公共盘找到PFMEA的PDF文件、\\10.2.50.69\\档案公共盘\\ME\\102-加工程序\\巨浪程序", "3.1"));

                            }
                        }

                        //3.2--2.2

                        if (entity.gyfb == 1)
                        {
                            string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                            DataTable ndts = DataFactory.Database().FindTableBySql(nsql);
                            if (true)
                            {

                                List<string> msd = new List<string>();
                                //递归查询、有返回true



                                bool isok = ADcDGBind(entity.itemnum, "", 0, entity.id, out msd, "");
                                if (isok)
                                {
                                    string sqsl = string.Format(@"select ( case when PATINDEX('%（%' , ToolCodes) > 0 then replace(SUBSTRING(ToolCodes ,PATINDEX('%（%' , ToolCodes)+1,30),'）','') else ToolCodes end ) as ToolCodet,* from (
select  case when PATINDEX('%（%' , ToolCode) > 0 then replace(SUBSTRING(ToolCode ,PATINDEX('%（%' , ToolCode)+1,30),'）','') else ToolCode end as ToolCodes ,* from 
 [10.2.50.27].myoa.[dbo].T_Me_ProcessingDataDetail where MeToolId in(select ID from   [10.2.50.27].myoa.[dbo].T_Me_ProcessingData where MeCode='{0}') ) g
 where  ToolCodes <>'' and ToolCodes <>'N/A'   and marks='1'", entity.itemnum);
                                    DataTable dt1 = DataFactory.Database().FindTableBySql(sqsl);

                                    if (dt1.Rows.Count > 0)
                                    {
                                        #region 样式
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
                                        #endregion
                                        StringBuilder sb = new StringBuilder();
                                        sb.Append("件码为：" + entity.itemnum + "<br/>");
                                        sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
                                        sb.Append("<tr>");
                                        sb.Append("<th style='" + thStyle + "'>料号</th>");
                                        sb.Append("<th style='" + thStyle + "'>全称</th>");
                                        sb.Append("</tr>");
                                        int num = 0;
                                        for (int i = 0; i < dt1.Rows.Count; i++)
                                        {
                                            string sqlss = string.Format(@"select * from [10.2.50.27].myoa.[dbo].T_Crib_Cell where CellFormat like '%{0}%' and TotalCount>0", dt1.Rows[i]["ToolCodet"].ToString().Trim());
                                            DataTable sfg = DataFactory.Database().FindTableBySql(sqlss);
                                            if (sfg.Rows.Count == 0)
                                            {
                                                string ksl = string.Format(@" delete from PMC_DJB where jgd='{0}'", entity.itemnum);
                                                DataFactory.Database().FindTableBySql(ksl);
                                                string ksls = string.Format(@" insert into PMC_DJB values('{0}','{1}','{2}','{3}','{4}')", entity.itemnum, "", dt1.Rows[i]["ToolCodet"].ToString(), dt1.Rows[i]["ToolCode"].ToString(), DateTime.Now);
                                                DataFactory.Database().FindTableBySql(ksls);
                                                sb.Append("<tr>");
                                                sb.Append("<td style='" + tdStyle + "'>" + dt1.Rows[i]["ToolCodet"].ToString() + "</td>");
                                                sb.Append("<td style='" + tdStyle + "'>" + dt1.Rows[i]["ToolCode"].ToString() + "</td>");
                                                sb.Append("</tr>");
                                                num++;
                                            }
                                        }
                                        if (num > 0)
                                        {


                                            sb.Append("</table>");
                                            string gfs = string.Format(@" select * from PR_ApplyMaster where PRNumber='{0}'", entity.PR);
                                            DataTable sfgs = DataFactory.Database().FindTableBySql(gfs);
                                            if (sfgs.Rows.Count > 0)
                                            {
                                            }
                                            else
                                            {
                                                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "bing.xie@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com", "Liufu.Pan@herm-archer.com" }, null, null, "工单自动关闭通知（" + DateTime.Now.ToString("yyyyMMdd") + "）", sb.ToString());
                                                DataFactory.Database().FindTableBySql(string.Format(@"insert into PMC_KGYY values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), entity.salenum, "入库里缺少的刀具、工装、夹具、请查看", "3.2"));
                                            }
                                        }
                                    }
                                    else
                                    {
                                        DataFactory.Database().FindTableBySql(string.Format(@"insert into PMC_KGYY values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), entity.salenum, "系统未能查询到设备工装清单内容、请至OA系统、工艺加工数据页面上传设备工装清单数据，在进行开灯操作!", "3.2"));
                                    }
                                }
                                else
                                {
                                    DataFactory.Database().FindTableBySql(string.Format(@"insert into PMC_KGYY values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), entity.salenum, "系统未能查询到设备工装清单内容、请至OA系统、工艺加工数据页面上传设备工装清单数据，在进行开灯操作!", "3.2"));
                                }
                            }
                        }

                        //4.1--3.2

                        if (entity.gngg == 1)
                        {
                            string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                            DataTable ndts = DataFactory.Database().FindTableBySql(nsql);
                            if (true)
                            {
                                List<string> msd = new List<string>();
                                //递归查询、有返回true
                                bool isok = ADcDGBind(entity.itemnum, "", 0, KeyValue, out msd, "");
                                if (isok == false)
                                {
                                    DataFactory.Database().FindTableBySql(string.Format(@"insert into PMC_KGYY values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), entity.salenum, "未在公共盘找到工艺文件!", "4.1"));

                                }
                            }
                        }

                        #endregion
                        //5.1--4.1

                        if (entity.materials == 1)
                        {
                            string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                            DataTable ndts = DataFactory.Database().FindTableBySql(nsql);
                            if (true)
                            {
                                try
                                {

                                    string jh = CLPURBInd(entity.itemnum);//件码编号
                                    if (entity.custemname == "SRC")
                                    {
                                        string tzkcsql = string.Format(@"select id,日期,供应商,件号,(来料数量- (select isnull(sum(CONVERT(float, 数量)),0)  from PMC_WLEJBM where bid=a.id )) sl,
		 REPLACE(REPLACE( 规格,'φ',''),' ','') 规格 from PMC_WLSHTZ a where 1=1   and 件号='{0}'", jh);
                                        DataTable ygt = DataFactory.Database().FindTableBySql(tzkcsql);
                                        if (ygt.Rows.Count > 0)
                                        {

                                        }
                                    }
                                    else
                                    {
                                        if (jh == "")
                                        {
                                            DataFactory.Database().FindTableBySql(string.Format(@"insert into PMC_KGYY values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), entity.salenum, "未能在文件中\\10.2.50.69\\档案公共盘\\ME\\2-新品信息\\8.M-BOM找到对应的:" + entity.itemnum + "、请纠正错误，纠正完成后，通知PMC重新直接开灯!", "5.1"));
                                        }
                                        string Names = jh;

                                        if (Names.Contains("1X"))
                                        {
                                            //锻件
                                            string tsql = string.Format(@"select 日期,供应商,件号,(来料数量- (select isnull(sum(CONVERT(float, 数量)),0)  from PMC_WLEJBM where bid=a.id )) sl,规格 from PMC_WLSHTZ a where 1=1  and 型号 like '%锻件%' and 件号='{0}'", Names);
//                                            string tsql = string.Format(@" select id,REPLACE( 锻件简称,'D','') 锻件简称,材料,汉捷件号,万昊通寄售量,汉捷消耗量,万昊通库存量,汉捷库存,CreateDate,ModifyDate,( isnull(万昊通寄售量,0)-ISNULL( 汉捷消耗量,0)) 寄售库剩余量,
//(( isnull(万昊通寄售量,0)-ISNULL( 汉捷消耗量,0))+ISNULL(万昊通库存量,0)+ISNULL(汉捷库存,0)) sl from HJBack.dbo.HJ_GYSGL where 1=1 and 汉捷件号='{0}'", Names);
                                            DataTable ddt = DataFactory.Database().FindTableBySql(tsql);
                                            if (ddt.Rows.Count > 0)
                                            {

                                            }
                                            else
                                            {
                                                //无锻件数据
                                                DataFactory.Database().FindTableBySql(string.Format(@"insert into PMC_KGYY values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), entity.salenum, " 锻件库存中无该件号、锻件件号为:" + Names, "5.1"));

                                            }
                                        }
                                        else if (Names.Contains("B4"))
                                        {
                                            //棒料
                                            string tsql = string.Format(@"select id,日期,供应商,件号,(来料数量- (select isnull(sum(CONVERT(float, 数量)),0)  from PMC_WLEJBM where bid=a.id )) sl,REPLACE(REPLACE( 规格,'φ',''),' ','') 规格 from PMC_WLSHTZ a where 1=1  and 型号 like '%棒料%' and 件号='{0}'", Names);
                                            DataTable ddt = DataFactory.Database().FindTableBySql(tsql);
                                            if (ddt.Rows.Count > 0)
                                            {

                                            }
                                            else
                                            {
                                                DataFactory.Database().FindTableBySql(string.Format(@"insert into PMC_KGYY values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), entity.salenum, "棒料件号为:" + Names + "棒料库存中无该件号", "5.1"));

                                            }
                                        }
                                        else
                                        {
                                            string tzkcsql = string.Format(@"select id,日期,供应商,件号,(来料数量- (select isnull(sum(CONVERT(float, 数量)),0)  from PMC_WLEJBM where bid=a.id )) sl,
		 REPLACE(REPLACE( 规格,'φ',''),' ','') 规格 from PMC_WLSHTZ a where 1=1   and 件号='{0}'", jh);
                                            DataTable ygt = DataFactory.Database().FindTableBySql(tzkcsql);
                                            if (ygt.Rows.Count > 0)
                                            {

                                            }
                                            else
                                            {
                                                DataFactory.Database().FindTableBySql(string.Format(@"insert into PMC_KGYY values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), entity.salenum, "路径为：\\10.2.50.69\\档案公共盘\\ME\\2-新品信息\\8.M-BOM。 原因附件格式有问题、未能在附件中找到数据、请纠正错误，纠正完成后，通知PMC重新直接开灯。", "5.1"));
                                            }


                                        }
                                    }

                                }
                                catch (Exception )
                                {
                                    DataFactory.Database().FindTableBySql(string.Format(@"insert into PMC_KGYY values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), entity.salenum, "路径：\\10.2.50.69\\档案公共盘\\ME\\2-新品信息\\8.M-BOM。原因:未能找到件码为：" + entity.itemnum + "M-MBOM文件!", "5.1"));

                                }



                            }
                        }

                        //5.2--4.1

                        if (entity.jmqad == 1)
                        {
                            string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                            DataTable ndts = DataFactory.Database().FindTableBySql(nsql);
                            if (true)
                            {
                                if (entity.Ordertype == "试")
                                {
                                    OA.Controllers.SalerController.DataSynWebService("Item Master");
                                    Thread.Sleep(10000);
                                    string sqlts = string.Format(@"select Status from [10.2.50.27].QADProd.dbo.ItemMaster where ItemNum='{0}'", entity.itemnum);
                                    DataTable dtt = DataFactory.Database().FindTableBySql(sqlts);
                                    //if (dtt.Rows.Count > 0)
                                    //{
                                    if (DataHelper.IsExistRows(dtt))
                                    {
                                        /*
                                        条件： 显示，QAD件码信息状态，是否为AC（如附图1），
                                        是AC，显示”可以直接通过“；
                                        如QAD无件码信息或状态不是AC，请显示“否，请进入QAD审核件码”     
                                        */
                                        if (dtt.Rows[0][0].ToString() == "AC" || dtt.Rows[0][0].ToString() == "ac")
                                        {

                                        }
                                        else
                                        {
                                            DataFactory.Database().FindTableBySql(string.Format(@"insert into PMC_KGYY values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), entity.salenum, "未将QAD的状态改为AC!", "5.2"));


                                        }
                                    }
                                }
                            }
                        }



                        if (entity.xdd == 1)
                        {
                            string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                            DataTable ndts = DataFactory.Database().FindTableBySql(nsql);
                            if (true)
                            {
                                if (entity.Ordertype == "试")
                                {
                                    string ssql = string.Format(@"select a.* from [10.2.50.27].MYOA.[dbo].T_SaleOrderForm a
                                     left join [10.2.50.27].MYOA.[dbo].T_SaleOrderDetail b on a.ID=b.FormId  where OrderNo='{0}' and HAT_Code='{1}'", entity.salesord, entity.itemnum);
                                    DataTable ddt = DataFactory.Database().FindTableBySql(ssql);
                                    if (ddt.Rows.Count > 0)
                                    {

                                    }
                                    else
                                    {
                                        DataFactory.Database().FindTableBySql(string.Format(@"insert into PMC_KGYY values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), entity.salenum, "QAD暂无数据", "6.1"));

                                    }
                                }
                                string kdsql = string.Format(@"select * from Base_FolwGL  where 1=1 and (是否关闭<>'是' or 是否关闭 is null)  and 汉捷PC='{0}' and 数量={1} and 交期='{2}'", entity.itemnum, entity.jlsl, entity.khjq);
                                DataTable xsdh = DataFactory.Database().FindTableBySql(kdsql);

                            }

                        }




                        if (entity.ddjqad == 1)
                        {
                            string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                            DataTable ndts = DataFactory.Database().FindTableBySql(nsql);
                            if (ndts.Rows[0]["xdd"].ToString() == "已同意")
                            {

                            }
                            else
                            {
                            }
                        }

                        //8.1--7.1

                        //if (entity.qadpmc == 1)
                        //{    //8.1--7.1
                        //    string kdsql = string.Format(@"select * from Base_FolwGL  where 1=1 and (是否关闭<>'是' or 是否关闭 is null)  and 汉捷PC='{0}' and 数量='{1}' and 交期='{2}'", entity.itemnum, entity.jlsl, entity.khjq);
                        //    DataTable xsdh = DataFactory.Database().FindTableBySql(kdsql);
                        //    //查询销售单号
                        //    if (xsdh.Rows.Count > 0)
                        //    {
                        //        entity.salesord = xsdh.Rows[0]["销售订单"].ToString();
                        //    }
                        //    else
                        //    {
                        //        DataFactory.Database().FindTableBySql(string.Format(@"insert into PMC_KGYY values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), entity.salenum, "未能找到对应的销售单号、当前灯停在事项号", "8.1"));


                        //    }
                        //    //查询加工单
                        //    string jgdsql = string.Format(@"select top 1 SalesJob,WorkOrd from [10.2.50.27].QADProd.dbo.WorkOrdMaster where SalesJob='{0}' and Status<>'C'", entity.salesord);
                        //    DataTable dtjgd = DataFactory.Database().FindTableBySql(jgdsql);
                        //    if (dtjgd.Rows.Count == 0)
                        //    {

                        //        DataFactory.Database().FindTableBySql(string.Format(@"insert into PMC_KGYY values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), entity.salenum, "系统未能查询到加工单号、请进入QAD中绑定、当前灯停在事项号（8.1）", "8.1"));


                        //    }
                        //    else
                        //    {
                        //        entity.salenum = dtjgd.Rows[0]["WorkOrd"].ToString();
                        //    }

                        //}

                        //9.1--8.1

                        if (entity.staff == 1)
                        {
                            string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                            DataTable ndts = DataFactory.Database().FindTableBySql(nsql);
                            if (ndts.Rows[0]["qadpmc"].ToString() == "已同意")
                            {

                            }
                            else
                            {
                            }
                        }

                        //9.2--8.1

                        if (entity.environment == 1)
                        {
                            string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                            DataTable ndts = DataFactory.Database().FindTableBySql(nsql);
                            if (ndts.Rows[0]["qadpmc"].ToString() == "已同意")
                            {
                            }
                            else
                            {
                                DataFactory.Database().FindTableBySql(string.Format(@"insert into PMC_KGYY values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), entity.salenum, "8.1未过", "9.1"));

                            }
                        }

                        //9.3--8.1

                        if (entity.safety == 1)
                        {
                            string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                            DataTable ndts = DataFactory.Database().FindTableBySql(nsql);
                            if (ndts.Rows[0]["qadpmc"].ToString() == "已同意")
                            {

                            }
                            else
                            {
                            }
                        }

                        //9.4--8.1

                        if (entity.equipment == 1)
                        {
                            string nsql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
                            DataTable ndts = DataFactory.Database().FindTableBySql(nsql);
                            if (ndts.Rows[0]["qadpmc"].ToString() == "已同意")
                            {

                            }
                            else
                            {
                                DataFactory.Database().FindTableBySql(string.Format(@"insert into PMC_KGYY values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), entity.salenum, "8.1未过", "9.1"));

                            }
                        }

                        //10.1--9.1、9.2、9.3、9.4
                        if (true)
                        {
                            if (entity.kjrpc == 1)
                            {
                                string tsql = string.Format(@"select * from PMC_KGYY where gdh='{0}'", entity.salenum);
                                DataTable std = DataFactory.Database().FindTableBySql(tsql);
                                string html = "";
                                if (std.Rows.Count > 0)
                                {
                                    for (int i = 0; i < std.Rows.Count; i++)
                                    {
                                        html += "事项号：" + std.Rows[i]["sx"].ToString() + "原因：" + std.Rows[i]["htmlto"].ToString() + "。<br/>";
                                    }
                                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "mike.wang@herm-archer.com", "bing.xie@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com"}, null, "工单结束自动过灯结果(" + DateTime.Now.ToString("yyMMdd") + ")", "HI Team<br/>件码：" + entity.itemnum + "加工单:" + entity.salenum + html);

                                    return false;
                                }
                                else
                                {
                                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "mike.wang@herm-archer.com", "bing.xie@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, "工单结束自动过灯结果(" + DateTime.Now.ToString("yyMMdd") + ")", "HI Team<br/>件码：" + entity.itemnum + "加工单:" + entity.salenum + " 系统以进行二次过灯、条件满足、PMC状态为绿。");
                                    return true;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
            }
            return false;
        }
        public DataTable fun_today()
        {

            string ss = "";
            string st_早 = "08:30";
            string st_中 = "16:30";
            string st_晚 = DateTime.Now.AddDays(1).ToShortDateString();
            st_晚 = st_晚 + " " + "01:00";
            DateTime t1 = Convert.ToDateTime(st_早);
            DateTime t2 = Convert.ToDateTime(st_中);
            DateTime t3 = DateTime.Now;
            DateTime t4 = Convert.ToDateTime(st_晚);

            if (DateTime.Compare(t3, t1) > 0 && DateTime.Compare(t3, t2) < 0)
            {

                ss = "A";
            }
            else if (DateTime.Compare(t3, t2) > 0 && DateTime.Compare(t3, t4) < 0)
            {
                ss = "B";

            }
            else
            {
                ss = "C";
            }
            DataTable dt_tody = fun_工单号(ss);


            return dt_tody;
        }
        public static DataTable fun_工单号(string s_班次)
        {
            string year = DateTime.Now.ToShortDateString();
            string sql = string.Format(@"  
select      ROW_NUMBER() OVER(ORDER BY a.id DESC) as 编号,     a.*,( select count(*) from MFG_ProductInfo where dateTime >=(
  select top 1 b.starttime from OA_PMCSCPGTo b 
  where b.mainid=a.id
  ) and dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,'{0}')+' '+f.Endtime else  '{0} '+f.Endtime end)
  and ( jobNum = a.ControlCode or jobNum=a.HCodek))*isnull(REPLACE(a.zz,'&nbsp;','1'),1) sssl,(case when ClassPaiCha!='' and ClassPaiCha is not null then ClassPaiCha else classproduction end ) as pcsl,
			 (select '{0} '+Starttime from OA_ABCBaiCitime where Shift=a.Shift) as StartTimes,
			 (select '{0} '+Endtime from OA_ABCBaiCitime where Shift=a.Shift) as Endtimes,
         ( select count(*) from MFG_ProductInfo where dateTime >=(
 select top 1 b.starttime from OA_PMCSCPGTo b 
  where b.mainid=a.id
  ) and dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,'{0}')+' '+f.Endtime else  '{0} '+f.Endtime end)
  and jobNum=a.HCodek) bhgsl,( (
						  select COUNT(*)
 from[dbo].[MFG_ProductInfo] where ( jobNum = a.ControlCode or jobNum=a.HCodek) and  dateTime >='{0} '+f.Starttime
 and dateTime <='{0} '+f.Endtime
 ) /3600.0) hs,isnull(
			 (select sum(CONVERT(DECIMAL(5,2), DATEDIFF(SECOND,c.starttime,isnull(c.endtime,DATEADD(hh,8,c.starttime)))/3600.0)) from OA_PMCSCPGTo c where a.id=c.mainid),0) as ssjhs,
( select count(*) from MFG_ProductInfo where dateTime >=(
 select top 1 b.starttime from OA_PMCSCPGTo b 
  where b.mainid=a.id
  ) and dateTime <= (case when a.Shift<>'A' then DATEADD(DAY,1,'{0}')+' '+f.Endtime else  '{0} '+f.Endtime end)
  and  jobNum = a.ControlCode ) aglls ,
            				totalNumber = 0
                         from OA_PMCSCPG a  left join OA_ABCBaiCitime f on a.Shift = f.Shift  
            			 where 1=1   and Machineplatform<>'CC-07-051'  and Datework >= '{0}' and Datework<='{1}'  and a.Shift='{2}'    ", year, year, s_班次);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);

            DataView dv = new DataView(dt);
            dv.Sort = "id desc";
            return dt;
        }
        public double timespan(DateTime dt2)
        {
            TimeSpan ts = DateTime.Now - dt2;
            return ts.TotalMinutes;
        }

        #endregion


        public DataTable getMake(string jgdh)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(@"
select *, (select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '出') as 出库汇总,(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and  (登记类型 = '入'  or 登记类型 = '交班' )) as 入库汇总,(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID) as 结存,
(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and 库位类型='WIP库位A') as WIP库位A结存,
(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and 库位类型='WIP库位B') as WIP库位B结存,
(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and 库位类型='生产库位') as 生产库位结存 from PMC_WIP生产计划 t where 1=1 and 工序<>4");

            if (!string.IsNullOrEmpty(jgdh))
            {
                sb.Append(" and 工单号 = '" + jgdh + "'");
            }
            DataTable dt_main = DataFactory.Database().FindTableBySql(sb.ToString());
            return dt_main;
        }

        public double fun_整(double dtemp)
        {
            var curValue = dtemp;
            double count = 0;
            if ((int)curValue < curValue)
            {
                //这是小数bai
                count = Convert.ToInt32(dtemp) + 1;
            }
            else if ((int)curValue == curValue)
            {
                //这是整数
                count = Convert.ToInt32(dtemp);
            }
            return count;
        }
        public bool DownloadCSZY(string number)
        {
            Dictionary<int[], string> intDic = new Dictionary<int[], string>();
            Dictionary<int[], string> stringDic = new Dictionary<int[], string>();
            bool b_是否有值 = true;
            #region SQL
            TimerTasks mmtk = new TimerTasks();
            string mmSQL = mmtk.SqlmmDt(number);
            #endregion

            DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
            if (mmDT.Rows.Count <= 0)
            {
                b_是否有值 = false;
            }
            int sum = 500;
            #region  代制待发数据处理旧

            Dictionary<string, List<string>> s_代制总数据 = new Dictionary<string, List<string>>();
            Dictionary<string, List<string>> s_代发总数据 = new Dictionary<string, List<string>>();
            Dictionary<string, List<string>> s_在制总数据 = new Dictionary<string, List<string>>();

            Dictionary<string, List<string>> s_设备总数居 = new Dictionary<string, List<string>>();

            DataTable dt_当前班次工单号 = fun_today();
            Dictionary<string, string> s_库位A = new Dictionary<string, string>();
            Dictionary<string, string> s_上架 = new Dictionary<string, string>();
            string s_51 = "";
            if (b_是否有值 == true)
            {
                // Thread.Sleep(1000);
                DataTable dt_在制 = getMake(mmDT.Rows[0]["工单号"].ToString());
                foreach (DataRow dr in dt_在制.Rows)
                {
                    if (dr["WIP库位A结存"].ToString() == "")
                    {
                        dr["WIP库位A结存"] = 0;
                    }
                    if (dr["WIP库位B结存"].ToString() == "")
                    {
                        dr["WIP库位B结存"] = 0;
                    }
                    double sxss = double.Parse(dr["WIP库位A结存"].ToString()) + double.Parse(dr["WIP库位B结存"].ToString());
                    if (!s_库位A.ContainsKey(dr["工序"].ToString()))
                    {
                        s_库位A.Add(dr["工序"].ToString(), sxss.ToString());
                        s_上架.Add(dr["工序"].ToString(), dr["生产库位结存"].ToString());
                    }


                    if (dr["工序"].ToString() == "50")
                    {
                        if (dr["入库汇总"].ToString() != "")
                        {
                            if (dr["出库汇总"].ToString() == "")
                            {
                                dr["出库汇总"] = "0";
                            }

                            int xx = System.Math.Abs(int.Parse(dr["出库汇总"].ToString()));
                            s_51 = xx.ToString();
                        }
                        else
                        {
                            s_51 = "0";
                        }
                    }
                }


                string[] nums = { "4", "5", "10", "20", "30", "40", "50" };
                //string[] nums = { "10", "20", "30"};
                double s_所有数量 = 0;

                for (int i = 1; i < nums.Length; i++)
                {
                    string sqlWhere = "";

                    sqlWhere += string.Format("工序='{0}'", nums[i].ToString());
                    DataRow[] dr_在制 = dt_在制.Select(sqlWhere);
                    if (dr_在制.Length > 0)
                    {
                        s_所有数量 = double.Parse(dr_在制[0]["在制数量"].ToString());
                    }

                    double do_代制 = 0;
                    double do_代发 = 0;

                    DataTable d_代发 = new DataTable();
                    double t_差 = 0;
                    List<string> s_代制数据 = new List<string>();
                    List<string> s_代发数据 = new List<string>();
                    List<string> s_在制数量 = new List<string>();
                    List<string> s_设备名称 = new List<string>();
                    DataRow[] dr_工单号 = dt_当前班次工单号.Select(string.Format("Processingnumber='{0}' and Processname='{1}' ", number, nums[i]));
                    double 盘数 = fun_整(s_所有数量 / Convert.ToInt32(mmDT.Rows[0]["每盘数量"]));

                    string qsl = string.Format(@"select 每盘数量 from PMC_WIP生产计划 where 工单号='{0}' and 产品型号='{1}'  and 工序='4'", number, mmDT.Rows[0]["产品型号"].ToString());
                    DataTable tdt = DataFactory.Database().FindTableBySql(qsl);
                    if (tdt.Rows.Count > 0)
                    {
                        sum = Convert.ToInt32(tdt.Rows[0]["每盘数量"]);
                    }
                    if (dr_工单号.Length > 0)
                    {
                        for (int k = 0; k < dr_工单号.Length; k++)
                        {
                            DataRow dr = dr_工单号[k];
                            s_设备名称.Add(dr["Devicename"].ToString());
                            string s_代发 = string.Format(@" 
                            select count(*) from MFG_ProductInfo
                            where jobNum in (select ControlCode from OA_PMCSCPG  where id='{5}') and 
                            dateTime>=
                            (select top 1 a.登记时间 from PMC_WIP进出登记记录 a left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID where 产品型号='{1}' and 工序='{4}' and a.登记类型='出' order by a.登记时间 desc)  
                            ", DateTime.Now.ToShortDateString(), mmDT.Rows[0]["产品型号"].ToString(), number, nums[i].ToString(), nums[i - 1].ToString(), dr["id"].ToString());
                            d_代发 = DataFactory.Database().FindTableBySql(s_代发);
                            do_代发 = double.Parse(d_代发.Rows[0][0].ToString());

                            #region 在制数量判断

                            string sql = string.Format("select  top 1 * from MFG_ProductInfo  where   jobNum='{0}'    order by  dateTime desc", dr["Controlcode"].ToString());
                            DataTable dt_new = DataFactory.Database().FindTableBySql(sql);
                            int zZhi = 0;
                            if (dt_new.Rows.Count > 0)
                            {
                                t_差 = timespan(DateTime.Parse(dt_new.Rows[0]["dateTime"].ToString()));
                                if (t_差 <= 20 && t_差 > 0)
                                {
                                    if (dr["Devicename"].ToString() == "五轴（巨浪）")
                                    {
                                        s_在制数量.Add("2");
                                        zZhi = 2;
                                    }
                                    else
                                    {
                                        s_在制数量.Add("1");
                                        zZhi = 1;
                                    }
                                }
                                else if (t_差 < 0)
                                {
                                    s_在制数量.Add("0");
                                }
                            }
                            else
                            {
                                s_在制数量.Add("0");
                            }
                            #endregion
                            #region


                            if (dr_在制.Length > 0)
                            {
                                //if (true)
                                //{

                                //}
                                int i_工单数量 = dr_工单号.Length;

                                if (dr_在制[0]["在制数量"].ToString() == "0")
                                {
                                    do_代制 = 0;
                                    do_代发 = 0;
                                    s_代制数据.Add(do_代制.ToString());

                                }
                                else if (i_工单数量 == 1)
                                {
                                    do_代制 = double.Parse(dr_在制[0]["在制数量"].ToString()) - do_代发 - zZhi;
                                    s_代制数据.Add(do_代制.ToString());
                                }
                                else if (i_工单数量 > 1)//工单数=整数 且不唯一
                                {
                                    //if (代发_一次==true)
                                    //{



                                    if (盘数 > i_工单数量)
                                    {
                                        if (k < 盘数)
                                        {
                                            if (nums[i].ToString() == "5")
                                            {
                                                do_代制 = sum - do_代发 - zZhi;
                                                s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                            }
                                            else
                                            {
                                                do_代制 = Convert.ToInt32(mmDT.Rows[0]["每盘数量"]) - do_代发 - zZhi;
                                                s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                            }

                                        }
                                        else if (k == 盘数)
                                        {
                                            do_代制 = s_所有数量 - do_代发 - zZhi;
                                        }
                                    }
                                    else if (盘数 == i_工单数量)
                                    {
                                        if (k + 1 < 盘数)
                                        {
                                            if (nums[i].ToString() == "5")
                                            {
                                                do_代制 = sum - do_代发 - zZhi;
                                                s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                            }
                                            else
                                            {
                                                do_代制 = Convert.ToInt32(mmDT.Rows[0]["每盘数量"]) - do_代发 - zZhi;
                                                s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                            }

                                        }
                                        else if (k + 1 == 盘数)
                                        {
                                            do_代制 = s_所有数量 - do_代发 - zZhi;
                                        }
                                    }
                                    else if (盘数 < i_工单数量)
                                    {
                                        if (k + 1 <= 盘数)
                                        {
                                            if (nums[i].ToString() == "5")
                                            {

                                                do_代制 = sum - do_代发 - zZhi;
                                                s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                            }
                                            else
                                            {
                                                do_代制 = Convert.ToInt32(mmDT.Rows[0]["每盘数量"]) - do_代发 - zZhi;
                                                s_所有数量 = s_所有数量 - Convert.ToInt32(mmDT.Rows[0]["每盘数量"]);
                                            }

                                        }
                                        else if (k + 1 > 盘数)
                                        {
                                            do_代制 = 0 - do_代发 - zZhi;
                                        }
                                    }
                                    s_代制数据.Add(do_代制.ToString());
                                }
                                else
                                {
                                    do_代制 = double.Parse(dr_在制[0]["在制数量"].ToString()) - do_代发;
                                    s_代制数据.Add(do_代制.ToString());
                                }
                                s_代发数据.Add(do_代发.ToString());
                            }
                            #endregion

                        }

                    }
                    #region
                    else
                    {
                        string s_代发 = string.Format(@" 
select count(*) from MFG_ProductInfo
where jobNum in (select ControlCode from OA_PMCSCPG where Datework='{0}' and Shift='A' and Partnumber='{1}' and Processingnumber='{2}'
and Processname='{3}' and Machineplatform <> 'CC-07-051') and 
dateTime>=
(select top 1 a.登记时间 from PMC_WIP进出登记记录 a left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID where 产品型号='{1}' and 工序='{4}' and a.登记类型='出' order by a.登记时间 desc)  
", DateTime.Now.ToShortDateString(), mmDT.Rows[0]["产品型号"].ToString(), number, nums[i].ToString(), nums[i - 1].ToString());
                        d_代发 = DataFactory.Database().FindTableBySql(s_代发);

                        if (dr_在制.Length > 0)
                        {
                            do_代发 = double.Parse(d_代发.Rows[0][0].ToString());
                            if (dr_在制[0]["在制数量"].ToString() == "0")
                            {
                                do_代制 = 0;
                                do_代发 = 0;
                            }
                            else
                            {
                                do_代制 = double.Parse(dr_在制[0]["在制数量"].ToString()) - do_代发;
                            }
                            do_代制 = double.Parse(do_代制.ToString());
                            do_代发 = double.Parse(do_代发.ToString());


                            s_代制数据.Add(do_代制.ToString());
                            s_代发数据.Add(do_代发.ToString());
                        }
                    }

                    #endregion

                    s_设备总数居.Add(nums[i].ToString(), s_设备名称);
                    s_代制总数据.Add(nums[i].ToString(), s_代制数据);
                    s_代发总数据.Add(nums[i].ToString(), s_代发数据);
                    s_在制总数据.Add(nums[i].ToString(), s_在制数量);
                }
            }
            #endregion
            #region  代制待发数据处理
            Dictionary<int[], Dictionary<string, string>> diAll = new Dictionary<int[], Dictionary<string, string>>();
            TimerTasks sk = new TimerTasks();
            sk.SBBHSZ(mmDT.Rows[0]["产品型号"].ToString(), number);
            string sqls1 = string.Format(" select * from Base_量产订单设备");
            DataTable dtg = DataFactory.Database().FindTableBySql(sqls1);
            string CWsql = string.Format(@"select * from PMC_WIP生产计划 where 工单号='{0}'", mmDT.Rows[0]["工单号"].ToString());
            DataTable CWdt = DataFactory.Database().FindTableBySql(CWsql);
            string sqlZz = "";
            for (int u = 0; u < dtg.Rows.Count; u++)
            {
                List<string> s_代制数据 = new List<string>();
                List<string> s_代发数据 = new List<string>();
                List<string> s_在制数量 = new List<string>();
                List<string> s_设备名称 = new List<string>();
                bool types = true;
                if (CWdt.Rows[0]["产品类型"].ToString() == "SWA")
                {
                    if (dtg.Rows[u]["gx"].ToString() == "50")
                    {
                        types = false;
                    }

                }
                if (types && (dtg.Rows[u]["gx"].ToString() == "4" || dtg.Rows[u]["gx"].ToString() == "5" || dtg.Rows[u]["gx"].ToString() == "50" || dtg.Rows[u]["gx"].ToString() == "10"))
                {
                    string gxs = dtg.Rows[u]["gx"].ToString();
                    if (dtg.Rows[u]["gx"].ToString() == "50")
                    {
                        gxs = "40";
                    }
                    if (CWdt.Rows[0]["产品类型"].ToString() == "SWA")
                    {


                        if (dtg.Rows[u]["gx"].ToString() == "10")
                        {
                            gxs = "5";
                        }
                    }
                    else
                    {
                        if (dtg.Rows[u]["gx"].ToString() == "5")
                        {
                            gxs = "4";
                        }
                    }
                    sqlZz = string.Format(@"select -mpsl-(  select  isnull( sum(进出数量),0) from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}'   and 工序='{3}' and 工单号='{1}'  and 登记类型='出' 
  ) - isnull( (select SUM(登记数量) from 物料_问题物料登记记录 a
 left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID  where 产品型号='{0}'   and 工序='{2}' and 工单号='{1}' and a.生产计划ID=b.生产计划ID  and a.登记类型 in( '调试','可疑','不合格')   ),0)  sl from (
 select isnull( sum(进出数量),0) as mpsl from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}' and 登记类型 in ('入','交班') and 工序='{2}' and 工单号='{1}'
 ) t ", mmDT.Rows[0]["产品型号"].ToString(), number, dtg.Rows[u]["gx"].ToString(), gxs);
                }
                else
                {
                    TimerTasks tim = new TimerTasks();
                    string dqgx = dtg.Rows[u]["gx"].ToString();
                    string qzgx = "";
                    qzgx = tim.LxBind(dqgx, qzgx, mmDT.Rows[0]["工单号"].ToString());
                    sqlZz = string.Format(@"  select isnull( -mpsl- (  select  isnull( sum(进出数量),0) from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}'   and 工序='{1}' and 工单号='{2}'  and 登记类型='出' and 设备编号='{3}'
  )-(select top 1  (isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '调试' and 设备名称='{3}'),0)+isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '可疑'  and 设备名称='{3}'),0)+isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '不合格' and 设备名称='{3}'),0)) as zzz
from PMC_WIP生产计划 t where 1=1  and 工单号 ='{2}' and 工序='{4}' ),0)+( select isnull( sum(CONVERT(int, xhl)),0) from PMC_核数库存 where jgd='{2}' and gx='{4}' and sbbh='{3}')  sl  from (
 select isnull(sum(进出数量),0) as mpsl from PMC_WIP生产计划 a
 left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
 where 产品型号='{0}' and 登记类型 in ('入','交班') and 工序='{4}' and 工单号='{2}' and 设备编号='{3}'
 ) t ", mmDT.Rows[0]["产品型号"].ToString(), qzgx, number, dtg.Rows[u]["sbbh"].ToString(), dqgx);
                    //                   sqlZz = string.Format(@"select sbb,-isnull( mpsl+(  select  sum(进出数量) from PMC_WIP生产计划 a
                    //left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
                    //where 产品型号='{1}'   and 工序='{3}' and 工单号='{2}'  and 登记类型='出' and 设备编号=sbb
                    //  group by 设备编号),0) sl from (
                    //select 设备编号 sbb,sum(进出数量) as mpsl from PMC_WIP生产计划 a
                    //left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
                    //where 产品型号='{1}' and 登记类型 in ('入','交班') and 工序='{4}' and 工单号='{2}'
                    // group by 设备编号 ) t where sbb='{0}'", dtg.Rows[u]["sbbh"].ToString(), mmDT.Rows[0]["产品型号"].ToString(), number, qzgx, dqgx);
                }

                DataTable dtZzz = DataFactory.Database().FindTableBySql(sqlZz);//总在制
                int dzsl = 0;
                if (DataHelper.IsExistRows(dtZzz))
                {
                    dzsl = Convert.ToInt32(dtZzz.Rows[0]["sl"]);//待制数量
                }

                string sqlzzs = string.Format(@"	select isnull(zz,0) zz from OA_PMCSCPG  WHERE  Partnumber='{0}' and Processingnumber='{1}' and Processname='{2}' and Machineplatform='{3}' and   Datework='{4}'", mmDT.Rows[0]["产品型号"].ToString(), number, dtg.Rows[u]["gx"].ToString(), dtg.Rows[u]["sbbh"].ToString(), DateTime.Now.ToString("yyyy-MM-dd"));  //找当前设备当前班次当前工序加工单件码是否存在派工单然后取主轴数据即在制数据
                DataTable dtzzs = DataFactory.Database().FindTableBySql(sqlzzs);
                int zzsl = 0;//在制数量---主轴数
                if (DataHelper.IsExistRows(dtzzs))
                {
                    zzsl = Convert.ToInt32(dtzzs.Rows[0]["zz"]);
                }

                //寻找当前有开门关门多少次，依据最后一盘出来的时间领料时间
                string sqlDF = string.Format(@"select count(*) num from MFG_ProductInfo
  where jobNum =(
  select devicenumber from [10.2.50.27].myoa.dbo.t_me_device where sbbh='1WZ-03-046') and  dateTime>=
  (select top 1 a.登记时间 from PMC_WIP进出登记记录 a left join PMC_WIP生产计划 b on a.生产计划ID=b.生产计划ID where b.工单号='{0}'
  and 产品型号='{1}' and 设备编号='{2}' and 工序='{3}' and a.登记类型='出' order by a.登记时间 desc )
                            ", number, mmDT.Rows[0]["产品型号"].ToString(), dtg.Rows[u]["sbbh"].ToString(), dtg.Rows[u]["gx"].ToString());
                int dfsl = 0;
                DataTable dtdf = DataFactory.Database().FindTableBySql(sqlDF);
                dfsl = Convert.ToInt32(dtdf.Rows[0]["num"]);//待发数量
                if (CWdt.Rows[0]["产品类型"].ToString() == "SWA")
                {
                    if (dtg.Rows[u]["gx"].ToString() != "50")
                    {

                        dzsl = dzsl - zzsl - dfsl;//得到待制数量
                        if ((dzsl + zzsl + dfsl) != 0)
                        {
                            stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "OP" + dtg.Rows[u]["gx"].ToString());//工序
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]), Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dtg.Rows[u]["sbmc"].ToString());//设备名称
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 1, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dzsl.ToString());//待制
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 2, +Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, zzsl.ToString());//在制
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 3, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dfsl.ToString());//待发
                        }
                        else
                        {
                            stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "OP" + dtg.Rows[u]["gx"].ToString());//工序
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]), Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dtg.Rows[u]["sbmc"].ToString());//设备名称
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 1, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "0");//待制
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 2, +Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "0");//在制
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 3, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "0");//待发
                        }
                    }
                }
                else
                {
                    if (dtg.Rows[u]["gx"].ToString() != "50")
                    {
                        dzsl = dzsl - zzsl - dfsl;//得到待制数量
                    }
                    if (dtg.Rows[u]["gx"].ToString() != "4" && dtg.Rows[u]["gx"].ToString() != "50")
                    {
                        if ((dzsl + zzsl + dfsl) != 0)
                        {
                            stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "OP" + dtg.Rows[u]["gx"].ToString());//工序
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]), Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dtg.Rows[u]["sbmc"].ToString());//设备名称
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 1, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dzsl.ToString());//待制
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 2, +Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, zzsl.ToString());//在制
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 3, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dfsl.ToString());//待发
                        }
                        else
                        {
                            stringDic.Add(new int[] { 9, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "OP" + dtg.Rows[u]["gx"].ToString());//工序
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]), Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, dtg.Rows[u]["sbmc"].ToString());//设备名称
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 1, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "0");//待制
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 2, +Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "0");//在制
                            stringDic.Add(new int[] { Convert.ToInt32(dtg.Rows[u]["Yzb"]) + 3, Convert.ToInt32(dtg.Rows[u]["Xzb"]) }, "0");//待发
                        }
                    }
                }

            }

            #endregion

            int dz5 = 0;
            int dz20 = 0;
            int dz30 = 0;
            int dz40 = 0;
            int dz50 = 0;
            if (b_是否有值 == true)
            {
                #region 左侧部分
                stringDic.Add(new int[] { 2, 1 }, number);//工单号	
                                                          //stringDic.Add(new int[] { 0, 4 }, DateTime.Now.ToString("HH:mm"));//时间	
                stringDic.Add(new int[] { 3, 1 }, mmDT.Rows[0]["产品型号"].ToString());//产品 P/C	
                                                                                   // stringDic.Add(new int[] { 4, 2 }, mmDT.Rows[0]["订单量"].ToString());//订单量（个）	
                                                                                   //string oasql = string.Format(@"select  *  from PMC_旧库存 where itemnum='{0}'", mmDT.Rows[0]["产品型号"].ToString());
                                                                                   //DataTable oadt = DataFactory.Database().FindTableBySql(oasql);
                                                                                   //if (oadt.Rows.Count > 0)
                                                                                   //{
                                                                                   //    int oasum = Convert.ToInt32(oadt.Rows[0]["待交货"].ToString().Split('.')[0]);
                                                                                   //    stringDic.Add(new int[] { 4, 2 }, oasum.ToString());
                                                                                   //}
                                                                                   //else
                                                                                   //{
                                                                                   //    GDLSum
                                                                                   //    stringDic.Add(new int[] { 4, 2 }, mmDT.Rows[0]["订单量"].ToString());//订单量（个）	
                                                                                   //}
                TimerTasks ks = new TimerTasks();
                string jkcsql = string.Format(@"   select jlsl from PMC_ProductionGreenLight where SaleNum='{0}'", number);
                DataTable jkcdt = DataFactory.Database().FindTableBySql(jkcsql);

                stringDic.Add(new int[] { 7, 8 }, ks.WIP旧库存(mmDT.Rows[0]["产品型号"].ToString(), number).ToString());
                stringDic.Add(new int[] { 4, 2 }, (Convert.ToInt32(jkcdt.Rows[0]["jlsl"]) - ks.WIP旧库存(mmDT.Rows[0]["产品型号"].ToString(), number)).ToString());//订单量（个）	
                stringDic.Add(new int[] { 2, 13 }, mmDT.Rows[0]["待出货"] != DBNull.Value ? mmDT.Rows[0]["待出货"].ToString() : "0");//OP04 待发（个）	
                stringDic.Add(new int[] { 86, 0 }, mmDT.Rows[0]["累积出货台账"] != DBNull.Value ? mmDT.Rows[0]["累积出货台账"].ToString() : "0");//OP04 累积出货台账（个）	

                string gxsql = string.Format(@"select (select sum(进出数量) from PMC_WIP进出登记记录 a where (经手人 not like '%孙少凯%' or 经手人 is null) and a.生产计划id=b.生产计划id  and 登记类型='入') sl,* from PMC_WIP生产计划 b where 工单号='{0}' and 工序='4'", number);
                DataTable gxdt = DataFactory.Database().FindTableBySql(gxsql);

                stringDic.Add(new int[] { 3, 14 }, gxdt.Rows[0]["sl"] != DBNull.Value ? gxdt.Rows[0]["sl"].ToString() : "0");//OP04 累积出货台账（个）	

                stringDic.Add(new int[] { 2, 5 }, mmDT.Rows[0]["耗损率"].ToString());
                stringDic.Add(new int[] { 4, 5 }, mmDT.Rows[0]["切割棒料"].ToString());
                string sqlsss = string.Format(@"select * from PMC_WIP生产计划 where 产品型号='{0}' and 工单号='{1}' ", mmDT.Rows[0]["产品型号"].ToString(), number);
                DataTable sts = DataFactory.Database().FindTableBySql(sqlsss);
                stringDic.Add(new int[] { 3, 8 }, sts.Rows[0]["每盘数量"].ToString());
                #endregion

                // WIP旧库存

                string hssql = string.Format(@"select isnull(( select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='4')
,0) p4,isnull(( select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='5')
,0) p5,isnull( (select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='20')
,0) p20,isnull(( select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='30')
,0) p30,isnull( (select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='40')
,0) p40,isnull( (select sum(cast(xhl as int)) as sl from PMC_核数库存 where jgd='{0}'  and gx='50')
,0) p50 
	  ", number);
                DataTable hsdts = DataFactory.Database().FindTableBySql(hssql);

                stringDic.Add(new int[] { 7, 1 }, hsdts.Rows[0]["p4"].ToString());
                stringDic.Add(new int[] { 7, 2 }, hsdts.Rows[0]["p5"].ToString());
                stringDic.Add(new int[] { 7, 4 }, hsdts.Rows[0]["p20"].ToString());
                stringDic.Add(new int[] { 7, 5 }, hsdts.Rows[0]["p30"].ToString());
                stringDic.Add(new int[] { 7, 6 }, hsdts.Rows[0]["p40"].ToString());
                stringDic.Add(new int[] { 7, 7 }, hsdts.Rows[0]["p50"].ToString());

                #region 库位WIP仓储量 - OP04~51（个）
                if (CWdt.Rows[0]["产品类型"].ToString() == "SWA")
                {
                    stringDic.Add(new int[] { 88, 0 }, mmDT.Rows[0]["WIP仓储量OP05"].ToString());
                    stringDic.Add(new int[] { 89, 0 }, mmDT.Rows[0]["WIP仓储量OP10"].ToString());
                    stringDic.Add(new int[] { 90, 0 }, mmDT.Rows[0]["WIP仓储量OP20"].ToString());
                    //stringDic.Add(new int[] { 91, 0 }, mmDT.Rows[0]["WIP仓储量OP50"].ToString());
                    stringDic.Add(new int[] { 92, 0 }, mmDT.Rows[0]["WIP仓储量OP60"].ToString());
                    stringDic.Add(new int[] { 29, 1 }, mmDT.Rows[0]["WIP仓储量OP70"].ToString());
                }
                else
                {
                    stringDic.Add(new int[] { 87, 0 }, mmDT.Rows[0]["WIP仓储量OP04"].ToString());
                    stringDic.Add(new int[] { 88, 0 }, mmDT.Rows[0]["WIP仓储量OP05"].ToString());
                    stringDic.Add(new int[] { 89, 0 }, mmDT.Rows[0]["WIP仓储量OP10"].ToString());
                    stringDic.Add(new int[] { 90, 0 }, mmDT.Rows[0]["WIP仓储量OP20"].ToString());
                    stringDic.Add(new int[] { 91, 0 }, mmDT.Rows[0]["WIP仓储量OP30"].ToString());
                    stringDic.Add(new int[] { 92, 0 }, mmDT.Rows[0]["WIP仓储量OP40"].ToString());
                    stringDic.Add(new int[] { 29, 1 }, mmDT.Rows[0]["WIP仓储量OP50"].ToString());
                }
                if (s_51 == "")
                {
                    s_51 = "0";//已出货（个）	
                }
                //    stringDic.Add(new int[] { 29, 1 }, s_51);
                #endregion


                #region  上架
                int sjnum = 0;
                sjnum += Convert.ToInt32(mmDT.Rows[0]["新上架OP05"] != DBNull.Value ? mmDT.Rows[0]["新上架OP05"].ToString() : "0");
                sjnum += Convert.ToInt32(mmDT.Rows[0]["新上架OP10"] != DBNull.Value ? mmDT.Rows[0]["新上架OP10"].ToString() : "0");
                sjnum += Convert.ToInt32(mmDT.Rows[0]["新上架OP20"] != DBNull.Value ? mmDT.Rows[0]["新上架OP20"].ToString() : "0");
                sjnum += Convert.ToInt32(mmDT.Rows[0]["新上架OP30"] != DBNull.Value ? mmDT.Rows[0]["新上架OP30"].ToString() : "0");
                sjnum += Convert.ToInt32(mmDT.Rows[0]["新上架OP40"] != DBNull.Value ? mmDT.Rows[0]["新上架OP40"].ToString() : "0");
                sjnum += Convert.ToInt32(mmDT.Rows[0]["新上架OP50"] != DBNull.Value ? mmDT.Rows[0]["新上架OP50"].ToString() : "0");
                if (sjnum > 0)
                {
                    return false;
                }
                stringDic.Add(new int[] { 14, 2 }, mmDT.Rows[0]["新上架OP05"] != DBNull.Value ? mmDT.Rows[0]["新上架OP05"].ToString() : "0");
                stringDic.Add(new int[] { 14, 4 }, mmDT.Rows[0]["新上架OP10"] != DBNull.Value ? mmDT.Rows[0]["新上架OP10"].ToString() : "0");
                stringDic.Add(new int[] { 14, 7 }, mmDT.Rows[0]["新上架OP20"] != DBNull.Value ? mmDT.Rows[0]["新上架OP20"].ToString() : "0");
                stringDic.Add(new int[] { 14, 16 }, mmDT.Rows[0]["新上架OP30"] != DBNull.Value ? mmDT.Rows[0]["新上架OP30"].ToString() : "0");
                stringDic.Add(new int[] { 14, 18 }, mmDT.Rows[0]["新上架OP40"] != DBNull.Value ? mmDT.Rows[0]["新上架OP40"].ToString() : "0");
                stringDic.Add(new int[] { 14, 19 }, mmDT.Rows[0]["新上架OP50"] != DBNull.Value ? mmDT.Rows[0]["新上架OP50"].ToString() : "0");
                #endregion

                #region 调试
                sk.SBBHSZ(mmDT.Rows[0]["产品型号"].ToString(), number);
                string ssql = string.Format(@"	select isnull( zb,99) zb,isnull( sum(zs),0)   zs from(
	select (select xzb from Base_量产订单设备 where sbbh=设备名称) zb,登记数量 zs  from 物料_问题物料登记记录 a
	left join PMC_WIP生产计划 b on a.生产计划ID= b.生产计划ID  where b.工单号='{0}'and 登记类型='调试' ) t group by zb", number);
                DataTable sls = DataFactory.Database().FindTableBySql(ssql);

                if (sls.Rows.Count > 0)
                {
                    for (int i = 0; i < sls.Rows.Count; i++)
                    {
                        stringDic.Add(new int[] { 15, Convert.ToInt32(sls.Rows[i]["zb"]) }, sls.Rows[i]["zs"].ToString());
                    }
                }
                dz5 += Convert.ToInt32(mmDT.Rows[0]["调试OP05"] != DBNull.Value ? mmDT.Rows[0]["调试OP05"].ToString() : "0");
                dz20 += Convert.ToInt32(mmDT.Rows[0]["调试OP20"] != DBNull.Value ? mmDT.Rows[0]["调试OP20"].ToString() : "0");
                dz30 += Convert.ToInt32(mmDT.Rows[0]["调试OP30"] != DBNull.Value ? mmDT.Rows[0]["调试OP30"].ToString() : "0");
                dz40 += Convert.ToInt32(mmDT.Rows[0]["调试OP40"] != DBNull.Value ? mmDT.Rows[0]["调试OP40"].ToString() : "0");

                #endregion

                #region 可疑
                ssql = string.Format(@"	select isnull( zb,99) zb,isnull( sum(zs),0)   zs from(
	select (select xzb from Base_量产订单设备 where sbbh=设备名称) zb,登记数量 zs  from 物料_问题物料登记记录 a
	left join PMC_WIP生产计划 b on a.生产计划ID= b.生产计划ID  where b.工单号='{0}'and 登记类型='可疑' ) t group by zb", number);
                sls = DataFactory.Database().FindTableBySql(ssql);
                if (sls.Rows.Count > 0)
                {
                    for (int i = 0; i < sls.Rows.Count; i++)
                    {
                        if (Convert.ToInt32(sls.Rows[i]["zs"]) > 0)
                        {
                            return false;
                        }
                        stringDic.Add(new int[] { 16, Convert.ToInt32(sls.Rows[i]["zb"]) }, sls.Rows[i]["zs"].ToString());
                    }
                }
                dz5 += Convert.ToInt32(mmDT.Rows[0]["可疑OP05"] != DBNull.Value ? mmDT.Rows[0]["可疑OP05"].ToString() : "0");
                dz20 += Convert.ToInt32(mmDT.Rows[0]["可疑OP20"] != DBNull.Value ? mmDT.Rows[0]["可疑OP20"].ToString() : "0");
                dz30 += Convert.ToInt32(mmDT.Rows[0]["可疑OP30"] != DBNull.Value ? mmDT.Rows[0]["可疑OP30"].ToString() : "0");
                dz40 += Convert.ToInt32(mmDT.Rows[0]["可疑OP40"] != DBNull.Value ? mmDT.Rows[0]["可疑OP40"].ToString() : "0");
                dz50 += Convert.ToInt32(mmDT.Rows[0]["可疑OP50"] != DBNull.Value ? mmDT.Rows[0]["可疑OP50"].ToString() : "0");
                #endregion

                #region 不合格
                ssql = string.Format(@"	select isnull( zb,99) zb,isnull( sum(zs),0)   zs from(
	select (select xzb from Base_量产订单设备 where sbbh=设备名称) zb,登记数量 zs  from 物料_问题物料登记记录 a
	left join PMC_WIP生产计划 b on a.生产计划ID= b.生产计划ID  where b.工单号='{0}'and 登记类型='不合格' ) t group by zb", number);
                sls = DataFactory.Database().FindTableBySql(ssql);
                if (sls.Rows.Count > 0)
                {
                    for (int i = 0; i < sls.Rows.Count; i++)
                    {
                        stringDic.Add(new int[] { 17, Convert.ToInt32(sls.Rows[i]["zb"]) }, sls.Rows[i]["zs"].ToString());
                    }
                }
                dz5 += Convert.ToInt32(mmDT.Rows[0]["不合格OP05"] != DBNull.Value ? mmDT.Rows[0]["不合格OP05"].ToString() : "0");
                dz20 += Convert.ToInt32(mmDT.Rows[0]["不合格OP20"] != DBNull.Value ? mmDT.Rows[0]["不合格OP20"].ToString() : "0");
                dz30 += Convert.ToInt32(mmDT.Rows[0]["不合格OP30"] != DBNull.Value ? mmDT.Rows[0]["不合格OP30"].ToString() : "0");
                dz40 += Convert.ToInt32(mmDT.Rows[0]["不合格OP40"] != DBNull.Value ? mmDT.Rows[0]["不合格OP40"].ToString() : "0");
                //  dz50 += Convert.ToInt32(mmDT.Rows[0]["不合格OP50"] != DBNull.Value ? mmDT.Rows[0]["不合格OP50"].ToString() : "0");
                //stringDic.Add(new int[] { 17, 2 }, mmDT.Rows[0]["不合格OP05"] != DBNull.Value ? mmDT.Rows[0]["不合格OP05"].ToString() : "0");
                //stringDic.Add(new int[] { 17, 4 }, mmDT.Rows[0]["不合格OP10"] != DBNull.Value ? mmDT.Rows[0]["不合格OP10"].ToString() : "0");
                //stringDic.Add(new int[] { 17, 7 }, mmDT.Rows[0]["不合格OP20"] != DBNull.Value ? mmDT.Rows[0]["不合格OP20"].ToString() : "0");
                //stringDic.Add(new int[] { 17, 13 }, mmDT.Rows[0]["不合格OP30"] != DBNull.Value ? mmDT.Rows[0]["不合格OP30"].ToString() : "0");
                //stringDic.Add(new int[] { 17, 15 }, mmDT.Rows[0]["不合格OP40"] != DBNull.Value ? mmDT.Rows[0]["不合格OP40"].ToString() : "0");
                //   stringDic.Add(new int[] { 17, 16 }, mmDT.Rows[0]["不合格OP50"] != DBNull.Value ? mmDT.Rows[0]["不合格OP50"].ToString() : "0");
                #endregion
            }
            return true;
        }

        public ActionResult UpdateWIPCloseDataTo(Base_HSXTGDB entity, string KeyValue, string isPassDPHData)
        {
            TimerTasks ss = new TimerTasks();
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
            sb.Append("<th style='" + thStyle + "'>工单号</th>");
            sb.Append("<th style='" + thStyle + "'>产品P/C</th>");
            sb.Append("<th style='" + thStyle + "'>OP04WIP</th>");
            sb.Append("<th style='" + thStyle + "'>OP05WIP</th>");
            sb.Append("<th style='" + thStyle + "'>OP20WIP</th>");
            sb.Append("<th style='" + thStyle + "'>OP30WIP</th>");
            sb.Append("<th style='" + thStyle + "'>OP40WIP</th>");
            sb.Append("<th style='" + thStyle + "'>OP50WIP</th>");
            sb.Append("<th style='" + thStyle + "'>PMC操作</th>");
            sb.Append("<th style='" + thStyle + "'>QA操作</th>");
            sb.Append("<th style='" + thStyle + "'>MTL操作</th>");
            sb.Append("</tr>");

            try
            {
                string Message = KeyValue == "" ? "无数据可操作。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    if (isPassDPHData != "1")
                    {
                        string dphsql = string.Format(@" select (select top 1 itemnum from PMC_ProductionGreenLight where SaleNum =shmc) jm,* from AI智能质检数据 where shmc like '%{0}%' order by sj desc ", entity.gdh);
                    DataTable dphdt = DataFactory.Database().FindTableBySql(dphsql);
                    int DPHNum = 0;
                    //if (dphdt.Rows.Count > 0)
                    //{
                        for (int i = 0; i < dphdt.Rows.Count; i++)
                        {
                            if (Convert.ToDouble(dphdt.Rows[i]["s3"]) <= 1 && Convert.ToDouble(dphdt.Rows[i]["x3"]) <= 1)
                            {
                                DPHNum++;
                            }
                        }
                        string scjhsql = string.Format(@"  select * from PMC_WIP生产计划 where 工单号='{0}' ", entity.gdh);
                        DataTable scjhdt = DataFactory.Database().FindTableBySql(scjhsql);
                        if (DPHNum>=Convert.ToInt32( scjhdt.Rows[0]["工单总量"]))
                        {

                        }
                        else
                        {
                             return Content(new JsonMessage { Success = true, Code = "-2", Message = "操作失败！动平衡数量小于工单总量、动平衡质检数量为："+DPHNum }.ToString());
                        }
                    //}
                    //else
                    //{
                    //    return Content(new JsonMessage { Success = true, Code = "-1", Message = "操作失败！未能查询到动平衡数据。" }.ToString());
                    //}
                    }
                    


                    bool risok = DownloadCSZY(entity.gdh);
                    if (risok == false)
                    {
                        return Content(new JsonMessage { Success = true, Code = "-1", Message = "操作失败！工单报告未结清、请联系潘留富处理。" }.ToString());
                    }

                    string sql = string.Format(@"select * from Base_HSXTGDB where gdh='{0}'", KeyValue);
                    DataTable dt = DataFactory.Database().FindTableBySql(sql);
                    if (dt.Rows.Count > 0)
                    {//有就删除
                        string ssql = string.Format(@"delete from Base_HSXTGDB where gdh='{0}'", KeyValue);
                        DataFactory.Database().FindTableBySql(ssql);
                    }
                    entity.id = Guid.NewGuid().ToString();
                    entity.CreateDate = DateTime.Now;
                    entity.发起 = "1";
                    DataFactory.Database().Insert(entity);
                    //此方法查询此工单所使用的刀具、夹具、工装、并讲数据以邮件的形式发出。
                    JCDJBind(entity.gdh);
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + entity.gdh + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + entity.cpxh + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + entity.op04 + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + entity.op05 + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + entity.op20 + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + entity.op30 + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + entity.op40 + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + entity.op50 + "</td>");
                    sb.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/OA/OA_PMCSCPG/DataHSXT?name=" + KeyValue + "&type=" + "1" + "'>PMC确认</a></td>");
                    sb.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/OA/OA_PMCSCPG/DataHSXT?name=" + KeyValue + "&type=" + "2" + "'>QA确认</a></td>");
                    sb.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/OA/OA_PMCSCPG/DataHSXT?name=" + KeyValue + "&type=" + "3" + "'>MTL确认</a></td>");
                    sb.Append("</tr>");
                    sb.Append("</table>");
                    //此处MFG默认通过、无条件。
                    string upmfg = string.Format(@"  update Base_HSXTGDB set MFGState='1' where gdh='{0}'", entity.gdh);
                    DataFactory.Database().FindTableBySql(upmfg);

                    //此处PMC自动跑一遍生产开灯。
                    string tsql = string.Format(@"   select * from PMC_ProductionGreenLight where SaleNum='{0}'  order by CreateDate desc", entity.gdh);
                    DataTable sdts = DataFactory.Database().FindTableBySql(tsql);
                    if (sdts.Rows.Count > 0)
                    {
                        Thread.Sleep(2000);
                        bool isok = PMCZDGDSubmitForm(sdts.Rows[0]["id"].ToString());
                        if (isok == true)
                        {
                            DataFactory.Database().FindTableBySql(string.Format(@" update Base_HSXTGDB set PMCState='1'where gdh='{0}' ", entity.gdh));
                        }

                    }
                    //此处MLT仓库、系统自动检测此工单所借出的刀具、夹具等是否全部归还。
                    if (entity.op04 == "0" && entity.op05 == "0" && entity.op20 == "0" && entity.op30 == "0" && entity.op40 == "0" && entity.op50 == "0")
                    {
                        string ssql = string.Format(@"
select * from (
select ToolCode 刀具编号,planBacktime 预计归还日期,BackTime 实际归还日期,b.BorrowTime 借出日期 ,b.partCode 加工单,
(select top 1 username from [10.2.50.27].MYOA.dbo.S_User where ID=b.BorrowUser and UserName is not null ) 姓名 from  [10.2.50.27].MYOA.dbo.T_Crib_Tool a
left join [10.2.50.27].MYOA.dbo.T_Crib_Tool_Borrow b on a.ID=b.ToolId and a.ScrapState in (1,2) 
  ) s where  加工单='{0}' and 实际归还日期  is null  order by 借出日期 desc", entity.gdh);
                        DataTable tdt = DataFactory.Database().FindTableBySql(ssql);
                        if (tdt.Rows.Count == 0)
                        {
                            string update = string.Format(@"  update Base_HSXTGDB set MLTState='1' where gdh='{0}'", entity.gdh);
                            DataFactory.Database().FindTableBySql(update);

                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "PMC@herm-archer.com", "lan.ji@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, "核数系统工单结束自动过灯通知(" + DateTime.Now.ToString("yy-MM-dd") + ")", "Hi  Team,<br/>产品件码：" + entity.cpxh + "<br/>工单号：" + entity.gdh + "<br/>MTL、系统已检测您的条件满足、已自动过灯<br/>");
                            Thread.Sleep(1000);
                        }
                        else
                        {
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "PMC@herm-archer.com", "lan.ji@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, "核数系统工单结束自动过灯通知(" + DateTime.Now.ToString("yy-MM-dd") + ")", "Hi  Team,<br/>产品件码：" + entity.cpxh + "<br/>工单号：" + entity.gdh + "<br/>MTL、系统已检测您的条件不满足、原因刀具未全部归还、请归还后手动确认。<br/>");
                            Thread.Sleep(1000);
                        }

                    }
                    //此处是QA检测工单结束报告中是否存在遗失件、可疑件、待制负数等。
                    int ys = 0;
                    // tt.DownloadProductionOrderNumberExcel(entity.gdh, out ys, out bl);
                    if (ys == 0)
                    {
                        string kyj = string.Format(@"select * from (
select *, (select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '调试') as 调试件汇总,
 (select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '可疑') as 可疑件汇总,
  (select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '不合格') as 不合格件汇总
 from PMC_WIP生产计划 t where 1=1  ) s where 工单号='{0}' and 可疑件汇总>0", entity.gdh);
                        DataTable kydt = DataFactory.Database().FindTableBySql(kyj);
                        if (kydt.Rows.Count == 0)
                        {
                            string update = string.Format(@"  update Base_HSXTGDB set QAState='1' where gdh='{0}'", entity.gdh);
                            DataFactory.Database().FindTableBySql(update);
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "yi.yang@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, "核数系统工单结束自动过灯通知(" + DateTime.Now.ToString("yy-MM-dd") + ")", "Hi  Team,<br/>产品件码：" + entity.cpxh + "<br/>工单号：" + entity.gdh + "<br/>QA、系统已检测您的条件满足、已自动过灯<br/>");
                            Thread.Sleep(1000);
                        }
                        else
                        {
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "yi.yang@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, "核数系统工单结束自动过灯通知(" + DateTime.Now.ToString("yy-MM-dd") + ")", "Hi  Team,<br/>产品件码：" + entity.cpxh + "<br/>工单号：" + entity.gdh + "<br/>QA、系统已检测您的不条件满足、原因有可疑件。<br/>");
                            Thread.Sleep(1000);
                        }
                    }
                    else
                    {
                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "yi.yang@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, "核数系统工单结束自动过灯通知(" + DateTime.Now.ToString("yy-MM-dd") + ")", "Hi  Team,<br/>产品件码：" + entity.cpxh + "<br/>工单号：" + entity.gdh + "<br/>QA、系统已检测您的不条件满足、原因有遗失件。<br/>");
                        Thread.Sleep(1000);
                    }
                    //以上条件全部通过、则发送邮件至财务审批。
                    string mysql = string.Format(@"select * from Base_HSXTGDB where PMCState='1' and QAState='1' and MLTState='1' and gdh='{0}'", entity.gdh);
                    DataTable mydt = DataFactory.Database().FindTableBySql(mysql);
                    if (mydt.Rows.Count > 0)
                    {



                        string del = string.Format(@"delete from MFG_SCLHJD where jdgdh='{0}'", mydt.Rows[0]["gdh"].ToString());
                        DataFactory.Database().FindTableBySql(del);

                        string sqls = string.Format(@"insert into MFG_SCLHJD values ('" + mydt.Rows[0]["gdh"].ToString() + "',0,'" + DateTime.Now.ToString("yyyy-MM-dd") + "')");
                        DataFactory.Database().FindTableBySql(sqls);
                        //发送给财务
                        ss.SelGDJSBG("", mydt.Rows[0]["id"].ToString(), mydt.Rows[0]["gdh"].ToString());

                    }
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Liufu.Pan@herm-archer.com", "yi.yang@herm-archer.com", "bing.xie@herm-archer.com", "PMC@herm-archer.com", "lan.ji@herm-archer.com", "lingxian.shen@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, "核数系统工单结束通知(" + DateTime.Now.ToString("yy-MM-dd") + ")", "Hi  Team,<br/>请各部门核对表格内的结存，将待制WIP放入WIP流转仓库;<br/>若无问题请点击本部门确认、否则请联系MFG管理人员。<br/>" + sb);
                    Thread.Sleep(2000);
                    TimerTasks tt = new TimerTasks();
                    tt.KDJSPMC("3791d863-e940-4a60-92a5-2bd7ab57f313");
                    return Content(new JsonMessage { Success = true, Code = "1", Message = "发送成功！" }.ToString());
                }
                return Content(new JsonMessage { Success = true, Code = "-1", Message = "操作失败！" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }





        public void JCDJBind(string JGD)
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
            sb.Append("<th style='" + thStyle + "'>(刀具、夹具、工装)编号</th>");
            sb.Append("<th style='" + thStyle + "'>借出日期</th>");
            sb.Append("<th style='" + thStyle + "'>归还日期</th>");
            sb.Append("<th style='" + thStyle + "'>工单号</th>");
            sb.Append("<th style='" + thStyle + "'>姓名</th>");
            sb.Append("</tr>");
            string sql = string.Format(@"  select * from (
select ToolCode 刀具编号,planBacktime 预计归还日期,BackTime 实际归还日期,b.BorrowTime 借出日期 ,b.partCode 加工单,
(select top 1 username from [10.2.50.27].MYOA.dbo.S_User where ID=b.BorrowUser and UserName is not null ) 姓名 from  [10.2.50.27].MYOA.dbo.T_Crib_Tool a
left join [10.2.50.27].MYOA.dbo.T_Crib_Tool_Borrow b on a.ID=b.ToolId and a.ScrapState in (1,2) 
  ) s where  加工单='{0}' order by 借出日期 desc", JGD);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["刀具编号"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["借出日期"].ToString() + "</td>");
                    if (dt.Rows[i]["实际归还日期"].ToString() == "")
                    {
                        sb.Append("<td style='" + tdStyle + "'>未</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["实际归还日期"].ToString() + "</td>");
                    }
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["加工单"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["姓名"].ToString() + "</td>");
                    sb.Append("</tr>");
                }
            }
            else
            {
                sb.Append("<tr>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("<td style='" + tdStyle + "'>暂无</td>");
                sb.Append("</tr>");
            }

            sb.Append("</table>");
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "PMC@herm-archer.com", "lan.ji@herm-archer.com", "Liufu.Pan@herm-archer.com", "Yousong.Chen@herm-archer.com", "dongfei.cai@herm-archer.com", "lingxian.shen@herm-archer.com", "Kelly.Ye@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, "工单结束所借的刀具、夹具、工装(" + DateTime.Now.ToString("yy-MM-dd") + ")", "Hi  Team,<br/>以下是工单(" + JGD + ")借出的刀具、夹具、工装的最新状态。<br/>" + sb);
        }


        public DataTable ExcelToDtByNonTitle(string ppFileName, string names)
        {
            OleDbConnection myConn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + ppFileName + ";Extended Properties=\"Excel 8.0; HDR=NO;\"");
            try
            {
                myConn.Open();
                //返回Excel的架构，包括各个sheet表的名称,类型，创建时间和修改时间等
                DataTable dtSheetName = myConn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "Table" });
                string sheetName = names;
                DataSet ds;
                string strCom = string.Format(" SELECT * FROM [{0}]", sheetName);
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
        public string CLPURBInd(string partcode)
        {
            try
            {
                var filePath = @"E:\M-BOM";
                // var filePath = @"\\10.2.50.69\档案公共盘\ME\106-尺寸加工链";
                DataAccessManager damExcel = DataAccessFactory.Create(DBType.DBExcel, filePath);
                DirectoryInfo folder = new DirectoryInfo(filePath);
                string isname = "";

                if (Directory.Exists(filePath))//如果存在
                {
                    //有文件的话查找xls的文件
                    foreach (FileInfo file in folder.GetFiles("*.xls"))
                    {
                        if (file.Name.Contains(partcode))
                        {
                            isname = file.Name;
                        }
                        //xls文件名

                    }
                    if (isname != "")
                    {
                        partcode = isname;
                    }
                }
                DataTable dt = ExcelToDtByNonTitle(@"E:\M-BOM\" + partcode, "MBOM$");
                //DataTable dt = ExcelToDtByNonTitle("D:\\WorkCode\\HATXTBG\\LeaRun.WebApp\\Resource\\" + partcode, "MBOM$");
                //DataTable dt = ExcelToDtByNonTitle("D:\\WorkCode\\HATXTBG\\LeaRun.WebApp\\Resource\\铝棒库存计算最新", "常用牌号$");
                if (dt.Rows.Count > 0)
                {
                    for (int i = 1; i < dt.Rows.Count; i++)
                    {
                        if (dt.Rows[i][2].ToString().ToString() == "")
                        {
                            return dt.Rows[i - 1][2].ToString().ToString();
                        }

                    }
                    //锻件加棒料
                    return "";
                }
                return "";
            }
            catch (Exception e)
            {
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, new List<string> { "kyle.sun@herm-archer.com" }, null, "5.1开灯报错(" + DateTime.Now.ToString("yy-MM-dd") + ")", "Hi  Team,<br/>MOBM报错<br/>原因" + e.ToString());
            }
            return "";


        }
        public string PURCLPURBInd(string partcode, string guig)
        {
            try
            {
                DataTable dt = ExcelToDtByNonTitle("\\\\10.2.50.66\\部门公共盘\\PUR\\铝棒库存计算最新", "常用牌号$");
                // DataTable dt = ExcelToDtByNonTitle("D:\\WorkCode\\HATXTBG\\LeaRun.WebApp\\Resource\\铝棒库存计算最新", "常用牌号$");
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        if (partcode.Contains(dt.Rows[i][13].ToString()) && dt.Rows[i][13].ToString() != "")
                        {
                            return dt.Rows[i][17].ToString().ToString();
                        }
                    }
                }
                return "0";
            }
            catch (Exception e)
            {
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, new List<string> { "kyle.sun@herm-archer.com" }, null, "5.1开灯报错(" + DateTime.Now.ToString("yy-MM-dd") + ")", "Hi  Team,<br/>铝棒库存报错<br/>原因" + e.ToString());

            }
            return "";

        }
        public string PURCLPURBIndTo(string partcode)
        {
            try
            {
                DataTable dt = ExcelToDtByNonTitle("\\\\10.2.50.66\\部门公共盘\\PUR\\铝棒库存计算最新", "常用牌号$");
                //DataTable dt = ExcelToDtByNonTitle("D:\\SourceCode\\HATXTBG\\LeaRun.WebApp\\Resource\\铝棒库存计算最新", "常用牌号$");
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        if (partcode.Contains(dt.Rows[i][13].ToString()))
                        {
                            return dt.Rows[i][17].ToString().ToString();
                        }
                    }
                }
                return "";
            }
            catch (Exception e)
            {
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, new List<string> { "kyle.sun@herm-archer.com" }, null, "5.1开灯报错(" + DateTime.Now.ToString("yy-MM-dd") + ")", "Hi  Team,<br/>铝棒库存报错<br/>原因" + e.ToString());

            }
            return "";

        }
        public ActionResult SubmitFormDE(PMC_ProductionGreenLight entity, string KeyValue)
        {

            string sks = string.Format(@"select * from Base_CommonAccessory where CommonId = '{0}-EBOM'", KeyValue);
            DataTable sdt = DataFactory.Database().FindTableBySql(sks);

            sks = string.Format(@"select * from Base_CommonAccessory where CommonId = '{0}-QAD'", KeyValue);
            sdt = DataFactory.Database().FindTableBySql(sks);

            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    if (entity.drawing == 1)
                    {
                        string sql = string.Format(@"   select * from Base_CommonAccessory where CommonId = '{0}-EBOM'", KeyValue);
                        DataTable dt = DataFactory.Database().FindTableBySql(sql);
                        if (dt.Rows.Count == 0)
                        {
                            return Content(new JsonMessage { Success = false, Code = "-1", Message = "提交失败：请上传EBOM文件!" }.ToString());
                        }
                        string sqsl = string.Format(@"   select * from Base_CommonAccessory where CommonId = '{0}-QAD'", KeyValue);
                        DataTable dt1 = DataFactory.Database().FindTableBySql(sqsl);
                        if (dt1.Rows.Count == 0)
                        {
                            return Content(new JsonMessage { Success = false, Code = "-1", Message = "提交失败：请上传汉捷文件!" }.ToString());
                        }
                        string sqsls = string.Format(@"   select * from Base_CommonAccessory where CommonId = '{0}-SQS'", KeyValue);
                        DataTable dt2 = DataFactory.Database().FindTableBySql(sqsls);
                        if (dt2.Rows.Count == 0)
                        {
                            return Content(new JsonMessage { Success = false, Code = "-1", Message = "提交失败：请上传客户文件!" }.ToString());
                        }
                    }

                    PMC_ProductionGreenLight Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    PMC_ProState pc = DataFactory.Database().FindEntityByWhere<PMC_ProState>(" and Sid='" + KeyValue + "'");
                    PMC_ProState prost = new PMC_ProState();
                    if (pc.id == "" || pc.id == null)
                    {
                        //prost.id = Guid.NewGuid().ToString();
                        //prost.Sid = KeyValue;
                        //prost = InitSubmit(prost);
                        //DataFactory.Database().Insert(prost);
                    }
                    else
                    {
                        List<string> li = new List<string>();
                        li.Add("drawing");

                        SetSubmitForm(entity, Oldentity, pc, KeyValue, li);

                        string sqssl = string.Format("delete from PMC_ProState where sid='{0}'", KeyValue);
                        DataFactory.Database().FindTableBySql(sqssl);
                        DataFactory.Database().Insert(pc);
                    }
                    entity.Modify(KeyValue);
                    DSBind(KeyValue, entity);
                    IsOk = repositoryfactory.Repository().Update(entity);
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);

                }
                else
                {
                    entity.Create();
                    entity.id = Guid.NewGuid().ToString();
                    entity.pc = 0;
                    IsOk = repositoryfactory.Repository().Insert(entity);
                    DSBind(entity.id, entity);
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
        public ActionResult SubmitFormFinance(PMC_ProductionGreenLight entity, string KeyValue)
        {

            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    PMC_ProductionGreenLight Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    PMC_ProState pc = DataFactory.Database().FindEntityByWhere<PMC_ProState>(" and Sid='" + KeyValue + "'");
                    PMC_ProState prost = new PMC_ProState();
                    if (entity.ddjqad == 1)
                    {
                        string ssql = string.Format(@"select a.* from [10.2.50.27].MYOA.[dbo].T_SaleOrderForm a
                                     left join [10.2.50.27].MYOA.[dbo].T_SaleOrderDetail b on a.ID=b.FormId  where OrderNo='{0}' and HAT_Code='{1}'", entity.salesord, entity.itemnum);
                        DataTable ddt = DataFactory.Database().FindTableBySql(ssql);
                        if (ddt.Rows.Count == 0)
                        {
                            return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：QAD录入销售订单信息暂未同意!" }.ToString());
                        }
                    }
                    if (pc.id == "" || pc.id == null)
                    {

                        //prost.id = Guid.NewGuid().ToString();
                        //prost.Sid = KeyValue;
                        //prost = InitSubmit(prost);
                        //DataFactory.Database().Insert(prost);
                    }
                    else
                    {
                        List<string> li = new List<string>();
                        li.Add("ddjqad");
                        SetSubmitForm(entity, Oldentity, pc, KeyValue, li);

                        string sqssl = string.Format("delete from PMC_ProState where sid='{0}'", KeyValue);
                        DataFactory.Database().FindTableBySql(sqssl);
                        DataFactory.Database().Insert(pc);
                    }
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);
                    DSBind(KeyValue, entity);
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    entity.id = Guid.NewGuid().ToString();
                    entity.pc = 0;
                    IsOk = repositoryfactory.Repository().Insert(entity);
                    DSBind(entity.id, entity);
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
        public ActionResult SubmitFormME(PMC_ProductionGreenLight entity, string KeyValue)
        {

            //string sks = string.Format(@"select * from Base_CommonAccessory where CommonId = '{0}-JGL'", KeyValue);
            //DataTable sdt = DataFactory.Database().FindTableBySql(sks);

            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    if (entity.mbom == 1)
                    {
                        try
                        {
                            if (entity.ECNJL != null && entity.ECNJL != "" && entity.ECNJL != "0")
                            {
                                var filePath = @"E:\尺寸加工链";

                                DataAccessManager damExcel = DataAccessFactory.Create(DBType.DBExcel, filePath);

                                DirectoryInfo folder = new DirectoryInfo(filePath);
                                string isname = "";

                                if (Directory.Exists(filePath))//如果存在
                                {
                                    //有文件的话查找xls的文件
                                    foreach (FileInfo file in folder.GetFiles("*.xls"))
                                    {
                                        if (file.Name.Contains(entity.ECNJL) && file.Name.Contains(entity.itemnum))
                                        {
                                            isname = file.Name;
                                        }
                                        //xls文件名

                                    }
                                    //有文件的话查找xlsx的文件
                                    foreach (FileInfo file in folder.GetFiles("*.xlsx"))
                                    {
                                        //xlsx文件名
                                        if (file.Name.Contains(entity.ECNJL) || file.Name.Contains(entity.itemnum))
                                        {
                                            isname = file.Name;
                                        }
                                    }
                                    if (isname == "")
                                    {
                                        return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：加工链清单文件不存在!" }.ToString());
                                    }
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：未能成功连接公共盘!" + e.ToString() }.ToString());

                        }


                    }

                    if (entity.pfmea == 1)
                    {
                        List<string> msd = new List<string>();
                        if (entity.Ordertype == "量")
                        {
                            //递归查询、有返回true
                            bool isok = ADcDGBind(entity.itemnum, "", 0, entity.id, out msd, "pfmea");
                            if (!isok)
                            {
                                return Content(new JsonMessage { Success = false, Code = "-1", Message = "件码为：" + entity.itemnum + "没找到该文件下有PFMEA的PDF！" }.ToString());

                            }
                        }
                       
                    }

                    PMC_ProductionGreenLight Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    PMC_ProState pc = DataFactory.Database().FindEntityByWhere<PMC_ProState>(" and Sid='" + KeyValue + "'");
                    if (entity.mbom == 1)
                    {
                        if (!entity.ECNJL.Contains("ECN-"))
                        {
                            return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：请输入正确的ECN号!" }.ToString());
                        }
                    }

                    OA.Controllers.SalerController.DataSynWebService("Item Master");
                    //if (entity.jmqad==1)
                    //{
                    //    OA.Controllers.SalerController.DataSynWebService("Item Master");
                    //    string sqlts = string.Format(@"select Status from [10.2.50.27].QADProd.dbo.ItemMaster where ItemNum='{0}'", entity.itemnum);
                    //    DataTable dtt = DataFactory.Database().FindTableBySql(sqlts);
                    //    if (dtt.Rows.Count>0)
                    //    {
                    //        if (dtt.Rows[0][0].ToString() != "AC")
                    //        {
                    //            return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：件码入QAD暂未同意,请联系财务!" }.ToString());
                    //        }
                    //    }

                    //}

                    //5.1下销售订单
                    if (entity.mbom == 1 || entity.staff == 1)
                    {
                        if (entity.ECNJL != null && entity.ECNJL != "" && entity.ECNJL != "0")
                        {
                            var filePath = @"E:\ECN记录\" + entity.ECNJL;
                            DataAccessManager damExcel = DataAccessFactory.Create(DBType.DBExcel, filePath);
                            DirectoryInfo folder = new DirectoryInfo(filePath);
                            string isname = "";

                            if (Directory.Exists(filePath))//如果不存在
                            {
                                //有文件的话查找Pdf的文件
                                foreach (FileInfo file in folder.GetFiles("*.pdf"))
                                {
                                    //Pdf文件名
                                    isname = file.Name;
                                }
                                //有文件的话查找xlsx的文件
                                foreach (FileInfo file in folder.GetFiles("*.xlsx"))
                                {
                                    //xlsx文件名
                                    isname = file.Name;
                                }
                                if (isname == "")
                                {
                                    return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：ECN号不存在!" }.ToString());
                                }
                            }
                        }
                    }
                    if (entity.procedures == 1)
                    {
                        PMC_ProductionGreenLight dsds = DataFactory.Database().FindEntityByWhere<PMC_ProductionGreenLight>(" and id='" + KeyValue + "'");
                        if (dsds.custemname == "SRC")
                        {

                        }
                        else
                        {
                            string sqls = string.Format(@" select * from Base_KHYXZ where khmc ='{0}'", entity.zfnum);
                            DataTable dt = DataFactory.Database().FindTableBySql(sqls);
                            decimal num = 0;
                            try
                            {
                                num = Convert.ToDecimal(dt.Rows[0]["khdh"]);
                            }
                            catch (Exception)
                            {
                                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：正负值不能为空，必须为数值!" }.ToString());
                            }
                            var filePath = @"E:\3D对比报告\" + entity.itemnum;
                            DataAccessManager damExcel = DataAccessFactory.Create(DBType.DBExcel, filePath);
                            DirectoryInfo folder = new DirectoryInfo(filePath);
                            string isname = "";

                            if (Directory.Exists(filePath))//如果存在
                            {
                                //有文件的话查找Pdf的文件
                                foreach (FileInfo file in folder.GetFiles("*.pdf"))
                                {
                                    //Pdf文件名
                                    isname = file.Name;
                                }
                                if (isname == "")
                                {
                                    return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：加工3D及对比报告不存在!" }.ToString());
                                }
                            }
                            else
                            {
                                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：加工3D及对比报告不存在!" }.ToString());
                            }
                            bool tate = ZNJC(num.ToString(), filePath + "\\" + isname);
                            if (tate == false)
                            {
                                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：系统检测数值不合格!" }.ToString());
                            }
                        }
                    }

                    PMC_ProState prost = new PMC_ProState();
                    if (pc.id == "" || pc.id == null)
                    {
                        //prost.id = Guid.NewGuid().ToString();
                        //prost.Sid = KeyValue;
                        //prost = InitSubmit(prost);
                        //DataFactory.Database().Insert(prost);
                    }
                    else
                    {
                        List<string> li = new List<string>();
                        li.Add("gyfb");
                        li.Add("tooling");
                        li.Add("fixture");
                        li.Add("sop");
                        li.Add("pfmea");
                        li.Add("procedures");
                        li.Add("kzjh");
                        li.Add("mbom");
                        li.Add("jmqad");
                        SetSubmitForm(entity, Oldentity, pc, KeyValue, li);

                        string sqssl = string.Format("delete from PMC_ProState where sid='{0}'", KeyValue);
                        DataFactory.Database().FindTableBySql(sqssl);
                        DataFactory.Database().Insert(pc);
                    }
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    entity.id = Guid.NewGuid().ToString();
                    entity.pc = 0;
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
        public ActionResult SubmitFormMFG(PMC_ProductionGreenLight entity, string KeyValue)
        {
            try
            {
                if (entity.staff == 1)
                {
                    if (entity.safety == 1 && entity.environment == 1 && entity.equipment == 1 && entity.qadpmc == 1 && entity.materials == 1 && entity.ddjqad == 1)
                    {

                    }
                    else
                    {
                        return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：当所有灯都通过绿灯在提交人员!" }.ToString());
                    }
                }
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {

                    PMC_ProductionGreenLight Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    PMC_ProState pc = DataFactory.Database().FindEntityByWhere<PMC_ProState>(" and Sid='" + KeyValue + "'");
                    PMC_ProState prost = new PMC_ProState();
                    if (pc.id == "" || pc.id == null)
                    {
                        //prost.id = Guid.NewGuid().ToString();
                        //prost.Sid = KeyValue;
                        //prost = InitSubmit(prost);
                        //DataFactory.Database().Insert(prost);
                    }
                    else
                    {
                        List<string> li = new List<string>();
                        li.Add("staff");
                        li.Add("environment");
                        li.Add("safety");
                        li.Add("equipment");
                        SetSubmitForm(entity, Oldentity, pc, KeyValue, li);

                        string sqssl = string.Format("delete from PMC_ProState where sid='{0}'", KeyValue);
                        DataFactory.Database().FindTableBySql(sqssl);
                        DataFactory.Database().Insert(pc);
                    }
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {

                    entity.Create();
                    entity.id = Guid.NewGuid().ToString();
                    entity.pc = 0;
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

        public void SHowtime()
        {
            string sql = string.Format(@"select distinct S_KDID from Base_SCJGD where S_KDID is not  null");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    sql = string.Format(@" select * from PMC_ProductionGreenLight where id='{0}'", dt.Rows[i]["S_KDID"].ToString());
                    DataTable dt1 = DataFactory.Database().FindTableBySql(sql);
                    if (dt1.Rows.Count > 0)
                    {
                        string ld = "Y";
                        if (dt1.Rows[0]["kjrpc"].ToString() == "1")
                        {
                            ld = "G";
                        }
                        sql = string.Format(@" update Base_SCJGD set S_SO='{0}',S_LD='{1}',S_JGD='{2}'where S_KDID='{3}'", dt1.Rows[0]["salesord"].ToString(), ld, dt1.Rows[0]["SaleNum"].ToString(), dt1.Rows[0]["id"].ToString());
                        DataFactory.Database().FindTableBySql(sql);
                    }
                }
            }
        }

        public void MFGQR(string KeyValue)
        {
            PMC_ProductionGreenLight entity = DataFactory.Database().FindEntityByWhere<PMC_ProductionGreenLight>(" and id='" + KeyValue + "'");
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
                        background-color: #FFFF00;";
            string tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";
            StringBuilder sb = new StringBuilder();
            string zbsql = string.Format(@" select (select top 1 devicedesc from [10.2.50.27].myoa.[dbo].T_Me_Device where device=a.device and devicedesc<>'N/A') sb,* from   [10.2.50.27].myoa.[dbo].T_Me_ProcessingData a where MeCode='{0}' and gdh='{1}' and marks='1'", entity.itemnum, entity.salenum);
            DataTable dt = DataFactory.Database().FindTableBySql(zbsql);
            sb.Append("<table  style=\"" + gridtableStyle + "\">");
            sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
            sb.Append("<th style='" + thStyle + "'>工序</th>");
            sb.Append("<th style='" + thStyle + "'>设备</th>");
            sb.Append("<th style='" + thStyle + "'>工装P/C</th>");
            sb.Append("<th style='" + thStyle + "'>刀具P/C</th>");
            sb.Append("<th style='" + thStyle + "' >检具P/C</th>");
            //sb.Append("<th style='" + thStyle + "' >PMC操作</th>");
            sb.Append("<th style='" + thStyle + "' >MFG操作</th>");
            sb.Append("</tr>");

            if (dt.Rows.Count > 0)
            {


                for (int i = 0; i < dt.Rows.Count; i++)
                {//循环工序、将刀具、夹具赋到对应位置
                    string gsql = string.Format(@"select  (select top 1 (select top 1 StoreId from [10.2.50.27].myoa.[dbo].T_Crib_Cell b where  a.CellId=b.ID) lb from  [10.2.50.27].myoa.[dbo].T_Crib_Tool a where toolcode like concat('%',ToolCodes,'%') )lb ,* from ( select  case when PATINDEX('%（%' , ToolCode) > 0 then replace(SUBSTRING(ToolCode ,PATINDEX('%（%' , ToolCode)+1,30),'）','') else ToolCode end as ToolCodes ,* from 
                           [10.2.50.27].myoa.[dbo].T_Me_ProcessingDataDetail where MeToolId ='{0}' ) g
                           where  ToolCodes <>'' and ToolCodes <>'N/A'", dt.Rows[i]["id"].ToString());
                    DataTable 具 = DataFactory.Database().FindTableBySql(gsql);
                    sb.Append("</tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["MeNum"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["sb"].ToString() + "</td>");
                    //if (具.Rows.Count > 0)
                    //{
                    string 夹具 = "";
                    string 刀具 = "";
                    for (int t = 0; t < 具.Rows.Count; t++)
                    {
                        if (具.Rows[t]["tooltype"].ToString() == "2" || 具.Rows[t]["lb"].ToString() == "2")
                        {

                            if (具.Rows[t]["toolcodes"].ToString() != "" && 具.Rows[t]["toolcodes"].ToString() != "N/A")
                            {
                                夹具 += 具.Rows[t]["toolcode"].ToString() + "、";
                            }
                        }
                        else if (具.Rows[t]["tooltype"].ToString() == "3" || 具.Rows[t]["lb"].ToString() == "3")
                        {
                            if (具.Rows[t]["toolcodes"].ToString() != "" && 具.Rows[t]["toolcodes"].ToString() != "N/A")
                            {
                                刀具 += 具.Rows[t]["toolcode"].ToString() + "、";

                            }
                        }
                        else
                        {
                            if (具.Rows[t]["toolcodes"].ToString() != "" && 具.Rows[t]["toolcodes"].ToString() != "N/A")
                            {
                                夹具 += 具.Rows[t]["toolcode"].ToString() + "、";

                            }
                        }

                    }
                    sb.Append("<td style='" + tdStyle + "'>" + 夹具 + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + 刀具 + "</td>");

                    if (i == 0)
                    {
                        string QAsql = string.Format(@"  SELECT distinct jcgjmc FROM [10.2.50.27].MYOA.dbo.GCYW_TZCS where 1=1  and  partcode='{0}'", entity.itemnum);
                        DataTable 检具dt = DataFactory.Database().FindTableBySql(QAsql);
                        string 检具 = "";
                        if (检具dt.Rows.Count > 0)
                        {
                            for (int s = 0; s < 检具dt.Rows.Count; s++)
                            {
                                检具 += 检具dt.Rows[s]["jcgjmc"].ToString() + "、";

                            }
                        }
                        sb.Append("<td style='" + tdStyle + "' rowspan='" + dt.Rows.Count + "'>" + 检具 + "</td>");
                        //sb.Append("<td style='" + tdStyle + "' rowspan='" + dt.Rows.Count + "'><a href='http://localhost:8083/PMC/PMC_ProductionGreenLight/SubmISDbind?KeyValue=" + KeyValue + "&type=" + "1" + "'>PMC确认</a></td>");
                        sb.Append("<td style='" + tdStyle + "' rowspan='" + dt.Rows.Count + "'><a href='http://localhost:8083/PMC/PMC_ProductionGreenLight/SubmISDbind?KeyValue=" + KeyValue + "&type=" + "2" + "'>MFG确认</a></td>");
                    }

                    sb.Append("</tr>");
                    //  }
                }



                sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
                sb.Append("<th style='" + thStyle + "'>PR#</th>");
                sb.Append("<th style='" + thStyle + "'>物料编号</th>");
                sb.Append("<th style='" + thStyle + "'>采购内容</th>");
                sb.Append("<th style='" + thStyle + "'>PR状态</th>");
                sb.Append("<th style='" + thStyle + "'></th>");
                //  sb.Append("<th style='" + thStyle + "' >PMC操作</th>");
                sb.Append("<th style='" + thStyle + "' >MFG操作</th>");
                sb.Append("</tr>");

                //查询是否有PR 

                string prsql = string.Format(@"select * from PR_ApplyItem where ParentID=(select ID from PR_ApplyMaster where PRNumber='{0}')", entity.PR);
                DataTable prdt = DataFactory.Database().FindTableBySql(prsql);
                if (prdt.Rows.Count > 0)
                {
                    for (int i = 0; i < prdt.Rows.Count; i++)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td style='" + tdStyle + "'>" + entity.PR + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + prdt.Rows[i]["PartNum"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + prdt.Rows[i]["PartDesc"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'></td>");
                        string przt = string.Format(@"select * from Base_PRZT where prh='{0}' and jylr='{1}'", entity.PR, prdt.Rows[i]["PartDesc"].ToString());
                        DataTable ztdt = DataFactory.Database().FindTableBySql(przt);


                        sb.Append("<td style='" + tdStyle + "'></td>");
                        if (i == 0)
                        {
                            sb.Append("<td style='" + tdStyle + "' rowspan='" + prdt.Rows.Count + "'><a href='http://localhost:8083/PMC/PMC_ProductionGreenLight/SubmISDbind?KeyValue=" + KeyValue + "&type=" + "4" + "'>MFG确认</a></td>");
                        }
                        sb.Append("</tr>");
                    }
                }
                else
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>暂无PR</td>");
                    sb.Append("<td style='" + tdStyle + "'>暂无PR</td>");
                    sb.Append("<td style='" + tdStyle + "'>暂无PR</td>");
                    sb.Append("<td style='" + tdStyle + "'>暂无PR</td>");
                    sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    // sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    //di1.Add(new int[] { 17, 1 }, "暂无PR");
                    //di1.Add(new int[] { 17, 2 }, "暂无PR");
                    //di1.Add(new int[] { 17, 3 }, "暂无PR");
                }

                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "liufu.pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Kyle.sun@herm-archer.com" }, null, null,
       "生产开灯最终检查（" + DateTime.Now.ToString("yyyyMMdd") + "）", "Hi,Team<br/>产品件码：" + entity.itemnum + "<br/>销售单号：" + entity.salesord + "<br/>工单号：" + entity.salenum + sb.ToString());
            }
        }
        public ActionResult SubmitFormPMC(PMC_ProductionGreenLight entity, string KeyValue)
        {
            SHowtime();
            string jhs = "";
            try
            {
                if (entity.qadpmc == 1)
                {
                    string sqssl = string.Format("select * from PMC_ProductionGreenLight where id='{0}'", KeyValue);
                    DataTable dt = DataFactory.Database().FindTableBySql(sqssl);
                    if (dt.Rows[0]["salenum"].ToString() == "" || dt.Rows[0]["salenum"].ToString() == "&nbsp;" || dt.Rows[0]["salenum"].ToString() == "N/A" || dt.Rows[0]["salenum"].ToString() == "NA")
                    {
                        return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：请先保存加工单！" }.ToString());
                    }
                }

                if (entity.qdkd == 1)
                {
                    string ddhz = string.Format(@"select * from Base_FolwGL where (是否关闭 is null or 是否关闭 <>'是') and 汉捷PC='{0}'", entity.itemnum);
                    DataTable gddhz = DataFactory.Database().FindTableBySql(ddhz);
                    if (gddhz.Rows.Count == 0)
                    {
                        return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（0）、国内订单汇总暂无!" }.ToString());
                    }
                    if (entity.jlsl == "" || entity.jlsl == "&nbsp;")
                    {
                        return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + "交量不能为空!" }.ToString());

                    }
                }
                if (entity.kjrpc == 1)
                {
                    string fdsql = string.Format(@"select * from HS_系统主表 where id='{0}' ", KeyValue);
                    DataTable fddt = DataFactory.Database().FindTableBySql(fdsql);
                    if (fddt.Rows.Count > 0)
                    {
                        return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：邮件已发送、请勿重复操作！" }.ToString());
                    }
                    List<string> attement = new List<string>();
                    if (entity.staff == 1 && entity.environment == 1 && entity.safety == 1 && entity.equipment == 1 && entity.gng == 1)
                    {
                        #region 附件
                        if (true)
                        {
                            string downFileNewPath = "";//最终下载的路径
                            string fileNewPath = ""; //文件拷贝的目标路径
                            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
                            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
                            string name = "上料准备清单" + DateTime.Now.ToString("yyyyMMddhhmmss");
                            string 外径 = "";
                            string wjsql = string.Format(@"	  select * from FLow_报价明细  where 汉捷PC='{0}'", entity.itemnum);
                            DataTable wjdt = DataFactory.Database().FindTableBySql(wjsql);
                            if (wjdt.Rows.Count > 0)
                            {
                                外径 = wjdt.Rows[0]["大径"].ToString();
                            }
                            //try
                            //{
                            //    外径 = PURCLPURBIndTo(ds.Rows[0]["itemnum"].ToString());//发布放开
                            //}
                            //catch (Exception)
                            //{

                            //}
                            di1.Add(new int[] { 0, 1 }, entity.salenum);//加工单
                            di1.Add(new int[] { 1, 1 }, entity.itemnum);//件码
                            di1.Add(new int[] { 2, 1 }, 外径);//外径


                            di1.Add(new int[] { 24, 3 }, entity.OneText);//件码
                            di1.Add(new int[] { 24, 4 }, entity.Isok);//件码
                            di1.Add(new int[] { 24, 5 }, entity.pcremark);//件码
                            di1.Add(new int[] { 24, 6 }, entity.pctime);//件码
                            di1.Add(new int[] { 24, 7 }, entity.pcendtime);//件码
                            di1.Add(new int[] { 24, 8 }, entity.processdesc);//件码
                            di1.Add(new int[] { 24, 8 }, entity.OneName);//件码
                            string ylname = "";
                            string ylsql = string.Format(@"select * from Base_FolwGL where 1=1  and 汉捷PC='{0}'   and 材料<>''  and 材料<>'&nbsp;'", entity.itemnum);
                            DataTable yldt = DataFactory.Database().FindTableBySql(ylsql);
                            if (yldt.Rows.Count > 0)
                            {
                                ylname = yldt.Rows[0]["材料"].ToString();
                            }
                            // di1.Add(new int[] { 3, 1 }, ylname);//原料
                            int mbl = Convert.ToInt32(entity.jlsl) + 3;
                            di1.Add(new int[] { 4, 1 }, mbl.ToString());//目标量
                            jhs = CLPURBInd(entity.itemnum);//件码编号
                            di1.Add(new int[] { 3, 1 }, jhs);
                            // StringBuilder sb = new StringBuilder();
                            string zbsqsl = string.Format(@" select (select top 1 devicedesc from [10.2.50.27].myoa.[dbo].T_Me_Device where device=a.device and devicedesc<>'N/A') sb,* from   [10.2.50.27].myoa.[dbo].T_Me_ProcessingData a where MeCode='{0}' and gdh='{1}' and marks='1'", entity.itemnum, entity.salenum);
                            DataTable tdt = DataFactory.Database().FindTableBySql(zbsqsl);
                            if (tdt.Rows.Count > 0)
                            {


                                for (int i = 0; i < tdt.Rows.Count; i++)
                                {//循环工序、将刀具、夹具赋到对应位置
                                    string gsql = string.Format(@"select  (select top 1 (select top 1 StoreId from [10.2.50.27].myoa.[dbo].T_Crib_Cell b where  a.CellId=b.ID) lb from  [10.2.50.27].myoa.[dbo].T_Crib_Tool a where toolcode like concat('%',ToolCodes,'%') )lb ,* from ( select  case when PATINDEX('%（%' , ToolCode) > 0 then replace(SUBSTRING(ToolCode ,PATINDEX('%（%' , ToolCode)+1,30),'）','') else ToolCode end as ToolCodes ,* from 
                           [10.2.50.27].myoa.[dbo].T_Me_ProcessingDataDetail where MeToolId ='{0}' ) g
                           where  ToolCodes <>'' and ToolCodes <>'N/A'", tdt.Rows[i]["id"].ToString());
                                    DataTable 具 = DataFactory.Database().FindTableBySql(gsql);
                                    di1.Add(new int[] { 7 + i, 0 }, tdt.Rows[i]["MeNum"].ToString());
                                    di1.Add(new int[] { 7 + i, 1 }, tdt.Rows[i]["sb"].ToString());
                                    if (具.Rows.Count > 0)
                                    {
                                        string 夹具 = "";
                                        string 刀具 = "";
                                        for (int t = 0; t < 具.Rows.Count; t++)
                                        {
                                            if (具.Rows[t]["tooltype"].ToString() == "2" || 具.Rows[t]["lb"].ToString() == "2")
                                            {
                                                夹具 += 具.Rows[t]["toolcode"].ToString() + "、";
                                            }
                                            else if (具.Rows[t]["tooltype"].ToString() == "3" || 具.Rows[t]["lb"].ToString() == "3")
                                            {
                                                刀具 += 具.Rows[t]["toolcode"].ToString() + "、";
                                            }
                                            else
                                            {
                                                夹具 += 具.Rows[t]["toolcode"].ToString() + "、";
                                            }

                                        }
                                        di1.Add(new int[] { 7 + i, 2 }, 夹具);
                                        di1.Add(new int[] { 7 + i, 3 }, 刀具);
                                    }
                                }
                                string QAsql = string.Format(@"  SELECT distinct jcgjmc FROM [10.2.50.27].MYOA.dbo.GCYW_TZCS where 1=1  and  partcode='{0}'", entity.itemnum);
                                DataTable 检具dt = DataFactory.Database().FindTableBySql(QAsql);
                                string 检具 = "";
                                if (检具dt.Rows.Count > 0)
                                {
                                    for (int i = 0; i < 检具dt.Rows.Count; i++)
                                    {
                                        检具 += 检具dt.Rows[i]["jcgjmc"].ToString() + "、";
                                    }
                                }
                                di1.Add(new int[] { 7, 10 }, 检具);

                                //查询是否有PR 

                                string prsql = string.Format(@"select * from PR_ApplyItem where ParentID=(select ID from PR_ApplyMaster where PRNumber='{0}')", entity.PR);
                                DataTable prdt = DataFactory.Database().FindTableBySql(prsql);
                                if (prdt.Rows.Count > 0)
                                {
                                    for (int i = 0; i < prdt.Rows.Count; i++)
                                    {
                                        di1.Add(new int[] { 17 + i, 1 }, entity.PR);
                                        di1.Add(new int[] { 17 + i, 2 }, prdt.Rows[i]["PartNum"].ToString());
                                        di1.Add(new int[] { 17 + i, 3 }, prdt.Rows[i]["PartDesc"].ToString());

                                        //string przt = string.Format(@"select * from Base_PRZT where prh='{0}' and jylr='{1}'", entity.PR, prdt.Rows[i]["PartDesc"].ToString());
                                        //DataTable ztdt = DataFactory.Database().FindTableBySql(przt);
                                        //if (ztdt.Rows.Count > 0)
                                        //{
                                        //    di1.Add(new int[] { 17 + i, 10 }, "实际交期为：" + ztdt.Rows[0]["sjwcrq"].ToString() + "、申请人是否收货：" + ztdt.Rows[0]["statea"].ToString() == "" ? "未" : ztdt.Rows[0]["statea"].ToString());

                                        //}
                                        //else
                                        //{
                                        //    di1.Add(new int[] { 17 + i, 10 }, "实际交期为：暂未填写、申请人是否收货：" + ztdt.Rows[0]["statea"].ToString() == "" ? "未" : ztdt.Rows[0]["statea"].ToString());


                                        //}

                                    }
                                }
                                else
                                {
                                    di1.Add(new int[] { 17, 1 }, "暂无PR");
                                    di1.Add(new int[] { 17, 2 }, "暂无PR");
                                    di1.Add(new int[] { 17, 3 }, "暂无PR");
                                }

                                string filename = "上料准备清单" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称
                                                                                                       //string 外径 =PURCLPURBIndTo(entity.itemnum);//正式


                                //di2.Add(new int[] { 1, 0 }, dt);
                                FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\上料准备清单.xls");
                                downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
                                fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
                                fi1.CopyTo(fileNewPath, true);
                                DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", di1, di2);
                                attement.Add(fileNewPath);
                                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Liufu.Pan@herm-archer.com", "PMC@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, attement,
                      "工单开灯（" + DateTime.Now.ToString("yyyyMMdd") + "）", "Hi Team，<br/>请检查。<br/>销售单号为:" + entity.salesord + "、HAT件码为" + entity.itemnum + " 、客户:" + entity.custemname + "<br/>  工单号为：" + entity.salenum + "");
                            }
                        }
                        #endregion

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
                        background-color: #FFFF00;";
                        string tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";
                        StringBuilder sb = new StringBuilder();
                        string updatjgd = string.Format(@"	update  [10.2.50.27].myoa.[dbo].T_Me_ProcessingData set gdh='{0}' where mecode='{1}' and (gdh ='' or gdh is null)", entity.salenum, entity.itemnum);
                        DataFactory.Database().FindTableBySql(updatjgd);
                        string zbsql = string.Format(@" select (select top 1 devicedesc from [10.2.50.27].myoa.[dbo].T_Me_Device where device=a.device and devicedesc<>'N/A') sb,* from   [10.2.50.27].myoa.[dbo].T_Me_ProcessingData a where MeCode='{0}' and gdh='{1}' and marks='1'", entity.itemnum, entity.salenum);
                        DataTable dt = DataFactory.Database().FindTableBySql(zbsql);
                        sb.Append("<table  style=\"" + gridtableStyle + "\">");
                        sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
                        sb.Append("<th style='" + thStyle + "'>工序</th>");
                        sb.Append("<th style='" + thStyle + "'>设备</th>");
                        sb.Append("<th style='" + thStyle + "'>工装P/C</th>");
                        sb.Append("<th style='" + thStyle + "'>刀具P/C</th>");
                        sb.Append("<th style='" + thStyle + "' >检具P/C</th>");
                        sb.Append("<th style='" + thStyle + "' >PMC操作</th>");
                        // sb.Append("<th style='" + thStyle + "' >MFG操作</th>");
                        sb.Append("</tr>");

                        if (dt.Rows.Count > 0)
                        {

                            string hesql = string.Format(@"select * from HS_系统主表 where id='{0}' ", KeyValue);
                            DataTable hedt = DataFactory.Database().FindTableBySql(hesql);
                            if (hedt.Rows.Count > 0)
                            {
                                DataFactory.Database().FindTableBySql(string.Format(@" delete from HS_系统主表 where id='{0}'  delete from HS_系统子表 where bid='{0}'", KeyValue));
                            }
                            else
                            {
                                DataFactory.Database().FindTableBySql(string.Format(@" insert into  HS_系统主表 values('{0}','{1}','{2}')", KeyValue, entity.itemnum, entity.salenum));
                            }
                            for (int i = 0; i < dt.Rows.Count; i++)
                            {//循环工序、将刀具、夹具赋到对应位置
                                string gsql = string.Format(@"select  (select top 1 (select top 1 StoreId from [10.2.50.27].myoa.[dbo].T_Crib_Cell b where  a.CellId=b.ID) lb from  [10.2.50.27].myoa.[dbo].T_Crib_Tool a where toolcode like concat('%',ToolCodes,'%') )lb ,* from ( select  case when PATINDEX('%（%' , ToolCode) > 0 then replace(SUBSTRING(ToolCode ,PATINDEX('%（%' , ToolCode)+1,30),'）','') else ToolCode end as ToolCodes ,* from 
                           [10.2.50.27].myoa.[dbo].T_Me_ProcessingDataDetail where MeToolId ='{0}' ) g
                           where  ToolCodes <>'' and ToolCodes <>'N/A'", dt.Rows[i]["id"].ToString());
                                DataTable 具 = DataFactory.Database().FindTableBySql(gsql);
                                sb.Append("</tr>");
                                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["MeNum"].ToString() + "</td>");
                                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["sb"].ToString() + "</td>");

                                string 夹具 = "";
                                string 刀具 = "";
                                for (int t = 0; t < 具.Rows.Count; t++)
                                {
                                    if (具.Rows[t]["tooltype"].ToString() == "2" || 具.Rows[t]["lb"].ToString() == "2")
                                    {

                                        if (具.Rows[t]["toolcodes"].ToString() != "" && 具.Rows[t]["toolcodes"].ToString() != "N/A")
                                        {
                                            夹具 += 具.Rows[t]["toolcode"].ToString() + "、";

                                            DataFactory.Database().FindTableBySql(string.Format(@" insert into  HS_系统子表 values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')", Guid.NewGuid().ToString(), KeyValue, 具.Rows[t]["toolcodes"].ToString().Replace("OP10(", "").Replace("OP30(", "").Replace("OP20(", "").Replace("OP40(", "").Replace("OP50(", "").Replace("OP05(", "").Trim(), "", "2", DateTime.Now.ToString(), dt.Rows[i]["MeNum"].ToString(), dt.Rows[i]["sb"].ToString()));
                                        }
                                    }
                                    else if (具.Rows[t]["tooltype"].ToString() == "3" || 具.Rows[t]["lb"].ToString() == "3")
                                    {
                                        if (具.Rows[t]["toolcodes"].ToString() != "" && 具.Rows[t]["toolcodes"].ToString() != "N/A")
                                        {
                                            刀具 += 具.Rows[t]["toolcode"].ToString() + "、";
                                            DataFactory.Database().FindTableBySql(string.Format(@" insert into  HS_系统子表 values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')", Guid.NewGuid().ToString(), KeyValue, 具.Rows[t]["toolcodes"].ToString().Replace("OP10(", "").Replace("OP30(", "").Replace("OP20(", "").Replace("OP40(", "").Replace("OP50(", "").Replace("OP05(", "").Trim(), "", "3", DateTime.Now.ToString(), dt.Rows[i]["MeNum"].ToString(), dt.Rows[i]["sb"].ToString()));
                                        }
                                    }
                                    else
                                    {
                                        if (具.Rows[t]["toolcodes"].ToString() != "" && 具.Rows[t]["toolcodes"].ToString() != "N/A")
                                        {
                                            夹具 += 具.Rows[t]["toolcode"].ToString() + "、";
                                            DataFactory.Database().FindTableBySql(string.Format(@" insert into  HS_系统子表 values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')", Guid.NewGuid().ToString(), KeyValue, 具.Rows[t]["toolcodes"].ToString().Replace("OP10(", "").Replace("OP30(", "").Replace("OP20(", "").Replace("OP40(", "").Replace("OP50(", "").Replace("OP05(", "").Trim(), "", "2", DateTime.Now.ToString(), dt.Rows[i]["MeNum"].ToString(), dt.Rows[i]["sb"].ToString()));
                                        }
                                    }

                                }
                                sb.Append("<td style='" + tdStyle + "'>" + 夹具 + "</td>");
                                sb.Append("<td style='" + tdStyle + "'>" + 刀具 + "</td>");

                                if (i == 0)
                                {
                                    string QAsql = string.Format(@"  SELECT distinct jcgjmc FROM [10.2.50.27].MYOA.dbo.GCYW_TZCS where 1=1  and  partcode='{0}'", entity.itemnum);
                                    DataTable 检具dt = DataFactory.Database().FindTableBySql(QAsql);
                                    string 检具 = "";
                                    if (检具dt.Rows.Count > 0)
                                    {
                                        for (int s = 0; s < 检具dt.Rows.Count; s++)
                                        {
                                            检具 += 检具dt.Rows[s]["jcgjmc"].ToString() + "、";
                                            DataFactory.Database().FindTableBySql(string.Format(@" insert into  HS_系统子表 values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')", Guid.NewGuid().ToString(), KeyValue, 检具dt.Rows[s]["jcgjmc"].ToString().Trim(), "", "4", DateTime.Now.ToString(), "0", dt.Rows[i]["sb"].ToString()));
                                        }
                                    }

                                    string tsql = string.Format(@"select * from PMC_开灯确认表 where id='{0}'", KeyValue);
                                    DataTable yftd = DataFactory.Database().FindTableBySql(tsql);
                                    if (yftd.Rows.Count == 0)
                                    {
                                        DataFactory.Database().FindTableBySql(string.Format(@" insert into PMC_开灯确认表 values('{0}','{1}','{2}','{3}','{4}','{5}')", KeyValue, "0", "0", "0", "0", DateTime.Now.ToString()));
                                    }
                                    sb.Append("<td style='" + tdStyle + "' rowspan='" + dt.Rows.Count + "'>" + 检具 + "</td>");
                                    sb.Append("<td style='" + tdStyle + "' rowspan='" + dt.Rows.Count + "'><a href='http://localhost:8083/PMC/PMC_ProductionGreenLight/SubmISDbind?KeyValue=" + KeyValue + "&type=" + "1" + "'>PMC确认</a></td>");

                                }

                                sb.Append("</tr>");
                            }
                            DataFactory.Database().FindTableBySql(string.Format(@" insert into  HS_系统子表 values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')", Guid.NewGuid().ToString(), KeyValue, jhs, "", "8", DateTime.Now.ToString(), "", ""));



                            sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
                            sb.Append("<th style='" + thStyle + "'>PR#</th>");
                            sb.Append("<th style='" + thStyle + "'>物料编号</th>");
                            sb.Append("<th style='" + thStyle + "'>采购内容</th>");
                            sb.Append("<th style='" + thStyle + "'>PR状态</th>");
                            sb.Append("<th style='" + thStyle + "'></th>");
                            sb.Append("<th style='" + thStyle + "' >PMC操作</th>");
                            sb.Append("</tr>");

                            //查询是否有PR 

                            string prsql = string.Format(@"select * from PR_ApplyItem where ParentID=(select ID from PR_ApplyMaster where PRNumber='{0}')", entity.PR);
                            DataTable prdt = DataFactory.Database().FindTableBySql(prsql);
                            if (prdt.Rows.Count > 0)
                            {
                                for (int i = 0; i < prdt.Rows.Count; i++)
                                {
                                    sb.Append("<tr>");
                                    sb.Append("<td style='" + tdStyle + "'>" + entity.PR + "</td>");
                                    sb.Append("<td style='" + tdStyle + "'>" + prdt.Rows[i]["PartNum"].ToString() + "</td>");
                                    sb.Append("<td style='" + tdStyle + "'>" + prdt.Rows[i]["PartDesc"].ToString() + "</td>");
                                    sb.Append("<td style='" + tdStyle + "'></td>");
                                    string przt = string.Format(@"select * from Base_PRZT where prh='{0}' and jylr='{1}'", entity.PR, prdt.Rows[i]["PartDesc"].ToString());
                                    DataTable ztdt = DataFactory.Database().FindTableBySql(przt);
                                    sb.Append("<td style='" + tdStyle + "'></td>");
                                    if (i == 0)
                                    {
                                        sb.Append("<td style='" + tdStyle + "' rowspan='" + prdt.Rows.Count + "'><a href='http://localhost:8083/PMC/PMC_ProductionGreenLight/SubmISDbind?KeyValue=" + KeyValue + "&type=" + "3" + "'>PMC确认</a></td>");

                                    }
                                    sb.Append("</tr>");
                                }
                            }
                            else
                            {
                                sb.Append("<tr>");
                                sb.Append("<td style='" + tdStyle + "'>暂无PR</td>");
                                sb.Append("<td style='" + tdStyle + "'>暂无PR</td>");
                                sb.Append("<td style='" + tdStyle + "'>暂无PR</td>");
                                sb.Append("<td style='" + tdStyle + "'>暂无PR</td>");
                                sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                                sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                                // sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                                //di1.Add(new int[] { 17, 1 }, "暂无PR");
                                //di1.Add(new int[] { 17, 2 }, "暂无PR");
                                //di1.Add(new int[] { 17, 3 }, "暂无PR");
                            }

                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Liufu.Pan@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Kyle.sun@herm-archer.com" }, null, attement,
                   "生产开灯最终检查（" + DateTime.Now.ToString("yyyyMMdd") + "）", "Hi,Team<br/>产品件码：" + entity.itemnum + "<br/>销售单号：" + entity.salesord + "<br/>工单号：" + entity.salenum + sb.ToString());

                        }
                        else
                        {
                            return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：未能找到工艺加工数据信息!" }.ToString());
                        }
                    }
                }
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                switch (entity.Prioritylevel)
                {
                    case "1":
                        entity.TimeDS = "15";
                        break;
                    case "2":
                        entity.TimeDS = "45";
                        break;
                    case "3":
                        entity.TimeDS = "60";
                        break;
                    case "4":
                        entity.TimeDS = "120";
                        break;
                    case "5":
                        entity.TimeDS = "240";
                        break;
                    case "6":
                        entity.TimeDS = "480";
                        break;
                    case "7":
                        entity.TimeDS = "480";
                        break;
                    case "8":
                        entity.TimeDS = "480";
                        break;
                    case "9":
                        entity.TimeDS = "480";
                        break;
                    default:
                        break;
                }
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    PMC_ProductionGreenLight Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    PMC_ProState pc = DataFactory.Database().FindEntityByWhere<PMC_ProState>(" and Sid='" + KeyValue + "'");
                    PMC_ProState prost = new PMC_ProState();
                    //if (entity.qadpmc == 1)
                    //{
                    //    OA.Controllers.SalerController.DataSynWebService("WorkOrder");
                    //    Thread.Sleep(10000);
                    //    string sqlts = string.Format(@"select * from [10.2.50.27].QADProd.dbo.WorkOrdMaster where WorkOrd='{0}'", entity.salenum);
                    //    DataTable dtt = DataFactory.Database().FindTableBySql(sqlts);
                    //    if (dtt.Rows.Count == 0)
                    //    {
                    //        return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：QAD/PMC生成WO暂未同意,请联系财务!" }.ToString());
                    //    }
                    //}
                    if (pc.id == "" || pc.id == null)
                    {

                        //prost.id = Guid.NewGuid().ToString();
                        //prost.Sid = KeyValue;
                        //prost = InitSubmit(prost);
                        //DataFactory.Database().Insert(prost);
                    }
                    else
                    {
                        List<string> li = new List<string>();
                        li.Add("qdkd");
                        li.Add("qadpmc");
                        li.Add("kjrpc");
                        SetSubmitForm(entity, Oldentity, pc, KeyValue, li);
                        string sqssl = string.Format("delete from PMC_ProState where sid='{0}'", KeyValue);
                        DataFactory.Database().FindTableBySql(sqssl);
                        DataFactory.Database().Insert(pc);
                    }
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {

                    entity.Create();
                    entity.id = Guid.NewGuid().ToString();
                    entity.pc = 0;
                    IsOk = repositoryfactory.Repository().Insert(entity);
                    this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage
                {
                    Success = false,
                    Code = "-1",
                    Message = "操作失败：" + ex.Message
                }.ToString());
            }
        }

        public ActionResult SubmISDbind(string KeyValue, string type)
        {
            if (type == "1")
            {
                MFGQR(KeyValue);
                DataFactory.Database().FindTableBySql(string.Format(@" update  PMC_开灯确认表 set A1='2' where id='{0}' ", KeyValue));
            }
            if (type == "2")
            {
                DataFactory.Database().FindTableBySql(string.Format(@" update  PMC_开灯确认表 set A2='2' where id='{0}' ", KeyValue));
            }
            if (type == "3")
            {
                DataFactory.Database().FindTableBySql(string.Format(@" update  PMC_开灯确认表 set A3='2' where id='{0}' ", KeyValue));
            }
            if (type == "4")
            {
                DataFactory.Database().FindTableBySql(string.Format(@" update  PMC_开灯确认表 set A4='2' where id='{0}' ", KeyValue));
            }
            return Content("确认成功！");
        }
        public ActionResult SubmitFormQA(PMC_ProductionGreenLight entity, string KeyValue)
        {
            try
            {
                if (entity.gng == 1)
                {
                    string sks = string.Format(@"select *,(case when 实测1<=最大值 and 实测2<=最大值 and 实测3<=最大值 and 实测4<=最大值 and 实测5<=最大值 and 实测1>=最小值  and 实测2>=最小值  and 实测3>=最小值  and 实测4>=最小值  and 实测5>=最小值 then 'P' else 'F' end ) stae from (
 SELECT ccbh , qznr+''+jcnr+''+hznr as jcnr ,max as 最大值, min as 最小值,jcgjmc 检测工具名称,jcgj 检测工具,''ssd, sc1 实测1, sc2 实测2,sc3 实测3,sc4 实测4,sc5 实测5  FROM [10.2.50.27].MYOA.dbo.GCYW_TZCS where 1=1  and  partcode='{0}' ) t  where 检测工具 is null order by ccbh", entity.itemnum);
                    DataTable sdt = DataFactory.Database().FindTableBySql(sks);

                    if (sdt.Rows.Count > 0)
                    {
                        try
                        {
                            var filePath = @"E:\尺寸清单存档";
                            DataAccessManager damExcel = DataAccessFactory.Create(DBType.DBExcel, filePath);

                            DirectoryInfo folder = new DirectoryInfo(filePath);
                            string isname = "";

                            if (Directory.Exists(filePath))//如果不存在
                            {
                                //有文件的话查找Pdf的文件
                                foreach (FileInfo file in folder.GetFiles("*.xls"))
                                {
                                    if (file.Name.Contains(entity.itemnum))
                                    {
                                        isname = file.Name;
                                    }
                                }
                                if (isname == "")
                                {
                                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "bing.xie@herm-archer.com"}, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（2.3）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（2.3）<br/>检测软件在\\10.2.50.69\\档案公共盘\\DE\\尺寸清单存档。无法找到该件码的尺寸检测清单。请速去处理!!<br/>");
                                    return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（2.3）" }.ToString());
                                }

                            }
                        }
                        catch (Exception )
                        {
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "bing.xie@herm-archer.com", "gary.wu@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "Liufu.Pan@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, entity.salesord + ":事项顺序（2.3）【开灯–紧急】", "HI Team,请查看<br/>件码为：" + entity.itemnum + "事项号（2.3）<br/>检测软件在\\10.2.50.69\\档案公共盘\\DE\\尺寸清单存档。未找到该文件。请速去处理!!<br/>");
                            return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功!：当前灯停在事项号（2.3）" }.ToString());
                        }

                        string max = "";
                        for (int i = 0; i < sdt.Rows.Count; i++)
                        {
                            max += sdt.Rows[i]["ccbh"].ToString() + "、";
                        }
                        PMC_ProState pc = DataFactory.Database().FindEntityByWhere<PMC_ProState>(" and Sid='" + KeyValue + "'");
                        if (pc.gng == "已同意")
                        {

                        }
                        else
                        {
                            return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：请将编号为:" + max + "检测工具编辑完成!" }.ToString());
                        }

                    }
                    string skss = string.Format(@"select *,(case when 实测1<=最大值 and 实测2<=最大值 and 实测3<=最大值 and 实测4<=最大值 and 实测5<=最大值 and 实测1>=最小值  and 实测2>=最小值  and 实测3>=最小值  and 实测4>=最小值  and 实测5>=最小值 then 'P' else 'F' end ) stae from (
 SELECT ccbh , qznr+''+jcnr+''+hznr as jcnr ,max as 最大值, min as 最小值,jcgjmc 检测工具名称,jcgj 检测工具,''ssd, sc1 实测1, sc2 实测2,sc3 实测3,sc4 实测4,sc5 实测5  FROM [10.2.50.27].MYOA.dbo.GCYW_TZCS where 1=1  and  partcode='{0}' ) t  order by ccbh", entity.itemnum);
                    DataTable ssdt = DataFactory.Database().FindTableBySql(skss);
                    if (ssdt.Rows.Count == 0)
                    {
                        PMC_ProState pc = DataFactory.Database().FindEntityByWhere<PMC_ProState>(" and Sid='" + KeyValue + "'");
                        if (pc.gng == "已同意")
                        {

                        }
                        else
                        {
                            return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：该件码无任何数据!" }.ToString());
                        }

                    }
                }
                if (entity.gngg == 1)
                {
                    List<string> msd = new List<string>();
                    //递归查询、有返回true
                    bool isok = ADcDGBind(entity.itemnum, "", 0, entity.id, out msd, "");
                    if (isok == false)
                    {
                        return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：缺少工艺文件!" }.ToString());
                    }
                }
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {

                    PMC_ProductionGreenLight Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    PMC_ProState pc = DataFactory.Database().FindEntityByWhere<PMC_ProState>(" and Sid='" + KeyValue + "'");
                    PMC_ProState prost = new PMC_ProState();
                    if (pc.id == "" || pc.id == null)
                    {
                        //prost.id = Guid.NewGuid().ToString();
                        //prost.Sid = KeyValue;
                        //prost = InitSubmit(prost);
                        //DataFactory.Database().Insert(prost);
                    }
                    else
                    {
                        List<string> li = new List<string>();
                        li.Add("gngs");
                        li.Add("gngg");
                        li.Add("gng");

                        SetSubmitForm(entity, Oldentity, pc, KeyValue, li);
                        string sqssl = string.Format("delete from PMC_ProState where sid='{0}'", KeyValue);
                        DataFactory.Database().FindTableBySql(sqssl);
                        DataFactory.Database().Insert(pc);
                    }
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    entity.id = Guid.NewGuid().ToString();
                    entity.pc = 0;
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
        public ActionResult SubmitFormSales(PMC_ProductionGreenLight entity, string KeyValue)
        {
            SHowtime();
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {

                    PMC_ProductionGreenLight Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    PMC_ProState pc = DataFactory.Database().FindEntityByWhere<PMC_ProState>(" and Sid='" + KeyValue + "'");
                    PMC_ProState prost = new PMC_ProState();
                    if (entity.xdd == 1)
                    {
                        string ssql = string.Format(@"select a.* from [10.2.50.27].MYOA.[dbo].T_SaleOrderForm a
                                     left join [10.2.50.27].MYOA.[dbo].T_SaleOrderDetail b on a.ID=b.FormId  where OrderNo='{0}' and HAT_Code='{1}'", entity.salesord, entity.itemnum);
                        DataTable ddt = DataFactory.Database().FindTableBySql(ssql);
                        if (ddt.Rows.Count == 0)
                        {
                            return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：下订单暂未同意,请联系财务!" }.ToString());
                        }
                    }
                    if (entity.salesord.Contains("99-"))
                    {
                        return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：请更新销售单号！" }.ToString());
                    }



                    if (pc.id == "" || pc.id == null)
                    {

                        //prost.id = Guid.NewGuid().ToString();
                        //prost.Sid = KeyValue;
                        //prost = InitSubmit(prost);
                        //DataFactory.Database().Insert(prost);
                    }
                    else
                    {
                        List<string> li = new List<string>();
                        li.Add("xdd");
                        SetSubmitForm(entity, Oldentity, pc, KeyValue, li);
                        string sqssl = string.Format("delete from PMC_ProState where sid='{0}'", KeyValue);
                        DataFactory.Database().FindTableBySql(sqssl);
                        DataFactory.Database().Insert(pc);
                    }
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    entity.id = Guid.NewGuid().ToString();
                    entity.pc = 0;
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
        public ActionResult SubmitFormPUR(PMC_ProductionGreenLight entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    PMC_ProductionGreenLight Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    PMC_ProState pc = DataFactory.Database().FindEntityByWhere<PMC_ProState>(" and Sid='" + KeyValue + "'");
                    PMC_ProState prost = new PMC_ProState();
                    if (pc.id == "" || pc.id == null)
                    {
                        //prost.id = Guid.NewGuid().ToString();
                        //prost.Sid = KeyValue;
                        //prost = InitSubmit(prost);
                        //DataFactory.Database().Insert(prost);
                    }
                    else
                    {
                        List<string> li = new List<string>();
                        li.Add("materials");
                        if (entity.Ordertype != "量")
                        {
                            SetSubmitForm(entity, Oldentity, pc, KeyValue, li);
                        }
                        
                        string sqssl = string.Format("delete from PMC_ProState where sid='{0}'", KeyValue);
                        DataFactory.Database().FindTableBySql(sqssl);
                        DataFactory.Database().Insert(pc);
                    }
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    entity.id = Guid.NewGuid().ToString();
                    entity.pc = 0;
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


        #region 页面视图
        [ManagerPermission(PermissionMode.PassLogin)]
        public ActionResult SIndex()
        {
            return View();
        }

        public ActionResult BDIndex()
        {
            return View();
        }
        /// <summary>
        /// 表单视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult FormME()
        {
            return View();
        }
        /// <summary>
        /// 表单视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult FormQA()
        {
            return View();
        }
        /// <summary>
        /// 表单视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult FormDE()
        {
            return View();
        }
        #endregion

        public ActionResult DataBind(string keywords)
        {
            if (keywords == "")
            {
                return Content(new JsonMessage { Success = true, Code = "1", Message = "请输入加工号！" }.ToString());
            }

            int num = 0;
            string name = "";
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"	 		 select SaleJob,a.ItemNum,a.op ,Descr,a.WorkOrd from [10.2.50.27].QADProd.[dbo].[WorkOrdRouting] a
		 INNER JOIN [10.2.50.27].QADProd.[dbo].[WorkOrdMaster] b  ON a.WorkOrd=b.WorkOrd AND a.Domain=b.Domain WHERE 1=1  AND a.WorkOrd = '{0}'", keywords);
            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
            StringBuilder sbb = new StringBuilder();
            sbb.AppendFormat(@"select * from PMC_ProductionGreenLight where SaleNum='{0}'", keywords);
            DataTable rows = DataFactory.Database().FindTableBySql(sbb.ToString());
            string Nale = "";
            if (rows.Rows.Count > 0)
            {
                Nale = rows.Rows[0]["SaleNum"].ToString();
            }

            if (dt.Rows.Count == 0)
            {
                return Content(new JsonMessage { Success = true, Code = "1", Message = "加工号不存在！" }.ToString());
            }
            if (Nale != dt.Rows[0]["WorkOrd"].ToString())
            {
                DateTime time = DateTime.Now;
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        StringBuilder ssb = new StringBuilder();
                        if (Convert.ToInt32(dt.Rows[i]["op"].ToString()) < 10)
                        {
                            name = "0" + dt.Rows[i]["op"].ToString();
                        }
                        else
                        {
                            name = dt.Rows[i]["op"].ToString();
                        }
                        num = num + 1;
                        ssb.AppendFormat(@"	 insert into PMC_ProductionGreenLight(id,salesord,itemnum,process,processdesc,createdate,SaleNum,staff,materials,equipment,tooling,fixture,sop,pfmea,gng,environment,safety,drawing,procedures,gngs,kzjh,ddjqad,gyfb,mbom,jmqad)  values(newid(),'{0}','{1}','{2}','{3}','{4}','{5}',0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0)", dt.Rows[i]["SaleJob"].ToString(), dt.Rows[i]["ItemNum"].ToString(), "OP" + name, dt.Rows[i]["Descr"].ToString(), time, dt.Rows[i]["workord"].ToString());
                        DataFactory.Database().ExecuteBySql(ssb);
                    }
                    return Content(new JsonMessage { Success = true, Code = "1", Message = "同步成功" + num + "条数据!" }.ToString());
                }
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = "同步数据以存在！" }.ToString());

        }
        public ActionResult Deletesu(string list)
        {
            try
            {
                var Message = "删除失败。";
                int IsOk = 0;
                //直接删除
                if (!string.IsNullOrEmpty(list))
                {
                    string[] array = list.Split(',');
                    StringBuilder sql = new StringBuilder();
                    for (int i = 0; i < array.Length; i++)
                    {
                        sql.AppendFormat("Delete from PMC_ProductionGreenLight where id='{0}'", array[i]);
                        DataFactory.Database().FindTableBySql(sql.ToString());
                        Message = "删除成功。";
                    }

                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult HtmlShow()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"
update PMC_ProductionGreenLight set Prioritylevel=0 where Prioritylevel='&nbsp;'
select id
,Ordertype,Prioritylevel,PR,khjq,jlsl,clpr,tsjs,salesord,custemname,itemnum,yjtime,process,SaleNum,staffremark,materialsremark,equipmentremark,pfmearemark,gngremark,environmentremark,safetyremark,drawingremark
,proceduresremark,ddjqadremark,gyfbremark,mbomremark,jmqadremark,xddremark,qdkdremark,qadpmcremark,kjrpcremark,gnggremark,qdk,sta,mat,equ,pfm,gg,env,ggn,
saf,dra,pro,ddj,gyf,mbo,jmq,xxd,qadc,staff,materials,equipment,pfmea,gng,gngg,environment,safety,drawing,procedures,ddjqad,gyfb,mbom,jmqad,xdd,qdkd,qadpmc,kjrpc,pcft,zhs from (	select  id,ordertype,prioritylevel,salesord,custemname,itemnum,yjtime,process,SaleNum,staffremark,materialsremark,equipmentremark,pfmearemark,
	gngremark,environmentremark,safetyremark,drawingremark,proceduresremark,ddjqadremark,gyfbremark,mbomremark,jmqadremark,xddremark,qdkdremark,qadpmcremark,gnggremark,kjrpcremark,PR,khjq,jlsl,clpr,tsjs,
(SELECT isnull( DATEDIFF( Minute,isnull( qdkdtime,null),isnull(equipmentendtime,GETDATE()))/60,0)) as zhs,
	(SELECT isnull( DATEDIFF( Minute,isnull( qdkdtime,null),isnull(qdkdendtime,GETDATE()))/60,0)) as qdk,
	 (SELECT isnull( DATEDIFF( Minute,isnull( stafftime,null),isnull( staffendtime,GETDATE()))/60,0)) as sta,
	  (SELECT isnull( DATEDIFF( Minute,isnull( materialstime,null),isnull( materialsendtime,GETDATE()))/60,0)) as mat,
	  (SELECT isnull( DATEDIFF( Minute,isnull( equipmenttime,null),isnull( equipmentendtime,GETDATE()))/60,0)) as equ,
	  (SELECT isnull( DATEDIFF( Minute,isnull( pfmeatime,null),isnull( pfmeaendtime,GETDATE()))/60,0)) as pfm,
	(SELECT isnull( DATEDIFF( Minute,isnull( gngtime,null),isnull( gngendtime,GETDATE()))/60,0)) as gg,
	(SELECT isnull( DATEDIFF( Minute,isnull( gnggtime,null),isnull( gnggendtime,GETDATE()))/60,0)) as ggn,
	    (SELECT isnull( DATEDIFF( Minute,isnull( environmenttime,null),isnull( environmenttime,GETDATE()))/60,0)) as env,
	    (SELECT isnull( DATEDIFF( Minute,isnull( safetytime,null),isnull( safetyendtime,GETDATE()))/60,0)) as saf,
	    (SELECT isnull( DATEDIFF( Minute,isnull( drawingtime,null),isnull( drawingendtime,GETDATE()))/60,0)) as dra,
	    (SELECT isnull( DATEDIFF( Minute,isnull( procedurestime,null),isnull( proceduresendtime,GETDATE()))/60,0)) as pro,
	    (SELECT isnull( DATEDIFF( Minute,isnull( ddjqadtime,null),isnull(ddjqadendtime,GETDATE()))/60,0)) as ddj,
		(SELECT isnull( DATEDIFF( Minute,isnull( gyfbtime,null),isnull(gyfbendtime,GETDATE()))/60,0)) as gyf,
		(SELECT isnull( DATEDIFF( Minute,isnull( mbomtime,null),isnull(mbomendtime,GETDATE()))/60,0)) as mbo,
		(SELECT isnull( DATEDIFF( Minute,isnull( jmqadtime,null),isnull(jmqadendtime,GETDATE()))/60,0)) as jmq,
		(SELECT isnull( DATEDIFF( Minute,isnull( xddtime,null),isnull(xddendtime,GETDATE()))/60,0)) as xxd,
		(SELECT isnull( DATEDIFF( Minute,isnull( qadpmctime,null),isnull(qadpmcendtime,GETDATE()))/60,0)) as qadc,
		(SELECT isnull( DATEDIFF( Minute,isnull( kjrpctime,null),isnull(kjrpcendtime,GETDATE()))/60,0)) as kjrpcc,

		case when (select staffALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
  	 case    when staff=1 and (select staff from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when staff=1 and (select staff from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when staff=0  then 0  --红
		  when staff=1 and (select staff from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end  END as staff,
		  case when (select materialsALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
		  case    when materials=1 and (select materials from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when materials=1 and (select materials from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when materials=0  then 0  --红
		  when materials=1 and (select materials from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as materials,
		  case when (select equipmentALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
 	  case    when equipment=1 and (select equipment from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when equipment=1 and (select equipment from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when equipment=0  then 0  --红
		  when equipment=1 and (select equipment from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as equipment,
		  case when (select pfmeaALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
       case    when pfmea=1 and (select pfmea from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when pfmea=1 and (select pfmea from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when pfmea=0  then 0  --红
		  when pfmea=1 and (select pfmea from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as pfmea,
		  case when (select gngALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
      case    when gng=1 and (select gng from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when gng=1 and (select gng from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when gng=0  then 0  --红
		  when gng=1 and (select gng from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as gng,
		  case when (select gnggALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
		        case    when gngg=1 and (select gngg from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when gngg=1 and (select gngg from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when gngg=0  then 0  --红
		  when gngg=1 and (select gngg from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as gngg,
		  case when (select environmentALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
 case    when environment=1 and (select environment from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when environment=1 and (select environment from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when environment=0  then 0  --红
		  when environment=1 and (select environment from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as environment,	
		  case when (select safetyALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
      case    when safety=1 and (select safety from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when safety=1 and (select safety from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when safety=0  then 0  --红
		  when safety=1 and (select safety from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as safety,
		  case when (select drawingALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
         case    when drawing=1 and (select drawing from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when drawing=1 and (select drawing from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when drawing=0  then 0  --红
		  when drawing=1 and (select drawing from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as drawing,
		  case when (select proceduresALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
		       case    when procedures=1 and (select procedures from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when procedures=1 and (select procedures from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when procedures=0  then 0  --红
		  when procedures=1 and (select procedures from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as procedures,
		  case when (select ddjqadALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
 case    when ddjqad=1 and (select ddjqad from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when ddjqad=1 and (select ddjqad from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when ddjqad=0  then 0  --红
		  when ddjqad=1 and (select ddjqad from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as ddjqad,
		  case when (select gyfbALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
		  case    when gyfb=1 and (select gyfb from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when gyfb=1 and (select gyfb from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when gyfb=0  then 0  --红
		  when gyfb=1 and (select gyfb from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as gyfb,
		  case when (select mbomALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
 case    when mbom=1 and (select mbom from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when mbom=1 and (select mbom from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when mbom=0  then 0  --红
		  when mbom=1 and (select mbom from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as mbom,
		  case when (select jmqadALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
case    when jmqad=1 and (select jmqad from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when jmqad=1 and (select jmqad from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when jmqad=0  then 0  --红
		  when jmqad=1 and (select jmqad from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as jmqad,
		  case when (select xddALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
case    when xdd=1 and (select xdd from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when xdd=1 and (select xdd from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when xdd=0  then 0  --红
		  when xdd=1 and (select xdd from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as xdd,
		  case when (select qdkdALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
case    when qdkd=1 and (select qdkd from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when qdkd=1 and (select qdkd from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when qdkd=0  then 0  --红
		  when qdkd=1 and (select qdkd from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as qdkd,
		  case when (select qadpmcALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
case    when qadpmc=1 and (select qadpmc from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when qadpmc=1 and (select qadpmc from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when qadpmc=0  then 0  --红
		  when qadpmc=1 and (select qadpmc from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as qadpmc,
  case when (select kjrpcALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
case    when kjrpc=1 and (select kjrpc from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when kjrpc=1 and (select kjrpc from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when kjrpc=0  then 0  --红
		  when kjrpc=1 and (select kjrpc from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as kjrpc,
case when  ( select tc.id from PMC_ProductionGreenLight tc
inner join PMC_ProState cf on tc.id=cf.Sid
where tc.staff=1 and tc.materials=1  and tc.equipment=1  and tc.pfmea =1  and tc.gng=1     and tc.environment=1   and tc.safety=1   and tc.drawing=1
and tc.procedures=1  and tc.ddjqad=1  and tc.gyfb=1 and tc.mbom=1 and tc.jmqad=1 and tc.qdkd=1 and  tc.xdd=1 and tc.qadpmc=1 and tc.kjrpc=1 and tc.gngg=1
 and cf.staff='已同意' and cf.materials='已同意'  and cf.equipment='已同意'    and cf.pfmea ='已同意'  and cf.gng='已同意'     and cf.environment='已同意'   and cf.safety='已同意'   and cf.drawing='已同意'
and cf.procedures='已同意'  and cf.ddjqad='已同意'  and cf.gyfb='已同意' and cf.mbom='已同意' and cf.jmqad='已同意' and cf.xdd='已同意' and cf.qdkd='已同意' and cf.qadpmc='已同意' and cf.kjrpc='已同意' and cf.gngg='已同意' and tc.id=b.id
  )!='' then 1 else 0 end as pcft
	  from [dbo].[PMC_ProductionGreenLight] b where 1=1 and state <> '1' ) ht where pcft=0  order by CONVERT(int, Prioritylevel) asc
");
            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[i]["khjq"].ToString() != "" && dt.Rows[i]["khjq"].ToString() != "&nbsp;")
                {
                    dt.Rows[i]["khjq"] = Convert.ToDateTime(dt.Rows[i]["khjq"]).ToString("yy/MM/dd");
                }
                if (dt.Rows[i]["yjtime"].ToString() != "" && dt.Rows[i]["yjtime"].ToString() != "&nbsp;")
                {
                    dt.Rows[i]["yjtime"] = Convert.ToDateTime(dt.Rows[i]["yjtime"]).ToString("yy/MM/dd");
                }
            }
            StringBuilder ssb = new StringBuilder();
            string thStyle = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #dedede;
                        width:1%;'";
            string thStyles = @"style=' border-width: 1px;
                             padding: -3px;
 font-size:10px;
                        border-style: solid;
                        border-color: #666666;
                        background-color:yellow;
                        width:2%;'";
            string thStyleTo = @"style=' border-width: 1px;
                        padding: -3px;
                       font-size:10px;
                        border-style: solid;
                        border-color: #666666;
                        background-color:yellow;
                        width:1%;'";
            string gridtableStyle = @"style=' font-family: verdana,arial,sans-serif;
    padding: 4px;
                          font-size:11px;
                          color:#333333;
                          border-width: 1px;
                          border-color: #666666;
                          border-collapse: collapse;'";
            string tdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;'";
            ssb.AppendFormat(@"<table {1} ><tr align='center'>
     <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td {2}>开灯顺序</td>
        <td {2}>0</td>
        <td {2}>1</td>
        <td colspan='3' {2}>2</td>
        <td colspan='2' {2}>3</td>
        <td  {2}>4</td>
        <td colspan='2' {2}>5</td>
        <td {2}>6</td>
        <td {2}>7</td>
        <td {2}>8</td>
        <td colspan='4' {2}>9</td>
    <td {2}>10</td>
<td {2}></td>
    </tr>
    <tr align='center'>
        <td></td>
      <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
         <td></td>
        <td {2}>事项顺序</td>
        <td {2}>0</td>
        <td {2}>1.1</td>
        <td {2}>2.1</td>
        <td {2}>2.2</td>
        <td {2}>2.3</td>
        <td {2}>3.1</td>
        <td {2}>3.2</td>
        <td {2}>4.1</td>
        <td {2}>5.1</td>
        <td {2}>5.2</td>
        <td {2}>6.1</td>
        <td {2}>7.1</td>
        <td {2}>8.1</td>
        <td {2}>9.1</td>
        <td {2}>9.2</td>
        <td {2}>9.3</td>
        <td {2}>9.4</td>
        <td {2}>10.1</td>
<td {2}></td>
    </tr>
    <tr align='center'>
        <td></td>
        <td></td>
      <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
         <td></td>
        <td {2}>前置顺序</td>
        <td {2}></td>
        <td {2}>0</td>
        <td {2}>1.1</td>
        <td {2}>1.1</td>
        <td {2}>1.1</td>
        <td {2}>2.1</td>
        <td {2}>2.1,2.2</td>
        <td {2}>3.2</td>
        <td {2}>4.1</td>
        <td {2}>3.2</td>
        <td {2}>5.2</td>
        <td {2}>6.1</td>
        <td {2}>7.1</td>
        <td {2}>8.1</td>
        <td {2}>8.1</td>
        <td {2}>8.1</td>
        <td {2}>8.1</td>
        <td {2}>ALL</td>
<td {2}></td>
    </tr>
    <tr align='center'>
 <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
         <td></td>
        <td {3}>责任部</td>
        <td {3}>PMC</td>
        <td {3}>PE </td>
        <td {3}>ME</td>
        <td {3}>ME</td>
        <td {3}>QA</td>
        <td {3}>PE</td>
        <td {3}>PE</td>
        <td {3}>QA</td>
        <td {3}>PUR</td>
        <td {3}>ME</td>
        <td {3}>Sales</td>
        <td {3}>FIN</td>
        <td {3}>PMC</td>
        <td {3}>MFG</td>
        <td {3}>MFG</td>
        <td {3}>MFG</td>
        <td {3}>MFG</td>
        <td {3}>PMC</td> 
<td {2}></td>
</tr>
    <tr align='center'>
 <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td {3}>批准部</td>
        <td {3}><span style='color:red'>Sales</span></td>
        <td {3}><span style='color:red'>QA</span></td>
        <td {3}><span style='color:red'>QA</span></td>
        <td {3}><span style='color:red'>PE</span></td>
        <td {3}><span style='color:red'>MFG</span></td>
        <td {3}><span style='color:red'>ME</span></td>
        <td {3}><span style='color:red'>MFG</span></td>
        <td {3}><span style='color:red'>MTL</span></td>
        <td {3}><span style='color:red'>MTL</span></td>
        <td {3}><span style='color:red'>FIN</span></td>
        <td {3}><span style='color:red'>FIN</span></td>
        <td {3}><span style='color:red'>PMC</span></td>                          
        <td {3}><span style='color:red'>FIN</span></td>
        <td {3}><span style='color:red'>PMC</span></td>
        <td {3}><span style='color:red'>6S</span></td>
        <td {3}><span style='color:red'>6S</span></td>
        <td {3}><span style='color:red'>FAC</span></td>
        <td {3}>MFG</td>
        <td {3}></td>
</tr>
    <tr align='center'>
        <td {0}>销售单号</td>
        <td {0}>客户名称</td>
        <td {0}>件码</td>
<td {0}>客户交期</td>
        <td {0}>交量</td>
        <td {0}>加工号</td>
        <td {0}>类型</td>    
        <td {0}>级别</td>
        <td {0}>预计开灯结束时间</td>
        <td {0}>调试件数</td>
        <td {0}>启动开灯</td>
        <td {0}>发布图纸、EBOM、尺寸号分析</td>                                   
        <td {0}>搭建MBOM<br/>发布ECN<br/>加工链</td>
<td {0}>完成编程验证</td>
        <td {0}>首件检具在QC库</td>
         <td {0}>PFMEA发布</td>
        <td {0}>工艺信息发布</td>
        <td {0}>G<br/>NG检具在刀装库</td>
        <td {0}>原材料在库及PO确认</td>
         <td {0}>件码及工序明细入QAD</td>
        <td {0}>下销售订单</td>
      <td {0}>QAD录入销售订单信息</td>
        <td {0}>QAD<br/>PMC生成WO#</td>
        <td {0}>人员能力和人数都足够</td>
        <td {0}>环保措施到位</td>
        <td {0}>安全、保健措施到位</td>
        <td {0}>机器设备正常、保养到位</td>
        <td {0}>排产前最终检查</td> 
 <td {0}>操作</td> 
</tr>", thStyle, gridtableStyle, thStyles, thStyleTo);
            //string img = "<img src = 'http://10.2.50.33/Content/Images/validatebox_warning.png'/>";
            //string imgto = "<img src = 'http://10.2.50.33/Content/Images/validatebox_success.png'/>";
            string img = "<font style='background-color:red;color:white;font-weight:bold;'>R</font>";
            string imgto = "<font style='background-color:green;color:white;font-weight:bold;'>G</font>";
            string imgtoo = "<font style='background-color:Yellow;color:black;font-weight:bold;'>Y</font>";
            string imgB = "<font style='background-color:black;color:white;font-weight:bold;'>B</font>";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                int c = 1;
                ssb.Append("<tr align='center'>");
                ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["salesord"].ToString(), tdStyle);
                ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["custemname"].ToString(), tdStyle);
                ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["itemnum"].ToString(), tdStyle);
                if (dt.Rows[i]["khjq"].ToString() != "" && dt.Rows[i]["khjq"].ToString() != "&nbsp;")
                {
                    ssb.AppendFormat("<td {1}>{0}</td>", Convert.ToDateTime(dt.Rows[i]["khjq"]).ToString("yyMMdd"), tdStyle);
                }
                else
                {
                    ssb.AppendFormat("<td {1}>{0}</td>", "N/A", tdStyle);
                }

                if (dt.Rows[i]["jlsl"].ToString() != "" && dt.Rows[i]["jlsl"].ToString() != "&nbsp;")
                {
                    ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["jlsl"].ToString(), tdStyle);
                }
                else
                {
                    ssb.AppendFormat("<td {1}>{0}</td>", "N/A", tdStyle);
                }
                if (dt.Rows[i]["qadpmc"].ToString() == "1")
                {
                    ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["SaleNum"].ToString(), tdStyle);
                }
                else
                {
                    ssb.AppendFormat("<td {1}>{0}</td>", "N/A", tdStyle);
                }
                //ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["process"].ToString(), tdStyle);
                ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["ordertype"].ToString(), tdStyle);
                ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["prioritylevel"].ToString(), tdStyle);
                if (dt.Rows[i]["yjtime"].ToString() != "" && dt.Rows[i]["yjtime"].ToString() != "&nbsp;")
                {
                    ssb.AppendFormat("<td {1}>{0}</td>", Convert.ToDateTime(dt.Rows[i]["yjtime"]).ToString("yyMMdd"), tdStyle);
                }
                else
                {
                    ssb.AppendFormat("<td {1}>{0}</td>", "N/A", tdStyle);
                }
                if (dt.Rows[i]["tsjs"].ToString() != "" && dt.Rows[i]["tsjs"].ToString() != "&nbsp;")
                {
                    ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["tsjs"].ToString(), tdStyle);
                }
                else
                {
                    ssb.AppendFormat("<td {1}>{0}</td>", "N/A", tdStyle);
                }
                #region 值
                Thread.Sleep(500);
                SetDValue(dt.Rows[i]["qdkd"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//0
                SetDValue(dt.Rows[i]["drawing"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//1.1
                SetDValue(dt.Rows[i]["mbom"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//2.1

                SetDValue(dt.Rows[i]["procedures"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//3.4-3.1
                                                                                                          // SetDValue(dt.Rows[i]["kzjh"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//3.5-3.2
                SetDValue(dt.Rows[i]["gng"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//3.3
                SetDValue(dt.Rows[i]["pfmea"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//3.8-3.4

                //   SetDValue(dt.Rows[i]["fixture"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//4.1
                //  SetDValue(dt.Rows[i]["tooling"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//3.1-4.2
                SetDValue(dt.Rows[i]["gyfb"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//3.2-4.3
                SetDValue(dt.Rows[i]["gngg"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//3.7-4.4
                SetDValue(dt.Rows[i]["materials"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//3.6-4.5

                //SetDValue(dt.Rows[i]["sop"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//5.1
                SetDValue(dt.Rows[i]["jmqad"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//4.2-5.2

                //  SetDValue(dt.Rows[i]["gngs"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//6.1
                SetDValue(dt.Rows[i]["xdd"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//5.2 - 6.2

                SetDValue(dt.Rows[i]["ddjqad"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//7.1
                SetDValue(dt.Rows[i]["qadpmc"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//7.2
                SetDValue(dt.Rows[i]["staff"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);
                SetDValue(dt.Rows[i]["environment"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);
                SetDValue(dt.Rows[i]["safety"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);
                SetDValue(dt.Rows[i]["equipment"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);
                SetDValue(dt.Rows[i]["kjrpc"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);
                // <a href='http://localhost:8083/OA/OA_PMCSCPG/WIPSSJCIndexTo?num=" + dt.Rows[i][3].ToString() + "'>查询</a></td>");//查询
                string PR = dt.Rows[i]["PR"].ToString();
                string clpr = dt.Rows[i]["clpr"].ToString();
                if (dt.Rows[i]["PR"].ToString() == "" || dt.Rows[i]["PR"].ToString() == "&nbsp;")
                {
                    PR = "无";
                }
                if (dt.Rows[i]["clpr"].ToString() == "" || dt.Rows[i]["clpr"].ToString() == "&nbsp;")
                {
                    clpr = "无";
                }
                ssb.AppendFormat("<td {0}><a href='http://localhost:8083/PR/PR_Apply/MPRIndexS?PR=" + PR + "&clpr=" + clpr + "'>查询</a></td>", tdStyle);
                //if (c == 23)
                //{
                //    ssb.AppendFormat("<td {1}>{0}</td>", imgto, tdStyle);
                //}
                //else
                //{
                //    ssb.AppendFormat("<td {1}>{0}</td>", img, tdStyle);
                //}
                #endregion
                ssb.Append("</tr>");
            }
            ssb.AppendFormat("</table>");

            return Content(new JsonMessage { Message = ssb.ToString() }.ToString());
        }

        public void SetDValue(string valTemp, int c, StringBuilder ssb, string imgto, string img, string imgtoo, string imgB, string tdStyle)
        {
            switch (valTemp)
            {
                case "1"://绿，已同意
                    tdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
                        background-color: green;'";
                    ssb.AppendFormat("<td {1}>{0}</td>", imgto, tdStyle);
                    c++;
                    break;
                case "0"://红，未提交
                case "2"://红，不同意
                    tdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
                        background-color: red;'";
                    ssb.AppendFormat("<td {1}>{0}</td>", img, tdStyle);
                    break;
                case "3"://黄，申请中
                    tdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
                        background-color: yellow;'";
                    ssb.AppendFormat("<td {1}>{0}</td>", imgtoo, tdStyle);
                    break;
                case "4"://黑B，无需此灯
                    tdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
                        background-color: black;'";
                    ssb.AppendFormat("<td {1}>{0}</td>", imgB, tdStyle);
                    break;
                default:
                    ssb.AppendFormat("<td {1}>{0}</td>", img, tdStyle);
                    break;
            }
        }

        public ActionResult GridPageListJsonTo(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetPageListTo(keywords, ref jqgridparam);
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


        public ActionResult DataSale(string KeyValue)
        {
            string sql = string.Format(@"select * from PMC_ProState where Sid='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(dt.ToJson());
        }

        public bool strname(string id, string text)
        {
            string sql = string.Format(@"  select {1} from PMC_ProState where Sid='{0}'", id, text);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count == 0)
            {
                return true;
            }
            if (dt.Rows[0]["" + text + ""].ToString() == "申请中")
            {
                return false;
            }
            else if (dt.Rows[0]["" + text + ""].ToString() == "不同意")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public ActionResult gbld(string KeyValue)
        {
            string sql = string.Format(@"update PMC_ProductionGreenLight set state='1' where id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Message = "关闭成功！" }.ToString());
        }
        public ActionResult gbldParam(string KeyValue, string state, string salenum, string stateReason)
        {
            string sql = string.Format(@"update PMC_ProductionGreenLight set state='{1}',stateReason='{2}' where id='{0}'", KeyValue, state, stateReason);
            DataFactory.Database().ExecuteBySql(new StringBuilder(sql));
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
            string sql1 = string.Format(@"SELECT 
      CustomerShortName,SalesJob,产品型号,工单号,工单总量,
      MAX(CASE 工序 WHEN '4' THEN 入库 ELSE 0 END) AS '4',
      MAX(CASE 工序 WHEN '5' THEN 入库 ELSE 0 END) AS '5',
      MAX(CASE 工序 WHEN '20' THEN 入库 ELSE 0 END) AS '20',
      MAX(CASE 工序 WHEN '30' THEN 入库 ELSE 0 END) AS '30',
      MAX(CASE 工序 WHEN '40' THEN 入库 ELSE 0 END) AS '40',
      MAX(CASE 工序 WHEN '50' THEN 入库 ELSE 0 END) AS '50'
FROM (select t.*,(select SUM(进出数量) from PMC_WIP进出登记记录 jl where jl.生产计划ID = t.生产计划ID and jl.登记时间 <= getdate() and 登记类型='入') AS 入库,m.CustomerShortName,m.SalesJob  from PMC_WIP生产计划 t
left join (select c.CustomerShortName,a.SalesJob,a.WorkOrd from [10.2.50.27].QADProd.dbo.WorkOrdMaster a 
left join  [10.2.50.27].QADProd.dbo.SalesOrdMaster b on a.salesjob=b.SalesOrd
left join [10.2.50.27].myoa.dbo.C_CRM_Customer c on b.ShipTo=c.QADCusID) m on t.工单号=m.WorkOrd
where 计划日期 is not null and 产品型号 <>'塑料盘（白色）'
) t where 工单号 ='{0}'
GROUP BY 产品型号,工单号,工单总量,CustomerShortName,SalesJob", salenum);
            DataTable dt = DataFactory.Database().FindTableBySql(sql1.ToString());
            StringBuilder sb = new StringBuilder();
            sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
            if (dt.Rows.Count > 0)
            {
                sb.Append("<tr>");
                sb.Append("<th style='" + thStyle + "'>客户姓名</th>");
                sb.Append("<th style='" + thStyle + "'>销售单号</th>");
                sb.Append("<th style='" + thStyle + "'>产品件码</th>");
                sb.Append("<th style='" + thStyle + "'>加工单号</th>");
                sb.Append("<th style='" + thStyle + "'>工单总量</th>");
                sb.Append("<th style='" + thStyle + "'>OP04</th>");
                sb.Append("<th style='" + thStyle + "'>OP05</th>");
                sb.Append("<th style='" + thStyle + "'>OP20</th>");
                sb.Append("<th style='" + thStyle + "'>OP30</th>");
                sb.Append("<th style='" + thStyle + "'>OP40</th>");
                sb.Append("<th style='" + thStyle + "'>OP50</th>");
                sb.Append("</tr>");
                for (var i = 0; i < dt.Rows.Count; i++)
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i][0] + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i][1] + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i][2] + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i][3] + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i][4] + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i][5] + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i][6] + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i][7] + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i][8] + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i][9] + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i][10] + "</td>");
                    sb.Append("</tr>");
                }
            }
            sb.Append("</table>");
            switch (state)
            {
                case "2":
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "liufu.pan@herm-archer.com", "peter.tang@herm-archer.com", "lingxian.shen@herm-archer.com", "mike.wang@herm-archer.com", "lingxian.shen@herm-archer.com", "allan.zhu@herm-archer.com", "kyle.sun@herm-archer.com", "dongfei.cai@herm-archer.com" }, null, null, null, "加工单完成", "加工单：" + salenum + "已完成。以下是该加工单的生产核数情况！</br>" + sb);
                    break;
                case "3":
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "liufu.pan@herm-archer.com", "peter.tang@herm-archer.com", "lingxian.shen@herm-archer.com", "mike.wang@herm-archer.com", "lingxian.shen@herm-archer.com", "allan.zhu@herm-archer.com", "kyle.sun@herm-archer.com", "dongfei.cai@herm-archer.com" }, null, null, null, "加工单中断", "加工单：" + salenum + "中断，但部分成品完成。以下是该加工单的生产核数情况！</br>" + sb);
                    break;
                case "4":
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "liufu.pan@herm-archer.com", "peter.tang@herm-archer.com", "lingxian.shen@herm-archer.com", "mike.wang@herm-archer.com", "lingxian.shen@herm-archer.com", "allan.zhu@herm-archer.com", "kyle.sun@herm-archer.com", "dongfei.cai@herm-archer.com" }, null, null, null, "加工单失败", "加工单：" + salenum + "失败，理由：" + stateReason + "。以下是该加工单的生产核数情况！</br>" + sb);
                    break;
                default:
                    break;
            }
            //EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com"},null,null,null,"加工单完成","加工单："+ salenum + "已完成。以下是该加工单的生产核数情况！</br>"+ sb);
            return Content(new JsonMessage { Message = "状态变更成功！" }.ToString());
        }


        #region 生产数据内容
        public ActionResult SJIndex()
        {
            return View();
        }
        public ActionResult SJForm()
        {
            return View();
        }
        /// <summary>
        /// 表单赋值
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public ActionResult SetFormSt(string KeyValue)
        {
            PMC_LightList entity = DataFactory.Database().FindEntityByWhere<PMC_LightList>(" and id='" + KeyValue + "'");
            return Content(entity.ToJson());
        }
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        /// <summary>
        /// 增改
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        /// 
        public ActionResult SubmitFormTo(PMC_LightList entity, string KeyValue)
        {
            try
            {
                PMC_LightList swjb = new PMC_LightList();
                entity.zrr = entity.zrr.TrimEnd(',');
                entity.pzr = entity.pzr.TrimEnd(',');
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    PMC_LightList Oldentity = DataFactory.Database().FindEntityByWhere<PMC_LightList>(" and id='" + KeyValue + "'");//获取没更新之前实体对象
                    entity.id = KeyValue;

                    IsOk = DataFactory.Database().Update(entity);
                }
                else
                {
                    entity.Create();
                    IsOk = DataFactory.Database().Insert(entity);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult DeleteTo(string KeyValue)
        {

            try
            {
                var Message = "删除失败。";
                int IsOk = 0;
                //直接删除
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    string[] array = KeyValue.Split(',');
                    StringBuilder sql = new StringBuilder();
                    for (int i = 0; i < array.Length; i++)
                    {
                        sql.AppendFormat("Delete from PMC_LightList where id='{0}'", array[i]);
                        DataFactory.Database().FindTableBySql(sql.ToString());
                        Message = "删除成功。";
                    }

                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult GridPageListShow(string keywords, JqGridParam jqgridparam)
        {
            PMC_LightListBll bls = new PMC_LightListBll();
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bls.GetPageList(keywords, ref jqgridparam);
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
        #endregion
        public ActionResult GetCustmentNameList()
        {
            string sql = "select CustomerShortName from C_CRM_Customer where marks = 1 and frozen = 0 and CustomerShortName is not null order by customershortname asc";
            DataTable list = DataFactory.DatabaseMore("MYOA_SqlServer").FindTableBySql(sql.ToString());
            return Content(list.ToJson());
        }

        public ActionResult GetCustmentNameListTo()
        {
            string sql = string.Format(@" select khmc from Base_KHYXZ");
            DataTable list = DataFactory.Database().FindTableBySql(sql);
            return Content(list.ToJson());
        }
        public ActionResult GetMaxValue()
        {
            string sqlSelesOrder = string.Format(@"     select case when  max(salesord) is null then '{0}' else '99-'+RIGHT('0000'+cast((max(replace(salesord,'99-',''))+1) as varchar(50)),4)  end as salesord
  from 临时销售单 where salesord like '99-%'  and len(salesord)=7", "99-0001");
            DataTable da = DataFactory.Database().FindTableBySql(sqlSelesOrder);
            var json = new
            {
                row = da.Rows[0]["salesord"].ToString()
            };
            return Content(json.ToJson());
        }

        /// <summary>
        /// 优先级别变更后发送邮件
        /// </summary>
        /// <returns></returns>
        public ActionResult HtmlShowEmail()
        {

            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"select id
,Ordertype,Prioritylevel,PR,khjq,jlsl,clpr,tsjs,salesord,custemname,itemnum,yjtime,process,SaleNum,staffremark,materialsremark,equipmentremark,pfmearemark,gngremark,environmentremark,safetyremark,drawingremark
,proceduresremark,ddjqadremark,gyfbremark,mbomremark,jmqadremark,xddremark,qdkdremark,qadpmcremark,kjrpcremark,gnggremark,qdk,sta,mat,equ,pfm,gg,env,ggn,
saf,dra,pro,ddj,gyf,mbo,jmq,xxd,qadc,staff,materials,equipment,pfmea,gng,gngg,environment,safety,drawing,procedures,ddjqad,gyfb,mbom,jmqad,xdd,qdkd,qadpmc,kjrpc,pcft,zhs from (	select  id,ordertype,prioritylevel,salesord,custemname,itemnum,yjtime,process,SaleNum,staffremark,materialsremark,equipmentremark,pfmearemark,
	gngremark,environmentremark,safetyremark,drawingremark,proceduresremark,ddjqadremark,gyfbremark,mbomremark,jmqadremark,xddremark,qdkdremark,qadpmcremark,gnggremark,kjrpcremark,PR,khjq,jlsl,clpr,tsjs,
(SELECT isnull( DATEDIFF( Minute,isnull( qdkdtime,null),isnull(equipmentendtime,GETDATE()))/60,0)) as zhs,
	(SELECT isnull( DATEDIFF( Minute,isnull( qdkdtime,null),isnull(qdkdendtime,GETDATE()))/60,0)) as qdk,
	 (SELECT isnull( DATEDIFF( Minute,isnull( stafftime,null),isnull( staffendtime,GETDATE()))/60,0)) as sta,
	  (SELECT isnull( DATEDIFF( Minute,isnull( materialstime,null),isnull( materialsendtime,GETDATE()))/60,0)) as mat,
	  (SELECT isnull( DATEDIFF( Minute,isnull( equipmenttime,null),isnull( equipmentendtime,GETDATE()))/60,0)) as equ,
	  (SELECT isnull( DATEDIFF( Minute,isnull( pfmeatime,null),isnull( pfmeaendtime,GETDATE()))/60,0)) as pfm,
	(SELECT isnull( DATEDIFF( Minute,isnull( gngtime,null),isnull( gngendtime,GETDATE()))/60,0)) as gg,
	(SELECT isnull( DATEDIFF( Minute,isnull( gnggtime,null),isnull( gnggendtime,GETDATE()))/60,0)) as ggn,
	    (SELECT isnull( DATEDIFF( Minute,isnull( environmenttime,null),isnull( environmenttime,GETDATE()))/60,0)) as env,
	    (SELECT isnull( DATEDIFF( Minute,isnull( safetytime,null),isnull( safetyendtime,GETDATE()))/60,0)) as saf,
	    (SELECT isnull( DATEDIFF( Minute,isnull( drawingtime,null),isnull( drawingendtime,GETDATE()))/60,0)) as dra,
	    (SELECT isnull( DATEDIFF( Minute,isnull( procedurestime,null),isnull( proceduresendtime,GETDATE()))/60,0)) as pro,
	    (SELECT isnull( DATEDIFF( Minute,isnull( ddjqadtime,null),isnull(ddjqadendtime,GETDATE()))/60,0)) as ddj,
		(SELECT isnull( DATEDIFF( Minute,isnull( gyfbtime,null),isnull(gyfbendtime,GETDATE()))/60,0)) as gyf,
		(SELECT isnull( DATEDIFF( Minute,isnull( mbomtime,null),isnull(mbomendtime,GETDATE()))/60,0)) as mbo,
		(SELECT isnull( DATEDIFF( Minute,isnull( jmqadtime,null),isnull(jmqadendtime,GETDATE()))/60,0)) as jmq,
		(SELECT isnull( DATEDIFF( Minute,isnull( xddtime,null),isnull(xddendtime,GETDATE()))/60,0)) as xxd,
		(SELECT isnull( DATEDIFF( Minute,isnull( qadpmctime,null),isnull(qadpmcendtime,GETDATE()))/60,0)) as qadc,
		(SELECT isnull( DATEDIFF( Minute,isnull( kjrpctime,null),isnull(kjrpcendtime,GETDATE()))/60,0)) as kjrpcc,

		case when (select staffALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
  	 case    when staff=1 and (select staff from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when staff=1 and (select staff from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when staff=0  then 0  --红
		  when staff=1 and (select staff from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end  END as staff,
		  case when (select materialsALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
		  case    when materials=1 and (select materials from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when materials=1 and (select materials from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when materials=0  then 0  --红
		  when materials=1 and (select materials from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as materials,
		  case when (select equipmentALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
 	  case    when equipment=1 and (select equipment from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when equipment=1 and (select equipment from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when equipment=0  then 0  --红
		  when equipment=1 and (select equipment from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as equipment,
		  case when (select pfmeaALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
       case    when pfmea=1 and (select pfmea from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when pfmea=1 and (select pfmea from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when pfmea=0  then 0  --红
		  when pfmea=1 and (select pfmea from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as pfmea,
		  case when (select gngALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
      case    when gng=1 and (select gng from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when gng=1 and (select gng from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when gng=0  then 0  --红
		  when gng=1 and (select gng from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as gng,
		  case when (select gnggALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
		        case    when gngg=1 and (select gngg from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when gngg=1 and (select gngg from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when gngg=0  then 0  --红
		  when gngg=1 and (select gngg from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as gngg,
		  case when (select environmentALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
 case    when environment=1 and (select environment from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when environment=1 and (select environment from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when environment=0  then 0  --红
		  when environment=1 and (select environment from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as environment,	
		  case when (select safetyALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
      case    when safety=1 and (select safety from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when safety=1 and (select safety from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when safety=0  then 0  --红
		  when safety=1 and (select safety from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as safety,
		  case when (select drawingALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
         case    when drawing=1 and (select drawing from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when drawing=1 and (select drawing from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when drawing=0  then 0  --红
		  when drawing=1 and (select drawing from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as drawing,
		  case when (select proceduresALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
		       case    when procedures=1 and (select procedures from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when procedures=1 and (select procedures from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when procedures=0  then 0  --红
		  when procedures=1 and (select procedures from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as procedures,
		  case when (select ddjqadALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
 case    when ddjqad=1 and (select ddjqad from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when ddjqad=1 and (select ddjqad from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when ddjqad=0  then 0  --红
		  when ddjqad=1 and (select ddjqad from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as ddjqad,
		  case when (select gyfbALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
		  case    when gyfb=1 and (select gyfb from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when gyfb=1 and (select gyfb from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when gyfb=0  then 0  --红
		  when gyfb=1 and (select gyfb from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as gyfb,
		  case when (select mbomALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
 case    when mbom=1 and (select mbom from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when mbom=1 and (select mbom from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when mbom=0  then 0  --红
		  when mbom=1 and (select mbom from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as mbom,
		  case when (select jmqadALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
case    when jmqad=1 and (select jmqad from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when jmqad=1 and (select jmqad from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when jmqad=0  then 0  --红
		  when jmqad=1 and (select jmqad from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as jmqad,
		  case when (select xddALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
case    when xdd=1 and (select xdd from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when xdd=1 and (select xdd from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when xdd=0  then 0  --红
		  when xdd=1 and (select xdd from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as xdd,
		  case when (select qdkdALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
case    when qdkd=1 and (select qdkd from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when qdkd=1 and (select qdkd from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when qdkd=0  then 0  --红
		  when qdkd=1 and (select qdkd from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as qdkd,
		  case when (select qadpmcALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
case    when qadpmc=1 and (select qadpmc from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when qadpmc=1 and (select qadpmc from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when qadpmc=0  then 0  --红
		  when qadpmc=1 and (select qadpmc from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as qadpmc,
  case when (select kjrpcALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
case    when kjrpc=1 and (select kjrpc from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when kjrpc=1 and (select kjrpc from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when kjrpc=0  then 0  --红
		  when kjrpc=1 and (select kjrpc from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as kjrpc,
case when  ( select tc.id from PMC_ProductionGreenLight tc
inner join PMC_ProState cf on tc.id=cf.Sid
where tc.staff=1 and tc.materials=1  and tc.equipment=1  and tc.pfmea =1  and tc.gng=1     and tc.environment=1   and tc.safety=1   and tc.drawing=1
and tc.procedures=1  and tc.ddjqad=1  and tc.gyfb=1 and tc.mbom=1 and tc.jmqad=1 and tc.qdkd=1 and  tc.xdd=1 and tc.qadpmc=1 and tc.kjrpc=1 and tc.gngg=1
 and cf.staff='已同意' and cf.materials='已同意'  and cf.equipment='已同意'    and cf.pfmea ='已同意'  and cf.gng='已同意'     and cf.environment='已同意'   and cf.safety='已同意'   and cf.drawing='已同意'
and cf.procedures='已同意'  and cf.ddjqad='已同意'  and cf.gyfb='已同意' and cf.mbom='已同意' and cf.jmqad='已同意' and cf.xdd='已同意' and cf.qdkd='已同意' and cf.qadpmc='已同意' and cf.kjrpc='已同意' and cf.gngg='已同意' and tc.id=b.id
  )!='' then 1 else 0 end as pcft
	  from [dbo].[PMC_ProductionGreenLight] b where 1=1 and state <> '1' ) ht where pcft=0  order by CONVERT(int, Prioritylevel) asc
");
            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
            StringBuilder ssb = new StringBuilder();
            string thStyle = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #dedede;
                        width:1%;'";
            string thStyles = @"style=' border-width: 1px;
                             padding: -3px;
 font-size:10px;
                        border-style: solid;
                        border-color: #666666;
                        background-color:yellow;
                        width:2%;'";
            string thStyleTo = @"style=' border-width: 1px;
                        padding: -3px;
                       font-size:10px;
                        border-style: solid;
                        border-color: #666666;
                        background-color:yellow;
                        width:1%;'";
            string gridtableStyle = @"style=' font-family: verdana,arial,sans-serif;
    padding: 4px;
                          font-size:11px;
                          color:#333333;
                          border-width: 1px;
                          border-color: #666666;
                          border-collapse: collapse;'";
            string tdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;'";
            ssb.AppendFormat(@"<table {1} ><tr align='center'>
     <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td {2}>开灯顺序</td>
        <td {2}>0</td>
        <td {2}>1</td>
        <td colspan='3' {2}>2</td>
        <td colspan='2' {2}>3</td>
        <td  {2}>4</td>
        <td colspan='2' {2}>5</td>
        <td {2}>6</td>
        <td {2}>7</td>
        <td {2}>8</td>
        <td colspan='4' {2}>9</td>
    <td {2}>10</td>
    </tr>
    <tr align='center'>
        <td></td>
      <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
         <td></td>
        <td {2}>事项顺序</td>
        <td {2}>0</td>
        <td {2}>1.1</td>
        <td {2}>2.1</td>
        <td {2}>2.2</td>
        <td {2}>2.3</td>
        <td {2}>3.1</td>
        <td {2}>3.2</td>
        <td {2}>4.1</td>
        <td {2}>5.1</td>
        <td {2}>5.2</td>

        <td {2}>6.1</td>
        <td {2}>7.1</td>
        <td {2}>8.1</td>
        
        <td {2}>9.1</td>
        <td {2}>9.2</td>
        <td {2}>9.3</td>
        <td {2}>9.4</td>
        <td {2}>10.1</td>
    </tr>
    <tr align='center'>
        <td></td>
        <td></td>
      <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
         <td></td>
        <td {2}>前置顺序</td>
        <td {2}></td>
        <td {2}>0</td>
        <td {2}>1.1</td>
        <td {2}>1.1</td>
        <td {2}>1.1</td>
        <td {2}>2.1</td>
        <td {2}>2.1,2.2</td>
        <td {2}>3.2</td>
        <td {2}>4.1</td>
        <td {2}>4.1</td>
        <td {2}>5.2</td>
        <td {2}>6.1</td>
        <td {2}>7.1</td>
        <td {2}>8.1</td>
        <td {2}>8.1</td>
        <td {2}>8.1</td>
        <td {2}>8.1</td>
        <td {2}>ALL</td>
    </tr>
    <tr align='center'>
 <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
         <td></td>
        <td {3}>责任部</td>
        <td {3}>PMC</td>
        <td {3}>PE </td>
        <td {3}>ME</td>
        <td {3}>ME</td>
        <td {3}>QA</td>
        <td {3}>ME</td>
        <td {3}>ME</td>
        <td {3}>QA</td>
        <td {3}>PUR</td>
        <td {3}>ME</td>
        <td {3}>Sales</td>
        <td {3}>FIN</td>
        <td {3}>PMC</td>
        <td {3}>MFG</td>
        <td {3}>MFG</td>
        <td {3}>MFG</td>
        <td {3}>MFG</td>
        <td {3}>PMC</td> </tr>
    <tr align='center'>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td {3}>批准部</td>
        <td {3}><span style='color:red'>Sales</span></td>
        <td {3}><span style='color:red'>QA</span></td>
        <td {3}><span style='color:red'>QA</span></td>
        <td {3}><span style='color:red'>PE</span></td>
        <td {3}><span style='color:red'>MFG</span></td>
        <td {3}><span style='color:red'>PE</span></td>
        <td {3}><span style='color:red'>MFG</span></td>
        <td {3}><span style='color:red'>MTL</span></td>
        <td {3}><span style='color:red'>MTL</span></td>
        <td {3}><span style='color:red'>FIN</span></td>
        <td {3}><span style='color:red'>FIN</span></td>
        <td {3}><span style='color:red'>PMC</span></td>                          
        <td {3}><span style='color:red'>FIN</span></td>
        <td {3}><span style='color:red'>PMC</span></td>
        <td {3}><span style='color:red'>6S</span></td>
        <td {3}><span style='color:red'>6S</span></td>
        <td {3}><span style='color:red'>FAC</span></td>
        <td {3}>MFG</td></tr>
    <tr align='center'>
        <td {0}>销售单号</td>
        <td {0}>客户名称</td>
        <td {0}>件码</td>
<td {0}>客户交期</td>
        <td {0}>交量</td>
        <td {0}>加工号</td>
       
        <td {0}>类型</td>    
        <td {0}>级别</td>
        <td {0}>预计开灯结束时间</td>
        <td {0}>调试件数</td>
        <td {0}>启动开灯</td>
        <td {0}>发布图纸、EBOM、尺寸号分析<br/></td>                                   
        <td {0}>搭建MBOM<br/>发布ECN<br/>加工链</td>
<td {0}>完成编程验证</td>
        <td {0}>首件检具在QC库</td>
         <td {0}>PFMEA发布</td>
        <td {0}>工艺信息发布</td>
        <td {0}>G<br/>NG检具在刀装库</td>
        <td {0}>原材料在库及PO确认</td>
         <td {0}>件码及工序明细入QAD</td>
        <td {0}>下销售订单</td>
      <td {0}>QAD录入销售订单信息</td>
        <td {0}>QAD<br/>PMC生成WO#</td>
        <td {0}>人员能力和人数都足够</td>
        <td {0}>环保措施到位</td>
        <td {0}>安全、保健措施到位</td>
        <td {0}>机器设备正常、保养到位</td>
        <td {0}>排产前最终检查</td> </tr>", thStyle, gridtableStyle, thStyles, thStyleTo);
            string img = "<font style='background-color:red;color:white;font-weight:bold;'>R</font>";
            string imgto = "<font style='background-color:green;color:black;font-weight:bold;'>G</font>";
            string imgtoo = "<font style='background-color:Yellow;color:black;font-weight:bold;'>Y</font>";
            string imgB = "<font style='background-color:black;color:white;font-weight:bold;'>B</font>";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                int c = 1;
                ssb.Append("<tr align='center'>");
                ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["salesord"].ToString(), tdStyle);
                ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["custemname"].ToString(), tdStyle);
                ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["itemnum"].ToString(), tdStyle);
                if (dt.Rows[i]["khjq"].ToString() != "" && dt.Rows[i]["khjq"].ToString() != "&nbsp;")
                {
                    ssb.AppendFormat("<td {1}>{0}</td>", Convert.ToDateTime(dt.Rows[i]["khjq"]).ToString("yyMMdd"), tdStyle);
                }
                else
                {
                    ssb.AppendFormat("<td {1}>{0}</td>", "N/A", tdStyle);
                }

                if (dt.Rows[i]["jlsl"].ToString() != "" && dt.Rows[i]["jlsl"].ToString() != "&nbsp;")
                {
                    ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["jlsl"].ToString(), tdStyle);
                }
                else
                {
                    ssb.AppendFormat("<td {1}>{0}</td>", "N/A", tdStyle);
                }
                if (dt.Rows[i]["qadpmc"].ToString() == "1")
                {
                    ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["SaleNum"].ToString(), tdStyle);
                }
                else
                {
                    ssb.AppendFormat("<td {1}>{0}</td>", "N/A", tdStyle);
                }
                ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["ordertype"].ToString(), tdStyle);
                ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["prioritylevel"].ToString(), tdStyle);
                if (dt.Rows[i]["tsjs"].ToString() != "" && dt.Rows[i]["tsjs"].ToString() != "&nbsp;")
                {
                    ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["tsjs"].ToString(), tdStyle);
                }
                else
                {
                    ssb.AppendFormat("<td {1}>{0}</td>", "N/A", tdStyle);
                }
                #region 值
                SetDValue(dt.Rows[i]["qdkd"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//0
                SetDValue(dt.Rows[i]["drawing"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//1.1
                SetDValue(dt.Rows[i]["mbom"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//2.1

                SetDValue(dt.Rows[i]["procedures"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//3.4-3.1
                SetDValue(dt.Rows[i]["gyfb"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//3.3
                SetDValue(dt.Rows[i]["pfmea"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//3.8-3.4

                SetDValue(dt.Rows[i]["jmqad"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//3.2-4.3
                SetDValue(dt.Rows[i]["gngg"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//3.7-4.4
                SetDValue(dt.Rows[i]["gng"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//3.6-4.5

                SetDValue(dt.Rows[i]["xdd"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//4.2-5.2

                SetDValue(dt.Rows[i]["ddjqad"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//5.2 - 6.2

                SetDValue(dt.Rows[i]["materials"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//7.1
                SetDValue(dt.Rows[i]["qadpmc"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);//7.2
                SetDValue(dt.Rows[i]["staff"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);
                SetDValue(dt.Rows[i]["environment"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);
                SetDValue(dt.Rows[i]["safety"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);
                SetDValue(dt.Rows[i]["equipment"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);
                SetDValue(dt.Rows[i]["kjrpc"].ToString(), c, ssb, imgto, img, imgtoo, imgB, tdStyle);

                //if (c == 23)
                //{
                //    ssb.AppendFormat("<td {1}>{0}</td>", imgto, tdStyle);
                //}
                //else
                //{
                //    ssb.AppendFormat("<td {1}>{0}</td>", img, tdStyle);
                //}
                #endregion

                ssb.Append("</tr>");
            }
            ssb.AppendFormat("</table>");
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "mike.wang@herm-archer.com", "bing.xie@herm-archer.com"}, new List<string> { "peter.tang@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, "开灯优先级别变更通知", ssb.ToString());
            return Content(new JsonMessage { Message = ssb.ToString() }.ToString());
        }

        public string ShowExcel(string jm, out string text)
        {
            string sqlsd = string.Format(@" select *,(case when 实测1<=最大值 and 实测2<=最大值 and 实测3<=最大值 and 实测4<=最大值 and 实测5<=最大值 and 实测1>=最小值  and 实测2>=最小值  and 实测3>=最小值  and 实测4>=最小值  and 实测5>=最小值 then 'P' else 'F' end ) stae from (
 SELECT ccbh , qznr+''+jcnr+''+hznr as jcnr ,max as 最大值, min as 最小值,jcgj 检测工具,jcgjmc 检测工具名称,''ssd, sc1 实测1, sc2 实测2,sc3 实测3,sc4 实测4,sc5 实测5  FROM [10.2.50.27].MYOA.dbo.GCYW_TZCS where 1=1  and  partcode='{0}' ) t  where 检测工具 is null order by ccbh ", jm);
            DataTable sdt = DataFactory.Database().FindTableBySql(sqlsd);
            if (sdt.Rows.Count > 0)
            {
                text = "<br/>以下编号是为选择检测工具的:";
                for (int i = 0; i < sdt.Rows.Count; i++)
                {
                    text += sdt.Rows[i]["ccbh"].ToString() + "、";
                }
                return "";

            }
            string filename = "尺寸检测清单模板" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            StringBuilder sb = new StringBuilder();
            string sqls = string.Format(@" select *,(case when 实测1<=最大值 and 实测2<=最大值 and 实测3<=最大值 and 实测4<=最大值 and 实测5<=最大值 and 实测1>=最小值  and 实测2>=最小值  and 实测3>=最小值  and 实测4>=最小值  and 实测5>=最小值 then 'P' else 'F' end ) stae from (
 SELECT ccbh , qznr+''+jcnr+''+hznr as jcnr ,max as 最大值, min as 最小值,  jcgj 检测工具名称, jcgjmc 检测工具,''ssd, sc1 实测1, sc2 实测2,sc3 实测3,sc4 实测4,sc5 实测5  FROM [10.2.50.27].MYOA.dbo.GCYW_TZCS where 1=1 and  partcode='{0}' ) t order by CONVERT(int, ccbh) ", jm);

            DataTable dt = DataFactory.Database().FindTableBySql(sqls);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string zjh = "";
                if (dt.Rows[i]["实测1"].ToString() != "")
                {
                    if (Convert.ToDouble(dt.Rows[i]["实测1"]) <= Convert.ToDouble(dt.Rows[i]["最大值"]) && Convert.ToDouble(dt.Rows[i]["实测1"]) >= Convert.ToDouble(dt.Rows[i]["最小值"]))
                    {
                        dt.Rows[i]["stae"] = "P";
                    }
                    else
                    {
                        zjh = "F";
                    }
                }
                if (dt.Rows[i]["实测2"].ToString() != "")
                {
                    if (Convert.ToDouble(dt.Rows[i]["实测2"]) <= Convert.ToDouble(dt.Rows[i]["最大值"]) && Convert.ToDouble(dt.Rows[i]["实测2"]) >= Convert.ToDouble(dt.Rows[i]["最小值"]))
                    {
                        dt.Rows[i]["stae"] = "P";
                    }
                    else
                    {
                        zjh = "F";
                    }
                }
                if (dt.Rows[i]["实测3"].ToString() != "")
                {
                    if (Convert.ToDouble(dt.Rows[i]["实测3"]) <= Convert.ToDouble(dt.Rows[i]["最大值"]) && Convert.ToDouble(dt.Rows[i]["实测3"]) >= Convert.ToDouble(dt.Rows[i]["最小值"]))
                    {
                        dt.Rows[i]["stae"] = "P";
                    }
                    else
                    {
                        zjh = "F";
                    }
                }
                if (dt.Rows[i]["实测4"].ToString() != "")
                {
                    if (Convert.ToDouble(dt.Rows[i]["实测4"]) <= Convert.ToDouble(dt.Rows[i]["最大值"]) && Convert.ToDouble(dt.Rows[i]["实测4"]) >= Convert.ToDouble(dt.Rows[i]["最小值"]))
                    {
                        dt.Rows[i]["stae"] = "P";
                    }
                    else
                    {
                        zjh = "F";
                    }
                }
                if (dt.Rows[i]["实测5"].ToString() != "")
                {
                    if (Convert.ToDouble(dt.Rows[i]["实测5"]) <= Convert.ToDouble(dt.Rows[i]["最大值"]) && Convert.ToDouble(dt.Rows[i]["实测5"]) >= Convert.ToDouble(dt.Rows[i]["最小值"]))
                    {
                        dt.Rows[i]["stae"] = "P";
                    }
                    else
                    {
                        zjh = "F";
                    }
                }
                if (zjh != "")
                {
                    dt.Rows[i]["stae"] = zjh;
                }
            }
            text = "";
            di1.Add(new int[] { 3, 2 }, jm);
            di2.Add(new int[] { 7, 0 }, dt);

            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\尺寸检测清单模板.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", di1, di2);

            //FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"temp\尺寸检测清单模板.xls");
            //downFileNewPath = @"~\Upda\" + name + ".xls";
            //fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Upda\" + name + ".xls";
            //fi1.CopyTo(fileNewPath, true);
            //DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", di1, di2);
            //filename = Server.UrlDecode("Proforma Invoice-" + fhEntity.FhDh + ".xls");//返回客户端文件名称
            filepath = downFileNewPath;//文件虚拟路径
            return fileNewPath;
        }
      
        List<string> Scontext = new List<string>();
        private string APIKey = "qaqqTpOzp1fYClaYv4DdcymC";
        private string SecretKey = "OXLKdGPxTE5Isc2p11r0B1g5yXXXZF7T";
        public bool ZNJC(string textBox4, string names)
        {
            string Contextss = "合格";
            string html = "";
            PDFConvertHelper.Pdf2ImageConverter(out html, names, "测试");
            Thread.Sleep(2000);
            string[] path = html.Split('*');
            for (int j = 0; j < path.Length; j++)
            {
                string pathSon = path[j];
                string textBox1 = pathSon;
                if (path[j] != "")
                {
                    Bitmap bm = new Bitmap(pathSon);
                }
                var ocrAi = new LeaRun.WebApp.Areas.PMC.Models.BaiduAi(APIKey, SecretKey, 60000);
                string strText = ocrAi.AccurateBasic(pathSon);
                var result = JsonConvert.DeserializeObject<TestResponse>(strText);
                decimal maxTxt = Convert.ToDecimal(textBox4);
                System.Collections.Generic.List<string> strValue = new List<string>();
                for (int i = 0; i < result.Words_Result_Num; i++)
                {
                    string word = result.Words_Result[i].Words;
                    if (word.Contains(".") || word.Contains("-") || word.Contains("+"))
                    {
                        if (word == "" || word.Length > 8)
                        {
                            continue;
                        }
                        try
                        {
                            if (word.Contains("-"))
                            {
                                word = word.Split('-')[1];
                            }

                            decimal name = Convert.ToDecimal(word.Replace("-", "").Replace("+", ""));
                            if (name > maxTxt)
                            {
                                if (name >= 1)
                                {

                                }
                                else
                                {
                                    Contextss = "不合格";
                                }

                            }
                        }
                        catch (Exception )
                        {

                            continue;
                        }


                    }

                }
            }

            if (Contextss == "不合格")
            {
                Contextss = "以下是不符合区域:";
                return false;
            }
            else
            {
                Contextss = "通过";
            }
            return true;

        }
        public static bool IsNumeric(string value)
        {
            return Regex.IsMatch(value, @"^[+-]?\d*[.]?\d*$");
        }
        public ActionResult SetModuleId(string ModuleId, string ModuleName)
        {
            string _ModuleId = DESEncrypt.Encrypt(ModuleId);
            CookieHelper.WriteCookie("ModuleId", _ModuleId);
            if (!string.IsNullOrEmpty(ModuleName))
            {
                Base_SysLogBll.Instance.WriteLog(ModuleId, OperationType.Visit, "1", ModuleName);
            }
            return Content(_ModuleId);
        }
        public ActionResult JSIndex()
        {
            SetModuleId("270a8665-11b6-4534-bfe0-0dab23dca72f", "");
            return View();
        }
        public ActionResult JSIndexTo()
        {
            return View();
        }
        public ActionResult JSGridPageListJson(string Year, string playear, string keywords, JqGridParam jqgridparam)
        {
            try
            {
                //OA.Controllers.SalerController.DataSynWebService("Item Master");
                //OA.Controllers.SalerController.DataSynWebService("WorkOrder");
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.JSGetPageList(Year, playear, keywords, ref jqgridparam);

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
        public ActionResult JSGridPageListJsonTo(JqGridParam jqgridparam)
        {
            string thStyle = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #dedede;
                        width:1%;'";
            string thStyles = @"style=' border-width: 1px;
                             padding: -3px;
 font-size:10px;
                        border-style: solid;
                        border-color: #666666;
                        background-color:yellow;
                        width:2%;'";
            string thStyleTo = @"style=' border-width: 1px;
                        padding: -3px;
                       font-size:10px;
                        border-style: solid;
                        border-color: #666666;
                        background-color:yellow;
                        width:1%;'";
            string gridtableStyle = @"style=' font-family: verdana,arial,sans-serif;
    padding: 4px;
                          font-size:11px;
                          color:#333333;
                          border-width: 1px;
                          border-color: #666666;
                          border-collapse: collapse;'";
            string tdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;'";
            StringBuilder ssb = new StringBuilder();
            string sqls = string.Format(@" select * from Base_HSXTGDB where  发起='1'  and FInstate is null  ");
            DataTable dt = DataFactory.Database().FindTableBySql(sqls);
            if (dt.Rows.Count > 0)
            {
                ssb.AppendFormat(@"<table {1}>
<tr align='center'>
        <td {2}></td>
        <td {2}>前置<br/>顺序</td>
       <td {2}></td>
        <td {2}>0</td>
        <td {2}>0</td>
        <td {2}>0</td>
        <td {2}>1.1,1.2,1.3</td>
</tr>
<tr align='center'>
        <td {2}></td>
        <td {2}>事项<br/>顺序</td>
       <td {2}>0</td>
        <td {2}>1.1</td>
        <td {2}>1.2</td>
        <td {2}>1.3</td>
        <td {2}>2.1</td>
</tr>
        <tr align='center'>
        <td {0}>产品型号</td>
        <td {0}>加工单</td>
        <td {0}>发起结单状态</td>
        <td {0}>PMC状态</td>
        <td {0}>QA状态</td>
        <td {0}>MTL状态</td>        
        <td {0}>FIN状态</td></tr>", thStyle, gridtableStyle, thStyles, thStyleTo);
                string jssdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
                        background-color: green;'";

                string jstdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
                        background-color: red;'";

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ssb.Append("<tr align='center'>");
                    ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["cpxh"].ToString(), tdStyle);
                    ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["gdh"].ToString(), tdStyle);
                    if (dt.Rows[i]["发起"].ToString() == "1")
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "<lable style='color:white;'>G</lable>", jssdStyle);
                    }
                    else
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "<lable style='color:white;'>R</lable>", jstdStyle);
                    }
                    if (dt.Rows[i]["PMCState"].ToString() == "1")
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "<lable style='color:white;'>G</lable>", jssdStyle);
                    }
                    else
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "<lable style='color:white;'>R</lable>", jstdStyle);
                    }
                    if (dt.Rows[i]["QAState"].ToString() == "1")
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "<lable style='color:white;'>G</lable>", jssdStyle);
                    }
                    else
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "<lable style='color:white;'>R</lable>", jstdStyle);
                    }
                    if (dt.Rows[i]["MLTState"].ToString() == "1")
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "<lable style='color:white;'>G</lable>", jssdStyle);
                    }
                    else
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "<lable style='color:white;'>R</lable>", jstdStyle);
                    }

                    if (dt.Rows[i]["FINState"].ToString() == "1")
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "<lable style='color:white;'>G</lable>", jssdStyle);
                    }
                    else
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "<lable style='color:white;'>R</lable>", jstdStyle);
                    }

                    ssb.Append("</tr>");
                }
                ssb.Append("</table>");
            }
            return Content(new JsonMessage { Message = ssb.ToString() }.ToString());
        }

        public ActionResult SubmitState(string keywords)
        {
            string sql = string.Format(@"select * from Base_HSXTGDB where  id='{0}'", keywords);

            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows[0]["MFGState"].ToString() == "1" && dt.Rows[0]["QAState"].ToString() == "1" && dt.Rows[0]["MLTState"].ToString() == "1")
            {

            }
            else
            {
                return Content(new JsonMessage { Success = true, Code = "-1", Message = "请等待MFG、QA、MLT通过在提交!" }.ToString());
            }
            if (dt.Rows[0]["PMCState"].ToString() == "1")
            {
                return Content(new JsonMessage { Success = true, Code = "-1", Message = "已确认、请勿重复操作！" }.ToString());
            }
            DataFactory.Database().FindTableBySql(string.Format(@" update Base_HSXTGDB set PMCState='1'where id='{0}' ", keywords));

            string del = string.Format(@"delete from MFG_SCLHJD where jdgdh='{0}'", dt.Rows[0]["gdh"].ToString());
            DataFactory.Database().FindTableBySql(del);

            string sqls = string.Format(@"insert into MFG_SCLHJD values ('" + dt.Rows[0]["gdh"].ToString() + "',0,'" + DateTime.Now.ToString("yyyy-MM-dd") + "')");
            DataFactory.Database().FindTableBySql(sqls);
            TimerTasks ss = new TimerTasks();
            //发送给财务
            //ss.SelGDJSBG("", keywords, dt.Rows[0]["gdh"].ToString());
            return Content(new JsonMessage { Success = true, Code = "1", Message = "确认成功！" }.ToString());
        }

        public ActionResult ExcelIndex()
        {
            return View();
        }
        public ActionResult XSBJLCIndex()
        {
            return View();
        }
        public ActionResult XSBJZT(string Year, string playear, string keywords, JqGridParam jqgridparam)
        {
            try
            {

                //OA.Controllers.SalerController.DataSynWebService("Item Master");
                //OA.Controllers.SalerController.DataSynWebService("WorkOrder");
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.XSBJZTist(Year, playear, keywords, ref jqgridparam);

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
        //public ActionResult PMC_HTmlTable()
        //{
        //    string sql = string.Format(@"");

        //}
        [ManagerPermission(PermissionMode.PassLogin)]
        public ActionResult XSBJIndex()
        {
            return View();
        }
        public ActionResult LSBJIndex()
        {
            return View();
        }
        public ActionResult DJCKIndex()
        {
            return View();
        }

        public ActionResult MZWJXSBJZT(string keywords, JqGridParam jqgridparam)
        {
            try
            {

                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.ZBWJShow(keywords, ref jqgridparam);
                for (int i = 0; i < ListData.Rows.Count; i++)
                {

                    ListData.Rows[i]["CreateDate"] = Convert.ToDateTime(ListData.Rows[i]["CreateDate"]).ToString("yyyy-MM-dd");

                    if (ListData.Rows[i]["zt"].ToString() == "已完结")
                    {
                        string zip = string.Format(@" select * from PMC_GDHJBG where jm='{0}' and jgd='{1}'", ListData.Rows[i]["cpxh"].ToString(), ListData.Rows[i]["gdh"].ToString());
                        DataTable Sdt = DataFactory.Database().FindTableBySql(zip);
                        if (Sdt.Rows.Count > 0)
                        {
                            ListData.Rows[i]["fj"] = "<a href='http://localhost:8083/OA/OA_PMCSCPG/GDPMCDC?id=" + Sdt.Rows[0]["id"].ToString() + "'>结单报告下载</a>";
                        }
                        else
                        {
                            ListData.Rows[i]["fj"] = "<span style='color:red'>暂无附件!</span>";
                        }

                    }
                    else
                    {
                        ListData.Rows[i]["fj"] = "N/A";
                    }

                }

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

        public ActionResult DJCKIndexSD()
        {

            string gridtableStyle = @"font-family:arial;font-size:15px;color:#333333;border-width: 1px;border-color: #666666;border-collapse: collapse;";
            string thStyle = @"border-width: 1px;padding: 8px;border-style: solid;border-color: #666666;background-color: #97CBFF;";
            string tdStyle = @"border-width: 1px;padding: 8px;border-style: solid;border-color: #666666;background-color: #ffffff;";
            StringBuilder sb = new StringBuilder();
            sb.Append("<table style='" + gridtableStyle + "'>");
            sb.Append("<tr>");
            sb.Append("<th style='" + thStyle + "'>工单号</th>");
            sb.Append("<th style='" + thStyle + "'>产品P/C</th>");

            sb.Append("<th style='" + thStyle + "'>状态</th>");
            sb.Append("<th style='" + thStyle + "'>日期</th>");
            sb.Append("<th style='" + thStyle + "'>下载</th>");
            sb.Append("</tr>");
            //TimerTasks ss = new TimerTasks();
            string sql = string.Format(@" select * from (
				--开灯结束表
				select cpxh,gdh,(case when finstate='1' then '已完结' else '关灯中' end) zt,CreateDate,1 id  from Base_HSXTGDB where  发起='1'
				union
				--核数表
	        select distinct 产品型号 cpxh,工单号 gdh, case when (	 select count(*) from PMC_WIP进出登记记录 b where a.生产计划ID in (b.生产计划ID)  )>0 then '生产中' else '等待中' end zt,计划日期 CreateDate,2 id from PMC_WIP生产计划 a where (是否关闭 is null or  是否关闭='否' or 是否关闭='') and 计划日期 is not null and 工序='4'
				--生产开灯表
				union
				select itemnum,salesord,zt,CreateDate,3 id
	 from (
select itemnum,salesord,'开灯中' zt,CreateDate,
case when  ( select tc.id from PMC_ProductionGreenLight tc
inner join PMC_ProState cf on tc.id=cf.Sid
where tc.staff=1 and tc.materials=1  and tc.equipment=1     and tc.pfmea =1  and tc.gng=1    and tc.environment=1   and tc.safety=1   and tc.drawing=1
and tc.procedures=1  and tc.ddjqad=1 and tc.gyfb=1 and tc.mbom=1 and tc.jmqad=1 and tc.qdkd=1 and  tc.xdd=1 and tc.qadpmc=1 and tc.kjrpc=1 and tc.gngg=1
 and cf.staff='已同意' and cf.materials='已同意'  and cf.equipment='已同意'     and cf.pfmea ='已同意'  and cf.gng='已同意'    and cf.environment='已同意'   and cf.safety='已同意'   and cf.drawing='已同意'
and cf.procedures='已同意'  and cf.ddjqad='已同意' and cf.gyfb='已同意' and cf.mbom='已同意' and cf.jmqad='已同意' and cf.xdd='已同意' and cf.qdkd='已同意' and cf.qadpmc='已同意' and cf.kjrpc='已同意'  and cf.gngg='已同意' and tc.id=b.id
  )!='' then 1 else 0 end as pcft
	  from [dbo].[PMC_ProductionGreenLight] b where 1=1  and state <> '1' ) gt where 1=1  and pcft = 0 
				) t where zt='已完结'
				order by id,CreateDate desc");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {


                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["gdh"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["cpxh"].ToString() + "</td>");
                    if (dt.Rows[i]["zt"].ToString() == "已完结")
                    {
                        sb.Append("<td style='" + tdStyle + "'><span style='color:blue'>" + dt.Rows[i]["zt"].ToString() + "</span></td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'><span style='color:red'>" + dt.Rows[i]["zt"].ToString() + "</span></td>");
                    }

                    sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[i]["CreateDate"]).ToString("yyMMdd") + "</td>");

                    if (dt.Rows[i]["zt"].ToString() == "已完结")
                    {
                        string zip = string.Format(@" select * from PMC_GDHJBG where jm='{0}' and jgd='{1}'", dt.Rows[i]["cpxh"].ToString(), dt.Rows[i]["gdh"].ToString());
                        DataTable Sdt = DataFactory.Database().FindTableBySql(zip);
                        if (Sdt.Rows.Count > 0)
                        {
                            sb.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/OA/OA_PMCSCPG/GDPMCDC?id=" + Sdt.Rows[0]["id"].ToString() + "'>结单报告下载</a></td>");
                        }
                        else
                        {
                            sb.Append("<td style='" + tdStyle + "'><span style='color:red'>暂无附件!</span></td>");
                        }

                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                    }
                    sb.Append("</tr>");
                }



            }
            sb.Append("</table>");
            return Content(new JsonMessage { Message = sb.ToString() }.ToString());
        }
        public ActionResult HtmlShowSD()
        {
            StringBuilder ssb = new StringBuilder();
            string thStyle = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #dedede;
                        width:1%;'";
            string thSS = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #dedede;
                        width:15%;'";
            string thyS = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #dedede;
                        width:5%;'";
            string thStyles = @"style=' border-width: 1px;
                             padding: -3px;
 font-size:10px;
                        border-style: solid;
                        border-color: #666666;
                        background-color:yellow;
                        width:2%;'";
            string thStyleTo = @"style=' border-width: 1px;
                        padding: -3px;
                       font-size:10px;
                        border-style: solid;
                        border-color: #666666;
                        background-color:yellow;
                        width:1%;'";
            string gridtableStyle = @"style=' font-family: verdana,arial,sans-serif;
    padding: 4px;
                          font-size:11px;
                          color:#333333;
                          border-width: 1px;
                          border-color: #666666;
                          border-collapse: collapse;'";
            string tdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;'";
            string tdNewStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
                        color:white;
                        background-color: red;'";
            string tdNew2Style = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
 color:black;
                        background-color: yellow;'";
            string b2 = string.Format(@"
select (select count(*) pb from 销售项目进度表 where ( id  in(select id from Base_FolwGL where 1=1 and (是否关闭<>'是' or 是否关闭 is null  )) 
or id in(select id from FLow_报价明细 where 汉捷PC not in (select 汉捷PC from Base_FolwGL)    )) and 排班=1) pb,(select count(*) pb from 销售项目进度表 where ( id  in(select id from Base_FolwGL where 1=1 and (是否关闭<>'是' or 是否关闭 is null  )) 
or id in(select id from FLow_报价明细 where 汉捷PC not in (select 汉捷PC from Base_FolwGL)    )) and 生产=3) sc,(select count(*) pb from 销售项目进度表 where ( id  in(select id from Base_FolwGL where 1=1 and (是否关闭<>'是' or 是否关闭 is null  )) 
or id in(select id from FLow_报价明细 where 汉捷PC not in (select 汉捷PC from Base_FolwGL)    )) and 入库=1) rk,(select count(*) pb from 销售项目进度表 where ( id  in(select id from Base_FolwGL where 1=1 and (是否关闭<>'是' or 是否关闭 is null  )) 
or id in(select id from FLow_报价明细 where 汉捷PC not in (select 汉捷PC from Base_FolwGL)    )) and 下单=1) xd
");
            DataTable ts = DataFactory.Database().FindTableBySql(b2);
            string sqlDT = "select top 1 下次更新时间 from 销售项目进度表";
            DataTable dtTemp = DataFactory.Database().FindTableBySql(sqlDT);

            ssb.AppendFormat(@"<table {1}><tr>
<td {0}>（" + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + "）的统计</td><td " + thyS + "></td><td ></td><td ></td></tr><tr><td {0}>下次更新时间</td><td " + thyS + " >"+ dtTemp.Rows[0][0].ToString() + "</td><td></td><td></td></tr><tr><td {0}>1、可下单的工单数：</td><td " + thyS + ">" + Convert.ToInt32(ts.Rows[0]["xd"]).ToString() + "</td><td ></td><td ></td></tr><tr><td {0}>2、可排班、尚未上生产的工单数：</td><td " + thyS + ">" + Convert.ToInt32(ts.Rows[0]["pb"]).ToString() + "</td><td ></td><td ></td></tr><tr><td {0}>3、生产线上正在运行的工单数：</td><td " + thyS + ">" + Convert.ToInt32(ts.Rows[0]["sc"]).ToString() + "</td><td ></td><td ></td></tr><tr><td {0}>4、等待出货的工单数：</td><td " + thyS + ">" + Convert.ToInt32(ts.Rows[0]["rk"]).ToString() + "</td><td ></td><td ></td></tr></table>", thSS, gridtableStyle);
            /*
              <td {0}><div id='JS' title='“技审”是销售在启动“报价”时连带自动启动的。所以，它们都两个状态：Y和G。“报价”在报价流程结束时，其状态就变成G；技审”是“技术评审”的缩写。工程部（Gary）将技术评审单上传到公共盘时，它的Y就变成G'>技审</td></div> 
        <td {0}><div id='BJ' title='报价”在报价流程结束时，其状态就变成G'>报价</td></div> 
             */
            ssb.AppendFormat(@"<table id='freezedivTable' {1} ><tr align='center'>
        <td  {0} colspan='10'>进展状态（销售）</td>
       <td {0}  colspan='4'>进展状态（PMC）</td>
        <td {0} colspan='3'>进展状态（MFG）</td>
        <td {0} colspan='3'>结果（物流）</td>
        </tr>
    <tr align='center'>
        <td {0}>序号</td>
        <td {0}>客户名</td>
        <td {0}>项目号</td>
        <td {0}>客户件号</td>
        <td {0}>订单量</td>
        <td {0}>完工日期</td>
        <td {0}>汉捷件码</td>
               <td {0}>上机日期</td>

        <td {0}>销售单号</td>
        <td {0}><div id='KD' title='开灯”是·指工单的开灯程序；它在开灯事项0变为绿灯时，它就会由R变成Y。在事项10.1变成绿色时，它就会由Y变成G；'>开灯</td></div> 
        <td {0}>工单号</td>
        <td {0}><div id='PC' title='排产”的Y是在“开灯”的状态是在开灯事项3.2变成绿灯时，由R变成Y。在OP40的排产安排结束时，其状态由Y变成G；'>排产</td></div>                                  
        <td {0}><div id='XD' title='当“开灯”的状态由Y变成G时，“下单”的状态由R变成Y。它的G，是在物流人员启动核数流程后变的'>下单</td></div> 
        <td {0}><div id='PB' title='当“下单”的状态由Y变成G时，“ 排班”的状态立刻由R变成Y。当此工单出现在生产例会结束报告时，“排班”的灯就立刻由Y变成G;'>排班</td></div> 
        <td {0}><div id='SC' title='而“生产”的灯就要立刻由R变成Y。在MFG启动工单结束流程后，“生产”的灯就要由Y变成G;'>生产</td></div> 
        <td {0}><div id='PB' title='入库”是在MFG启动工单结束流程后变的Y，而在发货时变成G,或者在工单关闭变成G。'>入库</td></div> 
        <td {0}>工单结束日期</td>
        <td {0}>实际交货量</td>
        <td {0}><div id='SD' title='最后一道工序成品（来源核数系统）、若有疑问请联系物流人员'>进入存量</td></div>
       </tr>", thStyle, gridtableStyle, thStyles, thStyleTo);
            string sql = string.Format(@"	 
 select * from (
 select *,预计交期=(select 预计交期 from Base_FolwGL where id=s.id),上机日期=(select 上机日期 from Base_FolwGL where id=s.id) from (
 select '0' lx, *,( select top 1 rkl=(select sum(进出数量) from PMC_WIP进出登记记录 where 生产计划ID=a.生产计划ID and 登记类型='入') from PMC_WIP生产计划 a where 是否关闭='是' and 产品型号=汉捷件码 and 工单号=s.工单号
 ORDER BY 工序 desc) as rkl  from (
 select ROW_NUMBER() OVER(ORDER BY  实际交期 asc,客户交期 asc)  as  '序号' ,*,(case when 技审='2'and 报价='2' and 开灯='2' and 排产='2' and 下单='2' and 排班='2' and 生产='2' and 入库='2' then '1' else '2' end) pc from 
 销售项目进度表 where ( id  in(select id from Base_FolwGL where 1=1 and (是否关闭<>'是' or 是否关闭 is null  )) or 
id in(select id from FLow_报价明细 where 汉捷PC not in (select 汉捷PC from Base_FolwGL)   ))  ) s where pc<>'1' and 排班=1 and (入库 is null or 入库<>1)

union

select '1' lx, *,( select top 1 rkl=(select sum(进出数量) from PMC_WIP进出登记记录 where 生产计划ID=a.生产计划ID and 登记类型='入') from PMC_WIP生产计划 a where 是否关闭='是' and 产品型号=汉捷件码 and 工单号=s.工单号
 ORDER BY 工序 desc) as rkl  from (
 select ROW_NUMBER() OVER(ORDER BY  实际交期 asc,客户交期 asc)  as  '序号' ,*,(case when 技审='2'and 报价='2' and 开灯='2' and 排产='2' and 下单='2' and 排班='2' and 生产='2' and 入库='2' then '1' else '2' end) pc from 
 销售项目进度表 where ( id  in(select id from Base_FolwGL where 1=1 and (是否关闭<>'是' or 是否关闭 is null  )) or 
id in(select id from FLow_报价明细 where 汉捷PC not in (select 汉捷PC from Base_FolwGL)   ))  ) s where pc<>'1'  and  (排班<>1 or 排班 is null) and (入库 is null or 入库<>1)

union 

select '2' lx, *,( select top 1 rkl=(select sum(进出数量) from PMC_WIP进出登记记录 where 生产计划ID=a.生产计划ID and 登记类型='入') from PMC_WIP生产计划 a where 是否关闭='是' and 产品型号=汉捷件码 and 工单号=s.工单号
 ORDER BY 工序 desc) as rkl  from (
 select ROW_NUMBER() OVER(ORDER BY  实际交期 asc,客户交期 asc)  as  '序号' ,*,(case when 技审='2'and 报价='2' and 开灯='2' and 排产='2' and 下单='2' and 排班='2' and 生产='2' and 入库='2' then '1' else '2' end) pc from 
 销售项目进度表 where ( id  in(select id from Base_FolwGL where 1=1 and (是否关闭<>'是' or 是否关闭 is null  )) or 
id in(select id from FLow_报价明细 where 汉捷PC not in (select 汉捷PC from Base_FolwGL)   ))  ) s where pc<>'1' and 入库=1

union

select '3' ,*,( select top 1 rkl=(select sum(进出数量) from PMC_WIP进出登记记录 where 生产计划ID=a.生产计划ID and 登记类型='入') from PMC_WIP生产计划 a where 是否关闭='是' and 产品型号=汉捷件码 and 工单号=s.工单号
 ORDER BY 工序 desc) as rkl  from (
 select ROW_NUMBER() OVER(ORDER BY  实际交期 asc,客户交期 asc)  as  '序号' ,*,(case when 技审='2'and 报价='2' and 开灯='2' and 排产='2' and 下单='2' and 排班='2' and 生产='2' and 入库='2' then '1' else '2' end) pc from 
 销售项目进度表 where ( id  in(select id from Base_FolwGL where 1=1 and (是否关闭<>'是' or 是否关闭 is null  )) or 
id in(select id from FLow_报价明细 where 汉捷PC not in (select 汉捷PC from Base_FolwGL)   ))  ) s where pc='1' 

) s
) t
order by lx asc,上机日期 asc");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ssb.Append("<tr  align='center'>");
                    ssb.Append("<td " + tdStyle + ">" + dt.Rows[i]["序号"].ToString() + "</td>");
                    ssb.Append("<td " + tdStyle + ">" + dt.Rows[i]["客户名"].ToString() + "</td>");
                    ssb.Append("<td " + tdStyle + ">" + dt.Rows[i]["项目号"].ToString() + "</td>");
                    ssb.Append("<td " + tdStyle + ">" + dt.Rows[i]["客户件号"].ToString() + "</td>");
                    ssb.Append("<td " + tdStyle + ">" + dt.Rows[i]["订单量"].ToString() + "</td>");
                    if (dt.Rows[i]["预计交期"].ToString() != "" && dt.Rows[i]["预计交期"].ToString() != "&nbsp;")
                    {
                        if (dt.Rows[i]["实际交期"].ToString() != "" && dt.Rows[i]["实际交期"].ToString() != "&nbsp;")
                        {
                            ssb.Append("<td " + tdStyle + ">" + Convert.ToDateTime(dt.Rows[i]["预计交期"]).ToString("yyyy-MM-dd") + "</td>");
                        }
                        else
                        {
                            if (Convert.ToDateTime(dt.Rows[i]["预计交期"]) < Convert.ToDateTime(DateTime.Now.ToShortDateString()))
                            {
                                ssb.Append("<td " + tdNewStyle + ">" + Convert.ToDateTime(dt.Rows[i]["预计交期"]).ToString("yyyy-MM-dd") + "</td>");
                            }
                            else if (Convert.ToDateTime(dt.Rows[i]["预计交期"]) == Convert.ToDateTime(DateTime.Now.ToShortDateString()))
                            {
                                ssb.Append("<td " + tdNew2Style + ">" + Convert.ToDateTime(dt.Rows[i]["预计交期"]).ToString("yyyy-MM-dd") + "</td>");
                            }
                            else
                            {
                                ssb.Append("<td " + tdStyle + ">" + Convert.ToDateTime(dt.Rows[i]["预计交期"]).ToString("yyyy-MM-dd") + "</td>");
                            }
                        }
                    }
                    else
                    {
                        ssb.Append("<td " + tdStyle + ">" + dt.Rows[i]["客户交期"].ToString() + "</td>");
                    }

                    ssb.Append("<td " + tdStyle + ">" + dt.Rows[i]["汉捷件码"].ToString() + "</td>");
                    if (dt.Rows[i]["上机日期"].ToString() != "" && dt.Rows[i]["上机日期"].ToString() != "&nbsp;")
                    {
                        ssb.Append("<td " + tdStyle + ">" + Convert.ToDateTime(dt.Rows[i]["上机日期"]).ToString("yyyy-MM-dd") + "</td>");
                    }
                    else
                    {
                        ssb.Append("<td " + tdStyle + ">N/A</td>");
                    }
                    //ssb.Append(HtmlList(dt.Rows[i]["技审"].ToString()));
                    //ssb.Append(HtmlList(dt.Rows[i]["报价"].ToString()));
                    //ssb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["技审"].ToString() + "</td>");
                    //  ssb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["报价"].ToString() + "</td>");
                    if (dt.Rows[i]["报价"].ToString() == "2")
                    {
                        ssb.Append("<td " + tdStyle + ">" + dt.Rows[i]["销售单号"].ToString() + "</td>");
                    }
                    else
                    {
                        ssb.Append("<td " + tdStyle + "></td>");
                    }
                    ssb.Append(HtmlList(dt.Rows[i]["开灯"].ToString()));
                    //ssb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["开灯"].ToString() + "</td>");
                    ssb.Append("<td " + tdStyle + ">" + dt.Rows[i]["工单号"].ToString() + "</td>");
                    ssb.Append(HtmlList(dt.Rows[i]["排产"].ToString()));
                    ssb.Append(HtmlList(dt.Rows[i]["下单"].ToString()));
                    ssb.Append(HtmlList(dt.Rows[i]["排班"].ToString()));
                    ssb.Append(HtmlList(dt.Rows[i]["生产"].ToString()));
                    ssb.Append(HtmlList(dt.Rows[i]["入库"].ToString()));
                    //ssb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["排产"].ToString() + "</td>");
                    //ssb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["生产"].ToString() + "</td>");
                    //ssb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["入库"].ToString() + "</td>");
                    if (dt.Rows[i]["实际交期"].ToString() != "" && dt.Rows[i]["实际交期"].ToString() != "&nbsp;")
                    {
                        ssb.Append("<td " + tdStyle + ">" + Convert.ToDateTime(dt.Rows[i]["实际交期"]).ToString("yyyy-MM-dd") + "</td>");
                    }
                    else
                    {
                        ssb.Append("<td " + tdStyle + ">" + dt.Rows[i]["实际交期"].ToString() + "</td>");
                    }
                    ssb.Append("<td " + tdStyle + ">" + dt.Rows[i]["实际交货量"].ToString() + "</td>");

                    int rkl = Convert.ToInt32(dt.Rows[i]["rkl"].ToString()==""?"0": dt.Rows[i]["rkl"].ToString()) -Convert.ToInt32(dt.Rows[i]["实际交货量"].ToString() == "" ? "0" : dt.Rows[i]["实际交货量"].ToString());
                    if (dt.Rows[i]["工单号"].ToString() == "08110016")
                    {
                        rkl = 0;
                    }
                    rkl = rkl < 0 ? 0 : rkl;
                    if (dt.Rows[i]["入库"].ToString() != "2")
                    {
                        ssb.Append("<td " + tdStyle + "></td>");
                    }
                    else
                    {
                        ssb.Append("<td " + tdStyle + ">" + rkl.ToString().Replace(".00000", "") + "</td>");
                    }
                    ssb.Append("</tr>");
                }
                ssb.AppendFormat("</table>");
            }
            return Content(new JsonMessage { Message = ssb.ToString() }.ToString());
        }

        public ActionResult LHtmlShowSD()
        {
            StringBuilder ssb = new StringBuilder();
            string thStyle = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #dedede;
                        width:1%;'";
           
            string thStyles = @"style=' border-width: 1px;
                             padding: -3px;
 font-size:10px;
                        border-style: solid;
                        border-color: #666666;
                        background-color:yellow;
                        width:2%;'";
            string thStyleTo = @"style=' border-width: 1px;
                        padding: -3px;
                       font-size:10px;
                        border-style: solid;
                        border-color: #666666;
                        background-color:yellow;
                        width:1%;'";
            string gridtableStyle = @"style=' font-family: verdana,arial,sans-serif;
    padding: 4px;
                          font-size:11px;
                          color:#333333;
                          border-width: 1px;
                          border-color: #666666;
                          border-collapse: collapse;'";
            string tdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;'";
            string b2 = string.Format(@"
select (select count(*) pb from 销售项目进度表 where ( id  in(select id from Base_FolwGL where 1=1 and (是否关闭<>'是' or 是否关闭 is null  )) 
or id in(select id from FLow_报价明细 where 汉捷PC not in (select 汉捷PC from Base_FolwGL)    )) and 排班=1) pb,(select count(*) pb from 销售项目进度表 where ( id  in(select id from Base_FolwGL where 1=1 and (是否关闭<>'是' or 是否关闭 is null  )) 
or id in(select id from FLow_报价明细 where 汉捷PC not in (select 汉捷PC from Base_FolwGL)    )) and 生产=3) sc,(select count(*) pb from 销售项目进度表 where ( id  in(select id from Base_FolwGL where 1=1 and (是否关闭<>'是' or 是否关闭 is null  )) 
or id in(select id from FLow_报价明细 where 汉捷PC not in (select 汉捷PC from Base_FolwGL)    )) and 入库=1) rk,(select count(*) pb from 销售项目进度表 where ( id  in(select id from Base_FolwGL where 1=1 and (是否关闭<>'是' or 是否关闭 is null  )) 
or id in(select id from FLow_报价明细 where 汉捷PC not in (select 汉捷PC from Base_FolwGL)    )) and 下单=1) xd
");
            DataTable ts = DataFactory.Database().FindTableBySql(b2);
            //            ssb.AppendFormat(@"<table {1}><tr>
            //<td {0}>目前（" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "）的·统计</td><td " + thyS + "></td><td ></td><td ></td></tr><tr><td {0}>1、可下单的工单数：</td><td " + thyS + ">" + Convert.ToInt32(ts.Rows[0]["xd"]).ToString() + "</td><td ></td><td ></td></tr><tr><td {0}>2、可排班、尚未上生产的工单数：</td><td " + thyS + ">" + Convert.ToInt32(0).ToString() + "</td><td ></td><td ></td></tr><tr><td {0}>3、生产线上正在运行的工单数：</td><td " + thyS + ">" + Convert.ToInt32(0).ToString() + "</td><td ></td><td ></td></tr><tr><td {0}>4、等待出货的工单数：</td><td " + thyS + ">" + Convert.ToInt32(0).ToString() + "</td><td ></td><td ></td></tr></table>", thSS, gridtableStyle);
            ssb.AppendFormat(@"<table id='freezedivTable' {1} ><tr align='center'>
        <td  {0} colspan='10'>进展状态（销售）</td>
       <td {0}  colspan='4'>进展状态（PMC）</td>
        <td {0} colspan='3'>进展状态（MFG）</td>
        <td {0} colspan='3'>结果（物流）</td>
        </tr>
    <tr align='center'>
        <td {0}>序号</td>
        <td {0}>客户名</td>
        <td {0}>项目号</td>
        <td {0}>客户件号</td>
        <td {0}>订单量</td>
        <td {0}>客户交期</td>
        <td {0}>汉捷件码</td>
        <td {0}><div id='JS' title='“技审”是销售在启动“报价”时连带自动启动的。所以，它们都两个状态：Y和G。“报价”在报价流程结束时，其状态就变成G；技审”是“技术评审”的缩写。工程部（Gary）将技术评审单上传到公共盘时，它的Y就变成G'>技审</td></div> 
        <td {0}><div id='BJ' title='报价”在报价流程结束时，其状态就变成G'>报价</td></div> 
        <td {0}>销售单号</td>
        <td {0}><div id='KD' title='开灯”是·指工单的开灯程序；它在开灯事项0变为绿灯时，它就会由R变成Y。在事项10.1变成绿色时，它就会由Y变成G；'>开灯</td></div> 
        <td {0}>工单号</td>
        <td {0}><div id='PC' title='排产”的Y是在“开灯”的状态是在开灯事项3.2变成绿灯时，由R变成Y。在OP40的排产安排结束时，其状态由Y变成G；'>排产</td></div>                                  
        <td {0}><div id='XD' title='当“开灯”的状态由Y变成G时，“下单”的状态由R变成Y。它的G，是在物流人员启动核数流程后变的'>下单</td></div> 
        <td {0}><div id='PB' title='当“下单”的状态由Y变成G时，“ 排班”的状态立刻由R变成Y。当此工单出现在生产例会结束报告时，“排班”的灯就立刻由Y变成G;'>排班</td></div> 
        <td {0}><div id='SC' title='而“生产”的灯就要立刻由R变成Y。在MFG启动工单结束流程后，“生产”的灯就要由Y变成G;'>生产</td></div> 
        <td {0}><div id='PB' title='入库”是在MFG启动工单结束流程后变的Y，而在发货时变成G,或者在工单关闭变成G。'>入库</td></div> 
        <td {0}>工单结束日期</td>
        <td {0}>实际交货量</td>
        <td {0}>进入存量</td>
       </tr>", thStyle, gridtableStyle, thStyles, thStyleTo);
            string sql = string.Format(@"		  select * from (
select '1' lx, * from (
 select ROW_NUMBER() OVER(ORDER BY  实际交期 asc,客户交期 asc)  as  '序号'  ,( RIGHT('0'+CAST( Year(实际交期) AS nvarchar(50)),4)+'-'+RIGHT('0'+CAST( MONTH(实际交期) AS nvarchar(50)),2)+'-'+RIGHT('0'+CAST( day(实际交期) AS nvarchar(50)),2)) gdjs ,( RIGHT('0'+CAST( Year(客户交期) AS nvarchar(50)),4)+'-'+RIGHT('0'+CAST( MONTH(客户交期) AS nvarchar(50)),2)+'-'+RIGHT('0'+CAST( day(客户交期) AS nvarchar(50)),2)) khjq ,( RIGHT('0'+CAST( Year(实际交期) AS nvarchar(50)),4)+'-'+RIGHT('0'+CAST( MONTH(实际交期) AS nvarchar(50)),2)+'-'+RIGHT('0'+CAST( day(实际交期) AS nvarchar(50)),2)) sjjq ,* from 
 销售项目进度表   ) s where 1=1  and 入库='2' 

) s where CONVERT(varchar(10),CONVERT(datetime, gdjs)+3,120)<CONVERT(varchar(10),GETDATE(),120) 
order by gdjs desc ");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ssb.Append("<tr  align='center'>");
                    ssb.Append("<td " + tdStyle + ">" + (i + 1).ToString() + "</td>");
                    ssb.Append("<td " + tdStyle + ">" + dt.Rows[i]["客户名"].ToString() + "</td>");
                    ssb.Append("<td " + tdStyle + ">" + dt.Rows[i]["项目号"].ToString() + "</td>");
                    ssb.Append("<td " + tdStyle + ">" + dt.Rows[i]["客户件号"].ToString() + "</td>");
                    ssb.Append("<td " + tdStyle + ">" + dt.Rows[i]["订单量"].ToString() + "</td>");
                    if (dt.Rows[i]["客户交期"].ToString() != "" && dt.Rows[i]["客户交期"].ToString() != "&nbsp;")
                    {
                        ssb.Append("<td " + tdStyle + ">" + Convert.ToDateTime(dt.Rows[i]["khjq"]).ToString("yyyy-MM-dd") + "</td>");
                    }
                    else
                    {
                        ssb.Append("<td " + tdStyle + ">" + dt.Rows[i]["khjq"].ToString() + "</td>");
                    }

                    ssb.Append("<td " + tdStyle + ">" + dt.Rows[i]["汉捷件码"].ToString() + "</td>");
                    ssb.Append(HtmlList(dt.Rows[i]["技审"].ToString()));
                    ssb.Append(HtmlList(dt.Rows[i]["报价"].ToString()));
                    //ssb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["技审"].ToString() + "</td>");
                    //  ssb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["报价"].ToString() + "</td>");
                    if (dt.Rows[i]["报价"].ToString() == "2")
                    {
                        ssb.Append("<td " + tdStyle + ">" + dt.Rows[i]["销售单号"].ToString() + "</td>");
                    }
                    else
                    {
                        ssb.Append("<td " + tdStyle + "></td>");
                    }
                    ssb.Append(HtmlList(dt.Rows[i]["开灯"].ToString()));
                    //ssb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["开灯"].ToString() + "</td>");
                    ssb.Append("<td " + tdStyle + ">" + dt.Rows[i]["工单号"].ToString() + "</td>");
                    ssb.Append(HtmlList(dt.Rows[i]["排产"].ToString()));
                    ssb.Append(HtmlList(dt.Rows[i]["下单"].ToString()));
                    ssb.Append(HtmlList(dt.Rows[i]["排班"].ToString()));
                    ssb.Append(HtmlList(dt.Rows[i]["生产"].ToString()));
                    ssb.Append(HtmlList(dt.Rows[i]["入库"].ToString()));
                    //ssb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["排产"].ToString() + "</td>");
                    //ssb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["生产"].ToString() + "</td>");
                    //ssb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["入库"].ToString() + "</td>");
                    if (dt.Rows[i]["实际交期"].ToString() != "" && dt.Rows[i]["实际交期"].ToString() != "&nbsp;")
                    {
                        ssb.Append("<td " + tdStyle + ">" + Convert.ToDateTime(dt.Rows[i]["sjjq"]).ToString("yyyy-MM-dd") + "</td>");
                    }
                    else
                    {
                        ssb.Append("<td " + tdStyle + ">" + dt.Rows[i]["sjjq"].ToString() + "</td>");
                    }
                    ssb.Append("<td " + tdStyle + ">" + dt.Rows[i]["实际交货量"].ToString() + "</td>");
                    ssb.Append("<td " + tdStyle + ">" + dt.Rows[i]["库存量"].ToString().Replace(".00000", "") + "</td>");
                    ssb.Append("</tr>");
                }
                ssb.AppendFormat("</table>");
            }
            return Content(new JsonMessage { Message = ssb.ToString() }.ToString());
        }
        public string HtmlList(string name)
        {
            string tdStyle = "";
            StringBuilder ssb = new StringBuilder();
            string img = "<font style='background-color:red;color:white;font-weight:bold;'>R</font>";
            string imgto = "<font style='background-color:green;color:white;font-weight:bold;'>G</font>";
            string imgtoo = "<font style='background-color:Yellow;color:black;font-weight:bold;'>Y</font>";
            string ismgto = "<font style='background-color:blue;color:white;font-weight:bold;'>B</font>";
            switch (name)
            {
                case "3"://蓝，暂停
                    tdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
                        background-color: blue;'";
                    ssb.AppendFormat("<td {1}>{0}</td>", ismgto, tdStyle);
                    break;
                case "2"://绿，已同意
                    tdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
                        background-color: green;'";
                    ssb.AppendFormat("<td {1}>{0}</td>", imgto, tdStyle);
                    break;

                case "1"://黄，申请中
                    tdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
                        background-color: yellow;'";
                    ssb.AppendFormat("<td {1}>{0}</td>", imgtoo, tdStyle);
                    break;
                default:
                    tdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
                        background-color: red;'";
                    ssb.AppendFormat("<td {1}>{0}</td>", img, tdStyle);
                    break;
            }
            return ssb.ToString();
        }

        public ActionResult ZDMGD()
        {
            return View();
        }

        public ActionResult SubZDFrom(PMC_ProductionGreenLight entity, PMC_ProStateALL ppsall, string KeyValue)
        {
            try
            {
                PMC_ProductionGreenLight ins = new PMC_ProductionGreenLight();

                PMC_ProState st = new PMC_ProState();
                #region 默认值2
                st.qdkd = "申请中";
                st.drawing = "申请中";
                st.mbom = "申请中";
                st.gyfb = "申请中";
                st.procedures = "申请中";
                st.pfmea = "申请中";
                st.jmqad = "申请中";
                st.gngg = "申请中";
                st.gng = "申请中";
                st.xdd = "申请中";
                st.ddjqad = "申请中";
                st.materials = "申请中";
                st.qadpmc = "申请中";
                st.staff = "申请中";
                st.environment = "申请中";
                st.safety = "申请中";
                st.equipment = "申请中";
                st.kjrpc = "申请中";
                #endregion

                #region 赋值1
                if (entity.qdkd == 1)
                {
                    ins.qdkd = 1;
                }
                if (entity.drawing == 1)
                {
                    ins.drawing = 1;
                }
                if (entity.mbom == 1)
                {
                    ins.mbom = 1;
                }
                if (entity.gyfb == 1)
                {
                    ins.gyfb = 1;
                }
                if (entity.procedures == 1)
                {
                    ins.procedures = 1;
                }
                if (entity.pfmea == 1)
                {
                    ins.pfmea = 1;
                }
                if (entity.jmqad == 1)
                {
                    ins.jmqad = 1;
                }
                if (entity.gngg == 1)
                {
                    ins.gngg = 1;
                }
                if (entity.gng == 1)
                {
                    ins.gng = 1;
                }
                if (entity.xdd == 1)
                {

                    ins.xdd = 1;
                }
                if (entity.ddjqad == 1)
                {

                    ins.ddjqad = 1;
                }
                if (entity.materials == 1) { ins.materials = 1; }
                if (entity.qadpmc == 1) { ins.qadpmc = 1; }
                if (entity.staff == 1) { ins.staff = 1; }
                if (entity.environment == 1) { ins.environment = 1; }
                if (entity.safety == 1) { ins.safety = 1; }
                if (entity.equipment == 1) { ins.equipment = 1; }
                if (entity.kjrpc == 1) { ins.kjrpc = 1; }

                #endregion
                string sql = string.Format(@"
		update PMC_ProductionGreenLight set qdkd='{0}',
drawing='{1}',
mbom='{2}',
gyfb='{3}',
procedures='{4}',
pfmea='{5}',
jmqad='{6}',
gngg='{7}',
gng='{8}',
xdd='{9}',
ddjqad='{10}',
materials='{11}',
qadpmc='{12}',
staff='{13}',
environment='{14}',
safety='{15}',
equipment='{16}',
kjrpc='{17}' where id='{18}'", ins.qdkd,
        ins.drawing,
        ins.mbom,
        ins.gyfb,
        ins.procedures,
        ins.pfmea,
        ins.jmqad,
        ins.gngg,
        ins.gng,
        ins.xdd,
        ins.ddjqad,
        ins.materials,
        ins.qadpmc,
        ins.staff,
        ins.environment,
        ins.safety,
        ins.equipment,
        ins.kjrpc, KeyValue);
                DataFactory.Database().FindTableBySql(sql);

                #region 赋值2
                if (entity.qdkd == 1)
                {
                    st.qdkd = "已同意";
                }
                if (entity.drawing == 1)
                {
                    st.drawing = "已同意";
                }
                if (entity.mbom == 1)
                {
                    st.mbom = "已同意";
                }
                if (entity.gyfb == 1)
                {
                    st.gyfb = "已同意";
                }
                if (entity.procedures == 1)
                {
                    st.procedures = "已同意";
                }
                if (entity.pfmea == 1)
                {
                    st.pfmea = "已同意";
                }
                if (entity.jmqad == 1)
                {
                    st.jmqad = "已同意";
                }
                if (entity.gngg == 1)
                {
                    st.gngg = "已同意";
                }
                if (entity.gng == 1)
                {
                    st.gng = "已同意";
                }
                if (entity.xdd == 1)
                {

                    st.xdd = "已同意";
                }
                if (entity.ddjqad == 1)
                {

                    st.ddjqad = "已同意";
                }
                if (entity.materials == 1) { st.materials = "已同意"; }
                if (entity.qadpmc == 1) { st.qadpmc = "已同意"; }
                if (entity.staff == 1) { st.staff = "已同意"; }
                if (entity.environment == 1) { st.environment = "已同意"; }
                if (entity.safety == 1) { st.safety = "已同意"; }
                if (entity.equipment == 1) { st.equipment = "已同意"; }
                if (entity.kjrpc == 1) { st.kjrpc = "已同意"; ; }
                #endregion
                sql = string.Format(@"
		update PMC_ProState set qdkd='{0}',
drawing='{1}',
mbom='{2}',
gyfb='{3}',
procedures='{4}',
pfmea='{5}',
jmqad='{6}',
gngg='{7}',
gng='{8}',
xdd='{9}',
ddjqad='{10}',
materials='{11}',
qadpmc='{12}',
staff='{13}',
environment='{14}',
safety='{15}',
equipment='{16}',
kjrpc='{17}' where Sid='{18}'", st.qdkd,
        st.drawing,
        st.mbom,
        st.gyfb,
        st.procedures,
        st.pfmea,
        st.jmqad,
        st.gngg,
        st.gng,
        st.xdd,
        st.ddjqad,
        st.materials,
        st.qadpmc,
        st.staff,
        st.environment,
        st.safety,
        st.equipment,
        st.kjrpc, KeyValue);
                DataFactory.Database().FindTableBySql(sql);
                if (entity.kjrpc == 1)
                {
                    string text = string.Format(@"select * from PMC_ProductionGreenLight where id='{0}'", KeyValue);
                    DataTable sqsdt = DataFactory.Database().FindTableBySql(text);
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Peter.Tang@herm-archer.com", "allan.zhu@herm-archer.com",
                                 "kyle.sun@herm-archer.com",  "Judy.Sheng@herm-archer.com",
                                "Liufu.Pan@herm-archer.com","lingxian.shen@herm-archer.com","mike.wang@herm-archer.com","lingxian.shen@herm-archer.com","PMC@herm-archer.com", "lan.ji@herm-archer.com"
                           }, null, new List<string> { "kyle.sun@herm-archer.com" }, null,
                               "完成通知-工单开灯（" + DateTime.Now.ToString("yyyyMMdd") + "）", "销售单号为:" + sqsdt.Rows[0]["salesord"].ToString() + "、HAT件码为" + sqsdt.Rows[0]["itemnum"].ToString() + " 、客户:" + sqsdt.Rows[0]["custemname"].ToString() + "<br/>  已经通过开灯。系统自动流转到生产排产、物流核数系统中。");
                }
                return Content(new JsonMessage { Success = true, Code = "1", Message = "编辑成功！" }.ToString());
            }
            catch (Exception e)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "编辑失败！" + e.ToString() }.ToString());
            }
        }
        public ActionResult ImportExcelDialog()
        {
            return View();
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
                    string filename = Guid.NewGuid().ToString() + ".xls";
                    if (fullname.EndsWith(".xlsx"))
                    {
                        filename = Guid.NewGuid().ToString() + ".xlsx";
                    }
                    if (file != null && file.FileName != "")
                    {
                        if (!System.IO.Directory.Exists(Server.MapPath("~/Resource/HR/UploadFile/ImportExcel")))
                        {
                            System.IO.Directory.CreateDirectory(Server.MapPath("~/Resource/HR/UploadFile/ImportExcel"));
                        }
                        string msg = UploadHelper.FileUpload(file, Server.MapPath("~/Resource/HR/UploadFile/ImportExcel/"), filename);
                    }
                    DataTable mmDT = ImportExcel.ExcelToDtByNonTitle(Server.MapPath("~/Resource/HR/UploadFile/ImportExcel/") + filename);
                    if (mmDT.Rows.Count > 0)
                    {
                        for (int i = 1; i < mmDT.Rows.Count; i++)
                        {
                            if (mmDT.Rows[i][0].ToString() != "" && mmDT.Rows[i][1].ToString() != "")
                            {
                                string sql = string.Format(@"	update PMC_ProductionGreenLight set custemname='{0}',khjq='{1}',jlsl='{2}',Ordertype='{3}',Prioritylevel='{4}',yjtime='{5}',TimeDS='{6}',tsjs='{7}' where salesord='{8}' and itemnum='{9}'", mmDT.Rows[i][2].ToString(), mmDT.Rows[i][3].ToString(), mmDT.Rows[i][4].ToString(), mmDT.Rows[i][6].ToString(), mmDT.Rows[i][7].ToString(), mmDT.Rows[i][8].ToString(), mmDT.Rows[i][9].ToString(), mmDT.Rows[i][10].ToString(), mmDT.Rows[i][0].ToString(), mmDT.Rows[i][1].ToString());
                                DataFactory.Database().FindTableBySql(sql);
                            }

                        }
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
        public ActionResult DownloadProductionOrderNumberExcel(string number)
        {

            string sql = string.Format(@"
update PMC_ProductionGreenLight set SaleNum=NULL where SaleNum='&nbsp;'
select salesord,itemnum,custemname,khjq,jlsl,SaleNum,Ordertype,Prioritylevel,yjtime,TimeDS,tsjs
	 from (
select id,salesord,custemname,TimeDS,itemnum,khjq,jlsl,tsjs,yjtime,process,Ordertype,Prioritylevel,SaleNum,staffremark,materialsremark,equipmentremark,pfmearemark,
	gngremark,environmentremark,safetyremark,drawingremark,proceduresremark,ddjqadremark,gyfbremark,mbomremark,jmqadremark,xddremark,qdkdremark,qadpmcremark,gnggremark,kjrpcremark,
(SELECT isnull( DATEDIFF( Minute,isnull( qdkdtime,null),isnull(equipmentendtime,GETDATE()))/60,0)) as zhs,
			(SELECT isnull( DATEDIFF( Minute,isnull( qdkdtime,null),isnull(qdkdendtime,GETDATE()))/60,0)) as qdk,
	 (SELECT isnull( DATEDIFF( Minute,isnull( stafftime,null),isnull( staffendtime,GETDATE()))/60,0)) as sta,
	  (SELECT isnull( DATEDIFF( Minute,isnull( materialstime,null),isnull( materialsendtime,GETDATE()))/60,0)) as mat,
	  (SELECT isnull( DATEDIFF( Minute,isnull( equipmenttime,null),isnull( equipmentendtime,GETDATE()))/60,0)) as equ,
	  (SELECT isnull( DATEDIFF( Minute,isnull( pfmeatime,null),isnull( pfmeaendtime,GETDATE()))/60,0)) as pfm,
	(SELECT isnull( DATEDIFF( Minute,isnull( gngtime,null),isnull( gngendtime,GETDATE()))/60,0)) as gg,
	(SELECT isnull( DATEDIFF( Minute,isnull( gnggtime,null),isnull( gnggendtime,GETDATE()))/60,0)) as ggn,
	    (SELECT isnull( DATEDIFF( Minute,isnull( environmenttime,null),isnull( environmenttime,GETDATE()))/60,0)) as env,
	    (SELECT isnull( DATEDIFF( Minute,isnull( safetytime,null),isnull( safetyendtime,GETDATE()))/60,0)) as saf,
	    (SELECT isnull( DATEDIFF( Minute,isnull( drawingtime,null),isnull( drawingendtime,GETDATE()))/60,0)) as dra,
	    (SELECT isnull( DATEDIFF( Minute,isnull( procedurestime,null),isnull( proceduresendtime,GETDATE()))/60,0)) as pro,
	    (SELECT isnull( DATEDIFF( Minute,isnull( ddjqadtime,null),isnull(ddjqadendtime,GETDATE()))/60,0)) as ddj,
		(SELECT isnull( DATEDIFF( Minute,isnull( gyfbtime,null),isnull(gyfbendtime,GETDATE()))/60,0)) as gyf,
		(SELECT isnull( DATEDIFF( Minute,isnull( mbomtime,null),isnull(mbomendtime,GETDATE()))/60,0)) as mbo,
		(SELECT isnull( DATEDIFF( Minute,isnull( jmqadtime,null),isnull(jmqadendtime,GETDATE()))/60,0)) as jmq,
		(SELECT isnull( DATEDIFF( Minute,isnull( xddtime,null),isnull(xddendtime,GETDATE()))/60,0)) as xxd,
		(SELECT isnull( DATEDIFF( Minute,isnull( qadpmctime,null),isnull(qadpmcendtime,GETDATE()))/60,0)) as qadc,
		(SELECT isnull( DATEDIFF( Minute,isnull( kjrpctime,null),isnull(kjrpcendtime,GETDATE()))/60,0)) as kjrpcc,
 case when (select staffALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
  	 case    when staff=1 and (select staff from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when staff=1 and (select staff from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when staff=0  then 0  --红
		  when staff=1 and (select staff from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end  END as staff,
		  case when (select materialsALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
		  case    when materials=1 and (select materials from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when materials=1 and (select materials from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when materials=0  then 0  --红
		  when materials=1 and (select materials from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as materials,
		  case when (select equipmentALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
 	  case    when equipment=1 and (select equipment from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when equipment=1 and (select equipment from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when equipment=0  then 0  --红
		  when equipment=1 and (select equipment from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as equipment,
		  case when (select pfmeaALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
       case    when pfmea=1 and (select pfmea from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when pfmea=1 and (select pfmea from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when pfmea=0  then 0  --红
		  when pfmea=1 and (select pfmea from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as pfmea,
		  case when (select gngALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
      case    when gng=1 and (select gng from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when gng=1 and (select gng from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when gng=0  then 0  --红
		  when gng=1 and (select gng from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as gng,
		  case when (select gnggALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
		        case    when gngg=1 and (select gngg from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when gngg=1 and (select gngg from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when gngg=0  then 0  --红
		  when gngg=1 and (select gngg from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as gngg,
		  case when (select environmentALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
 case    when environment=1 and (select environment from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when environment=1 and (select environment from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when environment=0  then 0  --红
		  when environment=1 and (select environment from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as environment,	
		  case when (select safetyALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
      case    when safety=1 and (select safety from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when safety=1 and (select safety from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when safety=0  then 0  --红
		  when safety=1 and (select safety from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as safety,
		  case when (select drawingALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
         case    when drawing=1 and (select drawing from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when drawing=1 and (select drawing from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when drawing=0  then 0  --红
		  when drawing=1 and (select drawing from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as drawing,
		  case when (select proceduresALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
		       case    when procedures=1 and (select procedures from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when procedures=1 and (select procedures from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when procedures=0  then 0  --红
		  when procedures=1 and (select procedures from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as procedures,
		  case when (select ddjqadALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
 case    when ddjqad=1 and (select ddjqad from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when ddjqad=1 and (select ddjqad from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when ddjqad=0  then 0  --红
		  when ddjqad=1 and (select ddjqad from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as ddjqad,
		  case when (select gyfbALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
		  case    when gyfb=1 and (select gyfb from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when gyfb=1 and (select gyfb from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when gyfb=0  then 0  --红
		  when gyfb=1 and (select gyfb from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as gyfb,
		  case when (select mbomALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
 case    when mbom=1 and (select mbom from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when mbom=1 and (select mbom from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when mbom=0  then 0  --红
		  when mbom=1 and (select mbom from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as mbom,
		  case when (select jmqadALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
case    when jmqad=1 and (select jmqad from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when jmqad=1 and (select jmqad from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when jmqad=0  then 0  --红
		  when jmqad=1 and (select jmqad from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as jmqad,
		  case when (select xddALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
case    when xdd=1 and (select xdd from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when xdd=1 and (select xdd from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when xdd=0  then 0  --红
		  when xdd=1 and (select xdd from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as xdd,
		  case when (select qdkdALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
case    when qdkd=1 and (select qdkd from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when qdkd=1 and (select qdkd from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when qdkd=0  then 0  --红
		  when qdkd=1 and (select qdkd from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as qdkd,
		  case when (select qadpmcALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
case    when qadpmc=1 and (select qadpmc from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when qadpmc=1 and (select qadpmc from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when qadpmc=0  then 0  --红
		  when qadpmc=1 and (select qadpmc from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as qadpmc,
case when (select kjrpcALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
case    when kjrpc=1 and (select kjrpc from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when kjrpc=1 and (select kjrpc from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when kjrpc=0  then 0  --红
		  when kjrpc=1 and (select kjrpc from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as kjrpc,
case when  ( select tc.id from PMC_ProductionGreenLight tc
inner join PMC_ProState cf on tc.id=cf.Sid
where tc.staff=1 and tc.materials=1  and tc.equipment=1     and tc.pfmea =1  and tc.gng=1    and tc.environment=1   and tc.safety=1   and tc.drawing=1
and tc.procedures=1  and tc.ddjqad=1 and tc.gyfb=1 and tc.mbom=1 and tc.jmqad=1 and tc.qdkd=1 and  tc.xdd=1 and tc.qadpmc=1 and tc.kjrpc=1 and tc.gngg=1
 and cf.staff='已同意' and cf.materials='已同意'  and cf.equipment='已同意'     and cf.pfmea ='已同意'  and cf.gng='已同意'    and cf.environment='已同意'   and cf.safety='已同意'   and cf.drawing='已同意'
and cf.procedures='已同意'  and cf.ddjqad='已同意' and cf.gyfb='已同意' and cf.mbom='已同意' and cf.jmqad='已同意' and cf.xdd='已同意' and cf.qdkd='已同意' and cf.qadpmc='已同意' and cf.kjrpc='已同意'  and cf.gngg='已同意' and tc.id=b.id
  )!='' then 1 else 0 end as pcft
	  from [dbo].[PMC_ProductionGreenLight] b where 1=1  and state <> '1' ) gt where 1=1     and pcft = 0");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            #region 下载
            try
            {
                Dictionary<int[], DataTable> intDic = new Dictionary<int[], DataTable>();
                string name = "开灯数据" + DateTime.Now.ToString("yyyyMMddmmss");
                intDic.Add(new int[] { 1, 0 }, dt);
                //读取本地模板并复制一份到客户端下载路径
                FileInfo newFileInfo = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\开灯模板.xls");
                string downFileNewPath = @"~\Resource\Document\PMC\" + name + @".xls";
                string absoluteFileName = AppDomain.CurrentDomain.BaseDirectory + @"\Resource\Document\PMC\" + name + @".xls";
                newFileInfo.CopyTo(absoluteFileName, true);
                //DeriveExcel.DataToExcel(absoluteFileName, stringDic, null);
                DeriveExcel.DataToExcelAutoSheet(absoluteFileName, "Sheet1", null, intDic);
                //使用流向前端响应
                FileStream fs = new FileStream(absoluteFileName, FileMode.Open);
                return File(fs, "application/vnd.ms-excel", Url.Encode(name + ".xls"));
            }
            catch (Exception )
            {
                throw;
            }
            #endregion
        }


        public ActionResult HtmlShow8D(string keyvalue)
        {
            string fileNewPath = ""; //文件拷贝的目标路径
            string name = "8D追踪进度表" + DateTime.Now.ToString("yyyyMMddhhmmss");
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\8D\" + name + ".xls";
            FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\8D追踪进度表.xls");
            fi.CopyTo(fileNewPath, true);
            string pjsql = "";
            DataTable dt8DMain = null;
            if (keyvalue != "")
            {
                pjsql = " and ( item62 like '%" + keyvalue + "%' or item72 like '%" + keyvalue + "%' )";
                //导出8D数据表
                StringBuilder sb8D = new StringBuilder(@"select item72,item23,item62,item4,item61,D3,D3CEO审批,D4预计完成,D4,D4CEO审批,D5预计完成,D5,D5CEO审批,D6预计完成,D6,D6CEO审批,D7预计完成,D7,D8预计完成,D8,item124,item185 from (
select (	select State from [10.2.50.27].FlowProd.dbo.Task where TskID=(select top 1 TskID from [10.2.50.27].FlowProd.dbo.Task_ArtIns where insid=a.insid
			order by tskid desc)) zts,item124,item185,item25,ITEM72,ITEM23,ITEM62,ITEM4=(select top 1 UserName from [10.2.50.27].FlowProd.dbo.Mem_GenInf where MemID=ITEM4),ITEM61,
             CASE WHEN ITEM14='toD3' THEN '进行中' ELSE '' END AS 'D3',
             CASE WHEN ITEM14='toD4' THEN '进行中' ELSE '' END AS 'D3CEO审批',
  ITEM104 as 'D4预计完成',
             CASE WHEN ITEM14='D3CEO审批结束' THEN '进行中' ELSE '' END AS 'D4',
             CASE WHEN ITEM14='toD5' THEN '进行中' ELSE '' END AS 'D4CEO审批',
  ITEM108 as 'D5预计完成',
             CASE WHEN ITEM14='D4CEO审批结束' THEN '进行中' ELSE '' END AS 'D5',
             CASE WHEN ITEM14='toD6' THEN '进行中' ELSE '' END AS 'D5CEO审批',
  ITEM111 as 'D6预计完成',
             CASE WHEN ITEM14='D5CEO审批结束' THEN '进行中' ELSE '' END AS 'D6',
             CASE WHEN ITEM14='toD7' THEN '进行中' ELSE '' END AS 'D6CEO审批',
  ITEM120 as 'D7预计完成',
             CASE WHEN ITEM14='D6CEO审批结束' THEN '进行中' ELSE '' END AS 'D7',
  ITEM123 as 'D8预计完成',
             CASE WHEN ITEM14='toD8' THEN '进行中' ELSE '' END AS 'D8'
            from [10.2.50.27].FlowProd.dbo.ART00451385707330521_Ins a WHERE ITEM14<>'作废' AND ITEM92 <> 'true' 
			
			 ) t where 1=1 " + pjsql + "  order by CONVERT( datetime,REPLACE(item25,'/','-')) desc");
                dt8DMain = DataFactory.Database().FindTableBySql(sb8D.ToString());
            }
            else
            {
                //导出8D数据表
                StringBuilder sb8D = new StringBuilder(@"select item72,item23,item62,item4,item61,D3,D3CEO审批,D4预计完成,D4,D4CEO审批,D5预计完成,D5,D5CEO审批,D6预计完成,D6,D6CEO审批,D7预计完成,D7,D8预计完成,D8,item124,item185 from (
select (	select State from [10.2.50.27].FlowProd.dbo.Task where TskID=(select top 1 TskID from [10.2.50.27].FlowProd.dbo.Task_ArtIns where insid=a.insid
			order by tskid desc)) zts,item124,item185,item25,ITEM72,ITEM23,ITEM62,ITEM4=(select top 1 UserName from [10.2.50.27].FlowProd.dbo.Mem_GenInf where MemID=ITEM4),ITEM61,
             CASE WHEN ITEM14='toD3' THEN '进行中' ELSE '' END AS 'D3',
             CASE WHEN ITEM14='toD4' THEN '进行中' ELSE '' END AS 'D3CEO审批',
  ITEM104 as 'D4预计完成',
             CASE WHEN ITEM14='D3CEO审批结束' THEN '进行中' ELSE '' END AS 'D4',
             CASE WHEN ITEM14='toD5' THEN '进行中' ELSE '' END AS 'D4CEO审批',
  ITEM108 as 'D5预计完成',
             CASE WHEN ITEM14='D4CEO审批结束' THEN '进行中' ELSE '' END AS 'D5',
             CASE WHEN ITEM14='toD6' THEN '进行中' ELSE '' END AS 'D5CEO审批',
  ITEM111 as 'D6预计完成',
             CASE WHEN ITEM14='D5CEO审批结束' THEN '进行中' ELSE '' END AS 'D6',
             CASE WHEN ITEM14='toD7' THEN '进行中' ELSE '' END AS 'D6CEO审批',
  ITEM120 as 'D7预计完成',
             CASE WHEN ITEM14='D6CEO审批结束' THEN '进行中' ELSE '' END AS 'D7',
  ITEM123 as 'D8预计完成',
             CASE WHEN ITEM14='toD8' THEN '进行中' ELSE '' END AS 'D8'
            from [10.2.50.27].FlowProd.dbo.ART00451385707330521_Ins a WHERE ITEM14<>'作废' AND ITEM92 <> 'true'
			 ) t   order by CONVERT( datetime,REPLACE(item25,'/','-')) desc");
                dt8DMain = DataFactory.Database().FindTableBySql(sb8D.ToString());
            }




            for (int i = 0; i < dt8DMain.Rows.Count; i++)
            {
                StringBuilder ss = new StringBuilder(string.Format(@"select ITEM72,ITEM23,ITEM25,ITEM85,ITEM10,ITEM14, UserName=(select top 1 UserName from [10.2.50.27].FlowProd.dbo.Mem_GenInf where MemID=task.memid) ,task.RootID ,pInf.Name , task.EndTime as IsEnd, DATEADD(S, CAST(task.StartTime AS BIGINT) / 1000 + 8 * 3600,
                        '1970-01-01 00:00:00') StartTime , 
                   DATEADD(S, CAST(case when task.EndTime = '0' then null else task.EndTime end AS BIGINT) / 1000 + 8 * 3600, 
                         '1970-01-01 00:00:00') EndTime 
FROM    [10.2.50.27].FlowProd.dbo.Task task 
INNER JOIN [10.2.50.27].FlowProd.dbo.Pro_GenInf pInf ON pInf.ProID = task.ProID
    INNER JOIN ( SELECT DISTINCT
	 task.RootID ,ITEM72,ITEM23,ITEM25,ITEM85,ITEM10,ITEM14
	 FROM   [10.2.50.27].FlowProd.dbo.Task task
	 INNER JOIN [10.2.50.27].FlowProd.dbo.Task tRoot ON tRoot.TskID = task.RootID
	 AND (tRoot.[State] = 'running' or tRoot.[State]='complete')
	 INNER JOIN [10.2.50.27].FlowProd.dbo.Task_ArtIns art ON art.TskID = task.TskID
	  INNER JOIN [10.2.50.27].FlowProd.dbo.ART00451385707330521_Ins ins ON ins.InsID = art.InsID  AND ins.ITEM72 IN('{0}') AND ITEM14<>'作废' AND ITEM92 <> 'true'
		       ) tInfo ON tInfo.RootID = task.RootID
			   WHERE   task.[Type] <> 'root' 	order by StartTime
			", dt8DMain.Rows[i]["ITEM72"].ToString()));

                List<DataSubDto> dt8D = DataFactory.Database().FindListBySql<DataSubDto>(ss.ToString());
                Hashtable ht = new Hashtable();
                foreach (var itemSon in dt8D)
                {
                    if (!ht.ContainsKey(itemSon.Name))
                    {
                        ht.Add(itemSon.Name, itemSon);
                    }
                    else
                    {
                        ht[itemSon.Name] = itemSon;
                    }
                }
                foreach (string itemSon in ht.Keys)
                {
                    for (int m = 0; m < dt8DMain.Columns.Count; m++)
                    {
                        if (((DataSubDto)ht[itemSon]).Name.ToLower() == dt8DMain.Columns[m].ColumnName.ToLower() && ((DataSubDto)ht[itemSon]).ITEM72 == dt8DMain.Rows[i]["ITEM72"].ToString())
                        {
                            dt8DMain.Rows[i][m] = ((DataSubDto)ht[itemSon]).EndTime;
                        }
                    }
                }
            }
            for (int i = 0; i < dt8DMain.Rows.Count; i++)
            {
                #region
                if (dt8DMain.Rows[i]["D3"].ToString() == "")
                {
                    dt8DMain.Rows[i]["D3CEO审批"] = "";
                    dt8DMain.Rows[i]["D4"] = "";
                    dt8DMain.Rows[i]["D4CEO审批"] = "";
                    dt8DMain.Rows[i]["D5"] = "";
                    dt8DMain.Rows[i]["D5CEO审批"] = "";
                    dt8DMain.Rows[i]["D6"] = "";
                    dt8DMain.Rows[i]["D6CEO审批"] = "";
                    dt8DMain.Rows[i]["D7"] = "";
                    dt8DMain.Rows[i]["D8"] = "";
                    continue;
                }
                if (dt8DMain.Rows[i]["D3CEO审批"].ToString() == "")
                {
                    dt8DMain.Rows[i]["D4"] = "";
                    dt8DMain.Rows[i]["D4CEO审批"] = "";
                    dt8DMain.Rows[i]["D5"] = "";
                    dt8DMain.Rows[i]["D5CEO审批"] = "";
                    dt8DMain.Rows[i]["D6"] = "";
                    dt8DMain.Rows[i]["D6CEO审批"] = "";
                    dt8DMain.Rows[i]["D7"] = "";
                    dt8DMain.Rows[i]["D8"] = "";
                    continue;
                }
                if (dt8DMain.Rows[i]["D4"].ToString() == "")
                {
                    dt8DMain.Rows[i]["D4CEO审批"] = "";
                    dt8DMain.Rows[i]["D5"] = "";
                    dt8DMain.Rows[i]["D5CEO审批"] = "";
                    dt8DMain.Rows[i]["D6"] = "";
                    dt8DMain.Rows[i]["D6CEO审批"] = "";
                    dt8DMain.Rows[i]["D7"] = "";
                    dt8DMain.Rows[i]["D8"] = "";
                    continue;
                }
                if (dt8DMain.Rows[i]["D4CEO审批"].ToString() == "")
                {
                    dt8DMain.Rows[i]["D5"] = "";
                    dt8DMain.Rows[i]["D5CEO审批"] = "";
                    dt8DMain.Rows[i]["D6"] = "";
                    dt8DMain.Rows[i]["D6CEO审批"] = "";
                    dt8DMain.Rows[i]["D7"] = "";
                    dt8DMain.Rows[i]["D8"] = "";
                    continue;
                }
                if (dt8DMain.Rows[i]["D5"].ToString() == "")
                {
                    dt8DMain.Rows[i]["D5CEO审批"] = "";
                    dt8DMain.Rows[i]["D6"] = "";
                    dt8DMain.Rows[i]["D6CEO审批"] = "";
                    dt8DMain.Rows[i]["D7"] = "";
                    dt8DMain.Rows[i]["D8"] = "";
                    continue;
                }
                if (dt8DMain.Rows[i]["D5CEO审批"].ToString() == "")
                {
                    dt8DMain.Rows[i]["D6"] = "";
                    dt8DMain.Rows[i]["D6CEO审批"] = "";
                    dt8DMain.Rows[i]["D7"] = "";
                    dt8DMain.Rows[i]["D8"] = "";
                    continue;
                }
                if (dt8DMain.Rows[i]["D6"].ToString() == "")
                {
                    dt8DMain.Rows[i]["D6CEO审批"] = "";
                    dt8DMain.Rows[i]["D7"] = "";
                    dt8DMain.Rows[i]["D8"] = "";
                    continue;
                }
                if (dt8DMain.Rows[i]["D6CEO审批"].ToString() == "")
                {
                    dt8DMain.Rows[i]["D7"] = "";
                    dt8DMain.Rows[i]["D8"] = "";
                    continue;
                }
                if (dt8DMain.Rows[i]["D7"].ToString() == "")
                {
                    dt8DMain.Rows[i]["D8"] = "";
                    continue;
                }


                #endregion
            }
            if (DataHelper.IsExistRows(dt8DMain))
            {
                //for (int i = 0; i < dt8DMain.Rows.Count; i++)
                //{
                //    if (dt8DMain.Rows[i]["D7"].ToString() != "")
                //    {
                //        dt8DMain.Rows.RemoveAt(i);
                //    }
                //}
                //for (int i = 0; i < dt8DMain.Rows.Count; i++)
                //{
                //    if (dt8DMain.Rows[i]["D7"].ToString() != "")
                //    {
                //        dt8DMain.Rows.RemoveAt(i);
                //    }
                //}
                Dictionary<int[], DataTable> di = new Dictionary<int[], DataTable>();
                di.Add(new int[] { 2, 0 }, dt8DMain);
                DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", null, di);
            }
            string html = Data8D(dt8DMain);

            return Content(new JsonMessage { Message = html.ToString() }.ToString());
        }

        public ActionResult BaDIndex()
        {
            return View();
        }
        public string Data8D(DataTable dt)
        {
            string thStyle = @"style=' border-width: 1px;
                        padding: 3px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #dedede;
                        width:1%;'";
            string thStyles = @"style=' border-width: 1px;
                             padding: -3px;
 font-size:10px;
                        border-style: solid;
                        border-color: #666666;
                        background-color:yellow;
                        width:2%;'";
            string thStyleTo = @"style=' border-width: 1px;
                        padding: -3px;
                       font-size:10px;
                        border-style: solid;
                        border-color: #666666;
                        background-color:yellow;
                        width:1%;'";
            string gridtableStyle = @"style=' font-family: verdana,arial,sans-serif;
    padding: 4px;
                          font-size:11px;
                          color:#333333;
                          border-width: 1px;
                          border-color: #666666;
                          border-collapse: collapse;'";
            string tdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;'";
            //绿色
            string jssdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
                        background-color: green;'";
            // 红色
            string jstdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
                        background-color: red;'";

            // 黄色
            string ystdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;
                        background-color: yellow;'";

            // 白色
            string bstdStyle = @"style=' border-width: 1px;
                            padding: 4px;
                        font-weight:bold;
                        border-style: solid;
                        border-color: #666666;'";
            StringBuilder ssb = new StringBuilder();
            ssb.AppendFormat(@"<table {1}>
        <tr align='center'>
        <td {0}>追踪单号</td>
        <td {0}>标题</td>
        <td {0}>产品信息</td>
        <td {0}>组长</td>
        <td {0}>问题描述</td>
        <td {0}>D3</td>                                   
        <td {0}>D3审批</td>
        <td {0}>D4</td>
        <td {0}>D4审批</td>
        <td {0}>D5</td>
        <td {0}>D5审批</td>
        <td {0}>D6</td>
        <td {0}>D6审批</td>
        <td {0}>D7</td>
        <td {0}>D8</td>
   <td {0}>COPQ</td>
        <td {0}>COPD</td>
</tr>", thStyle, gridtableStyle, thStyles, thStyleTo);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ssb.AppendFormat("<tr>");
                    ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["item72"].ToString(), tdStyle);
                    ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["item23"].ToString(), tdStyle);
                    ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["item62"].ToString(), tdStyle);
                    ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["item4"].ToString(), tdStyle);
                    ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["item61"].ToString(), tdStyle);
                    if (dt.Rows[i]["d3"].ToString() != "")
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "G", jssdStyle);
                    }
                    else
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "R", jstdStyle);
                    }
                    if (dt.Rows[i]["d3ceo审批"].ToString() != "")
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "G", jssdStyle);
                    }
                    else
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "R", jstdStyle);
                    }

                    int num = 0;
                    if (dt.Rows[i]["d4"].ToString() != "")
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "G", jssdStyle);
                    }
                    else
                    {
                        if (dt.Rows[i]["d4预计完成"].ToString() != "")
                        {
                            if (DateTime.Now < Convert.ToDateTime(dt.Rows[i]["d4预计完成"]).AddDays(-3))
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "R（" + Convert.ToDateTime(dt.Rows[i]["d4预计完成"]).ToString("MMdd") + "）", bstdStyle);
                                num = 1;
                            }
                            else if (Convert.ToDateTime(DateTime.Now.ToShortDateString()) <= Convert.ToDateTime(dt.Rows[i]["d4预计完成"]) && DateTime.Now >= Convert.ToDateTime(dt.Rows[i]["d4预计完成"]).AddDays(-3))
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "Y（" + Convert.ToDateTime(dt.Rows[i]["d4预计完成"]).ToString("MMdd") + "）", ystdStyle);
                            }
                            else
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "R（" + Convert.ToDateTime(dt.Rows[i]["d4预计完成"]).ToString("MMdd") + "）", jstdStyle);
                            }
                        }
                        else
                        {
                            ssb.AppendFormat("<td {1}>{0}</td>", "R", jstdStyle);
                        }
                    }


                    if (dt.Rows[i]["d4ceo审批"].ToString() != "")
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "G", jssdStyle);
                    }
                    else
                    {
                        if (num == 1)
                        {
                            ssb.AppendFormat("<td {1}>{0}</td>", "R", bstdStyle);
                            num = 0;
                        }
                        else
                        {
                            ssb.AppendFormat("<td {1}>{0}</td>", "R", jstdStyle);
                        }

                    }



                    if (dt.Rows[i]["d5"].ToString() != "")
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "G", jssdStyle);
                    }
                    else
                    {
                        if (dt.Rows[i]["d5预计完成"].ToString() != "")
                        {
                            if (DateTime.Now < Convert.ToDateTime(dt.Rows[i]["d5预计完成"]).AddDays(-3))
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "R（" + Convert.ToDateTime(dt.Rows[i]["d5预计完成"]).ToString("MMdd") + "）", bstdStyle);
                                num = 1;
                            }
                            else if (Convert.ToDateTime(DateTime.Now.ToShortDateString()) <= Convert.ToDateTime(dt.Rows[i]["d5预计完成"]) && DateTime.Now >= Convert.ToDateTime(dt.Rows[i]["d5预计完成"]).AddDays(-3))
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "Y（" + Convert.ToDateTime(dt.Rows[i]["d5预计完成"]).ToString("MMdd") + "）", ystdStyle);
                            }
                            else
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "R（" + Convert.ToDateTime(dt.Rows[i]["d5预计完成"]).ToString("MMdd") + "）", jstdStyle);
                            }
                        }
                        else
                        {
                            ssb.AppendFormat("<td {1}>{0}</td>", "R", jstdStyle);
                        }
                    }
                    if (dt.Rows[i]["d5ceo审批"].ToString() != "")
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "G", jssdStyle);
                    }
                    else
                    {
                        if (num == 1)
                        {
                            ssb.AppendFormat("<td {1}>{0}</td>", "R", bstdStyle);
                            num = 0;
                        }
                        else
                        {
                            ssb.AppendFormat("<td {1}>{0}</td>", "R", jstdStyle);
                        }

                    }


                    if (dt.Rows[i]["d6"].ToString() != "")
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "G", jssdStyle);
                    }
                    else
                    {
                        if (dt.Rows[i]["d6预计完成"].ToString() != "")
                        {
                            if (DateTime.Now < Convert.ToDateTime(dt.Rows[i]["d6预计完成"]).AddDays(-3))
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "R（" + Convert.ToDateTime(dt.Rows[i]["d6预计完成"]).ToString("MMdd") + "）", bstdStyle);
                                num = 1;
                            }
                            else if (Convert.ToDateTime(DateTime.Now.ToShortDateString()) <= Convert.ToDateTime(dt.Rows[i]["d6预计完成"]) && DateTime.Now >= Convert.ToDateTime(dt.Rows[i]["d6预计完成"]).AddDays(-3))
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "Y（" + Convert.ToDateTime(dt.Rows[i]["d6预计完成"]).ToString("MMdd") + "）", ystdStyle);
                            }
                            else
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "R（" + Convert.ToDateTime(dt.Rows[i]["d6预计完成"]).ToString("MMdd") + "）", jstdStyle);
                            }
                        }
                        else
                        {
                            ssb.AppendFormat("<td {1}>{0}</td>", "R", jstdStyle);
                        }
                    }

                    if (dt.Rows[i]["d6ceo审批"].ToString() != "")
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "G", jssdStyle);
                    }
                    else
                    {
                        if (num == 1)
                        {
                            ssb.AppendFormat("<td {1}>{0}</td>", "R", bstdStyle);
                            num = 0;
                        }
                        else
                        {
                            ssb.AppendFormat("<td {1}>{0}</td>", "R", jstdStyle);
                        }

                    }

                    if (dt.Rows[i]["d7"].ToString() != "")
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "G", jssdStyle);
                    }
                    else
                    {
                        if (dt.Rows[i]["d7预计完成"].ToString() != "")
                        {
                            if (DateTime.Now <= Convert.ToDateTime(dt.Rows[i]["d7预计完成"]).AddDays(-3))
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "R（" + Convert.ToDateTime(dt.Rows[i]["d7预计完成"]).ToString("MMdd") + "）", bstdStyle);
                            }
                            else if (Convert.ToDateTime(DateTime.Now.ToShortDateString()) <= Convert.ToDateTime(dt.Rows[i]["d7预计完成"]) && DateTime.Now >= Convert.ToDateTime(dt.Rows[i]["d7预计完成"]).AddDays(-3))
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "R（" + Convert.ToDateTime(dt.Rows[i]["d7预计完成"]).ToString("MMdd") + "）", ystdStyle);
                            }
                            else
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "R（" + Convert.ToDateTime(dt.Rows[i]["d7预计完成"]).ToString("MMdd") + "）", jstdStyle);
                            }

                        }
                        else
                        {
                            ssb.AppendFormat("<td {1}>{0}</td>", "R", jstdStyle);
                        }

                    }
                    if (dt.Rows[i]["d8"].ToString() != "")
                    {
                        ssb.AppendFormat("<td {1}>{0}</td>", "G", jssdStyle);
                    }
                    else
                    {
                        if (dt.Rows[i]["d8预计完成"].ToString() != "")
                        {
                            if (DateTime.Now < Convert.ToDateTime(dt.Rows[i]["d8预计完成"]).AddDays(-3))
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "R（" + Convert.ToDateTime(dt.Rows[i]["d8预计完成"]).ToString("MMdd") + "）", bstdStyle);
                            }
                            else if (Convert.ToDateTime(DateTime.Now.ToShortDateString()) <= Convert.ToDateTime(dt.Rows[i]["d8预计完成"]) && DateTime.Now >= Convert.ToDateTime(dt.Rows[i]["d8预计完成"]).AddDays(-3))
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "R（" + Convert.ToDateTime(dt.Rows[i]["d8预计完成"]).ToString("MMdd") + "）", ystdStyle);
                            }
                            else
                            {
                                ssb.AppendFormat("<td {1}>{0}</td>", "R（" + Convert.ToDateTime(dt.Rows[i]["d8预计完成"]).ToString("MMdd") + "）", jstdStyle);
                            }


                        }
                        else
                        {
                            ssb.AppendFormat("<td {1}>{0}</td>", "R", jstdStyle);
                        }

                    }
                    ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["item124"].ToString(), tdStyle);
                    ssb.AppendFormat("<td {1}>{0}</td>", dt.Rows[i]["item185"].ToString(), tdStyle);
                    ssb.AppendFormat("</tr>");
                }
            }
            ssb.AppendFormat("</table>");
            return ssb.ToString();

        }

        public void LKDShow()
        {
            string sql = string.Format(@" select  * from 检测数据一 where convert(varchar(10),cast(时间 as datetime),120)=CONVERT(varchar(10),GETDATE(),120) order by 料盘号 desc,数量 asc");

        }


        public ActionResult QxgdBind()
        {
            return View();
        }
        public ActionResult LYSubmitForm(string KeyValue, string xsd, string cpjm, string yl, string bz)
        {
            string sql = string.Format(@"  SELECT * FROM PMC_ProductionGreenLight where id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Liufu.Pan@herm-archer.com", "Judy.Sheng@herm-archer.com", "PMC@herm-archer.com", "lingxian.shen@herm-archer.com", "Jeff.Pan@herm-archer.com", "bing.xie@herm-archer.com", "mike.wang@herm-archer.com", "yi.yang@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com" }, new List<string> { "kyle.sun@herm-archer.com" }, null, "取消工单开灯（" + DateTime.Now.ToString("yyyyMMdd") + "）",
                "Hi Team，<br/>" + ManageProvider.Provider.Current().UserName + "：在" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + ",取消了销售单号为：" + dt.Rows[0]["salesord"].ToString() + "的开灯数据。<br/>详细信息如下：<br/>销售单号：" + dt.Rows[0]["salesord"].ToString() + "<br/>工件件码：" + dt.Rows[0]["itemnum"].ToString() + "<br/>客户：" + dt.Rows[0]["custemname"].ToString() + "<br/>交货数量:" + dt.Rows[0]["jlsl"].ToString() + "<br/>交货日期：" + dt.Rows[0]["khjq"].ToString() + "<br/>取消理由：" + yl + "<br/>其他备注：" + bz);
            DataFactory.Database().FindTableBySql(string.Format(@"delete from PMC_ProductionGreenLight where id='{0}'", KeyValue));
            return Content(new JsonMessage { Success = true, Code = "1", Message = "编辑成功！ 已发送" }.ToString());
        }

        public ActionResult CFIndex()
        {
            return View();
        }

        public ActionResult AIJSGridPageListJson(string gdh)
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
            sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
            sb.Append("<tr>");
            sb.Append("<th style='" + thStyle + "'>序号</th>");
            sb.Append("<th style='" + thStyle + "'>产品型号</th>");
            sb.Append("<th style='" + thStyle + "'>加工单</th>");
            sb.Append("<th style='" + thStyle + "'>设备编号</th>");
            sb.Append("<th style='" + thStyle + "'>A1</th>");
            sb.Append("<th style='" + thStyle + "'>A2</th>");
            sb.Append("<th style='" + thStyle + "'>A3</th>");
            sb.Append("<th style='" + thStyle + "'>A4</th>");
            sb.Append("<th style='" + thStyle + "'>B1</th>");
            sb.Append("<th style='" + thStyle + "'>B2</th>");
            sb.Append("<th style='" + thStyle + "'>B3</th>");
            sb.Append("<th style='" + thStyle + "'>B4</th>");
            sb.Append("<th style='" + thStyle + "'>时间</th>");
            sb.Append("</tr>");
            string sql = string.Format(@"  select (select top 1 itemnum from PMC_ProductionGreenLight where SaleNum =shmc) jm,* from AI智能质检数据 where shmc like'%{0}%'order by sj desc ", gdh);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            int count = 1;
            if (DataHelper.IsExistRows(dt))
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (Convert.ToDouble(dt.Rows[i]["s3"]) > 1 || Convert.ToDouble(dt.Rows[i]["x3"]) > 1)
                    {
                        continue;
                    }
                    sb.Append("<tr>");
                    sb.Append("<td style='" + tdStyle + "'>" + count + "</td>");

                    if (dt.Rows[i]["shmc"].ToString().Contains("*"))
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["shmc"].ToString().Split('*')[0] + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["shmc"].ToString().Split('*')[1] + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["jm"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["shmc"].ToString() + "</td>");
                    }

                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["sbbh"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["s1"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["s2"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["s3"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["s4"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["x1"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["x2"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["x3"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["x4"].ToString() + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[i]["sj"].ToString() + "</td>");
                    sb.Append("</tr>");
                    count++;
                }
            }
            sb.Append("</table>");
            return Content(new JsonMessage { Success = true, Code = "1", Message = sb.ToString() }.ToString());
        }
    }
}