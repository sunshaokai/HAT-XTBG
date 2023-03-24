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
    /// PM_gcrz_shigong[工程日志_施工情况]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.12.19 15:35</date>
    /// </author>
    /// </summary>
    [Description("PM_gcrz_shigong[工程日志_施工情况]")]
    [PrimaryKey("gsid")]
    public class PM_gcrz_shigong : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 施工情况id
        /// </summary>
        /// <returns></returns>
        [DisplayName("施工情况id")]
        public string gsid { get; set; }
        /// <summary>
        /// 施工日志id
        /// </summary>
        /// <returns></returns>
        [DisplayName("施工日志id")]
        public string gid { get; set; }
        /// <summary>
        /// 承包单位id
        /// </summary>
        /// <returns></returns>
        [DisplayName("承包单位id")]
        public string cjfid { get; set; }
        /// <summary>
        /// 承包单位名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("承包单位名称")]
        public string cjfname { get; set; }
        
        /// <summary>
        /// 施工内容及进度
        /// </summary>
        /// <returns></returns>
        [DisplayName("施工内容及进度")]
        public string jindu { get; set; }


        /// <summary>
        /// 序号
        /// </summary>
        /// <returns></returns>
        [DisplayName("序号")]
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
            this.gsid = CommonHelper.GetGuid;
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
            this.gsid = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}