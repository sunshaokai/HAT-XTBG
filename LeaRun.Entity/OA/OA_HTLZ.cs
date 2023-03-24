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
    /// OA_HTLZ[合同流转]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.10.20 16:40</date>
    /// </author>
    /// </summary>
    [Description("OA_HTLZ[合同流转]")]
    [PrimaryKey("id")]
    public class OA_HTLZ : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 合同内容
        /// </summary>
        /// <returns></returns>
        [DisplayName("合同内容")]
        public string htnr { get; set; }
        /// <summary>
        /// 合同甲方
        /// </summary>
        /// <returns></returns>
        [DisplayName("合同甲方")]
        public string htjf { get; set; }
        /// <summary>
        /// 合同乙方
        /// </summary>
        /// <returns></returns>
        [DisplayName("合同乙方")]
        public string htyf { get; set; }
        /// <summary>
        /// 合同分类
        /// </summary>
        /// <returns></returns>
        [DisplayName("合同分类")]
        public string htfl { get; set; }
        /// <summary>
        /// 流程类别
        /// </summary>
        /// <returns></returns>
        [DisplayName("流程类别")]
        public string lclb { get; set; }
        /// <summary>
        /// 合同金额
        /// </summary>
        /// <returns></returns>
        [DisplayName("合同金额")]
        public decimal? htje { get; set; }
        /// <summary>
        /// 合同流转时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("合同流转时间")]
        public DateTime? htlzsj { get; set; }
        /// <summary>
        /// 重要程度
        /// </summary>
        /// <returns></returns>
        [DisplayName("重要程度")]
        public string zycd { get; set; }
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