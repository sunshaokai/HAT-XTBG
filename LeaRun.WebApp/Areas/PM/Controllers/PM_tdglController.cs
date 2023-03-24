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
using Aspose.Cells;
using Aspose.Imaging;
using Aspose.Note;
using Aspose.Pdf;
using Aspose.Slides;
using Aspose.Words;
using Aspose.CAD;


namespace LeaRun.WebApp.Areas.PM.Controllers
{
    public class PM_tdglController : PublicController<PM_tdgl_file>
    {
        PM_tdgl_fileBll PM_tdgl_fileBll = new PM_tdgl_fileBll();
        PM_tdgl_filePermissionBll PM_tdgl_filePermissionBll = new PM_tdgl_filePermissionBll();
        public RepositoryFactory<PM_tdgl_folder> folderfactory = new RepositoryFactory<PM_tdgl_folder>();
        public RepositoryFactory<PM_ProjecInfo> pjfactory = new RepositoryFactory<PM_ProjecInfo>();
        //public RepositoryFactory<PM_tdgl_file> filefactory = new RepositoryFactory<PM_tdgl_file>();
        Base_UserBll base_userbll = new Base_UserBll();

        /*
        public static class License
        {
            public const string Key =
                "PExpY2Vuc2U+DQogIDxEYXRhPg0KICAgIDxMaWNlbnNlZFRvPkFzcG9zZSBTY290bGFuZCB" +
                "UZWFtPC9MaWNlbnNlZFRvPg0KICAgIDxFbWFpbFRvPmJpbGx5Lmx1bmRpZUBhc3Bvc2UuY2" +
                "9tPC9FbWFpbFRvPg0KICAgIDxMaWNlbnNlVHlwZT5EZXZlbG9wZXIgT0VNPC9MaWNlbnNlV" +
                "HlwZT4NCiAgICA8TGljZW5zZU5vdGU+TGltaXRlZCB0byAxIGRldmVsb3BlciwgdW5saW1p" +
                "dGVkIHBoeXNpY2FsIGxvY2F0aW9uczwvTGljZW5zZU5vdGU+DQogICAgPE9yZGVySUQ+MTQ" +
                "wNDA4MDUyMzI0PC9PcmRlcklEPg0KICAgIDxVc2VySUQ+OTQyMzY8L1VzZXJJRD4NCiAgIC" +
                "A8T0VNPlRoaXMgaXMgYSByZWRpc3RyaWJ1dGFibGUgbGljZW5zZTwvT0VNPg0KICAgIDxQc" +
                "m9kdWN0cz4NCiAgICAgIDxQcm9kdWN0PkFzcG9zZS5Ub3RhbCBmb3IgLk5FVDwvUHJvZHVj" +
                "dD4NCiAgICA8L1Byb2R1Y3RzPg0KICAgIDxFZGl0aW9uVHlwZT5FbnRlcnByaXNlPC9FZGl" +
                "0aW9uVHlwZT4NCiAgICA8U2VyaWFsTnVtYmVyPjlhNTk1NDdjLTQxZjAtNDI4Yi1iYTcyLT" +
                "djNDM2OGYxNTFkNzwvU2VyaWFsTnVtYmVyPg0KICAgIDxTdWJzY3JpcHRpb25FeHBpcnk+M" +
                "jAxNTEyMzE8L1N1YnNjcmlwdGlvbkV4cGlyeT4NCiAgICA8TGljZW5zZVZlcnNpb24+My4w" +
                "PC9MaWNlbnNlVmVyc2lvbj4NCiAgICA8TGljZW5zZUluc3RydWN0aW9ucz5odHRwOi8vd3d" +
                "3LmFzcG9zZS5jb20vY29ycG9yYXRlL3B1cmNoYXNlL2xpY2Vuc2UtaW5zdHJ1Y3Rpb25zLm" +
                "FzcHg8L0xpY2Vuc2VJbnN0cnVjdGlvbnM+DQogIDwvRGF0YT4NCiAgPFNpZ25hdHVyZT5GT" +
                "zNQSHNibGdEdDhGNTlzTVQxbDFhbXlpOXFrMlY2RThkUWtJUDdMZFRKU3hEaWJORUZ1MXpP" +
                "aW5RYnFGZkt2L3J1dHR2Y3hvUk9rYzF0VWUwRHRPNmNQMVpmNkowVmVtZ1NZOGkvTFpFQ1R" +
                "Hc3pScUpWUVJaME1vVm5CaHVQQUprNWVsaTdmaFZjRjhoV2QzRTRYUTNMemZtSkN1YWoyTk" +
                "V0ZVJpNUhyZmc9PC9TaWduYXR1cmU+DQo8L0xpY2Vuc2U+";
            public static Stream LStream = (Stream)new MemoryStream(Convert.FromBase64String(License.Key));

        }
        */

        #region 文件夹管理
        /// <summary>
        /// 加载文件夹目录
        /// </summary>
        /// <param name="FolderId">文件夹Id</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult TreeJson(string FolderId)
        {
            List<PM_tdgl_folder> list = new List<PM_tdgl_folder>();
            //if (!string.IsNullOrEmpty(FolderId))
            //{
                //查询所有子文件夹（递归）
            //    list = PM_tdgl_fileBll.GetChildrenNodeList(FolderId);
            //}
            //else
            //{
                list = folderfactory.Repository().FindList();
            //}
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();

            //项目列表作为树的根节点文件夹，且无法删除修改
            PM_ProjecInfoBll pp_bll = new PM_ProjecInfoBll();
            DataTable ListData = DataFactory.Database().FindTableBySql(@"SELECT * FROM Base_Department
                              WHERE    1 = 1 and nature = '一级部门' order by code ");
            //DataTable ListData = pp_bll.GetProjectList();
            foreach (DataRow row in ListData.Rows)
            {
                PM_tdgl_folder entity = new PM_tdgl_folder();
                //entity.FolderId = row["ptid"].ToString();
                entity.FolderId = row["departmentid"].ToString();
                entity.ParentId = "0";
                //entity.FolderName = row["pname"].ToString();
                entity.FolderName = row["fullname"].ToString();
                entity.Enabled = 1;
                //entity.SortCode = 0;
                entity.DeleteMark = 0;
                list.Add(entity);
            }
            
            foreach (PM_tdgl_folder item in list)
            {
                TreeJsonEntity tree = new TreeJsonEntity();
                bool hasChildren = false;
                List<PM_tdgl_folder> childnode = list.FindAll(t => t.ParentId == item.FolderId);
                if (childnode.Count > 0)
                {
                    hasChildren = true;
                }
                tree.id = item.FolderId;
                tree.text = item.FolderName;
                tree.value = item.ParentId;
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
            string strCode = BaseFactory.BaseHelper().GetSortCode<PM_tdgl_folder>("SortCode").ToString();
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
            PM_tdgl_folder entity = folderfactory.Repository().FindEntity(KeyValue);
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
        public virtual ActionResult FolderSubmitForm(PM_tdgl_folder entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    PM_tdgl_folder Oldentity = folderfactory.Repository().FindEntity(entity.FolderId);//获取没更新之前实体对象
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
            List<PM_tdgl_folder> list_folder = PM_tdgl_fileBll.GetChildrenNodeList(FolderId);
            DataTable table_file = PM_tdgl_fileBll.GetFileListByFolderId(FolderId);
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
        public ActionResult GridListJson(string keywords, string FolderId, string ParentId, JqGridParam jqgridparam)
        {
            try
            {
                string UserId = ManageProvider.Provider.Current().UserId;
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = PM_tdgl_fileBll.GetList(keywords, FolderId, UserId, ParentId, ref jqgridparam);
                //ListData = PM_tdgl_fileBll.GetListByDataScope(keywords, FolderId, UserId);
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
            catch (Exception )
            {
                return null;
            }
        }
        public ActionResult HistoryGridListJson(string KeyValue, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = PM_tdgl_fileBll.GetHistoryList(KeyValue, ref jqgridparam);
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
            catch (Exception )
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
                PM_tdgl_file entity = PM_tdgl_fileBll.Repository().FindEntity(KeyValue);
                PM_tdgl_fileBll.Repository().Delete(KeyValue);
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
                PM_tdgl_file entity = new PM_tdgl_file();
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
                        IsOk = DataFactory.Database().Insert<PM_tdgl_file>(entity).ToString();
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
                PM_tdgl_file entity = PM_tdgl_fileBll.Repository().FindEntity(id);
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

                        strSql.Append(@"update PM_tdgl_file set FileName='" + entity.FileName + "', FilePath='" + entity.FilePath + "', FileSize='" + entity.FileSize + "', FileExtensions='" + entity.FileExtensions + "', Icon='" + entity.Icon + "', FileType='" + entity.FileType + "', ApproveDate=NULL, ApproveUserId='" + entity.ApproveUserId + "', ApproveUserName='" + entity.ApproveUserName + "', Status=0 where id='" + id + "';");//Status=0  重新上传文件就把文档（从审批未通过状态）设置为未审批状态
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
                PM_tdgl_file oldentity = PM_tdgl_fileBll.Repository().FindEntity(id);
                PM_tdgl_file entity = new PM_tdgl_file();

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
                        IsOk = DataFactory.Database().Insert<PM_tdgl_file>(entity).ToString();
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
            //PM_tdgl_file entity = filefactory.Repository().FindEntity(KeyValue);
            PM_tdgl_file entity = PM_tdgl_fileBll.Repository().FindEntity(KeyValue);
            string strJson = entity.ToJson();

            //PM_ProjecInfo pjentity = pjfactory.Repository().FindEntity(entity.ptid);
            //strJson = strJson.Insert(1, "\"pj\": " + pjentity.ToJson() + ",");

            return Content(strJson);
        }
        /// <summary>
        /// 获得文件所属项目ptid,pname
        /// </summary>
        /// <param name="KeyValue">文件夹主键</param>
        /// <returns></returns>
        public ActionResult GetPtid(string KeyValue)
        {
            PM_tdgl_folder entity = folderfactory.Repository().FindEntity(KeyValue);
            if (entity.FolderId == null)//KeyValue为项目ptid
            {
                PM_ProjecInfo pjentity = pjfactory.Repository().FindEntity(KeyValue);
                return Content(pjentity.ToJson());
            }
            else 
            {
                return GetPtid(entity.ParentId.ToString());
            }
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
        public virtual ActionResult FileSubmitForm(PM_tdgl_file entity, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            StringBuilder strSql = new StringBuilder();
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                //PM_tdgl_file Oldentity = null;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    //Oldentity = folderfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    //entity.Modify(KeyValue);
                    //IsOk = database.Update(entity, isOpenTrans);

                    //string ver = entity.Version.Substring(0, entity.Version.Length - 2);//去掉 .0
                    //strSql.Append(@"update PM_tdgl_file set VersionMark='" + entity.VersionMark + "' where FileId='" + entity.FileId + "' and Version='" + ver + "';");
                    strSql.Append(@"update PM_tdgl_file set VersionMark='" + entity.VersionMark + "' where id='" + KeyValue + "'");
                    strSql.Append(@"update PM_tdgl_file set Name='" + entity.Name + "' where FileId='" + entity.FileId + "';");//文件所有版本都修改主文档名
                    database.ExecuteBySql(strSql, isOpenTrans);
                    IsOk = 1;
                }
                else
                {
                    //entity.Create();
                    //IsOk = database.Insert(entity, isOpenTrans);//标识列自增，无法插入

                    strSql.Append(@"update PM_tdgl_file set Name='" + entity.Name + "', VersionMark='" + entity.VersionMark + "', Status=0" + " where FileId='" + entity.FileId + "';");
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
        public virtual ActionResult VerFileSubmitForm(PM_tdgl_file entity, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            StringBuilder strSql = new StringBuilder();
            try
            {
                int IsOk = 0;
                string Message = "版本变更成功。";

                strSql.Append(@"update PM_tdgl_file set CurrentMark=0 where id='" + KeyValue + "'");
                strSql.Append(@"update PM_tdgl_file set VersionMark='" + entity.VersionMark + "', Status=0" + " where FileId='" + entity.FileId + "' and Version='" + entity.Version + "';");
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
            PM_tdgl_file entity = PM_tdgl_fileBll.Repository().FindEntity(KeyValue);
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
        /// 获取所有用户
        /// </summary>
        /// <returns></returns>
        public ActionResult MemberList()
        {
            StringBuilder sb = new StringBuilder();
            DataTable ListData = PM_tdgl_filePermissionBll.GetList();
            if (ListData != null && ListData.Rows.Count != 0)
            {
                foreach (DataRow item in ListData.Rows)
                {
                    string Genderimg = "user_female.png";
                    if (item["Gender"].ToString() == "男")
                    {
                        Genderimg = "user_green.png";
                    }
                    string strchecked = "";
                    //if (!string.IsNullOrEmpty(item["objectid"].ToString()))//判断是否选中
                    //{
                    //    strchecked = "selected";
                    //}
                    sb.Append("<li class=\"" + item["departmentid"] + " " + strchecked + "\">");
                    sb.Append("<a class=\"a_" + strchecked + "\" id=\"" + item["userid"] + "\" title='工号：" + item["code"] + "\r\n账户：" + item["account"] + "' username=\"" + item["realname"] + "\"><img src=\"/Content/Images/Icon16/" + Genderimg + "\">" + item["realname"] + "</a><i></i>");
                    sb.Append("</li>");
                }
            }
            return Content(sb.ToString());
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
                strSql.Append(@"update PM_tdgl_file set Status=2 where id='" + KeyValue + "'");
                database.ExecuteBySql(strSql, isOpenTrans);
                database.Commit();
                IsOk = 1;

                PM_tdgl_file entity = PM_tdgl_fileBll.Repository().FindEntity(KeyValue);
                string tid = DateTime.Now.ToString();//Sys_SMS表中EmailDoc字段，防止同文件id重复
                //int successCount = sys_SMSBll.InsertSysMessage(ManageProvider.Provider.Current().UserId, userid, "通知", "<a href=\"javascript:LookExamine('http://" + Request.UrlReferrer.Authority + "/PM/PM_tdgl/Approve?KeyValue=" + KeyValue + "&tid=" + tid + "');\" >【图档管理： " + entity.Name + " 】 新增审批【 版本： " + entity.Version + ".0 】</a>", "Self");
                Base_User userentity = base_userbll.Repository().FindEntity(userid);
                //int successCount = sys_SMSBll.InsertSysMessage(ManageProvider.Provider.Current().Account, userentity.Account, "通知", "<a href=\"javascript:LookExamine('/PM/PM_tdgl/Approve?KeyValue=" + KeyValue + "&fileextensions=" + entity.FileExtensions + "&tid=" + tid + "');\" >【图档管理： " + entity.Name + " 】 新增审批【 版本： " + entity.Version + ".0 】</a>", "Self");
                int successCount = sys_SMSBll.InsertSysMessage(ManageProvider.Provider.Current().Account, userentity.Account, "通知", "<a href=\"javascript:LookExamine('/PM/PM_tdgl/Approve?KeyValue=" + KeyValue + "&fileextensions=" + entity.FileExtensions + "&tid=" + tid + "');\" >新增审批</br>图档管理：" + entity.Name + "</br>版本：" + entity.Version + ".0</a>", "Self");
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { userentity.Email } ,null,null,null, "图档在OA发布请审核", ManageProvider.Provider.Current().UserName+"发布了一个文档，</br><a href=\'http://localhost:8083 \'>请点击链接登录协同审核</a>");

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
                    strSql.Append(@"update PM_tdgl_file set Status=1,ApproveDate='" + DateTime.Now + "',ApproveUserId='" + ManageProvider.Provider.Current().UserId + "',ApproveUserName='" + ManageProvider.Provider.Current().UserName + "' where id='" + KeyValue + "'");
                }
                else if (spjg == "3")//审批未通过
                {
                    strSql.Append(@"update PM_tdgl_file set Status=3,ApproveDate='" + DateTime.Now + "',ApproveUserId='" + ManageProvider.Provider.Current().UserId + "',ApproveUserName='" + ManageProvider.Provider.Current().UserName + "' where id='" + KeyValue + "'");
                }
                string emailDoc = "/PM/PM_tdgl/Approve?KeyValue=" + KeyValue;
                strSql.Append(@"update Sys_SMS set ISREAD=1 WHERE EmailDoc like '%" + emailDoc + "%'");
                database.ExecuteBySql(strSql, isOpenTrans);
                database.Commit();
                IsOk = 1;

                PM_tdgl_file entity = PM_tdgl_fileBll.Repository().FindEntity(KeyValue);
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
        /// 获取所有用户
        /// </summary>
        /// <param name="FileId">主文档Id</param>
        /// <returns></returns>
        public ActionResult MemberListAll(string FileId)
        {
            StringBuilder sb = new StringBuilder();
            DataTable ListData = PM_tdgl_filePermissionBll.GetListAll(FileId);
            if (ListData != null && ListData.Rows.Count != 0)
            {
                foreach (DataRow item in ListData.Rows)
                {
                    string Genderimg = "user_female.png";
                    if (item["Gender"].ToString() == "男")
                    {
                        Genderimg = "user_green.png";
                    }
                    string strchecked = "";
                    if (!string.IsNullOrEmpty(item["objectid"].ToString()))//判断是否选中
                    {
                        strchecked = "selected";
                    }
                    sb.Append("<li class=\"" + item["departmentid"] + " " + strchecked + "\">");
                    sb.Append("<a class=\"a_" + strchecked + "\" id=\"" + item["userid"] + "\" title='工号：" + item["code"] + "\r\n账户：" + item["account"] + "' username=\"" + item["realname"] + "\"><img src=\"/Content/Images/Icon16/" + Genderimg + "\">" + item["realname"] + "</a><i></i>");
                    sb.Append("</li>");
                }
            }
            return Content(sb.ToString());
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

                strSql.Append(@"delete from PM_tdgl_filePermission where FileId='" + KeyValue + "'");
                for (int i = 0; i < userid.Length; i++)
                {
                    string fpid = CommonHelper.GetGuid;
                    string category = "5";
                    strSql.Append(@"insert into PM_tdgl_filePermission (FilePermissionId,Category,ObjectId,FileId,CreateDate,CreateUserId,CreateUserName)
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
                strSql.Append(@"SELECT * FROM PM_tdgl_file WHERE id = @id AND CreateUserId = @UserId");
                parameter.Add(DbFactory.CreateDbParameter("@id", KeyValue));
                parameter.Add(DbFactory.CreateDbParameter("@UserId", ManageProvider.Provider.Current().UserId));
                ListData = DataFactory.Database().FindTableBySql(strSql.ToString(), parameter.ToArray());
                if (ListData.Rows.Count != 0)
                {
                    return Content(new JsonMessage { Code = "true", Message = "" }.ToString());
                }
                return Content(new JsonMessage { Code = "false", Message = "很抱歉！您的权限不足，访问被拒绝！" }.ToString());
            }
            catch (Exception )
            {
                return Content(new JsonMessage { Code = "false", Message = "数据库访问出错" }.ToString());
            }
        }

        /// <summary>
        /// 文件夹共享（编辑，删除，版本变更，审批，共享）权限
        /// </summary>
        /// <param name="KeyValue">文件主键</param>
        /// <returns></returns>
        public ActionResult FileSuperAuthorizeTo(string KeyValue)
        {
            if (ManageProvider.Provider.Current().IsSystem)
                return Content(new JsonMessage { Code = "true", Message = "" }.ToString());

            try
            {
                string sql = string.Format(@"SELECT * FROM PM_tdgl_file WHERE id = '{0}' AND CreateUserId = '{1}'",KeyValue,ManageProvider.Provider.Current().UserId);
                DataTable ListData = DataFactory.Database().FindTableBySql(sql);
                if (ListData.Rows.Count != 0)
                {
                    return Content(new JsonMessage { Code = "true", Message = "" }.ToString());
                }
                return Content(new JsonMessage { Code = "false", Message = "很抱歉！您的权限不足，访问被拒绝！" }.ToString());
            }
            catch (Exception )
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
                strSql.Append(@"SELECT * FROM PM_tdgl_file WHERE id = @id AND (CreateUserId = @UserId or ApproveUserId=@UserId)");
                parameter.Add(DbFactory.CreateDbParameter("@id", KeyValue));
                parameter.Add(DbFactory.CreateDbParameter("@UserId", ManageProvider.Provider.Current().UserId));
                ListData = DataFactory.Database().FindTableBySql(strSql.ToString(), parameter.ToArray());
                if (ListData.Rows.Count != 0)
                {
                    return Content(new JsonMessage { Code = "true", Message = "" }.ToString());
                }
                else 
                {
                    PM_tdgl_file entity = PM_tdgl_fileBll.Repository().FindEntity(KeyValue);
                    strSql = new StringBuilder();
                    parameter = new List<DbParameter>();
                    ListData = new DataTable();
                    string sql = string.Format(@"SELECT FileId FROM PM_tdgl_filePermission where 1=1 and ObjectId='{0}'", ManageProvider.Provider.Current().UserId);
                  DataTable dts=  DataFactory.Database().FindTableBySql(sql);
                    string str = "";
                    if (dts.Rows.Count>0)
                    {
                        for (int i = 0; i < dts.Rows.Count; i++)
                        {
                            str += "'" + dts.Rows[i]["FileId"].ToString() + "'" + ",";
                        }
                    }
                    if (str.Length > 0)
                    {
                        str = str.Substring(0, str.Length - 1);
                    }

                    StringBuilder strSqls = new StringBuilder();
                    strSqls.AppendFormat(@"WITH  cte
                                  AS ( SELECT   a.FolderId ,
                                                a.ParentId
                                       FROM     PM_tdgl_folder a
                                       WHERE    FolderId in({0})
                                       UNION ALL
                                       SELECT   k.FolderId ,
                                                k.ParentId
                                       FROM     dbo.PM_tdgl_folder k
                                                INNER JOIN cte c ON c.FolderId = k.ParentId
                                     )
                            SELECT  *
                            FROM    PM_tdgl_folder
                            WHERE   FolderId IN ( SELECT FolderId FROM cte )", str);
                    DataTable ts = DataFactory.Database().FindTableBySql(strSqls.ToString());
                    if (ts.Rows.Count>0)
                    {
                        string fol = "";
                        for (int i = 0; i < ts.Rows.Count; i++)
                        {
                            fol += "'" + ts.Rows[i]["FolderId"].ToString() + "'" + ",";
                        }
                        if (fol.Length > 0)
                        {
                            fol = fol.Substring(0, fol.Length - 1);
                        }
                        string sqlt = string.Format(@"select * from PM_tdgl_file where FolderId in({0}) and id='{1}'",fol, KeyValue);
                        DataTable ListDatas = DataFactory.Database().FindTableBySql(sqlt.ToString());
                        if (ListDatas.Rows.Count != 0)
                        {
                            return Content(new JsonMessage { Code = "true", Message = "" }.ToString());
                        }
                    }

                    //strSql.Append(@"SELECT * FROM PM_tdgl_filePermission WHERE 1=1 and( FileId in('"+ fol + "')) AND ObjectId = @ObjectId");
                    //parameter.Add(DbFactory.CreateDbParameter("@ObjectId", ManageProvider.Provider.Current().UserId));
                    //ListData = DataFactory.Database().FindTableBySql(strSql.ToString(), parameter.ToArray());

                }
                return Content(new JsonMessage { Code = "false", Message = "很抱歉！您的权限不足，访问被拒绝！" }.ToString());
            }
            catch (Exception )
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
                strSql.Append(@"SELECT * FROM PM_tdgl_folder WHERE FolderId = @FolderId AND CreateUserId = @UserId");
                parameter.Add(DbFactory.CreateDbParameter("@FolderId", KeyValue));
                parameter.Add(DbFactory.CreateDbParameter("@UserId", ManageProvider.Provider.Current().UserId));
                ListData = DataFactory.Database().FindTableBySql(strSql.ToString(), parameter.ToArray());
                if (ListData.Rows.Count != 0)
                {
                    return Content(new JsonMessage { Code = "true", Message = "" }.ToString());
                }
                return Content(new JsonMessage { Code = "false", Message = "很抱歉！您的权限不足，访问被拒绝！" }.ToString());
            }
            catch (Exception )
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
                PM_tdgl_file entity = PM_tdgl_fileBll.Repository().FindEntity(KeyValue);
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
        /// Office转化为Html,cad格式转化为png,图片格式直接复制
        /// </summary>
        /// <param name="KeyValue">文件主键</param>
        /// <returns></returns>
        public ActionResult OfficeConvertToHtml(string KeyValue)
        {
            try
            {
                PM_tdgl_file entity = PM_tdgl_fileBll.Repository().FindEntity(KeyValue);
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
    }
}
