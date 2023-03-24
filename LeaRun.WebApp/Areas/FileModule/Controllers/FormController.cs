using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.FileModule.Controllers
{
    public class FormController : Controller
    {
        //
        // GET: /FileModule/Form/

        public ActionResult From_Index()
        {
            return View();
        }

        public ActionResult TJ(OA_SWJB entity, string kssj, string endsj)
        {
            string Message = "新增成功";
            string UserName = ManageProvider.Provider.Current().UserName;
            string Userid = ManageProvider.Provider.Current().UserId;
            StringBuilder sb = new StringBuilder();
            string treid = CommonHelper.GetGuid;
            sb.AppendFormat(@"insert into 机加工报名表 (编号,姓名,工号,FullName,CreateUserName,备注,提交时间) 
                              values ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')",
                              System.Guid.NewGuid(), entity.title, entity.jbnr, Userid + ",", UserName + ",", entity.jssj, entity.yqsj  );
            int suntre = DataFactory.Database().FindCountBySql(sb.ToString());

            return Content(new JsonMessage { Success = true, Code = "1", Message = Message }.ToString());
        }

    }
}
