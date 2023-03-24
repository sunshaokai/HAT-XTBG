using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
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
    /// S_HR_CheckRecord[人事考勤表]控制器
    /// </summary>
    public class S_HR_CheckRecordController : PublicController<S_HR_CheckRecord>
    {
        S_HR_CheckRecordBll S_HR_CheckRecordbll = new S_HR_CheckRecordBll();
        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageListJson(string realname, string starttime, string endtime, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = S_HR_CheckRecordbll.GetPageList(realname, starttime, endtime, ref jqgridparam);
                TimerTasks ssk = new TimerTasks();
                for (int i = 0; i < ListData.Rows.Count; i++)
                {
                    ListData.Rows[i]["html"] = ssk.QJJLCX(ListData.Rows[i]["realname"].ToString(), Convert.ToDateTime(ListData.Rows[i]["checkdate"]).ToString("yyyy/MM/dd"));

                    ListData.Rows[i]["htmls"] = ssk.QJJLCXTo(ListData.Rows[i]["realname"].ToString(), Convert.ToDateTime(ListData.Rows[i]["checkdate"]).ToString("yyyy/MM/dd"));
                    if (ListData.Rows[i]["html"].ToString() == "")
                    {
                        ListData.Rows[i]["html"] = ssk.ASQJJLCXTo(ListData.Rows[i]["realname"].ToString(), Convert.ToDateTime(ListData.Rows[i]["checkdate"]).ToString("yyyy/MM/dd"));

                    }
                   
                }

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

        public ActionResult DCExcel(string realname, string starttime, string endtime)
        {

            #region 更新考勤表
            StringBuilder strSql = new StringBuilder();

            try
            {
                
            strSql.Append(@"select a.*,c.FullName as departmentname,'' html,'' htmls from S_HR_CheckRecord a
left join base_user b on a.code=b.code
left join Base_Department c on b.DepartmentId=c.DepartmentId where 1 = 1 and b.state in ('试用期','正式') and a.bc is not null ");

            if (!string.IsNullOrEmpty(realname))
            {
                strSql.Append(@" and a.realname like '%" + realname + "%'");
            }
            if (!string.IsNullOrEmpty(starttime) && starttime != "")
            {
                strSql.Append(@" AND a.checkdate >= '" + starttime + "'");
            }
            if (!string.IsNullOrEmpty(endtime) && endtime != "")
            {
                strSql.Append(@" AND a.checkdate <= '" + endtime + "'");
            }

            strSql.Append(@"union 
select a.*,c.FullName as departmentname,'','' from S_HR_CheckRecord a
left join base_user b on a.code=b.code
left join Base_Department c on b.DepartmentId=c.DepartmentId where 1 = 1 and b.state in ('已离职') and TurnoverTime >= '" + starttime + "'  and a.bc is not null");

            if (!string.IsNullOrEmpty(realname))
            {
                strSql.Append(@" and a.realname like '%" + realname + "%'");
            }
            if (!string.IsNullOrEmpty(starttime) && starttime != "")
            {
                strSql.Append(@" AND a.checkdate >= '" + starttime + "'");
            }
            if (!string.IsNullOrEmpty(endtime) && endtime != "")
            {
                strSql.Append(@" AND a.checkdate <= '" + endtime + "'");
            }
            DataTable ListData = DataFactory.Database().FindTableBySql(strSql.ToString());
            TimerTasks ssk = new TimerTasks();

            string tsql = string.Format(@" delete from Base_kqxzmb");
            DataFactory.Database().FindTableBySql(tsql);
            for (int i = 0; i < ListData.Rows.Count; i++)
            {
                ListData.Rows[i]["html"] = ssk.QJJLCX(ListData.Rows[i]["realname"].ToString(), Convert.ToDateTime(ListData.Rows[i]["checkdate"]).ToString("yyyy/MM/dd"));

                ListData.Rows[i]["htmls"] = ssk.QJJLCXTo(ListData.Rows[i]["realname"].ToString(), Convert.ToDateTime(ListData.Rows[i]["checkdate"]).ToString("yyyy/MM/dd"));
                if (ListData.Rows[i]["html"].ToString() == "")
                {
                    ListData.Rows[i]["html"] = ssk.ASQJJLCXTo(ListData.Rows[i]["realname"].ToString(), Convert.ToDateTime(ListData.Rows[i]["checkdate"]).ToString("yyyy/MM/dd"));

                }
                string sql = string.Format(@"insert into Base_kqxzmb values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}')", ListData.Rows[i]["id"].ToString()
                    , ListData.Rows[i]["code"].ToString(), ListData.Rows[i]["signid"].ToString(), ListData.Rows[i]["checkdate"].ToString(), ListData.Rows[i]["realname"].ToString(), ListData.Rows[i]["xq"].ToString(), ListData.Rows[i]["bc"].ToString(), ListData.Rows[i]["sfzcsb"].ToString(), ListData.Rows[i]["sbsj"].ToString(), ListData.Rows[i]["xbsj"].ToString(), ListData.Rows[i]["hs"].ToString()
                    , ListData.Rows[i]["bz"].ToString(), ListData.Rows[i]["cfbt"].ToString(), ListData.Rows[i]["departmentname"].ToString(), ListData.Rows[i]["html"].ToString(), ListData.Rows[i]["htmls"].ToString());
                DataTable dt = DataFactory.Database().FindTableBySql(sql);
            }
            }
            catch (Exception )
            {

                throw;
            }

            #endregion


            #region 下载
            try
            {


                Dictionary<int[], string> intDic = new Dictionary<int[], string>();
                for (int i = 0; i < 35; i++)
                {
                    if (Convert.ToDateTime(Convert.ToDateTime(starttime).AddDays(i).ToString("yyyy-MM-dd")) <= Convert.ToDateTime(endtime))
                    {
                        intDic.Add(new int[] { 1, 9 + i }, Convert.ToDateTime(starttime).AddDays(i).ToString("dd"));
                        string namesql = "";
                        if (realname!="")
                        {
                            namesql = "and RealName ='"+realname+"'";
                        }
                        string gsqk = string.Format(@"select * from  Base_User where State in('正式','试用期') and RealName not in('唐宁   Base USA','超级管理员','保安','唐尧') {0} order by EntryTime asc",namesql);
                        DataTable dtsk = DataFactory.Database().FindTableBySql(gsqk);
                        for (int j = 0; j < dtsk.Rows.Count; j++)
                        {
                            //基本信息

                            intDic.Add(new int[] { 3 + j, 0 }, dtsk.Rows[j]["RealName"].ToString());
                            //intDic.Add(new int[] { 3 + j, 1 }, dtsk.Rows[j]["RealName"].ToString());
                            //intDic.Add(new int[] { 3 + j, 2 }, dtsk.Rows[j]["RealName"].ToString());
                            string cstsql = string.Format(@"  select id,email,departmentname,realname,xctype,entrytime,jxts,gzts,kcts,sjts,bjts,cbts,positivetime,zzts,dylz,rzq,lzh,sjss,bjss,jbss,zbcs,wbcs,dbbz,ps,zm,fd,jj,ownemail=(case when entrytime >=  '{0}' and entrytime <='{1}' then ownemail else '' end),
 identitycardnumber=(case when entrytime >=  '{0}' and entrytime <='{1}' then identitycardnumber else '' end),
 housingfund=(case when entrytime >=  '{0}' and entrytime <='{1}' then housingfund else '' end),
 bankcard=(case when entrytime >=  '{0}' and entrytime <='{1}' then bankcard else '' end),sortcode= row_number() OVER(ORDER BY DepartmentName,sortcode asc) from Base_Kaoqingqueren
 where year='{0}'  and mouth ='{1}' and realname='{2}'  order by departmentname, sortcode asc",starttime,endtime, dtsk.Rows[j]["RealName"].ToString());
                                DataTable dtsr = DataFactory.Database().FindTableBySql(cstsql);
                            if (dtsr.Rows.Count>0)
                            {
                                   intDic.Add(new int[] { 3 + j, 1 }, dtsr.Rows[0]["jxts"].ToString());
                                 intDic.Add(new int[] { 3 + j, 1 }, dtsr.Rows[0]["jxts"].ToString());
                                 intDic.Add(new int[] { 3 + j, 5 }, dtsr.Rows[0]["sjts"].ToString());
                                 intDic.Add(new int[] { 3 + j, 8 }, dtsr.Rows[0]["bjts"].ToString());
                            }
                         
                            string kqsql = string.Format(@"select * from (
select *, convert(varchar(10),cast(checkdate as datetime),120) as mydate from Base_kqxzmb
) t where realname='{0}'  and mydate like  '%{1}%'", dtsk.Rows[j]["RealName"].ToString(), Convert.ToDateTime(starttime).AddDays(i).ToString("yyyy-MM-dd"));
                            DataTable cssql = DataFactory.Database().FindTableBySql(kqsql);
                            if (Convert.ToDateTime(starttime).AddDays(i) >= DateTime.Now)
                            {
                                intDic.Add(new int[] { 3 + j, 9 + i }, "--");
                            }
                            else
                            {
                                if (cssql.Rows.Count > 0)
                                {
                                    if (cssql.Rows[0]["html"].ToString() != "" || cssql.Rows[0]["htmls"].ToString() != "")
                                    {
                                        intDic.Add(new int[] { 3 + j, 9 + i }, cssql.Rows[0]["html"].ToString().Replace("<br/>", "、") + cssql.Rows[0]["htmls"].ToString().Replace("<br/>", "、"));
                                    }
                                    else
                                    {
                                        intDic.Add(new int[] { 3 + j, 9 + i }, "正常");
                                    }

                                }
                                else
                                {
                                    intDic.Add(new int[] { 3 + j, 9 + i }, "休息");
                                }
                            }

                        }
                    }
                }

                //for (int i = 0; i < dtsk.Rows.Count; i++)
                //{

                //}

                string name = "考勤报表" + DateTime.Now.ToString("yyyyMMddmmss");

                //读取本地模板并复制一份到客户端下载路径
                FileInfo newFileInfo = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\考勤报表.xls");
                string downFileNewPath = @"~\Resource\Document\PMC\" + name + @".xls";
                string absoluteFileName = AppDomain.CurrentDomain.BaseDirectory + @"\Resource\Document\PMC\" + name + @".xls";
                newFileInfo.CopyTo(absoluteFileName, true);
                //DeriveExcel.DataToExcel(absoluteFileName, stringDic, null);
                DeriveExcel.DataToExcelAutoSheet(absoluteFileName, "月度汇总", intDic, null);
                //使用流向前端响应
                FileStream fs = new FileStream(absoluteFileName, FileMode.Open);
                return File(fs, "application/vnd.ms-excel", Url.Encode(name + ".xls"));
            }
            catch (Exception )
            {
                throw;
            }
            #endregion
        }
        public ActionResult SetBind(string KeyValue, string cb)
        {
            try
            {
                string[] strKeyValue = KeyValue.Split(',');
                for (int i = 0; i < strKeyValue.Length; i++)
                {
                    if (cb == "1")
                    {
                        StringBuilder sql = new StringBuilder(string.Format(@"update S_HR_CheckRecord set cfbt=cfbt+1 where id='{1}'", cb, strKeyValue[i]));
                        int count = DataFactory.Database().ExecuteBySql(sql);
                    }
                    else if (cb == "0")
                    {
                        StringBuilder sql = new StringBuilder(string.Format(@"update S_HR_CheckRecord set cfbt=cfbt-1 where id='{1}'", cb, strKeyValue[i]));
                        int count = DataFactory.Database().ExecuteBySql(sql);
                    }

                }
                return Content(new JsonMessage { Success = false, Code = "1", Message = "设置成功" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "设置失败：" + ex.StackTrace }.ToString());
            }
        }
    }
}