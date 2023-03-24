using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using LeaRun.Repository;
using LeaRun.DataAccess;
using Newtonsoft.Json.Linq;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_FixedAssetConfirm[OA_FixedAssetConfirm]控制器
    /// </summary>
    public class OA_FixedAssetConfirmController : PublicController<OA_FixedAssetConfirm>
    {
        OA_FixedAssetConfirmBll oaFFixedAssetConfirmBll = new OA_FixedAssetConfirmBll();
        /// <summary>
        /// 列表视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult FormIndex(string id)
        {
            ViewBag.FlowId = id;
            return View("Index");
        }

     

        /// <summary>
        /// 列表视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult PrintIndex(string id)
        {
            ViewBag.FlowId = id;
            return View();
        }
        /// <summary>
        /// 打印数据
        /// </summary>
        /// <returns></returns>
        public ActionResult GetPrintList(string FlowID, string ParameterJson, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oaFFixedAssetConfirmBll.GetPageListPrint("", FlowID,  ParameterJson, ref jqgridparam);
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
            //string filepath = Server.MapPath("~/Areas/ExampleModule/Views/Print/PrintTextJson.txt");
            //FileStream fs = new System.IO.FileStream(filepath, FileMode.Open, System.IO.FileAccess.Read, FileShare.ReadWrite);
            //StreamReader sr = new StreamReader(fs, Encoding.GetEncoding("gb2312"));//取得这txt文件的编码
            //return Content(sr.ReadToEnd().ToString());
        }
        /// <summary>
        /// (保存并发起)提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public virtual ActionResult SubmitFormNew(OA_FixedAssetConfirm entity, string KeyValue)
        {
            try
            {
                string key = "";
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    OA_FixedAssetConfirm Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    IsOk = repositoryfactory.Repository().Insert(entity);
                    OA_FixedAssetConfirm newEntity = repositoryfactory.Repository().FindEntity("CreateDate", entity.CreateDate);
                    key = newEntity.FAConfirmId;
                    this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }
                return Content(new JsonMessage { Success = true, Code = key, Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        /// <summary>
        /// 获取用户职员信息对象返回JSON
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult SetFixedAssetConfirmForm(string KeyValue, string FlowID)
        {
            OA_FixedAssetConfirm oa_FixedAssetConfirm = DataFactory.Database().FindEntity<OA_FixedAssetConfirm>(KeyValue);
            if (oa_FixedAssetConfirm == null)
            {
                return Content("");
            }

            //Base_Department base_Department = DataFactory.Database().FindEntity<Base_Department>(oa_FixedAssetConfirm.FAConfirmDepartId);

            OA_FixedAssetCatalog oa_FixedAssetCatalog = DataFactory.Database().FindEntity<OA_FixedAssetCatalog>(oa_FixedAssetConfirm.MaterialName);
            string strJson = oa_FixedAssetConfirm.ToJson();
         
            //部门
            //strJson = strJson.Insert(1, "\"FAConfirmDepartName\":\"" + base_Department.FullName + "\",");
            strJson = strJson.Insert(1, "\"MaterialNameDisplay\":\"" + oa_FixedAssetCatalog.FACName + "\",");
          
            return Content(strJson);
        }
        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageJsonNew(string keywords, string FlowID, string StartTime, string EndTime, string ParameterJson, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oaFFixedAssetConfirmBll.GetPageList(keywords, FlowID, StartTime, EndTime, ParameterJson, ref jqgridparam);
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

        #region 加载下拉列表框
        public ActionResult BinDingItemsJson()
        {
            List<OA_FixedAssetCatalog> list = oaFFixedAssetConfirmBll.GetDataJsonByCode();
            return Content(list.ToJson());
        }
       

        #endregion

        public ActionResult SpIndex(string id)
        {

            ViewBag.flowNo = id;
            System.Data.DataTable dt_task = BP.WF.Dev2Interface.DB_GenerCanStartFlowsOfDataTable(BP.Web.WebUser.No);
            DataRow[] drs = dt_task.Select("No='" + id + "'");
            if (drs.Length > 0) ViewBag.IsFlow = true;
            else ViewBag.IsFlow = false;
            if (ViewBag.IsFlow == true)
            {
                ViewBag.No = drs[0]["No"];
                ViewBag.Name = drs[0]["Name"];


            }
            return View();
        }

        public ActionResult WcIndex(string id)
        {
            ViewBag.flowNo = id;
            ViewBag.IsFlow = false;
            ViewBag.No = id;
            return View();
        }

        /// <summary>
        /// 返回关键节点列。 按模板个数划分表格
        /// </summary>
        /// <returns></returns>
        public ActionResult GetGridColModel()
        {
            IDatabase database = DataFactory.Database();
            IList<object> colModel = new List<object>();
            colModel.Add(new { label = "departid", name = "departid", index = "departid", width = 0, align = "center", sortable = false, hidden = true, frozen = true });
            colModel.Add(new { label = "部门名称", name = "departname", index = "departname", width = 100, align = "center", sortable = false, frozen = true });

            DataTable dt = database.FindTableBySql("select * from OA_FixedAssetCatalog ORDER BY FACRemark");
            try
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        colModel.Add(new
                        {
                            label = dt.Rows[i]["FACName"].ToString(),
                            name = dt.Rows[i]["FACName"].ToString(),
                            index = dt.Rows[i]["FACName"].ToString(),
                            width = 80,
                            align = "left",
                            sortable = false
                        });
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

        /// <summary>
        /// 返回关键节点进度列表JSON。 按模板个数划分表格
        /// </summary>
        /// <returns></returns>
        public ActionResult GridPageListJsonNew(string FlowID)
        {
            IDatabase database = DataFactory.Database();
            dynamic jsonObject = new JObject();
            jsonObject.rows = new JArray() as dynamic;
            dynamic row = new JObject();
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append(@"select * from Base_Department
									order by SortCode");
               
                DataTable dt = database.FindTableBySql(strSql.ToString());
                if (dt != null && dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        row = new JObject();
                        string departid = dt.Rows[i]["DepartmentId"].ToString();
                        row.Add("departid", departid);
                        row.Add("departname", dt.Rows[i]["FullName"].ToString());
                        DataTable dtCol = database.FindTableBySql("select * from OA_FixedAssetCatalog ORDER BY FACRemark");
                        int totalCount = 0;
                        for (int j = 0; j < dtCol.Rows.Count; j++)
                        {
                            string facName = dtCol.Rows[j]["FACName"].ToString();
                            DataTable dt1 = database.FindTableBySql(@"select a.FACName,isnull(sum(b.MaterialCount),0) as sl from OA_FixedAssetCatalog a

                left join OA_FixedAssetConfirm b on a.Id = b.MaterialName

                left join OA_FixedAsset c on b.mainid = c.id

                where c.FAConfirmDepartId = '"+ departid + @"'

                group by a.FACName");
                            if (dt1 != null && dt1.Rows.Count > 0)
                            {
                                for (int k = 0; k < dt1.Rows.Count; k++)
                                {
                                    int sl = Convert.ToInt32(dt1.Rows[k]["sl"].ToString());
                                    
                                    if (facName == dt1.Rows[k]["FACName"].ToString())
                                    {
                                        totalCount += sl;
                                        row.Add(facName, sl);
                                    }
                                    //else
                                    //{
                                    //    row.Add(facName, "");
                                    //}
                                }
                            }
                            else
                            {
                                row.Add(facName, "");
                            }
                        }
                        //row.Add("total", totalCount.ToString());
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
    }
}