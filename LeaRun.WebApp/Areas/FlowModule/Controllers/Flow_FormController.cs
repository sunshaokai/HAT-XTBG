using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using LeaRun.WebApp.Areas.FlowModule.Models;
using LeaRun.WebApp.Areas.OA.Controllers;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.FlowModule.Controllers
{
    /// <summary>
    /// Flow_Form[Flow_Form]控制器
    /// </summary>
    public class Flow_FormController : PublicController<Flow_Form>
    {
        Flow_FormBll bll = new Flow_FormBll();
        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetPageList(keywords, ref jqgridparam);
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
        //查询字段类型
        public ActionResult FindFormAttrByType(string TypeName)
        {
            Flow_FormAttrBll bll = new Flow_FormAttrBll();
            DataTable ListData = bll.FindFormAttrByType(TypeName);
            var JsonData = new
            {
                rows = ListData,
            };
            string str = JsonData.ToJson();
            return Content(JsonData.ToJson());
        }
        public ActionResult SubmitxmslForm(Flow_Form entity, List<FormAttrTemp> sub, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();

            try
            {
                #region 字段赋值
                entity.AttrA = "";
                entity.AttrB = "";
                entity.AttrC = "";
                entity.AttrD = "";
                entity.AttrE = "";
                entity.AttrF = "";
                entity.AttrG = "";
                entity.AttrH = "";
                entity.AttrI = "";
                entity.AttrJ = "";
                entity.AttrK = "";
                entity.AttrL = "";
                entity.AttrM = "";
                entity.AttrN = "";
                entity.AttrO = "";
                entity.AttrP = "";
                entity.AttrQ = "";
                entity.AttrR = "";
                entity.AttrS = "";
                entity.AttrT = "";
                entity.AttrU = "";
                entity.AttrV = "";
                entity.AttrW = "";
                entity.AttrX = "";
                entity.AttrY = "";
                entity.AttrZ = "";
                #endregion
                int IsOk = 0;
                string Message = "";
                Flow_Form Oldentity = null;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    #region 字段赋值
                    foreach (FormAttrTemp sg in sub)
                    {
                        switch (sub.IndexOf(sg))
                        {
                            case 0:
                                entity.AttrA = sg.AttrName;
                                break;
                            case 1:
                                entity.AttrB = sg.AttrName;
                                break;
                            case 2:
                                entity.AttrC = sg.AttrName;
                                break;
                            case 3:
                                entity.AttrD = sg.AttrName;
                                break;
                            case 4:
                                entity.AttrE = sg.AttrName;
                                break;
                            case 5:
                                entity.AttrF = sg.AttrName;
                                break;
                            case 6:
                                entity.AttrG = sg.AttrName;
                                break;
                            case 7:
                                entity.AttrH = sg.AttrName;
                                break;
                            case 8:
                                entity.AttrI = sg.AttrName;
                                break;
                            case 9:
                                entity.AttrJ = sg.AttrName;
                                break;
                            case 10:
                                entity.AttrK = sg.AttrName;
                                break;
                            case 11:
                                entity.AttrL = sg.AttrName;
                                break;
                            case 12:
                                entity.AttrM = sg.AttrName;
                                break;
                            case 13:
                                entity.AttrN = sg.AttrName;
                                break;
                            case 14:
                                entity.AttrO = sg.AttrName;
                                break;
                            case 15:
                                entity.AttrP = sg.AttrName;
                                break;
                            case 16:
                                entity.AttrQ = sg.AttrName;
                                break;
                            case 17:
                                entity.AttrR = sg.AttrName;
                                break;
                            case 18:
                                entity.AttrS = sg.AttrName;
                                break;
                            case 19:
                                entity.AttrT = sg.AttrName;
                                break;
                            case 20:
                                entity.AttrU = sg.AttrName;
                                break;
                            case 21:
                                entity.AttrV = sg.AttrName;
                                break;
                            case 22:
                                entity.AttrW = sg.AttrName;
                                break;
                            case 23:
                                entity.AttrX = sg.AttrName;
                                break;
                            case 24:
                                entity.AttrY = sg.AttrName;
                                break;
                            case 25:
                                entity.AttrZ = sg.AttrName;
                                break;
                            default:
                                break;
                        }
                    }
                    #endregion
                    IsOk = database.Update(entity, isOpenTrans);
                }
                else
                {
                    entity.Create();
                    KeyValue = entity.Id;//sub.IndexOf(sg)
                    #region 字段赋值
                    foreach (FormAttrTemp sg in sub)
                    {
                        switch (sub.IndexOf(sg))
                        {
                            case 0:
                                entity.AttrA = sg.AttrName;
                                break;
                            case 1:
                                entity.AttrB = sg.AttrName;
                                break;
                            case 2:
                                entity.AttrC = sg.AttrName;
                                break;
                            case 3:
                                entity.AttrD = sg.AttrName;
                                break;
                            case 4:
                                entity.AttrE = sg.AttrName;
                                break;
                            case 5:
                                entity.AttrF = sg.AttrName;
                                break;
                            case 6:
                                entity.AttrG = sg.AttrName;
                                break;
                            case 7:
                                entity.AttrH = sg.AttrName;
                                break;
                            case 8:
                                entity.AttrI = sg.AttrName;
                                break;
                            case 9:
                                entity.AttrJ = sg.AttrName;
                                break;
                            case 10:
                                entity.AttrK = sg.AttrName;
                                break;
                            case 11:
                                entity.AttrL = sg.AttrName;
                                break;
                            case 12:
                                entity.AttrM = sg.AttrName;
                                break;
                            case 13:
                                entity.AttrN = sg.AttrName;
                                break;
                            case 14:
                                entity.AttrO = sg.AttrName;
                                break;
                            case 15:
                                entity.AttrP = sg.AttrName;
                                break;
                            case 16:
                                entity.AttrQ = sg.AttrName;
                                break;
                            case 17:
                                entity.AttrR = sg.AttrName;
                                break;
                            case 18:
                                entity.AttrS = sg.AttrName;
                                break;
                            case 19:
                                entity.AttrT = sg.AttrName;
                                break;
                            case 20:
                                entity.AttrU = sg.AttrName;
                                break;
                            case 21:
                                entity.AttrV = sg.AttrName;
                                break;
                            case 22:
                                entity.AttrW = sg.AttrName;
                                break;
                            case 23:
                                entity.AttrX = sg.AttrName;
                                break;
                            case 24:
                                entity.AttrY = sg.AttrName;
                                break;
                            case 25:
                                entity.AttrZ = sg.AttrName;
                                break;
                            default:
                                break;
                        }
                    }
                    #endregion
                    IsOk = database.Insert(entity, isOpenTrans);
                }

                database.Commit();
                return Content(new JsonMessage { Success = true, Code = "1", Message = Message }.ToString());

            }
            catch (Exception ex)
            {
                database.Rollback();
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult UpdateForm(string json, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();

            try
            {
                
                int IsOk = 0;
                Flow_Form Oldentity = null;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    Oldentity.DesignJSON = json;                    
                    IsOk = database.Update(Oldentity, isOpenTrans);
                }
                database.Commit();
                return Content(new JsonMessage { Success = true, Code = "1", Message = "保存成功！" }.ToString());

            }
            catch (Exception ex)
            {
                database.Rollback();
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult SetSubForm(string KeyValue)
        {
            string sql = string.Format(@"select * from Flow_Form where id = '{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            List<FormAttrTemp> entity = new List<FormAttrTemp>();
            if (DataHelper.IsExistRows(dt))
            {
                #region 字段赋值
                string[] arrayStr = new string[] { "AttrA", "AttrB", "AttrC", "AttrD", "AttrE", "AttrF", "AttrG", "AttrH", "AttrI", "AttrJ", "AttrK", "AttrL", "AttrM", "AttrN", "AttrO", "AttrP", "AttrQ", "AttrR", "AttrS", "AttrT", "AttrU", "AttrV", "AttrW", "AttrX", "AttrY", "AttrZ" };
                for (int i = 0; i < arrayStr.Length; i++)
                {
                    if (dt.Rows[0][arrayStr[i]].ToString() != "")
                    {
                        FormAttrTemp frt = new FormAttrTemp();
                        frt.TypeName = dt.Rows[0]["TypeId"].ToString();
                        frt.AttrName = dt.Rows[0][arrayStr[i]].ToString();
                        entity.Add(frt);
                    }
                }
                #endregion
            }
            return Content(entity.ToJson());
        }
        public ActionResult GetRolesNameCategory()
        {
            List<CostAccountDto> li = new List<CostAccountDto>();
            string sql = " select RoleId,FullName from Base_Roles";
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (DataHelper.IsExistRows(dt))
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    CostAccountDto dto = new CostAccountDto();
                    dto.Code = dt.Rows[i]["RoleId"].ToString();
                    dto.FullName = dt.Rows[i]["FullName"].ToString();
                    li.Add(dto);
                }
            }
            return Content(li.ToJson());
        }

    }
}