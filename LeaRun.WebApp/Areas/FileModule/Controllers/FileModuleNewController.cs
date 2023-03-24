using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Entity.EntityModel;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;
using System.Text;

using LeaRun.Entity.OA;
using LeaRun.WebApp._01_Extension;

namespace LeaRun.WebApp.Areas.FileModule.Controllers
{
    public class FileModuleNewController : PublicController<FileModule_file>
    {
        public static string Hret = "";
        public static string HKeyvalue = "";
        public static string HUserid = "";
        public static string HName = "";
        public static string PTanme = "";
        FileModule_fileBll FileModule_fileBll = new FileModule_fileBll();
        Base_FlowDBBll dbl = new Base_FlowDBBll();
        public RepositoryFactory<FileModule_folderTo> folderfactory = new RepositoryFactory<FileModule_folderTo>();
        Base_UserBll base_userbll = new Base_UserBll();

        public ActionResult BindShow(string abstracts)
        {
            string Ye = DateTime.Now.ToString("yyyy-MM-dd");
            string prNumMax = string.Format(@"select isnull(max(left(abstracts,6))+1,'{0}'+'01') from [dbo].[FileModule_file]
where abstracts like '{0}%'", abstracts);
            DataTable dt = DataFactory.Database().FindTableBySql(prNumMax);
            string prNum = dt.Rows[0][0].ToString();
            return Content(new JsonMessage { Success = true, Code = "1", Message = prNum }.ToString());
        }

        #region 文件夹管理
        /// <summary>
        /// 加载文件夹目录
        /// </summary>
        /// <param name="FolderId">文件夹Id</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult TreeJson(string FolderId)
        {
            List<FileModule_folderTo> list = new List<FileModule_folderTo>();
            list = folderfactory.Repository().FindList();
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();

            FileModule_folderTo entity = new FileModule_folderTo();
            entity.FolderId = "1";
            entity.ParentId = "0";
            entity.FolderName = "培训资料";
            entity.Enabled = 1;
            entity.DeleteMark = 0;
            list.Add(entity);
            foreach (FileModule_folderTo item in list)
            {
                TreeJsonEntity tree = new TreeJsonEntity();
                bool hasChildren = false;
                List<FileModule_folderTo> childnode = list.FindAll(t => t.ParentId == item.FolderId);
                if (childnode.Count > 0)
                {
                    hasChildren = true;
                }
                tree.AttributeB = "bh";
                tree.AttributeValueB = item.Category;//编号
                tree.id = item.FolderId;
                tree.text = item.FolderName;
                tree.value = item.ParentId;
                tree.AttributeA = "Level";
                if (item.ParentId == "1")
                {
                    tree.AttributeValueA = "1";
                }
                else
                {
                    tree.AttributeValueA = "2";
                }

                if (item.ParentId == "0")
                {
                    /*
                    if (ParentId_index == 0)
                    {
                        tree.isexpand = true;
                    }
                    else
                    {
                        tree.isexpand = false;
                    }
                    ParentId_index++;
                    */
                    tree.isexpand = true;
                }
                else
                {
                    tree.isexpand = false;
                }
                tree.complete = true;
                tree.hasChildren = hasChildren;
                //tree.Attribute = "IsPublic";
                //tree.AttributeValue = item.IsPublic.ToString();
                tree.parentId = item.ParentId;
                TreeList.Add(tree);
            }
            return Content(TreeList.TreeToJson());
        }
        /// <summary>
        /// 新建文件夹
        /// </summary>
        /// <param name="FolderId">文件夹主键</param>
        /// <returns></returns>
        [LoginAuthorize]
        public virtual ActionResult FolderForm()
        {
            return View();
        }
        /// <summary>
        /// 返回文件夹显示顺序号
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public virtual ActionResult FolderSortCode()
        {
            string strCode = BaseFactory.BaseHelper().GetSortCode<FileModule_folderTo>("SortCode").ToString();
            return Content(strCode);
        }
        /// <summary>
        /// 文件夹表单赋值
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public virtual ActionResult FolderSetForm(string KeyValue)
        {
            FileModule_folderTo entity = folderfactory.Repository().FindEntity(KeyValue);
            return Content(entity.ToJson());
        }
        /// <summary>
        /// 文件夹提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public virtual ActionResult FolderSubmitForm(FileModule_folderTo entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    FileModule_folderTo Oldentity = folderfactory.Repository().FindEntity(entity.FolderId);//获取没更新之前实体对象
                    Oldentity.Modify(KeyValue);
                    IsOk = folderfactory.Repository().Update(Oldentity);
                }
                else
                {
                    entity.Create();
                    IsOk = folderfactory.Repository().Insert(entity);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        /// <summary>
        /// 删除文件夹（根节点文件夹无法删除，文件夹中存在文件无法删除）
        /// </summary>
        /// <param name="FolderId">文件夹主键</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult FolderDelete(string FolderId)
        {
            List<FileModule_folderTo> list_folder = FileModule_fileBll.GetChildrenNodeListTo(FolderId);
            DataTable table_file = FileModule_fileBll.GetFileListByFolderId(FolderId);
            try
            {
                var Message = "删除失败。";
                int IsOk = 0;

                if (list_folder.Count > 1 || table_file.Rows.Count > 0)
                {
                    throw new Exception("当前所选文件夹包含内容，不能删除。");
                }

                //直接删除
                IsOk = folderfactory.Repository().Delete(FolderId);
                if (IsOk > 0)
                {
                    Message = "删除成功。";
                }

                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        #endregion

        #region 文件管理
        public ActionResult GridListJson(string keywords, string groups, string task1, string  task2,string FolderId, string ParentId, JqGridParam jqgridparam)
        {
            try
            {
                string UserId = ManageProvider.Provider.Current().UserId;
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = FileModule_fileBll.GetListTo(keywords, groups, task1, task2, FolderId, UserId, ParentId, ref jqgridparam);
                //ListData = FileModule_fileBll.GetListByDataScope(keywords, FolderId, UserId);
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
            catch (Exception)
            {
                return null;
            }
        }





      
        public ActionResult GridListJsonIndexpeixun(string keywords, string groups, string task1, string task2, string FolderId, string ParentId, JqGridParam jqgridparam)
        {
            try
            {
                string UserId = ManageProvider.Provider.Current().UserId;
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = FileModule_fileBll.GetListToIndexpexi(keywords, groups, task1, task2, FolderId, UserId, ParentId, ref jqgridparam);
                //ListData = FileModule_fileBll.GetListByDataScope(keywords, FolderId, UserId);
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
            catch (Exception)
            {
                return null;
            }
        }




        /// <summary>
        /// 2020.6.30
        /// </summary>
        /// <returns></returns>
        public virtual ActionResult Indexpeix()
        {
            return View();
        }

        public ActionResult HistoryGridListJson(string KeyValue, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = FileModule_fileBll.GetHistoryListTo(KeyValue, ref jqgridparam);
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
            catch (Exception)
            {
                return null;
            }
        }
        /*
        /// <summary>
        /// 编辑文件(新增不用加文件权限控制)
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public virtual ActionResult FileForm()
        {
            return View();
        }
        */
        /// <summary>
        /// 删除文件
        /// </summary>
        /// <param name="KeyValue">文件主键</param>
        /// <returns></returns>
        public ActionResult DeleteFile(string KeyValue)
        {
            try
            {
                FileModule_file entity = FileModule_fileBll.Repository().FindEntity(KeyValue);
                FileModule_fileBll.Repository().Delete(KeyValue);
                string FilePath = this.Server.MapPath(entity.FilePath);
                if (System.IO.File.Exists(FilePath))
                    System.IO.File.Delete(FilePath);
                return Content(new JsonMessage { Success = true, Code = "1", Message = "删除成功。" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        #endregion

        #region 文件上传、下载
        /// <summary>
        /// 提交上传
        /// </summary>
        /// <param name="FolderId">文件夹主键</param>
        /// <param name="Filedata">附件对象</param>
        /// <param name="ptid">所属项目主键</param>
        /// <param name="version">文件版本号</param>
        /// <returns></returns>
        public ActionResult SubmitUploadify(string FolderId, string ptid, string version, HttpPostedFileBase Filedata)
        {
            try
            {
                //Thread.Sleep(1000);////延迟500毫秒
                FileModule_file entity = new FileModule_file();
                string IsOk = "";
                //没有文件上传，直接返回
                if (Filedata == null || string.IsNullOrEmpty(Filedata.FileName) || Filedata.ContentLength == 0)
                {
                    return HttpNotFound();
                }

                //获取文件完整文件名(包含绝对路径)
                //文件存放路径格式：/Resource/Document/FileDisk/{所属项目主键}/{主文档主键}/{版本号}.{后缀名}
                //例如：/Resource/Document/FileDisk/132a65sdas66546dgfsgadgdfag/43CA215D947F8C1F1DDFCED383C4D706/1.jpg
                string fileGuid = CommonHelper.GetGuid;//主文档id
                string ver = version.Substring(0, version.Length - 2);//去掉 .0
                long filesize = Filedata.ContentLength;
                string FileEextension = Path.GetExtension(Filedata.FileName);
                string uploadDate = DateTime.Now.ToString("yyyyMMdd");
                string LoginUserKey = Request.Form["LoginUserKey"];
                IManageUser user = JsonConvert.DeserializeObject<IManageUser>(DESEncrypt.Decrypt(LoginUserKey));
                //string departmentIdCookie = HttpUtility.UrlDecode(Request.Form["DepartmentSelectId"]);
                //string departmentId = departmentIdCookie.Substring(0, departmentIdCookie.LastIndexOf(',')).ToString();
                //string SelectedId = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedId"));
                //string SelectedType = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedType"));
                //string SelectedUserId = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedUserId"));
                string UserId = user.UserId;
                string UserName = user.UserName;
                //string virtualPath = string.Format("~/Resource/Document/FileDisk/{0}/{1}/{2}{3}", UserId, uploadDate, fileGuid, FileEextension);
                string virtualPath = string.Format("~/Resource/Document/FileDisk/{0}/{1}/{2}{3}", ptid, fileGuid, ver, FileEextension);
                string fullFileName = this.Server.MapPath(virtualPath);
                //创建文件夹，保存文件
                string path = Path.GetDirectoryName(fullFileName);
                Directory.CreateDirectory(path);
                if (!System.IO.File.Exists(fullFileName))
                {
                    Filedata.SaveAs(fullFileName);
                    try
                    {
                        //文件信息写入数据库
                        //entity.Create();
                        entity.ptid = ptid;
                        entity.CreateDate = DateTime.Now;
                        entity.FileId = fileGuid;
                        entity.FolderId = FolderId;
                        entity.Version = ver;
                        entity.FileName = Filedata.FileName;
                        entity.FilePath = virtualPath;
                        entity.FileSize = filesize.ToString();
                        entity.FileExtensions = FileEextension;
                        string _FileType = "";
                        string _Icon = "";
                        this.DocumentType(FileEextension, ref _FileType, ref _Icon);
                        entity.Icon = _Icon;
                        entity.FileType = _FileType;
                        entity.CreateUserId = user.UserId;
                        entity.CreateUserName = user.UserName;
                        entity.CurrentMark = 1;
                        IsOk = DataFactory.Database().Insert<FileModule_file>(entity).ToString();
                    }
                    catch (Exception ex)
                    {
                        IsOk = ex.Message;
                        //System.IO.File.Delete(virtualPath);
                    }
                }
                var JsonData = new
                {
                    Status = IsOk,
                    File = entity,
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                return Content(ex.Message);
            }
        }



        /// <summary>
        /// 重新上传文件,覆盖原文件
        /// </summary>
        /// <param name="id">文件主键</param>
        /// <returns></returns>
        public ActionResult ReUploadFile(string id, HttpPostedFileBase Filedata)
        {
            try
            {
                //没有文件上传，直接返回
                if (Filedata == null || string.IsNullOrEmpty(Filedata.FileName) || Filedata.ContentLength == 0)
                {
                    return HttpNotFound();
                }
                string IsOk = "";
                IDatabase database = DataFactory.Database();
                DbTransaction isOpenTrans = database.BeginTrans();
                StringBuilder strSql = new StringBuilder();

                //先删除了下面更新不成功如何回滚？ 如果上传的是不同后缀名的文件，则无法用覆盖的方法。
                FileModule_file entity = FileModule_fileBll.Repository().FindEntity(id);
                string FilePath = this.Server.MapPath(entity.FilePath);
                if (System.IO.File.Exists(FilePath))
                    System.IO.File.Delete(FilePath);

                //Thread.Sleep(1000);

                long filesize = Filedata.ContentLength;
                string FileEextension = Path.GetExtension(Filedata.FileName);
                string LoginUserKey = Request.Form["LoginUserKey"];
                IManageUser user = JsonConvert.DeserializeObject<IManageUser>(DESEncrypt.Decrypt(LoginUserKey));
                string UserId = user.UserId;
                string UserName = user.UserName;
                string virtualPath = string.Format("~/Resource/Document/FileDisk/{0}/{1}/{2}{3}", entity.ptid, entity.FileId, entity.Version, FileEextension);
                string fullFileName = this.Server.MapPath(virtualPath);
                //创建文件夹，保存文件
                string path = Path.GetDirectoryName(fullFileName);
                Directory.CreateDirectory(path);
                if (!System.IO.File.Exists(fullFileName))
                {
                    Filedata.SaveAs(fullFileName);
                    try
                    {
                        //文件信息更新数据库
                        entity.FileName = Filedata.FileName;
                        entity.FilePath = virtualPath;
                        entity.FileSize = filesize.ToString();
                        entity.FileExtensions = FileEextension;
                        string _FileType = "";
                        string _Icon = "";
                        this.DocumentType(FileEextension, ref _FileType, ref _Icon);
                        entity.Icon = _Icon;
                        entity.FileType = _FileType;
                        //entity.CreateDate = DateTime.Now;
                        //entity.CreateUserId = user.UserId;
                        //entity.CreateUserName = user.UserName;

                        entity.ApproveDate = null;
                        entity.ApproveUserId = "";
                        entity.ApproveUserName = "";

                        strSql.Append(@"update FileModule_file set FileName='" + entity.FileName + "', FilePath='" + entity.FilePath + "', FileSize='" + entity.FileSize + "', FileExtensions='" + entity.FileExtensions + "', Icon='" + entity.Icon + "', FileType='" + entity.FileType + "', ApproveDate=NULL, ApproveUserId='" + entity.ApproveUserId + "', ApproveUserName='" + entity.ApproveUserName + "', Status=0 where id='" + id + "';");//Status=0  重新上传文件就把文档（从审批未通过状态）设置为未审批状态
                        database.ExecuteBySql(strSql, isOpenTrans);
                        IsOk = "1";
                        database.Commit();
                    }
                    catch (Exception ex)
                    {
                        database.Rollback();
                        IsOk = ex.Message;
                        //System.IO.File.Delete(virtualPath);
                    }
                }
                var JsonData = new
                {
                    Status = IsOk,
                    File = entity,
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                return Content(ex.Message);
            }
        }
        /// <summary>
        /// 文件版本变更
        /// </summary>
        /// <param name="id">文件主键</param>
        /// <param name="version">文件版本号</param>
        /// <returns></returns>
        public ActionResult VerUploadFile(string id, string version, HttpPostedFileBase Filedata)
        {
            try
            {
                //没有文件上传，直接返回
                if (Filedata == null || string.IsNullOrEmpty(Filedata.FileName) || Filedata.ContentLength == 0)
                {
                    return HttpNotFound();
                }
                string IsOk = "";
                FileModule_file oldentity = FileModule_fileBll.Repository().FindEntity(id);
                FileModule_file entity = new FileModule_file();

                //Thread.Sleep(1000);

                string ver = version.Substring(0, version.Length - 2);//去掉 .0
                long filesize = Filedata.ContentLength;
                string FileEextension = Path.GetExtension(Filedata.FileName);
                string LoginUserKey = Request.Form["LoginUserKey"];
                IManageUser user = JsonConvert.DeserializeObject<IManageUser>(DESEncrypt.Decrypt(LoginUserKey));
                string UserId = user.UserId;
                string UserName = user.UserName;
                string virtualPath = string.Format("~/Resource/Document/FileDisk/{0}/{1}/{2}{3}", oldentity.ptid, oldentity.FileId, ver, FileEextension);
                string fullFileName = this.Server.MapPath(virtualPath);
                //创建文件夹，保存文件
                string path = Path.GetDirectoryName(fullFileName);
                Directory.CreateDirectory(path);
                if (!System.IO.File.Exists(fullFileName))
                {
                    Filedata.SaveAs(fullFileName);
                    try
                    {
                        //文件信息写入数据库
                        //entity.Create();
                        entity.Name = oldentity.Name;
                        entity.ptid = oldentity.ptid;

                        entity.FileId = oldentity.FileId;
                        entity.FolderId = oldentity.FolderId;
                        entity.Version = ver;
                        entity.FileName = Filedata.FileName;
                        entity.FilePath = virtualPath;
                        entity.FileSize = filesize.ToString();
                        entity.FileExtensions = FileEextension;
                        string _FileType = "";
                        string _Icon = "";
                        this.DocumentType(FileEextension, ref _FileType, ref _Icon);
                        entity.Icon = _Icon;
                        entity.FileType = _FileType;
                        entity.CreateDate = DateTime.Now;
                        entity.CreateUserId = user.UserId;
                        entity.CreateUserName = user.UserName;
                        //entity.CreateDate = oldentity.CreateDate;
                        //entity.CreateUserId = oldentity.CreateUserId;
                        //entity.CreateUserName = oldentity.CreateUserName;
                        IsOk = DataFactory.Database().Insert<FileModule_file>(entity).ToString();
                    }
                    catch (Exception ex)
                    {
                        IsOk = ex.Message;
                        //System.IO.File.Delete(virtualPath);
                    }
                }
                var JsonData = new
                {
                    Status = IsOk,
                    File = entity,
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                return Content(ex.Message);
            }
        }
        /// <summary>
        /// 表单赋值
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public ActionResult SetFileForm(string KeyValue)
        {
            //FileModule_file entity = filefactory.Repository().FindEntity(KeyValue);
            FileModule_file entity = FileModule_fileBll.Repository().FindEntity(KeyValue);
            string strJson = entity.ToJson();

            //PM_ProjecInfo pjentity = pjfactory.Repository().FindEntity(entity.ptid);
            //strJson = strJson.Insert(1, "\"pj\": " + pjentity.ToJson() + ",");

            return Content(strJson);
        }

        /// <summary>
        /// 文件提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public virtual ActionResult FileSubmitForm(FileModule_file entity, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            StringBuilder strSql = new StringBuilder();
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                //FileModule_file Oldentity = null;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    //Oldentity = folderfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    //entity.Modify(KeyValue);
                    //IsOk = database.Update(entity, isOpenTrans);

                    //string ver = entity.Version.Substring(0, entity.Version.Length - 2);//去掉 .0
                    //strSql.Append(@"update FileModule_file set VersionMark='" + entity.VersionMark + "' where FileId='" + entity.FileId + "' and Version='" + ver + "';");
                    strSql.Append(@"update FileModule_file set VersionMark='" + entity.VersionMark + "' where id='" + KeyValue + "'");
                    strSql.Append(@"update FileModule_file set Name='" + entity.Name + "', groups='" + entity.groups + "',task1='" + entity.task1 + "',task2='" + entity.task2 + "',opit='" + entity.opit + "',ip='" + entity.ip + "',abstracts='" + entity.abstracts + "',filetime='" + entity.FileTime + "' where FileId='" + entity.FileId + "';");//文件所有版本都修改主文档名
                    database.ExecuteBySql(strSql, isOpenTrans);
                    IsOk = 1;
                }
                else
                {
                    //entity.Create();
                    //IsOk = database.Insert(entity, isOpenTrans);//标识列自增，无法插入

                    strSql.Append(@"update FileModule_file set Name='" + entity.Name + "', VersionMark='" + entity.VersionMark + "', groups='" + entity.groups + "',task1='" + entity.task1 + "',opit='" + entity.opit + "',task2='" + entity.task2 + "',ip='" + entity.ip + "',abstracts='" + entity.abstracts + "',Status=0" + ",filetime='" + entity.FileTime + "' where FileId='" + entity.FileId + "';");
                    database.ExecuteBySql(strSql, isOpenTrans);
                    IsOk = 1;
                }

                database.Commit();
                //this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);

                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                //this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        /// <summary>
        /// 版本变更
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public virtual ActionResult Version()
        {
            return View();
        }


        /// <summary>
        /// 历史版本
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public virtual ActionResult History()
        {
            return View();
        }
        /// <summary>
        /// 版本变更提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public virtual ActionResult VerFileSubmitForm(FileModule_file entity, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();

            StringBuilder strSql = new StringBuilder();
            try
            {
                int IsOk = 0;
                string Message = "版本变更成功。";
                FileModule_file file = DataFactory.Database().FindEntityByWhere<FileModule_file>(" and id='" + KeyValue + "'");
                strSql.Append(@"update FileModule_file set CurrentMark=0 where id='" + KeyValue + "'");
                strSql.Append(@"update FileModule_file set CurrentMark=1,VersionMark='" + entity.VersionMark + "', Status=0" + " where FileId='" + entity.FileId + "' and Version='" + entity.Version + "';");
                string sql = string.Format(@" select top 1 ID from FileModule_file where FileId=( select FileId from FileModule_file where ID='{0}') order by CreateDate desc ", KeyValue);
                DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());

                string ssql = string.Format(@" update FileModule_file set icon='{0}',abstracts='{1}',groups='{2}',task1='{3}',task2='{4}',ip='{5}',VersionMark='" + entity.VersionMark + "' where ID='{6}'", file.Icon, file.abstracts, file.groups, file.task1, file.task2, file.ip, dt.Rows[0]["id"].ToString());
                DataFactory.Database().FindTableBySql(ssql);

                database.ExecuteBySql(strSql, isOpenTrans);
                IsOk = 1;

                database.Commit();
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        /// <summary>
        /// 文件下载
        /// </summary>
        /// <param name="KeyValue">主键</param>
        /// <returns></returns>
        public void Download(string KeyValue)
        {
            FileModule_file entity = FileModule_fileBll.Repository().FindEntity(KeyValue);
            string filename = Server.UrlDecode(entity.FileName);//返回客户端文件名称
            string filepath = Server.UrlDecode(entity.FilePath);//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }
        /// <summary>
        /// 获取文件类型、文件图标
        /// </summary>
        /// <param name="Eextension">后缀名</param>
        /// <param name="FileType">要返回文件类型</param>
        /// <param name="Icon">要返回文件图标</param>
        public void DocumentType(string Eextension, ref string FileType, ref string Icon)
        {
            string _FileType = "";
            string _Icon = "";
            switch (Eextension)
            {
                case ".docx":
                    _FileType = "word文件";
                    _Icon = "doc";
                    break;
                case ".doc":
                    _FileType = "word文件";
                    _Icon = "doc";
                    break;
                case ".xlsx":
                    _FileType = "excel文件";
                    _Icon = "xls";
                    break;
                case ".xls":
                    _FileType = "excel文件";
                    _Icon = "xls";
                    break;
                case ".pptx":
                    _FileType = "ppt文件";
                    _Icon = "ppt";
                    break;
                case ".ppt":
                    _FileType = "ppt文件";
                    _Icon = "ppt";
                    break;
                case ".txt":
                    _FileType = "记事本文件";
                    _Icon = "txt";
                    break;
                case ".pdf":
                    _FileType = "pdf文件";
                    _Icon = "pdf";
                    break;
                case ".zip":
                    _FileType = "压缩文件";
                    _Icon = "zip";
                    break;
                case ".rar":
                    _FileType = "压缩文件";
                    _Icon = "rar";
                    break;
                case ".png":
                    _FileType = "png图片";
                    _Icon = "png";
                    break;
                case ".gif":
                    _FileType = "gif图片";
                    _Icon = "gif";
                    break;
                case ".jpg":
                    _FileType = "jpg图片";
                    _Icon = "jpeg";
                    break;
                case ".JPG":
                    _FileType = "jpg图片";
                    _Icon = "jpeg";
                    break;
                case ".mp3":
                    _FileType = "mp3文件";
                    _Icon = "mp3";
                    break;
                case ".html":
                    _FileType = "html文件";
                    _Icon = "html";
                    break;
                case ".css":
                    _FileType = "css文件";
                    _Icon = "css";
                    break;
                case ".mpeg":
                    _FileType = "mpeg文件";
                    _Icon = "mpeg";
                    break;
                case ".pds":
                    _FileType = "pds文件";
                    _Icon = "pds";
                    break;
                case ".ttf":
                    _FileType = "ttf文件";
                    _Icon = "ttf";
                    break;
                case ".swf":
                    _FileType = "swf文件";
                    _Icon = "swf";
                    break;
                //CAD格式
                case ".dwg":
                    _FileType = "dwg文件";
                    _Icon = "new";
                    break;
                case ".dxf":
                    _FileType = "dxf文件";
                    _Icon = "new";
                    break;
                case ".lsp":
                    _FileType = "lsp文件";
                    _Icon = "new";
                    break;
                case ".hpgl":
                    _FileType = "hpgl文件";
                    _Icon = "new";
                    break;
                case ".plt":
                    _FileType = "plt文件";
                    _Icon = "new";
                    break;
                //矢量格式
                case ".cgm":
                    _FileType = "cgm文件";
                    _Icon = "new";
                    break;
                case ".emf":
                    _FileType = "emf文件";
                    _Icon = "new";
                    break;
                //3D格式
                case ".step":
                    _FileType = "step文件";
                    _Icon = "new";
                    break;
                case ".stp":
                    _FileType = "stp文件";
                    _Icon = "new";
                    break;
                case ".iges":
                    _FileType = "iges文件";
                    _Icon = "new";
                    break;
                //case ".igs":  //无法打开？
                //_FileType = "igs文件";
                //_Icon = "new";
                //break;
                case ".brep":
                    _FileType = "brep文件";
                    _Icon = "new";
                    break;
                case ".sat":
                    _FileType = "sat文件";
                    _Icon = "new";
                    break;
                //其他格式
                default:
                    _FileType = "其他文件";
                    _Icon = "new";
                    //return "else.png";
                    break;
            }
            FileType = _FileType;
            Icon = _Icon;
        }
        #endregion

        #region 文件审批
        /// <summary>
        /// 文件审批
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public virtual ActionResult Examine()
        {
            return View();
        }
        /// <summary>
        /// 文件审批
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public virtual ActionResult Approve()
        {
            return View();
        }

        /// <summary>
        /// 提交审批人员
        /// </summary>
        /// <returns></returns>
        public virtual ActionResult SubmitExamine(string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            Sys_SMSBll sys_SMSBll = new Sys_SMSBll();
            string userid = Request.Form["userid"];
            StringBuilder strSql = new StringBuilder();
            try
            {
                int IsOk = 0;
                string Message = "提交审批成功";
                strSql.Append(@"update FileModule_file set Status=2 where id='" + KeyValue + "'");
                database.ExecuteBySql(strSql, isOpenTrans);
                database.Commit();
                IsOk = 1;

                FileModule_file entity = FileModule_fileBll.Repository().FindEntity(KeyValue);
                string tid = DateTime.Now.ToString();//Sys_SMS表中EmailDoc字段，防止同文件id重复
                //int successCount = sys_SMSBll.InsertSysMessage(ManageProvider.Provider.Current().UserId, userid, "通知", "<a href=\"javascript:LookExamine('http://" + Request.UrlReferrer.Authority + "/PM/FileModule/Approve?KeyValue=" + KeyValue + "&tid=" + tid + "');\" >【图档管理： " + entity.Name + " 】 新增审批【 版本： " + entity.Version + ".0 】</a>", "Self");
                Base_User userentity = base_userbll.Repository().FindEntity(userid);
                //int successCount = sys_SMSBll.InsertSysMessage(ManageProvider.Provider.Current().Account, userentity.Account, "通知", "<a href=\"javascript:LookExamine('/PM/FileModule/Approve?KeyValue=" + KeyValue + "&fileextensions=" + entity.FileExtensions + "&tid=" + tid + "');\" >【图档管理： " + entity.Name + " 】 新增审批【 版本： " + entity.Version + ".0 】</a>", "Self");
                int successCount = sys_SMSBll.InsertSysMessage(ManageProvider.Provider.Current().Account, userentity.Account, "通知", "<a href=\"javascript:LookExamine('/PM/FileModule/Approve?KeyValue=" + KeyValue + "&fileextensions=" + entity.FileExtensions + "&tid=" + tid + "');\" >新增审批</br>图档管理：" + entity.Name + "</br>版本：" + entity.Version + ".0</a>", "Self");

                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        /// <summary>
        /// 提交审批结果
        /// </summary>
        /// <returns></returns>
        public virtual ActionResult SubmitApprove(string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            Sys_SMSBll sys_SMSBll = new Sys_SMSBll();
            string spjg = Request.Form["spjg"];
            StringBuilder strSql = new StringBuilder();
            try
            {
                int IsOk = 0;
                string Message = "审批成功";

                if (spjg == "1")//审批通过
                {
                    strSql.Append(@"update FileModule_file set Status=1,ApproveDate='" + DateTime.Now + "',ApproveUserId='" + ManageProvider.Provider.Current().UserId + "',ApproveUserName='" + ManageProvider.Provider.Current().UserName + "' where id='" + KeyValue + "'");
                }
                else if (spjg == "3")//审批未通过
                {
                    strSql.Append(@"update FileModule_file set Status=3,ApproveDate='" + DateTime.Now + "',ApproveUserId='" + ManageProvider.Provider.Current().UserId + "',ApproveUserName='" + ManageProvider.Provider.Current().UserName + "' where id='" + KeyValue + "'");
                }
                string emailDoc = "/PM/FileModule/Approve?KeyValue=" + KeyValue;
                strSql.Append(@"update Sys_SMS set ISREAD=1 WHERE EmailDoc like '%" + emailDoc + "%'");
                database.ExecuteBySql(strSql, isOpenTrans);
                database.Commit();
                IsOk = 1;

                FileModule_file entity = FileModule_fileBll.Repository().FindEntity(KeyValue);
                Base_User userentity = base_userbll.Repository().FindEntity(entity.CreateUserId);
                if (spjg == "1")//审批通过
                {
                    int successCount = sys_SMSBll.InsertSysMessage(ManageProvider.Provider.Current().Account, userentity.Account, "<p class='color_blue'>通知：审批通过</p>", "【图档管理： " + entity.Name + " 】【 文件版本： " + entity.Version + ".0 】", "Self");
                }
                else if (spjg == "3")//审批未通过
                {
                    int successCount = sys_SMSBll.InsertSysMessage(ManageProvider.Provider.Current().Account, userentity.Account, "<p class='color_red'>通知：审批未通过</p>", "【图档管理： " + entity.Name + " 】【 文件版本： " + entity.Version + ".0 】", "Self");
                }

                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        #endregion

        #region 文件共享
        /// <summary>
        /// 文件共享
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public virtual ActionResult Share()
        {
            return View();
        }


        /// <summary>
        /// 提交共享人员
        /// </summary>
        /// <returns></returns>
        public virtual ActionResult SubmitShare(string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();

            string[] userid = Request.Form["userid"].Substring(0).Split('*');
            StringBuilder strSql = new StringBuilder();
            try
            {
                int IsOk = 0;
                string Message = "共享成功";

                strSql.Append(@"delete from FileModule_filePermission where FileId='" + KeyValue + "'");
                for (int i = 0; i < userid.Length; i++)
                {
                    string fpid = CommonHelper.GetGuid;
                    string category = "5";
                    strSql.Append(@"insert into FileModule_filePermission (FilePermissionId,Category,ObjectId,FileId,CreateDate,CreateUserId,CreateUserName)
                                 values('" + fpid + "','"
                                           + category + "','"
                                           + userid[i] + "','"
                                           + KeyValue + "','"
                                           + DateTime.Now.ToString() + "','"
                                           + ManageProvider.Provider.Current().UserId + "','"
                                           + ManageProvider.Provider.Current().UserName + "')");
                }

                database.ExecuteBySql(strSql, isOpenTrans);
                database.Commit();
                IsOk = 1;
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        #endregion

        #region 权限控制
        /// <summary>
        /// 文件（编辑，删除，版本变更，审批，共享）权限
        /// </summary>
        /// <param name="KeyValue">文件主键</param>
        /// <returns></returns>
        public ActionResult FileSuperAuthorize(string KeyValue)
        {
            if (ManageProvider.Provider.Current().IsSystem)
                return Content(new JsonMessage { Code = "true", Message = "" }.ToString());

            try
            {
                StringBuilder strSql = new StringBuilder();
                List<DbParameter> parameter = new List<DbParameter>();
                DataTable ListData = new DataTable();
                strSql.Append(@"SELECT * FROM FileModule_file WHERE id = @id AND CreateUserId = @UserId");
                parameter.Add(DbFactory.CreateDbParameter("@id", KeyValue));
                parameter.Add(DbFactory.CreateDbParameter("@UserId", ManageProvider.Provider.Current().UserId));
                ListData = DataFactory.Database().FindTableBySql(strSql.ToString(), parameter.ToArray());
                if (ListData.Rows.Count != 0)
                {
                    return Content(new JsonMessage { Code = "true", Message = "" }.ToString());
                }
                return Content(new JsonMessage { Code = "false", Message = "很抱歉！您的权限不足，访问被拒绝！" }.ToString());
            }
            catch (Exception)
            {
                return Content(new JsonMessage { Code = "false", Message = "数据库访问出错" }.ToString());
            }
        }
        /// <summary>
        /// 文件（查看，下载，历史版本）权限
        /// </summary>
        /// <param name="KeyValue">文件主键</param>
        /// <returns></returns>
        public ActionResult FileCommonAuthorize(string KeyValue)
        {
            if (ManageProvider.Provider.Current().IsSystem)
                return Content(new JsonMessage { Code = "true", Message = "" }.ToString());

            try
            {
                StringBuilder strSql = new StringBuilder();
                List<DbParameter> parameter = new List<DbParameter>();
                DataTable ListData = new DataTable();
                strSql.Append(@"SELECT * FROM FileModule_file WHERE id = @id AND (CreateUserId = @UserId or ApproveUserId=@UserId)");
                parameter.Add(DbFactory.CreateDbParameter("@id", KeyValue));
                parameter.Add(DbFactory.CreateDbParameter("@UserId", ManageProvider.Provider.Current().UserId));
                ListData = DataFactory.Database().FindTableBySql(strSql.ToString(), parameter.ToArray());
                if (ListData.Rows.Count != 0)
                {
                    return Content(new JsonMessage { Code = "true", Message = "" }.ToString());
                }
                else
                {
                    FileModule_file entity = FileModule_fileBll.Repository().FindEntity(KeyValue);
                    strSql = new StringBuilder();
                    parameter = new List<DbParameter>();
                    ListData = new DataTable();
                    strSql.Append(@"SELECT * FROM FileModule_filePermission WHERE FileId = @FileId AND ObjectId = @ObjectId");
                    parameter.Add(DbFactory.CreateDbParameter("@FileId", entity.FileId));
                    parameter.Add(DbFactory.CreateDbParameter("@ObjectId", ManageProvider.Provider.Current().UserId));
                    ListData = DataFactory.Database().FindTableBySql(strSql.ToString(), parameter.ToArray());
                    if (ListData.Rows.Count != 0)
                    {
                        return Content(new JsonMessage { Code = "true", Message = "" }.ToString());
                    }
                }
                return Content(new JsonMessage { Code = "false", Message = "很抱歉！您的权限不足，访问被拒绝！" }.ToString());
            }
            catch (Exception)
            {
                return Content(new JsonMessage { Code = "false", Message = "数据库访问出错" }.ToString());
            }
        }
        /// <summary>
        /// 文件夹（编辑，删除）权限
        /// </summary>
        /// <param name="KeyValue">文件夹主键</param>
        /// <returns></returns>
        public ActionResult FolderSuperAuthorize(string KeyValue)
        {
            if (ManageProvider.Provider.Current().IsSystem)
                return Content(new JsonMessage { Code = "true", Message = "" }.ToString());

            try
            {
                StringBuilder strSql = new StringBuilder();
                List<DbParameter> parameter = new List<DbParameter>();
                DataTable ListData = new DataTable();
                strSql.Append(@"SELECT * FROM FileModule_folderTo WHERE FolderId = @FolderId AND CreateUserId = @UserId");
                parameter.Add(DbFactory.CreateDbParameter("@FolderId", KeyValue));
                parameter.Add(DbFactory.CreateDbParameter("@UserId", ManageProvider.Provider.Current().UserId));
                ListData = DataFactory.Database().FindTableBySql(strSql.ToString(), parameter.ToArray());
                if (ListData.Rows.Count != 0)
                {
                    return Content(new JsonMessage { Code = "true", Message = "" }.ToString());
                }
                return Content(new JsonMessage { Code = "false", Message = "很抱歉！您的权限不足，访问被拒绝！" }.ToString());
            }
            catch (Exception)
            {
                return Content(new JsonMessage { Code = "false", Message = "数据库访问出错" }.ToString());
            }
        }
        #endregion

        #region 各种格式文件
        /// <summary>
        /// PDF文件查看
        /// </summary>
        /// <returns></returns>
        public ActionResult PDFViewer()
        {
            return View();
        }
        /// <summary>
        /// 图片文件查看
        /// </summary>
        /// <returns></returns>
        public ActionResult IMGViewer()
        {
            return View();
        }
        /// <summary>
        /// 移动端文件浏览
        /// </summary>
        /// <returns></returns>
        public ActionResult MobileView()
        {
            return View();
        }
        public ActionResult Videointerface()
        {
            return View();
        }
        /// <summary>
        /// SWF文件查看
        /// </summary>
        /// <returns></returns>
        //public ActionResult SWFViewer()
        //{
        //    return View();
        //}

        /// <summary>
        /// PDF转化为SWF
        /// </summary>
        /// <param name="KeyValue">文件主键</param>
        /// <returns></returns>
        public ActionResult ConvertFile(string KeyValue)
        {
            try
            {
                FileModule_file entity = FileModule_fileBll.Repository().FindEntity(KeyValue);
                string IsOk = "";

                string filename = entity.FileName;
                string fileextension = entity.FileExtensions;
                string swfToolPath = this.Server.MapPath("~/Content/Scripts/FlexPaper/pdf2swf.exe");//转换工具文件地址
                string uploadPath = this.Server.MapPath("~/Resource/PDF/");//上传文件地址
                //string uploadPDFName = filename;
                string uploadWSFName = filename;
                //string uploadPDFPath = uploadPath + uploadPDFName.Replace(".pdf", ".pdf");
                string uploadPDFPath = this.Server.MapPath(entity.FilePath);
                //string uploadWSFPath = uploadPath + uploadWSFName.Replace(".pdf", ".swf");
                string uploadWSFPath = uploadPath + uploadWSFName.Replace(fileextension, ".swf");
                //创建文件夹，保存文件
                Directory.CreateDirectory(uploadPath);
                try
                {
                    bool iss = false;
                    if (fileextension == ".pdf")
                    {
                        //Filedata.SaveAs(uploadPDFPath);
                        /*-t: 源文件路径，即待转换的pdf文件路径。
                        * -s: 设置参数,这里我们设置为 flashversion=9 ，即可以转换为9 的版本
                        * -o: 输出文件的路径
                        * */
                        //文件路径包含到""内防止要转换的过程中，文件夹名字带有空格，导致失败
                        string cmdStr = "  -t  \"" + uploadPDFPath + "\" -s flashversion=9 -o \"" + uploadWSFPath + "\"";
                        iss = PdfToSwf(swfToolPath, cmdStr);//执行文件转换
                    }
                    else
                    {
                        iss = OfficeToSwf(uploadPDFPath, uploadWSFPath);//执行文件转换

                        //用以下转换方式必须先引用Interop.Print2Flash3.dll
                        //Print2Flash3.Server2 p2fServer = new Print2Flash3.Server2();
                        //p2fServer.ConvertFile(uploadPDFPath, uploadWSFPath, null, null, null);
                        //iss = true;
                    }
                    if (iss)
                    {
                        IsOk = "1";
                    }
                    else
                    {
                        IsOk = "执行文件转换错误。";
                    }
                }
                catch (Exception ex)
                {
                    IsOk = ex.Message;
                }
                var JsonData = new
                {
                    Status = IsOk,
                    FileInfo = entity,
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                return Content(ex.Message);
            }
        }
        /// <summary>
        /// 调用新进程,进行转换PDF到SWF文件 
        /// </summary>
        /// <param name="toolsPath"></param>
        /// <param name="cmdStr"></param>
        /// <returns></returns>
        public static bool PdfToSwf(string toolsPath, string cmdStr)
        {
            bool iss = false;//判断是否转换成功，默认失败
            try
            {
                using (Process p = new Process())
                {
                    ProcessStartInfo psi = new ProcessStartInfo(toolsPath, cmdStr);
                    p.StartInfo = psi;
                    p.StartInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden;
                    p.Start();
                    p.WaitForExit();
                    iss = true;//转换成功
                }
            }
            catch { }
            return iss;
        }
        /// <summary>
        /// 调用新进程,进行转换office文件到SWF文件 
        /// </summary>
        /// <param name="sourceFileName">输入.doc文件路径</param>
        /// <param name="outPutFileName">输出.swf文件路径</param>
        /// <returns></returns>
        public static bool OfficeToSwf(string sourceFileName, string outPutFileName)
        {
            bool iss = false;//判断是否转换成功，默认失败
            try
            {
                string flashPrinter = @"C:\Program Files (x86)\Print2Flash3\p2fServer.exe";//@ConfigurationManager.AppSettings["Print2Flash3path"].ToString()
                Process pc = new Process();
                pc.StartInfo.FileName = flashPrinter;
                pc.StartInfo.Arguments = sourceFileName + " " + outPutFileName;
                pc.StartInfo.CreateNoWindow = true;
                pc.StartInfo.UseShellExecute = false;
                pc.StartInfo.RedirectStandardInput = false;
                pc.StartInfo.RedirectStandardOutput = false;
                pc.StartInfo.RedirectStandardError = true;
                pc.StartInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden;
                pc.Start();
                while (!pc.HasExited)
                {
                    continue;
                }
                pc.WaitForExit();
                pc.Close();
                pc.Dispose();
                iss = true;//转换成功
            }
            catch { }
            return iss;
        }

        /// <summary>
        /// 培训记录开始
        /// </summary>
        /// <param name="KeyValue">课程Id</param>
        /// <param name="userId">学员Id</param>
        public void InsertPxjl(string KeyValue)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            string time = DateTime.Now.ToString();
            string id = CommonHelper.GetGuid;
            string UserName = ManageProvider.Provider.Current().UserName;
            string sqll = string.Format(@"select   top 1 times from FileModule_pxjl  where CreateUserName='" + UserName + "' and mainid='" + KeyValue + "' order by  starttime desc");
            DataTable dt = DataFactory.Database().FindTableBySql(sqll);
            if (dt.Rows.Count > 0)
            {
                int times = Convert.ToInt32(dt.Rows[0]["times"].ToString()) + 1;
                string sql = @"insert into FileModule_pxjl (id,mainid,userid,starttime,times,CreateDate,CreateUserId,CreateUserName,hs) values ('" + id + @"','" + KeyValue + @"','" + userId + @"','" + time + @"','" + times + @"','" + time + @"','" + userId + @"','" + UserName + @"','0')";
                StringBuilder sb = new StringBuilder();
                sb.Append(sql);
                int successCount = DataFactory.Database().ExecuteBySql(sb);
            }
            else
            {
                int times = 1;
                string sql = @"insert into FileModule_pxjl (id,mainid,userid,starttime,times,CreateDate,CreateUserId,CreateUserName,hs) values ('" + id + @"','" + KeyValue + @"','" + userId + @"','" + time + @"','" + times + @"','" + time + @"','" + userId + @"','" + UserName + @"','0')";
                StringBuilder sb = new StringBuilder();
                sb.Append(sql);
                int successCount = DataFactory.Database().ExecuteBySql(sb);

            }

        }
        /// <summary>
        /// 培训记录结束
        /// </summary>
        /// <param name="KeyValue">课程Id</param>
        /// <param name="userId">学员Id</param>
        public ActionResult UpdatePxjl(string KeyValue, string bid)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            string UserName = ManageProvider.Provider.Current().UserName;
            string time = DateTime.Now.ToString();
            string sql = @"
if exists (select * from FileModule_pxjl where userid='" + userId + @"' and mainid='" + KeyValue + @"')
    begin 
    update FileModule_pxjl set endtime='" + time + "',ModifyDate='" + time + "',ModifyUserId='" + userId + "' ,ModifyUserName='" + UserName + "' ,hs='1' where hs='0'and userid='" + userId + "' and mainid='" + KeyValue + @"'
    end";
            StringBuilder sb = new StringBuilder();
            sb.Append(sql);
            int successCount = DataFactory.Database().ExecuteBySql(sb);

            string str = string.Format(@"update FileModule_pxjhToo set B_state='1' ,B_endtime='{0}' where mainid='{1}' and B_qd='是'", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), bid);
            StringBuilder sbs = new StringBuilder();
            sbs.Append(str);
            DataFactory.Database().ExecuteBySql(sbs);
            return Content(new JsonMessage { Code = "true", Message = "" }.ToString());
        }
        /// <summary>
        /// Office转化为Html,cad格式转化为png,图片格式直接复制
        /// </summary>
        /// <param name="KeyValue">文件主键</param>
        /// <returns></returns>
        public ActionResult OfficeConvertToHtml(string KeyValue)
        {
            try
            {
                FileModule_file entity = FileModule_fileBll.Repository().FindEntity(KeyValue);
                string IsOk = "文件格式转化成功";
                string filename = entity.FileName;
                string fileextension = entity.FileExtensions;
                string filepath = this.Server.MapPath(entity.FilePath);//文件路径
                string uploadPath = this.Server.MapPath("~/Resource/DocumentCache/");//转化文件地址
                string uploadHtmlPath = uploadPath + filename.Replace(fileextension, ".html");//转化文件路径
                //创建文件夹，保存文件
                Directory.CreateDirectory(uploadPath);
                try
                {
                    if (fileextension == ".docx" || fileextension == ".doc" || fileextension == ".txt")
                    {
                        Aspose.Words.Document d = new Aspose.Words.Document(filepath);
                        d.Save(uploadHtmlPath, Aspose.Words.SaveFormat.Html);
                    }
                    else if (fileextension == ".xlsx" || fileextension == ".xls")
                    {
                        Aspose.Cells.Workbook w = new Aspose.Cells.Workbook(filepath);
                        w.Save(uploadHtmlPath, Aspose.Cells.SaveFormat.Html);
                    }
                    else if (fileextension == ".pptx" || fileextension == ".ppt")//ppt 97~2003 不支持 ？
                    {
                        Aspose.Slides.Presentation p = new Aspose.Slides.Presentation(filepath);
                        p.Save(uploadHtmlPath, Aspose.Slides.Export.SaveFormat.Html);
                    }
                    else if (fileextension == ".pdf")//转化效果不行，使用pdf.js转化
                    {
                        /*
                        Aspose.Pdf.Document p = new Aspose.Pdf.Document(filepath);

                        Aspose.Pdf.HtmlSaveOptions saveOptions = new Aspose.Pdf.HtmlSaveOptions();
                        saveOptions.FixedLayout = true;
                        saveOptions.SplitIntoPages = false;
                        saveOptions.RasterImagesSavingMode = Aspose.Pdf.HtmlSaveOptions.RasterImagesSavingModes.AsEmbeddedPartsOfPngPageBackground;

                        p.Save(uploadHtmlPath, saveOptions);
                        */

                        //pdf文件复制到DocumentCache文件夹，用pdf.js打开
                        uploadHtmlPath = uploadPath + filename;
                        System.IO.File.Copy(filepath, uploadHtmlPath, true);
                    }
                    else if (fileextension == ".dwg" || fileextension == ".dxf")
                    {
                        //new Aspose.CAD.License().SetLicense(License.LStream);
                        //new Aspose.CAD.License().SetLicense(new MemoryStream(Convert.FromBase64String(License.Key)));
                        LicenseHelper.ModifyInMemory.ActivateMemoryPatching();//破解Aspose.CAD，去除水印

                        Aspose.CAD.Image image = Aspose.CAD.Image.Load(filepath);
                        Aspose.CAD.ImageOptions.CadRasterizationOptions rasterizationOptions = new Aspose.CAD.ImageOptions.CadRasterizationOptions();
                        rasterizationOptions.PageWidth = 3200;
                        rasterizationOptions.PageHeight = 3200;
                        rasterizationOptions.CenterDrawing = true;
                        rasterizationOptions.BackgroundColor = Aspose.CAD.Color.Black;
                        rasterizationOptions.DrawType = Aspose.CAD.FileFormats.Cad.CadDrawTypeMode.UseObjectColor;//UseDrawColor 配合 DrawColor可更改颜色
                        //rasterizationOptions.DrawColor = Aspose.CAD.Color.Snow;
                        //rasterizationOptions.AutomaticLayoutsScaling = true;
                        //rasterizationOptions.ScaleMethod = Aspose.CAD.FileFormats.Cad.ScaleType.ShrinkToFit;

                        //Aspose.CAD.ImageOptions.PdfOptions pdfOptions = new Aspose.CAD.ImageOptions.PdfOptions();
                        Aspose.CAD.ImageOptionsBase options = new Aspose.CAD.ImageOptions.PngOptions();
                        //pdfOptions.VectorRasterizationOptions = rasterizationOptions;
                        options.VectorRasterizationOptions = rasterizationOptions;

                        uploadHtmlPath = uploadPath + filename.Replace(fileextension, ".png");//pdf
                        image.Save(uploadHtmlPath, options);//pdfOptions
                        image.Dispose();//释放文件占用
                    }
                    else if (fileextension == ".png" || fileextension == ".gif" || fileextension == ".jpg" || fileextension == ".JPG" || fileextension == ".jpeg" || fileextension == ".bmp" || fileextension == ".tiff")//图片复制后再打开，直接打开，文件使用中无法操作
                    {
                        //后续支持PSD等，图片格式都用Aspose.Imaging转化为png格式

                        uploadHtmlPath = uploadPath + filename;
                        System.IO.File.Copy(filepath, uploadHtmlPath, true);
                    }
                }
                catch (Exception ex)
                {
                    IsOk = ex.Message;
                }

                //插入培训记录
                //InsertPxjl(KeyValue);

                var JsonData = new
                {
                    Status = IsOk,
                    FileInfo = entity,
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                return Content(ex.Message);
            }
        }

        #endregion

        public ActionResult SelEmail(string KeyValue)
        {
            //第一级
            string sb = SeEamils(KeyValue, 1);
            return Content(new JsonMessage { Success = true, Code = "1", Message = "发送成功！" }.ToString());
        }

        public string SeEamils(string KeyValue, int num)
        {
            string sql = string.Format(@" select
* FROM    ( SELECT    a.id ,	--主键
                                                    a.FileId ,	--主文档主键
                                                    a.FolderId ,				--文件夹主键
                                                    a.Name AS fullname,         --主文档名称
                                                    a.Status ,				--审批状态
                                                    a.Version ,				--版本
                                                    a.VersionMark ,				--版本说明
                                                    a.CurrentMark ,				--当前版本
                                                    a.FILENAME ,				--文件名称
                                                    a.FileSize ,				--文件大小
                                                    a.FilePath,               --文件路径
                                                    a.FileExtensions,           --文件后缀名
                                                    a.FileType ,				--文件类型
                                                    a.Icon ,					--文件图标
                                                    a.CreateDate ,			--创建时间
                                                    a.CreateUserId,			--创建人Id
                                                    a.CreateUserName ,		--创建人
                                                    a.FileDetail ,		    --文件描述
                                                    a.ptid ,		    --所属项目主键
                                                    c.pname AS pname,
													abstracts,groups,task1,task2 		    --所属项目名称
                                          FROM      FileModule_file a
                                          LEFT JOIN PM_ProjecInfo c ON a.ptid = c.ptid
                                        ) T WHERE 1=1  AND CurrentMark = 1 and id='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            StringBuilder sb = new StringBuilder();

            string fileextensions = "";
            string filepath = "";
            string ccid = "";



            if (dt.Rows.Count > 0)
            {
                fileextensions = dt.Rows[0]["FileExtensions"].ToString();
                filepath = dt.Rows[0]["FilePath"].ToString();
                ccid = dt.Rows[0]["id"].ToString();
                string gridtableStyle = @"font-family: verdana,arial,sans-serif;
                          font-size:15px;
                          color:#333333;
                          border-width: 1px;
                          border-color: #666666;
                          border-collapse: collapse;";
                string thStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #97CBFF;";
                string tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";

                StringBuilder wxsb = new StringBuilder();
                sb.Append("<table  style=\"" + gridtableStyle + "\">");
                sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
                sb.Append("<th style='" + thStyle + "'>资料编号</th>");
                sb.Append("<th style='" + thStyle + "'>组别</th>");
                sb.Append("<th style='" + thStyle + "'>任务1</th>");
                sb.Append("<th style='" + thStyle + "'>任务2</th>");
                sb.Append("<th style='" + thStyle + "'>资料名称</th>");
                sb.Append("<th style='" + thStyle + "'>审批</th>");
                sb.Append("</tr>");
                sb.Append("<tr>");

                //if (cellvalue == "1")
                //{
                //    return "CW加工";
                //}
                //else if (cellvalue == "2")
                //{
                //    return "SWA加工";
                //}
                //else if (cellvalue == "3")
                //{
                //    return "ALL";
                //}
                //else if (cellvalue == "4")
                //{
                //    return "新人培训";
                //}
                //else {
                //    return "";
                //}
                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["abstracts"].ToString() + "</td>");

                string mmSQL = @"select s.FullName from Base_DataDictionary t
inner join Base_DataDictionaryDetail s on s.DataDictionaryId = t.DataDictionaryId
where t.FullName = '组别' and s.Code = '"+dt.Rows[0]["groups"].ToString() +"'";
                DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
                if (DataHelper.IsExistRows(mmDT))
                {
                    sb.Append("<td style='" + tdStyle + "'>"+mmDT.Rows[0]["FullName"] +"</td>");
                }
                else
                {
                    sb.Append("<td style='" + tdStyle + "'>--</td>");
                }
                //if (dt.Rows[0]["groups"].ToString() == "1")
                //{
                //    sb.Append("<td style='" + tdStyle + "'>CW加工</td>");
                //}
                //else if (dt.Rows[0]["groups"].ToString() == "2")
                //{
                //    sb.Append("<td style='" + tdStyle + "'>SWA加工</td>");
                //}
                //else if (dt.Rows[0]["groups"].ToString() == "3")
                //{
                //    sb.Append("<td style='" + tdStyle + "'>ALL</td>");
                //}
                //else if (dt.Rows[0]["groups"].ToString() == "4")
                //{
                //    sb.Append("<td style='" + tdStyle + "'>基础培训</td>");
                //}
                //else if (dt.Rows[0]["groups"].ToString() == "5")
                //{
                //    sb.Append("<td style='" + tdStyle + "'>风险控制</td>");
                //}
                //else if (dt.Rows[0]["groups"].ToString() == "6")
                //{
                //    sb.Append("<td style='" + tdStyle + "'>质量体系</td>");
                //}
                //else if (dt.Rows[0]["groups"].ToString() == "7")
                //{
                //    sb.Append("<td style='" + tdStyle + "'>仓储物流</td>");
                //}
                //else if (dt.Rows[0]["groups"].ToString() == "8")
                //{
                //    sb.Append("<td style='" + tdStyle + "'>整机装配</td>");
                //}
                //else
                //{
                //    sb.Append("<td style='" + tdStyle + "'>--</td>");
                //}
                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["task1"].ToString() + "</td>");
                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["task2"].ToString() + "</td>");
                sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["fullname"].ToString() + "</td>");
                sb.Append("<td style='" + tdStyle + "'><a href='http://localhost:8083/FileModule/FileModuleNew/SumbitEamil?KeyValue=" + KeyValue + "&num=" + num + "&fileextensions=" + fileextensions + "&filepath=" + filepath + "&ccid=" + ccid + "'>处理</a></td>");
                //sb.Append("<td style='" + tdStyle + "'><a href='http://localhost:80/FileModule/FileModuleNew/SumbitEamil?KeyValue=" + KeyValue + "&num=" + num + "&fileextensions=" + fileextensions + "&filepath=" + filepath + "&ccid=" + ccid + "'>处理</a></td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                HKeyvalue = KeyValue;
                PTanme = dt.Rows[0]["fullname"].ToString();
                Hret = "<a target='_blank' href='http://localhost:8083/FileModule/FileModuleNew/SumbitEamil?KeyValue=" + KeyValue + "&num=" + num + "&fileextensions=" + fileextensions + "&filepath=" + filepath + "&ccid=" + ccid + "'>处理</a>";
                if (num == 1)
                {
                    dbl.FlowDb(HKeyvalue, "46d7ff5a-4e82-4f53-b1d4-1445f8e8ecdb", "徐伟娟", PTanme, Hret);

                    //发给IP
                   HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Juana.Xu@herm-archer.com" }, null, new List<string> { "Kyle.Sun@herm-archer.com" }, null, "【TR】培训资料审核通知", "以下是培训资料审核信息，请处理！" + sb.ToString());

                   // HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "【TR】培训资料审核通知"+"-" + dt.Rows[0]["abstracts"].ToString(), "以下是培训资料审核信息，请处理！" + sb.ToString());
                   // HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "【TR】培训资料审核通知" + "-" + dt.Rows[0]["abstracts"].ToString(), "以下是培训资料审核信息，请处理！" + sb.ToString());

                    //发送给IP审核的邮件后 设置 IPTo = 1 表示IP审核中
                    string sqls = string.Format(@" update  FileModule_file set IPTo='1' where id='{0}'", KeyValue);
                    DataFactory.Database().FindTableBySql(sqls.ToString());
                }

            }
            return sb.ToString();
        }
        [StorageLogin]
        public ActionResult SumbitEamil()
        {
            string query = "select * from FileModule_file where ID = '" + Request["KeyValue"].ToString() + "'";
            DataTable dt = DataFactory.Database().FindTableBySql(query);
            string mmIP审核 = dt.Rows[0]["IPState"] != DBNull.Value ? dt.Rows[0]["IPState"].ToString() : null;
            string mmCEO审核 = dt.Rows[0]["CEOState"] != DBNull.Value ? dt.Rows[0]["CEOState"].ToString() : null;
            int mm审核级别 = Convert.ToInt32(Request["num"]);
            if (mm审核级别 == 1 && mmIP审核 == "同意")
            {
                ViewData["loadMessage"] = "该项已提交,请勿重复提交";
            }
            if (mm审核级别 == 2 && mmCEO审核 == "同意")
            {
                ViewData["loadMessage"] = "该项已提交,请勿重复提交";
            }
          
            return View();
        }

        public void SHowEamil(string id, string bz)
        {
            string sql = string.Format(@"		select *,(select top 1 Email from Base_User where  a.CreateUserName=RealName) Email from FileModule_file a where ID='{0}'", id);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            if (dt.Rows.Count > 0)
            {
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { dt.Rows[0]["Email"].ToString() }, null, new List<string> { "kyle.sun@herm-archer.com", "Kyle.Sun@herm-archer.com" }, null, "【TR】培训资料审核通知" + "-" + dt.Rows[0]["abstracts"].ToString(), "您申请的名称为：" + dt.Rows[0]["Name"].ToString() + "。没有通过审批!<br/>原因：" + dt.Rows[0][bz].ToString() + "");
            }

        }

        public void SHowEamilTo(string id)
        {
            string sql = string.Format(@"		select *,(select top 1 Email from Base_User where  a.CreateUserName=RealName) Email from FileModule_file a where ID='{0}'", id);
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            if (dt.Rows.Count > 0)
            {// + "-" + dt.Rows[0]["abstracts"].ToString()
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { dt.Rows[0]["Email"].ToString() }, null, new List<string> { "peter.tang@herm-archer.com", "Kyle.Sun@herm-archer.com" }, null, "【TR】培训资料审核完成", "您申请的名称为：" + dt.Rows[0]["Name"].ToString() + "。已通过CEO审批!<br/>请至协同办公查看！");
            }

        }
        public ActionResult UpdateZG(string KeyValue, string ZGbhyy, string Seatr, string num)
        {

            string query = "select * from FileModule_file where ID = '" + Request["KeyValue"].ToString() + "'";
            DataTable dt = DataFactory.Database().FindTableBySql(query);
            string mmIP审核 = dt.Rows[0]["IPState"] != DBNull.Value ? dt.Rows[0]["IPState"].ToString() : null;
            string mmCEO审核 = dt.Rows[0]["CEOState"] != DBNull.Value ? dt.Rows[0]["CEOState"].ToString() : null;

            switch (num)
            {
                //num = 1 表示IP审核
                case "1":
                    //Seatr值为1 表示同意 值为2表示 不同意
                    if (Seatr == "1")
                    {
                        if (mmIP审核 == "同意")
                        {
                            return Content(new JsonMessage { Success = true, Code = "1", Message = "该项已提交,请勿重复提交！" }.ToString());
                        }
                        string sb = SeEamils(KeyValue, 2);
                        //公共方法 事项代办
                        dbl.FlowDb(HKeyvalue, "3B2942F2-66B5-4634-95DC-A99056455011", "Peter.Tang", PTanme, Hret);

                        //客户端传送 值seatr为1表示"同意" ，设置IP审核状态为2表示IP审核通过，设置CEO审核状态为1表示CEO审核中
                        string update = "update FileModule_file set IPState = '同意', IPContext = '" + ZGbhyy + "', IPTo = '2', CEOTo = '1' where ID = '" + KeyValue + "'";
                        DataFactory.Database().FindTableBySql(update);
                        //发送至CEO
                        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Peter.Tang@herm-archer.com" }, null, null, null, "【TR】培训资料审核通知", "以下是待审核培训资料,请查阅后审核!<br/>请处理" + sb.ToString());
                   //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "kyle.sun@herm-archer.com" }, null, null, null, "【TR】培训资料审核通知"+"-" + dt.Rows[0]["abstracts"].ToString(), "以下是待审核培训资料,请查阅后审核!<br/>请处理" + sb.ToString());



                   
                    }
                    else
                    {
                        //如果IP审核意见为不同意，则不需要给CEO发送邮件直接设置IP审核意见为3表示审核不通过
                        string update = "update FileModule_file set IPState = '不同意', IPContext = '" + ZGbhyy + "', IPTo = '3' where ID = '" + KeyValue + "'";
                        DataFactory.Database().FindTableBySql(update);

                        //发送邮件反馈申请人
                        SHowEamil(KeyValue, "IPState");
                    }


                    string usql = string.Format(@"update  Base_FlowDB set e_czr='{0}',e_clzt='{1}' where mainid='{2}' and e_clrid='{3}'", "袁贤锋", "已处理", KeyValue, "46d7ff5a-4e82-4f53-b1d4-1445f8e8ecdb");
                    DataFactory.Database().FindTableBySql(usql.ToString());

                    break;

                //num = 2 表示CEO审核
                case "2":
                    //Seatr值为1 表示同意 值为2表示 不同意
                    if (Seatr == "1")
                    {
                        if (mmCEO审核 == "同意")
                        {
                            return Content(new JsonMessage { Success = true, Code = "1", Message = "该项已提交,请勿重复提交！" }.ToString());
                        }

                        string sb = SeEamils(KeyValue, 3);

                        //设置设置CEOTo = 2  表示审核通过
                        string update = "update FileModule_file set CEOState = '同意', CEOContext = '" + ZGbhyy + "', CEOTo = '2' where ID = '" + KeyValue + "'";
                        DataFactory.Database().FindTableBySql(update);

                        //发送CEO审核通过的邮件给申请人
                        SHowEamilTo(KeyValue);
                    }
                    else
                    {
                        //设置CEOTo = 3 表示CEO审核不通过
                        string update = "update FileModule_file set CEOState = '不同意', CEOContext = '" + ZGbhyy + "', CEOTo = '3' where ID = '" + KeyValue + "'";
                        DataFactory.Database().FindTableBySql(update);

                        //发送CEO审核不通过的邮件给申请人
                        SHowEamil(KeyValue, "CEOState");
                    }

                    string usql1 = string.Format(@"update  Base_FlowDB set e_czr='{0}',e_clzt='{1}' where mainid='{2}' and e_clrid='{3}'", "唐尧", "已处理", KeyValue, "3B2942F2-66B5-4634-95DC-A99056455011");
                    DataFactory.Database().FindTableBySql(usql1.ToString());

                    break;

            }
            return Content(new JsonMessage { Success = true, Code = "1", Message = "提交成功！" }.ToString());
        }
        public ActionResult BinDingItemsJsonTo(string Name)
        {
            string sql = string.Format(" select FullName from Base_DataDictionaryDetail where Remark='{0}' and DataDictionaryId='716adbe7-f765-4a30-bd65-655ff49e7fd7' or FullName='All' ", Name);
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(list.ToJson());
        }
        public ActionResult BinDingItemsJsonToo(string Name)
        {
            string sql = string.Format(" select FullName from Base_DataDictionaryDetail where Remark='{0}' and DataDictionaryId='1aeac6ab-3995-447e-93f2-aed14a247785' or FullName='All' ", Name);
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(list.ToJson());
        }
    }
}
