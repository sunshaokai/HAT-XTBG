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
using LeaRun.Entity.FileModule;
using Newtonsoft.Json.Linq;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    public class OA_PMCMXController : PublicController<PMC_LCDDList>
    {
        PMC_LCDDBll bll = new PMC_LCDDBll();
        public ActionResult GridPageListJson(string keywords,string yue, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetPageList(keywords, yue, ref jqgridparam);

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

        public void ExportExcelTo(string keywords,string yue)
        {
            IDatabase database = DataFactory.Database();
            dynamic jsonObject = new JObject();
            jsonObject.rows = new JArray() as dynamic;
            dynamic row = new JObject();
            string filename = "量产订单" + DateTime.Now.ToString("yyyy年MM月dd日") + ".xls";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
            string name = "量产订单" + DateTime.Now.ToString("yyyy年MM月dd日");
            string sql = string.Format(@" select * from PMC_LCDDList where id='{0}'", keywords);
            DataTable dt = database.FindTableBySql(sql.ToString());
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (i==0)
                    {
                        di1.Add(new int[] { 0, 2 }, dt.Rows[i]["ghd"].ToString());
                        di1.Add(new int[] { 1, 2 }, dt.Rows[i]["cpjm"].ToString());
                        di1.Add(new int[] { 2, 2 }, dt.Rows[i]["ddsl"].ToString());
                        di1.Add(new int[] { 3, 2 }, dt.Rows[i]["qgbg"].ToString());
                        di1.Add(new int[] { 4, 2 }, dt.Rows[i]["hsl"].ToString());
                        di1.Add(new int[] { 5, 2 }, dt.Rows[i]["gjqgl"].ToString());
                        di1.Add(new int[] { 8, 2 }, dt.Rows[i]["op04lj"].ToString());
                        di1.Add(new int[] { 9, 2 }, dt.Rows[i]["op04df"].ToString());
                        di1.Add(new int[] { 10, 2 }, dt.Rows[i]["sjyqgl"].ToString());
                        di1.Add(new int[] { 12, 2 }, dt.Rows[i]["ccl"].ToString());
                        di1.Add(new int[] { 13, 2 }, dt.Rows[i]["ych"].ToString());
                        di1.Add(new int[] { 0, 5 }, dt.Rows[i]["time"].ToString());
                        di1.Add(new int[] { 0, 7 }, dt.Rows[i]["name"].ToString());
                        di1.Add(new int[] { 3, 5 }, dt.Rows[i]["op05dz"].ToString());
                        di1.Add(new int[] { 4, 5 }, dt.Rows[i]["op05zz"].ToString());
                        di1.Add(new int[] { 5, 5 }, dt.Rows[i]["op05df"].ToString());
                        di1.Add(new int[] { 6, 5 }, dt.Rows[i]["op05ts"].ToString());
                        di1.Add(new int[] { 7, 5 }, dt.Rows[i]["op05ky"].ToString());
                        di1.Add(new int[] { 8, 5 }, dt.Rows[i]["op05bhg"].ToString());


                        di1.Add(new int[] { 3, 6 }, dt.Rows[i]["op10dz"].ToString());
                        di1.Add(new int[] { 4, 6 }, dt.Rows[i]["op10zz"].ToString());
                        di1.Add(new int[] { 5, 6 }, dt.Rows[i]["op10df"].ToString());
                        di1.Add(new int[] { 6, 6 }, dt.Rows[i]["op10ts"].ToString());
                        di1.Add(new int[] { 7, 6 }, dt.Rows[i]["op10ky"].ToString());
                        di1.Add(new int[] { 8, 6 }, dt.Rows[i]["op10bhg"].ToString());

                        di1.Add(new int[] { 3, 7 }, dt.Rows[i]["op20dz"].ToString());
                        di1.Add(new int[] { 4, 7 }, dt.Rows[i]["op20zz"].ToString());
                        di1.Add(new int[] { 5, 7 }, dt.Rows[i]["op20df"].ToString());
                        di1.Add(new int[] { 6, 7 }, dt.Rows[i]["op20ts"].ToString());
                        di1.Add(new int[] { 7, 7 }, dt.Rows[i]["op20ky"].ToString());
                        di1.Add(new int[] { 8, 7 }, dt.Rows[i]["op20bhg"].ToString());


                        di1.Add(new int[] { 3, 8 }, dt.Rows[i]["op30dz"].ToString());
                        di1.Add(new int[] { 4, 8 }, dt.Rows[i]["op30zz"].ToString());
                        di1.Add(new int[] { 5, 8 }, dt.Rows[i]["op30df"].ToString());
                        di1.Add(new int[] { 6, 8 }, dt.Rows[i]["op30ts"].ToString());
                        di1.Add(new int[] { 7, 8 }, dt.Rows[i]["op30ky"].ToString());
                        di1.Add(new int[] { 8, 8 }, dt.Rows[i]["op30bhg"].ToString());

                        di1.Add(new int[] { 3, 9 }, dt.Rows[i]["op40dz"].ToString());
                        di1.Add(new int[] { 4, 9 }, dt.Rows[i]["op40zz"].ToString());
                        di1.Add(new int[] { 5, 9 }, dt.Rows[i]["op40df"].ToString());
                        di1.Add(new int[] { 6, 9 }, dt.Rows[i]["op40ts"].ToString());
                        di1.Add(new int[] { 7, 9 }, dt.Rows[i]["op40ky"].ToString());
                        di1.Add(new int[] { 8, 9 }, dt.Rows[i]["op40bhg"].ToString());

                        di1.Add(new int[] { 3, 10 }, dt.Rows[i]["op50dz"].ToString());
                        di1.Add(new int[] { 4, 10 }, dt.Rows[i]["op50zz"].ToString());
                        di1.Add(new int[] { 5, 10 }, dt.Rows[i]["op50df"].ToString());
                        di1.Add(new int[] { 6, 10 }, dt.Rows[i]["op50ts"].ToString());
                        di1.Add(new int[] { 7, 10 }, dt.Rows[i]["op50ky"].ToString());
                        di1.Add(new int[] { 8, 10 }, dt.Rows[i]["op50bhg"].ToString());
                    }
                    if (i==1)
                    {
                        di1.Add(new int[] { 18, 2 }, dt.Rows[i]["ghd"].ToString());
                        di1.Add(new int[] { 19, 2 }, dt.Rows[i]["cpjm"].ToString());
                        di1.Add(new int[] { 20, 2 }, dt.Rows[i]["ddsl"].ToString());
                        di1.Add(new int[] { 21, 2 }, dt.Rows[i]["qgbg"].ToString());
                        di1.Add(new int[] { 22, 2 }, dt.Rows[i]["hsl"].ToString());
                        di1.Add(new int[] { 23, 2 }, dt.Rows[i]["gjqgl"].ToString());
                        di1.Add(new int[] { 26, 2 }, dt.Rows[i]["op04lj"].ToString());
                        di1.Add(new int[] { 27, 2 }, dt.Rows[i]["op04df"].ToString());
                        di1.Add(new int[] { 28, 2 }, dt.Rows[i]["sjyqgl"].ToString());
                        di1.Add(new int[] { 30, 2 }, dt.Rows[i]["ccl"].ToString());
                        di1.Add(new int[] { 31, 2 }, dt.Rows[i]["ych"].ToString());
                        di1.Add(new int[] { 18, 5 }, dt.Rows[i]["time"].ToString());
                        di1.Add(new int[] { 18, 7 }, dt.Rows[i]["name"].ToString());
                        di1.Add(new int[] { 3, 5 }, dt.Rows[i]["op05dz"].ToString());
                        di1.Add(new int[] { 4, 5 }, dt.Rows[i]["op05zz"].ToString());
                        di1.Add(new int[] { 5, 5 }, dt.Rows[i]["op05df"].ToString());
                        di1.Add(new int[] { 6, 5 }, dt.Rows[i]["op05ts"].ToString());
                        di1.Add(new int[] { 7, 5 }, dt.Rows[i]["op05ky"].ToString());
                        di1.Add(new int[] { 8, 5 }, dt.Rows[i]["op05bhg"].ToString());


                        di1.Add(new int[] { 21, 6 }, dt.Rows[i]["op10dz"].ToString());
                        di1.Add(new int[] { 22, 6 }, dt.Rows[i]["op10zz"].ToString());
                        di1.Add(new int[] { 23, 6 }, dt.Rows[i]["op10df"].ToString());
                        di1.Add(new int[] { 24, 6 }, dt.Rows[i]["op10ts"].ToString());
                        di1.Add(new int[] { 25, 6 }, dt.Rows[i]["op10ky"].ToString());
                        di1.Add(new int[] { 26, 6 }, dt.Rows[i]["op10bhg"].ToString());

                        di1.Add(new int[] { 21, 7 }, dt.Rows[i]["op20dz"].ToString());
                        di1.Add(new int[] { 22, 7 }, dt.Rows[i]["op20zz"].ToString());
                        di1.Add(new int[] { 23, 7 }, dt.Rows[i]["op20df"].ToString());
                        di1.Add(new int[] { 24, 7 }, dt.Rows[i]["op20ts"].ToString());
                        di1.Add(new int[] { 25, 7 }, dt.Rows[i]["op20ky"].ToString());
                        di1.Add(new int[] { 26, 7 }, dt.Rows[i]["op20bhg"].ToString());


                        di1.Add(new int[] { 21, 8 }, dt.Rows[i]["op30dz"].ToString());
                        di1.Add(new int[] { 22, 8 }, dt.Rows[i]["op30zz"].ToString());
                        di1.Add(new int[] { 23, 8 }, dt.Rows[i]["op30df"].ToString());
                        di1.Add(new int[] { 24, 8 }, dt.Rows[i]["op30ts"].ToString());
                        di1.Add(new int[] { 25, 8 }, dt.Rows[i]["op30ky"].ToString());
                        di1.Add(new int[] { 26, 8 }, dt.Rows[i]["op30bhg"].ToString());

                        di1.Add(new int[] { 21, 9 }, dt.Rows[i]["op40dz"].ToString());
                        di1.Add(new int[] { 22, 9 }, dt.Rows[i]["op40zz"].ToString());
                        di1.Add(new int[] { 23, 9 }, dt.Rows[i]["op40df"].ToString());
                        di1.Add(new int[] { 24, 9 }, dt.Rows[i]["op40ts"].ToString());
                        di1.Add(new int[] { 25, 9 }, dt.Rows[i]["op40ky"].ToString());
                        di1.Add(new int[] { 26, 9 }, dt.Rows[i]["op40bhg"].ToString());

                        di1.Add(new int[] { 21, 10 }, dt.Rows[i]["op50dz"].ToString());
                        di1.Add(new int[] { 22, 10 }, dt.Rows[i]["op50zz"].ToString());
                        di1.Add(new int[] { 23, 10 }, dt.Rows[i]["op50df"].ToString());
                        di1.Add(new int[] { 24, 10 }, dt.Rows[i]["op50ts"].ToString());
                        di1.Add(new int[] { 25, 10 }, dt.Rows[i]["op50ky"].ToString());
                        di1.Add(new int[] { 26, 10 }, dt.Rows[i]["op50bhg"].ToString());
                    }
                    if (i == 2)
                    {
                        di1.Add(new int[] { 36, 2 }, dt.Rows[i]["ghd"].ToString());
                        di1.Add(new int[] { 37, 2 }, dt.Rows[i]["cpjm"].ToString());
                        di1.Add(new int[] { 38, 2 }, dt.Rows[i]["ddsl"].ToString());
                        di1.Add(new int[] { 39, 2 }, dt.Rows[i]["qgbg"].ToString());
                        di1.Add(new int[] { 40, 2 }, dt.Rows[i]["hsl"].ToString());
                        di1.Add(new int[] { 41, 2 }, dt.Rows[i]["gjqgl"].ToString());
                        di1.Add(new int[] { 44, 2 }, dt.Rows[i]["op04lj"].ToString());
                        di1.Add(new int[] { 45, 2 }, dt.Rows[i]["op04df"].ToString());
                        di1.Add(new int[] { 46, 2 }, dt.Rows[i]["sjyqgl"].ToString());
                        di1.Add(new int[] { 48, 2 }, dt.Rows[i]["ccl"].ToString());
                        di1.Add(new int[] { 49, 2 }, dt.Rows[i]["ych"].ToString());
                        di1.Add(new int[] { 36, 5 }, dt.Rows[i]["time"].ToString());
                        di1.Add(new int[] { 36, 7 }, dt.Rows[i]["name"].ToString());
                        di1.Add(new int[] { 39, 5 }, dt.Rows[i]["op05dz"].ToString());
                        di1.Add(new int[] { 40, 5 }, dt.Rows[i]["op05zz"].ToString());
                        di1.Add(new int[] { 41, 5 }, dt.Rows[i]["op05df"].ToString());
                        di1.Add(new int[] { 42, 5 }, dt.Rows[i]["op05ts"].ToString());
                        di1.Add(new int[] { 43, 5 }, dt.Rows[i]["op05ky"].ToString());
                        di1.Add(new int[] { 44, 5 }, dt.Rows[i]["op05bhg"].ToString());


                        di1.Add(new int[] { 39, 6 }, dt.Rows[i]["op10dz"].ToString());
                        di1.Add(new int[] { 40, 6 }, dt.Rows[i]["op10zz"].ToString());
                        di1.Add(new int[] { 41, 6 }, dt.Rows[i]["op10df"].ToString());
                        di1.Add(new int[] { 42, 6 }, dt.Rows[i]["op10ts"].ToString());
                        di1.Add(new int[] { 43, 6 }, dt.Rows[i]["op10ky"].ToString());
                        di1.Add(new int[] { 44, 6 }, dt.Rows[i]["op10bhg"].ToString());

                        di1.Add(new int[] { 39, 7 }, dt.Rows[i]["op20dz"].ToString());
                        di1.Add(new int[] { 40, 7 }, dt.Rows[i]["op20zz"].ToString());
                        di1.Add(new int[] { 41, 7 }, dt.Rows[i]["op20df"].ToString());
                        di1.Add(new int[] { 42, 7 }, dt.Rows[i]["op20ts"].ToString());
                        di1.Add(new int[] { 43, 7 }, dt.Rows[i]["op20ky"].ToString());
                        di1.Add(new int[] { 44, 7 }, dt.Rows[i]["op20bhg"].ToString());


                        di1.Add(new int[] { 39, 8 }, dt.Rows[i]["op30dz"].ToString());
                        di1.Add(new int[] { 40, 8 }, dt.Rows[i]["op30zz"].ToString());
                        di1.Add(new int[] { 41, 8 }, dt.Rows[i]["op30df"].ToString());
                        di1.Add(new int[] { 42, 8 }, dt.Rows[i]["op30ts"].ToString());
                        di1.Add(new int[] { 43, 8 }, dt.Rows[i]["op30ky"].ToString());
                        di1.Add(new int[] { 44, 8 }, dt.Rows[i]["op30bhg"].ToString());

                        di1.Add(new int[] { 39, 9 }, dt.Rows[i]["op40dz"].ToString());
                        di1.Add(new int[] { 40, 9 }, dt.Rows[i]["op40zz"].ToString());
                        di1.Add(new int[] { 41, 9 }, dt.Rows[i]["op40df"].ToString());
                        di1.Add(new int[] { 42, 9 }, dt.Rows[i]["op40ts"].ToString());
                        di1.Add(new int[] { 43, 9 }, dt.Rows[i]["op40ky"].ToString());
                        di1.Add(new int[] { 44, 9 }, dt.Rows[i]["op40bhg"].ToString());

                        di1.Add(new int[] { 39, 10 }, dt.Rows[i]["op50dz"].ToString());
                        di1.Add(new int[] { 40, 10 }, dt.Rows[i]["op50zz"].ToString());
                        di1.Add(new int[] { 41, 10 }, dt.Rows[i]["op50df"].ToString());
                        di1.Add(new int[] { 42, 10 }, dt.Rows[i]["op50ts"].ToString());
                        di1.Add(new int[] { 43, 10 }, dt.Rows[i]["op50ky"].ToString());
                        di1.Add(new int[] { 44, 10 }, dt.Rows[i]["op50bhg"].ToString());
                    }
                    if (i == 3)
                    {
                        di1.Add(new int[] { 54, 2 }, dt.Rows[i]["ghd"].ToString());
                        di1.Add(new int[] { 55, 2 }, dt.Rows[i]["cpjm"].ToString());
                        di1.Add(new int[] { 56, 2 }, dt.Rows[i]["ddsl"].ToString());
                        di1.Add(new int[] { 57, 2 }, dt.Rows[i]["qgbg"].ToString());
                        di1.Add(new int[] { 58, 2 }, dt.Rows[i]["hsl"].ToString());
                        di1.Add(new int[] { 59, 2 }, dt.Rows[i]["gjqgl"].ToString());
                        di1.Add(new int[] { 62, 2 }, dt.Rows[i]["op04lj"].ToString());
                        di1.Add(new int[] { 63, 2 }, dt.Rows[i]["op04df"].ToString());
                        di1.Add(new int[] { 64, 2 }, dt.Rows[i]["sjyqgl"].ToString());
                        di1.Add(new int[] { 66, 2 }, dt.Rows[i]["ccl"].ToString());
                        di1.Add(new int[] { 67, 2 }, dt.Rows[i]["ych"].ToString());

                        di1.Add(new int[] { 54, 5 }, dt.Rows[i]["time"].ToString());
                        di1.Add(new int[] { 54, 7 }, dt.Rows[i]["name"].ToString());
                        di1.Add(new int[] { 57, 5 }, dt.Rows[i]["op05dz"].ToString());
                        di1.Add(new int[] { 58, 5 }, dt.Rows[i]["op05zz"].ToString());
                        di1.Add(new int[] { 59, 5 }, dt.Rows[i]["op05df"].ToString());
                        di1.Add(new int[] { 60, 5 }, dt.Rows[i]["op05ts"].ToString());
                        di1.Add(new int[] { 61, 5 }, dt.Rows[i]["op05ky"].ToString());
                        di1.Add(new int[] { 62, 5 }, dt.Rows[i]["op05bhg"].ToString());


                        di1.Add(new int[] { 57, 6 }, dt.Rows[i]["op10dz"].ToString());
                        di1.Add(new int[] { 58, 6 }, dt.Rows[i]["op10zz"].ToString());
                        di1.Add(new int[] { 59, 6 }, dt.Rows[i]["op10df"].ToString());
                        di1.Add(new int[] { 60, 6 }, dt.Rows[i]["op10ts"].ToString());
                        di1.Add(new int[] { 61, 6 }, dt.Rows[i]["op10ky"].ToString());
                        di1.Add(new int[] { 62, 6 }, dt.Rows[i]["op10bhg"].ToString());

                        di1.Add(new int[] { 57, 7 }, dt.Rows[i]["op20dz"].ToString());
                        di1.Add(new int[] { 58, 7 }, dt.Rows[i]["op20zz"].ToString());
                        di1.Add(new int[] { 59, 7 }, dt.Rows[i]["op20df"].ToString());
                        di1.Add(new int[] { 60, 7 }, dt.Rows[i]["op20ts"].ToString());
                        di1.Add(new int[] { 61, 7 }, dt.Rows[i]["op20ky"].ToString());
                        di1.Add(new int[] { 62, 7 }, dt.Rows[i]["op20bhg"].ToString());


                        di1.Add(new int[] { 57, 8 }, dt.Rows[i]["op30dz"].ToString());
                        di1.Add(new int[] { 58, 8 }, dt.Rows[i]["op30zz"].ToString());
                        di1.Add(new int[] { 59, 8 }, dt.Rows[i]["op30df"].ToString());
                        di1.Add(new int[] { 60, 8 }, dt.Rows[i]["op30ts"].ToString());
                        di1.Add(new int[] { 61, 8 }, dt.Rows[i]["op30ky"].ToString());
                        di1.Add(new int[] { 62, 8 }, dt.Rows[i]["op30bhg"].ToString());

                        di1.Add(new int[] { 57, 9 }, dt.Rows[i]["op40dz"].ToString());
                        di1.Add(new int[] { 58, 9 }, dt.Rows[i]["op40zz"].ToString());
                        di1.Add(new int[] { 59, 9 }, dt.Rows[i]["op40df"].ToString());
                        di1.Add(new int[] { 60, 9 }, dt.Rows[i]["op40ts"].ToString());
                        di1.Add(new int[] { 51, 9 }, dt.Rows[i]["op40ky"].ToString());
                        di1.Add(new int[] { 62, 9 }, dt.Rows[i]["op40bhg"].ToString());

                        di1.Add(new int[] { 57, 10 }, dt.Rows[i]["op50dz"].ToString());
                        di1.Add(new int[] { 58, 10 }, dt.Rows[i]["op50zz"].ToString());
                        di1.Add(new int[] { 59, 10 }, dt.Rows[i]["op50df"].ToString());
                        di1.Add(new int[] { 60, 10 }, dt.Rows[i]["op50ts"].ToString());
                        di1.Add(new int[] { 61, 10 }, dt.Rows[i]["op50ky"].ToString());
                        di1.Add(new int[] { 62, 10 }, dt.Rows[i]["op50bhg"].ToString());
                    }
                }
              
            }


            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\量产订单.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "1M2464", di1, null);
            //filename = Server.UrlDecode("Proforma Invoice-" + fhEntity.FhDh + ".xls");//返回客户端文件名称
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }
    }
}
