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
    /// 考评模板内容
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.05.16 09:16</date>
    /// </author>
    /// </summary>
    [Description("履约评估模版明细")]
    [PrimaryKey("id")]
    public class PM_AssessTemplateDetail : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 模板内容id
        /// </summary>
        /// <returns></returns>
        [DisplayName("模板内容id")]
        public string id { get; set; }
        /// <summary>
        /// 所属模板ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("所属模板ID")]
        public string atid { get; set; }
        /// <summary>
        /// 序号
        /// </summary>
        /// <returns></returns>
        [DisplayName("序号")]
        public int? tcnumber { get; set; }
        /// <summary>
        /// 评价项目
        /// </summary>
        /// <returns></returns>
        [DisplayName("评价项目")]
        public string tcitem { get; set; }
        /// <summary>
        /// 权重
        /// </summary>
        /// <returns></returns>
        [DisplayName("权重")]
        public int? tcscore { get; set; }
        /// <summary>
        /// 说明
        /// </summary>
        /// <returns></returns>
        [DisplayName("说明")]
        public string tcinstruction { get; set; }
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