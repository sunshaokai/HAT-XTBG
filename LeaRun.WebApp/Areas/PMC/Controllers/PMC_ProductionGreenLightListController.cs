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
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.PMC.Controllers
{
    /// <summary>
    /// PMC_ProductionGreenLightList[新生产绿灯]控制器
    /// </summary>
    public class PMC_ProductionGreenLightListController : PublicController<PMC_ProductionGreenLightList>
    {
        PMC_ProductionGreenLightListBll bll = new PMC_ProductionGreenLightListBll();
        [ManagerPermission(PermissionMode.Ignore)]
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

        /// <summary>
        /// 表单视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult FormMFG()
        {
            return View();
        }
        /// <summary>
        /// 表单视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult FormME()
        {
            return View();
        }
        /// <summary>
        /// 表单视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult FormQA()
        {
            return View();
        }
        /// <summary>
        /// 表单视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult FormDE()
        {
            return View();
        }
        public ActionResult DataBind(string keywords)
        {
             if (keywords=="")
            {
                return Content(new JsonMessage { Success = true, Code = "1", Message = "请输入加工号！" }.ToString());
            }
           
            int num = 0;
            string name = "";
            StringBuilder sb = new StringBuilder();
            

            sb.AppendFormat(@"	 		 select SaleJob,a.ItemNum,a.op ,Descr,a.WorkOrd from [10.2.50.27].QADProd.[dbo].[WorkOrdRouting] a
		 INNER JOIN [10.2.50.27].QADProd.[dbo].[WorkOrdMaster] b  ON a.WorkOrd=b.WorkOrd AND a.Domain=b.Domain WHERE 1=1  AND a.WorkOrd = '{0}'", keywords);
            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
            StringBuilder sbb = new StringBuilder();
            sbb.AppendFormat(@"select * from PMC_ProductionGreenLightList where SaleNum='{0}'", keywords);
            DataTable rows = DataFactory.Database().FindTableBySql(sbb.ToString());
            string Nale = "";
            if (rows.Rows.Count>0)
            {
                 Nale = rows.Rows[0]["SaleNum"].ToString();
            }
            
            if (dt.Rows.Count==0)
            {
                return Content(new JsonMessage { Success = true, Code = "1", Message = "加工号不存在！" }.ToString());
            }
            if (Nale!=dt.Rows[0]["WorkOrd"].ToString())
            {

            
            DateTime time = DateTime.Now;
           
            if (dt.Rows.Count>0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    StringBuilder ssb = new StringBuilder();
                    if (Convert.ToInt32( dt.Rows[i]["op"].ToString())<10)
                    {
                        name= "0"+dt.Rows[i]["op"].ToString() ;
                    }
                    else
                    {
                        name= dt.Rows[i]["op"].ToString();
                    }
                    num = num + 1;
                    ssb.AppendFormat(@"	 insert into PMC_ProductionGreenLightList(id,salesord,itemnum,process,processdesc,createdate,SaleNum,staff,materials,equipment,tooling,fixture,sop,pfmea,gng,environment,safety,drawing,procedures)  values(newid(),'{0}','{1}','{2}','{3}','{4}','{5}',0,0,0,0,0,0,0,0,0,0,0,0)", dt.Rows[i]["SaleJob"].ToString(), dt.Rows[i]["ItemNum"].ToString(),"OP"+ name, dt.Rows[i]["Descr"].ToString(), time,dt.Rows[i]["workord"].ToString());
                   DataFactory.Database().ExecuteBySql(ssb);
                }
                return Content(new JsonMessage { Success = true, Code = "1", Message = "同步成功" + num + "条数据!" }.ToString());
                }
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = "同步数据以存在！" }.ToString());

        }
        public ActionResult Deletesu(string list) {
          
            try
            {
                var Message = "删除失败。";
                int IsOk = 0;
                //直接删除
                if (!string.IsNullOrEmpty(list))
                {
                    string[] array = list.Split(',');
                    StringBuilder sql = new StringBuilder();
                    for (int i = 0; i < array.Length; i++)
                    {
                        sql.AppendFormat("Delete from PMC_ProductionGreenLightList where id='{0}'", array[i]);
                        DataFactory.Database().FindTableBySql(sql.ToString());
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