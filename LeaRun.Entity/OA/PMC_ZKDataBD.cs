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
    /// PMC_ZKData[PMC_ZKData]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.07.04 11:20</date>
    /// </author>
    /// </summary>
    [Description("PMC_ZKDataBD[PMC_ZKDataBD]")]
    [PrimaryKey("id")]
    public class PMC_ZKDataBD : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 生产派工单id
        /// </summary>
        /// <returns></returns>
        [DisplayName("生产派工单id")]
        public string mainid { get; set; }
        /// <summary>
        /// 精度
        /// </summary>
        /// <returns></returns>
        [DisplayName("精度")]
        public decimal? jd { get; set; }
        /// <summary>
        /// 中孔数值
        /// </summary>
        /// <returns></returns>
        [DisplayName("中孔数值")]
        public decimal? minVal { get; set; }
        /// <summary>
        /// 中孔数值
        /// </summary>
        /// <returns></returns>
        [DisplayName("中孔数值")]
        public decimal? maxVal { get; set; }
        /// <summary>
        /// 第几个
        /// </summary>
        /// <returns></returns>
        [DisplayName("第几个")]
        public int? number { get; set; }
        /// <summary>
        /// 中孔一孔数值
        /// </summary>
        /// <returns></returns>
        [DisplayName("中孔一孔数值")]
        public decimal? ykzksza { get; set; }
      
        /// <summary>
        /// 中孔二孔数值
        /// </summary>
        /// <returns></returns>
        [DisplayName("中孔二孔数值")]
        public decimal? ekzksza { get; set; }
       
        /// <summary>
        /// 中孔三孔数值
        /// </summary>
        /// <returns></returns>
        [DisplayName("中孔三孔数值")]
        public decimal? skzksza { get; set; }
       
        /// <summary>
        /// 中上孔数值
        /// </summary>
        /// <returns></returns>
        [DisplayName("中上孔数值")]
        public decimal? zskzksza { get; set; }
      
        /// <summary>
        /// 中下孔数值
        /// </summary>
        /// <returns></returns>
        [DisplayName("中下孔数值")]
        public decimal? zxkzksza { get; set; }
       
        /// <summary>
        /// 中孔状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("中孔状态")]
        public int? state { get; set; }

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