using System;
using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.IO;
using System.Net;
using LeaRun.Utilities.Base.Model;
using System.Net.NetworkInformation;
using LeaRun.Redis;
using ServiceStack.Redis.Support;
using System.Threading;
using HAWebMvc.DaoNAdo;
using System.Security.Cryptography;
using System.Web.Script.Serialization;

namespace LeaRun.WebApp.Areas.CommonModule.Controllers
{
    public class DeskTopController : PublicController<Base_User>
    {
        OA_SWJBBll oa_swjbbll = new OA_SWJBBll();
        Base_ModuleBll base_modulebll = new Base_ModuleBll();
        List<MyChartModel> array = new List<MyChartModel>();
        [ManagerPermission(PermissionMode.Ignore)]

        public ActionResult main()
        {
            WaitHandle[] waitHandles = new WaitHandle[]
            {
             new AutoResetEvent(false),
             new AutoResetEvent(false),
             new AutoResetEvent(false),
             new AutoResetEvent(false)
            };
            ThreadPool.QueueUserWorkItem(new WaitCallback(GetPageetb), waitHandles[0]);
            ThreadPool.QueueUserWorkItem(new WaitCallback(Getview), waitHandles[1]);
            ThreadPool.QueueUserWorkItem(new WaitCallback(GetEChartData), waitHandles[2]);
            ThreadPool.QueueUserWorkItem(new WaitCallback(GetEChartDataAs), waitHandles[3]);
            WaitHandle.WaitAll(waitHandles);
            return Content(array.ToJson());
        }
        public void GetPageetb(Object state)
        {
            MyChartModel model = new MyChartModel();
            model.name = "快速开发平台页面操作图表";
            AutoResetEvent are = (AutoResetEvent)state;
            List<EChartModel> li = new List<EChartModel>();
            for (int i = 1; i < 13; i++)
            {
                string year = DateTime.Now.ToString("yyyy");
                string KS = year + "-" + i.ToString() + "-" + "01";
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat(@"select a.ModuleId,b.FullName, COUNT(a.ModuleId) as cl from Base_SysLog a 
										left join base_module b on a.ModuleId =b.ModuleId
									 where a.CreateDate between '{0}' and '{1}'
									group by a.ModuleId, b.FullName ", Convert.ToDateTime(KS), time(i));
                DataTable listtable = DataFactory.Database().FindTableBySql(sb.ToString());
                for (int k = 0; k < 5; k++)
                {
                    EChartModel ecm = new EChartModel();
                    ecm.group = group(k);
                    ecm.type = "bar";
                    ecm.name = i.ToString() + "月";
                    ecm.value = Length(k, listtable);
                    li.Add(ecm);
                }
            }
            model.charts = li;
            array.Add(model);
            are.Set();
        }
        public void Getview(Object state)
        {
            AutoResetEvent are = (AutoResetEvent)state;
            MyChartModel model = new MyChartModel();
            model.name = "部门月度节省成本统计图";
            model.charts = GetJsJeViewone();
            array.Add(model);
            are.Set();
        }
        public void GetEChartData(Object state)
        {
            AutoResetEvent are = (AutoResetEvent)state;
            string Code = "2800";
            Stopwatch watch = CommonHelper.TimerStart();
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.AppendFormat(@"select a.*,isyq=(case 
when(a.state = '事务结束') then '已结束'
when(getdate()<=jssj)    then '正在处理中'
                                    when(getdate()>jssj )   then '已逾期'    
                                    else   '任务未开始'  end),wcsj=(select top 1 swfksj from oa_swfk b where a.id=b.swid order by swfksj desc),
yqtime='',sjtime='',dgrwxl='',
isas=(case when ((select top 1 swfksj from oa_swfk b where a.id=b.swid order by swfksj desc) > DATEADD(hour,1, jssj)) then '未按时' else '按时' end)
from oa_swjb a 
left join Base_User u on left(a.userid,36)=u.userid
left join Base_Department d on u.DepartmentId=d.DepartmentId where u.State <> '已离职' and u.Code <> 'admin' and u.IsHeader = 0 and d.Code ='{0}' order by a.userid asc,a.jssj desc", Code);
            DataTable ListData = DataFactory.Database().FindTableBySql(strSql.ToString());
            #region 对数据进行效率分析
            foreach (DataRow item in ListData.Rows)
            {
                if (item["jssj"].ToString() != "")
                {

                    if (item["wcsj"].ToString() != "")
                    {
                        DateTime sjwcTime = Convert.ToDateTime(item["wcsj"]);

                        TimeSpan tsStar1 = new TimeSpan(8, 30, 0);
                        TimeSpan tsEnd1 = new TimeSpan(12, 0, 0);

                        TimeSpan tsStar2 = new TimeSpan(12, 30, 0);
                        TimeSpan tsEnd2 = new TimeSpan(17, 0, 0);
                        //if (ConfigHelper.AppSettings("isXlz").Contains(startTime.Month.ToString()))
                        //{
                        //    tsStar2 = new TimeSpan(13, 0, 0);
                        //    tsEnd2 = new TimeSpan(17, 30, 0);
                        //}
                        string strSqlDetail = "select * from OA_SWFK where swid='" + item["id"].ToString() + "' and isjxz=0";
                        DataTable dt = DataFactory.Database().FindTableBySql(strSqlDetail);
                        decimal yqtime = 0, sjtime = 0;
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            DateTime startTime = Convert.ToDateTime(dt.Rows[i]["swkssj"]);
                            DateTime endTime = Convert.ToDateTime(dt.Rows[i]["swfksj"]);
                            //sjtime += (endTime - startTime).TotalMinutes;
                            sjtime += Convert.ToDecimal(DateTimeHelper.GetDateTimeSpan(startTime, endTime, tsStar1, tsEnd1, tsStar2, tsEnd2).TotalMinutes);
                        }

                        yqtime = Convert.ToDecimal(item["yqsj"].ToString());

                        ListData.Rows[ListData.Rows.IndexOf(item)]["sjtime"] = sjtime.ToString("0.00");
                        //工作效率=工作量（预期时间）÷工作时间 
                        if (sjtime == 0)
                        {
                            ListData.Rows[ListData.Rows.IndexOf(item)]["dgrwxl"] = "100.00";
                        }
                        else
                        {
                            ListData.Rows[ListData.Rows.IndexOf(item)]["dgrwxl"] = (yqtime / sjtime * 100).ToString("0.00");
                        }


                    }
                }
            }

            #endregion
            List<EChartModel> li = new List<EChartModel>();
            for (int i = 1; i < 13; i++)
            {
                EChartModel ecm = new EChartModel();
                string month = i.ToString();
                if (i < 9)
                {
                    month = "0" + i.ToString();
                }
                DateTime dt = Convert.ToDateTime(DateTime.Now.Year + "-" + month + "-01" + " 0:00:00");
                DateTime startTime = DateTimeHelper.GetFirstDate(dt);
                DateTime endTime = DateTimeHelper.GetLastDate(dt);
                DataRow[] avgKPIDr = ListData.Select("jssj >= '" + startTime + "' and jssj<='" + endTime + "' and state='事务结束'");
                decimal everyKpi = 0;
                for (int k = 0; k < avgKPIDr.Length; k++)
                {
                    everyKpi += Convert.ToDecimal(avgKPIDr[k]["dgrwxl"].ToString() == "" ? "0" : avgKPIDr[k]["dgrwxl"].ToString());
                }
                ecm.group = "月工作效率（%）";
                markPoint mp = new markPoint();
                List<data> lid = new List<data>();
                data d1 = new data();
                d1.type = "max";
                d1.name = "最大值";
                lid.Add(d1);
                data d2 = new data();
                d2.type = "min";
                d2.name = "最小值";
                lid.Add(d2);
                mp.data = lid;
                ecm.markPoint = mp;

                markLine ml = new markLine();
                List<data> lil = new List<data>();
                data l1 = new data();
                l1.type = "average";
                l1.name = "平均值";
                lil.Add(l1);
                ml.data = lil;
                ecm.markLine = ml;

                ecm.type = "bar";
                ecm.name = i.ToString() + "月";
                ecm.value = avgKPIDr.Length == 0 ? 0 : Convert.ToDecimal((everyKpi / avgKPIDr.Length).ToString("0.00"));
                li.Add(ecm);

                EChartModel ecmJjx = new EChartModel();
                ecmJjx.group = "警戒线（%）";
                ecmJjx.type = "line";
                ecmJjx.name = i.ToString() + "月";
                ecmJjx.value = 95;
                li.Add(ecmJjx);
            }
            MyChartModel model = new MyChartModel();
            model.name = "部门月度工作效率统计图";
            model.charts = li;
            array.Add(model);
            are.Set();
        }
        public void GetEChartDataAs(Object state)
        {
            AutoResetEvent are = (AutoResetEvent)state;
            string Code = "2800";
            Stopwatch watch = CommonHelper.TimerStart();
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.AppendFormat(@"select a.*,isyq=(case 
when(a.state = '事务结束') then '已结束'
when(getdate()<=jssj)    then '正在处理中'
                                    when(getdate()>jssj )   then '已逾期'    
                                    else   '任务未开始'  end),wcsj=(select top 1 swfksj from oa_swfk b where a.id=b.swid order by swfksj desc),
yqtime='',sjtime='',dgrwxl='',
isas=(case when ((select top 1 swfksj from oa_swfk b where a.id=b.swid order by swfksj desc) > DATEADD(hour,1, jssj)) then '未按时' else '按时' end)
from oa_swjb a 
left join Base_User u on left(a.userid,36)=u.userid
left join Base_Department d on u.DepartmentId=d.DepartmentId where u.State <> '已离职' and u.Code <> 'admin' and u.IsHeader = 0 and d.Code ='{0}' order by a.userid asc,a.jssj desc", Code);
            DataTable ListData = DataFactory.Database().FindTableBySql(strSql.ToString());
            List<EChartModel> li = new List<EChartModel>();

            for (int i = 1; i < 13; i++)
            {
                EChartModel ecm = new EChartModel();
                string month = i.ToString();
                if (i < 9)
                {
                    month = "0" + i.ToString();
                }
                DateTime dt = Convert.ToDateTime(DateTime.Now.Year + "-" + month + "-01" + " 0:00:00");
                DateTime startTime = DateTimeHelper.GetFirstDate(dt);
                DateTime endTime = DateTimeHelper.GetLastDate(dt);
                DataRow[] asData = ListData.Select("jssj >= '" + startTime + "' and jssj<='" + endTime + "' and state='事务结束' and isas='按时'");
                DataRow[] allData = ListData.Select("jssj >= '" + startTime + "' and jssj<='" + endTime + "' and state='事务结束' ");


                ecm.group = "月按时完成率（%）";

                markPoint mp = new markPoint();
                List<data> lid = new List<data>();
                data d1 = new data();
                d1.type = "max";
                d1.name = "最大值";
                lid.Add(d1);
                data d2 = new data();
                d2.type = "min";
                d2.name = "最小值";
                lid.Add(d2);
                mp.data = lid;
                ecm.markPoint = mp;

                ecm.type = "bar";
                ecm.name = i.ToString() + "月";
                ecm.value = allData.Length == 0 ? 0 : Convert.ToDecimal((Convert.ToDecimal(asData.Length) / Convert.ToDecimal(allData.Length)).ToString("0.00")) * 100;
                li.Add(ecm);

                EChartModel ecmJjx = new EChartModel();
                ecmJjx.group = "警戒线（%）";
                ecmJjx.type = "line";
                ecmJjx.name = i.ToString() + "月";
                ecmJjx.value = 100;
                li.Add(ecmJjx);
            }
            MyChartModel model = new MyChartModel();
            model.name = "部门月度按时完成率统计图";
            model.charts = li;
            array.Add(model);
            are.Set();
        }
        #region
        public ActionResult SetDeskForm()
        {
            Base_User base_user = DataFactory.Database().FindEntity<Base_User>(ManageProvider.Provider.Current().UserId);
            if (base_user == null)
            {
                return Content("");
            }
            string strJson = base_user.ToJson();
            return Content(strJson);
        }

        #region 左侧菜单
        public ActionResult RightMenu()
        {
            return View();
        }
        #endregion

        public ActionResult PingServerIp(string ipStr)
        {
            string[] strIp = ipStr.Split(',');
            string pingResult = "";
            for (int i = 0; i < strIp.Length; i++)
            {
                try
                {
                    Ping pingSender = new Ping();
                    PingReply reply = pingSender.Send(strIp[i], 120);//第一个参数为ip地址，第二个参数为ping的时间
                    pingResult += reply.Status + ",";
                    #region 处理IP PING不通的情况

                    if (reply.Status != IPStatus.Success)
                    {//断
                        if (RedisString.Get(strIp[i]) == null)//并且不存在
                        {
                            var tData = strIp[i];
                            WriteRedisIP(tData);//放入一步执行
                            //移除缓存，并且写入数据库
                        }
                        //WriteRedisIP
                    }
                    else
                    {//通
                        var ser = new ObjectSerializer();
                        OA_JKSJ oa_jksj = (OA_JKSJ)ser.Deserialize(RedisString.GetByte(strIp[i]));
                        if (oa_jksj != null)
                        {
                            if (oa_jksj.State == "0")
                            {
                                var tData = strIp[i];
                                DealPingIP(tData);//放入异步执行
                                                  //这里移除缓存，写入数据库 
                            }
                        }
                    }
                    #endregion
                }
                catch (Exception )
                {
                    pingResult += ",";
                }

            }
            var JsonData = new
            {
                row = pingResult.TrimEnd(',')
            };
            return Content(JsonData.ToJson());
        }

        /// <summary>
        /// 写入Redis缓存，将IP State状态为0的数据写入到缓存中，一直断的情况下判定是否存在IP并且状态为0，如果此状态一旦ping通，在缓存中Remove此IP数据，同时调用下面的方法写入DB
        /// </summary>
        public void WriteRedisIP(Object ip)
        {
            var ser = new ObjectSerializer();
            OA_JKSJ oa_jksj = new OA_JKSJ();
            oa_jksj.PTIP = ip.ToString();
            oa_jksj.State = "0";
            oa_jksj.StartTime = DateTime.Now;

            OA_Mpointmgt oamip = DataFactory.Database().FindEntityByWhere<OA_Mpointmgt>(" and PTIP='" + ip.ToString() + "'");
            oa_jksj.PTname = oamip.PTname;
            RedisString.Set(ip.ToString(), ser.Serialize(oa_jksj));
            //调用DealPingIP
        }

        /// <summary>
        /// 处理IP PING不通的情况，在此方法中实现I操作,写入DB
        /// </summary>
        public void DealPingIP(Object ip)
        {
            var ser = new ObjectSerializer();
            OA_JKSJ oa_jksj = (OA_JKSJ)ser.Deserialize(RedisString.GetByte(ip.ToString()));
            oa_jksj.EndTinme = DateTime.Now;

            TimeSpan ts = new TimeSpan();
            ts = (TimeSpan)(oa_jksj.EndTinme - oa_jksj.StartTime);
            oa_jksj.TimeConsuming = ts.Seconds;
            oa_jksj.Create();
            DataFactory.Database().Insert(oa_jksj);

            RedisString.Core.Remove(ip.ToString());
            //针对IP进行开始时间和结束时间以及耗时计算

        }


        public ActionResult ChartsIndex()
        {
            return View();
        }
        public ActionResult ServerComputerDisplay()
        {
            return View();
        }
        /// <summary>
        /// 列表视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Ignore)]
        public override ActionResult Index()
        {
            return View();
        }

        public ActionResult PersonalCenter()
        {
            ViewBag.WaterMark = ManageProvider.Provider.Current().UserName + ManageProvider.Provider.Current().Code;
            return View();
        }

        public ActionResult PersonalCenters()
        {
            return View();
        }

        public ActionResult ReportFormsView(string id)
        {
            //ViewBag.ShowPV = "1";
            //ViewBag.UserId = ManageProvider.Provider.Current().UserId;
            //DataTable dt = DataFactory.Database().FindTableBySql(@"select r.RoleId,r.Code,r.FullName,r.SortCode,r.ldzm,ou.ObjectId from Base_Roles r inner join Base_ObjectUserRelation ou on ou.ObjectId=r.RoleId and ou.UserId='" + ViewBag.UserId + "'and ou.Category = 2 where 1=1");
            //foreach (DataRow dr in dt.Rows)
            //{
            //    if (dr["Code"].ToString() == "ldsttsxs")
            //    {
            //        ViewBag.ShowPV = "0";
            //        break;
            //    }
            //}
            DataTable userInfoDt = DataFactory.Database().FindTableBySql(@"select a.* from base_user a
left join Base_Department b on a.DepartmentId = b.DepartmentId
where b.code = '2800' and a.code <> 'admin' and a.State<>'已离职' and a.IsHeader = 0");
            StringBuilder sbTab = new StringBuilder();
            StringBuilder sbTabPane = new StringBuilder();
            for (int i = 0; i < userInfoDt.Rows.Count; i++)
            {
                string active = "";
                string classActive = "";
                if (i == 0)
                {
                    active = "active";
                    classActive = " class='active'";
                }
                sbTab.AppendLine(@"<li" + classActive + ">");
                sbTab.AppendLine(@"<a href='#tab_3_" + (i + 1) + "' data-toggle='tab'> " + userInfoDt.Rows[i]["RealName"] + " </a>");
                sbTab.AppendLine(@"</li>");

                sbTabPane.AppendLine(@"<div class='tab-pane " + active + "' id='tab_3_" + (i + 1) + "'>");
                sbTabPane.AppendLine(@"<div id='echarts_bar" + i + "' name='" + userInfoDt.Rows[i]["UserId"] + "' class='chart' style='height: 382px;'> </div>");
                sbTabPane.AppendLine(@"</div>");
            }
            ViewBag.Tab = sbTab.ToString();
            ViewBag.TabPane = sbTabPane.ToString();
            ViewBag.Code = id;
            DataTable dtSwjb = DataFactory.Database().FindTableBySql(@"select a.*,isyq=(case 
when(a.state = '事务结束') then '已结束'
when(getdate()<=jssj)    then '正在处理中'
                                    when(getdate()>jssj )   then '已逾期'    
                                    when a.state = '任务未开始' then  '任务未开始' else '' end),wcsj=(select top 1 swfksj from oa_swfk b where a.id=b.swid order by swfksj desc),
yqtime='',sjtime='',dgrwxl='' from oa_swjb a left join Base_User u on left(a.userid,36)=u.userid
left join Base_Department d on u.DepartmentId=d.DepartmentId where d.Code='" + id + "' and u.State <> '已离职' and u.Code <> 'admin'");
            if (dtSwjb != null && dtSwjb.Rows.Count > 0)
            {
                DataRow[] drywc = dtSwjb.Select(" isyq = '已结束'");
                ViewBag.YWCRW = drywc.Count();
                DataRow[] drjxz = dtSwjb.Select(" isyq = '正在处理中'");
                ViewBag.JXZRW = drjxz.Count();
                DataRow[] dryq = dtSwjb.Select(" isyq = '已逾期'");
                ViewBag.YQRW = dryq.Count();
                DataRow[] drwks = dtSwjb.Select(" isyq = '任务未开始'");
                ViewBag.WKSRW = drwks.Count();
            }
            return View();
        }


        public List<EChartModel> GetJsJeViewone()
        {

            string sql = string.Format(@"declare  @tt table
                (
	                [group] varchar(50),
	                type varchar(50),
	                name varchar(50),
	                value int
                )
                declare @i int,@year int
                set @i = 1
                set @year={0}
                while @i < 13
                begin
                insert into @tt
                select '实际节省金额' as [group], 'bar' as [type],@i as [name], count(syslogid)*50 as value from base_syslog where year(CreateDate) = @year and  month(CreateDate)=@i 
                union
                 select '目标节省金额' as [group], 'bar' as [type],@i as [name], mbje as value from iss_mbje where year = @year and month=@i

                set @i=@i+1
                end
                select * from @tt  order by [group]", DateTime.Now.Year);
            DataTable ListData = DataFactory.Database().FindTableBySql(sql);
            List<EChartModel> li = new List<EChartModel>();
            //DataView dv = ListData.DefaultView;
            string[] fl = new string[2] { "目标节省金额", "实际节省金额" };
            for (int k = 0; k < fl.Length; k++)
            {
                for (int i = 1; i < 13; i++)
                {
                    EChartModel ecm = new EChartModel();
                    DataRow[] dr = ListData.Select("group='" + fl[k] + "' and name='" + i.ToString() + "'");
                    if (dr.Length > 0)
                    {
                        //ecm.type = dr[0]["type"].ToString();
                        ecm.value = Convert.ToInt32(Convert.ToDecimal(dr[0]["value"].ToString()));
                    }
                    else
                    {
                        ecm.value = 0;
                    }
                    //ecm.group = dr[0]["group"].ToString();
                    ecm.type = "bar";
                    ecm.group = fl[k];
                    ecm.name = i.ToString() + "月";

                    li.Add(ecm);
                }
            }
            return li;
        }


        public ActionResult GetJsJeViewEChartData()
        {
            try
            {
                return Content(GetJsJeViewone().ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.StackTrace }.ToString());
            }
        }
        #region CEO工作看板
        public ActionResult CEOReportFormsView()
        {
            return View();
        }

        public ActionResult GetKCViewEChartData()
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                string sql = @"declare @tempTable table
				(
					WeekTotal int,
					Ts int,
					AllMoney decimal(18,6)
				)
				declare @rq datetime
				declare @i int   
                    set @i=1
                    while @i<13
                        begin
   	                        set @rq = (Select DATEADD(wk, DATEDIFF(wk,0,getdate()), 0) -7 * @i-1)
				                        insert into @tempTable exec dbo.GetKCViewData 365,@rq,@i
				                        insert into @tempTable exec dbo.GetKCViewData 730,@rq,@i
				                        insert into @tempTable exec dbo.GetKCViewData 0,@rq,@i
                            set @i=@i +1 
                        end
				select  WeekTotal as name,'line' as type,AllMoney as value,[group]=(case when ts = 0 then '所有' when ts=365 then '一年内' when ts=730 then '两年内' end) from @tempTable order by ts ";
                DataTable ListData = DataFactory.Database("eFlow_SqlServer").FindTableBySql(sql);
                List<EChartModel> li = new List<EChartModel>();
                DataView dv = ListData.DefaultView;
                string[] fl = new string[3] { "所有", "一年内", "两年内" };
                for (int k = 0; k < fl.Length; k++)
                {
                    for (int i = 12; i > 0; i--)
                    {
                        EChartModel ecm = new EChartModel();
                        DataRow[] dr = ListData.Select("group='" + fl[k] + "' and name='" + i.ToString() + "'");
                        ecm.group = dr[0]["group"].ToString();
                        ecm.type = dr[0]["type"].ToString();
                        ecm.name = "-" + (i - 1);
                        ecm.value = Convert.ToInt32(Convert.ToDecimal(dr[0]["value"].ToString())) / 1000;
                        li.Add(ecm);
                    }
                }
                return Content(li.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.StackTrace }.ToString());
            }
        }

        public ActionResult GetCWYSViewEChartData()
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                string sql = @"declare @tempTable1 table
				(
					WeekTotal int,
					Ksts int,
					Jsts int,
					AllMoney decimal(18,6)
				)
				declare @rq datetime
				declare @i int   
					set @i=1
					while @i<13
					begin
   						set @rq = (Select DATEADD(wk, DATEDIFF(wk,0,getdate()), 0) -7 * (@i-1))
						
									insert into @tempTable1 exec dbo.GetCWYSViewData 0,30,@rq,@i
									insert into @tempTable1 exec dbo.GetCWYSViewData 30,60,@rq,@i
									insert into @tempTable1 exec dbo.GetCWYSViewData 60,90,@rq,@i
									insert into @tempTable1 exec dbo.GetCWYSViewData 90,10000,@rq,@i
									insert into @tempTable1 exec dbo.GetCWYSViewData 12345,0,@rq,@i
						set @i=@i +1 
					end
					
				select  WeekTotal as name,'line' as type,isnull(AllMoney,0) as value,[group]=(case when Ksts = 12345 then '所有' when Ksts=0 then '30天以内' when Ksts=30 then '30-60天' when Ksts=60 then '60-90天' when Ksts=90 then '90天以上' end) from @tempTable1 order by Ksts 
";
                DataTable ListData = DataFactory.Database("MYOA_SqlServer").FindTableBySql(sql);
                List<EChartModel> li = new List<EChartModel>();
                DataView dv = ListData.DefaultView;
                string[] fl = new string[5] { "所有", "30天以内", "30-60天", "60-90天", "90天以上" };
                for (int k = 0; k < fl.Length; k++)
                {
                    for (int i = 12; i > 0; i--)
                    {
                        EChartModel ecm = new EChartModel();
                        DataRow[] dr = ListData.Select("group='" + fl[k] + "' and name='" + i.ToString() + "'");
                        ecm.group = dr[0]["group"].ToString();
                        ecm.type = dr[0]["type"].ToString();
                        ecm.name = "-" + (i - 1);
                        ecm.value = Convert.ToInt32(Convert.ToDecimal(dr[0]["value"].ToString())) / 1000;
                        li.Add(ecm);
                    }
                }
                return Content(li.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.StackTrace }.ToString());
            }
        }

        public ActionResult GetCWYFViewEChartData()
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                string sql = @"declare @tempTable2 table
				(
					WeekTotal int,
					Ksts int,
					Jsts int,
					AllMoney decimal(18,6)
				)
				declare @rq datetime
				declare @i int   
					set @i=1
					while @i<13
					begin
   						set @rq = (Select DATEADD(wk, DATEDIFF(wk,0,getdate()), 0) -7 * (@i-1))
						
									insert into @tempTable2 exec dbo.GetCWYFViewData 0,30,@rq,@i
									insert into @tempTable2 exec dbo.GetCWYFViewData 30,60,@rq,@i
									insert into @tempTable2 exec dbo.GetCWYFViewData 60,90,@rq,@i
									insert into @tempTable2 exec dbo.GetCWYFViewData 90,10000,@rq,@i
									insert into @tempTable2 exec dbo.GetCWYFViewData 12345,0,@rq,@i
						set @i=@i +1 
					end
					
				select  WeekTotal as name,'line' as type,isnull(AllMoney,0) as value,[group]=(case when Ksts = 12345 then '所有' when Ksts=0 then '30天以内' when Ksts=30 then '30-60天' when Ksts=60 then '60-90天' when Ksts=90 then '90天以上' end) from @tempTable2 order by Ksts 
";
                DataTable ListData = DataFactory.Database("MYOA_SqlServer").FindTableBySql(sql);
                List<EChartModel> li = new List<EChartModel>();
                DataView dv = ListData.DefaultView;
                string[] fl = new string[5] { "所有", "30天以内", "30-60天", "60-90天", "90天以上" };
                for (int k = 0; k < fl.Length; k++)
                {
                    for (int i = 12; i > 0; i--)
                    {
                        EChartModel ecm = new EChartModel();
                        DataRow[] dr = ListData.Select("group='" + fl[k] + "' and name='" + i.ToString() + "'");
                        ecm.group = dr[0]["group"].ToString();
                        ecm.type = dr[0]["type"].ToString();
                        ecm.name = "-" + (i - 1);
                        ecm.value = Convert.ToInt32(Convert.ToDecimal(dr[0]["value"].ToString())) / 1000;
                        li.Add(ecm);
                    }
                }
                return Content(li.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.StackTrace }.ToString());
            }
        }
        #endregion

        #region 成本费用看板
        public ActionResult CostAccountView()
        {
            return View();
        }
        Base_ObjectUserRelationBll base_objectuserrelationbll = new Base_ObjectUserRelationBll();
        /// <summary>
        /// 得到当前用户在Base_Department中
        /// </summary>
        /// <returns></returns>
        public ActionResult GetCostCenter()
        {
            //CEO 2f517bc0-a037-4388-be84-b176be7fe449
            //kiko 49BDCE03-22C8-4393-AD4C-9D350DE6B8B4
            //kyle D992EA8C-3C37-4768-AAD0-6256B345697B
            //Liufu.Pan A16A6195-50CB-4435-A1B3-00E526DE0465
            string userID = ManageProvider.Provider.Current().UserId;   //
            //string userID = "D992EA8C-3C37-4768-AAD0-6256B345697B";

            List<Base_User> ListData = base_objectuserrelationbll.GetUserList("f14ff5e4-3dc6-46fb-a27c-a0ddb447dbc6");
            //var idList = ListData.Where(u => userID == u.UserId).Select(u => new { id = u.UserId });

            string sql = string.Format(@"select * from Base_Department where Manager = '{0}'", userID);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            foreach (var item in ListData)
            {
                if (item.UserId == userID)
                {
                    DataRow row = dt.NewRow();
                    dt.Rows.Add(row);

                    dt.Rows[dt.Rows.Count - 1]["code"] = "all";
                    dt.Rows[dt.Rows.Count - 1]["fullname"] = "所有部门";
                    break;
                }

            }
            var rows = new
            {
                rows = dt
            };
            return Content(rows.ToJson());
        }

        //成本费用饼图
        public ActionResult GetCostAccountViewChart(string keywordsyear, string keywordsmounth)
        {
            try
            {
                string DepartmentCode = Request.Form["costCenter"];

                if (DepartmentCode == null || DepartmentCode == "0")
                {
                    DepartmentCode = ManageProvider.Provider.Current().DepartmentCode;
                }

                StringBuilder builder = new StringBuilder();
                builder.Append("select Category, sum(cast(Amount as decimal)) as 数量,'pie' as type from OA_CostAccount where 1=1 and AorB='实际'");
                if (!string.IsNullOrEmpty(keywordsyear))
                {
                    builder.AppendFormat(" and YearMake='{0}'", keywordsyear);
                }
                if (!string.IsNullOrEmpty(keywordsmounth))
                {
                    builder.AppendFormat(" and MouthMake='{0}'", keywordsmounth);
                }
                if (!string.IsNullOrEmpty(DepartmentCode) && DepartmentCode != "all")
                {
                    builder.AppendFormat(" and CostCenter='{0}'", DepartmentCode);
                }


                builder.Append(" group by Category");
                DataTable ListData = DataFactory.Database().FindTableBySql(builder.ToString());

                List<EChartModel> li = new List<EChartModel>();
                DataView dv = ListData.DefaultView;
                for (int i = 0; i < ListData.Rows.Count; i++)
                {
                    decimal value = Convert.ToDecimal(ListData.Rows[i]["数量"].ToString());
                    if (value > 0)
                    {
                        EChartModel ecm = new EChartModel();
                        ecm.group = "Group";
                        ecm.type = ListData.Rows[i]["type"].ToString();
                        ecm.name = ListData.Rows[i]["category"].ToString();
                        ecm.value = Convert.ToDecimal(ListData.Rows[i]["数量"].ToString());
                        li.Add(ecm);
                    }
                }

                return Content(li.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.StackTrace }.ToString());
            }

        }
        public ActionResult DeInex()
        {
            return View();
        }
        public ActionResult InsertSale(string year, string mounth, string consts, string Name, string Moth, string Spak, string Context)
        {
            string sql = string.Format(@"
if exists (select * from OA_CostContext where year={1} and mounth={2} and costcenter='{3}' and Name={4})
begin
	update OA_CostContext set context = '{5}' where year={1} and mounth={2} and costcenter='{3}' and Name={4}
end
else
begin
Insert into OA_CostContext(id,year,mounth,CostCenter,Name,Context,Moth,Spak) values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')
end
", Guid.NewGuid().ToString(), year, mounth, consts, Name, Context, Moth, Spak);
            DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功！" }.ToString());
        }

        public ActionResult GetSale(string year, string mounth, string consts, string Name, string Moth, string Spak, string Context)
        {
            string sql = string.Format(@"select Context from OA_CostContext where year={0} and mounth={1} and costcenter='{2}' and Name={3}", year, mounth, consts, Name, Context, Moth, Spak);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            var json = new
            {
                row = dt
            };
            return Content(json.ToJson());
        }

        //成本费用柱状图
        public ActionResult GetPayViewChart(string keywordsyear, string keywordsmounth)
        {
            try
            {
                string DepartmentCode = Request.Form["costCenter"];

                if (DepartmentCode == null || DepartmentCode == "0")
                {
                    DepartmentCode = ManageProvider.Provider.Current().DepartmentCode;
                }
                StringBuilder builder = new StringBuilder();
                builder.Append("select Category,AorB, sum(cast(Amount as decimal)) as 数量,'bar' as type from OA_CostAccount where 1=1 and Amount != '' ");
                if (!string.IsNullOrEmpty(keywordsyear))
                {
                    builder.AppendFormat(" and YearMake='{0}'", keywordsyear);
                }
                if (!string.IsNullOrEmpty(keywordsmounth))
                {
                    builder.AppendFormat(" and MouthMake='{0}'", keywordsmounth);
                }
                if (!string.IsNullOrEmpty(DepartmentCode) && DepartmentCode != "all")
                {
                    builder.AppendFormat(" and CostCenter='{0}'", DepartmentCode);
                }
                builder.Append("and cast(Amount as decimal)>0 group by Category,AorB");
                DataTable ListData = DataFactory.Database().FindTableBySql(builder.ToString());

                List<EChartModel> li = new List<EChartModel>();
                for (int j = 0; j < ListData.Rows.Count; j++)
                {
                    //判断实际费用是否大于0
                    string CategoryTemp = ListData.Rows[j]["category"].ToString();   //当前
                    string AorBTemp = ListData.Rows[j]["aorb"].ToString();
                    if (AorBTemp == "实际")
                    {
                        //判断是否大于0
                        DataRow[] Rows = ListData.Select("category='" + CategoryTemp + "' and aorb='" + AorBTemp + "'");
                        if (Rows.Length > 0)
                        {
                            int value = Convert.ToInt32(Convert.ToDecimal(Rows[0]["数量"].ToString()));

                            if (value > 0)
                            {
                                DataRow[] rowTemp = ListData.Select("category='" + CategoryTemp + "' and aorb='预算'");
                                if (rowTemp.Length == 0)
                                {
                                    EChartModel ecmTemp = new EChartModel();
                                    ecmTemp.group = "预算";
                                    ecmTemp.type = "bar";
                                    ecmTemp.name = CategoryTemp;
                                    ecmTemp.value = 0;
                                    li.Add(ecmTemp);
                                }
                                else
                                {
                                    //取出value
                                    EChartModel ecmTemp = new EChartModel();
                                    ecmTemp.group = "预算";
                                    ecmTemp.type = "bar";
                                    ecmTemp.name = CategoryTemp;
                                    ecmTemp.value = Convert.ToInt32(Convert.ToDecimal(rowTemp[0]["数量"].ToString()));
                                    li.Add(ecmTemp);
                                }
                                EChartModel ecm = new EChartModel();
                                ecm.group = AorBTemp;
                                ecm.type = "bar";
                                ecm.name = CategoryTemp;
                                ecm.value = Convert.ToInt32(Convert.ToDecimal(Rows[0]["数量"].ToString()));
                                li.Add(ecm);
                            }
                        }
                    }

                }
                string str = li.ToJson();
                return Content(li.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.StackTrace }.ToString());
            }
        }

        public ActionResult GetAllPayContrast(string keywordsyear)
        {
            try
            {
                string DepartmentCode = Request.Form["costCenter"];

                if (DepartmentCode == null || DepartmentCode == "0")
                {
                    DepartmentCode = ManageProvider.Provider.Current().DepartmentCode;
                }
                StringBuilder builder = new StringBuilder();
                builder.Append("select Category,MouthMake, sum(cast(Amount as decimal)) as 数量,'bar' as type from OA_CostAccount where 1=1 and AorB='实际'  and MouthMake<>'' ");
                if (!string.IsNullOrEmpty(keywordsyear))
                {
                    builder.AppendFormat(" and YearMake='{0}'", keywordsyear);
                }
                if (!string.IsNullOrEmpty(DepartmentCode) && DepartmentCode != "all")
                {
                    builder.AppendFormat(" and CostCenter='{0}'", DepartmentCode);
                }
                builder.Append(" group by Category,MouthMake");
                DataTable ListData = DataFactory.Database().FindTableBySql(builder.ToString());

                List<EChartModel> li = new List<EChartModel>();
                //string[] CategoryArr = new string[] { "薪酬", "福利", "差旅费", "办公费", "折旧摊销", "物料消耗", "维修保养" };

                StringBuilder sql = new StringBuilder(string.Format("select Category, sum(cast(Amount as decimal)) as 数量, 'pie' as type from OA_CostAccount where 1=1  and AorB = '实际' "));

                if (!string.IsNullOrEmpty(DepartmentCode) && DepartmentCode != "all")
                {
                    sql.AppendFormat(" and CostCenter='{0}'", DepartmentCode);
                }

                if (!string.IsNullOrEmpty(keywordsyear))
                {
                    sql.AppendFormat(" and YearMake='{0}'", keywordsyear);
                }
                sql.Append(" group by Category");
                DataTable CategoryDt = DataFactory.Database().FindTableBySql(sql.ToString());


                for (int i = 0; i < CategoryDt.Rows.Count; i++)
                {
                    int monthNumber = 12;
                    if (!string.IsNullOrEmpty(keywordsyear))
                    {
                        if (keywordsyear == DateTime.Now.Year.ToString())
                        {
                            monthNumber = DateTime.Now.Month;
                        }
                    }
                    for (int j = 1; j <= monthNumber; j++)
                    {
                        EChartModel ecm = new EChartModel();
                        string CategoryTemp = CategoryDt.Rows[i]["category"].ToString();   //当前
                        if (ListData.Rows.Count > 0)
                        {
                            DataRow[] Rows = ListData.Select("category='" + CategoryTemp + "' and mouthmake='" + j.ToString() + "'");
                            ecm.type = "line";
                            ecm.group = CategoryDt.Rows[i]["category"].ToString();
                            ecm.type = "line";
                            ecm.name = j.ToString();
                            if (Rows.Length > 0)
                            {
                                ecm.value = Convert.ToInt32(Convert.ToDecimal(Rows[0]["数量"].ToString()));
                            }
                            else
                            {
                                ecm.value = 0;
                            }
                            li.Add(ecm);
                        }

                    }
                }
                //li = li.Where(a => a.value != 0).ToList();
                string str = li.ToJson();
                return Content(li.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.StackTrace }.ToString());
            }
        }

        #endregion


        #region MFG工作看板
        public ActionResult MFGReportFormsView()
        {
            return View();
        }
        /// <summary>
        /// MFG图表中的值
        /// </summary>
        /// <param name="StartTime"> 开始时间</param>
        /// <param name="EndTime">结束时间</param>
        /// <param name="workId">员工编号</param>
        /// <param name="jobNum">工单号</param>
        /// <param name="depart">部门</param>
        /// <returns></returns>
        public ActionResult GetMFGViewEChartData(string StartTime, string EndTime, string workId, string jobNum, string depart)
        {

            try
            {
                DateTime dtStart = new DateTime();
                DateTime dtEnd = new DateTime();
                DataTable dt = TimeCardReportList(workId, depart, jobNum, StartTime, EndTime);
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        if (dt.Rows[0]["结束时间"].ToString() == "0")
                        {
                            dtEnd = DateTime.Now;
                        }
                        else
                        {
                            dtEnd = Convert.ToDateTime(dt.Rows[0]["日期"].ToString() + " " + dt.Rows[0]["结束时间"].ToString());
                        }
                        dtStart = Convert.ToDateTime(dt.Rows[dt.Rows.Count - 1]["日期"].ToString() + " " + dt.Rows[dt.Rows.Count - 1]["开始时间"].ToString());
                    }
                }

                //查询数据并判断
                string sql = string.Format("select * from(select datetime, worknum, workid, jobNum, LAG(dateTime) OVER(ORDER BY dateTime) as kssj, dateTime as jssj,isnull(datediff(second, LAG(dateTime) OVER(ORDER BY dateTime), dateTime), 0) as hs from[dbo].[MFG_ProductInfo] where   workId = '{0}'and jobNum = '{1}' ) as t where t.kssj >= '{2}' and t.jssj <= '{3}' ORDER BY dateTime", workId, jobNum, dtStart, dtEnd);
                //得到一个表
                DataTable ListData = DataFactory.Database().FindTableBySql(sql);
                DataRow dr = ListData.NewRow();
                dr["datetime"] = ListData.Rows[0]["kssj"].ToString();
                dr["worknum"] = Convert.ToInt32(ListData.Rows[0]["worknum"].ToString()) - 1;//得到第一次的个数
                dr["hs"] = ((TimeSpan)(Convert.ToDateTime(ListData.Rows[0]["kssj"].ToString()) - dtStart)).TotalSeconds;//得到第一次的耗时
                ListData.Rows.InsertAt(dr, 0);
                List<EChartModel> li = new List<EChartModel>();

                for (int i = 0; i < ListData.Rows.Count; i++)
                {
                    EChartModel ecm = new EChartModel();
                    ecm.group = "生产耗时";
                    ecm.name = ListData.Rows[i]["worknum"].ToString();
                    ecm.type = "line";
                    ecm.value = Convert.ToDecimal(ListData.Rows[i]["hs"].ToString());//显示每一个零件生产所耗时间
                    li.Add(ecm);
                }
                return Content(li.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.StackTrace }.ToString());
            }
        }
        /// <summary>
        /// 调用旧数据库
        /// </summary>
        /// <param name="timeCardUserNo"> 员工工号</param>
        /// <param name="timeCardDept">部门</param>
        /// <param name="timeCardJobNo">工单号</param>
        /// <param name="startDate">开始时间</param>
        /// <param name="endDate">结束时间</param>
        /// <returns></returns>
        public DataTable TimeCardReportList(string timeCardUserNo, string timeCardDept, string timeCardJobNo, string startDate, string endDate)
        {

            startDate = startDate.Replace("-", "/");
            endDate = endDate.Replace("-", "/");
            string timeCardConStr = "server=10.2.50.27;database=FlowProd;uid=sa;pwd=H@tDat3;";
            DataAccessManager dam = DataAccessFactory.Create(DBType.DBSqlServer, timeCardConStr);
            string procName = "";
            if (timeCardDept == "MFG")
            {
                procName = "SP_CALC_WOrkTime_MFG";
            }
            else if (timeCardDept == "QA" || timeCardDept == "PMC")
            {
                procName = "SP_CALC_WOrkTime_QA";
            }
            else if (timeCardDept == "ENG LAB")
            {
                procName = "SP_CALC_WOrkTime_LAB";
            }
            else if (timeCardDept == "PE" || timeCardDept == "DE" || timeCardDept == "AERO" || timeCardDept == "S&F" || timeCardDept == "AE" || timeCardDept == "PM")
            {
                procName = "SP_CALC_WOrkTime_ENGINEERING";
            }
            else if (timeCardDept == "Proto Shop")
            {
                procName = "SP_CALC_WOrkTime_ENGINEERING";
            }
            else if (timeCardDept == "ME")
            {
                procName = "SP_CALC_WOrkTime_ENGINEERING";
            }
            else
            {
                procName = "SP_CALC_WOrkTime_ENGINEERING";
            }
            string[] parmNames = { "IN_sdate", "IN_edate", "IN_chargenumber", "IN_empid", "IN_partcode", "IN_partname", "IN_workorder", "IN_workcenter", "IN_Dept" };
            string[] parmValues = { startDate, endDate, "", timeCardUserNo, "", "", timeCardJobNo, "", timeCardDept };
            DataSet ds = dam.ExecuteProcQuerySet(procName, DBParameter.CreateParms(dam, parmNames, parmValues));
            return ds.Tables[0];
        }

        #endregion
        #region 生产看板
        public ActionResult PMCReportFormsView()
        {
            return View();
        }
        #endregion

        public ActionResult PMLeader()
        {
            return View();
        }

        public ActionResult PMLeaderDetail()
        {
            return View();
        }

        public ActionResult DTCanlendar()
        {
            return View();
        }

        /// <summary>
        /// 新的3列版块，多标签版块功能视图
        /// </summary>
        /// <returns></returns>

        public ActionResult ThreeMoreIndex()
        {
            return View();
        }

        public ActionResult DisplayJalendar()
        {
            return View();
        }

        public ActionResult NotificationCenter()
        {
            return View();
        }

        /// <summary>
        /// 获取推送的消息
        /// </summary>
        /// <returns></returns>
        public ActionResult DisplayMessage(string count)
        {
            //List<Sys_SMS> _message_lists =
            //    DataFactory.Database()
            //        .FindListBySql<Sys_SMS>("select TOP " + Convert.ToInt32(count) + " * from Sys_SMS where isread=0  and SendTo='" +
            //                                ManageProvider.Provider.Current().UserId + "' order by CONVERT(datetime, RDT, 120) DESC");
            // List<message> _message_lists = DataFactory.Database().FindListBySql<message>("select replace(SubString(EmailDoc,CharIndex('<a',EmailDoc,1), CharIndex('</a>',EmailDoc,1)-CharIndex('<a',EmailDoc,1)+Len('</a>')),'~','''') as bt from Sys_SMS where (EmailTitle = '邮件通知' or EmailTitle = '通知' or EmailTitle = '发文上报' or EmailTitle = '收文上报' or EmailTitle = '车辆审批' or EmailTitle = '费用审批' or EmailTitle = '资产审批' or EmailTitle = '办公用品申购' or EmailTitle = '办公用品领用') and CharIndex('<a',EmailDoc,1) <> 0 and (SendTo='" + ManageProvider.Provider.Current().Code + "' or SendTo='" + ManageProvider.Provider.Current().UserId + "') and IsRead = 0 order by CONVERT(datetime, RDT, 120) DESC");
            List<message> _message_lists = DataFactory.Database().FindListBySql<message>(@"select Replace(Replace(EmailDoc,'</br>',''),'~','''') as bt 
 from Sys_SMS where (EmailTitle = '邮件通知' or EmailTitle = '通知' or EmailTitle like '%请假流程%' or EmailTitle like '%加班流程%'
  or EmailTitle like '%公务外出流程%' or EmailTitle like '%销假流程%' or EmailTitle like '%出差流程%') and CharIndex('<a',EmailDoc,1) <> 0 and (SendTo='" + ManageProvider.Provider.Current().Account + "' or SendTo='" + ManageProvider.Provider.Current().UserId + "') and IsRead = 0 order by CONVERT(datetime, RDT, 120) DESC");
            var JsonData = new
            {
                rows = _message_lists,
            };
            return Content(JsonData.ToJson());
        }

        /// <summary>
        /// 将提示的信息数据设置为已读
        /// </summary>
        /// <returns></returns>
        public void DealMessageReaded(string emailDoc)
        {
            DataFactory.Database().FindTableBySql("UPDATE Sys_SMS SET ISREAD=1 WHERE EmailDoc like '%" + emailDoc + "%'");
        }
        OA_FixedAssetConfirmBll oa_fix = new OA_FixedAssetConfirmBll();
        /// <summary>
        /// 获取当年每月的资产采购费用数据
        /// </summary>
        /// <returns></returns>
        public ActionResult GetZCCGData()
        {
            try
            {
                DataTable ListData = oa_fix.GetPageList(DateTime.Now.Year.ToString());
                var JsonData = new
                {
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
        Workflow_TaskBll tbll = new Workflow_TaskBll();
        public ActionResult GetSFWData(string swlcid, string fwlcid, JqGridParam jqgridparam)
        {
            DataTable listData = tbll.GetAllData(swlcid, fwlcid);

            var JsonData = new
            {
                rows = listData
            };
            return Content(JsonData.ToJson());
        }
        public ActionResult SFWFileList()
        {
            return View();
        }
        public ActionResult GetSFWFileList(string KeyValue, JqGridParam jqgridparam)
        {
            DataTable listData = tbll.GetFileList(KeyValue);

            var JsonData = new
            {
                rows = listData
            };
            return Content(JsonData.ToJson());
        }
        public void Download(string KeyValue)
        {
            DataTable dt = DataFactory.Database().FindTableBySql(@"SELECT * FROM Sys_FrmAttachmentDB WHERE MyPK='" + KeyValue + "'");
            if (dt.Rows.Count > 0)
            {
                string downpath = GetRealPath(dt.Rows[0]["FileFullName"].ToString());
                BP.Sys.PubClass.DownloadFile(downpath, dt.Rows[0]["FileName"].ToString());
            }
        }
        private string GetRealPath(string fileFullName)
        {
            bool isFile = false;
            string downpath = "";
            try
            {
                //如果相对路径获取不到可能存储的是绝对路径
                FileInfo downInfo = new FileInfo(Server.MapPath("~/" + fileFullName));
                isFile = true;
                downpath = Server.MapPath("~/" + fileFullName);
            }
            catch (Exception)
            {
                FileInfo downInfo = new FileInfo(fileFullName);
                isFile = true;
                downpath = fileFullName;
            }
            if (!isFile)
            {
                throw new Exception("没有找到下载的文件路径！");
            }

            return downpath;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="year"></param>
        /// <returns></returns>
        public ActionResult FindData(string year)
        {

            if (string.IsNullOrEmpty(year))
            {
                year = DateTime.Now.Year.ToString();
            }
            List<List<List<T_SaleData>>> li = new List<List<List<T_SaleData>>>();
            List<List<T_SaleData>> list = new List<List<T_SaleData>>();
            List<T_SaleData> dtO = DataFactory.Database().FindList<T_SaleData>(" and Syear='" + year + "' and SaleType='OEM' order by sortNum");
            List<T_SaleData> dtI = DataFactory.Database().FindList<T_SaleData>(" and Syear='" + year + "' and SaleType='IAM' order by sortNum");
            List<T_SaleData> dtH = DataFactory.Database().FindList<T_SaleData>(" and Syear='" + year + "' and SaleType='翰华' order by sortNum");
            List<T_SaleData> dtM = DataFactory.Database().FindList<T_SaleData>(" and Syear='" + year + "' and SaleType='汉美' order by sortNum");
            list.Add(dtO); list.Add(dtI);
            list.Add(dtH); list.Add(dtM);
            List<List<T_SaleData>> list1 = new List<List<T_SaleData>>();
            List<T_SaleData> dtO1 = DataFactory.Database().FindList<T_SaleData>(" and Syear='" + (Convert.ToInt32(year) - 1).ToString() + "' and SaleType='OEM' order by sortNum");
            List<T_SaleData> dtI1 = DataFactory.Database().FindList<T_SaleData>(" and Syear='" + (Convert.ToInt32(year) - 1).ToString() + "' and SaleType='IAM' order by sortNum");
            List<T_SaleData> dtH1 = DataFactory.Database().FindList<T_SaleData>(" and Syear='" + (Convert.ToInt32(year) - 1).ToString() + "' and SaleType='翰华' order by sortNum");
            List<T_SaleData> dtM1 = DataFactory.Database().FindList<T_SaleData>(" and Syear='" + (Convert.ToInt32(year) - 1).ToString() + "' and SaleType='汉美' order by sortNum");
            list1.Add(dtO1); list1.Add(dtI1);
            list1.Add(dtH1); list1.Add(dtM1);
            li.Add(list); li.Add(list1);
            return Content(JsonConvert.SerializeObject(li));
        }
        public ActionResult jiami(string arr)
        {
            string result = Convert.ToBase64String(Encoding.Default.GetBytes(arr));
            return Content(JsonConvert.ToString(result.Replace("=", "Y")));
        }
        public ActionResult jiemi(string SystemId)
        {
            try
            {
                string result = Encoding.Default.GetString(Convert.FromBase64String(SystemId));
                result = result.Replace("\u0006", "");
                return Content(JsonConvert.ToString(result.Replace("\u0018", "")));
            }
            catch (Exception )
            {
                throw;
            }
        }


        public ActionResult Getlister()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"with cr as (select Systemnumber from Base_information)
select * from Base_Module where ParentId = '0'
union all
									select * from Base_Module where Level=1 and Enabled=1 and SystemType in (select * from cr)
									union all
									select * from Base_Module where Level=2 and Enabled=1 and SystemType in (select * from cr) 
									and ParentId in (select ModuleId from Base_Module where Level=1 and Enabled=1 and SystemType in (select * from cr)) 
									union all
									select * from Base_Module where Level=2 and Enabled=1 and SystemType in (select * from cr) 
									and ParentId in (select ModuleId from Base_Module where Level=2 and Enabled=1 and SystemType in (select * from cr) 
									and ParentId in (select ModuleId from Base_Module where Level=1 and Enabled=1 and SystemType in (select * from cr))) ORDER BY ParentId ASC,SortCode ASC");
            List<Base_Module> list = DataFactory.Database().FindListBySql<Base_Module>(sb.ToString());
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            foreach (Base_Module item in list)
            {
                TreeJsonEntity tree = new TreeJsonEntity();
                bool hasChildren = false;
                List<Base_Module> childnode = list.FindAll(t => t.ParentId == item.ModuleId);
                if (childnode.Count > 0)
                {
                    hasChildren = true;
                }
                tree.id = item.ModuleId;
                tree.text = item.FullName;
                tree.value = item.ModuleId;
                tree.isexpand = item.Isexpand == 1 ? true : false;
                tree.complete = true;
                tree.hasChildren = hasChildren;
                tree.parentId = item.ParentId;
                tree.img = item.Icon != null ? "/Content/Images/Icon16/" + item.Icon : item.Icon;
                TreeList.Add(tree);
            }
            return Content(TreeList.TreeToJson());
        }



        public ActionResult GetPagetb(string ModuleId)
        {
            List<EChartModel> li = new List<EChartModel>();
            if (string.IsNullOrEmpty(ModuleId))
            {
                ModuleId = "9f8ce93a-fc2d-4914-a59c-a6b49494108f";
            }
            if (ModuleId == "9f8ce93a-fc2d-4914-a59c-a6b49494108f")
            {
                for (int i = 1; i < 13; i++)
                {
                    string year = DateTime.Now.ToString("yyyy");
                    string KS = year + "-" + i.ToString() + "-" + "01";
                    StringBuilder sb = new StringBuilder();
                    sb.AppendFormat(@"select a.ModuleId,b.FullName, COUNT(a.ModuleId) as cl from Base_SysLog a 
										left join base_module b on a.ModuleId =b.ModuleId
									 where a.CreateDate between '{0}' and '{1}'
									group by a.ModuleId, b.FullName ", Convert.ToDateTime(KS), time(i));
                    DataTable listtable = DataFactory.Database().FindTableBySql(sb.ToString());
                    for (int k = 0; k < 5; k++)
                    {
                        EChartModel ecm = new EChartModel();
                        ecm.group = group(k);
                        ecm.type = "bar";
                        ecm.name = i.ToString() + "月";
                        ecm.value = Length(k, listtable);
                        li.Add(ecm);
                    }
                }
            }
            else {
                StringBuilder strSql = new StringBuilder();
                strSql.AppendFormat(@"SELECT  *
                            FROM    (SELECT    l.SysLogId ,
                                                l.ObjectId ,
                                                l.LogType ,
                                                l.IPAddress ,
                                                l.IPAddressName ,
                                                c.FullName AS CompanyId ,
                                                D.FullName AS DepartmentId ,
                                                l.CreateDate ,
                                                l.CreateUserId ,
                                                l.CreateUserName ,
                                                m.FullName AS ModuleName ,
                                                m.ModuleId,
                                                l.Remark ,
                                                l.Status
                                      FROM      Base_SysLog l
                                                LEFT JOIN Base_Department d ON d.DepartmentId = l.DepartmentId
                                                LEFT JOIN Base_Company c ON c.CompanyId = l.CompanyId
                                                LEFT JOIN Base_Module m ON m.ModuleId = l.ModuleId
                                    ) A WHERE 1 = 1");
                if (!string.IsNullOrEmpty(ModuleId))
                {
                    strSql.AppendFormat(" AND ModuleId ='{0}' ", ModuleId);
                }
                DataTable list = DataFactory.Database().FindTableBySql(strSql.ToString());
                for (int i = 1; i < 13; i++)
                {
                    string year = DateTime.Now.ToString("yyyy");
                    string KS = year + "-" + i.ToString() + "-" + "01";
                    for (int k = 0; k < 9; k++)
                    {
                        if (k != 4 && k != 8)
                        {
                            DataRow[] dr = null;
                            EChartModel ecm = new EChartModel();
                            dr = list.Select("logtype='" + k.ToString() + "' and createdate >='" + Convert.ToDateTime(KS) + "'" + " AND createdate <= '" + time(i) + "'");
                            ecm.group = name(k);
                            ecm.type = "bar";
                            ecm.name = i.ToString() + "月";
                            ecm.value = dr.Length;
                            li.Add(ecm);
                        }
                        else
                        {
                        }
                    }
                }
            }
            return Content(li.ToJson());
        }
        public string name(int k)
        {
            string name = "";
            if (k == 0)
            {
                name = "登陆";
            }
            if (k == 1)
            {
                name = "新增";
            }
            if (k == 2)
            {
                name = "修改";
            }
            if (k == 3)
            {
                name = "删除";
            }
            if (k == 4)
            {
                name = "其他";
            }
            if (k == 5)
            {
                name = "访问";
            }
            if (k == 6)
            {
                name = "离开";
            }
            if (k == 7)
            {
                name = "查询";
            }
            if (k == 8)
            {
                name = "安全退出";
            }
            return name;
        }
        public DateTime time(int m)
        {
            string year = DateTime.Now.ToString("yyyy");
            string JS = "";
            if (m == 2)
            {
                JS = year + "-" + m.ToString() + "-" + "28";
            }
            else if (m == 3 || m == 5 || m == 7 || m == 8 || m == 10 || m == 12 || m == 1)
            {
                JS = year + "-" + m.ToString() + "-" + "31";
            }
            else
            {
                JS = year + "-" + m.ToString() + "-" + "30";
            }
            return Convert.ToDateTime(JS);
        }
        public ActionResult DESIndex()
        {
            return View();
        }
        public int Length(int k, DataTable list)
        {
            DataRow[] dr = null;
            if (k == 0)
            {
                dr = list.Select("cl >='" + 1 + "'" + " AND cl < '" + 100 + "'");
            }
            else if (k == 1)
            {
                dr = list.Select("cl >='" + 100 + "'" + " AND cl < '" + 500 + "'");
            }
            else if (k == 2)
            {
                dr = list.Select("cl >='" + 500 + "'" + " AND cl < '" + 1000 + "'");
            }
            else if (k == 3)
            {
                dr = list.Select("cl >='" + 1000 + "'" + " AND cl < '" + 2000 + "'");
            }
            else if (k == 4)
            {
                dr = list.Select("cl >='" + 2000 + "'");
            }
            return dr.Length;
        }
        public string group(int s)
        {
            string ker = "";
            if (s == 0)
            {
                ker = "1 - 100次";
            }
            else if (s == 1)
            {
                ker = "100 - 500次";
            }
            else if (s == 2)
            {
                ker = "500 - 1000次";
            }
            else if (s == 3)
            {
                ker = "1000 - 2000次";
            }
            else if (s == 4)
            {
                ker = "2000次及以上";
            }
            return ker;
        }
        #endregion

        public ActionResult CEOIndex()
        {
            return View();
        }
        public ActionResult BMIndex()
        {
            return View();
        }
        string Department2 = "";
        public ActionResult SubjectForm()
        {
            return View();
        }
        public ActionResult GridPageSubject()
        {

            string sql = string.Format(" select * from PR_Subject");
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(list.ToJson());
        }
        public ActionResult GridPageListPlayToo(string year, string mounth, string costcenter, string Km)
        {
            string stsql = " ";
            Department2 = costcenter;
            string Department = ManageProvider.Provider.Current().DepartmentCode;
            string UName = ManageProvider.Provider.Current().UserName;
            if (Department=="2700"|| UName == "唐尧"||Department=="2800")
            {
                if (Km != null && Km != "")
                {
                    stsql += "and CodeLevelB='" + Km + "'";
                }
                string str = "";
                if (year != "" && year != null)
                {
                    int sal = Convert.ToInt32(year) - 1;
                    str = "and YearMake='" + sal + "'";
                }
                string srr = "";
                if (mounth != "" && mounth != null)
                {
                    srr = " and MouthMake='" + mounth + "'";
                }

                string ttr = "";
                if (mounth != "" && mounth != null)
                {
                    ttr = " and MouthMake<= 12 ";
                }
                if (costcenter != "" && costcenter != null)
                {
                    stsql += " and CostCenter='" + costcenter + "'";
                }
                string sqls = string.Format(@" select distinct  CostCenter,isnull((select top 1 case when (select top 1 FullName from Base_Department where Code=CostCenter and Nature='一级部门')!=''
  then  (select top 1 FullName from Base_Department where Code=CostCenter and Nature='一级部门') else FullName end 
  as Fullname from Base_Department where Code=CostCenter ),'暂无描述') as cenms
  ,isnull((select top 1 Leader from OA_CostCode where 1=1 and Leader<>''and CostCode=CostCenter),'暂无') as fzr,centerms,zybglj,(zybglj/centerms)as syys,isnull(bysj,0) as bysj,isnull(qntq,0) as qntq,isnull(qntq-bysj,0) as cyje,
isnull((isnull(qntq-bysj,0)/qntq),0) as cytwo,isnull( byys,0)as byys,isnull((bysj-byys),0)as byt,isnull((bysj-byys)/byys,0) as byte,(centerms-zybglj) as sy,CodeLevelA,CodeLevelB,DescLevelA,DescLevelB from (
select CostCenter, (select sum( cast(Amount as numeric(18,4))) from OA_CostAccount where 1=1 and YearMake='{0}' and CostCenter= a.CostCenter  and AorB='预算') as centerms,
(select sum( cast(Amount as numeric(18,4))) from OA_CostAccount where YearMake='{0}' {4} and CostCenter= a.CostCenter  and AorB='实际')as zybglj,
(select sum( cast(Amount as numeric(18,4))) from OA_CostAccount where YearMake='{0}' {1}  and CostCenter= a.CostCenter and AorB='实际')as bysj,
(select sum( cast(Amount as numeric(18,4))) from OA_CostAccount where 1=1 {2} {1} and CostCenter= a.CostCenter  and AorB='实际')as qntq ,
(select sum( cast(Amount as numeric(18,4))) from OA_CostAccount where YearMake='{0}' {1} and CostCenter= a.CostCenter and AorB='预算') as byys,
isnull((select top 1 CodeLevelA from OA_CostAccount where YearMake='{0}' {1} and CostCenter= a.CostCenter ),'') as CodeLevelA,
isnull((select top 1 CodeLevelB from OA_CostAccount where YearMake='{0}' {1} and CostCenter= a.CostCenter ),'') as CodeLevelB,
isnull((select top 1 DescLevelA from OA_CostAccount where YearMake='{0}' {1} and CostCenter= a.CostCenter ),'') as DescLevelA,
isnull((select top 1 DescLevelB from OA_CostAccount where YearMake='{0}' {1} and CostCenter= a.CostCenter ),'') as DescLevelB        
 from OA_CostAccount a
 where YearMake='{0}' and AorB='实际') t where CostCenter !='' and CodeLevelA!=''  {3} order by CostCenter", year, srr, str, stsql, ttr);
                DataTable dt = DataFactory.Database().FindTableBySql(sqls.ToString());
                return Content(dt.ToJson());
            }
            else
            {
                return Content("");
            }
          
            
        }
        public ActionResult GridPageListPlay(string year, string mounth, string costcenter, string Km)
        {

            string stsql = " ";
            Department2 = costcenter;
            string Department = ManageProvider.Provider.Current().DepartmentCode;
            if (Department=="2700"||Department=="2800")
            {
                if (Km != null && Km != "")
                {
                    stsql += "and CodeLevelB='" + Km + "'";
                }
                string str = "";
                if (year != "" && year != null)
                {
                    int sal = Convert.ToInt32(year) - 1;
                    str = "and YearMake='" + sal + "'";
                }
                string srr = "";
                if (mounth != "" && mounth != null)
                {
                    srr = " and MouthMake='" + mounth + "'";
                }

                string ttr = "";
                if (mounth != "" && mounth != null)
                {
                    ttr = " and MouthMake<= 12";
                }
                if (costcenter!=""&&costcenter!=null)
                {
                    stsql += " and CostCenter='"+costcenter+"'";
                }

                string sqls = string.Format(@" select *,(select top 1 Context  from OA_CostContext l where l.Id=o.id  )contexts from ( select distinct  CostCenter,id,isnull((select top 1 case when (select top 1 FullName from Base_Department where Code=CostCenter and Nature='一级部门')!=''
  then  (select top 1 FullName from Base_Department where Code=CostCenter and Nature='一级部门') else FullName end 
  as Fullname from Base_Department where Code=CostCenter ),'暂无描述') as cenms
  ,isnull((select top 1 Leader from OA_CostCode where 1=1 and Leader<>''and CostCode=CostCenter),'暂无') as fzr,centerms,zybglj,(zybglj/centerms)as syys,isnull(bysj,0) as bysj,isnull(qntq,0) as qntq,isnull(qntq-bysj,0) as cyje,
isnull((isnull(qntq-bysj,0)/qntq),0) as cytwo,isnull( byys,0)as byys,isnull((bysj-byys),0)as byt,isnull((bysj-byys)/byys,0) as byte,(centerms-zybglj) as sy,CodeLevelA,CodeLevelB,DescLevelA,DescLevelB from (
select CostCenter, (select sum( cast(Amount as numeric(18,4))) from OA_CostAccount where 1=1 and YearMake='{0}' and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and AorB='预算') as centerms,
(select sum( cast(Amount as numeric(18,4))) from OA_CostAccount where YearMake='{0}' {4} and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and AorB='实际')as zybglj,
(select sum( cast(Amount as numeric(18,4))) from OA_CostAccount where YearMake='{0}'  {1}   and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and AorB='实际')as bysj,
(select sum( cast(Amount as numeric(18,4))) from OA_CostAccount where 1=1  {2} {1} and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and AorB='实际')as qntq ,
(select sum( cast(Amount as numeric(18,4))) from OA_CostAccount where YearMake='{0}'  {1} and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and AorB='预算') as byys,
isnull((select top 1 CodeLevelA from OA_CostAccount where YearMake='{0}'  {1} and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB),'') as CodeLevelA,
isnull((select top 1 CodeLevelB from OA_CostAccount where YearMake='{0}'  {1} and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB),'') as CodeLevelB,
isnull((select top 1 DescLevelA from OA_CostAccount where YearMake='{0}'  {1} and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB),'') as DescLevelA,
isnull((select top 1 DescLevelB from OA_CostAccount where YearMake='{0}'  {1} and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB),'') as DescLevelB,
isnull((select top 1 ID from OA_CostAccount where YearMake='{0}'  {1}  and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and Category=a.Category),'') as id         
 from OA_CostAccount a
 where YearMake='{0}' and AorB='实际') t where 1=1 and CodeLevelB !=''  {3}  ) o order by CostCenter
", year, srr, str, stsql, ttr);
                DataTable dt = DataFactory.Database().FindTableBySql(sqls.ToString());
                return Content(dt.ToJson());
            }
            else
            {
                return Content("");
            }
           
        }


        public void ExportExcelTo(string year, string mounth, string costcenter, string km)
        {   string Department = ManageProvider.Provider.Current().DepartmentCode;
            string filename = "部门费用" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称
            int sal = Convert.ToInt32(year) - 1;
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            string stsql = " ";
            Department = ManageProvider.Provider.Current().DepartmentCode;
            string code = ManageProvider.Provider.Current().Code;
            string UserName = ManageProvider.Provider.Current().UserName;
            if (code == "admin")
            {
                stsql = "and CostCenter='2800'";
            }
            else
            {
                if (Department == "2700")
                {
                    stsql = "and CostCenter='" + Department + "'";
                }
                else
                {
                    string sqlt = string.Format(@"SELECT distinct Code
                            FROM    ( SELECT    d.DepartmentId,
                                                c.FullName AS CompanyName,
                                                d.CompanyId,
                                                d.Code,
                                                d.FullName,
                                                d.ShortName,
                                                d.Nature,
                                                u.RealName AS Manager,
                                                d.Phone,
                                                d.Fax,
                                                d.Enabled,
                                                d.SortCode,
                                                d.Remark
                                      FROM      Base_Department d
                                                LEFT JOIN Base_Company c ON c.CompanyId = d.CompanyId
                                                LEFT JOIN dbo.Base_User u ON u.UserId = d.Manager
                                    ) T
                            WHERE   1 = 1 and Manager like'%{0}%'", UserName);
                    DataTable sy = DataFactory.Database().FindTableBySql(sqlt.ToString());
                    if (sy.Rows.Count > 0)
                    {
                        for (int i = 0; i < sy.Rows.Count; i++)
                        {

                            if (i == 0)
                                stsql = " and CostCenter='" + sy.Rows[i]["Code"].ToString() + "'";
                            else
                                stsql += " or CostCenter='" + sy.Rows[i]["Code"].ToString() + "'";

                        }

                    }
                }

            }
            if (km != "" && km != null)
            {
                stsql += "and CodeLevelB='" + km + "'";
            }

            string str = "";
            string srr = "";
            if (mounth != "" && mounth != null)
            {
                srr = " and MouthMake='" + mounth + "'";
            }

            string ttr = "";
            if (mounth != "" && mounth != null)
            {
                ttr = " and MouthMake<= 12 ";
            }

            string sqls = string.Format(@"  select distinct  CostCenter,id, isnull((select top 1 case when (select top 1 FullName from Base_Department where Code=CostCenter and Nature='一级部门')!=''
  then  (select top 1 FullName from Base_Department where Code=CostCenter and Nature='一级部门') else FullName end 
  as Fullname from Base_Department where Code=CostCenter ),'暂无描述') as cenms,CodeLevelB,CodeLevelA,DescLevelA,DescLevelB,category
  ,isnull((select top 1 Leader from OA_CostCode where 1=1 and Leader<>''and CostCode=CostCenter),'暂无') as fzr,centerms,zybglj,(zybglj/centerms)as syys,isnull(bysj,0) as bysj,isnull(qntq,0) as qntq,isnull(qntq-bysj,0) as cyje,
isnull((isnull(qntq-bysj,0)/qntq),0) as cytwo,isnull( byys,0)as byys,isnull((bysj-byys),0)as byt,isnull((bysj-byys)/byys,0) as byte,(centerms-zybglj) as sy,contexts  from (
select CostCenter,Category, (select sum( cast(Amount as numeric(18,4))) from OA_CostAccount where 1=1 and YearMake='{0}'  and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and AorB='预算' and Category=a.Category) as centerms,
(select sum( cast(Amount as numeric(18,4))) from OA_CostAccount where 1=1 and YearMake='{0}' {4} and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and AorB='实际' and Category=a.Category)as zybglj,
(select sum( cast(Amount as numeric(18,4))) from OA_CostAccount where 1=1 and YearMake='{0}' {1} and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and AorB='实际' and Category=a.Category)as bysj,
(select sum( cast(Amount as numeric(18,4))) from OA_CostAccount where 1=1 {2}  {1} and CostCenter= a.CostCenter and AorB='实际' and CodeLevelB=a.CodeLevelB and Category=a.Category)as qntq ,
(select sum( cast(Amount as numeric(18,4))) from OA_CostAccount where 1=1 and YearMake='{0}' {1} and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and AorB='预算' and Category=a.Category) as byys,
(select Context+'|' from OA_CostContext where CostCenter=a.CostCenter and CodeLevelB=a.CodeLevelB For XML PATH('')  ) as contexts,
isnull((select top 1 CodeLevelA from OA_CostAccount where YearMake='{0}' {1} and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and Category=a.Category),'') as CodeLevelA,
isnull((select top 1 CodeLevelB from OA_CostAccount where YearMake='{0}' {1} and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and Category=a.Category),'') as CodeLevelB,
isnull((select top 1 DescLevelA from OA_CostAccount where YearMake='{0}' {1} and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and Category=a.Category),'') as DescLevelA,
isnull((select top 1 DescLevelB from OA_CostAccount where YearMake='{0}' {1} and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and Category=a.Category),'') as DescLevelB,
isnull((select top 1 Contextto from OA_CostAccount where YearMake='{0}' {1} and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and Category=a.Category),'') as context,
isnull((select top 1 ID from OA_CostAccount where YearMake='{0}' {1}  and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and Category=a.Category),'') as id            
 from OA_CostAccount a
 where YearMake='{0}' and AorB='实际') t where CostCenter !='' and CodeLevelB!='' {3}", year, srr, str, stsql, ttr);
            DataTable dt = DataFactory.Database().FindTableBySql(sqls.ToString());
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                di1.Add(new int[] { 1 + i, 0 }, dt.Rows[i]["costcenter"].ToString());
                di1.Add(new int[] { 1 + i, 1 }, dt.Rows[i]["category"].ToString());
                di1.Add(new int[] { 1 + i, 2 }, dt.Rows[i]["cenms"].ToString());
                di1.Add(new int[] { 1 + i, 3 }, dt.Rows[i]["codelevela"].ToString());
                di1.Add(new int[] { 1 + i, 4 }, dt.Rows[i]["codelevelb"].ToString());
                di1.Add(new int[] { 1 + i, 5 }, dt.Rows[i]["desclevelb"].ToString());
                di1.Add(new int[] { 1 + i, 6 }, dt.Rows[i]["sy"].ToString());
                di1.Add(new int[] { 1 + i, 7 }, dt.Rows[i]["centerms"].ToString());
                di1.Add(new int[] { 1 + i, 8 }, dt.Rows[i]["zybglj"].ToString());
                di1.Add(new int[] { 1 + i, 9 }, dt.Rows[i]["syys"].ToString());
                di1.Add(new int[] { 1 + i, 10 }, dt.Rows[i]["bysj"].ToString());
                di1.Add(new int[] { 1 + i, 11 }, dt.Rows[i]["byys"].ToString());
                di1.Add(new int[] { 1 + i, 12 }, dt.Rows[i]["byt"].ToString());
                di1.Add(new int[] { 1 + i, 13 }, dt.Rows[i]["byte"].ToString());
                di1.Add(new int[] { 1 + i, 14 }, dt.Rows[i]["contexts"].ToString());
            }

            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\部门费用.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", di1, null);
            //filename = Server.UrlDecode("Proforma Invoice-" + fhEntity.FhDh + ".xls");//返回客户端文件名称
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }
             
        public ActionResult GridPageListPlayTo(string year, string mounth, string km)
        {
               string Department = ManageProvider.Provider.Current().DepartmentCode;
            string stsql = "";
            Department = ManageProvider.Provider.Current().DepartmentCode;
            string code = ManageProvider.Provider.Current().Code;
            string UserName = ManageProvider.Provider.Current().UserName;
            if (code == "admin")
            {
                stsql = "and CostCenter='2800'";
            }
            if (UserName== "杨邑")
            {
                stsql = "and CostCenter='2571'";
            }
            if (UserName == "张寅"||UserName== "李庭庭")
            {
                stsql = "and CostCenter='2530'";
            }
            if (UserName == "盛晓慧")
            {
                stsql = "and CostCenter='2100'";
            }
            else
            {
                if (Department == "2700")
                {
                    stsql = "and CostCenter='" + Department + "'";
                }
                else
                {
                    string sqlt = string.Format(@"SELECT distinct Code
                            FROM    ( SELECT    d.DepartmentId ,
                                                c.FullName AS CompanyName ,
                                                d.CompanyId ,
                                                d.Code ,
                                                d.FullName ,
                                                d.ShortName ,
                                                d.Nature ,
                                                u.RealName AS Manager ,
                                                d.Phone ,
                                                d.Fax ,
                                                d.Enabled ,
                                                d.SortCode ,
                                                d.Remark
                                      FROM      Base_Department d
                                                LEFT JOIN Base_Company c ON c.CompanyId = d.CompanyId
                                                LEFT JOIN dbo.Base_User u ON u.UserId = d.Manager
                                    ) T
                            WHERE   1 = 1 and Manager like'%{0}%'", UserName);
                    DataTable sy = DataFactory.Database().FindTableBySql(sqlt.ToString());
                    if (sy.Rows.Count > 0)
                    {
                        for (int i = 0; i < sy.Rows.Count; i++)
                        {

                            if (i == 0)
                                stsql = " and CostCenter='" + sy.Rows[i]["Code"].ToString() + "'";
                            else
                                stsql += " or CostCenter='" + sy.Rows[i]["Code"].ToString() + "'";

                        }

                    }
                }

            }
            if (km != "" && km != null)
            {
                stsql += "and CodeLevelB='" + km + "'";
            }

            string str = "";
            string srr = "";
            if (mounth != "" && mounth != null)
            {
                srr = " and MouthMake='" + mounth + "'";
            }

            string ttr = "";
            if (mounth != "" && mounth != null)
            {
                ttr = " and MouthMake<= 12 ";
            }

            string sqls = string.Format(@" select * ,(select top 1 Context  from OA_CostContext l where l.Id=o.id  )contexts from ( select distinct  CostCenter,id, isnull((select top 1 case when (select top 1 FullName from Base_Department where Code=CostCenter and Nature='一级部门')!=''
  then  (select top 1 FullName from Base_Department where Code=CostCenter and Nature='一级部门') else FullName end 
  as Fullname from Base_Department where Code=CostCenter ),'暂无描述') as cenms,CodeLevelB,CodeLevelA,DescLevelA,DescLevelB,category
  ,isnull((select top 1 Leader from OA_CostCode where 1=1 and Leader<>''and CostCode=CostCenter),'暂无') as fzr,centerms,zybglj,(zybglj/centerms)as syys,isnull(bysj,0) as bysj,isnull(qntq,0) as qntq,isnull(qntq-bysj,0) as cyje,
isnull((isnull(qntq-bysj,0)/qntq),0) as cytwo,isnull( byys,0)as byys,isnull((bysj-byys),0)as byt,isnull((bysj-byys)/byys,0) as byte,(centerms-zybglj) as sy  from (
select CostCenter,Category, (select sum( cast(Amount as numeric(18,4))) from OA_CostAccount where 1=1 and YearMake='{0}'  and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and AorB='预算' and Category=a.Category) as centerms,
(select sum( cast(Amount as numeric(18,4))) from OA_CostAccount where 1=1 and YearMake='{0}' {4} and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and AorB='实际' and Category=a.Category)as zybglj,
(select sum( cast(Amount as numeric(18,4))) from OA_CostAccount where 1=1 and YearMake='{0}' {1} and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and AorB='实际' and Category=a.Category)as bysj,
(select sum( cast(Amount as numeric(18,4))) from OA_CostAccount where 1=1 {2}  {1} and CostCenter= a.CostCenter and AorB='实际' and CodeLevelB=a.CodeLevelB and Category=a.Category)as qntq ,
(select sum( cast(Amount as numeric(18,4))) from OA_CostAccount where 1=1 and YearMake='{0}' {1} and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and AorB='预算' and Category=a.Category) as byys,
isnull((select top 1 CodeLevelA from OA_CostAccount where YearMake='{0}' {1} and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and Category=a.Category),'') as CodeLevelA,
isnull((select top 1 CodeLevelB from OA_CostAccount where YearMake='{0}' {1} and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and Category=a.Category),'') as CodeLevelB,
isnull((select top 1 DescLevelA from OA_CostAccount where YearMake='{0}' {1} and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and Category=a.Category),'') as DescLevelA,
isnull((select top 1 DescLevelB from OA_CostAccount where YearMake='{0}' {1} and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and Category=a.Category),'') as DescLevelB,
isnull((select top 1 Contextto from OA_CostAccount where YearMake='{0}' {1} and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and Category=a.Category),'') as context,
isnull((select top 1 ID from OA_CostAccount where YearMake='{0}' {1}  and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and Category=a.Category),'') as id            
 from OA_CostAccount a
 where YearMake='{0}' and AorB='实际') t where CostCenter !='' and CodeLevelB!='' {3} ) o  order by CostCenter ", year, srr, str, stsql, ttr);
            DataTable dt = DataFactory.Database().FindTableBySql(sqls.ToString());
            return Content(dt.ToJson());
        }
        public ActionResult BinDingItemsJson()
        {
            //List<Base_DataDictionaryDetail> list = base_datadictionarybll.GetDataDictionaryDetailListByCode(Code);
            string sql = string.Format(" select distinct  CostCenter from OA_CostAccount where AorB='预算' and CostCenter!=''");
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(list.ToJson());
        }
        public ActionResult updates(string id, string Context, string costcenter)
        {
            string ids = Guid.NewGuid().ToString();
            //List<Base_DataDictionaryDetail> list = base_datadictionarybll.GetDataDictionaryDetailListByCode(Code);

            string sqls = string.Format(" delete from  OA_CostContext where id='{0}'", id);
             DataFactory.Database().FindTableBySql(sqls.ToString());
            string sql = string.Format("  insert into OA_CostContext(Id,CostCenter,Context) values('{0}','{1}','{2}')", id, costcenter, Context);
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(list.ToJson());
        }

        public ActionResult BinDingItemsJsonTo()
        {   string Department = ManageProvider.Provider.Current().DepartmentCode;
            string ssql = "";
            if (Department == "" || Department == null)
            {
                ssql = "and CostCenter='2800'";
            }
            else
            {
                ssql = "and CostCenter='" + Department + "'";
            }
            //List<Base_DataDictionaryDetail> list = base_datadictionarybll.GetDataDictionaryDetailListByCode(Code);
            string sql = string.Format(" select distinct  CodeLevelB from OA_CostAccount where AorB='预算' and CostCenter!='' {0}", ssql);
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(list.ToJson());
        }
        public ActionResult BinDingItemsJsonToo()
        {
            string sql = string.Format(" select distinct  CodeLevelB from OA_CostAccount where AorB='预算' and CostCenter!='' ");
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(list.ToJson());
        }
        public ActionResult UpteIndex()
        {
            return View();
        }
        /// <summary>
        /// 导出Excel
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="Year"></param>
        /// <param name="playear"></param>
        public void ExportExcel(string year, string mounth, string costcenter)
        {
            string filename = "成本费用" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称
            int sal = Convert.ToInt32(year) - 1;
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            string sqls = string.Format(@"select distinct  CostCenter  ,isnull((select top 1 Leader from OA_CostCode where 1=1 and Leader<>''and CostCode=CostCenter),'暂无') as fzr,const,centerms,zybglj,(zybglj/centerms)as syys,isnull(bysj,0) as bysj,isnull(qntq,0) as qntq,isnull(qntq-bysj,0) as cyje,
isnull((isnull(qntq-bysj,0)/qntq),0) as cytwo,isnull( byys,0)as byys,isnull((bysj-byys),0)as byt,isnull((bysj-byys)/byys,0) as byte,contexts from (
select CostCenter,'' as const, (select sum( cast(Amount as numeric(18,4))) from OA_CostAccount where YearMake='{0}'  and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB  and AorB='预算') as centerms,
(select sum( cast(Amount as numeric(18,4))) from OA_CostAccount where YearMake='{0}' and MouthMake<='{1}' and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and AorB='实际')as zybglj,
(select sum( cast(Amount as numeric(18,4))) from OA_CostAccount where YearMake='{0}' and MouthMake='{1}' and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and AorB='实际')as bysj,
(select sum( cast(Amount as numeric(18,4))) from OA_CostAccount where YearMake='{2}' and MouthMake='{1}' and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and AorB='实际')as qntq ,
(select sum( cast(Amount as numeric(18,4))) from OA_CostAccount where YearMake='{0}' and MouthMake='{1}' and CostCenter= a.CostCenter and CodeLevelB=a.CodeLevelB and AorB='预算') as byys,
(select Context+'|' from OA_CostContext where CostCenter=a.CostCenter For XML PATH('')  ) as contexts       
 from OA_CostAccount a
 where YearMake='{0}' and AorB='预算') t ", year, mounth, sal);
            DataTable dt = DataFactory.Database().FindTableBySql(sqls.ToString());
            di2.Add(new int[] { 3, 0 }, dt);
            di1.Add(new int[] { 1, 2 }, year);
            di1.Add(new int[] { 1, 4 }, mounth);
            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\成本费用.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", di1, di2);
            //filename = Server.UrlDecode("Proforma Invoice-" + fhEntity.FhDh + ".xls");//返回客户端文件名称
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }




        public ActionResult CJIndex()
        {
            return View();
        }
    }
    public class message
    {
        ///// <summary>
        ///// 通知内容
        ///// </summary>
        //public string btDoc { get; set; }
        /// <summary>
        /// 通知标题
        /// </summary>
        public string bt { get; set; }
    }

    public class MyChartModel
    {
        public string name;
        public List<EChartModel> charts;
    }


}
