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
    /// OA_Mpointmgt[OA_Mpointmgt]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.07.10 10:25</date>
    /// </author>
    /// </summary>
    [Description("OA_Mpointmgt[OA_Mpointmgt]")]
    [PrimaryKey("id")]
    public class OA_Mpointmgt : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("ID")]
        public string id { get; set; }
        /// <summary>
        /// 点位名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("点位名称")]
        public string PTname { get; set; }
        /// <summary>
        /// 点位IP
        /// </summary>
        /// <returns></returns>
        [DisplayName("点位IP")]
        public string PTIP { get; set; }
        /// <summary>
        /// 点位大小
        /// </summary>
        /// <returns></returns>
        [DisplayName("点位大小")]
        public string PTsize { get; set; }
        /// <summary>
        /// 点位XPoint
        /// </summary>
        /// <returns></returns>
        [DisplayName("点位XPoint")]
        public string XPoint { get; set; }
        /// <summary>
        /// 点位YPoint
        /// </summary>
        /// <returns></returns>
        [DisplayName("点位YPoint")]
        public string YPoint { get; set; }
        /// <summary>
        /// 点位Color
        /// </summary>
        /// <returns></returns>
        [DisplayName("点位Color")]
        public string PTColor { get; set; }
        /// <summary>
        /// 监控分类
        /// </summary>
        /// <returns></returns>
        [DisplayName("监控分类")]
        public string MonitorType { get; set; }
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