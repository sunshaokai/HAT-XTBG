using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_AddrBookInfo[OA_AddrBookInfo]控制器
    /// </summary>
    public class OA_AddrBookInfoController : PublicController<OA_AddrBookInfo>
    {
        OA_AddrBookInfoBll oa_AddrBookInfoBll = new OA_AddrBookInfoBll();

        /// <summary>
        /// 列表视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult OaAddrBookInfoIndex(string id)
        {
            ViewBag.AbcCatalog = id;
            return View("Index");
        }
        /// <summary>
        /// 表单视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult FormAddr(string gongzuoxiangid, string abcCatalog)
        {
            ViewBag.gongzuoxiangid = gongzuoxiangid;
            ViewBag.abcCatalog = abcCatalog;
            return View("Form");
        }
        public ActionResult TreeJson(string AbcCatalog)
        {
            List<OA_AddrBookCatalog> list = DataFactory.Database().FindList<OA_AddrBookCatalog>(" and AbcCatalog='" + AbcCatalog + "' ORDER BY CreateDate ASC");
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            TreeJsonEntity treeG = new TreeJsonEntity();
            treeG.id = "1";
            treeG.text = "所有";
            treeG.value = "";
            treeG.isexpand = true;
            treeG.complete = true;
            treeG.hasChildren = true;
            treeG.img = "/Content/Scripts/tree/images/leaf.gif";
            treeG.parentId = "0";
            TreeList.Add(treeG);
            foreach (OA_AddrBookCatalog item in list)
            {
                string DataDictionaryDetailId = item.AbcId;
                bool hasChildren = false;
                //List<OA_AddrBookCatalog> childnode = list.FindAll(t => t.ParentId == DataDictionaryDetailId);
                //if (childnode.Count > 0)
                //{
                //    hasChildren = true;
                //}
                TreeJsonEntity tree = new TreeJsonEntity();
                tree.id = DataDictionaryDetailId;
                tree.text = item.AbcName;
                tree.value = item.AbcId;
                tree.isexpand = true;
                tree.complete = true;
                tree.hasChildren = hasChildren;
                if (!hasChildren)
                {
                    tree.img = "/Content/Scripts/tree/images/leaf.gif";
                }

                tree.parentId = "1";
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
        public ActionResult GridPageListJson(string keywords, string gongzuoxiangid, string ParameterJson, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oa_AddrBookInfoBll.GetPageList(keywords, gongzuoxiangid, ParameterJson, ref jqgridparam);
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
      
        //public ActionResult SetFormNew(string KeyValue)
        //{
            //OA_AddrBookInfo oA_AddrBookInfo = DataFactory.Database().FindEntity<OA_AddrBookInfo>(KeyValue);
            //if (oA_AddrBookInfo == null)
            //{
            //    return Content("");
            //}
            //Base_Department base_Department = DataFactory.Database().FindEntity<Base_Department>(oA_AddrBookInfo.AbcCatalog);
            //string strJson = oA_AddrBookInfo.ToJson();
            ////创建人
            //strJson = strJson.Insert(1, "\"createusername\":\"" + base_User.RealName + "\",");
            ////公司
            //strJson = strJson.Insert(1, "\"CompanyName\":\"" + base_Company.FullName + "\",");
            //strJson = strJson.Insert(1, "\"CompanyId\":\"" + base_Company.CompanyId + "\",");
            ////部门
            //strJson = strJson.Insert(1, "\"departmentname\":\"" + base_Department.FullName + "\",");
            //return Content(strJson);
        //}
    }
}