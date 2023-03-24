using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Entity.OA;
using LeaRun.Repository;
using LeaRun.Utilities;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.MFG.Controllers
{
    public class SBJDController : Controller
    {
        //
        // GET: /MFG/SBJD/

        public ActionResult Index()
        {
            return View();
        }






        /// <summary>
        /// 返回关键节点列。 按模板个数划分表格
        /// </summary>
        /// <returns></returns>
        public ActionResult GetGridColModelTo(string saleOrd)
        {
            IList<object> colModel = new List<object>();
            colModel.Add(new { label = "id", name = "id", index = "id", width = 0, align = "center", sortable = false, hidden = true, frozen = true });
            colModel.Add(new { label = "设备名称", name = "devicedesc", index = "devicedesc", width =130, align = "center", sortable = false, frozen = true });
            colModel.Add(new { label = "设备编号", name = "sbbh", index = "sbbh", width = 100, align = "center", sortable = false, frozen = true });
            colModel.Add(new { label = "操作", name = "act", index = "act", width = 80, align = "center", sortable = false, frozen = true });

            ///sortable: true  在线编辑属性
            #region MyRegion
            try
            {
                //获取每月天数生成动态列
                for (int i = 0; i < 30; i++)
                {
                    string times = DateTime.Now.AddDays(i).ToString("MMdd");
                    //times = times + "早";
                    colModel.Add(new
                    {
                        label = times.ToString(),
                        name = "ids" + i.ToString(),
                        editable = true,
                        index = "ids" + i.ToString(),
                        width = 100,
                        align = "center",
                        sortable = true,
                        formatter = "fontFormatter"
                    });

                    //string time_中 = DateTime.Now.AddDays(i).ToString("MMdd");
                    //time_中 = time_中 + "中";
                   
                    //colModel.Add(new
                    //{
                    //    label = time_中.ToString(),
                    //    name = "idz" + i.ToString(),
                    //    editable = true,
                    //    index = "idz" + i.ToString(),
                    //    width = 100,
                    //    align = "center",
                    //    sortable = true,
                    //    formatter = "fontFormatter"
                    //});

                    //string time_晚 = DateTime.Now.AddDays(i).ToString("MMdd");
                    //time_晚 = time_晚 + "晚";
                 
                    //colModel.Add(new
                    //{
                    //    label = time_晚.ToString(),
                    //    name = "idx" + i.ToString(),
                    //    index = "idx" + i.ToString(),
                    //    editable = true,
                    //    width = 100,
                    //    align = "center",
                    //    sortable = true,
                    //    formatter = "fontFormatter"
                    //});
                }

                var JsonData = new
                {
                    colModel = colModel
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
            #endregion
        }
        public struct dataTemp
        {
            public int j { get; set; }
            public string id { get; set; }
            public string bc { get; set; }
            public string bcName { get; set; }
            public DataRow row { get; set; }
            public Object state { get; set; }

            public DataTable dt { get; set; }

        }
        /// <summary>
        /// 返回关键节点进度列表JSON。 按模板个数划分表格
        /// </summary>
        /// <returns></returns>
        public ActionResult GridPageListJsonNew(string s_机台ID, string 日期, string 班次)
        {
            IDatabase database = DataFactory.Database();


            dynamic jsonObject = new JObject();
            jsonObject.rows = new JArray() as dynamic;
            dynamic row = new JObject();
            DataTable dtReturn = new DataTable();
            dtReturn.Columns.Add("id", typeof(string));
            dtReturn.Columns.Add("devicedesc", typeof(string));
            dtReturn.Columns.Add("sbbh", typeof(string));
            for (int i = 0; i < 30; i++)
            {
                dtReturn.Columns.Add("ids" + i.ToString(), typeof(string));
                //dtReturn.Columns.Add("idz" + i.ToString(), typeof(string));
                //dtReturn.Columns.Add("idx" + i.ToString(), typeof(string));
            }

            try
            {
                #region MyRegion
                string sal = "";
                ///查询条件
                //if (saleOrd != "" && saleOrd != null)
                //{
                //    sal += " and S_SB like '%" + saleOrd + "%' ";
                //}
                //if (so != "" && so != null)
                //{
                //    sal += " and S_SO='" + so + "' ";
                //}
                //if (wo != "" && wo != null)
                //{
                //    sal += " and S_JGD='" + wo + "' ";
                //}
                //if (pc != "" && pc != null)
                //{
                //    sal += " and S_CPJM='" + pc + "' ";
                //}
                StringBuilder strSql = new StringBuilder();
                #endregion
                //查询主数据
                strSql.AppendFormat(@"  select id,DeviceDesc,Sbbh from  [10.2.50.27].[MYOA].[dbo].[T_Me_Device]  where Sbbh<>'' ", sal);
                DataTable dt = database.FindTableBySql(strSql.ToString());

                string time1 = DateTime.Now.ToString("yyyy-MM-dd");
                string time2 = DateTime.Now.AddDays(30).ToString("yyyy-MM-dd");
                string sql = string.Format("select * from SBJD where 日期>='{0}' and  日期<='{1}'", time1, time2);
                DataTable dt_zong = database.FindTableBySql(sql.ToString());

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        DataRow drNew = dtReturn.NewRow();
                        drNew["id"] = dr["id"].ToString();
                        drNew["devicedesc"] = dr["DeviceDesc"].ToString();
                        drNew["sbbh"] = dr["sbbh"].ToString();


                        for (int j = 0; j < 30; j++)
                        {
                            WaitHandle[] waitHandles = new WaitHandle[]
                          {
                          new AutoResetEvent(false)
                          //,
                          //new AutoResetEvent(false),
                          //new AutoResetEvent(false)
                          };
                            dataTemp dtTemp = new dataTemp();
                            dtTemp.j = j;
                            dtTemp.id = dr["id"].ToString();
                            //dtTemp.bc = "早";
                            dtTemp.bcName = "ids";
                            dtTemp.row = drNew;
                            dtTemp.dt = dt_zong.Copy();
                            dtTemp.state = waitHandles[0];
                            //Thread t = new Thread(LoadData);
                            //t.Start(dtTemp);
                            ThreadPool.QueueUserWorkItem(new WaitCallback(LoadData), dtTemp);

                            //dataTemp dtTemp2 = new dataTemp();
                            //dtTemp2.j = j;
                            //dtTemp2.id = dr["id"].ToString();
                            //dtTemp2.bc = "中";
                            //dtTemp2.bcName = "idz";
                            //dtTemp2.row = drNew;
                            //dtTemp2.dt = dt_zong.Copy();
                            //dtTemp2.state = waitHandles[1];

                            //Thread t2 = new Thread(LoadData);
                            //t2.Start(dtTemp2);
                            //ThreadPool.QueueUserWorkItem(new WaitCallback(LoadData), dtTemp2);

                            //dataTemp dtTemp3 = new dataTemp();
                            //dtTemp3.j = j;
                            //dtTemp3.id = dr["id"].ToString();
                            //dtTemp3.bc = "晚";
                            //dtTemp3.bcName = "idx";
                            //dtTemp3.row = drNew;
                            //dtTemp3.dt = dt_zong.Copy();
                            //dtTemp3.state = waitHandles[2];

                            //Thread t3 = new Thread(LoadData);
                            //t3.Start(dtTemp3);
                            //ThreadPool.QueueUserWorkItem(new WaitCallback(LoadData), dtTemp3);


                            //string s_zao = LoadData(j, dr["id"].ToString(), "早", "ids");
                            //string s_zhong = LoadData(j, dr["id"].ToString(), "中", "idz");
                            //string s_wan = LoadData(j, dr["id"].ToString(), "晚", "idx");



                            //string times = DateTime.Now.AddDays(j).ToString("yyyy-MM-dd");
                            //string timess = DateTime.Now.AddDays(j).ToString("MMdd");

                            ////加载从表相应的值
                            //string sql = string.Format(@" select *  from SBJD where 机台id='{0}' and 日期='{1}' and 班次='{2}' ", dr["id"].ToString(), times, "早");
                            //DataTable dt1 = database.FindTableBySql(sql);
                            //string s_zao = "ids" + j.ToString();
                            //if (dt1.Rows.Count > 0)
                            //{

                            //    row.Add(s_zao, dt1.Rows[0]["是否节点"].ToString());

                            //}
                            //else
                            //{
                            //    row.Add(s_zao, "0");
                            //}
                            ////中班
                            //sql = string.Format(@" select *  from SBJD where 机台id='{0}' and 日期='{1}' and 班次='{2}' ", dr["id"].ToString(), times, "中");
                            //dt1 = database.FindTableBySql(sql);
                            //string s_zhong = "idz" + j.ToString();
                            //if (dt1.Rows.Count > 0)
                            //{

                            //    row.Add(s_zhong, dt1.Rows[0]["是否节点"].ToString());
                            //}
                            //else
                            //{
                            //    row.Add(s_zhong, "0");
                            //}

                            /////晚班
                            //sql = string.Format(@" select *  from SBJD where 机台id='{0}' and 日期='{1}' and 班次='{2}' ", dr["id"].ToString(), times, "晚");
                            //dt1 = database.FindTableBySql(sql);
                            //string s_wan = "idx" + j.ToString();
                            //if (dt1.Rows.Count > 0)
                            //{

                            //    row.Add(s_wan, dt1.Rows[0]["是否节点"].ToString());
                            //}
                            //else
                            //{
                            //    row.Add(s_wan, "0");
                            //}
                            WaitHandle.WaitAll(waitHandles);

                        }

                        dtReturn.Rows.Add(drNew);
                        //jsonObject.rows.Add(row);
                    }
                }
                return Content(dtReturn.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }

        /// <summary>
        /// int j, string 机台id, string 班次, string 班次名称
        /// </summary>
        /// <param name="j"></param>
        /// <param name="机台id"></param>
        /// <param name="班次"></param>
        /// <param name="班次名称"></param>
        /// <returns></returns>
        public void LoadData(object obj)
        {
            dataTemp dtTemp = (dataTemp)obj;
            int j = dtTemp.j;
            string 机台id = dtTemp.id;
            string 班次 = dtTemp.bc;
            string 班次名称 = dtTemp.bcName;
            AutoResetEvent are = (AutoResetEvent)dtTemp.state;
            DataRow row = dtTemp.row;
            DataTable dtxx = dtTemp.dt.Copy();
            string times = DateTime.Now.AddDays(j).ToString("yyyy-MM-dd");
            string timess = DateTime.Now.AddDays(j).ToString("MMdd");

            //加载从表相应的值
            //string sql = string.Format(@" select *  from SBJD where 机台id='{0}' and 日期='{1}' and 班次='{2}' ", 机台id, times, 班次);
            //DataTable dt1 = DataFactory.Database().FindTableBySql(sql);
            DataRow[] dt1 = dtxx.Select(string.Format("机台id='{0}' and 日期='{1}'", 机台id, times));

            string s_zao = 班次名称 + j.ToString();
            if (dt1.Length > 0)
            {
                row[s_zao] = dt1[0]["是否节点"].ToString();
            }
            else
            {
                row[s_zao] = "0";
            }
            are.Set();
        }


        public ActionResult SaveRowData(SBJDEntity entity)//保存
        {
            //修改的内容

            try
            {

                System.Reflection.PropertyInfo[] properties = entity.GetType().GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
                Dictionary<string, string> openWith = new Dictionary<string, string>();
                foreach (System.Reflection.PropertyInfo item in properties)
                {
                    string name = item.Name;
                    object value = item.GetValue(entity, null);
                    openWith.Add(name, value.ToString());
                }

                bool math = false;
                StringBuilder sb = new StringBuilder();
                string treid = CommonHelper.GetGuid;
                int suntre = 0;

                int t_day = 0;
                for (int i = 0; i < 30; i++)
                {
                    string xs = "ids" + i.ToString();
                    //string xz = "idz" + i.ToString();
                    //string xx = "idx" + i.ToString();
                    string dt1 = DateTime.Now.AddDays(i).ToString("yyyy-MM-dd");
                    t_day++;
                    //string[] nums = { xs, xz, xx };
                    string[] nums = { xs };
                    for (int j = 0; j < nums.Length; j++)
                    {
                        string s_班次 = "";
                        if (j == 0)
                        {
                            s_班次 = "早";
                        }
                        else if (j == 1)
                        {
                            s_班次 = "中";

                        }
                        else
                        {
                            s_班次 = "晚";
                        }
                        string row = "";
                        openWith.TryGetValue(nums[j].ToString(), out row);
                        if (row == "")
                        {
                            row = "0";
                        }

                        string sql = string.Format(@"select * from SBJD  where 机台id='{0}' and 日期='{1}'", entity.id, dt1);
                        DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());

                        if (dt.Rows.Count > 0)
                        {
                            sb = new StringBuilder();

                            sb.AppendFormat(@"UPDATE SBJD set 是否节点 = '{0}' WHERE id = '{1}'  ",
                                   row, dt.Rows[0]["id"].ToString());

                            suntre = DataFactory.Database().ExecuteBySql(sb);
                            math = false;
                        }
                        else
                        {
                            sb = new StringBuilder();
                            string sq = string.Format("select id, DeviceDesc, Sbbh from[10.2.50.27].[MYOA].[dbo].[T_Me_Device] where id='{0}' ", entity.id);
                            DataTable d = DataFactory.Database().FindTableBySql(sq.ToString());
                            sb.AppendFormat(@"insert into SBJD (id,机台id,机台号,机台名称,日期,班次,是否节点) 
                                      values ('{0}','{1}','{2}','{3}','{4}','{5}','{6}')",
                                              System.Guid.NewGuid(), entity.id, d.Rows[0]["Sbbh"].ToString(),
                                              d.Rows[0]["DeviceDesc"].ToString(), dt1, s_班次, row);
                            suntre = DataFactory.Database().ExecuteBySql(sb);
                            math = true;
                        }
                    }
                }

                int rows = suntre;
                if (rows > 0)
                {
                }
                else
                {
                    throw new Exception("失败");
                }
                return Json(new { Success = true, Code = rows, Message = "新增成功", Math = math });

            }
            catch (Exception ex)
            {
                return Json(new { Success = true, Code = "-1", Message = ex.Message });
            }

        }

    }
}
