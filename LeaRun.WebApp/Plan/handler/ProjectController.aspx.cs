using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using LeaRun.WebApp.Plan.models;
using System.Data.Linq;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;
using System.IO;
using System.Data.Common;
using LeaRun.DataAccess;
using LeaRun.Repository;

using com.longboo.Utils;
/*
 * 北京龙搏中科软件有限公司
 * 龙搏方案网 http://www.fanganwang.com
 * authored by 程晓
 */

namespace LongbooGantt.handler
{
    public partial class ProjectController : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            this.dispachAction();
        }

        readonly extganttDataContext _db = new extganttDataContext();

        protected void dispachAction()
        {
            String action = this.Request["action"];
            String ret = null;
            String data = null;
            projects[] jsonData = null;

            //在新建的项目中， 可能id=“”或空， 
            var settings = new JsonSerializerSettings();
            settings.NullValueHandling = NullValueHandling.Ignore;

            switch (action)
            {
                case "read":
                    ret = JsonConvert.SerializeObject(this.Get());
                    break;
                case "create":
                    data = new System.IO.StreamReader(Request.InputStream).ReadToEnd();
                    jsonData = JsonConvert.DeserializeObject<projects[]>(data, settings);
                    ret = JsonConvert.SerializeObject(this.Create(jsonData));
                    break;
                case "update":
                    data = new System.IO.StreamReader(Request.InputStream).ReadToEnd();
                    jsonData = JsonConvert.DeserializeObject<projects[]>(data, settings);
                    ret = JsonConvert.SerializeObject(this.Update(jsonData));
                    break;
                case "destroy":
                    data = new System.IO.StreamReader(Request.InputStream).ReadToEnd();
                    jsonData = JsonConvert.DeserializeObject<projects[]>(data, settings);
                    ret = JsonConvert.SerializeObject(this.Delete(jsonData));
                    break;
                case "upload":
                    ret = JsonConvert.SerializeObject(this.Upload());
                    break;

            }
            //直接用这个输出
            this.Response.Write(ret);
            this.Response.End();
        }


        //查询
        public Object Get()
        {
            return _db.projects;
        }


        public Object Create(projects[] jsonData)
        {
            //直接insert到数据表中
            _db.projects.InsertAllOnSubmit(jsonData);
            _db.SubmitChanges(ConflictMode.ContinueOnConflict);
            return jsonData;
        }

        public Object Update(projects[] jsonData)
        {
            if (jsonData != null)
            {
                foreach (projects d in jsonData)
                {
                    projects dep = _db.projects.Single(b => b.id == d.id);
                    dep.name = d.name;
                    dep.content = d.content;
                }
            }
            _db.SubmitChanges();

            return jsonData;

        }


        public Object Delete(projects[] jsonData)
        {
            if (jsonData != null)
            {
                foreach (projects d in jsonData)
                {
                    projects dep = _db.projects.SingleOrDefault(b => b.id == d.id);
                    _db.projects.DeleteOnSubmit(dep);
                }
            }
            _db.SubmitChanges();
            return new { success = true };
        }

        //
        public Object Upload()
        {
            bool ret = true;
            if (Request.Files["file"].ContentLength > 0)
            {
                //FileUpload.FileName获取客户端上传文件名（不带路径），
                //而file1.PostedFile.FileName 和Request.Files["file"].FileName在不同浏览器下情况不同：
                //IE8下获得的是客户端上传文件的完全限定名（带路径），谷歌、苹果等浏览器下则仍为文件名（不带路径）
                String filePath = Server.MapPath("~/Plan/upload/") + Path.GetFileName(Request.Files["file"].FileName);
                Request.Files["file"].SaveAs(filePath);
                int pid = Convert.ToInt32(this.Request["pid"]);


                SqlOperation so = new SqlOperation();
                so.NumSQL("delete from task where pid=" + pid);
                //MppHandle loader = new MppHandle();
                //ret = loader.ReadMPP(filePath, _db, pid);

            }
            else
            {
                ret = false;
            }

            return new { success = ret };
        }
    }
}