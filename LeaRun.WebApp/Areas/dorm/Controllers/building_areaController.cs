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
using System.ComponentModel.Design;
using System.Linq;
using ServiceStack;

namespace LeaRun.WebApp.Areas.dorm.Controllers
{
    /// <summary>
    /// building_area[区域表]控制器
    /// </summary>
    public class building_areaController : PublicController<building_area>
    {
        building_areaBll bll = new building_areaBll();
        buildingBll buildingbll = new buildingBll();
        floorBll floorbll = new floorBll();
        roomBll roombll = new roomBll();
        /// <summary>
        /// 获取区域信息
        /// </summary>
        /// <returns></returns>
        public ActionResult GetAreaList()
        {
            try
            {
                List<building_area> ListData = DataFactory.Database("Dorm_SqlServer").FindList<building_area>();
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

      
        /// <summary>
        /// 提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public ActionResult SubmitFormNew(building_area entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";

                entity.Create();
                IsOk = bll.Insert(entity);
                this.WriteLog(IsOk, entity, null, KeyValue, Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message}.ToString());
            }
            catch (Exception ex)
            {
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        /// <summary>
        /// 获取宿舍楼信息
        /// </summary>
        /// <returns></returns>
        public ActionResult GetbuildingList(string areaid)
        {
            try
            {
                DataFactory.Database("Dorm_SqlServer").ExecuteByProc("Pro_UpdateRoomUsed");
                DataFactory.Database("Dorm_SqlServer").ExecuteByProc("Pro_UpdateFloorCapacity");
                
                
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
                        //liModel[j].AllCapacity = roomli.Sum(a => a.capacity);
                        //liModel[j].AllUsed = roomli.Sum(a => a.used);
                        list[i].zfjs += roomli.Count;
                        list[i].zcws += roomli.Sum(a => a.capacity);
                        list[i].ysycws += roomli.Sum(a => a.used);
                    }
                    list[i].floorList = liModel;
                    list[i].rzl = list[i].zcws == 0 ? 0 : Math.Round((Convert.ToDecimal(list[i].ysycws) / Convert.ToDecimal(list[i].zcws)), 4) * 100;
                }
                var JsonData = new
                {
                    rows = list,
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
        /// 获取宿舍楼型号信息
        /// </summary>
        /// <returns></returns>
        public ActionResult GetCatalogList(string areaid)
        {
            try
            {
                List<building> ListData = DataFactory.Database("Dorm_SqlServer").FindListBySql<building>("select * from building where building_area_id=" + areaid);
                List<Base_DataDictionaryDetail> base_dataList = DataFactory.Database().FindListBySql<Base_DataDictionaryDetail>(@"select b.* from Base_DataDictionary a left join 
Base_DataDictionaryDetail b on a.datadictionaryid=b.datadictionaryid
where a.code='房间类型' and b.code<>'功能房'");
                List<buildingModel> list = AutoMapperHelper.MapToList<building, buildingModel>(ListData);
                for (int k = 0; k < base_dataList.Count; k++)
                {
                    int zcwsK = 0;
                    int ysycwsK = 0;
                    decimal rzlK = 0;
                    for (int i = 0; i < list.Count; i++)
                    {
                        List<floor> li = DataFactory.Database("Dorm_SqlServer").FindListBySql<floor>("select * from floor where building_id=" + list[i].id);

                        List<floorModel> liModel = AutoMapperHelper.MapToList<floor, floorModel>(li);

                        for (int j = 0; j < liModel.Count; j++)
                        {
                            List<room> roomli = DataFactory.Database("Dorm_SqlServer").FindListBySql<room>("select * from room where floor_id=" + liModel[j].id +" and catalog='"+ base_dataList[k].Code + "'");
                            liModel[j].roomList = roomli;
                            //liModel[j].AllCapacity = roomli.Sum(a => a.capacity);
                            //liModel[j].AllUsed = roomli.Sum(a => a.used);
                            list[i].zfjs += roomli.Count;
                            zcwsK += roomli.Sum(a => a.capacity);
                            list[i].zcws += roomli.Sum(a => a.capacity);
                            list[i].ysycws += roomli.Sum(a => a.used);
                            ysycwsK += roomli.Sum(a => a.used);
                        }
                        list[i].floorList = liModel;
                        list[i].rzl = list[i].zcws == 0 ? 0 : Math.Round((Convert.ToDecimal(list[i].ysycws) / Convert.ToDecimal(list[i].zcws)), 4) * 100;
                    }
                    rzlK = zcwsK == 0 ? 0 : Math.Round((Convert.ToDecimal(ysycwsK) / Convert.ToDecimal(zcwsK)), 4) * 100;
                    base_dataList[k].FullName = rzlK.ToString();
                }
               
                var JsonData = new
                {
                    rows = base_dataList,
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
        /// 获取年龄分布信息
        /// </summary>
        /// <returns></returns>
        public ActionResult GetEmpAgeList(string areaid)
        {
            try
            {
                List<TempData> ListData = DataFactory.Database("Dorm_SqlServer").FindListBySql<TempData>(@"
select a.name, (YEAR(getdate())- SUBSTRING(a.IdentityCardNumber,7,4)) age into EmpAgeTemp from employee_room a
left join DLManage.dbo.base_user b on a.employee_number=b.code
where status=1 and building_area_id=" + areaid+ @"

select '18-29岁' as name,count(*) as [value] from EmpAgeTemp where age >= 18 and age <=29
union 
select '30-39岁' as name,count(*) as [value] from EmpAgeTemp where age >= 30 and age <=39
union 
select '40-49岁' as name,count(*) as [value] from EmpAgeTemp where age >= 40 and age <=49
union 
select '50岁以上' as name,count(*) as [value] from EmpAgeTemp where age >= 50
drop table EmpAgeTemp");
              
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

        /// <summary>
        /// 获取性别分布信息
        /// </summary>
        /// <returns></returns>
        public ActionResult GetEmpXBList(string areaid)
        {
            try
            {
                List<TempData> ListData = DataFactory.Database("Dorm_SqlServer").FindListBySql<TempData>(@"
select a.name,case when a.gender=1 then '男' else '女' end as xb into EmpXBTemp from employee_room a
left join DLManage.dbo.base_user b on a.employee_number=b.code
where status=1 and building_area_id="+areaid+@"
select '男' as name,count(*) as [value] from EmpXBTemp where xb='男'
union 
select '女' as name,count(*) as [value] from EmpXBTemp where xb='女'
drop table EmpXBTemp");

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
        public ActionResult FormSSL()
        {
            return View();
        }
        /// <summary>
        /// 表单赋值
        /// </summary>
        /// <param name="id">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public ActionResult SetFormSSL(string id)
        {
            building entity = DataFactory.Database("Dorm_SqlServer").FindEntity<building>("id", id);
            return Content(entity.ToJson());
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
        public ActionResult SubmitFormSSL(building entity, string id)
        {
            try
            {
                int IsOk = 0;
                string Message = id == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(id))
                {
                    building Oldentity = DataFactory.Database("Dorm_SqlServer").FindEntity<building>("id", id);
                    entity.Modify(id);
                    IsOk = DataFactory.Database("Dorm_SqlServer").Update(entity);
                    Base_SysLogBll.Instance.WriteLog(entity, OperationType.Update, IsOk.ToString(), Message);
                }
                else
                {
                    entity.Create();
                    IsOk = buildingbll.Insert(entity);
                    Base_SysLogBll.Instance.WriteLog(entity, OperationType.Add, IsOk.ToString(), Message);
                }
               
              
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message}.ToString());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog(entity, OperationType.Add, "-1", "操作失败：" + ex.Message);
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
        public ActionResult AddFloor(floor entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";

                entity.Create();
                IsOk = floorbll.Insert(entity);
                Base_SysLogBll.Instance.WriteLog(entity, OperationType.Add, IsOk.ToString(), Message);

                floor ListData = DataFactory.Database("Dorm_SqlServer").FindEntityBySql<floor>("select top 1 * from floor where building_id=" + entity.building_id +"  order by id desc");

                var JsonData = new
                {
                    rows = ListData,
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog(entity, OperationType.Add, "-1", "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        /// <summary>
        /// 房间管理
        /// </summary>
        /// <returns></returns>
        public ActionResult FormRoom()
        {
            DataFactory.Database("Dorm_SqlServer").ExecuteByProc("Pro_UpdateRoomUsed");
            return View();
        }
        /// <summary>
        /// 房间管理
        /// </summary>
        /// <returns></returns>
        public ActionResult FormAddRoom()
        {
            return View();
        }

        /// <summary>
        /// 获取楼层信息
        /// </summary>
        /// <returns></returns>
        public ActionResult GetRoomYGList(string buildingid,string fjlx)
        {
            try
            {
               
                List<floor> li = DataFactory.Database("Dorm_SqlServer").FindListBySql<floor>("select * from floor where building_id=" + buildingid);
               
                List<floorModel> list = AutoMapperHelper.MapToList<floor, floorModel>(li);

                for (int i = 0; i < list.Count; i++)
                {
                    string sql = "select * from room where floor_id=" + list[i].id+ " and used<capacity ";
                    if (!string.IsNullOrEmpty(fjlx))
                    {
                        sql += " and catalog='"+fjlx+"'";
                    }
                    List<room> ListData = DataFactory.Database("Dorm_SqlServer").FindListBySql<room>(sql);
                    list[i].roomList = ListData;
                }
                var JsonData = new
                {
                    rows = list,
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
        /// 获取楼层信息
        /// </summary>
        /// <returns></returns>
        public ActionResult GetRoomYGDisplayList(string buildingid, string fjlx)
        {
            try
            {

                List<floor> li = DataFactory.Database("Dorm_SqlServer").FindListBySql<floor>("select * from floor where building_id=" + buildingid);

                List<floorModel> list = AutoMapperHelper.MapToList<floor, floorModel>(li);

                for (int i = 0; i < list.Count; i++)
                {
                    string sql = "select * from room where floor_id=" + list[i].id + "";
                    if (!string.IsNullOrEmpty(fjlx))
                    {
                        sql += " and catalog='" + fjlx + "'";
                    }
                    List<room> ListData = DataFactory.Database("Dorm_SqlServer").FindListBySql<room>(sql);
                    list[i].roomList = ListData;
                }
                var JsonData = new
                {
                    rows = list,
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
        /// 获取楼层信息
        /// </summary>
        /// <returns></returns>
        public ActionResult GetRoomList(string buildingid, string fjlx)
        {
            try
            {
                List<floor> li = DataFactory.Database("Dorm_SqlServer").FindListBySql<floor>("select * from floor where building_id=" + buildingid);

                List<floorModel> list = AutoMapperHelper.MapToList<floor, floorModel>(li);

                for (int i = 0; i < list.Count; i++)
                {
                    string sql = "select * from room where floor_id=" + list[i].id;
                    if (!string.IsNullOrEmpty(fjlx))
                    {
                        sql += " and catalog='" + fjlx + "'";
                    }
                    List<room> ListData = DataFactory.Database("Dorm_SqlServer").FindListBySql<room>(sql);
                    list[i].roomList = ListData;
                }
                var JsonData = new
                {
                    rows = list,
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
        public ActionResult SetFormNew(string roomid)
        {
            room entity = DataFactory.Database("Dorm_SqlServer").FindEntity<room>("id",roomid);
            if (entity == null)
            {
                return Content("");
            }
            string strJson = entity.ToJson();
            return Content(strJson);
        }
        /// <summary>
        /// 增加房间
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="roomid">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public ActionResult SubmitFormRoom(room entity, string roomid)
        {
            try
            {
                int IsOk = 0;
                string Message = roomid == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(roomid))
                {
                    room Oldentity = DataFactory.Database("Dorm_SqlServer").FindEntity<room>(roomid);//获取没更新之前实体对象
                    entity.id = Convert.ToInt32(roomid);
                    IsOk = DataFactory.Database("Dorm_SqlServer").Update(entity);
                    Base_SysLogBll.Instance.WriteLog(entity, OperationType.Update, IsOk.ToString(), Message);
                }
                else
                {
                    entity.Create();
                    IsOk = roombll.Insert(entity);
                    Base_SysLogBll.Instance.WriteLog(entity, OperationType.Add, IsOk.ToString(), Message);
                }
               
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog(entity, OperationType.Add, "-1", "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        /// <summary>
        /// 删除楼层
        /// </summary>
        [HttpPost]
        public ActionResult DeleteFloor(string id)
        {
            try
            {
                int IsOk = 0;
                List<room> rList = DataFactory.Database("Dorm_SqlServer").FindList<room>("floor_id",id);
                if (rList.Count == 0)
                {
                    IsOk = DataFactory.Database("Dorm_SqlServer").ExecuteBySql(new System.Text.StringBuilder("delete from floor where id=" + id));
                    return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = "删除成功" }.ToString());

                }
                else
                {
                    return Content(new JsonMessage { Success = false, Code = IsOk.ToString(), Message = "该楼层下有"+rList.Count+"个房间，请先删除这些房间信息！" }.ToString());

                }
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        /// <summary>
        /// 删除房间
        /// </summary>
        [HttpPost]
        public ActionResult DeleteRoom(string id)
        {
            try
            {
                int IsOk = 0;
                IsOk = DataFactory.Database("Dorm_SqlServer").ExecuteBySql(new System.Text.StringBuilder("delete from room where id="+id));
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = "删除成功" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        /// <summary>
        /// 人员信息
        /// </summary>
        /// <returns></returns>
        public ActionResult employee()
        {
            return View();
        }

        /// <summary>
        /// 获取入住人员信息
        /// </summary>
        /// <returns></returns>
        public ActionResult GridEmployeeList(string roomid)
        {
            try
            {
                List<employee_room> li = DataFactory.Database("Dorm_SqlServer").FindListBySql<employee_room>("select * from employee_room where status=1 and room_id=" + roomid);

                var JsonData = new
                {
                    rows = li,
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
        /// 退房
        /// </summary>
        [HttpPost]
        public ActionResult DeleteEmployee(string id)
        {
            try
            {
                int IsOk = 0;
                IsOk = DataFactory.Database("Dorm_SqlServer").ExecuteBySql(new System.Text.StringBuilder("update employee_room set status=3 where id=" + id));
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = "退房成功" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        /// <summary>
        /// 退房
        /// </summary>
        [HttpPost]
        public ActionResult DeleteEmployeeByCode(string identitycardnumber)
        {
            try
            {
                int IsOk = 0;
                IsOk = DataFactory.Database("Dorm_SqlServer").ExecuteBySql(new System.Text.StringBuilder("update employee_room set status=3,handle_at=getdate() where IdentityCardNumber='" + identitycardnumber + "'"));
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = "退房成功" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
    }
    public class TempData { 
        public string name { get; set; }
        public int value { get; set; }
    }
}