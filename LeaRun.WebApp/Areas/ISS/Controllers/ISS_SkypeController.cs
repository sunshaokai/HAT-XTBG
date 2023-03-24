using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using LeaRun.Repository;
using System.Diagnostics;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using LeaRun.DataAccess;
using System.Linq;
using System.Web;
using System.Text;
using System.Web.Mvc;

using System.IO;
using System.Text.RegularExpressions;

namespace LeaRun.WebApp.Areas.ISS.Controllers
{
    /// <summary>
    /// ISS_Skype[ISS_Skype]控制器
    /// </summary>
    public class ISS_SkypeController : PublicController<ISS_Skype>
    {
        ISS_SkypeBll bll = new ISS_SkypeBll();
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


        public ActionResult GridPageListJsonTo(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();

                string sql = string.Format(@" select * from MFG_生产刷卡表 where createtime='{0}'", DateTime.Now.ToString("yyyy-MM-dd"));
                DataTable dt = DataFactory.Database().FindTableBySql(sql);
                if (dt.Rows.Count == 0)
                {
                    string ssql = string.Format(@" select * from [10.2.50.27].MYOA.dbo.T_Me_Device where devicebadNumber  is not null and devicebadNumber<>'' and devicebadNumber<>'0'");
                    DataTable ddt = DataFactory.Database().FindTableBySql(ssql);
                    for (int i = 0; i < ddt.Rows.Count; i++)
                    {
                        MFG_生产刷卡表 entity = new MFG_生产刷卡表();
                        entity.Create();
                        entity.id = Guid.NewGuid().ToString();
                        entity.createtime = DateTime.Now.ToString("yyyy-MM-dd");
                        entity.deivename = ddt.Rows[i]["devicedesc"].ToString();
                        entity.sbbh = ddt.Rows[i]["sbbh"].ToString();
                        entity.isok = "是";
                        DataFactory.Database().Insert<MFG_生产刷卡表>(entity);
                    }
                }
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



        public ActionResult DPHIndex()
        {
            return View();
        }

        public ActionResult ZDGridPageListJsonTo(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();


                DataTable ListData = bll.ZDGetPageListTo(keywords, ref jqgridparam);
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

        public ActionResult QAGridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();


                DataTable ListData = bll.QAGetPageList(keywords, ref jqgridparam);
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

        public ActionResult QAFrom()
        {
            return View();
        }
        public ActionResult QAGridPageListJsonTo(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();


                DataTable ListData = bll.QAGetPageListTo(keywords, ref jqgridparam);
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
        public ActionResult FSGridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.FSGetPageList(keywords, ref jqgridparam);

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

        public ActionResult FSGridPageListJsonST(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.FSGetPageListST(keywords, ref jqgridparam);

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

        public ActionResult FS_Index()
        {
            return View();
        }

        public ActionResult SsljShow()
        {
            string sql = string.Format(@"select * from Base_DataDictionaryDetail where DataDictionaryId='df580a0a-a0d8-4db6-bfb2-1ea9d3eb216b' and ParentId='0'  order by SortCode asc");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            string html = " <ul>";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (i != 0 && dt.Rows[i]["parentid"].ToString() == "0")
                {
                    html += "  </li>";
                }
                if (dt.Rows[i]["parentid"].ToString() == "0")
                {
                    html += " <li><span>" + dt.Rows[i]["FullName"].ToString() + "</span>";
                }

                string ssql = string.Format(@"select * from Base_DataDictionaryDetail where DataDictionaryId='df580a0a-a0d8-4db6-bfb2-1ea9d3eb216b'  and ParentId='{0}'", dt.Rows[i]["DataDictionaryDetailId"].ToString());
                DataTable dtt = DataFactory.Database().FindTableBySql(ssql);
                for (int j = 0; j < dtt.Rows.Count; j++)
                {
                    html += "<a id='" + dtt.Rows[j]["FullName"].ToString() + "'  href='" + dtt.Rows[j]["code"].ToString() + "'>" + dtt.Rows[j]["FullName"].ToString() + "</a>";
                }


            }
            html += " <ul>";
            return Content(new JsonMessage { Success = true, Code = "1", Message = html }.ToString());
        }

        public ActionResult FormTo()
        {
            return View();
        }
        public ActionResult ZDFormTo()
        {
            return View();
        }
        public ActionResult FSFormTo()
        {
            return View();
        }
        public ActionResult QAFormTo()
        {
            return View();
        }
        public ActionResult DeleDJ(string KeyValue)
        {
            string sql = string.Format(@"delete from MFG_生产刷卡表 where id='{0}'", KeyValue);
            DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Success = false, Code = "1", Message = "操作成功：已删除!" }.ToString());
        }

        public ActionResult ZDDeleDJ(string KeyValue)
        {
            string sql = string.Format(@"delete from ISS_自动更新表 where id='{0}'", KeyValue);
            DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Success = false, Code = "1", Message = "操作成功：已删除!" }.ToString());
        }
        public ActionResult FSDeleDJ(string KeyValue)
        {
            string sql = string.Format(@"delete from FS_切削液登记表 where id='{0}'", KeyValue);
            DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Success = false, Code = "1", Message = "操作成功：已删除!" }.ToString());
        }
        public ActionResult QADeleDJ(string KeyValue)
        {
            string sql = string.Format(@"delete from QA_检查报告 where id='{0}'", KeyValue);
            DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Success = false, Code = "1", Message = "操作成功：已删除!" }.ToString());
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
        public virtual ActionResult SubmitFormTo(MFG_生产刷卡表 entity, string KeyValue)
        {
            try
            {


                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    MFG_生产刷卡表 Oldentity = DataFactory.Database().FindEntity<MFG_生产刷卡表>(KeyValue);
                    entity.id = KeyValue;
                    entity.updatetime = DateTime.Now.ToString("yyyy-MM-dd");
                    IsOk = DataFactory.Database().Update<MFG_生产刷卡表>(entity);
                }
                else
                {
                    entity.Create();
                    entity.id = Guid.NewGuid().ToString();
                    entity.createtime = DateTime.Now.ToString("yyyy-MM-dd");
                    IsOk = DataFactory.Database().Insert<MFG_生产刷卡表>(entity);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }


        public ActionResult QASubmitForm(string state, string KeyValue)
        {
            try
            {


                int IsOk = 1;
                string sql = string.Format(@" update CRK_子表 set state='{0}' where id='{1}'", state, KeyValue);
                DataFactory.Database().FindTableBySql(sql);

                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = "编辑成功。" }.ToString());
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
        public virtual ActionResult ZDSubmitFormTo(ISS_自动更新表 entity, string KeyValue)
        {
            try
            {


                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    ISS_自动更新表 Oldentity = DataFactory.Database().FindEntity<ISS_自动更新表>(KeyValue);
                    entity.id = KeyValue;
                    IsOk = DataFactory.Database().Update<ISS_自动更新表>(entity);
                }
                else
                {
                    entity.Create();
                    entity.id = Guid.NewGuid().ToString();
                    IsOk = DataFactory.Database().Insert<ISS_自动更新表>(entity);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult SetFormTo(string KeyValue)
        {
            MFG_生产刷卡表 entity = DataFactory.Database().FindEntity<MFG_生产刷卡表>(KeyValue);
            string strJson = entity.ToJson();
            return Content(strJson);
        }
        public ActionResult SysSetForm(string KeyValue)
        {
            Sys_协同邮件公共表 entity = DataFactory.Database().FindEntity<Sys_协同邮件公共表>(KeyValue);
            string strJson = entity.ToJson();
            return Content(strJson);
        }
        public ActionResult ZDSetFormTo(string KeyValue)
        {
            ISS_自动更新表 entity = DataFactory.Database().FindEntity<ISS_自动更新表>(KeyValue);
            string strJson = entity.ToJson();
            return Content(strJson);
        }
        public ActionResult FSSetFormTo(string KeyValue)
        {
            FS_切削液登记表 entity = DataFactory.Database().FindEntity<FS_切削液登记表>(KeyValue);
            string strJson = entity.ToJson();
            return Content(strJson);
        }
        public ActionResult QASetFormTo(string KeyValue)
        {
            QA_检查报告 entity = DataFactory.Database().FindEntity<QA_检查报告>(KeyValue);
            string strJson = entity.ToJson();
            return Content(strJson);
        }
        public ActionResult SCIndex()
        {
            return View();
        }

        public virtual ActionResult FSSubmitFormTo(FS_切削液登记表 entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    FS_切削液登记表 Oldentity = DataFactory.Database().FindEntity<FS_切削液登记表>(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = DataFactory.Database().Update(entity);
                }
                else
                {
                    entity.Create();
                    IsOk = DataFactory.Database().Insert(entity);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public virtual ActionResult QASubmitFormTo(QA_检查报告 entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";

                string sql = string.Format(@" select * from Base_CommonAccessory where commonid='{0}-JYBG'", KeyValue);
                DataTable dt = DataFactory.Database().FindTableBySql(sql);
                IList<string> att = new List<string>();
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        if (dt.Rows[i]["FileName"].ToString() != "")
                        {
                            string basePath = AppDomain.CurrentDomain.BaseDirectory;
                            att.Add(basePath + dt.Rows[i]["FilePath"].ToString().Replace("~/", "").Replace("/", "\\"));
                            //System.IO.File.Move("", "");
                            //string normalFileName = "";
                            //string[] ssd= { "1", "2" };
                            //FileStream fs = File.OpenRead(ssd,normalFileName);
                            //byte[] buffer = new byte[fs.Length];
                            //fs.Read(buffer, 0, buffer.Length);
                            //fs.Close();
                            //Response.AddHeader("content-disposition", "attachment;filename=" + Regex.Replace(new FileInfo(normalFileName).Name, @"\d{17}_", ""));
                            //Response.BinaryWrite(buffer);
                            //Response.Flush();
                            //Response.End();
                        }
                    }
                }
                else
                {
                    return Content(new JsonMessage { Success = false, Code = "-1", Message = "请上传报告后在保存！" }.ToString());
                }
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    QA_检查报告 Oldentity = DataFactory.Database().FindEntity<QA_检查报告>(KeyValue);//获取没更新之前实体对象
                    entity.id = KeyValue;
                    IsOk = DataFactory.Database().Update(entity);
                }
                else
                {

                    entity.id = Guid.NewGuid().ToString();
                    IsOk = DataFactory.Database().Insert(entity);
                    string tsql = string.Format(@" select *,datediff(MINUTE,送检日期,'{1}')/60.00 HS  from PMC_WLSHTZ where 件号='{0}' order by 送检日期 desc", entity.产品件码, entity.日期);
                    DataTable sdt = DataFactory.Database().FindTableBySql(tsql);
                    if (sdt.Rows.Count > 0)
                    {
                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "yi.yang@herm-archer.com", "bing.xie@herm-archer.com" }, new List<string> { "Peter.Tang@herm-archer.com", "PMC@herm-archer.com", "Lan.Ji@herm-archer.com", "Jeff.Pan@herm-archer.com", "ANNA.ZHENG@herm-archer.com", "kyle.sun@herm-archer.com" }, null, null, "QA检验报告完成通知(" + DateTime.Now.ToString("yyMMddHH") + ")", "Hi  Team,<br/>检查人员：" + entity.人员 + "<br/>件号：" + entity.产品件码 + "<br/>工单号：" + entity.工单号 + "<br/>结论：" + entity.类型 + "<br/>耗时：" + Math.Round(Convert.ToDouble(sdt.Rows[0]["HS"]), 2).ToString() + "H" + "<br/>备注：" + entity.备注 + "<br/>");
                    }

                }



                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }


        public ActionResult ZDIndex()
        {
            return View();
        }

        public ActionResult ShowIndex()
        {
            return View();
        }


        public ActionResult SysIndex()
        {
            return View();
        }
        public ActionResult SysGridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.SysGetPageList(keywords, ref jqgridparam);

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

        public ActionResult SysFrom()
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
        public virtual ActionResult SysSubmitForm(Sys_协同邮件公共表 entity, List<Sys_协同审批人员表> entitySon, string KeyValue)
        {
            try
            {


                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Sys_协同邮件公共表 Oldentity = DataFactory.Database().FindEntity<Sys_协同邮件公共表>(KeyValue);
                    entity.id = KeyValue;
                    entity.ModifyDate = DateTime.Now;
                    if (Oldentity.状态 == 1)
                    {
                        return Content(new JsonMessage { Success = true, Code = "1", Message = "邮件已发起、禁止编辑！" }.ToString());
                    }
                    IsOk = DataFactory.Database().Update<Sys_协同邮件公共表>(entity);
                    string mssql = string.Format(@"delete from Sys_协同审批人员表 where bid='{0}'", KeyValue);
                    DataFactory.Database().FindTableBySql(mssql);
                    foreach (Sys_协同审批人员表 sg in entitySon)
                    {
                        sg.Create();
                        sg.审批人 = sg.审批人.Replace(",", "");
                        sg.bid = entity.id;
                        sg.id = Guid.NewGuid().ToString();
                        DataFactory.Database().Insert(sg);
                    }
                }
                else
                {
                    entity.Create();
                    entity.id = Guid.NewGuid().ToString();
                    IsOk = DataFactory.Database().Insert<Sys_协同邮件公共表>(entity);
                    foreach (Sys_协同审批人员表 sg in entitySon)
                    {
                        sg.Create();
                        sg.bid = entity.id;
                        sg.审批人 = sg.审批人.Replace(",", "");
                        sg.id = Guid.NewGuid().ToString();
                        DataFactory.Database().Insert(sg);
                    }
                }

                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult SetSgqk(string KeyValue)
        {
            string strJson = "";
            List<Sys_协同审批人员表> lsg = DataFactory.Database().FindList<Sys_协同审批人员表>(" and bid='" + KeyValue + "' ");

            strJson = lsg.ToJson();

            return Content(strJson);
        }


        public ActionResult DSPPSH(string KeyValue, string state, string num)
        {
            string sql = string.Format(@"  select * from Sys_协同邮件公共表 where id='{0}' ", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (true)
            {
                List<string> attemt = new List<string>();
                if (dt.Rows[0]["附件路径"].ToString() != "" && dt.Rows[0]["附件路径"].ToString() != "&nbsp;")
                {
                    attemt.Add(dt.Rows[0]["附件路径"].ToString());
                }
                //判断此级别审批人是否审批
                string boolsql = string.Format(@"select * from Sys_协同审批人员表 where 审批级别='{0}' and bid='{1}'", num, KeyValue);
                DataTable booldt = DataFactory.Database().FindTableBySql(boolsql);
                if (booldt.Rows[0]["审批状态"].ToString().Contains("同意"))
                {
                    return Content("您已确认成功、请勿重复操作！");
                }
                else
                {

                    string tsql = string.Format(@"    select *,(select Email from Base_User where RealName=审批人) Email from Sys_协同审批人员表 where bid='{0}' and 审批级别>='{1}' order by 审批级别 asc", KeyValue, num);
                    DataTable std = DataFactory.Database().FindTableBySql(tsql);
                    if (state == "同意")
                    {
                        if (std.Rows.Count == 1)
                        {
                            //最后一级审批
                        }
                        else
                        {
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { std.Rows[0]["email"].ToString() }, null, new List<string> { "kyle.sun@herm-archer.com" }, attemt, dt.Rows[0]["邮件名称"].ToString() + "(" + DateTime.Now.ToString("yyyyMMdd") + "）", dt.Rows[0]["邮件内容"].ToString() + "<br/>是否同意:<a href='http://localhost:8083/ISS/ISS_Skype/DSPPSH?KeyValue=" + dt.Rows[0]["id"].ToString() + "&state=" + "同意" + "&num=" + std.Rows[0]["审批级别"].ToString() + " '>同意</a>&nbsp;&nbsp;&nbsp;&nbsp;<a href='http://localhost:8083/ISS/ISS_Skype/DSPPSH?KeyValue=" + dt.Rows[0]["id"].ToString() + "&state=" + "不同意" + "&num=" + "1" + "'>不同意</a>" + dt.Rows[0]["链接路径"].ToString());
                        }
                    }
                    else
                    {
                        //不同意
                    }
                    //更新审批状态
                    DataFactory.Database().FindTableBySql(string.Format(@" update Sys_协同审批人员表 set 审批状态='{0}',审批日期='{1}' where bid='{2}' and 审批级别='{3}'", state, DateTime.Now.ToString("yyyy-MM-dd"), KeyValue, num));
                }

            }

            return Content("操作成功！");
        }
    }
}