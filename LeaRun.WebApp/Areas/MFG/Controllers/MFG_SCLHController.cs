using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using LeaRun.WebApp._01_Extension;
using Newtonsoft.Json.Linq;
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


namespace LeaRun.WebApp.Areas.MFG.Controllers
{
    /// <summary>
    /// MFG_SCLH[MFG_SCLH]控制器
    /// </summary>
    public class MFG_SCLHController : PublicController<MFG_SCLH>
    {
        MFG_SCLHBll bll = new MFG_SCLHBll();
        public ActionResult FormAdd()
        {
            return View();
        }

        public ActionResult AIIndex()
        {
            return View();
        }
        public ActionResult BYMSCCZJT()
        {
            return View();
        }
        public ActionResult GridPageJsonNew(string keywords, JqGridParam jqgridparam)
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
                return Content(new JsonMessage { Success = false, Code = "-1", Message = ex.ToString() }.ToString());
            }
        }
        public ActionResult GridPageJsonNewTo(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetPageListTo(keywords, ref jqgridparam);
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
                return Content(new JsonMessage { Success = false, Code = "-1", Message = ex.ToString() }.ToString());
            }
        }

        public ActionResult DPForm()
        {
            return View();
        }
        public virtual ActionResult SubmitFormTo(AI智能质检数据 entity, string KeyValue)
        {
            try
            {
                int IsOk = 1;
                string Message = "编辑成功!";

                string sqls = string.Format(@"update AI智能质检数据 set shmc='{0}',sbbh='{1}',s1='{2}',s2='{3}',s3='{4}',s4='{5}',x1='{6}',x2='{7}',x3='{8}',x4='{9}',sj='{10}' where id='{11}'", entity.shmc, entity.sbbh, entity.s1, entity.s2, entity.s3, entity.s4, entity.x1, entity.x2, entity.x3, entity.x4, entity.sj, KeyValue);
                DataFactory.Database().FindTableBySql(sqls);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception )
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" }.ToString());
            }
        }

        [HttpPost]
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult DeleteSCJH(string KeyValue, string ParentId, string DeleteMark)
        {
            string[] array = KeyValue.Split(',');
            try
            {

                int IsOk = DataFactory.Database().Delete<AI智能质检数据>(array);

                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = "删除成功!" }.ToString());
            }
            catch (Exception )
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + "删除失败!" }.ToString());
            }
        }
        public ActionResult SetFormTo(string KeyValue)
        {
            AI智能质检数据 entity = DataFactory.Database().FindEntity<AI智能质检数据>(KeyValue);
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
        public virtual ActionResult SubmitFormNew(MFG_SCLH entity, List<MFG_SCLHSub> entitySon, List<MFG_SCLHSubRemark> entitySonAq, string KeyValue)
        {
            string gridtableStyle = @"font-family: verdana,arial,sans-serif;
                          font-size:15px;
                          color:#333333;
                          border-width: 1px;
                          border-color: #666666;
                          border-collapse: collapse;";
            string thStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #97CBFF;";

            StringBuilder sb = new StringBuilder();
            sb.Append("<br/><br/>");
            sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
            sb.Append("<tr>");
            sb.Append("<th style='" + thStyle + "'>产品型号</th>");
            sb.Append("<th style='" + thStyle + "'>工序</th>");
            sb.Append("<th style='" + thStyle + "'>生产例会设备</th>");
            sb.Append("<th style='" + thStyle + "'>工艺设备</th>");

            sb.Append("</tr>");
            try
            {
                IDatabase database = DataFactory.Database();
                DbTransaction isOpenTrans = database.BeginTrans();
              
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    MFG_SCLH Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);

                    database.Delete("MFG_SCLHSub", "mainid", KeyValue, isOpenTrans);
                    entitySon.Sort((x, y) =>
                    {
                        int results;
                        if (Convert.ToInt32(x.gx) == Convert.ToInt32(y.gx))
                        {
                            results = 0;
                        }
                        else
                        {
                            if (Convert.ToInt32(x.gx).CompareTo(Convert.ToInt32(y.gx)) > 0)
                            {
                                results = 1;
                            }
                            else
                            {
                                results = -1;
                            }
                        }
                        return results;
                    });//一直在用list.Sort所以list的结果是按照升序排列的
                    foreach (MFG_SCLHSub sg in entitySon)
                    {
                        if (sg.sccpybc != "" && sg.sccpybc != "&nbsp;" && sg.sccpybc != null)
                        {
                            sg.Create();
                            sg.mainid = KeyValue;
                            sg.idx = entitySon.IndexOf(sg);
                            database.Insert<MFG_SCLHSub>(sg, isOpenTrans);
                            //                            string yjsql = string.Format(@" select  ( select top 1 devicedesc from [10.2.50.27].myoa.dbo.T_Me_Device b where a.device=b.device ) scxap ,
                            //( select top 1 sbbh from [10.2.50.27].myoa.dbo.T_Me_Device b where a.device=b.device ) sbbh,* from  
                            //[10.2.50.27].myoa.dbo.T_Me_ProcessingData a where mecode='{0}' and menum='{1}'   and marks='1'", sg.pc, sg.gx);
                            //                            DataTable dst = DataFactory.Database().FindTableBySql(yjsql);
                            //                            if (dst.Rows.Count > 0)
                            //                            {
                            //                                int count = 0;
                            //                                for (int i = 0; i < dst.Rows.Count; i++)
                            //                                {
                            //                                    if (sg.scxap == dst.Rows[i]["scxap"].ToString())
                            //                                    {
                            //                                        count++;
                            //                                    }
                            //                                }
                            //                                if (count == 0)
                            //                                {
                            //                                    string sssbb = "";
                            //                                    for (int i = 0; i < dst.Rows.Count; i++)
                            //                                    {
                            //                                        sssbb += dst.Rows[i]["scxap"].ToString() + "、";
                            //                                    }
                            //                                    sb.Append("<tr>");
                            //                                    sb.Append("<td style='" + tdStyle + "'>" + sg.pc + "</td>");
                            //                                    sb.Append("<td style='" + tdStyle + "'>" + sg.gx + "</td>");
                            //                                    sb.Append("<td style='" + tdStyle + "'>" + sg.scxap + "</td>");
                            //                                    sb.Append("<td style='" + tdStyle + "'>" + sssbb + "</td>");
                            //                                    sb.Append("</tr>");
                            //                                }
                            //                            }
                            //                            else
                            //                            {
                            //                                sb.Append("<tr>");
                            //                                sb.Append("<td style='" + tdStyle + "'>" + sg.pc + "</td>");
                            //                                sb.Append("<td style='" + tdStyle + "'>" + sg.gx + "</td>");
                            //                                sb.Append("<td style='" + tdStyle + "'>" + sg.scxap + "</td>");
                            //                                sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                            //                                sb.Append("</tr>");
                            //                            }
                        }
                    }

                    database.Delete("MFG_SCLHSubRemark", "mainid", KeyValue, isOpenTrans);
                    foreach (MFG_SCLHSubRemark sg in entitySonAq)
                    {
                        if (sg.nr != "" && sg.nr != "&nbsp;" && sg.nr != null)
                        {
                            sg.Create();
                            sg.mainid = KeyValue;
                            sg.idx = entitySonAq.IndexOf(sg);
                            database.Insert<MFG_SCLHSubRemark>(sg, isOpenTrans);
                        }
                    }
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    IsOk = repositoryfactory.Repository().Insert(entity);
                    StringBuilder sbSon = new StringBuilder();
                    foreach (MFG_SCLHSub sg in entitySon)
                    {
                        if (sg.sccpybc != "" && sg.sccpybc != "&nbsp;" && sg.sccpybc != null)
                        {
                            sg.Create();
                            sg.mainid = entity.id;
                            sg.idx = entitySon.IndexOf(sg);
                            database.Insert<MFG_SCLHSub>(sg, isOpenTrans);
                        }
                    }

                    StringBuilder sbSonAq = new StringBuilder();
                    foreach (MFG_SCLHSubRemark sg in entitySonAq)
                    {
                        if (sg.nr != "" && sg.nr != "&nbsp;" && sg.nr != null)
                        {
                            sg.Create();
                            sg.mainid = entity.id;
                            sg.idx = entitySonAq.IndexOf(sg);
                            database.Insert<MFG_SCLHSubRemark>(sg, isOpenTrans);
                        }
                    }

                    this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }
                database.Commit();
                string sql = @"seLect top 2 * from MFG_SCLH order by CreateDate desc";
                DataTable dt = DataFactory.Database().FindTableBySql(sql);
                string woStr = "";
                if (DataHelper.IsExistRows(dt))
                {
                    string sqlTemp = @"select distinct wo from MFG_SCLHSub where mainid='" + dt.Rows[1]["id"].ToString() + "' and wo not in (select wo from MFG_SCLHSub where mainid='" + dt.Rows[0]["id"].ToString() + "')";
                    DataTable dtTemp = DataFactory.Database().FindTableBySql(sqlTemp);
                    if (DataHelper.IsExistRows(dtTemp))
                    {
                        for (int i = 0; i < dtTemp.Rows.Count; i++)
                        {
                            woStr += dtTemp.Rows[i][0].ToString() + ",";
                        }
                        woStr = woStr.TrimEnd(',');
                    }
                }
                sb.Append("</table>");
               return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message + "-" + woStr }.ToString());
            }
            catch (Exception ex)
            {
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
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
        public virtual ActionResult SubmitFormNewTo(MFG_SCLH entity, List<MFG_SCLHSub> entitySon, List<MFG_SCLHSubRemark> entitySonAq, string KeyValue)
        {
            try
            {
                string gridtableStyle = @"font-family: verdana,arial,sans-serif;
                          font-size:15px;
                          color:#333333;
                          border-width: 1px;
                          border-color: #666666;
                          border-collapse: collapse;";
                string thStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #97CBFF;";

                string tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";

                StringBuilder sb = new StringBuilder();
                sb.Append("<br/><br/>");
                sb.Append("<table align=\"center\" style=\"" + gridtableStyle + "\">");
                sb.Append("<tr>");
                sb.Append("<th style='" + thStyle + "'>产品型号</th>");
                sb.Append("<th style='" + thStyle + "'>工序</th>");
                sb.Append("<th style='" + thStyle + "'>生产例会设备</th>");
                sb.Append("<th style='" + thStyle + "'>工艺设备</th>");

                sb.Append("</tr>");
                IDatabase database = DataFactory.Database();
                //   DbTransaction isOpenTrans = database.BeginTrans();
                if (ManageProvider.Provider.Current().UserName == "超级管理员" || ManageProvider.Provider.Current().UserName == "潘留富" )
                {

                }
                else
                {
                    if (entity.sarttime != "" && entity.sarttime != null)
                    {
                        if (entity.sarttime != DateTime.Now.ToString("yyyy-MM-dd"))
                        {
                            return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：只能修改当天会议!" }.ToString());
                        }
                    }
                }

                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    MFG_SCLH Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);
                    string msql = string.Format(@"delete from MFG_SCLHSub where mainid='{0}'", KeyValue);
                    DataFactory.Database().FindTableBySql(msql);
                    //  database.Delete("MFG_SCLHSub", "mainid", KeyValue, isOpenTrans);
                    entitySon.Sort((x, y) =>
                    {
                        int results;
                        if (Convert.ToInt32(x.gx) == Convert.ToInt32(y.gx))
                        {
                            results = 0;
                        }
                        else
                        {
                            if (Convert.ToInt32(x.gx).CompareTo(Convert.ToInt32(y.gx)) > 0)
                            {
                                results = 1;
                            }
                            else
                            {

                                results = -1;
                            }
                        }
                        return results;
                    });//一直在用list.Sort所以list的结果是按照升序排列的
                    foreach (MFG_SCLHSub sg in entitySon)
                    {
                        string sqls = string.Format(@"select distinct 工单号  as WorkOrd   from PMC_WIP生产计划 where 工单号 <> 'N/A'    and 产品型号 ='{0}'", sg.pc);
                        DataTable dtWorkOrd = DataFactory.Database().FindTableBySql(sqls);
                        if (dtWorkOrd.Rows.Count > 0)
                        {
                            string msh = "";
                            for (int i = 0; i < dtWorkOrd.Rows.Count; i++)
                            {
                                msh += dtWorkOrd.Rows[i]["WorkOrd"].ToString() + ",";
                            }
                            if (!msh.Contains(sg.wo))
                            {
                                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + "件码为:" + sg.pc + "的加工单不正确！" }.ToString());
                            }
                        }
                        if (sg.sccpybc != "" && sg.sccpybc != "&nbsp;" && sg.sccpybc != null)
                        {
                            sg.Create();
                            sg.mainid = KeyValue;
                            sg.idx = entitySon.IndexOf(sg);
                            DataFactory.Database().Insert(sg);
                            //database.Insert<MFG_SCLHSub>(sg);
                            string yjsql = string.Format(@" select  ( select top 1 devicedesc from [10.2.50.27].myoa.dbo.T_Me_Device b where a.device=b.device ) scxap ,
( select top 1 sbbh from [10.2.50.27].myoa.dbo.T_Me_Device b where a.device=b.device ) sbbh,* from  
[10.2.50.27].myoa.dbo.T_Me_ProcessingData a where mecode='{0}' and menum='{1}'   and marks='1'", sg.pc, sg.gx);
                            DataTable dst = DataFactory.Database().FindTableBySql(yjsql);
                            if (dst.Rows.Count > 0)
                            {
                                int count = 0;
                                for (int i = 0; i < dst.Rows.Count; i++)
                                {
                                    if (sg.scxap == dst.Rows[i]["scxap"].ToString())
                                    {
                                        count++;
                                    }
                                }
                                if (count == 0)
                                {
                                    string sssbb = "";
                                    for (int i = 0; i < dst.Rows.Count; i++)
                                    {
                                        if (dst.Rows.Count == 1)
                                        {
                                            sssbb += dst.Rows[i]["scxap"].ToString();
                                        }
                                        else
                                        {
                                            sssbb += dst.Rows[i]["scxap"].ToString() + "、";
                                        }

                                    }
                                    sb.Append("<tr>");
                                    sb.Append("<td style='" + tdStyle + "'>" + sg.pc + "</td>");
                                    sb.Append("<td style='" + tdStyle + "'>" + sg.gx + "</td>");
                                    sb.Append("<td style='" + tdStyle + "'>" + sg.scxap + "</td>");
                                    sb.Append("<td style='" + tdStyle + "'>" + sssbb + "</td>");
                                    sb.Append("</tr>");
                                }
                            }
                            else
                            {
                                sb.Append("<tr>");
                                sb.Append("<td style='" + tdStyle + "'>" + sg.pc + "</td>");
                                sb.Append("<td style='" + tdStyle + "'>" + sg.gx + "</td>");
                                sb.Append("<td style='" + tdStyle + "'>" + sg.scxap + "</td>");
                                sb.Append("<td style='" + tdStyle + "'>N/A</td>");
                                sb.Append("</tr>");


                            }
                        }
                    }
                    string mssql = string.Format(@"delete from MFG_SCLHSubRemark where mainid='{0}'", KeyValue);
                    DataFactory.Database().FindTableBySql(mssql);
                    // database.Delete("MFG_SCLHSubRemark", "mainid", KeyValue);
                    foreach (MFG_SCLHSubRemark sg in entitySonAq)
                    {
                        if (sg.nr != "" && sg.nr != "&nbsp;" && sg.nr != null)
                        {
                            sg.Create();
                            sg.mainid = KeyValue;
                            sg.idx = entitySonAq.IndexOf(sg);
                            DataFactory.Database().Insert(sg);
                            // database.Insert<MFG_SCLHSubRemark>(sg);
                        }
                    }
                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    IsOk = repositoryfactory.Repository().Insert(entity);
                    StringBuilder sbSon = new StringBuilder();
                    foreach (MFG_SCLHSub sg in entitySon)
                    {
                        if (sg.sccpybc != "" && sg.sccpybc != "&nbsp;" && sg.sccpybc != null)
                        {
                            sg.Create();
                            sg.mainid = entity.id;
                            sg.idx = entitySon.IndexOf(sg);
                            DataFactory.Database().Insert(sg);
                            //  database.Insert<MFG_SCLHSub>(sg);
                        }
                    }

                    StringBuilder sbSonAq = new StringBuilder();
                    foreach (MFG_SCLHSubRemark sg in entitySonAq)
                    {
                        if (sg.nr != "" && sg.nr != "&nbsp;" && sg.nr != null)
                        {
                            sg.Create();
                            sg.mainid = entity.id;
                            sg.idx = entitySonAq.IndexOf(sg);
                            DataFactory.Database().Insert(sg);
                            // database.Insert<MFG_SCLHSubRemark>(sg);
                        }
                    }

                    this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }
                //   database.Commit();
                string sql = @"seLect top 2 * from MFG_SCLH order by CreateDate desc";
                DataTable dt = DataFactory.Database().FindTableBySql(sql);
                string woStr = "";
                if (DataHelper.IsExistRows(dt))
                {
                    string sqlTemp = @"select distinct wo from MFG_SCLHSub where mainid='" + dt.Rows[1]["id"].ToString() + "' and wo not in (select wo from MFG_SCLHSub where mainid='" + dt.Rows[0]["id"].ToString() + "')";
                    DataTable dtTemp = DataFactory.Database().FindTableBySql(sqlTemp);
                    if (DataHelper.IsExistRows(dtTemp))
                    {
                        for (int i = 0; i < dtTemp.Rows.Count; i++)
                        {
                            woStr += dtTemp.Rows[i][0].ToString() + ",";
                        }
                        woStr = woStr.TrimEnd(',');
                    }
                }
                sb.Append("</table>");
             
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message + "-" + woStr }.ToString());
            }
            catch (Exception ex)
            {
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult InsertMFG_SCLHJD(string KeyValue)
        {

            int IsOk = 1;
            string sqls = string.Format(@"select * from MFG_SCLHJD where  rq='{0}'", DateTime.Now.ToString("yyyy-MM-dd"));
            DataTable dt = DataFactory.Database().FindTableBySql(sqls);
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["jdgdh"].ToString() != "")
                {
                    string names = "";
                    string[] sp = KeyValue.Split(',');
                    int num = sp.Length - 1;
                    for (int i = 0; i < sp.Length; i++)
                    {
                        if (dt.Rows[0]["jdgdh"].ToString().Contains(sp[i]))
                        {

                        }
                        else
                        {
                            if (i == num)
                            {
                                names += sp[i];
                            }
                            else
                            {
                                names += sp[i] + ",";
                            }

                        }
                    }

                    string jgd = dt.Rows[0]["jdgdh"].ToString();
                    if (names != "")
                    {
                        jgd = jgd + "," + names;
                    }
                    string sql = string.Format(@"update MFG_SCLHJD  set  jdgdh='{0}' where rq='{1}'", jgd, DateTime.Now.ToString("yyyy-MM-dd"));
                    DataFactory.Database().FindTableBySql(sql);

                }
            }
            else
            {
                StringBuilder sql = new StringBuilder("delete from MFG_SCLHJD where rq='" + DateTime.Now.ToShortDateString() + "' insert into MFG_SCLHJD values ('" + KeyValue + "',0,'" + DateTime.Now.ToShortDateString() + "') ");
                IsOk = DataFactory.Database().ExecuteBySql(sql);
            }

            return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = "已成功结单！" }.ToString());
        }
        public ActionResult BinDingItemsJsonTo()
        {
            string sql = "	  select distinct 产品型号 as Code, 产品型号 as FullName from PMC_WIP生产计划   where 工单号 <> 'N/A' and (关闭时间 is null or convert(varchar(10),cast(关闭时间 as datetime),120) >CONVERT(varchar(10),GETDATE()-10,120)  )   order by 产品型号 desc ";
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(list.ToJson());
        }
        public ActionResult BinDingItemsJsonTo2()
        {
            string sql = "select distinct 工单号 as Code,工单号 as FullName  from PMC_WIP生产计划 where 工单号 <> 'N/A' and (关闭时间 is null or convert(varchar(10),cast(关闭时间 as datetime),120) >CONVERT(varchar(10),GETDATE()-10,120)  )    ";
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(list.ToJson());
        }

        public ActionResult LjhsrTo(string KeyValue)
        {
            try
            {

                Stopwatch watch = CommonHelper.TimerStart();
                //            string sql = string.Format(@"SELECT 
                //            a.WorkOrd
                //            FROM [10.2.50.27].QADProd.dbo.WorkOrdMaster a 
                //            where a.STATUS <>'C' AND a.ItemNum = '{0}'
                //group by a.WorkOrd", KeyValue);

                //            string sql = string.Format(@"SELECT 
                //            a.WorkOrd
                //            FROM [10.2.50.27].QADProd.dbo.WorkOrdMaster a 
                //            where a.STATUS <>'C' AND a.ItemNum = '{0}' and a.workord=(select distinct 工单号 as Code   from PMC_WIP生产计划 where 工单号 <> 'N/A'  and (是否关闭 is null or  是否关闭='否')  and  产品型号='{0}')
                //group by a.WorkOrd",KeyValue);
                string sql = string.Format(@" select distinct 工单号  as WorkOrd   from PMC_WIP生产计划 where 工单号 <> 'N/A'    and 产品型号 ='{0}'", KeyValue);
                DataTable dtWorkOrd = DataFactory.Database().FindTableBySql(sql);
                var JsonData = new
                {
                    costtime = CommonHelper.TimerEnd(watch),
                    workOrd = dtWorkOrd
                };
                return Content(JsonData.ToJson());

            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }
        [LoginAuthorize]
        public ActionResult SetSgqk(string KeyValue, string createdate)
        {
            string strJson = "";
            string tsql = string.Format(@"select top 1 * from MFG_SCLH where id='{0}'", KeyValue);
            DataTable vdt = DataFactory.Database().FindTableBySql(tsql);
            List<MFG_SCLHSub> lsg = DataFactory.Database().FindList<MFG_SCLHSub>(" and mainid='" + KeyValue + "' order by wo asc,CONVERT(int, gx) asc ");
            if (lsg.Count > 0)
            {
                DateTime createDate = Convert.ToDateTime(createdate);
                string startDate = vdt.Rows[0]["sarttime"].ToString();
                string endDate = vdt.Rows[0]["endtime"].ToString();
                for (int i = 0; i < lsg.Count; i++)
                {

                    if (lsg[i].gx != "" && lsg[i].gx != "&nbsp;")
                    {
                        string sql = "";
                        string gx = lsg[i].gx;
                        string scxap = lsg[i].scxap;
                        sql = string.Format(@"select sum(进出数量) as 结存 from PMC_WIP进出登记记录 a
 left join PMC_WIP生产计划 b on a.生产计划ID = b.生产计划ID
 where b.工单号 = '{0}' and b.工序 = '{1}' and b.产品型号 = '{2}' and (登记类型 = '入' or 登记类型 = '交班' ) and (登记时间 between '{3} 08:30:00' and  '{4} 08:30:00')  and 设备编号 =(select top 1 sbbh from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where devicedesc= '{5}')", lsg[i].wo, gx, lsg[i].pc, startDate, endDate, scxap);

                        DataTable dt = DataFactory.Database().FindTableBySql(sql);
                        if (DataHelper.IsExistRows(dt))
                        {
                            lsg[i].sjsl = Convert.ToInt32(dt.Rows[0][0].ToString() == "" ? "0" : dt.Rows[0][0].ToString());
                            lsg[i].sjwipkc = Convert.ToInt32(dt.Rows[0][0].ToString() == "" ? "0" : dt.Rows[0][0].ToString());
                        }

                       
                           
                        if (lsg[i].sjsl == 0 && lsg[i].sjwipkc == 0 && lsg[i].gx == "10")
                        {
                            if (lsg[i].scxap == "数控车（370-1）")
                            {
                                gx = "20";
                                scxap = "数控车（DMC）";
                            }
                            else if (lsg[i].scxap == "数控车（370-2）")
                            {
                                gx = "20";
                                scxap = "数控车（津上）";
                            }
                            else if (lsg[i].scxap == "数控车（370-3）")
                            {
                                gx = "20";
                                scxap = "数控车（270）";
                            }

                            else if (lsg[i].scxap == "数控车（DMC）")
                            {
                                gx = "20";
                                scxap = "数控车（370-1）";
                            }
                            else if (lsg[i].scxap == "数控车（津上）")
                            {
                                gx = "20";
                                scxap = "数控车（370-2）";
                            }
                            else if (lsg[i].scxap == "数控车（270）")
                            {
                                gx = "20";
                                scxap = "数控车（370-3）";
                            }
                            sql = string.Format(@"select sum(进出数量) as 结存 from PMC_WIP进出登记记录 a
 left join PMC_WIP生产计划 b on a.生产计划ID = b.生产计划ID
 where b.工单号 = '{0}' and b.工序 = '{1}' and b.产品型号 = '{2}' and (登记类型 = '入' or 登记类型 = '交班' ) and (登记时间 between '{3} 08:30:00' and  '{4} 08:30:00')  and 设备编号 =(select top 1 sbbh from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where devicedesc= '{5}')", lsg[i].wo, gx, lsg[i].pc, startDate, endDate, scxap);
                            DataTable dt2 = DataFactory.Database().FindTableBySql(sql);
                            if (DataHelper.IsExistRows(dt2))
                            {
                                lsg[i].sjsl = Convert.ToInt32(dt2.Rows[0][0].ToString() == "" ? "0" : dt2.Rows[0][0].ToString());
                                lsg[i].sjwipkc = Convert.ToInt32(dt2.Rows[0][0].ToString() == "" ? "0" : dt2.Rows[0][0].ToString());
                            }
                        }
                        

                        int bccn = 0;
                        string sqlMax = string.Format(@"select top 1 cl from pmc_最大产量表 where pc='{0}' and gx='{1}' and sb ='{2}' order by cl desc", lsg[i].pc, gx, scxap);
                        DataTable dtMax = DataFactory.Database().FindTableBySql(sqlMax);
                        if (dtMax.Rows.Count > 0)
                        {
                            bccn = Convert.ToInt32(dtMax.Rows[0][0].ToString() == "" ? "0" : dtMax.Rows[0][0].ToString());
                        }
                        else
                        {
                            string sqlEDBC = string.Format(@"select cast(isnull(
((select top 1 isnull(ProdTime,1)+isnull( MeZJTime,0)  FROM [10.2.50.27].MYOA.dbo.T_Me_ProcessingData m
left join [10.2.50.27].MYOA.dbo.T_Me_Device b on m.device=b.device
 where  m.mecode='{0}'  and m.menum='{1}' and b.devicedesc='{2}' and m.marks='1'	order by m.ID DESC))
,0) as float) as edcl", lsg[i].pc, gx, scxap);
                            DataTable dtEDBC = DataFactory.Database().FindTableBySql(sqlEDBC);

                            if (dtEDBC.Rows[0]["edcl"].ToString() == "0")
                            {
                                bccn = 0;
                            }
                            else
                            {
                                bccn = Convert.ToInt32( 8 / Convert.ToDouble(dtEDBC.Rows[0]["edcl"]));
                            }

                           // bccn = Convert.ToInt32(dtEDBC.Rows[0][0].ToString() == "" ? "0" : dtEDBC.Rows[0][0].ToString());
                        }


                        lsg[i].bccn = bccn;
                    }
                    string ygt = string.Format(@" select * from PMC_WIP生产计划 where 工单号='{0}'order by CONVERT(int,工序) asc", lsg[i].wo);
                    DataTable stg = DataFactory.Database().FindTableBySql(ygt);
                    if (stg.Rows.Count > 0)
                    {
                        lsg[i].yqsl = Convert.ToInt32(stg.Rows[0]["工单总量"]);

                        lsg[i].cy = lsg[i].sjwipkc - lsg[i].wipyjkc;
                        if (lsg[i].cy == null)
                        {
                            lsg[i].cy = 0;
                        }
                    }

                }
                strJson = lsg.ToJson();
            }
            return Content(strJson);
        }
        [LoginAuthorize]
        public ActionResult SetAqqk(string KeyValue)
        {
            string strJson = "";
            List<MFG_SCLHSubRemark> lsg = DataFactory.Database().FindList<MFG_SCLHSubRemark>(" and mainid='" + KeyValue + "' order by idx ");
            if (lsg.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);
        }


        public ActionResult BIndSHow(string sb, string pc, string gx)
        {
            string bccn = "";
            string ssq = string.Format(@"select top 1 cl from pmc_最大产量表 where pc='{0}' and gx='{1}' and sb ='{2}' order by cl desc", pc, gx, sb);
            DataTable dt3 = DataFactory.Database().FindTableBySql(ssq);
            if (dt3.Rows.Count > 0)
            {
                bccn = Convert.ToInt32(dt3.Rows[0][0].ToString() == "" ? "0" : dt3.Rows[0][0].ToString()).ToString();
            }
            else
            {
                string sssq = string.Format(@"select cast(isnull(
((select top 1 isnull(ProdTime,1)+isnull( MeZJTime,0) FROM [10.2.50.27].MYOA.dbo.T_Me_ProcessingData m
left join [10.2.50.27].MYOA.dbo.T_Me_Device b on m.device=b.device
 where  m.mecode='{0}'  and m.menum='{1}' and b.devicedesc='{2}' and m.marks='1'	order by m.ID DESC))
,0) as float) as edcl", pc, gx, sb);
                DataTable dst3 = DataFactory.Database().FindTableBySql(sssq);
                if (dst3.Rows[0]["edcl"].ToString() == "0")
                {
                    bccn = "0";
                }
                else
                {
                    bccn = Convert.ToInt32((8 / Convert.ToDouble(dst3.Rows[0]["edcl"]))).ToString();
                }

            }

            return Content(new JsonMessage { Success = true, Code = "1", Message = bccn }.ToString());
        }
        public ActionResult SetWIPJC(string gdh, string gx, string cpxh)
        {
            string sql = string.Format(@"select sum(进出数量) as 结存 from PMC_WIP进出登记记录 a
 left join PMC_WIP生产计划 b on a.生产计划ID = b.生产计划ID
 where b.工单号 = '{0}' and b.工序 = '{1}' and b.产品型号 = '{2}'", gdh, gx, cpxh);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            string strJson = "0";
            if (DataHelper.IsExistRows(dt))
            {
                strJson = dt.Rows[0][0].ToString();
            }
            return Content(strJson);
        }

        public ActionResult SetPCL(string gdh, string gx, string cpxh, string pbl, string sb)
        {
            string strJson = "0";
            string sql = string.Format(@"select top 1 S_MRPCL,S_MRBC from Base_SCJGD where s_cpjm='{0}' and s_jgd='{1}' and s_gx='{2}' and S_SB like '%{3}%'", cpxh, gdh, gx, sb);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            string xl = "";//设备排产效率
            if (DataHelper.IsExistRows(dt))
            {
                int bc = Convert.ToInt32(dt.Rows[0]["S_MRPCL"].ToString());
                int jb = Convert.ToInt32(dt.Rows[0]["S_MRBC"].ToString());
                int ljz = bc * jb;//理论总数

                if (ljz == 0)
                {
                    xl = "0";
                }
                else
                {
                    xl = Convert.ToInt32(Convert.ToDouble(pbl) / ljz * 100).ToString();//设备排产效率
                }
            }
            else
            {
                xl = "未排产";
            }
            strJson = xl;
            return Content(strJson);
        }

        public ActionResult Copy(string KeyValue)
        {
            string strJson = "";
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            if (!string.IsNullOrEmpty(KeyValue))
            {
                MFG_SCLH Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                Oldentity.sarttime = DateTime.Now.ToString("yyyy-MM-dd");
                Oldentity.endtime = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
                Oldentity.Create();
                repositoryfactory.Repository().Insert(Oldentity);
                strJson = Oldentity.id;
                List<MFG_SCLHSub> entitySon = DataFactory.Database().FindListBySql<MFG_SCLHSub>("select * from MFG_SCLHSub where mainid='" + KeyValue + "' order by idx");
                foreach (MFG_SCLHSub sg in entitySon)
                {
                    sg.Create();
                    sg.mainid = Oldentity.id;
                    sg.idx = entitySon.IndexOf(sg);
                    database.Insert<MFG_SCLHSub>(sg, isOpenTrans);
                }
                List<MFG_SCLHSubRemark> entitySonAq = DataFactory.Database().FindListBySql<MFG_SCLHSubRemark>("select * from MFG_SCLHSubRemark where mainid='" + KeyValue + "' order by idx");
                foreach (MFG_SCLHSubRemark sg in entitySonAq)
                {
                    if (sg.nr != "" && sg.nr != "&nbsp;" && sg.nr != null)
                    {
                        sg.Create();
                        sg.mainid = Oldentity.id;
                        sg.idx = entitySonAq.IndexOf(sg);
                        database.Insert<MFG_SCLHSubRemark>(sg, isOpenTrans);
                    }
                }
                database.Commit();
            }
            var JsonData = new
            {
                rows = strJson,
            };
            return Content(JsonData.ToJson());
        }
        public ActionResult SetFormNew(string createdate)
        {
            string sql = "select top 1 id from MFG_SCLH where createdate < '" + createdate + "' order by createdate desc";
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            var JsonData = new
            {
                rows = dt.Rows[0][0].ToString(),
            };
            return Content(JsonData.ToJson());
        }

        public ActionResult SHowMoney(string KeyValue)
        {
            string sql = "select top 1 * from MFG_SCLH where id ='" + KeyValue + "'";
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            string sqlYl = string.Format(@"select 预计盈利=isnull(sum(isnull(预计盈利,0))* 0.83-(cast(
cast((select Code from Base_DataDictionaryDetail where fullname = '利润值') as decimal(9, 2))/26
 as decimal(9,2)))

,0),实际盈利=isnull(sum(isnull(实际盈利,0))* 0.83-(cast(
cast((select Code from Base_DataDictionaryDetail where fullname = '利润值') as decimal(9, 2))/26
 as decimal(9,2)))

,0) from (
select *,预计盈利=(计划数量*dj),实际盈利=(实际数量*dj) from (


select pc,sum(yqsl) as 计划数量,(select sum(进出数量) as 结存 from PMC_WIP进出登记记录 a
 left join PMC_WIP生产计划 b on a.生产计划ID = b.生产计划ID
 where b.工单号 =wo and b.工序 =gx and b.产品型号 =pc and  (登记类型 = '入'  or 登记类型 = '交班' )  and 设备编号 =(select top 1 sbbh from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where devicedesc= scxap) and (登记时间 between '{0} 08:30:00' and  '{1} 08:30:00')
) as 实际数量,dj=(select top 1 totalprices from Base_Saler where year(OrdDate) = YEAR(GETDATE())
and itemnum = a.pc
order by orddate desc) from MFG_SCLHSub a where mainid = '" + dt.Rows[0]["id"].ToString() + @"' and gx='40'
group by pc,scxap,wo,gx
) as t
) as m", dt.Rows[0]["sarttime"].ToString(), dt.Rows[0]["endtime"].ToString());
            DataTable dts = DataFactory.Database().FindTableBySql(sqlYl);
            string yj = Convert.ToInt32(dts.Rows[0][0]).ToString("###,###");
            double ssj = 0;
            if (Convert.ToInt32(dts.Rows[0][1]) == 0)
            {
                ssj = 0;
            }
            else
            {
                ssj = Convert.ToDouble(Convert.ToInt32(dts.Rows[0][1]).ToString("###,###"));
            }

            if (ssj < 0)
            {
                ssj = 0;
            }
            var JsonData = new
            {
                yj = Convert.ToInt32(dts.Rows[0][0]).ToString("###,###"),
                sj = ssj
            };
            return Content(JsonData.ToJson());
        }



        public ActionResult SHowpc(string KeyValue)
        {
            string sql = "	update MFG_SCLHSub set pbl=NULL where pbl='N/A'  select sum( CONVERT(decimal, case when  REPLACE( pbl,'%','')>100 then '100' else REPLACE( pbl,'%','') end  ))/18 pcs from MFG_SCLHSub  where mainid='" + KeyValue + "'";
            DataTable dt = DataFactory.Database().FindTableBySql(sql);

            var JsonData = new
            {
                yj = dt.Rows[0]["pcs"].ToString(),
            };
            return Content(JsonData.ToJson());
        }

        public ActionResult SSCZJT()
        {
            return View();
        }
        public ActionResult selectF(string value, string createdate)
        {
            string sql = string.Format(@"  select *, datediff(HH,starttime,endtime) xs from MFG_SBCZ where 1=1 and starttime>='{1}' and typeName='{0}'", value, createdate);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            string num = "0";
            string txs = "";
            if (dt.Rows.Count > 0)
            {
                num = dt.Rows[0]["xs"].ToString();
                txs = dt.Rows[0]["states"].ToString();
            }
            var JsonData = new
            {
                rows = num,
                tsx = txs
            };
            return Content(JsonData.ToJson());
        }
        //上传文件发送邮件
        public ActionResult Email(string KeyValue, string createdate)
        {
            List<string> emails = new List<string>();
            emails.Add("kyle.sun@herm-archer.com");
            emails.Add("liufu.pan@herm-archer.com");
            emails.Add("dongfei.cai@herm-archer.com");
            emails.Add("mike.wang@herm-archer.com");
            emails.Add("bing.xie@herm-archer.com");
            emails.Add("peter.tang@herm-archer.com");
            emails.Add("judy.sheng@herm-archer.com");
            emails.Add("lingxian.shen@herm-archer.com");
            emails.Add("allan.zhu@herm-archer.com");
           
            string gridtableStyle = @"font-family: verdana,arial,sans-serif;
                          font-size:15px;
                          color:#333333;
                          border-width: 1px;
                          border-color: #666666;
                          border-collapse: collapse;";
            string thStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #97CBFF;";
            string thREDStyle = @"border-width: 1px;
                        padding: 8px;
                        color:white;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #FA8072;";
            string tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";
            StringBuilder sb = new StringBuilder();
            string sql = "select top 1 * from MFG_SCLH where createdate < '" + createdate + "' order by createdate desc";
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (DataHelper.IsExistRows(dt))
            {
                #region 昨日排产计划执行结果

                string sqlSubZR = "select *,isnull((select top 1 cl from pmc_最大产量表 where gx=gx and pc=pc and sb=scxap order by cl desc),1) bccn from MFG_SCLHSub where mainid = '" + dt.Rows[0]["id"].ToString() + "' ORDER BY IDX";
                DataTable dtSubZR = DataFactory.Database().FindTableBySql(sqlSubZR);
                if (DataHelper.IsExistRows(dtSubZR))
                {
                    string sqlYl = string.Format(@"select 预计盈利=isnull(sum(isnull(预计盈利,0))* 0.83-(cast(
cast((select Code from Base_DataDictionaryDetail where fullname = '利润值') as decimal(9, 2))/26
 as decimal(9,2)))

,0),实际盈利=isnull(sum(isnull(实际盈利,0))* 0.83-(cast(
cast((select Code from Base_DataDictionaryDetail where fullname = '利润值') as decimal(9, 2))/26
 as decimal(9,2)))

,0) from (
select *,预计盈利=(计划数量*dj),实际盈利=(实际数量*dj) from (


select pc,sum(yqsl) as 计划数量,(select sum(进出数量) as 结存 from PMC_WIP进出登记记录 a
 left join PMC_WIP生产计划 b on a.生产计划ID = b.生产计划ID
 where b.工单号 =wo and b.工序 =gx and b.产品型号 =pc and  (登记类型 = '入'  or 登记类型 = '交班' )  and 设备编号 =(select top 1 sbbh from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where devicedesc= scxap) and (登记时间 between '{0} 08:30:00' and  '{1} 08:30:00')
) as 实际数量,dj=(select top 1 totalprices from Base_Saler where year(OrdDate) = YEAR(GETDATE())
and itemnum = a.pc
order by orddate desc) from MFG_SCLHSub a where mainid = '" + dt.Rows[0]["id"].ToString() + @"' and gx='40'
group by pc,scxap,wo,gx
) as t
) as m", DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd"));
                    DataTable dtYL = DataFactory.Database().FindTableBySql(sqlYl);

                    sb.Append("<span style='color:red;font-weight:bold;text-align:left;font-size:20px;'>" + Convert.ToDateTime(dt.Rows[0]["createdate"].ToString()).ToString("yyyy年MM月dd日") + "排产计划执行结果</span></br>");
                    sb.Append("<table align=\"left\" style=\"" + gridtableStyle + "\">");
                    if (DataHelper.IsExistRows(dtYL))
                    {
                        sb.Append("<tr>");
                        sb.Append("<th style='" + thREDStyle + "'>预计盈利</th>");
                        sb.Append("<th style='" + thREDStyle + "'>¥" + Convert.ToInt32(dtYL.Rows[0][0]).ToString("###,###") + "</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("</tr>");
                        sb.Append("<tr>");
                        sb.Append("<th style='" + thREDStyle + "'>实际盈利</th>");
                        sb.Append("<th style='" + thREDStyle + "'>¥" + Convert.ToInt32(dtYL.Rows[0][1]).ToString("###,###") + "</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("</tr>");
                    }
                    sb.Append("<tr>");
                    sb.Append("<th style='" + thStyle + "'>工单</th>");
                    sb.Append("<th style='" + thStyle + "'>件码</th>");
                    sb.Append("<th style='" + thStyle + "'>工序</th>");
                    sb.Append("<th style='" + thStyle + "'>色标</th>");
                    sb.Append("<th style='" + thStyle + "'>设备</th>");
                    sb.Append("<th style='" + thStyle + "'>派工要求(班)</th>");
                    sb.Append("<th style='" + thStyle + "'>班产产能(件)</th>");
                    sb.Append("<th style='" + thStyle + "'>要求完成数量(件)</th>");
                    sb.Append("<th style='" + thStyle + "'>设备使用率</th>");
                    sb.Append("<th style='" + thStyle + "'>预计WIP库存</th>");
                    sb.Append("<th style='" + thStyle + "'>实际生产数量</th>");
                    sb.Append("<th style='" + thStyle + "'>实际WIP库存</th>");
                    sb.Append("<th style='" + thStyle + "'>差异</th>");
                    sb.Append("<th style='" + thStyle + "'>解释</th>");
                    sb.Append("<th style='" + thStyle + "'>责任人</th>");
                    sb.Append("<th style='" + thStyle + "'>计划排班</th>");
                    sb.Append("<th style='" + thStyle + "'>实际排班</th>");
                    sb.Append("</tr>");
                    string zrr = dtSubZR.Rows[0]["zrr"].ToString();
                    string zrdate = dtSubZR.Rows[0]["zrdate"].ToString();

                    for (int i = 0; i < dtSubZR.Rows.Count; i++)
                    {
                        if (dtSubZR.Rows[i]["gx"].ToString() != "" && dtSubZR.Rows[i]["gx"].ToString() != "&nbsp;")
                        {
                            if (dtSubZR.Rows[i]["gx"].ToString() == "30" && dtSubZR.Rows[i]["pc"].ToString() == "1M2646-00101")
                            {

                            }
                            string sqls = "";
                            if (dtSubZR.Rows[i]["gx"].ToString() == "4" || dtSubZR.Rows[i]["gx"].ToString() == "45" || dtSubZR.Rows[i]["gx"].ToString() == "5" || dtSubZR.Rows[i]["gx"].ToString() == "50")
                            {
                                sqls = string.Format(@"select sum(进出数量) as 结存 from PMC_WIP进出登记记录 a
 left join PMC_WIP生产计划 b on a.生产计划ID = b.生产计划ID
 where b.工单号 = '{0}' and b.工序 = '{1}' and b.产品型号 = '{2}' and  (登记类型 = '入'  or 登记类型 = '交班' )   and (登记时间 between '{3} 08:30:00' and  '{4} 08:30:00')", dtSubZR.Rows[i]["wo"], dtSubZR.Rows[i]["gx"], dtSubZR.Rows[i]["pc"], dt.Rows[0]["sarttime"].ToString(), dt.Rows[0]["endtime"].ToString());
                            }
                            else
                            {
                                sqls = string.Format(@"select sum(进出数量) as 结存 from PMC_WIP进出登记记录 a
 left join PMC_WIP生产计划 b on a.生产计划ID = b.生产计划ID
 where b.工单号 = '{0}' and b.工序 = '{1}' and b.产品型号 = '{2}' and  (登记类型 = '入'  or 登记类型 = '交班' )  and 设备编号 =(select top 1 sbbh from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where devicedesc= '{5}') and (登记时间 between '{3} 08:30:00' and  '{4} 08:30:00')", dtSubZR.Rows[i]["wo"], dtSubZR.Rows[i]["gx"], dtSubZR.Rows[i]["pc"], dt.Rows[0]["sarttime"].ToString(), dt.Rows[0]["endtime"].ToString(), dtSubZR.Rows[i]["scxap"].ToString());
                            }

                            DataTable dtt = DataFactory.Database().FindTableBySql(sqls);
                            if (DataHelper.IsExistRows(dtt))
                            {
                                dtSubZR.Rows[i]["sjsl"] = Convert.ToInt32(dtt.Rows[0][0].ToString() == "" ? "0" : dtt.Rows[0][0].ToString());
                            }

                            string sql1 = string.Format(@"select sum(进出数量) as 结存 from PMC_WIP进出登记记录 a
 left join PMC_WIP生产计划 b on a.生产计划ID = b.生产计划ID
 where b.工单号 = '{0}' and b.工序 = '{1}' and b.产品型号 = '{2}'", dtSubZR.Rows[i]["wo"].ToString(), dtSubZR.Rows[i]["gx"].ToString(), dtSubZR.Rows[i]["pc"].ToString());
                            DataTable dt1 = DataFactory.Database().FindTableBySql(sql1);
                            if (DataHelper.IsExistRows(dt1))
                            {
                                dtSubZR.Rows[i]["sjwipkc"] = Convert.ToInt32(dt1.Rows[0][0].ToString() == "" ? "0" : dt1.Rows[0][0].ToString());
                            }
                            dtSubZR.Rows[i]["cy"] = Convert.ToInt32(dtSubZR.Rows[i]["sjsl"]) - Convert.ToInt32(dtSubZR.Rows[i]["yqsl"]);
                        }
                        sb.Append("<tr>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["wo"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["pc"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["gx"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'><span style='vertical-align:middle;height:60%;background-color:" + dtSubZR.Rows[i]["color"].ToString() + "'>色标</span></td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["scxap"].ToString() + "</td>");
                        //sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["sccpybc"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["sccpybc"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["bccn"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["yqsl"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["pbl"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["wipyjkc"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["sjsl"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["sjwipkc"].ToString() + "</td>");





                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["cy"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["js"].ToString() + "</td>");
                        if (dtSubZR.Rows[i]["zrr"].ToString() != "" && dtSubZR.Rows[i]["zrr"].ToString() != "&nbsp;")
                        {
                            sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["zrr"].ToString() + "</td>");
                        }
                        else
                        {
                            sb.Append("<td style='" + tdStyle + "'>同上</td>");
                        }
                        //if (dtSubZR.Rows[i]["zrdate"].ToString() != "" && dtSubZR.Rows[i]["zrdate"].ToString() != "&nbsp;")
                        //{
                        //    sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dtSubZR.Rows[i]["zrdate"].ToString()).ToString("yyyy年MM月dd日") + "</td>");
                        //}
                        //else
                        //{
                        //    sb.Append("<td style='" + tdStyle + "'>同上</td>");
                        //}
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["jhpb"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["sjpb"].ToString() + "</td>");
                        //sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dtSubZR.Rows[i]["zrdate"].ToString() == "" ? zrdate : dtSubZR.Rows[i]["zrdate"].ToString()).ToShortDateString() + "</td>");
                        sb.Append("</tr>");
                    }
                }


                sb.Append("</table>");
                #endregion

                #region 昨日特殊要求事项执行结果

                sb.Append("<table align=\"left\" style=\"" + gridtableStyle + "\">");
                sb.Append("<tr><td><span style='color:red;font-weight:bold;text-align:left;font-size:20px;'>" + Convert.ToDateTime(dt.Rows[0]["createdate"].ToString()).ToString("yyyy年MM月dd日") + "特殊要求事项执行结果</span></td></tr>");
                sb.Append("<tr>");
                sb.Append("<th style='" + thStyle + "'>内容</th>");
                sb.Append("<th style='" + thStyle + "'>责任人</th>");
                sb.Append("<th style='" + thStyle + "'>日期</th>");
                sb.Append("<th style='" + thStyle + "'>执行结果</th>");
                sb.Append("</tr>");
                string sqlSubRemarkZR = "select * from MFG_SCLHSubRemark where mainid = '" + dt.Rows[0]["id"].ToString() + "' ORDER BY IDX";
                DataTable dtSubRemarkZR = DataFactory.Database().FindTableBySql(sqlSubRemarkZR);
                if (DataHelper.IsExistRows(dtSubRemarkZR))
                {
                    for (int i = 0; i < dtSubRemarkZR.Rows.Count; i++)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubRemarkZR.Rows[i]["nr"].ToString() + "</td>");
                        if (dtSubRemarkZR.Rows[i]["zrrR"].ToString() != "" && dtSubRemarkZR.Rows[i]["zrrR"].ToString() != "&nbsp;")
                        {
                            sb.Append("<td style='" + tdStyle + "'>" + dtSubRemarkZR.Rows[i]["zrrR"].ToString() + "</td>");
                        }
                        else
                        {
                            sb.Append("<td style='" + tdStyle + "'>同上</td>");
                        }
                        if (dtSubRemarkZR.Rows[i]["zrdateR"].ToString() != "" && dtSubRemarkZR.Rows[i]["zrdateR"].ToString() != "&nbsp;")
                        {
                            sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dtSubRemarkZR.Rows[i]["zrdateR"].ToString()).ToString("yyyy年MM月dd日") + "</td>");
                        }
                        else
                        {
                            sb.Append("<td style='" + tdStyle + "'>同上</td>");
                        }
                        //sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dtSubRemarkZR.Rows[i]["zrdate"].ToString() == "" ? "" : dtSubRemarkZR.Rows[i]["zrdate"].ToString()).ToShortDateString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubRemarkZR.Rows[i]["zxjg"].ToString() + "</td>");
                        sb.Append("</tr>");
                    }
                }
                sb.Append("</table>");
                #endregion

                #region 今日排产计划执行结果

                sb.Append("<table align=\"left\" style=\"" + gridtableStyle + "\">");
                sb.Append("<tr><td><span style='color:red;font-weight:bold;text-align:left;font-size:20px;'>" + Convert.ToDateTime(createdate).ToString("yyyy年MM月dd日") + "排产计划</span></td></tr>");
                sb.Append("<tr>");
                sb.Append("<th style='" + thStyle + "'>工单</th>");
                sb.Append("<th style='" + thStyle + "'>件码</th>");
                sb.Append("<th style='" + thStyle + "'>工序</th>");
                sb.Append("<th style='" + thStyle + "'>色标</th>");
                sb.Append("<th style='" + thStyle + "'>设备</th>");
                sb.Append("<th style='" + thStyle + "'>派工要求(班)</th>");
                sb.Append("<th style='" + thStyle + "'>班产产能(件)</th>");
                sb.Append("<th style='" + thStyle + "'>要求完成数量(件)</th>");
                sb.Append("<th style='" + thStyle + "'>设备使用率</th>");
                sb.Append("<th style='" + thStyle + "'>预计WIP库存</th>");
                sb.Append("<th style='" + thStyle + "'>实际生产数量</th>");
                sb.Append("<th style='" + thStyle + "'>实际WIP库存</th>");
                sb.Append("<th style='" + thStyle + "'>差异</th>");
                sb.Append("<th style='" + thStyle + "'>解释</th>");
                sb.Append("<th style='" + thStyle + "'>责任人</th>");
                sb.Append("<th style='" + thStyle + "'>计划排班</th>");
                sb.Append("<th style='" + thStyle + "'>实际排班</th>");
                sb.Append("</tr>");
                sqlSubZR = "select *,isnull((select top 1 cl from pmc_最大产量表 where gx=gx and pc=pc and sb=scxap order by cl desc),1) bccn from MFG_SCLHSub where mainid = '" + KeyValue + "' ORDER BY IDX";
                dtSubZR = DataFactory.Database().FindTableBySql(sqlSubZR);
                if (DataHelper.IsExistRows(dtSubZR))
                {
                    string zrr = dtSubZR.Rows[0]["zrr"].ToString();
                    string zrdate = dtSubZR.Rows[0]["zrdate"].ToString();
                    for (int i = 0; i < dtSubZR.Rows.Count; i++)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["wo"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["pc"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["gx"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'><span style='vertical-align:middle;height:60%;background-color:" + dtSubZR.Rows[i]["color"].ToString() + "'>色标</span></td>");


                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["scxap"].ToString() + "</td>");
                        //sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["sccpybc"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["sccpybc"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["bccn"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["yqsl"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["pbl"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["wipyjkc"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["sjsl"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["sjwipkc"].ToString() + "</td>");





                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["cy"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["js"].ToString() + "</td>");
                        if (dtSubZR.Rows[i]["zrr"].ToString() != "" && dtSubZR.Rows[i]["zrr"].ToString() != "&nbsp;")
                        {
                            sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["zrr"].ToString() + "</td>");
                        }
                        else
                        {
                            sb.Append("<td style='" + tdStyle + "'>同上</td>");
                        }
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["jhpb"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["sjpb"].ToString() + "</td>");

                        sb.Append("</tr>");
                    }
                }
                string ssql = "select top 1 * from MFG_SCLH where createdate < '" + Convert.ToDateTime(createdate).AddDays(1).ToString("yyyy-MM-dd") + "' order by createdate desc";
                DataTable dst = DataFactory.Database().FindTableBySql(ssql);
                string sqlY2 = string.Format(@"select 预计盈利=isnull(sum(isnull(预计盈利,0))* 0.83-(cast(
cast((select Code from Base_DataDictionaryDetail where fullname = '利润值') as decimal(9, 2))/26
 as decimal(9,2)))

,0),实际盈利=isnull(sum(isnull(实际盈利,0))* 0.83-(cast(
cast((select Code from Base_DataDictionaryDetail where fullname = '利润值') as decimal(9, 2))/26
 as decimal(9,2)))

,0) from (
select *,预计盈利=(计划数量*dj),实际盈利=(实际数量*dj) from (


select pc,sum(yqsl) as 计划数量,(select sum(进出数量) as 结存 from PMC_WIP进出登记记录 a
 left join PMC_WIP生产计划 b on a.生产计划ID = b.生产计划ID
 where b.工单号 =wo and b.工序 =gx and b.产品型号 =pc and  (登记类型 = '入'  or 登记类型 = '交班' )  and 设备编号 =(select top 1 sbbh from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where devicedesc= scxap) and (登记时间 between '{0} 08:30:00' and  '{1} 08:30:00')
) as 实际数量,dj=(select top 1 totalprices from Base_Saler where year(OrdDate) = YEAR(GETDATE())
and itemnum = a.pc
order by orddate desc) from MFG_SCLHSub a where mainid = '" + dst.Rows[0]["id"].ToString() + @"' and gx='40'
group by pc,scxap,wo,gx
) as t
) as m", DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd"));
                DataTable dtYL2 = DataFactory.Database().FindTableBySql(sqlY2);
                if (DataHelper.IsExistRows(dtYL2))
                {
                    sb.Append("<tr>");
                    sb.Append("<th style='" + thREDStyle + "'>预计盈利</th>");
                    sb.Append("<th style='" + thREDStyle + "'>¥" + Convert.ToInt32(dtYL2.Rows[0][0]).ToString("###,###") + "</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("</tr>");
                    sb.Append("<tr>");
                    sb.Append("<th style='" + thREDStyle + "'>实际盈利</th>");
                    sb.Append("<th style='" + thREDStyle + "'>暂无</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                    sb.Append("</tr>");
                }
                sb.Append("</table>");
                #endregion

                #region 今日特殊要求事项执行结果

                sb.Append("<br/><br/><br/><br/><table align=\"left\" style=\"" + gridtableStyle + "\">");
                sb.Append("<tr><td><span style='color:red;font-weight:bold;text-align:left;font-size:20px;'>" + Convert.ToDateTime(createdate).ToString("yyyy年MM月dd日") + "特殊要求事项</span></td></tr>");
                sb.Append("<tr>");
                sb.Append("<th style='" + thStyle + "'>内容</th>");
                sb.Append("<th style='" + thStyle + "'>责任人</th>");
                sb.Append("<th style='" + thStyle + "'>日期</th>");
                sb.Append("<th style='" + thStyle + "'>执行结果</th>");
                sb.Append("</tr>");
                sqlSubRemarkZR = "select * from MFG_SCLHSubRemark where mainid = '" + KeyValue + "' ORDER BY IDX";
                dtSubRemarkZR = DataFactory.Database().FindTableBySql(sqlSubRemarkZR);
                if (DataHelper.IsExistRows(dtSubRemarkZR))
                {
                    for (int i = 0; i < dtSubRemarkZR.Rows.Count; i++)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubRemarkZR.Rows[i]["nr"].ToString() + "</td>");
                        if (dtSubRemarkZR.Rows[i]["zrrR"].ToString() != "" && dtSubRemarkZR.Rows[i]["zrrR"].ToString() != "&nbsp;")
                        {
                            sb.Append("<td style='" + tdStyle + "'>" + dtSubRemarkZR.Rows[i]["zrrR"].ToString() + "</td>");
                        }
                        else
                        {
                            sb.Append("<td style='" + tdStyle + "'>同上</td>");
                        }
                        if (dtSubRemarkZR.Rows[i]["zrdateR"].ToString() != "" && dtSubRemarkZR.Rows[i]["zrdateR"].ToString() != "&nbsp;")
                        {
                            sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dtSubRemarkZR.Rows[i]["zrdateR"].ToString()).ToString("yyyy年MM月dd日") + "</td>");
                        }
                        else
                        {
                            sb.Append("<td style='" + tdStyle + "'>同上</td>");
                        }
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubRemarkZR.Rows[i]["zxjg"].ToString() + "</td>");
                        sb.Append("</tr>");
                    }
                }

                sb.Append("</table>");
                #endregion

                #region 明日排产计划执行结果

                sb.Append("<table align=\"left\" style=\"" + gridtableStyle + "\">");
                sb.Append("<tr><td><span style='color:red;font-weight:bold;text-align:left;font-size:20px;'>" + Convert.ToDateTime(createdate).AddDays(+1).ToString("yyyy年MM月dd日") + "排产计划</span></td></tr>");
                sb.Append("<tr>");
                sb.Append("<th style='" + thStyle + "'>工单</th>");
                sb.Append("<th style='" + thStyle + "'>件码</th>");
                sb.Append("<th style='" + thStyle + "'>工序</th>");
                sb.Append("<th style='" + thStyle + "'>色标</th>");
                sb.Append("<th style='" + thStyle + "'>设备</th>");
                sb.Append("<th style='" + thStyle + "'>派工要求(班)</th>");
                sb.Append("<th style='" + thStyle + "'>班产产能(件)</th>");
                sb.Append("<th style='" + thStyle + "'>要求完成数量(件)</th>");
                sb.Append("<th style='" + thStyle + "'>设备使用率</th>");
                sb.Append("<th style='" + thStyle + "'>预计WIP库存</th>");
                sb.Append("<th style='" + thStyle + "'>实际生产数量</th>");
                sb.Append("<th style='" + thStyle + "'>实际WIP库存</th>");
                sb.Append("<th style='" + thStyle + "'>差异</th>");
                sb.Append("<th style='" + thStyle + "'>解释</th>");
                sb.Append("<th style='" + thStyle + "'>责任人</th>");
                sb.Append("<th style='" + thStyle + "'>计划排班</th>");
                sb.Append("<th style='" + thStyle + "'>实际排班</th>");
                sb.Append("</tr>");
                sqlSubZR = "select *,isnull((select top 1 cl from pmc_最大产量表 where gx=gx and pc=pc and sb=scxap order by cl desc),1) bccn from MFG_SCLHSub where  mainid=(select top 1 id from MFG_SCLH where   CONVERT(varchar(100), createdate, 23) > '" + Convert.ToDateTime(createdate).ToString("yyyy-MM-dd") + "' order by createdate ASC)order by createdate ASC";
                dtSubZR = DataFactory.Database().FindTableBySql(sqlSubZR);
                if (DataHelper.IsExistRows(dtSubZR))
                {
                    string zrr = dtSubZR.Rows[0]["zrr"].ToString();
                    string zrdate = dtSubZR.Rows[0]["zrdate"].ToString();
                    for (int i = 0; i < dtSubZR.Rows.Count; i++)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["wo"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["pc"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["gx"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'><span style='vertical-align:middle;height:60%;background-color:" + dtSubZR.Rows[i]["color"].ToString() + "'>色标</span></td>");


                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["scxap"].ToString() + "</td>");
                        //sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["sccpybc"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["sccpybc"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["bccn"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["yqsl"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["pbl"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["wipyjkc"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["sjsl"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["sjwipkc"].ToString() + "</td>");





                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["cy"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["js"].ToString() + "</td>");
                        if (dtSubZR.Rows[i]["zrr"].ToString() != "" && dtSubZR.Rows[i]["zrr"].ToString() != "&nbsp;")
                        {
                            sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["zrr"].ToString() + "</td>");
                        }
                        else
                        {
                            sb.Append("<td style='" + tdStyle + "'>同上</td>");
                        }
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["jhpb"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["sjpb"].ToString() + "</td>");

                        sb.Append("</tr>");
                    }
                }
                string ssqls = "select top 1 * from MFG_SCLH where   CONVERT(varchar(100), createdate, 23) > '" + Convert.ToDateTime(createdate).ToString("yyyy-MM-dd") + "' order by createdate ASC";
                DataTable dsts = DataFactory.Database().FindTableBySql(ssqls);
                if (dsts.Rows.Count > 0)
                {


                    string sqlY2s = string.Format(@"select 预计盈利=isnull(sum(isnull(预计盈利,0))* 0.83-(cast(
cast((select Code from Base_DataDictionaryDetail where fullname = '利润值') as decimal(9, 2))/26
 as decimal(9,2)))

,0),实际盈利=isnull(sum(isnull(实际盈利,0))* 0.83-(cast(
cast((select Code from Base_DataDictionaryDetail where fullname = '利润值') as decimal(9, 2))/26
 as decimal(9,2)))

,0) from (
select *,预计盈利=(计划数量*dj),实际盈利=(实际数量*dj) from (


select pc,sum(yqsl) as 计划数量,(select sum(进出数量) as 结存 from PMC_WIP进出登记记录 a
 left join PMC_WIP生产计划 b on a.生产计划ID = b.生产计划ID
 where b.工单号 =wo and b.工序 =gx and b.产品型号 =pc and  (登记类型 = '入'  or 登记类型 = '交班' )  and 设备编号 =(select top 1 sbbh from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where devicedesc= scxap) and (登记时间 between '{0} 08:30:00' and  '{1} 08:30:00')
) as 实际数量,dj=(select top 1 totalprices from Base_Saler where year(OrdDate) = YEAR(GETDATE())
and itemnum = a.pc
order by orddate desc) from MFG_SCLHSub a where mainid = '" + dsts.Rows[0]["id"].ToString() + @"' and gx='40'
group by pc,scxap,wo,gx
) as t
) as m", DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd"));
                    DataTable dtYL2s = DataFactory.Database().FindTableBySql(sqlY2s);
                    if (DataHelper.IsExistRows(dtYL2s))
                    {
                        sb.Append("<tr>");
                        sb.Append("<th style='" + thREDStyle + "'>预计盈利</th>");
                        sb.Append("<th style='" + thREDStyle + "'>¥" + Convert.ToInt32(dtYL2s.Rows[0][0]).ToString("###,###") + "</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("</tr>");
                        sb.Append("<tr>");
                        sb.Append("<th style='" + thREDStyle + "'>实际盈利</th>");
                        sb.Append("<th style='" + thREDStyle + "'>暂无</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("<th style='" + thREDStyle + "'>--</th>");
                        sb.Append("</tr>");
                    }
                    sb.Append("</table><br/><br/>");
                    #endregion

                    #region 明日特殊要求事项执行结果

                    sb.Append("<br/><br/><br/><br/><table align=\"left\" style=\"" + gridtableStyle + "\">");
                    sb.Append("<tr><td><span style='color:red;font-weight:bold;text-align:left;font-size:20px;'>" + Convert.ToDateTime(createdate).AddDays(+1).ToString("yyyy年MM月dd日") + "特殊要求事项</span></td></tr>");
                    sb.Append("<tr>");
                    sb.Append("<th style='" + thStyle + "'>内容</th>");
                    sb.Append("<th style='" + thStyle + "'>责任人</th>");
                    sb.Append("<th style='" + thStyle + "'>日期</th>");
                    sb.Append("<th style='" + thStyle + "'>执行结果</th>");
                    sb.Append("</tr>");
                    sqlSubRemarkZR = "select * from MFG_SCLHSubRemark where mainid = '" + dsts.Rows[0]["id"].ToString() + "' ORDER BY IDX";
                    dtSubRemarkZR = DataFactory.Database().FindTableBySql(sqlSubRemarkZR);
                    if (DataHelper.IsExistRows(dtSubRemarkZR))
                    {
                        for (int i = 0; i < dtSubRemarkZR.Rows.Count; i++)
                        {
                            sb.Append("<tr>");
                            sb.Append("<td style='" + tdStyle + "'>" + dtSubRemarkZR.Rows[i]["nr"].ToString() + "</td>");
                            if (dtSubRemarkZR.Rows[i]["zrrR"].ToString() != "" && dtSubRemarkZR.Rows[i]["zrrR"].ToString() != "&nbsp;")
                            {
                                sb.Append("<td style='" + tdStyle + "'>" + dtSubRemarkZR.Rows[i]["zrrR"].ToString() + "</td>");
                            }
                            else
                            {
                                sb.Append("<td style='" + tdStyle + "'>同上</td>");
                            }
                            if (dtSubRemarkZR.Rows[i]["zrdateR"].ToString() != "" && dtSubRemarkZR.Rows[i]["zrdateR"].ToString() != "&nbsp;")
                            {
                                sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dtSubRemarkZR.Rows[i]["zrdateR"].ToString()).ToString("yyyy年MM月dd日") + "</td>");
                            }
                            else
                            {
                                sb.Append("<td style='" + tdStyle + "'>同上</td>");
                            }
                            sb.Append("<td style='" + tdStyle + "'>" + dtSubRemarkZR.Rows[i]["zxjg"].ToString() + "</td>");
                            sb.Append("</tr>");
                        }
                    }
                    sb.Append("<tr><td><a href='http://localhost:8083/MFG/MFG_SCLH/Detail?KeyValue=" + KeyValue + "&createdate=" + Convert.ToDateTime(createdate).AddDays(+1) + "'>点击查看最新进展</a></td></tr>");
                    sb.Append("</table>");
                    #endregion
                }
            }
            string fileNewPath = ""; //文件拷贝的目标路径
            string name = "8D追踪进度表" + DateTime.Now.ToString("yyyyMMddhhmmss");
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\8D\" + name + ".xls";
            FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\8D追踪进度表.xls");
            fi.CopyTo(fileNewPath, true);

            //导出8D数据表
            StringBuilder sb8D = new StringBuilder(@"select ITEM72,ITEM23,ITEM62,ITEM4=(select top 1 UserName from [10.2.50.27].FlowProd.dbo.Mem_GenInf where MemID=ITEM4),ITEM61,
             CASE WHEN ITEM14='toD3' THEN '进行中' ELSE '' END AS 'D3',
             CASE WHEN ITEM14='toD4' THEN '进行中' ELSE '' END AS 'D3CEO审批',
  ITEM104 as 'D4预计完成',
             CASE WHEN ITEM14='D3CEO审批结束' THEN '进行中' ELSE '' END AS 'D4',
             CASE WHEN ITEM14='toD5' THEN '进行中' ELSE '' END AS 'D4CEO审批',
  ITEM108 as 'D5预计完成',
             CASE WHEN ITEM14='D4CEO审批结束' THEN '进行中' ELSE '' END AS 'D5',
             CASE WHEN ITEM14='toD6' THEN '进行中' ELSE '' END AS 'D5CEO审批',
  ITEM111 as 'D6预计完成',
             CASE WHEN ITEM14='D5CEO审批结束' THEN '进行中' ELSE '' END AS 'D6',
             CASE WHEN ITEM14='toD7' THEN '进行中' ELSE '' END AS 'D6CEO审批',
  ITEM120 as 'D7预计完成',
             CASE WHEN ITEM14='D6CEO审批结束' THEN '进行中' ELSE '' END AS 'D7',
  ITEM123 as 'D8预计完成',
             CASE WHEN ITEM14='toD8' THEN '进行中' ELSE '' END AS 'D8'
            from [10.2.50.27].FlowProd.dbo.ART00451385707330521_Ins WHERE ITEM14<>'作废' AND ITEM92 <> 'true' and item72<>'8D2021061104' and item72 <>'8D2020110252'");

            DataTable dt8DMain = DataFactory.Database().FindTableBySql(sb8D.ToString());

            for (int i = 0; i < dt8DMain.Rows.Count; i++)
            {
                StringBuilder ss = new StringBuilder(string.Format(@"select ITEM72,ITEM23,ITEM25,ITEM85,ITEM10,ITEM14, UserName=(select top 1 UserName from [10.2.50.27].FlowProd.dbo.Mem_GenInf where MemID=task.memid) ,task.RootID ,pInf.Name , task.EndTime as IsEnd, DATEADD(S, CAST(task.StartTime AS BIGINT) / 1000 + 8 * 3600,
                        '1970-01-01 00:00:00') StartTime , 
                   DATEADD(S, CAST(case when task.EndTime = '0' then null else task.EndTime end AS BIGINT) / 1000 + 8 * 3600, 
                         '1970-01-01 00:00:00') EndTime 
FROM    [10.2.50.27].FlowProd.dbo.Task task 
INNER JOIN [10.2.50.27].FlowProd.dbo.Pro_GenInf pInf ON pInf.ProID = task.ProID
    INNER JOIN ( SELECT DISTINCT
	 task.RootID ,ITEM72,ITEM23,ITEM25,ITEM85,ITEM10,ITEM14
	 FROM   [10.2.50.27].FlowProd.dbo.Task task
	 INNER JOIN [10.2.50.27].FlowProd.dbo.Task tRoot ON tRoot.TskID = task.RootID
	 AND (tRoot.[State] = 'running' or tRoot.[State]='complete')
	 INNER JOIN [10.2.50.27].FlowProd.dbo.Task_ArtIns art ON art.TskID = task.TskID
	  INNER JOIN [10.2.50.27].FlowProd.dbo.ART00451385707330521_Ins ins ON ins.InsID = art.InsID  AND ins.ITEM72 IN('{0}') AND ITEM14<>'作废' AND ITEM92 <> 'true'
		       ) tInfo ON tInfo.RootID = task.RootID
			   WHERE   task.[Type] <> 'root' 	order by StartTime
			", dt8DMain.Rows[i]["ITEM72"].ToString()));

                List<DataSubDto> dt8D = DataFactory.Database().FindListBySql<DataSubDto>(ss.ToString());
                Hashtable ht = new Hashtable();
                foreach (var itemSon in dt8D)
                {
                    if (!ht.ContainsKey(itemSon.Name))
                    {
                        ht.Add(itemSon.Name, itemSon);
                    }
                    else
                    {
                        ht[itemSon.Name] = itemSon;
                    }
                }
                foreach (string itemSon in ht.Keys)
                {
                    for (int m = 0; m < dt8DMain.Columns.Count; m++)
                    {
                        if (((DataSubDto)ht[itemSon]).Name.ToLower() == dt8DMain.Columns[m].ColumnName.ToLower() && ((DataSubDto)ht[itemSon]).ITEM72 == dt8DMain.Rows[i]["ITEM72"].ToString())
                        {
                            dt8DMain.Rows[i][m] = ((DataSubDto)ht[itemSon]).EndTime;
                        }
                    }
                }
            }
            for (int i = 0; i < dt8DMain.Rows.Count; i++)
            {
                #region
                if (dt8DMain.Rows[i]["D3"].ToString() == "")
                {
                    dt8DMain.Rows[i]["D3CEO审批"] = "";
                    dt8DMain.Rows[i]["D4"] = "";
                    dt8DMain.Rows[i]["D4CEO审批"] = "";
                    dt8DMain.Rows[i]["D5"] = "";
                    dt8DMain.Rows[i]["D5CEO审批"] = "";
                    dt8DMain.Rows[i]["D6"] = "";
                    dt8DMain.Rows[i]["D6CEO审批"] = "";
                    dt8DMain.Rows[i]["D7"] = "";
                    dt8DMain.Rows[i]["D8"] = "";
                    continue;
                }
                if (dt8DMain.Rows[i]["D3CEO审批"].ToString() == "")
                {
                    dt8DMain.Rows[i]["D4"] = "";
                    dt8DMain.Rows[i]["D4CEO审批"] = "";
                    dt8DMain.Rows[i]["D5"] = "";
                    dt8DMain.Rows[i]["D5CEO审批"] = "";
                    dt8DMain.Rows[i]["D6"] = "";
                    dt8DMain.Rows[i]["D6CEO审批"] = "";
                    dt8DMain.Rows[i]["D7"] = "";
                    dt8DMain.Rows[i]["D8"] = "";
                    continue;
                }
                if (dt8DMain.Rows[i]["D4"].ToString() == "")
                {
                    dt8DMain.Rows[i]["D4CEO审批"] = "";
                    dt8DMain.Rows[i]["D5"] = "";
                    dt8DMain.Rows[i]["D5CEO审批"] = "";
                    dt8DMain.Rows[i]["D6"] = "";
                    dt8DMain.Rows[i]["D6CEO审批"] = "";
                    dt8DMain.Rows[i]["D7"] = "";
                    dt8DMain.Rows[i]["D8"] = "";
                    continue;
                }
                if (dt8DMain.Rows[i]["D4CEO审批"].ToString() == "")
                {
                    dt8DMain.Rows[i]["D5"] = "";
                    dt8DMain.Rows[i]["D5CEO审批"] = "";
                    dt8DMain.Rows[i]["D6"] = "";
                    dt8DMain.Rows[i]["D6CEO审批"] = "";
                    dt8DMain.Rows[i]["D7"] = "";
                    dt8DMain.Rows[i]["D8"] = "";
                    continue;
                }
                if (dt8DMain.Rows[i]["D5"].ToString() == "")
                {
                    dt8DMain.Rows[i]["D5CEO审批"] = "";
                    dt8DMain.Rows[i]["D6"] = "";
                    dt8DMain.Rows[i]["D6CEO审批"] = "";
                    dt8DMain.Rows[i]["D7"] = "";
                    dt8DMain.Rows[i]["D8"] = "";
                    continue;
                }
                if (dt8DMain.Rows[i]["D5CEO审批"].ToString() == "")
                {
                    dt8DMain.Rows[i]["D6"] = "";
                    dt8DMain.Rows[i]["D6CEO审批"] = "";
                    dt8DMain.Rows[i]["D7"] = "";
                    dt8DMain.Rows[i]["D8"] = "";
                    continue;
                }
                if (dt8DMain.Rows[i]["D6"].ToString() == "")
                {
                    dt8DMain.Rows[i]["D6CEO审批"] = "";
                    dt8DMain.Rows[i]["D7"] = "";
                    dt8DMain.Rows[i]["D8"] = "";
                    continue;
                }
                if (dt8DMain.Rows[i]["D6CEO审批"].ToString() == "")
                {
                    dt8DMain.Rows[i]["D7"] = "";
                    dt8DMain.Rows[i]["D8"] = "";
                    continue;
                }
                if (dt8DMain.Rows[i]["D7"].ToString() == "")
                {
                    dt8DMain.Rows[i]["D8"] = "";
                    continue;
                }
                #endregion
            }
            if (DataHelper.IsExistRows(dt8DMain))
            {
                for (int i = 0; i < dt8DMain.Rows.Count; i++)
                {
                    if (dt8DMain.Rows[i]["D7"].ToString() != "")
                    {
                        dt8DMain.Rows.RemoveAt(i);
                    }
                }
                for (int i = 0; i < dt8DMain.Rows.Count; i++)
                {
                    if (dt8DMain.Rows[i]["D7"].ToString() != "")
                    {
                        dt8DMain.Rows.RemoveAt(i);
                    }
                }
                Dictionary<int[], DataTable> di = new Dictionary<int[], DataTable>();
                di.Add(new int[] { 2, 0 }, dt8DMain);
                DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", null, di);
            }
            List<string> attement = new List<string>();
            attement.Add(fileNewPath);

            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(emails, null, new List<string>() { "kyle.sun@herm-archer.com" }, attement, "生产例会（" + DateTime.Now.ToString("yyyyMMdd") + "）", "今日生产例会已结束，请查看本次会议纪要！</br>" + sb.ToString());
            return Content(new JsonMessage { Success = true, Code = "1", Message = "发送邮件成功！" }.ToString());
        }

        public ActionResult S_From()
        {
            return View();
        }
        public ActionResult MSCCZJT()
        {
            return View();
        }

        public ActionResult PBEmail(string KeyValue, string createdate)
        {
            List<string> emails = new List<string>();
            emails.Add("kyle.sun@herm-archer.com");
            emails.Add("liufu.pan@herm-archer.com");
            emails.Add("dongfei.cai@herm-archer.com");
            emails.Add("mike.wang@herm-archer.com");
            emails.Add("bing.xie@herm-archer.com");
            emails.Add("peter.tang@herm-archer.com");
            emails.Add("judy.sheng@herm-archer.com");
            emails.Add("lingxian.shen@herm-archer.com");
            emails.Add("allan.zhu@herm-archer.com");
            
            string gridtableStyle = @"font-family: verdana,arial,sans-serif;
                          font-size:15px;
                          color:#333333;
                          border-width: 1px;
                          border-color: #666666;
                          border-collapse: collapse;";
            string thStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #97CBFF;";
        
            string tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";
            StringBuilder sb = new StringBuilder();
            string sql = "select top 1 * from MFG_SCLH order by createdate desc";
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (DataHelper.IsExistRows(dt))
            {

                #region 今日排产计划执行结果

                sb.Append("<table align=\"left\" style=\"" + gridtableStyle + "\">");
                sb.Append("<tr><td><span style='color:red;font-weight:bold;text-align:left;font-size:20px;'>" + Convert.ToDateTime(createdate).ToString("yyyy年MM月dd日") + "排产计划</span></td></tr>");
                sb.Append("<tr>");
                sb.Append("<th style='" + thStyle + "'>工单</th>");
                sb.Append("<th style='" + thStyle + "'>件码</th>");
                sb.Append("<th style='" + thStyle + "'>工序</th>");
                sb.Append("<th style='" + thStyle + "'>色标</th>");
                sb.Append("<th style='" + thStyle + "'>设备</th>");
                sb.Append("<th style='" + thStyle + "'>派工要求(班)</th>");
                sb.Append("<th style='" + thStyle + "'>班产产能(件)</th>");
                sb.Append("<th style='" + thStyle + "'>要求完成数量(件)</th>");
                sb.Append("<th style='" + thStyle + "'>设备使用率</th>");
                sb.Append("<th style='" + thStyle + "'>预计WIP库存</th>");

                sb.Append("<th style='" + thStyle + "'>责任人</th>");
                sb.Append("<th style='" + thStyle + "'>计划排班</th>");
                sb.Append("<th style='" + thStyle + "'>实际排班</th>");
                sb.Append("</tr>");
                string sqlSubZR = "select *,isnull((select top 1 cl from pmc_最大产量表 where gx=gx and pc=pc and sb=scxap order by cl desc),1) bccn from MFG_SCLHSub where mainid = '" + KeyValue + "' ORDER BY IDX";
                DataTable dtSubZR = DataFactory.Database().FindTableBySql(sqlSubZR);
                if (DataHelper.IsExistRows(dtSubZR))
                {
                    string zrr = dtSubZR.Rows[0]["zrr"].ToString();
                    string zrdate = dtSubZR.Rows[0]["zrdate"].ToString();
                    for (int i = 0; i < dtSubZR.Rows.Count; i++)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["wo"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["pc"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["gx"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'><span style='vertical-align:middle;height:60%;background-color:" + dtSubZR.Rows[i]["color"].ToString() + "'>色标</span></td>");


                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["scxap"].ToString() + "</td>");
                        //sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["sccpybc"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["sccpybc"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["bccn"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["yqsl"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["pbl"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["wipyjkc"].ToString() + "</td>");
                        if (dtSubZR.Rows[i]["zrr"].ToString() != "" && dtSubZR.Rows[i]["zrr"].ToString() != "&nbsp;")
                        {
                            sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["zrr"].ToString() + "</td>");
                        }
                        else
                        {
                            sb.Append("<td style='" + tdStyle + "'>同上</td>");
                        }
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["jhpb"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubZR.Rows[i]["sjpb"].ToString() + "</td>");

                        sb.Append("</tr>");
                    }
                }
                string ssql = "select top 1 * from MFG_SCLH where createdate < '" + Convert.ToDateTime(createdate).AddDays(1).ToString("yyyy-MM-dd") + "' order by createdate desc";
                DataTable dst = DataFactory.Database().FindTableBySql(ssql);
                //                string sqlY2 = string.Format(@"select 预计盈利=isnull(sum(isnull(预计盈利,0))* 0.83-(cast(
                //cast((select Code from Base_DataDictionaryDetail where fullname = '利润值') as decimal(9, 2))/26
                // as decimal(9,2)))

                //,0),实际盈利=isnull(sum(isnull(实际盈利,0))* 0.83-(cast(
                //cast((select Code from Base_DataDictionaryDetail where fullname = '利润值') as decimal(9, 2))/26
                // as decimal(9,2)))

                //,0) from (
                //select *,预计盈利=(计划数量*dj),实际盈利=(实际数量*dj) from (


                //select pc,sum(yqsl) as 计划数量,(select sum(进出数量) as 结存 from PMC_WIP进出登记记录 a
                // left join PMC_WIP生产计划 b on a.生产计划ID = b.生产计划ID
                // where b.工单号 =wo and b.工序 =gx and b.产品型号 =pc and  (登记类型 = '入'  or 登记类型 = '交班' )  and 设备编号 =(select top 1 sbbh from [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where devicedesc= scxap) and (登记时间 between '{0} 08:30:00' and  '{1} 08:30:00')
                //) as 实际数量,dj=(select top 1 totalprices from Base_Saler where year(OrdDate) = YEAR(GETDATE())
                //and itemnum = a.pc
                //order by orddate desc) from MFG_SCLHSub a where mainid = '" + dst.Rows[0]["id"].ToString() + @"' and gx='40'
                //group by pc,scxap,wo,gx
                //) as t
                //) as m", DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd"));
                //                DataTable dtYL2 = DataFactory.Database().FindTableBySql(sqlY2);
                //                if (DataHelper.IsExistRows(dtYL2))
                //                {
                //                    sb.Append("<tr>");
                //                    sb.Append("<th style='" + thREDStyle + "'>预计盈利</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>¥" + Convert.ToInt32(dtYL2.Rows[0][0]).ToString("###,###") + "</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("</tr>");
                //                    sb.Append("<tr>");
                //                    sb.Append("<th style='" + thREDStyle + "'>实际盈利</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>暂无</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("<th style='" + thREDStyle + "'>--</th>");
                //                    sb.Append("</tr>");
                //                }
                sb.Append("</table>");
                #endregion

                #region 今日特殊要求事项执行结果

                sb.Append("<br/><br/><br/><br/><table align=\"left\" style=\"" + gridtableStyle + "\">");
                sb.Append("<tr><td><span style='color:red;font-weight:bold;text-align:left;font-size:20px;'>" + Convert.ToDateTime(createdate).ToString("yyyy年MM月dd日") + "特殊要求事项</span></td></tr>");
                sb.Append("<tr>");
                sb.Append("<th style='" + thStyle + "'>内容</th>");
                sb.Append("<th style='" + thStyle + "'>责任人</th>");
                sb.Append("<th style='" + thStyle + "'>日期</th>");
                sb.Append("<th style='" + thStyle + "'>执行结果</th>");
                sb.Append("</tr>");
                string sqlSubRemarkZR = "select * from MFG_SCLHSubRemark where mainid = '" + KeyValue + "' ORDER BY IDX";
                DataTable dtSubRemarkZR = DataFactory.Database().FindTableBySql(sqlSubRemarkZR);
                if (DataHelper.IsExistRows(dtSubRemarkZR))
                {
                    for (int i = 0; i < dtSubRemarkZR.Rows.Count; i++)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubRemarkZR.Rows[i]["nr"].ToString() + "</td>");
                        if (dtSubRemarkZR.Rows[i]["zrrR"].ToString() != "" && dtSubRemarkZR.Rows[i]["zrrR"].ToString() != "&nbsp;")
                        {
                            sb.Append("<td style='" + tdStyle + "'>" + dtSubRemarkZR.Rows[i]["zrrR"].ToString() + "</td>");
                        }
                        else
                        {
                            sb.Append("<td style='" + tdStyle + "'>同上</td>");
                        }
                        if (dtSubRemarkZR.Rows[i]["zrdateR"].ToString() != "" && dtSubRemarkZR.Rows[i]["zrdateR"].ToString() != "&nbsp;")
                        {
                            sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dtSubRemarkZR.Rows[i]["zrdateR"].ToString()).ToString("yyyy年MM月dd日") + "</td>");
                        }
                        else
                        {
                            sb.Append("<td style='" + tdStyle + "'>同上</td>");
                        }
                        sb.Append("<td style='" + tdStyle + "'>" + dtSubRemarkZR.Rows[i]["zxjg"].ToString() + "</td>");
                        sb.Append("</tr>");
                    }
                }

                sb.Append("</table>");
                #endregion



            }
            //            string fileNewPath = ""; //文件拷贝的目标路径
            //            string name = "8D追踪进度表" + DateTime.Now.ToString("yyyyMMddhhmmss");
            //            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\8D\" + name + ".xls";
            //            FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\8D追踪进度表.xls");
            //            fi.CopyTo(fileNewPath, true);

            //            //导出8D数据表
            //            StringBuilder sb8D = new StringBuilder(@"select ITEM72,ITEM23,ITEM62,ITEM4=(select top 1 UserName from [10.2.50.27].FlowProd.dbo.Mem_GenInf where MemID=ITEM4),ITEM61,
            //             CASE WHEN ITEM14='toD3' THEN '进行中' ELSE '' END AS 'D3',
            //             CASE WHEN ITEM14='toD4' THEN '进行中' ELSE '' END AS 'D3CEO审批',
            //  ITEM104 as 'D4预计完成',
            //             CASE WHEN ITEM14='D3CEO审批结束' THEN '进行中' ELSE '' END AS 'D4',
            //             CASE WHEN ITEM14='toD5' THEN '进行中' ELSE '' END AS 'D4CEO审批',
            //  ITEM108 as 'D5预计完成',
            //             CASE WHEN ITEM14='D4CEO审批结束' THEN '进行中' ELSE '' END AS 'D5',
            //             CASE WHEN ITEM14='toD6' THEN '进行中' ELSE '' END AS 'D5CEO审批',
            //  ITEM111 as 'D6预计完成',
            //             CASE WHEN ITEM14='D5CEO审批结束' THEN '进行中' ELSE '' END AS 'D6',
            //             CASE WHEN ITEM14='toD7' THEN '进行中' ELSE '' END AS 'D6CEO审批',
            //  ITEM120 as 'D7预计完成',
            //             CASE WHEN ITEM14='D6CEO审批结束' THEN '进行中' ELSE '' END AS 'D7',
            //  ITEM123 as 'D8预计完成',
            //             CASE WHEN ITEM14='toD8' THEN '进行中' ELSE '' END AS 'D8'
            //            from [10.2.50.27].FlowProd.dbo.ART00451385707330521_Ins WHERE ITEM14<>'作废' AND ITEM92 <> 'true'");

            //            DataTable dt8DMain = DataFactory.Database().FindTableBySql(sb8D.ToString());

            //            for (int i = 0; i < dt8DMain.Rows.Count; i++)
            //            {
            //                StringBuilder ss = new StringBuilder(string.Format(@"select ITEM72,ITEM23,ITEM25,ITEM85,ITEM10,ITEM14, UserName=(select top 1 UserName from [10.2.50.27].FlowProd.dbo.Mem_GenInf where MemID=task.memid) ,task.RootID ,pInf.Name , task.EndTime as IsEnd, DATEADD(S, CAST(task.StartTime AS BIGINT) / 1000 + 8 * 3600,
            //                        '1970-01-01 00:00:00') StartTime , 
            //                   DATEADD(S, CAST(case when task.EndTime = '0' then null else task.EndTime end AS BIGINT) / 1000 + 8 * 3600, 
            //                         '1970-01-01 00:00:00') EndTime 
            //FROM    [10.2.50.27].FlowProd.dbo.Task task 
            //INNER JOIN [10.2.50.27].FlowProd.dbo.Pro_GenInf pInf ON pInf.ProID = task.ProID
            //    INNER JOIN ( SELECT DISTINCT
            //	 task.RootID ,ITEM72,ITEM23,ITEM25,ITEM85,ITEM10,ITEM14
            //	 FROM   [10.2.50.27].FlowProd.dbo.Task task
            //	 INNER JOIN [10.2.50.27].FlowProd.dbo.Task tRoot ON tRoot.TskID = task.RootID
            //	 AND (tRoot.[State] = 'running' or tRoot.[State]='complete')
            //	 INNER JOIN [10.2.50.27].FlowProd.dbo.Task_ArtIns art ON art.TskID = task.TskID
            //	  INNER JOIN [10.2.50.27].FlowProd.dbo.ART00451385707330521_Ins ins ON ins.InsID = art.InsID  AND ins.ITEM72 IN('{0}') AND ITEM14<>'作废' AND ITEM92 <> 'true'
            //		       ) tInfo ON tInfo.RootID = task.RootID
            //			   WHERE   task.[Type] <> 'root' 	order by StartTime
            //			", dt8DMain.Rows[i]["ITEM72"].ToString()));

            //                List<DataSubDto> dt8D = DataFactory.Database().FindListBySql<DataSubDto>(ss.ToString());
            //                Hashtable ht = new Hashtable();
            //                foreach (var itemSon in dt8D)
            //                {
            //                    if (!ht.ContainsKey(itemSon.Name))
            //                    {
            //                        ht.Add(itemSon.Name, itemSon);
            //                    }
            //                    else
            //                    {
            //                        ht[itemSon.Name] = itemSon;
            //                    }
            //                }
            //                foreach (string itemSon in ht.Keys)
            //                {
            //                    for (int m = 0; m < dt8DMain.Columns.Count; m++)
            //                    {
            //                        if (((DataSubDto)ht[itemSon]).Name.ToLower() == dt8DMain.Columns[m].ColumnName.ToLower() && ((DataSubDto)ht[itemSon]).ITEM72 == dt8DMain.Rows[i]["ITEM72"].ToString())
            //                        {
            //                            dt8DMain.Rows[i][m] = ((DataSubDto)ht[itemSon]).EndTime;
            //                        }
            //                    }
            //                }
            //            }
            //            for (int i = 0; i < dt8DMain.Rows.Count; i++)
            //            {
            //                #region
            //                if (dt8DMain.Rows[i]["D3"].ToString() == "")
            //                {
            //                    dt8DMain.Rows[i]["D3CEO审批"] = "";
            //                    dt8DMain.Rows[i]["D4"] = "";
            //                    dt8DMain.Rows[i]["D4CEO审批"] = "";
            //                    dt8DMain.Rows[i]["D5"] = "";
            //                    dt8DMain.Rows[i]["D5CEO审批"] = "";
            //                    dt8DMain.Rows[i]["D6"] = "";
            //                    dt8DMain.Rows[i]["D6CEO审批"] = "";
            //                    dt8DMain.Rows[i]["D7"] = "";
            //                    dt8DMain.Rows[i]["D8"] = "";
            //                    continue;
            //                }
            //                if (dt8DMain.Rows[i]["D3CEO审批"].ToString() == "")
            //                {
            //                    dt8DMain.Rows[i]["D4"] = "";
            //                    dt8DMain.Rows[i]["D4CEO审批"] = "";
            //                    dt8DMain.Rows[i]["D5"] = "";
            //                    dt8DMain.Rows[i]["D5CEO审批"] = "";
            //                    dt8DMain.Rows[i]["D6"] = "";
            //                    dt8DMain.Rows[i]["D6CEO审批"] = "";
            //                    dt8DMain.Rows[i]["D7"] = "";
            //                    dt8DMain.Rows[i]["D8"] = "";
            //                    continue;
            //                }
            //                if (dt8DMain.Rows[i]["D4"].ToString() == "")
            //                {
            //                    dt8DMain.Rows[i]["D4CEO审批"] = "";
            //                    dt8DMain.Rows[i]["D5"] = "";
            //                    dt8DMain.Rows[i]["D5CEO审批"] = "";
            //                    dt8DMain.Rows[i]["D6"] = "";
            //                    dt8DMain.Rows[i]["D6CEO审批"] = "";
            //                    dt8DMain.Rows[i]["D7"] = "";
            //                    dt8DMain.Rows[i]["D8"] = "";
            //                    continue;
            //                }
            //                if (dt8DMain.Rows[i]["D4CEO审批"].ToString() == "")
            //                {
            //                    dt8DMain.Rows[i]["D5"] = "";
            //                    dt8DMain.Rows[i]["D5CEO审批"] = "";
            //                    dt8DMain.Rows[i]["D6"] = "";
            //                    dt8DMain.Rows[i]["D6CEO审批"] = "";
            //                    dt8DMain.Rows[i]["D7"] = "";
            //                    dt8DMain.Rows[i]["D8"] = "";
            //                    continue;
            //                }
            //                if (dt8DMain.Rows[i]["D5"].ToString() == "")
            //                {
            //                    dt8DMain.Rows[i]["D5CEO审批"] = "";
            //                    dt8DMain.Rows[i]["D6"] = "";
            //                    dt8DMain.Rows[i]["D6CEO审批"] = "";
            //                    dt8DMain.Rows[i]["D7"] = "";
            //                    dt8DMain.Rows[i]["D8"] = "";
            //                    continue;
            //                }
            //                if (dt8DMain.Rows[i]["D5CEO审批"].ToString() == "")
            //                {
            //                    dt8DMain.Rows[i]["D6"] = "";
            //                    dt8DMain.Rows[i]["D6CEO审批"] = "";
            //                    dt8DMain.Rows[i]["D7"] = "";
            //                    dt8DMain.Rows[i]["D8"] = "";
            //                    continue;
            //                }
            //                if (dt8DMain.Rows[i]["D6"].ToString() == "")
            //                {
            //                    dt8DMain.Rows[i]["D6CEO审批"] = "";
            //                    dt8DMain.Rows[i]["D7"] = "";
            //                    dt8DMain.Rows[i]["D8"] = "";
            //                    continue;
            //                }
            //                if (dt8DMain.Rows[i]["D6CEO审批"].ToString() == "")
            //                {
            //                    dt8DMain.Rows[i]["D7"] = "";
            //                    dt8DMain.Rows[i]["D8"] = "";
            //                    continue;
            //                }
            //                if (dt8DMain.Rows[i]["D7"].ToString() == "")
            //                {
            //                    dt8DMain.Rows[i]["D8"] = "";
            //                    continue;
            //                }
            //                #endregion
            //            }
            //            if (DataHelper.IsExistRows(dt8DMain))
            //            {
            //                for (int i = 0; i < dt8DMain.Rows.Count; i++)
            //                {
            //                    if (dt8DMain.Rows[i]["D7"].ToString() != "")
            //                    {
            //                        dt8DMain.Rows.RemoveAt(i);
            //                    }
            //                }
            //                for (int i = 0; i < dt8DMain.Rows.Count; i++)
            //                {
            //                    if (dt8DMain.Rows[i]["D7"].ToString() != "")
            //                    {
            //                        dt8DMain.Rows.RemoveAt(i);
            //                    }
            //                }
            //                Dictionary<int[], DataTable> di = new Dictionary<int[], DataTable>();
            //                di.Add(new int[] { 2, 0 }, dt8DMain);
            //                DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", null, di);
            //            }
            //            List<string> attement = new List<string>();
            //            attement.Add(fileNewPath);
            
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "kyle.sun@herm-archer.com" }, null, null, null, "生产例会（" + DateTime.Now.ToString("yyyyMMdd") + "）", "生产例会排班计划！</br>" + sb.ToString());
            return Content(new JsonMessage { Success = true, Code = "1", Message = "发送邮件成功！" }.ToString());
        }

        public ActionResult SelectMax(string jm, string gx, string sb, string xs, string sccpybc)
        {
            string sql = string.Format(@"select * from PMC_最大产量表 a  where sb<>'' and pc='{0}'  and gx='{1}' and sb='{2}'   order by cl desc", jm, gx, sb);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);

            string slq = string.Format(@"select cast(isnull(
((select top 1 isnull(ProdTime,0) FROM [10.2.50.27].MYOA.dbo.T_Me_Tool m where  m.mecode='{0}'  and m.menum='{1}' and m.marks='1'	order by prodtime DESC)
+(select top 1 isnull( MeZJTime,0) FROM [10.2.50.27].MYOA.dbo.T_Me_Tool m where  m.mecode='{0}'  and m.menum='{1}' and m.marks='1'	 order by MeZJTime DESC))
,0) as float) as edcl", jm, gx);
            DataTable dts = DataFactory.Database().FindTableBySql(slq);
            double sum = 0;
            if (dt.Rows.Count > 0)
            {
                if (Convert.ToInt32(dt.Rows[0]["cl"]) != 0)
                {
                    try
                    {
                        sum =Convert.ToInt32( Convert.ToDouble(dt.Rows[0]["cl"]) / 8 * Convert.ToDouble(sccpybc) * 8);
                    }
                    catch (Exception)
                    {

                        return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：请输入数字!" }.ToString());
                    }

                }

            }
            else
            {
                if (dts.Rows[0]["edcl"].ToString() == "0")
                {
                    sum = 0;
                }
                else
                {
                    sum = 8 / Convert.ToInt32(dts.Rows[0]["edcl"]);
                }
            }
            return Content(sum.ToString());
        }

        public void ExcelNew(string dateWork)
        {
            IDatabase database = DataFactory.Database();
            dynamic jsonObject = new JObject();
            jsonObject.rows = new JArray() as dynamic;
            dynamic row = new JObject();
            string filename = "动平衡" + DateTime.Now.ToString("yyyy年MM月dd日") + ".xls";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
            string name = "动平衡" + DateTime.Now.ToString("yyyy年MM月dd日");
            string sal = "";
            DataSet set = new DataSet();
            //if (saleOrd != "" && saleOrd != null)
            //{
            //    sal = " and S_SB like '%" + saleOrd + "%' ";
            //}
            StringBuilder strSql = new StringBuilder();
            strSql.AppendFormat(@"select shmc,(select top 1 Saleno from OA_PMCSCPG where Machineplatform=sbbh and Shift=bc and convert(varchar(10),Datework ,120)=convert(varchar(10),sj ,120)) xsd,(select top 1 Processingnumber from OA_PMCSCPG where Machineplatform=sbbh and Shift=bc and convert(varchar(10),Datework ,120)=convert(varchar(10),sj ,120) ) jgd,sbbh,s1,s2,s3,s4,x1,x2,x3,x4,sj  from (
 select id,shmc,sbbh,s1,s2,s3,s4,x1,x2,x3,x4,sj,(case when sj>convert(varchar(10),sj ,120)+'  08:30:00' and sj<convert(varchar(10),sj ,120)+' 17:00:00' then'A'  when sj>convert(varchar(10),sj ,120)+'  16:30:00' and sj<convert(varchar(10),sj+1 ,120)+' 01:30:00' then'B' 
  when sj>convert(varchar(10),sj ,120)+'  00:30:00' and sj<convert(varchar(10),sj+1 ,120)+'  09:30:00' then'C' else 'D' end 
  ) bc from AI智能质检数据  ) t ", sal);
            DataTable dt = database.FindTableBySql(strSql.ToString());
            if (dt.Rows.Count > 0)
            {
                di2.Add(new int[] { 1, 0 }, dt);

            }

            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\动平衡数据.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", null, di2);
            //filename = Server.UrlDecode("Proforma Invoice-" + fhEntity.FhDh + ".xls");//返回客户端文件名称
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }
        public ActionResult MSCCZJTTo()
        {
            return View();
        }

        public ActionResult XZRYFrom()
        {
            return View();
        }
    }




    public class DataSubDto
    {
        public string ITEM72 { get; set; }
        public string ITEM23 { get; set; }
        public string ITEM25 { get; set; }
        public string ITEM85 { get; set; }
        public string ITEM10 { get; set; }
        public string ITEM14 { get; set; }
        public string RootID { get; set; }
        public string UserName { get; set; }
        public string Name { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string IsEnd { get; set; }

    }
    public class DataMainDto
    {
        public string value { get; set; }
    }
}