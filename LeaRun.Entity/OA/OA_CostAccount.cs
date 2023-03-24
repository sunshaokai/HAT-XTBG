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
    /// OA_CostAccount[OA_CostAccount]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.08.08 13:44</date>
    /// </author>
    /// </summary>
    [Description("OA_CostAccount[OA_CostAccount]")]
    [PrimaryKey("ID")]
    public class OA_CostAccount : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("ID")]
        public string ID { get; set; }
        /// <summary>
        /// 费用类别
        /// </summary>
        /// <returns></returns>
        [DisplayName("费用类别")]
        public string Category { get; set; }
        /// <summary>
        /// 实际/预算
        /// </summary>
        /// <returns></returns>
        [DisplayName("实际/预算")]
        public string AorB { get; set; }
        /// <summary>
        /// 一级科目代码
        /// </summary>
        /// <returns></returns>
        [DisplayName("一级科目代码")]
        public string CodeLevelA { get; set; }
        /// <summary>
        /// 二级科目代码
        /// </summary>
        /// <returns></returns>
        [DisplayName("二级科目代码")]
        public string CodeLevelB { get; set; }
        /// <summary>
        /// 成本中心
        /// </summary>
        /// <returns></returns>
        [DisplayName("成本中心")]
        public string CostCenter { get; set; }
        /// <summary>
        /// 一级科目描述
        /// </summary>
        /// <returns></returns>
        [DisplayName("一级科目描述")]
        public string DescLevelA { get; set; }
        /// <summary>
        /// 二级科目描述
        /// </summary>
        /// <returns></returns>
        [DisplayName("二级科目描述")]
        public string DescLevelB { get; set; }
        /// <summary>
        /// 创建年份
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建年份")]
        public string YearMake { get; set; }
        /// <summary>
        /// 创建月份
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建月份")]
        public string MouthMake { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        /// <returns></returns>
        [DisplayName("金额")]
        public string Amount { get; set; }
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
            this.ID = CommonHelper.GetGuid;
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
            this.ID = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}