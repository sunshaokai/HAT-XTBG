using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using LeaRun.Repository;
using System.Diagnostics;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using LeaRun.DataAccess;
using System.Linq;
using System.Web;
using System.Text;
using System.Web.Mvc;

using System.IO;

namespace LeaRun.WebApp.Areas.OWN.Controllers
{
    /// <summary>
    /// OWN[OWN]控制器
    /// </summary>
    public class OWNController : Controller
    {
        public ActionResult GridPageJsonNew()
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                string UserId = ManageProvider.Provider.Current().UserName;
                sb.AppendFormat(@"select a.item1,a.item2,a.item3,a.item5,a.item10,a.item11,a.item19,a.item20,a.item21,a.item22,a.item23,a.item24,b.ITEM19 as it
 from [10.2.50.27].FlowProd.[dbo].[ART00511561352946026ITEM5] a left join [10.2.50.27].FlowProd.[dbo].[ART00511561352946026_Ins] b on a.InsID=b.InsID
 where item3=(select ShortName from (
select RealName, case when (select top 1 ShortName from Base_Department where DepartmentId=a.DepartmentId)!='&nbsp;' then (select top 1 ShortName from Base_Department where DepartmentId=a.DepartmentId) 
when (select top 1 CompanyId from Base_Department where DepartmentId=a.DepartmentId)!='' then (select ShortName from Base_Department where DepartmentId=(select top 1 CompanyId from Base_Department where DepartmentId=a.DepartmentId)) else '' end  as ShortName from Base_User a
left join Base_Department b on a.DepartmentId=b.DepartmentId where a.State!='已离职'  ) c  where RealName='{0}')  ", UserId);;
                DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
                return Content(dt.ToJson());
               
            }
            catch (Exception e)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + e.Message);
                return null;
            }


        }

        public ActionResult GridPageJson()
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                string UserId = ManageProvider.Provider.Current().UserName;
                sb.AppendFormat(@"select a.item1,a.item2,a.item3,a.item5,a.item10,a.item11,a.item19,a.item20,a.item21,a.item22,a.item23,a.item24,b.ITEM19 as it
 from [10.2.50.27].FlowProd.[dbo].[ART00511561352946026ITEM5] a left join [10.2.50.27].FlowProd.[dbo].[ART00511561352946026_Ins] b on a.InsID=b.InsID
 where item3=(select ShortName from (
select RealName, case when (select top 1 ShortName from Base_Department where DepartmentId=a.DepartmentId)!='&nbsp;' then (select top 1 ShortName from Base_Department where DepartmentId=a.DepartmentId) 
when (select top 1 CompanyId from Base_Department where DepartmentId=a.DepartmentId)!='' then (select ShortName from Base_Department where DepartmentId=(select top 1 CompanyId from Base_Department where DepartmentId=a.DepartmentId)) else '' end  as ShortName from Base_User a
left join Base_Department b on a.DepartmentId=b.DepartmentId where a.State!='已离职'  ) c  where RealName='{0}')", UserId); ;
                DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
                return Content(dt.ToJson());

            }
            catch (Exception e)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + e.Message);
                return null;
            }


        }
        public ActionResult DBCZIndex()
        {
            return View();
        }
        public ActionResult BMTXIndex()
        {
            return View();
        }

    }
}