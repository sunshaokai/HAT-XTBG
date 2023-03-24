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

namespace LeaRun.WebApp.Areas.CommonModule.Controllers
{
    /// <summary>
    /// Base_SXZD[Base_SXZD]控制器
    /// </summary>
    public class Base_SXZDController : PublicController<Base_SXZD>
    {
        public ActionResult IndexNew(string id)
        {
            ViewBag.type = id;
            return View("Index");
        }
        Base_SXZDBll tBase_SXZDBll = new Base_SXZDBll();
        public ActionResult TreeGridListJson(string id,string type)
        {
            List<Base_SXZD> ListData = tBase_SXZDBll.GetList(type);
            StringBuilder sb = new StringBuilder();
            sb.Append("[");
            sb.Append(TreeGridJson(ListData, -1));
            sb.Append("]");
            return Content(sb.ToString());
        }
        public string TreeGridJson(List<Base_SXZD> ListData, int index, string ParentId = "0")
        {
            StringBuilder sb = new StringBuilder();
            List<Base_SXZD> ChildNodeList = ListData.FindAll(t => t.parentid == ParentId);
            if (ChildNodeList.Count > 0) { index++; }
            foreach (Base_SXZD entity in ChildNodeList)
            {
                string strJson = entity.ToJson();
                strJson = strJson.Insert(1, "\"level\":" + index + ",");
                strJson = strJson.Insert(1, "\"isLeaf\":" + (ListData.Count<Base_SXZD>(t => t.parentid == entity.id) == 0 ? true : false).ToString().ToLower() + ",");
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
            List<Base_SXZD> list = DataFactory.Database().FindList<Base_SXZD>(" and stype ='0' ORDER BY sort ASC");
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            foreach (Base_SXZD item in list)
            {
                string DataDictionaryId = item.id;
                bool hasChildren = false;
                List<Base_SXZD> childnode = list.FindAll(t => t.parentid == DataDictionaryId);
                if (childnode.Count > 0)
                {
                    hasChildren = true;
                }
                TreeJsonEntity tree = new TreeJsonEntity();
                tree.id = DataDictionaryId;
                tree.text = item.name;
                tree.value = item.code;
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

        /// <summary>
        /// 根据type获取所有的一个级别数据
        /// </summary>
        /// <param name="stype"></param>
        /// <returns></returns>
        public ActionResult GetSelectData(string id, string stype)
        {
            List<Base_SXZD> list = new List<Base_SXZD>();
            if (!string.IsNullOrEmpty(id))
            {
                list = DataFactory.Database().FindList<Base_SXZD>(" and parentid = '" + id + "' ORDER BY sort ASC");
            }
            else
            {
                list = DataFactory.Database().FindList<Base_SXZD>(" and stype = '" + stype + "' ORDER BY sort ASC");
            }
            return Content(list.ToJson());
        }
    }
}