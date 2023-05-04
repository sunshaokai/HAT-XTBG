using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using Microsoft.Exchange.WebServices.Data;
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

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// QG_GZGL[QG_GZGL]控制器
    /// </summary>
    public class QG_GZGLController : PublicController<QG_GZGL>
    {
        QG_GZGLBll bll = new QG_GZGLBll();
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
        public ActionResult GridPageListJsonHistory(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetPageListHistory(keywords, ref jqgridparam);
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
        public ActionResult GridPageListJsonRequest(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetPageListRequest(keywords, ref jqgridparam);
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
        public ActionResult IndexLY()
        {
            return View();
        }
        public ActionResult IndexHistory()
        {
            return View();
        }
        public void SaveRowData(QG_GZGLModel Data)//保存
        {
            if (string.IsNullOrEmpty(Data.id))
            {
                return;
            }
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            OA_LYWZ entity = new OA_LYWZ();
            entity.Create();
            entity.ApplicationDate = DateTime.Now;
            entity.ApplicationName = Data.username;
            entity.applicationId = Data.userid;
            entity.NeedSection = Data.departmentname;
            database.Insert(entity, isOpenTrans);
            //衣
            OA_LYWZSon wla = new OA_LYWZSon();
            wla.Create();
            wla.mainid = entity.id;
            wla.ItemId = "24f0b769-34dd-4d37-9ebd-59308a542313";
            wla.ItemName = "衣";
            wla.spell = "y";
            wla.Description = "工装";
            wla.BudgetTypes = "行政用品";
            wla.Number = Data.wlaly;
            wla.Unit = "件";
            wla.price = 0;
            database.Insert(wla, isOpenTrans);
            //裤
            OA_LYWZSon wlb = new OA_LYWZSon();
            wlb.Create();
            wlb.mainid = entity.id;
            wlb.ItemId = "50d28c97-6b39-4c67-9a39-7197652c07ef";
            wlb.ItemName = "裤";
            wlb.spell = "k";
            wlb.Description = "工装";
            wlb.BudgetTypes = "行政用品";
            wlb.Number = Data.wlbly;
            wlb.Unit = "件";
            wlb.price = 0;
            database.Insert(wlb, isOpenTrans);
            //夏裤
            OA_LYWZSon wlc = new OA_LYWZSon();
            wlc.Create();
            wlc.mainid = entity.id;
            wlc.ItemId = "2e22d6b2-c423-41a7-8775-4d3650f541de";
            wlc.ItemName = "夏裤";
            wlc.spell = "xk";
            wlc.Description = "工装";
            wlc.BudgetTypes = "行政用品";
            wlc.Number = Data.wlcly;
            wlc.Unit = "件";
            wlc.price = 0;
            database.Insert(wlc, isOpenTrans);
            //长袖
            OA_LYWZSon wld = new OA_LYWZSon();
            wld.Create();
            wld.mainid = entity.id;
            wld.ItemId = "49fe05af-4c14-4939-a644-266396c7203c";
            wld.ItemName = "长袖";
            wld.spell = "cx";
            wld.Description = "工装";
            wld.BudgetTypes = "行政用品";
            wld.Number = Data.wldly;
            wld.Unit = "件";
            wld.price = 0;
            database.Insert(wld, isOpenTrans);
            //短袖
            OA_LYWZSon wle = new OA_LYWZSon();
            wle.Create();
            wle.mainid = entity.id;
            wle.ItemId = "5ee0e00f-db4f-40c9-98d6-f6770aa583b5";
            wle.ItemName = "短袖";
            wle.spell = "dx";
            wle.Description = "工装";
            wle.BudgetTypes = "行政用品";
            wle.Number = Data.wlely;
            wle.Unit = "件";
            wle.price = 0;
            database.Insert(wle, isOpenTrans);

            database.Commit();
        }

        /// <summary>
        /// 发送工装领用情况统计报表
        /// </summary>
        /// <param name="id"></param>
        public void SendGZData()
        {
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            Dictionary<int[], string> stringDic = new Dictionary<int[], string>();
            DataTable dt = DataFactory.Database().FindTableBySql(@"select code,username,departmentname, companyname, wlax=cast((wla-ylwla) as int),wlbx=cast((wlb-ylwlb) as int),wlcx=cast((wlc-ylwlc) as int),wldx=cast((wld-ylwld) as int),wlex=cast((wle-ylwle) as int),CreateDate
from (
select a.*,b.code as code,b.departmentname,  companyname=(select top 1 FullName from Base_Company where CompanyId=b.companyid),
ylwla=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='24f0b769-34dd-4d37-9ebd-59308a542313' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
), 
ylwlb=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='50d28c97-6b39-4c67-9a39-7197652c07ef' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
),
ylwlc=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='2e22d6b2-c423-41a7-8775-4d3650f541de' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
),
ylwld=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='49fe05af-4c14-4939-a644-266396c7203c' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
),
ylwle=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='5ee0e00f-db4f-40c9-98d6-f6770aa583b5' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
)
from QG_GZGL a 
left join Base_User b on a.userid=b.userid where a.CreateDate >='2023-04-23'
union all
select a.*,b.code as code,b.departmentname,  companyname=(select top 1 FullName from Base_Company where CompanyId=b.companyid),
ylwla=wla, 
ylwlb=wlb,
ylwlc=wlc,
ylwld=wld,
ylwle=wle
from QG_GZGL a 
left join Base_User b on a.userid=b.userid where a.CreateDate <'2023-04-23'

) p where wla>ylwla or wlb>ylwlb or wlc>ylwlc or wld>ylwld or wle>ylwle ");
            stringDic.Add(new int[] { 0, 0 }, DateTime.Now.ToString("yyyy年MM月份 工装统计报表"));
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                stringDic.Add(new int[] { i + 2, 0 }, dt.Rows[i]["code"].ToString());
                stringDic.Add(new int[] { i + 2, 1 }, dt.Rows[i]["username"].ToString());
                stringDic.Add(new int[] { i + 2, 2 }, dt.Rows[i]["departmentname"].ToString());
                stringDic.Add(new int[] { i + 2, 3 }, dt.Rows[i]["companyname"].ToString());
                int wlax = Convert.ToInt32(dt.Rows[i]["wlax"].ToString());
                int wlbx = Convert.ToInt32(dt.Rows[i]["wlbx"].ToString());
                int wlcx = Convert.ToInt32(dt.Rows[i]["wlcx"].ToString());
                int wldx = Convert.ToInt32(dt.Rows[i]["wldx"].ToString());
                int wlex = Convert.ToInt32(dt.Rows[i]["wlex"].ToString());
                #region 差
                if (wlax > 0)
                {
                    stringDic.Add(new int[] { i + 2, 4 }, "差" + wlax.ToString() + "件");
                }
                if (wlbx > 0)
                {
                    stringDic.Add(new int[] { i + 2, 5 }, "差" + wlbx.ToString() + "件");
                }
                if (wlcx > 0)
                {
                    stringDic.Add(new int[] { i + 2, 6 }, "差" + wlcx.ToString() + "件");
                }
                if (wldx > 0)
                {
                    stringDic.Add(new int[] { i + 2, 7 }, "差" + wldx.ToString() + "件");
                }
                if (wlex > 0)
                {
                    stringDic.Add(new int[] { i + 2, 8 }, "差" + wlex.ToString() + "件");
                }
                #endregion
                #region 等
                if (wlax == 0)
                {
                    stringDic.Add(new int[] { i + 2, 4 }, "已领完");
                }
                if (wlbx == 0)
                {
                    stringDic.Add(new int[] { i + 2, 5 }, "已领完");
                }
                if (wlcx == 0)
                {
                    stringDic.Add(new int[] { i + 2, 6 }, "已领完");
                }
                if (wldx == 0)
                {
                    stringDic.Add(new int[] { i + 2, 7 }, "已领完");
                }
                if (wlex == 0)
                {
                    stringDic.Add(new int[] { i + 2, 8 }, "已领完");
                }
                #endregion
                #region 小
                if (wlax < 0)
                {
                    stringDic.Add(new int[] { i + 2, 4 }, "多领" + Math.Abs(wlax).ToString() + "件");
                }
                if (wlbx < 0)
                {
                    stringDic.Add(new int[] { i + 2, 5 }, "多领" + Math.Abs(wlbx).ToString() + "件");
                }
                if (wlcx < 0)
                {
                    stringDic.Add(new int[] { i + 2, 6 }, "多领" + Math.Abs(wlcx).ToString() + "件");
                }
                if (wldx < 0)
                {
                    stringDic.Add(new int[] { i + 2, 7 }, "多领" + Math.Abs(wldx).ToString() + "件");
                }
                if (wlex < 0)
                {
                    stringDic.Add(new int[] { i + 2, 8 }, "多领" + Math.Abs(wlex).ToString() + "件");
                }
                #endregion
                DateTime createDate = Convert.ToDateTime(dt.Rows[i]["CreateDate"].ToString());
                TimeSpan ts = DateTime.Now - createDate;
                if (ts.TotalDays / 365 < 2)
                {
                    stringDic.Add(new int[] { i + 2, 9 }, createDate.ToShortDateString() + "【未满2年，无需更换】");
                }
                else
                {
                    stringDic.Add(new int[] { i + 2, 9 }, createDate.ToShortDateString() + "【已超2年，可更换】");
                }
            }

            string SfileNewPath = ""; //文件拷贝的目标路径
            string Sname = "工装申领统计表" + DateTime.Now.ToString("yyyy年MM月") + ".xls";
            downFileNewPath = @"~\Resource\Document\QG\" + Sname;
            SfileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\QG\" + Sname;
            FileInfo Sfi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\QG\工装统计模板.xls");
            Sfi.CopyTo(SfileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(SfileNewPath, "sheet1", stringDic, null);
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, Sname);
            }
        }

        /// <summary>
        /// 发送工装领用情况统计报表
        /// </summary>
        /// <param name="id"></param>
        public void SendGZDataHistory()
        {
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            Dictionary<int[], string> stringDic = new Dictionary<int[], string>();
            DataTable dt = DataFactory.Database().FindTableBySql(@"select code,username,departmentname, companyname, wlax=cast((wla-ylwla) as int),wlbx=cast((wlb-ylwlb) as int),wlcx=cast((wlc-ylwlc) as int),wldx=cast((wld-ylwld) as int),wlex=cast((wle-ylwle) as int),CreateDate
from (
select a.*,b.code as code,b.departmentname,  companyname=(select top 1 FullName from Base_Company where CompanyId=b.companyid),
ylwla=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='24f0b769-34dd-4d37-9ebd-59308a542313' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
), 
ylwlb=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='50d28c97-6b39-4c67-9a39-7197652c07ef' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
),
ylwlc=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='2e22d6b2-c423-41a7-8775-4d3650f541de' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
),
ylwld=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='49fe05af-4c14-4939-a644-266396c7203c' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
),
ylwle=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='5ee0e00f-db4f-40c9-98d6-f6770aa583b5' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
)
from QG_GZGL a 
left join Base_User b on a.userid=b.userid where a.CreateDate >='2023-04-23'
union all
select a.*,b.code as code,b.departmentname,  companyname=(select top 1 FullName from Base_Company where CompanyId=b.companyid),
ylwla=wla, 
ylwlb=wlb,
ylwlc=wlc,
ylwld=wld,
ylwle=wle
from QG_GZGL a 
left join Base_User b on a.userid=b.userid where a.CreateDate <'2023-04-23'

) p where wla=ylwla and wlb=ylwlb and wlc=ylwlc and wld=ylwld and wle=ylwle");
            stringDic.Add(new int[] { 0, 0 }, DateTime.Now.ToString("yyyy年MM月份 工装统计报表"));
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                stringDic.Add(new int[] { i + 2, 0 }, dt.Rows[i]["code"].ToString());
                stringDic.Add(new int[] { i + 2, 1 }, dt.Rows[i]["username"].ToString());
                stringDic.Add(new int[] { i + 2, 2 }, dt.Rows[i]["departmentname"].ToString());
                stringDic.Add(new int[] { i + 2, 3 }, dt.Rows[i]["companyname"].ToString());
                int wlax = Convert.ToInt32(dt.Rows[i]["wlax"].ToString());
                int wlbx = Convert.ToInt32(dt.Rows[i]["wlbx"].ToString());
                int wlcx = Convert.ToInt32(dt.Rows[i]["wlcx"].ToString());
                int wldx = Convert.ToInt32(dt.Rows[i]["wldx"].ToString());
                int wlex = Convert.ToInt32(dt.Rows[i]["wlex"].ToString());
                #region 差
                if (wlax > 0)
                {
                    stringDic.Add(new int[] { i + 2, 4 }, "差" + wlax.ToString() + "件");
                }
                if (wlbx > 0)
                {
                    stringDic.Add(new int[] { i + 2, 5 }, "差" + wlbx.ToString() + "件");
                }
                if (wlcx > 0)
                {
                    stringDic.Add(new int[] { i + 2, 6 }, "差" + wlcx.ToString() + "件");
                }
                if (wldx > 0)
                {
                    stringDic.Add(new int[] { i + 2, 7 }, "差" + wldx.ToString() + "件");
                }
                if (wlex > 0)
                {
                    stringDic.Add(new int[] { i + 2, 8 }, "差" + wlex.ToString() + "件");
                }
                #endregion
                #region 等
                if (wlax == 0)
                {
                    stringDic.Add(new int[] { i + 2, 4 }, "已领完");
                }
                if (wlbx == 0)
                {
                    stringDic.Add(new int[] { i + 2, 5 }, "已领完");
                }
                if (wlcx == 0)
                {
                    stringDic.Add(new int[] { i + 2, 6 }, "已领完");
                }
                if (wldx == 0)
                {
                    stringDic.Add(new int[] { i + 2, 7 }, "已领完");
                }
                if (wlex == 0)
                {
                    stringDic.Add(new int[] { i + 2, 8 }, "已领完");
                }
                #endregion
                #region 小
                if (wlax < 0)
                {
                    stringDic.Add(new int[] { i + 2, 4 }, "多领" + Math.Abs(wlax).ToString() + "件");
                }
                if (wlbx < 0)
                {
                    stringDic.Add(new int[] { i + 2, 5 }, "多领" + Math.Abs(wlbx).ToString() + "件");
                }
                if (wlcx < 0)
                {
                    stringDic.Add(new int[] { i + 2, 6 }, "多领" + Math.Abs(wlcx).ToString() + "件");
                }
                if (wldx < 0)
                {
                    stringDic.Add(new int[] { i + 2, 7 }, "多领" + Math.Abs(wldx).ToString() + "件");
                }
                if (wlex < 0)
                {
                    stringDic.Add(new int[] { i + 2, 8 }, "多领" + Math.Abs(wlex).ToString() + "件");
                }
                #endregion
                DateTime createDate = Convert.ToDateTime(dt.Rows[i]["CreateDate"].ToString());
                TimeSpan ts = DateTime.Now - createDate;
                if (ts.TotalDays / 365 < 2)
                {
                    stringDic.Add(new int[] { i + 2, 9 }, createDate.ToShortDateString() + "【未满2年，无需更换】");
                }
                else
                {
                    stringDic.Add(new int[] { i + 2, 9 }, createDate.ToShortDateString() + "【已超2年，可更换】");
                }
            }

            string SfileNewPath = ""; //文件拷贝的目标路径
            string Sname = "工装申领统计表" + DateTime.Now.ToString("yyyy年MM月") + ".xls";
            downFileNewPath = @"~\Resource\Document\QG\" + Sname;
            SfileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\QG\" + Sname;
            FileInfo Sfi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\QG\工装统计模板.xls");
            Sfi.CopyTo(SfileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(SfileNewPath, "sheet1", stringDic, null);
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, Sname);
            }
        }
    }
}