using LeaRun.Entity;
using LeaRun.Repository;
using System;
using System.Collections.Generic;
using System.Data;

namespace LeaRun.WebApp
{
    /// <summary>
    /// 系统核心缓存类。
    /// </summary>
    /// <remarks>
    /// </remarks>
    public class AppCoreCache
    {
      
        /// <summary>
        /// 定时任务集合。
        /// </summary>
        private List<S_TimerTask> _timerTasks = null;
        /// <summary>
        /// 在线用户列表。
        /// </summary>
        //private List<UserInfo> _onlineUsers = new List<UserInfo>();


        /// <summary>
        /// 系统核心缓存静态对象（单例模式）。
        /// </summary>
        private static AppCoreCache instance = new AppCoreCache();
        /// <summary>
        /// 系统核心缓存类私有构造方法。
        /// </summary>
        private AppCoreCache() { }
        /// <summary>
        /// 系统核心缓存静态构造方法。
        /// </summary>
        public static AppCoreCache GetInstance()
        {
            return instance;
        }
        /// <summary>
        /// 初始化所有缓存对象。
        /// </summary>
        public void InitAllList()
        {
          
            SetTimerTaskList();
        }

  
        /// <summary>
        /// 获取系统定时任务集合。
        /// </summary>
        /// <returns>系统定时任务集合。</returns>
        public List<S_TimerTask> GetSTimerTasks()
        {
            return _timerTasks;
        }
     
        /// <summary>
        /// 设置系统定时任务集合。
        /// </summary>
        public void SetTimerTaskList()
        {
            string sql = string.Format(@"SELECT id,TaskName,TaskType,TaskTime,ClassName,MethodName,AssemblyName FROM S_TimerTask WHERE  TaskState='启用' ", DateTime.Now.ToString("yyyy-MM-dd"));
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt != null && dt.Rows.Count > 0)
            {
                List<S_TimerTask> list = new List<S_TimerTask>();
                S_TimerTask task = null;
                foreach (DataRow dr in dt.Rows)
                {
                    task=new S_TimerTask();
                    task.id = dr["id"].ToString();
                    task.TaskName = dr["TaskName"].ToString();
                    task.TaskType = dr["TaskType"].ToString();
                    task.TaskTime = dr["TaskTime"].ToString();
                    task.ClassName = dr["ClassName"].ToString();
                    task.MethodName = dr["MethodName"].ToString();
                    task.AssemblyName = dr["AssemblyName"].ToString();
                    list.Add(task);
                }
                _timerTasks = list;
            }
        }
    }
}
