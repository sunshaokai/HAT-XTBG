//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2017
// Software Developers @ kyle.sun 2017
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
    /// DOC_NetworkFolderQX[DOC_NetworkFolderQX]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.03.01 10:26</date>
    /// </author>
    /// </summary>
    [Description("DOC_NetworkFolderQX[DOC_NetworkFolderQX]")]
    [PrimaryKey("id")]
    public class DOC_NetworkFolderQX : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 文件夹主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("文件夹主键")]
        public string FolderId { get; set; }
        /// <summary>
        /// userid
        /// </summary>
        /// <returns></returns>
        [DisplayName("userid")]
        public string userid { get; set; }
        /// <summary>
        /// username
        /// </summary>
        /// <returns></returns>
        [DisplayName("username")]
        public string username { get; set; }
        /// <summary>
        /// qx
        /// </summary>
        /// <returns></returns>
        [DisplayName("qx")]
        public string qx { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建时间")]
        public DateTime? createdate { get; set; }
        /// <summary>
        /// 创建用户主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建用户主键")]
        public string createuserid { get; set; }
        /// <summary>
        /// 创建用户
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建用户")]
        public string createusername { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改时间")]
        public DateTime? modifydate { get; set; }
        /// <summary>
        /// 修改用户主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改用户主键")]
        public string modifyuserid { get; set; }
        /// <summary>
        /// 修改用户
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改用户")]
        public string modifyusername { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.id = CommonHelper.GetGuid;
            this.createdate = DateTime.Now;
            this.createuserid = ManageProvider.Provider.Current().UserId;
            this.createusername = ManageProvider.Provider.Current().UserName;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.id = KeyValue;
            this.modifydate = DateTime.Now;
            this.modifyuserid = ManageProvider.Provider.Current().UserId;
            this.modifyusername = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}