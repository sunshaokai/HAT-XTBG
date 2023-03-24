using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using LeaRun.WebApp.Plan.models;

namespace LongbooGantt
{
    public partial class GanttView : System.Web.UI.Page
    {
        protected int pid = 1;

        
        protected long g_start = 0;
        protected long g_end = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            //ToInt32会将不能识别为int的数据变为0
            pid = Convert.ToInt32(Request["pid"]);
            //获取最小的开始时间和最大的结束时间
            //pid = Math.Max(pid, 1);
            if (pid <= 0) {
                Response.Redirect("Plan/Gantt.aspx?pid=1");
            }

            //在c#中,应该使用DateTime.Now而不是new DateTime() 来获取当前时间
            DateTime today = DateTime.Now;
            g_start = datetime2MS(today);
            g_end = datetime2MS(today.AddYears(1));

           

            //获取整个项目的时间范围
            extganttDataContext db = new extganttDataContext();
            var allTasks = db.task.Where(b => b.pid == pid);
            try
            {
                //定义甘特图的时间范围
                DateTime? g_start1 = allTasks.Min(s => s.start_date);
                DateTime? g_end1 = allTasks.Max(s => s.end_date);

                DateTime? g_start2 = allTasks.Min(s => s.baseline_start_date);
                DateTime? g_end2 = allTasks.Max(s => s.baseline_end_date);

                DateTime? dtStart = DateTimeCompare(g_start1, g_start2, -1);
                DateTime? dtEnd = DateTimeCompare(g_end1, g_end2, 1);

                if (dtStart != null) {
                    g_start = datetime2MS(dtStart.Value);
                }

                if (dtEnd != null)
                {
                    g_end = datetime2MS(dtEnd.Value);
                }

            }
            catch (Exception )
            {

            }


        }

        /*
         opt 为比较符号，
         * opt = 1 取两个之间的大的
         * opt =-1 取两个之间的小的
         */
        protected DateTime? DateTimeCompare(DateTime? t1, DateTime? t2, int opt) {
            //将开始设置为容纳计划和实际时间的总时间刻度
            if (t1 == null && t2 == null)
            {
            }
            else if (t1 == null && t2 != null)
            {
                return t2;
            }
            else if (t1 != null && t2 == null)
            {
                return t1;
            }
            
            
                return  (DateTime.Compare(t1.Value, t2.Value)*opt > 0 ? t1 : t2);
            
        }

        protected long datetime2MS(DateTime dt) {
            return (long)(dt - new DateTime(1970, 1, 1)).TotalMilliseconds;
        }
    }
}