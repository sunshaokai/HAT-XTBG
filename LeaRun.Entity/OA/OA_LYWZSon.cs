//====//=====================================================================================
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
    /// OA_BGSG[行政申购]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.11.02 08:35</date>
    /// </author>
    /// </summary>
    [Description("OA_LYWZSon[领用物资子表]")]
    [PrimaryKey("id")]
    public class OA_LYWZSon : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }

        [DisplayName("mainiD")]
        public string mainid { get; set; }

        [DisplayName("物品ID")]
        public string ItemId { get; set; }

        [DisplayName("物品名称")]
        public string ItemName { get; set; }


        [DisplayName("拼音简称")]
        public string spell { get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        /// <returns></returns>
        [DisplayName("单位")]
        public string Unit { get; set; }
        /// <summary>
        /// 规格描述
        /// </summary>
        /// <returns></returns>
        [DisplayName("规格描述")]
        public string Description { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        /// <returns></returns>
        [DisplayName("数量")]
        public decimal? Number { get; set; }
        /// <summary>
        /// 单价
        /// </summary>
        /// <returns></returns>
        [DisplayName("单价")]
        public decimal? price { get; set; }
        /// <summary>
        /// 预算类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("预算类型")]
        public string BudgetTypes { get; set; }
        /// <summary>
        /// 厂商
        /// </summary>
        /// <returns></returns>
        [DisplayName("厂商")]
        public string cs { get; set; }
        /// <summary>
        /// 归还状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("归还状态")]
        public string ghzt { get; set; }
        /// <summary>
        /// 是否归还
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否归还")]
        public string sfgh { get; set; }
        /// <summary>
        /// 归还时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("归还时间")]
        public string ghsl { get; set; }
        /// <summary>
        /// 归还数量
        /// </summary>
        /// <returns></returns>
        [DisplayName("归还数量")]
        public string ghsj { get; set; }
        /// <summary>
        /// 归还备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("归还备注")]
        public string ghbz { get; set; }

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