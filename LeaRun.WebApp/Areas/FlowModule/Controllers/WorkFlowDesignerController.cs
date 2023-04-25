using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities.Base.Model;
using NPOI.SS.Formula.Functions;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.FlowModule.Controllers
{
    public class WorkFlowDesignerController : PublicController<Flow_Form>
    {
        //
        // GET: /WorkFlowDesigner/
        public ActionResult Open()
        {
            return View();
        }

        public ActionResult Open_Tree()
        {
            return View();
        }

        public ActionResult Open_List()
        {
            return Open_List(null);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Open_List(FormCollection collection)
        {
            //Business.Platform.WorkFlow bwf = new Business.Platform.WorkFlow();
            //string name = string.Empty;
            //string type = Request.QueryString["typeid"];
            //if (collection != null)
            //{
            //    name = Request.Form["flow_name"];
            //}

            //IEnumerable<Data.Model.WorkFlow> flows = bwf.GetAll().Where(p => p.Status != 4);
            //if (!name.IsNullOrEmpty())
            //{
            //    flows = flows.Where(p => p.Name.IndexOf(name) >= 0);
            //}
            //ViewBag.Name = name;
            return View();
        }

        public ActionResult Set_Flow()
        {
            return View();
        }

        public ActionResult Set_Step()
        {
            return View();
        }

        public ActionResult Set_SubFlow()
        {
            return View();
        }

        public ActionResult Set_Line()
        {
            return View();
        }

        public ActionResult Opation()
        {
            return View();
        }

        public ActionResult Save()
        {
            return View();
        }

        public ActionResult Install()
        {
            return View();
        }

        public ActionResult UnInstall()
        {
            return View();
        }

        public ActionResult SaveAs()
        {
            return View();
        }

        public string GetJSON()
        {
            string flowid = Request.QueryString["flowid"];
            Flow_Form flow = DataFactory.Database().FindEntity<Flow_Form>(flowid);
            return flow.DesignJSON;
        }

        public string GetFields()
        {
            string table = Request.QueryString["table"];
            string connid = Request.QueryString["connid"];

            if (table.IsNullOrEmpty() || !connid.IsGuid())
            {
                return "[]";
            }
            Dictionary<string, string> fields = GetFields(connid.ToGuid(), table);
            System.Text.StringBuilder sb = new System.Text.StringBuilder("[", 1000);

            foreach (var field in fields)
            {
                sb.Append("{");
                sb.AppendFormat("\"name\":\"{0}\",\"note\":\"{1}\"", field.Key, field.Value);
                sb.Append("},");
            }
            return sb.ToString().TrimEnd(',') + "]";
        }
        /// <summary>
        /// 得到所有字段
        /// </summary>
        /// <param name="id">连接ID</param>
        /// <param name="table">表名</param>
        /// <returns></returns>
        public Dictionary<string, string> GetFields(Guid id, string table)
        {
            if (table.IsNullOrEmpty()) return new Dictionary<string, string>();
            Dictionary<string, string> fields = new Dictionary<string, string>();
            fields = getFields_SqlServer(".;Initial Catalog=YZDB_LJQXTBGZS;User ID=sa;Password=123qwe!", table);
            return fields;
        }
        /// <summary>
        /// 得到一个连接一个表所有字段
        /// </summary>
        /// <param name="conn"></param>
        /// <param name="table"></param>
        /// <returns></returns>
        private Dictionary<string, string> getFields_SqlServer(string ConnectionString, string table)
        {
            using (SqlConnection sqlConn = new SqlConnection(ConnectionString))
            {
                try
                {
                    sqlConn.Open();
                }
                catch (SqlException err)
                {
                    return new Dictionary<string, string>();
                }
                Dictionary<string, string> fields = new Dictionary<string, string>();
                string sql = string.Format(@"SELECT a.name as f_name, b.value from 
sys.syscolumns a LEFT JOIN sys.extended_properties b on a.id=b.major_id AND a.colid=b.minor_id AND b.name='MS_Description' 
WHERE object_id('{0}')=a.id ORDER BY a.colid", table);
                using (SqlCommand sqlCmd = new SqlCommand(sql, sqlConn))
                {
                    SqlDataReader dr = sqlCmd.ExecuteReader();
                    while (dr.Read())
                    {
                        fields.Add(dr.GetString(0), dr.IsDBNull(1) ? "" : dr.GetString(1));
                    }
                    dr.Close();
                    return fields;
                }
            }
        }
    }
}
