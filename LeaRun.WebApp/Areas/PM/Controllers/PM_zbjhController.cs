using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Data;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using LeaRun.Repository;
using LeaRun.DataAccess;
using System.Data.Common;
using System.Text;
using System.IO;
using LeaRun.Entity.EntityModel;

namespace LeaRun.WebApp.Areas.PM.Controllers
{
    /// <summary>
    /// PM_zbjh控制器
    /// </summary>
    public class PM_zbjhController : PublicController<PM_zbjh>
    {
        PM_zbjhBll pzbll = new PM_zbjhBll();
        public virtual ActionResult ConstractItemSelect()
        {
            return View();
        }
        public override ActionResult Form()
        {
           
            return View();
        }
        public ActionResult GridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = pzbll.GetPageList(keywords, ref jqgridparam);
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
        public virtual ActionResult SubmitZbjhForm(PM_zbjh entity, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            string fujianId = Request.Form["fujianid"];
            StringBuilder strSql = new StringBuilder();
            PM_zbjh Oldentity = null;
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = database.Update(entity, isOpenTrans);
                    if (fujianId != "")
                    {
                        strSql.Append(@"update Base_NetworkFile set TargetId='" + entity.zid + "' where NetworkFileId in (" + fujianId + ")");
                    }

                }
                else
                {
                    entity.Create();
                    IsOk = database.Insert(entity, isOpenTrans);
                    if (fujianId != "")
                    {
                        strSql.Append(@"update Base_NetworkFile set TargetId='" + entity.zid + "' where NetworkFileId in (" + fujianId + ")");
                    }
                    //database.ExecuteBySql(strSql, isOpenTrans);
                    //database.Commit();
                    //this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }
                if (strSql.Length!=0)
	            {
                    database.ExecuteBySql(strSql, isOpenTrans);
	             }
                
                database.Commit();
                this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult SetContractForm(string KeyValue)
        {
            PM_zbjh pm_zbjh = DataFactory.Database().FindEntity<PM_zbjh>(KeyValue);
            if (pm_zbjh == null)
            {
                return Content("");
            }
            string strJson = pm_zbjh.ToJson();
            Base_User base_user = DataFactory.Database().FindEntity<Base_User>(pm_zbjh.operateid);
            strJson = strJson.Insert(1, "\"operatename\":\"" + base_user.RealName + "\",");//用户RealName

            PM_ProjecInfo pm_proinfo = DataFactory.Database().FindEntity<PM_ProjecInfo>(pm_zbjh.ptid);
            strJson = strJson.Insert(1, "\"projectname\":\"" + pm_proinfo.pname + "\",");//项目名称

            PM_CostItem pm_costitem = DataFactory.Database().FindEntity<PM_CostItem>(pm_zbjh.piid);
            strJson = strJson.Insert(1, "\"piname\":\"" + pm_costitem.piname + "\",");
            strJson = strJson.Insert(1, "\"pibudget\":\"" + pm_costitem.pibudget + "\",");
            Base_NetworkFileBll base_networkfilebll = new Base_NetworkFileBll();
            string UserId = ManageProvider.Provider.Current().UserId;
            DataTable ListData = base_networkfilebll.GetNetworkFileList(pm_zbjh.zid);
            var JsonData = new
            {
                rows = ListData,
            };
            strJson = strJson.Insert(1, "\"fujian\": " + JsonData.ToJson() + ",");

            return Content(strJson);

        }

        #region 文件上传、删除
        /// <summary>
        /// 文件上传
        /// </summary>
        /// <param name="Filedata"></param>
        /// <returns></returns>
        public ActionResult UploadFile(HttpPostedFileBase Filedata)
        {
            try
            {
                FileProperty fileproperty = new FileProperty();
                //没有文件上传，直接返回
                if (Filedata == null || string.IsNullOrEmpty(Filedata.FileName) || Filedata.ContentLength == 0)
                {
                    return HttpNotFound();
                }
                //获取文件完整文件名(包含绝对路径)
                //文件存放路径格式：/Resource/Document/InformationPublish/{日期}/{guid}.{后缀名}
                //例如：/Resource/Document/InformationPublish/20130913/43CA215D947F8C1F1DDFCED383C4D706.jpg
                string fileGuid = CommonHelper.GetGuid;
                long filesize = Filedata.ContentLength;
                string FileEextension = Path.GetExtension(Filedata.FileName);
                string uploadDate = DateTime.Now.ToString("yyyyMMdd");

                string virtualPath = string.Format("~/Resource/Document/zbjh/{0}/{1}{2}", uploadDate, fileGuid, FileEextension);
                string fullFileName = this.Server.MapPath(virtualPath);
                //创建文件夹，保存文件
                string path = Path.GetDirectoryName(fullFileName);
                Directory.CreateDirectory(path);
                if (!System.IO.File.Exists(fullFileName))
                {
                    Filedata.SaveAs(fullFileName);
                    fileproperty.Id = fileGuid;
                    fileproperty.Name = Filedata.FileName;
                    fileproperty.Eextension = FileEextension;
                    fileproperty.CreateDate = DateTime.Now;
                    fileproperty.Path = virtualPath;
                    fileproperty.Size = SizeHelper.CountSize(filesize);
                }
                return Content(fileproperty.ToJson());
            }
            catch (Exception ex)
            {
                return Content(ex.Message);
            }
        }
        /// <summary>
        /// 删除文件
        /// </summary>
        /// <param name="Path">路径</param>
        /// <returns></returns>
        public ActionResult DeleteUploadFile(string Path)
        {
            try
            {
                string FilePath = this.Server.MapPath(Path);
                if (System.IO.File.Exists(FilePath))
                    System.IO.File.Delete(FilePath);
                return Content(new JsonMessage { Success = true, Code = "1", Message = "删除成功" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        #endregion
    }
}