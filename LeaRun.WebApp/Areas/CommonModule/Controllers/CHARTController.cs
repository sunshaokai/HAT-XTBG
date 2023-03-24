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

namespace LeaRun.WebApp.Areas.CommonModule.Controllers
{
    /// <summary>
    /// CHART[CHART]控制器
    /// </summary>
    public class CHARTController : PublicController<CHART>
    {
        Dictionary<string, DataTable> tDic = new Dictionary<string, DataTable>();

        /// <summary>
        /// 【数据库管理】返回列表JONS
        /// </summary>
        /// <returns></returns>
        public ActionResult GridListJson(string tableName)
        {
            CHARTBll chartbll = new CHARTBll();
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();




                foreach (KeyValuePair<string, DataTable> kv in tDic)
                {
                    if (kv.Key == tableName)
                    {
                        var json = new
                        {
                            rows = kv.Value
                        };
                        return Content(json.ToJson());
                    }
                }


                DataTable ListData = chartbll.GetList(tableName);
                tDic.Add("LeaRunFramework_Base", ListData);





                var JsonData = new
                {
                    records = ListData.Rows.Count,
                    costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData,
                };
                string str = JsonData.ToJson();
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }


        public ActionResult getlibrarys(string KeyValue)
        {
            CHARTBll chartbll = new CHARTBll();
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();




                foreach (KeyValuePair<string, DataTable> kv in tDic)
                {
                    if (kv.Key == KeyValue)
                    {
                        var json = new
                        {
                            rows = kv.Value
                        };
                        return Content(json.ToJson());
                    }
                }


                DataTable ListData = chartbll.Getlibrarys(KeyValue);
                tDic.Add(KeyValue, ListData);


                var JsonData = new
                {
                    records = ListData.Rows.Count,
                    costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData,
                };
                string str = JsonData.ToJson();
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }


        //查询重复表
        public int findchildlibrarytable(string Mvals, String Lib, String KeyValue)
        {
            CHARTBll chartbll = new CHARTBll();
            return chartbll.GetRowsFindData(Mvals, Lib, KeyValue);
        }

        public ActionResult getchildlibrarys(string server)
        {
            CHARTBll chartbll = new CHARTBll();
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();

                foreach (KeyValuePair<string, DataTable> kv in tDic)
                {
                    if (kv.Key == server)
                    {
                        var json = new
                        {
                            rows = kv.Value
                        };
                        return Content(json.ToJson());
                    }
                }
                DataTable ListData = chartbll.getchildlibrarys(server);

                tDic.Add(server, ListData);

                var JsonData = new
                {
                    records = ListData.Rows.Count,
                    costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData,
                };
                string str = JsonData.ToJson();
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }
        public ActionResult getMainField(string KeyValue)
        {
            CHARTBll chartbll = new CHARTBll();
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();

                foreach (KeyValuePair<string, DataTable> kv in tDic)
                {
                    if (kv.Key == KeyValue)
                    {
                        var json = new
                        {
                            rows = kv.Value
                        };
                        return Content(json.ToJson());
                    }
                }
                DataTable ListData = chartbll.getMainField(KeyValue);

                tDic.Add(KeyValue, ListData);

                var JsonData = new
                {
                    records = ListData.Rows.Count,
                    costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData,
                };
                string str = JsonData.ToJson();
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }

        public ActionResult getChildField(string Library, string TableName)
        {
            CHARTBll chartbll = new CHARTBll();
            try
            {
                DataTable ListData = chartbll.GetColumnList(Library, TableName);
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

        //查询字段类型
        public ActionResult findfieldstate(string Server, string LibraryTable, string Fild, string State)
        {
            CHARTBll chartbll = new CHARTBll();
            if (State == "m")
            {
                DataTable ListData = chartbll.findfieldstate("", LibraryTable, Fild);
                var JsonData = new
                {
                    rows = ListData,
                };
                string str = JsonData.ToJson();
                return Content(JsonData.ToJson());

            }
            else
            {
                DataTable ListData = chartbll.findfieldstate(Server, LibraryTable, Fild);
                var JsonData = new
                {
                    rows = ListData,
                };
                string str = JsonData.ToJson();
                return Content(JsonData.ToJson());

            }
        }




        public ActionResult SubmitxmslForm(CHART entity, List<CHARTSon> sub, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            StringBuilder strSql = new StringBuilder();
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                CHART Oldentity = null;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = database.Update(entity, isOpenTrans);
                    database.Delete("CHARTSon", "mainid", KeyValue, isOpenTrans);
                }
                else
                {
                    entity.Create();
                    KeyValue = entity.id;
                    IsOk = database.Insert(entity, isOpenTrans);
                }
                if (strSql.Length != 0)
                {
                    database.ExecuteBySql(strSql, isOpenTrans);
                }


                if (sub != null)
                {
                    foreach (CHARTSon sg in sub)
                    {
                        sg.Create();
                        sg.mainid = KeyValue;
                        sg.idx = sub.IndexOf(sg);
                    }
                    database.Insert<CHARTSon>(sub, isOpenTrans);
                }

                database.Update(entity, isOpenTrans);

                database.Commit();
                this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);

                return Content(new JsonMessage { Success = true, Code = entity.id.ToString(), Message = Message }.ToString());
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
            List<CHARTSon> lsg = DataFactory.Database().FindList<CHARTSon>(" and mainid='" + KeyValue + "' order by idx asc");
            if (lsg.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);

        }
        /// <summary>
        /// 一键下发执行方法
        /// </summary>
        /// <param name="KeyValue">多id</param>
        /// <returns></returns>
        //IssuedFactory
        public ActionResult IssuedFactory(String KeyValue)
        {
            CHARTBll chartbll = new CHARTBll();
            try
            {
                String[] keys = KeyValue.Split(new Char[] { ',' });
                foreach (String key in keys)
                {
                    CHART chart = repositoryfactory.Repository().FindEntity(key);
                    Dictionary<String, List<String>> asconnect = new Dictionary<String, List<String>>();
                    Dictionary<String, String> keyValue = new Dictionary<String, String>();
                    List<CHARTSon> chartsons = chartbll.FindChartSon(chart.id);
                    int count = chartbll.FindRowsField(chart.mainlibrarytable);
                    int row = chartbll.FindExistField(chart.server, chart.childlibrarytable);
                    int rows = 0;
                    if (row > 0)
                    {
                        /*
                           有改无增:
                           第一步:获取已有数据的主外键,利用主外键值获取主表对应数据,执行全部字段更新操作
                           第二步:排除已修改的数据,将主表剩余数据插入
                        */
                        /*
                           思路2:
                           1.获取已存在数据得到他们主外键的值,然后根据子表主外键数据逐个遍历获取关系表配的字段（对应）的值,并将结果封装成键值对-对象
                           2.在遍历体内一一进行修改操作.
                        */
                        List<string> list = new List<string>();
                        List<string> dy = new List<string>();
                        //Dictionary<String, String> fieldValue = new Dictionary<String, String>();
                        //Dictionary<String, String> newFieldValue = new Dictionary<String, String>();
                        Dictionary<int, Dictionary<String, String>> mainFieldValue2 = new Dictionary<int, Dictionary<String, String>>();
                        int o = 0;
                        foreach (var charts in chartsons)
                        {
                            if (charts.relation == "对应")
                            {
                                dy.Add(charts.mainlibraryfield);
                            }
                        }
                        foreach (var charts in chartsons)
                        {
                            if (charts.relation == "主外键")
                            {
                                DataTable dt = chartbll.GetMasterField(chart.server, chart.childlibrarytable, charts.childlibraryfield);
                                if (dt.Rows.Count > 0)
                                {
                                    for (var i = 0; i < dt.Rows.Count; i++)
                                    {
                                        list.Add((string)dt.Rows[i][0]);
                                    }
                                }
                                for (var i = 0; i < list.Count; i++)
                                {
                                    Dictionary<String, String> fieldValue = new Dictionary<String, String>();
                                    Dictionary<String, String> newFieldValue = new Dictionary<String, String>();
                                    DataTable dataConstruction = chartbll.GetAllFieldValue(chart.mainlibrary, chart.mainlibrarytable, charts.mainlibraryfield, dy, list[i]);
                                    if (dataConstruction == null)
                                    {
                                        dataConstruction = new DataTable();
                                    }
                                    if (dataConstruction.Rows.Count > 0)
                                    {
                                        for (var j = 0; j < dataConstruction.Rows.Count; j++)
                                        {
                                            for (var k = 0; k < dy.Count; k++)
                                            {
                                                string value = dataConstruction.Rows[j][dy[k]].ToString();
                                                fieldValue.Add(dy[k], value);
                                            }
                                        }
                                    }
                                    foreach (var cs in chartsons)
                                    {
                                        foreach (var c in fieldValue)
                                        {
                                            if (cs.mainlibraryfield == c.Key)
                                            {
                                                newFieldValue.Add(cs.childlibraryfield, c.Value);
                                            }
                                        }
                                    }
                                    chartbll.SetChildValue(chart.server, chart.childlibrarytable, charts.childlibraryfield, list[i], newFieldValue);
                                }
                                DataTable dtt = chartbll.GetAllValueNotIn(chart.mainlibrary, chart.mainlibrarytable, charts.mainlibraryfield, dy, list);
                                if (dtt.Rows.Count > 0)
                                {
                                    for (var i = 0; i < dtt.Rows.Count; i++)
                                    {
                                        Dictionary<String, String> mainFieldValue = new Dictionary<String, String>();
                                        for (var k = 0; k < dy.Count; k++)
                                        {
                                            mainFieldValue.Add(dy[k], dtt.Rows[i][dy[k]].ToString());
                                            if (k == dy.Count - 1)
                                            {
                                                mainFieldValue.Add(charts.mainlibraryfield, dtt.Rows[i][charts.mainlibraryfield].ToString());
                                                mainFieldValue2.Add(o, mainFieldValue);
                                                mainFieldValue = new Dictionary<String, String>();
                                            }
                                        }
                                        if (dy.Count == 0)
                                        {
                                            mainFieldValue.Add(charts.mainlibraryfield, dtt.Rows[i][charts.mainlibraryfield].ToString());
                                            mainFieldValue2.Add(o, mainFieldValue);
                                        }
                                        o++;
                                    }
                                }
                                rows = chartbll.GetRowsFindData(chart.mainlibrary, chart.mainlibrarytable, charts.mainlibraryfield, list);
                            }
                        }


                        var n = 0;
                        ///-------------------------------------------其他
                        foreach (CHARTSon i in chartsons)
                        {
                            //DataTable dtt = chartbll.GetAllValueNotIn(chart.mainlibrary, chart.mainlibrarytable, i.mainlibraryfield, dy, list);
                            //if (dtt.Rows.Count > 0)
                            //{
                            //    for (var b = 0; b < dtt.Rows.Count; b++)
                            //    {
                            //        for (var k = 0; k < dy.Count; k++)
                            //        {
                            //            mainFieldValue1.Add(dy[k], dtt.Rows[b][dy[k]].ToString());
                            //        }
                            //        mainFieldValue1.Add(i.mainlibraryfield, dtt.Rows[b][i.mainlibraryfield].ToString());
                            //    }
                            //}
                            if (i.relation == "初始")
                            {
                                List<String> lis = new List<String>();
                                for (int j = 0; j < rows; j++)
                                {
                                    if (i.initialize != "int" && i.initialize != "guid" && i.initialize != "year")
                                    {
                                        lis.Add(i.initialize);
                                        continue;
                                    }
                                    else {
                                        lis.Add(i.initialize + "_唯一标识");
                                    }
                                }
                                asconnect.Add(i.childlibraryfield, lis);
                            }
                            if (i.relation == "对应" || i.relation == "主外键")
                            {
                                //    Dictionary<String, String> mainFieldValue1 = mainFieldValue2[n];
                                List<String> lists = new List<string>();
                                for (var m = 0; m < mainFieldValue2.Count; m++)
                                {
                                    foreach (var mfv in mainFieldValue2[m])
                                    {
                                        if (i.mainlibraryfield == mfv.Key)
                                        {
                                            lists.Add(mfv.Value);
                                        }
                                    }
                                }
                                asconnect.Add(i.childlibraryfield, lists);
                            }
                            n++;
                        }
                        chartbll.InsertAllTable(chart.server, chart.childlibrarytable, asconnect, rows);
                        continue;
                    }
                    //集合  子字段 为什么要放主字段？？？
                    foreach (CHARTSon i in chartsons)
                    {
                        if (i.relation == "初始")
                        {
                            List<String> lis = new List<String>();
                            for (int j = 0; j < count; j++)
                            {
                                if (i.initialize != "int" && i.initialize != "guid" && i.initialize!="year")
                                {
                                    lis.Add(i.initialize);
                                    continue;
                                }
                                lis.Add(i.initialize + "_唯一标识");
                            }
                            asconnect.Add(i.childlibraryfield, lis);
                        }
                        if (i.relation == "对应" || i.relation == "主外键")
                        {
                            DataTable dt = chartbll.FindValueTable(chart.mainlibrarytable, i.mainlibraryfield);
                            List<String> list = new List<string>();
                            if (dt.Rows.Count == 0)
                            {
                                list = new List<string>(count);
                            }
                            else
                            {
                                for (int k = 0; k < dt.Rows.Count; k++)
                                {
                                    String s = dt.Rows[k][0].ToString();
                                    list.Add(s);
                                }
                            }
                            asconnect.Add(i.childlibraryfield, list);
                        }
                    }
                    chartbll.InsertAllTable(chart.server, chart.childlibrarytable, asconnect, count);
                }
                return Content(new JsonMessage { Success = false, Code = "1", Message = "操作成功：" + "一键下发成功!" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }


    }
}