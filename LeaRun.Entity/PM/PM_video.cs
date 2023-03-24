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
    /// 视频监控表
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.04.13 09:10</date>
    /// </author>
    /// </summary>
    [Description("视频监控表")]
    [PrimaryKey("vid")]
    public class PM_video : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 监控ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("监控ID")]
        public string vid { get; set; }
        /// <summary>
        /// 项目ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("项目ID")]
        public string ptid { get; set; }
        /// <summary>
        /// 监控厂家
        /// </summary>
        /// <returns></returns>
        [DisplayName("监控厂家")]
        public string jkcj { get; set; }
        /// <summary>
        /// IP
        /// </summary>
        /// <returns></returns>
        [DisplayName("IP")]
        public string ip { get; set; }
        /// <summary>
        /// port
        /// </summary>
        /// <returns></returns>
        [DisplayName("port")]
        public string port { get; set; }
        /// <summary>
        /// 用户名
        /// </summary>
        /// <returns></returns>
        [DisplayName("用户名")]
        public string vusername { get; set; }
        /// <summary>
        /// 密码
        /// </summary>
        /// <returns></returns>
        [DisplayName("密码")]
        public string vpwd { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string remark { get; set; }
        /// <summary>
        /// 删除标志
        /// </summary>
        /// <returns></returns>
        [DisplayName("删除标志")]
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
            this.vid = CommonHelper.GetGuid;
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
            this.vid = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}