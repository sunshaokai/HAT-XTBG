using LeaRun.Business;

using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LeaRun.Entity.EntityModel;
using LeaRun.Repository;
using System.Text;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_InformationPublish[OA_InformationPublish]控制器
    /// </summary>
    public class OA_InformationPublishController : PublicController<OA_InformationPublish>
    {
        Base_UserBll base_userbll = new Base_UserBll();
        public static int number = 0;
        /// <summary>
        /// 列表视图
        /// </summary>
        /// <returns></returns>

        public ActionResult FormIndex(string id)
        {
            //number=ViewBag.NewsType;
            ViewBag.NewsType = id;
            if (id!=null&&id!="")
            {
                number =Convert.ToInt32( id);
            }
            return View("Index");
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

                string virtualPath = string.Format("~/Resource/Document/InformationPublish/{0}/{1}{2}", uploadDate, fileGuid, FileEextension);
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
        OA_InformationPublishBll oaIInformationPublishBll = new OA_InformationPublishBll();
        
        [ValidateInput(false)]
        public ActionResult SaveInformation(string KeyValue, OA_InformationPublish oa_InformationPublish, string AccessoryJson)
        {
            try
            {
                List<OA_InformationAccessory> AccessoryList = AccessoryJson.JonsToList<OA_InformationAccessory>();
                oa_InformationPublish.Publisher = ManageProvider.Provider.Current().UserName;
                oa_InformationPublish.PublishDepartmentId = ManageProvider.Provider.Current().DepartmentId;
                oa_InformationPublish.PublishDepartment = ManageProvider.Provider.Current().DepartmentName;
                oa_InformationPublish.PublishDate = DateTime.Now;
                if (AccessoryList.Count > 0)
                {
                    oa_InformationPublish.Attach = "1";
                }
                int IsOk = oaIInformationPublishBll.SaveInformationAndFile(KeyValue, oa_InformationPublish, AccessoryList);

                if (number == 6)
                {

                }
                else
                {
                    string sqls = string.Format("select  DISTINCT email from Base_User  where email!='N/A' and email!='&nbsp;'and state!='已离职'and State!='放弃入职' and State is not null  ");
                    DataTable dtTimeTaskUsers = DataFactory.Database().FindTableBySql(sqls);
                    IList<string> emails = new List<string>();
                    string email = "";
                    for (int i = 0; i < dtTimeTaskUsers.Rows.Count; i++)
                    {
                        email = dtTimeTaskUsers.Rows[i]["email"].ToString();
                        emails.Add(email);
                    }
                    StringBuilder sb = new StringBuilder();
                  //  HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(emails, null, null, null, "" + oa_InformationPublish.Subject + "", oa_InformationPublish.Content);
                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "" + oa_InformationPublish.Subject + "", oa_InformationPublish.Content);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = "发布成功。" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "发布失败，错误：" + ex.Message }.ToString());
            }
        }


        public ActionResult SetInformationControl(string KeyValue)
        {
            OA_InformationPublish entity = repositoryfactory.Repository().FindEntity(KeyValue);
            List<OA_InformationAccessory> oa_InformationAccessory = oaIInformationPublishBll.InformationAccessoryList(KeyValue);
            var JsonData = new
            {
                InformationPublish = entity,
                InformationAccessory = oa_InformationAccessory,
            };
            return Content(JsonData.ToJson());
        }

        /// <summary>
        /// 根据新闻ID获取新闻内容
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        public ActionResult GetInformationById(string KeyValue)
        {
            OA_InformationPublish entity = repositoryfactory.Repository().FindEntity(KeyValue);
            ViewBag.Subject = entity.Subject;
            var JsonData = new
            {
                rows = entity
            };
            return Content(JsonData.ToJson());
        }
        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        public ActionResult GridPageJsonNew(string keywords, string newsType, string StartTime, string EndTime, string ParameterJson, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oaIInformationPublishBll.GetPageList(keywords, newsType, StartTime, EndTime, ParameterJson, ref jqgridparam);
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
        /// <summary>
        /// 获取公司网站数据
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        public ActionResult GridPageJsonCompany(string keywords, string Category, string StartTime, string EndTime)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oaIInformationPublishBll.GetPageListCompany(keywords, Category, StartTime, EndTime);
                var JsonData = new
                {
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
        /// <summary>
        /// 获取公司网站数据
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        public ActionResult GridPageJsonNews(string keywords, string Category, string StartTime, string EndTime)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oaIInformationPublishBll.GetPageListNews(keywords, Category, StartTime, EndTime);
                var JsonData = new
                {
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
        /// <summary>
        /// 获取公司网站数据
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        public ActionResult GridPageJsonJob(string keywords, string Category, string StartTime, string EndTime)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oaIInformationPublishBll.GetPageListJob(keywords, Category, StartTime, EndTime);
                var JsonData = new
                {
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
        /// <summary>
        /// 获取公司网站数据
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        public ActionResult GridPageJsonProducts(string keywords, string Category, string StartTime, string EndTime)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oaIInformationPublishBll.GetPageListProducts(keywords, Category, StartTime, EndTime);
                var JsonData = new
                {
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
        public void Download(string KeyValue)
        {
            OA_InformationAccessoryBll bll = new OA_InformationAccessoryBll();
            OA_InformationAccessory entity = bll.Repository().FindEntity(KeyValue);
            string filename = Server.UrlDecode(entity.FileName);//返回客户端文件名称
            string filepath = Server.UrlDecode(entity.FilePath);//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }

        public ActionResult GetNewsInformation(string NewsType, string count)
        {
            try
            {
                DataTable ListData = repositoryfactory.Repository().FindTableTop(Convert.ToInt32(count), " and NewsType='" + NewsType + "' ORDER BY CREATEDATE DESC");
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
        public ActionResult GetCategoryInformation(string Category, string count)
        {
            try
            {
                DataTable ListData = repositoryfactory.Repository().FindTableTop(Convert.ToInt32(count), " and Category='" + Category + "' ORDER BY CREATEDATE DESC");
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
        /// <summary>
        /// 获取公司网站数据
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        public ActionResult GetCategoryProduct(string Category)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oaIInformationPublishBll.GetCategoryProduct(Category);
                var JsonData = new
                {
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
        public ActionResult uetest()
        {
            return View();
        }

        #region 通知
        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        public ActionResult GridPageJsonPubish(string keywords, string catelog, string StartTime, string EndTime, string ParameterJson, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = oaIInformationPublishBll.GetPageListPubish(keywords, catelog, StartTime, EndTime, ref jqgridparam);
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
        public ActionResult FormPubishIndex(string id)
        {
            ViewBag.Category = id;
            return View();
        }
        public ActionResult FormPubshEdit()
        {
            return View();
        }

        public ActionResult FormPublishDetail()
        {
            return View();
        }

        public ActionResult FormCompanyPubishIndex()
        {
            return View();
        }
        public ActionResult FormCompanyPubshEdit()
        {
            return View();
        }
        #region 公司简介
        public ActionResult IndexCompany()
        {
            return View();
        }
        public ActionResult FormCompany()
        {
            return View();
        }
        #endregion

        #region 新闻动态
        public ActionResult IndexNews()
        {
            return View();
        }
        public ActionResult FormNews()
        {
            return View();
        }
        #endregion
        #region 产品展示
        public ActionResult IndexProducts()
        {
            return View();
        }
        public ActionResult FormProducts()
        {
            return View();
        }
        #endregion
        #region 产品展示
        public ActionResult IndexJob()
        {
            return View();
        }
        public ActionResult FormJob()
        {
            return View();
        }
        #endregion
        public ActionResult SetInformationControlPublish(string KeyValue)
        {
            OA_InformationPublish entity = repositoryfactory.Repository().FindEntity(KeyValue); 
            List<OA_InformationAddressee> oa_InformationAddressee = oaIInformationPublishBll.InformationAddresseeList(KeyValue);
            List<OA_InformationAccessory> oa_InformationAccessory = oaIInformationPublishBll.InformationAccessoryList(KeyValue);
            var JsonData = new
            {
                InformationPublish = entity,
                InformationAddressee = oa_InformationAddressee,
                InformationAccessory = oa_InformationAccessory
            };
            return Content(JsonData.ToJson());
        }
        Sys_SMSBll sys_SMSBll = new Sys_SMSBll();

        [ValidateInput(false)]
        public ActionResult SaveInformationPublish(string KeyValue, OA_InformationPublish oa_InformationPublish, string AddresseeJson, string AccessoryJson)
        {
            try
            {
                if (oa_InformationPublish.NewsType==null)
                {
                    oa_InformationPublish.NewsType = "11";
                }
                List<OA_InformationAddressee> AddresseeList = AddresseeJson.JonsToList<OA_InformationAddressee>();
                List<OA_InformationAccessory> AccessoryList = AccessoryJson.JonsToList<OA_InformationAccessory>();
                oa_InformationPublish.Publisher = ManageProvider.Provider.Current().UserName;
                oa_InformationPublish.PublishDepartment = ManageProvider.Provider.Current().DepartmentName;
                oa_InformationPublish.PublishDate = DateTime.Now;
                if (AccessoryList.Count > 0)
                {
                    oa_InformationPublish.Attach = "1";
                }
                string informationId = "";
                int IsOk = oaIInformationPublishBll.SaveInformationAndFilePublish(KeyValue, oa_InformationPublish, AddresseeList, AccessoryList, ref informationId);
                //写入通知推送内容
                if (IsOk == 1)
                {
                    for (int i = 0; i < AddresseeList.Count; i++)
                    {
                        Base_User userentity = base_userbll.Repository().FindEntity(AddresseeList[i].AddresseeId);
                        int successCount = sys_SMSBll.InsertSysMessage(ManageProvider.Provider.Current().Account, userentity.Account, "通知", "<a href=\"javascript:LookInformation('http://" + Request.UrlReferrer.Authority + "/OA/OA_InformationPublish/FormPublishDetail?KeyValue=" + informationId + "');\" >【通知】" + ManageProvider.Provider.Current().UserName + "给您发了一个通知，敬请查看！</a>", "Self");

                    }
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = "发布成功。" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "发布失败，错误：" + ex.Message }.ToString());
            }
        }
        #endregion

    }
}