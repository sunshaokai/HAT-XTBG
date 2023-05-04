//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2023
// Software Developers @ kyle.sun 2023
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
    /// QG_GZGL[QG_GZGL]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2023.04.23 15:07</date>
    /// </author>
    /// </summary>
    [Description("QG_GZGL[QG_GZGL]")]
    [PrimaryKey("id")]
    public class QG_GZGL : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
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
        /// remark
        /// </summary>
        /// <returns></returns>
        [DisplayName("remark")]
        public string remark { get; set; }
        /// <summary>
        /// wla
        /// </summary>
        /// <returns></returns>
        [DisplayName("wla")]
        public int? wla { get; set; }
        /// <summary>
        /// wlb
        /// </summary>
        /// <returns></returns>
        [DisplayName("wlb")]
        public int? wlb { get; set; }
        /// <summary>
        /// wlc
        /// </summary>
        /// <returns></returns>
        [DisplayName("wlc")]
        public int? wlc { get; set; }
        /// <summary>
        /// wld
        /// </summary>
        /// <returns></returns>
        [DisplayName("wld")]
        public int? wld { get; set; }
        /// <summary>
        /// wle
        /// </summary>
        /// <returns></returns>
        [DisplayName("wle")]
        public int? wle { get; set; }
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
            this.id = CommonHelper.GetGuid;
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
            this.id = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}