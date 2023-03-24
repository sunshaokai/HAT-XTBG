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
using System.Linq;
using System.Text;
using System.Web;

using System.Web.Mvc;
using System.Reflection;

namespace LeaRun.WebApp.Areas.CommonModule.Controllers
{
    /// <summary>
    /// XFJL[下发记录监控表]控制器
    /// </summary>

    public class XFJLController : PublicController<XFJL>
    {
        public ActionResult LSIndex()
        {
            return View();
        }
        /// <summary>
        /// 公共删除子表的方法
        /// </summary>
        /// <param name="KeyValue">主表ID</param>
        /// <param name="SonTable">子表名</param>
        /// <returns></returns>
        public ActionResult PublicDeleteSon(String KeyValue, String SonTable)
        {
            DbTransaction transaction = DataFactory.Database().BeginTrans();
            try
            {
                XFJLBll xfjbll = new XFJLBll();
                String message = xfjbll.PublicDeleteSonSql(KeyValue, SonTable, transaction);
                transaction.Commit();
                return Content(new JsonMessage { Success = true, Code = "1", Message = message }.ToString());
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return Content(new JsonMessage { Success = true, Code = "-1", Message = "删除失败" }.ToString());
            }
        }



        public ActionResult GridPageJsonData(string keywords, JqGridParam jqgridparam)
        {
            XFJLBll xfjbll = new XFJLBll();
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = xfjbll.GetPageListData(keywords, jqgridparam);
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

        public ActionResult GridPageJsonDatals(string keywords, JqGridParam jqgridparam)
        {
            XFJLBll xfjbll = new XFJLBll();
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = xfjbll.GetPageListDatals(keywords, jqgridparam);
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

        //存放sql的工具控制器
        public static void recordSql(string tablename, string sqlid, string jobnumber, string operation, string operationfield, string operationfieldvalue, string state, DbTransaction isOpenTrans)
        {
            XFJLBll xfjbll = new XFJLBll();
            int i = xfjbll.saveSqlXFJL(tablename, sqlid, jobnumber, operation, operationfield, operationfieldvalue, state, isOpenTrans);
        }
        /// <summary>
        /// 反射得到实体类的字段名称和值
        /// var dict = GetProperties(model);
        /// </summary>
        /// <typeparam name="T">实体类</typeparam>
        /// <param name="t">实例化</param>
        /// <returns></returns>
        public static Dictionary<object, object> GetProperties<T>(T t)
        {
            var ret = new Dictionary<object, object>();
            if (t == null) { return null; }
            PropertyInfo[] properties = t.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
            if (properties.Length <= 0) { return null; }
            foreach (PropertyInfo item in properties)
            {
                string name = item.Name;
                object value = item.GetValue(t, null);
                if (item.PropertyType.IsValueType || item.PropertyType.Name.StartsWith("String"))
                {
                    ret.Add(name, value);
                }
            }
            return ret;
        }


        //下发中心控制器
        public ActionResult xfContrller(string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            IDatabase databaseson = DataFactory.Database();

            DbTransaction isOpenTrans = database.BeginTrans();//事务
            String success = "";

            XFJLBll xfjbll = new XFJLBll();
            //测试用string 模仿数据唯一标识
            //            String key = "838BE663-F4DE-47F1-8E37-D8E190217E3C";
            //通过key查询属于什么类型以及分解字段
            try
            {
                XFJL xfjl = xfjbll.findFieldstate(KeyValue);
                String[] fields = null;
                String[] fieldvalues = null;
                if (xfjl.operationfield != null)
                {
                    fields = xfjl.operationfield.Split(new char[] { ',' });
                }

                if (xfjl.operationfieldvalue != null)
                {
                    xfjl.operationfieldvalue = xfjl.operationfieldvalue.Replace("\"", "");
                }
                if (xfjl.operationfieldvalue != null)
                {
                    fieldvalues = xfjl.operationfieldvalue.Split(new char[] { ',' });
                }

                //判断操作是哪种类型,作相应操作
                if (xfjl.operation == "c")//新增方案
                {
                    #region 新增数据同步
                    List<CHART> charts = xfjbll.findSonTables(xfjl.tablename);
                    foreach (CHART chart in charts)
                    {
                        List<CHARTSon> chartsons = xfjbll.findCHARTSons(chart.id);
                        Dictionary<string, String> ACs = new Dictionary<string, String>();
                        Dictionary<string, String> Bs = new Dictionary<string, String>();
                        Dictionary<string, String> D = new Dictionary<string, String>();
                        Dictionary<string, String> C = new Dictionary<string, String>();
                        String childLibrary = chart.server;
                        String childLibraryTable = chart.childlibrarytable;
                        databaseson = new DatabaseMore(childLibrary);
                        DbTransaction isOpenTransson = databaseson.BeginTrans();//事务
                        String msg = "";
                        foreach (CHARTSon chartson in chartsons)//循环字段
                        {
                            String mainfield = chartson.mainlibraryfield;
                            String mainfieldValue = "";
                            for (int i = 0; i < fields.Length; i++)
                            {
                                if (fields[i] == mainfield)
                                {
                                    mainfieldValue = fieldvalues[i];
                                    break;
                                }
                            }
                            if (chartson.relation == "序列对应")
                            {
                                var cs = chartson.initialize.Split(new char[] { ',' });
                                if (cs.Length > 0)
                                {
                                    for (int k = 0; k < cs.Length; k++)
                                    {
                                        string key = cs[k].Split('-')[0];
                                        string value = cs[k].Split('-')[1];
                                        if (mainfieldValue == key)
                                        {
                                            ACs.Add(chartson.childlibraryfield, value);
                                        }
                                    }
                                }
                            }
                            if (chartson.relation == "父子级")
                            {
                                var cs = chartson.initialize.Split(new char[] { ',' });
                                if (cs.Length != 3 && cs.Length != 6)
                                {
                                    string cs4 = "";
                                    if (cs[0] == "1")
                                    {
                                        if (cs[1] == "role")
                                        {
                                            string dt1 = xfjbll.FindMainOnlyOneDataValue(cs[1], mainfieldValue, cs4);
                                            if (!string.IsNullOrEmpty(dt1))
                                            {
                                                DataTable dt2 = xfjbll.FindOnlyOneDataValue(cs[1], cs[0], dt1);
                                                if (dt2.Rows.Count > 0)
                                                {
                                                    ACs.Add(chartson.childlibraryfield, dt2.Rows[0][0].ToString());
                                                }
                                            }
                                        }
                                    }
                                    if (cs[0] == "0")
                                    {
                                        if (cs[1] == "role")
                                        {
                                            string dt1 = xfjbll.FindMainOnlyOneDataValue(cs[1], mainfieldValue, cs4);
                                            if (string.IsNullOrEmpty(dt1))
                                            {
                                                DataTable dt2 = xfjbll.FindOnlyOneDataValue(cs[1], cs[0], dt1);
                                                if (dt2.Rows.Count > 0)
                                                {
                                                    DataTable dt3 = xfjbll.FindOaDataValue(childLibrary, dt2.Rows[0][0].ToString());
                                                    if (dt3.Rows.Count > 0)
                                                    {
                                                        ACs.Add(chartson.childlibraryfield, dt3.Rows[0][0].ToString());
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    //需要表名以及字段及返回值
                                    DataTable dt = new DataTable();
                                    if (cs.Length == 3)
                                    {
                                        dt = xfjbll.FindMainId(childLibrary, mainfieldValue, cs[0], cs[1], cs[2], null, null, null);
                                    }
                                    else if (cs.Length == 6)
                                    {
                                        dt = xfjbll.FindMainId(childLibrary, mainfieldValue, cs[0], cs[1], cs[2], cs[3], cs[4], cs[5]);
                                    }

                                    if (DataHelper.IsExistRows(dt))
                                    {
                                        if (dt.Columns.Count > 1)
                                        {
                                            string column = dt.Columns[1].ToString();
                                            ACs.Add(column, dt.Rows[0][0].ToString());
                                        }
                                        else
                                        {
                                            ACs.Add(chartson.childlibraryfield, dt.Rows[0][0].ToString());
                                        }
                                    }
                                }
                            }

                            if (chartson.relation == "主外键")
                            {
                                msg = xfjbll.FindExist(childLibrary, childLibraryTable, chartson.childlibraryfield, mainfieldValue);
                                if (msg == "有数据")
                                {
                                    break;
                                }
                                ACs.Add(chartson.childlibraryfield, mainfieldValue);
                                D.Add(chartson.childlibraryfield, mainfieldValue);
                            }
                            if (chartson.relation == "初始")
                            {
                                Bs.Add(chartson.childlibraryfield, chartson.initialize);
                            }
                            else if (chartson.relation == "对应")
                            {
                                ACs.Add(chartson.childlibraryfield, mainfieldValue);
                            }
                        }
                        if (msg == "有数据")
                        {
                            ACs.Clear();
                            Bs.Clear();
                            C.Clear();
                            foreach (CHARTSon chartson in chartsons)
                            {
                                String mainfield = chartson.mainlibraryfield;
                                String mainfieldValue = "";
                                for (int i = 0; i < fields.Length; i++)
                                {
                                    if (fields[i] == mainfield)
                                    {
                                        mainfieldValue = fieldvalues[i];
                                        break;
                                    }
                                }
                                if (mainfieldValue == "null")
                                {
                                    continue;
                                }
                                if (chartson.relation == "初始")
                                {
                                    Bs.Add(chartson.childlibraryfield, chartson.initialize);
                                }
                                if (chartson.relation == "对应")
                                {
                                    ACs.Add(chartson.childlibraryfield, mainfieldValue);
                                }
                                if (chartson.relation == "主外键")
                                {
                                    C.Add(chartson.childlibraryfield, mainfieldValue);
                                }
                            }
                            success = xfjbll.UpdateChildFieldValue(childLibrary, childLibraryTable, ACs, C, Bs, isOpenTransson);
                            databaseson.Commit();
                            continue;
                        }
                        success = xfjbll.insertChildFieldValue(childLibrary, childLibraryTable, ACs, Bs, D, isOpenTransson);
                    }
                    int row = xfjbll.ustate(KeyValue, isOpenTrans);
                    database.Commit();
                    this.WriteLog(1, "" + xfjl.tablename + "", "新增：" + success + "");
                    return Content(new JsonMessage { Success = true, Code = "1", Message = "新增成功。" }.ToString());
                    #endregion
                }
                else if (xfjl.operation == "u")
                {
                    #region 更新数据同步
                    List<CHART> charts = xfjbll.findSonTables(xfjl.tablename);
                    foreach (CHART chart in charts)
                    {
                        List<CHARTSon> chartsons = xfjbll.findCHARTSons(chart.id);
                        Dictionary<string, String> ACs = new Dictionary<string, String>();
                        Dictionary<string, String> Bs = new Dictionary<string, String>();
                        Dictionary<string, String> C = new Dictionary<string, String>();
                        String childLibrary = chart.server;
                        String childLibraryTable = chart.childlibrarytable;
                        databaseson = new DatabaseMore(childLibrary);
                        DbTransaction isOpenTransson = databaseson.BeginTrans();//事务
                        foreach (CHARTSon chartson in chartsons)
                        {
                            String mainfield = chartson.mainlibraryfield;
                            String mainfieldValue = "";
                            for (int i = 0; i < fields.Length; i++)
                            {
                                if (fields[i] == mainfield)
                                {
                                    mainfieldValue = fieldvalues[i];
                                    break;
                                }
                            }
                            if (mainfieldValue == "null")
                            {
                                continue;
                            }
                            if (chartson.relation == "序列对应")
                            {
                                var cs = chartson.initialize.Split(new char[] { ',' });
                                if (cs.Length > 0)
                                {
                                    for (int k = 0; k < cs.Length; k++)
                                    {
                                        string key = cs[k].Split('-')[0];
                                        string value = cs[k].Split('-')[1];
                                        if (mainfieldValue == key)
                                        {
                                            ACs.Add(chartson.childlibraryfield, value);
                                        }
                                    }
                                }
                            }
                            if (chartson.relation == "父子级")
                            {
                                var cs = chartson.initialize.Split(new char[] { ',' });
                                if (cs.Length != 3 && cs.Length != 6)//3位是同步部门数据，2位是职位等数据
                                {
                                    string cs4 = "";
                                    for (int i = 0; i < fields.Length; i++)
                                    {
                                        if (fields[i] == cs[4])
                                        {
                                            cs4 = fieldvalues[i];
                                            break;
                                        }
                                    }
                                    if (cs[0] == "1")//eflow
                                    {
                                        if (cs[1] == "role")
                                        {
                                            string dt1 = xfjbll.FindMainOnlyOneDataValue(cs[1], mainfieldValue, cs4);
                                            if (!string.IsNullOrEmpty(dt1))
                                            {
                                                DataTable dt2 = xfjbll.FindOnlyOneDataValue(cs[1], cs[0], dt1);
                                                if (dt2.Rows.Count > 0)
                                                {
                                                    ACs.Add(chartson.childlibraryfield, dt2.Rows[0][0].ToString());
                                                }
                                            }
                                        }
                                    }
                                    if (cs[0] == "0")//myoa
                                    {
                                        if (cs[1] == "role")
                                        {
                                            string dt1 = xfjbll.FindMainOnlyOneDataValue(cs[1], mainfieldValue, cs4);
                                            if (!string.IsNullOrEmpty(dt1))
                                            {
                                                DataTable dt2 = xfjbll.FindOnlyOneDataValue(cs[1], cs[0], dt1);
                                                if (dt2.Rows.Count > 0)
                                                {
                                                    DataTable dt3 = xfjbll.FindOaDataValue(childLibrary, dt2.Rows[0][0].ToString());
                                                    if (dt3.Rows.Count > 0)
                                                    {
                                                        ACs.Add(chartson.childlibraryfield, dt3.Rows[0][0].ToString());
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    //需要表名以及字段及返回值
                                    DataTable dt = new DataTable();
                                    if (cs.Length == 3)
                                    {
                                        dt = xfjbll.FindMainId(childLibrary, mainfieldValue, cs[0], cs[1], cs[2], null, null, null);
                                    }
                                    else if (cs.Length == 6)
                                    {
                                        dt = xfjbll.FindMainId(childLibrary, mainfieldValue, cs[0], cs[1], cs[2], cs[3], cs[4], cs[5]);
                                    }

                                    if (DataHelper.IsExistRows(dt))
                                    {
                                        if (dt.Columns.Count > 1)
                                        {
                                            string column = dt.Columns[1].ToString();
                                            ACs.Add(column, dt.Rows[0][0].ToString());
                                        }
                                        else
                                        {
                                            ACs.Add(chartson.childlibraryfield, dt.Rows[0][0].ToString());
                                        }
                                    }
                                }
                            }
                            if (chartson.relation == "初始")
                            {
                                Bs.Add(chartson.childlibraryfield, chartson.initialize);
                            }
                            if (chartson.relation == "对应")
                            {
                                if ("eFlow_SqlServer".Equals(chart.server) && "UserName".Equals(chartson.childlibraryfield))
                                {

                                }
                                else
                                {
                                    ACs.Add(chartson.childlibraryfield, mainfieldValue);
                                }
                            }
                            if (chartson.relation == "主外键")
                            {
                                C.Add(chartson.childlibraryfield, mainfieldValue);
                            }
                        }
                        success = xfjbll.UpdateChildFieldValue(childLibrary, childLibraryTable, ACs, C, Bs, isOpenTransson);
                    }
                    int row = xfjbll.ustate(KeyValue, isOpenTrans);
                    database.Commit();
                    this.WriteLog(1, "" + xfjl.tablename + "", "修改：" + success);
                    return Content(new JsonMessage { Success = true, Code = "1", Message = "修改成功。" }.ToString());
                    #endregion
                }
                else
                {
                    #region 删除数据同步
                    List<CHART> charts = xfjbll.findSonTables(xfjl.tablename);
                    foreach (CHART chart in charts)
                    {
                        List<CHARTSon> chartsons = xfjbll.findCHARTSons(chart.id);
                        Dictionary<string, String> C = new Dictionary<string, String>();
                        String childLibrary = chart.server;
                        String childLibraryTable = chart.childlibrarytable;
                        databaseson = new DatabaseMore(childLibrary);
                        DbTransaction isOpenTransson = databaseson.BeginTrans();//事务

                        foreach (CHARTSon chartson in chartsons)
                        {
                            String mainfield = chartson.mainlibraryfield;
                            String mainfieldValue = "";
                            for (int i = 0; i < fields.Length; i++)
                            {
                                if (fields[i] == mainfield)
                                {
                                    if (i > 78)
                                    {

                                    }
                                    else
                                    {

                                        mainfieldValue = fieldvalues[i];
                                    }
                                    break;
                                }
                            }
                            if (chartson.relation == "主外键")
                            {
                                C.Add(chartson.childlibraryfield, mainfieldValue);
                            }
                        }
                        success = xfjbll.DelChildTableData(childLibrary, childLibraryTable, C, isOpenTransson);
                    }
                    int row = xfjbll.ustate(KeyValue, isOpenTrans);
                    database.Commit();
                    this.WriteLog(1, "" + xfjl.tablename + "", "删除：" + success);
                    return Content(new JsonMessage { Success = true, Code = "1", Message = "删除成功。" }.ToString());
                    #endregion
                }
            }
            catch (Exception ex)
            {
                database.Rollback();
                databaseson.Rollback();
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult moreThreadAction(String KeyValue)
        {
            String[] keys = KeyValue.Split(new Char[] { ',' });
            foreach (string i in keys)
            {

            }
            return null;
        }










    }
}
