using LeaRun.Business;
using LeaRun.Utilities;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Data;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.CommonModule.Controllers
{
    /// <summary>
    /// XFJL[下发记录监控表]控制器
    /// </summary>

    public class OnlineController : Controller
    {
        OnlineBll ob = new OnlineBll();
        public ActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="library"></param>
        /// <param name="table"></param>
        /// <returns></returns>
        public ActionResult FindAllField(string name, string library, string table)
        {
            if ("职位".Equals(name))
            {
                if ("eFlow_SqlServer".Equals(library))
                {
                    List<string> list = new List<string>();
                    list.Add("rolid"); list.Add("name");
                    List<DataTable> dt = ob.FindRoleField(library, table, list);

                    var Json = new
                    {
                        dt1 = dt[0].ToJson(),
                        dt2 = dt[1].ToJson(),
                        dt3 = dt[2].ToJson()
                    };
                    return Content(Json.ToJson());
                }
                if ("MYOANew_SqlServer".Equals(library))
                {
                    List<string> list = new List<string>();
                    list.Add("ID"); list.Add("Name");
                    List<DataTable> dt = ob.FindRoleField(library, table, list);
                    
                    var Json = new
                    {
                        dt1 = dt[0].ToJson(),
                        dt2 = dt[1].ToJson()
                    };
                    return Content(Json.ToJson());
                }
            }
            return null;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="showData"></param>
        /// <returns></returns>
        public ActionResult SaveGroup(string showData, string library)
        {
            if (showData.Length > 1)
            {
                showData = showData.Substring(0, showData.Length - 1);
            }
            if (showData.Contains(";"))
            {
                List<string> listData = new List<string>();
                var dataSet = showData.Split(new char[] { ';' });
                if (dataSet.Length > 1)
                {
                    var k = 0;
                    foreach (var i in dataSet)
                    {
                        if (k == 0)
                        {
                            k++;
                            continue;
                        }
                        listData.Add(i);
                        k++;
                    }
                }
                int o = ob.SaveGroup(dataSet[0], listData, library);
                return Content(o.ToJson());
            }
            return null;
        }
        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="type"></param>
        /// <param name="library"></param>
        /// <param name="table"></param>
        /// <param name="correspondingTable"></param>
        /// <returns></returns>
        public ActionResult FindAllFieldValue(string type, string library, string table, string correspondingTable)
        {
            DataTable dt = ob.FindFieldValue(type,correspondingTable);
            return Content(dt.ToJson());
        }
        public ActionResult AllDel(string type,string correspondingTable)
        {
            int b= ob.DelAll(type, correspondingTable);
            return Content(b.ToJson());
        }

        public ActionResult DelData(string mID, string cID) {
            int row=ob.DelData(mID,cID);
            return Content(JsonConvert.SerializeObject(row));
        }
    }
}
