using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
//using System.Data.Common;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LeaRun.DataAccess;
using LeaRun.Repository;
using System.Diagnostics;
//using Newtonsoft.Json;
//using System.Text;

namespace LeaRun.WebApp.Areas.PM.Controllers
{
    /// <summary>
    /// 4D协同管理表控制器
    /// </summary>
    public class PM_4dxtglController : PublicController<PM_4dxtgl>
    {
        PM_4dxtglBll pm4dbll = new PM_4dxtglBll();
        /// <summary>
        /// 左边分类列表（返回树JSON）
        /// </summary>
        /// <returns></returns>
        public ActionResult TreeJson()
        {
            List<Base_DataDictionaryDetail> list = DataFactory.Database().FindList<Base_DataDictionaryDetail>(" and DataDictionaryId='76fb4d9f-48ae-4ece-9cab-22a7efd0fed8' and Enabled = 1 ORDER BY SortCode ASC");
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
                    tree.img = "/Content/Scripts/tree/images/leaf.gif";
                }

                tree.parentId = item.ParentId;
                TreeList.Add(tree);
            }
            return Content(TreeList.TreeToJson());
        }

        /// <summary>
        /// 返回工作项具体内容列表JSON
        /// </summary>
        /// <param name="keywords">查询关键字</param>
        /// <param name="gongzuoxiangid">工作项ID</param>       
        /// <param name="ParameterJson">高级查询条件JSON</param>
        /// <param name="jqgridparam">表格参数</param>
        /// <returns></returns>
        public ActionResult GridPageListJson(string keywords, string gongzuoxiangid, string ptid, string ParameterJson, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = pm4dbll.GetPageList(keywords, gongzuoxiangid, ptid, ParameterJson, ref jqgridparam);
                var JsonData = new
                {
                    total = jqgridparam.total,
                    page = jqgridparam.page,
                    records = jqgridparam.records,
                    costtime = CommonHelper.TimerEnd(watch),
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
        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <param name="ParentId">判断是否有子节点</param>
        /// <returns></returns>
        [HttpPost]
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult DeleteWork(long OID, string FK_Flow)
        {
            
            try
            {
                var Message = "删除失败。";
                int IsOk = 0;
                BP.WF.Dev2Interface.Flow_DoDeleteFlowByReal(FK_Flow, OID, true);                
                Message = "删除成功。";
                IsOk = 1;
                WriteLog(IsOk, FK_Flow+":"+OID.ToString(), Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                WriteLog(-1, FK_Flow + ":" + OID.ToString(), "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

    }
}