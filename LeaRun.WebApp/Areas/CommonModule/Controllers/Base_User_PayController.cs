using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using LeaRun.Repository;
using LeaRun.DataAccess;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Data.Common;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace LeaRun.WebApp.Areas.CommonModule.Controllers
{
    /// <summary>
    /// Base_User_Pay[薪酬构成]控制器
    /// </summary>
    public class Base_User_PayController : PublicController<Base_User_Pay>
    {
        Base_User_PayBll tll = new Base_User_PayBll();
      
        public ActionResult PayForm()
        {
            return View();
        }
     
    

        /// <summary>
        /// 提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        public virtual ActionResult SubmitPayForm(Base_User_Pay entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";

                Base_User_Pay Oldentity = DataFactory.Database().FindEntityByWhere<Base_User_Pay>(" and mainid='" + KeyValue + "'");//获取没更新之前实体对象
                if (Oldentity.mainid != null)
                {
                    entity.Modify(Oldentity.id);
                    IsOk = DataFactory.Database().Update(entity);
                }
                else
                {
                    entity.Create();
                    entity.mainid = KeyValue;
                    IsOk = DataFactory.Database().Insert(entity);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        
        public ActionResult SetPayFormNew(string KeyValue)
        {
            Base_User_Pay entity = DataFactory.Database().FindEntityByWhere<Base_User_Pay>(" and mainid='" + KeyValue + "'");
            return Content(entity.ToJson());
        }
     
    }
}