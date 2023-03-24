//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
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
    /// OA_BMGZLX[OA_BMGZLX]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.11.17 19:30</date>
    /// </author>
    /// </summary>
    [Description("OA_BMGZLX[OA_BMGZLX]")]
    [PrimaryKey("id")]
    public class OA_BMGZLX : BaseEntity
    {

        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// zycd
        /// </summary>
        /// <returns></returns>
        [DisplayName("zycd")]
        public string zycd { get; set; }
        /// <summary>
        /// 编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("编号")]
        public string bh { get; set; }
        /// <summary>
        /// 事项摘要
        /// </summary>
        /// <returns></returns>
        [DisplayName("事项摘要")]
        public string sxzy { get; set; }
        /// <summary>
        /// 发送单位id
        /// </summary>
        /// <returns></returns>
        [DisplayName("发送单位id")]
        public string fsdwid { get; set; }
        /// <summary>
        /// 发送单位
        /// </summary>
        /// <returns></returns>
        [DisplayName("发送单位")]
        public string fsdw { get; set; }
        /// <summary>
        /// 接收单位id
        /// </summary>
        /// <returns></returns>
        [DisplayName("接收单位id")]
        public string jsdwid { get; set; }
        /// <summary>
        /// 接收单位
        /// </summary>
        /// <returns></returns>
        [DisplayName("接收单位")]
        public string jsdw { get; set; }
        /// <summary>
        /// 事项及要求
        /// </summary>
        /// <returns></returns>
        [DisplayName("事项及要求")]
        public string sxjyq { get; set; }
        /// <summary>
        /// 日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("日期")]
        public DateTime? rq { get; set; }
        /// <summary>
        /// 经办人id
        /// </summary>
        /// <returns></returns>
        [DisplayName("经办人id")]
        public string jbrid { get; set; }
        /// <summary>
        /// 经办人
        /// </summary>
        /// <returns></returns>
        [DisplayName("经办人")]
        public string jbr { get; set; }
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