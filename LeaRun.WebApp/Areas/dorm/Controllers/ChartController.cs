using System;
using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Data;
using System.Diagnostics;
using System.Web.Mvc;
using System.Collections.Generic;
using LeaRun.WebApp.Areas.FlowModule.Models;
using LeaRun.DataAccess;
using LeaRun.WebApp.Areas.CommonModule.Controllers;
using System.Collections;
using System.Data.Common;
using System.Reflection;
using System.Text;
using LeaRun.Utilities.Base.Model;
using System.Linq;
using System.Diagnostics.Contracts;

namespace LeaRun.WebApp.Areas.dorm.Controllers
{
    /// <summary>
    /// ChartController
    /// </summary>
    public class ChartController : PublicController<Base_User>
    {
        public ActionResult IndexZYDisplay()
        {
            return View();
        }
        public ActionResult IndexZYDisplayTotal()
        {
            return View();
        }
        public ActionResult FormZYDisplay() { return View();}
        public ActionResult GetViewChart(string type,string AttrA)
        {
            try
            {
                StringBuilder builder = new StringBuilder();
                if (type == "宿舍房间使用情况")
                {
                    builder.Clear();
                    builder.Append(@"select a.id,max(a.name) as name,'总房间数' as [group],count(c.id) as value from building a 
left join building_area d on a.building_area_id=d.id
right join floor b on a.id=b.building_id
right join room c on b.id=c.floor_id
where  d.id="+ AttrA + @"--1响水，2溧阳
group by a.id
union
select a.id,max(a.name) as name,'已使用房间数' as [group],count(c.id) as value from building a 
left join building_area d on a.building_area_id=d.id
right join floor b on a.id=b.building_id
right join room c on b.id=c.floor_id
where c.used>0 and d.id="+ AttrA + @"--1响水，2溧阳
group by a.id
union
select a.id,max(a.name) as name,'剩余空房间数' as [group],count(c.id) as value from building a 
left join building_area d on a.building_area_id=d.id
right join floor b on a.id=b.building_id
right join room c on b.id=c.floor_id
where c.used=0 and d.id="+ AttrA + @"--1响水，2溧阳
group by a.id");
                }
                else if (type == "宿舍床位使用情况")
                {
                    builder.Clear();
                    builder.Append(@"select a.id,max(a.name) as name,'总床位数' as [group],sum(c.capacity) as value from building a 
left join building_area d on a.building_area_id=d.id
right join floor b on a.id=b.building_id
right join room c on b.id=c.floor_id
where  d.id="+ AttrA + @"--1响水，2溧阳
group by a.id
union
select a.id,max(a.name) as name,'已使用床位数' as  [group],sum(c.used) as value from building a 
left join building_area d on a.building_area_id=d.id
right join floor b on a.id=b.building_id
right join room c on b.id=c.floor_id
 where d.id="+ AttrA + @"--1响水，2溧阳
group by a.id
union
select a.id,max(a.name) as name,'剩余空床位数' as  [group],sum(c.capacity-c.used) as value from building a 
left join building_area d on a.building_area_id=d.id
right join floor b on a.id=b.building_id
right join room c on b.id=c.floor_id
where  d.id="+ AttrA + @"--1响水，2溧阳
group by a.id");
                }
                else if (type == "各楼栋不同房型住宿情况")
                {
                    builder.Clear();
                    builder.Append(@"select a.id,max(a.name) as name,c.catalog as [group], ROUND(sum(cast(c.used as float))/sum(cast(c.capacity as float)),2)*100 as value from building a 
left join building_area d on a.building_area_id=d.id
right join floor b on a.id=b.building_id
right join room c on b.id=c.floor_id
where c.capacity<>0 and d.id="+ AttrA + @"--1响水，2溧阳

group by a.id,c.catalog
order by a.id");
                }
               

                DataTable ListData = DataFactory.Database("Dorm_SqlServer").FindTableBySql(builder.ToString());
                IEnumerable<IGrouping<string, DataRow>> resultGroup = ListData.Rows.Cast<DataRow>().GroupBy<DataRow, string>(dr => dr["group"].ToString());
                IEnumerable<IGrouping<string, DataRow>> resultName = ListData.Rows.Cast<DataRow>().GroupBy<DataRow, string>(dr => dr["name"].ToString());
                List<EChartModel> li = new List<EChartModel>();
                foreach (var itemGroup in resultGroup)
                {
                    foreach (var itemName in resultName)
                    {
                        DataRow[] rowTemp = ListData.Select("group='" + itemGroup.Key + "' and name='"+itemName.Key+"'");
                        EChartModel ecmTemp = new EChartModel();
                        ecmTemp.group = itemGroup.Key;
                        ecmTemp.type = "bar";
                        ecmTemp.name = itemName.Key;
                        if (rowTemp.Length == 0)
                        {
                            ecmTemp.value = 0;
                        }
                        else
                        {
                            ecmTemp.value = Convert.ToInt32(Convert.ToDecimal(rowTemp[0]["value"].ToString()));
                        }
                        if (itemGroup.Key.Contains("已使用"))
                        {
                            ecmTemp.otherB = "orange";
                        }
                        else if (itemGroup.Key.Contains("总"))
                        {
                            ecmTemp.otherB = "#90EE90";
                        }
                        else if (itemGroup.Key.Contains("剩"))
                        {
                            ecmTemp.otherB = "red";
                        }
                        else if (itemGroup.Key.Contains("套"))
                        {
                            ecmTemp.otherB = "#90EE90";
                        }
                        else if (itemGroup.Key.Contains("二"))
                        {
                            ecmTemp.otherB = "#66FFFF";
                        }
                        else if (itemGroup.Key.Contains("三"))
                        {
                            ecmTemp.otherB = "#FF7744";
                        }
                        else if (itemGroup.Key.Contains("四"))
                        {
                            ecmTemp.otherB = "#FF7744";
                        }
                        else if (itemGroup.Key.Contains("六"))
                        {
                            ecmTemp.otherB = "#FF7744";
                        }
                        else if (itemGroup.Key.Contains("七"))
                        {
                            ecmTemp.otherB = "#FF7744";
                        }
                        else if (itemGroup.Key.Contains("夫妻"))
                        {
                            ecmTemp.otherB = "#FF7744";
                        }
                        else if (itemGroup.Key.Contains("楼梯"))
                        {
                            ecmTemp.otherB = "#FF7744";
                        }
                        else if (itemGroup.Key.Contains("单"))
                        {
                            ecmTemp.otherB = "red";
                        }
                        li.Add(ecmTemp);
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

        public ActionResult GetViewChartPie(string type, string AttrA)
        {
            try
            {
                StringBuilder builder = new StringBuilder();
                if (type == "宿舍房间使用情况")
                {
                    builder.Clear();
                    builder.Append(@"select d.id,'已使用房间数' as  name,'已使用房间数' as [group],count(c.id) as value from building a 
left join building_area d on a.building_area_id=d.id
right join floor b on a.id=b.building_id
right join room c on b.id=c.floor_id
where (c.used>0 or c.catalog='功能房') and d.id=" + AttrA + @"--1响水，2溧阳
group by d.id
union
select d.id,'剩余空房间数' as name,'剩余空房间数' as [group],count(c.id) as value from building a 
left join building_area d on a.building_area_id=d.id
right join floor b on a.id=b.building_id
right join room c on b.id=c.floor_id
where c.used=0 and c.catalog<>'功能房' and d.id=" + AttrA + @"--1响水，2溧阳
group by d.id");
                }
                else if (type == "宿舍床位使用情况")
                {
                    builder.Clear();
                    builder.Append(@"
select d.id,'已使用床位数' as name,'已使用床位数' as  [group],sum(c.used) as value from building a 
left join building_area d on a.building_area_id=d.id
right join floor b on a.id=b.building_id
right join room c on b.id=c.floor_id
 where d.id=" + AttrA + @"--1响水，2溧阳
group by d.id
union
select d.id,'剩余空床位数' as name,'剩余空床位数' as  [group],sum(c.capacity-c.used) as value from building a 
left join building_area d on a.building_area_id=d.id
right join floor b on a.id=b.building_id
right join room c on b.id=c.floor_id
where  d.id=" + AttrA + @"--1响水，2溧阳
group by d.id");
                }

                DataTable ListData = DataFactory.Database("Dorm_SqlServer").FindTableBySql(builder.ToString());
             
                IEnumerable<IGrouping<string, DataRow>> resultName = ListData.Rows.Cast<DataRow>().GroupBy<DataRow, string>(dr => dr["name"].ToString());
                List<EChartModel> li = new List<EChartModel>();

                foreach (var itemName in resultName)
                {
                    DataRow[] rowTemp = ListData.Select("name='" + itemName.Key + "'");

                    //取出value
                    EChartModel ecmTemp = new EChartModel();
                    if (itemName.Key.Contains("已使用"))
                    {
                        ecmTemp.otherA = "orange";
                    }
                    else
                    {
                        ecmTemp.otherA = "#90EE90";
                    }
                   
                    ecmTemp.type = "pie";
                    ecmTemp.name = itemName.Key;
                    ecmTemp.value = Convert.ToInt32(Convert.ToDecimal(rowTemp[0]["value"].ToString()));
                    li.Add(ecmTemp);
                }
                return Content(li.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.StackTrace }.ToString());
            }
        }

        /// <summary>
        /// 获取区域信息
        /// </summary>
        /// <returns></returns>
        public ActionResult GetBuildingAreaList(string areaid)
        {
            try
            {
                DataFactory.Database("Dorm_SqlServer").ExecuteByProc("Pro_UpdateRoomUsed");
                DataFactory.Database("Dorm_SqlServer").ExecuteByProc("Pro_UpdateFloorCapacity");
                List<building_area> areaListData = DataFactory.Database("Dorm_SqlServer").FindListBySql<building_area>("select * from building_area where id=" + areaid);
                List<building_areaModel> areaListDataModel = AutoMapperHelper.MapToList<building_area, building_areaModel>(areaListData);

                List<building> ListData = DataFactory.Database("Dorm_SqlServer").FindListBySql<building>("select * from building where building_area_id=" + areaid);

                List<buildingModel> list = AutoMapperHelper.MapToList<building, buildingModel>(ListData);
                for (int i = 0; i < list.Count; i++)
                {
                    List<floor> li = DataFactory.Database("Dorm_SqlServer").FindListBySql<floor>("select * from floor where building_id=" + list[i].id);

                    List<floorModel> liModel = AutoMapperHelper.MapToList<floor, floorModel>(li);

                    for (int j = 0; j < liModel.Count; j++)
                    {
                        List<room> roomli = DataFactory.Database("Dorm_SqlServer").FindListBySql<room>("select * from room where floor_id=" + liModel[j].id);
                        liModel[j].roomList = roomli;
                        areaListDataModel[0].ysyfjs += roomli.Where(a => a.used > 0 || a.catalog=="功能房").Count();
                        areaListDataModel[0].zfjs += roomli.Count;
                        areaListDataModel[0].zcws += roomli.Sum(a => a.capacity);
                        areaListDataModel[0].ysycws += roomli.Sum(a => a.used);
                    }
                }
                areaListDataModel[0].syfjs = areaListDataModel[0].zfjs - areaListDataModel[0].ysyfjs;
                areaListDataModel[0].fjsyl = areaListDataModel[0].zfjs == 0 ? 0 : Math.Round((Convert.ToDecimal(areaListDataModel[0].ysyfjs) / Convert.ToDecimal(areaListDataModel[0].zfjs)), 4) * 100;
                areaListDataModel[0].sycws = areaListDataModel[0].zcws - areaListDataModel[0].ysycws;
                areaListDataModel[0].cwsyl = areaListDataModel[0].zcws == 0 ? 0 : Math.Round((Convert.ToDecimal(areaListDataModel[0].ysycws) / Convert.ToDecimal(areaListDataModel[0].zcws)), 4) * 100;
                var JsonData = new
                {
                    rows = areaListDataModel,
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
        /// 获取当日入离职人数
        /// </summary>
        /// <returns></returns>
        public ActionResult GetRLZrs()
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = DataFactory.Database("Dorm_SqlServer").FindTableBySql(string.Format(@"select (
select count(*) from employee_room where check_in_at='{0}') as rz,
(select count(*) from employee_room where handle_at>='{0} 0:00:00' AND handle_at<='{0} 23:59:59' 
) as lz", DateTime.Now.ToShortDateString())) ;
                var JsonData = new
                {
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
    }
}