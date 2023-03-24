using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Web.Mvc;
using LeaRun.DataAccess;
using System.Data.Common;
using System.Text;


namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_ZCFL[资产分类]控制器
    /// </summary>
    public class OA_XZSGConfirmController : PublicController<OA_XZSG>
    {
        OA_XZSGBll oa_xzsgbll = new OA_XZSGBll();


        public ActionResult ConfirmForm()
        {
            return View();
        }

        public ActionResult SetSubForm(string KeyValue)
        {
            string strJson = "";
            List<OA_XZSGCollect> lsg = DataFactory.Database().FindList<OA_XZSGCollect>(" and mainid='" + KeyValue + "' order by  CreateDate");
            if (lsg.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);
        }


        public ActionResult SubmitForm(string KeyValue, String AOGDate, string comment)
        {
            String strJson = "";
            OA_XZSG base_user = DataFactory.Database().FindEntity<OA_XZSG>(KeyValue);
            base_user.comment = comment;
            base_user.AOGDate = Convert.ToDateTime(AOGDate);
            int row=DataFactory.Database().Update<OA_XZSG>(base_user);
                     if (row > 0)
                        {
                        strJson = "确认成功";
                        }
                        return Content(strJson);


        }


        public ActionResult SubmitxmslFormNew(OA_XZSG entity, List<OA_XZSGCollect> sub, string KeyValue)
        {
            OA_XZSGBll bgsgbll = new OA_XZSGBll();
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            StringBuilder strSql = new StringBuilder();
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                OA_XZSG Oldentity = null;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = database.Update(entity, isOpenTrans);
                    database.Delete("OA_XZSGCollect", "mainid", KeyValue, isOpenTrans);
                }
                else
                {
                    entity.Create();
                    KeyValue = entity.id;
                    IsOk = database.Insert(entity, isOpenTrans);
                }
                if (strSql.Length != 0)
                {
                    database.ExecuteBySql(strSql, isOpenTrans);
                }

                if (sub != null)
                {
                    foreach (OA_XZSGCollect sg in sub)
                    {
                        sg.Create();
                        sg.mainid = KeyValue;
                        if (sg.instorage == 1)
                        {
                            bgsgbll.setKCB(sg);
                        }

                    }
                    database.Insert<OA_XZSGCollect>(sub, isOpenTrans);
                }

                database.Update(entity, isOpenTrans);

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





    }
    
}