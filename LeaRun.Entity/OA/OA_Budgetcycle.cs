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
    /// OA_Budgetcycle[OA_Budgetcycle]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.07.22 16:00</date>
    /// </author>
    /// </summary>
    [Description("OA_Budgetcycle[OA_Budgetcycle]")]
    [PrimaryKey("id")]
    public class OA_Budgetcycle : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("主键")]
        public string id { get; set; }
        /// <summary>
        /// 周期名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("周期名称")]
        public string Name { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("状态")]
        public string state { get; set; }
        /// <summary>
        /// 开始年
        /// </summary>
        /// <returns></returns>
        [DisplayName("开始年")]
        public string StartYear { get; set; }
        /// <summary>
        /// 开始月
        /// </summary>
        /// <returns></returns>
        [DisplayName("开始月")]
        public string StartMonth { get; set; }
        /// <summary>
        /// 结束年
        /// </summary>
        /// <returns></returns>
        [DisplayName("结束年")]
        public string EndYear { get; set; }
        /// <summary>
        /// 结束月
        /// </summary>
        /// <returns></returns>
        [DisplayName("结束月")]
        public string EndMonth { get; set; }
        /// <summary>
        /// 汇率
        /// </summary>
        /// <returns></returns>
        [DisplayName("汇率")]
        public string Exchangerate { get; set; }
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