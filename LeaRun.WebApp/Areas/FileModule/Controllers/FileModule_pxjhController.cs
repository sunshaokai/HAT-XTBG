using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Diagnostics;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LeaRun.Repository;
using System.Text;

using System.Reflection;
using LeaRun.Entity.FileModule;
using System.Data.Common;
using LeaRun.DataAccess;
using LeaRun.Entity.OA;

namespace LeaRun.WebApp.Areas.FileModule.Controllers
{
    /// <summary>
    /// FileModule_pxjh[FileModule_pxjh]控制器
    /// </summary>
    public class FileModule_pxjhController : PublicController<FileModule_pxjh>
    {
        FileModule_pxjhBll bll = new FileModule_pxjhBll();
        Base_FlowDBBll dbl = new Base_FlowDBBll();
        IDatabase database = DataFactory.Database();
        public static string Hret = "";
        public static string HKeyvalue = "";
        public static string HUserid = "";
        public static string HName = "";
        public static string PTanme = "";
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
        public class CostAccountDto
        {
            public string name { get; set; }
            public string VersionMark { get; set; }
        }
        /// <summary>
        /// 获取培训课程数据
        /// </summary>
        /// <returns></returns>
        public ActionResult GetUserDeptapply()
        {
            List<CostAccountDto> li = new List<CostAccountDto>();
            string sql = " select distinct   name,VersionMark from  FileModule_file";
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (DataHelper.IsExistRows(dt))
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    CostAccountDto dto = new CostAccountDto();
                    dto.name = dt.Rows[i]["name"].ToString();
                    dto.VersionMark = dt.Rows[i]["VersionMark"].ToString();
                    li.Add(dto);
                }
            }
            return Content(li.ToJson());
        }
        public ActionResult DepartName(string name)
        {
            string sql = string.Format(" select RealName from Base_User  where  userid =(select Leader from Base_User where RealName ='{0}')", name);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(dt.ToJson());
        }

        public ActionResult ShowName(string name)
        {
            string sql = string.Format(@"select distinct  name,VersionMark from  FileModule_file where name='{0}'", name);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(dt.ToJson());
        }

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <param name="ParentId">判断是否有子节点</param>
        /// <returns></returns>
        [HttpPost]
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult DeleteTo(string KeyValue, string ParentId, string DeleteMark)
        {
            string[] array = KeyValue.Split(',');
            string str = string.Format(@" select * from  FileModule_pxjh where id='{0}' and K_qz1='同意' and K_qz2='同意' and K_qz3='同意' ", array[0]);
            DataTable dt = DataFactory.Database().FindTableBySql(str);
            if (dt.Rows.Count > 0)
            {
                return Content(new JsonMessage { Success = true, Code = "-1", Message = "已审批、禁止删除！" }.ToString());
            }
            for (int i = 0; i < array.Length; i++)
            {
                string sql = string.Format(@"delete from FileModule_pxjh where id='{0}'", array[i]);
                string sqls = string.Format(@"delete from FileModule_pxjhTo where bid='{0}'", array[i]);
                string sqlss = string.Format(@"delete from FileModule_pxjhToo where mainid='{0}'", array[i]);
                DataFactory.Database().FindTableBySql(sql);
                DataFactory.Database().FindTableBySql(sqls);
                DataFactory.Database().FindTableBySql(sqlss);
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = "删除成功！" }.ToString());
        }


        public ActionResult SubmitFormNew(FileModule_pxjh entity, List<FileModule_pxjhTo> sub, List<FileModule_pxjhToo> sub2, string KeyValue)
        {
            DbTransaction isOpenTrans = database.BeginTrans();
            string username = ManageProvider.Provider.Current().UserName;
            FileModule_pxjh entity1 = DataFactory.Database().FindEntityByWhere<FileModule_pxjh>(" and id='" + KeyValue + "'");


            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                FileModule_pxjh Oldentity = null;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    if (entity.K_qz2 == "同意")
                    {
                        return Content(new JsonMessage { Success = true, Code = "-1", Message = "已审批,禁止修改!" }.ToString());
                    }
                    entity.id = KeyValue;
                    IsOk = database.Update(entity);
                    database.Delete("FileModule_pxjhTo", "bid", KeyValue, isOpenTrans);
                    database.Delete("FileModule_pxjhToo", "mainid", KeyValue, isOpenTrans);
                }
                else
                {
                    entity.Create();
                    entity.id = Guid.NewGuid().ToString();
                    IsOk = database.Insert(entity);
                }
                if (sub != null)
                {
                    foreach (FileModule_pxjhTo sg in sub)
                    {
                        if (sg.p_pskc != null)
                        {
                            sg.Create();
                            sg.bid = entity.id;
                            sg.id = Guid.NewGuid().ToString();
                            DataFactory.Database().Insert<FileModule_pxjhTo>(sg);
                            if (sub2 != null)
                            {
                                foreach (FileModule_pxjhToo sgSub in sub2)
                                {
                                    if (sgSub.B_SXRY != null)
                                    {
                                        sgSub.Create();
                                        sgSub.mainid = sg.id;
                                        sgSub.id = Guid.NewGuid().ToString();
                                        sgSub.B_state = "0";
                                        DataFactory.Database().Insert<FileModule_pxjhToo>(sgSub);
                                    }
                                }
                            }
                        }

                    }
                }

                database.Commit();
                this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);


                //对于新人培训课程的培训计划申请， 系统默认审批通过
                string mmSQL_新人培训 = @"select distinct t.*,kc.bid from FileModule_pxjh t
inner join FileModule_pxjhTo kc on kc.bid = t.id
where kc.p_pskc in ('21410201','21410401','24410101') and t.id = '" + sub[0].bid + "'";
                DataTable mmDT_新人培训 = DataFactory.Database().FindTableBySql(mmSQL_新人培训);
                if (mmDT_新人培训.Rows.Count > 0)
                {
                    string mmSQL_同意培训计划 = @"update FileModule_pxjh set K_bz1 = '', K_bz2 = '', K_qz1 = '同意', K_qz2 = '同意' where id  = '" + sub[0].bid + "'";
                    DataFactory.Database().ExecuteBySql(new StringBuilder(mmSQL_同意培训计划));
                }




                return Content(new JsonMessage { Success = true, Code = "1", Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult SetSubForm(string KeyValue)
        {
            string strJson = "";
            string sql = string.Format(@"select * from FileModule_pxjhTo where bid='{0}' ", KeyValue);
            DataTable lsg = DataFactory.Database().FindTableBySql(sql.ToString());
            if (lsg.Rows.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);

        }
        public ActionResult SetSubFormTo(string KeyValue)
        {
            string strJson = "";
            string sql = string.Format(@"select * from FileModule_pxjhToo where mainid='{0}' ", KeyValue);
            DataTable lsg = DataFactory.Database().FindTableBySql(sql.ToString());
            if (lsg.Rows.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);

        }
        public ActionResult SelecFrom()
        {
            return View();
        }
        public ActionResult Sel(string rwy, string rwr, string groups, JqGridParam jqgridparam)
        {

            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetPageListTy(rwy, rwr, groups, ref jqgridparam);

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
        public ActionResult SumbitEamil()
        {

            string query = "select * from FileModule_pxjh where id = '" + Request["KeyValue"].ToString() + "'";
            DataTable dt = DataFactory.Database().FindTableBySql(query);
            string mm部门审核 = dt.Rows[0]["K_qz1"] != DBNull.Value ? dt.Rows[0]["K_qz1"].ToString() : null;
            string mmIP审核 = dt.Rows[0]["k_qz2"] != DBNull.Value ? dt.Rows[0]["k_qz2"].ToString() : null;
            int mm审核级别 = Convert.ToInt32(Request["num"]);

            if (mm部门审核 == "同意" && mm审核级别 == 1)
            {
                ViewData["loadMessage"] = "该项已提交,请勿重复提交！";
            }
            if (mmIP审核 == "同意" && mm审核级别 == 2)
            {
                ViewData["loadMessage"] = "该项已提交,请勿重复提交！";
            }

            return View();
        }
        public string SeEamils(string KeyValue, int num)
        {
            string str = string.Format(@"

 select p_pxkcmc,P_pxkcms,p_tgfs,p_pxsc,P_ipdj,ccid,bid ,p_pskc,	--主键
                                                    FileId, --主文档主键
                                                    FolderId, --文件夹主键
                                                    fullname, --主文档名称
                                                    Status, --审批状态
                                                    Version, --版本
                                                   VersionMark, --版本说明
                                                    CurrentMark, --当前版本
                                                   FILENAME, --文件名称
                                                    FileSize, --文件大小
                                                    FilePath, --文件路径
                                                    FileExtensions, --文件后缀名
                                                    FileType, --文件类型
                                                    Icon, --文件图标
                                                    CreateDate, --创建时间
                                                    CreateUserId, --创建人Id
                                                    CreateUserName, --创建人
                                                    FileDetail, --文件描述
                                                    ptid, --所属项目主键

                                                    abstracts from(
select bid, p_pskc, p_pxkcmc, p_tgfs, P_ipdj, P_pxkcms, p_pxsc,
 d.id as ccid, --主键
                                                    d.FileId, --主文档主键
                                                    d.FolderId, --文件夹主键
                                                    d.Name AS fullname, --主文档名称
                                                    d.Status, --审批状态
                                                    d.Version, --版本
                                                   d.VersionMark, --版本说明
                                                    d.CurrentMark, --当前版本
                                                   d.FILENAME, --文件名称
                                                    d.FileSize, --文件大小
                                                    d.FilePath, --文件路径
                                                    d.FileExtensions, --文件后缀名
                                                    d.FileType, --文件类型
                                                    d.Icon, --文件图标
                                                    d.CreateDate, --创建时间
                                                    d.CreateUserId, --创建人Id
                                                    d.CreateUserName, --创建人
                                                    d.FileDetail, --文件描述
                                                    d.ptid, --所属项目主键
                                                    d.abstracts
 from FileModule_pxjhTo b
left
 join FileModule_file d on d.abstracts = b.p_pskc
 where 1 = 1  and b.bid='{0}') s", KeyValue);

            DataTable listt = DataFactory.Database().FindTableBySql(str.ToString());
            string fileextensions = "";
            string filepath = "";
            string ccid = "";
            if (listt.Rows.Count > 0)
            {
                fileextensions = listt.Rows[0]["fileextensions"].ToString();
                filepath = listt.Rows[0]["filepath"].ToString();
                ccid = listt.Rows[0]["ccid"].ToString();
            }


            string sql = string.Format(@"select a.id, K_sqbm, [K_sqr], [K_sqrq], [K_sqbmlx], [K_bz1], [K_bz2], [K_bz3], [K_qz3], [K_qz1], [K_qz2], [K_rq1], [K_rq2], [K_rq3],K_bh,B_sqendtime,B_sqendtimeto,B_sqstatime,B_sqstatimeto
, bid, p_pskc, p_pxkcmc, p_tgfs, P_ipdj, P_pxkcms, p_pxsc, mainid, B_BM, B_SXRY from FileModule_pxjh a
left join FileModule_pxjhTo b on a.id=b.bid
left join FileModule_pxjhToo c on a.id =c.mainid
 where 1=1 and a.id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());



            sql = string.Format(@"select axto.*  from FileModule_pxjhTo  ax  left  join    FileModule_pxjhToo  axto  on  ax.id=axto.mainid   where  ax.bid='{0}'", KeyValue);
            DataTable dt_人员 = DataFactory.Database().FindTableBySql(sql.ToString());


            StringBuilder sb = new StringBuilder();
            if (dt.Rows.Count > 0)
            {
                string sqls = string.Format(@" select Email,RealName,UserId from Base_User  where  userid =(select Leader from Base_User where RealName ='{0}' )", dt.Rows[0]["K_sqr"].ToString());
                DataTable list = DataFactory.Database().FindTableBySql(sqls.ToString());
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

                StringBuilder wxsb = new StringBuilder();
                sb.Append("<table  style=\"" + gridtableStyle + "\">");
                sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
                sb.Append("<th style='" + thStyle + "'>编号</th>");
                sb.Append("<th style='" + thStyle + "'>申请部门</th>");
                sb.Append("<th style='" + thStyle + "'>申请人</th>");
                sb.Append("<th style='" + thStyle + "'>申请日期</th>");
                sb.Append("<th style='" + thStyle + "'>培训课程名称</th>");
                sb.Append("<th style='" + thStyle + "'>培训课程描述</th>");
                sb.Append("<th style='" + thStyle + "'>开始时间</th>");
                sb.Append("<th style='" + thStyle + "'>培训及考试时长</th>");
                sb.Append("<th style='" + thStyle + "'>审批</th>");
                sb.Append("</tr>");


                sb.Append("<tr>");

                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["K_bh"].ToString() + "</td>");
                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["K_sqbm"].ToString() + "</td>");
                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["K_sqr"].ToString() + "</td>");
                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["K_sqrq"].ToString() + "</td>");
                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["p_pxkcmc"].ToString() + "</td>");
                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["P_pxkcms"].ToString() + "</td>");
                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["B_sqstatime"].ToString() + "</td>");
                sb.Append("<td style='" + tdStyle + "'>0.5H</td>");
                sb.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/FileModule/FileModule_pxjh/SumbitEamil?KeyValue=" + KeyValue + "&UserName=" + list.Rows[0]["RealName"].ToString() + "&num=" + num + "&fileextensions=" + fileextensions + "&filepath=" + filepath + "&ccid=" + ccid + "'>处理</a></td>");




                sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
                sb.Append("<th style='" + thStyle + "'>部门</th>");
                sb.Append("<th style='" + thStyle + "'>受训人员</th>");
                sb.Append("</tr>");


                if (dt_人员.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt_人员.Rows)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td style='" + tdStyle + "'>" + dr["B_BM"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dr["B_SXRY"].ToString() + "</td>");
                        sb.Append("</tr>");
                    }
                }




                //sb.Append("<td style='" + tdStyle + "'><a href='http://localhost:4556/FileModule/FileModule_pxjh/SumbitEamil?KeyValue=" + KeyValue + "&UserName=" + list.Rows[0]["RealName"].ToString() + "&num=" + num + "&fileextensions=" + fileextensions + "&filepath=" + filepath + "&ccid=" + ccid + "'>处理</a></td>");

                sb.Append("</table>");
                Hret = "<a target='_blank' href='http://localhost:8083/FileModule/FileModule_pxjh/SumbitEamil?KeyValue=" + KeyValue + "&UserName=" + list.Rows[0]["RealName"].ToString() + "&num=" + num + "&fileextensions=" + fileextensions + "&filepath=" + filepath + "&ccid=" + ccid + "'>处理</a>";
                HKeyvalue = KeyValue;
                HUserid = list.Rows[0]["UserId"].ToString();
                HName = list.Rows[0]["RealName"].ToString();
                PTanme = dt.Rows[0]["p_pxkcmc"].ToString();
                if (num == 1)
                {
                    //公共方法 事项代办
                    dbl.FlowDb(HKeyvalue, HUserid, HName, PTanme, Hret);


                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "【TR】培训申请审核通知", "以下是待审核的培训申请,请查阅后审核!" + sb.ToString());
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Juana.Xu@herm-archer.com" }, null, null, null, "【TR】培训申请审核通知", "以下是待审核的培训申请,请查阅后审核!" + sb.ToString());
                }

            }
            return sb.ToString();
        }

        public void SeEamilsTo(string KeyValue)
        {
            string sql = string.Format(@"select a.id, K_sqbm, [K_sqr], [K_sqrq], [K_sqbmlx], [K_bz1], [K_bz2], [K_bz3], [K_qz3], [K_qz1], [K_qz2], [K_rq1], [K_rq2], [K_rq3],K_bh,B_sqendtime,B_sqendtimeto,B_sqstatime,B_sqstatimeto
, bid, p_pskc, p_pxkcmc, p_tgfs, P_ipdj, P_pxkcms, p_pxsc, mainid, B_BM, B_SXRY from FileModule_pxjh a
left join FileModule_pxjhTo b on a.id=b.bid
left join FileModule_pxjhToo c on b.id =c.mainid
 where 1=1 and a.id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());


            sql = string.Format(@"select axto.*  from FileModule_pxjhTo  ax  left  join    FileModule_pxjhToo  axto  on  ax.id=axto.mainid   where  ax.bid='{0}'", KeyValue);
            DataTable dt_人员 = DataFactory.Database().FindTableBySql(sql.ToString());

            StringBuilder sb = new StringBuilder();
            if (dt.Rows.Count > 0)
            {
                string sqls = string.Format(@" select Email,RealName from Base_User  where  userid =(select Leader from Base_User where RealName ='{0}' )", dt.Rows[0]["K_sqr"].ToString());
                DataTable list = DataFactory.Database().FindTableBySql(sqls.ToString());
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

                StringBuilder wxsb = new StringBuilder();
                sb.Append("<table  style=\"" + gridtableStyle + "\">");
                sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
                sb.Append("<th style='" + thStyle + "'>编号</th>");
                sb.Append("<th style='" + thStyle + "'>申请部门</th>");
                sb.Append("<th style='" + thStyle + "'>申请人</th>");
                sb.Append("<th style='" + thStyle + "'>申请日期</th>");
                sb.Append("<th style='" + thStyle + "'>培训课程名称</th>");
                sb.Append("<th style='" + thStyle + "'>培训课程描述</th>");
                sb.Append("<th style='" + thStyle + "'>开始时间</th>");
                sb.Append("<th style='" + thStyle + "'>培训及考试时长</th>");
                sb.Append("<th style='" + thStyle + "'>结束时间</th>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["K_bh"].ToString() + "</td>");
                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["K_sqbm"].ToString() + "</td>");
                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["K_sqr"].ToString() + "</td>");
                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["K_sqrq"].ToString() + "</td>");
                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["p_pxkcmc"].ToString() + "</td>");
                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["P_pxkcms"].ToString() + "</td>");
                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["B_sqstatime"].ToString() + "</td>");
                sb.Append("<td style='" + tdStyle + "'>0.5H</td>");
                DateTime dt_kais = DateTime.Parse(dt.Rows[0]["B_sqstatime"].ToString());
                sb.Append("<td style='" + tdStyle + "'>" + dt_kais.AddMinutes(30).ToString("yyyy-MM-dd HH:mm:ss") + "</td>");

                sb.Append("</tr>");
                //2020.6.22 培训人员
                sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
                sb.Append("<th style='" + thStyle + "'>部门</th>");
                sb.Append("<th style='" + thStyle + "'>受训人员</th>");
                sb.Append("</tr>");
                if (dt_人员.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt_人员.Rows)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td style='" + tdStyle + "'>" + dr["B_BM"].ToString() + "</td>");
                        sb.Append("<td style='" + tdStyle + "'>" + dr["B_SXRY"].ToString() + "</td>");
                        sb.Append("</tr>");
                    }
                }









                sb.Append("</table>");
                List<string> emails = new List<string>();
                List<string> ccEmails = new List<string>();

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string str = string.Format(@" select Email from Base_User where RealName='{0}'", dt.Rows[i]["B_SXRY"].ToString());
                    DataTable emal = DataFactory.Database().FindTableBySql(str.ToString());
                    if (DataHelper.IsExistRows(emal))
                    {
                        emails.Add(emal.Rows[0]["Email"].ToString());
                    }
                }
                string strto = string.Format(@" select Email from Base_User where RealName='{0}'", dt.Rows[0]["K_sqr"].ToString());
                DataTable emalSqr = DataFactory.Database().FindTableBySql(strto.ToString());
                if (DataHelper.IsExistRows(emalSqr))
                {
                    ccEmails.Add(emalSqr.Rows[0]["Email"].ToString());
                }




                ccEmails.Add("Peter.Tang@herm-archer.com");
                ccEmails.Add("juana.xu@herm-archer.com");
                //ccEmails.Add("lingxian.shen@herm-archer.com");
                ccEmails.Add("kyle.sun@herm-archer.com");

                //ccEmails.Add("kyle.sun@herm - archer.com");

                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(emails, ccEmails, null, null, "【TR】培训申请审核完成通知", "以下是受训人员的培训计划,请查看!" + sb.ToString());


            }
        }
        public ActionResult SelEmail(string KeyValue)
        {
            //第一级
            string sb = SeEamils(KeyValue, 1);
            return Content(new JsonMessage { Success = true, Code = "1", Message = "发送成功！" }.ToString());
        }


        public ActionResult FZRYBind(string KeyValue)
        {
            string sql = string.Format(@"select (select top 1 Code from Base_User where RealName=B_SXRY) gh,* from FileModule_pxjhToo where mainid='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string cxsql = string.Format(@"select * from FileModule_Exce where id='{0}'", dt.Rows[i]["id"].ToString());
                    DataTable ttf = DataFactory.Database().FindTableBySql(cxsql);
                    if (ttf.Rows.Count == 0)
                    {
                        string bhsz=string.Format(@" select case when  max(ZSBH) is null then 'SGZS0001' else 'SGZS'+RIGHT('0000'+cast((max(replace(ZSBH,'SGZS',''))+1) as varchar(50)),4)  end as ZSBH
  from FileModule_Exce");
                             DataTable bhtj = DataFactory.Database().FindTableBySql(bhsz);
                        string tsql = string.Format(@"  insert into FileModule_Exce(id,Name,DepartName,Code,FZTime,YXQ,ZSBH) values('{0}','{1}','{2}','{3}','{4}','六','{5}')", dt.Rows[i]["id"].ToString(), dt.Rows[i]["B_SXRY"].ToString(), dt.Rows[i]["B_BM"].ToString(), dt.Rows[i]["gh"].ToString(), DateTime.Now.ToString("yyyy-MM-dd"),bhtj.Rows[0]["ZSBH"].ToString());
                        DataFactory.Database().FindTableBySql(tsql);
                    }

                }
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = "生成成功！" }.ToString());
        }
        public void SHowEamil(string id, string bz)
        {
            string sql = string.Format(@"select *,(select top 1 Email from Base_User where K_sqr=RealName) Email from FileModule_pxjh where id='{0}'", id);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            if (dt.Rows.Count > 0)
            {
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { dt.Rows[0]["Email"].ToString() }, null, null, null, "【TR】培训申请审核通知", "您申请的编号为：" + dt.Rows[0]["k_bh"].ToString() + "。没有通过审批!<br/>原因：" + dt.Rows[0][bz].ToString() + "");
            }

        }


        public ActionResult UpdateZG(string KeyValue, string UserName, string ZGbhyy, string Seatr, string num)
        {
            string query = "select * from FileModule_pxjh where id = '" + KeyValue + "'";
            DataTable dt = DataFactory.Database().FindTableBySql(query);
            string mm部门审核 = dt.Rows[0]["K_qz1"] != DBNull.Value ? dt.Rows[0]["K_qz1"].ToString() : null;
            string mmIP审核 = dt.Rows[0]["k_qz2"] != DBNull.Value ? dt.Rows[0]["k_qz2"].ToString() : null;

            switch (num)
            {
                case "1"://部门审核

                    if (Seatr == "1")
                    {

                        if (mm部门审核 == "同意")
                        {
                            return Content(new JsonMessage { Success = true, Code = "1", Message = "该项已提交,请勿重复提交！" }.ToString());
                        }

                        //设置部门审批标识为同意
                        string update = @"update FileModule_pxjh set K_bz1 = '" + ZGbhyy + "', K_qz1 = '同意', K_rq1 = '" + DateTime.Now.ToString("yyyy-MM-dd") + "' where id = '" + KeyValue + "'";
                        DataFactory.Database().FindTableBySql(update);

                        //公共方法 事项代办
                        dbl.FlowDb(HKeyvalue, "46d7ff5a-4e82-4f53-b1d4-1445f8e8ecdb", "袁贤锋", PTanme, Hret);

                        //发送邮件给IP，审核
                        string sb = SeEamils(KeyValue, 2);
                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Juana.Xu@herm-archer.com" }, null, new List<string> { "kyle.sun@herm-archer.com" }, null, "【TR】培训申请审核通知", "以下是待审核的培训申请,请查阅后审核!" + sb.ToString());
                    }
                    else
                    {
                        //设置部门审核不通过
                        string update = @"update FileModule_pxjh set K_bz1 = '" + ZGbhyy + "', K_qz1 = '不同意', K_rq1 = '" + DateTime.Now.ToString("yyyy-MM-dd") + "' where id = '" + KeyValue + "'";
                        DataFactory.Database().FindTableBySql(update);

                        //发送邮件给申请人，反馈不通过信息
                        SHowEamil(KeyValue, "K_bz1");

                    }

                    //string usql = string.Format(@"update  Base_FlowDB set e_czr='{0}',e_clzt='{1}' where mainid='{2}' and e_clrid='{3}'", ManageProvider.Provider.Current().UserName, "已处理", KeyValue, ManageProvider.Provider.Current().UserId);
                    //DataFactory.Database().FindTableBySql(usql.ToString());
                    break;
                case "2":
                    if (Seatr == "1")
                    {
                        if (mmIP审核 == "同意")
                        {
                            return Content(new JsonMessage { Success = true, Code = "1", Message = "该项已提交,请勿重复提交！" }.ToString());
                        }

                        //设置IP审核通过
                        string update = @"update FileModule_pxjh set K_bz2 = '" + ZGbhyy + "', K_qz2 = '同意', K_rq2 = '" + DateTime.Now.ToString("yyyy-MM-dd") + "' where id = '" + KeyValue + "'";
                        DataFactory.Database().FindTableBySql(update);

                        //发送邮件给申请人，提醒审核已通过
                        SeEamilsTo(KeyValue);
                    }
                    else
                    {
                        string update = @"update FileModule_pxjh set K_bz2 = '" + ZGbhyy + "', K_qz2 = '不同意', K_rq2 = '" + DateTime.Now.ToString("yyyy-MM-dd") + "' where id = '" + KeyValue + "'";
                        DataFactory.Database().FindTableBySql(update);

                        //发送邮件给申请人，提醒审核没有通过
                        SHowEamil(KeyValue, "K_bz3");
                    }
                    //string usql2 = string.Format(@"update  Base_FlowDB set e_czr='{0}',e_clzt='{1}' where mainid='{2}' and e_clrid='{3}'", ManageProvider.Provider.Current().UserName, "已处理", KeyValue, ManageProvider.Provider.Current().UserId);
                    //DataFactory.Database().FindTableBySql(usql2.ToString());
                    break;
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = "提交成功！" }.ToString());
        }

        public ActionResult P_Index()
        {
            return View();
        }

        public ActionResult GridPageListJsonTo(string keywords, JqGridParam jqgridparam)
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
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }
        public ActionResult GridPageListJsonTos(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetPageListToo(keywords, ref jqgridparam);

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
        public ActionResult GridPageListJsonTop(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                string sql = string.Format(@"  select *,isexam=(select top 1 count(id) from Exam_live.dbo.t_5
where c_1 like p_pskc+'%' and c_8=1) from (
select *,(select Code from Base_User where RealName=B_SXRY) as b_no,(select K_bh from FileModule_pxjh d where d.id=mainid )as K_bh,(select top 1 p_pskc from FileModule_pxjhTo s where s.id=mainid )as p_pskc,(select top 1 p_pxkcms from FileModule_pxjhTo s where s.id=mainid )as p_pxkcms from FileModule_pxjhToo   where mainid='{0}') a", keywords);
                DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
                return Content(dt.ToJson());

            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }

        public ActionResult updateXue(string KeyValue)
        {
            string sql = string.Format(@"update FileModule_pxjhToo set B_state ='1' where id= '{0}'", KeyValue);
            DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(new JsonMessage { Success = true, Code = "1", Message = "提交成功！" }.ToString());
        }
        public ActionResult CjFrom()
        {
            return View();
        }
        public ActionResult selNo(string KeyValue)
        {
            string sql = string.Format(@"  select * from FileModule_pxjhToo where mainid='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(dt.ToJson());
        }
        public ActionResult UpdateCJ(string Name, string StuNo, string KeyValue)
        {

            string sql = string.Format(@"  update FileModule_pxjhToo set B_stuno='{0}' where mainid='{1}' and B_SXRY='{2}'", StuNo, KeyValue, Name);
            DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(new JsonMessage { Success = true, Code = "1", Message = "保存成功！" }.ToString());
        }
        public ActionResult DepartNum(string KeyValue)
        {
            string prNumMax = string.Format(@"select top(1) K_bh from FileModule_pxjh where K_bh like '%{0}%' order by K_bh desc", "PXJH" + DateTime.Now.ToString("yyyyMMdd"));
            DataTable dt = DataFactory.Database().FindTableBySql(prNumMax);
            string prNum = "";
            if (dt != null && dt.Rows.Count > 0)
            {
                prNum = dt.Rows[0][0].ToString().Substring(4, 10);
                prNum = "PXJH" + (Convert.ToInt32(prNum) + 1).ToString();
            }
            else
            {
                prNum = "PXJH" + DateTime.Now.ToString("yyyyMMdd") + "01";
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = prNum }.ToString());
        }
        public ActionResult Showtime(string KeyValue)
        {
            string str = string.Format(@"update FileModule_pxjhToo set B_stattime='{0}' where mainid='{1}' and B_qd='是'", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), KeyValue);
            StringBuilder sbs = new StringBuilder();
            sbs.Append(str);
            DataFactory.Database().ExecuteBySql(sbs);
            return Content(new JsonMessage { Success = true, Code = "1", Message = "" }.ToString());
        }

        public ActionResult Showstu()
        {
            return View();
        }
        public ActionResult UpdateCJTo(string Name, string StuNo, string KeyValue)
        {

            string sql = string.Format(@"  update FileModule_pxjhToo set B_qd='{0}' where mainid='{1}' and B_SXRY='{2}'", StuNo, KeyValue, Name);
            DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(new JsonMessage { Success = true, Code = "1", Message = "保存成功！" }.ToString());
        }

        public ActionResult CXKS(string code, string pxsjName)
        {
            string sql = string.Format(@"  select a.id,a.C_2,a.C_1,a.C_9 from Exam_Live.dbo.T_7 a
right join Exam_Live.dbo.t_5 b on a.c_9=b.id and b.c_1='{0}'
right join Exam_Live.dbo.t_4 c on a.c_1=c.id and c.c_3='{1}'
where a.c_1 is not null", pxsjName, code);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            if (DataHelper.IsExistRows(dt))
            {
                StringBuilder delSql = new StringBuilder(string.Format(@"delete from Exam_Live.dbo.T_8 where C_1='{0}' and C_15='{1}'
delete from Exam_Live.dbo.T_7 where id='{2}'", dt.Rows[0][2].ToString(), dt.Rows[0][3].ToString(), dt.Rows[0][0].ToString()));
                DataFactory.Database().ExecuteBySql(delSql);
            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = "重考设置成功！" }.ToString());

        }


        public ActionResult BinDingItemsJsonTo(string Name)
        {
            string sql = string.Format(" select FullName from Base_DataDictionaryDetail where  DataDictionaryId='716adbe7-f765-4a30-bd65-655ff49e7fd7'");
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(list.ToJson());
        }
        public ActionResult BinDingItemsJsonToo(string Name)
        {
            string sql = string.Format(" select FullName from Base_DataDictionaryDetail where  DataDictionaryId='1aeac6ab-3995-447e-93f2-aed14a247785'");
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(list.ToJson());
        }


        public ActionResult F_Index()
        {
            return View();
        }
        /// <summary>
        /// 根据设备查询满足设备的人员
        /// </summary>
        /// <returns></returns>
        public ActionResult S_Index()
        {
            return View();
        }
        public ActionResult GridPageTo(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetPageTo(keywords, ref jqgridparam);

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

        public ActionResult SBMC(string num, string sbmc)
        {
            string htmls = "";
            string sqlWhere = "";
            if (!string.IsNullOrEmpty(sbmc))
            {
                sqlWhere += " and fullname ='" + sbmc + "'";
            }
            string sql = string.Format(@" select FullName from Base_DataDictionaryDetail where  DataDictionaryId='716adbe7-f765-4a30-bd65-655ff49e7fd7' and Remark ='{0}' {1} order by SortCode asc", num, sqlWhere);
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());

            string colsIndex = null;
            for (int i = 0; i < list.Rows.Count; i++)
            {
                if (list.Rows[i]["FullName"].ToString() == "ALL")
                {
                    htmls += " <td   height='20' class='xl66' style = 'display: none'>" + list.Rows[i]["FullName"].ToString() + "</td>";
                    colsIndex = "None";
                }
                else
                {
                    htmls += " <td   height='20' class='xl66' style='height:30.0pt'>" + list.Rows[i]["FullName"].ToString() + "</td>";
                }
            }
            int Nums = list.Rows.Count;
            if (DataHelper.IsExistRows(list))
            {
                if (string.IsNullOrEmpty(colsIndex))
                {
                    htmls += " <td   height='20' class='xl66' style = 'display: none'></td>";
                    Nums++;
                }
            }
            return Content(new JsonMessage { Success = true, Code = Nums.ToString(), Message = htmls }.ToString());
        }
        public ActionResult SBCZKC(string num, int coun, string Name, string JB)
        {
            //列
            string sql = string.Format(@" select FullName from Base_DataDictionaryDetail where  DataDictionaryId='1aeac6ab-3995-447e-93f2-aed14a247785' and Remark ='{0}'  order by SortCode", num);
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
            //行
            string sqls = string.Format(@" select FullName from Base_DataDictionaryDetail where  DataDictionaryId='716adbe7-f765-4a30-bd65-655ff49e7fd7' and Remark ='{0}' order by SortCode", num);
            DataTable lists = DataFactory.Database().FindTableBySql(sqls.ToString());

            Dictionary<string, string> deBar = new Dictionary<string, string>();
            string SHMl = "";

            for (int i = 0; i < list.Rows.Count; i++)
            {

                SHMl += "<tr><td height='20'  class='qkb' style='height:30.0pt' align='center'>" + list.Rows[i]["FullName"].ToString() + "</td>";

                string tempValue = "";
                for (int j = 0; j < lists.Rows.Count; j++)
                {
                    string sqlstr = "";
                    if (JB != "")
                    {

                        sqlstr = "and opit='" + JB + "'";
                    }
                    string str = string.Format(@" 	SELECT p_pskc=(select p_pskc from FileModule_pxjhTo where id=a.mainid) FROM FileModule_pxjhToo a WHERE mainid in 
	(	select id FROM FileModule_pxjhTo WHERE p_pskc in (
	select abstracts from FileModule_file where groups='{4}' and task1='{2}' and task2='{1}' {3}))
	 AND B_SXRY='{0}' and cast(c_fs as decimal)=100", Name, list.Rows[i]["FullName"].ToString(), lists.Rows[j]["FullName"].ToString(), sqlstr, num);
                    DataTable li = DataFactory.Database().FindTableBySql(str.ToString());

                    if (lists.Rows[j]["FullName"].ToString() == "ALL")
                    {
                        tempValue = li.Rows.Count > 0 && li.Rows[0]["p_pskc"] != DBNull.Value ? li.Rows[0]["p_pskc"].ToString() : "";//保存ALL资料编号

                    }
                    else
                    {
                        string mmsQL = @"select task1,task2 from FileModule_file where task1='ALL' AND TASK2='" + list.Rows[i]["FullName"].ToString() + "'";
                        DataTable mmDt = DataFactory.Database().FindTableBySql(mmsQL);
                        if (DataHelper.IsExistRows(mmDt))
                        {

                            //}
                            //if (list.Rows[i]["FullName"].ToString() == "人员PPE及6S要求" || list.Rows[i]["FullName"].ToString() == "产能和效率的核定" || list.Rows[i]["FullName"].ToString() == "过程件定义及其处理" || list.Rows[i]["FullName"].ToString() == "计件方法及工单确认")
                            //{
                            tempValue = "{0}";
                            SHMl += "<td height='20' class='qkb' style='height:30.0pt' align='center'><span class='mz" + j + "" + i + "'>" + tempValue + "</span></td>";
                        }
                        else if (list.Rows[i]["FullName"].ToString() == "刀具及工装夹具的使用")
                        {
                            if (lists.Rows[j]["FullName"].ToString() == "清洗" || lists.Rows[j]["FullName"].ToString() == "包装")
                            {
                                if (li.Rows.Count > 0)
                                {
                                    SHMl += "<td height='20' class='qkb' style='height:30.0pt' align='center'><span class='mz" + j + "" + i + "'>不适用</span></td>";
                                }
                                else
                                {
                                    SHMl += "<td height='20' class='qkb' style='height:30.0pt' align='center'><span class='mz" + j + "" + i + "'>不适用</span></td>";
                                }
                            }
                            else
                            {
                                if (li.Rows.Count > 0)
                                {
                                    SHMl += "<td height='20' class='qkb' style='height:30.0pt' align='center'><span class='mz" + j + "" + i + "'>" + li.Rows[0]["p_pskc"].ToString() + "</span></td>";
                                }
                                else
                                {
                                    SHMl += "<td height='20' class='qkb' style='height:30.0pt' align='center'><span class='mz" + j + "" + i + "'></span></td>";
                                }
                            }
                        }
                        else
                        {
                            if (li.Rows.Count > 0)
                            {
                                SHMl += "<td height='20' class='qkb' style='height:30.0pt' align='center'><span class='mz" + j + "" + i + "'>" + li.Rows[0]["p_pskc"].ToString() + "</span></td>";
                            }
                            else
                            {
                                SHMl += "<td height='20' class='qkb' style='height:30.0pt' align='center'><span class='mz" + j + "" + i + "'></span></td>";
                            }
                        }
                    }

                    SHMl = SHMl.Replace("{0}", tempValue);//平铺
                }

                SHMl += "</tr>";


                if (i == list.Rows.Count - 1)
                {
                    string Tml = "";
                    string hhml = "";
                    string tsql = string.Format(@"  select FullName,isnull((select state from FileModule_sxpx where task1=FullName and name='{0}' ),'否') state from Base_DataDictionaryDetail where  DataDictionaryId='716adbe7-f765-4a30-bd65-655ff49e7fd7' and Remark ='" + num + "' order by SortCode", Name);
                    DataTable dt = DataFactory.Database().FindTableBySql(tsql.ToString());
                    SHMl += "<tr><td height='20' class='qkb'  style=' height:30.0pt;background-color:yellow' align='center'><span style='color:blue'>学习结论</span></td>";
                    Tml = "<tr><td height='20' class='qkb'  style=' height:30.0pt;background-color:#77FFCC' align='center'><span style='color:blue'>邮件操作</span></td>";
                    hhml = "<tr><td height='20' class='qkb'  style=' height:30.0pt;background-color:#FFB3FF' align='center'><span style='color:blue'>设备上岗资格</span></td>";

                    if (dt.Rows.Count > 0)
                    {
                        int footCols = dt.Select("FullName = 'ALL'").Length != 0 ? dt.Rows.Count - 1 : dt.Rows.Count;
                        for (int f = 0; f < footCols; f++)
                        {
                            SHMl += " <td height='20' class='qkb'style='background-color:yellow' align='center' ><span style='color:blue'>" + dt.Rows[f]["state"].ToString() + "</span></td>";
                            Tml += "<td height='20' class='qkb'style='background-color:#77FFCC' align='center' ><button onclick='Showt(\" " + dt.Rows[f]["FullName"].ToString() + "\")' ><span style='color:blue'>发送</span></button> </td>";

                            //是否满足设备上岗资格
                            string mm设备上岗资格 = "满足";
                            if (dt.Rows[f]["state"].ToString() == "否")
                            {
                                mm设备上岗资格 = "不满足";
                            }
                            else
                            {
                                string mmSQL_资料学习情况 = @"select * from ( " +
     "select FullName from Base_DataDictionaryDetail where Remark = '" + num + "' AND DataDictionaryId='1aeac6ab-3995-447e-93f2-aed14a247785') t " +
     "left join (select distinct task2,abstracts from FileModule_file t " +
     "inner join FileModule_pxjhTo c on p_pskc = t.abstracts " +
     "inner join FileModule_pxjhToo cc on cc.mainid = c.id " +
     "where B_SXRY = '" + Name + "' and groups = '" + num + "' and task1 in( '" + dt.Rows[f]["FullName"].ToString() + "','ALL') and cast(C_FS as decimal)=100) tt on tt.task2 = t.FullName";
                                DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL_资料学习情况);

                                foreach (DataRow mmDR in mmDT.Rows)
                                {
                                    if (mmDR["task2"] == DBNull.Value)
                                    {
                                        if (mmDR["FullName"].ToString() == "刀具及工装夹具的使用")
                                        {
                                            if (dt.Rows[f]["FullName"].ToString() == "清洗" || dt.Rows[f]["FullName"].ToString() == "包装")
                                            {
                                                continue;
                                            }
                                        }
                                        mm设备上岗资格 = "不满足";
                                        break;
                                    }
                                }
                            }
                            hhml += "<td height='20' class='qkb'style='background-color:#FFB3FF' align='center' ><span style='color:blue' id='cs" + f + "'>" + mm设备上岗资格 + "</span></td>";
                        }
                        Tml += "</tr>";
                        hhml += "</tr>";
                    }
                    SHMl += "</tr>" + hhml + Tml;

                }
            }
            return Json(new { Success = true, Code = list.Rows.Count.ToString(), Message = SHMl, dts = lists.Rows.Count });
            //return Content(new JsonMessage { Success = true, Code = list.Rows.Count.ToString(), Message = SHMl }.ToString());
        }

        /// <summary>
        /// 设备上岗资格查询
        /// </summary>
        /// <param name="num"></param>
        /// <param name="coun"></param>
        /// <param name="Name"></param>
        /// <param name="JB"></param>
        /// <returns></returns>
        public ActionResult SGZGCX(string num, string sbmc)
        {
            StringBuilder html = new StringBuilder();
            string sqlWhere = "";
            if (!string.IsNullOrEmpty(sbmc))
            {
                sqlWhere += " and fullname ='" + sbmc + "'";
            }
            //行人员信息
            Base_UserBll bubll = new Base_UserBll();
            DataTable lists = bubll.GetAllSubordinateByLeaderId("34AB9ECC-BC8E-49DB-A812-AFB93E3D6B70");//吴天笑的UserId
            for (int j = 0; j < lists.Rows.Count; j++)
            {
                if (lists.Rows[j]["ys"].ToString() == "1")
                {
                    html.Append(@"<tr><td height='20'  class='qkb' style='height:20.0pt;width:120px;background-color:#ffe676;' align='center'>" + lists.Rows[j]["realname"].ToString() + @"</td>");
                }
                else
                {
                    html.Append(@"<tr><td height='20'  class='qkb' style='height:20.0pt;width:120px;background-color:pink;' align='center'>" + lists.Rows[j]["realname"].ToString() + @"</td>");
                }

                string sqlText = @"select * from FileModule_Exce where code='" + lists.Rows[j]["code"].ToString() + @"'";
                DataTable li = DataFactory.Database().FindTableBySql(sqlText.ToString());
                //列设备信息
                string sql = string.Format(@" select FullName,CreateUserName from Base_DataDictionaryDetail where  DataDictionaryId='716adbe7-f765-4a30-bd65-655ff49e7fd7' and Remark ='{0}'  and fullname <>'ALL' {1} order by sortcode asc", num, sqlWhere);
                DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
                if (DataHelper.IsExistRows(list))
                {
                    for (int i = 0; i < list.Rows.Count; i++)
                    {
                        int m = 0;
                        string sbbh = list.Rows[i]["CreateUserName"].ToString();
                        string sbname = list.Rows[i]["fullname"].ToString();
                        if (DataHelper.IsExistRows(li))
                        {
                            string CZSB = li.Rows[0]["CZSB"].ToString();
                            string[] czsbLi = CZSB.Split(',');

                            for (int k = 0; k < czsbLi.Length; k++)
                            {
                                if (sbbh == czsbLi[k] || sbname == czsbLi[k])
                                {
                                    m++;
                                    html.Append(@"<td height='20' class='qkb' style='height:20.0pt;background-color:green;color:white;' align='center'>√</td>");
                                    break;
                                }



                            }
                        }
                        if (m == 0)
                        {
                            html.Append(@"<td height='20' class='qkb' style='height:20.0pt' align='center'></td>");
                        }
                    }

                }
                html.Append(@"</tr>");
            }

            return Json(new { Success = true, Code = "1", Message = html.ToString(), dts = lists.Rows.Count });
        }

        /// <summary>
        /// 发送邮件
        /// </summary>
        /// <returns></returns>
        public ActionResult EamilShow(string type, string name)
        {
            //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Louie.Lu@herm-archer.com" }, null, null, null, "【TR】上岗证打印通知", "以下是申请通知！<br/>申请人：" + name + "<br/>设备【" + type + "】操作资格上岗证。<br/>请处理！");

            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Louie.Lu@herm-archer.com" }, null, null, null, "【TR】上岗证打印通知", "以下是申请通知！<br/>申请人：" + name + "<br/>设备【" + type + "】操作资格上岗证。<br/>请处理！");
            return Content(new JsonMessage { Success = true, Code = "1", Message = "发送成功！" }.ToString());
        }
        public ActionResult FZ_Index()
        {
            return View();
        }
    }
}