using System;
using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Data;
using System.Diagnostics;
using System.Web.Mvc;
using System.Collections.Generic;
using LeaRun.DataAccess;
using System.Data.Common;
using System.Text;
using LeaRun.WebApp.Areas.CommonModule.Controllers;
using System.Threading;
using LeaRun.Utilities.Base.Model;
using Microsoft.Exchange.WebServices.Data;
using static NPOI.HSSF.Util.HSSFColor;
using System.Net.Http;
using static Aspose.Pdf.Operator;

namespace LeaRun.WebApp.Areas.EM.Controllers
{
    /// <summary>
    /// EM_Equipment[消防巡检-设备表]控制器
    /// </summary>
    public class EM_EquipmentController : PublicController<EM_Equipment>
    {
        EM_EquipmentBll tEM_EquipmentBll = new EM_EquipmentBll();
        public ActionResult GridPageListJson(string keywords, string StartTime, string EndTime, string xjdid, string floorid, string xjdsb, string xjdname, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = tEM_EquipmentBll.GetPageList(keywords, StartTime, EndTime, xjdid, floorid, xjdsb, xjdname, ref jqgridparam);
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

        public ActionResult GridPageListJsonAlarm(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = tEM_EquipmentBll.GetPageList(keywords, ref jqgridparam);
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
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult SetFormNew(string KeyValue)
        {
            EM_Equipment entity = DataFactory.Database().FindEntity<EM_Equipment>(KeyValue);
            if (entity == null)
            {
                return Content("");
            }

            Gis_build school = DataFactory.Database().FindEntityByWhere<Gis_build>("  and id='" + entity.schoolid + "'");
            Gis_build building = DataFactory.Database().FindEntityByWhere<Gis_build>("  and id='" + entity.buildingid + "'");
            Gis_build floor = DataFactory.Database().FindEntityByWhere<Gis_build>("  and id='" + entity.floorid + "'");
            Base_SXZD sblx = DataFactory.Database().FindEntityByWhere<Base_SXZD>("  and id='" + entity.equipmenttypeid + "'");
            Base_SXZD sbdl = DataFactory.Database().FindEntityByWhere<Base_SXZD>("  and id='" + entity.equipmentcategories + "'");
            Base_SXZD sbxl = DataFactory.Database().FindEntityByWhere<Base_SXZD>("  and id='" + entity.equipmentcategory + "'");
            EM_InspectionPoint xjdxx = DataFactory.Database().FindEntityByWhere<EM_InspectionPoint>("  and id='" + entity.inspectionpointid + "'");
            string strJson = entity.ToJson();

            strJson = strJson.Insert(1, "\"schoolname\":\"" + school.buildname + "\",");
            strJson = strJson.Insert(1, "\"buildingname\":\"" + building.buildname + "\",");
            strJson = strJson.Insert(1, "\"floorname\":\"" + floor.buildname + "\",");
            strJson = strJson.Insert(1, "\"sblxname\":\"" + sblx.name + "\",");
            strJson = strJson.Insert(1, "\"sbdlname\":\"" + sbdl.name + "\",");
            strJson = strJson.Insert(1, "\"sbxlname\":\"" + sbxl.name + "\",");
            strJson = strJson.Insert(1, "\"inspectionpoinname\":\"" + xjdxx.inspectionpointname + "\",");


            return Content(strJson);
        }

        public ActionResult IndexAlarm()
        {
            return View();
        }
        public ActionResult CreateQrCode()
        {
            return View();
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
        public virtual ActionResult SubmitFormNew(string equipmentx, string equipmenty, string inspectionpointid, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    EM_Equipment Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    if (!string.IsNullOrEmpty(equipmentx))
                    {
                        Oldentity.equipmentx = equipmentx;
                    }
                    if (!string.IsNullOrEmpty(equipmenty))
                    {
                        Oldentity.equipmenty = equipmenty;
                    }
                    if (!string.IsNullOrEmpty(inspectionpointid))
                    {
                        Oldentity.inspectionpointid = inspectionpointid;
                    }

                    Oldentity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(Oldentity);
                    this.WriteLog(IsOk, Oldentity, Oldentity, KeyValue, Message);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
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
        public virtual ActionResult SubmitFormBL(List<EM_EquipmentSon> sub, string KeyValue)
        {
            try
            {
                IDatabase database = DataFactory.Database();
                DbTransaction isOpenTrans = database.BeginTrans();
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    database.Delete("EM_EquipmentSon", "mainid", KeyValue, isOpenTrans);
                }
                if (sub != null)
                {
                    foreach (EM_EquipmentSon sg in sub)
                    {
                        sg.id = CommonHelper.GetGuid;
                        sg.mainid = KeyValue;
                    }
                    database.Insert<EM_EquipmentSon>(sub, isOpenTrans);
                }
                database.Commit();
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult FormNew()
        {
            return View();
        }
        public ActionResult SetSubForm(string KeyValue)
        {
            List<EM_EquipmentSon> entity = DataFactory.Database().FindListBySql<EM_EquipmentSon>(string.Format("select * from EM_EquipmentSon where mainid='{0}'", KeyValue));
            return Content(entity.ToJson());
        }
        /// <summary>
        /// 复制设备表和设备变量表
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public virtual ActionResult CopyData(string KeyValue)
        {
            try
            {
                IDatabase database = DataFactory.Database();
                DbTransaction isOpenTrans = database.BeginTrans();
                int IsOk = 0;
                string Message = "复制成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    EM_Equipment oldEntity = repositoryfactory.Repository().FindEntity(KeyValue);
                    List<EM_EquipmentSon> oldSonEntity = database.FindListBySql<EM_EquipmentSon>("select * from EM_EquipmentSon where mainid='"+KeyValue+"'");
                    oldEntity.id = CommonHelper.GetGuid;
                    oldEntity.equipmentbrand = oldEntity.equipmentbrand + "-复制";
                    oldEntity.equipmentname = oldEntity.equipmentname + "-复制";
                    foreach (EM_EquipmentSon sg in oldSonEntity)
                    {
                        sg.id = CommonHelper.GetGuid;
                        sg.mainid = oldEntity.id;
                    }

                    IsOk = database.Insert<EM_Equipment>(oldEntity, isOpenTrans);
                    IsOk = database.Insert<EM_EquipmentSon>(oldSonEntity, isOpenTrans);
                }
               
                database.Commit();
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult NYJCView()
        {
            GetYzdxlData();
            return View();
        }
        public void GetYzdxlData() {
            string sql = string.Format(@"select top 1 zxygzzdxl from devData a where sbbh='{0}' order by rq desc", "db151");
            DataTable ListData = DataFactory.Database().FindTableBySql(sql);

            string bl = string.Format(@"select top 1 equipmentspecifications from EM_Equipment where equipmentbrand='{0}'", "db151");
            DataTable blData = DataFactory.Database().FindTableBySql(bl);
            if (DataHelper.IsExistRows(ListData))
            {
                string zdxl = ListData.Rows[0][0].ToString();
                //v:0.0011,t:23-04-01-02-07
                ViewBag.Yzdxl = Convert.ToInt32(Convert.ToDecimal(zdxl.Split(',')[0].Split(':')[1]) * Convert.ToDecimal(blData.Rows[0][0].ToString()));
                string sj = zdxl.Split(',')[1].Split(':')[1];
                ViewBag.fssj = "20"+ sj.Split('-')[0]+"年" + sj.Split('-')[1]+"月" + sj.Split('-')[2]+"日 " + sj.Split('-')[3]+":" + sj.Split('-')[4];
            } 
            ViewBag.EquipmentCount = DataFactory.Database().FindCount<EM_Equipment>();
            GetDlInfo();
        }
        /// <summary>
        /// 将所有电表每天8点之前最后一条数据存储到SQLServer数据库中
        /// </summary>
        /// <param name="id"></param>
        public void GetDlInfo()
        {
            string json = RequestHelper.HttpPost("http://192.168.10.11:5001/IotShartVue/GetAllLastData","");
            devDataList listEntity = json.ToJson<devDataList>();
            foreach (var dT in listEntity.rows)
            {
                if (dT.sbbh == "db151")
                {
                    decimal jrcb = GetZxygdnzByRQ(DateTime.Now.ToShortDateString());
                    decimal by1hcb = GetZxygdnzByRQ(DateTime.Now.Year+"-"+DateTime.Now.Month+"-01");
                    decimal bn1hcb = GetZxygdnzByRQ(DateTime.Now.Year+"-01-01");
                    string bl = string.Format(@"select top 1 equipmentspecifications from EM_Equipment where equipmentbrand='{0}'", "db151");
                    DataTable blData = DataFactory.Database().FindTableBySql(bl);
                    ViewBag.DayDl = Convert.ToInt32((Convert.ToDecimal(dT.zxygdnz) - jrcb) * Convert.ToDecimal(blData.Rows[0][0].ToString()));
                    ViewBag.MonthDl = Convert.ToInt32((Convert.ToDecimal(dT.zxygdnz) - by1hcb) * Convert.ToDecimal(blData.Rows[0][0].ToString()));
                    ViewBag.YearDl = Convert.ToInt32((Convert.ToDecimal(dT.zxygdnz) - bn1hcb) * Convert.ToDecimal(blData.Rows[0][0].ToString()));
                    ViewBag.byGlys = GetGlysAvgByRQ(DateTime.Now.Year, DateTime.Now.Month);
                    ViewBag.syGlys = GetGlysAvgByRQ(DateTime.Now.AddMonths(-1).Year, DateTime.Now.AddMonths(-1).Month);
                }
            }
        }
        public decimal GetZxygdnzByRQ(string rq) {
            string sql = string.Format(@"select top 1 * from devData a where sbbh='{0}' and rq='{1}' order by rq desc", "db151",rq);
            DataTable ListData = DataFactory.Database().FindTableBySql(sql);
            if (DataHelper.IsExistRows(ListData))
            {
                return Convert.ToDecimal(ListData.Rows[0]["zxygdnz"]);
            }
            else
            {
                return 0;
            }
        }
        public decimal GetGlysAvgByRQ(int year, int month)
        {
            string sql = string.Format(@"select isnull(sum(glys)/count(glys),0) as avgglys from devGlys  where sbbh='{0}'  and year(rq)={1} and month(rq)={2}", "db151", year, month);
            DataTable ListData = DataFactory.Database().FindTableBySql(sql);
            if (DataHelper.IsExistRows(ListData))
            {
                return Convert.ToDecimal(ListData.Rows[0]["avgglys"]);
            }
            else
            {
                return 0;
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
        public virtual ActionResult SubmitFormForXJD(string sbid, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(sbid))
                {
                    string[] sb = sbid.Split(',');
                    for (int i = 0; i < sb.Length; i++)
                    {
                        EM_Equipment Oldentity = repositoryfactory.Repository().FindEntity(sb[i].ToString());//获取没更新之前实体对象

                        Oldentity.inspectionpointid = KeyValue;

                        Oldentity.Modify(sb[i].ToString());
                        IsOk = repositoryfactory.Repository().Update(Oldentity);
                    }
                }


                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult MobileSysForm()
        { 
            return View();
        }

        List<MyChartModel> array = new List<MyChartModel>();
        [ManagerPermission(PermissionMode.Ignore)]
        public ActionResult main()
        {
            WaitHandle[] waitHandles = new WaitHandle[]
            {
             new AutoResetEvent(false),
             new AutoResetEvent(false),
             new AutoResetEvent(false)
            };
            ThreadPool.QueueUserWorkItem(new WaitCallback(GetYgView), waitHandles[0]);
            ThreadPool.QueueUserWorkItem(new WaitCallback(GetFPGView), waitHandles[1]);
            ThreadPool.QueueUserWorkItem(new WaitCallback(GetRFHView), waitHandles[2]);
            //ThreadPool.QueueUserWorkItem(new WaitCallback(GetWGFPGView), waitHandles[3]);
            WaitHandle.WaitAll(waitHandles);
            return Content(array.ToJson());
        }
        public void GetYgView(Object state)
        {
            AutoResetEvent are = (AutoResetEvent)state;
            MyChartModel model = new MyChartModel();
            model.name = "本月用电量柱状图";
            model.charts = GetJsJeViewone("zxygdnz");
            array.Add(model);
            are.Set();
        }
        public void GetRFHView(Object state)
        {
            AutoResetEvent are = (AutoResetEvent)state;
            MyChartModel model = new MyChartModel();
            model.name = "日负荷曲线";
            model.charts = GetRFHData("db151");
            array.Add(model);
            are.Set();
        }
        public List<EChartModel> GetJsJeViewone(string zd)
        {
            string year = DateTime.Now.Year.ToString();
            string month = DateTime.Now.Month.ToString();
            string syear = DateTime.Now.AddMonths(-1).Year.ToString();
            string smonth = DateTime.Now.AddMonths(-1).Month.ToString();
            string ssyear = DateTime.Now.AddMonths(-2).Year.ToString();
            string ssmonth = DateTime.Now.AddMonths(-2).Month.ToString();
            string sql = string.Format(@"declare  @tt table
                (
	                [group] varchar(50),
	                type varchar(50),
	                name varchar(50),
	                value float
                )
                declare @i int
                set @i = 1
                while @i <= 31
                begin
                insert into @tt
                select '上上月' as [group], 'bar' as [type],@i as [name], {6}*(select top 1 equipmentspecifications from EM_Equipment where equipmentbrand=a.sbbh) as value from devData a where year(rq)={4} and month(rq)={5} and day(rq)=@i and sbbh='db151'
                union
                select '上月' as [group], 'bar' as [type],@i as [name], {6}*(select top 1 equipmentspecifications from EM_Equipment where equipmentbrand=a.sbbh) as value from devData a where year(rq)={2} and month(rq)={3} and day(rq)=@i and sbbh='db151'
                union
                select '本月' as [group], 'bar' as [type],@i as [name], {6}*(select top 1 equipmentspecifications from EM_Equipment where equipmentbrand=a.sbbh) as value from devData a where year(rq)={0} and month(rq)={1} and day(rq)=@i and sbbh='db151' 
                set @i=@i+1
                end
                select * from @tt  order by [group]", year, month, syear, smonth, ssyear, ssmonth, zd);
            DataTable ListData = DataFactory.Database().FindTableBySql(sql);
            List<EChartModel> li = new List<EChartModel>();
            string[] fl = new string[3] { "上上月", "上月", "本月" };
            for (int k = 0; k < fl.Length; k++)
            {
                int lasyDay = 0;
                if (fl[k] == "上上月")
                {
                    lasyDay = DateTimeHelper.GetLastDate(Convert.ToDateTime(ssyear + "-" + ssmonth + "-01")).Day;
                }
                else if (fl[k] == "上月")
                {
                    lasyDay = DateTimeHelper.GetLastDate(Convert.ToDateTime(syear + "-" + smonth + "-01")).Day;
                }
                else if (fl[k] == "本月")
                {
                    lasyDay = DateTimeHelper.GetLastDate(Convert.ToDateTime(year + "-" + month + "-01")).Day;
                }
                for (int i = 1; i <= 31; i++)
                {
                    EChartModel ecm = new EChartModel();
                    DataRow[] dr = ListData.Select("group='" + fl[k] + "' and name='" + i.ToString() + "'");
                    if (dr.Length > 0)
                    {
                        ecm.value = Convert.ToDecimal(dr[0]["value"].ToString());
                    }
                    else
                    {
                        ecm.value = 0;
                    }
                    ecm.type = "bar";
                    ecm.group = fl[k];
                    ecm.name = i.ToString();

                    markPoint mp = new markPoint();
                    List<data> lid = new List<data>();
                    data d1 = new data();
                    d1.type = "max";
                    d1.name = "最大值";
                    lid.Add(d1);
                    data d2 = new data();
                    d2.type = "min";
                    d2.name = "最小值";
                    lid.Add(d2);
                    mp.data = lid;
                    ecm.markPoint = mp;

                    markLine ml = new markLine();
                    List<data> lil = new List<data>();
                    data l1 = new data();
                    l1.type = "average";
                    l1.name = "平均值";
                    lil.Add(l1);
                    ml.data = lil;
                    ecm.markLine = ml;

                    li.Add(ecm);

                    if (lasyDay == i)
                    {
                        break;
                    }
                }
            }
            for (int i = 0; i < li.Count; i++)
            {
                //最后一天是0，因为电量数据要等到第二天抄完表后减去今天抄表的数据才能获得
                if ((li[i].group == "本月" && li[i].name == DateTime.Now.Day.ToString()) || (i == li.Count - 1) || (li[i].group == "本月" && li[i].name == DateTime.Now.AddDays(-1).Day.ToString() && DateTime.Now <= Convert.ToDateTime(DateTime.Now.ToShortDateString()+" 08:06:00")))
                {
                    li[i].value = 0;
                }
                else
                {//每天的电量=第二天的抄表数据-第一天的抄表数据
                    li[i].value = li[i + 1].value - li[i].value;
                }
            }

            li.RemoveRange(0, DateTimeHelper.GetLastDate(Convert.ToDateTime(ssyear + "-" + ssmonth + "-01")).Day);
            return li;
        }

        public void GetFPGView(Object state)
        {
            AutoResetEvent are = (AutoResetEvent)state;
            MyChartModel model = new MyChartModel();
            model.name = "本月用电量峰平谷饼状图";
            model.charts = GetFPGData("zxygdnf", "zxygdnp", "zxygdng");
            array.Add(model);
            are.Set();
        }
        public void GetWGFPGView(Object state)
        {
            AutoResetEvent are = (AutoResetEvent)state;
            MyChartModel model = new MyChartModel();
            model.name = "本月无功电量峰平谷饼状图";
            model.charts = GetFPGData("fxygdnf", "fxygdnp", "fxygdng");
            array.Add(model);
            are.Set();
        }

        public List<EChartModel> GetFPGData(string f,string p,string g)
        {
            string sql = string.Format(@"select top 1 {0}*(select top 1 equipmentspecifications from EM_Equipment where equipmentbrand=a.sbbh) as {0},{1}*(select top 1 equipmentspecifications from EM_Equipment where equipmentbrand=a.sbbh) as {1},{2}*(select top 1 equipmentspecifications from EM_Equipment where equipmentbrand=a.sbbh) as {2} from devdata a order by rq desc", f,p,g);
            DataTable ListData = DataFactory.Database().FindTableBySql(sql);
            List<EChartModel> li = new List<EChartModel>();
            string[] fl = new string[4] { "峰", "平", "谷", "尖" };
            for (int k = 0; k < fl.Length; k++)
            {
                EChartModel ecm = new EChartModel();
                ecm.group = "Group";
                ecm.type = "Pie";
                ecm.name = fl[k];
                switch (ecm.name)
                {
                    case "峰":
                        ecm.otherA = "#fc8251";
                        ecm.value = Convert.ToDecimal(ListData.Rows[0][f]);
                        break;
                    case "平":
                        ecm.otherA = "#5470c6";
                        ecm.value = Convert.ToDecimal(ListData.Rows[0][p]);
                        break;
                    case "谷":
                        ecm.otherA = "#91cd77";
                        ecm.value = Convert.ToDecimal(ListData.Rows[0][g]);
                        break;
                    case "尖":
                        ecm.otherA = "#ef6567";
                        ecm.value = 0;
                        break;
                    default:
                        break;
                }
               
                li.Add(ecm);
            }
            return li;
        }

        #region 功率因数
        /// <summary>
        /// 功率因数
        /// </summary>
        /// <returns></returns>
        public ActionResult GlysIndex()
        {
            return View();
        }
        /// <summary>
        /// 【模块管理】返回树JONS
        /// </summary>否
        /// <returns></returns>
        public ActionResult TreeJson()
        {
            List<EM_Equipment> list = repositoryfactory.Repository().FindList();
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            TreeJsonEntity tree = new TreeJsonEntity();
            tree.id = "0";
            tree.text = "智能电表";
            tree.value = "智能电表";
            tree.isexpand = true;
            tree.complete = true;
            tree.hasChildren = true;
            tree.parentId = "-1";
            TreeList.Add(tree);
            foreach (EM_Equipment item in list)
            {
                TreeJsonEntity treeSon = new TreeJsonEntity();
                bool hasChildren = false;
                treeSon.id = item.id;
                treeSon.text = item.equipmentname;
                treeSon.value = item.equipmentbrand;
                treeSon.isexpand = false;
                treeSon.complete = true;
                treeSon.hasChildren = hasChildren;
                treeSon.parentId = "0";
                TreeList.Add(treeSon);
            }
            return Content(TreeList.TreeToJson());
        }
        public ActionResult GridJsonGlys(string sbbh, string year, string month, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = tEM_EquipmentBll.GetPageListGlys(sbbh, year, month, ref jqgridparam);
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
        public ActionResult GetGlysViewChart(string sbbh, int year, int month)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                string sql = string.Format(@"select  rq name,'line' as type,glys as value,[group]='功率因数' from devGlys where year(rq)={0} and month(rq)={1} and sbbh='{2}'", year,month,sbbh);
                DataTable ListData = DataFactory.Database().FindTableBySql(sql);
                List<EChartModel> li = new List<EChartModel>();
                string[] fl = new string[1] { "功率因数" };
                for (int k = 0; k < fl.Length; k++)
                {
                    for (int i = 1; i <= DateTimeHelper.GetDaysOfMonth(year, month); i++)
                    {
                        DataRow[] dr = ListData.Select("group='" + fl[k] + "' and name='" + Convert.ToDateTime(year+"-"+month+"-"+i).ToShortDateString() + "'");
                        EChartModel ecm = new EChartModel();
                        if (dr.Length > 0)
                        {
                            ecm.group = fl[k];
                            ecm.type = "line";
                            ecm.name = Convert.ToDateTime(year + "-" + month + "-" + i).ToShortDateString();
                            ecm.value = Convert.ToDecimal(dr[0]["value"].ToString());
                        }
                        else
                        {
                            ecm.group = fl[k];
                            ecm.type = "line";
                            ecm.name = Convert.ToDateTime(year + "-" + month + "-" + i).ToShortDateString();
                            ecm.value = 0;
                        }
                        li.Add(ecm);
                    }
                }
                return Content(li.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.StackTrace }.ToString());
            }
        }
        #endregion

        #region 日负荷曲线
        public List<EChartModel> GetRFHData(string sbbh)
        {
            try
            {
                EM_Equipment equipment = DataFactory.Database().FindEntityBySql<EM_Equipment>("select * from EM_Equipment where equipmentbrand='"+sbbh+"'");
                string param = "";
                List <EChartModel> li = new List<EChartModel>();
                string[] fl = new string[2] { "今日", "昨日" };
                for (int k = 0; k < fl.Length; k++)
                {
                    if (fl[k] == "今日")
                    {
                        param = string.Format(@"startTime={0}&endTime={1}&sbbh={2}", DateTime.Now.ToShortDateString().Replace("/", "-") + " 0:00:00", DateTime.Now.ToString().Replace("/","-"), sbbh);
                    }
                    else
                    {
                        param = string.Format(@"startTime={0}&endTime={1}&sbbh={2}", DateTime.Now.AddDays(-1).ToShortDateString().Replace("/", "-") + " 0:00:00", DateTime.Now.AddDays(-1).ToShortDateString().Replace("/", "-") + " 23:59:59", sbbh);
                    }

                    string json = RequestHelper.HttpPost("http://192.168.10.11:5001/IotShartVue/GetQFLastDataByFiveMinute?"+ param, "");
                    devDataList listEntity = json.ToJson<devDataList>();
                    foreach (var dT in listEntity.rowsLine)
                    {
                        EChartModel ecm = new EChartModel();
                        ecm.group = fl[k];
                        ecm.type = "line";
                        if (fl[k] == "昨日")
                        {
                            //将时间坐标轴更改成一个
                            ecm.name = Convert.ToDateTime(dT.endTime).AddDays(1).ToString();
                        }
                        else
                        {
                            ecm.name = dT.endTime;
                        }
                        ecm.value = Convert.ToDecimal(dT.nowValue == "NULL" ? "0" : dT.nowValue)* Convert.ToDecimal(equipment.equipmentspecifications);

                        markPoint mp = new markPoint();
                        List<data> lid = new List<data>();
                        data d1 = new data();
                        d1.type = "max";
                        d1.name = "最大负荷";
                        lid.Add(d1);
                        mp.data = lid;
                        ecm.markPoint = mp;
                        li.Add(ecm);
                    }
                   
                }
                return li;
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }
        #endregion
    }
}