//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2015
// Software Developers @ kyle.sun 2015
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
    /// PM_gcrz[工程日志]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.12.17 23:31</date>
    /// </author>
    /// </summary>
    [Description("PM_gcrz[工程日志]")]
    [PrimaryKey("gid")]
    public class PM_gcrz : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 日志ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("日志ID")]
        public string gid { get; set; }
        /// <summary>
        /// 项目id
        /// </summary>
        /// <returns></returns>
        [DisplayName("项目id")]
        public string ptid { get; set; }
        /// <summary>
        /// 日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("日期")]
        public DateTime? riqi { get; set; }
        /// <summary>
        /// 天气
        /// </summary>
        /// <returns></returns>
        [DisplayName("天气")]
        public string tianqi { get; set; }
        /// <summary>
        /// 气温
        /// </summary>
        /// <returns></returns>
        [DisplayName("气温")]
        public string qiwen { get; set; }
        /// <summary>
        /// 项目管理工作情况
        /// </summary>
        /// <returns></returns>
        [DisplayName("项目管理工作情况")]
        public string xmglgzqk { get; set; }
        /// <summary>
        /// 监理工作情况
        /// </summary>
        /// <returns></returns>
        [DisplayName("监理工作情况")]
        public string jlgzqk { get; set; }
        /// <summary>
        /// 质量管理发现内容和存在问题
        /// </summary>
        /// <returns></returns>
        [DisplayName("质量管理发现内容和存在问题")]
        public string zlgl_wenti { get; set; }
        /// <summary>
        /// 质量管理与监理、施工方协调情况
        /// </summary>
        /// <returns></returns>
        [DisplayName("质量管理与监理、施工方协调情况")]
        public string zlgl_xietiao { get; set; }
        /// <summary>
        /// 质量管理问题处理结果
        /// </summary>
        /// <returns></returns>
        [DisplayName("质量管理问题处理结果")]
        public string zlgl_jieguo { get; set; }
        /// <summary>
        /// 安全管理安全检查发现的问题
        /// </summary>
        /// <returns></returns>
        [DisplayName("安全管理安全检查发现的问题")]
        public string aqgl_wenti { get; set; }
        /// <summary>
        /// 安全管理与监理、施工方协调情况
        /// </summary>
        /// <returns></returns>
        [DisplayName("安全管理与监理、施工方协调情况")]
        public string aqgl_xietiao { get; set; }
        /// <summary>
        /// 安全管理问题处理结果
        /// </summary>
        /// <returns></returns>
        [DisplayName("安全管理问题处理结果")]
        public string aqgl_jieguo { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string beizhu { get; set; }
        /// <summary>
        /// 本日现场管理人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("本日现场管理人员")]
        public string brguanlirenid { get; set; }
        /// <summary>
        /// 项目负责人
        /// </summary>
        /// <returns></returns>
        [DisplayName("项目负责人")]
        public string xmfuzheren { get; set; }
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
            this.gid = CommonHelper.GetGuid;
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
            this.gid = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}