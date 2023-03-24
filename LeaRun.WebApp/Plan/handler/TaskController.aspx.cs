using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

//数据层相关的项目
using LeaRun.WebApp.Plan.models;
using System.Data.Linq;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;


/*
 * 北京龙搏中科软件有限公司
 * 龙搏方案网 http://www.fanganwang.com
 * authored by 程晓
 */

namespace LongbooGantt.handler
//namespace LeaRun.WebApp.handler
{
    public partial class TaskController : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            this.dispachAction();
        }

        readonly extganttDataContext _db = new extganttDataContext();

        protected void dispachAction()
        {
            String action = this.Request["action"];
            String ret = null;
            String data = null;
            task[] jsonData = null;

            //在新建的项目中， 可能id=“”或空， 
            var settings = new JsonSerializerSettings();
            settings.NullValueHandling = NullValueHandling.Ignore;

            switch (action)
            {
                case "read":
                    ret = JsonConvert.SerializeObject(this.Get());
                    break;
                case "create":
                    data = new System.IO.StreamReader(Request.InputStream).ReadToEnd();
                    jsonData = JsonConvert.DeserializeObject<task[]>(data, settings);
                    ret = JsonConvert.SerializeObject(this.Create(jsonData));
                    break;
                case "update":
                    data = new System.IO.StreamReader(Request.InputStream).ReadToEnd();
                    jsonData = JsonConvert.DeserializeObject<task[]>(data, settings);
                    ret = JsonConvert.SerializeObject(this.Update(jsonData));
                    break;
                case "destroy":
                    data = new System.IO.StreamReader(Request.InputStream).ReadToEnd();
                    jsonData = JsonConvert.DeserializeObject<task[]>(data, settings);
                    ret = JsonConvert.SerializeObject(this.Delete(jsonData));
                    break;

            }
            //直接用这个输出JSON
            this.Response.Write(ret);
            this.Response.End();
        }

        /*********************************************************
         * 以下分别是增删改查的具体实现
         * *******************************************************/
        //获取任务列表
        public object Get()
        {
            extganttDataContext _db = new extganttDataContext();
            //查找项目的id
            int pid = Convert.ToInt32(Request["pid"]);

            //取值是parent_id = null是
            var rootTasks = _db.task.Where(b => b.parent_id == 0 && b.pid == pid).OrderBy(b => b.id);
            List<NestedTaskModel> roots = new List<NestedTaskModel>();


            foreach (task cd in rootTasks)
            {
                NestedTaskModel n = new NestedTaskModel(cd);
                roots.Add(n);
                this.SetNodeChildren(n);
            }

            return roots;
        }

        //新建任务， 注意任务的pid应该保存
        public Object Create(task[] jsonData)
        {
            //查找项目的id
            int pid = Convert.ToInt32(Request["pid"]);

            extganttDataContext _db = new extganttDataContext();
            
            //强行设置pid， 避免多个项目混淆
            foreach (task t in jsonData)
            {
                t.ppid = LeaRun.Utilities.CommonHelper.GetGuid;
                t.pid = pid;
                //bryntum 会将root节点的parentid设置为null， 我们软件是用0来判断的
                if (t.parent_id == null)
                {
                    t.parent_id = 0;
                }
            }

            _db.task.InsertAllOnSubmit(jsonData);
            _db.SubmitChanges(ConflictMode.ContinueOnConflict);
            return jsonData;
        }

        //任务的更新操作
        public Object Update(task[] jsonData)
        {
            extganttDataContext _db = new extganttDataContext();
            foreach (task vals in jsonData)
            {
                //task t = _db.task.SingleOrDefault(b => b.id == vals.id);
                task t = _db.task.SingleOrDefault(b => b.ppid == vals.ppid);

                if (t != null)
                {
                    t.name = vals.name;
                    t.parent_id = vals.parent_id;

                    t.duration = vals.duration;
                    t.duration_unit = vals.duration_unit;
                    
                    t.Note = vals.Note;
                    t.percent_done = vals.percent_done;
                    t.start_date = vals.start_date;
                    t.pdepart = vals.pdepart;
                    if (vals.end_date.HasValue)
                    {
                        DateTime enddate = (DateTime)vals.end_date;
                        if (vals.start_date.HasValue && (DateTime)vals.end_date > (DateTime)vals.start_date)
                        {
                            if (enddate.ToString("HH:mm:ss") == "00:00:00")
                            {
                                enddate = enddate.AddSeconds(-1);
                            }
                        }
                        else if (!vals.start_date.HasValue)//startDate没设置，只设置endDate的时候
                        {
                            if (enddate.ToString("HH:mm:ss") == "00:00:00")
                            {
                                enddate = enddate.AddSeconds(-1);
                            }
                        }
                        t.end_date = enddate;
                    }
                    else
                    {
                        t.end_date = vals.end_date;
                    }
                    
                    t.priority = vals.priority;

                    t.baseline_start_date = vals.baseline_start_date;
                    t.baseline_end_date = vals.baseline_end_date;

                    //新加的任务和重要性提示
                    t.warning_type = vals.warning_type;
                    t.warning_important = vals.warning_important;
                    t.warning_days = vals.warning_days;

                    t.other_field = vals.other_field;
                    t.pid = vals.pid;
                    //t.index = vals.index;//不用indexsort排序，否则修改或者表头sort之后wbs顺序混乱
                    t.ptype = vals.ptype;
                    //bryntum 会将root节点的parentid设置为null， 我们软件是用0来判断的
                    if (t.parent_id == null)
                    {
                        t.parent_id = 0;
                    }
                }
            }
            _db.SubmitChanges(ConflictMode.ContinueOnConflict);
            return jsonData;
        }


        public Object Delete(task[] jsonData)
        {
            extganttDataContext _db = new extganttDataContext();
            foreach (task t in jsonData)
            {
                //task taskInDb = _db.task.SingleOrDefault(b => b.id == t.id);
                task taskInDb = _db.task.SingleOrDefault(b => b.ppid == t.ppid);
                //先删除任务的关联关系，再删除任务
                if (taskInDb != null)
                {
                    //var deps = _db.dependency.Where(b => (b.to_id == t.id || b.from_id == t.id));
                    //_db.dependency.DeleteAllOnSubmit(deps);
                    _db.task.DeleteOnSubmit(taskInDb);
                }
            }
            _db.SubmitChanges();
            return new { success = true };
        }

        //设置Task的子节点
        protected void SetNodeChildren(NestedTaskModel node)
        {
            extganttDataContext _db = new extganttDataContext();
            //查找node的儿子节点
            var children = _db.task.Where(b => b.parent_id == node.id && b.pid == node.pid).OrderBy(b => b.id);

            if (children.Count<task>() > 0)
            {
                node.children = new List<NestedTaskModel>();

                //
                foreach (task t in children)
                {
                    NestedTaskModel n = new NestedTaskModel(t);
                    node.children.Add(n);
                    this.SetNodeChildren(n);
                }

                // Last step, sort children on the 'index' field
                //最后一步，设置node的index
                node.children = node.children.OrderBy(a => a.id).ToList();//改为id后修正了WBS列顺序乱的问题
            }
            node.leaf = (node.children == null);
            node.expanded = !node.leaf;
        }

    }
}