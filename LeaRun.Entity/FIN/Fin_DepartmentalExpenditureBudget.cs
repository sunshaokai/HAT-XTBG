//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2019
// Software Developers @ kyle.sun 2019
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
    /// Fin_DepartmentalExpenditureBudget[部门支出预算]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.09.11 11:41</date>
    /// </author>
    /// </summary>
    [Description("Fin_DepartmentalExpenditureBudget[部门支出预算]")]
    [PrimaryKey("id")]
    public class Fin_DepartmentalExpenditureBudget : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 周期名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("周期名称")]
        public string zqmc { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("类型")]
        public string lx { get; set; }
        /// <summary>
        /// 一级科目
        /// </summary>
        /// <returns></returns>
        [DisplayName("一级科目")]
        public string yjkm { get; set; }
        /// <summary>
        /// 费用归属科
        /// </summary>
        /// <returns></returns>
        [DisplayName("费用归属科")]
        public string fygsk { get; set; }
        /// <summary>
        /// 销售项
        /// </summary>
        /// <returns></returns>
        [DisplayName("销售项")]
        public string xsx { get; set; }
        /// <summary>
        /// 开发项
        /// </summary>
        /// <returns></returns>
        [DisplayName("开发项")]
        public string kfx { get; set; }
        /// <summary>
        /// 支出项目
        /// </summary>
        /// <returns></returns>
        [DisplayName("支出项目")]
        public string zcxm { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        /// <returns></returns>
        [DisplayName("数量")]
        public string sl { get; set; }
        /// <summary>
        /// 用途说明
        /// </summary>
        /// <returns></returns>
        [DisplayName("用途说明")]
        public string ytsm { get; set; }
        /// <summary>
        /// 受益成本中心
        /// </summary>
        /// <returns></returns>
        [DisplayName("受益成本中心")]
        public string sycbzx { get; set; }
        /// <summary>
        /// 支付年
        /// </summary>
        /// <returns></returns>
        [DisplayName("支付年")]
        public string zfyear { get; set; }
        /// <summary>
        /// 支付月
        /// </summary>
        /// <returns></returns>
        [DisplayName("支付月")]
        public string zfmonth { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        /// <returns></returns>
        [DisplayName("支付金额")]
        public string zfje { get; set; }
        /// <summary>
        /// 二级费用代码
        /// </summary>
        /// <returns></returns>
        [DisplayName("二级费用代码")]
        public string ejfydm { get; set; }
        /// <summary>
        /// 二级费用名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("二级费用名称")]
        public string ejfymc { get; set; }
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