using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Entity.EntityModel;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.CommonModule.Controllers
{
    /// <summary>
    /// Base_CommonAccessory[Base_CommonAccessory]控制器
    /// </summary>
    public class Base_CommonAccessoryController : PublicController<Base_CommonAccessory>
    {
        Base_CommonAccessoryBll base_CommonAccessoryBll = new Base_CommonAccessoryBll();
        /// <summary>
        /// 公用的方法，用于保存公共资源交易中心所有页面的附件信息
        /// </summary>
        /// <param name="AccessoryJson"></param>
        /// <returns></returns>
        [ValidateInput(false)]
        public void SaveAccessoryCommon(string KeyValue, string AccessoryJson)
        {
            List<Base_CommonAccessory> AccessoryList = AccessoryJson.JonsToList<Base_CommonAccessory>();
            base_CommonAccessoryBll.SaveAccessoryCommon(KeyValue, AccessoryList);
        }
        /// <summary>
        /// 公用的方法，用于保存公共资源交易中心所有页面的附件信息
        /// </summary>
        /// <param name="AccessoryJson"></param>
        /// <returns></returns>
        [ValidateInput(false)]
        public void SaveAccessoryCommonEntity(string KeyValue, string fileName , string filePath, string fileType , string fileSize)
        {
            Base_CommonAccessory Accessory = new Base_CommonAccessory();
            Accessory.FileName = fileName;
            Accessory.FilePath = filePath;
            Accessory.FileType = fileType;
            Accessory.FileSize = fileSize;
            List<Base_CommonAccessory> AccessoryList = new List<Base_CommonAccessory>();
            AccessoryList.Add(Accessory);
            base_CommonAccessoryBll.SaveAccessoryCommonEntity(KeyValue, AccessoryList);
        }

        /// <summary>
        /// 公用的方法，用于获取公共资源交易中心所有页面的附件信息
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        public ActionResult GetAccessoryCommon(string KeyValue)
        {
            List<Base_CommonAccessory> CommonAccessory = base_CommonAccessoryBll.CommonAccessoryList(KeyValue);
            var JsonData = new
            {
                CommonAccessory = CommonAccessory,
            };
            return Content(JsonData.ToJson());
        }
        #region 邮件列表
        public void Download(string KeyValue)
        {
            Base_CommonAccessoryBll bll = new Base_CommonAccessoryBll();
            Base_CommonAccessory entity = bll.Repository().FindEntity(KeyValue);
            string filename = Server.UrlDecode(entity.FileName);//返回客户端文件名称
            string filepath = Server.UrlDecode(entity.FilePath);//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }
        #endregion
        #region 文件上传、删除
        /// <summary>
        /// 文件上传
        /// </summary>
        /// <param name="Filedata"></param>
        /// <returns></returns>
        public ActionResult CommonUpload(HttpPostedFileBase Filedata)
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
                //文件存放路径格式：/Resource/Document/Email/{日期}/{guid}.{后缀名}
                //例如：/Resource/Document/Email/20130913/43CA215D947F8C1F1DDFCED383C4D706.jpg
                string fileGuid = CommonHelper.GetGuid;
                long filesize = Filedata.ContentLength;
                string FileEextension = Path.GetExtension(Filedata.FileName);
                string uploadDate = DateTime.Now.ToString("yyyyMMdd");

                string virtualPath = string.Format("~/Resource/Document/Common/GGZY/{0}/{1}{2}", uploadDate, fileGuid, FileEextension);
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
        public ActionResult CommonDeleteFile(string Path)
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