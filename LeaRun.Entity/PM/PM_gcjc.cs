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
    /// 工程检查表
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.04.08 08:59</date>
    /// </author>
    /// </summary>
    [Description("工程检查表")]
    [PrimaryKey("pcid")]
    public class PM_gcjc : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 检查ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("检查ID")]
        public string pcid { get; set; }
        /// <summary>
        /// 检查类别（质量、安全）
        /// </summary>
        /// <returns></returns>
        [DisplayName("检查类别（质量、安全）")]
        public string pctype { get; set; }
        /// <summary>
        /// 项目ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("项目ID")]
        public string ptid { get; set; }
        /// <summary>
        /// 检查单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("检查单号")]
        public string checklistid { get; set; }
        /// <summary>
        /// 受检单位ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("受检单位ID")]
        public string cjfid { get; set; }
        /// <summary>
        /// 检查情况
        /// </summary>
        /// <returns></returns>
        [DisplayName("检查情况")]
        public string jcqk { get; set; }
        /// <summary>
        /// 检查结果
        /// </summary>
        /// <returns></returns>
        [DisplayName("检查结果")]
        public string result { get; set; }
        /// <summary>
        /// 检查人ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("检查人ID")]
        public string operateid { get; set; }
        /// <summary>
        /// 检查日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("检查日期")]
        public DateTime? pctime { get; set; }
        /// <summary>
        /// 入库时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("入库时间")]
        public DateTime? databasetime { get; set; }
        /// <summary>
        /// 整改单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("整改单号")]
        public string zglistid { get; set; }
        /// <summary>
        /// 整改接收人
        /// </summary>
        /// <returns></returns>
        [DisplayName("整改接收人")]
        public string zgjsrid { get; set; }
        /// <summary>
        /// 整改期限
        /// </summary>
        /// <returns></returns>
        [DisplayName("整改期限")]
        public DateTime? zgdate { get; set; }
        /// <summary>
        /// 需整改问题
        /// </summary>
        /// <returns></returns>
        [DisplayName("需整改问题")]
        public string xzgwt { get; set; }
        /// <summary>
        /// 整改回执单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("整改回执单号")]
        public string hzlistid { get; set; }
        /// <summary>
        /// 整改接收人
        /// </summary>
        /// <returns></returns>
        [DisplayName("整改回执消息接收人")]
        public string hzjsrid { get; set; }
        /// <summary>
        /// 整改期限
        /// </summary>
        /// <returns></returns>
        [DisplayName("整改日期")]
        public DateTime? hzdate { get; set; }
        /// <summary>
        /// 整改情况
        /// </summary>
        /// <returns></returns>
        [DisplayName("整改情况")]
        public string zgqk { get; set; }
        /// <summary>
        /// 复查单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("复查单号")]
        public string fclistid { get; set; }
        /// <summary>
        /// 复查人
        /// </summary>
        /// <returns></returns>
        [DisplayName("复查人")]
        public string fcrid { get; set; }
        /// <summary>
        /// 整改期限
        /// </summary>
        /// <returns></returns>
        [DisplayName("复查日期")]
        public DateTime? fcdate { get; set; }        
        /// <summary>
        /// 复查情况
        /// </summary>
        /// <returns></returns>
        [DisplayName("复查情况")]
        public string fcqk { get; set; }
        /// <summary>
        /// 是否复查通过
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否复查通过")]
        public string sffctg { get; set; }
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
        /// <summary>
        /// zgguid
        /// </summary>
        /// <returns></returns>
        [DisplayName("zgguid")]
        public string zgguid { get; set; }
        /// <summary>
        /// hzguid
        /// </summary>
        /// <returns></returns>
        [DisplayName("hzguid")]
        public string hzguid { get; set; }
        /// <summary>
        /// fcguid
        /// </summary>
        /// <returns></returns>
        [DisplayName("fcguid")]
        public string fcguid { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.pcid = CommonHelper.GetGuid;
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
            this.pcid = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}