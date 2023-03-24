using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_FixedAssetCatalog[固定资产分类]控制器
    /// </summary>
    public class OA_FixedAssetCatalogController : PublicController<OA_FixedAssetCatalog>
    {
        OA_FixedAssetCatalogBll oa_fix = new OA_FixedAssetCatalogBll();
        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageJsonNew(string keywords, string ParameterJson, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oa_fix.GetPageList(keywords, ParameterJson, ref jqgridparam);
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
        public ActionResult GetOA_FixedAssetCatalog(string KeyValue)
        {
            try
            {
                int count = DataFactory.Database().FindCountBySql("select count(*) from [dbo].[OA_FixedAssetConfirm] where MaterialName='" + KeyValue + "'");

                var JsonData = new
                {
                    rows = count.ToString()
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
        /// 提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public ActionResult SubmitFormNew(OA_FixedAssetCatalog entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                OA_FixedAssetCatalog isCheck = repositoryfactory.Repository().FindEntityByWhere(" and FACName='"+ entity.FACName +"'");

                if (!string.IsNullOrEmpty(KeyValue))
                {
                    if (isCheck.Id != entity.Id)
                    {
                        if (isCheck.FACName == null || isCheck.FACName == "")
                        {
                            OA_FixedAssetCatalog Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                            entity.Modify(KeyValue);
                            IsOk = repositoryfactory.Repository().Update(entity);
                            this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                        }
                        else
                        {
                            Message = "该数据已存在，请勿重复添加或修改！";
                        }
                    }
                    else
                    {
                        OA_FixedAssetCatalog Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                        entity.Modify(KeyValue);
                        IsOk = repositoryfactory.Repository().Update(entity);
                        this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                    }
                }
                else
                {
                    if (isCheck.FACName == null || isCheck.FACName == "")
                    {
                        entity.Create();
                        IsOk = repositoryfactory.Repository().Insert(entity);
                        this.WriteLog(IsOk, entity, null, KeyValue, Message);
                    }
                    else
                    {
                        Message = "该数据已存在，请勿重复添加或修改！";
                    }
                }
               
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
    }
}