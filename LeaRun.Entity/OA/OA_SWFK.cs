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
    /// OA_SWFK[事务反馈]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.10.27 10:28</date>
    /// </author>
    /// </summary>
    [Description("OA_SWFK[事务反馈]")]
    [PrimaryKey("id")]
    public class OA_SWFK : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 事务id
        /// </summary>
        /// <returns></returns>
        [DisplayName("事务id")]
        public string swid { get; set; }
        /// <summary>
        /// 事务开始时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("事务开始时间")]
        public DateTime? swkssj { get; set; }
        /// <summary>
        /// 事务反馈时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("事务反馈时间")]
        public DateTime? swfksj { get; set; }
        /// <summary>
        /// 事务反馈内容
        /// </summary>
        /// <returns></returns>
        [DisplayName("事务反馈内容")]
        public string swfknr { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("状态")]
        public string state { get; set; }
        /// <summary>
        /// 是否正在进行中
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否正在进行中")]
        public int? isjxz { get; set; }
        /// <summary>
        /// 反馈人id
        /// </summary>
        /// <returns></returns>
        [DisplayName("反馈人id")]
        public string fkuserid { get; set; }
        /// <summary>
        /// 反馈人姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("反馈人姓名")]
        public string fkusername { get; set; }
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