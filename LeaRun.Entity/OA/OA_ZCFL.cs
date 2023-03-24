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
    /// OA_ZCFL[资产分类]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.10.31 14:19</date>
    /// </author>
    /// </summary>
    [Description("OA_ZCFL[资产分类]")]
    [PrimaryKey("id")]
    public class OA_ZCFL : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 仓库名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("仓库名称")]
        public string ckname { get; set; }
        /// <summary>
        /// 库位名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("库位名称")]
        public string kwname { get; set; }
        /// <summary>
        /// 物品分类
        /// </summary>
        /// <returns></returns>
        [DisplayName("物品分类")]
        public string wpfl { get; set; }
        /// <summary>
        /// 物品名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("物品名称")]
        public string wpmc { get; set; }
        /// <summary>
        /// 拼音简称
        /// </summary>
        /// <returns></returns>
        [DisplayName("拼音简称")]
        public string spell { get; set; }
        /// <summary>
        /// 规格型号
        /// </summary>
        /// <returns></returns>
        [DisplayName("规格型号")]
        public string ggxh { get; set; }
        /// <summary>
        /// 单价
        /// </summary>
        /// <returns></returns>
        [DisplayName("单价")]
        public decimal? dj { get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        /// <returns></returns>
        [DisplayName("单位")]
        public string dw { get; set; }
        /// <summary>
        /// 厂商
        /// </summary>
        /// <returns></returns>
        [DisplayName("厂商")]
        public string cs { get; set; }
        /// <summary>
        /// 安全库存
        /// </summary>
        /// <returns></returns>
        [DisplayName("安全库存")]
        public decimal? aqkc { get; set; }

        /// <summary>
        /// 品牌
        /// </summary>
        /// <returns></returns>
        [DisplayName("品牌")]
        public string pp { get; set; }
        /// <summary>
        /// 图片
        /// </summary>
        /// <returns></returns>
        [DisplayName("图片")]
        public string photo { get; set; }
        /// <summary>
        /// 主管核审
        /// </summary>
        /// <returns></returns>
        [DisplayName("主管核审")]
        public string Lead { get; set; }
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