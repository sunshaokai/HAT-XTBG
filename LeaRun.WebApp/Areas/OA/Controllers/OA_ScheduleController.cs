using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_Schedule[OA_Schedule]控制器
    /// </summary>
    public class OA_ScheduleController : PublicController<OA_Schedule>
    {
        public ActionResult DisplaySchedule(string id)
        {
            ViewBag.IsDepart = id;
            ViewBag.UserName = ManageProvider.Provider.Current().UserName;
            return View();
        }

        private OA_ScheduleBll oa_ScheduleBll = new OA_ScheduleBll();

        public ActionResult GetScheduleAllInfo(string type, string isDepart)
        {
            switch (type)
            {
                case "show":
                    DataTable dt = oa_ScheduleBll.GetPageList(isDepart);
                    List<OA_Schedule> infos = new List<OA_Schedule>();
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            OA_Schedule day = new OA_Schedule();
                            day.Id = dt.Rows[i]["Id"].ToString();
                            day.Repeatedweeks = Convert.ToInt32(dt.Rows[i]["Repeatedweeks"].ToString() == "" ? "0" : dt.Rows[i]["Repeatedweeks"].ToString());
                            day.Title = dt.Rows[i]["Title"].ToString();
                            day.Evtstart = Convert.ToDateTime(dt.Rows[i]["Evtstart"].ToString() == "" ? "1991-1-1 0:00:00" : dt.Rows[i]["Evtstart"].ToString());
                            day.Evtend = Convert.ToDateTime(dt.Rows[i]["Evtend"].ToString() == "" ? "1991-1-1 0:00:00" : dt.Rows[i]["Evtend"].ToString());
                            day.Description = dt.Rows[i]["description"].ToString();
                            day.CreateUserId = dt.Rows[i]["RealName"].ToString();
                            day.DepartmentId = dt.Rows[i]["DepartmentId"].ToString();
                            day.DepartmentName = dt.Rows[i]["DepartmentName"].ToString();
                            day.DateFormatCreate = Convert.ToDateTime(dt.Rows[i]["Evtstart"].ToString() == "" ? "1991-1-1 0:00:00" : dt.Rows[i]["Evtstart"].ToString()).Day + "/" + Convert.ToDateTime(dt.Rows[i]["Evtstart"].ToString() == "" ? "1991-1-1 0:00:00" : dt.Rows[i]["Evtstart"].ToString()).Month + "/" + Convert.ToDateTime(dt.Rows[i]["Evtstart"].ToString() == "" ? "1991-1-1 0:00:00" : dt.Rows[i]["Evtstart"].ToString()).Year;
                            day.IsDepart = dt.Rows[i]["IsDepart"].ToString() == "0" ? "-个人发布" : "-部门发布";

                            infos.Add(day);

                        }
                    }
                    

                    System.Web.Script.Serialization.JavaScriptSerializer jsS = new System.Web.Script.Serialization.JavaScriptSerializer();
                    string jsonArrStr = jsS.Serialize(infos);

                    return Content(jsonArrStr);
                case "add":
                    OA_Schedule oa_Schedule = new OA_Schedule();
                    oa_Schedule.Repeatedweeks = Convert.ToInt32(Request.Params["repweeks"]);
                    oa_Schedule.Title = Request.Params["Title"];
                    oa_Schedule.IsDepart = isDepart;

                    oa_Schedule.Evtstart = Convert.ToDateTime(Request.Params["startdate"].ToString());
                    oa_Schedule.Evtend = Convert.ToDateTime(Request.Params["enddate"].ToString());
                    oa_Schedule.Description = Request.Params["Details"];
                    return SubmitForm(oa_Schedule, "");
                default:
                    return null;
            }
        }


        public override ActionResult SubmitForm(OA_Schedule entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    //TEntity Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    //entity.Modify(KeyValue);
                    //IsOk = repositoryfactory.Repository().Update(entity);
                    //this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    IsOk = repositoryfactory.Repository().Insert(entity);
                    this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult DeleteData(string sid, string deleted, string uid)
        {
            try
            {
                var Message = "删除失败。";
                int IsOk = 0;
                IsOk = repositoryfactory.Repository().Delete(sid);
                if (IsOk > 0)
                {
                    Message = "删除成功。";
                }
                WriteLog(IsOk, sid, Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                WriteLog(-1, sid, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        //public ActionResult UpdateSchedule(string starttime, string endtime, string jbnr)
        //{
        //    int IsOk = oa_ScheduleBll.UpdateSchedule(starttime, endtime, jbnr);
        //    return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = "" }.ToString());
        //}

    }
}