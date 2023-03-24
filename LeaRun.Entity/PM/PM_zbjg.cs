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
    /// 中标结果登记表
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.04.20 09:56</date>
    /// </author>
    /// </summary>
    [Description("中标结果登记表")]
    [PrimaryKey("zid")]
    public class PM_zbjg : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// zid
        /// </summary>
        /// <returns></returns>
        [DisplayName("zid")]
        public string zid { get; set; }
        /// <summary>
        /// 项目ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("项目ID")]
        public string ptid { get; set; }
        /// <summary>
        /// 招标科目ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("招标科目ID")]
        public string piid { get; set; }
        /// <summary>
        /// 中标单位ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("中标单位ID")]
        public string zbdw { get; set; }
        /// <summary>
        /// 招标单位联系人
        /// </summary>
        /// <returns></returns>
        [DisplayName("招标单位联系人")]
        public string lxr { get; set; }
        /// <summary>
        /// 联系人电话
        /// </summary>
        /// <returns></returns>
        [DisplayName("联系人电话")]
        public string lxrtel { get; set; }
        /// <summary>
        /// 中标价格
        /// </summary>
        /// <returns></returns>
        [DisplayName("中标价格")]
        public string zbjg { get; set; }
        /// <summary>
        /// 履约保证金
        /// </summary>
        /// <returns></returns>
        [DisplayName("履约保证金")]
        public string bzj { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string beizhu { get; set; }
        /// <summary>
        /// 中标通知书发放时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("中标通知书发放时间")]
        public DateTime? fasj { get; set; }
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
            this.zid = CommonHelper.GetGuid;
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
            this.zid = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}