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
    /// CHART[CHART]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.11.21 12:31</date>
    /// </author>
    /// </summary>
    [Description("CHARTSon[关系表子表]")]
    [PrimaryKey("id")]
    public class CHARTSon : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// mainid
        /// </summary>
        /// <returns></returns>
        [DisplayName("mainid")]
        public string mainid { get; set; }
        /// <summary>
        /// 主库字段
        /// </summary>
        /// <returns></returns>
        [DisplayName("主库字段")]
        public string mainlibraryfield { get; set; }
        /// <summary>
        /// 主字段类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("主字段类型")]
        public string mfieldstate { get; set; }
        /// <summary>
        /// 子库字段
        /// </summary>
        /// <returns></returns>
        [DisplayName("子库字段")]
        public string childlibraryfield { get; set; }
        /// <summary>
        /// 子字段类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("子字段类型")]
        public string cfieldstate { get; set; }
        /// <summary>
        /// 初始值
        /// </summary>
        /// <returns></returns>
        [DisplayName("初始值")]
        public string initialize { get; set; }
        /// <summary>
        /// 关系A对应B初始C主外键
        /// </summary>
        /// <returns></returns>
        [DisplayName("关系A对应B初始C主外键")]
        public string relation { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        /// <returns></returns>
        [DisplayName("排序")]
        public int idx { get; set; }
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