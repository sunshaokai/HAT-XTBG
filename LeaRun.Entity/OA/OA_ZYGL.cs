//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2018
// Software Developers @ kyle.sun 2018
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
    /// OA_ZYGL[OA_ZYGL]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.07.03 11:44</date>
    /// </author>
    /// </summary>
    [Description("OA_ZYGL[OA_ZYGL]")]
    [PrimaryKey("id")]
    public class OA_ZYGL : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("日期")]
        public string date { get; set; }
        /// <summary>
        /// 分类
        /// </summary>
        /// <returns></returns>
        [DisplayName("分类")]
        public string classification { get; set; }
        /// <summary>
        /// 目标合格率
        /// </summary>
        /// <returns></returns>
        [DisplayName("目标合格率")]
        public string tqrate { get; set; }
        /// <summary>
        /// 实际合格率
        /// </summary>
        /// <returns></returns>
        [DisplayName("实际合格率")]
        public string aqrate { get; set; }
        /// <summary>
        /// 目标生产效率
        /// </summary>
        /// <returns></returns>
        [DisplayName("目标生产效率")]
        public string tgpe { get; set; }
        /// <summary>
        /// 实际生产效率
        /// </summary>
        /// <returns></returns>
        [DisplayName("实际生产效率")]
        public string atpe { get; set; }
        /// <summary>
        /// 目标计划完成率
        /// </summary>
        /// <returns></returns>
        [DisplayName("目标计划完成率")]
        public string tgpcr { get; set; }
        /// <summary>
        /// 实际计划完成率
        /// </summary>
        /// <returns></returns>
        [DisplayName("实际计划完成率")]
        public string atpcr { get; set; }
        /// <summary>
        /// 目标设备使用率
        /// </summary>
        /// <returns></returns>
        [DisplayName("目标设备使用率")]
        public string tgeu { get; set; }
        /// <summary>
        /// 实际设备使用率
        /// </summary>
        /// <returns></returns>
        [DisplayName("实际设备使用率")]
        public string ateue { get; set; }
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