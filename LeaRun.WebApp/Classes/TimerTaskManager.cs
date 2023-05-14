using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Threading;
using System.Timers;
//using HAWebMvc.App.Cache;
//using HAWebMvc.DaoNAdo;
//using HAWebMvc.Domain.System;

using LeaRun.Entity;
using System.Text;
using LeaRun.Repository;
using System.Web.Mvc;
using LeaRun.WebApp.Areas.CommonModule.Controllers;
using System.Data;
using LeaRun.Utilities;
using System.Configuration;
using System.Runtime.InteropServices;

namespace LeaRun.WebApp
{
    public class TimerTaskManager
    {
        private static TimerTaskManager instance = new TimerTaskManager();
        //public static string isServer;
        //本地调试将该字段改为true,上传到服务器改为false
        public static bool isLocal = false;
        private TimerTaskManager()
        { }
        public static TimerTaskManager GetInstance()
        {
            return instance;
        }
        public void RunTask()
        {
            if (ConfigurationManager.AppSettings["IsServer"].ToString().Trim() == "0")
            {
                isLocal = true;
            }
            Thread thred = new Thread(new ThreadStart(ThreadProc));
            thred.Start();
        }
        private void ThreadProc()
        {
            System.Timers.Timer myTimer = new System.Timers.Timer(1000 * 60);
            myTimer.Elapsed += new ElapsedEventHandler(TimerElapsed);
            myTimer.Enabled = true;
            myTimer.AutoReset = true;
        }
        [DllImportAttribute("kernel32.dll", EntryPoint = "SetProcessWorkingSetSize", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
        private static extern int SetProcessWorkingSetSize(IntPtr process, int minimumWorkingSetSize, int maximumWorkingSetSize);
        /// <summary>
        /// 清理内存
        /// </summary>
        private void ClearMemory()
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            SetProcessWorkingSetSize(System.Diagnostics.Process.GetCurrentProcess().Handle, -1, -1);
        }

        private void TimerElapsed(object source, ElapsedEventArgs e)
        {
            List<S_TimerTask> tasks = AppCoreCache.GetInstance().GetSTimerTasks();
            //messageHelp.SendText();
            string temp = DateTime.Now.ToString("HH:mm");

            ////每天6点执行一次
            //if (DateTime.Now.ToString("HH:mm") == "13:15")
            //{
            //    //取数据库中查找需要执行的函数并执行
            //    string sql = string.Format(@"select * from S_CommonTimeTask");
            //    DataTable dt = DataFactory.Database().FindTableBySql("select * from S_CommonTimeTask");

            //    Assembly ass = Assembly.LoadFile(AppDomain.CurrentDomain.BaseDirectory + "bin\\"+ "YingZhi.PM.dll");
            //    Type type = ass.GetType("LeaRun.WebApp.TimerTasks");
            //    //object obj = ass.CreateInstance("LeaRun.WebApp.TimerTasks");

            //    for (int i = 0; i < dt.Rows.Count; i++)
            //    {
            //        MethodInfo method = type.GetMethod(dt.Rows[i]["methodname"].ToString().Trim());
            //        object ret = method.Invoke(null,new object[] { dt.Rows[i]["reminddays"],"其它信息" });

            //        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> {"kyle.sun@herm-archer.com" }, null, null, null, dt.Rows[i]["emailname"].ToString(), (string)ret);
            //    }
            //}

            if (tasks != null && tasks.Count > 0)
            {
                ClearMemory();
                //测试自定义
                //设定每过多少分钟执行一次该方法
                List<S_TimerTask> custom = tasks.Where(task => task.TaskType == "自定义").ToList();
                if (custom.Count > 0)
                {
                    foreach (var sTimerTask in custom)
                    {
                        if (sTimerTask.TaskTime.Length > 0)
                        {
                            int timers = Convert.ToInt32(sTimerTask.TaskTime);
                            if (DateTime.Now.Minute % timers == 0)
                            {
                                Thread t = new Thread(new ParameterizedThreadStart(TimeTaskRun));
                                t.Start(sTimerTask);
                                //TimeTaskRun(sTimerTask);
                            }
                        }
                    }
                }



                List<S_TimerTask> customxs = tasks.Where(task => task.TaskType == "一小时").ToList();
                if (customxs.Count > 0)
                {
                    foreach (var sTimerTask in customxs)
                    {
                        if (sTimerTask.TaskTime.Length > 0)
                        {
                            int timers = Convert.ToInt32(sTimerTask.TaskTime);
                            if ((DateTime.Now.Hour == 1 || DateTime.Now.Hour == 2 || DateTime.Now.Hour == 3 || DateTime.Now.Hour == 4 || DateTime.Now.Hour == 5 || DateTime.Now.Hour == 6 || DateTime.Now.Hour == 7 || DateTime.Now.Hour == 8 || DateTime.Now.Hour == 9 || DateTime.Now.Hour == 10 || DateTime.Now.Hour == 11 ||
                                DateTime.Now.Hour == 12 || DateTime.Now.Hour == 13 || DateTime.Now.Hour == 14 || DateTime.Now.Hour == 15 || DateTime.Now.Hour == 16 || DateTime.Now.Hour == 17 || DateTime.Now.Hour == 18
                                 || DateTime.Now.Hour == 19 || DateTime.Now.Hour == 20 || DateTime.Now.Hour == 21 || DateTime.Now.Hour == 22 || DateTime.Now.Hour == 23 || DateTime.Now.Hour == 24) && DateTime.Now.Minute == 25)
                            {
                                Thread t = new Thread(new ParameterizedThreadStart(TimeTaskRun));
                                t.Start(sTimerTask);
                                //TimeTaskRun(sTimerTask);
                            }
                        }
                    }
                }



                List<S_TimerTask> customHour = tasks.Where(task => task.TaskType == "自定义小时").ToList();
                if (customHour.Count > 0)
                {
                    foreach (var sTimerTask in customHour)
                    {
                        if (sTimerTask.TaskTime.Length > 0)
                        {
                            int timers = Convert.ToInt32(sTimerTask.TaskTime);//1H\2H\6H
                            switch (timers)
                            {
                                case 1:
                                    if ((DateTime.Now.Hour == 9 || DateTime.Now.Hour == 10 || DateTime.Now.Hour == 11 || DateTime.Now.Hour == 12 || DateTime.Now.Hour == 13 || DateTime.Now.Hour == 14 || DateTime.Now.Hour == 15 || DateTime.Now.Hour == 16 || DateTime.Now.Hour == 17) && DateTime.Now.Minute == 0)
                                    {
                                        Thread t = new Thread(new ParameterizedThreadStart(TimeTaskRun));
                                        t.Start(sTimerTask);
                                        //TimeTaskRun(sTimerTask);
                                    }
                                    break;
                                case 2:
                                    if ((DateTime.Now.Hour == 9 || DateTime.Now.Hour == 11 || DateTime.Now.Hour == 13 || DateTime.Now.Hour == 15 || DateTime.Now.Hour == 17) && DateTime.Now.Minute == 0)
                                    {
                                        Thread t = new Thread(new ParameterizedThreadStart(TimeTaskRun));
                                        t.Start(sTimerTask);
                                        //TimeTaskRun(sTimerTask);
                                    }
                                    break;
                                case 4:
                                    if ((DateTime.Now.Hour == 9 || DateTime.Now.Hour == 13 || DateTime.Now.Hour == 17) && DateTime.Now.Minute == 0)
                                    {
                                        Thread t = new Thread(new ParameterizedThreadStart(TimeTaskRun));
                                        t.Start(sTimerTask);
                                        //TimeTaskRun(sTimerTask);
                                    }
                                    break;
                                case 8:
                                    if ((DateTime.Now.Hour == 9 || DateTime.Now.Hour == 17) && DateTime.Now.Minute == 0)
                                    {
                                        Thread t = new Thread(new ParameterizedThreadStart(TimeTaskRun));
                                        t.Start(sTimerTask);
                                        //TimeTaskRun(sTimerTask);
                                    }
                                    break;
                                default:
                                    break;
                            }
                        }
                    }
                }


                //代码不能动
                List<S_TimerTask> tasksEveryDay = tasks.Where(task => task.TaskType == "每天").ToList();
                if (tasksEveryDay.Count > 0)
                {
                    foreach (var sTimerTask in tasksEveryDay)
                    {
                        if (sTimerTask.TaskTime.Contains("|"))
                        {
                            sTimerTask.TaskTime = sTimerTask.TaskTime.Split('|')[0];
                        }
                        string[] times = sTimerTask.TaskTime.Split(':');
                        if (Convert.ToInt32(times[0]) == DateTime.Now.Hour && Convert.ToInt32(times[1]) == DateTime.Now.Minute)
                        {
                            Thread t = new Thread(new ParameterizedThreadStart(TimeTaskRun));
                            t.Start(sTimerTask);
                            //TimeTaskRun(sTimerTask);
                        }
                    }
                }
                List<S_TimerTask> tasksEveryWeek = tasks.Where(task => task.TaskType == "每周").ToList();
                if (tasksEveryWeek.Count > 0)
                {
                    DateTime now = DateTime.Now;
                    foreach (var sTimerTask in tasksEveryWeek)
                    {
                        string[] weekTime = sTimerTask.TaskTime.Split('|');
                        string dayOfWeek = weekTime[0];
                        string taskTime = weekTime[1];
                        if (HAWebMvc.Util.StringUtil.GetDayOfWeekNum(now) == dayOfWeek)
                        {
                            string[] times = taskTime.Split(':');
                            if (Convert.ToInt32(times[0]) == DateTime.Now.Hour && Convert.ToInt32(times[1]) == DateTime.Now.Minute)
                            {
                                Thread t = new Thread(new ParameterizedThreadStart(TimeTaskRun));
                                t.Start(sTimerTask);
                                //TimeTaskRun(sTimerTask);
                            }
                        }
                    }
                }
                List<S_TimerTask> tasksEveryMonth = tasks.Where(task => task.TaskType == "每月").ToList();
                if (tasksEveryMonth.Count > 0)
                {
                    DateTime now = DateTime.Now;
                    foreach (var sTimerTask in tasksEveryMonth)
                    {
                        string[] monthDay = sTimerTask.TaskTime.Split('|');
                        string dayOfMonth = monthDay[0];
                        string taskTime = monthDay[1];
                        if (now.Day == Convert.ToInt32(dayOfMonth))
                        {
                            string[] times = taskTime.Split(':');
                            if (Convert.ToInt32(times[0]) == DateTime.Now.Hour && Convert.ToInt32(times[1]) == DateTime.Now.Minute)
                            {
                                Thread t = new Thread(new ParameterizedThreadStart(TimeTaskRun));
                                t.Start(sTimerTask);
                                //TimeTaskRun(sTimerTask);
                            }
                        }
                    }
                }
                List<S_TimerTask> tasksEveryYear = tasks.Where(task => task.TaskType == "每年").ToList();
                if (tasksEveryYear.Count > 0)
                {
                    DateTime now = DateTime.Now;
                    foreach (var sTimerTask in tasksEveryYear)
                    {
                        string[] monthAndDay = sTimerTask.TaskTime.Split('|');
                        string monthDay = monthAndDay[0];
                        string taskTime = monthAndDay[1];
                        if (now.ToString("MMdd") == monthDay)
                        {
                            string[] times = taskTime.Split(':');
                            if (Convert.ToInt32(times[0]) == DateTime.Now.Hour && Convert.ToInt32(times[1]) == DateTime.Now.Minute)
                            {
                                Thread t = new Thread(new ParameterizedThreadStart(TimeTaskRun));
                                t.Start(sTimerTask);
                                //TimeTaskRun(sTimerTask);
                            }
                        }
                    }
                }
            }
        }

        public void TimeTaskRun(object sTimerTask)
        {
            StringBuilder sb = new StringBuilder();
            DateTime start = DateTime.Now, end = DateTime.Now;
            string sqlTaskRunRecord = "";
            try
            {
                Assembly ass = Assembly.LoadFile(AppDomain.CurrentDomain.BaseDirectory + "bin\\" + ((S_TimerTask)sTimerTask).AssemblyName);
                Type type = ass.GetType(((S_TimerTask)sTimerTask).ClassName);
                MethodInfo method = type.GetMethod(((S_TimerTask)sTimerTask).MethodName);
                object obj = ass.CreateInstance(((S_TimerTask)sTimerTask).ClassName);
                TimerTasks tt = new TimerTasks();
                start = DateTime.Now;
                sqlTaskRunRecord = string.Format(@"INSERT INTO S_TimerTask_Run(ID,
                                TaskId,StartTime,EndTime,RunState,Marks)
                                VALUES ('{0}','{1}','{2}','{3}','1',1)", HAWebMvc.Util.GuidUtil.NewTimeTagGuid18(),
                   ((S_TimerTask)sTimerTask).id, start, start);
                sb.Append(sqlTaskRunRecord);
                if (isLocal)
                {
                    #region 2022
                    //tt.PRMRBG(((S_TimerTask)sTimerTask).id);
                    //tt.DJSMBG(((S_TimerTask)sTimerTask).id);
                    //tt.EFLOWDBSX(sTimerTask.id);
                    //tt.HSXTZDCL(((S_TimerTask)sTimerTask).id);
                    //tt.EveryDayYKEmail(sTimerTask.id);
                    // tt.HSXTYCCLQK(((S_TimerTask)sTimerTask).id);
                    //tt.HSXTSSHB(((S_TimerTask)sTimerTask).id);
                    //tt.SWAHSXTSSHB(((S_TimerTask)sTimerTask).id);
                    //tt.MLTFHMonthEmail(sTimerTask.id);
                    //tt.MFG_QXYAlarm();
                    //tt.KeyWordSend(sTimerTask.id);
                    //tt.TaskXFJLFactory(sTimerTask.id);
                    //tt.KQDataSyn(sTimerTask.id);
                    //tt.QAInspectionTour(((S_TimerTask)sTimerTask).id);
                    //tt.MFG_QXYAlarm(sTimerTask.id);
                    //tt.VPNHistoryEmail(sTimerTask.id);
                    //tt.TemperatureEmail(sTimerTask.id);
                    //tt.FsEmail(sTimerTask.id);
                    //tt.SysQADData();
                    //tt.SendSalePriceEmail("");
                    //tt.PreviousVisit(((S_TimerTask)sTimerTask).id);  //新人入职提醒
                    //tt.SendCommonEmail(sTimerTask.id);           
                    //tt.Weeklyupload(sTimerTask.id);
                    //tt.MFG_QXYAlarm(sTimerTask.id);
                    //tt.weeklyReceivable(((S_TimerTask)sTimerTask).id);
                    //tt.weeklyReceivableGW(((S_TimerTask)sTimerTask).id);
                    // tt.advanceFive(((S_TimerTask)sTimerTask).id);
                    //method.Invoke(obj, new string[] { sTimerTask.id });
                    //tt.PreviousVisitAb(sTimerTask.id);
                    //tt.DataQAD(sTimerTask.id);//QDA同步
                    //tt.SendEamilPlay(((S_TimerTask)sTimerTask).id);//开灯下工单
                    //tt.MFG_WYCAlarm();
                    //tt.ISS_RJXFlarm();
                    //tt.GYGZYJ(sTimerTask.id);
                    //tt.RWYQ(sTimerTask.id);
                    //tt.RWYQtr(sTimerTask.id);
                    //tt.MFileFroduction(sTimerTask.id);
                    //tt.SBYCBJ(sTimerTask.id);
                    //tt.ZBZTBG(sTimerTask.id);
                    //tt.Timecard(sTimerTask.id);
                    //tt.SCJHEamil(((S_TimerTask)sTimerTask).id);
                    //tt.SCJHEamilTo(((S_TimerTask)sTimerTask).id);
                    //tt.Timecard(sTimerTask.id);
                    //tt.DSGXYJ(((S_TimerTask)sTimerTask).id);
                    //tt.KHXFJK(sTimerTask.id);
                    //tt.PMCTBdataNew(sTimerTask.id);
                    //tt.SSSLTime(sTimerTask.id);
                    //tt.RestDaySendToCEO(((S_TimerTask)sTimerTask).id);//排班计划
                    //tt.SXG(((S_TimerTask)sTimerTask).id);
                    //tt.PXStime(sTimerTask.id);
                    //tt.SCJHDSXG(sTimerTask.id);
                    //tt.PMC_LCDD("");
                    //tt.WLDG(sTimerTask.id);
                    //tt.MaterialCirculationRecorded(sTimerTask.id);//物料流转每日记录
                    //tt.WeChatMemberNonAsync(sTimerTask.id);
                    //tt.DownloadProduction(((S_TimerTask)sTimerTask).id);
                    //tt.SelGDJSBG(((S_TimerTask)sTimerTask).id,"");
                    //tt.RestDaySendToBao(((S_TimerTask)sTimerTask).id);//发送保安排班计划
                    // tt.SEmail(((S_TimerTask)sTimerTask).id);
                    //tt.ZPXMRBG(((S_TimerTask)sTimerTask).id);
                    //tt.GLBJ(((S_TimerTask)sTimerTask).id);
                    //tt.GLBJTo(((S_TimerTask)sTimerTask).id);
                    //tt.DSGLBJ(((S_TimerTask)sTimerTask).id);
                    //tt.KDJSPMC("");
                    //tt.GDJSBG(((S_TimerTask)sTimerTask).id);
                    //tt.QCGLBJ(((S_TimerTask)sTimerTask).id);
                    //tt.FSEmail(((S_TimerTask)sTimerTask).id);
                    //tt.FsEmail(((S_TimerTask)sTimerTask).id);//每日发货信息
                    //tt.DPHDSRW(((S_TimerTask)sTimerTask).id);
                    //tt.DJQDPJB(((S_TimerTask)sTimerTask).id);
                    //tt.BIndBL(((S_TimerTask)sTimerTask).id);
                    //tt.BIndDJ(((S_TimerTask)sTimerTask).id);
                    //tt.BIndDJTO(((S_TimerTask)sTimerTask).id);
                    //tt.JJBIndDJ(((S_TimerTask)sTimerTask).id);
                    //tt.GZBIndDJ(((S_TimerTask)sTimerTask).id);
                    //tt.GLBJDDHZ(((S_TimerTask)sTimerTask).id);
                    //tt.JqDSRW(((S_TimerTask)sTimerTask).id);
                    //tt.DSGXYJTo(((S_TimerTask)sTimerTask).id);
                    //tt.XSXMJDZT(((S_TimerTask)sTimerTask).id);
                    //tt.DSGXXSBJ(((S_TimerTask)sTimerTask).id);
                    //tt.KCPDNA(((S_TimerTask)sTimerTask).id);
                    //tt.SBBEmail(((S_TimerTask)sTimerTask).id);
                    //tt.BaDind(((S_TimerTask)sTimerTask).id);
                    //tt.AQBind(((S_TimerTask)sTimerTask).id);
                    //tt.RYBCBind(((S_TimerTask)sTimerTask).id);
                    //tt.BaDBind(((S_TimerTask)sTimerTask).id);
                    //tt.GZAQBind(((S_TimerTask)sTimerTask).id);
                    //tt.PRJFL(((S_TimerTask)sTimerTask).id);
                    //tt.DJKCUpdate(((S_TimerTask)sTimerTask).id);
                    //tt.HttpGet(((S_TimerTask)sTimerTask).id);
                    //tt.FsEmails(((S_TimerTask)sTimerTask).id);
                    //tt.CE专用(((S_TimerTask)sTimerTask).id);
                    //tt.PRKDZZ(((S_TimerTask)sTimerTask).id);
                    //tt.JCZXSB(((S_TimerTask)sTimerTask).id);
                    //tt.XTEmail(((S_TimerTask)sTimerTask).id);
                    // tt.PRemail(((S_TimerTask)sTimerTask).id);
                    //tt.RFQMRBG(((S_TimerTask)sTimerTask).id);
                    //tt.SBSCSYLvoid(((S_TimerTask)sTimerTask).id);//设备闲置率
                    //tt.JCZXSBMFG(((S_TimerTask)sTimerTask).id);
                    // tt.FSEmailSTo(((S_TimerTask)sTimerTask).id); 
                    //tt.ZDBCZDJL(((S_TimerTask)sTimerTask).id); 
                    //tt.TJTSTZ(((S_TimerTask)sTimerTask).id); 
                    //tt.HJ安全库存报警(((S_TimerTask)sTimerTask).id);
                    //tt.SCBJYC(((S_TimerTask)sTimerTask).id);
                    //tt.ATBRYIndex(((S_TimerTask)sTimerTask).id);
                    //tt.BTBRYIndex(((S_TimerTask)sTimerTask).id);
                    //tt.CTBRYIndex(((S_TimerTask)sTimerTask).id);
                    //tt.tYRQDr(((S_TimerTask)sTimerTask).id);
                    //tt.TYSelect(((S_TimerTask)sTimerTask).id);
                    //tt.PXSGDQ(((S_TimerTask)sTimerTask).id);
                    //tt.SCLHbind(((S_TimerTask)sTimerTask).id);
                    //tt.RFQYQTX(((S_TimerTask)sTimerTask).id);
                    //tt.GYWJXZName(((S_TimerTask)sTimerTask).id);
                    //tt.KDWCKTHS(((S_TimerTask)sTimerTask).id);
                    //tt.QADSYJ();
                    //tt.ISS物流刷卡定时(((S_TimerTask)sTimerTask).id);
                    //tt.QACJSelect(((S_TimerTask)sTimerTask).id);
                    //tt.CFTZDSYJ(((S_TimerTask)sTimerTask).id);
                    //tt.Sys邮件审批(((S_TimerTask)sTimerTask).id);
                    //tt.CheckGywjInfo(((S_TimerTask)sTimerTask).id);
                    #endregion

                    #region 2023
                   // tt.GetFWOAData(((S_TimerTask)sTimerTask).id);
                    tt.SendBirthDayInfo(((S_TimerTask)sTimerTask).id);//生日祝福
                    //tt.SendMenuData(((S_TimerTask)sTimerTask).id);
                    //tt.SaveDBInfoToSQLServer(((S_TimerTask)sTimerTask).id);
                    //tt.SendDltjReport(((S_TimerTask)sTimerTask).id);
                    //tt.SendGZData(((S_TimerTask)sTimerTask).id);//工装申领统计报表
                    #endregion
                }

                if (!isLocal)
                {
                    method.Invoke(obj, new string[] { ((S_TimerTask)sTimerTask).id });
                }
                end = DateTime.Now;

                sqlTaskRunRecord = string.Format(@"INSERT INTO S_TimerTask_Run(ID,
                                TaskId,StartTime,EndTime,RunState,Marks)
                                VALUES ('{0}','{1}','{2}','{3}','1',1)", HAWebMvc.Util.GuidUtil.NewTimeTagGuid18(),
                   ((S_TimerTask)sTimerTask).id, end, end);
                sb.Append(sqlTaskRunRecord);
            }
            catch (Exception ex)
            {
                sqlTaskRunRecord = string.Format(@"INSERT INTO S_TimerTask_Run(ID,
                                TaskId,StartTime,EndTime,RunState,Marks,ErrorInfo)
                                VALUES ('{0}','{1}','{2}','{3}','2',1,'{4}')", HAWebMvc.Util.GuidUtil.NewTimeTagGuid18(),
                    ((S_TimerTask)sTimerTask).id, start, end, ex.ToString().Replace("'", ""));
                sb.Append(sqlTaskRunRecord);
            }
            finally
            {
                int count = Repository.DataFactory.Database().ExecuteBySql(sb);
            }
        }
    }
}
