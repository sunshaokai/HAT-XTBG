using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    public class OA_MeetingArrangeController : PublicController<OA_MeetingArrange>
    {
        OA_MeetingArrangeBll mOA_MeetingArrangeBll = new OA_MeetingArrangeBll();
         [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult MeetingArrangeIndex(string id)
        {
            ViewBag.FlowID = id;
            return View("Index");
        }

         /// <summary>
         /// (保存并发起)提交表单
         /// </summary>
         /// <param name="entity">实体对象</param>
         /// <param name="KeyValue">主键值</param>
         /// <returns></returns>
         [HttpPost]
         [ValidateInput(false)]
         [LoginAuthorize]
         public virtual ActionResult SubmitFormNew(OA_MeetingArrange entity, string KeyValue)
         {
             try
             {
                 string key = "";
                 int IsOk = 0;
                 string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                 if (!string.IsNullOrEmpty(KeyValue))
                 {
                     OA_MeetingArrange Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                     entity.Modify(KeyValue);
                     IsOk = repositoryfactory.Repository().Update(entity);
                     this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                 }
                 else
                 {
                     entity.Create();
                     IsOk = repositoryfactory.Repository().Insert(entity);
                     OA_MeetingArrange newEntity = repositoryfactory.Repository().FindEntity("StartTime",entity.StartTime);
                     key = newEntity.hyId;
                     this.WriteLog(IsOk, entity, null, KeyValue, Message);
                 }
                 return Content(new JsonMessage { Success = true, Code = key, Message = Message }.ToString());
             }
             catch (Exception ex)
             {
                 this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                 return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
             }
         }
        
        //
        // GET: /OA/OA_MeetingArrange/
         public ActionResult GridPageListJson(string keywords, string FlowID,string StartTime, string EndTime, string SelType, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = mOA_MeetingArrangeBll.GetPageList(keywords, FlowID, StartTime, EndTime, SelType, ref jqgridparam);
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

         public ActionResult GridMyMeetingListJson(string keywords, string FlowID, JqGridParam jqgridparam)
         {
             try
             {
                 Stopwatch watch = CommonHelper.TimerStart();
                 DataTable ListData = mOA_MeetingArrangeBll.GetMyMeetingList(keywords, FlowID, ref jqgridparam);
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

         public ActionResult SpIndex(string id)
         {

             ViewBag.flowNo = id;
             System.Data.DataTable dt_task = BP.WF.Dev2Interface.DB_GenerCanStartFlowsOfDataTable(BP.Web.WebUser.No);
             DataRow[] drs = dt_task.Select("No='" + id + "'");
             if (drs.Length > 0) ViewBag.IsFlow = true;
             else ViewBag.IsFlow = false;
             if (ViewBag.IsFlow == true)
             {
                 ViewBag.No = drs[0]["No"];
                 ViewBag.Name = drs[0]["Name"];


             }
             return View();
         }
         
         public ActionResult MyMeetingArrangeIndex(string id)
         {
             ViewBag.FlowID = id;
            
             return View();
         }
         public ActionResult WcIndex(string id)
         {

             ViewBag.flowNo = id;
             //System.Data.DataTable dt_task = BP.WF.Dev2Interface.DB_GenerCanStartFlowsOfDataTable(BP.Web.WebUser.No);
             //DataRow[] drs = dt_task.Select("No='" + id + "'");
             //if (drs.Length > 0) ViewBag.IsFlow = true;
             ViewBag.IsFlow = false;
             //if (ViewBag.IsFlow == true)
             //{
                 ViewBag.No = id;
                 //ViewBag.Name = drs[0]["Name"];


             //}
             return View();
         }
        public virtual ActionResult UserSelect()
        {
            return View();
        }
        public virtual ActionResult UserSelectMore()
        {
            return View();
        }
        //
        public virtual ActionResult UserMoreSelect()
        {
            return View();
        }
        /// <summary>
        /// 获取用户职员信息对象返回JSON
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult SetMeetingArrangeForm(string KeyValue, string FlowID)
        {
            OA_MeetingArrange oA_MeetingArrange = DataFactory.Database().FindEntity<OA_MeetingArrange>(KeyValue);
            if (oA_MeetingArrange == null)
            {
                return Content("");
            }
          
            Base_User base_UserReleasePerson = DataFactory.Database().FindEntity<Base_User>(oA_MeetingArrange.ReleasePersonId);
            Base_Department base_Department = DataFactory.Database().FindEntity<Base_Department>(oA_MeetingArrange.HostDepartmentId);
            string strJson = oA_MeetingArrange.ToJson();
            
            //发布人
            strJson = strJson.Insert(1, "\"ReleasePersonName\":\"" + base_UserReleasePerson.RealName + "\",");
             //部门
            strJson = strJson.Insert(1, "\"HostDepartmentName\":\"" + base_Department.FullName + "\",");
            string fullname = "";

            strJson = strJson.Insert(1, "\"EquipmentName\":\"" + GetStrData((oA_MeetingArrange.Equipment == null ? "" : oA_MeetingArrange.Equipment.ToString()).TrimEnd(',').Split(','), fullname) + "\",");
            fullname = "";
            strJson = strJson.Insert(1, "\"DataContentName\":\"" + GetStrData((oA_MeetingArrange.DataContent == null ? "" : oA_MeetingArrange.DataContent.ToString()).TrimEnd(',').Split(','), fullname) + "\",");
            fullname = "";
            strJson = strJson.Insert(1, "\"TeaContentName\":\"" + GetStrData((oA_MeetingArrange.TeaContent == null ? "" :oA_MeetingArrange.TeaContent.ToString()).TrimEnd(',').Split(','), fullname) + "\",");
            fullname = "";
            strJson = strJson.Insert(1, "\"FruitsContentName\":\"" + GetStrData((oA_MeetingArrange.FruitsContent == null ? "" :oA_MeetingArrange.FruitsContent.ToString()).TrimEnd(',').Split(','), fullname) + "\",");
            fullname = "";
            strJson = strJson.Insert(1, "\"DiningPlaceName\":\"" + GetStrData((oA_MeetingArrange.DiningPlace == null ? "" :oA_MeetingArrange.DiningPlace.ToString()).TrimEnd(',').Split(','), fullname) + "\",");
            fullname = "";
            return Content(strJson);
        }

        public string GetStrData(string[] strData, string fullname)
        {
            for (int i = 0; i < strData.Length; i++)
            {
                Base_DataDictionaryDetail dd = DataFactory.Database().FindEntityByWhere<Base_DataDictionaryDetail>("  and code='" + strData[i] + "'");
                fullname += dd.FullName+",";
            }
            return fullname;
        }

        public virtual ActionResult CommonSelect(string code, string aid, string aname)
        {
            ViewBag.Code = code;
            ViewBag.aid = aid;
            ViewBag.aname = aname;
            return View();
        }
        public ActionResult MeetingDisplay()
        {
            return View();
        }
        public ActionResult MeetingParlorDisplay()
        {
            return View();
        }
        [ManagerPermission(PermissionMode.Ignore)]
        public ActionResult MemberListAll(string code)
        {
            StringBuilder sb = new StringBuilder();
            DataTable ListData = mOA_MeetingArrangeBll.GetListAll(code);
            if (ListData != null && ListData.Rows.Count != 0)
            {
                foreach (DataRow item in ListData.Rows)
                {
                    string Genderimg = "user_female.png";
                    
                    string strchecked = "";
                   
                    sb.Append("<li class=\"" + item["code"] + " " + strchecked + "\">");
                    sb.Append("<a class=\"a_" + strchecked + "\" id=\"" + item["code"] + "\"  dataname=\"" + item["fullname"] + "\"><img src=\"/Content/Images/Icon16/" + Genderimg + "\">" + item["fullname"] + "</a><i></i>");
                    sb.Append("</li>");
                }
            }
            return Content(sb.ToString());
           
        }

        [HttpPost]
        [LoginAuthorize]
        public ActionResult GetHighChartMeetingData(string startdate, string ParameterJson, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListMeetData = mOA_MeetingArrangeBll.GetListAll("3c4a20fc-1d6a-4510-b86c-31d5fd08a04a");
                var JsonData = new
                {
                    minvalue = 0,
                    maxvalue = 24,
                    subTitle = startdate,
                    costtime = CommonHelper.TimerEnd(watch),
                    meetData = ListMeetData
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
        [LoginAuthorize]
        public ActionResult GetHighChartMeetingParlorData(string startdate, string ParameterJson, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListMeetData = mOA_MeetingArrangeBll.GetListAll("88517a4f-4704-4ef6-a615-aab790472802");
                var JsonData = new
                {
                    minvalue = 0,
                    maxvalue = 24,
                    subTitle = startdate,
                    costtime = CommonHelper.TimerEnd(watch),
                    meetData = ListMeetData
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
        [LoginAuthorize]
        public ActionResult GetHighChartMeetingListData(string startdate, string codeList, string ParameterJson, JqGridParam jqgridparam)
        {
            try
            {
                //["二楼大会议室", "三楼会议室"]
                Stopwatch watch = CommonHelper.TimerStart();
                codeList = codeList.Replace('"',' ').Replace('[',' ').Replace(']',' ');
                string[] strCode = codeList.Split(',');

                Dictionary<DataTable, int> ListMeetData = new Dictionary<DataTable, int>();
                for (int i = 0; i < strCode.Length; i++)
                {
                    DataTable dt = mOA_MeetingArrangeBll.GetListMeetArrange(startdate, strCode[i].ToString());
                    int count = dt.Rows.Count;
                    ListMeetData.Add(dt, count);
                }
                int max = 0;
                DataTable dtTemp = new DataTable();//新的数据
                foreach (var item in ListMeetData)
                {
                    if (max < item.Value)
                    {
                        max = item.Value;
                        dtTemp = item.Key.Copy();
                    }
                }
                for (int i = 0; i < dtTemp.Rows.Count; i++)
                {
                    dtTemp.Rows[i]["xs"] = "";
                    dtTemp.Rows[i]["code"] = "";
                }

                for (int i = 0; i < dtTemp.Rows.Count; i++)
                {
                    if (dtTemp.Rows[i]["state"].ToString().Substring(0,2) == "空闲")
                    {
                        dtTemp.Rows[i]["code"] = "#ffffff";
                    }
                    else if (dtTemp.Rows[i]["state"].ToString().Substring(0, 2) == "占用")
                    {
                        dtTemp.Rows[i]["code"] = "#4c89c1";
                    }
                    foreach (var item in ListMeetData)
                    {
                        DataTable dt = item.Key;
                        if (max == item.Value)
                        {
                            dtTemp.Rows[i]["xs"] += dt.Rows[i]["xs"].ToString() + ",";
                        }
                        else
                        {
                            if (dt.Rows.Count > i)
                            {
                                dtTemp.Rows[i]["xs"] += dt.Rows[i]["xs"].ToString() + ",";
                            }
                            else
                            {
                                dtTemp.Rows[i]["xs"] += "null,";
                            }
                        }
                        
                    }
                    dtTemp.Rows[i]["xs"] = dtTemp.Rows[i]["xs"].ToString().TrimEnd(',');
                }

                DataTable newDt = dtTemp.Copy();
                newDt.Clear();
                for (int i = dtTemp.Rows.Count-1; i >= 0; i--)
                {
                    newDt.Rows.Add(dtTemp.Rows[i].ItemArray);
                }

                var JsonData = new
                {
                    minvalue = 0,
                    maxvalue = 24,
                    subTitle = startdate,
                    costtime = CommonHelper.TimerEnd(watch),
                    meetData = newDt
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
        [LoginAuthorize]
        public ActionResult GetHighChartMeetingParlorListData(string startdate, string codeList, string ParameterJson, JqGridParam jqgridparam)
        {
            try
            {
                //["二楼大会议室", "三楼会议室"]
                Stopwatch watch = CommonHelper.TimerStart();
                codeList = codeList.Replace('"', ' ').Replace('[', ' ').Replace(']', ' ');
                string[] strCode = codeList.Split(',');

                Dictionary<DataTable, int> ListMeetData = new Dictionary<DataTable, int>();
                for (int i = 0; i < strCode.Length; i++)
                {
                    DataTable dt = mOA_MeetingArrangeBll.GetListMeetParlorArrange(startdate, strCode[i].ToString());
                    int count = dt.Rows.Count;
                    ListMeetData.Add(dt, count);
                }
                int max = 0;
                DataTable dtTemp = new DataTable();//新的数据
                foreach (var item in ListMeetData)
                {
                    if (max < item.Value)
                    {
                        max = item.Value;
                        dtTemp = item.Key.Copy();
                    }
                }
                for (int i = 0; i < dtTemp.Rows.Count; i++)
                {
                    dtTemp.Rows[i]["xs"] = "";
                    dtTemp.Rows[i]["code"] = "";
                }

                for (int i = 0; i < dtTemp.Rows.Count; i++)
                {
                    if (dtTemp.Rows[i]["state"].ToString().Substring(0, 2) == "空闲")
                    {
                        dtTemp.Rows[i]["code"] = "#ffffff";
                    }
                    else if (dtTemp.Rows[i]["state"].ToString().Substring(0, 2) == "占用")
                    {
                        dtTemp.Rows[i]["code"] = "#4c89c1";
                    }
                    foreach (var item in ListMeetData)
                    {
                        DataTable dt = item.Key;
                        if (max == item.Value)
                        {
                            dtTemp.Rows[i]["xs"] += dt.Rows[i]["xs"].ToString() + ",";
                        }
                        else
                        {
                            if (dt.Rows.Count > i)
                            {
                                dtTemp.Rows[i]["xs"] += dt.Rows[i]["xs"].ToString() + ",";
                            }
                            else
                            {
                                dtTemp.Rows[i]["xs"] += "null,";
                            }
                        }

                    }
                    dtTemp.Rows[i]["xs"] = dtTemp.Rows[i]["xs"].ToString().TrimEnd(',');
                }

                DataTable newDt = dtTemp.Copy();
                newDt.Clear();
                for (int i = dtTemp.Rows.Count - 1; i >= 0; i--)
                {
                    newDt.Rows.Add(dtTemp.Rows[i].ItemArray);
                }

                var JsonData = new
                {
                    minvalue = 0,
                    maxvalue = 24,
                    subTitle = startdate,
                    costtime = CommonHelper.TimerEnd(watch),
                    meetData = newDt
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