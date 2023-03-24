//using Microsoft.Office.Interop.MSProject;
using System;
using System.Collections.Generic;
//using LongbooGantt.models;
using LeaRun.WebApp.Plan.models;

using System.Data;
using System.Data.Linq;

using LeaRun.Utilities;
using java.util;

using net.sf.mpxj;
using net.sf.mpxj.mpp;

//namespace com.longboo.Utils
namespace LongbooGantt.handler
{
    class MppHandle
    {

        private DateTime? JavaDate2SystemDateTime(java.util.Date d)
        {

            //return new DateTime(d.getYear() + 1900, d.getMonth(), d.getDay(),
            //    d.getHours(), d.getMinutes(), d.getSeconds());
            if (d == null)
            {
                return null;
            }
            return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(d.getTime()).ToLocalTime();
        }

        private void saveTask(Task mstask, extganttDataContext ctx,
            int parentId, int idx, int pid,
            Dictionary<String, int> idMap)
        {

            //写数据库--------------------------------------------------
            //先写任务
            //Project proj = this._mppApp.Projects[0];

            task wbs = new task();
            //wbs.TaskId = mstask.ID.ToString();
            wbs.name = mstask.Name;
            //是一个对象，需要转换一下
            //wbs.priority = Convert.ToInt32(mstask.Priority);
            wbs.priority = 1;

            wbs.start_date = JavaDate2SystemDateTime(mstask.Start);
            wbs.end_date = JavaDate2SystemDateTime(mstask.Finish);

            //不处理资源问题
            //wbs.ResourceNames = mstask.ResourceNames;
            //数据库目前没有保存wbs
            //wbs.WBS = mstask.WBS;
            //wbs.OutlineLevel = mstask.OutlineLevel.ToString();

            wbs.percent_done = mstask.PercentageComplete.intValue();
            //wbs.ActualFinish = mstask.ActualFinish.ToString();

            wbs.baseline_start_date = JavaDate2SystemDateTime(mstask.BaselineStart);
            wbs.baseline_end_date = JavaDate2SystemDateTime(mstask.BaselineFinish);

            wbs.duration = mstask.Duration.Duration;
            wbs.duration_unit = mstask.Duration.Units.Name;

            //里程碑的读取
            //mstask.Milestone;
            wbs.ppid = CommonHelper.GetGuid;
            wbs.parent_id = parentId;
            wbs.index = idx;
            //工程的id
            wbs.pid = pid;

            ctx.task.InsertOnSubmit(wbs);
            ctx.SubmitChanges(ConflictMode.ContinueOnConflict);

            //将ms project中的id映射成为
            idMap.Add(mstask.ID.ToString(), wbs.id);

            //递归调用  保存任务--------------
            int cldIndex = 0;
            if (mstask.ChildTasks != null && mstask.ChildTasks.size() > 0)
            {
                java.util.List childrenTask = mstask.ChildTasks;
                java.util.Iterator iter = childrenTask.iterator();

                while (iter.hasNext())
                {
                    Task childTask = (Task)iter.next();
                    this.saveTask(childTask, ctx, wbs.id, ++cldIndex, pid, idMap);
                }
            }

        }

        protected void saveDependency(Task mstask, extganttDataContext ctx, int pid, Dictionary<String, int> idMap)
        {


            //再写他们的父子关系
            String msId = mstask.ID.ToString();
            //自己的id
            int id = idMap[msId];

            if (mstask.Predecessors != null && mstask.Predecessors.size() > 0)
            {
                java.util.List predecessors = mstask.Predecessors;
                java.util.Iterator iter = predecessors.iterator();

                while (iter.hasNext())
                {
                    Relation rel = (Relation)iter.next();

                    dependency dep = new dependency();
                    dep.pid = pid;

                    //这里的from和to是相反的
                    //dep.from_id = idMap[rel.SourceTask.ID.ToString()];
                    //dep.to_id = idMap[rel.TargetTask.ID.ToString()]; 

                    dep.from_id = idMap[rel.TargetTask.ID.ToString()];
                    dep.to_id = idMap[rel.SourceTask.ID.ToString()];


                    //依赖类型从什么地方取?
                    dep.type = this.mappingType(rel.Type);
                    //lag也可以取得到.

                    ctx.dependency.InsertOnSubmit(dep);
                    ctx.SubmitChanges(ConflictMode.ContinueOnConflict);
                }
            }


            //递归调用  保存依赖关系--------------
            if (mstask.ChildTasks != null && mstask.ChildTasks.size() > 0)
            {
                java.util.List childrenTask = mstask.ChildTasks;
                java.util.Iterator iter = childrenTask.iterator();

                while (iter.hasNext())
                {
                    Task childTask = (Task)iter.next();
                    this.saveDependency(childTask, ctx, pid, idMap);
                }
            }
        }

        protected int mappingType(RelationType rt)
        {
            int ret = 2;
            if (rt == RelationType.START_START)
            {
                ret = 0;
            }
            else if (rt == RelationType.START_FINISH)
            {
                ret = 1;
            }
            else if (rt == RelationType.FINISH_START)
            {
                ret = 2;
            }
            else if (rt == RelationType.FINISH_FINISH)
            {
                ret = 3;

            }
            return ret;
        }
        /// <summary>
        /// 读mpp保存到task表
        /// </summary>
        /// <param name="mppFilePath"></param>
        /// <param name="ctx"></param>
        /// <param name="pid"></param>
        /// <returns></returns>
        public bool ReadMPP(string mppFilePath, extganttDataContext ctx, int pid)
        {
            bool ret = true;
            List<task> tasklist = new List<task>();
            try
            {

                MPPReader reader = new MPPReader();
                ProjectFile proj = reader.read(mppFilePath);

                if (proj != null)
                {
                    Dictionary<String, int> idMap = new Dictionary<String, int>();

                    java.util.List rootChildren = proj.ChildTasks;
                    java.util.Iterator iter = rootChildren.iterator();

                    int cldIndex = 0;
                    while (iter.hasNext())
                    {
                        Task mstask = (Task)iter.next();
                        //第三个参数传入0， 表示为根节点。
                        this.saveTask(mstask, ctx, 0, ++cldIndex, pid, idMap);
                    }


                    //保存依赖关系
                    iter = rootChildren.iterator();
                    while (iter.hasNext())
                    {
                        Task mstask = (Task)iter.next();
                        this.saveDependency(mstask, ctx, pid, idMap);
                    }

                }
            }
            catch (System.Exception ex)
            {
                System.Console.Write(ex);
                ret = false;
            }
            return ret;

        }

        /// <summary>
        /// mpp读到DataTable用于jqgrid treegrid
        /// </summary>
        /// <param name="mppFilePath"></param>
        /// <returns></returns>
        public DataTable ReadMPPToDataTable(string mppFilePath)
        {
            // bool ret = true;
            DataTable dt = new DataTable();
            dt.Columns.Add("id", typeof(string));
            dt.Columns.Add("name", typeof(string));
            dt.Columns.Add("wbs", typeof(string));
            dt.Columns.Add("parent_id", typeof(string));
            dt.Columns.Add("level", typeof(string));
            dt.Columns.Add("isLeaf", typeof(bool));
            dt.Columns.Add("expanded", typeof(bool));
            List<task> tasklist = new List<task>();
            try
            {

                MPPReader reader = new MPPReader();
                ProjectFile proj = reader.read(mppFilePath);

                if (proj != null)
                {
                    Dictionary<String, int> idMap = new Dictionary<String, int>();

                    java.util.List rootChildren = proj.ChildTasks;
                    java.util.Iterator iter = rootChildren.iterator();

                    int cldIndex = 0;
                    while (iter.hasNext())
                    {
                        Task mstask = (Task)iter.next();
                        //第三个参数传入0， 表示为根节点。
                        this.readTask(mstask, -1, ++cldIndex, idMap, ref dt);
                    }


                    ////保存依赖关系
                    //iter = rootChildren.iterator();
                    //while (iter.hasNext())
                    //{
                    //    Task mstask = (Task)iter.next();
                    //    this.saveDependency(mstask, ctx, pid, idMap);
                    //}

                }
            }
            catch (System.Exception ex)
            {
                System.Console.Write(ex);
            }
            return dt;

        }
        //private static EnumerableCollection ToEnumerable(Collection javaCollection)
        //{
        //return new EnumerableCollection(javaCollection);
        //}


        private void readTask(Task mstask, int parentId, int idx, Dictionary<String, int> idMap, ref DataTable dt)
        {

            //写数据库--------------------------------------------------
            //先写任务
            //Project proj = this._mppApp.Projects[0];

            //task wbs = new task();
            ////wbs.TaskId = mstask.ID.ToString();
            //wbs.name = mstask.Name;
            ////是一个对象，需要转换一下
            ////wbs.priority = Convert.ToInt32(mstask.Priority);
            //wbs.priority = 1;

            //wbs.start_date = JavaDate2SystemDateTime(mstask.Start);
            //wbs.end_date = JavaDate2SystemDateTime(mstask.Finish);

            ////不处理资源问题
            ////wbs.ResourceNames = mstask.ResourceNames;
            ////数据库目前没有保存wbs
            ////wbs.WBS = mstask.WBS;
            ////wbs.OutlineLevel = mstask.OutlineLevel.ToString();

            //wbs.percent_done = mstask.PercentageComplete.intValue();
            ////wbs.ActualFinish = mstask.ActualFinish.ToString();

            //wbs.baseline_start_date = JavaDate2SystemDateTime(mstask.BaselineStart);
            //wbs.baseline_end_date = JavaDate2SystemDateTime(mstask.BaselineFinish);

            //wbs.duration = mstask.Duration.Duration;
            //wbs.duration_unit = mstask.Duration.Units.Name;

            ////里程碑的读取
            ////mstask.Milestone;
            //wbs.ppid = CommonHelper.GetGuid;
            //wbs.parent_id = parentId;
            //wbs.index = idx;
            ////工程的id
            //wbs.pid = pid;




            

            //ctx.task.InsertOnSubmit(wbs);
            //ctx.SubmitChanges(ConflictMode.ContinueOnConflict);

            //将ms project中的id映射成为

            //idMap.Add(mstask.ID.ToString(), wbs.id);

            //递归调用  保存任务--------------
            int cldIndex = 0;
            if (mstask.ChildTasks != null && mstask.ChildTasks.size() > 0)
            {
                dt.Rows.Add(new object[] { mstask.ID.toString(), mstask.Name, mstask.WBS, parentId, mstask.OutlineLevel.ToString(), false, true });
                java.util.List childrenTask = mstask.ChildTasks;
                java.util.Iterator iter = childrenTask.iterator();

                while (iter.hasNext())
                {
                    Task childTask = (Task)iter.next();
                    this.readTask(childTask, Convert.ToInt32(mstask.ID.toString()), ++cldIndex, idMap, ref dt);
                }
            }
            else
            {
                dt.Rows.Add(new object[] { mstask.ID, mstask.Name, mstask.WBS, parentId, mstask.OutlineLevel.ToString(), true, true });
            }

        }


    }
}
