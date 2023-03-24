using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using LeaRun.DataAccess;
using System.Data.Common;

using Newtonsoft.Json;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.IO;
namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_projectplan[OA_projectplan]控制器
    /// </summary>
    public class OA_ProjectPlanController : PublicController<OA_ProjectPlan>
    {
        public ActionResult IndexNew(string id)
        {
            ViewBag.type = id;
            return View("Index");
        }
        OA_ProjectPlanBll OA_projectplan = new OA_ProjectPlanBll();
        public ActionResult TreeGridListJson()
        {
            List<OA_ProjectPlan> ListData = OA_projectplan.GetList();
            StringBuilder sb = new StringBuilder();
            sb.Append("[");
            sb.Append(TreeGridJson(ListData, -1));
            sb.Append("]");
            return Content(sb.ToString());
        }
        public string TreeGridJson(List<OA_ProjectPlan> ListData, int index, string ParentId = "0")
        {
            StringBuilder sb = new StringBuilder();
            List<OA_ProjectPlan> ChildNodeList = ListData.FindAll(t => t.parentid == ParentId);
            if (ChildNodeList.Count > 0) { index++; }
            foreach (OA_ProjectPlan entity in ChildNodeList)
            {
                string strJson = entity.ToJson();
                strJson = strJson.Insert(1, "\"level\":" + index + ",");
                strJson = strJson.Insert(1, "\"isLeaf\":" + (ListData.Count<OA_ProjectPlan>(t => t.parentid == entity.id) == 0 ? true : false).ToString().ToLower() + ",");
                strJson = strJson.Insert(1, "\"expanded\":true,");

                sb.Append(strJson);
                sb.Append(TreeGridJson(ListData, index, entity.id));
            }
            return sb.ToString().Replace("}{", "},{");
        }

        /// <summary>
        /// 左边分类列表（返回树JSON）
        /// </summary>
        /// <returns></returns>
        public ActionResult TreeJson()
        {
            List<OA_ProjectPlan> list = DataFactory.Database().FindList<OA_ProjectPlan>(" and stype ='0' ORDER BY sort ASC");
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            foreach (OA_ProjectPlan item in list)
            {
                string DataDictionaryId = item.id;
                bool hasChildren = false;
                List<OA_ProjectPlan> childnode = list.FindAll(t => t.parentid == DataDictionaryId);
                if (childnode.Count > 0)
                {
                    hasChildren = true;
                }
                TreeJsonEntity tree = new TreeJsonEntity();
                tree.id = DataDictionaryId;
                tree.text = item.Planname;
                tree.value = item.Plannumber;
                tree.Attribute = "IsTree";
                tree.AttributeValue = "1";
                tree.isexpand = true;
                tree.complete = true;
                tree.hasChildren = hasChildren;
                tree.parentId = item.parentid;
                TreeList.Add(tree);
            }
            return Content(TreeList.TreeToJson());
        }
        public ActionResult SetSubForm(string KeyValue)
        {
            List<OA_projectplanOne> entity = DataFactory.Database().FindListBySql<OA_projectplanOne>(string.Format("select * from OA_projectplanOne where mainid='{0}'", KeyValue));

            return Content(entity.ToJson());
        }
        public ActionResult SubmitxmslForm(OA_ProjectPlan entity, List<OA_projectplanOne> sub,string KeyValue,string ParentId,string Plannumber )
        {
            string userId = ManageProvider.Provider.Current().UserId;
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            StringBuilder strSql = new StringBuilder();
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                OA_ProjectPlan Oldentity = null;


                //最上级
                if(string.IsNullOrEmpty(KeyValue) && string.IsNullOrEmpty(ParentId))
                {
                    entity.Create();
                    entity.parentid = "0"; //父级ID
                    entity.Plannumber = "1";
                    IsOk = database.Insert(entity, isOpenTrans);

                }
                //子集
                if (string.IsNullOrEmpty(KeyValue) && !string.IsNullOrEmpty(ParentId))
                {
                    entity.Create();
                    entity.parentid = ParentId; //父级ID
                    string sql = string.Format("select * from OA_projectplan where parentid = '{0}' order by Plannumber desc ", ParentId);
                    DataTable dt = DataFactory.Database().FindTableBySql(sql);
                    if (dt.Rows.Count>0)
                    {
                        string planNumber = dt.Rows[0]["Plannumber"].ToString();
                        string last = planNumber.Split('.').Last();
                        int _length = planNumber.Length - last.Length;
                        last = (Convert.ToInt32(last)+1).ToString();
                        entity.Plannumber = planNumber.Substring(0, _length) + last;
                    } else
                    {
                        entity.Plannumber = Plannumber + ".1";
                    }
                    IsOk = database.Insert(entity, isOpenTrans);
                }
                //编辑
                if (!string.IsNullOrEmpty(KeyValue) && string.IsNullOrEmpty(ParentId))
                {
                    Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = database.Update(entity, isOpenTrans);
                    database.Delete("OA_projectplanOne", "mainid", KeyValue, isOpenTrans);
                }
                
                
                if (sub != null && sub[0].Actualstarttime != null)
                {
                    foreach (OA_projectplanOne sg in sub)
                    {
                        sg.Create();
                        sg.mainid = KeyValue;
                        sg.idx = sub.IndexOf(sg);
                    }
                    database.Insert<OA_projectplanOne>(sub, isOpenTrans);
                }
         
                database.Commit();
                this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                return Content(new JsonMessage { Success = true, Code = entity.id.ToString(), Message = Message }.ToString());

            }
            catch (Exception ex)
            {
                database.Rollback();
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        /// <summary>
        /// 根据type获取所有的一个级别数据
        /// </summary>
        /// <param name="stype"></param>
        /// <returns></returns>
        public ActionResult GetSelectData(string id, string stype)
        {
            List<OA_ProjectPlan> list = new List<OA_ProjectPlan>();
            if (!string.IsNullOrEmpty(id))
            {
                list = DataFactory.Database().FindList<OA_ProjectPlan>(" and parentid = '" + id + "' ORDER BY sort ASC");
            }
            else
            {
                list = DataFactory.Database().FindList<OA_ProjectPlan>(" and stype = '" + stype + "' ORDER BY sort ASC");
            }
            return Content(list.ToJson());
        }

        public ActionResult GetChartsData()
        {
            try
            {
                List<OA_ProjectPlanBll.HighChartsSeries> seriesList = OA_projectplan.GetSeriesList();
                //string strJson = Newtonsoft.Json.JsonConvert.SerializeObject(seriesList, Newtonsoft.Json.Formatting.Indented, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
                string str = seriesList.ToJson().ToString();

                DataTable dt = DataFactory.Database().FindTableBySql(string.Format("select * from OA_projectplan order by stype,Plannumber"));
                string dtJson = dt.ToJson();
                return Content(dt.ToJson());

            }
            catch (Exception)
            {

                throw;
            }
        }

    }
}