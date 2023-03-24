
using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Redis;
using LeaRun.RedisCache;
using LeaRun.Repository;
using LeaRun.Utilities;
using LeaRun.Utilities.Base.Model;
using Newtonsoft.Json;
using ServiceStack.Redis.Support;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    public class TJRWController : Controller
    {
        //
        // GET: /OA/TJRW/

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult From()
        {
            return View();
        }
        public ActionResult GridPageListJson(JqGridParam jqgridparam)
        {
            try
            {
                string Userid = ManageProvider.Provider.Current().UserId;
                Stopwatch watch = CommonHelper.TimerStart();
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat(@"select * from OA_SWJB WHERE userid = '{0}' order by jssj desc", Userid+",");
                DataTable ListData = DataFactory.Database().FindTableBySql(sb.ToString());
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
        public ActionResult TJ(OA_SWJB entity,string kssj,string endsj)
        {
            string Message = "新增成功";
            string UserName = ManageProvider.Provider.Current().UserName;
            string Userid = ManageProvider.Provider.Current().UserId;
            StringBuilder sb = new StringBuilder();
            string treid = CommonHelper.GetGuid;
            sb.AppendFormat(@"insert into OA_SWJB (id,title,jbnr,userid,username,jssj,yqsj,jbrid,jbrname,state,Apn,xqruserid,xqrname,zjlszrrwsj,isemail,jjcd,wczl,JaReason,XiYan,RWJD,RWJDX) 
                              values ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}','{19}','{20}')",
                              treid, entity.title, entity.jbnr, Userid + ",", UserName + ",", entity.jssj, entity.yqsj,
                              "D992EA8C-3C37-4768-AAD0-6256B345697B", "孙少凯", "事务结束", null, "D992EA8C-3C37-4768-AAD0-6256B345697B", "孙少凯", null, 0, "最高级任务", null, null, null, null, null);
            int suntre = DataFactory.Database().FindCountBySql(sb.ToString());
            StringBuilder de = new StringBuilder();
            de.AppendFormat(@"insert into OA_SWFK (id,swid,swkssj,swfksj,swfknr,fkuserid,fkusername,state,isjxz,RWJD)
                                values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}')", CommonHelper.GetGuid, treid,Convert.ToDateTime(kssj), Convert.ToDateTime(endsj), entity.Apn, Userid, UserName,null,0,null);
            int sudert = DataFactory.Database().FindCountBySql(de.ToString());
            return Content(new JsonMessage { Success = true, Code = "1", Message = Message }.ToString());
        }
    }
}
