using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using LongbooGantt.handler;
using Newtonsoft.Json.Linq;

namespace LeaRun.WebApp.Areas.PM.Controllers
{
    /// <summary>
    /// 领导桌面控制器
    /// </summary>
    public class PM_LeaderDesktopController : PublicController<task>
    {
        #region 进度管理
        //taskBll taskbll = new taskBll();
        //PM_PlanBll pm_planbll = new PM_PlanBll();
        //PM_PlanReportBll pm_planreportbll = new PM_PlanReportBll();

        /// <summary>
        /// 左边分类列表（返回树JSON）
        /// </summary>
        /// <returns></returns>
        public ActionResult TreeJson()
        {
            Base_DataDictionaryBll base_datadictionarybll = new Base_DataDictionaryBll();
            List<Base_DataDictionaryDetail> list = base_datadictionarybll.GetDataDictionaryDetailListByCode("pcategory");
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            foreach (Base_DataDictionaryDetail item in list)
            {
                string DataDictionaryDetailId = item.DataDictionaryDetailId;
                bool hasChildren = false;
                List<Base_DataDictionaryDetail> childnode = list.FindAll(t => t.ParentId == DataDictionaryDetailId);
                if (childnode.Count > 0)
                {
                    hasChildren = true;
                }
                TreeJsonEntity tree = new TreeJsonEntity();
                tree.id = DataDictionaryDetailId;
                tree.text = item.FullName;
                tree.value = item.Code;
                //tree.Attribute = "IsTree";
                //tree.AttributeValue = item.IsTree.ToString();
                tree.isexpand = true;
                tree.complete = true;
                tree.hasChildren = hasChildren;
                if (!hasChildren)
                {
                    //tree.img = "/Content/Scripts/tree/images/leaf.gif";
                    tree.img = "/Content/Images/Icon16/address_block.png";
                }

                tree.parentId = item.ParentId;
                TreeList.Add(tree);
            }
            return Content(TreeList.TreeToJson());
        }

        /*
        /// <summary>
        /// 返回关键节点进度列表JSON。 按模板类别划分表格
        /// </summary>
        /// <returns></returns>
        public ActionResult GridPageListJson(string KeyValue)
        {
            string keyvalue = ProjectCtegory(KeyValue);
            IDatabase database = DataFactory.Database();
            dynamic jsonObject = new JObject();
            jsonObject.rows = new JArray() as dynamic;
            dynamic row = new JObject();
            try
            {
                DataTable dt = database.FindTableBySql(@"select * from ( select u.planid,u.ptid,c.pname as pname,c.actualbegintime as actualbegintime from PM_Plan u left join PM_ProjecInfo c on c.ptid = u.ptid where (c.DeleteMark is null or c.DeleteMark = 0) and u.status=1 and u.CurrentMark=1 and c.pcategory='" + keyvalue + "') T where 1=1 order by actualbegintime");//,c.pcategory as pcategory
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        int countA = 0;//按时完成统计
                        int countB = 0;//延迟完成统计
                        int countC = 0;//延误未完成统计
                        row = new JObject();
                        row.Add("ptid", dt.Rows[i]["ptid"].ToString());
                        row.Add("actualbegintime", dt.Rows[i]["actualbegintime"].ToString());
                        row.Add("pname", dt.Rows[i]["pname"].ToString());
                        DataTable dt1 = database.FindTableBySql("select * from task where pid='" + dt.Rows[i]["planid"] + "' and ptype='1'");//ptype="1"为关键节点  ptype='1'
                        if (dt1.Rows.Count > 0)
                        {
                            for (int j = 0; j < dt1.Rows.Count; j++)//dt1.Rows.Count
                            {

                                ///0--进度进行中且未延误，1--进度按时完成，2--进度延迟完成，3--进度延误未完成，4--进度延迟开始，5--默认值（不是“无此项”）
                                //int? status = null;
                                string status = "5";

                                if (dt1.Rows[j]["start_date"] != DBNull.Value && dt1.Rows[j]["end_date"] != DBNull.Value && dt1.Rows[j]["percent_done"] != DBNull.Value)
                                {
                                    //4--进度延迟开始
                                    //if (DateTime.Today > (DateTime)dt1.Rows[j]["start_date"] && DateTime.Today <= (DateTime)dt1.Rows[j]["end_date"] && (int)dt1.Rows[j]["percent_done"] == 0)
                                    //{
                                    //status = "4";
                                    //}
                                    //进度进行中且未延误
                                    if (DateTime.Today <= (DateTime)dt1.Rows[j]["end_date"] && (int)dt1.Rows[j]["percent_done"] < 100)
                                    {
                                        status = "0";
                                    }
                                    //进度按时完成
                                    else if (dt1.Rows[j]["baseline_end_date"] != DBNull.Value && (DateTime)dt1.Rows[j]["baseline_end_date"] <= (DateTime)dt1.Rows[j]["end_date"] && (int)dt1.Rows[j]["percent_done"] == 100)
                                    {
                                        status = "1";
                                        countA++;
                                    }
                                    //进度延迟完成
                                    else if ((dt1.Rows[j]["baseline_end_date"] != DBNull.Value && (DateTime)dt1.Rows[j]["baseline_end_date"] > (DateTime)dt1.Rows[j]["end_date"] && (int)dt1.Rows[j]["percent_done"] == 100) || (dt1.Rows[j]["baseline_end_date"] == DBNull.Value && (int)dt1.Rows[j]["percent_done"] == 100))
                                    {
                                        status = "2";
                                        countB++;
                                    }
                                    //3--进度延误未完成
                                    else if (DateTime.Today > (DateTime)dt1.Rows[j]["end_date"] && (int)dt1.Rows[j]["percent_done"] < 100)
                                    {
                                        status = "3";
                                        countC++;
                                    }
                                }
                                
                                status += "*" + dt1.Rows[j]["ppid"].ToString() + "*" + dt1.Rows[j]["id"].ToString();
                                row.Add(dt1.Rows[j]["name"].ToString(), status);
                            }
                        }
                        row.Add("xxjd", dt.Rows[i]["ptid"].ToString());
                        string jdwcqk = countA.ToString() + "*" + countB.ToString() + "*" + countC.ToString();
                        row.Add("jdwcqk", jdwcqk);
                        jsonObject.rows.Add(row);
                    }
                }

                return Content(jsonObject.ToString());

            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }
        */

        /// <summary>
        /// 返回关键节点进度列表JSON。 按模板个数划分表格
        /// </summary>
        /// <returns></returns>
        public ActionResult GridPageListJson(string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            dynamic jsonObject = new JObject();
            jsonObject.rows = new JArray() as dynamic;
            dynamic row = new JObject();
            try
            {
                StringBuilder strSql = new StringBuilder();
                //strSql.Append(@"select * from ( select u.planid,u.ptid,c.pname as pname,c.actualbegintime as actualbegintime,c.CompanyId as CompanyId,c.DepartmentId as DepartmentId from PM_Plan u left join PM_ProjecInfo c on c.ptid = u.ptid where (c.DeleteMark is null or c.DeleteMark = 0) and u.status=1 and u.CurrentMark=1 and u.templateid='" + KeyValue + "') T where 1=1");
                strSql.Append(@"select * from ( select u.planid,u.ptid,c.pname as pname,c.actualbegintime as actualbegintime,c.CompanyId as CompanyId,c.DepartmentId as DepartmentId 
                    from PM_Plan u 
                    inner join PM_ProjecInfo c on c.ptid = u.ptid 
                    inner join ND139Rpt f on u.planid = f.planid where (c.DeleteMark is null or c.DeleteMark = 0) and (f.WFState is null or f.WFState <>0) and f.WFSta=1 and u.CurrentMark=1 and u.templateid='" + KeyValue + "') T where 1=1");
                getProjectSqlFilter(ref strSql);
                strSql.Append(@" order by actualbegintime");
                //DataTable dt = database.FindTableBySql(@"select * from ( select u.planid,u.ptid,c.pname as pname,c.actualbegintime as actualbegintime from PM_Plan u left join PM_ProjecInfo c on c.ptid = u.ptid where (c.DeleteMark is null or c.DeleteMark = 0) and u.status=1 and u.CurrentMark=1 and u.templateid='" + KeyValue + "') T where 1=1 order by actualbegintime");//,c.pcategory as pcategory
                DataTable dt = database.FindTableBySql(strSql.ToString());
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        int countA = 0;//按时完成统计
                        int countB = 0;//延迟完成统计
                        int countC = 0;//延误未完成统计
                        row = new JObject();
                        row.Add("ptid", dt.Rows[i]["ptid"].ToString());
                        row.Add("actualbegintime", dt.Rows[i]["actualbegintime"].ToString());
                        row.Add("pname", dt.Rows[i]["pname"].ToString());
                        DataTable dt1 = database.FindTableBySql("select * from task where pid='" + dt.Rows[i]["planid"] + "' and ptype='1'");//ptype="1"为关键节点  ptype='1'
                        if (dt1.Rows.Count > 0)
                        {
                            for (int j = 0; j < dt1.Rows.Count; j++)//dt1.Rows.Count
                            {

                                ///0--进度进行中且未延误，1--进度按时完成，2--进度延迟完成，3--进度延误未完成，4--进度延迟开始，5--默认值（不是“无此项”）
                                //int? status = null;
                                string status = "5";

                                if (dt1.Rows[j]["start_date"] != DBNull.Value && dt1.Rows[j]["end_date"] != DBNull.Value && dt1.Rows[j]["percent_done"] != DBNull.Value)
                                {
                                    //4--进度延迟开始
                                    //if (DateTime.Today > (DateTime)dt1.Rows[j]["start_date"] && DateTime.Today <= (DateTime)dt1.Rows[j]["end_date"] && (int)dt1.Rows[j]["percent_done"] == 0)
                                    //{
                                    //status = "4";
                                    //}
                                    //进度进行中且未延误
                                    if (DateTime.Today <= (DateTime)dt1.Rows[j]["end_date"] && (int)dt1.Rows[j]["percent_done"] < 100)
                                    {
                                        status = "0";
                                    }
                                    //进度按时完成
                                    else if (dt1.Rows[j]["baseline_end_date"] != DBNull.Value && (DateTime)dt1.Rows[j]["baseline_end_date"] <= (DateTime)dt1.Rows[j]["end_date"] && (int)dt1.Rows[j]["percent_done"] == 100)
                                    {
                                        status = "1";
                                        countA++;
                                    }
                                    //进度延迟完成
                                    else if ((dt1.Rows[j]["baseline_end_date"] != DBNull.Value && (DateTime)dt1.Rows[j]["baseline_end_date"] > (DateTime)dt1.Rows[j]["end_date"] && (int)dt1.Rows[j]["percent_done"] == 100) || (dt1.Rows[j]["baseline_end_date"] == DBNull.Value && (int)dt1.Rows[j]["percent_done"] == 100))
                                    {
                                        status = "2";
                                        countB++;
                                    }
                                    //3--进度延误未完成
                                    else if (DateTime.Today > (DateTime)dt1.Rows[j]["end_date"] && (int)dt1.Rows[j]["percent_done"] < 100)
                                    {
                                        status = "3";
                                        countC++;
                                    }
                                }

                                status += "*" + dt1.Rows[j]["ppid"].ToString() + "*" + dt1.Rows[j]["id"].ToString() + "*" + dt.Rows[i]["ptid"].ToString();
                                row.Add(dt1.Rows[j]["name"].ToString(), status);
                            }
                        }
                        row.Add("xxjd", dt.Rows[i]["ptid"].ToString());
                        string jdwcqk = countA.ToString() + "*" + countB.ToString() + "*" + countC.ToString();
                        row.Add("jdwcqk", jdwcqk);
                        jsonObject.rows.Add(row);
                    }
                }

                return Content(jsonObject.ToString());

            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }

        /*
        /// <summary>
        /// 返回关键节点列。 按模板类别划分表格
        /// </summary>
        /// <returns></returns>
        public ActionResult GetGridColModel(string KeyValue)
        {
            string keyvalue = ProjectCtegory(KeyValue);
            IDatabase database = DataFactory.Database();
            IList<object> colModel = new List<object>();
            colModel.Add(new { label = "ptid", name = "ptid", index = "ptid", width = 0, align = "left", sortable = false, hidden = true });
            colModel.Add(new { label = "开工日期", name = "actualbegintime", index = "actualbegintime", width = 100, align = "left", sortable = false, formatter = "dateFormatter" });
            colModel.Add(new { label = "项目名称", name = "pname", index = "pname", width = 150, align = "left", sortable = false });
            colModel.Add(new { label = "节点完成情况", name = "jdwcqk", index = "jdwcqk", width = 150, align = "center", sortable = false, formatter = "jdwcqkFormatter" });
            try
            {
                //StringBuilder strSql = new StringBuilder();
                DataTable dt = database.FindTableBySql(@"select * from ( select u.planid,u.ptid,c.pname as pname from PM_Plan u left join PM_ProjecInfo c on c.ptid = u.ptid where (c.DeleteMark is null or c.DeleteMark = 0) and u.status=1 and u.CurrentMark=1 and c.pcategory='" + keyvalue + "') T where 1=1");//,c.pcategory as pcategory,c.actualbegintime as actualbegintime    and c.DeleteMark<>1
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        //int pid = dt.Rows[i]["planid"];
                        DataTable dt1 = database.FindTableBySql("select * from task where pid='" + dt.Rows[i]["planid"] + "' and ptype='1' order by id");//ptype="1"为关键节点  ptype='1'  ptype is null
                        if (dt1.Rows.Count > 0)
                        {
                            for (int j = 0; j < dt1.Rows.Count; j++)//dt1.Rows.Count
                            {
                                object[] cm = colModel.ToArray();
                                object col = new { label = dt1.Rows[j]["name"].ToString(), name = dt1.Rows[j]["name"].ToString(), index = dt1.Rows[j]["name"].ToString(), width = 100, align = "center", sortable = false, formatter = "alarmFormatter" };
                                if (!cm.Contains(col))//重复列不添加
                                {
                                    colModel.Add(col);
                                }
                            }
                        }
                    }
                }
                colModel.Add(new { label = "形象进度查看", name = "xxjd", index = "xxjd", width = 100, align = "center", sortable = false, formatter = "xxjdDetail" });//editable = true, 
                var JsonData = new
                {
                    colModel = colModel
                };
                return Content(JsonData.ToJson());

            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }
        */

        /// <summary>
        /// 返回关键节点列。 按模板个数划分表格
        /// </summary>
        /// <returns></returns>
        public ActionResult GetGridColModel(string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            IList<object> colModel = new List<object>();
            colModel.Add(new { label = "ptid", name = "ptid", index = "ptid", width = 0, align = "left", sortable = false, hidden = true, frozen = true });
            colModel.Add(new { label = "开工日期", name = "actualbegintime", index = "actualbegintime", width = 100, align = "left", sortable = false, formatter = "dateFormatter", frozen = true });
            colModel.Add(new { label = "项目名称", name = "pname", index = "pname", width = 150, align = "left", sortable = false, frozen = true });
            colModel.Add(new { label = "形象进度查看", name = "xxjd", index = "xxjd", width = 100, align = "center", sortable = false, formatter = "xxjdDetail", frozen = true });
            colModel.Add(new { label = "节点完成情况", name = "jdwcqk", index = "jdwcqk", width = 150, align = "center", sortable = false, formatter = "jdwcqkFormatter" });
            try
            {
                /*
                //IList<object> colModel = new List<object>();
                colModel.Add(new { label = "所属项目", name = "suoshuxiangmu", index = "suoshuxiangmu", width = 100, align = "left", sortable = true });
                colModel.Add(new { label = "主题描述", name = "zhutimiaoshu", index = "zhutimiaoshu", width = 200, align = "left", sortable = true });
                colModel.Add(new { label = "所属项目1", name = "suoshuxiangmu", index = "suoshuxiangmu", width = 100, align = "left", sortable = true });
                colModel.Add(new { label = "主题描述1", name = "zhutimiaoshu", index = "zhutimiaoshu", width = 200, align = "left", sortable = true });
                var JsonData = new
                {
                    colModel = colModel
                };
                return Content(JsonData.ToJson());
                */

                //StringBuilder strSql = new StringBuilder();
                //DataTable dt = database.FindTableBySql(@"select * from ( select u.planid,u.ptid,c.pname as pname from PM_Plan u left join PM_ProjecInfo c on c.ptid = u.ptid where (c.DeleteMark is null or c.DeleteMark = 0) and u.status=1 and u.CurrentMark=1 and u.templateid='" + KeyValue + "') T where 1=1");//,c.pcategory as pcategory,c.actualbegintime as actualbegintime    and c.DeleteMark<>1
                DataTable dt = database.FindTableBySql(@"select * from ( select u.planid,u.ptid,c.pname as pname 
                    from PM_Plan u 
                    inner join PM_ProjecInfo c on c.ptid = u.ptid 
                    inner join ND139Rpt f on u.planid = f.planid where (c.DeleteMark is null or c.DeleteMark = 0) and (f.WFState is null or f.WFState <>0) and f.WFSta=1 and u.CurrentMark=1 and u.templateid='" + KeyValue + "') T where 1=1");
                if (dt.Rows.Count > 0)
                {
                    string planid = "";
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        planid += "'" + dt.Rows[i]["planid"].ToString() + "'" + ",";
                    }
                    planid = planid.Substring(0, planid.Length - 1);

                    //DataTable dt1 = database.FindTableBySql("select name from task where pid in(" + planid + ") and ptype='1' group by name,id order by id");//ptype="1"为关键节点  ptype='1'  ptype is null
                    DataTable dt1 = database.FindTableBySql("select * from task where pid in(" + planid + ") and ptype='1' order by id");//ptype="1"为关键节点  ptype='1'  ptype is null
                    if (dt1.Rows.Count > 0)
                    {
                        for (int j = 0; j < dt1.Rows.Count; j++)//dt1.Rows.Count
                        {
                            object[] cm = colModel.ToArray();
                            object col = new { label = dt1.Rows[j]["name"].ToString(), name = dt1.Rows[j]["name"].ToString(), index = dt1.Rows[j]["name"].ToString(), width = 100, align = "center", sortable = false, formatter = "alarmFormatter" };
                            if (!cm.Contains(col))//重复列不添加
                            {
                                colModel.Add(col);
                            }
                        }
                    }
                }
                var JsonData = new
                {
                    colModel = colModel
                };
                return Content(JsonData.ToJson());

            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }

        public string ProjectCtegory(string id)//iframe传递中文参数乱码，Encode无效？
        {
            switch (id)
            {
                case "1":
                    return "公用建筑";
                case "2":
                    return "民用建筑";
                case "3":
                    return "市政工程";
                case "4":
                    return "工业建筑";
                case "5":
                    return "装饰装潢";
                case "6":
                    return "其他";
                default:
                    return "";
            }
        }

        public virtual ActionResult IndexNew()
        {
            return View();
        }

        public virtual ActionResult IndexBts()
        {
            return View();
        }

        public virtual ActionResult JDGL()
        {
            return View();
        }

        public ActionResult GetShowList()
        {
            IDatabase database = DataFactory.Database();
            IList<object> ListData = new List<object>();
            try
            {
                DataTable dt = database.FindTableBySql(@"select * from PM_PlanTemplete");
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        //DataTable dt1 = database.FindTableBySql(@"select * from ( select u.planid,u.ptid,c.pname as pname from PM_Plan u left join PM_ProjecInfo c on c.ptid = u.ptid where (c.DeleteMark is null or c.DeleteMark = 0) and u.status=1 and u.CurrentMark=1 and u.templateid='" + dt.Rows[i]["ptid"].ToString() + "') T where 1=1");
                        DataTable dt1 = database.FindTableBySql(@"select * from ( select u.planid,u.ptid,c.pname as pname 
                            from PM_Plan u 
                            inner join PM_ProjecInfo c on c.ptid = u.ptid 
                            inner join ND139Rpt f on u.planid = f.planid where (c.DeleteMark is null or c.DeleteMark = 0) and (f.WFState is null or f.WFState <>0) and f.WFSta=1 and u.CurrentMark=1 and u.templateid='" + dt.Rows[i]["ptid"].ToString() + "') T where 1=1");
                        if (dt1.Rows.Count > 0)
                        {
                            //ListData.Add(dt.Rows[i]);//不光对应行，所有行都add了？
                            ListData.Add(new { ptid = dt.Rows[i]["ptid"].ToString(), name = dt.Rows[i]["name"].ToString(), pcategory = dt.Rows[i]["pcategory"].ToString(), remark = Convert.ToString(dt.Rows[i]["remark"]) });//, remark = dt.Rows[i]["remark"].ToString()  remark有可能是null
                        }
                    }
                }
                var JsonData = new
                {
                    rows = ListData
                };
                //ViewBag.PlanTemplate = JsonData.ToJson();
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }

        public virtual ActionResult JDGLTable()
        {
            return View();
        }

        public virtual ActionResult XxjdDetail()
        {
            return View();
        }

        public virtual ActionResult XxjdList()
        {
            return View();
        }

        public ActionResult SetXxjdForm(string ptid)//只显示最新日期的形象进度报告
        {
            IDatabase database = DataFactory.Database();
            try
            {
                DataTable dt = database.FindTableBySql("select * from PM_xxjd where ptid='" + ptid + "' order by createdate desc");//asc desc
                return Content(dt.ToJson());
            }
            catch (Exception )
            {
                return null;
            }
        }

        public ActionResult GridListJson(string ptid, string keywords, string IsPublic)
        {
            Base_NetworkFileBll base_networkfilebll = new Base_NetworkFileBll();
            IDatabase database = DataFactory.Database();
            StringBuilder sb = new StringBuilder();
            sb.Append("{ \"rows\": ");
            try
            {
                /* //项目下所有形象进度照片获取
                DataTable dt = database.FindTableBySql("select * from PM_xxjd where ptid='" + ptid + "'");
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        string UserId = ManageProvider.Provider.Current().UserId;
                        if (IsPublic == null || IsPublic == "1")
                        {
                            UserId = "";
                        }
                        string strJson = base_networkfilebll.GetList(keywords, dt.Rows[i]["id"].ToString(), UserId).ToJson();
                        sb.Append(strJson);
                    }
                }
                else
                {
                    return Content("");
                }

                sb.Append("}");
                string str = sb.ToString().Replace("[]", "");
                str = str.Replace("][", ",");
                return Content(str);
                */

                //只显示最新日期的形象进度报告包含的照片
                DataTable dt = database.FindTableBySql("select * from PM_xxjd where ptid='" + ptid + "' order by createdate desc");//asc desc
                if (dt.Rows.Count > 0)
                {
                    string UserId = ManageProvider.Provider.Current().UserId;
                    if (IsPublic == null || IsPublic == "1")
                    {
                        UserId = "";
                    }
                    DataTable ListData = base_networkfilebll.GetList(keywords, dt.Rows[0]["id"].ToString(), UserId);
                    var JsonData = new
                    {
                        rows = ListData,
                    };
                    return Content(JsonData.ToJson());
                }
                else
                {
                    return Content("");
                }
            }
            catch (Exception )
            {
                return null;
            }
        }

        /// <summary>
        /// 返回需要显示的类别
        /// </summary>
        /// <returns></returns>
        public ActionResult GetModelList()
        {
            IDatabase database = DataFactory.Database();
            try
            {
                DataTable ListData = database.FindTableBySql("select distinct pcategory from PM_PlanTemplete");
                var JsonData = new
                {
                    rows = ListData
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception )
            {
                return null;
            }
        }

        /// <summary>
        /// 切换部门显示
        /// </summary>
        /// <returns></returns>
        public void getProjectSqlFilter(ref StringBuilder strSql)
        {
            //if (ConfigHelper.AppSettings("DepartmentSelect") == "1")
            //{
                string SelectedId = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedId"));
                string SelectedType = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedType"));
                string SelectedUserId = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedUserId"));
                if (!string.IsNullOrEmpty(SelectedUserId) && !string.IsNullOrEmpty(SelectedType) && !string.IsNullOrEmpty(SelectedId))
                {
                    if (SelectedType == "Company")
                    {
                        Base_CompanyBll combll = new Base_CompanyBll();
                        string whereCompanyId = combll.GetChildrenList(SelectedId);
                        strSql.Append(@" and CompanyId in( " + whereCompanyId + " )");
                    }
                    else if (SelectedType == "Department")
                    {
                        strSql.Append(@" and DepartmentId='" + SelectedId + "'");
                    }
                }
            //}
        }
        #endregion

        #region 成本管理
        public virtual ActionResult CBGL()
        {
            return View();
        }

        public virtual ActionResult CBGLTable()
        {
            return View();
        }

        public ActionResult GetCBGLShowList()
        {
            IDatabase database = DataFactory.Database();
            IList<object> ListData = new List<object>();
            try
            {
                DataTable dt = database.FindTableBySql(@"select * from PM_CostItemTemplate");
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataTable dt1 = database.FindTableBySql(@"select * from ( select u.piid,u.ptid,u.piname,c.pname as pname from PM_CostItem u inner join PM_ProjecInfo c on c.ptid = u.ptid where (c.DeleteMark is null or c.DeleteMark = 0) and u.templateid='" + dt.Rows[i]["citid"].ToString() + "') T where 1=1");
                        if (dt1.Rows.Count > 0)
                        {
                            ListData.Add(new { citid = dt.Rows[i]["citid"].ToString(), citname = dt.Rows[i]["citname"].ToString() });
                        }
                    }
                }
                var JsonData = new
                {
                    rows = ListData
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }

        /// <summary>
        /// 返回成本分析对比列表JSON。 按模板个数划分表格
        /// </summary>
        /// <returns></returns>
        public ActionResult CBGLGridPageListJson(string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            dynamic jsonObject = new JObject();
            jsonObject.rows = new JArray() as dynamic;
            dynamic row = new JObject();
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append(@"select * from ( select u.ptid,u.pname,u.actualbegintime,u.CompanyId,u.DepartmentId from PM_ProjecInfo u inner join PM_CostItem c on c.ptid = u.ptid where (u.DeleteMark is null or u.DeleteMark = 0) and c.templateid='" + KeyValue + "' group by u.ptid,u.pname,u.actualbegintime,u.CompanyId,u.DepartmentId) T where 1=1");
                getProjectSqlFilter(ref strSql);
                strSql.Append(@" order by actualbegintime");
                //DataTable dt = database.FindTableBySql(@"select * from ( select u.ptid,u.pname,u.actualbegintime from PM_ProjecInfo u inner join PM_CostItem c on c.ptid = u.ptid where (u.DeleteMark is null or u.DeleteMark = 0) and c.templateid='" + KeyValue + "' group by u.ptid,u.pname,u.actualbegintime) T where 1=1 order by actualbegintime");
                DataTable dt = database.FindTableBySql(strSql.ToString());
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        double pibudget = 0, ht = 0, bg = 0, ht_bg = 0, ht_bg_pibudget = 0, js = 0, js_pibudget = 0, sj = 0, zf = 0;
                        row = new JObject();
                        row.Add("ptid", dt.Rows[i]["ptid"].ToString());
                        row.Add("actualbegintime", dt.Rows[i]["actualbegintime"].ToString());
                        row.Add("pname", dt.Rows[i]["pname"].ToString());

                        PM_CostAnalysisReportBll pm_cibll = new PM_CostAnalysisReportBll();
                        List<PM_CostAnalysisReport> ListData = pm_cibll.GetCostReport(dt.Rows[i]["ptid"].ToString());
                        foreach (PM_CostAnalysisReport entity in ListData)
                        {

                            entity.level = entity.picode.Split('.').Length - 1;
                            //entity.isLeaf = ListData.Count<PM_CostAnalysisReport>(t => t.picode.StartsWith(entity.picode + ".")) == 0 ? true : false;

                            if (entity.level == 0)
                            {
                                pibudget += (double)entity.pibudget;
                                ht +=(double)entity.ht;
                                bg += (double)entity.bg;
                                ht_bg += (double)entity.ht_bg;
                                ht_bg_pibudget += (double)entity.ht_bg_pibudget;
                                js += (double)entity.js;
                                js_pibudget += (double)entity.js_pibudget;
                                sj +=(double)entity.sj;
                                zf += (double)entity.zf;
                            }

                        }
                        row.Add("pibudget", pibudget);
                        row.Add("ht", ht);
                        row.Add("bg", bg);
                        row.Add("ht_bg", ht_bg);
                        row.Add("ht_bg_pibudget", ht_bg_pibudget);
                        row.Add("js", js);
                        row.Add("js_pibudget", js_pibudget);
                        row.Add("sj", sj);
                        row.Add("zf", zf);

                        jsonObject.rows.Add(row);
                    }
                }

                return Content(jsonObject.ToString());

            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }
        #endregion
    }
}
