using Microsoft.AspNetCore.Mvc;
using TDengineDriver;
using Microsoft.AspNetCore.Cors;
using System.Text.Json;
using System.Text.Json.Serialization;
using LeaRun.Utilities;
using IoTSharp.Data.Taos;
using System.Data.Common;
using System.Data;
using TDengineWS.Impl;
using System.Reflection;
using TDengineTMQ;
using System.Runtime.Loader;
using System.Collections.Concurrent;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace LeaRun.WebApiRestful.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    [EnableCors("any")]
    public class IotShartVueController : ControllerBase
    {
        // GET: api/<IotShartController>
        [HttpGet]
        [EnableCors("any")]
        public JsonResult Get(string list)
        {
            string s = "访问";
            try
            {
                GetConnection();
               
                
                var json = new
                {
                    rows = ""
                };
                return new JsonResult(json);
            }
            catch(Exception ex)
            {
                return new JsonResult(s+ex.StackTrace.ToString());
            }
        }
        [HttpPost]
        [EnableCors("any")]
        public ActionResult Post(string sbbh, string blbh)
        {
           GetConnection();

            try
            {
                devDataNew d = new devDataNew();
                using (var connection = new TaosConnection(builder.ConnectionString))
                {
                    string sql = "select " + blbh + ",ts from iot_db_cjb_" + sbbh + " order by ts desc limit 1;";
                    var reader = connection.CreateCommand(sql).ExecuteReader();
                    while (reader.Read())
                    {
                        d.ts = reader.GetValue("ts").ToString();
                        d.nowValue = reader.GetValue("zxygdnz").ToString();
                    }
                }
                var json = new
                {
                    rows = d
                };
                return new JsonResult(json);
            }
            catch (Exception ex)
            {
                return new JsonResult(ex.StackTrace.ToString());
            }
            
        }

        /// <summary>
        /// 根据电表编号获取电表数据
        /// </summary>
        /// <param name="sbbh"></param>
        /// <returns></returns>
        [HttpPost]
        [EnableCors("any")]
        public ActionResult GetDBData(string sbbh)
        {
            List<devDataNew> listEntity = new List<devDataNew>();
            string DSN = "ws://root:taosdata@192.168.10.11:6041/iotsharp";
            IntPtr wsConn = LibTaosWS.WSConnectWithDSN(DSN);
            if (wsConn == IntPtr.Zero)
            {
            }
            string select = "select zxygdnz,ts from iotsharp.iot_db_cjb_" + sbbh + " order by ts desc limit 1000;";

            // optional:wsRes = LibTaosWS.WSQuery(wsConn, select);
            IntPtr wsRes = LibTaosWS.WSQueryTimeout(wsConn, select, 1);
            // Assert if query execute success.
            int code = LibTaosWS.WSErrorNo(wsRes);
            if (code != 0)
            {
                LibTaosWS.WSFreeResult(wsRes);
            }

            // get meta data
            List<TDengineMeta> metas = LibTaosWS.WSGetFields(wsRes);
            // get retrieved data
            List<object> dataSet = LibTaosWS.WSGetData(wsRes);

            for (int i = 0; i < dataSet.Count;)
            {
                devDataNew d = new devDataNew();
                for (int j = 0; j < metas.Count; j++)
                {
                    if (metas[j].name == "zxygdnz")
                    {
                        d.nowValue = dataSet[i].ToString();
                    }
                    else if (metas[j].name == "ts")
                    {
                        d.ts = dataSet[i].ToString();
                    }
                    i++;
                }
                listEntity.Add(d);
            }

            // Free result after use.
            LibTaosWS.WSFreeResult(wsRes);

            // close connection.
            LibTaosWS.WSClose(wsConn);
            var json = new
            {
                rows = listEntity
            };
            return new JsonResult(json);
        }
        /// <summary>
        /// 根据电表编号获取电表数据
        /// </summary>
        /// <param name="sbbh"></param>
        /// <returns></returns>
        [HttpPost]
        [EnableCors("any")]
        public ActionResult GetDBLastData(string sbbh)
        {
            List<devData> listEntity = new List<devData>();
            string DSN = "ws://root:taosdata@192.168.10.11:6041/iotsharp";
            IntPtr wsConn = LibTaosWS.WSConnectWithDSN(DSN);
            if (wsConn == IntPtr.Zero)
            {
            }
            string select = "select * from iotsharp.iot_db_cjb_" + sbbh + " order by ts desc limit 1;";

            // optional:wsRes = LibTaosWS.WSQuery(wsConn, select);
            IntPtr wsRes = LibTaosWS.WSQueryTimeout(wsConn, select, 1);
            // Assert if query execute success.
            int code = LibTaosWS.WSErrorNo(wsRes);
            if (code != 0)
            {
                LibTaosWS.WSFreeResult(wsRes);
            }
            else
            {
                // get meta data
                List<TDengineMeta> metas = LibTaosWS.WSGetFields(wsRes);
                // get retrieved data
                List<object> dataSet = LibTaosWS.WSGetData(wsRes);

                for (int i = 0; i < dataSet.Count;)
                {
                    devData d = new devData();
                    for (int j = 0; j < metas.Count; j++)
                    {
                        PropertyInfo[] propertys = d.GetType().GetProperties();
                        foreach (PropertyInfo property in propertys)
                        {
                            if (metas[j].name == property.Name)
                            {
                                if (property.Name == "ts")
                                {
                                    property.SetValue(d, DateTimeHelper.GetDateTimeMilliseconds((long)dataSet[i]).ToString(), null);
                                }
                                else
                                {
                                    property.SetValue(d, dataSet[i].ToString(), null);
                                }
                            }
                        }
                        i++;
                    }
                    listEntity.Add(d);
                }
                // Free result after use.
                LibTaosWS.WSFreeResult(wsRes);
            }

            // close connection.
            LibTaosWS.WSClose(wsConn);
            var json = new
            {
                rows = listEntity
            };
            return new JsonResult(json);
        }
        /// <summary>
        /// 根据电表编号获取每个电表日用电量
        /// </summary>
        /// <param name="sbbh"></param>
        /// <returns></returns>
        [HttpPost]
        [EnableCors("any")]
        public ActionResult GetDBEveryData(string sbbh)
        {
            List<devDataNew> listEntity = new List<devDataNew>();
            string DSN = "ws://root:taosdata@192.168.10.11:6041/iotsharp";
            IntPtr wsConn = LibTaosWS.WSConnectWithDSN(DSN);
            if (wsConn == IntPtr.Zero)
            {
            }
            string select = "select zxygdnz,ts from iotsharp.iot_db_cjb_" + sbbh + " order by ts desc limit 1000;";

            // optional:wsRes = LibTaosWS.WSQuery(wsConn, select);
            IntPtr wsRes = LibTaosWS.WSQueryTimeout(wsConn, select, 1);
            // Assert if query execute success.
            int code = LibTaosWS.WSErrorNo(wsRes);
            if (code != 0)
            {
                LibTaosWS.WSFreeResult(wsRes);
            }

            // get meta data
            List<TDengineMeta> metas = LibTaosWS.WSGetFields(wsRes);
            // get retrieved data
            List<object> dataSet = LibTaosWS.WSGetData(wsRes);

            for (int i = 0; i < dataSet.Count;)
            {
                devDataNew d = new devDataNew();
                for (int j = 0; j < metas.Count; j++)
                {
                    if (metas[j].name == "zxygdnz")
                    {
                        d.nowValue = dataSet[i].ToString();
                    }
                    else if (metas[j].name == "ts")
                    {
                        d.ts = dataSet[i].ToString();
                    }
                    i++;
                }
                listEntity.Add(d);
            }

            // Free result after use.
            LibTaosWS.WSFreeResult(wsRes);

            // close connection.
            LibTaosWS.WSClose(wsConn);
            var json = new
            {
                rows = listEntity
            };
            return new JsonResult(json);
        }

        /// <summary>
        /// 获取所有电表数据
        /// </summary>
        /// <param name="sbbh"></param>
        /// <returns></returns>
        [HttpPost]
        [EnableCors("any")]
        public ActionResult GetDBAllData()
        {
            List<devDataNew> listEntity = new List<devDataNew>();
            string DSN = "ws://root:taosdata@192.168.10.11:6041/iotsharp";
            IntPtr wsConn = LibTaosWS.WSConnectWithDSN(DSN);
            if (wsConn == IntPtr.Zero)
            {
            }
            string select = "select * from iotsharp.iot_db_cjb order by ts desc;";

            // optional:wsRes = LibTaosWS.WSQuery(wsConn, select);
            IntPtr wsRes = LibTaosWS.WSQueryTimeout(wsConn, select, 1);
            // Assert if query execute success.
            int code = LibTaosWS.WSErrorNo(wsRes);
            if (code != 0)
            {
                LibTaosWS.WSFreeResult(wsRes);
            }

            // get meta data
            List<TDengineMeta> metas = LibTaosWS.WSGetFields(wsRes);
            // get retrieved data
            List<object> dataSet = LibTaosWS.WSGetData(wsRes);

            for (int i = 0; i < dataSet.Count;)
            {
                devDataNew d = new devDataNew();
                for (int j = 0; j < metas.Count; j++)
                {
                    if (metas[j].name == "zxygdnz")
                    {
                        d.nowValue = dataSet[i].ToString();
                    }
                    else if (metas[j].name == "ts")
                    {
                        d.ts = dataSet[i].ToString();
                    }
                    i++;
                }
                listEntity.Add(d);
            }

            // Free result after use.
            LibTaosWS.WSFreeResult(wsRes);

            // close connection.
            LibTaosWS.WSClose(wsConn);
            var json = new
            {
                rows = listEntity
            };
            return new JsonResult(json);
        }

        TaosConnectionStringBuilder builder = null;
        void GetConnection()
        {
            DbProviderFactories.RegisterFactory("TDengine", TaosFactory.Instance);
            builder = new TaosConnectionStringBuilder()
            {

                DataSource = "192.168.10.11",
                DataBase = "iotsharp",
                Username = "root",
                Password = "taosdata",
                Port = 6030,
                PoolSize = 20,
            };
            builder = builder.UseWebSocket();
            //必须在192.168.10.11上面安装TDengine-server（一般docker上面会获取到服务端的不会获取到client）和TDengine-client
            
        }
        public int GetWSConnection()
        {
            string DSN = "ws://root:taosdata@192.168.10.11:6041/iotsharp";
            IntPtr wsConn = LibTaosWS.WSConnectWithDSN(DSN);

            if (wsConn == IntPtr.Zero)
            {
                Console.WriteLine("get WS connection failed");
                return -1;
            }
            else
            {
                Console.WriteLine("Establish connect success.");
                // close connection.
                LibTaosWS.WSClose(wsConn);
            }

            return 0;
        }
     
        // PUT api/<IotShartController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<IotShartController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }

        /// <summary>
        /// 将所有电表每天8点之前最后一条数据存储到SQLServer数据库中
        /// </summary>
        /// <param name="sbbh"></param>
        /// <returns></returns>
        [HttpPost]
        [EnableCors("any")]
        public ActionResult SaveDBInfoToSQLServer()
        {
            List<devData> listEntity = new List<devData>();
            string DSN = "ws://root:taosdata@192.168.10.11:6041/iotsharp";
            IntPtr wsConn = LibTaosWS.WSConnectWithDSN(DSN);
            if (wsConn == IntPtr.Zero)
            {
            }
      
        //string sj = DateTime.Now.AddDays(-4).ToShortDateString().Replace("/","-") + " 08:00:00";
        string sj = DateTime.Now.ToShortDateString().Replace("/","-") + " 08:00:00";
            string select = string.Format("select did as sbbh,ts,last(zxygdnz) as zxygdnz,fxygdnz,zxygzzdxl,fxygzzdxl,zxygdnf,zxygdnp,zxygdng,fxygdnf,fxygdnp,fxygdng,zhwg1zdn,zhwg2zdn from iot_db_cjb where ts<='{0}' PARTITION BY did order by ts desc limit 100;", sj);

            // optional:wsRes = LibTaosWS.WSQuery(wsConn, select);
            IntPtr wsRes = LibTaosWS.WSQueryTimeout(wsConn, select, 1);
            // Assert if query execute success.
            int code = LibTaosWS.WSErrorNo(wsRes);
            if (code != 0)
            {
                LibTaosWS.WSFreeResult(wsRes);
            }
            else
            {
                // get meta data
                List<TDengineMeta> metas = LibTaosWS.WSGetFields(wsRes);
                // get retrieved data
                List<object> dataSet = LibTaosWS.WSGetData(wsRes);

                for (int i = 0; i < dataSet.Count;)
                {
                    devData d = new devData();
                    for (int j = 0; j < metas.Count; j++)
                    {
                        PropertyInfo[] propertys = d.GetType().GetProperties();
                        foreach (PropertyInfo property in propertys)
                        {
                            if (metas[j].name == property.Name)
                            {
                                if (property.Name == "ts")
                                {
                                    property.SetValue(d, DateTimeHelper.GetDateTimeMilliseconds((long)dataSet[i]).ToString(), null);
                                }
                                else
                                {
                                    property.SetValue(d, dataSet[i].ToString(), null);
                                }
                            }
                        }
                        i++;
                    }
                    d.rq = Convert.ToDateTime(sj);

                    listEntity.Add(d);
                }
                // Free result after use.
                LibTaosWS.WSFreeResult(wsRes);
            }
            // close connection.
            LibTaosWS.WSClose(wsConn);
            var json = new
            {
                rows = listEntity
            };
            return new JsonResult(json);
        }

        /// <summary>
        /// 将所有电表每天8点之前最后一条数据存储到SQLServer数据库中
        /// </summary>
        /// <param name="sbbh"></param>
        /// <returns></returns>
        [HttpPost]
        [EnableCors("any")]
        public ActionResult GetAllLastData()
        {
            List<devData> listEntity = new List<devData>();
            string DSN = "ws://root:taosdata@192.168.10.11:6041/iotsharp";
            IntPtr wsConn = LibTaosWS.WSConnectWithDSN(DSN);
            if (wsConn == IntPtr.Zero)
            {
            }

            string select = "select did as sbbh,ts,last(zxygdnz) as zxygdnz,fxygdnz,zxygzzdxl,fxygzzdxl,zxygdnf,zxygdnp,zxygdng,fxygdnf,fxygdnp,fxygdng,zhwg1zdn,zhwg2zdn from iot_db_cjb PARTITION BY did order by ts desc limit 100;";

            // optional:wsRes = LibTaosWS.WSQuery(wsConn, select);
            IntPtr wsRes = LibTaosWS.WSQueryTimeout(wsConn, select, 1);
            // Assert if query execute success.
            int code = LibTaosWS.WSErrorNo(wsRes);
            if (code != 0)
            {
                LibTaosWS.WSFreeResult(wsRes);
            }
            else
            {
                // get meta data
                List<TDengineMeta> metas = LibTaosWS.WSGetFields(wsRes);
                // get retrieved data
                List<object> dataSet = LibTaosWS.WSGetData(wsRes);

                for (int i = 0; i < dataSet.Count;)
                {
                    devData d = new devData();
                    for (int j = 0; j < metas.Count; j++)
                    {
                        PropertyInfo[] propertys = d.GetType().GetProperties();
                        foreach (PropertyInfo property in propertys)
                        {
                            if (metas[j].name == property.Name)
                            {
                                if (property.Name == "ts")
                                {
                                    property.SetValue(d, DateTimeHelper.GetDateTimeMilliseconds((long)dataSet[i]).ToString(), null);
                                }
                                else
                                {
                                    property.SetValue(d, dataSet[i].ToString(), null);
                                }
                            }
                        }
                        i++;
                    }
                    d.rq = DateTime.Now;

                    listEntity.Add(d);
                }
                // Free result after use.
                LibTaosWS.WSFreeResult(wsRes);
            }
            // close connection.
            LibTaosWS.WSClose(wsConn);
            var json = new
            {
                rows = listEntity
            };
            return new JsonResult(json);
        }

        //SELECT _WSTART, _WEND, AVG(ssygzgl), MAX(ssygzgl), APERCENTILE(ssygzgl, 50),last(ssygzgl) FROM iot_db_cjb  WHERE ts>='2023-04-10 09:00:00' and ts<='2023-04-10 11:07:59'  INTERVAL(5m)  FILL(PREV);
        /// <summary>SELECT ts, max(ssygzgl) as nowValue FROM iot_db_cjb  WHERE ts>='2023-04-10 10:40:00' and ts<='2023-04-10 11:16:59' and did='db151';
        /// 日负荷曲线所需数据
        /// </summary>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="sbbh">设备编号</param>
        /// <returns></returns>
        [HttpPost]
        [EnableCors("any")]
        public ActionResult GetQFLastDataByFiveMinute(string startTime, string endTime, string sbbh)
        {
            List<devDataQF> listEntity = new List<devDataQF>();
            string DSN = "ws://root:taosdata@192.168.10.11:6041/iotsharp";
            IntPtr wsConn = LibTaosWS.WSConnectWithDSN(DSN);
            if (wsConn == IntPtr.Zero)
            {
            }

            //string select = "SELECT _WSTART as startTime, _WEND as endTime, last(ssygzgl) as nowValue FROM iot_db_cjb  WHERE ts>='2023-04-10 0:00:00' and ts<='2023-04-10 11:16:59' and did='db151'  INTERVAL(5m)  FILL(PREV);";
            string select = string.Format(@"SELECT _WSTART as startTime, _WEND as endTime, last(ssygzgl) as nowValue FROM iot_db_cjb  WHERE ts>='{0}' and ts<='{1}' and did='{2}'  INTERVAL(1m)  FILL(PREV);", startTime, endTime, sbbh);
            // optional:wsRes = LibTaosWS.WSQuery(wsConn, select);
            IntPtr wsRes = LibTaosWS.WSQueryTimeout(wsConn, select, 1);
            // Assert if query execute success.
            int code = LibTaosWS.WSErrorNo(wsRes);
            if (code != 0)
            {
                LibTaosWS.WSFreeResult(wsRes);
            }
            else
            {
                // get meta data
                List<TDengineMeta> metas = LibTaosWS.WSGetFields(wsRes);
                // get retrieved data
                List<object> dataSet = LibTaosWS.WSGetData(wsRes);

                for (int i = 0; i < dataSet.Count;)
                {
                    devDataQF d = new devDataQF();
                    for (int j = 0; j < metas.Count; j++)
                    {
                        PropertyInfo[] propertys = d.GetType().GetProperties();
                        foreach (PropertyInfo property in propertys)
                        {
                            if (metas[j].name == property.Name.ToLower())
                            {
                                if (property.Name.ToLower() == "starttime" || property.Name.ToLower() == "endtime")
                                {
                                    property.SetValue(d, DateTimeHelper.GetDateTimeMilliseconds((long)dataSet[i]).ToString(), null);
                                }
                                else
                                {
                                    property.SetValue(d, dataSet[i].ToString(), null);
                                }
                            }
                        }
                        i++;
                    }
                    listEntity.Add(d);
                }
                // Free result after use.
                LibTaosWS.WSFreeResult(wsRes);
            }
            // close connection.
            LibTaosWS.WSClose(wsConn);
            var json = new
            {
                rowsLine = listEntity
            };
            return new JsonResult(json);
        }
    }

    public class devData
    {
        public string sbbh { get; set; }
        public string blbh { get; set; }
        public string ts { get; set; }
        public DateTime rq { get; set; }
        public string zxygdnz { get; set; }
        public string fxygdnz { get; set; }
        public string zxygzzdxl { get; set; }

        public string fxygzzdxl { get; set; }

        public string zxygdnf { get; set; }

        public string zxygdnp { get; set; }
        public string zxygdng { get; set; }
        public string fxygdnf { get; set; }
        public string fxygdnp { get; set; }
        public string fxygdng { get; set; }
        public string zhwg1zdn { get; set; }
        public string zhwg2zdn { get; set; }

    }
    public class devDataNew
    {
        public string ts { get; set; }
        public string nowValue { get; set; }
    }
    public class devDataQF
    {
        public string startTime { get; set; }
        public string endTime { get; set; }
        public string nowValue { get; set; }
    }
}
