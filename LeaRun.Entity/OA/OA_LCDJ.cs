//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2017
// Software Developers @ kyle.sun 2017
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
    /// OA_LCDJ[里程登记]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.09.05 16:00</date>
    /// </author>
    /// </summary>
    [Description("OA_LCDJ[里程登记]")]
    [PrimaryKey("id")]
    public class OA_LCDJ : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 外出单编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("外出单编号")]
        public string wcdbh { get; set; }
        /// <summary>
        /// 外出日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("外出日期")]
        public DateTime? wcrq { get; set; }
        /// <summary>
        /// 使用部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("使用部门")]
        public string sybm { get; set; }
        /// <summary>
        /// 成本中心
        /// </summary>
        /// <returns></returns>
        [DisplayName("成本中心")]
        public string cbzx { get; set; }
        /// <summary>
        /// 外出时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("外出时间")]
        public DateTime? wcsj { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("结束时间")]
        public DateTime? jssj { get; set; }
        /// <summary>
        /// 公务车起始里程数
        /// </summary>
        /// <returns></returns>
        [DisplayName("公务车起始里程数")]
        public decimal? gwcqslcs { get; set; }
        /// <summary>
        /// 公务车结束里程数
        /// </summary>
        /// <returns></returns>
        [DisplayName("公务车结束里程数")]
        public decimal? gwcjslcs { get; set; }
        /// <summary>
        /// 私用车里程数
        /// </summary>
        /// <returns></returns>
        [DisplayName("私用车里程数")]
        public decimal? sylcs { get; set; }
        /// <summary>
        /// 私车里程报销费
        /// </summary>
        /// <returns></returns>
        [DisplayName("私车里程报销费")]
        public decimal? sclcbxf { get; set; }
        /// <summary>
        /// 私车高速过路费
        /// </summary>
        /// <returns></returns>
        [DisplayName("私车高速过路费")]
        public decimal? scgsglf { get; set; }
        /// <summary>
        /// 外租车费用
        /// </summary>
        /// <returns></returns>
        [DisplayName("外租车费用")]
        public decimal? wzcfy { get; set; }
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