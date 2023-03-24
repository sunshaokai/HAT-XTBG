//using HAWebMvc.Util;
using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using LeaRun.WebApp._01_Extension;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.MFG.Controllers
{
    /// <summary>
    /// MFG_JBMKSub[MFG_JBMKSub]控制器
    /// </summary>
    public class MFG_JBMKSubController : PublicController<MFG_JBMKSub>
    {
        [StorageLogin]
        public virtual ActionResult UpdateSubData(string KeyValue)
        {
            try
            {
                //string sdql = string.Format(@" select * from Base_防重复邮件 where id='{0}' and times='{1}'",KeyValue,DateTime.Now.ToString("yyyy-MM-dd") );
                //DataTable fgf = DataFactory.Database().FindTableBySql(sdql);
                //if (fgf.Rows.Count>0)
                //{
                //    string sql = string.Format(@"select * from MFG_JBMKSub where id='{0}' and qrsj is not  null", KeyValue);
                //    DataTable ds = DataFactory.Database().FindTableBySql(sql);
                //    if (ds.Rows.Count>0)
                //    {
                //        return Content(new JsonMessage { Success = false, Code = "-1", Message = "已经确认过了，请勿重复确认。" }.ToString());
                //    }
                //}
                //else
                //{
                //     sdql = string.Format(@" insert into Base_防重复邮件 values('{0}','{1}','{2}')", KeyValue, DateTime.Now.ToString("yyyy-MM-dd"),"");
                //     DataFactory.Database().FindTableBySql(sdql);
                //}
                string sdql = string.Format(@" insert into Base_防重复邮件 values('{0}','{1}','{2}','{3}')", Guid.NewGuid().ToString(), DateTime.Now.ToString("yyyy-MM-dd"), "", KeyValue);
                DataFactory.Database().FindTableBySql(sdql);
                string weekGreen = "border-width:1px; border-style:solid;background-color:#9EE2AA;word-wrap:break-word;word-break:break-all;";
                string bodyStyleLine = "border-width: 1px;border-style: solid;padding: 5px;vertical-align: top;word-wrap:break-word;word-break:break-all;";
                MFG_JBMKSub entity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                MFG_JBMK oneEntity = DataFactory.Database().FindEntityByWhere<MFG_JBMK>(" and id='" + entity.mainid + "'");
                //DataTable isExistsDt = DataFactory.Database().FindTableBySql(string.Format("select * from MFG_JBMKSub where id='{0}' and qrr='{1}' and   qrsj is not null", KeyValue, ManageProvider.Provider.Current().UserName));
                if (true)//if (!DataHelper.IsExistRows(isExistsDt))
                {
                    string bc = "";
                    DateTime dtBD = new DateTime();
                    switch (oneEntity.jbbc)
                    {
                        case "白":
                            bc = "白-中";
                            dtBD = Convert.ToDateTime("16:30");
                            break;
                        case "中":
                            bc = "中-夜";
                            dtBD = Convert.ToDateTime("00:30");
                            break;
                        case "夜":
                            bc = "夜-白";
                            dtBD = Convert.ToDateTime("08:30");
                            break;
                        default:
                            break;
                    }
                    var Message = "确认成功。";
                    int IsOk = 0;
                    if (((TimeSpan)(dtBD - DateTime.Now)).Minutes <= 30 && ((TimeSpan)(dtBD - DateTime.Now)).Minutes >= 0)
                    {
                        List<MFG_JBMKSubSon> entityCn = DataFactory.Database().FindListBySql<MFG_JBMKSubSon>("select * from MFG_JBMKSubSon where mainid='" + entity.id + "' order by idx");
                        StringBuilder sbSon = new StringBuilder();
                        DataFactory.Database().ExecuteBySql(new StringBuilder(string.Format(@"UPDATE MFG_JBMKSub SET qrrid='{1}',qrr='{2}',qrsj='{3}' WHERE id = '{0}'   ", KeyValue, ManageProvider.Provider.Current().UserId, ManageProvider.Provider.Current().UserName, DateTime.Now.ToString())));
                        sbSon.Append("<table style='border: 1px solid black; border-collapse: collapse;'>");
                        sbSon.Append("<th style=\"" + weekGreen + "\">人员</th><th style=\"" + weekGreen + "\">工序</th><th style=\"" + weekGreen + "\">设备</th><th style=\"" + weekGreen + "\">件码</th><th style=\"" + weekGreen + "\">工装序号</th><th style=\"" + weekGreen + "\">刀具序号</th><th style=\"" + weekGreen + "\">检具序号</th><th style=\"" + weekGreen + "\">样板数</th><th style=\"" + weekGreen + "\">加工单</th><th style=\"" + weekGreen + "\">目标量</th>");
                        foreach (MFG_JBMKSubSon sg in entityCn)
                        {
                            string sqls = string.Format(@"select 刀具编号 from MFG_刀具管理 where bid =(select id from  MFG_刀具登记 where sbm='{0}'and 类别='刀具' )", sg.shebei);
                            DataTable dtt = DataFactory.Database().FindTableBySql(sqls);
                            sg.djxh = "";
                            if (dtt.Rows.Count > 0)
                            {
                                int num = dtt.Rows.Count - 1;
                                for (int f = 0; f < dtt.Rows.Count; f++)
                                {
                                    if (num == f)
                                    {
                                        sg.djxh += dtt.Rows[f]["刀具编号"].ToString();
                                    }
                                    else
                                    {
                                        sg.djxh += dtt.Rows[f]["刀具编号"].ToString() + ",";
                                    }

                                }
                            }
                            else
                            {
                                sg.djxh = "N/A";
                            }
                            sqls = string.Format(@"select 刀具编号 from MFG_刀具管理 where bid =(select id from  MFG_刀具登记 where sbm='{0}'  and 类别='检具' )", sg.shebei);
                            dtt = DataFactory.Database().FindTableBySql(sqls);
                            sg.jjxh = "";
                            if (dtt.Rows.Count > 0)
                            {
                                int num = dtt.Rows.Count - 1;
                                for (int f = 0; f < dtt.Rows.Count; f++)
                                {
                                    if (num == f)
                                    {
                                        sg.jjxh += dtt.Rows[f]["刀具编号"].ToString();
                                    }
                                    else
                                    {
                                        sg.jjxh += dtt.Rows[f]["刀具编号"].ToString() + ",";
                                    }

                                }
                            }
                            else
                            {
                                sg.jjxh = "N/A";
                            }
                            sqls = string.Format(@"select 刀具编号 from MFG_刀具管理 where bid =(select id from  MFG_刀具登记 where sbm='{0}'  and 类别='工装' )", sg.shebei);
                            dtt = DataFactory.Database().FindTableBySql(sqls);
                            sg.gzxh = "";
                            if (dtt.Rows.Count > 0)
                            {
                                int num = dtt.Rows.Count - 1;
                                for (int f = 0; f < dtt.Rows.Count; f++)
                                {
                                    if (num == f)
                                    {
                                        sg.gzxh += dtt.Rows[f]["刀具编号"].ToString();
                                    }
                                    else
                                    {
                                        sg.gzxh += dtt.Rows[f]["刀具编号"].ToString() + ",";
                                    }

                                }
                            }
                            else
                            {
                                sg.gzxh = "N/A";
                            }
                            sbSon.Append("<tr><td style='border: 1px solid black;'>" + (sg.idx + 1) + "、" + sg.rynr + "</td><td style='border: 1px solid black;'>" + sg.gongxu + "</td><td style='border: 1px solid black;'>" + sg.shebei + "</td><td style='border: 1px solid black;'>" + sg.partcode + "</td><td style='border: 1px solid black;'>" + sg.gzxh + "</td><td style='border: 1px solid black;'>" + sg.djxh + "</td><td style='border: 1px solid black;'>" + sg.jjxh + "</td><td style='border: 1px solid black;'>" + sg.yjs + "</td><td style='border: 1px solid black;'>" + sg.jgd + "</td><td style='border: 1px solid black;text-align:right;'>" + sg.mbl + "</td></tr>");
                        }
                        sbSon.Append("</table>");
                        List<MFG_JBMKSubSonAq> entityAq = DataFactory.Database().FindListBySql<MFG_JBMKSubSonAq>("select * from MFG_JBMKSubSonAq where mainid='" + entity.id + "'  order by idx");
                        StringBuilder sbSonAq = new StringBuilder();
                        foreach (MFG_JBMKSubSonAq sg in entityAq)
                        {
                            sbSonAq.Append((sg.idx + 1) + "、" + sg.aqnr + "</br>");
                        }

                        List<MFG_JBMKSubSonTsyq> entityTsyq = DataFactory.Database().FindListBySql<MFG_JBMKSubSonTsyq>("select * from MFG_JBMKSubSonTsyq where mainid='" + entity.id + "'  order by idx");
                        StringBuilder sbSonTsyq = new StringBuilder();
                        foreach (MFG_JBMKSubSonTsyq sg in entityTsyq)
                        {
                            sbSonTsyq.Append((sg.idx + 1) + "、" + sg.tsyqnr + "</br>");
                        }
                        StringBuilder sb = new StringBuilder();
                        sb.Append("<table style=\"border-width: 1px;border-collapse: collapse;\">");
                        sb.Append("<tr>");
                        sb.Append("<td style=\"" + bodyStyleLine + "\">交班人员</td><td style=\"" + bodyStyleLine + "\">" + entity.CreateUserName + "</td>");
                        sb.Append("</tr>");
                        sb.Append("<tr>");
                        sb.Append("<td style=\"" + bodyStyleLine + "\">接班人员</td><td style=\"" + bodyStyleLine + "\">" + entity.qrr + "</td>");
                        sb.Append("</tr>");
                        sb.Append("</table>");
                        sb.Append("</br>");
                        sb.Append("<table style=\"border-width: 1px;border-collapse: collapse;\">");
                        sb.Append("<tr style=\"text-align:left;vertical-align: top;\">");
                        sb.Append("<th style=\"" + weekGreen + "\">项目</th><th style=\"" + weekGreen + "\">交待内容</th>");
                        sb.Append("</tr>");
                        sb.Append("<tr>");
                        sb.Append("<td style=\"" + bodyStyleLine + "\">安全事项</td><td style=\"" + bodyStyleLine + "\">" + sbSonAq + "</td>");
                        sb.Append("</tr>");
                        sb.Append("<tr>");
                        sb.Append("<td style=\"" + bodyStyleLine + "\">产能事项</td><td style=\"" + bodyStyleLine + "\">" + sbSon + "</td>");
                        sb.Append("</tr>");
                        sb.Append("<tr>");
                        sb.Append("<td style=\"" + bodyStyleLine + "\">特殊要求</td><td style=\"" + bodyStyleLine + "\">" + sbSonTsyq + "</td>");
                        sb.Append("</tr>");
                        sb.Append("</table>");
                        Base_User user = DataFactory.Database().FindEntityByWhere<Base_User>(" and userid='" + entity.CreateUserId + "'");
                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { user.Email }, new List<string> { "liufu.pan@herm-archer.com", "peter.tang@herm-archer.com", "lingxian.shen@herm-archer.com", "allan.zhu@herm-archer.com", "kyle.sun@herm-archer.com", "dongfei.cai@herm-archer.com", "Yousong.Chen@herm-archer.com", "PMC@herm-archer.com", "lan.ji@herm-archer.com" },null, null, "交班确认（" + DateTime.Now.ToString("yyyyMMdd") + bc + "）", "以下是交班内容，请仔细查看！</br>" + sb);
                
                        return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
                    }
                    else
                    {
                        return Content(new JsonMessage { Success = false, Code = "-1", Message = "请在上班前30分钟内确认，其余时间均为非法时间。" }.ToString());
                    }
                }
                else
                {
                    //return Content(new JsonMessage { Success = false, Code = "-1", Message = "已经确认过了，请勿重复确认。" }.ToString());
                }

                //EmailUtil.SendSmtpEmailThread(new List<string> { user.Email }, new List<string> { "kyle.sun@herm-archer.com" }, null, null, "交班事项", "以下是交班内容，请仔细查看后点击确认接班按钮！</br>" + sb);

            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }


        public ActionResult Show(string value)
        {
            string sql = string.Format(@"select distinct 工单号 as Code  from PMC_WIP生产计划 where 工单号 <> 'N/A'  and (是否关闭 is null or  是否关闭='否') and 工单号 like '%{0}%'", value);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            if (dt.Rows.Count > 0)
            {
                return Content(new JsonMessage { Message = dt.Rows[0]["Code"].ToString() }.ToString());
            }
            return Content(new JsonMessage { Message = "" }.ToString());
        }
        /// <summary>
        /// 提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [StorageLogin]
        [LoginAuthorize]
        public virtual ActionResult SubmitFormNew(MFG_JBMKSub entity, List<MFG_JBMKSubSon> entitySon, List<MFG_JBMKSubSonAq> entitySonAq, List<MFG_JBMKSubSonTsyq> entitySonTsyq, string KeyValue)
        {
            try
            {
                IDatabase database = DataFactory.Database();
                DbTransaction isOpenTrans = database.BeginTrans();
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    MFG_JBMKSub Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);

                    database.Delete("MFG_JBMKSubSon", "mainid", KeyValue, isOpenTrans);
                    foreach (MFG_JBMKSubSon sg in entitySon)
                    {
                        if (sg.rynr != "" && sg.rynr != "&nbsp;" && sg.rynr != null)
                        {
                            sg.Create();
                            sg.mainid = KeyValue;
                            sg.idx = entitySon.IndexOf(sg);
                            database.Insert<MFG_JBMKSubSon>(sg, isOpenTrans);
                        }
                    }

                    database.Delete("MFG_JBMKSubSonAq", "mainid", KeyValue, isOpenTrans);
                    foreach (MFG_JBMKSubSonAq sg in entitySonAq)
                    {
                        if (sg.aqnr != "" && sg.aqnr != "&nbsp;" && sg.aqnr != null)
                        {
                            sg.Create();
                            sg.mainid = KeyValue;
                            sg.idx = entitySonAq.IndexOf(sg);
                            database.Insert<MFG_JBMKSubSonAq>(sg, isOpenTrans);
                        }
                    }

                    database.Delete("MFG_JBMKSubSonTsyq", "mainid", KeyValue, isOpenTrans);
                    foreach (MFG_JBMKSubSonTsyq sg in entitySonTsyq)
                    {
                        if (sg.tsyqnr != "" && sg.tsyqnr != "&nbsp;" && sg.tsyqnr != null)
                        {
                            sg.Create();
                            sg.mainid = KeyValue;
                            sg.idx = entitySonTsyq.IndexOf(sg);
                            database.Insert<MFG_JBMKSubSonTsyq>(sg, isOpenTrans);
                        }
                    }

                    this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    entity.rqsj = DateTime.Now;
                    IsOk = repositoryfactory.Repository().Insert(entity);
                    foreach (MFG_JBMKSubSon sg in entitySon)
                    {
                        if (sg.rynr != "" && sg.rynr != "&nbsp;" && sg.rynr != null)
                        {
                            sg.Create();
                            sg.mainid = entity.id;
                            sg.idx = entitySon.IndexOf(sg);
                            database.Insert<MFG_JBMKSubSon>(sg, isOpenTrans);
                        }
                    }

                    foreach (MFG_JBMKSubSonAq sg in entitySonAq)
                    {
                        if (sg.aqnr != "" && sg.aqnr != "&nbsp;" && sg.aqnr != null)
                        {
                            sg.Create();
                            sg.mainid = entity.id;
                            sg.idx = entitySonAq.IndexOf(sg);
                            database.Insert<MFG_JBMKSubSonAq>(sg, isOpenTrans);
                        }
                    }

                    foreach (MFG_JBMKSubSonTsyq sg in entitySonTsyq)
                    {
                        if (sg.tsyqnr != "" && sg.tsyqnr != "&nbsp;" && sg.tsyqnr != null)
                        {
                            sg.Create();
                            sg.mainid = entity.id;
                            sg.idx = entitySonTsyq.IndexOf(sg);
                            database.Insert<MFG_JBMKSubSonTsyq>(sg, isOpenTrans);
                        }
                    }
                    this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }
                database.Commit();
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult BinDingItemsJsonToo()
        {
            string sql = string.Format(" select sbm FullName,'' code from 	 MFG_刀具登记 ");
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(list.ToJson());
        }

        [LoginAuthorize]
        public ActionResult SetSgqk(string KeyValue, string year, string ofer)
        {
            string strJson = "";
            List<MFG_JBMKSubSon> lsg = DataFactory.Database().FindList<MFG_JBMKSubSon>(" and mainid='" + KeyValue + "' order by idx ");

            for (int i = 0; i < lsg.Count; i++)
            {

                string sql = string.Format(@"
delete from   MFG_JBMKSubSon   where  jgd='A' and gongxu='A'
update MFG_JBMKSubSon set gongxu=null where gongxu='&nbsp;'
select SUM(进出数量) as num from (
	select 进出数量,case when 设备编号!='' then  (select top 1 devicedesc from [10.2.50.27].myoa.dbo.T_Me_Device where 设备编号 like sbbh) else '' end sb  from PMC_WIP生产计划 a
	left join PMC_WIP进出登记记录 b on a.生产计划ID=b.生产计划ID 
	where 班次='{3}' and  工单号='{0}' and 工序='{1}' and 登记类型='入' and convert(char(10),登记时间,21) ='{2}' and 设备编号 is not null
	 )  t   where  sb like '%{4}%'", lsg[i].jgd, lsg[i].gongxu, year, ofer, lsg[i].shebei);

                DataTable dt = DataFactory.Database().FindTableBySql(sql);
                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0]["num"].ToString() != "")
                    {
                        lsg[i].xtwcl = dt.Rows[0]["num"].ToString();
                    }
                    else
                    {
                        lsg[i].xtwcl = "0";
                    }
                }
                string sqls = string.Format(@"select 刀具编号 from MFG_刀具管理 where bid =(select id from  MFG_刀具登记 where sbm='{0}' )", lsg[i].shebei);
                DataTable dtt = DataFactory.Database().FindTableBySql(sqls);
                lsg[i].djxh = "";
                if (dtt.Rows.Count > 0)
                {
                    int num = dtt.Rows.Count - 1;
                    for (int f = 0; f < dtt.Rows.Count; f++)
                    {
                        if (num == f)
                        {
                            lsg[i].djxh += dtt.Rows[f]["刀具编号"].ToString();
                        }
                        else
                        {
                            lsg[i].djxh += dtt.Rows[f]["刀具编号"].ToString() + ",";
                        }

                    }
                }


            }



            if (lsg.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            // strJson = lsg.ToJson();
            return Content(strJson);
        }
        [LoginAuthorize]
        public ActionResult SetAqqk(string KeyValue)
        {
            string strJson = "";
            List<MFG_JBMKSubSonAq> lsg = DataFactory.Database().FindList<MFG_JBMKSubSonAq>(" and mainid='" + KeyValue + "' order by idx ");
            if (lsg.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);
        }
        [LoginAuthorize]
        public ActionResult SetTsyqqk(string KeyValue)
        {
            string strJson = "";
            List<MFG_JBMKSubSonTsyq> lsg = DataFactory.Database().FindList<MFG_JBMKSubSonTsyq>(" and mainid='" + KeyValue + "' order by idx ");
            if (lsg.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);
        }
        public ActionResult ExcelImportDialogTo()
        {
            string KeyValue = Request.Params["KeyValue"].ToString();
            ViewBag.id = KeyValue;
            return View();
        }
        public ActionResult ImportExelToA()
        {
            string KeyValue = Request.Params["KeyValue"].ToString();
            int IsOk = 1;//导入状态
            DataTable Result = new DataTable();//导入错误记录表
            try
            {
                StringBuilder sb_table = new StringBuilder();
                HttpFileCollectionBase files = Request.Files;
                HttpPostedFileBase file = files["filePath"];//获取上传的文件
                string fullname = file.FileName;
                string IsXls = System.IO.Path.GetExtension(fullname).ToString().ToLower();//System.IO.Path.GetExtension获得文件的扩展名
                if (!IsXls.EndsWith(".xls") && !IsXls.EndsWith(".xlsx"))
                {
                    IsOk = 0;
                }
                else
                {
                    DataTable dt;
                    string filename = Guid.NewGuid().ToString() + ".xls";
                    if (fullname.EndsWith(".xlsx"))
                    {
                        filename = Guid.NewGuid().ToString() + ".xlsx";
                    }
                    if (file != null && file.FileName != "")
                    {
                        string msg = UploadHelper.FileUpload(file, Server.MapPath("~/Resource/UploadFile/ImportExcel/"), filename);
                    }
                    IDatabase database = DataFactory.Database();
                    DbTransaction isOpenTrans = database.BeginTrans();
                    dt = ExcelToDataTableTo(Server.MapPath("~/Resource/UploadFile/ImportExcel/") + filename);
                    if (dt.Rows.Count > 0)
                    {
                        database.Delete("MFG_JBMKSubSon", "mainid", KeyValue, isOpenTrans);
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (dt.Rows[i][0].ToString() != "")
                            {
                                MFG_JBMKSubSon sg = new MFG_JBMKSubSon();
                                sg.Create();
                                sg.rynr = dt.Rows[i][0].ToString();
                                sg.gongxu = dt.Rows[i][1].ToString();
                                sg.shebei = dt.Rows[i][2].ToString();
                                sg.partcode = dt.Rows[i][3].ToString();
                                sg.gzxh = dt.Rows[i][4].ToString();
                                sg.djxh = dt.Rows[i][5].ToString();
                                sg.jjxh = dt.Rows[i][6].ToString();
                                sg.yjs = dt.Rows[i][7].ToString();
                                sg.jgd = dt.Rows[i][8].ToString();
                                sg.mbl = dt.Rows[i][9].ToString();
                                sg.mainid = KeyValue;
                                sg.idx = i;
                                IsOk = database.Insert<MFG_JBMKSubSon>(sg, isOpenTrans);
                            }

                        }
                        database.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Add, "-1", "异常错误：" + ex.Message);
                IsOk = 0;
            }
            if (Result.Rows.Count > 0)
            {
                IsOk = 0;
            }
            var JsonData = new
            {
                Status = IsOk > 0 ? "true" : "false",
                ResultData = Result,
                IsOK = IsOk
            };
            return Content(JsonData.ToJson());
        }
        private static string ConnectionString(string fileName)
        {
            bool isExcel2003 = fileName.EndsWith(".xls");
            string connectionString = string.Format(
                isExcel2003
                     ? "Provider=Microsoft.Jet.OLEDB.4.0;Data Source={0};Extended Properties=\"Excel 8.0;HDR=YES;IMEX=1;\""
                    : "Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0};Extended Properties=\"Excel 12.0 Xml;HDR=YES;IMEX=1;\"",
                fileName);
            return connectionString;
        }
        public static DataTable ExcelToDataTableTo(string filename)
        {
            OleDbConnection myConn = new OleDbConnection(ConnectionString(filename));
            try
            {
                myConn.Open();
                //返回Excel的架构，包括各个sheet表的名称,类型，创建时间和修改时间等
                DataTable dtSheetName = myConn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "Table" });
                string sheetName = dtSheetName.Rows[0]["TABLE_NAME"].ToString();
                DataSet ds;
                string strCom = string.Format(" SELECT * FROM [{0}]", sheetName + "A:J");
                OleDbDataAdapter myCommand = new OleDbDataAdapter(strCom, myConn);
                ds = new DataSet();
                myCommand.Fill(ds);
                myConn.Close();
                return ds.Tables[0];
            }
            catch (Exception)
            {
                myConn.Close();
                myConn.Dispose();
                throw;
            }
        }

        public ActionResult YGIndex()
        {
            return View();
        }

        public ActionResult WZGTT(string jm, string name, string qtime, string htime, string gonx)
        {
            string str = "";
            if (jm != "" && jm != null)
            {
                str += " and partcode='" + jm + "' ";
            }
            if (name != "" && name != null)
            {
                str += " and rynr='" + name + "' ";
            }
            if (gonx != "" && gonx != null && gonx != "==请选择工序==")
            {
                str += " and gongxu='" + gonx + "' ";
            }
            string sql = string.Format(@"select mainid,wcl,rynr,shebei,partcode,jgd,gongxu,CONVERT(varchar(10),CreateDate,120)  CreateDate,(SELECT top 1 jbbc FROM MFG_JBMK d WHERE 1=1 and d.id=(select top 1  b.mainid from MFG_JBMKSub b where id=a.mainid) order by jbrq desc) bc
 from MFG_JBMKSubSon a where 1=1 {0} and CreateDate>='{1}' and CreateDate<='{2}' and wcl is not  null order by CreateDate desc", str, qtime, htime);
            DataTable dtt = DataFactory.Database().FindTableBySql(sql);
            return Content(dtt.ToJson());
        }
    }
}