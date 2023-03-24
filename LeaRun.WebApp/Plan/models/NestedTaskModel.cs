using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/*
 * 北京龙搏中科软件有限公司
 * 龙搏方案网 http://www.fanganwang.com
 * authored by 程晓
 */
namespace LeaRun.WebApp.Plan.models

{
    public class NestedTaskModel : task
    {
        public List<NestedTaskModel> children = null;
        public bool leaf = true;
        public bool expanded;

        public NestedTaskModel(task t)
        {
            //this.WBS = t.WBS;
            this.ppid = t.ppid;
            this.id = t.id;
            this.parent_id = t.parent_id;

            this.start_date = t.start_date;
            this.end_date = t.end_date;

            this.baseline_start_date = t.baseline_start_date;
            this.baseline_end_date = t.baseline_end_date; 

            this.duration = t.duration;
            this.duration_unit = t.duration_unit;

            this.percent_done = t.percent_done;
            this.priority = t.priority;

            this.name = t.name;

            this.other_field = t.other_field;
            this.pid = t.pid;
            this.index = t.index;

            //新建的字段
            this.warning_type = t.warning_type;
            this.warning_important = t.warning_important;
            this.warning_days = t.warning_days;
            this.ptype = t.ptype;
            this.isLeaf = t.isLeaf;
            this.Note = t.Note;
            this.pdepart = t.pdepart;


        }
    }
}