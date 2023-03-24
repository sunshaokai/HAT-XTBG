using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using LeaRun.Repository;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using LeaRun.DataAccess;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.HR.Controllers
{
    /// <summary>
    /// HR_RYJT[人员借调费用]控制器
    /// </summary>
    public class HR_RYJTController : PublicController<HR_RYJT>
    {
        HR_RYJTBll tll = new HR_RYJTBll();


        public ActionResult RYJTIndex()
        {
            return View();
        }
        public ActionResult RYJTForm()
        {
            return View();
        }
        public ActionResult RYJTDetail()
        {
            return View();
        }
        /// <summary>
        /// 人员借调加载页面
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public ActionResult GridPageRYJTJson(string year, string month, string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = tll.OfficeOrdData(year,month,keywords, ref jqgridparam);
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
        /// 提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        public virtual ActionResult SubmitRYJTForm(HR_RYJT entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    HR_RYJT Oldentity = DataFactory.Database().FindEntity<HR_RYJT>(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = DataFactory.Database().Update(entity);
                    //this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    IsOk = DataFactory.Database().Insert(entity);
                    //this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                //this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        /// <summary>
        /// 表单赋值
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        public virtual ActionResult SetRYJTForm(string KeyValue)
        {
            HR_RYJT entity = DataFactory.Database().FindEntity<HR_RYJT>(KeyValue);
            return Content(entity.ToJson());
        }
        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <param name="ParentId">判断是否有子节点</param>
        /// <returns></returns>
        public virtual ActionResult RYJTDelete(string KeyValue, string ParentId, string DeleteMark)
        {
            string[] array = KeyValue.Split(',');
            try
            {
                var Message = "删除失败。";
                int IsOk = 0;
                if (!string.IsNullOrEmpty(ParentId))
                {
                    if (DataFactory.Database().FindCount<HR_RYJT>("ParentId", ParentId) > 0)
                    {
                        throw new Exception("当前所选有子节点数据，不能删除。");
                    }
                }
                //直接删除
                if (string.IsNullOrEmpty(DeleteMark))
                {
                    IsOk = DataFactory.Database().Delete<HR_RYJT>(array);
                    if (IsOk > 0)
                    {
                        Message = "删除成功。";
                    }
                }
                else //物理删除
                {
                    string KeyField = DatabaseCommon.GetKeyField<HR_RYJT>().ToString();
                    HR_RYJT entity = new HR_RYJT();
                    Type type = entity.GetType();
                    Hashtable ht_DeleteMark = new Hashtable();
                    ht_DeleteMark[KeyField] = KeyValue;
                    ht_DeleteMark["DeleteMark"] = 1;
                    IsOk = DataFactory.Database().Update(type.Name, ht_DeleteMark, KeyField);
                    if (IsOk > 0)
                    {
                        Message = "删除成功。";
                    }
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
    }

}