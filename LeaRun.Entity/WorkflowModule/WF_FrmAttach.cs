//=====================================================================================
// All Rights Reserved , Copyright @ Learun 2015
// Software Developers @ Learun 2015
//=====================================================================================

using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LeaRun.Entity
{
    /// <summary>
    /// 表单附件表
    /// <author>
    ///		<name>she</name>
    ///		<date>2015.04.19 17:21</date>
    /// </author>
    /// </summary>
    [Description("表单附件表")]
    [PrimaryKey("FrmAttachId")]
    public class WF_FrmAttach : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 表单附件ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("表单附件ID")]
        public string FrmAttachId { get; set; }
        /// <summary>
        /// 表单属性ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("表单属性ID")]
        public string FrmAttrId { get; set; }
        /// <summary>
        /// 附件名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("附件名称")]
        public string AttachName { get; set; }
        /// <summary>
        /// 附件编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("附件编号")]
        public string AttachCode { get; set; }
        /// <summary>
        /// 文件类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("文件类型")]
        public string FileType { get; set; }
        /// <summary>
        /// 存放路径
        /// </summary>
        /// <returns></returns>
        [DisplayName("存放路径")]
        public string FilePath { get; set; }
        /// <summary>
        /// 是否可以上传
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否可以上传")]
        public string IsUpLoad { get; set; }
        /// <summary>
        /// 是否可以删除
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否可以删除")]
        public string IsDelete { get; set; }
        /// <summary>
        /// 是否可以下载
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否可以下载")]
        public string IsDownload { get; set; }
        /// <summary>
        /// 有效
        /// </summary>
        /// <returns></returns>
        [DisplayName("有效")]
        public int? Enabled { get; set; }
        /// <summary>
        /// 排序码
        /// </summary>
        /// <returns></returns>
        [DisplayName("排序码")]
        public int? SortCode { get; set; }
        /// <summary>
        /// 删除标记
        /// </summary>
        /// <returns></returns>
        [DisplayName("删除标记")]
        public int? DeleteMark { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建时间")]
        public DateTime? CreateDate { get; set; }
        /// <summary>
        /// 创建用户主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建用户主键")]
        public string CreateUserId { get; set; }
        /// <summary>
        /// 创建用户
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建用户")]
        public string CreateUserName { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改时间")]
        public DateTime? ModifyDate { get; set; }
        /// <summary>
        /// 修改用户主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改用户主键")]
        public string ModifyUserId { get; set; }
        /// <summary>
        /// 修改用户
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改用户")]
        public string ModifyUserName { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.FrmAttachId = CommonHelper.GetGuid;
            this.CreateDate = DateTime.Now;
            this.CreateUserId = ManageProvider.Provider.Current().UserId;
            this.CreateUserName = ManageProvider.Provider.Current().UserName;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.FrmAttachId = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}