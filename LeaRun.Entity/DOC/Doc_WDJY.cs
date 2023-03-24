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
    /// Doc_WDJY[Doc_WDJY]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.03.06 08:52</date>
    /// </author>
    /// </summary>
    [Description("Doc_WDJY[Doc_WDJY]")]
    [PrimaryKey("id")]
    public class Doc_WDJY : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// fileid
        /// </summary>
        /// <returns></returns>
        [DisplayName("fileid")]
        public string fileid { get; set; }
        /// <summary>
        /// filename
        /// </summary>
        /// <returns></returns>
        [DisplayName("filename")]
        public string filename { get; set; }
        /// <summary>
        /// starttime
        /// </summary>
        /// <returns></returns>
        [DisplayName("starttime")]
        public DateTime? starttime { get; set; }
        /// <summary>
        /// endtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("endtime")]
        public DateTime? endtime { get; set; }
        /// <summary>
        /// state
        /// </summary>
        /// <returns></returns>
        [DisplayName("state")]
        public string state { get; set; }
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
        //public override void Create()
        //{
        //    this.id = CommonHelper.GetGuid;
        //    this.createDate = DateTime.Now;
        //    this.createUserId = ManageProvider.Provider.Current().UserId;
        //    this.createUserName = ManageProvider.Provider.Current().UserName;
        //}
        ///// <summary>
        ///// 编辑调用
        ///// </summary>
        ///// <param name="KeyValue"></param>
        //public override void Modify(string KeyValue)
        //{
        //    this.id = KeyValue;
        //    this.modifyDate = DateTime.Now;
        //    this.modifyUserId = ManageProvider.Provider.Current().UserId;
        //    this.modifyUserName = ManageProvider.Provider.Current().UserName;
        //}
        #endregion
    }
}